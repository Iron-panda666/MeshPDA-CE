# Field Amber branding

The user approved Field Amber and requested a faint mesh network on the right, matching the wordmark color, plus **Windows Mobile 5/6 · CE**. The root README integrates that banner, local badges and ordinary GitHub section links. No web application or hosted site is required.

## Assets

- `field-amber-banner.svg`: self-contained editable source, 1440 × 480. The original amber illustration supplied by the user is embedded unchanged on the left and cropped/faded declaratively. New wordmark/platform/diagnostic labels and the 19%-opacity network are vector elements.
- `field-amber-banner.png`: 1440 × 480 export used by README for predictable rendering.
- `badge-*.svg`: local, accessible badges. No live badge service or network request is needed. The working badge/table show A116; A87 is a retained historical rollback.
- `build_branding.py`: regenerates badges; optional `--proposal <path>` refreshes the embedded original artwork from the supplied proposal. That original local proposal is not committed. The existing SVG remains self-contained without it.

The decorative network is schematic, not a real mesh map. PDA/LINK/NODE and TX/RX are actual application diagnostic labels; the banner does not invent live traffic or node counts. The illustration is user-supplied design material, not a device screenshot. The root license badge identifies original project code as GPL-3.0-only and links to its license section. It does not license supplied artwork or third-party components; see the root LICENSE_STATUS.md and COPYRIGHT.md for scope and remaining review.

## Maintenance

Edit labels/topology in the SVG, regenerate the PNG at 1440 × 480, then inspect both at full and README widths. To regenerate badges:

```powershell
python docs/branding/build_branding.py
```

Update version facts in the root table and development notes separately. The user-approved A116 promotion updates the working badge; a source promotion does not automatically create a downloadable release. Keep Markdown links relative to the repository root and retain the hidden historical evidence and contributor credit.

Verification uses a local headless browser: embedded art loads, all SVG text fits, badges fit their segments, and the README preview is inspected at desktop and narrow widths. Native PDA theme acceptance is recorded separately in [B106 notes](../development/B106_FIELD_AMBER.md).

## README alignment and gallery

The header uses one `p align="center"` with ordinary inline image links. Badges are scaled to fit the usual wide README column, wrap into centered rows at intermediate widths, and stack on small widths. Navigation and primary links share that centered block. Three line breaks between groups create approximately 53–56 px of space in the local preview, close to 1.5 CSS cm; physical size still depends on zoom and display density.

No custom CSS or scripts are embedded in README: GitHub removes inline styles. The screenshot gallery uses centered 160 px linked images; clicking opens the original PNG rather than a scripted zoom popup. Original image files and their provenance remain unchanged.

Local checks cover 1120/736/360/320 px, centered row bounds, no page overflow, thumbnail sizing and click-through to the full image. GitHub's final CSS can produce small spacing differences.
