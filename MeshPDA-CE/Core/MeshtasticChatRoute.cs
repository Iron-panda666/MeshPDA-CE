using System;
namespace MeshPDACE.Core
{
    internal static class MeshtasticChatRoute
    {
        public static uint Target(int tab,uint peer)
        {
            if(tab==0)return UInt32.MaxValue;
            if(tab==1 && peer!=0 && peer!=UInt32.MaxValue)return peer;
            throw new InvalidOperationException(tab==2?"Events are read-only. Choose a channel or private chat.":"Select a node for this private conversation.");
        }
        public static string Tag(int index)
        {
            if(index<0 || index>7)throw new ArgumentOutOfRangeException("index");
            return "mt:"+index.ToString();
        }
        public static int Index(string tag)
        {
            return tag!=null&&tag.Length==4&&tag.StartsWith("mt:")&&tag[3]>='0'&&tag[3]<='7'?tag[3]-'0':-1;
        }
    }
}
