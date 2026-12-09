# Android test build

How to build the prototype as an APK on Windows and run it on an Android phone or on the
Android Studio emulator. Start from a project set up as in `PROTOTYPE.md` (Run it, steps 1–3).
To skip the local build, download the APK that GitHub builds (`BUILDS.md`) and go to step 3.

## 1. Install the Android tools

1. In Unity Hub, *Installs*, open the gear of your Unity 6 LTS install, *Add modules*.
2. Tick **Android Build Support** with its **OpenJDK** and **Android SDK & NDK Tools**.
   Unity uses its own copies; you do not need to install them separately.

## 2. Set the project up for Android

1. Save the empty scene as `Assets/Scenes/Main.unity` (`Bootstrap` starts the game in it).
2. *File > Build Profiles*: add the open scene (*Open Scene List > Add Open Scenes*), select
   **Android** and press **Switch Platform**.
3. *Edit > Project Settings > Player*, Android tab:
   - *Company Name* and *Product Name*: your name or studio, and `Cat Conveyor`.
   - *Resolution and Presentation > Default Orientation*: **Portrait**.
   - *Other Settings > Identification > Package Name*: for example `com.yourstudio.catconveyor`.
     Pick it carefully: once a build is uploaded to Google Play it can never change.
   - *Other Settings > Configuration > Scripting Backend*: **IL2CPP**.
   - *Target Architectures*: **ARM64** (required by Google Play). For the emulator also tick
     **x86-64** if the list offers it; without it the emulator translates ARM code, which
     works on Android 11+ images but runs slower.
   - Leave *Minimum API Level* at Unity's default and *Target API Level* on *Automatic*.

## 3a. Run on your phone

1. On the phone, *Settings > About phone*: tap *Build number* 7 times to unlock the
   developer options, then turn on *Developer options > USB debugging*.
2. Connect the phone by USB and accept the "Allow USB debugging" prompt on it.
3. In *Build Profiles*, *Run Device* should list the phone (press *Refresh* if not).
   Press **Build And Run** and save the APK under `Builds/` (git ignores it).

Without a cable: press **Build**, copy the APK to the phone, open it and allow installing
from that source when asked.

## 3b. Run on the emulator

1. Install **Android Studio** (free, developer.android.com/studio). Only the emulator is
   needed, not a project.
2. *More Actions > Virtual Device Manager > Create device*: a phone such as **Pixel 6**,
   then a system image **API 34, x86_64, Google APIs**. Accept the download and start it.
3. Install the APK: drag it onto the emulator window, or press **Build And Run** in Unity
   with the emulator running (it shows up in *Run Device*).
4. For other screens, add more devices: a small one (Pixel 4a), a tall one, a tablet, and
   one old Android (API 26) to check the minimum version.

The emulator clicks with the mouse, does not vibrate and draws with the PC's graphics card,
so it is fine for rules, screens and layout but says nothing about speed: judge 60 fps and
vibrations on the phone.

## 4. What to check

- The whole machine is visible in portrait; HUD buttons are readable and not cut off.
- First launch: the "Statistici de joc" panel, then the arrow on the first crate (level 1).
- Level 8 (hidden crates) and level 13 (sleepy crates): the tutorial panel points at the right crate.
- The five colors are easy to tell apart, in daylight and with low brightness.
- Sounds play; on the phone, vibrations play and *Setări* turns both off.
- Close the game from the recent apps and reopen it: level, coins and collection are kept.
- Patterned levels (for example 22, 23, 28, 29) play smoothly and feel different from plain ones.
- The game stays smooth when many balls are in the funnel and on the belt.

## 5. Send back what you find

- Screenshots or a short screen recording of anything wrong.
- The log of a crash or error: with the phone or emulator connected, run
  `adb logcat -s Unity` (adb is in Unity's SDK folder, `...\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools`),
  or install the **Android Logcat** package in Unity (*Window > Analysis > Android Logcat*).
- The phone model and Android version.
