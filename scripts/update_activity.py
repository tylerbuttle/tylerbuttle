"""Redraw the activity chart from GitHub's public contribution totals.

Only weekly totals are used. Repository names are never requested.
"""
import datetime
import json
import os
import pathlib
import re
import sys
import urllib.request

ROOT = pathlib.Path(__file__).resolve().parent.parent
SCRIPTS = ROOT / "scripts"
BLUE, WHITE, GREY = "#74bff8", "#f2f4f7", "#c3cad5"
QUERY = """query($login:String!){user(login:$login){contributionsCollection{
contributionCalendar{totalContributions weeks{firstDay contributionDays{contributionCount}}}}}}"""


def fetch(login, token):
    request = urllib.request.Request(
        "https://api.github.com/graphql",
        data=json.dumps({"query": QUERY, "variables": {"login": login}}).encode(),
        headers={"Authorization": f"Bearer {token}", "Content-Type": "application/json"},
    )
    with urllib.request.urlopen(request, timeout=30) as response:
        answer = json.load(response)
    if answer.get("errors"):
        sys.exit(f"GitHub returned an error: {answer['errors']}")
    calendar = answer["data"]["user"]["contributionsCollection"]["contributionCalendar"]
    weeks = [
        (w["firstDay"], sum(d["contributionCount"] for d in w["contributionDays"]))
        for w in calendar["weeks"]
    ]
    return calendar["totalContributions"], weeks


def text(value, x, y, size, fill, weight=400):
    """Draw text with the font outlines stored in the template (fixed width)."""
    scale = size / 2000
    glyphs = "".join(
        f'<use href="#g{weight}_{ord(c):x}" x="{i * 1200}"/>'
        for i, c in enumerate(value)
        if c != " "
    )
    return f'<g fill="{fill}" transform="translate({x:.1f} {y:.1f}) scale({scale:.5f} {-scale:.5f})">{glyphs}</g>'


def draw(total, weeks, suffix, box):
    weeks = weeks[-box["weeks"]:]
    x0, x1, y, size = box["x0"], box["x1"], box["y"], box["size"]
    base, height = y + 158, 92
    top = max([n for _, n in weeks] + [1])
    step = (x1 - x0) / len(weeks)
    count = f"{total:,}"
    out = text(count, x0, y + 38, size + 5, WHITE, 600)
    out += text("contributions in the last year", x0 + (len(count) + 1) * (size + 5) * 0.6, y + 38, size, GREY)
    out += f'<path d="M{x0} {base + 1}H{x1}" stroke="#fff" stroke-opacity=".25"/>'
    month, last = None, -99
    for i, (day, n) in enumerate(weeks):
        x = x0 + i * step
        h = max(2, height * n / top)
        opacity = 0.35 if n == 0 else 0.55 + 0.45 * n / top
        out += f'<rect x="{x:.1f}" y="{base - h:.1f}" width="{step * 0.72:.1f}" height="{h:.1f}" rx="2" fill="{BLUE}" fill-opacity="{opacity:.2f}"/>'
        name = datetime.date.fromisoformat(day).strftime("%b")
        if name != month and x - last > 44 and x < x1 - 26:
            if month is not None:
                out += text(name, x, base + 22, 13, GREY)
                last = x
            month = name
    note = "per week" if len(weeks) > 30 else "per week, last six months"
    out += text(note, x0, base + 46, 13, GREY)
    template = (SCRIPTS / f"activity-template{suffix}.svg").read_text()
    template = re.sub(r"<!--KEEP.*?KEEP-->", "", template, flags=re.S)
    (ROOT / "assets" / f"activity{suffix}.svg").write_text(template.replace("<!--LIVE-->", out))


def sparkline(weeks):
    marks = " ▁▂▃▄▅▆▇█"
    top = max([n for _, n in weeks] + [1])
    return "".join(marks[0 if n == 0 else max(1, round(8 * n / top))] for _, n in weeks)


def main():
    login, token = os.environ["LOGIN"], os.environ["GITHUB_TOKEN"]
    total, weeks = fetch(login, token)
    for suffix, box in json.loads((SCRIPTS / "activity-layout.json").read_text()).items():
        draw(total, weeks, suffix, box)
    block = f"```text\n{total:,} contributions in the last year, by week\n\n{sparkline(weeks[-52:])}\n```"
    readme = ROOT / "README.md"
    page = readme.read_text()
    page = re.sub(
        r"(<!-- activity:start -->\n).*?(\n<!-- activity:end -->)",
        lambda m: m.group(1) + "\n" + block + "\n" + m.group(2),
        page,
        flags=re.S,
    )
    readme.write_text(page)


if __name__ == "__main__":
    main()
