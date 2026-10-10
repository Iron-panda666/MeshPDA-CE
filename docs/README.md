# Documentation index

## Installation and first connection

New users should follow these guides in order. The complete release ZIP already contains the prepared PDA directory layout.

1. [Install the M5 firmware, copy the PDA package and start the app](user-guides/INSTALLATION_AND_FIRST_START.md). Download the prepared package from [ReleasePackages](../ReleasePackages/README.md).
2. [Pair Windows Mobile Bluetooth and assign an outgoing COM port](user-guides/bluetooth-serial-port/README.md) ([PDF](user-guides/bluetooth-serial-port/MeshPDA-CE-Bluetooth-Setup.pdf)).
3. [Connect the application to the NODE through the M5](user-guides/application-connection/README.md) ([PDF](user-guides/application-connection/MeshPDA-CE-Application-Connection.pdf)).

For other routes and bridge settings, see [PDA and M5 bridge setup](user-guides/BRIDGE_SETUP.md).

## Using the application

- [Current screenshots with basic explanations](screenshots/current/README.md) — small previews; DEMO and connected states are identified.
- [Clock, chat scrolling and selected contacts](user-guides/CLOCK_AND_MESSAGES.md)
- [Channel configuration, switching and Room conversations (A87)](user-guides/CHANNELS_AND_CHAT.md)
- [Self-advert, chat sender actions and map clusters](user-guides/ADVERT_AND_CONTACT_ACTIONS.md)
- [Offline maps: sources, raster preparation, SD layout and SET → MAPS](user-guides/OFFLINE_MAPS.md)
- [Map data sources and licensing](user-guides/MAP_DATA_SOURCES.md)

## Developing MeshPDA-CE

- [A87 working milestone and acceptance scope](development/A87_WORKING.md)
- [Windows build setup](development/SETUP.md)
- [Development, issue, version, and release workflow](development/WORKFLOW.md)
- [Unified bridge repair evidence](development/B79_MODE_REPAIR.md)
- [MeshCore standard-node MTU evidence](development/MESHCORE_BLE_MTU.md)
- [Clock/RTC implementation evidence](development/B82_CLOCK.md)
- [B81 chat scrolling and selected contact transfer](development/B81_CHAT_CONTACT.md)
- [B83 M5 button lock and app-only scanning](development/B83_BUTTON_LOCK.md)
- [B85 channel navigation and conversation state](development/B85_CHANNEL_CHAT.md)
- [B86 node channels and Room login/chat](development/B86_CHANNELS_ROOMS.md)
- [MeshCore channel reload and delivery investigation](development/MESHCORE_CHANNEL_DELIVERY.md)
- [Current release and download inventory](../ReleasePackages/README.md)
- [Chronological release history](../CHANGELOG.md)

Product capabilities and current version are summarized in the [root README](../README.md). The open task list is a short index of accepted [GitHub Issues](../TODO.md); the detailed task scope remains in each Issue.
