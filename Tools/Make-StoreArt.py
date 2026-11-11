"""Generates the app icon layers and Play Store graphics for Tilt Maze.

Usage: python Tools/Make-StoreArt.py
Outputs:
  Assets/Art/Icons/*.png          Unity adaptive icon layers + splash logo
  Docs/store/icon-512.png         Play Store app icon (512x512, 32-bit PNG)
  Docs/store/feature-graphic.png  Play Store feature graphic (1024x500)
"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
ICONS = ROOT / "Assets" / "Art" / "Icons"
STORE = ROOT / "Docs" / "store"

NAVY_TOP = (14, 24, 42)
NAVY_BOTTOM = (28, 52, 86)
WALL = (32, 170, 186)
BALL = (255, 178, 56)
GOAL = (61, 220, 132)

# Mini maze on a 5x5 cell grid: wall segments in grid units.
WALLS = [
    ((0, 0), (5, 0)), ((5, 0), (5, 5)), ((5, 5), (0, 5)), ((0, 5), (0, 0)),
    ((1, 1), (1, 4)), ((1, 1), (3, 1)), ((2, 2), (4, 2)), ((4, 1), (4, 2)),
    ((2, 3), (2, 5)), ((3, 3), (5, 3)), ((3, 4), (4, 4)),
]


def gradient(size):
    w, h = size
    img = Image.new("RGBA", size)
    draw = ImageDraw.Draw(img)
    for y in range(h):
        t = y / max(1, h - 1)
        color = tuple(round(a + (b - a) * t) for a, b in zip(NAVY_TOP, NAVY_BOTTOM))
        draw.line([(0, y), (w, y)], fill=color + (255,))
    return img


def draw_maze(img, left, top, span):
    """Draws the maze, ball and goal inside a square of side `span`."""
    draw = ImageDraw.Draw(img)
    cell = span / 5
    thick = max(2, round(cell * 0.22))
    point = lambda g: (left + g[0] * cell, top + g[1] * cell)
    for a, b in WALLS:
        draw.line([point(a), point(b)], fill=WALL + (255,), width=thick)
        for p in (a, b):
            x, y = point(p)
            r = thick / 2
            draw.ellipse([x - r, y - r, x + r, y + r], fill=WALL + (255,))
    centre = lambda cx, cy: (left + (cx + 0.5) * cell, top + (cy + 0.5) * cell)
    gx, gy = centre(4, 4)
    gr = cell * 0.32
    draw.ellipse([gx - gr, gy - gr, gx + gr, gy + gr], fill=GOAL + (255,))
    bx, by = centre(0, 0)
    br = cell * 0.30
    draw.ellipse([bx - br, by - br, bx + br, by + br], fill=BALL + (255,))
    hr = br * 0.35
    draw.ellipse([bx - br * 0.45 - hr, by - br * 0.45 - hr, bx - br * 0.45 + hr, by - br * 0.45 + hr],
                 fill=(255, 236, 190, 255))


def font(size):
    for name in ("segoeuib.ttf", "arialbd.ttf"):
        try:
            return ImageFont.truetype(str(Path("C:/Windows/Fonts") / name), size)
        except OSError:
            continue
    return ImageFont.load_default()


def main():
    ICONS.mkdir(parents=True, exist_ok=True)
    STORE.mkdir(parents=True, exist_ok=True)
    size = 1024

    # Adaptive icon: background fills the whole layer, foreground stays in the
    # central 66% safe zone so launcher masks never cut the maze.
    background = gradient((size, size))
    background.save(ICONS / "icon_background.png")
    foreground = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw_maze(foreground, size * 0.27, size * 0.27, size * 0.46)
    foreground.save(ICONS / "icon_foreground.png")

    legacy = gradient((size, size))
    draw_maze(legacy, size * 0.16, size * 0.16, size * 0.68)
    legacy.save(ICONS / "icon_legacy.png")

    # Play Store icon: full square, Play applies its own rounded mask.
    store_icon = gradient((size, size))
    draw_maze(store_icon, size * 0.17, size * 0.17, size * 0.66)
    store_icon.resize((512, 512), Image.LANCZOS).save(STORE / "icon-512.png")

    feature = gradient((1024, 500)).convert("RGBA")
    draw_maze(feature, 640, 80, 340)
    draw = ImageDraw.Draw(feature)
    draw.text((70, 150), "Tilt Maze", font=font(104), fill=(255, 255, 255, 255))
    draw.text((76, 280), "Eğ ve Bul", font=font(56), fill=WALL + (255,))
    feature.convert("RGB").save(STORE / "feature-graphic.png")
    print("Icons written to", ICONS)
    print("Store art written to", STORE)


if __name__ == "__main__":
    main()
