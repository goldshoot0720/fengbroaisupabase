"""Check every 64-bit ELF load segment in the Reader APK, in addition to zipalign."""
import struct
import sys
import zipfile

PAGE_SIZE = 16 * 1024
REQUIRED = {"arm64-v8a", "x86_64"}


def check_elf(data):
    if data[:6] != b"\x7fELF\x02\x01":
        return "expected a little-endian ELF64 library"
    phoff, = struct.unpack_from("<Q", data, 32)
    entsize, count = struct.unpack_from("<HH", data, 54)
    found_load = False
    for i in range(count):
        kind, _, offset, vaddr, _, _, _, align = struct.unpack_from(
            "<II6Q", data, phoff + i * entsize
        )
        if kind == 1:  # PT_LOAD
            found_load = True
            if align < PAGE_SIZE or align & (align - 1) or (vaddr - offset) % PAGE_SIZE:
                return f"PT_LOAD {i} is not 16 KB compatible (alignment {align})"
    if not found_load:
        return "missing PT_LOAD"


def check_apk(path):
    failures = []
    counts = {}
    with zipfile.ZipFile(path) as apk:
        for entry in apk.infolist():
            name = entry.filename
            if not name.startswith("lib/") or not name.endswith(".so"):
                continue
            abi = name.split("/")[1]
            counts[abi] = counts.get(abi, 0) + 1
            error = check_elf(apk.read(entry))
            if error:
                failures.append(f"{name}: {error}")
        for abi in sorted(REQUIRED):
            skia = f"lib/{abi}/libSkiaSharp.so"
            if skia not in apk.namelist():
                failures.append(f"Missing {skia}")
    if failures:
        raise SystemExit("\n".join(failures))
    print(f"16 KB ELF alignment passed: {counts}")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit("Usage: python3 Tests/check-apk-alignment.py <file.apk>")
    check_apk(sys.argv[1])
