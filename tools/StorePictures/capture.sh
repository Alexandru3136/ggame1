#!/bin/bash
# capture.sh <work folder> [play|iphone|ipad …]: the store scenes in every language, from the game on an Android
# emulator (ANDROID_SERIAL, adb on the PATH, the APK installed and opened once). Each shape is set with
# `wm size`; turn the emulator's camera cutout off first (docs/STORE_LISTING.md, Pictures).
WORK=$1; shift; [ -n "$WORK" ] || { echo "capture.sh <work folder> [play|iphone|ipad …]"; exit 1; }
HERE=$(cd "$(dirname "$0")" && pwd); GAME=com.ghemgames.purrloop
LANGS=${LANGS:-en ro es pt de fr}; mkdir -p "$WORK/captures"
python "$HERE/saves.py" "$WORK/saves" || exit 1
export MSYS_NO_PATHCONV=1 # From here on, Git Bash leaves the phone's paths alone.

# Starts the game on a save and waits until its level is built.
go(){ adb shell am force-stop $GAME; adb push "$WORK/saves/$1_$2.json" /sdcard/Android/data/$GAME/files/save.json > /dev/null 2>&1
  adb logcat -c; adb shell monkey -p $GAME -c android.intent.category.LAUNCHER 1 > /dev/null 2>&1
  for _ in $(seq 40); do adb logcat -d -s Unity | grep -qE "Level $2 (was|waited)" && break; sleep .5; done; sleep 2; }
shot(){ adb exec-out screencap -p > "$WORK/captures/${shape}_${lang}_$1.png"; }
# Places are given on a 1080 x 1920 screen (1080 wide on the taller iPhone one) and moved to the shape's.
tap(){ if [ $shape = iphone ]; then x=$(($1 * W / 1080)); y=$(($2 * W / 1080)); else x=$((W / 2 + ($1 - 540) * H / 1920)); y=$(($2 * H / 1920)); fi
  adb shell input tap $x $y; sleep $3; }
back(){ adb shell input keyevent 4; sleep 1.3; }

for shape in ${@:-play iphone ipad}; do
  case $shape in play) W=1080 H=1920;; iphone) W=1320 H=2868;; ipad) W=2064 H=2752;; *) echo "No shape $shape"; exit 1;; esac
  if [ $shape = iphone ]; then row=1045 crates=(225 385 540 700 855) cats="110 425" missions="100 260" road="426 110"
  else row=826 crates=(267 403 540 674 808) cats="169 365" missions="160 227" road="440 92"; fi
  adb shell wm size ${W}x$H; sleep 1.5
  for lang in $LANGS; do
    # Four captures a moment apart: make.py takes the third unless told otherwise.
    go $lang 212; tap ${crates[3]} $row 2; tap ${crates[0]} $row .9; for i in 1 2 3 4; do shot play$i; done
    go $lang 452; tap ${crates[1]} $row 1.8; tap ${crates[4]} $row .9; for i in 1 2 3 4; do shot dog$i; done
    go $lang 212; tap $cats 1.8; shot cats; tap 540 330 1.8; shot wear; back
    tap $missions 1.8; shot missions; back; tap $road 1.8; shot road
    echo "$shape $lang: errors $(adb logcat -d -s Unity AndroidRuntime | grep -cE 'Exception|FATAL')"
  done
done
adb shell wm size reset
