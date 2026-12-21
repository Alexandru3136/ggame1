# Audio

The game plays recorded sounds and a background tune when the build has them, and falls back to
the sounds `SoundSynth` makes from code when it does not. So the game always has sound, and a file
only has to be added to the project to be used.

## Where the files go

All under `Assets/Resources/Audio/`, as `.ogg` or `.wav`:

| Path | Played for |
|---|---|
| `Click/` | a ball landing on the belt; an octave lower and quieter, the funnel's knocks |
| `CrateOpen/` | a crate opening |
| `Drop/` | a ball dropping into its basket |
| `Lid/` | a full basket closing |
| `Crack/` | a frozen crate's ice cracking |
| `Combo/` | a combo; it climbs a semitone per step |
| `Win/`, `Lose/` | the end of a level |
| `Music.ogg` | the background tune, looped |

- A folder may hold several clips. Each play picks one at random, so a sound heard often varies.
- A missing folder keeps that cue's sound from code.
- No `Music` file means no music. The Music row in Settings still shows.

`Assets/Editor/AudioImport.cs` sets the import settings, so files need no setup in Unity:
- the effects become small mono clips held in memory;
- the tune streams from the build.

## Settings

Settings has two rows:
- **Sound** turns the effects on and off.
- **Music** turns the tune on and off.

Both are kept in the save, and both start on. The tune fades in and out, and it pauses while an
ad shows.

## Sources (chosen, not yet added)

Only CC0 (public domain) files, so no credit is required. They get a line in Settings → Credits
anyway, added with the files.

- Sound effects: [Kenney](https://kenney.nl/assets/category:Audio), from the Impact Sounds,
  Interface Sounds and Music Jingles packs.
- Music: *Happy Clappy Loop* by OwlishMedia
  ([OpenGameArt](https://opengameart.org/content/happy-clappy-loop)).

Before adding a file from anywhere else, check its license on its own page. A CC-BY file also
needs its credit added to `Texts.Credits`.
