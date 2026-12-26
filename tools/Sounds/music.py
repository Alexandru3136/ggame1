"""The background tune: 40 bars in C at 104 beats a minute, written for this game, that loop without a seam."""
from functools import lru_cache

import numpy as np
import synth
from synth import *

# The same note comes back many times: made once.
marimba, bell, bass, warm = (lru_cache(None)(f) for f in (synth.marimba, synth.bell, synth.bass, synth.warm))

BPM, BARS = 104, 40
BEAT = 60 / BPM
SWING = .10  # How late the off-beat eighths come, in eighths.
LENGTH = BARS * 4 * BEAT

CHORDS = {"C": "C3 E4 G4 C5", "Am": "A2 E4 A4 C5", "F": "F2 F4 A4 C5", "G": "G2 D4 G4 B4", "Em": "E3 E4 G4 B4", "Dm": "D3 F4 A4 D5"}

# Eight eighths a bar: a note, '-' holds the one before it, '.' rests. Two chords share a bar as "F/G".
A1 = [("C", "E5 . G5 A5 . G5 E5 ."), ("Am", "C5 . E5 D5 . C5 A4 ."), ("F", "A4 . C5 D5 . C5 A4 C5"), ("G", "D5 - - . G4 A4 B4 D5"),
      ("C", "E5 . G5 A5 . G5 E5 ."), ("Am", "C5 . E5 G5 . E5 C5 ."), ("F/G", "A4 C5 D5 . B4 D5 E5 ."), ("C", "C5 - - . . . . .")]
A2 = [("C", "G5 . E5 G5 . A5 G5 ."), ("Am", "E5 . C5 E5 . G5 E5 ."), ("F", "F5 . A5 G5 . F5 E5 C5"), ("G", "D5 - - . B4 D5 G5 ."),
      ("C", "E5 . G5 A5 . G5 E5 ."), ("Am", "C5 . E5 D5 . C5 A4 ."), ("Dm/G", "F5 E5 D5 . D5 B4 G4 ."), ("C", "C5 - - . G4 . C5 .")]
B = [("F", "A5 - . G5 F5 . E5 F5"), ("C", "G5 - . E5 C5 . . ."), ("Dm", "F5 - . E5 D5 . C5 D5"), ("Am", "E5 - . C5 A4 . . ."),
     ("F", "A4 . C5 . D5 . C5 ."), ("G", "B4 . D5 . G5 . D5 ."), ("C", "E5 D5 C5 . G4 . C5 ."), ("G", "D5 - - - . . . .")]
C = [("Am", "E5 - - - . . C5 ."), ("F", "A4 - - - . . . ."), ("C", "G4 - - . C5 . E5 ."), ("G", "D5 - - - . . . ."),
     ("Am", "C5 - - . E5 . G5 ."), ("F", "A5 - - - . . . ."), ("Dm", "F5 . E5 . D5 . C5 ."), ("G", "D5 - - . G4 A4 B4 D5")]
SONG = [("A1", A1), ("A2", A2), ("B", B), ("C", C), ("A3", A2)]


def when(bar, eighth):
    late = SWING if eighth % 2 else 0
    return (bar * 4 + (eighth + late) / 2) * BEAT


def melody(line):
    """(eighth, note, eighths long) of a bar."""
    notes = []
    for i, word in enumerate(line.split()):
        if word == "-":
            notes[-1][2] += 1
        elif word != ".":
            notes.append([i, midi(word), 1])
    return notes


def chord_at(name, eighth):
    """The bar's chord at an eighth: its bass note and its three upper notes."""
    parts = name.split("/")
    low, *high = (midi(n) for n in CHORDS[parts[0 if eighth < 4 else -1]].split())
    return low, high


class Tracks:
    """Stereo tracks whose tails run on into the start, which is what makes the loop seamless."""

    def __init__(self):
        self.names = {}

    def add(self, track, x, at, gain, side=0.0):
        out = self.names.setdefault(track, np.zeros((int(round(LENGTH * RATE)), 2)))
        angle = (side + 1) * np.pi / 4
        wide = x[:, None] * (gain * 1.41 * np.array([np.cos(angle), np.sin(angle)]))
        first = int(round(at * RATE)) % len(out)
        fits = min(len(x), len(out) - first)
        out[first:first + fits] += wide[:fits]
        out[:len(x) - fits] += wide[fits:]


def drums(rng):
    shaker = [soft(noise(.07, rng, 4200, 11000, .05), .012, .02) for _ in range(4)]
    snap = soft(noise(.12, rng, 1300, 5200, .06) + modes(.12, [(1750, .04, .6), (2600, .03, .3)]), .001, .03)
    kick = soft(mix(.22, (sweep(.22, 135, 56, .35, 5), 0, 1), (sweep(.05, 520, 240, .5, 5), 0, .25)), .002, .05)
    block = [soft(modes(.1, [(f, .06, 1), (f * 2.3, .025, .3)]), .001, .02) for f in (880, 1175)]
    return shaker, snap, kick, block


def compose(rng):
    tracks = Tracks()
    shaker, snap, kick, block = drums(rng)
    string = lru_cache(None)(lambda note, length: pluck(hz(note), length, rng, .45, .994))

    bar = 0
    for part, bars in SONG:
        full, calm = part in ("A2", "B", "A3"), part == "C"
        for n, (name, line) in enumerate(bars):
            human = lambda: rng.uniform(.9, 1.06)
            for eighth, note, long in melody(line):
                voice = marimba(hz(note), 1.0, .55)
                accent = 1 if eighth in (0, 4) else .84
                tracks.add("tune", voice, when(bar, eighth), .50 * accent * human(), -.08)
                if part == "A3" or part == "B":  # A small bell doubles the tune an octave up, later in the song.
                    tracks.add("bells", bell(hz(note + 12), .9), when(bar, eighth), .15 * accent, .35)
                if long >= 3:
                    tracks.add("tune", voice, when(bar, eighth), .10, .1)
            for eighth in ((0, 3, 4, 6) if not calm else (0, 4)):
                low, _ = chord_at(name, eighth)
                note = low + (7 if eighth == 6 and low + 7 < 52 else 0)
                tracks.add("bass", bass(hz(note), .5 if not calm else .95), when(bar, eighth), (.33 if eighth in (0, 4) else .21) * human())
            if calm:  # A quiet stretch: the strings run up the chord under long notes.
                for eighth in range(8):
                    _, high = chord_at(name, eighth)
                    tracks.add("ukulele", string((high + [high[1] + 12, high[0] + 12])[(0, 1, 2, 3, 4, 3, 2, 1)[eighth]], .9), when(bar, eighth), .58 * human(), .25)
            else:
                for eighth in ((2, 5, 6) if part == "A1" else (2, 3, 5, 6)):
                    _, high = chord_at(name, eighth)
                    down = eighth in (2, 6)
                    for i, note in enumerate(high if down else high[::-1]):
                        tracks.add("ukulele", string(note, .5), when(bar, eighth) + i * .011, (.50 if down else .34) * human(), .25)
            if part in ("B", "C"):
                for half in (0, 4):
                    if half and "/" not in name:
                        continue
                    _, high = chord_at(name, half)
                    long = (4 if "/" not in name else 2) * BEAT + .45
                    for i, note in enumerate(high):
                        tracks.add("pad", warm(hz(note), long), when(bar, half) - .12 if bar else when(bar, half), .10, (-.5, 0, .5)[i])
            if not calm:
                for eighth in range(8):
                    tracks.add("drums", shaker[(bar + eighth) % 4], when(bar, eighth) - .012 if bar + eighth else 0, (.26 if eighth % 2 else .15) * human(), -.35)
                for eighth in ((0, 4) if part == "A1" else (0, 3, 4)):
                    tracks.add("drums", kick, when(bar, eighth), .36 if eighth != 3 else .2)
            if full:
                for eighth in (2, 6):
                    tracks.add("drums", snap, when(bar, eighth), .30 * human(), .12)
            if n == 7 and part != "B":  # A knock-knock on wood closes a part.
                for eighth, k in ((4, 0), (5, 0), (6, 1)):
                    tracks.add("drums", block[k], when(bar, eighth), .18, -.25)
            bar += 1
    return tracks.names


def render(rng):
    """The finished tune: the tracks, the room they share, evened out."""
    names = compose(rng)
    dry = sum(names.values())
    send = names["tune"] * .8 + names["bells"] + names["ukulele"] * .6 + names["pad"] * .5 + names["drums"] * .25
    wet = room(np.concatenate([send[-2 * RATE:], send]), rng, 1.1, .16, 5000)[2 * RATE:2 * RATE + len(send)]  # The end's echo, over the start.
    wet -= send
    out = band(np.concatenate([(dry + wet)[-RATE:], dry + wet]), 38, 13000)[RATE:]
    return np.tanh(out / np.abs(out).max() * 1.15) / np.tanh(1.15) * .8
