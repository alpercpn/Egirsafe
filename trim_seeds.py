"""
Strip the gray opaque background from the seed PNGs.

Strategy:
 1. Convert to RGBA. Mark every pixel that looks like the gray studio
    background (low saturation + medium brightness) as transparent.
 2. Find the largest 4-connected non-transparent region (= the badge).
    Wipe everything else so faint halo pixels do not survive.
 3. Crop to the alpha bounding box.
"""

from pathlib import Path
import numpy as np
from PIL import Image
from scipy.ndimage import label

ROOT = Path(r"C:/Users/alper/Source/Repos/Egirsafe/Egirsafe/Resources/Images")
NAMES = [
    "tohum.png",
    "catlamis_tohum.png",
    "filiz.png",
    "fidan.png",
    "kucuk_agac.png",
    "gelismis_agac.png",
]


def is_background(rgb: np.ndarray) -> np.ndarray:
    r = rgb[..., 0].astype(int)
    g = rgb[..., 1].astype(int)
    b = rgb[..., 2].astype(int)
    mx = np.maximum(np.maximum(r, g), b)
    mn = np.minimum(np.minimum(r, g), b)
    sat = mx - mn  # 0..255 (low = gray)
    # Gray-ish: saturation low; covers light gray, medium gray, dark gray halo
    return sat <= 22


for name in NAMES:
    p = ROOT / name
    img = Image.open(p).convert("RGBA")
    arr = np.array(img)

    bg = is_background(arr[..., :3])
    arr[bg, 3] = 0  # transparan yap

    # En büyük bağlı non-transparent bölgeyi bul
    mask = arr[..., 3] > 0
    lbl, n = label(mask)
    if n > 0:
        sizes = np.bincount(lbl.ravel())
        sizes[0] = 0  # background
        largest = sizes.argmax()
        keep = lbl == largest
        arr[..., 3] = np.where(keep, arr[..., 3], 0)

    out = Image.fromarray(arr, "RGBA")
    bbox = out.split()[-1].getbbox()
    if bbox:
        out = out.crop(bbox)
    out.save(p, optimize=True)
    print(f"{name}: -> {out.size}")
