#!/usr/bin/env bash
# Smoke test of the Android test build on an emulator (builds.yml, docs/BUILDS.md). It installs the
# APK and starts the game twice: fresh, then from ci/smoke-save.json at level 30, where it takes the
# daily gift with the back button, taps the front crates and opens and closes the pause card with the
# back button. A third start, with the phone's font size at 1.3, photographs the daily gift and pause
# cards in larger text. It fails when the game stops, crashes, freezes (ANR), logs a Unity exception
# or misses a back press. The logs and the screenshots go to the output folder.
# Usage: ci/smoke-test.sh <apk> [output folder]; with several devices, set ANDROID_SERIAL.
set -uo pipefail
apk=$1
out=${2:-smoke}
pkg=com.ghemgames.purrloop
mkdir -p "$out"

large_font=
finish() {
  adb logcat -d > "$out/logcat-2.txt" 2>/dev/null
  adb exec-out screencap -p > "$out/screen.png" 2>/dev/null
  [ -z "$large_font" ] || adb shell settings put system font_scale 1.0 > /dev/null 2>&1
}
trap finish EXIT
fail() { echo "::error::$1"; exit 1; }

# Starts the game and waits for its process ($pid), which a slow emulator makes a second or more later.
pid=
start() {
  pid=
  adb shell monkey -p $pkg -c android.intent.category.LAUNCHER 1 > /dev/null 2>&1
  for _ in $(seq 30); do pid=$(adb shell pidof $pkg) && return 0; sleep 1; done
  return 1
}

# Prints the crash, freeze (ANR) and Unity exception lines of the game's last start, even when it has
# stopped since. Only the game's own lines count: the emulator's services crash now and then.
crashes() {
  { [ -n "$pid" ] && adb logcat -d --pid="$pid"; adb logcat -d | grep "ANR in $pkg"; } \
    | grep -E "FATAL EXCEPTION|Fatal signal|ANR in| [EF] CRASH *:| [EF] Unity *: .*Exception"
}

# Waits up to $2 seconds for a Unity log line matching $1; gives up at once if the game stops.
seen() {
  for _ in $(seq "$2"); do
    adb logcat -d -s Unity | grep -Eq "$1" && return 0
    adb shell pidof $pkg > /dev/null || return 1
    sleep 1
  done
  return 1
}
wait_for() { seen "$1" "$2" || fail "No log line like '$1' within $2 s, or the game stopped."; }

# Fails when the game is gone, or its log so far shows a crash, a freeze or a Unity exception.
check() {
  local bad
  bad=$(crashes)
  [ -z "$bad" ] || { echo "$bad" | head -20; fail "$1: the log shows a crash, a freeze or an exception."; }
  adb shell pidof $pkg > /dev/null || fail "$1: the game is not running."
  echo "$1: ok"
}

# Photographs the screen as $out/$1.png. The emulator draws seconds behind the game's log (the first
# larger-text photos were taken 2 s after it and showed an empty screen and no pause card), so it waits.
shot() { sleep 6; adb exec-out screencap -p > "$out/$1.png"; }

# Taps at a point given on a 1080 x 2400 screen, scaled to this one.
read -r w h < <(adb shell wm size | grep -oE '[0-9]+x[0-9]+' | tail -1 | tr x ' ')
tap() { adb shell input tap $(($1 * w / 1080)) $(($2 * h / 2400)); }

adb shell input keyevent KEYCODE_WAKEUP
adb shell wm dismiss-keyguard > /dev/null 2>&1
# Android's one-time "Viewing full screen" card would take the focus from the game, as if seen already.
adb shell settings put secure immersive_mode_confirmations confirmed
adb install -r "$apk" > /dev/null || fail "The APK did not install."
# Android 13+ would show its notifications permission dialog when the game asks, after the first
# daily gift, and the dialog would take the back presses below. Granted, the ask returns at once.
adb shell pm grant $pkg android.permission.POST_NOTIFICATIONS > /dev/null 2>&1 || true

# The first start, from a fresh install. A freshly booted emulator goes on starting for a minute or
# two after it says it booted: it has paused and closed the game for its home screen, and shown
# "Not enough storage space". So a start that stops or stalls before the first level is tried
# again, from cleared data. A crash still fails at once, a game that never loads a level fails
# after 4 tries, and each failed try's log is kept (start-N.txt).
for try in 1 2 3 4; do
  adb logcat -c
  start && seen "Level [0-9]+ (was ready|waited)" 180 && break
  adb logcat -d > "$out/start-$try.txt"
  bad=$(crashes)
  [ -z "$bad" ] || { echo "$bad" | head -20; fail "Start $try: the log shows a crash, a freeze or an exception."; }
  [ "$try" = 4 ] && fail "The game did not load a level in 4 tries (start-*.txt)."
  echo "::warning::Start $try did not load a level (the emulator may still be booting); trying again."
  adb shell am force-stop $pkg
  adb shell pm clear $pkg > /dev/null
  sleep 30
done
sleep 5
check "First launch"
adb logcat -d > "$out/logcat-1.txt"

adb shell am force-stop $pkg
adb push "$(dirname "$0")/smoke-save.json" /sdcard/Android/data/$pkg/files/save.json > /dev/null \
  || fail "The save did not copy."
adb logcat -c
start || fail "The game did not start again within 30 s."
wait_for "Level 30 (was ready|waited)" 180
# Past level 3 the game opens on the daily gift card; back takes the gift. The press comes within a second of
# the card, and a slow emulator has answered it 10.6 s later, after its first frames: hence up to 30 s.
wait_for "Daily gift: day 1 shown" 10
adb shell input keyevent KEYCODE_BACK
wait_for "Daily gift: day 1 taken" 30
sleep 3
for _ in 1 2 3 4 5 6; do
  for x in 228 383 540 696 853; do tap $x 990; sleep 0.4; done
  sleep 1.5
done
check "Crate taps"
# Android 13+ may keep the back button from the game (predictive back). The game logs each press it
# gets ("Back button…"), so press N must make the Nth such line. A slow
# emulator has taken 4 s to answer (and over 10 s once, with the larger text), so it waits up to 20 s.
back() {
  adb shell input keyevent KEYCODE_BACK
  for _ in $(seq 20); do
    [ "$(adb logcat -d -s Unity | grep -c "Back button")" -ge "$1" ] && { sleep 2; return 0; }
    sleep 1
  done
  fail "Back press $1 did not reach the game within 20 s (predictive back?)."
}
adb logcat -c
back 1
back 2
check "Pause card"

# Larger text: the phone's font size at 1.3, which the game follows (body text x1.3), from the same
# save. The daily gift card and the pause card are photographed at that size to look over
# (large-daily.png, large-pause.png); the font size goes back to normal after.
adb shell am force-stop $pkg
adb shell settings put system font_scale 1.3
large_font=1
adb push "$(dirname "$0")/smoke-save.json" /sdcard/Android/data/$pkg/files/save.json > /dev/null \
  || fail "The save did not copy for the larger text."
adb logcat -c
start || fail "The game did not start with larger text within 30 s."
wait_for "Level 30 (was ready|waited)" 180
wait_for "Daily gift: day 1 shown" 10
wait_for "Text size x1.3" 10
shot large-daily
adb shell input keyevent KEYCODE_BACK
wait_for "Daily gift: day 1 taken" 30
sleep 3
adb logcat -c
back 1
shot large-pause
back 2
check "Larger text"
