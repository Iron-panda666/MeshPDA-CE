# Clear local nodes and contacts

Open **SET → DATA → Clear nodes**. In MeshCore this clears the local contact cache; in Meshtastic it clears the local node cache.

The confirmation shows how many non-favorite records will be removed. **Favorite entries and your own node are kept**, including their saved metadata. This applies to the full active-protocol cache, not just the current CONT/NODE filter. The other protocol's data is unaffected.

The app stages the kept records, retains a pre-clear backup, then updates its lists/map/counts. If storage fails, it reports the failure; the removal plan is not applied to memory. Favorite/router export refresh failures are reported separately if the primary contact snapshot already succeeded.

Wait for local store loading to complete before clearing. Cleanup is unavailable in Demo or when restore has unreadable/unloaded records, to protect favorites that cannot be classified.

This is a local PDA action. Radio contact tables, settings and chat history remain. Live adverts or a later radio synchronization can add contacts/nodes again. Backups are retained in the active protocol's data folder as `.before-clear-*` files; do not delete them while validating a cleanup.
