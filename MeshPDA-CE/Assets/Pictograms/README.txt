PocketMesh pictogram assets

These small PNG pictograms are sourced from the Google Noto Emoji project:
https://github.com/googlefonts/noto-emoji

Bundled files:
- star.png: favorite marker
- user.png: user/contact
- repeater.png: repeater/radio
- room.png: room/server
- sensor.png: sensor/telemetry
- online.png, stale.png, offline.png: status indicators

Keep this folder small. The app falls back to simple built-in GDI drawings if
an asset is missing or cannot be loaded on a Compact Framework target.

B110 adds 24 and B111 adds 12 unmodified emoji_*.png Noto Emoji assets, pinned to commit
aac7ccaa4d1dea4543453b96f7d6fc47066a57ff (Unicode 13.1 tag). See the exact
Apache 2.0 license, attribution and file mapping in ThirdParty/NotoEmoji.
PNG artwork is local presentation; messages retain their original Unicode.
