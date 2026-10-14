using System;
using System.Collections;
using System.IO;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private const string MeshCoreContactStoreHeader = "ContactId\tAlias\tNote\tRouteStatus\tPathSummary\tHardwareStatus\tImportedAt\tFirstSeen\tLastSeen\tTimesSeen\tLastMessageAt\tLastTelemetryAt\tTelemetryRequestedAt\tUnreadCount\tRawPayload\tLastAdvert\tLastModified\tLatitudeI\tLongitudeI\tHasPosition\tAdvertType\tPathLength\tFavorite";

        private string MeshCoreContactStoreRow(MeshCoreContactInfo contact, bool favorite)
        {
            return EncodeStore(contact.ContactId) + "\t" +
                            EncodeStore(contact.Alias) + "\t" +
                            EncodeStore(contact.Note) + "\t" +
                            EncodeStore(contact.RouteStatus) + "\t" +
                            EncodeStore(contact.PathSummary) + "\t" +
                            EncodeStore(contact.HardwareStatus) + "\t" +
                            EncodeStore(DateToStore(contact.ImportedAt)) + "\t" +
                            EncodeStore(DateToStore(contact.FirstSeen)) + "\t" +
                            EncodeStore(DateToStore(contact.LastSeen)) + "\t" +
                            contact.TimesSeen.ToString() + "\t" +
                            EncodeStore(DateToStore(contact.LastMessageAt)) + "\t" +
                            EncodeStore(DateToStore(contact.LastTelemetryAt)) + "\t" +
                            EncodeStore(DateToStore(contact.TelemetryRequestedAt)) + "\t" +
                            contact.UnreadCount.ToString() + "\t" +
                            EncodeStore(contact.RawPayload) + "\t" +
                            contact.LastAdvert.ToString() + "\t" +
                            contact.LastModified.ToString() + "\t" +
                            contact.LatitudeI.ToString() + "\t" +
                            contact.LongitudeI.ToString() + "\t" +
                            (contact.HasPosition ? "1" : "0") + "\t" +
                            contact.AdvertType.ToString() + "\t" +
                            contact.PathLength.ToString() + "\t" +
                            (favorite ? "1" : "0");
        }

        private string MeshtasticNodeStoreRow(NodeRecord record)
        {
            NodeInfo n = record.Node;
            return Fields(n.Number.ToString(), n.Id, n.LongName, n.ShortName,
                Flag(n.HasPosition), n.LatitudeI.ToString(), n.LongitudeI.ToString(),
                n.LastHeard.ToString(), Flag(record.Favorite), DateToStore(record.FirstSeen),
                DateToStore(record.LastSeen), record.TimesSeen.ToString());
        }

        private bool IsOwnCleanupNode(NodeInfo node)
        {
            return node != null && ((localNodeInfo != null && node.Number != 0 && node.Number == localNodeInfo.Number) ||
                (activeProtocol == ProtocolMeshtastic && radio.LocalNodeNumber != 0 && node.Number == radio.LocalNodeNumber));
        }

        private LocalCleanupPlan BuildLocalCleanupPlan()
        {
            ArrayList entries = new ArrayList();
            if (activeProtocol == ProtocolMeshCore)
            {
                foreach (string id in meshCoreContactIds)
                {
                    MeshCoreContactInfo contact = meshCoreContactsById[id] as MeshCoreContactInfo;
                    if (contact == null) continue;
                    NodeInfo node = MeshCoreContactToNode(contact);
                    ListViewItem item = nodeItemsByNumber[node.Number] as ListViewItem;
                    NodeRecord record = item == null ? null : item.Tag as NodeRecord;
                    LocalCleanupEntry entry = new LocalCleanupEntry(); entry.Key = id;
                    // Either model can protect a favorite during a pending view
                    // refresh; serialize that protection into the kept snapshot.
                    entry.Favorite = contact.Favorite || (record != null && record.Favorite);
                    entry.OwnNode = IsOwnCleanupNode(node) || (localNodeInfo != null && localNodeInfo.Id != null &&
                        localNodeInfo.Id.StartsWith("self:") && id == "mc:" + localNodeInfo.Id.Substring(5));
                    entry.StoreRow = MeshCoreContactStoreRow(contact, entry.Favorite);
                    entries.Add(entry);
                }
            }
            else
            {
                foreach (ListViewItem item in nodes.Items)
                {
                    NodeRecord record = item.Tag as NodeRecord;
                    if (record == null || record.Node == null) continue;
                    LocalCleanupEntry entry = new LocalCleanupEntry(); entry.Key = record.Node.Number;
                    entry.Favorite = record.Favorite || record.Node.IsNodeFavorite; entry.OwnNode = IsOwnCleanupNode(record.Node);
                    entry.StoreRow = MeshtasticNodeStoreRow(record); entries.Add(entry);
                }
            }
            return LocalCleanupPlan.Build(entries);
        }

        private bool CanClearLocalNodes()
        {
            if (demoMode) { MessageBox.Show("Exit Demo before clearing saved contacts/nodes.", "MeshPDA-CE"); return false; }
            if (loadingMeshCoreContactStore || (activeProtocol == ProtocolMeshCore && (!meshCoreContactStoreLoadStarted || meshCoreContactStoreLoadTimer.Enabled)) || meshtasticStoreReader != null)
            { MessageBox.Show("Please wait for the local contact/node store to finish loading.", "MeshPDA-CE"); return false; }
            if ((activeProtocol == ProtocolMeshCore && (meshCoreContactStoreLoadSkipped > 0 || meshCoreContactStoreLoadFailure.Length > 0)) ||
                (activeProtocol == ProtocolMeshtastic && meshtasticStoreLoadIncomplete))
            { MessageBox.Show("The local store contains unreadable or unloaded records. Clear is disabled to protect saved favorites.", "MeshPDA-CE"); return false; }
            return true;
        }

        private void ClearLocalNodesPreservingFavorites()
        {
            if (!CanClearLocalNodes()) return;
            try
            {
                LocalCleanupPlan plan = BuildLocalCleanupPlan();
                string kind = activeProtocol == ProtocolMeshCore ? "contacts" : "nodes";
                if (plan.Removed.Count == 0) { MessageBox.Show("No non-favorite local " + kind + " to remove.", "MeshPDA-CE"); return; }
                if (MessageBox.Show("Remove " + plan.Removed.Count.ToString() + " non-favorite " + kind + " from this PDA?\r\n\r\nFavorites and your own node are kept.\r\nLive radio updates can add entries again.", "MeshPDA-CE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                // The confirmation is modal: rebuild from current favorites
                // afterward so incoming UI events cannot invalidate protection.
                if (!CanClearLocalNodes()) return;
                plan = BuildLocalCleanupPlan();
                string file = activeProtocol == ProtocolMeshCore ? Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-contacts.tsv") : ProtocolStorePath("nodes.tsv");
                string backup = LocalCleanupSnapshot.Write(file, activeProtocol == ProtocolMeshCore ? MeshCoreContactStoreHeader : "MeshPDA nodes 1", plan.KeptRows());
                Hashtable removed = new Hashtable();
                foreach (LocalCleanupEntry entry in plan.Removed) removed[entry.Key] = true;
                if (activeProtocol == ProtocolMeshCore)
                {
                    foreach (LocalCleanupEntry entry in plan.Removed)
                    {
                        string id = (string)entry.Key;
                        RoomState room = GetRoom(id); if (room != null) { room.Joined = room.CanWrite = false; WipeRoomPassword(room); }
                        if (selectedRoomId == id) selectedRoomId = "";
                        meshCoreContactsById.Remove(id); meshCoreContactIds.Remove(id);
                        meshCoreContactRowsById.Remove(id); meshCoreContactRowIds.Remove(id);
                    }
                    foreach (LocalCleanupEntry entry in plan.Kept)
                    {
                        MeshCoreContactInfo contact = meshCoreContactsById[entry.Key] as MeshCoreContactInfo;
                        if (contact != null) contact.Favorite = entry.Favorite;
                    }
                    // All kept primary metadata is already committed. Do not
                    // schedule an unnecessary direct rewrite after cleanup.
                    meshCoreContactStoreDirty = false;
                    nextMeshCoreContactStoreSave = DateTime.MinValue;
                }
                for (int i = nodes.Items.Count - 1; i >= 0; i--)
                {
                    ListViewItem item = nodes.Items[i]; NodeRecord record = item.Tag as NodeRecord;
                    if (record == null || record.Node == null) continue;
                    object key = activeProtocol == ProtocolMeshCore ? (object)(record.MeshCoreContact == null ? "" : record.MeshCoreContact.ContactId) : (object)record.Node.Number;
                    if (!removed.Contains(key)) continue;
                    nodeItemsByNumber.Remove(record.Node.Number); nodes.Items.Remove(item);
                }
                if (activeProtocol == ProtocolMeshCore) RebuildMeshCoreContactRows();
                else protocolStoreDirty = true;
                if (activeProtocol == ProtocolMeshCore) meshCoreUnreadDirectCount = CountMeshCoreUnreadDirect();
                selectedNodeRecord = null; expandedNodeRecord = null; nodeBottomPanel.Visible = false;
                nodeDetails.Text = "Select a contact/node."; nodeListScrollOffset = 0; ClearMapContactPopup();
                MarkNodeViewDirty(); nodesCanvas.Invalidate(); mapPanel.Invalidate();
                overviewNodes.Text = GetOverviewCountText();
                string summary = "Removed " + plan.Removed.Count.ToString() + " local " + kind + "; kept " + plan.Kept.Count.ToString() + " favorites/own node.";
                if (activeProtocol == ProtocolMeshCore && !RefreshCleanupSubsetExports())
                    summary += "\r\nSome subset exports could not be refreshed; primary contacts were saved.";
                status.Text = summary; AppendRawLogFileOnly("LOCAL CLEAR " + summary + (backup.Length == 0 ? "" : " Backup retained."));
                MessageBox.Show(summary, "MeshPDA-CE");
            }
            catch (Exception ex)
            {
                AppendRawLogFileOnly("LOCAL CLEAR failed " + ex.GetType().Name);
                MessageBox.Show("Local clear failed: " + ex.Message, "MeshPDA-CE");
            }
        }

        private bool RefreshCleanupSubsetExports()
        {
            bool complete = true;
            foreach (string subset in new string[] { "favorite", "router" })
            {
                string name = subset == "favorite" ? "meshcore-favorites.tsv" : "meshcore-routers.tsv";
                string file = Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), name);
                string stagedExport = file + ".clear-export";
                try
                {
                    // Reuse the exact existing export format on a staging path;
                    // failures cannot truncate the user's favorite subset file.
                    SaveMeshCoreContactSubset(stagedExport, subset);
                    ArrayList rows = new ArrayList(); string header;
                    using (StreamReader reader = new StreamReader(stagedExport, System.Text.Encoding.UTF8))
                    {
                        header = reader.ReadLine(); string line;
                        while ((line = reader.ReadLine()) != null) rows.Add(line);
                    }
                    if (header == null) throw new IOException("Incomplete subset export.");
                    LocalCleanupSnapshot.Write(file, header, rows);
                }
                catch (Exception ex) { complete = false; AppendRawLogFileOnly("LOCAL CLEAR subset refresh failed " + subset + " " + ex.GetType().Name); }
                finally { try { if (File.Exists(stagedExport)) File.Delete(stagedExport); } catch { } }
            }
            return complete;
        }
    }
}
