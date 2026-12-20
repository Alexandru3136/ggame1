#!/usr/bin/env bash
# Checks the Android test build for two Play requirements (builds.yml, docs/RELEASE_AUDIT.md M18):
# - 16 KB pages, for apps targeting Android 15+: every native library's LOAD segments are aligned to
#   at least 16 KB, and zipalign -P 16 accepts the APK;
# - a Play Billing Library that Play still takes for updates (8 or newer).
# Usage: ci/check-apk.sh <apk>; needs the Android SDK build-tools (35+), unzip and readelf.
set -uo pipefail
apk=$1
fail() { echo "::error::$1"; exit 1; }
[ -f "$apk" ] || fail "No APK at $apk."
tools=$(ls -d "${ANDROID_HOME:-${ANDROID_SDK_ROOT:-}}"/build-tools/* 2>/dev/null | sort -V | tail -1)
[ -n "$tools" ] || fail "No Android build-tools found."

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
unzip -q "$apk" 'lib/*' -d "$work" || fail "The APK has no native libraries."
bad=0
for so in "$work"/lib/*/*.so; do
  name=${so#"$work"/}
  for align in $(readelf -lW "$so" | awk '$1 == "LOAD" { print $NF }'); do
    if [ $((align)) -lt 16384 ]; then
      echo "::error::$name has a LOAD segment aligned to $align, under 16 KB."
      bad=1
      break
    fi
  done
done
[ "$bad" = 0 ] || fail "Native libraries are not 16 KB aligned."
echo "16 KB: all $(ls "$work"/lib/*/*.so | wc -l) native libraries are aligned."
"$tools/zipalign" -c -P 16 -v 4 "$apk" > "$work/zipalign.txt" 2>&1 \
  || { tail -20 "$work/zipalign.txt"; fail "zipalign -P 16 rejects the APK."; }
echo "16 KB: zipalign accepts the APK."

# The billing library writes its version both as a META-INF file and as manifest meta-data.
billing=$(unzip -p "$apk" META-INF/com.android.billingclient_billing.version 2>/dev/null | tr -d '[:space:]')
if [ -z "$billing" ]; then
  billing=$("$tools/aapt2" dump xmltree --file AndroidManifest.xml "$apk" 2>/dev/null \
    | grep -A2 'com.google.android.play.billingclient.version' | grep -o '"[0-9][0-9.]*"' | head -1 | tr -d '"')
fi
[ -n "$billing" ] || fail "No Play Billing Library version found in the APK."
[ "${billing%%.*}" -ge 8 ] || fail "Play Billing Library $billing is too old: Play takes updates only with 8 or newer."
echo "Play Billing Library: $billing."
