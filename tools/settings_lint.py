#!/usr/bin/env python3
"""Settings lint without Unity: a visitor's value is stored only by its owner, every key asked is declared, keys.md is fresh.

python tools/settings_lint.py           exit 1 on a finding (round_check runs it)

(a) `DeviceStateStore` named in runtime code only under Services/Runtime/{Saves,Settings,Profile} and the memory owners of MEMORY_OWNERS
    (a shrink-only list: a file that no longer names it must leave the list; a new file is red). Each entry says why: a memory owner
    (what it remembers, not a visitor's choice), or a visitor choice still there, which names the round that moves it to a key.
    `PlayerPrefs.` in runtime code only under those owner folders (DeviceStateStore is the one door to it).
(b) no quoted `ts.prefs.` / `ts.profile.` / `visitor.` literal in runtime code outside Services/Runtime/Settings.
(c) every literal id handed to the settings service (`.Bool("a.b")`, `.Set("a.b", ...)`...) is a declared key.
(d) keys.md is what the declarations give (settings_catalog.py --check).
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT / "tools"))
import settings_catalog  # noqa: E402

FW = settings_catalog.FW
OWNER_FOLDERS = ("Services/Runtime/Saves/", "Services/Runtime/Settings/", "Services/Runtime/Profile/")
# the memory owners (U-SETTINGS inventory §4) and the composition root: file -> why it may name the store. Shrink only. A visitor's
# choice still here starts "visitor choice" and names the round that moves it to an AppSettings key
MEMORY_OWNERS = {
    "AppShell/Runtime/AppNetworkHost.cs": "memory: the outbox's root folder (composition root)",
    "AppShell/Runtime/AppPacksHost.cs": "memory: the packs' root folder for the free space (composition root)",
    "AppShell/Runtime/AppSaveSlices.cs": "memory: composes the store's slices and their migration (composition root)",
    "AppShell/Runtime/AppShellActions.cs": "memory: My list",
    "AppShell/Runtime/AppStudy.cs": "memory: the study session's store (composition root)",
    "AppShell/Runtime/Onboarding/AppLaunchHost.cs": "memory: the visit's launch memory (first run, last wall)",
    "Card/Runtime/Sheet/Screen/PoiCardHost.cs": "memory: the card's local state per wall (CardLocalState)",
    "Find/Runtime/Query/RecentSearchesManager.cs": "memory: the recent searches",
    "Find/Runtime/Screen/Search/ViewModeControl.cs": "visitor choice: the last results view → an AppSettings key, U-SET2",
    "Guide/Runtime/Mascot/MascotProfile.cs": "visitor choice: the guide the visitor picked → an AppSettings key, U-SET2",
    "Guide/Runtime/Mascot/Screen/AzuOnCardView.cs": "memory: «drag me home» shown once per install",
    "Guide/Runtime/Tour/GuideTourHost.cs": "memory: the tour's place kept per place",
    "Services/Runtime/Packs/PackService.cs": "memory: the visit packs' state",
}
STORE_LITERAL = re.compile(r'"(ts\.prefs\.|ts\.profile\.|visitor\.)')
PLAYER_PREFS = re.compile(r"\bPlayerPrefs\s*\.")
CHOICE_ROUND = re.compile(r"\bU-[A-Z0-9]+(?:-[A-Z0-9]+)*\b")
ASKED = re.compile(r'\.(?:Bool|Choice|Int|Float|List|Raw|Picked|Key|Default|Set)\(\s*"([a-z]+\.[a-z0-9_]+)"')


def owner_reasons(owners):
    """[finding]: a MEMORY_OWNERS entry without its why, or a visitor choice that names no owner round."""
    red = []
    for rel, why in sorted(owners.items()):
        if not why.startswith(("memory:", "visitor choice:")):
            red.append("%s: its MEMORY_OWNERS line says why: «memory: <what>» or «visitor choice: <what> → <round>»" % rel)
        elif why.startswith("visitor choice:") and not CHOICE_ROUND.search(why):
            red.append("%s: a visitor choice in MEMORY_OWNERS names the round that moves it to an AppSettings key" % rel)
    return red


def lint(files=None, declared=None, check_catalog=True):
    """[finding]: files = {rel path under Framework: code without comments} (the runtime's when None)."""
    if files is None:
        files = {p.relative_to(FW).as_posix(): settings_catalog.strip_comments(p.read_text(encoding="utf-8-sig"))
                 for p in settings_catalog.runtime_files()}
    if declared is None:
        declared = {k["id"] for k in settings_catalog.declarations(list(files.values()))}
    red = []
    naming = {rel for rel, code in files.items() if re.search(r"\bDeviceStateStore\b", code)}
    for rel in sorted(naming):
        if not rel.startswith(OWNER_FOLDERS) and rel not in MEMORY_OWNERS:
            red.append("%s: names DeviceStateStore; a visitor's choice goes through AppSettings.Service (a setting key)" % rel)
    for rel in sorted(set(MEMORY_OWNERS) & set(files) - naming):
        red.append("%s: no longer names DeviceStateStore: take it out of settings_lint.MEMORY_OWNERS (shrink only)" % rel)
    red += owner_reasons(MEMORY_OWNERS)
    for rel, code in sorted(files.items()):
        if not rel.startswith(OWNER_FOLDERS) and PLAYER_PREFS.search(code):
            red.append("%s: PlayerPrefs by hand; the device's store is DeviceStateStore and a visitor's choice an AppSettings key" % rel)
    for rel, code in sorted(files.items()):
        if not rel.startswith("Services/Runtime/Settings/"):
            for m in STORE_LITERAL.finditer(code):
                red.append("%s: a store key literal \"%s...\" outside Services/Runtime/Settings (name the key's id)" % (rel, m.group(1)))
        for m in ASKED.finditer(code):
            if m.group(1) not in declared and re.search(r"Settings|Keys", code[max(0, m.start() - 40):m.start()]):
                red.append("%s: asks the setting \"%s\", which no Registrations declares" % (rel, m.group(1)))
    if check_catalog:
        now = settings_catalog.KEYS_MD.read_text(encoding="utf-8") if settings_catalog.KEYS_MD.is_file() else ""
        if now.replace("\r\n", "\n") != settings_catalog.render(settings_catalog.declarations(list(files.values()))):
            red.append("keys.md is not what the code gives: run `python tools/settings_catalog.py`")
    return red


def main():
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    red = lint()
    for r in red:
        print(r)
    print("settings_lint: %d finding(s)" % len(red))
    return 1 if red else 0


if __name__ == "__main__":
    sys.exit(main())
