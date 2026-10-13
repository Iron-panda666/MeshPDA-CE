using System;
using System.Globalization;

namespace MeshPDACE.Core
{
    public static class MeshCoreTelemetry
    {
        private static long Number(byte[] data, int offset, int size, bool signed)
        {
            long value=0; for(int i=0;i<size;i++) value=(value<<8)|data[offset+i];
            if(signed && (data[offset]&128)!=0) value-=1L<<(size*8);
            return value;
        }
        private static string Value(double value,string unit)
        { return value.ToString("0.###",CultureInfo.InvariantCulture)+(unit.Length==0?"":" "+unit); }
        // CayenneLPP sensor values are big-endian. Reject incomplete layouts
        // before publishing readings, rather than presenting partial success.
        public static TelemetryInfo Parse(byte[] data,int offset,out string error)
        {
            error=""; TelemetryInfo result=new TelemetryInfo();
            if(data==null || offset<0 || offset>data.Length){error="Invalid telemetry payload";return null;}
            while(offset<data.Length){
                if(data.Length-offset<2){error="Truncated sensor header";return null;}
                int channel=data[offset++],type=data[offset++],size=0;
                string key="",unit="";double divisor=1;bool signed=false;
                switch(type){
                    case 0:size=1;key="Digital in";break;
                    case 1:size=1;key="Digital out";break;
                    case 2:case 3:size=2;key=type==2?"Analog in":"Analog out";divisor=100;signed=true;break;
                    case 100:size=4;key="Sensor";break;
                    case 101:size=2;key="Lux";unit="lx";break;
                    case 102:size=1;key="Presence";break;
                    case 103:size=2;key="Temp";unit="C";divisor=10;signed=true;break;
                    case 104:size=1;key="Humidity";unit="%";divisor=2;break;
                    case 113:size=6;key="Acceleration";unit="g";divisor=1000;signed=true;break;
                    case 115:size=2;key="Pressure";unit="hPa";divisor=10;break;
                    case 116:size=2;key="Voltage";unit="V";divisor=100;break;
                    case 117:size=2;key="Current";unit="A";divisor=1000;break;
                    case 118:size=4;key="Frequency";unit="Hz";break;
                    case 120:size=1;key="Battery";unit="%";break;
                    case 121:size=2;key="Altitude";unit="m";signed=true;break;
                    case 125:size=2;key="Concentration";unit="ppm";break;
                    case 128:size=2;key="Power";unit="W";break;
                    case 130:size=4;key="Distance";unit="m";divisor=1000;break;
                    case 131:size=4;key="Energy";unit="kWh";divisor=1000;break;
                    case 132:size=2;key="Direction";unit="deg";break;
                    case 133:size=4;key="Unix time";unit="s";break;
                    case 134:size=6;key="Gyroscope";unit="deg/s";divisor=100;signed=true;break;
                    case 135:size=3;key="RGB";break;
                    case 136:size=9;key="GPS";break;
                    case 142:size=1;key="Switch";break;
                    default:error="Unsupported LPP type "+type.ToString();return null;
                }
                if(data.Length-offset<size){error="Truncated "+key;return null;}
                string text;
                if(type==136)text=Value(Number(data,offset,3,true)/10000.0,"")+", "+Value(Number(data,offset+3,3,true)/10000.0,"")+" / "+Value(Number(data,offset+6,3,true)/100.0,"m");
                else if(size==6)text=Value(Number(data,offset,2,signed)/divisor,"")+", "+Value(Number(data,offset+2,2,signed)/divisor,"")+", "+Value(Number(data,offset+4,2,signed)/divisor,unit);
                else if(type==135)text=data[offset].ToString()+", "+data[offset+1].ToString()+", "+data[offset+2].ToString();
                else text=Value(Number(data,offset,size,signed)/divisor,unit);
                if(channel!=1)key+=" [C"+channel.ToString()+"]";
                if(result.Values.Contains(key)){error="Duplicate sensor "+key;return null;}
                result.Set(key,text);offset+=size;
            }
            if(!result.HasAny){error="Empty telemetry response";return null;}
            return result;
        }
    }
    public sealed class TelemetryRequestMatch
    {
        public readonly int Session; public readonly string Identity;
        public uint Tag; public int StartedTick,TimeoutMs; public bool Started,Accepted;
        public uint BridgeToken,NodeEpoch;
        public TelemetryRequestMatch(int session,string identity){Session=session;Identity=identity;}
        public bool Matches(int session,uint tag){return Accepted && session==Session && Tag!=0 && Tag==tag;}
        public bool BridgeChanged(uint token,uint epoch,bool ready)
        {return BridgeToken!=0 && (!ready || token!=BridgeToken || epoch!=NodeEpoch);}
        public bool Expired(int now){return Started && unchecked((uint)(now-StartedTick))>=(uint)TimeoutMs;}
        public void Start(int now,int timeout){Started=true;StartedTick=now;TimeoutMs=Math.Max(1000,Math.Min(90000,timeout));}
        public void Accept(uint tag,int now,int timeout){Tag=tag;Accepted=true;Start(now,timeout);}
    }
}
