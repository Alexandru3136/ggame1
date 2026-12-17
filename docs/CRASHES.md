# Crash reports (Sentry)

Every CI build carries the [Sentry SDK for Unity](https://docs.sentry.io/platforms/unity/) (`io.sentry.unity`
in `ci/unity-manifest.json`). Once on, it reports:

- C# exceptions and `Debug.LogError` lines, with the last log lines before them;
- native crashes on Android and iOS, and how many sessions ended without one (crash-free rate);
- the build (`Cat Conveyor@<version>`), the environment and the phone's model and OS.

It reports for every player, without asking: the reports carry nothing that points at the player
(no device name or id, no user, no screenshots), as the privacy policy says (`docs/PRIVACY.md`).

## Turning it on

1. Make a free account on [sentry.io](https://sentry.io) and a project of the **Unity** platform.
2. In the project's *Settings > Security & Privacy*, turn on **Prevent Storing of IP Addresses**.
3. Copy the project's **DSN** (*Settings > Client Keys*) into a repository variable `SENTRY_DSN`
   (*Settings > Secrets and variables > Actions > Variables*). The DSN only lets an app send
   reports, and every build carries it, so it is a variable, not a secret.

Without `SENTRY_DSN` the builds still carry the SDK, switched off; the build log says
`CiSentry: Sentry is installed but off`.

## How a build sets it up

`Assets/Editor/CiSentry.cs` writes `Assets/Resources/Sentry/SentryOptions.asset`, which Sentry reads
while building (for its native crash handlers) and in the game:

- the DSN from `-sentryDsn`, and on only when there is one;
- the environment: `test` for test builds, `production` for release builds, so the emulator smoke
  test and testers' phones stay apart from players in Sentry's filters;
- no personal data, screenshots or view hierarchy; nothing from the editor.

## Checking it

With `SENTRY_DSN` set, the build log says `CiSentry: crash reports on, environment test.`, and the
emulator smoke test of that build (`docs/BUILDS.md`) shows up in Sentry as a session of the release
`Cat Conveyor@<version>`, environment `test`, under *Releases*. Errors land under *Issues*.

## Not done yet

- Uploading native symbols from release builds, so native crashes show function names. It needs a
  Sentry auth token as a secret.
- The stores' forms: declare "Crash logs" and "Diagnostics" in Play's Data safety and App Store
  Connect's App Privacy, for app functionality, not linked to the player (`docs/RELEASE_AUDIT.md`).
