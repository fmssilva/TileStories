"""Unity test runs in chunks by exact fixture names (U-HEALTH): plan, merge, sum up, times.

plan   : the fixtures of one mode (a test list written by Unity's TestRunnerApi, one line a test:
         full name, fixture, run state, categories, assembly) packed into chunks of at most --cap seconds,
         on the newest measured time of each fixture (fixture_times CSVs or run XMLs), else tests x --per-test.
         Chunks name fixtures by exact full name: Unity then never runs an [Explicit] Prints_* (a group regex would).
merge  : chunk TestResults XMLs -> one XML (the chunks' <test-run> under one <test-runs>, totals summed).
sum    : the red cases of one or more XMLs, one line each with its first message line.
times  : per-fixture seconds of run XMLs -> a CSV (fixture,tests,passed,failed,skipped,seconds).
"""
import argparse
import csv
import json
import re
import sys
from collections import OrderedDict
from pathlib import Path
from xml.etree import ElementTree as ET

ROOT = Path(__file__).resolve().parent.parent
SKIP_ASSEMBLIES = {"Unity.Addressables.DocExampleCode.Editor.Tests"}


def read_list(path):
    fixtures = OrderedDict()
    for line in Path(path).read_text(encoding="utf-8").splitlines():
        parts = line.split("\t")
        if len(parts) < 5 or parts[4] in SKIP_ASSEMBLIES:
            continue
        name, fixture, state, _, assembly = parts[:5]
        f = fixtures.setdefault(fixture, {"assembly": assembly, "runnable": 0, "explicit": 0})
        if state == "Runnable":
            f["runnable"] += 1
        elif state == "Explicit":
            f["explicit"] += 1
    return {k: v for k, v in fixtures.items() if v["runnable"] > 0}


def fixture_times_of_xml(path):
    out = {}
    tree = ET.parse(path)
    for suite in tree.iter("test-suite"):
        if suite.get("type") not in ("TestFixture", "ParameterizedFixture"):
            continue
        name = suite.get("fullname")
        cases = list(suite.iter("test-case"))
        out[name] = {
            "tests": len(cases),
            "passed": sum(1 for c in cases if c.get("result") == "Passed"),
            "failed": sum(1 for c in cases if c.get("result") == "Failed"),
            "skipped": sum(1 for c in cases if c.get("result") == "Skipped"),
            "seconds": float(suite.get("duration") or 0),
        }
    return out


def read_times(sources):
    times = {}
    for src in sources:
        p = Path(src)
        if p.suffix == ".xml":
            for k, v in fixture_times_of_xml(p).items():
                times[k] = v["seconds"]
        else:
            with p.open(encoding="utf-8") as fh:
                for row in csv.DictReader(fh):
                    times[row["fixture"]] = float(row["seconds"])
    return times


def plan(args):
    fixtures = read_list(args.list)
    times = read_times(args.times or [])
    chunks, current, total = [], [], 0.0
    for name, f in fixtures.items():
        est = times.get(name, f["runnable"] * args.per_test)
        if current and total + est > args.cap:
            chunks.append({"seconds": round(total), "test_names": current})
            current, total = [], 0.0
        current.append(name)
        total += est
    if current:
        chunks.append({"seconds": round(total), "test_names": current})
    Path(args.out).write_text(json.dumps(chunks, indent=1), encoding="utf-8")
    for i, c in enumerate(chunks, 1):
        print(f"chunk {i}: {len(c['test_names'])} fixtures, ~{c['seconds'] / 60:.1f} min")
    print(f"total ~{sum(c['seconds'] for c in chunks) / 60:.1f} min, {len(chunks)} chunks -> {args.out}")


def merge(args):
    root = ET.Element("test-runs")
    sums = {k: 0 for k in ("total", "passed", "failed", "skipped", "inconclusive")}
    duration = 0.0
    for x in args.xml:
        run = ET.parse(x).getroot()
        run.set("chunk", Path(x).name)
        for k in sums:
            sums[k] += int(run.get(k) or 0)
        duration += float(run.get("duration") or 0)
        root.append(run)
    for k, v in sums.items():
        root.set(k, str(v))
    root.set("duration", f"{duration:.1f}")
    root.set("result", "Passed" if sums["failed"] == 0 else "Failed")
    ET.ElementTree(root).write(args.out, encoding="utf-8", xml_declaration=True)
    print(f"{args.out}: {sums} in {duration / 60:.1f} min")


def first_line(case):
    msg = case.find("./failure/message")
    text = (msg.text or "") if msg is not None else ""
    return re.sub(r"\s+", " ", text).strip()[:300]


def suite_reds(tree):
    """Suites failed at their own set-up or tear-down (e.g. the run's leak check), not through a test case."""
    for suite in tree.iter("test-suite"):
        if suite.get("result") == "Failed" and suite.get("site") in ("SetUp", "TearDown"):
            yield suite


def sum_up(args):
    n = 0
    for x in args.xml:
        tree = ET.parse(x)
        for case in tree.iter("test-case"):
            if case.get("result") == "Failed":
                n += 1
                print(f"{case.get('fullname')[:180]} :: {first_line(case)}")
        for suite in suite_reds(tree):
            n += 1
            print(f"{(suite.get('fullname') or suite.get('name'))[:180]} [{suite.get('site')}] :: {first_line(suite)}")
    print(f"{n} red")


def times_csv(args):
    rows = {}
    for x in args.xml:
        rows.update(fixture_times_of_xml(x))
    with open(args.out, "w", newline="", encoding="utf-8") as fh:
        w = csv.writer(fh)
        w.writerow(["fixture", "tests", "passed", "failed", "skipped", "seconds"])
        for k, v in sorted(rows.items(), key=lambda kv: -kv[1]["seconds"]):
            w.writerow([k, v["tests"], v["passed"], v["failed"], v["skipped"], f"{v['seconds']:.1f}"])
    print(f"{args.out}: {len(rows)} fixtures, {sum(v['seconds'] for v in rows.values()) / 60:.1f} min")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    p = sub.add_parser("plan")
    p.add_argument("--list", required=True)
    p.add_argument("--times", nargs="*")
    p.add_argument("--cap", type=float, default=840)
    p.add_argument("--per-test", type=float, default=1.5)
    p.add_argument("--out", required=True)
    p.set_defaults(fn=plan)
    m = sub.add_parser("merge")
    m.add_argument("--out", required=True)
    m.add_argument("xml", nargs="+")
    m.set_defaults(fn=merge)
    s = sub.add_parser("sum")
    s.add_argument("xml", nargs="+")
    s.set_defaults(fn=sum_up)
    t = sub.add_parser("times")
    t.add_argument("--out", required=True)
    t.add_argument("xml", nargs="+")
    t.set_defaults(fn=times_csv)
    args = ap.parse_args()
    args.fn(args)


if __name__ == "__main__":
    sys.exit(main())
