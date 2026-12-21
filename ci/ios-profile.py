#!/usr/bin/env python3
"""Reads a decoded App Store provisioning profile (a plist) for builds.yml.

ios-profile.py PROFILE.plist                    prints IOS_TEAM=, IOS_PROFILE= and IOS_BUNDLE= lines
ios-profile.py --export-options PROFILE.plist   prints the ExportOptions.plist for xcodebuild

Fails with a GitHub error when the profile is not an App Store one or has expired.
"""
import datetime
import plistlib
import sys


def fail(message):
    print(f"::error::{message} (docs/RELEASE.md, iOS)", file=sys.stderr)
    sys.exit(1)


def read(path):
    with open(path, "rb") as file:
        profile = plistlib.load(file)
    entitlements = profile.get("Entitlements", {})
    if profile.get("ProvisionedDevices") or profile.get("ProvisionsAllDevices") or entitlements.get("get-task-allow"):
        fail(f"The profile '{profile.get('Name')}' is not an App Store distribution profile")
    expires = profile.get("ExpirationDate")
    if expires and expires.replace(tzinfo=None) < datetime.datetime.now(datetime.timezone.utc).replace(tzinfo=None):
        fail(f"The profile '{profile.get('Name')}' expired on {expires:%Y-%m-%d}")
    team = profile["TeamIdentifier"][0]
    app = entitlements["application-identifier"]
    return team, profile["UUID"], app[len(team) + 1:]


def main(args):
    if args and args[0] == "--export-options":
        team, uuid, bundle = read(args[1])
        sys.stdout.write(plistlib.dumps({
            "method": "app-store-connect",
            "teamID": team,
            "signingStyle": "manual",
            "signingCertificate": "Apple Distribution",
            "provisioningProfiles": {bundle: uuid},
            "uploadSymbols": True,
            "manageAppVersionAndBuildNumber": False,
        }).decode())
        return
    team, uuid, bundle = read(args[0])
    print(f"IOS_TEAM={team}\nIOS_PROFILE={uuid}\nIOS_BUNDLE={bundle}")


if __name__ == "__main__":
    main(sys.argv[1:])
