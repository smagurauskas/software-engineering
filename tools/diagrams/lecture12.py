"""Diagrams of the deployment lecture (12-deployment.qmd).

    python tools/diagrams/lecture12.py      writes assets/12-deployment/*.svg

Each function draws one diagram; its name is the file name.
"""

import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from svg import *  # noqa: E402,F403

OUT = Path(__file__).resolve().parents[2] / "assets" / "12-deployment"
DIAGRAMS = []


def diagram(f):
    DIAGRAMS.append(f)
    return f


def chain(d, boxes, y, h, fs=20, gap_labels=(), **kw):
    """Boxes in a row connected by arrows. boxes: (x, w, lines, style dict)."""
    for i, (x, w, items, style) in enumerate(boxes):
        d.box(x, y, w, h, items, fs=fs, **{**kw, **style})
        if i:
            px, pw = boxes[i - 1][0], boxes[i - 1][1]
            label = gap_labels[i - 1] if i - 1 < len(gap_labels) else None
            d.arrow(px + pw + 4, y + h / 2, x - 4, y + h / 2, label=label)


# ---------------------------------------------------------------------------
# Overview
# ---------------------------------------------------------------------------

@diagram
def overview():
    d = Drawing(1200, 380, "From code to a running service",
                "Code is built and tested into a container image, pushed to a registry and deployed. "
                "Configuration and secrets are given to the running container. Health checks decide whether "
                "it receives traffic; if not, the previous version stays.")
    y, h = 150, 76
    chain(d, [
        (20, 110, ["Code"], {}),
        (240, 160, ["Container", "image"], {"fill": BLUE_L, "stroke": BLUE}),
        (500, 130, ["Registry"], {}),
        (720, 170, ["Running", "container"], {"fill": BLUE_L, "stroke": BLUE}),
    ], y, h, gap_labels=["build, test", "push", "deploy"])
    # configuration from below
    d.box(715, 290, 180, 64, ["Configuration,", "secrets"], fs=19, fill=YELLOW_L, stroke="#d2a106")
    d.arrow(805, 288, 805, y + h + 4)
    # ready?
    cx, cy = 1000, y + h / 2
    d.raw(f'<polygon points="{cx},{cy - 50} {cx + 58},{cy} {cx},{cy + 50} {cx - 58},{cy}" '
          f'fill="{WHITE}" stroke="{INK2}" stroke-width="1.5"/>')
    d.text(cx, cy, "Ready?", fs=20, weight=600)
    d.arrow(894, cy, cx - 62, cy, label="health", lfs=16)
    d.box(1070, 40, 120, 64, ["Receives", "traffic"], fs=19, fill=GREEN_L, stroke=GREEN)
    d.box(1070, 270, 120, 84, ["Previous", "version", "stays"], fs=19, fill=RED_L, stroke=RED)
    d.path(f"M{cx},{cy - 52} L{cx},72 L1066,72", color=GREEN, arrow=True)
    d.text(cx - 10, 95, "yes", fs=17, fill=INK2, anchor="end")
    d.path(f"M{cx},{cy + 52} L{cx},312 L1066,312", color=RED, arrow=True)
    d.text(cx - 10, 290, "no", fs=17, fill=INK2, anchor="end")
    return d


# ---------------------------------------------------------------------------
# Configuration
# ---------------------------------------------------------------------------

@diagram
def sweet_spot():
    W, H = 910, 510
    L, R, T, B = 80, 870, 40, 380
    YMAX = 1.25
    code = lambda x: 0.95 * math.exp(-3.4 * x) + 0.06
    config = lambda x: 0.035 * math.exp(3.4 * x) + 0.02
    total = lambda x: code(x) + config(x)
    px = lambda x: L + x * (R - L)
    py = lambda y: B - min(y, YMAX) / YMAX * (B - T)

    def curve(f):
        pts = [f"{px(i / 200):.1f},{py(f(i / 200)):.1f}" for i in range(201) if f(i / 200) <= YMAX]
        return "M" + " L".join(pts)

    xm = min((i / 2000 for i in range(2001)), key=total)
    d = Drawing(W, H, "The configuration sweet spot",
                "Conceptual chart. As more becomes configurable, the time spent on code changes falls while the "
                "time spent finding, understanding and testing settings rises. Their total is U-shaped, lowest in "
                "the middle: the sweet spot.")
    d.arrow(L, B, R + 10, B, color=INK2, sw=1.5)
    d.arrow(L, B, L, T - 15, color=INK2, sw=1.5)
    d.text((L + R) / 2, B + 56, "Able to do anything without a code change →", fs=23)
    d.text(L, B + 24, "nothing configurable", fs=18, fill=INK2, anchor="start")
    d.text(R, B + 24, "everything configurable", fs=18, fill=INK2, anchor="end")
    d.text(L - 34, (T + B) / 2, "Time it takes to do anything →", fs=23, rotate=-90)
    d.line(px(xm), py(total(xm)), px(xm), B, color=GRID, sw=1.5, dash="4 4")
    d.path(curve(code), color=BLUE, dash="7 5")
    d.path(curve(config), color=ORANGE, dash="7 5")
    d.path(curve(total), color=INK, sw=3)
    d.lines(px(0.06), T + 20, ["Too little: every change", "is a code change"], fs=20, fill=INK2, anchor="start")
    d.lines(px(0.92), T + 20, ["Too much: the right setting is hard", "to find, every combination must work"],
            fs=20, fill=INK2, anchor="end")
    d.circle(px(xm), py(total(xm)), 8)
    d.text(px(xm), py(total(xm)) - 26, "Sweet spot", fs=26, weight=700)
    d.legend(L + 10, B + 104, [("line", INK, "total"), ("dash", BLUE, "code changes (edit, review, release)"),
                               ("dash", ORANGE, "finding and testing settings")], fs=20, gap=26)
    return d


@diagram
def worth_configuring():
    W, H = 900, 470
    L, R, T, B = 90, 860, 30, 380
    px = lambda x: L + x * (R - L)
    py = lambda y: B - y * (B - T)
    d = Drawing(W, H, "Is it worth making configurable?",
                "Conceptual chart. X: how often a value differs between deployments or changes; Y: what it costs "
                "to make it configurable. Values that change often and are cheap to support (connection strings, "
                "credentials, endpoints, timeouts) are worth configuring; values that never change (colors, sizes) "
                "are kept in code.")
    # regions split by a diagonal
    d.raw(f'<polygon points="{px(0.15)},{py(0)} {px(1)},{py(0)} {px(1)},{py(0.95)}" fill="{BLUE_L}"/>')
    d.line(px(0.15), py(0), px(1), py(0.95), color=BLUE, sw=1.5, dash="6 5")
    d.text(px(0.97), py(0.62), "worth configuring", fs=22, fill=BLUE, weight=600, anchor="end")
    d.text(px(0.03), py(0.93), "keep in code", fs=22, fill=INK2, weight=600, anchor="start")
    d.arrow(L, B, R + 10, B, color=INK2, sw=1.5)
    d.arrow(L, B, L, T - 10, color=INK2, sw=1.5)
    d.text((L + R) / 2, B + 52, "How often it differs between deployments or changes →", fs=21)
    d.text(L, B + 22, "never", fs=17, fill=INK2, anchor="start")
    d.text(R, B + 22, "every deployment", fs=17, fill=INK2, anchor="end")
    d.text(L - 36, (T + B) / 2, "Cost of making it configurable →", fs=21, rotate=-90)
    for x, y, label, side in [
        (0.93, 0.12, "connection string", "end"), (0.86, 0.32, "credentials", "end"),
        (0.74, 0.18, "API endpoint", "end"), (0.52, 0.22, "timeouts", "end"),
        (0.45, 0.72, "which payment provider", "start"),
        (0.07, 0.2, "background color", "start"), (0.05, 0.5, "button sizes", "start"),
        (0.12, 0.06, "console colors", "start"),
    ]:
        d.circle(px(x), py(y), 7, fill=INK)
        dx = -14 if side == "end" else 14
        d.text(px(x) + dx, py(y), label, fs=19, anchor=side)
    return d


@diagram
def what_to_configure():
    d = Drawing(900, 470, "What to configure",
                "Two questions decide it: does the value differ between deployments, and does it change over time? "
                "If either is yes, it is configured: credentials, connection strings, endpoints, timeouts, limits, "
                "the provider used. If both are no - colors, sizes - it stays in code.")
    L, T, S, Hh = 200, 60, 330, 175
    d.text(L + S, 22, "Differs between deployments?", fs=21, weight=600)
    d.text(L + S / 2, 48, "no", fs=18, fill=INK2)
    d.text(L + S * 1.5, 48, "yes", fs=18, fill=INK2)
    d.text(60, T + Hh, "Changes over time?", fs=21, weight=600, rotate=-90)
    d.text(L - 24, T + Hh / 2, "yes", fs=18, fill=INK2, anchor="end")
    d.text(L - 24, T + Hh * 1.5, "no", fs=18, fill=INK2, anchor="end")
    cells = [
        (0, 0, BLUE_L, BLUE, "Configure, with a default", ["timeouts, limits, page sizes", "which provider is used"]),
        (1, 0, BLUE_L, BLUE, "Configure", ["credentials (rotated)", "feature switches"]),
        (0, 1, BOX, BOXS, "Keep in code", ["background color", "button sizes, console colors"]),
        (1, 1, BLUE_L, BLUE, "Configure", ["connection strings", "API endpoints"]),
    ]
    for cx, cy, fill, stroke, head, items in cells:
        x, y = L + cx * S + 4, T + cy * Hh + 4
        d.rect(x, y, S - 8, Hh - 8, fill=fill, stroke=stroke)
        d.text(x + (S - 8) / 2, y + 36, head, fs=22, weight=700, fill=stroke if stroke != BOXS else INK)
        d.lines(x + (S - 8) / 2, y + 100, items, fs=19)
    return d


@diagram
def config_sources():
    d = Drawing(1000, 460, "Configuration sources: the later one wins",
                "Five sources stacked from lowest to highest priority: appsettings.json, "
                "appsettings.Development.json, user secrets, environment variables, command-line arguments. "
                "The key Game:WordsPerGame is 5 in appsettings.json, 3 in appsettings.Development.json and 8 in "
                "an environment variable; the highest source that sets it wins, so the value is 8.")
    layers = [
        ("appsettings.json", "5", "always"),
        ("appsettings.Development.json", "3", "per environment"),
        ("user secrets", None, "Development only"),
        ("environment variables", "8", "set by the deployment"),
        ("command-line arguments", None, "one-off overrides"),
    ]
    x, w, h, gap, bottom = 120, 470, 62, 10, 430
    d.arrow(70, bottom, 70, 40, color=INK2, sw=1.5)
    d.text(48, (bottom + 40) / 2, "priority", fs=19, fill=INK2, rotate=-90)
    tops = []
    for i, (name, value, note) in enumerate(layers):
        y = bottom - (i + 1) * (h + gap) + gap
        tops.append(y)
        sets = value is not None
        d.rect(x, y, w, h, fill=BLUE_L if sets else WHITE, stroke=BLUE if sets else BOXS,
               dash=None if sets else "6 5")
        d.text(x + 18, y + h / 2 - 10, name, fs=21, anchor="start", weight=600, mono=False)
        d.text(x + 18, y + h / 2 + 16, note, fs=16, anchor="start", fill=INK2)
        vx = x + w + 30
        if sets:
            d.box(vx, y + 10, 70, h - 20, [value], fs=22, fill=WHITE, stroke=BLUE, weight=700, mono=True)
        else:
            d.text(vx + 35, y + h / 2, "—", fs=22, fill=INK2)
    d.text(x + w + 65, tops[-1] - 20, "Game:WordsPerGame", fs=18, fill=INK2, mono=True)
    # winner
    wy = tops[3] + h / 2
    d.arrow(x + w + 104, wy, 760, wy, color=BLUE, sw=2.5)
    d.box(770, wy - 40, 210, 80, ["value used:", "8"], fs=22, fill=BLUE, stroke=BLUE, color=WHITE, weight=700)
    d.lines(875, wy + 85, ["the highest source", "that sets the key wins"], fs=17, fill=INK2)
    return d


@diagram
def environments():
    d = Drawing(900, 400, "Development vs Production environment",
                "The same build behaves differently by ASPNETCORE_ENVIRONMENT. Development (set by "
                "launchSettings.json for dotnet run) reads appsettings.json, appsettings.Development.json and user "
                "secrets and shows detailed error pages. Production, the default when nothing is set, reads only "
                "appsettings.json and shows no details.")
    cols = [(540, "Development", ["dotnet run, via", "launchSettings.json"]),
            (750, "Production", ["the default when", "nothing is set"])]
    rows = ["appsettings.json", "appsettings.Development.json", "user secrets", "detailed error pages"]
    values = [(True, True), (True, False), (True, False), (True, False)]
    for cx, head, sub in cols:
        d.box(cx - 95, 10, 190, 50, [head], fs=22, weight=700,
              fill=BLUE_L if head == "Development" else ORANGE_L, stroke=BLUE if head == "Development" else ORANGE)
        d.lines(cx, 92, sub, fs=16, fill=INK2)
    top, rh = 140, 62
    for i, row in enumerate(rows):
        y = top + i * rh
        d.line(30, y, 860, y, color=GRID, sw=1)
        d.text(40, y + rh / 2, row, fs=21, anchor="start")
        for (cx, _, _), ok in zip(cols, values[i]):
            d.badge(cx, y + rh / 2, ok, r=15)
    d.line(30, top + len(rows) * rh, 860, top + len(rows) * rh, color=GRID, sw=1)
    return d


@diagram
def env_var_names():
    d = Drawing(1150, 220, "From JSON to an environment variable",
                "The nested JSON value Database.ConnectionString becomes the configuration key "
                "Database:ConnectionString, written as the environment variable Database__ConnectionString because "
                "not every OS allows ':' in variable names.")
    d.box(10, 40, 320, 150, ['{ "Database": {', '    "ConnectionString":', '      "Host=db;..." } }'], fs=18,
          mono=True, anchor="start", fill=BOX)
    d.text(170, 18, "appsettings.json", fs=18, fill=INK2)
    d.box(420, 85, 310, 60, ["Database:ConnectionString"], fs=19, mono=True, fill=BLUE_L, stroke=BLUE)
    d.text(575, 62, "configuration key", fs=18, fill=INK2)
    d.box(820, 85, 320, 60, ["Database__ConnectionString"], fs=19, mono=True, fill=ORANGE_L, stroke=ORANGE)
    d.text(980, 62, "environment variable", fs=18, fill=INK2)
    d.arrow(334, 115, 416, 115, label="nesting", lfs=17)
    d.arrow(734, 115, 816, 115, label=": → __", lfs=19, lcolor=INK, lweight=700)
    return d


@diagram
def secrets_locations():
    d = Drawing(1100, 470, "Where secrets live",
                "Secrets are never in the Git repository. On a developer machine they are in the user secrets file "
                "outside the repository; in CI they are in the CI system's secrets, used as secrets.NAME; in "
                "production a secret manager or a mounted file gives them to the application.")
    d.box(330, 10, 440, 80, [], fill=WHITE, stroke=INK2)
    d.text(550, 36, "Git repository", fs=22, weight=700)
    d.text(550, 66, "code, appsettings.json defaults", fs=18, fill=INK2)
    d.badge(790, 50, False, r=16)
    d.text(815, 50, "never a secret here", fs=19, fill=RED, anchor="start", weight=600)
    cols = [
        (20, "Developer machine", ["user secrets file", "~/.microsoft/usersecrets/", "<id>/secrets.json"],
         ["app, Development", "environment"]),
        (390, "CI (GitHub Actions)", ["Settings → Secrets", "and variables → Actions"],
         ["${{ secrets.NAME }}", "in one step"]),
        (760, "Production", ["secret manager (Key Vault, …)", "or a mounted file", "/run/secrets/…"],
         ["app: config provider,", "AddKeyPerFile(…)"]),
    ]
    for x, head, store, user in cols:
        w = 320
        d.rect(x, 130, w, 330, fill=BOX, stroke=BOXS)
        d.text(x + w / 2, 160, head, fs=22, weight=700)
        d.box(x + 20, 190, w - 40, 110, store, fs=18, fill=YELLOW_L, stroke="#d2a106",
              mono=False)
        d.arrow(x + w / 2, 304, x + w / 2, 356)
        d.box(x + 20, 360, w - 40, 80, user, fs=18, fill=BLUE_L, stroke=BLUE)
    return d


@diagram
def options_binding():
    d = Drawing(1100, 330, "Typed options, validated at startup",
                "The Game section of appsettings.json is bound to the GameOptions class. ValidateOnStart checks its "
                "attributes when the application starts: if they pass, IOptions<GameOptions> is injected where "
                "needed; if not, the application stops at startup and lists every error.")
    d.box(10, 60, 250, 120, ['"Game": {', '  "WordsPerGame": 5', '}'], fs=18, mono=True, anchor="start")
    d.text(135, 40, "configuration", fs=17, fill=INK2)
    d.box(330, 60, 290, 120, ["class GameOptions", "[Range(1, 20)]", "int WordsPerGame"], fs=18, mono=True,
          fill=BLUE_L, stroke=BLUE, anchor="start")
    d.text(475, 40, "typed class", fs=17, fill=INK2)
    d.arrow(264, 120, 326, 120, label="Bind", lfs=17)
    cx, cy = 720, 120
    d.raw(f'<polygon points="{cx},{cy - 58} {cx + 66},{cy} {cx},{cy + 58} {cx - 66},{cy}" '
          f'fill="{WHITE}" stroke="{INK2}" stroke-width="1.5"/>')
    d.lines(cx, cy, ["valid at", "startup?"], fs=18, weight=600)
    d.arrow(624, cy, cx - 70, cy)
    d.box(860, 75, 230, 90, ["IOptions<GameOptions>", "injected where needed"], fs=17, fill=GREEN_L, stroke=GREEN)
    d.arrow(cx + 70, cy, 856, cy, label="yes", lfs=17)
    d.box(590, 230, 260, 90, ["app stops at startup,", "lists every error"], fs=18, fill=RED_L, stroke=RED)
    d.arrow(cx, cy + 62, cx, 226, label="no", loff=(16, 0), lanchor="start", lfs=17)
    return d


# ---------------------------------------------------------------------------
# Containers
# ---------------------------------------------------------------------------

@diagram
def container_contents():
    d = Drawing(900, 400, "What a container image packages",
                "The image packages everything above the kernel: the application, the .NET runtime, system "
                "packages like openssl and ICU, and the operating system userland. The Linux kernel belongs to the "
                "host and is shared by all containers.")
    d.rect(150, 20, 600, 290, fill=WHITE, stroke=BLUE, sw=2.5, r=12)
    d.text(170, 46, "container image", fs=20, fill=BLUE, weight=700, anchor="start")
    rows = [("WordGame.Api", "your application", BLUE_L, BLUE),
            (".NET runtime", "ASP.NET Core 10", BLUE_L, BLUE),
            ("system packages", "openssl, ICU, tzdata, …", BLUE_L, BLUE),
            ("OS userland", "Ubuntu files: libc, shell, …", BLUE_L, BLUE)]
    for i, (name, sub, fill, stroke) in enumerate(rows):
        y = 70 + i * 58
        d.rect(175, y, 550, 50, fill=fill, stroke=stroke, r=6)
        d.text(195, y + 25, name, fs=21, weight=600, anchor="start")
        d.text(705, y + 25, sub, fs=18, fill=INK2, anchor="end")
    d.box(60, 325, 780, 60, ["Linux kernel — belongs to the host, shared by all containers"], fs=20,
          fill=BOX, stroke=INK2)
    return d


@diagram
def image_registry_container():
    d = Drawing(1150, 300, "Dockerfile, image, registry, container",
                "A Dockerfile is built into an image, the image is pushed to a registry, and servers pull it from "
                "there. Every running copy of the image is a container: one image, many containers.")
    d.box(10, 110, 150, 80, ["Dockerfile"], fs=21, mono=True)
    d.box(240, 100, 230, 100, ["image", "wordgame-api:3f9c2e1"], fs=18, fill=BLUE_L, stroke=BLUE)
    d.box(540, 100, 190, 100, ["registry", "ghcr.io, Docker Hub"], fs=18)
    d.arrow(164, 150, 236, 150, label="build")
    d.arrow(474, 150, 536, 150, label="push")
    d.rect(800, 20, 340, 260, fill=WHITE, stroke=INK2)
    d.text(970, 46, "server", fs=20, weight=700)
    for i in range(3):
        d.box(830, 72 + i * 66, 280, 54, [f"container {i + 1}"], fs=19, fill=ORANGE_L, stroke=ORANGE)
    d.arrow(734, 150, 796, 150, label="pull")
    d.text(970, 300 - 12, "one image → many containers", fs=17, fill=INK2, italic=True)
    return d


def _stack(d, x, w, bottom, rows, h=48, gap=6):
    """Rows from the bottom up: (label, fill, stroke, dash, columns)."""
    y = bottom
    for row in rows:
        label, fill, stroke = row[:3]
        dash = row[3] if len(row) > 3 else None
        cols = row[4] if len(row) > 4 else 1
        y -= h
        cw = (w - (cols - 1) * gap) / cols
        for c in range(cols):
            lab = label[c] if isinstance(label, list) else label
            d.box(x + c * (cw + gap), y, cw, h, lab if isinstance(lab, list) else [lab], fs=17, fill=fill,
                  stroke=stroke, dash=dash, r=5)
        y -= gap
    return y


@diagram
def vm_vs_container():
    d = Drawing(1150, 470, "Virtual machines vs containers",
                "Virtual machines each run their own guest kernel on a hypervisor: strong isolation, gigabytes, "
                "seconds to minutes to start. Containers share the host's kernel through a container engine: "
                "megabytes, milliseconds to start. On macOS and Windows the containers run inside a hidden Linux VM.")
    hw = ("hardware", BOX, INK2)
    _stack(d, 20, 340, 390, [
        hw, ("hypervisor", BOX, INK2),
        (["guest OS + kernel", "guest OS + kernel"], ORANGE_L, ORANGE, None, 2),
        (["libraries", "libraries"], ORANGE_L, ORANGE, None, 2),
        (["app", "app"], ORANGE_L, ORANGE, None, 2),
    ])
    _stack(d, 400, 340, 390, [
        hw, ("Linux + its kernel", BOX, INK2), ("container engine", BOX, INK2),
        (["libs", "libs", "libs"], BLUE_L, BLUE, None, 3),
        (["app", "app", "app"], BLUE_L, BLUE, None, 3),
    ])
    _stack(d, 790, 340, 390, [
        hw, ("macOS / Windows", BOX, INK2), ("hidden Linux VM + kernel", WHITE, INK2, "6 4"),
        ("container engine", BOX, INK2),
        (["libs", "libs", "libs"], BLUE_L, BLUE, None, 3),
        (["app", "app", "app"], BLUE_L, BLUE, None, 3),
    ], h=40)
    for x, head, sub in [(190, "Virtual machines", "GBs · starts in seconds to minutes"),
                         (570, "Containers on Linux", "MBs · starts in milliseconds"),
                         (960, "Containers on macOS/Windows", "the same, inside a Linux VM")]:
        d.text(x, 418, head, fs=21, weight=700)
        d.text(x, 448, sub, fs=17, fill=INK2)
    return d


@diagram
def multi_stage():
    d = Drawing(1050, 440, "A multi-stage build",
                "The build stage, based on the SDK image of about 900 MB, contains the SDK, the source code, "
                "restored packages and the published application. Only the published application is copied into "
                "the final image, based on the runtime image: 237 MB in total. Box heights are to scale.")
    bottom, scale = 400, 330 / 911
    hb, hf = 911 * scale, 237 * scale
    d.rect(40, bottom - hb, 400, hb, fill=BOX, stroke=INK2)
    d.text(240, bottom - hb + 26, "build stage — sdk:10.0", fs=21, weight=700)
    d.text(240, bottom - hb + 54, "≈ 900 MB, never shipped", fs=17, fill=INK2)
    for i, item in enumerate(["SDK: compiler, MSBuild, tools", "source code", "obj/, NuGet packages"]):
        d.box(70, bottom - hb + 80 + i * 56, 340, 46, [item], fs=18, fill=WHITE, stroke=BOXS, r=5)
    d.box(70, bottom - 62, 340, 46, ["/app — the published app"], fs=18, fill=BLUE_L, stroke=BLUE, r=5,
          weight=600)
    d.rect(620, bottom - hf, 400, hf, fill=BLUE_L, stroke=BLUE)
    d.text(820, bottom - hf - 48, "final image — aspnet:10.0", fs=21, weight=700)
    d.text(820, bottom - hf - 20, "237 MB: runtime + app, shipped", fs=17, fill=INK2)
    d.box(650, bottom - hf + 8, 340, 34, [".NET runtime"], fs=17, fill=WHITE, stroke=BOXS, r=5)
    d.box(650, bottom - 46, 340, 36, ["/app"], fs=18, fill=WHITE, stroke=BLUE, r=5, weight=600)
    d.arrow(414, bottom - 39, 646, bottom - 28, color=BLUE, sw=2.5)
    d.lines(530, bottom - 90, ["COPY", "--from=build", "/app"], fs=16, fill=BLUE, mono=True)
    d.line(20, bottom, 1040, bottom, color=INK2, sw=1.5)
    d.text(1040, bottom + 22, "heights to scale", fs=15, fill=INK2, anchor="end", italic=True)
    return d


@diagram
def dockerignore():
    d = Drawing(1000, 400, "What .dockerignore keeps out of the build",
                "Of the project folder, Dockerfile and WordGame.Api source are sent to the builder. bin/, obj/, "
                "the test project, .git and local secrets are excluded by .dockerignore.")
    items = [("Dockerfile", True), ("WordGame.Api/  (source)", True), ("WordGame.Api/bin/, obj/", False),
             ("WordGame.Api.Tests/", False), (".git/", False), ("secrets.json, .env", False), ("TestResults/", False)]
    d.rect(20, 20, 470, 360, fill=WHITE, stroke=INK2)
    d.text(40, 46, "12-deployment/", fs=20, mono=True, anchor="start", weight=600)
    for i, (name, keep) in enumerate(items):
        y = 90 + i * 42
        d.badge(60, y, keep, r=12)
        d.text(84, y, name, fs=19, mono=True, anchor="start", fill=INK if keep else INK2)
        if not keep:
            d.line(84, y, 84 + len(name) * 10.4, y, color=INK2, sw=1.2)
    d.box(640, 130, 330, 140, ["builder", "(sees only the", "build context)"], fs=20, fill=BLUE_L, stroke=BLUE)
    d.arrow(494, 200, 636, 200, label=["build", "context"], lfs=17, loff=(0, -30))
    return d


DOCKERFILE_ROWS = [
    ("FROM sdk:10.0", "base image layers"),
    ("WORKDIR /src", "empty /src folder"),
    ("COPY *.csproj", "the project file"),
    ("RUN dotnet restore", "NuGet packages"),
    ("COPY WordGame.Api/", "the source code"),
    ("RUN dotnet publish", "the published app"),
]


@diagram
def layers():
    d = Drawing(1000, 450, "Each instruction creates a layer",
                "Read from the bottom up: each Dockerfile instruction that changes files creates a layer on top of "
                "the previous one. The image is the stack of these layers.")
    h, gap, bottom = 52, 10, 420
    d.text(200, 20, "Dockerfile", fs=20, weight=700)
    d.text(720, 20, "image = stack of layers", fs=20, weight=700)
    for i, (instr, content) in enumerate(DOCKERFILE_ROWS):
        y = bottom - (i + 1) * (h + gap) + gap
        d.box(40, y, 320, h, [instr], fs=19, mono=True, anchor="start")
        d.box(520, y, 400, h, [content], fs=19, fill=BLUE_L, stroke=BLUE, r=4)
        d.arrow(364, y + h / 2, 516, y + h / 2)
    d.arrow(960, bottom, 960, 50, color=INK2, sw=1.5)
    d.text(985, 240, "built in this order", fs=16, fill=INK2, rotate=-90)
    return d


@diagram
def cache_two_stacks():
    d = Drawing(1100, 480, "Rebuild after one code change: the order of instructions matters",
                "After a one-line change to Program.cs, the ordered Dockerfile reuses the restore layer and rebuilds "
                "only the source copy and publish: 2.5 s. The naive Dockerfile copies everything at once, so the "
                "change invalidates the copy and the publish, which restores all packages again: 8.1 s.")
    h, gap, bottom = 52, 9, 400

    def stack(x, rows, title):
        d.text(x + 210, 20, title, fs=21, weight=700)
        for i, (instr, ok, note) in enumerate(rows):
            y = bottom - (i + 1) * (h + gap) + gap
            d.box(x, y, 420, h, [instr], fs=18, mono=True, anchor="start", fill=GREEN_L if ok else RED_L,
                  stroke=GREEN if ok else RED, r=5, pad=52)
            d.badge(x + 26, y + h / 2, ok, r=12)
            d.text(x + 408, y + h / 2, note, fs=17, anchor="end", fill=INK2)
        return bottom - len(rows) * (h + gap) + gap

    stack(30, [("FROM sdk:10.0", True, "cached"), ("WORKDIR /src", True, "cached"),
               ("COPY *.csproj", True, "cached"), ("RUN dotnet restore", True, "cached"),
               ("COPY WordGame.Api/", False, "changed"), ("RUN dotnet publish", False, "2.5 s")],
          "Dockerfile: dependencies first")
    stack(620, [("FROM sdk:10.0", True, "cached"), ("WORKDIR /src", True, "cached"),
                ("COPY . .", False, "changed"), ("RUN dotnet publish", False, "8.1 s")],
          "Dockerfile.naive: everything at once")
    d.lines(830, 115, ["restores all packages", "again, on every change"], fs=17, fill=RED, italic=True)
    d.text(240, 440, "rebuild: 2.5 s", fs=24, weight=700)
    d.text(830, 440, "rebuild: 8.1 s", fs=24, weight=700, fill=RED)
    return d


@diagram
def cache_key():
    d = Drawing(1100, 380, "How the builder decides to reuse a layer",
                "The cache key of an instruction is made of the parent layer, the instruction's text with its ARG "
                "values, and for COPY and ADD a checksum of the copied files. If a layer with the same key was "
                "built before, it is reused; if not, the instruction runs, and every layer after it is rebuilt too.")
    inputs = ["parent layer (everything before)", "instruction text + ARG values",
              "COPY/ADD: checksum of the files"]
    for i, s in enumerate(inputs):
        y = 40 + i * 100
        d.box(10, y, 330, 70, [s], fs=18)
        d.path(f"M344,{y + 35} C390,{y + 35} 380,190 426,190", color=LINE, arrow=True)
    d.text(370, 168, "+", fs=26, fill=INK2)
    d.box(430, 155, 150, 70, ["cache key"], fs=21, weight=700, fill=YELLOW_L, stroke="#d2a106")
    cx, cy = 700, 190
    d.raw(f'<polygon points="{cx},{cy - 62} {cx + 80},{cy} {cx},{cy + 62} {cx - 80},{cy}" '
          f'fill="{WHITE}" stroke="{INK2}" stroke-width="1.5"/>')
    d.lines(cx, cy, ["built", "before?"], fs=19, weight=600)
    d.arrow(584, cy, cx - 84, cy)
    d.box(850, 40, 240, 80, ["reuse it: CACHED", "(the step is not run)"], fs=18, fill=GREEN_L, stroke=GREEN)
    d.path(f"M{cx},{cy - 64} L{cx},80 L846,80", color=GREEN, arrow=True)
    d.text(cx - 10, 100, "yes", fs=17, fill=INK2, anchor="end")
    d.box(850, 255, 240, 100, ["run it — and every", "layer after it is", "rebuilt too"], fs=18, fill=RED_L,
          stroke=RED)
    d.path(f"M{cx},{cy + 64} L{cx},305 L846,305", color=RED, arrow=True)
    d.text(cx - 10, 285, "no", fs=17, fill=INK2, anchor="end")
    return d


@diagram
def cache_across_machines():
    d = Drawing(1100, 190, "The cache is per builder",
                "A developer machine keeps its build cache between builds. A fresh CI runner starts with an empty "
                "cache, unless the cache is exported to and imported from a shared cache, such as GitHub Actions' "
                "cache (type=gha).")
    d.box(20, 40, 280, 110, ["developer machine", "cache kept between builds"], fs=19, fill=GREEN_L,
          stroke=GREEN)
    d.badge(290, 40, True, r=14)
    d.box(370, 40, 280, 110, ["fresh CI runner", "empty cache every run"], fs=19, fill=RED_L, stroke=RED)
    d.badge(640, 40, False, r=14)
    d.box(820, 40, 270, 110, ["shared cache", "GitHub Actions cache", "type=gha"], fs=18, fill=BLUE_L,
          stroke=BLUE)
    d.arrow(654, 72, 816, 72, color=BLUE, label="cache-to", lfs=16)
    d.arrow(816, 120, 654, 120, color=BLUE, label="cache-from (next run)", lfs=16, loff=(0, 16))
    return d


@diagram
def tags_digests():
    d = Drawing(1000, 330, "Tags move, digests do not",
                "The tag latest pointed to image A yesterday and points to image B today. A digest, "
                "sha256:8c6e..., and a tag with the commit SHA by convention always identify the same image.")
    d.box(560, 40, 400, 90, ["image A", "built Monday from commit 3f9c2e1"], fs=19, fill=BLUE_L, stroke=BLUE)
    d.box(560, 200, 400, 90, ["image B", "built Tuesday from commit a71d0b4"], fs=19, fill=ORANGE_L,
          stroke=ORANGE)
    d.box(20, 20, 300, 50, ["@sha256:8c6e…"], fs=19, mono=True)
    d.arrow(324, 45, 556, 70, color=BLUE, label="always A", lfs=16, loff=(0, -14))
    d.box(20, 100, 300, 50, [":3f9c2e1"], fs=19, mono=True)
    d.arrow(324, 125, 556, 100, color=BLUE, label="by convention, always A", lfs=16, loff=(0, 16))
    d.box(20, 225, 300, 50, [":latest"], fs=19, mono=True, fill=YELLOW_L, stroke="#d2a106")
    d.arrow(324, 250, 556, 115, color=LINE, dash="6 5", label="yesterday", lfs=16, loff=(-20, -4), lpos=0.4)
    d.arrow(324, 250, 556, 245, color=ORANGE, sw=2.5, label="today", lfs=16, loff=(0, 14))
    return d


@diagram
def compose_topology():
    d = Drawing(1100, 420, "What compose.yaml starts",
                "On the host, port 8080 leads to the api container. The api and db containers share a network "
                "created by compose, where the api reaches the database as db:5432. The database port is not "
                "published to the host. The database files are kept in the db-data volume. The api starts only "
                "once the database is healthy.")
    d.rect(10, 10, 1080, 400, fill=WHITE, stroke=INK2)
    d.text(30, 36, "host machine", fs=20, weight=700, anchor="start")
    d.box(30, 150, 160, 70, ["localhost", ":8080"], fs=19, mono=True)
    d.rect(230, 60, 660, 270, fill=BOX, stroke=INK2, dash="7 5")
    d.text(250, 86, "network created by compose", fs=18, fill=INK2, anchor="start", italic=True)
    d.box(250, 110, 230, 150, ["api", "wordgame-api", "port 8080"], fs=19, fill=BLUE_L, stroke=BLUE)
    d.box(640, 110, 230, 150, ["db", "postgres:17-alpine", "port 5432", "healthcheck"], fs=19,
          fill=ORANGE_L, stroke=ORANGE)
    d.arrow(194, 185, 246, 185, color=BLUE, sw=2.5)
    d.arrow(484, 160, 636, 160, label="db:5432", lfs=17, loff=(0, -14))
    d.arrow(636, 215, 484, 215, color=INK2, dash="5 4", label=["healthy →", "start api"], lfs=16,
            loff=(0, 30))
    # volume cylinder
    vx, vy = 930, 140
    d.raw(f'<path d="M{vx},{vy} v80 a60,16 0 0 0 120,0 v-80" fill="{YELLOW_L}" stroke="#d2a106" stroke-width="1.5"/>'
          f'<ellipse cx="{vx + 60}" cy="{vy}" rx="60" ry="16" fill="{YELLOW_L}" stroke="#d2a106" stroke-width="1.5"/>')
    d.lines(vx + 60, vy + 50, ["volume", "db-data"], fs=17)
    d.arrow(874, 185, 926, 185, color="#d2a106")
    d.lines(990, 280, ["data survives", "the container"], fs=15, fill=INK2)
    d.badge(730, 345, False, r=13)
    d.text(752, 345, "port 5432 not published to the host", fs=17, fill=INK2, anchor="start")
    return d


# ---------------------------------------------------------------------------
# Making sure it starts up
# ---------------------------------------------------------------------------

@diagram
def startup_timeline():
    d = Drawing(1150, 400, "What happens when the application starts",
                "Container starts, options are validated, migrations are applied, the server listens, the "
                "application is live, then ready, then it gets traffic. Each failure stops it at its step: wrong CPU "
                "architecture at the start, invalid configuration at validation, an unreachable database at "
                "migrations, a taken port at listening; a database that goes down later makes it not ready.")
    steps = ["container starts", "options validated", "migrations applied", "server listens", "live",
             "ready", "gets traffic"]
    fails = ["wrong CPU architecture: exec format error", "missing / invalid config: exits, lists errors",
             "database unreachable: exits", "port already taken: exits", None,
             "database down later: no traffic", None]
    w, gap, y = 140, 20, 110
    for i, s in enumerate(steps):
        x = 10 + i * (w + gap)
        last = i == len(steps) - 1
        d.box(x, y, w, 76, s.split(" ", 1) if " " in s else [s], fs=18,
              fill=GREEN_L if last else BLUE_L, stroke=GREEN if last else BLUE)
        if i:
            d.arrow(x - gap + 2, y + 38, x - 3, y + 38)
        if fails[i]:
            d.line(x + w / 2, y + 80, x + w / 2, 236 + (i % 2) * 70, color=RED, sw=1.5, dash="4 4")
            d.badge(x + w / 2, 236 + (i % 2) * 70, False, r=12)
            words = fails[i].split(": ")
            d.lines(x + w / 2, 236 + (i % 2) * 70 + 40, [words[0] + ":", words[1]] if len(words) > 1 else words,
                    fs=15, fill=INK)
    d.text(575, 40, "each problem stops the start at its step — before users see it", fs=20, fill=INK2,
           italic=True)
    return d


@diagram
def fail_fast_cost():
    W, H = 900, 420
    L, R, T, B = 80, 860, 40, 340
    px = lambda x: L + x * (R - L)
    py = lambda y: B - y * (B - T)
    d = Drawing(W, H, "The later a configuration error is found, the more it costs",
                "Conceptual chart. Found at startup, the deployment stops and the old version keeps serving. Found "
                "by the first request that needs it, users get errors. Found hours later by a user, much more is "
                "affected.")
    d.arrow(L, B, R + 10, B, color=INK2, sw=1.5)
    d.arrow(L, B, L, T - 10, color=INK2, sw=1.5)
    d.text((L + R) / 2, B + 52, "When the configuration error is noticed →", fs=21)
    d.text(L - 36, (T + B) / 2, "Damage →", fs=21, rotate=-90)
    pts = [f"{px(i / 100):.1f},{py(0.06 + 0.86 * (i / 100) ** 1.6):.1f}" for i in range(101)]
    d.path("M" + " L".join(pts), color=INK, sw=3)
    for x, label, sub, anchor, dx, oy in [
        (0.03, "at startup", ["deployment stops,", "old version keeps serving"], "start", 0, -120),
        (0.45, "first request that needs it", ["users get errors"], "start", 20, 40),
        (0.95, "hours later, by a user", ["data and trust affected"], "end", -24, 150)]:
        y = 0.06 + 0.86 * x ** 1.6
        d.circle(px(x), py(y), 9, fill=GREEN if x < 0.1 else (ORANGE if x < 0.5 else RED))
        d.text(px(x) + dx, py(y) + oy, label, fs=20, weight=700, anchor=anchor)
        d.lines(px(x) + dx, py(y) + oy + 26 + 11 * (len(sub) - 1), sub, fs=17, fill=INK2, anchor=anchor)
    d.text(px(0.03), B + 22, "ValidateOnStart", fs=17, mono=True, fill=GREEN, anchor="start")
    return d


@diagram
def migration_race():
    d = Drawing(1100, 340, "Migrating on startup vs a separate step",
                "Left: three instances starting at once all try to migrate the same database at the same time. "
                "Right: a migration bundle runs once in the deployment, then the instances start against the "
                "already migrated database.")
    d.text(260, 22, "migrate on startup", fs=21, weight=700)
    d.text(820, 22, "separate migration step", fs=21, weight=700)
    db = lambda x, y: d.box(x, y, 160, 70, ["database"], fs=19, fill=ORANGE_L, stroke=ORANGE)
    db(180, 250)
    for i in range(3):
        x = 20 + i * 170
        d.box(x, 60, 150, 60, [f"instance {i + 1}"], fs=18, fill=BLUE_L, stroke=BLUE)
        d.arrow(x + 75, 124, 200 + i * 60, 246, color=RED)
    d.badge(370, 285, False, r=14)
    d.text(392, 285, "all migrate at once", fs=17, fill=RED, anchor="start", weight=600)
    d.line(550, 40, 550, 320, color=GRID, sw=1.5)
    d.box(600, 60, 230, 60, ["1. migration bundle", "(runs once)"], fs=17, fill=YELLOW_L, stroke="#d2a106")
    db(740, 250)
    d.arrow(715, 124, 790, 246, color=GREEN)
    d.box(880, 60, 200, 60, ["2. instances start"], fs=17, fill=BLUE_L, stroke=BLUE)
    d.arrow(980, 124, 880, 246, color=GREEN)
    d.badge(980, 200, True, r=14)
    return d


@diagram
def live_ready():
    d = Drawing(1000, 420, "Liveness and readiness",
                "Live and ready: the instance gets traffic. Live but not ready: it keeps running but gets no traffic "
                "until it is ready. Not live: the platform restarts it.")
    L, T, CW, RH = 220, 60, 380, 130
    d.text(L + CW / 2, 30, "ready", fs=21, weight=700)
    d.text(L + CW * 1.5, 30, "not ready", fs=21, weight=700)
    d.text(L - 30, T + RH / 2, "live", fs=21, weight=700, anchor="end")
    d.text(L - 30, T + RH * 1.5 + 10, "not live", fs=21, weight=700, anchor="end")
    d.box(L + 4, T + 4, CW - 8, RH - 8, ["gets traffic"], fs=22, fill=GREEN_L, stroke=GREEN, weight=600)
    d.box(L + CW + 4, T + 4, CW - 8, RH - 8, ["keeps running,", "gets no traffic until ready"], fs=20,
          fill=YELLOW_L, stroke="#d2a106")
    d.box(L + 4, T + RH + 4, CW * 2 - 8, RH + 12, ["restarted by the platform"], fs=22, fill=RED_L, stroke=RED,
          weight=600)
    d.lines(L + CW, T + RH * 2 + 70, ["/health/live: the process answers",
                                      "/health/ready: … and the database is reachable"], fs=18, fill=INK2)
    return d


@diagram
def db_outage():
    d = Drawing(1100, 340, "A short database outage, two ways",
                "If the liveness check includes the database, a short database outage makes the platform restart "
                "every instance, which fixes nothing and turns it into a full outage. If only the readiness check "
                "includes it, the instances stop getting traffic and come back as soon as the database does.")
    X0, X1 = 330, 1080
    d.rect(560, 30, 230, 300, fill=RED_L, stroke=RED_L, r=0)
    d.text(675, 50, "database down", fs=18, fill=RED, weight=600)
    for row, (head, sub, segs, ok) in enumerate([
        ("liveness includes", ["the database"],
         [(X0, 560, "serving", GREEN_L, GREEN), (560, 940, "restarting all instances…", RED_L, RED),
          (940, X1, "serving", GREEN_L, GREEN)], False),
        ("only readiness", ["includes it"],
         [(X0, 560, "serving", GREEN_L, GREEN), (560, 790, "not ready", YELLOW_L, "#d2a106"),
          (790, X1, "serving", GREEN_L, GREEN)], True),
    ]):
        y = 90 + row * 120
        d.badge(30, y + 35, ok, r=14)
        d.text(56, y + 22, head, fs=19, weight=700, anchor="start")
        d.lines(56, y + 50, sub, fs=19, anchor="start", weight=700)
        for a, b, label, fill, stroke in segs:
            d.box(a, y, b - a - 4, 70, [label], fs=17, fill=fill, stroke=stroke, r=4)
    d.arrow(X0, 320, X1 + 10, 320, color=INK2, sw=1.5)
    d.text(X1, 304, "time", fs=16, fill=INK2, anchor="end")
    return d


@diagram
def depends_on():
    d = Drawing(1100, 330, "Starting the API before the database is ready",
                "The database container starts at once but accepts connections only a few seconds later. Without "
                "a health condition the API starts immediately, its migration cannot connect and it exits. With "
                "depends_on condition service_healthy the API starts only after the database is healthy.")
    X0, X1, t_ready = 300, 1080, 640
    rows = [
        ("db", [(X0, t_ready, "starting…", BOX, BOXS), (t_ready, X1, "accepts connections (healthy)", ORANGE_L,
                                                         ORANGE)], None),
        ("api, no condition", [(X0 + 20, X0 + 260, "start → migrate", BLUE_L, BLUE)], False),
        ("api, service_healthy", [(t_ready + 10, X1, "start → migrate → ready", BLUE_L, BLUE)], True),
    ]
    for i, (name, segs, ok) in enumerate(rows):
        y = 40 + i * 90
        d.text(20, y + 30, name, fs=19, weight=700, anchor="start")
        for a, b, label, fill, stroke in segs:
            d.box(a, y, b - a, 60, [label], fs=17, fill=fill, stroke=stroke, r=4)
        if ok is False:
            d.badge(X0 + 290, y + 30, False, r=14)
            d.text(X0 + 315, y + 30, "connection refused, exits", fs=17, fill=RED, anchor="start")
        if ok:
            d.badge(X1 - 20, y - 6, True, r=12)
    d.line(t_ready, 30, t_ready, 300, color=INK2, sw=1.5, dash="5 4")
    d.arrow(X0, 310, X1 + 10, 310, color=INK2, sw=1.5)
    d.text(X1, 294, "time", fs=16, fill=INK2, anchor="end")
    return d


@diagram
def test_levels():
    d = Drawing(1100, 310, "What each kind of test catches",
                "Unit tests run single classes and catch logic errors. Integration tests run the application in "
                "memory and catch API contract and configuration binding errors. The smoke test runs the real image "
                "with compose and a real PostgreSQL and catches Dockerfile, image, configuration, migration, port "
                "and network errors.")
    cols = [("unit tests", "a class, in memory", ["logic errors"], BOX, BOXS),
            ("integration tests", "the app in memory", ["API contract", "config binding", "startup validation"],
             BLUE_L, BLUE),
            ("smoke test", "the real image + compose + Postgres",
             ["Dockerfile, image", "config given by compose", "migrations, real DB", "ports, network"],
             ORANGE_L, ORANGE)]
    for i, (head, runs, catches, fill, stroke) in enumerate(cols):
        x = 20 + i * 360
        d.rect(x, 20, 340, 260, fill=fill, stroke=stroke)
        d.text(x + 170, 52, head, fs=23, weight=700)
        d.text(x + 170, 84, runs, fs=17, fill=INK2)
        d.line(x + 20, 108, x + 320, 108, color=stroke, sw=1)
        d.text(x + 170, 132, "catches:", fs=17, fill=INK2, italic=True)
        d.lines(x + 170, 160 + (len(catches) - 1) * 14, catches, fs=20, lh=1.4)
    d.text(560, 298, "slower, and closer to production →", fs=16, fill=INK2, italic=True)
    return d


# ---------------------------------------------------------------------------
# CI/CD
# ---------------------------------------------------------------------------

@diagram
def ci_cd_pipeline():
    d = Drawing(1150, 330, "A CI/CD pipeline",
                "Continuous integration: a commit is built, tested and analyzed; on failure the developer gets "
                "feedback. Continuous delivery/deployment: the image is published, deployed to staging and tested, "
                "then deployed to production; if staging fails it is not promoted, if production is unhealthy it is "
                "rolled back.")
    y, h = 130, 70
    steps = [(10, 120, ["commit"], BOX, BOXS), (170, 150, ["build, test,", "analyze"], BLUE_L, BLUE),
             (360, 140, ["publish", "image"], ORANGE_L, ORANGE), (540, 140, ["deploy to", "staging"], ORANGE_L,
                                                                       ORANGE),
             (720, 140, ["smoke, accep-", "tance tests"], ORANGE_L, ORANGE),
             (900, 140, ["deploy to", "production"], ORANGE_L, ORANGE)]
    for i, (x, w, items, fill, stroke) in enumerate(steps):
        d.box(x, y, w, h, items, fs=18, fill=fill, stroke=stroke)
        if i:
            px = steps[i - 1][0] + steps[i - 1][1]
            d.arrow(px + 3, y + h / 2, x - 3, y + h / 2, color=GREEN if i in (2, 5) else LINE)
    d.badge(1080, y + h / 2, True, r=16)
    d.arrow(1043, y + h / 2, 1060, y + h / 2, color=GREEN)
    for x, label in [(245, "feedback to the developer"), (790, "not promoted"), (970, "roll back")]:
        d.arrow(x, y + h + 4, x, 270, color=RED, dash="5 4")
        d.badge(x, 286, False, r=12)
        d.text(x, 316, label, fs=16, fill=RED)
    d.rect(130, 20, 210, 50, fill=BLUE_L, stroke=BLUE, r=6)
    d.lines(235, 45, ["continuous", "integration"], fs=16, weight=700, fill=BLUE, lh=1.1)
    d.rect(350, 20, 700, 50, fill=ORANGE_L, stroke=ORANGE, r=6)
    d.text(700, 45, "continuous delivery / deployment", fs=17, weight=700, fill="#b4541f")
    return d


@diagram
def trunk_based():
    d = Drawing(1100, 390, "Short-lived branches vs a long-lived branch",
                "Trunk-based: many small branches leave main and merge back within hours to a day. A long-lived "
                "feature branch drifts away from main for weeks while others keep merging, and merging it back "
                "becomes a project of its own with many conflicts.")
    d.text(20, 24, "trunk-based: small branches, merged within hours", fs=20, weight=700, anchor="start")
    y = 120
    d.line(20, y, 1080, y, color=INK, sw=4)
    d.text(1080, y + 24, "main", fs=17, fill=INK2, anchor="end", mono=True)
    for i in range(8):
        x = 60 + i * 125
        d.path(f"M{x},{y} C{x + 15},{y - 50} {x + 70},{y - 50} {x + 85},{y}", color=BLUE, sw=2.5)
        d.circle(x + 85, y, 6, fill=BLUE)
    d.text(20, 214, "long-lived branch: weeks of drift, then one painful merge", fs=20, weight=700,
           anchor="start")
    y2 = 270
    d.line(20, y2, 1080, y2, color=INK, sw=4)
    d.text(1080, y2 + 24, "main", fs=17, fill=INK2, anchor="end", mono=True)
    for i in range(9):
        d.circle(140 + i * 95, y2, 6, fill=INK2)
    d.path(f"M80,{y2} C120,{y2 + 70} 200,{y2 + 80} 300,{y2 + 80} L800,{y2 + 80} C900,{y2 + 80} 940,{y2 + 40} "
           f"960,{y2 + 4}", color=ORANGE, sw=2.5)
    d.text(540, y2 + 100, "feature branch", fs=17, fill=ORANGE)
    d.badge(990, y2 + 52, False, r=14)
    d.text(1012, y2 + 52, "conflicts", fs=17, fill=RED, anchor="start")
    return d


@diagram
def actions_structure():
    d = Drawing(1100, 400, "Workflow, jobs and steps",
                "A workflow file is started by events. It contains jobs; each job runs on its own fresh runner, and "
                "jobs run in parallel unless one needs another. A job is a sequence of steps: shell commands or "
                "actions; a failing step fails the job.")
    d.rect(10, 10, 1080, 380, fill=WHITE, stroke=INK2)
    d.text(30, 38, ".github/workflows/ci.yml", fs=20, weight=700, mono=True, anchor="start")
    d.text(1070, 38, "on: push, pull_request", fs=18, mono=True, fill=INK2, anchor="end")
    jobs = [(40, "job: test", "runner 1"), (400, "job: render", "runner 2"), (760, "job: deploy", "runner 3")]
    for x, name, runner in jobs:
        d.rect(x, 70, 300, 250, fill=BLUE_L, stroke=BLUE)
        d.text(x + 150, 96, name, fs=20, weight=700, mono=True)
        d.text(x + 150, 122, f"fresh VM: {runner}", fs=16, fill=INK2)
        for i, step in enumerate(["uses: actions/checkout", "run: dotnet build", "run: dotnet test"]):
            d.box(x + 20, 140 + i * 60, 260, 46, [step], fs=16, mono=True, fill=WHITE, stroke=BLUE, r=4)
            if i:
                d.arrow(x + 150, 140 + i * 60 - 13, x + 150, 140 + i * 60 - 2, sw=1.5)
    d.path("M190,324 L190,350 L910,350 L910,326", color=ORANGE, sw=2.5, arrow=True)
    d.text(550, 370, "deploy needs: test — runs after it", fs=16, fill=ORANGE, mono=True)
    d.text(560, 38, "test and render run in parallel", fs=16, fill=INK2, italic=True)
    return d


@diagram
def demo_pipeline():
    d = Drawing(1100, 260, "The demo's pipeline: one job, two CPU architectures",
                "The matrix runs the same steps in parallel on an amd64 and an arm64 runner: test with coverage, "
                "coverage summary, smoke test of the image, and a build for the other architecture.")
    steps = ["test +\ncoverage", "coverage\nsummary", "smoke test\nthe image", "build for the\nother arch"]
    for row, (arch, fill, stroke) in enumerate([("ubuntu-latest · amd64", BLUE_L, BLUE),
                                                ("ubuntu-24.04-arm · arm64", ORANGE_L, ORANGE)]):
        y = 30 + row * 115
        d.box(10, y, 260, 76, [arch.split(" · ")[0], arch.split(" · ")[1]], fs=17, fill=fill, stroke=stroke,
              weight=600)
        for i, s in enumerate(steps):
            x = 320 + i * 195
            d.box(x, y + 4, 160, 68, s.split("\n"), fs=17, fill=WHITE, stroke=stroke)
            d.arrow(x - 33 if i else 274, y + 38, x - 4, y + 38)
    return d


@diagram
def deploy_loop():
    d = Drawing(920, 290, "A deployment, step by step",
                "The pipeline tells the platform to run the new image tag, waits until it is ready and runs the "
                "smoke test. If all passes the new version stays; if any step fails, the previous SHA tag is "
                "deployed again.")
    steps = [(10, ["run new", "image tag"]), (230, ["wait until", "ready"]), (450, ["smoke", "test"])]
    for i, (x, items) in enumerate(steps):
        d.box(x, 40, 170, 80, items, fs=19, fill=BLUE_L, stroke=BLUE)
        if i:
            d.arrow(x - 56, 80, x - 4, 80, color=GREEN)
        d.arrow(x + 85, 124, x + 85, 196, color=RED, dash="5 4")
    d.box(700, 40, 200, 80, ["new version", "stays"], fs=19, fill=GREEN_L, stroke=GREEN, weight=600)
    d.arrow(624, 80, 696, 80, color=GREEN)
    d.rect(10, 200, 610, 70, fill=RED_L, stroke=RED)
    d.text(315, 235, "roll back: deploy the previous SHA tag again", fs=19, weight=600)
    d.text(380, 160, "any failure", fs=16, fill=RED, italic=True)
    return d


@diagram
def deployment_strategies():
    W, H = 1100, 600
    d = Drawing(W, H, "Deployment strategies: share of traffic on the new version over time",
                "Recreate: traffic stops, then goes fully to the new version - downtime in between. Rolling: the "
                "share moves in steps as instances are replaced. Blue/green: all traffic switches at once, the old "
                "version is kept for rollback. Canary: 5%, then 25%, then 100%. Feature flags: the new code gets all "
                "traffic, while the feature is turned on for more and more users separately.")
    X0, X1, rh, gap, top = 270, 1080, 80, 22, 20
    rows = [
        ("recreate", "down in between", [(0, 0), (0.4, 0), (0.4, None), (0.55, None), (0.55, 1), (1, 1)]),
        ("rolling", "instances one by one", [(0, 0), (0.3, 0), (0.3, .25), (0.45, .25), (0.45, .5), (0.6, .5),
                                             (0.6, .75), (0.75, .75), (0.75, 1), (1, 1)]),
        ("blue/green", "switch at once", [(0, 0), (0.45, 0), (0.45, 1), (1, 1)]),
        ("canary", "5% → 25% → 100%", [(0, 0), (0.3, 0), (0.3, .05), (0.5, .05), (0.5, .25), (0.7, .25),
                                       (0.7, 1), (1, 1)]),
        ("feature flag", "deploy ≠ release", [(0, 0), (0.25, 0), (0.25, 1), (1, 1)]),
    ]
    for i, (name, sub, pts) in enumerate(rows):
        y = top + i * (rh + gap)
        px = lambda t: X0 + t * (X1 - X0)
        py = lambda v: y + rh - v * rh
        d.text(20, y + rh / 2 - 12, name, fs=21, weight=700, anchor="start")
        d.text(20, y + rh / 2 + 14, sub, fs=16, fill=INK2, anchor="start")
        d.rect(X0, y, X1 - X0, rh, fill=BLUE_L, stroke=BOXS, r=2)
        # new version share, filled from the bottom
        poly, j = [], 0
        segs = []
        cur = []
        for t, v in pts:
            if v is None:
                if cur:
                    segs.append(cur)
                cur = []
            else:
                cur.append((t, v))
        if cur:
            segs.append(cur)
        for seg in segs:
            pp = " ".join(f"{px(t):.1f},{py(v):.1f}" for t, v in seg)
            d.raw(f'<polygon points="{px(seg[0][0]):.1f},{py(0):.1f} {pp} {px(seg[-1][0]):.1f},{py(0):.1f}" '
                  f'fill="{ORANGE}" fill-opacity="0.85"/>')
        if name == "recreate":
            d.rect(px(0.4), y, px(0.55) - px(0.4), rh, fill=WHITE, stroke=RED, r=0, dash="4 3")
            d.text((px(0.4) + px(0.55)) / 2, y + rh / 2, "down", fs=16, fill=RED, weight=600)
        if name == "feature flag":
            fp = [(0.4, 0), (0.55, .1), (0.7, .1), (0.85, .5), (1, 1)]
            d.path("M" + " L".join(f"{px(t):.1f},{py(v) if v else py(0) - 2:.1f}" for t, v in fp),
                   color=INK, sw=3)
            d.text(px(0.27), y + 20, "new code deployed, feature off", fs=15, fill=WHITE, weight=600,
                   anchor="start")
            d.text(px(0.98), py(0.62), "feature on for more users", fs=15, fill=WHITE, weight=700,
                   anchor="end")
    d.legend(X0, H - 22, [("box", BLUE_L, "old version"), ("box", ORANGE, "new version"),
                          ("line", INK, "share of users with the feature on")], fs=17)
    d.text(X1, H - 22, "time →", fs=17, fill=INK2, anchor="end")
    return d


@diagram
def dora():
    W, H = 900, 450
    L, R, T, B = 90, 860, 30, 360
    px = lambda x: L + x * (R - L)
    py = lambda y: B - y * (B - T)
    d = Drawing(W, H, "Speed and stability are not a trade-off",
                "Schematic of the DORA findings: teams that deploy rarely also have a high share of failing "
                "changes; teams that deploy on demand have the lowest. Better teams are better at both.")
    d.arrow(L, B, R + 10, B, color=INK2, sw=1.5)
    d.arrow(L, B, L, T - 10, color=INK2, sw=1.5)
    d.text((L + R) / 2, B + 52, "Deployment frequency →", fs=21)
    d.text(L, B + 22, "a few times a year", fs=16, fill=INK2, anchor="start")
    d.text(R, B + 22, "on demand, many times a day", fs=16, fill=INK2, anchor="end")
    d.text(L - 36, (T + B) / 2, "Change failure rate →", fs=21, rotate=-90)
    for x, y, r, label, fill in [(0.12, 0.8, 52, "low", RED_L), (0.42, 0.5, 48, "medium", YELLOW_L),
                                 (0.66, 0.32, 46, "high", BLUE_L), (0.88, 0.12, 44, "elite", GREEN_L)]:
        d.raw(f'<circle cx="{px(x):.1f}" cy="{py(y):.1f}" r="{r}" fill="{fill}" stroke="{INK2}" stroke-width="1.2"/>')
        d.text(px(x), py(y), label, fs=20, weight=700)
    d.path(f"M{px(0.2):.1f},{py(0.92):.1f} C{px(0.5):.1f},{py(0.9):.1f} {px(0.75):.1f},{py(0.6):.1f} "
           f"{px(0.86):.1f},{py(0.3):.1f}", color=INK2, sw=1.5, dash="6 5", arrow=True)
    d.lines(px(0.55), py(0.86), ["more often AND fewer failures:", "small changes are easier to check and undo"],
            fs=17, fill=INK2, anchor="start", italic=True)
    d.text(R, T, "schematic, after the DORA reports", fs=14, fill=INK2, anchor="end", italic=True)
    return d


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    only = set(sys.argv[1:])
    for f in DIAGRAMS:
        if only and f.__name__ not in only:
            continue
        (OUT / f"{f.__name__.replace('_', '-')}.svg").write_text(f().svg(), encoding="utf-8")
    print(f"wrote {len(DIAGRAMS) if not only else len(only)} diagrams to {OUT}")


if __name__ == "__main__":
    main()
