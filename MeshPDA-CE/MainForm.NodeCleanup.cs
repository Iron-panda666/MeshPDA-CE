using System;
using System.Collections;
using System.IO;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private bool nodeCleanupBusy, nodeCleanupAlsoLocal;
        private int nodeCleanupSession, nodeCleanupIndex, nodeCleanupRemoved;
        private ArrayList nodeCleanupKeys;
        private string nodeCleanupBackup;
        private readonly Timer nodeCleanupTimer = new Timer();

        private void ChooseListCleanup()
        {
            if (nodeCleanupBusy) { MessageBox.Show("A node cleanup is still pending.", "Clear lists"); return; }
            int choice = 0;
            using (Form form = new Form())
            {
                form.Text = "Clear lists"; form.Bounds = Screen.PrimaryScreen.WorkingArea;
                Button cancel = new Button(); cancel.Text = "Cancel"; cancel.Dock = DockStyle.Bottom; cancel.Height = 34;
                cancel.Click += delegate { form.Close(); }; form.Controls.Add(cancel);
                for (int i = 3; i >= 1; i--)
                {
                    int selected = i; Button button = new Button();
                    button.Text = i == 1 ? "PDA list only" : i == 2 ? "Connected node only" : "Node + PDA lists";
                    button.Dock = DockStyle.Top; button.Height = smallDisplayProfile ? 42 : 58;
                    button.Click += delegate { choice = selected; form.Close(); }; form.Controls.Add(button);
                }
                ShowAlignedDialog(form);
            }
            if (choice == 1) { ClearLocalNodesPreservingFavorites(); return; }
            if (choice == 0) return;
            if (!CanClearLocalNodes()) return;
            if (MessageBox.Show("Remove non-favorite entries from the connected node" + (choice == 3 ? " and then the PDA" : "") +
                "?\r\n\r\nFavorites and your own node are kept. Channels, keys, radio settings and chat history are kept. Adverts can add entries again. A private backup is saved first.",
                "Clear connected node", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            nodeCleanupAlsoLocal = choice == 3;
            try
            {
                if (activeProtocol == ProtocolMeshtastic)
                {
                    if (!radio.CanReadLocalConfig || !meshtasticConfigurationLoaded) throw new InvalidOperationException("Connect and finish synchronization first.");
                    ArrayList favorites = new ArrayList();
                    foreach (ListViewItem item in nodes.Items) { NodeRecord record = item.Tag as NodeRecord; if (record != null && record.Node != null && (record.Favorite || IsOwnCleanupNode(record.Node))) favorites.Add(record.Node.Number); }
                    nodeCleanupBusy = true; nodeCleanupSession = radio.SessionId;
                    radio.ClearConnectedNodeList((uint[])favorites.ToArray(typeof(uint)), GetDataFolder());
                }
                else
                {
                    if (!IsMeshCoreRawReady() || !meshCoreNodeContactSnapshotComplete || routeOperationBusy || meshCoreContactAddBusy || meshCoreCommandQueue.Count > 0)
                        throw new InvalidOperationException("Finish a complete contact sync and pending commands first.");
                    nodeCleanupKeys = new ArrayList();
                    foreach (string key in meshCoreNodeContactIds)
                    {
                        MeshCoreContactInfo contact = meshCoreContactsById[key] as MeshCoreContactInfo;
                        if (IsProtectedNodeContact(key)) continue;
                        nodeCleanupKeys.Add(key);
                    }
                    nodeCleanupIndex = nodeCleanupRemoved = 0; nodeCleanupSession = meshCoreRawSessionId;
                    nodeCleanupBackup = Path.Combine(GetDataFolder(), "node-before-clear-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N") + ".tsv");
                    Directory.CreateDirectory(GetDataFolder());
                    using (StreamWriter writer = new StreamWriter(nodeCleanupBackup, false, System.Text.Encoding.UTF8)) writer.WriteLine("MeshPDA MC removed-contact snapshots 1");
                    nodeCleanupBusy = true; routeOperationBusy = true;
                    nodeCleanupTimer.Interval = 1000; nodeCleanupTimer.Tick -= NodeCleanupTimeout; nodeCleanupTimer.Tick += NodeCleanupTimeout; nodeCleanupTimer.Enabled = true;
                    RemoveNextNodeContact();
                }
            }
            catch (Exception ex) { FinishNodeCleanup(false, ex.Message); }
        }
        private void NodeCleanupTimeout(object sender, EventArgs e)
        {
            if (nodeCleanupBusy && activeProtocol == ProtocolMeshCore && (meshCoreRawSessionId != nodeCleanupSession || !IsMeshCoreRawReady() || !routeOperationBusy))
                FinishNodeCleanup(false, "Connection changed; removal may be partial. Synchronize before retrying.");
        }
        private bool IsProtectedNodeContact(string key)
        {
            MeshCoreContactInfo contact = meshCoreContactsById[key] as MeshCoreContactInfo;
            return contact == null || contact.Favorite || IsOwnCleanupNode(MeshCoreContactToNode(contact)) ||
                (localNodeInfo != null && localNodeInfo.Id == "self:" + key.Substring(3));
        }
        private void RemoveNextNodeContact()
        {
            if (!nodeCleanupBusy || nodeCleanupSession != meshCoreRawSessionId || !IsMeshCoreRawReady()) { FinishNodeCleanup(false, "Connection changed."); return; }
            if (nodeCleanupIndex >= nodeCleanupKeys.Count)
            {
                meshCoreNodeContactSnapshotComplete = false;
                FinishNodeCleanup(true, "Node removals verified: " + nodeCleanupRemoved.ToString() + ". PDA copy retained unless selected separately.");
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateContactsQuery(), "contacts after cleanup", 12000, null); return;
            }
            string key = (string)nodeCleanupKeys[nodeCleanupIndex++];
            if (IsProtectedNodeContact(key)) { RemoveNextNodeContact(); return; }
            QueueChecked(MeshCoreProtocol.CreateGetContactByKey(key), 3, key, delegate(byte code, byte[] data)
            {
                if (IsNotFound(code, data)) { RemoveNextNodeContact(); return; }
                MeshCoreContactFrame frame = code == 3 ? MeshCoreProtocol.ParseContact(data) : null;
                if (frame == null || frame.ContactId != key) { FinishNodeCleanup(false, "Contact readback failed; stopped."); return; }
                // Protect the node's own favorite flag as well as local favorites.
                if ((frame.Flags & 1) != 0 || IsProtectedNodeContact(key)) { RemoveNextNodeContact(); return; }
                try { using (StreamWriter writer = new StreamWriter(nodeCleanupBackup, true, System.Text.Encoding.UTF8)) writer.WriteLine(Convert.ToBase64String(data)); }
                catch (Exception ex) { FinishNodeCleanup(false, "Backup failed: " + ex.Message); return; }
                QueueChecked(MeshCoreProtocol.CreateRemoveContact(key), 0, null, delegate(byte result, byte[] ignored)
                {
                    if (!ReplyOK(result)) { FinishNodeCleanup(false, "Node rejected removal; stopped."); return; }
                    QueueChecked(MeshCoreProtocol.CreateGetContactByKey(key), 3, key, delegate(byte verify, byte[] actual)
                    {
                        if (!IsNotFound(verify, actual)) { FinishNodeCleanup(false, "Removal not verified; entry may have reappeared. Stopped."); return; }
                        meshCoreNodeContactIds.Remove(key); nodeCleanupRemoved++; UpdateContactAddVisibility();
                        status.Text = "Node clear: " + nodeCleanupRemoved.ToString() + " removed"; RemoveNextNodeContact();
                    });
                });
            });
        }
        private static bool IsNotFound(byte code, byte[] data)
        { return code == MeshCoreProtocol.ResponseError && data != null && data.Length >= 2 && data[1] == 2; }
        private void ObserveNodeCleanupStatus(string value)
        {
            if (!nodeCleanupBusy || activeProtocol != ProtocolMeshtastic) return;
            if (radio.SessionId != nodeCleanupSession) { FinishNodeCleanup(false, "Session changed; removals unverified."); return; }
            if (value.StartsWith("Node clear verified:")) FinishNodeCleanup(true, value);
            else if (value.StartsWith("Node clear stopped:") || value.StartsWith("Connection failed") || value == "Disconnected") FinishNodeCleanup(false, value);
        }
        private void FinishNodeCleanup(bool verified, string result)
        {
            bool local = verified && nodeCleanupAlsoLocal; nodeCleanupBusy = nodeCleanupAlsoLocal = false;
            nodeCleanupTimer.Enabled = false; if (activeProtocol == ProtocolMeshCore) routeOperationBusy = false;
            status.Text = result; AppendRawLogFileOnly("NODE CLEAR " + (verified ? "verified " : "unverified ") + result);
            MessageBox.Show(result, "Clear lists");
            if (local) ClearLocalNodesPreservingFavorites();
        }
    }
}
