MeshPDA-CE Ver. 03-A20 - MeshCoreChannelChatPolish

Portable PDA folder.

PDA:
- Copy this folder to SD/CF/internal storage.
- Run MeshPDACE.exe.
- Choose MeshCore, then CON -> NT/BLE proxy or PC/USB proxy -> 127.0.0.1:4404.

PC / notebook:
- Run MeshPDA-LinkTool.exe from this folder.
- Use Auto or MeshCore BLE for a paired MeshCore mobile/companion device.
- Use MeshCore USB when the device exposes a COM port.
- The tools folder contains Python fallback scripts and monitor helpers.

MeshCore hashtag channels:
- Open KAN.
- Tap #test, or add another hashtag such as #praha.
- MSG then shows the header "MeshCore - #test".
- Type normal text. The chat bubble shows normal text.
- MeshPDA-CE internally sends "#test text" over MeshCore Public.
- Public without # stays separate from hashtag channel messages.

Implemented in A20:
- Hashtag channel chat looks like a normal channel to the user.
- Internal Public-prefix TX is preserved for MeshCore compatibility.
- MeshCore read-only sync and guarded public/direct text TX from A19 are retained.

Still guarded/planned:
- Room login/posting.
- Trace/path discovery TX.
- Hardware channel setting writes.
