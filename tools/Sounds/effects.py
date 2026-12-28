"""The effects, one list of clips per cue. Wood, marimba and small bells, all tuned to C major like the tune."""
import numpy as np
from synth import *

PENTATONIC = (0, 2, 4, 7, 9)


def click(rng, k):
    """A glass ball settling into its place on the belt."""
    f = (1720, 1880, 1610, 1990, 1800)[k]
    x = modes(.09, [(f, .05, 1), (f * 2.41, .028, .4), (f * 3.9, .014, .16), (f * .43, .04, .5)])
    return soft(x + .22 * noise(.09, rng, 1500, 7000, .012), .0008, .02)


def knock(rng, k):
    """A ball against the wooden funnel."""
    f = (395, 440, 365, 470, 415)[k]
    x = modes(.13, [(f, .085, 1), (f * 2.32, .05, .55), (f * 4.1, .025, .28), (f * 6.3, .012, .12)])
    return soft(x + .2 * noise(.13, rng, 600, 4000, .02), .001, .03)


def crate(rng, k):
    """A crate popping open: a cork, wood and a breath of air."""
    up = (1, 1.09, .93)[k]
    return soft(mix(.3, (sweep(.085, 260 * up, 860 * up, .7, 3.2), 0, .8),
                    (modes(.2, [(230 * up, .13, .8), (520 * up, .1, .9), (1130 * up, .05, .4)]), .004, .7),
                    (noise(.25, rng, 700, 5200, .12), .01, .12)), .0015, .06)


def drop(rng, k):
    """A cat plopping into its basket: a bubble rising to a note of the scale."""
    f = hz((79, 81, 84, 86)[k])
    return soft(mix(.2, (sweep(.13, f * .5, f, .55, 4.2), 0, 1), (modes(.12, [(f * .5, .07, .6)]), 0, .4),
                    (noise(.05, rng, 900, 5000, .015), 0, .1)), .002, .04)


def lid(rng, k):
    """A full basket closing: two wooden claps and a small bright third."""
    clap = modes(.12, [(640, .06, 1), (1490, .035, .5), (2700, .015, .25)]) + .25 * noise(.12, rng, 900, 6000, .015)
    third = ((88, 91), (84, 88))[k]
    return soft(room(mix(.75, (clap, 0, .55), (clap, .07, .7), (bell(hz(third[0]), .6), .08, .3), (bell(hz(third[1]), .6), .13, .3)),
                     rng, .35, .12), .001, .1)


def combo(rng, k):
    """One note of the scale each, two octaves of it: wood below, a bell an octave up."""
    f = hz(72 + k // 5 * 12 + PENTATONIC[k % 5])
    high = min(1, (700 / f) ** 1.3)  # The bell steps back as the wood climbs, so a long combo is not shrill.
    x = mix(.95, (marimba(f, .8, .9), 0, 1), (bell(f, .9), 0, .35), (bell(f * 2, .7), .004, .16 * high), (bell(f * 1.498, .7), .05, .14 * high))
    return soft(room(x, rng, .5, .16), .001, .15)


def win(rng, k):
    """The level is won: a run up the chord, then the whole chord with sparkles over it."""
    parts = [(marimba(hz(n), .9, .9), i * .095, .75) for i, n in enumerate((67, 72, 76, 79))]
    parts += [(bell(hz(n + 12), .8), i * .095, .2) for i, n in enumerate((67, 72, 76, 79))]
    top = .095 * 4 + .06
    parts += [(marimba(hz(n), 1.6, .8), top + i * .012, .6) for i, n in enumerate((60, 67, 72, 76, 84))]
    parts += [(warm(hz(n), 1.7, .05, 1.0), top, .22) for n in (60, 64, 67, 72)]
    parts += [(bell(hz(n), 1.2), top + .10 + i * .075, .16) for i, n in enumerate((84, 88, 91, 96, 100))]
    return soft(room(mix(2.5, *parts), rng, .9, .2), .001, .4)


def lose(rng, k):
    """The belt is stuck: a small sigh down, gentle, for a player who will try again."""
    parts = [(marimba(hz(n), 1.1, .4), i * .19, .8) for i, n in enumerate((76, 74, 71))]
    parts += [(marimba(hz(69), 1.4, .4), .60, .8), (marimba(hz(60), 1.4, .3), .60, .5), (warm(hz(57), 1.3, .12, .8), .58, .3),
              (warm(hz(65), 1.3, .12, .8), .58, .22)]
    return soft(room(mix(2.0, *parts), rng, .8, .18), .001, .4)


def crack(rng, k):
    """Ice or glass breaking: a snap, then splinters."""
    x = mix(.55, (noise(.08, rng, 1800, 8500, .035), 0, .75), (modes(.1, [(1150, .05, .6), (2350, .04, .5)]), 0, .6))
    for _ in range(11):
        f = rng.uniform(2600, 6200)
        put(x, modes(.14, [(f, .11, 1), (f * 1.52, .05, .4)]), rng.uniform(.015, .3) ** 1.15, rng.uniform(.08, .24))
    return soft(x, .0008, .12)


def button(rng, k):
    """A soft tap on a button."""
    return soft(mix(.09, (sweep(.06, 620, 930, .6, 4), 0, .8), (noise(.03, rng, 1500, 6000, .008), 0, .14)), .0015, .02)


def nope(rng, k):
    """No: two dull knocks, the second lower."""
    a, b = (modes(.13, [(f, .1, 1), (f * 2.1, .05, .5), (f * 3.4, .03, .25)]) for f in (415, 330))
    return soft(mix(.3, (a, 0, .8), (b, .11, .9)), .002, .05)


def booster(rng, k):
    """A booster at work: a rush of air and a run of bells."""
    t = seconds(.5)
    air = band(rng.standard_normal(len(t)), 500, 3800) * np.sin(np.pi * (t / .5) ** .7) ** 2
    parts = [(air, 0, .22)] + [(bell(hz(n), .7), .10 + i * .055, .3) for i, n in enumerate((72, 76, 79, 84, 88, 91))]
    return soft(room(mix(1.1, *parts), rng, .5, .16), .004, .2)


def reward(rng, k):
    """A gift, a prize, a purchase: coins and a bright chord."""
    parts = [(bell(hz(n), .9), at, g) for n, at, g in ((79, 0, .5), (84, .07, .5), (88, .14, .5), (91, .21, .4), (96, .30, .45), (88, .30, .25))]
    coins = [(modes(.12, [(f, .1, 1), (f * 1.51, .06, .6)]), at, .10) for f, at in ((3520, .02), (4186, .11), (3951, .19), (4699, .31))]
    return soft(room(mix(1.4, *parts, *coins), rng, .6, .18), .001, .3)


def unlock(rng, k):
    """A padlock, a chain or a lock giving way: metal, then two notes up."""
    metal = modes(.12, [(1240, .06, 1), (2890, .045, .6), (4370, .03, .3)]) + .2 * noise(.12, rng, 2000, 7000, .01)
    return soft(room(mix(.75, (metal, 0, .5), (metal, .065, .35), (bell(hz(79), .55), .10, .4), (bell(hz(84), .6), .18, .45)),
                     rng, .4, .14), .0008, .15)


def beat(rng, k):
    """The belt is full: a heartbeat, with overtones a phone's speaker can play."""
    def thump(f):
        return mix(.2, (sweep(.17, f * 1.5, f, .4, 5), 0, 1), (sweep(.14, f * 6, f * 4, .4, 4), 0, .75))
    return soft(mix(.42, (thump(98), 0, 1), (thump(88), .17, .7)), .003, .05)


def plank(rng, k):
    """A plank struck off a wooden crate, just after the crate beside it pops: a thick knock, a nail's squeak, a clatter."""
    up = (1, 1.12, .9)[k]
    hit = modes(.2, [(205 * up, .15, 1), (455 * up, .1, .9), (930 * up, .05, .5), (1720 * up, .025, .3)]) + .35 * noise(.2, rng, 500, 4200, .03)
    clack = modes(.1, [(610 * up, .07, 1), (1380 * up, .04, .5)])
    return soft(mix(.5, (hit, .1, 1), (sweep(.06, 900 * up, 1500 * up, 1, 5), .1, .12), (clack, .24, .35), (clack, .31, .2)), .001, .08)


def wood(rng, k):
    """A wooden crate in pieces: a deep crunch of many fibres, then boards falling."""
    up = (1, .92)[k]
    x = mix(.95, (modes(.3, [(150 * up, .22, 1), (310 * up, .18, .9), (640 * up, .09, .5)]), .1, 1), (noise(.25, rng, 300, 3800, .1), .1, .7))
    for _ in range(9):  # Splitting.
        f = rng.uniform(500, 1500)
        put(x, modes(.06, [(f, .035, 1), (f * 2.3, .02, .4)]) + .4 * noise(.06, rng, 800, 5000, .01), .1 + rng.uniform(0, .13), rng.uniform(.2, .45))
    for at in (.33, .42, .49, .6, .68):  # Landing.
        f = rng.uniform(330, 620) * up
        put(x, modes(.12, [(f, .08, 1), (f * 2.3, .045, .5)]), at + rng.uniform(-.015, .015), .42 * (1.05 - at))
    return soft(room(x, rng, .3, .1), .001, .15)


def sack(rng, k):
    """A sack untied: a ribbon's quick slip, a swish of cloth, and a small rising surprise."""
    cloth = band(rng.standard_normal(int(.24 * RATE)), 700, 5200) * np.sin(np.pi * np.linspace(0, 1, int(.24 * RATE)) ** .6) ** 2
    notes = ((79, 84), (76, 84))[k]
    return soft(mix(.5, (sweep(.1, 420, 1050, .8, 3), 0, .4), (cloth, .01, .3), (sweep(.12, 170, 260, .6, 4), .05, .7),
                    (marimba(hz(notes[0]), .3, .6), .1, .4), (marimba(hz(notes[1]), .34, .6), .16, .45)), .002, .08)


def gate(rng, k):
    """Balls doubling under the x2 gate: each note of a quick run has its double, a moment later and an octave up."""
    parts = []
    for i, n in enumerate((72, 76, 79)):
        parts += [(marimba(hz(n), .5, .8), i * .085, .6), (bell(hz(n + 12), .5), i * .085 + .04, .28)]
    return soft(room(mix(.8, *parts), rng, .4, .14), .001, .15)


# Cue: (its maker, how many clips, loudest sample). Frequent ones are quiet; the peaks set the balance.
CUES = {
    "Click": (click, 5, .30), "Knock": (knock, 5, .48), "CrateOpen": (crate, 3, .46), "Drop": (drop, 4, .28),
    "Lid": (lid, 2, .30), "Combo": (combo, 11, .32), "Win": (win, 1, .66), "Lose": (lose, 1, .52),
    "Crack": (crack, 2, .46), "Button": (button, 1, .30), "Nope": (nope, 1, .42), "Booster": (booster, 1, .42),
    "Reward": (reward, 1, .46), "Unlock": (unlock, 1, .38), "Beat": (beat, 1, .50),
    "Plank": (plank, 3, .50), "Wood": (wood, 2, .56), "Sack": (sack, 2, .42), "Gate": (gate, 1, .34),
}
