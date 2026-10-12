#include "../MeshPDA-Bridge-FW/include/BridgeHealth.h"
static_assert(healthPda(false,false,false,false,0)==0,"No peer: PDA OFF");
static_assert(healthPda(false,true,false,false,0)==1,"WiFi alone: PDA WAIT");
static_assert(healthPda(true,false,false,false,0)==1,"Socket alone: PDA WAIT");
static_assert(healthPda(true,false,true,true,20000)==2,"Quiet healthy lease stays OK");
static_assert(healthPda(true,false,true,true,20001)==1,"Expired app lease is WAIT");
static_assert(healthPda(true,false,true,true,uint32_t(5U-0xfffffff0U))==2,"Millis rollover");
static_assert(healthLink(2,false,true,false)==0,"Fresh node handshake required");
static_assert(healthLink(2,true,true,false)==1,"Whole route READY");
static_assert(healthLink(2,true,false,false)==0,"Node absence: LINK WAIT");
static_assert(healthLink(1,true,true,false)==0,"App absence: LINK WAIT");
static_assert(healthLink(2,true,true,true)==2,"Transport failure: LINK ERROR");
static_assert(healthNode(false,false,false,false,false,0,false,false)==HN_OFF,"No scan is not missing");
static_assert(healthNode(false,false,false,true,false,0,true,false)==HN_MISSING,"Completed scan missed selected node");
static_assert(healthNode(false,false,false,true,true,15000,false,false)==HN_FOUND,"Fresh found node");
static_assert(healthNode(false,false,false,true,true,15001,true,false)==HN_WAIT,"Stale found does not stay yellow FOUND");
static_assert(healthNode(false,false,true,true,false,0,true,false)==HN_SCAN,"Rescan after miss");
static_assert(healthNode(true,false,false,true,false,0,false,true)==HN_READY,"Live connection independent of old scan");
