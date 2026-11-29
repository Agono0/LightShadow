#!/usr/bin/env python3
"""Regenerate the 'Registry authors' section of Docs/CREDITS.md from
Docs/ASSET_LICENSES.md. Every registry author (CC0 courtesy credit or CC-BY
required credit) is listed once with the assets taken from them.
Run from the repo root. Guarded by CreditsRegistryTests."""
import re
START = "## Registry authors"
rows = []
hdr = None
for line in open("Docs/ASSET_LICENSES.md", encoding="utf-8"):
    if not line.startswith("|"):
        hdr = None
        continue
    cols = [c.strip() for c in line.strip().strip("|").split("|")]
    if cols and cols[0].startswith("Asset"):
        hdr = cols
        continue
    if set("".join(cols)) <= set("-: "):
        continue
    if hdr and "Author" in hdr and "License" in hdr and len(cols) == len(hdr):
        d = dict(zip(hdr, cols))
        a = d["Author"]
        if a in ("", "—", "-") or a.lower().startswith("n/a") or a.startswith("Instinct agent"):
            continue
        rows.append((a, cols[0], d["License"]))
by = {}
for a, name, lic in rows:
    by.setdefault(a, []).append((name, lic))
out = [START, "",
       "Every author in the asset registry (`Docs/ASSET_LICENSES.md`), credited",
       "once. CC0 needs no attribution; it is credited here anyway.", ""]
for a in sorted(by, key=str.lower):
    lic = "CC-BY 3.0" if any("CC-BY" in l for _, l in by[a]) else "CC0 1.0"
    names = []
    for n, _ in by[a]:
        n = re.sub(r"\s*\([^)]*\)\s*$", "", n)
        if n not in names:
            names.append(n)
    out.append("- **%s** (%s) — %s" % (a, lic, "; ".join(names)))
text = open("Docs/CREDITS.md", encoding="utf-8").read()
i = text.find(START)
j = text.find("\n## Team")
head = text[:i] if i >= 0 else text[:j]
tail = text[j:] if j >= 0 else ""
open("Docs/CREDITS.md", "w", encoding="utf-8").write(head.rstrip("\n") + "\n\n" + "\n".join(out) + "\n" + tail)
print(len(by), "authors")
