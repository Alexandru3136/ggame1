"""Instruments and helpers for make.py: struck wood and bells, plucked strings, drums, room. Mono arrays."""
import numpy as np
from scipy.signal import butter, fftconvolve, sosfilt

RATE = 44100


def seconds(n):
    return np.arange(int(n * RATE)) / RATE


def hz(midi):
    return 440 * 2 ** ((midi - 69) / 12)


def midi(name):
    """'C5' is 72, 'F#4' 66."""
    at = {"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}[name[0]]
    sharp = name.count("#") - name[1:].count("b")
    return at + sharp + 12 * (int(name[-1]) + 1)


def band(x, low=None, high=None, order=2):
    if low:
        x = sosfilt(butter(order, low, "high", fs=RATE, output="sos"), x, axis=0)
    if high:
        x = sosfilt(butter(order, high, "low", fs=RATE, output="sos"), x, axis=0)
    return x


def soft(x, attack=.002, release=.01):
    """Fades both ends to silence, so nothing clicks."""
    x = x.copy()
    a, r = max(1, int(attack * RATE)), max(1, int(release * RATE))
    x[:a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    x[-r:] *= np.cos(np.linspace(0, np.pi / 2, r)) ** 2
    return x


def modes(length, parts):
    """A struck body: (frequency, seconds to fall by 60 dB, gain) for each way it rings."""
    t = seconds(length)
    return sum(g * np.sin(2 * np.pi * f * t) * np.exp(-6.9 * t / d) for f, d, g in parts)


def sweep(length, start, end, curve=1.0, fall=5.0):
    """A sine gliding from one pitch to another, dying away."""
    t = seconds(length)
    f = start * (end / start) ** ((t / length) ** curve)
    return np.sin(2 * np.pi * np.cumsum(f) / RATE) * np.exp(-fall * t / length)


def noise(length, rng, low, high, fall):
    t = seconds(length)
    return band(rng.standard_normal(len(t)), low, high) * np.exp(-6.9 * t / fall)


def marimba(f, length=.9, hard=.5):
    """A rosewood bar over its tube: the fourth harmonic and a high tap die first."""
    low = min(1.6, 260 / f + .35)
    return soft(modes(length, [(f, low, 1), (f * 3.93, low * .28, .22 * hard), (f * 9.2, .05, .10 * hard)]), .0015, .04)


def bell(f, length=1.2, gain=1.0):
    """A small glockenspiel bar."""
    return soft(gain * modes(length, [(f, 1.3, 1), (f * 2.76, .5, .22), (f * 5.4, .16, .08)]), .001, .08)


def pluck(f, length, rng, bright=.5, ring=.996):
    """A nylon string (Karplus-Strong), as on a ukulele."""
    n, wait = int(length * RATE), RATE / f - .5  # The averaging below holds the wave back half a sample.
    size = int(wait)
    part = wait - size
    taps = ring * np.convolve((1 - part, part), (.5, .5))
    burst = band(rng.uniform(-1, 1, size * 3 + 6), None, 1200 + 5200 * bright)[-size - 2:]
    out = np.zeros(n + size + 2)
    out[:size + 2] = burst - burst.mean()
    for i in range(size + 2, n, size):  # A block at a time: each depends only on the one before.
        k = np.arange(i, min(i + size, n))
        out[k] = taps[0] * out[k - size] + taps[1] * out[k - size - 1] + taps[2] * out[k - size - 2]
    return soft(out[:n], .001, .05)


def warm(f, length, attack=.35, release=.5):
    """A soft pad voice: three strings, slightly apart."""
    t = seconds(length)
    x = sum(np.sin(2 * np.pi * f * d * t + p) + .28 * np.sin(4 * np.pi * f * d * t + p) + .08 * np.sin(6 * np.pi * f * d * t)
            for d, p in ((1, 0), (1.0035, 1.7), (.9968, 4.1)))
    return soft(x / 4, attack, release)


def bass(f, length):
    """A plucked double bass, with enough overtones for a phone's speaker."""
    t = seconds(length)
    x = sum(g * np.sin(2 * np.pi * f * k * t) * np.exp(-t * (1.8 + .9 * k)) for k, g in ((1, 1), (2, .55), (3, .3), (4, .14), (5, .06)))
    return soft(x, .006, .06)


def room(x, rng, length=.9, wet=.2, high=5500):
    """A small wooden room, in stereo for a stereo sound."""
    t = seconds(length)
    wide = x if x.ndim == 2 else x[:, None]
    out = np.zeros((len(wide) + len(t) - 1, wide.shape[1]))
    for c in range(wide.shape[1]):
        tail = band(rng.standard_normal(len(t)), 250, high) * np.exp(-6.9 * t / length)
        tail[:int(.008 * RATE)] = 0
        out[:, c] = fftconvolve(wide[:, c], tail / np.sqrt((tail ** 2).sum())) * wet
    out[:len(wide)] += wide
    return out if x.ndim == 2 else out[:, 0]


def put(track, x, at, gain=1.0):
    """Adds a sound to a track at a time, in seconds; the track grows as needed only when it is a list's array."""
    i = int(round(at * RATE))
    n = min(len(x), len(track) - i)
    track[i:i + n] += gain * x[:n]


def mix(length, *parts):
    """(sound, start, gain) each, on one track."""
    out = np.zeros(int(length * RATE))
    for x, at, gain in parts:
        put(out, x, at, gain)
    return out
