"""Validate the local skin, APNG timelines and optional installation archive."""
from pathlib import Path
from struct import unpack
import tomllib
import zipfile
import zlib

ROOT = Path(__file__).resolve().parents[1]
SKIN = ROOT / "skin" / "jiqi-night-starlit-v2"


def check_image(name, width, height, fps, ticks):
    data = (SKIN / "assets" / (name + ".png")).read_bytes()
    assert data.startswith(b"\x89PNG\r\n\x1a\n")
    pos, seq, count, duration, declared = 8, 0, 0, 0, 0
    frame_payload = bytearray()
    w, h = width, height
    while pos < len(data):
        length, tag = unpack(">I4s", data[pos:pos + 8])
        end = pos + length + 8
        payload = data[pos + 8:end]
        assert zlib.crc32(tag + payload) == int.from_bytes(data[end:end + 4], "big")
        pos = end + 4
        if tag == b"IHDR":
            assert unpack(">IIBB", payload[:10]) == (width, height, 8, 6)
        if tag == b"acTL":
            declared, loops = unpack(">II", payload)
            assert loops == 0 and 1 < declared <= 1024
            assert width * height * 4 * declared <= 64 * 1024**2
        if tag in (b"fcTL", b"fdAT"):
            assert int.from_bytes(payload[:4], "big") == seq
            seq += 1
        if tag in (b"fcTL", b"IEND") and (count or tag == b"IEND"):
            assert len(zlib.decompress(frame_payload)) == (w * 4 + 1) * h
            frame_payload.clear()
        if tag == b"fcTL":
            _, w, h, x, y, delay, rate, dispose, blend = unpack(">IIIIIHHBB", payload)
            assert w and h and x + w <= width and y + h <= height
            assert delay > 0 and rate == fps and dispose == blend == 0
            duration += delay
            count += 1
        elif tag == b"IDAT":
            frame_payload.extend(payload)
        elif tag == b"fdAT":
            frame_payload.extend(payload[4:])
    assert pos == len(data) and tag == b"IEND"
    assert count == declared and duration == ticks
    print(name, width, height, count, "animation frames")


config = tomllib.loads((SKIN / "skin.toml").read_text(encoding="utf-8-sig"))
assert config["id"] == SKIN.name and config["schema_version"] == 2
window = config["candidate_window"]
images = {item["image"] for item in window["decorations"]}
assert images == {"assets/head.png", "assets/hair.png", "assets/tail.png"}
assert window["border_image"]["source"] == "assets/midnight.png"
check_image("head", 180, 216, 25, 200)
check_image("hair", 372, 216, 25, 200)
check_image("tail", 81, 216, 30, 150)
check_image("midnight", 192, 288, 0, 0)
archive = ROOT / "dist" / (SKIN.name + ".zip")
if archive.exists():
    with zipfile.ZipFile(archive) as package:
        expected = {SKIN.name + "/" + p for p in images | {"skin.toml", "assets/midnight.png"}}
        assert len(package.namelist()) == len(expected) and set(package.namelist()) == expected
        for part in expected:
            assert package.read(part) == (SKIN.parent / part).read_bytes()
    print("Archive verified")
