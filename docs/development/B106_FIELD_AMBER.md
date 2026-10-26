> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B106 Field Amber theme and README integration

PDA **03-B106 / 0.3.106.0** retains **M5 B100**. Implements accepted [theme #41](https://github.com/Iron-panda666/MeshPDA-CE/issues/41) and [README #42](https://github.com/Iron-panda666/MeshPDA-CE/issues/42).

## Shared PDA palette

Field Amber appends stable theme value **2**; existing Dark **0** and Light **1** retain their meaning. Fresh settings still default to Light, and the existing preference snapshot mechanism saves/restores the selection.

Graphite backgrounds, ivory text and amber accents apply to shared MC/MT CONT/NODE, CAN, MSG, SET and DEV, plus map controls/popups and painted rails. A separate dark accent-ink token keeps filled amber selections readable. Menu/tab selection colors refresh on theme changes without invoking chat-selection behavior or clearing unread state. DEV's cached rows rebuild so old colors do not survive a theme switch.

Warm header and selection tints replace fixed blue decorative fills for Amber. Incoming/outgoing chat surfaces distinguish direction without recoloring protocol semantics. Health meaning stays separate: green, yellow and red retain readiness/wait/error meaning.

The first native B106 transfer had dark RAW stripes; the user specifically identified RAW / COMM as too dark. Revised B106 lifts its two surfaces to **#34363A / #4E5054**, with ivory text, independently of the original graphite cards. Existing Light/Dark stripes retain their prior colors. RAW remains unwrapped with independent offsets; the small-batch contact loader, HW navigation, Demo and version joke are unchanged.

## README and graphics

Approved Field Amber artwork is integrated as a static banner with a faint 19%-opacity schematic network in the wordmark color and Windows Mobile 5/6 · CE. Editable self-contained SVG and its PNG export are committed; local accessible badges and section links work without the prototype's CSS/JavaScript.

README leads with overview, capabilities, devices, architecture, screenshot provenance, installation, downloads and documentation. The A87 working milestone and B106/M5 B100 candidate remain distinct. Earlier candidate evidence moves into a collapsible historical block; Iron-panda666 and Codex/AI-assisted development credit remain. A missing project-wide license is accurately labeled pending. Historical reference screenshots are explicitly identified as generated references, not actual B106 hardware captures.

## Verification and remaining acceptance

- Genuine Compact Framework Release with the device-owned Honeywell scan SDK passes for initial and revised B106.
- Both Storage Card2 EXEs were transferred/read back with matching SHA256 and B105 rollback. User tested Amber and requested brighter RAW.
- Revised B106 is deployed to both Storage Card2 paths after dock connectivity returned. Read-back SHA256 is **86713624AAA0737198F3ADB073A514BFE5666A4F8FCC752CABCB50F48DDAC49F**; native bootstrap reaches APP start. The saved root theme decodes to value 2 and a fresh capture shows Amber menu/chat selection after restart. Initial B106 and B105 rollback copies retained. The user confirms revised RAW is much more readable on the actual Honeywell. Full interactive MC/MT, Light/Dark/Amber, brightness, QVGA/VGA and lifecycle checks remain #41; this feedback does not establish that full matrix.
- Ivory RAW text contrast is approximately **7.06:1 / 4.71:1** on the two stripes at 25% app brightness, and **10.57:1 / 7.05:1** at 100%. These computed color ratios complement, not replace, physical LCD inspection.
- Banner/art loading, SVG text bounds and badge text bounds pass local headless inspection. All README local links/anchors/images and 1120/736/360/320px layouts pass. The initial four-column version table was simplified to three columns for narrow readability. No actual GitHub CSS fidelity is claimed for the local preview.
- M5 B100 and COM4 unchanged; maps, settings, history and dependencies preserved. The separate first CONT-to-SET repaint report remains #40. No ZIP, CAB, tag, GitHub Release or website hosting.
