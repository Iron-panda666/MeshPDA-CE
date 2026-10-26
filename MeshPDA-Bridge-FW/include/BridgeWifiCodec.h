#pragma once
#include <stddef.h>
#include <stdint.h>
#include <string.h>

namespace BridgeWifiCodec {
inline int nibble(char c) {
    if (c >= '0' && c <= '9') return c - '0';
    if (c >= 'a' && c <= 'f') return c - 'a' + 10;
    if (c >= 'A' && c <= 'F') return c - 'A' + 10;
    return -1;
}
inline bool decode(const char *hex, size_t length, char *out, size_t capacity, size_t &count) {
    count = 0;
    if (!hex || !out || (length & 1) || length / 2 >= capacity) return false;
    for (size_t i=0; i<length; i+=2) {
        int a=nibble(hex[i]), b=nibble(hex[i+1]);
        if (a<0 || b<0 || !(a|b)) { memset(out,0,capacity); return false; }
        out[count++]=(char)((a<<4)|b);
    }
    out[count]=0;
    return true;
}
inline bool utf8(const char *text, size_t n) {
    for (size_t i=0;i<n;) {
        uint8_t a=(uint8_t)text[i++];
        if (a<0x80) { if (a<32 || a==127) return false; continue; }
        int more=a>=0xc2&&a<=0xdf?1:a>=0xe0&&a<=0xef?2:a>=0xf0&&a<=0xf4?3:-1;
        if (more<0 || i+(size_t)more>n) return false;
        uint8_t b=(uint8_t)text[i];
        if ((a==0xe0&&b<0xa0)||(a==0xed&&b>=0xa0)||(a==0xf0&&b<0x90)||(a==0xf4&&b>=0x90)) return false;
        while (more--) { uint8_t c=(uint8_t)text[i++]; if ((c&0xc0)!=0x80) return false; }
    }
    return true;
}
inline bool valid(const char *ssid, size_t sn, const char *password, size_t pn) {
    if (!sn || sn>32 || !utf8(ssid,sn)) return false;
    if (pn==64) { for(size_t i=0;i<pn;i++) if(nibble(password[i])<0)return false; return true; }
    return pn>=8 && pn<=63 && utf8(password,pn);
}
}
