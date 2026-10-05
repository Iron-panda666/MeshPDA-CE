using System;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly AdvertRefreshQueue meshCoreAdvertRefresh = new AdvertRefreshQueue();

        private void QueueMeshCoreAdvertRefresh(byte[] payload)
        {
            if (payload.Length != 33)
            {
                AppendRawLog("MESHCORE invalid advert key length " + payload.Length.ToString());
                return;
            }
            if (!IsMeshCoreRawReady()) return;
            string key = "mc:" + MeshCoreProtocol.Hex(payload, 1, 32);
            if (!meshCoreAdvertRefresh.Add(key))
                AppendRawLog("MESHCORE advert refresh backlog full; skipped " + meshCoreAdvertRefresh.Dropped.ToString());
            else
                AppendRawLogFileOnly("MESHCORE advert refresh pending " + key);
            // Schedule on the next timer tick, after the current RX batch.
            meshCoreCommandTimer.Enabled = true;
        }

        private void ScheduleMeshCoreAdvertRefresh()
        {
            if (!IsMeshCoreRawReady() || meshCoreContactSyncActive ||
                meshCoreCurrentCommand != null || meshCoreCommandQueue.Count != 0) return;
            // Give due inbox polls priority, including continuation of a drain.
            if (DateTime.Now >= nextMeshCoreInboxPoll) return;
            string key = meshCoreAdvertRefresh.Take(Environment.TickCount);
            if (key == null) return;
            MeshCoreQueuedCommand command = new MeshCoreQueuedCommand(
                MeshCoreProtocol.CreateGetContactByKey(key), "advert refresh", 5000, null, 1);
            command.AdvertRefreshKey = key;
            meshCoreCommandQueue.Add(command);
        }

        private bool AdvertRefreshResponseMatches(byte code, byte[] payload)
        {
            if (code == MeshCoreProtocol.ResponseError) return true;
            if (code != MeshCoreProtocol.ResponseContact) return false;
            return MeshCoreProtocol.IsContactReplyForKey(payload, meshCoreCurrentCommand.AdvertRefreshKey);
        }

        private void CompleteMeshCoreAdvertRefresh(MeshCoreQueuedCommand command, byte code, byte[] payload)
        {
            if (code == MeshCoreProtocol.ResponseError)
            {
                meshCoreAdvertRefresh.BackOff(Environment.TickCount);
                AppendRawLog("MESHCORE advert refresh rejected; cached contact retained");
                return;
            }
            MeshCoreContactInfo contact = ParseMeshCoreContactPayload(payload);
            if (contact == null || contact.ContactId != command.AdvertRefreshKey) return;
            UpsertMeshCoreContact(contact, false);
            FlushMeshCoreContactStoreIfDue(false);
            AppendRawLog("MESHCORE advert refreshed " + Shorten(contact.DisplayName, 20));
        }
    }
}
