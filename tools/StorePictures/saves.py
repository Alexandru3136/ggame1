"""saves.py <folder>: the saves the store pictures are taken from, one per language and level."""
import datetime
import json
import os
import sys

LANGS = ("en", "ro", "es", "pt", "de", "fr")
# Every lesson counts as seen, so no card covers the board.
LESSONS = """add_slots belt_puppy blinking_basket booster_add_slots booster_magnet booster_shuffle capsules
chained_basket chameleon_crate clock_crate collection color_basket covered_basket crate_pile double_basket first_tap
frozen_crate full_belt fuse_crate glass_crate hidden_crate impatient_basket key_crate layered_crate linked_basket
locked_crate magnet masked_cats missions mixed_basket moving_basket portal_crate rainbow_basket road screen_capsules
screen_collection screen_missions screen_road screen_store shuffle sleepy_crate store tied_crates turn_crate twin_crates
two_color_crate""".split()
OWNED = """ginger british black white chocolate silver cream persian tuxedo siamese bengal mainecoon sphynx calico
scottish ragdoll tortie maneki galaxy""".split()


def save(lang, level, day):
    monday = day - datetime.timedelta(days=day.weekday())
    return {
        "version": 1, "level": level, "coins": 2450, "yarn": 6, "sound": False, "haptics": False, "no_ads": True,
        "tutorials": LESSONS, "analytics_consent": False, "starter_bought": True, "language": lang,
        "daily_day": day.isoformat(), "daily_week_day": 1, "reminders_asked": True, "chapter_prizes": 99, "owned": OWNED,
        "equipped": {"red": "calico", "blue": "tuxedo", "green": "white", "yellow": "maneki", "purple": "ragdoll"},
        "accessories": ["bow", "flower", "glasses", "bow_tie", "party_hat", "crown", "bell"],
        "accessory_on": {"red": "bow", "blue": "party_hat", "green": "crown", "yellow": "flower", "purple": "glasses"},
        "paw_week": {"week": monday.isoformat(), "paws": 3, "taken": 0},
        "missions": {"day": day.isoformat(), "gates": 3, "progress": [20, 15, 1], "claimed": [False] * 3, "bonus": False},
    }


if __name__ == "__main__":
    os.makedirs(sys.argv[1], exist_ok=True)
    for language in LANGS:
        for number in (212, 452):
            with open(f"{sys.argv[1]}/{language}_{number}.json", "w", encoding="utf-8") as out:
                json.dump(save(language, number, datetime.date.today()), out)
