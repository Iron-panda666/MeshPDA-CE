using System;
namespace MeshPDACE.Core
{
    public static class BridgeCommandReply
    {
        public static bool Accepts(string response,string token)
        {
            if(response==null || response.IndexOf("PMB ERR")>=0)return false;
            string prefix="PMB OK "+token;
            foreach(string raw in response.Replace('\r','\n').Split(new char[]{'\n'})){
                string line=raw.Trim();
                if(line.Length>=prefix.Length && line.StartsWith(prefix) && (line.Length==prefix.Length || line[prefix.Length]==' '))return true;
            }
            return false;
        }
        public static bool Expired(int start,int now,int timeout)
        {return unchecked((uint)(now-start))>=(uint)Math.Max(1,timeout);}
        public static bool ResponseComplete(bool hasBytes,int lastBytes,int now)
        {return hasBytes && Expired(lastBytes,now,220);}
        public static string Failure(string response,string step)
        {
            response=response??"";
            if(response.Length==0 || response.IndexOf("no_response")>=0 || response.IndexOf("bridge_cmd_unreachable")>=0)
                return "M5 did not reply during "+step+". Check the PDA connection to the M5 Wi-Fi/BT link. This does not establish an incorrect BLE PIN.";
            if(response.IndexOf("ble_busy")>=0)return "M5 is busy with BLE. Changing its PIN requires disconnecting the node first; the current PIN was not replaced.";
            if(response.IndexOf("ble_pin_format")>=0)return "M5 rejected the PIN format. Use six digits.";
            return "M5 did not acknowledge "+step+". The operation stopped before the next step.";
        }
    }
}
