# Field Amber branding

The user approved Field Amber and requested a faint mesh network on the right, matching the wordmark color, plus **Windows Mobile 5/6 · CE**. The root README integrates that banner, local badges and ordinary GitHub section links. No web application or hosted site is required.

## Assets

- `field-amber-banner.svg`: self-contained editable source, 1440 × 480. The original amber illustration supplied by the user is embedded unchanged on the left and cropped/faded declaratively. New wordmark/platform/diagnostic labels and the 19%-opacity network are vector elements.
- `field-amber-banner.png`: 1440 × 480 export used by README for predictable rendering.
- `badge-*.svg`: local, accessible badges. No live badge service or network request is needed. Working A87 is distinct from the current development candidate in the version table.
- `build_branding.py`: regenerates badges; optional `--proposal <path>` refreshes the embedded original artwork from the supplied proposal. That original local proposal is not committed. The existing SVG remains self-contained without it.

The decorative network is schematic, not a real mesh map. PDA/LINK/NODE and TX/RX are actual application diagnostic labels; the banner does not invent live traffic or node counts. The illustration is user-supplied design material, not a device screenshot. The root license badge says pending because the repository has no project-wide LICENSE file; no license was invented for the project or supplied illustration.

## Maintenance

Edit labels/topology in the SVG, regenerate the PNG at 1440 × 480, then inspect both at full and README widths. To regenerate badges:

```powershell
python docs/branding/build_branding.py
```

Update version facts in the root table and development notes separately. A candidate source update does not change the working A87 badge or create a release. Keep Markdown links relative to the repository root and retain the hidden historical evidence and contributor credit.

Verification uses a local headless browser: embedded art loads, all SVG text fits, badges fit their segments, and the README preview is inspected at desktop and narrow widths. Native PDA theme acceptance is recorded separately in [B106 notes](../development/B106_FIELD_AMBER.md).
