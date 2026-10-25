"""Regenerate local README badges; refresh embedded art from the user's proposal.

The source proposal is optional and remains private/outside Git. The committed
SVG is self-contained. PNG rendering is documented in README.md, not coupled to
the PDA toolchain. No download or external badge service is required.
"""
from pathlib import Path
import argparse
import html
import re

ROOT = Path(__file__).resolve().parent


def badge(filename, label, value, color, left_width, right_width):
    width = left_width + right_width
    title = html.escape(f'{label}: {value}')
    source = f'''<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="28" viewBox="0 0 {width} 28" role="img" aria-label="{title}">
  <title>{title}</title>
  <clipPath id="badge"><rect width="{width}" height="28" rx="4"/></clipPath>
  <g clip-path="url(#badge)"><rect width="{left_width}" height="28" fill="#454545"/><rect x="{left_width}" width="{right_width}" height="28" fill="{color}"/></g>
  <g fill="#fff" text-anchor="middle" font-family="Segoe UI, Arial, sans-serif" font-size="14" font-weight="600">
    <text x="{left_width / 2:g}" y="19">{html.escape(label)}</text><text x="{left_width + right_width / 2:g}" y="19">{html.escape(value)}</text>
  </g>
</svg>
'''
    (ROOT / filename).write_text(source, encoding='utf-8', newline='\n')


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--proposal', type=Path)
    args = parser.parse_args()
    if args.proposal:
        proposal = args.proposal.read_text(encoding='utf-8')
        match = re.search(r'data-banner="orange" src="(data:image/jpeg;base64,[^"]+)"', proposal)
        if not match:
            raise ValueError('Missing original amber art')
        banner = ROOT / 'field-amber-banner.svg'
        source = banner.read_text(encoding='utf-8')
        source = re.sub(r'xlink:href="(?:__AMBER_ART__|data:image/jpeg;base64,[^"]+)"', lambda _: f'xlink:href="{match.group(1)}"', source)
        banner.write_text(source, encoding='utf-8', newline='\n')
    badge('badge-working.svg', 'working', 'A116', '#087990', 79, 47)
    badge('badge-platform.svg', 'platform', 'Windows Mobile 5/6 · CE', '#2456c7', 82, 185)
    badge('badge-bridge.svg', 'bridge', 'M5StickC PLUS2', '#00899f', 64, 130)
    badge('badge-mesh.svg', 'mesh', 'MeshCore · Meshtastic', '#167b64', 57, 179)
    badge('badge-license.svg', 'license', 'GPL-3.0-only', '#176f4b', 66, 130)
