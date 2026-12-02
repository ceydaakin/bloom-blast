#!/usr/bin/env python3
"""Download the Kenney CC0 packs this game uses and copy only the files it needs into Assets/Art.

Kenney's download button asks https://kenney.nl/download-link/<data-download-id> for a fresh signed
URL (see initiateDownload() on any asset page); this script reads that id from the page and does the same.

Usage: python3 tools/fetch_assets.py            # downloads into .cache/kenney, copies into Assets/Art
       python3 tools/fetch_assets.py --list     # prints every file in each pack, to pick new ones
"""
import argparse
from html.parser import HTMLParser
import http.cookiejar
import json
import shutil
import sys
import urllib.request
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CACHE = ROOT / ".cache" / "kenney"
ART = ROOT / "Assets" / "Art"
USER_AGENT = "blast-puzzle-asset-fetch"

# pack slug -> {path inside the zip: path under Assets/Art}
# Each cube colour gets its own shape too, so colour-blind players can tell them apart.
PACKS = {
    "puzzle-pack-2": {
        "PNG/Tiles red/tileRed_36.png": "Tiles/red.png",          # heart
        "PNG/Tiles green/tileGreen_47.png": "Tiles/green.png",    # circle
        "PNG/Tiles blue/tileBlue_28.png": "Tiles/blue.png",       # diamond
        "PNG/Tiles yellow/tileYellow_33.png": "Tiles/yellow.png", # star
        "PNG/Tiles pink/tilePink_26.png": "Tiles/rocket.png",     # long bar, rotated for vertical
        "PNG/Tiles orange/tileOrange_36.png": "Tiles/crate.png",
        "PNG/Back tiles/BackTile_05.png": "Tiles/cell.png",       # bevelled grey square, tinted dark in the view
    },
    "particle-pack": {
        "PNG (Transparent)/star_01.png": "Particles/star.png",
        "PNG (Transparent)/spark_01.png": "Particles/spark.png",
        "PNG (Transparent)/smoke_01.png": "Particles/smoke.png",
    },
    "background-elements-redux": {
        "PNG/Default/cloud1.png": "World/cloud1.png",
        "PNG/Default/cloud3.png": "World/cloud2.png",
        "PNG/Default/fence.png": "World/fence.png",               # garden task: fix the fence
    },
    "foliage-pack": {
        "PNG/Default size/foliagePack_053.png": "Tiles/stone.png",          # boulder obstacle
        "PNG/Default size/foliagePack_001.png": "World/flower_blue.png",
        "PNG/Default size/foliagePack_003.png": "World/flower_purple.png",
        "PNG/Default size/foliagePack_062.png": "World/flower_red.png",
        "PNG/Default size/foliagePack_024.png": "World/tree_bare.png",      # patch before it is cleared
        "PNG/Default size/foliagePack_041.png": "World/tree_bloom.png",     # patch after it is cleared
        "PNG/Default size/foliagePack_049.png": "World/bush.png",
    },
    # Panels, buttons, icons and the star are drawn by tools/make_ui.py from the design tokens.
    "interface-sounds": {
        "Audio/drop_002.ogg": "Audio/pop.ogg",
        "Audio/glass_002.ogg": "Audio/rocket.ogg",
        "Audio/pluck_001.ogg": "Audio/crate.ogg",
        "Audio/error_004.ogg": "Audio/invalid.ogg",
        "Audio/confirmation_002.ogg": "Audio/win.ogg",
        "Audio/error_008.ogg": "Audio/lose.ogg",
    },
}


# The download-link endpoint answers 403 unless the request carries the asset page's session
# cookie and that page as Referer, the same as the browser's fetch(..., credentials: 'same-origin').
OPENER = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))


def http_get(url: str, referer: str = "") -> bytes:
    headers = {"User-Agent": USER_AGENT}
    if referer:
        headers["Referer"] = referer
    with OPENER.open(urllib.request.Request(url, headers=headers), timeout=120) as resp:
        return resp.read()


class DownloadIdFinder(HTMLParser):
    """Finds the data-download-id attribute on the asset page's download link."""

    def __init__(self) -> None:
        super().__init__()
        self.download_id = None

    def handle_starttag(self, tag, attrs):
        for name, value in attrs:
            if name == "data-download-id" and value and self.download_id is None:
                self.download_id = value


def download(slug: str) -> Path:
    zip_path = CACHE / f"{slug}.zip"
    if zip_path.exists():
        return zip_path
    page = f"https://kenney.nl/assets/{slug}"
    finder = DownloadIdFinder()
    finder.feed(http_get(page).decode("utf-8", "replace"))  # also sets the session cookie
    if not finder.download_id:
        sys.exit(f"{slug}: no data-download-id on {page}")
    link_id = finder.download_id
    data = json.loads(http_get(f"https://kenney.nl/download-link/{link_id}", referer=page))
    if not data.get("url"):
        sys.exit(f"{slug}: Kenney returned no download url: {data}")
    CACHE.mkdir(parents=True, exist_ok=True)
    zip_path.write_bytes(http_get(data["url"]))
    return zip_path


# Google Fonts (SIL Open Font License). Fredoka draws the logo and app icon; the in-game UI uses the
# design system's faces: DM Sans (text), Young Serif (titles and numbers), DM Mono (small caps labels).
# Variable fonts are pinned to static instances, because Unity's Text renders a variable font's
# default instance only.
GOOGLE_FONTS = "https://raw.githubusercontent.com/google/fonts/main/ofl/"

# family folder -> (file in the repo, {static output name: axis values}, licence name)
FONTS = {
    "fredoka": ("Fredoka[wdth,wght].ttf", {"Fredoka-Bold.ttf": {"wght": 700, "wdth": 100}}, "Fredoka-OFL.txt"),
    "dmsans": ("DMSans[opsz,wght].ttf", {
        "DMSans-Regular.ttf": {"wght": 400, "opsz": 14},
        "DMSans-SemiBold.ttf": {"wght": 600, "opsz": 14},
        "DMSans-Bold.ttf": {"wght": 700, "opsz": 14},
    }, "DMSans-OFL.txt"),
    "youngserif": ("YoungSerif-Regular.ttf", {"YoungSerif-Regular.ttf": None}, "YoungSerif-OFL.txt"),
    "dmmono": ("DMMono-Medium.ttf", {"DMMono-Medium.ttf": None}, "DMMono-OFL.txt"),
}


def fetch_fonts() -> None:
    from fontTools.ttLib import TTFont
    from fontTools.varLib.instancer import instantiateVariableFont

    CACHE.mkdir(parents=True, exist_ok=True)
    for family, (source, outputs, licence_name) in FONTS.items():
        cached = CACHE / f"{family}-{source.replace('[', '_').replace(']', '_').replace(',', '_')}"
        if not cached.exists():
            cached.write_bytes(http_get(GOOGLE_FONTS + family + "/" + urllib.request.quote(source)))
        for name, axes in outputs.items():
            out = ART / "UI" / name
            out.parent.mkdir(parents=True, exist_ok=True)
            if out.exists():
                continue   # keep shipped fonts byte-identical; delete one to regenerate it
            if axes is None:
                shutil.copyfile(cached, out)
            else:
                instantiateVariableFont(TTFont(str(cached)), axes).save(str(out))
        licence = ART / "Licenses" / licence_name
        licence.parent.mkdir(parents=True, exist_ok=True)
        licence.write_bytes(http_get(GOOGLE_FONTS + family + "/OFL.txt"))
        print(f"{family}: {', '.join(outputs)} written")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--list", action="store_true")
    args = parser.parse_args()

    for slug, files in PACKS.items():
        with zipfile.ZipFile(download(slug)) as pack:
            names = pack.namelist()
            if args.list:
                print(f"== {slug} ({len(names)} files)")
                print("\n".join(names))
                continue
            licence = next((n for n in names if n.lower().endswith("license.txt")), None)
            wanted = dict(files)
            if licence:
                wanted[licence] = f"Licenses/{slug}-License.txt"
            for src, dst in wanted.items():
                if src not in names:
                    sys.exit(f"{slug}: {src} not in pack (run with --list)")
                out = ART / dst
                out.parent.mkdir(parents=True, exist_ok=True)
                with pack.open(src) as fin, open(out, "wb") as fout:
                    shutil.copyfileobj(fin, fout)
            print(f"{slug}: copied {len(wanted)} files")
    if not args.list:
        fetch_fonts()


if __name__ == "__main__":
    main()
