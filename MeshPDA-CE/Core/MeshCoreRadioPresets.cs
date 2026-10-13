using System;
namespace MeshPDACE.Core {
internal sealed class MeshCoreRadioPreset { public string Name,Frequency,Bandwidth; public int SF,CR; public MeshCoreRadioPreset(string n,string f,string b,int s,int c){Name=n;Frequency=f;Bandwidth=b;SF=s;CR=c;} }
// Official api.meshcore.nz config snapshot, 2026-10-13. Presets are suggestions, not hardware detection.
internal static class MeshCoreRadioPresets { public static readonly MeshCoreRadioPreset[] Items=new MeshCoreRadioPreset[]{
new MeshCoreRadioPreset("Australia","915.800","250",10,5),
new MeshCoreRadioPreset("Australia (Narrow)","916.575","62.5",7,7),
new MeshCoreRadioPreset("Australia (Mid)","915.075","125",9,5),
new MeshCoreRadioPreset("Australia: SA, WA","923.125","62.5",8,8),
new MeshCoreRadioPreset("Australia: QLD","923.125","62.5",8,5),
new MeshCoreRadioPreset("Brazil","923.125","62.5",8,8),
new MeshCoreRadioPreset("Canada","910.525","62.5",7,5),
new MeshCoreRadioPreset("Costa Rica","910.525","125",11,5),
new MeshCoreRadioPreset("EU/UK (Narrow)","869.618","62.5",8,8),
new MeshCoreRadioPreset("EU/UK (Deprecated)","869.525","250",11,5),
new MeshCoreRadioPreset("Czech Republic (Narrow)","869.432","62.5",7,5),
new MeshCoreRadioPreset("EU 433MHz (Long Range)","433.650","250",11,5),
new MeshCoreRadioPreset("EU 433MHz (Narrow)","433.650","62.5",8,8),
new MeshCoreRadioPreset("Hungary","869.618","62.5",7,5),
new MeshCoreRadioPreset("Netherlands","869.618","62.5",7,5),
new MeshCoreRadioPreset("Netherlands (Limburg)","869.618","62.5",8,8),
new MeshCoreRadioPreset("New Zealand (Narrow)","917.375","62.5",7,5),
new MeshCoreRadioPreset("New Zealand (Gisborne)","917.375","250",11,5),
new MeshCoreRadioPreset("Portugal 433","433.375","62.5",9,6),
new MeshCoreRadioPreset("Portugal 868","869.618","62.5",7,6),
new MeshCoreRadioPreset("Slovakia","869.618","62.5",7,5),
new MeshCoreRadioPreset("Switzerland","869.618","62.5",8,8),
new MeshCoreRadioPreset("USA","910.525","62.5",7,5),
new MeshCoreRadioPreset("USA - Southern California","927.875","62.5",7,5),
new MeshCoreRadioPreset("Vietnam (Narrow)","920.250","62.5",8,5),
new MeshCoreRadioPreset("Vietnam (Deprecated)","920.250","250",11,5),
}; } }
