# Audio

Every sound and the background tune are made by the project itself: `tools/Sounds/make.py`
synthesizes them from numbers into `Assets/Resources/Audio/`. Nobody else holds rights to them, so
they need no license and no credit. All of it is in C major, so effects and tune fit together.

```
python tools/Sounds/make.py            # everything (about a minute; needs numpy, scipy and ffmpeg)
python tools/Sounds/make.py Lid Win    # only these cues; "Music" is the tune
```

| File | What it holds |
|---|---|
| `synth.py` | the instruments: marimba, bells, ukulele, bass, drums, the room's echo |
| `effects.py` | each cue: how it is built, how many clips, how loud |
| `music.py` | the tune: 40 bars at 104 beats a minute, notes and chords written out |

## The files

All under `Assets/Resources/Audio/`, as `.ogg` or `.wav`:

| Path | Played for |
|---|---|
| `Click/` | a ball landing on the belt |
| `Knock/` | a ball hitting the funnel, louder the harder the hit |
| `CrateOpen/` | a crate opening |
| `Drop/` | a ball dropping into its basket |
| `Lid/` | a full basket closing |
| `Combo/` | a combo: the clips are a scale, in the order of their names; past the top it goes down and up |
| `Crack/` | ice or glass breaking |
| `Unlock/` | a padlock opening, on a crate or a basket |
| `Beat/` | the heartbeat of a full belt |
| `Plank/` | a plank knocked off a wooden crate |
| `Wood/` | a wooden crate falling to pieces |
| `Sack/` | a surprise sack opening |
| `Gate/` | a crate's balls doubling under the x2 gate |
| `Nope/` | a tapped crate that does not open |
| `Button/` | any button |
| `Booster/` | a booster, a Continue, the belt turning round |
| `Reward/` | a gift, a prize, a capsule, a purchase |
| `Win/`, `Lose/` | the end of a level; the tune steps back for them |
| `Music.ogg` | the background tune, looped |

- A folder may hold several clips. Each play picks one at random, never the same twice running
  (the combo's scale aside), so a sound heard often varies.
- A cue is not played twice within 35 ms, so cats landing together do not add up to one loud click.
- A missing folder is played by `SoundSynth`, from code. No `Music` file means no music.
- A recorded sound may replace any of them: put the file in the folder. Check its license on its own
  page first; a CC-BY file also needs its credit added to `Texts.Credits`.

`Assets/Editor/AudioImport.cs` sets the import settings, so files need no setup in Unity:
- the effects become small mono clips held in memory;
- the tune streams from the build.

## Settings

Settings has two rows:
- **Sound** turns the effects on and off.
- **Music** turns the tune on and off.

Both are kept in the save, and both start on. The tune fades in and out, and it pauses while an
ad shows.

On an iPhone the silent switch mutes the game, as it does other games.
