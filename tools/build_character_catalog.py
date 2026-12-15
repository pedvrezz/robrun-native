#!/usr/bin/env python3

import csv
import json
import re

from pathlib import Path
from collections import Counter, defaultdict

ROOT = Path(__file__).resolve().parent.parent
INDEX = ROOT / "Reports/asset-index/global-assets.json"
OUTPUT = ROOT / "Reports/character-catalog"

OUTPUT.mkdir(parents=True, exist_ok=True)

entries = json.loads(INDEX.read_text())

RULES = {
    "rigs": r"manrig|womanrig|skeleton|avatar",
    "eyebrows": r"eyebrow",
    "eyelashes": r"eyelash",
    "beards": r"beard|bristle|mustache|moustache",
    "hair": r"hair|bald|mohawk|pixie|wolfcut|undercut",
    "heads": r"head|face",
    "eyes": r"eye",
    "mouth": r"teeth|tongue|mouth",
    "marks": r"mark|scar|freckle|blemish",
    "makeup": r"makeup|lipstick|eyeshadow",
    "tattoos": r"tattoo",
    "skin": r"skincolor|skin_color|msa_skin",
    "bodies": r"body|bodies|naked",
    "bags": r"bag|backpack",
    "masks": r"facemask|policemask|charactermask",
    "accessories": r"keychain|charm|strap|handcuff",
    "clothing": r"cloth|outfit|boot|glove|helmet|wear",
    "animation": r"animation|animator|emotion|\.anim$",
    "configuration": r"customizercontent|viewdescription",
    "customization_ui": r"skincenter|customization",
    "shaders": r"\.shader|\.hlsl|\.compute"
}

catalog = defaultdict(list)
matched_entries = []

def detect_gender(path, bundle):
    value = (path + "/" + bundle).lower()

    female = bool(re.search(
        r"/woman/|womanrig|female|"
        r"characterf(?:head|body|bodies|hair|mark|makeup|tattoo)|"
        r"character-fhair|(?:^|[/_])f_",
        value
    ))

    male = bool(re.search(
        r"/man/|manrig|(?<!fe)male|"
        r"(?:^|[/_])m_",
        value
    ))

    if female and not male:
        return "female"

    if male and not female:
        return "male"

    return "shared_or_unknown"


for entry in entries:
    path = entry["path"]
    bundle = entry["bundle"]

    if not entry["character_related"]:
        continue

    name = (bundle + "/" + path).lower()

    tags = [
        category
        for category, pattern in RULES.items()
        if re.search(pattern, name, re.IGNORECASE)
    ]

    if not tags:
        tags = ["other_character_assets"]

    record = {
        **entry,
        "gender": detect_gender(path, bundle),
        "tags": tags
    }

    matched_entries.append(record)

    for tag in tags:
        catalog[tag].append(record)


fields = [
    "bundle",
    "path",
    "gender",
    "candidate_type",
    "lod",
    "object_type",
    "object_load_status"
]

for category, records in sorted(catalog.items()):
    filename = OUTPUT / f"{category}.csv"

    with filename.open("w", newline="") as file:
        writer = csv.DictWriter(
            file,
            fieldnames=fields,
            extrasaction="ignore"
        )

        writer.writeheader()
        writer.writerows(records)


with (OUTPUT / "character-catalog.json").open("w") as file:
    json.dump(matched_entries, file, indent=2)


summary = {
    "total_entries": len(matched_entries),
    "unique_bundles": len({
        e["bundle"] for e in matched_entries
    }),
    "gender_distribution": dict(Counter(
        e["gender"] for e in matched_entries
    )),
    "categories": {},
    "classification": "heuristic",
    "overlapping_categories": True
}

for category, records in sorted(catalog.items()):
    summary["categories"][category] = {
        "entries": len(records),
        "types": dict(Counter(
            e["candidate_type"] for e in records
        )),
        "bundles": len({
            e["bundle"] for e in records
        })
    }

with (OUTPUT / "summary.json").open("w") as file:
    json.dump(summary, file, indent=2)


print("=== CHARACTER CATALOG ===")
print("Total entries:", summary["total_entries"])
print("Unique bundles:", summary["unique_bundles"])

print("\n=== GENDER DISTRIBUTION ===")

for gender, count in summary["gender_distribution"].items():
    print(f"{gender}: {count}")

print("\n=== CATEGORY DISTRIBUTION ===")

for category, info in summary["categories"].items():
    print(
        f"{category:25} "
        f"entries={info['entries']:5} "
        f"bundles={info['bundles']:3}"
    )

for category in (
    "marks", "makeup", "eyes",
    "rigs", "mouth", "eyelashes"
):
    print(f"\n=== {category.upper()} SAMPLES ===")

    records = catalog.get(category, [])

    for record in records[:25]:
        print(record["path"])

    print(f"Total matching entries: {len(records)}")

print("\nCHARACTER_CATALOG_COMPLETE")
