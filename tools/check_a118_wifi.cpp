#include "../MeshPDA-Bridge-FW/include/BridgeWifiCodec.h"
#include <stdio.h>
#include <stdlib.h>
using namespace BridgeWifiCodec;
static int checks;
static void check(bool value,const char *name){checks++;if(!value){fprintf(stderr,"FAIL %s\n",name);exit(1);}}
int main(){
    char out[33];size_t n=0;
    check(decode("486f6d65206d657368",18,out,sizeof(out),n)&&n==9&&!strcmp(out,"Home mesh"),"SSID with space");
    check(!decode("00",2,out,sizeof(out),n),"NUL rejected");check(!decode("zz",2,out,sizeof(out),n),"hex rejected");
    check(!decode("0",1,out,sizeof(out),n),"odd hex rejected");check(!decode("6162",4,out,2,n),"buffer budget");
    check(valid("Home mesh",9," pass word ",11),"password spaces");
    check(valid("\xc4\x8d",2,"password",8),"UTF8 SSID");
    check(!valid("\xc0\x80",2,"password",8),"overlong UTF8");
    check(!valid("\xed\xa0\x80",3,"password",8),"UTF8 surrogate");
    check(!valid("\xf4\x90\x80\x80",4,"password",8),"UTF8 out of range");
    check(!valid("Home",4,"short",5),"short password");check(!valid("",0,"password",8),"empty SSID");
    char longName[34];memset(longName,'x',33);longName[33]=0;check(!valid(longName,33,"password",8),"SSID byte budget");
    char psk[65];memset(psk,'a',64);psk[64]=0;check(valid("Home",4,psk,64),"raw hex PSK");
    psk[3]='z';check(!valid("Home",4,psk,64),"raw PSK must be hex");
    check(!valid("a\nb",3,"password",8),"control characters");
    printf("PASS: %d firmware Wi-Fi codec checks\n",checks);return 0;
}
