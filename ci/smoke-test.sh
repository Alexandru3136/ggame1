#!/usr/bin/env bash
# Smoke test of the Android test build on an emulator (builds.yml, docs/BUILDS.md). It installs the
# APK and starts the game twice: fresh, then from ci/smoke-save.json at level 30, where it taps the
# front crates and opens and closes the pause card. It fails when the game stops, crashes, freezes
# (ANR) or logs a Unity exception. The logs and a screenshot go to the output folder.
# Usage: ci/smoke-test.sh <apk> [output folder]; with several devices, set ANDROID_SERIAL.
set -uo pipefail
apk=$1
out=${2:-smoke}
pkg=com.catconveyor.game
mkdir -p "$out"

finish() {
  adb logcat -d > "$out/logcat-2.txt" 2>/dev/null
  adb exec-out screencap -p > "$out/screen.png" 2>/dev/null
}
trap finish EXIT
fail() { echo "::error::$1"; exit 1; }

# Starts the game and waits for its process, which a slow emulator makes a second or more later.
start() {
  adb shell monkey -p $pkg -c android.intent.category.LAUNCHER 1 > /dev/null 2>&1
  for _ in $(seq 30); do adb shell pidof $pkg > /dev/null && return 0; sleep 1; done
  return 1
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

# Fails when the game is gone, or its log so far shows a crash, a freeze (ANR) or a Unity
# exception. Only the game's own lines count: the emulator's services crash now and then.
check() {
  local pid bad
  pid=$(adb shell pidof $pkg) || fail "$1: the game is not running."
  bad=$({ adb logcat -d --pid="$pid"; adb logcat -d | grep "ANR in $pkg"; } \
    | grep -E "FATAL EXCEPTION|Fatal signal|ANR in| [EF] CRASH *:| [EF] Unity *: .*Exception")
  [ -z "$bad" ] || { echo "$bad" | head -20; fail "$1: the log shows a crash, a freeze or an exception."; }
  echo "$1: ok"
}

# Taps at a point given on a 1080 x 2400 screen, scaled to this one.
read -r w h < <(adb shell wm size | grep -oE '[0-9]+x[0-9]+' | tail -1 | tr x ' ')
tap() { adb shell input tap $(($1 * w / 1080)) $(($2 * h / 2400)); }

adb shell input keyevent KEYCODE_WAKEUP
adb shell wm dismiss-keyguard > /dev/null 2>&1
# Android's one-time "Viewing full screen" card would take the focus from the game, as if seen already.
adb shell settings put secure immersive_mode_confirmations confirmed
adb install -r "$apk" > /dev/null || fail "The APK did not install."

# The first start, from a fresh install. A freshly booted emulator goes on starting for a minute or
# two after it says it booted: it has pushed the game back to its home screen, and shown "Not
# enough storage space". So a start that does not get going is tried again, from cleared data;
# a game that never gets going still fails, and each try's log is kept (start-N.txt).
for try in 1 2 3 4; do
  adb logcat -c
  start && seen "Cat Conveyor .*, test build\." 60 && break
  adb logcat -d > "$out/start-$try.txt"
  [ "$try" = 4 ] && fail "The game did not get going in 4 tries (start-*.txt)."
  echo "::warning::Start $try did not get going (the emulator may still be booting); trying again."
  adb shell am force-stop $pkg
  adb shell pm clear $pkg > /dev/null
  sleep 30
done
wait_for "Level [0-9]+ (was ready|waited)" 180
sleep 5
check "First launch"
adb logcat -d > "$out/logcat-1.txt"

adb shell am force-stop $pkg
adb push "$(dirname "$0")/smoke-save.json" /sdcard/Android/data/$pkg/files/save.json > /dev/null \
  || fail "The save did not copy."
adb logcat -c
start || fail "The game did not start again within 30 s."
wait_for "Level 30 (was ready|waited)" 180
sleep 3
for _ in 1 2 3 4 5 6; do
  for x in 228 383 540 696 853; do tap $x 990; sleep 0.4; done
  sleep 1.5
done
check "Crate taps"
adb shell input keyevent KEYCODE_BACK; sleep 2
adb shell input keyevent KEYCODE_BACK; sleep 2
check "Pause card"
