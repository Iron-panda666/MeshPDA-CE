using System;
using System.Collections;
using System.Text;
using System.Windows.Forms;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly Hashtable meshCoreRepeatKeys=new Hashtable();
        private readonly ArrayList meshCoreRepeatTracks=new ArrayList();
        private readonly Label devRepeatSummary=new Label();
        private sealed class RepeatTrack
        {
            public ChatMessage Message;
            public MeshCoreRepeatCounter Counter;
            public int Started,Session;
            public bool Accepted,Ambiguous;
        }
        private void ClearRepeatTracking()
        {
            foreach(RepeatTrack track in meshCoreRepeatTracks)if(track.Message.RepeatStatus.Length>0)track.Message.RepeatStatus+=" (previous session)";
            foreach(byte[] key in meshCoreRepeatKeys.Values)Array.Clear(key,0,key.Length);
            meshCoreRepeatKeys.Clear();meshCoreRepeatTracks.Clear();devLayoutDirty=true;
        }
        private void RegisterRepeatTracking(ChatMessage message,byte[] command)
        {
            if(message==null || localNodeInfo==null || command.Length<7)return;
            byte[] key=meshCoreRepeatKeys[(int)command[2]] as byte[];
            if(key==null){message.RepeatStatus="unavailable (channel key not loaded)";return;}
            byte[] payload=MeshCoreGroupFingerprint.Payload(key,localNodeInfo.LongName,ReadUInt32(command,3),message.Text);
            if(payload==null || payload.Length+5>176){message.RepeatStatus="unavailable (RF log size)";return;}
            RepeatTrack track=new RepeatTrack();track.Message=message;track.Counter=new MeshCoreRepeatCounter(payload);track.Session=meshCoreRawSessionId;track.Started=Environment.TickCount;
            foreach(RepeatTrack old in meshCoreRepeatTracks){
                if(old.Counter.Payload.Length!=payload.Length)continue;int difference=0;for(int i=0;i<payload.Length;i++)difference|=payload[i]^old.Counter.Payload[i];
                if(difference==0){track.Ambiguous=old.Ambiguous=true;old.Message.RepeatStatus=message.RepeatStatus="unavailable (identical TX fingerprint)";}
            }
            if(!track.Ambiguous)message.RepeatStatus="0 observed";
            meshCoreRepeatTracks.Add(track);while(meshCoreRepeatTracks.Count>32)meshCoreRepeatTracks.RemoveAt(0);devLayoutDirty=true;
        }
        private void AcceptRepeatTracking(ChatMessage message,bool accepted)
        {
            foreach(RepeatTrack track in meshCoreRepeatTracks)if(track.Message==message){track.Accepted=accepted;if(!accepted)message.RepeatStatus="unavailable (TX not accepted)";}
        }
        private string ResolveRepeatPath(string path)
        {
            int colon=path.IndexOf(':');int bytes;if(colon<0 || !TryParseInt32(path.Substring(0,colon),out bytes) || bytes<1 || bytes>3)return path;
            string raw=path.Substring(colon+1);StringBuilder text=new StringBuilder();
            for(int offset=0;offset+bytes*2<=raw.Length;offset+=bytes*2){
                string hash=raw.Substring(offset,bytes*2),name="";int matches=0;
                foreach(string id in meshCoreContactIds){
                    MeshCoreContactInfo contact=meshCoreContactsById[id] as MeshCoreContactInfo;
                    if(contact==null || contact.AdvertType!=2)continue;
                    string key=id.StartsWith("mc:")?id.Substring(3):id;
                    if(key.StartsWith(hash)){matches++;name=Shorten(contact.DisplayName,16);}
                }
                if(text.Length>0)text.Append(" > ");text.Append(matches==1?name:hash+(matches>1?" (ambiguous)":""));
            }
            return text.ToString();
        }
        private void ObserveRepeats(byte[] payload)
        {
            foreach(RepeatTrack track in meshCoreRepeatTracks){
                if(!track.Accepted || track.Ambiguous || track.Session!=meshCoreRawSessionId || unchecked((uint)(Environment.TickCount-track.Started))>900000)continue;
                if(!track.Counter.Observe(payload))continue;
                track.Message.RepeatStatus=track.Counter.Count.ToString()+" observed";
                AddDevEvent("Heard repeat: "+ResolveRepeatPath(track.Counter.LastPath));
                chatCanvas.Invalidate();devLayoutDirty=true;
            }
        }
        private string RepeatSummary()
        {
            devRepeatSummary.ForeColor=uiText;devRepeatSummary.Font=uiFont;
            if(activeProtocol!=ProtocolMeshCore)return "Heard repeats: MeshCore RF feedback only.";
            if(meshCoreRepeatTracks.Count==0)return "Heard repeats: no outgoing channel packet tracked in this session.";
            StringBuilder text=new StringBuilder("Heard repeats (unique RF paths, session):\r\n");
            for(int i=Math.Max(0,meshCoreRepeatTracks.Count-5);i<meshCoreRepeatTracks.Count;i++){
                RepeatTrack track=(RepeatTrack)meshCoreRepeatTracks[i];text.Append(track.Message.Time.ToString("HH:mm:ss")).Append(" ").Append(Shorten(track.Message.Text,16)).Append(" / ").Append(track.Message.RepeatStatus).Append("\r\n");
                if(track.Counter.LastPath.Length>0)text.Append(ResolveRepeatPath(track.Counter.LastPath)).Append("\r\n");
            }
            return text.Append("Observations, not delivery/read receipts. Zero heard does not prove failure.").ToString();
        }
    }
}
