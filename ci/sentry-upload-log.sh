#!/usr/bin/env bash
# Shows the log of Sentry's native symbol upload (docs/CRASHES.md) and warns when it failed, since a
# failed upload does not fail the build. Usage: sentry-upload-log.sh LOG
log="$1"
if [ ! -f "$log" ]; then
  echo "No Sentry symbol upload: SENTRY_AUTH_TOKEN or SENTRY_PROJECT is not set, or Sentry is off."
  exit 0
fi
# The Unity build runs as root, so its log may need sudo to read.
text=$( (sudo -n cat "$log" || cat "$log") 2>/dev/null)
echo "$text"
if echo "$text" | grep -qiE '^[[:space:]]*error'; then
  echo "::warning::Sentry's native symbol upload failed: native crashes of this build show no function names (docs/CRASHES.md)."
fi
