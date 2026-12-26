"""Makes every sound of the game, and its tune, into Assets/Resources/Audio (docs/AUDIO.md).

    python tools/Sounds/make.py            all of them
    python tools/Sounds/make.py Lid Win    only these cues ("Music" is the tune)

All of it is synthesized here from numbers, so nobody else holds rights to it. Needs numpy, scipy and ffmpeg.
"""
import shutil
import subprocess
import sys
import zlib
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np

import music
from effects import CUES
from synth import RATE

OUT = Path(__file__).resolve().parents[2] / "Assets" / "Resources" / "Audio"


def save(path, x, quality):
    """An .ogg from samples in [-1, 1]; the same samples always give the same file."""
    path.parent.mkdir(parents=True, exist_ok=True)
    stereo = 2 if x.ndim == 2 else 1
    data = (np.clip(x, -1, 1) * 32767).round().astype("<i2").tobytes()
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "s16le", "-ar", str(RATE), "-ac", str(stereo), "-i", "-",
                    "-c:a", "libvorbis", "-q:a", str(quality), "-map_metadata", "-1", "-fflags", "+bitexact", "-flags:a", "+bitexact",
                    str(path)], input=data, check=True)


def main(wanted):
    with ThreadPoolExecutor(6) as pool:  # Starting ffmpeg is most of the time.
        jobs = []
        for cue, (make, count, peak) in CUES.items():
            if wanted and cue not in wanted:
                continue
            if (OUT / cue).exists():
                shutil.rmtree(OUT / cue)
            for k in range(count):
                x = make(np.random.default_rng(zlib.crc32(f"{cue}{k}".encode())), k)
                jobs.append(pool.submit(save, OUT / cue / f"{k + 1:02}.ogg", x / np.abs(x).max() * peak, 7))
        if not wanted or "Music" in wanted:
            jobs.append(pool.submit(save, OUT / "Music.ogg", music.render(np.random.default_rng(104)), 5))
        for job in jobs:
            job.result()


if __name__ == "__main__":
    main(sys.argv[1:])
