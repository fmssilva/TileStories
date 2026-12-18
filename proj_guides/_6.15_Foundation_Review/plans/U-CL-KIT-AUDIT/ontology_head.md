# U-CL KIT-AUDIT · Ontology of the App tab (AT-261)
Every element and sub-element of the App-tab kit (token family, kit type, kind/variant, part, demo page) and every named part of the final mockups (`v12_mock.html?final=1`, `v11_mock.html`), one section each.
- Image 1 = the mockup crop, image 2 = the Unity crop; each is one row of the 4 looks: Premium light · Premium dark · Playful light · Playful dark. Grey box = «no mockup» or «not in Unity».
- Verdicts: **✓ igual** · **≠ corrigir** (what, which owner) · **apagar** (0 clients, no mockup) · 🔴 **Decisão:** (options; waits for the developer).
- Lists and images are made by script: `ontology_code.py` + `ontology_mock.py` → `ontology.json`; `crop_mock.py`, `crop_unity.py` (Unity prints with element rects: `DemoPagesGalleryTests.Prints_KitAudit`), `make_sheets.py`; `coverage.py` proves every element has a section, 2 images and a verdict.
- Sizes and spacing are not targets (AT-260). Token values: `parity_after.tsv` (every row equal, seen-equal `=s`, decided `=d` with its ID, `size`, `no-mock` or `retired` → kept token).

