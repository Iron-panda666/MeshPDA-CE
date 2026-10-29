"""USB acceptance check: runtime radio transitions, no RF messages or credentials.
Requires pyserial. Run against the verified M5 PLUS2, not a mesh node.
"""
import argparse,json,time

def main():
 import serial
 from serial.tools import list_ports
 p=argparse.ArgumentParser();p.add_argument('--port',default='COM3');p.add_argument('--cycles',type=int,default=3);a=p.parse_args()
 ports=[x for x in list_ports.comports() if x.device.upper()==a.port.upper()]
 assert len(ports)==1 and ports[0].vid==0x1a86 and ports[0].pid==0x55d4,'Unexpected USB identity'
 s=serial.Serial(port=None,baudrate=115200,timeout=.15);s.dtr=False;s.rts=False;s.port=a.port;s.open()
 def command(text,seconds=.8):
  s.reset_input_buffer();s.write((text+'\n').encode('ascii'));s.flush();data=bytearray();end=time.monotonic()+seconds
  while time.monotonic()<end:data.extend(s.read(max(1,s.in_waiting)))
  raw=data.decode('utf-8','replace');assert not any(x in raw for x in ['Guru Meditation','assert failed','rst:0x','abort()']), 'Unexpected reset/panic'
  return raw
 def status():
  lines=[x for x in command('PMB STATUS').splitlines() if x.startswith('PMB OK fw=')]
  assert lines,'No status reply';return dict(x.split('=',1) for x in lines[-1].split() if '=' in x)
 rows=[]
 try:
  first=status();assert first['fw']=='A119';boot=first['boot_count'];last=int(first['uptime_ms'])
  for _ in range(a.cycles):
   for mode in ['BT_BLE','WIFI_BLE','WIFI_TCP','BT_TCP']:
    assert 'PMB OK mode='+mode in command('PMB MODE '+mode,1.8)
    r=status();assert r['mode']==mode and r['boot_count']==boot and int(r['uptime_ms'])>last
    assert r['wifi_radio']==('off' if mode=='BT_BLE' else 'on')
    if mode=='BT_BLE':assert r['wifi_state']=='disabled' and r['ap']=='0.0.0.0' and r['bt']=='1'
    last=int(r['uptime_ms']);rows.append({k:r[k] for k in ['mode','wifi_radio','wifi_state','boot_count','uptime_ms','heap_internal','heap_largest','psram_free','bt']})
  command('PMB MODE BT_BLE',1.8)
  for cmd in ['PMB WIFISCAN START','PMB WIFISET_HEX 54455354 70617373776f7264','PMB WIFI TEST password']:
   assert 'PMB ERR wifi_disabled_in_bt_ble' in command(cmd)
  # Pass the 10-second STA retry interval; OFF must survive background work.
  time.sleep(12)
  final=status();assert final['wifi_radio']=='off' and final['wifi_state']=='disabled' and final['boot_count']==boot and int(final['uptime_ms'])>last
  print(json.dumps({'firmware':'A119','transitions':len(rows)+1,'cycles':a.cycles,'same_boot':True,'background_retry_did_not_enable_wifi':True,'scan_and_both_provisioning_commands_rejected':True,'final_mode':'BT_BLE','samples':rows,'final_memory':{k:final[k] for k in ['heap_internal','heap_largest','psram_free']},'pda_ble_rf_acceptance':'not tested'},indent=2))
 finally:s.close()
if __name__=='__main__':main()
