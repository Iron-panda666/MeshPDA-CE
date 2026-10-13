using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private Rectangle nodeToolbarMyRect;
        private string advertLoadedIdentity="",devAdvertAcceptedMode="";
        private void OpenOwnDetail()
        {
            if(localNodeInfo==null){MessageBox.Show("Connect and wait for this node's identity.","My detail");return;}
            NodeRecord record=FindNodeRecordByNumber(localNodeInfo.Number);
            if(record==null){record=new NodeRecord();record.Node=localNodeInfo;}
            selectedNodeRecord=expandedNodeRecord=record;nodeDetailMode="Info";meshCoreContactDetailScrollOffset=0;
            meshCoreContactDetailSelectedAction=activeProtocol==ProtocolMeshCore?1:2;
            ShowPanel(nodesPanel);nodesCanvas.Invalidate();
        }
        private void RestoreAdvertHistory()
        {
            if(localNodeInfo==null || activeProtocol!=ProtocolMeshCore || advertLoadedIdentity==localNodeInfo.Id)return;
            advertLoadedIdentity=localNodeInfo.Id;devAdvertNode=localNodeInfo.Id;
            Hashtable data=AppPreferenceStore.Load(Path.Combine(GetAppFolder(),"my-adverts.ini"));string key=devAdvertNode+".";
            devAdvertMode=data[key+"Mode"] as string ?? "";devAdvertResult=data[key+"Result"] as string ?? "";
            devAdvertRequested=ParseDateOrMin(data[key+"Requested"] as string);devAdvertAccepted=ParseDateOrMin(data[key+"Accepted"] as string);
            devAdvertAcceptedMode=data[key+"AcceptedMode"] as string ?? "";
        }
        private bool SaveAdvertHistory()
        {
            if(devAdvertNode.Length==0)return false;
            try{
                string path=Path.Combine(GetAppFolder(),"my-adverts.ini");Hashtable data=AppPreferenceStore.Load(path);string key=devAdvertNode+".";
                data[key+"Mode"]=devAdvertMode;data[key+"Result"]=devAdvertResult;
                data[key+"Requested"]=DateToStore(devAdvertRequested);data[key+"Accepted"]=DateToStore(devAdvertAccepted);data[key+"AcceptedMode"]=devAdvertAcceptedMode;
                AppPreferenceStore.Save(path,data);
                return true;
            }catch(Exception ex){AppendRawLogFileOnly("Advert history NOT saved: "+ex.GetType().Name);return false;}
        }
    }
}
