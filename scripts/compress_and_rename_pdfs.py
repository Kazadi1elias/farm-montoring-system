#!/usr/bin/env python3
"""
Compress PDFs in an input folder to below a target size and rename them,
writing the results into an output folder.

Renaming rule:
    <ID>_<rest of original name>.pdf  ->  <ID>_<Title Cased rest>_Employment Agreement.pdf
    e.g. 000001_kazadi_promotion.pdf  ->  000001_Kazadi Promotion_Employment Agreement.pdf

Requires: pip install pymupdf

Usage:
    python3 compress_and_rename_pdfs.py <input_folder> <output_folder> [--target-kb 10000]
"""

import argparse
import re
import sys
from pathlib import Path

try:
    import fitz  # PyMuPDF
except ImportError:
    sys.exit("Missing dependency. Install it with: pip install pymupdf")

# Progressively more aggressive image recompression settings, tried in order
# until the output drops below the target size.
COMPRESSION_ATTEMPTS = [
    {"dpi_threshold": 200, "dpi_target": 150, "quality": 80},
    {"dpi_threshold": 160, "dpi_target": 120, "quality": 70},
    {"dpi_threshold": 130, "dpi_target": 100, "quality": 60},
    {"dpi_threshold": 110, "dpi_target": 96, "quality": 50},
    {"dpi_threshold": 90, "dpi_target": 72, "quality": 40},
    {"dpi_threshold": 80, "dpi_target": 71, "quality": 25},
]

NAME_PATTERN = re.compile(r"^(?P<id>[^_]+)_(?P<rest>.+)$")


def build_output_name(original_stem: str) -> str:
    match = NAME_PATTERN.match(original_stem)
    if not match:
        # No underscore separator found; keep the original stem as-is.
        return f"{original_stem}_Employment Agreement.pdf"

    file_id = match.group("id")
    rest = match.group("rest").replace("_", " ").replace("-", " ").strip()
    formatted_rest = rest.title()

    if formatted_rest:
        return f"{file_id}_{formatted_rest}_Employment Agreement.pdf"
    return f"{file_id}_Employment Agreement.pdf"


def unique_path(path: Path) -> Path:
    if not path.exists():
        return path
    counter = 2
    while True:
        candidate = path.with_name(f"{path.stem} ({counter}){path.suffix}")
        if not candidate.exists():
            return candidate
        counter += 1


def compress_pdf(input_path: Path, target_bytes: int) -> bytes:
    doc = fitz.open(input_path)
    baseline = doc.tobytes(garbage=4, deflate=True, clean=True)
    doc.close()

    if len(baseline) <= target_bytes:
        return baseline

    best = baseline
    for params in COMPRESSION_ATTEMPTS:
        doc = fitz.open(input_path)
        doc.rewrite_images(**params)
        doc.subset_fonts()
        candidate = doc.tobytes(garbage=4, deflate=True, clean=True)
        doc.close()
        best = candidate
        if len(candidate) <= target_bytes:
            break

    return best


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input_folder", type=Path, help="Folder containing source PDFs")
    parser.add_argument("output_folder", type=Path, help="Folder to write compressed/renamed PDFs to")
    parser.add_argument(
        "--target-kb",
        type=int,
        default=10000,
        help="Target maximum file size in KB (default: 10000)",
    )
    args = parser.parse_args()

    input_folder: Path = args.input_folder
    output_folder: Path = args.output_folder
    target_bytes = args.target_kb * 1024

    if not input_folder.is_dir():
        sys.exit(f"Input folder not found: {input_folder}")
    output_folder.mkdir(parents=True, exist_ok=True)

    pdf_files = sorted(p for p in input_folder.iterdir() if p.suffix.lower() == ".pdf")
    if not pdf_files:
        sys.exit(f"No PDF files found in {input_folder}")

    still_over_target = []

    for src in pdf_files:
        original_kb = src.stat().st_size / 1024
        data = compress_pdf(src, target_bytes)
        final_kb = len(data) / 1024

        new_name = build_output_name(src.stem)
        dst = unique_path(output_folder / new_name)
        dst.write_bytes(data)

        status = "OK" if len(data) <= target_bytes else "STILL OVER TARGET"
        if len(data) > target_bytes:
            still_over_target.append(dst.name)

        print(f"{src.name}: {original_kb:,.0f} KB -> {final_kb:,.0f} KB  [{status}]  -> {dst.name}")

    print(f"\nProcessed {len(pdf_files)} file(s). Output written to: {output_folder}")
    if still_over_target:
        print(f"WARNING: {len(still_over_target)} file(s) could not be compressed below "
              f"{args.target_kb:,} KB even at maximum compression:")
        for name in still_over_target:
            print(f"  - {name}")


if __name__ == "__main__":
    main()
