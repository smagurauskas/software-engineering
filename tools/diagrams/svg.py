"""Tiny SVG drawing helpers shared by the lecture diagram generators.

All diagrams use the same fonts, colors and line weights, so they read as one set.
Colors: neutral inks for text and structure, blue/orange for the two things being
compared, green/red only for good/bad (always together with a label or symbol).
"""

from html import escape

SANS = "'Source Sans Pro', 'Helvetica Neue', Helvetica, Arial, sans-serif"
MONO = "'Source Code Pro', Consolas, Menlo, monospace"

INK = "#1f1f1f"
INK2 = "#5c5c5c"
LINE = "#8a8a8a"
GRID = "#d9d9d9"
BOX = "#f4f4f4"
BOXS = "#bdbdbd"
WHITE = "#ffffff"

BLUE, BLUE_L = "#257de0", "#e3effc"
ORANGE, ORANGE_L = "#f47230", "#fde8dd"
GREEN, GREEN_L = "#008a17", "#e2f3e5"
RED, RED_L = "#d62f30", "#fbe3e3"
VIOLET, VIOLET_L = "#6a4ce2", "#ece8fb"
YELLOW_L = "#fdf3d8"


class Drawing:
    def __init__(self, w, h, title, desc):
        self.w, self.h = w, h
        self.title, self.desc = title, desc
        self.parts = []
        self.markers = set()

    # -- primitives ---------------------------------------------------------
    def raw(self, s):
        self.parts.append(s)

    def rect(self, x, y, w, h, fill=BOX, stroke=BOXS, r=8, sw=1.5, dash=None, opacity=None):
        d = f' stroke-dasharray="{dash}"' if dash else ""
        o = f' fill-opacity="{opacity}"' if opacity is not None else ""
        self.raw(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" rx="{r}" '
                 f'fill="{fill}"{o} stroke="{stroke}" stroke-width="{sw}"{d}/>')

    def line(self, x1, y1, x2, y2, color=LINE, sw=2, dash=None, cap="round"):
        d = f' stroke-dasharray="{dash}"' if dash else ""
        self.raw(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{color}" '
                 f'stroke-width="{sw}" stroke-linecap="{cap}"{d}/>')

    def circle(self, cx, cy, r, fill=INK, stroke=WHITE, sw=2):
        self.raw(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="{r}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}"/>')

    def path(self, d, color=INK, sw=2, fill="none", dash=None, arrow=False):
        da = f' stroke-dasharray="{dash}"' if dash else ""
        m = ""
        if arrow:
            self.markers.add(color)
            m = f' marker-end="url(#a{color[1:]})"'
        self.raw(f'<path d="{d}" fill="{fill}" stroke="{color}" stroke-width="{sw}" '
                 f'stroke-linecap="round" stroke-linejoin="round"{da}{m}/>')

    def text(self, x, y, s, fs=20, anchor="middle", fill=INK, weight=None, mono=False, italic=False,
             rotate=None):
        w = f' font-weight="{weight}"' if weight else ""
        f = f' font-family="{MONO}"' if mono else ""
        i = ' font-style="italic"' if italic else ""
        t = f' transform="rotate({rotate} {x:.1f} {y:.1f})"' if rotate is not None else ""
        self.raw(f'<text x="{x:.1f}" y="{y:.1f}" font-size="{fs}" text-anchor="{anchor}" '
                 f'dominant-baseline="central" fill="{fill}" xml:space="preserve"{w}{f}{i}{t}>{escape(s)}</text>')

    def lines(self, x, y, items, fs=20, lh=1.3, **kw):
        """Several lines of text, vertically centered on y."""
        if isinstance(items, str):
            items = [items]
        top = y - (len(items) - 1) * fs * lh / 2
        for i, s in enumerate(items):
            self.text(x, top + i * fs * lh, s, fs=fs, **kw)

    # -- composites ---------------------------------------------------------
    def box(self, x, y, w, h, items=(), fs=20, fill=BOX, stroke=BOXS, r=8, sw=1.5, dash=None,
            color=INK, weight=None, mono=False, anchor="middle", pad=14):
        self.rect(x, y, w, h, fill=fill, stroke=stroke, r=r, sw=sw, dash=dash)
        tx = {"middle": x + w / 2, "start": x + pad, "end": x + w - pad}[anchor]
        if items:
            self.lines(tx, y + h / 2, items, fs=fs, fill=color, weight=weight, mono=mono, anchor=anchor)

    def arrow(self, x1, y1, x2, y2, color=LINE, sw=2, dash=None, label=None, lfs=17, lcolor=INK2,
              loff=(0, -14), lpos=0.5, lanchor="middle", lweight=None):
        self.markers.add(color)
        d = f' stroke-dasharray="{dash}"' if dash else ""
        self.raw(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{color}" '
                 f'stroke-width="{sw}" stroke-linecap="round"{d} marker-end="url(#a{color[1:]})"/>')
        if label:
            lx = x1 + (x2 - x1) * lpos + loff[0]
            ly = y1 + (y2 - y1) * lpos + loff[1]
            self.lines(lx, ly, label, fs=lfs, fill=lcolor, anchor=lanchor, weight=lweight)

    def badge(self, cx, cy, ok, r=13):
        """A round good/bad mark: always a symbol, never color alone."""
        self.circle(cx, cy, r, fill=GREEN if ok else RED, stroke=WHITE, sw=2)
        if ok:
            self.path(f"M{cx - r * .45:.1f},{cy:.1f} L{cx - r * .1:.1f},{cy + r * .4:.1f} "
                      f"L{cx + r * .5:.1f},{cy - r * .4:.1f}", color=WHITE, sw=2.6)
        else:
            k = r * .4
            self.path(f"M{cx - k:.1f},{cy - k:.1f} L{cx + k:.1f},{cy + k:.1f} "
                      f"M{cx + k:.1f},{cy - k:.1f} L{cx - k:.1f},{cy + k:.1f}", color=WHITE, sw=2.6)

    def legend(self, x, y, entries, fs=18, gap=34):
        """entries: (kind, color, label) with kind 'line', 'dash' or 'box'."""
        for kind, color, label in entries:
            if kind == "box":
                self.rect(x, y - 9, 26, 18, fill=color, stroke=color, r=3)
            else:
                self.line(x, y, x + 32, y, color=color, sw=3 if kind == "line" else 2,
                          dash=None if kind == "line" else "7 5")
            self.text(x + 40, y, label, fs=fs, anchor="start")
            x += 40 + len(label) * fs * 0.5 + gap

    # -- output -------------------------------------------------------------
    def svg(self):
        defs = "".join(
            f'<marker id="a{c[1:]}" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" '
            f'markerHeight="7" orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="{c}"/></marker>'
            for c in sorted(self.markers))
        return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {self.w} {self.h}" '
                f'width="{self.w}" height="{self.h}" role="img" aria-labelledby="t d">\n'
                f'<title id="t">{escape(self.title)}</title>\n<desc id="d">{escape(self.desc)}</desc>\n'
                f'<defs>{defs}</defs>\n<rect width="{self.w}" height="{self.h}" fill="{WHITE}"/>\n'
                f'<g font-family="{SANS}">\n' + "\n".join(self.parts) + "\n</g>\n</svg>\n")
