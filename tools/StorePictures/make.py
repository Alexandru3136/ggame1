"""make.py <work folder> <out> [language …]: the store pictures, from the captures of capture.sh and the faces of
Faces: each capture under a short caption, the feature graphic and the icons. KINDS="ipad" makes one shape only,
PLAY=2 or DOG=4 takes another of a scene's four captures. Needs Pillow."""
import os
import sys

from PIL import Image, ImageDraw, ImageFont, ImageFilter

WORK, OUT = sys.argv[1:3]
CAPS, RAW = WORK + "/captures", WORK + "/faces"
FONTS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../Assets/Resources/Fonts")
LANGS = sys.argv[3:] or ["en", "ro", "es", "pt", "de", "fr"]
FONT = FONTS + "/Baloo2-ExtraBold.ttf"
SIZES = {"play": (1080, 1920), "iphone": (1320, 2868), "ipad": (2064, 2752)}
FOLDER = {"play": "google-play", "iphone": "app-store-iphone", "ipad": "app-store-ipad"}
# scene: (capture, top color, bottom color, captions)
SCENES = [
    ("play", "#ff9d3c", "#f2622e", dict(
        en="Every cat has its basket", ro="Fiecare pisică are coșul ei", es="Cada gato tiene su cesta",
        pt="Cada gato tem a sua cesta", de="Jede Katze hat ihren Korb", fr="Chaque chat a son panier")),
    ("dog", "#2fc98a", "#12886b", dict(
        en="More than 20 twists on the way", ro="Peste 20 de surprize pe drum", es="Más de 20 sorpresas en el camino",
        pt="Mais de 20 surpresas no caminho", de="Über 20 Überraschungen unterwegs", fr="Plus de 20 surprises en chemin")),
    ("cats", "#ff7ab8", "#d2368a", dict(
        en="Collect 24 cat breeds", ro="Adună 24 de rase de pisici", es="Colecciona 24 razas de gatos",
        pt="Colecione 24 raças de gatos", de="Sammle 24 Katzenrassen", fr="Collectionne 24 races de chats")),
    ("wear", "#a77bff", "#6a3fd6", dict(
        en="Dress up your cats", ro="Îmbracă-ți pisicile", es="Viste a tus gatos",
        pt="Vista os seus gatos", de="Zieh deine Katzen an", fr="Habille tes chats")),
    ("road", "#ffb52e", "#e8801a", dict(
        en="From the Kitchen to the Moon", ro="De la Bucătărie până pe Lună", es="De la cocina a la Luna",
        pt="Da cozinha até a Lua", de="Von der Küche bis zum Mond", fr="De la cuisine jusqu'à la Lune")),
    ("missions", "#35bdf2", "#1c74d4", dict(
        en="Missions for every day", ro="Misiuni pentru fiecare zi", es="Misiones para cada día",
        pt="Missões para cada dia", de="Missionen für jeden Tag", fr="Des missions pour chaque jour")),
]
INK = "#2a1a5e"


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))


def gradient(w, h, top, bottom):
    a, b = rgb(top), rgb(bottom)
    strip = Image.new("RGB", (1, h))
    for y in range(h): strip.putpixel((0, y), tuple(round(a[i] + (b[i] - a[i]) * y / (h - 1)) for i in range(3)))
    return strip.resize((w, h))


def rounded(size, radius):
    m = Image.new("L", (size[0] * 2, size[1] * 2), 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, size[0] * 2 - 1, size[1] * 2 - 1), radius * 2, fill=255)
    return m.resize(size, Image.LANCZOS)


def lines(text, font, width):
    """One line if it fits, else the two most even lines."""
    if font.getlength(text) <= width: return [text]
    words = text.split(" ")
    return min(([" ".join(words[:i]), " ".join(words[i:])] for i in range(1, len(words))),
               key=lambda p: max(font.getlength(x) for x in p))


def caption(im, text, box_h, size):
    w, d = im.width, ImageDraw.Draw(im)
    while True:
        font = ImageFont.truetype(FONT, size)
        rows = lines(text, font, w * .88)
        if len(rows) <= 2 and max(font.getlength(r) for r in rows) <= w * .9: break
        size -= 2
    step = size * .98
    y = box_h / 2 - step * (len(rows) - 1) / 2
    for r in rows:
        d.text((w / 2, y + size * .05), r, font=font, anchor="mm", fill=INK, stroke_width=round(size * .07), stroke_fill=INK)
        d.text((w / 2, y), r, font=font, anchor="mm", fill="white", stroke_width=round(size * .07), stroke_fill=INK)
        d.text((w / 2, y), r, font=font, anchor="mm", fill="white")
        y += step


def shadowed(im, card, pos, radius, border):
    w, h = card.size
    s = Image.new("L", im.size, 0)
    s.paste(120, (pos[0] - border, pos[1] + border * 2, pos[0] + w + border, pos[1] + h + border * 3))
    im.paste((30, 15, 70), (0, 0), s.filter(ImageFilter.GaussianBlur(border * 2.5)))
    im.paste("white", (pos[0] - border, pos[1] - border), rounded((w + 2 * border, h + 2 * border), radius + border))
    im.paste(card, pos, rounded(card.size, radius))


def screenshot(kind, lang, n, scene):
    name, top, bottom, texts = scene
    w, h = SIZES[kind]
    im = gradient(w, h, top, bottom)
    shot = CAPS + f"/{kind}_{lang}_{name}" + (os.environ.get(name.upper(), "3") if name in ("play", "dog") else "") + ".png"
    game = Image.open(shot).convert("RGB")
    assert game.size == (w, h), shot
    band = round(h * (.17 if kind == "iphone" else .175))
    border, room = round(w * .011), h - band - round(h * .025)
    game = game.resize((round(w * room / h), room), Image.LANCZOS)
    shadowed(im, game, ((w - game.width) // 2, band), round(w * .045), border)
    caption(im, texts[lang], band, round(w * (.098 if kind != "ipad" else .075)))
    folder = f"{OUT}/{lang}/{FOLDER[kind]}"
    os.makedirs(folder, exist_ok=True)
    im.save(f"{folder}/{n}-{name}.png", optimize=True)


def face(name, size):
    data = open(f"{RAW}/{name}.rgba", "rb").read()
    side = round((len(data) / 4) ** .5)
    im = Image.frombytes("RGBA", (side, side), data)
    return im if size == side else im.resize((size, size), Image.LANCZOS)


def icons():
    im = gradient(1024, 1024, "#5a84ff", "#3c62ea")
    f = face("icon", 737)
    im.paste(f, (143, 143), f)
    im.save(f"{OUT}/icon-app-store-1024.png", optimize=True)
    im.resize((512, 512), Image.LANCZOS).convert("RGBA").save(f"{OUT}/icon-google-play-512.png", optimize=True)


def feature():
    k = 2
    w, h = 1024 * k, 500 * k
    im = gradient(w, h, "#5aa0ff", "#5b35c9")
    d = ImageDraw.Draw(im)
    # The belt along the bottom, its cats riding it.
    d.rounded_rectangle((-80 * k, 330 * k, w + 80 * k, 452 * k), 61 * k, fill="#2d2f52", outline="#5c638f", width=6 * k)
    names = ["ragdoll", "ginger", "white", "calico", "tuxedo", "maneki", "siamese", "black"]
    r, gap = 100 * k, 128 * k
    colors = {"ragdoll": "#8a4be0", "ginger": "#e23a3a", "white": "#39c79f", "calico": "#e23a3a", "tuxedo": "#4fa8f5",
              "maneki": "#f2d22e", "siamese": "#4fa8f5", "black": "#39c79f"}
    for i, n in enumerate(names):
        cx, cy = 64 * k + i * gap, 391 * k
        d.ellipse((cx - r / 2 - 5 * k, cy - r / 2 - 5 * k, cx + r / 2 + 5 * k, cy + r / 2 + 5 * k), fill=colors[n])
        f = face(n, r)
        im.paste(f, (round(cx - r / 2), round(cy - r / 2)), f)
    font = ImageFont.truetype(FONT, 176 * k)
    for dy, fill, sw in ((8, INK, 9), (0, INK, 9), (0, "white", 0)):
        d.text((w / 2, (178 + dy) * k), "Purrloop", font=font, anchor="mm", fill=fill, stroke_width=sw * k, stroke_fill=INK)
    im.resize((1024, 500), Image.LANCZOS).save(f"{OUT}/feature-graphic-1024x500.png", optimize=True)


os.makedirs(OUT, exist_ok=True)
icons()
feature()
for lang in LANGS:
    for kind in os.environ.get("KINDS", "play iphone ipad").split():
        for n, scene in enumerate(SCENES, 1): screenshot(kind, lang, n, scene)
