#!/usr/bin/env python3
"""Compatibility wrapper for the unified MeshPDA-CE USB proxy."""

import sys
from meshpda_usb_tcp_proxy import main


if __name__ == "__main__":
    main(["--profile", "meshtastic"] + sys.argv[1:])
