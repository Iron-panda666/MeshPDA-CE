using System;
using System.Collections;
using System.IO;

namespace MeshPDACE.Core
{
    internal sealed partial class RadioClient
    {
        private readonly Hashtable nodeCleanupSnapshot = new Hashtable(), nodeCleanupFrames = new Hashtable();
        private int nodeCleanupPhase, nodeCleanupTick;
        private uint[] nodeCleanupProtected;
        private ArrayList nodeCleanupTargets;
        private string nodeCleanupFolder;
        private bool nodeCleanupOverflow;
        private System.Threading.Timer nodeCleanupDeadline;

        public void ClearConnectedNodeList(uint[] protectedNodes, string backupFolder)
        {
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                if (!CanReadLocalConfig) throw new InvalidOperationException("Finish synchronization first.");
                nodeCleanupProtected = (uint[])protectedNodes.Clone(); nodeCleanupFolder = backupFolder;
                nodeCleanupPhase = 1; nodeCleanupTick = Environment.TickCount;
                try { RequestCleanupSnapshot(); nodeCleanupDeadline = new System.Threading.Timer(delegate(object state) { PollNodeCleanupTimeout(); }, null, 61000, System.Threading.Timeout.Infinite); }
                catch { ClearNodeCleanup(); throw; }
            }
            SetStatus("Node clear: reading fresh NodeDB");
        }
        private void RequestCleanupSnapshot()
        {
            nodeCleanupSnapshot.Clear(); nodeCleanupFrames.Clear(); nodeCleanupOverflow = false;
            nonce = NextPacketId(); configRequestPending = true; configRequestTick = Environment.TickCount;
            transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
            StartAdminOperationDeadline();
        }
        private void ClearNodeCleanup()
        { if (nodeCleanupDeadline != null) { nodeCleanupDeadline.Dispose(); nodeCleanupDeadline = null; } nodeCleanupPhase = 0; nodeCleanupProtected = null; nodeCleanupTargets = null; nodeCleanupSnapshot.Clear(); nodeCleanupFrames.Clear(); }
        private void StopNodeCleanup(string reason)
        { ClearNodeCleanup(); SetStatus("Node clear stopped: " + reason + "; partial changes may have applied. Reload before retrying."); }
        private void PollNodeCleanupTimeout()
        { lock (sendLock) { if (nodeCleanupPhase > 0 && unchecked((uint)(Environment.TickCount - nodeCleanupTick)) > 60000) StopNodeCleanup("timeout"); } }
        private void ObserveNodeCleanup(FromRadioItem item, byte[] payload, bool complete)
        {
            if (nodeCleanupPhase == 0) return;
            if (item.Kind == FromRadioKind.Node && item.Node != null)
            {
                if (nodeCleanupSnapshot.Count >= 1024 && !nodeCleanupSnapshot.Contains(item.Node.Number)) { nodeCleanupOverflow = true; return; }
                nodeCleanupSnapshot[item.Node.Number] = item.Node; nodeCleanupFrames[item.Node.Number] = payload;
            }
            if (complete && nodeCleanupPhase == 1)
            {
                if (nodeCleanupOverflow || !nodeCleanupSnapshot.Contains(localNodeNumber)) { StopNodeCleanup("incomplete NodeDB snapshot"); return; }
                nodeCleanupTargets = new ArrayList();
                foreach (NodeInfo node in nodeCleanupSnapshot.Values)
                {
                    bool keep = node.Number == localNodeNumber || node.IsNodeFavorite;
                    foreach (uint number in nodeCleanupProtected) if (node.Number == number) keep = true;
                    if (!keep && node.Number != 0 && node.Number != 0xffffffff) nodeCleanupTargets.Add(node.Number);
                }
                try
                {
                    Directory.CreateDirectory(nodeCleanupFolder);
                    string file = Path.Combine(nodeCleanupFolder, "node-before-clear-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N") + ".tsv");
                    using (StreamWriter writer = new StreamWriter(file, false, System.Text.Encoding.UTF8))
                    { writer.WriteLine("MeshPDA MT NodeDB frame backup 1"); foreach (byte[] frame in nodeCleanupFrames.Values) writer.WriteLine(Convert.ToBase64String(frame)); }
                    nodeCleanupPhase = 2;
                    transport.WriteFrame(MeshtasticCodec.EncodeGetChannel(localNodeNumber, NextPacketId(), 0));
                    SetStatus("Node clear: requesting secure authorization");
                }
                catch (Exception ex) { StopNodeCleanup("backup/auth failed: " + ex.GetType().Name); }
            }
            else if (nodeCleanupPhase == 2 && item.Kind == FromRadioKind.AdminChannel && item.Number == localNodeNumber && item.Channel != null && item.Channel.Index == 0)
            {
                byte[] key = item.SessionPasskey;
                if (key == null || key.Length == 0) { StopNodeCleanup("no secure session key"); return; }
                try
                {
                    foreach (uint number in nodeCleanupTargets)
                        transport.WriteFrame(MeshtasticCodec.EncodeRemoveNode(localNodeNumber, NextPacketId(), number, key));
                    nodeCleanupPhase = 3; RequestCleanupSnapshot(); SetStatus("Node clear: checking fresh NodeDB");
                }
                catch { StopNodeCleanup("write failed"); }
                finally { Array.Clear(key, 0, key.Length); }
            }
            else if (complete && nodeCleanupPhase == 3)
            {
                if (nodeCleanupOverflow || !nodeCleanupSnapshot.Contains(localNodeNumber)) { StopNodeCleanup("incomplete verification"); return; }
                int remaining = 0, count = nodeCleanupTargets.Count;
                foreach (uint number in nodeCleanupTargets) if (nodeCleanupSnapshot.Contains(number)) remaining++;
                if (remaining != 0) { StopNodeCleanup("entries remain or reappeared"); return; }
                ClearNodeCleanup(); SetStatus("Node clear verified: " + count.ToString() + " removed; favorites/own node kept.");
            }
        }
    }
}
