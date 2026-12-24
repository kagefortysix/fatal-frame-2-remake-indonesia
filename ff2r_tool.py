#!/usr/bin/env python3
"""
FATAL FRAME II: Crimson Butterfly REMAKE — Indonesian Translation Mod Tool
Handles extraction, batching, tag/placeholder validation, binary repacking
(archive_06.lnk + load_inf_06.bin), verification, and safe installation/backup.
"""

import argparse
import collections
import json
import os
import re
import shutil
import struct
import sys
from pathlib import Path

DEFAULT_GAME_DIR = os.environ.get(
    "FF2R_GAME_DIR",
    r"C:\Program Files (x86)\Steam\steamapps\common\FATAL FRAME II Crimson Butterfly REMAKE",
)
WORKSPACE_DIR = Path(__file__).resolve().parent

RE_CARET_TAG = re.compile(r"\^[0-9A-Za-z_]*~[^~]*~")
RE_BRACE_TAG = re.compile(r"\{[^{}]*\}")
RE_PRINTF_TAG = re.compile(r"%(?:%|(?:\d+\$)?[+\-#0 ]*(?:\d+)?(?:\.\d+)?(?:hh|h|ll|l|z|j|t)?[diuoxXfFeEgGaAcspn])")
RE_REF_TAG = re.compile(r"\[\[\d+\]\]")
RE_PUA_CHAR = re.compile(r"[\uE000-\uF8FF]")


def load_archive_names(game_dir: Path) -> list[str]:
    h_path = game_dir / "archive" / "archive_06.h"
    with open(h_path, "r", encoding="utf-8") as f:
        return [
            line.strip().rstrip(",")
            for line in f
            if "INDEX_K300_" in line and "INDEX_K300_MAX" not in line
        ]


def read_lnk(lnk_path: Path):
    data = lnk_path.read_bytes()
    magic, count, total_size, align = struct.unpack_from("<8sQQQ", data, 0)
    entries = [struct.unpack_from("<QQQQ", data, 32 + i * 32) for i in range(count)]
    blobs = [data[off : off + csize] for (off, usize, csize, flag) in entries]
    return magic, align, entries, blobs


def build_lnk(magic: bytes, align: int, blobs: list[bytes]) -> bytes:
    cnt = len(blobs)
    hdr_end = 32 + cnt * 32
    cur = ((hdr_end + align - 1) // align) * align
    table = []
    for b in blobs:
        table.append((cur, len(b), len(b), 0))
        cur = ((cur + len(b) + align - 1) // align) * align
    total = cur
    out = bytearray(total)
    struct.pack_into("<8sQQQ", out, 0, magic, cnt, total, align)
    for i, (off, u, c, fl) in enumerate(table):
        struct.pack_into("<QQQQ", out, 32 + i * 32, off, u, c, fl)
        out[off : off + c] = blobs[i]
    return bytes(out)


def build_load_inf(blobs: list[bytes], orig_load_inf: bytes) -> bytes:
    cnt = len(blobs)
    orig_cnt = struct.unpack_from("<I", orig_load_inf, 0)[0]
    if orig_cnt != cnt:
        raise ValueError(f"load_inf count mismatch: {orig_cnt} vs {cnt}")
    out = bytearray(4 + cnt * 12)
    struct.pack_into("<I", out, 0, cnt)
    for i, b in enumerate(blobs):
        _, _, unk = struct.unpack_from("<III", orig_load_inf, 4 + i * 12)
        struct.pack_into("<III", out, 4 + i * 12, i, len(b), unk)
    return bytes(out)


def parse_mes(data: bytes) -> tuple[int, list[list[str]]]:
    n_slots = struct.unpack_from("<I", data, 0)[0]
    slot_offs = struct.unpack_from(f"<{n_slots}I", data, 4)
    slots: list[list[str]] = []
    for s_idx, soff in enumerate(slot_offs):
        send = slot_offs[s_idx + 1] if s_idx + 1 < n_slots else len(data)
        slot_data = data[soff:send]
        cnt = struct.unpack_from("<I", slot_data, 0)[0]
        if cnt == 0:
            slots.append([])
            continue
        str_offs = struct.unpack_from(f"<{cnt}I", slot_data, 4)
        strs: list[str] = []
        for o in str_offs:
            end = o
            while end + 2 <= len(slot_data):
                if struct.unpack_from("<H", slot_data, end)[0] == 0:
                    break
                end += 2
            strs.append(slot_data[o:end].decode("utf-16-le"))
        slots.append(strs)
    return n_slots, slots


def build_mes(n_slots: int, slots: list[list[str]]) -> bytes:
    hdr_size = (4 + n_slots * 4 + 15) & ~15
    slot_blobs: list[bytes] = []
    for strs in slots:
        if not strs:
            slot_blobs.append(b"\x00" * 16)
        else:
            cnt = len(strs)
            table_size = (4 + cnt * 4 + 15) & ~15
            offs = []
            body = bytearray()
            cur = table_size
            for s in strs:
                offs.append(cur)
                enc = s.encode("utf-16-le") + b"\x00\x00"
                pad = (16 - (len(enc) % 16)) % 16
                body += enc + b"\x00" * pad
                cur += len(enc) + pad
            blob = bytearray(struct.pack("<I", cnt))
            for o in offs:
                blob += struct.pack("<I", o)
            blob += b"\x00" * (table_size - len(blob))
            blob += body
            slot_blobs.append(bytes(blob))
    out = bytearray(struct.pack("<I", n_slots))
    cur = hdr_size
    for b in slot_blobs:
        out += struct.pack("<I", cur)
        cur += len(b)
    out += b"\x00" * (hdr_size - len(out))
    for b in slot_blobs:
        out += b
    return bytes(out)


def is_translatable(cat: str, idx: int, s: str) -> bool:
    if cat == "LICENSE":
        return False
    if cat == "FILE" and idx == 391:
        return False
    t = s.strip()
    if not t:
        return False
    if idx == 0 and t in ("Mayu...", "DUMMY", "INVALID"):
        return False
    if t in ("DUMMY", "INVALID", "TBD", "N/A"):
        return False
    stripped = RE_CARET_TAG.sub("", t)
    stripped = RE_REF_TAG.sub("", stripped)
    stripped = RE_BRACE_TAG.sub("", stripped)
    stripped = RE_PRINTF_TAG.sub("", stripped)
    stripped = RE_PUA_CHAR.sub("", stripped)
    stripped = re.sub(r"[\s\d\W_]+", "", stripped)
    return bool(stripped)


def extract_tokens(s: str) -> dict:
    return {
        "caret": collections.Counter(RE_CARET_TAG.findall(s)),
        "brace": collections.Counter(RE_BRACE_TAG.findall(s)),
        "printf": collections.Counter(RE_PRINTF_TAG.findall(s)),
        "ref": collections.Counter(RE_REF_TAG.findall(s)),
        "pua": collections.Counter(RE_PUA_CHAR.findall(s)),
        "hash_count": s.count("#"),
    }


def normalize_newlines(orig: str, trans: str) -> str:
    if "\r\n" in orig:
        # Normalize any bare \n or \r to \r\n
        trans = trans.replace("\r\n", "\n").replace("\r", "\n").replace("\n", "\r\n")
    return trans


def cmd_extract(args):
    game_dir = Path(args.game_dir)
    names = load_archive_names(game_dir)
    lnk_path = game_dir / "archive" / "archive_06.lnk"
    magic, align, entries, blobs = read_lnk(lnk_path)

    extracted_dir = WORKSPACE_DIR / "extracted"
    batches_dir = WORKSPACE_DIR / "batches"
    extracted_dir.mkdir(parents=True, exist_ok=True)
    batches_dir.mkdir(parents=True, exist_ok=True)

    # Clean old batch files
    for old in batches_dir.glob("batch_*.json"):
        old.unlink()

    manifest = []
    batches = []
    max_chars_per_batch = args.max_chars
    max_items_per_batch = args.max_items

    total_entries = 0
    total_unique_in_cat = 0

    for entry_idx, name in enumerate(names):
        if "_ENG_" not in name:
            continue
        cat = name.replace("INDEX_K300_MES_", "").replace("_ENG_BIN", "")
        n_slots, slots = parse_mes(blobs[entry_idx])
        eng_strs = slots[1]

        cat_records = []
        seen_in_cat: dict[str, str] = {}
        cat_items_for_batch = []

        for s_idx, text in enumerate(eng_strs):
            tr = is_translatable(cat, s_idx, text)
            item_id = f"{cat}:{s_idx}"
            rec = {
                "id": item_id,
                "index": s_idx,
                "original": text,
                "translatable": tr,
            }
            if tr:
                total_entries += 1
                if text in seen_in_cat:
                    rec["duplicate_of"] = seen_in_cat[text]
                else:
                    seen_in_cat[text] = item_id
                    total_unique_in_cat += 1
                    cat_items_for_batch.append({"id": item_id, "en": text})
            cat_records.append(rec)

        (extracted_dir / f"{cat}.json").write_text(
            json.dumps(
                {
                    "category": cat,
                    "entry_index": entry_idx,
                    "enum_name": name,
                    "total_strings": len(eng_strs),
                    "records": cat_records,
                },
                ensure_ascii=False,
                indent=2,
            ),
            encoding="utf-8",
        )
        manifest.append(
            {
                "category": cat,
                "entry_index": entry_idx,
                "enum_name": name,
                "total_strings": len(eng_strs),
                "unique_translatable": len(cat_items_for_batch),
            }
        )

        # Split this category into batches
        cur_batch = []
        cur_chars = 0
        for item in cat_items_for_batch:
            item_len = len(item["en"])
            if cur_batch and (
                cur_chars + item_len > max_chars_per_batch
                or len(cur_batch) >= max_items_per_batch
            ):
                batches.append({"category": cat, "items": cur_batch})
                cur_batch = []
                cur_chars = 0
            cur_batch.append(item)
            cur_chars += item_len
        if cur_batch:
            batches.append({"category": cat, "items": cur_batch})

    batch_index = []
    for b_num, b in enumerate(batches, 1):
        b_name = f"batch_{b_num:03d}.json"
        b_payload = {
            "batch_id": b_num,
            "category": b["category"],
            "count": len(b["items"]),
            "chars": sum(len(x["en"]) for x in b["items"]),
            "items": b["items"],
        }
        (batches_dir / b_name).write_text(
            json.dumps(b_payload, ensure_ascii=False, indent=2),
            encoding="utf-8",
        )
        batch_index.append(
            {
                "batch_id": b_num,
                "file": b_name,
                "category": b["category"],
                "count": b_payload["count"],
                "chars": b_payload["chars"],
            }
        )

    (extracted_dir / "manifest.json").write_text(
        json.dumps(
            {
                "categories": manifest,
                "total_translatable_entries": total_entries,
                "total_unique_cat_items": total_unique_in_cat,
                "total_batches": len(batches),
                "batches": batch_index,
            },
            ensure_ascii=False,
            indent=2,
        ),
        encoding="utf-8",
    )
    print(
        f"Extracted {len(manifest)} categories, {total_entries} translatable entries "
        f"({total_unique_in_cat} unique within category) into {len(batches)} batches."
    )


def load_all_translations() -> dict[str, str]:
    trans_dir = WORKSPACE_DIR / "translations"
    merged: dict[str, str] = {}
    if not trans_dir.exists():
        return merged
    for p in sorted(trans_dir.glob("*.json")):
        data = json.loads(p.read_text(encoding="utf-8"))
        if isinstance(data, dict) and "items" in data:
            for item in data["items"]:
                if "id" in item and "id_text" in item:
                    merged[item["id"]] = item["id_text"]
                elif "id" in item and "tr" in item:
                    merged[item["id"]] = item["tr"]
        elif isinstance(data, dict):
            for k, v in data.items():
                if isinstance(v, str):
                    merged[k] = v
    # Apply overrides/fixes last if present
    fixes_path = trans_dir / "fixes.json"
    if fixes_path.exists():
        fixes = json.loads(fixes_path.read_text(encoding="utf-8"))
        if isinstance(fixes, dict):
            for k, v in fixes.items():
                if isinstance(v, str):
                    merged[k] = v
    return merged


def validate_translations() -> tuple[list[dict], list[dict], dict[str, str]]:
    extracted_dir = WORKSPACE_DIR / "extracted"
    manifest = json.loads((extracted_dir / "manifest.json").read_text(encoding="utf-8"))
    trans_map = load_all_translations()

    errors = []
    warnings = []
    resolved: dict[str, str] = {}

    for cat_info in manifest["categories"]:
        cat = cat_info["category"]
        cat_data = json.loads((extracted_dir / f"{cat}.json").read_text(encoding="utf-8"))
        for rec in cat_data["records"]:
            if not rec["translatable"]:
                continue
            item_id = rec["id"]
            src_id = rec.get("duplicate_of", item_id)
            orig = rec["original"]
            tr = trans_map.get(item_id) or trans_map.get(src_id)
            if tr is None or not tr.strip():
                if "duplicate_of" not in rec:
                    errors.append(
                        {"id": item_id, "type": "missing", "en": orig}
                    )
                continue

            tr = normalize_newlines(orig, tr)
            resolved[item_id] = tr

            # Only validate unique source entries to avoid duplicate error spam
            if "duplicate_of" in rec:
                continue

            tok_orig = extract_tokens(orig)
            tok_tr = extract_tokens(tr)
            for key in ("caret", "brace", "printf", "ref", "pua", "hash_count"):
                if tok_orig[key] != tok_tr[key]:
                    errors.append(
                        {
                            "id": item_id,
                            "type": f"token_mismatch:{key}",
                            "expected": dict(tok_orig[key]) if isinstance(tok_orig[key], collections.Counter) else tok_orig[key],
                            "actual": dict(tok_tr[key]) if isinstance(tok_tr[key], collections.Counter) else tok_tr[key],
                            "en": orig,
                            "tr": tr,
                        }
                    )

            # Check if suspiciously identical to long English text
            if tr.strip() == orig.strip() and len(orig.strip()) > 30:
                warnings.append(
                    {"id": item_id, "type": "unchanged_long", "en": orig[:120]}
                )

    return errors, warnings, resolved


def cmd_validate(args):
    errors, warnings, resolved = validate_translations()
    report = {
        "resolved_count": len(resolved),
        "error_count": len(errors),
        "warning_count": len(warnings),
        "errors": errors,
        "warnings": warnings,
    }
    report_path = WORKSPACE_DIR / "validation_report.json"
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(
        f"Validation complete: {len(resolved)} translated strings, "
        f"{len(errors)} errors, {len(warnings)} warnings. Report: {report_path}"
    )
    if errors:
        for e in errors[:20]:
            print(f"  ERROR [{e['id']}] {e['type']}")
        sys.exit(1)


def cmd_build(args):
    errors, warnings, resolved = validate_translations()
    if errors and not args.force:
        print(f"Build aborted: {len(errors)} validation errors found. Run validate first.")
        for e in errors[:10]:
            print(f"  ERROR [{e['id']}] {e['type']}")
        sys.exit(1)

    game_dir = Path(args.game_dir)
    extracted_dir = WORKSPACE_DIR / "extracted"
    manifest = json.loads((extracted_dir / "manifest.json").read_text(encoding="utf-8"))

    # Use original backup if present so repeated builds always start from clean original
    orig_lnk_path = game_dir / "archive" / "archive_06.lnk.bak_orig"
    if not orig_lnk_path.exists():
        orig_lnk_path = game_dir / "archive" / "archive_06.lnk"
    orig_li_path = game_dir / "archive" / "load_inf_06.bin.bak_orig"
    if not orig_li_path.exists():
        orig_li_path = game_dir / "archive" / "load_inf_06.bin"

    magic, align, entries, blobs = read_lnk(orig_lnk_path)
    orig_li = orig_li_path.read_bytes()

    replaced_count = 0
    for cat_info in manifest["categories"]:
        cat = cat_info["category"]
        entry_idx = cat_info["entry_index"]
        cat_data = json.loads((extracted_dir / f"{cat}.json").read_text(encoding="utf-8"))

        n_slots, slots = parse_mes(blobs[entry_idx])
        eng_strs = list(slots[1])

        cat_replaced = 0
        for rec in cat_data["records"]:
            if not rec["translatable"]:
                continue
            item_id = rec["id"]
            if item_id in resolved:
                eng_strs[rec["index"]] = resolved[item_id]
                cat_replaced += 1

        slots[1] = eng_strs
        blobs[entry_idx] = build_mes(n_slots, slots)
        replaced_count += cat_replaced
        print(f"  Built {cat:15s} (entry {entry_idx:3d}): {cat_replaced:4d} strings replaced, new size={len(blobs[entry_idx]):7d}")

    new_lnk = build_lnk(magic, align, blobs)
    new_li = build_load_inf(blobs, orig_li)

    out_dir = WORKSPACE_DIR / "build" / "archive"
    out_dir.mkdir(parents=True, exist_ok=True)
    out_lnk = out_dir / "archive_06.lnk"
    out_li = out_dir / "load_inf_06.bin"
    out_lnk.write_bytes(new_lnk)
    out_li.write_bytes(new_li)

    # Full post-build binary verification
    v_magic, v_align, v_entries, v_blobs = read_lnk(out_lnk)
    assert v_magic == magic and v_align == align and len(v_blobs) == len(blobs)
    li_cnt = struct.unpack_from("<I", new_li, 0)[0]
    assert li_cnt == len(v_blobs)
    for i, b in enumerate(v_blobs):
        idx, sz, unk = struct.unpack_from("<III", new_li, 4 + i * 12)
        assert idx == i and sz == len(b), f"load_inf mismatch at {i}"
    for cat_info in manifest["categories"]:
        cat = cat_info["category"]
        entry_idx = cat_info["entry_index"]
        cat_data = json.loads((extracted_dir / f"{cat}.json").read_text(encoding="utf-8"))
        _, v_slots = parse_mes(v_blobs[entry_idx])
        for rec in cat_data["records"]:
            if rec["translatable"] and rec["id"] in resolved:
                assert v_slots[1][rec["index"]] == resolved[rec["id"]], f"verify mismatch {rec['id']}"

    print(
        f"\nSUCCESS! Built and verified {replaced_count} translated strings.\n"
        f"  archive_06.lnk  : {len(new_lnk):,} bytes -> {out_lnk}\n"
        f"  load_inf_06.bin : {len(new_li):,} bytes -> {out_li}"
    )


def cmd_install(args):
    game_dir = Path(args.game_dir)
    arch_dir = game_dir / "archive"
    build_dir = WORKSPACE_DIR / "build" / "archive"

    for fname in ("archive_06.lnk", "load_inf_06.bin"):
        src = build_dir / fname
        dst = arch_dir / fname
        bak = arch_dir / f"{fname}.bak_orig"
        if not src.exists():
            print(f"Missing built file: {src}. Run 'build' first.")
            sys.exit(1)
        if not bak.exists():
            shutil.copy2(dst, bak)
            print(f"Backed up original: {bak}")
        else:
            print(f"Original backup already exists: {bak}")
        shutil.copy2(src, dst)
        print(f"Installed modded file: {dst}")
    print("Installation complete!")


def cmd_uninstall(args):
    game_dir = Path(args.game_dir)
    arch_dir = game_dir / "archive"
    for fname in ("archive_06.lnk", "load_inf_06.bin"):
        dst = arch_dir / fname
        bak = arch_dir / f"{fname}.bak_orig"
        if not bak.exists():
            print(f"No backup found at {bak}")
            sys.exit(1)
        shutil.copy2(bak, dst)
        print(f"Restored original: {dst}")
    print("Uninstall complete! Original English files restored.")


def main():
    parser = argparse.ArgumentParser(description="FATAL FRAME II Remake Indonesian Mod Tool")
    parser.add_argument("--game-dir", default=DEFAULT_GAME_DIR, help="Path to game root directory")
    sub = parser.add_subparsers(dest="cmd", required=True)

    p_ext = sub.add_parser("extract", help="Extract English strings and create translation batches")
    p_ext.add_argument("--max-chars", type=int, default=8500, help="Max chars per batch")
    p_ext.add_argument("--max-items", type=int, default=120, help="Max items per batch")
    p_ext.set_defaults(func=cmd_extract)

    p_val = sub.add_parser("validate", help="Validate all translated strings and tags")
    p_val.set_defaults(func=cmd_validate)

    p_bld = sub.add_parser("build", help="Build modded archive_06.lnk and load_inf_06.bin")
    p_bld.add_argument("--force", action="store_true", help="Build even with validation errors")
    p_bld.set_defaults(func=cmd_build)

    p_ins = sub.add_parser("install", help="Backup originals and install mod into game directory")
    p_ins.set_defaults(func=cmd_install)

    p_uni = sub.add_parser("uninstall", help="Restore original backed-up files")
    p_uni.set_defaults(func=cmd_uninstall)

    args = parser.parse_args()
    args.func(args)


if __name__ == "__main__":
    main()
