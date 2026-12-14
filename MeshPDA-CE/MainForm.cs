/*
███    ███ ███████ ███████ ██   ██ ██████  ██████   █████         ██████ ███████
████  ████ ██      ██      ██   ██ ██   ██ ██   ██ ██   ██       ██      ██
██ ████ ██ █████   ███████ ███████ ██████  ██   ██ ███████ █████ ██      █████
██  ██  ██ ██           ██ ██   ██ ██      ██   ██ ██   ██       ██      ██
██      ██ ███████ ███████ ██   ██ ██      ██████  ██   ██        ██████ ███████

The PDA is old. The bugs are brand new.
Anthill Inside. No ants were overclocked during development.
*/

using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.IO.Ports;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm : Form
    {
        private const string AppDisplayName = "MeshPDA-CE - Ver. 03-A119";
        private const string AppChangeTitle = "Connection setup, M5 Wi-Fi and chat channel selection";
        private const string AppBuildDate = "2026-10-18";
        private const string AppLicense = "Open source";
        private const string TagMeshtasticOnly = "MESHTASTIC_ONLY";
        private const string TagMeshCoreOnly = "MESHCORE_ONLY";
        private readonly RadioClient radio = new RadioClient();
        private readonly Panel content = new Panel();
        private readonly Panel devPanel = new Panel();
        private readonly Panel connectPanel = new Panel();
        private readonly Panel nodesPanel = new Panel();
        private readonly Panel chatPanel = new Panel();
        private readonly Panel channelPanel = new Panel();
        private readonly Panel mapPanel = new Panel();
        private readonly Panel settingsPanel = new Panel();
        private readonly Panel mainMenuPanel = new Panel();
        private readonly Panel overviewPanel = new Panel();
        private readonly Panel protocolChooserPanel = new Panel();
        private readonly Panel easterEggPanel = new Panel();
        private readonly Panel overviewStatusDot = new Panel();
        private readonly Label overviewStatus = new Label();
        private readonly Label overviewNodes = new Label();
        private readonly Label overviewBattery = new Label();
        private readonly Panel overviewBatteryIcon = new Panel();
        private readonly Label overviewPdaBattery = new Label();
        private readonly Label overviewClock = new Label();
        private readonly Label status = new Label();
        private readonly Label localNode = new Label();
        private readonly Label devLocalInfo = new Label();
        private readonly Label devTelemetry = new Label();
        private readonly Label devRawLog = new Label();
        private readonly Label devApiLabel = new Label();
        private readonly Label nodeDetails = new Label();
        private readonly Panel nodeBottomPanel = new Panel();
        private readonly Button nodeInfoTab = new Button();
        private readonly Button nodeMsgTab = new Button();
        private readonly Button nodePingTab = new Button();
        private readonly Panel nodeMsgPanel = new Panel();
        private readonly TextBox nodeMsgInput = new TextBox();
        private readonly Panel nodePingPanel = new Panel();
        private readonly Label nodePingResult = new Label();
        private readonly Panel reconnectPanel = new Panel();
        private readonly Label reconnectText = new Label();
        private readonly TextBox host = new TextBox();
        private readonly TextBox portBox = new TextBox();
        private readonly ComboBox connectModeBox = new ComboBox();
        private readonly Label connectModeTitle = new Label();
        private readonly Label connectModeDetails = new Label();
        private readonly TextBox bridgeIp = new TextBox();
        private readonly TextBox bridgePort = new TextBox();
        private readonly TextBox bridgeTargetIp = new TextBox();
        private readonly TextBox bridgeTargetPort = new TextBox();
        private readonly ComboBox bridgeComBox = new ComboBox();
        private readonly ComboBox bridgeBaudBox = new ComboBox();
        private readonly ComboBox bridgeBleProfileBox = new ComboBox();
        private readonly ListBox bridgeBleDevices = new ListBox();
        private readonly TextBox bridgeBlePin = new TextBox();
        private readonly Button bridgeBlePinDone = new Button();
        private readonly Hashtable blePinsByAddress = new Hashtable();
        private string editingBlePinKey = "";
        private bool loadingBlePin;
        private bool applyingBlePin;
        private readonly Label bridgeBleStatus = new Label();
        private readonly Label connectSessionStatus = new Label();
        private readonly Button bridgeBleScanButton = new Button();
        private readonly Button bridgeBleConnectButton = new Button();
        private Button bridgeDisconnectButton;
        private readonly CheckBox connectExpertBox = new CheckBox();
        private readonly CheckBox keepAwakeConnectedBox = new CheckBox();
        private int lastLaidOutConnectMode = -1;
        private readonly ArrayList connectDirectTargetControls = new ArrayList();
        private readonly ArrayList connectBridgeLinkControls = new ArrayList();
        private readonly ArrayList connectBleControls = new ArrayList();
        private readonly ArrayList connectSerialControls = new ArrayList();
        private readonly ArrayList connectSerialBaudControls = new ArrayList();
        private readonly ArrayList connectUpstreamControls = new ArrayList();
        private readonly ArrayList connectProxyControls = new ArrayList();
        private readonly ArrayList connectBridgeStatusControls = new ArrayList();
        private readonly ArrayList connectActionControls = new ArrayList();
        private readonly ArrayList connectDetailsControls = new ArrayList();
        private readonly TextBox nodeLongName = new TextBox();
        private readonly TextBox nodeShortName = new TextBox();
        private readonly ComboBox regionBox = new ComboBox();
        private readonly ComboBox roleBox = new ComboBox();
        private readonly ComboBox modemPresetBox = new ComboBox();
        private readonly ComboBox maxHopsBox = new ComboBox();
        private readonly ComboBox mapSourceBox = new ComboBox();
        private readonly ComboBox mapDatasetBox = new ComboBox();
        private readonly TextBox mapPath = new TextBox();
        private readonly CheckBox positionEnabled = new CheckBox();
        private readonly ComboBox positionSourceBox = new ComboBox();
        private readonly TextBox fixedLatitude = new TextBox();
        private readonly TextBox fixedLongitude = new TextBox();
        private readonly TextBox fixedAltitude = new TextBox();
        private readonly ComboBox positionIntervalBox = new ComboBox();
        private readonly ComboBox gpsUpdateIntervalBox = new ComboBox();
        private readonly ComboBox localMapRefreshBox = new ComboBox();
        private readonly CheckBox smartPositionEnabled = new CheckBox();
        private readonly ComboBox positionPrecisionBox = new ComboBox();
        private readonly CheckBox showPositionOnMap = new CheckBox();
        private readonly CheckBox sharePositionToMesh = new CheckBox();
        private readonly CheckBox saveTrackToSd = new CheckBox();
        private readonly TextBox lowBatteryVoltage = new TextBox();
        private readonly ComboBox screenThemeBox = new ComboBox();
        private readonly ComboBox screenBrightnessBox = new ComboBox();
        private readonly ComboBox screenFullscreenBox = new ComboBox();
        private readonly ComboBox screenDisplayModeBox = new ComboBox();
        private readonly ComboBox screenOrientationBox = new ComboBox();
        private readonly ComboBox screenScaleBox = new ComboBox();
        private readonly Label infoVersion = new Label();
        private readonly Label infoChanges = new Label();
        private readonly Label infoHardware = new Label();
        private readonly Label infoStorage = new Label();
        private readonly Label infoInterfaces = new Label();
        private readonly ComboBox memoryModeBox = new ComboBox();
        private readonly CheckBox sdLoggingEnabled = new CheckBox();
        private readonly TextBox dataPath = new TextBox();
        private readonly Label memoryStatus = new Label();
        private readonly ComboBox backupIntervalBox = new ComboBox();
        private readonly TextBox backupPath = new TextBox();
        private readonly Label lastBackup = new Label();
        private readonly Timer backupTimer = new Timer();
        private readonly CheckBox telemetryEnabled = new CheckBox();
        private readonly CheckBox telemetryDevEnabled = new CheckBox();
        private readonly CheckBox telemetryNodeEnabled = new CheckBox();
        private readonly CheckBox autoReplyEnabled = new CheckBox();
        private readonly CheckBox autoReplyPrivateEnabled = new CheckBox();
        private readonly ComboBox defaultChatBox = new ComboBox();
        private readonly ComboBox privateMessageModeBox = new ComboBox();
        private readonly CheckBox privateUnreadEnabled = new CheckBox();
        private readonly ComboBox autoReplyMinutesBox = new ComboBox();
        private readonly ComboBox autoReplyCooldownBox = new ComboBox();
        private readonly Timer autoReplyTimer = new Timer();
        private readonly Timer easterEggTimer = new Timer();
        private readonly Timer overviewTimer = new Timer();
        private readonly Timer ramTelemetryTimer = new Timer();
        private readonly Timer localGpsRefreshTimer = new Timer();
        private readonly Timer keepAwakeTimer = new Timer();
        private readonly Timer meshCoreCommandTimer = new Timer();
        private readonly Timer meshCoreContactStoreLoadTimer = new Timer();
        private readonly DevViewport nodesCanvas = new DevViewport();
        private Bitmap nodesCanvasBuffer;
        private int meshCoreContactStoreLastPaintAt;
        private readonly ListView nodes = new ListView();
        private readonly ListBox channels = new ListBox();
        private readonly ListBox chatMessages = new ListBox();
        private readonly Button meshCoreContactAddButton = new Button();
        private bool meshCoreContactAddBusy;
        private readonly ListView channelList = new ListView();
        private readonly Label channelDetails = new Label();
        private readonly Panel meshtasticChannelActions = new Panel();
        private readonly Button meshtasticChannelAddButton = new Button();
        private readonly Button meshtasticChannelEditButton = new Button();
        private readonly Button meshtasticChannelDeleteButton = new Button();
        private readonly Button meshtasticChannelSyncButton = new Button();
        private readonly Panel meshCoreChannelsPanel = new Panel();
        private readonly TextBox meshCoreChannelInput = new TextBox();
        private readonly Button meshCoreChannelAdd = new Button();
        private readonly Button meshCoreChannelUse = new Button();
        private readonly Button meshCoreChannelDelete = new Button();
        private readonly ListBox meshCoreChannelList = new ListBox();
        private readonly Label meshCoreChannelDetails = new Label();
        private readonly Panel chatTabsPanel = new Panel();
        private readonly Button chatMainTab = new Button();
        private readonly Button chatPrivateTab = new Button();
        private readonly Button chatAdminTab = new Button();
        private readonly Button chatRoomPrev = new Button();
        private readonly Button chatRoomNext = new Button();
        private readonly Button chatRoomClose = new Button();
        private readonly Button chatChannelInfo = new Button();
        private readonly Panel chatCanvas = new Panel();
        private readonly Panel chatInputPanel = new Panel();
        private readonly TextBox chatInput = new TextBox();
        private readonly Button meshCoreHashtagButton = new Button();
        private readonly Button chatSendButton = new Button();
        private readonly Label chatTarget = new Label();
        private readonly Panel chatTargetPanel = new Panel();
        private readonly Button protocolMeshtasticButton = new Button();
        private readonly Button protocolMeshCoreButton = new Button();
        private readonly Panel softKeyboardPanel = new Panel();
        private TextBox activeTextBox;
        private bool softKeyboardCaps;
        private readonly Panel sipSpacer = new Panel();
        private readonly Panel keyboardDonePanel = new Panel();
        private readonly Button keyboardDoneButton = new Button();
        private readonly Timer keyboardLayoutTimer = new Timer();
        private bool textKeyboardOpen;
        private bool nativeKeyboardOpen;
        private DateTime nativeKeyboardRequestedAt = DateTime.MinValue;
        private bool keyboardLayoutBusy;
        private readonly Hashtable nodeItemsByNumber = new Hashtable();
        private readonly Hashtable channelInfosByIndex = new Hashtable();
        private readonly Hashtable channelStatsByIndex = new Hashtable();
        private readonly Hashtable autoReplyAnswered = new Hashtable();
        private readonly ArrayList chatHistory = new ArrayList();
        private readonly Hashtable privateChatNames = new Hashtable();
        private readonly ArrayList privateChatNodes = new ArrayList();
        // Remember the draft and scroll position. One copy of the chat history is plenty.
        private readonly Hashtable chatViewStates = new Hashtable();
        private string displayedChatStateKey = "";
        private int meshCoreChatChannelIndex = -1;
        private bool meshCoreChatSlotIsAmbiguous;
        private uint lastPrivateChatNode;

        private sealed class ChatViewState
        {
            public string Draft = "";
            public int ScrollOffset;
            public ChatScrollPosition ReadingPosition;
        }

        private sealed class ChatChannelChoice
        {
            public int Index;
            public string Tag = "";
            public string Name = "";
            public int Unread;

            public override string ToString()
            {
                return Name + " [" + Index.ToString() + "]" +
                    (Unread > 0 ? " (" + Unread.ToString() + ")" : "");
            }
        }
        private readonly Hashtable meshCoreContactsById = new Hashtable();
        private readonly ArrayList meshCoreContactIds = new ArrayList();
        private readonly Hashtable meshCoreContactRowsById = new Hashtable();
        private readonly ArrayList meshCoreContactRowIds = new ArrayList();
        private readonly Hashtable pictogramImages = new Hashtable();
        private readonly ArrayList embeddedImageStreams = new ArrayList();
        private readonly string[] meshCoreHashtagCatalog = new string[] { "#meshcore", "#praha", "#brno", "#ostrava", "#test", "#info", "#sos", "#cz", "#sk", "#bbs" };
        private readonly ArrayList meshCoreHashtags = new ArrayList();
        private readonly Hashtable meshCoreChannelUnread = new Hashtable();
        private readonly Hashtable meshCoreChannelUnreadSlots = new Hashtable();
        private string selectedMeshCoreChannel = "";
        private string meshCorePublicHashtag = "";
        private int meshCoreChannelScrollOffset;
        private ChatMessage lastPendingTxMessage;
        private TcpClient meshCoreRawClient;
        private Stream meshCoreRawStream;
        private SerialPort meshCoreRawSerialPort;
        private SerialPort bridgeBtCommandPort;
        private readonly object bridgeBtSerialLock = new object();
        private System.Threading.Thread meshCoreRawThread;
        private MeshCoreRawReadState meshCoreRawReadState;
        private volatile bool meshCoreRawStop;
        private int meshCoreRawSessionId;
        private volatile bool meshCoreRawConnectBusy;
        private MeshCoreRawConnectRequest meshCoreRawConnectRequest;
        private bool meshCoreRawVerified;
        private readonly BridgeNodeState bridgeNodeState = new BridgeNodeState();
        private bool meshCoreWaitingForNode;
        private DateTime meshCoreRawStartedAt = DateTime.MinValue;
        private readonly ArrayList meshCoreCommandQueue = new ArrayList();
        private MeshCoreQueuedCommand meshCoreCurrentCommand;
        private volatile bool bridgeBleScanBusy;
        private volatile bool bridgeBleScanCancelRequested;
        private string bridgeBleScanProfile = "AUTO";
        private int bridgeBleScanMode;
        private string bridgeBleScanCommandIp = "192.168.77.1";
        private string selectedSerialComCache = "COM3";
        private int selectedSerialBaudCache = 115200;
        private long meshCoreRawTxBytes;
        private long meshCoreRawRxBytes;
        private long meshCoreParsedRxFrames;
        private long meshCoreParsedChannelMessages;
        private long meshCoreParsedDirectMessages;
        private long meshCoreMessageParseErrors;
        private long bridgePdaToM5Bytes;
        private long bridgeM5ToPdaBytes;
        private long bridgeBleTxBytes;
        private long bridgeBleRxBytes;
        private long bridgeBleRxDropped = -1;
        private long bridgeBleRxOversized = -1;
        private long bridgeBleRxCleared = -1;
        private long bridgePdaForwardedFrames = -1;
        private long bridgePdaPartialWrites = -1;
        private long bridgePdaWriteFailures = -1;
        private long bridgePdaAbortedFrames = -1;
        private long bridgePdaPendingBytes = -1;
        private string bridgeBleSecure = "";
        private string bridgeBleAuth = "";
        private string bridgeBleBond = "";
        private string bridgeMeshCoreProbe = "";
        private string bridgeMeshCoreReady = "";
        private string bridgeBleError = "";
        private string bridgeLastCommand = "";
        private string bridgeLastResponse = "";
        private string bridgeLastDiagnostics = "";
        private bool bridgeAutoReconnectWanted;
        private DateTime nextBridgeAutoReconnect = DateTime.MinValue;
        private int bridgeAutoReconnectAttempt;
        private bool powerSuspendActive;
        private bool powerResumeReconnectWanted;
        private DateTime lastPowerEventAt = DateTime.MinValue;
        private string lastPowerEvent = "startup";
        private readonly ArrayList meshCoreRxBytes = new ArrayList();
        private int meshCoreInboxDrainRemaining;
        private DateTime nextMeshCoreInboxPoll = DateTime.MinValue;
        private DateTime lastMeshCoreInboxPoll = DateTime.MinValue;
        private DateTime lastMeshCoreInboxRx = DateTime.MinValue;
        private bool meshCoreNetworkTimeValid;
        private long meshCoreNetworkTimeOffsetSeconds;
        private DateTime meshCoreNetworkTimeLastSync = DateTime.MinValue;
        private int meshCoreExpectedContacts;
        private int meshCoreSyncedContacts;
        private bool meshCoreContactSyncActive;
        private readonly ArrayList meshCoreNodeContactIds = new ArrayList();
        private bool meshCoreNodeContactSnapshotComplete;
        private bool meshCoreContactSnapshotChangedDuringSync;
        private bool loadingMeshCoreContactStore;
        private StreamReader meshCoreContactStoreReader;
        private bool meshCoreContactStoreLoadStarted;
        private int meshCoreContactStoreLoadProcessed;
        private int meshCoreContactStoreLoadSkipped;
        private string meshCoreContactStoreLoadFailure = "";
        private bool meshCoreContactStoreDirty;
        private DateTime lastMeshCoreContactStoreSave = DateTime.MinValue;
        private DateTime nextMeshCoreContactStoreSave = DateTime.MinValue;
        private int meshCoreNewContactCount;
        private int meshCoreUnreadDirectCount;
        private int meshCoreUnreadPublicCount;
        private bool meshCoreBufferedPumpQueued;
        private bool suppressNodeUiRefresh;
        private int meshCoreContactRawLogCounter;
        private int meshCoreRawRxLogCounter;
        private int meshCoreTxAttemptCount;
        private int meshCoreAckCount;
        private int meshCoreRetryCount;
        private int meshCoreTimeoutCount;
        private int meshCoreTxFailCount;
        private DateTime meshCoreLastTxAt = DateTime.MinValue;
        private DateTime meshCoreLastRxAt = DateTime.MinValue;
        private DateTime meshCoreLastAckAt = DateTime.MinValue;
        private DateTime meshCoreLastRetryAt = DateTime.MinValue;
        private string meshCoreLastTxLabel = "";
        private string meshCoreLastAck = "";
        private int meshCoreMaxChannels = 8;
        private bool meshCoreRequestedChannels;
        private readonly Hashtable meshCoreLoadedChannels = new Hashtable();
        private readonly ArrayList devRawLines = new ArrayList();
        private readonly object devSessionLogLock = new object();
        private string devSessionLogFile = "";
        private string devSessionLogFailureReason = "";
        private bool devSessionLogReady;
        private bool devSessionLogFailed;
        private readonly ArrayList savedNodeRowsBeforeDemo = new ArrayList();
        private Hashtable savedNodeItemsBeforeDemo;
        private int chatScrollOffset;
        private int activeChatTab;
        private int privateUnreadCount;
        private uint directChatNode;
        private int overviewBatteryPercent = -1;
        private bool overviewBatteryPowered;
        private NodeInfo localNodeInfo;
        private NodeInfo savedLocalNodeBeforeDemo;
        private NodeRecord selectedNodeRecord;
        private NodeRecord expandedNodeRecord;
        private string nodeDetailMode = "Info";
        private int nodeListScrollOffset;
        private int meshCoreContactDetailScrollOffset;
        private bool meshCoreDetailOpenedFromMap;
        private int meshCoreContactDetailSelectedAction;
        private const int NodeToolbarHeight = 48;
        private const int NodeListTop = 52;
        private const int NodeCardHeight = 58;
        private const int NodeExpandedHeight = 232;
        private const int NodeCardGap = 6;
        private int nodeSortMode;
        private int nodeFilterMode;
        private Rectangle nodeToolbarRefreshRect = Rectangle.Empty;
        private Rectangle nodeToolbarSortRect = Rectangle.Empty;
        private Rectangle nodeToolbarFilterRect = Rectangle.Empty;
        private Rectangle nodeToolbarCountRect = Rectangle.Empty;
        private Rectangle nodeToolbarPrevRect = Rectangle.Empty;
        private Rectangle nodeToolbarNextRect = Rectangle.Empty;
        private readonly ArrayList nodeViewCache = new ArrayList();
        private int[] nodeViewTopCache = new int[0];
        private bool nodeViewCacheDirty = true;
        private int nodeViewContentHeightCache = NodeListTop + 4;
        private DateTime nextRamTelemetryLog = DateTime.MinValue;
        private int meshtasticNodeDbReported;
        private int meshtasticNodeDbParsed;
        private int meshtasticNodeDbInvalid;
        private DateTime meshtasticLastNodeRx = DateTime.MinValue;
        private string expandedSettingsSection = "";
        private string selectedSettingsSection = "";
        private readonly Hashtable settingsSectionTop = new Hashtable();
        private ArrayList settingsSortedControls;
        private bool settingsLayoutBusy, settingsFirstDisplay;
        private readonly ArrayList settingsSectionLabels = new ArrayList();
        private readonly Hashtable settingsOriginalTop = new Hashtable();
        private readonly Hashtable settingsOriginalLeft = new Hashtable();
        private readonly Hashtable settingsOriginalWidth = new Hashtable();
        private bool shuttingDown;
        private bool meshCoreClockSyncBusy;
        private string meshCoreClockSyncError = "";
        private string meshCoreClockStatus = "Node clock: not synchronized";
        private readonly Label clockStatusLabel = new Label();
        private readonly TextBox sntpServer = new TextBox();
        private readonly Button sntpButton = new Button();
        private readonly Button nodeClockButton = new Button();
        private bool sntpBusy;
        private bool demoMode;
        private bool updatingMapDatasets;
        private bool loadingPositionPreferences;
        private bool reconnectNoticeDismissed;
        private bool expectingRadioRestart;
        private bool screenFullScreenApplied;
        private bool smallDisplayProfile;
        private bool vgaDisplayProfile;
        private int lastProfileWidth;
        private int lastProfileHeight;
        private int activeProtocol;
        private bool mapLegendVisible;
        private Image protocolGuideImage;
        private string protocolGuideImagePath = "";
        private Rectangle protocolGuideDrawRect = Rectangle.Empty;
        private Rectangle protocolMeshCoreHitRect = Rectangle.Empty;
        private Rectangle protocolMeshtasticHitRect = Rectangle.Empty;
        private const int ProtocolMeshtastic = 0;
        private const int ProtocolMeshCore = 1;
        private const int MeshCoreChannelReadLimit = MeshCoreProtocol.ChannelReadLimit;
        private const int MeshCoreRxFramesPerUiPump = 12;
        private string lastMapTileCheckPath = "";
        private bool lastMapTileCheckResult;
        private int versionTapCount;
        private int easterEggCloseTapCount;
        private int easterEggStep;
        private string easterEggOutput = "";
        private DateTime lastBackupTime = DateTime.MinValue;
        private DateTime lastChannelStatsLog = DateTime.MinValue;
        private DateTime autoReplyUntil = DateTime.MinValue;
        private const int TileSize = 256;
        private const int MapTileCacheLimit = 18;
        private int mapZoom = 12;
        private double mapCenterLat = 50.0755;
        private double mapCenterLon = 14.4378;
        private bool mapDragging;
        private bool mapLongPressTriggered;
        private bool mapPointerMoved;
        private Point mapPointerDown;
        private Point mapPopupAnchor;
        private NodeRecord mapPopupRecord;
        private Rectangle mapPopupBounds = Rectangle.Empty;
        private Rectangle mapPopupDetailButton = Rectangle.Empty;
        private readonly System.Windows.Forms.Timer mapLongPressTimer = new System.Windows.Forms.Timer();
        private Point mapDragStart;
        private double mapDragStartPixelX;
        private double mapDragStartPixelY;
        private const int MeshCoreChannelListTop = 76;
        private const int MeshCoreChannelRowHeight = 42;
        private readonly Hashtable mapTileCache = new Hashtable();
        private readonly ArrayList mapTileCacheOrder = new ArrayList();
        private string mapTileCacheRoot = "";
        private readonly Hashtable menuButtonsByPanel = new Hashtable();
        private Color uiBg = Color.FromArgb(13, 17, 23);
        private Color uiPanel = Color.FromArgb(22, 27, 34);
        private Color uiBorder = Color.FromArgb(48, 54, 61);
        private Color uiText = Color.FromArgb(230, 237, 243);
        private Color uiMuted = Color.FromArgb(139, 148, 158);
        private Color uiBlue = Color.FromArgb(88, 166, 255);
        // uiBlue kept its old name. Amber needs dark text on its light selections;
        // status colors still have their own job.
        private Color uiAccentText = Color.White;
        private Color uiNavSelected = Color.FromArgb(11, 85, 180);
        private Color uiSoftSelected = Color.FromArgb(12, 63, 120);
        private Color uiDevHeading = Color.FromArgb(24, 43, 64);
        private Color uiRawBase = Color.FromArgb(22, 27, 34);
        private Color uiRawAlternate = Color.FromArgb(32, 40, 50);
        private Color uiGreen = Color.FromArgb(63, 185, 80);
        private Color uiYellow = Color.FromArgb(210, 153, 34);
        private Color uiRed = Color.FromArgb(248, 81, 73);
        private Color uiInputBg = Color.FromArgb(20, 31, 43);
        private Color uiInputText = Color.FromArgb(230, 237, 243);
        private Font uiFont = new Font("Tahoma", 8, FontStyle.Regular);
        private Font uiFontBold = new Font("Tahoma", 8, FontStyle.Bold);
        private Font uiMapFont = new Font("Tahoma", 9, FontStyle.Bold);
        private Font uiLargeFont = new Font("Tahoma", 12, FontStyle.Bold);
        private Font terminalFont = new Font("Courier New", 8, FontStyle.Bold);

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatus
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public uint dwTotalPhys;
            public uint dwAvailPhys;
            public uint dwTotalPageFile;
            public uint dwAvailPageFile;
            public uint dwTotalVirtual;
            public uint dwAvailVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SystemPowerStatusEx
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte Reserved1;
            public uint BatteryLifeTime;
            public uint BatteryFullLifeTime;
            public byte Reserved2;
            public byte BackupBatteryFlag;
            public byte BackupBatteryLifePercent;
            public byte Reserved3;
            public uint BackupBatteryLifeTime;
            public uint BackupBatteryFullLifeTime;
        }

        [DllImport("coredll.dll")]
        private static extern void GlobalMemoryStatus(ref MemoryStatus status);

        [DllImport("coredll.dll")]
        private static extern bool GetSystemPowerStatusEx(ref SystemPowerStatusEx status, bool update);

        [DllImport("coredll.dll", SetLastError = true)]
        private static extern bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);

        [DllImport("coredll.dll")]
        private static extern void SystemIdleTimerReset();

        [DllImport("aygshell.dll")]
        private static extern bool SHFullScreen(IntPtr hwnd, uint state);

        private const uint SHFS_SHOWTASKBAR = 0x0001;
        private const uint SHFS_HIDETASKBAR = 0x0002;
        private const uint SHFS_SHOWSIPBUTTON = 0x0004;
        private const uint SHFS_HIDESIPBUTTON = 0x0008;
        private const uint SHFS_SHOWSTARTICON = 0x0010;
        private const uint SHFS_HIDESTARTICON = 0x0020;

        private delegate void SendAttemptDelegate();

        private sealed class OptionItem
        {
            public readonly string Text;
            public readonly int Value;
            public OptionItem(string text, int value) { Text = text; Value = value; }
            public override string ToString() { return Text; }
        }

        private sealed class MapDatasetItem
        {
            public readonly string Text;
            public readonly string Path;
            public MapDatasetItem(string text, string path) { Text = text; Path = path; }
            public override string ToString() { return Text; }
        }

        private sealed class MapTileCacheItem
        {
            public readonly string File;
            public readonly Bitmap Bitmap;
            public MapTileCacheItem(string file, Bitmap bitmap) { File = file; Bitmap = bitmap; }
        }

        private sealed class MapMarkerInfo : MapClusterPoint
        {
            public Color Color;
            public string Label;
            public string Distance;
            public NodeRecord Record;
        }

        private sealed class ScanResultItem
        {
            public readonly string Host;
            public readonly int Port;
            public ScanResultItem(string host, int port) { Host = host; Port = port; }
            public override string ToString() { return Host + ":" + Port.ToString(); }
        }

        private sealed class BridgeBleDeviceItem
        {
            public readonly int Index;
            public readonly string Profile;
            public readonly string Address;
            public readonly string Name;
            public readonly string Rssi;
            public BridgeBleDeviceItem(int index, string profile, string address, string name, string rssi)
            {
                Index = index;
                Profile = profile;
                Address = address;
                Name = name;
                Rssi = rssi;
            }
            public override string ToString()
            {
                return Index.ToString() + " " + Profile + " " + Rssi + " " + Name;
            }
        }

        private sealed class BridgeBleScanResult
        {
            public string Response;
            public string Error;
            public bool Cancelled;
        }

        private sealed class BridgeStatusUpdate
        {
            public readonly string Text;
            public BridgeStatusUpdate(string text)
            {
                Text = text;
            }
        }

        // Windows Mobile can keep a read alive briefly after Close(). Make sure
        // that old reader cannot borrow bytes from the new TCP session.
        private sealed class MeshCoreRawReadState
        {
            public readonly Stream Stream;
            public readonly int SessionId;
            public readonly bool SerialPolling;
            // Snapshot under lock(this): distinguish a blocked socket read from
            // bytes already read but still awaiting the UI message queue.
            public long BytesRead;
            public int PendingUiBytes;
            public DateTime LastReadAt = DateTime.MinValue;
            public string Phase = "starting";

            public MeshCoreRawReadState(Stream stream, int sessionId, bool serialPolling)
            {
                Stream = stream;
                SessionId = sessionId;
                SerialPolling = serialPolling;
            }
        }

        private sealed class MeshCoreRawReadChunk
        {
            public readonly MeshCoreRawReadState State;
            public readonly byte[] Bytes;

            public MeshCoreRawReadChunk(MeshCoreRawReadState state, byte[] bytes)
            {
                State = state;
                Bytes = bytes;
            }
        }

        private sealed class MeshCoreRawConnectRequest
        {
            public readonly int SessionId;
            public readonly string Host;
            public readonly int Port;
            public readonly string Purpose;
            public readonly DateTime StartedAt;
            public volatile bool Cancelled;
            public volatile bool Finished;
            public volatile string Stage = "queued";
            public TcpClient Client;
            public Stream Stream;
            public Exception Error;

            public MeshCoreRawConnectRequest(int sessionId, string host, int port, string purpose)
            {
                SessionId = sessionId;
                Host = host;
                Port = port;
                Purpose = purpose;
                StartedAt = DateTime.Now;
            }
        }

        // Use the plain thread delegate: some WM5/WM6 Compact Framework
        // installations never got ParameterizedThreadStart.
        private sealed class MeshCoreRawReader
        {
            private readonly MainForm owner;
            private readonly MeshCoreRawReadState state;

            public MeshCoreRawReader(MainForm form, Stream stream, int sessionId)
                : this(form, stream, sessionId, false)
            {
            }

            public MeshCoreRawReader(MainForm form, Stream stream, int sessionId, bool serialPolling)
            {
                owner = form;
                state = new MeshCoreRawReadState(stream, sessionId, serialPolling);
                owner.meshCoreRawReadState = state;
            }

            public void Run()
            {
                if (owner != null) owner.MeshCoreRawReadLoop(state);
            }
        }

        private sealed class MeshCoreRawDisconnectInfo
        {
            public readonly int SessionId;
            public readonly string Reason;

            public MeshCoreRawDisconnectInfo(int sessionId, string reason)
            {
                SessionId = sessionId;
                Reason = reason == null ? "stream ended" : reason;
            }
        }

        private sealed class MeshCoreQueuedCommand
        {
            public readonly byte[] Payload;
            public readonly string Label;
            public readonly int TimeoutMs;
            public readonly ChatMessage ChatMessage;
            public int Attempt;
            public int MaxAttempts;
            public DateTime StartedAt;
            public DateTime LastActivityAt;
            public int ActivityTick;
            public int StartedTick;
            public int TimeSyncStage;
            public MeshCoreContactInfo ContactToAdd;
            public MeshCoreContactInfo ContactToRemove;
            public int ContactAddStage;
            public bool IsQrLegacyImport;
            public string AdvertRefreshKey;
            public int ChannelWriteStage;
            public string RoomId = "";
            public int RoomStage;
            public bool IsTelemetryRequest;
            public TelemetryRequestMatch TelemetryRequest;
            public CheckedRouteReply CheckedReply;
            public byte CheckedResponse;
            public string CheckedContactKey;

            public MeshCoreQueuedCommand(byte[] payload, string label, int timeoutMs, ChatMessage chatMessage, int maxAttempts)
            {
                Payload = payload;
                Label = label == null ? "" : label;
                TimeoutMs = timeoutMs <= 0 ? 3000 : timeoutMs;
                ChatMessage = chatMessage;
                Attempt = 1;
                MaxAttempts = maxAttempts <= 0 ? 1 : maxAttempts;
            }

            public byte CommandCode
            {
                get { return Payload != null && Payload.Length > 0 ? Payload[0] : (byte)0; }
            }
        }

        private sealed class ChatMessage
        {
            public string From;
            public string Text;
            public DateTime Time;
            public DateTime SenderTime;
            public bool Outgoing;
            public bool Direct;
            public bool HasPeerNode;
            public uint PeerNode;
            public string Status;
            public string ChannelTag;
            public int MeshCoreChannelIndex = -1;
            public uint MeshCoreAckHash;
            public MeshtasticDelivery MtDelivery;
            public string RadioRoute = "";
            public int DeliveryStartedTick;
            public int DeliveryWaitMs;
            public string RoomId = "";
            // Channel names are not authenticated contact identities.
            public string SenderContactId = "";
            public string SenderKeyPrefix = "";
            public string SenderName = "";
            public string LayoutText;
            public Font LayoutFont;
            public int LayoutWidth;
            public ArrayList LayoutLines;
            public string RepeatStatus="";
            public MessageReceptionInfo Reception;
        }

        private sealed class ChannelStats
        {
            public int RxPackets;
            public int Messages;
            public int DirectMessages;
            public int TelemetryPackets;
            public int RssiSamples;
            public int RssiTotal;
            public int SnrSamples;
            public float SnrTotal;
            public DateTime FirstSeen = DateTime.MinValue;
            public DateTime LastSeen = DateTime.MinValue;
            public readonly Hashtable Nodes = new Hashtable();
        }

        public MainForm()
        {
            Text = AppDisplayName;
            MinimizeBox = false;
            AutoScroll = false;
            KeyPreview = true;
            InitializeDevSessionLog();
            AppendRawLogFileOnly("APP bootstrap started");
            AppendRawLogFileOnly("APP bootstrap stage=load icon");
            TryLoadAppIcon();
            AppendRawLogFileOnly("APP bootstrap stage=load pictograms");
            LoadPictogramImages();
            AppendRawLogFileOnly("APP bootstrap stage=build UI");
            BuildUi();
            AppendRawLogFileOnly("APP bootstrap stage=load settings");
            LogStartupContext();
            try {
                LoadPositionPreferences();
                InitializeAppPreferences();
                LoadBlePins();
            } catch(Exception startupError) {
                // Keep constructor failures visible in the existing bootstrap log.
                AppendRawLogFileOnly("APP settings startup failed: " + startupError.ToString());
                throw;
            }
            // Restoring local screen choices must not select a protocol or
            // replace the launch screen through a combo-change callback.
            ShowProtocolChooser();
            AppendRawLogFileOnly("APP protocol chooser ready; waiting for user choice");
            AppendRawLog("APP start " + AppDisplayName + " " + AppChangeTitle);
            if (devSessionLogReady) AppendRawLog("DEV log file " + devSessionLogFile);
            else if (devSessionLogFailed) AppendRawLog("DEV log file unavailable: " + devSessionLogFailureReason);
            if (devSessionLogFailed) UpdateMemoryStatus("DEV log unavailable: " + devSessionLogFailureReason);
            LogRamTelemetry("startup", true);
            Resize += new EventHandler(MainFormResize);
            Disposed += delegate { nodeCleanupTimer.Dispose(); };
            radio.StatusChanged += new EventHandler(RadioStatusChanged);
            radio.ItemReceived += new EventHandler(RadioItemReceived);
            InitializeBridgeHealth();
            backupTimer.Interval = 60000;
            backupTimer.Tick += new EventHandler(BackupTimerTick);
            backupTimer.Enabled = true;
            autoReplyTimer.Interval = 60000;
            autoReplyTimer.Tick += new EventHandler(AutoReplyTimerTick);
            autoReplyTimer.Enabled = true;
            easterEggTimer.Interval = 500;
            easterEggTimer.Tick += new EventHandler(EasterEggTimerTick);
            easterEggTimer.Enabled = false;
            overviewTimer.Interval = 30000;
            overviewTimer.Tick += new EventHandler(OverviewTimerTick);
            overviewTimer.Enabled = true;
            ramTelemetryTimer.Interval = 15000;
            ramTelemetryTimer.Tick += new EventHandler(RamTelemetryTimerTick);
            ramTelemetryTimer.Enabled = true;
            localGpsRefreshTimer.Interval = 5000;
            localGpsRefreshTimer.Tick += new EventHandler(LocalGpsRefreshTimerTick);
            localGpsRefreshTimer.Enabled = true;
            keepAwakeTimer.Interval = 20000;
            keepAwakeTimer.Tick += new EventHandler(KeepAwakeTimerTick);
            keepAwakeTimer.Enabled = true;
            meshCoreCommandTimer.Interval = 150;
            meshCoreCommandTimer.Tick += new EventHandler(MeshCoreCommandTimerTick);
            meshCoreCommandTimer.Enabled = false;
            Activated += new EventHandler(MainFormActivated);
            Deactivate += new EventHandler(MainFormDeactivated);
            meshCoreContactStoreLoadTimer.Interval = 1;
            meshCoreContactStoreLoadTimer.Tick += new EventHandler(MeshCoreContactStoreLoadTimerTick);
            Activated += new EventHandler(MainFormShown);
        }

        private void MainFormShown(object sender, EventArgs e)
        {
            if (!protocolChosen || activeProtocol != ProtocolMeshCore) return;
            if (meshCoreContactStoreLoadStarted) return;
            meshCoreContactStoreLoadStarted = true;
            meshCoreContactStoreLoadTimer.Enabled = true;
        }

        private void MeshCoreContactStoreLoadTimerTick(object sender, EventArgs e)
        {
            const int RowsPerTick = 24;
            int processedThisTick = 0;
            if (meshCoreContactStoreReader == null)
            {
                try
                {
                    string file = SafeTextSnapshot.Find(Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-contacts.tsv"), "ContactId\t");
                    if (!File.Exists(file))
                        file = SafeTextSnapshot.Find(Path.Combine(GetBaseDataFolder(), "meshcore-contacts.tsv"), "ContactId\t");
                    if (!File.Exists(file)) { CompleteMeshCoreContactStoreLoad(); return; }
                    meshCoreContactStoreReader = new StreamReader(file, System.Text.Encoding.UTF8);
                    string header = meshCoreContactStoreReader.ReadLine();
                    meshCoreContactStoreLoadModern = header != null && header.IndexOf("FirstSeen") >= 0;
                    loadingMeshCoreContactStore = true;
                    status.Text = "Loading contacts...";
                }
                catch (Exception ex)
                {
                    meshCoreContactStoreLoadFailure = ex.GetType().Name;
                    AppendRawLogFileOnly("CONTACT store open failed " + meshCoreContactStoreLoadFailure);
                    CompleteMeshCoreContactStoreLoad();
                    return;
                }
            }

            try
            {
                while (processedThisTick < RowsPerTick)
                {
                    string line = meshCoreContactStoreReader.ReadLine();
                    if (line == null)
                    {
                        CompleteMeshCoreContactStoreLoad();
                        return;
                    }
                    processedThisTick++;
                    meshCoreContactStoreLoadProcessed++;
                    if (!TryLoadMeshCoreContactStoreRow(line, meshCoreContactStoreLoadModern))
                        meshCoreContactStoreLoadSkipped++;
                }
                // Still load 24 rows at a time, but group the progress updates.
                // The contact list does not need to double as a strobe light.
                if(unchecked((uint)(Environment.TickCount-meshCoreContactStoreLastPaintAt))>=150U){
                    meshCoreContactStoreLastPaintAt=Environment.TickCount;
                    status.Text = "Loading contacts... " + meshCoreContactIds.Count.ToString() + " (" + meshCoreContactStoreLoadSkipped.ToString() + " skipped)";
                    overviewNodes.Text=GetOverviewCountText();nodesCanvas.Invalidate();
                }
            }
            catch (Exception ex)
            {
                meshCoreContactStoreLoadFailure = ex.GetType().Name;
                AppendRawLogFileOnly("CONTACT store read failed at row " + meshCoreContactStoreLoadProcessed.ToString() + " " + meshCoreContactStoreLoadFailure);
                CompleteMeshCoreContactStoreLoad();
            }
        }

        private bool meshCoreContactStoreLoadModern;

        private bool TryLoadMeshCoreContactStoreRow(string line, bool modern)
        {
            string[] parts;
            try { parts = line.Split(new char[] { '\t' }); }
            catch { return false; }
            if (parts.Length < 7) return false;
            try
            {
                MeshCoreContactInfo contact = new MeshCoreContactInfo();
                if (modern)
                {
                    contact.ContactId = DecodeStore(parts[0]);
                    contact.Alias = DecodeStore(parts[1]);
                    if (parts.Length > 2) contact.Note = DecodeStore(parts[2]);
                    if (parts.Length > 3) contact.RouteStatus = DecodeStore(parts[3]);
                    if (parts.Length > 4) contact.PathSummary = DecodeStore(parts[4]);
                    if (parts.Length > 5) contact.HardwareStatus = DecodeStore(parts[5]);
                    if (parts.Length > 6) contact.ImportedAt = ParseDateOrMin(DecodeStore(parts[6]));
                    if (parts.Length > 7) contact.FirstSeen = ParseDateOrMin(DecodeStore(parts[7]));
                    if (parts.Length > 8) contact.LastSeen = ParseDateOrMin(DecodeStore(parts[8]));
                    if (parts.Length > 9) contact.TimesSeen = ParseInt32OrZero(parts[9]);
                    if (parts.Length > 10) contact.LastMessageAt = ParseDateOrMin(DecodeStore(parts[10]));
                    if (parts.Length > 11) contact.LastTelemetryAt = ParseDateOrMin(DecodeStore(parts[11]));
                    if (parts.Length > 12) contact.TelemetryRequestedAt = ParseDateOrMin(DecodeStore(parts[12]));
                    if (parts.Length > 13) contact.UnreadCount = ParseInt32OrZero(parts[13]);
                    if (parts.Length > 14) contact.RawPayload = DecodeStore(parts[14]);
                    if (parts.Length > 15) contact.LastAdvert = ParseUInt32OrZero(parts[15]);
                    if (parts.Length > 16) contact.LastModified = ParseUInt32OrZero(parts[16]);
                    if (parts.Length > 17) contact.LatitudeI = ParseInt32OrZero(parts[17]);
                    if (parts.Length > 18) contact.LongitudeI = ParseInt32OrZero(parts[18]);
                    if (parts.Length > 19) contact.HasPosition = parts[19] == "1";
                    if (parts.Length > 20) contact.AdvertType = ParseInt32OrZero(parts[20]);
                    if (parts.Length > 21) contact.PathLength = ParseInt32OrZero(parts[21]);
                    if (parts.Length > 22) contact.Favorite = parts[22] == "1";
                }
                else
                {
                    contact.ContactId = DecodeStore(parts[0]);
                    contact.Alias = DecodeStore(parts[1]);
                    contact.RouteStatus = DecodeStore(parts[2]);
                    contact.PathSummary = DecodeStore(parts[3]);
                    contact.HardwareStatus = DecodeStore(parts[4]);
                    contact.ImportedAt = ParseDateOrMin(DecodeStore(parts[5]));
                    contact.RawPayload = DecodeStore(parts[6]);
                    if (parts.Length > 7) contact.LastAdvert = ParseUInt32OrZero(parts[7]);
                    if (parts.Length > 8) contact.LastModified = ParseUInt32OrZero(parts[8]);
                    if (parts.Length > 9) contact.LatitudeI = ParseInt32OrZero(parts[9]);
                    if (parts.Length > 10) contact.LongitudeI = ParseInt32OrZero(parts[10]);
                    if (parts.Length > 11) contact.HasPosition = parts[11] == "1";
                    if (parts.Length > 12) contact.AdvertType = ParseInt32OrZero(parts[12]);
                    if (parts.Length > 13) contact.PathLength = ParseInt32OrZero(parts[13]);
                    if (parts.Length > 14) contact.Favorite = parts[14] == "1";
                }
                if (contact.ContactId == null || contact.ContactId.Length == 0) return false;
                if (contact.ImportedAt == DateTime.MinValue && contact.LastAdvert > 0)
                    contact.ImportedAt = EpochToLocal(contact.LastAdvert);
                if (contact.FirstSeen == DateTime.MinValue && contact.ImportedAt != DateTime.MinValue)
                    contact.FirstSeen = contact.ImportedAt;
                contact.LastSeen = MessageReceptionInfo.LatestHeard(MeshCoreLastAdvertTime(contact), contact.LastMessageAt, contact.LastTelemetryAt);
                UpsertMeshCoreContact(contact, false);
                return true;
            }
            catch { return false; }
        }

        private void CompleteMeshCoreContactStoreLoad()
        {
            meshCoreContactStoreLoadTimer.Enabled = false;
            if (meshCoreContactStoreReader != null)
            {
                try { meshCoreContactStoreReader.Close(); } catch { }
                meshCoreContactStoreReader = null;
            }
            loadingMeshCoreContactStore = false;
            meshCoreContactStoreDirty = false;
            meshCoreUnreadDirectCount = CountMeshCoreUnreadDirect();
            RebuildMeshCoreContactRows();
            string summary = "CONTACT store loaded " + meshCoreContactIds.Count.ToString() + " rows; skipped " + meshCoreContactStoreLoadSkipped.ToString();
            if (meshCoreContactStoreLoadFailure.Length > 0) summary += "; stopped at row " + meshCoreContactStoreLoadProcessed.ToString() + " (" + meshCoreContactStoreLoadFailure + ")";
            AppendRawLogFileOnly(summary);
            if (meshCoreContactStoreLoadSkipped > 0 || meshCoreContactStoreLoadFailure.Length > 0)
                status.Text = "Contacts loaded with skipped rows. See DEV log.";
            else
                status.Text = "Contacts loaded: " + meshCoreContactIds.Count.ToString();
            overviewNodes.Text=GetOverviewCountText();
            nodesCanvas.Invalidate();
        }

        private void BuildUi()
        {
            content.Dock = DockStyle.Fill;
            content.BackColor = uiBg;
            Controls.Add(content);

            Panel menu = mainMenuPanel;
            menu.Dock = DockStyle.Bottom;
            menu.Height = 44;
            menu.BackColor = uiBg;
            menu.Paint += new PaintEventHandler(MenuPanelPaint);
            menu.Resize += new EventHandler(MenuResize);
            Controls.Add(menu);

            BuildSoftKeyboardPanel();
            Controls.Add(softKeyboardPanel);

            BuildOverviewPanel();
            Controls.Add(overviewPanel);
            BuildEasterEggPanel();
            Controls.Add(easterEggPanel);

            string[] names = new string[] { "MAP", "NODE", "MSG", "CAN", "CON", "SET" };
            Panel[] panels = new Panel[] { mapPanel, nodesPanel, chatPanel, channelPanel, connectPanel, settingsPanel };
            int i;
            int menuWidth = Math.Max(44, Width / names.Length);
            for (i = 0; i < names.Length; i++)
            {
                Button button = new Button();
                button.Text = names[i];
                button.Tag = panels[i];
                button.Left = i * menuWidth;
                button.Top = 3;
                button.Width = menuWidth;
                button.Height = 39;
                TrySetFont(button, uiFontBold);
                button.BackColor = uiPanel;
                button.ForeColor = uiMuted;
                button.Click += new EventHandler(MenuClick);
                menu.Controls.Add(button);
                menuButtonsByPanel[panels[i]] = button;
                panels[i].Dock = DockStyle.Fill;
                panels[i].BackColor = uiBg;
                panels[i].Visible = false;
                content.Controls.Add(panels[i]);
            }
            LayoutMenuButtons(menu);

            devPanel.Dock = DockStyle.Fill;
            devPanel.BackColor = uiBg;
            devPanel.Visible = false;
            content.Controls.Add(devPanel);

            BuildConnectPanel();
            BuildDevPanel();
            BuildNodesPanel();
            BuildSettingsPanel();
            BuildMapPanel();
            BuildChatPanel();
            BuildChannelPanel();
            BuildProtocolChooserPanel();
            UpdateDisplayProfile();
            ApplyTheme();
            BuildKeyboardDonePanel();
            RegisterTextBoxes(Controls);
            activeTextBox = chatInput;
            ApplyDefaultChatTab();
            ShowProtocolChooser();
        }

        private void MainFormResize(object sender, EventArgs e)
        {
            bool changed = UpdateDisplayProfile();
            if (changed) ApplyTheme();
            else
            {
                LayoutOverviewPanel();
                RelayoutMenuButtons();
                LayoutProtocolChooser();
            }
            if (protocolChooserPanel.Visible)
            {
                protocolChooserPanel.Left = 0;
                protocolChooserPanel.Top = 0;
                protocolChooserPanel.Width = ClientSize.Width;
                protocolChooserPanel.Height = ClientSize.Height;
                protocolChooserPanel.Invalidate();
            }
            RefreshTextKeyboardLayout();
            nodesCanvas.Invalidate();
            chatCanvas.Invalidate();
        }

        private bool UpdateDisplayProfile()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            // Opening the keyboard shrinks the view, not the device's resolution.
            if (textKeyboardOpen && Environment.OSVersion.Platform == PlatformID.WinCE)
            { w = Screen.PrimaryScreen.Bounds.Width; h = Screen.PrimaryScreen.Bounds.Height; }
            if (w <= 0 || h <= 0)
            {
                w = Width;
                h = Height;
            }
            int min = Math.Min(w, h);
            int max = Math.Max(w, h);
            bool small = min <= 260 || max <= 340;
            bool vga = min >= 450 && max >= 600;
            bool changed = smallDisplayProfile != small || vgaDisplayProfile != vga;
            smallDisplayProfile = small;
            vgaDisplayProfile = vga;
            lastProfileWidth = w;
            lastProfileHeight = h;
            return changed;
        }

        private void BuildProtocolChooserPanel()
        {
            // Keep the chooser in the actual client area on QVGA, VGA and PC.
            // Fixed coordinates left a visible border on several WM shells.
            // The chooser is a true top-level client-area layer. It must not
            // participate in the normal bottom-menu layout on small WM screens.
            protocolChooserPanel.Dock = DockStyle.None;
            protocolChooserPanel.BackColor = uiBg;
            protocolChooserPanel.Paint += new PaintEventHandler(ProtocolChooserPaint);
            protocolChooserPanel.Resize += new EventHandler(ProtocolChooserResize);
            protocolChooserPanel.MouseDown += new MouseEventHandler(ProtocolChooserMouseDown);

            protocolMeshtasticButton.Text = "Meshtastic";
            protocolMeshtasticButton.Click += new EventHandler(ProtocolMeshtasticClick);
            TrySetFont(protocolMeshtasticButton, uiFontBold);
            protocolMeshtasticButton.Visible = false;
            protocolChooserPanel.Controls.Add(protocolMeshtasticButton);

            protocolMeshCoreButton.Text = "MeshCore";
            protocolMeshCoreButton.Click += new EventHandler(ProtocolMeshCoreClick);
            TrySetFont(protocolMeshCoreButton, uiFontBold);
            protocolMeshCoreButton.Visible = false;
            protocolChooserPanel.Controls.Add(protocolMeshCoreButton);

            protocolChooserPanel.Visible = false;
            Controls.Add(protocolChooserPanel);
            protocolChooserPanel.BringToFront();
            LayoutProtocolChooser();
        }

        private void ProtocolChooserResize(object sender, EventArgs e)
        {
            LayoutProtocolChooser();
            protocolChooserPanel.Invalidate();
        }

        private void LayoutProtocolChooser()
        {
            int w = protocolChooserPanel.Width;
            int h = protocolChooserPanel.Height;
            if (w <= 0 || h <= 0) return;
            int gap = 10;
            int buttonW = Math.Max(82, Math.Min(150, (w - gap * 3) / 2));
            int buttonH = w <= 260 ? 34 : 42;
            int startX = Math.Max(6, (w - buttonW * 2 - gap) / 2);
            int y = Math.Max(118, h / 2 + 28);
            if (y + buttonH > h - 8) y = Math.Max(8, h - buttonH - 8);
            protocolMeshtasticButton.Left = startX;
            protocolMeshtasticButton.Top = y;
            protocolMeshtasticButton.Width = buttonW;
            protocolMeshtasticButton.Height = buttonH;
            protocolMeshCoreButton.Left = startX + buttonW + gap;
            protocolMeshCoreButton.Top = y;
            protocolMeshCoreButton.Width = buttonW;
            protocolMeshCoreButton.Height = buttonH;
        }

        private void ProtocolChooserMouseDown(object sender, MouseEventArgs e)
        {
            if (!protocolMeshCoreHitRect.IsEmpty && protocolMeshCoreHitRect.Contains(e.X, e.Y))
            {
                SelectProtocol(ProtocolMeshCore);
                return;
            }
            if (!protocolMeshtasticHitRect.IsEmpty && protocolMeshtasticHitRect.Contains(e.X, e.Y))
            {
                SelectProtocol(ProtocolMeshtastic);
                return;
            }
        }

        private void ProtocolChooserPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = protocolChooserPanel.ClientRectangle;
            g.Clear(uiBg);

            Image guide = LoadProtocolGuideImage(rect.Width);
            if (guide != null)
            {
                Rectangle target = CalculateProtocolGuideRect(rect, guide);
                protocolGuideDrawRect = target;
                g.DrawImage(guide, target, new Rectangle(0, 0, guide.Width, guide.Height), GraphicsUnit.Pixel);
                UpdateProtocolHitRects(target);
                return;
            }

            DrawProtocolChooserFallback(g, rect);
        }

        private Image LoadProtocolGuideImage(int screenWidth)
        {
            string appFolder = GetAppFolder();
            string fileName = screenWidth >= 330 ? "MeshPDACE_choice_guide_360.png" : (screenWidth >= 220 ? "MeshPDACE_choice_guide_220.png" : "MeshPDACE_choice_guide_170.png");
            string resourcePath = "res:" + fileName;
            try
            {
                if (protocolGuideImage != null && string.Compare(protocolGuideImagePath, resourcePath, true) == 0) return protocolGuideImage;
                Bitmap embedded = LoadEmbeddedBitmap("Assets." + fileName);
                if (embedded != null)
                {
                    if (protocolGuideImage != null)
                    {
                        protocolGuideImage.Dispose();
                        protocolGuideImage = null;
                    }
                    protocolGuideImage = embedded;
                    protocolGuideImagePath = resourcePath;
                    return protocolGuideImage;
                }
            }
            catch
            {
            }

            string path = Path.Combine(appFolder, fileName);
            if (!File.Exists(path)) path = Path.Combine(Path.Combine(appFolder, "Assets"), fileName);
            if (!File.Exists(path)) return null;
            try
            {
                if (protocolGuideImage != null && string.Compare(protocolGuideImagePath, path, true) == 0) return protocolGuideImage;
                if (protocolGuideImage != null)
                {
                    protocolGuideImage.Dispose();
                    protocolGuideImage = null;
                }
                protocolGuideImage = new Bitmap(path);
                protocolGuideImagePath = path;
                return protocolGuideImage;
            }
            catch
            {
                protocolGuideImage = null;
                protocolGuideImagePath = "";
                return null;
            }
        }

        private Bitmap LoadEmbeddedBitmap(string resourceSuffix)
        {
            try
            {
                System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
                string[] names = assembly.GetManifestResourceNames();
                string suffix = resourceSuffix.ToLower();
                int i;
                for (i = 0; i < names.Length; i++)
                {
                    string name = names[i];
                    if (name == null) continue;
                    if (!name.ToLower().EndsWith(suffix)) continue;
                    Stream stream = assembly.GetManifestResourceStream(name);
                    if (stream == null) return null;
                    try
                    {
                        Bitmap bitmap = new Bitmap(stream);
                        embeddedImageStreams.Add(stream);
                        return bitmap;
                    }
                    catch
                    {
                        try { stream.Close(); } catch { }
                        return null;
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        private Rectangle CalculateProtocolGuideRect(Rectangle rect, Image image)
        {
            // The launcher artwork is a background on this screen. Slightly
            // stretching it is intentional: it avoids empty side/bottom bands
            // on the Honeywell QVGA client area and leaves two large targets.
            return rect;
        }

        private void UpdateProtocolHitRects(Rectangle target)
        {
            protocolMeshCoreHitRect = RelativeRect(target, 0.06, 0.60, 0.34, 0.24);
            protocolMeshtasticHitRect = RelativeRect(target, 0.63, 0.60, 0.34, 0.24);
        }

        private static Rectangle RelativeRect(Rectangle target, double x, double y, double w, double h)
        {
            return new Rectangle(
                target.Left + (int)Math.Round(target.Width * x),
                target.Top + (int)Math.Round(target.Height * y),
                Math.Max(8, (int)Math.Round(target.Width * w)),
                Math.Max(8, (int)Math.Round(target.Height * h)));
        }

        private void DrawProtocolHitFrame(Graphics g, Rectangle rect, Color color, string text)
        {
            if (rect.IsEmpty) return;
            Pen pen = new Pen(color);
            g.DrawRectangle(pen, rect);
            string label = text;
            if (protocolChooserPanel.Width < 260 && label.Length > 8) label = label.Substring(0, 8);
            int labelWidth = MeasureTextWidth(g, label, uiFontBold);
            int labelX = rect.Left + Math.Max(2, (rect.Width - labelWidth) / 2);
            int labelY = rect.Top + Math.Max(2, rect.Height - 18);
            g.DrawString(label, uiFontBold, new SolidBrush(Color.Black), labelX + 1, labelY + 1);
            g.DrawString(label, uiFontBold, new SolidBrush(color), labelX, labelY);
        }

        private void DrawProtocolChooserFallback(Graphics g, Rectangle rect)
        {
            int w = rect.Width;
            Brush textBrush = new SolidBrush(uiText);
            Brush mutedBrush = new SolidBrush(uiMuted);
            Brush greenBrush = new SolidBrush(uiGreen);
            Brush purpleBrush = new SolidBrush(Color.FromArgb(160, 90, 220));
            string title = "Choose your mesh";
            int titleWidth = MeasureTextWidth(g, title, uiLargeFont);
            g.DrawString(title, uiLargeFont, textBrush, Math.Max(4, (w - titleWidth) / 2), 18);
            string hint = "Select protocol for this session";
            int hintWidth = MeasureTextWidth(g, hint, uiFontBold);
            g.DrawString(hint, uiFontBold, mutedBrush, Math.Max(4, (w - hintWidth) / 2), 44);

            int iconY = 76;
            int leftCenter = protocolMeshtasticButton.Left + protocolMeshtasticButton.Width / 2;
            int rightCenter = protocolMeshCoreButton.Left + protocolMeshCoreButton.Width / 2;
            DrawProtocolIcon(g, leftCenter, iconY, greenBrush, "MT");
            DrawProtocolIcon(g, rightCenter, iconY, purpleBrush, "MC");

            protocolMeshtasticHitRect = new Rectangle(protocolMeshtasticButton.Left, protocolMeshtasticButton.Top, protocolMeshtasticButton.Width, protocolMeshtasticButton.Height);
            protocolMeshCoreHitRect = new Rectangle(protocolMeshCoreButton.Left, protocolMeshCoreButton.Top, protocolMeshCoreButton.Width, protocolMeshCoreButton.Height);
            DrawProtocolHitFrame(g, protocolMeshtasticHitRect, uiGreen, "MESHTASTIC");
            DrawProtocolHitFrame(g, protocolMeshCoreHitRect, Color.FromArgb(160, 90, 220), "MESHCORE");
        }

        private void DrawProtocolIcon(Graphics g, int centerX, int y, Brush brush, string text)
        {
            Pen pen = new Pen(uiBorder);
            g.FillEllipse(brush, centerX - 18, y, 36, 36);
            g.DrawEllipse(pen, centerX - 18, y, 36, 36);
            g.DrawLine(new Pen(uiMuted), centerX - 35, y + 18, centerX - 18, y + 18);
            g.DrawLine(new Pen(uiMuted), centerX + 18, y + 18, centerX + 35, y + 18);
            g.FillEllipse(new SolidBrush(uiPanel), centerX - 44, y + 13, 10, 10);
            g.FillEllipse(new SolidBrush(uiPanel), centerX + 34, y + 13, 10, 10);
            int textWidth = MeasureTextWidth(g, text, uiFontBold);
            g.DrawString(text, uiFontBold, new SolidBrush(Color.White), centerX - textWidth / 2, y + 10);
        }

        private void MenuResize(object sender, EventArgs e)
        {
            LayoutMenuButtons((Panel)sender);
        }

        private void LayoutMenuButtons(Panel menu)
        {
            if (menu == null || menu.Controls.Count == 0) return;
            Panel[] order = GetMenuPanelOrder();
            int count = order.Length;
            int desiredHeight = smallDisplayProfile || menu.Width <= 260 ? 32 : 44;
            if (menu.Height != desiredHeight) menu.Height = desiredHeight;
            int w = Math.Max(40, menu.Width / count);
            foreach (DictionaryEntry entry in menuButtonsByPanel)
            {
                Control hidden = entry.Value as Control;
                if (hidden != null) hidden.Visible = false;
            }
            int i;
            for (i = 0; i < count; i++)
            {
                Control button = menuButtonsByPanel[order[i]] as Control;
                if (button == null) continue;
                button.Visible = true;
                button.Left = i * w;
                button.Top = smallDisplayProfile ? 1 : 2;
                button.Width = (i == count - 1) ? menu.Width - i * w : w;
                button.Height = menu.Height - (smallDisplayProfile ? 2 : 4);
            }
            UpdateProtocolMenuLabels();
            menu.Invalidate();
        }

        private Panel[] GetMenuPanelOrder()
        {
            if (activeProtocol == ProtocolMeshCore)
                return new Panel[] { nodesPanel, channelPanel, mapPanel, chatPanel, settingsPanel };
            return new Panel[] { mapPanel, nodesPanel, chatPanel, channelPanel, settingsPanel };
        }

        private void RelayoutMenuButtons()
        {
            Button mapButton = menuButtonsByPanel[mapPanel] as Button;
            Panel menu = mapButton == null ? null : mapButton.Parent as Panel;
            if (menu != null) LayoutMenuButtons(menu);
        }

        private void BuildOverviewPanel()
        {
            overviewPanel.Dock = DockStyle.Top;
            overviewPanel.Height = 38;
            overviewPanel.BackColor = uiPanel;
            overviewPanel.Paint += new PaintEventHandler(OverviewPanelPaint);
            overviewPanel.Resize += new EventHandler(OverviewPanelResize);

            overviewStatusDot.Left = 7; overviewStatusDot.Top = 8; overviewStatusDot.Width = 20; overviewStatusDot.Height = 20;
            overviewStatusDot.Paint += new PaintEventHandler(OverviewStatusDotPaint);
            overviewPanel.Controls.Add(overviewStatusDot);

            overviewStatus.Left = 31; overviewStatus.Top = 9; overviewStatus.Width = 28; overviewStatus.Height = 20;
            overviewStatus.Text = "OFF";
            TrySetFont(overviewStatus, uiFontBold);
            overviewStatus.ForeColor = uiRed;
            overviewStatus.BackColor = uiPanel;
            overviewPanel.Controls.Add(overviewStatus);

            overviewNodes.Left = 66; overviewNodes.Top = 9; overviewNodes.Width = 36; overviewNodes.Height = 20;
            overviewNodes.Text = "N:0";
            TrySetFont(overviewNodes, uiFontBold);
            overviewNodes.ForeColor = uiText;
            overviewNodes.BackColor = uiPanel;
            overviewPanel.Controls.Add(overviewNodes);

            overviewBatteryIcon.Visible = true;
            overviewBatteryIcon.Left = 174; overviewBatteryIcon.Top = 8; overviewBatteryIcon.Width = 34; overviewBatteryIcon.Height = 20;
            overviewBatteryIcon.Paint += new PaintEventHandler(OverviewBatteryIconPaint);
            overviewPanel.Controls.Add(overviewBatteryIcon);

            overviewBattery.Left = 106; overviewBattery.Top = 9; overviewBattery.Width = 64; overviewBattery.Height = 20;
            overviewBattery.Text = "NODE --";
            TrySetFont(overviewBattery, uiFontBold);
            overviewBattery.ForeColor = uiMuted;
            overviewBattery.BackColor = uiPanel;
            overviewPanel.Controls.Add(overviewBattery);

            overviewPdaBattery.Left = 210; overviewPdaBattery.Top = 9; overviewPdaBattery.Width = 64; overviewPdaBattery.Height = 20;
            overviewPdaBattery.Text = "PDA --";
            TrySetFont(overviewPdaBattery, uiFontBold);
            overviewPdaBattery.ForeColor = uiMuted;
            overviewPdaBattery.BackColor = uiPanel;
            overviewPanel.Controls.Add(overviewPdaBattery);

            overviewClock.Left = 276; overviewClock.Top = 9; overviewClock.Width = 42; overviewClock.Height = 20;
            overviewClock.Text = DateTime.Now.ToString("HH:mm");
            TrySetFont(overviewClock, uiFontBold);
            overviewClock.ForeColor = uiText;
            overviewClock.BackColor = uiPanel;
            overviewClock.Visible = true;
            overviewPanel.Controls.Add(overviewClock);

            LayoutOverviewPanel();
            UpdatePdaOverview();
        }

        private void OverviewPanelResize(object sender, EventArgs e)
        {
            LayoutOverviewPanel();
        }

        private void LayoutOverviewPanel()
        {
            int w = overviewPanel.Width;
            int desiredHeight = smallDisplayProfile ? 30 : (w <= 360 ? 34 : 38);
            if (overviewPanel.Height != desiredHeight) overviewPanel.Height = desiredHeight;
            if (w <= 360)
            {
                int top = smallDisplayProfile ? 7 : 9;
                int textTop = smallDisplayProfile ? 8 : 10;
                int dot = smallDisplayProfile ? 14 : 16;
                overviewStatusDot.Left = 7; overviewStatusDot.Top = top; overviewStatusDot.Width = dot; overviewStatusDot.Height = dot;
                overviewStatus.Left = 25; overviewStatus.Top = textTop; overviewStatus.Width = 34; overviewStatus.Height = 18;
                overviewNodes.Left = 62; overviewNodes.Top = textTop; overviewNodes.Width = 38; overviewNodes.Height = 18;
                overviewBatteryIcon.Visible = false;
                int clockWidth = smallDisplayProfile ? 38 : 42;
                int clockLeft = Math.Max(198, w - clockWidth - 4);
                if (clockLeft + clockWidth > w) clockLeft = Math.Max(0, w - clockWidth - 4);
                int pdaWidth = w < 250 ? 0 : 52;
                int pdaLeft = pdaWidth == 0 ? clockLeft : clockLeft - pdaWidth - 4;
                int batteryLeft = 104;
                int batteryWidth = Math.Max(36, (pdaWidth == 0 ? clockLeft : pdaLeft) - batteryLeft - 4);
                overviewBattery.Left = batteryLeft; overviewBattery.Top = textTop; overviewBattery.Width = batteryWidth; overviewBattery.Height = 18;
                overviewPdaBattery.Visible = pdaWidth > 0;
                overviewPdaBattery.Left = pdaLeft; overviewPdaBattery.Top = textTop; overviewPdaBattery.Width = pdaWidth; overviewPdaBattery.Height = 18;
                overviewClock.Left = clockLeft; overviewClock.Top = textTop; overviewClock.Width = clockWidth; overviewClock.Height = 18;
            }
            else
            {
                overviewPdaBattery.Visible = true;
                overviewBatteryIcon.Visible = true;
                overviewStatusDot.Left = 14; overviewStatusDot.Top = 7; overviewStatusDot.Width = 22; overviewStatusDot.Height = 22;
                overviewStatus.Left = 44; overviewStatus.Top = 8; overviewStatus.Width = 48; overviewStatus.Height = 22;
                overviewNodes.Left = 110; overviewNodes.Top = 8; overviewNodes.Width = 54; overviewNodes.Height = 22;
                int clockWidth = 58;
                int clockLeft = Math.Max(0, w - clockWidth - 8);
                int iconWidth = 38;
                int iconLeft = clockLeft - iconWidth - 6;
                int pdaWidth = 84;
                int pdaLeft = iconLeft - pdaWidth - 8;
                int batteryWidth = 82;
                int batteryLeft = pdaLeft - batteryWidth - 10;
                if (batteryLeft < 174)
                {
                    overviewBatteryIcon.Visible = false;
                    clockWidth = 52;
                    clockLeft = Math.Max(0, w - clockWidth - 6);
                    pdaWidth = 70;
                    pdaLeft = clockLeft - pdaWidth - 6;
                    batteryLeft = 174;
                    batteryWidth = Math.Max(56, pdaLeft - batteryLeft - 6);
                }
                overviewBattery.Left = batteryLeft; overviewBattery.Top = 8; overviewBattery.Width = batteryWidth; overviewBattery.Height = 22;
                overviewPdaBattery.Left = pdaLeft; overviewPdaBattery.Top = 8; overviewPdaBattery.Width = pdaWidth; overviewPdaBattery.Height = 22;
                overviewBatteryIcon.Left = iconLeft; overviewBatteryIcon.Top = 7; overviewBatteryIcon.Width = iconWidth; overviewBatteryIcon.Height = 22;
                overviewClock.Left = clockLeft; overviewClock.Top = 8; overviewClock.Width = clockWidth; overviewClock.Height = 22;
            }
            overviewPanel.Invalidate();
        }

        private void BuildSoftKeyboardPanel()
        {
            softKeyboardPanel.Dock = DockStyle.Bottom;
            softKeyboardPanel.Height = 104;
            softKeyboardPanel.BackColor = uiPanel;
            softKeyboardPanel.Visible = false;

            AddKeyboardRow("1234567890", 4, 4, 22);
            AddKeyboardRow("qwertyuiop", 4, 4, 22);
            AddKeyboardRow("asdfghjkl", 14, 30, 22);
            AddKeyboardRow("zxcvbnm", 28, 56, 22);

            AddKeyboardButton("CAP", "CAP", 4, 82, 38, 22);
            AddKeyboardButton("Space", " ", 46, 82, 70, 22);
            AddKeyboardButton("Bksp", "BKSP", 120, 82, 46, 22);
            AddKeyboardButton("Enter", "\r\n", 168, 82, 44, 22);
            AddKeyboardButton("X", "HIDE", 216, 82, 22, 22);
            softKeyboardPanel.Resize += new EventHandler(SoftKeyboardResize);
        }

        private void BuildEasterEggPanel()
        {
            easterEggPanel.Dock = DockStyle.Fill;
            easterEggPanel.BackColor = Color.Black;
            easterEggPanel.Visible = false;
            easterEggPanel.Click += new EventHandler(EasterEggPanelClick);
            easterEggPanel.Paint += new PaintEventHandler(EasterEggPanelPaint);
        }

        private void EasterEggPanelPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.Black);
            g.DrawString(easterEggOutput, terminalFont, new SolidBrush(uiGreen), 6, 12);
        }

        private void VersionClick(object sender, EventArgs e)
        {
            versionTapCount++;
            if (versionTapCount >= 10)
            {
                versionTapCount = 0;
                ShowEasterEgg();
            }
        }

        private void ShowEasterEgg()
        {
            easterEggCloseTapCount = 0;
            easterEggStep = 0;
            easterEggOutput = "";
            easterEggPanel.Visible = true;
            easterEggPanel.BringToFront();
            easterEggTimer.Interval = 500;
            easterEggTimer.Enabled = true;
            EasterEggTimerTick(this, EventArgs.Empty);
        }

        private void EasterEggTimerTick(object sender, EventArgs e)
        {
            string line = "";
            if (easterEggStep >= 0 && easterEggStep <= 2)
            {
                line = "Connecting to Matrix";
                easterEggTimer.Interval = 500;
            }
            else if (easterEggStep == 3)
            {
                line = "> Connecting to mesh node...";
                easterEggTimer.Interval = 1000;
            }
            else if (easterEggStep == 4)
            {
                line = "> Bypassing encryption?!";
                easterEggTimer.Interval = 1000;
            }
            else if (easterEggStep == 5)
            {
                line = "> ACCESS GRANTED!";
                easterEggTimer.Interval = 1000;
            }
            else if (easterEggStep == 6)
            {
                line = "> Welcome, Neo...";
                easterEggTimer.Interval = 1000;
            }
            else if (easterEggStep == 7)
            {
                line = "";
                easterEggTimer.Interval = 1000;
            }
            else if (easterEggStep == 8)
            {
                line = "MeshPDA-CE secret room";
                easterEggTimer.Interval = 1000;
            }
            else if (easterEggStep == 9)
            {
                line = "Tap anywhere 5x to close.";
                easterEggTimer.Enabled = false;
            }
            else
            {
                easterEggTimer.Enabled = false;
                return;
            }

            if (easterEggOutput.Length > 0) easterEggOutput += "\r\n";
            easterEggOutput += line;
            easterEggStep++;
            easterEggPanel.Invalidate();
        }

        private void EasterEggPanelClick(object sender, EventArgs e)
        {
            easterEggCloseTapCount++;
            if (easterEggCloseTapCount >= 5)
            {
                easterEggCloseTapCount = 0;
                easterEggTimer.Enabled = false;
                easterEggPanel.Visible = false;
            }
        }

        private void AddKeyboardRow(string keys, int left, int top, int width)
        {
            int i;
            for (i = 0; i < keys.Length; i++)
            {
                string key = keys.Substring(i, 1);
                AddKeyboardButton(key.ToUpper(), key, left + i * width, top, width - 2, 22);
            }
        }

        private void AddKeyboardButton(string text, string tag, int left, int top, int width, int height)
        {
            Button button = new Button();
            button.Left = left;
            button.Top = top;
            button.Width = width;
            button.Height = height;
            button.Text = text;
            button.Tag = tag;
            button.Click += new EventHandler(SoftKeyboardKeyClick);
            softKeyboardPanel.Controls.Add(button);
        }

        private void RegisterConnectControl(ArrayList group, Control control)
        {
            if (group == null || control == null) return;
            group.Add(control);
        }

        private static void SetConnectGroupVisible(ArrayList group, bool visible)
        {
            if (group == null) return;
            int i;
            for (i = 0; i < group.Count; i++)
            {
                Control control = group[i] as Control;
                if (control != null) control.Visible = visible;
            }
        }

        private int PlaceConnectGroup(ArrayList group, int top, bool visible)
        {
            SetConnectGroupVisible(group, visible);
            if (!visible || group == null || group.Count == 0) return top;

            int minTop = 100000;
            int maxBottom = 0;
            int i;
            for (i = 0; i < group.Count; i++)
            {
                Control control = group[i] as Control;
                if (control == null) continue;
                if (control.Top < minTop) minTop = control.Top;
                if (control.Top + control.Height > maxBottom) maxBottom = control.Top + control.Height;
            }
            if (minTop == 100000) return top;

            int height = maxBottom - minTop;
            for (i = 0; i < group.Count; i++)
            {
                Control control = group[i] as Control;
                if (control == null) continue;
                control.Top = top + (control.Top - minTop);
            }
            return top + height + 8;
        }

        private void LayoutConnectDynamic(int mode)
        {
            bool expert = connectExpertBox.Checked;
            bool bridgeBle = mode == 3 || mode == 6;
            bool directTcp = mode == 0;
            bool serial = mode == 2 || mode == 4 || mode == 6;
            bool upstream = mode == 1 || mode == 2 || mode == 4 || mode == 5;
            bool proxy = mode == 4 || mode == 5;

            int top = connectModeTitle.Top + connectModeTitle.Height + 8;
            top = PlaceConnectGroup(connectDirectTargetControls, top, expert || directTcp);
            top = PlaceConnectGroup(connectBridgeLinkControls, top, expert);
            top = PlaceConnectGroup(connectSerialControls, top, mode == 6 || (expert && serial));
            top = PlaceConnectGroup(connectBleControls, top, bridgeBle);
            top = PlaceConnectGroup(connectSerialBaudControls, top, expert && serial);
            top = PlaceConnectGroup(connectWifiSetupControls, top, expert && (mode == 1 || mode == 2));
            top = PlaceConnectGroup(connectUpstreamControls, top, expert && upstream);
            top = PlaceConnectGroup(connectBridgeStatusControls, top, expert);
            top = PlaceConnectGroup(connectProxyControls, top, expert && proxy);
            top = PlaceConnectGroup(connectActionControls, top, true);
            // Group layout can run again after a resize. Keep exactly one action
            // for opening the selected route, even after it restores visibility.
            if (bridgeGenericConnectButton != null) bridgeGenericConnectButton.Visible = !bridgeBle;
            if (bridgeDisconnectButton != null)
            {
                bridgeDisconnectButton.Left = bridgeBle ? 8 : 118;
                bridgeDisconnectButton.Width = bridgeBle ? 210 : 100;
            }
            top = PlaceConnectGroup(connectDetailsControls, top, true);
        }

        private void PopulateConnectModes()
        {
            // With no saved choice, start with the bridge BLE route. Index zero
            // still belongs to Direct TCP, so it is no longer a useful default.
            bool hasPrevious = connectModeBox.SelectedItem != null;
            int previous = hasPrevious ? GetConnectMode() : 3;
            bool expert = connectExpertBox.Checked;
            connectModeBox.Items.Clear();
            if (expert)
            {
                AddOption(connectModeBox, "WiFi>Bridge>BLE", 3);
                if (activeProtocol != ProtocolMeshCore) AddOption(connectModeBox, "Direct TCP", 0);
                if (activeProtocol != ProtocolMeshCore) AddOption(connectModeBox, "WiFi>Bridge>TCP", 1);
                if (activeProtocol != ProtocolMeshCore) AddOption(connectModeBox, "BT>Bridge>TCP", 2);
                AddOption(connectModeBox, "PC/USB proxy", 4);
                AddOption(connectModeBox, "NT/BLE proxy", 5);
                AddOption(connectModeBox, "BT>Bridge>BLE", 6);
            }
            else
            {
                AddOption(connectModeBox, "WiFi>Bridge>BLE", 3);
                if (activeProtocol != ProtocolMeshCore) AddOption(connectModeBox, "WiFi>TCP", 0);
                AddOption(connectModeBox, "BT>Bridge>BLE", 6);
            }
            if (!hasPrevious || !SelectOption(connectModeBox, previous))
                SelectOption(connectModeBox, 3);
        }

        private void BuildConnectPanel()
        {
            connectPanel.AutoScroll = true;
            connectPanel.Paint += new PaintEventHandler(ContentPanelPaint);
            int y = 8;

            Label title = new Label();
            title.Left = 8; title.Top = y; title.Width = 180; title.Height = 22;
            title.Text = "CONNECT";
            connectPanel.Controls.Add(title);
            Button help = new Button();
            help.Left = 192; help.Top = y - 2; help.Width = 34; help.Height = 26; help.Text = "?";
            help.Click += new EventHandler(ConnectHelpClick);
            connectPanel.Controls.Add(help);
            y += 28;

            connectExpertBox.Left = 8; connectExpertBox.Top = y; connectExpertBox.Width = 218; connectExpertBox.Height = 22;
            connectExpertBox.Text = "Expert mode";
            connectExpertBox.Checked = false;
            connectExpertBox.Click += new EventHandler(ConnectExpertChanged);
            connectPanel.Controls.Add(connectExpertBox);
            y += 28;

            Label modeLabel = new Label();
            modeLabel.Left = 8; modeLabel.Top = y; modeLabel.Width = 70; modeLabel.Text = "Mode:";
            connectPanel.Controls.Add(modeLabel);
            connectModeBox.Left = 78; connectModeBox.Top = y - 2; connectModeBox.Width = 150; connectModeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            connectModeBox.SelectedIndexChanged += new EventHandler(ConnectModeChanged);
            connectPanel.Controls.Add(connectModeBox);
            PopulateConnectModes();
            y += 36;

            connectModeTitle.Left = 8; connectModeTitle.Top = y; connectModeTitle.Width = 222; connectModeTitle.Height = 20;
            connectModeTitle.Text = "WiFi>Bridge>BLE";
            connectPanel.Controls.Add(connectModeTitle);
            y += 24;

            Label targetLabel = new Label();
            targetLabel.Left = 8; targetLabel.Top = y; targetLabel.Width = 120; targetLabel.Text = "Target IP:";
            connectPanel.Controls.Add(targetLabel);
            RegisterConnectControl(connectDirectTargetControls, targetLabel);
            Label targetPortLabel = new Label();
            targetPortLabel.Left = 148; targetPortLabel.Top = y; targetPortLabel.Width = 70; targetPortLabel.Text = "Port:";
            connectPanel.Controls.Add(targetPortLabel);
            RegisterConnectControl(connectDirectTargetControls, targetPortLabel);
            y += 22;

            host.Left = 8; host.Top = y; host.Width = 132; host.Text = "192.168.1.100";
            connectPanel.Controls.Add(host);
            RegisterConnectControl(connectDirectTargetControls, host);
            portBox.Left = 148; portBox.Top = y; portBox.Width = 70; portBox.Text = "4403";
            connectPanel.Controls.Add(portBox);
            RegisterConnectControl(connectDirectTargetControls, portBox);
            y += 34;

            Button editIpPort = new Button();
            editIpPort.Left = 8; editIpPort.Top = y; editIpPort.Width = 100; editIpPort.Height = 30; editIpPort.Text = "Edit IP";
            editIpPort.Click += new EventHandler(EditIpPortClick);
            connectPanel.Controls.Add(editIpPort);
            RegisterConnectControl(connectDirectTargetControls, editIpPort);
            Button scanIpPort = new Button();
            scanIpPort.Left = 118; scanIpPort.Top = y; scanIpPort.Width = 100; scanIpPort.Height = 30; scanIpPort.Text = "Scan";
            scanIpPort.Click += new EventHandler(ScanIpPortClick);
            connectPanel.Controls.Add(scanIpPort);
            RegisterConnectControl(connectDirectTargetControls, scanIpPort);
            y += 40;

            Label bridgeLabel = new Label();
            bridgeLabel.Left = 8; bridgeLabel.Top = y; bridgeLabel.Width = 222; bridgeLabel.Height = 20;
            bridgeLabel.Text = "PROFILE / LINK";
            connectPanel.Controls.Add(bridgeLabel);
            RegisterConnectControl(connectBridgeLinkControls, bridgeLabel);
            y += 24;

            Label bIpLabel = new Label();
            bIpLabel.Left = 8; bIpLabel.Top = y; bIpLabel.Width = 78; bIpLabel.Text = "Link IP:";
            connectPanel.Controls.Add(bIpLabel);
            RegisterConnectControl(connectBridgeLinkControls, bIpLabel);
            bridgeIp.Left = 90; bridgeIp.Top = y - 2; bridgeIp.Width = 84; bridgeIp.Text = "192.168.77.1";
            connectPanel.Controls.Add(bridgeIp);
            RegisterConnectControl(connectBridgeLinkControls, bridgeIp);
            bridgePort.Left = 180; bridgePort.Top = y - 2; bridgePort.Width = 38; bridgePort.Text = "4403";
            connectPanel.Controls.Add(bridgePort);
            RegisterConnectControl(connectBridgeLinkControls, bridgePort);
            y += 32;

            Label bleProfileLabel = new Label();
            bleProfileLabel.Left = 8; bleProfileLabel.Top = y; bleProfileLabel.Width = 78; bleProfileLabel.Text = "BLE profile:";
            connectPanel.Controls.Add(bleProfileLabel);
            RegisterConnectControl(connectBleControls, bleProfileLabel);
            bridgeBleProfileBox.Left = 90; bridgeBleProfileBox.Top = y - 2; bridgeBleProfileBox.Width = 128; bridgeBleProfileBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(bridgeBleProfileBox, "Auto", 0);
            AddOption(bridgeBleProfileBox, "Meshtastic", 1);
            AddOption(bridgeBleProfileBox, "MeshCore", 2);
            SelectOption(bridgeBleProfileBox, 1);
            bridgeBleProfileBox.SelectedIndexChanged += new EventHandler(BridgeBleProfileChanged);
            connectPanel.Controls.Add(bridgeBleProfileBox);
            RegisterConnectControl(connectBleControls, bridgeBleProfileBox);
            y += 30;

            bridgeBleDevices.SelectedIndexChanged += new EventHandler(BridgeBleDeviceSelected);
            bridgeBleDevices.Left = 8; bridgeBleDevices.Top = y; bridgeBleDevices.Width = 210; bridgeBleDevices.Height = 54;
            connectPanel.Controls.Add(bridgeBleDevices);
            RegisterConnectControl(connectBleControls, bridgeBleDevices);
            y += 60;

            Label pinLabel = new Label();
            pinLabel.Left = 8; pinLabel.Top = y + 3; pinLabel.Width = 60; pinLabel.Height = 22; pinLabel.Text = "BLE PIN:";
            connectPanel.Controls.Add(pinLabel);
            RegisterConnectControl(connectBleControls, pinLabel);
            bridgeBlePin.Left = 70; bridgeBlePin.Top = y; bridgeBlePin.Width = 78; bridgeBlePin.Height = 24;
            bridgeBlePin.MaxLength = 6; bridgeBlePin.PasswordChar = '*'; bridgeBlePin.Text = "123456";
            connectPanel.Controls.Add(bridgeBlePin);
            RegisterConnectControl(connectBleControls, bridgeBlePin);
            bridgeBlePinDone.Left = 154; bridgeBlePinDone.Top = y; bridgeBlePinDone.Width = 64; bridgeBlePinDone.Height = 26;
            bridgeBlePinDone.Text = "Done";
            bridgeBlePinDone.Click += new EventHandler(BlePinDoneClick);
            connectPanel.Controls.Add(bridgeBlePinDone);
            RegisterConnectControl(connectBleControls, bridgeBlePinDone);
            y += 34;

            bridgeBleScanButton.Left = 8; bridgeBleScanButton.Top = y; bridgeBleScanButton.Width = 94; bridgeBleScanButton.Height = 28; bridgeBleScanButton.Text = "BLE Scan";
            bridgeBleScanButton.Click += new EventHandler(BridgeBleScanClick);
            connectPanel.Controls.Add(bridgeBleScanButton);
            RegisterConnectControl(connectBleControls, bridgeBleScanButton);
            bridgeBleConnectButton.Left = 106; bridgeBleConnectButton.Top = y; bridgeBleConnectButton.Width = 112; bridgeBleConnectButton.Height = 28; bridgeBleConnectButton.Text = "Connect";
            bridgeBleConnectButton.Click += new EventHandler(BridgeBleConnectClick);
            connectPanel.Controls.Add(bridgeBleConnectButton);
            RegisterConnectControl(connectBleControls, bridgeBleConnectButton);
            y += 32;

            bridgeBleStatus.Left = 8; bridgeBleStatus.Top = y; bridgeBleStatus.Width = 222; bridgeBleStatus.Height = 34;
            bridgeBleStatus.Text = "BLE target: not selected";
            connectPanel.Controls.Add(bridgeBleStatus);
            RegisterConnectControl(connectBleControls, bridgeBleStatus);
            y += 40;

            Label btLabel = new Label();
            btLabel.Left = 8; btLabel.Top = y; btLabel.Width = 78; btLabel.Text = "Serial COM:";
            connectPanel.Controls.Add(btLabel);
            RegisterConnectControl(connectSerialControls, btLabel);
            bridgeComBox.Left = 90; bridgeComBox.Top = y - 2; bridgeComBox.Width = 128; bridgeComBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(bridgeComBox, "COM1", 1);
            AddOption(bridgeComBox, "COM2", 2);
            AddOption(bridgeComBox, "COM3", 3);
            AddOption(bridgeComBox, "COM4", 4);
            AddOption(bridgeComBox, "COM5", 5);
            AddOption(bridgeComBox, "COM6", 6);
            AddOption(bridgeComBox, "COM7", 7);
            AddOption(bridgeComBox, "COM8", 8);
            SelectOption(bridgeComBox, 3);
            bridgeComBox.SelectedIndexChanged += new EventHandler(SerialSettingsChanged);
            connectPanel.Controls.Add(bridgeComBox);
            RegisterConnectControl(connectSerialControls, bridgeComBox);
            y += 30;

            Label baudLabel = new Label();
            baudLabel.Left = 8; baudLabel.Top = y; baudLabel.Width = 78; baudLabel.Text = "Serial baud:";
            connectPanel.Controls.Add(baudLabel);
            RegisterConnectControl(connectSerialBaudControls, baudLabel);
            bridgeBaudBox.Left = 90; bridgeBaudBox.Top = y - 2; bridgeBaudBox.Width = 128; bridgeBaudBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(bridgeBaudBox, "9600", 9600);
            AddOption(bridgeBaudBox, "38400", 38400);
            AddOption(bridgeBaudBox, "115200", 115200);
            SelectOption(bridgeBaudBox, 115200);
            bridgeBaudBox.SelectedIndexChanged += new EventHandler(SerialSettingsChanged);
            connectPanel.Controls.Add(bridgeBaudBox);
            RegisterConnectControl(connectSerialBaudControls, bridgeBaudBox);
            y += 34;

            BuildBridgeWifiSetup(ref y);

            Label upstreamLabel = new Label();
            upstreamLabel.Left = 8; upstreamLabel.Top = y; upstreamLabel.Width = 222; upstreamLabel.Height = 20;
            upstreamLabel.Text = "Upstream target:";
            connectPanel.Controls.Add(upstreamLabel);
            RegisterConnectControl(connectUpstreamControls, upstreamLabel);
            y += 22;

            bridgeTargetIp.Left = 8; bridgeTargetIp.Top = y; bridgeTargetIp.Width = 132; bridgeTargetIp.Text = "192.168.1.50";
            connectPanel.Controls.Add(bridgeTargetIp);
            RegisterConnectControl(connectUpstreamControls, bridgeTargetIp);
            bridgeTargetPort.Left = 148; bridgeTargetPort.Top = y; bridgeTargetPort.Width = 70; bridgeTargetPort.Text = "4403";
            connectPanel.Controls.Add(bridgeTargetPort);
            RegisterConnectControl(connectUpstreamControls, bridgeTargetPort);
            y += 36;

            Button statusButton = new Button();
            statusButton.Left = 8; statusButton.Top = y; statusButton.Width = 100; statusButton.Height = 30; statusButton.Text = "Status";
            statusButton.Click += new EventHandler(BridgeStatusClick);
            connectPanel.Controls.Add(statusButton);
            RegisterConnectControl(connectBridgeStatusControls, statusButton);
            Button setTarget = new Button();
            setTarget.Left = 118; setTarget.Top = y; setTarget.Width = 100; setTarget.Height = 30; setTarget.Text = "Set target";
            setTarget.Click += new EventHandler(BridgeSetTargetClick);
            connectPanel.Controls.Add(setTarget);
            RegisterConnectControl(connectUpstreamControls, setTarget);
            y += 34;

            Button startProxy = new Button();
            startProxy.Left = 8; startProxy.Top = y; startProxy.Width = 210; startProxy.Height = 30; startProxy.Text = "Start PC/USB proxy";
            startProxy.Click += new EventHandler(StartProxyClick);
            connectPanel.Controls.Add(startProxy);
            RegisterConnectControl(connectProxyControls, startProxy);
            y += 40;

            Button connect = new Button();
            bridgeGenericConnectButton = connect;
            connect.Left = 8; connect.Top = y; connect.Width = 100; connect.Height = 34; connect.Text = "Connect";
            connect.Click += new EventHandler(ConnectClick);
            connectPanel.Controls.Add(connect);
            RegisterConnectControl(connectActionControls, connect);
            Button disconnect = new Button();
            bridgeDisconnectButton = disconnect;
            disconnect.Left = 118; disconnect.Top = y; disconnect.Width = 100; disconnect.Height = 34; disconnect.Text = "Disconnect";
            disconnect.Click += new EventHandler(DisconnectClick);
            connectPanel.Controls.Add(disconnect);
            RegisterConnectControl(connectActionControls, disconnect);
            y += 44;

            connectSessionStatus.Left = 8; connectSessionStatus.Top = y; connectSessionStatus.Width = 210; connectSessionStatus.Height = 36;
            connectSessionStatus.Text = "Choose a route. Offline contacts and messages remain available.";
            connectPanel.Controls.Add(connectSessionStatus);
            RegisterConnectControl(connectActionControls, connectSessionStatus);
            y += 42;

            keepAwakeConnectedBox.Left = 8; keepAwakeConnectedBox.Top = y; keepAwakeConnectedBox.Width = 210; keepAwakeConnectedBox.Height = 24;
            keepAwakeConnectedBox.Text = "Keep PDA awake while connected";
            keepAwakeConnectedBox.Checked = true;
            connectPanel.Controls.Add(keepAwakeConnectedBox);
            RegisterConnectControl(connectActionControls, keepAwakeConnectedBox);
            y += 30;

            connectModeDetails.Left = 8; connectModeDetails.Top = y; connectModeDetails.Width = 222; connectModeDetails.Height = 94;
            connectPanel.Controls.Add(connectModeDetails);
            RegisterConnectControl(connectDetailsControls, connectModeDetails);
            UpdateConnectModeUi();
        }

        private void BuildDevPanel()
        {
            devPanel.AutoScroll = true;
            devPanel.Paint += new PaintEventHandler(ContentPanelPaint);
            status.Left = 8; status.Top = 8; status.Width = 222; status.Height = 32;
            status.Text = "Disconnected";
            devPanel.Controls.Add(status);
            localNode.Left = 8; localNode.Top = 42; localNode.Width = 222; localNode.Height = 22;
            localNode.Text = "Local node: unknown";
            devPanel.Controls.Add(localNode);
            Button version = new Button();
            devVersionButton=version;
            version.Left = 8; version.Top = 66; version.Width = 222; version.Height = 22;
            version.Text = AppDisplayName;
            version.Click += new EventHandler(VersionClick);
            devPanel.Controls.Add(version);

            Label api = devApiLabel;
            api.Left = 8; api.Top = 90; api.Width = 222; api.Height = 18;
            api.Text = activeProtocol == ProtocolMeshCore ? "MeshCore Companion API" : "Meshtastic API";
            devPanel.Controls.Add(api);

            Button demo = new Button();
            devDemoButton=demo;
            demo.Left = 8; demo.Top = 112; demo.Width = 80; demo.Height = 28; demo.Text = "Demo";
            demo.Click += new EventHandler(DemoClick);
            devPanel.Controls.Add(demo);

            Label credits = new Label();
            devCreditsLabel=credits;
            credits.Left = 8; credits.Top = 144; credits.Width = 220; credits.Height = 32;
            credits.Text = "Made by Codex AI genius and human silliness :)";
            devPanel.Controls.Add(credits);

            reconnectPanel.Left = 8; reconnectPanel.Top = 182; reconnectPanel.Width = 222; reconnectPanel.Height = 58;
            reconnectPanel.BackColor = Color.LightGray;
            reconnectPanel.Visible = false;
            devPanel.Controls.Add(reconnectPanel);

            devLocalInfo.Left = 8; devLocalInfo.Top = 244; devLocalInfo.Width = 222; devLocalInfo.Height = 148;
            devLocalInfo.Text = "Local node detail: waiting for data.";
            devPanel.Controls.Add(devLocalInfo);

            devTelemetry.Left = 8; devTelemetry.Top = 396; devTelemetry.Width = 222; devTelemetry.Height = 220;
            devTelemetry.Text = "";
            devPanel.Controls.Add(devTelemetry);

            Label rawTitle = new Label();
            devRawTitleLabel=rawTitle;
            rawTitle.Left = 8; rawTitle.Top = 622; rawTitle.Width = 222; rawTitle.Height = 18;
            rawTitle.Text = "RAW / COMM LOG (25)";
            devPanel.Controls.Add(rawTitle);

            devRawLog.Left = 8; devRawLog.Top = 644; devRawLog.Width = 222; devRawLog.Height = 330;
            devRawLog.Text = "";
            devPanel.Controls.Add(devRawLog);
            BuildBridgeHealthControls();
            BuildFixedDevControls();

            Label reconnectTitle = new Label();
            reconnectTitle.Left = 6; reconnectTitle.Top = 4; reconnectTitle.Width = 170; reconnectTitle.Height = 18;
            reconnectTitle.Text = "RECONNECT";
            reconnectPanel.Controls.Add(reconnectTitle);

            Button closeReconnect = new Button();
            closeReconnect.Left = 184; closeReconnect.Top = 2; closeReconnect.Width = 30; closeReconnect.Height = 24;
            closeReconnect.Text = "X";
            closeReconnect.Click += new EventHandler(CloseReconnectClick);
            reconnectPanel.Controls.Add(closeReconnect);

            reconnectText.Left = 6; reconnectText.Top = 28; reconnectText.Width = 208; reconnectText.Height = 26;
            reconnectText.Text = "Waiting for radio...";
            reconnectPanel.Controls.Add(reconnectText);
        }

        private void BuildNodesPanel()
        {
            nodesPanel.Paint += new PaintEventHandler(ContentPanelPaint);
            nodeBottomPanel.Dock = DockStyle.None;
            nodeBottomPanel.Height = 0;
            nodeBottomPanel.Visible = false;
            nodeBottomPanel.Paint += new PaintEventHandler(CardPanelPaint);
            nodesPanel.Controls.Add(nodeBottomPanel);

            nodeInfoTab.Left = 0; nodeInfoTab.Top = 0; nodeInfoTab.Width = 78; nodeInfoTab.Height = 28;
            nodeInfoTab.Text = "Info";
            nodeInfoTab.Click += new EventHandler(NodeInfoTabClick);
            nodeBottomPanel.Controls.Add(nodeInfoTab);

            nodeMsgTab.Left = 78; nodeMsgTab.Top = 0; nodeMsgTab.Width = 78; nodeMsgTab.Height = 28;
            nodeMsgTab.Text = "Msg";
            nodeMsgTab.Click += new EventHandler(NodeMsgTabClick);
            nodeBottomPanel.Controls.Add(nodeMsgTab);

            nodePingTab.Left = 156; nodePingTab.Top = 0; nodePingTab.Width = 78; nodePingTab.Height = 28;
            nodePingTab.Text = "Ping";
            nodePingTab.Click += new EventHandler(NodePingTabClick);
            nodeBottomPanel.Controls.Add(nodePingTab);

            nodeDetails.Left = 4;
            nodeDetails.Top = 34;
            nodeDetails.Width = 230;
            nodeDetails.Height = 138;
            nodeDetails.Text = "No nodes yet.";
            nodeBottomPanel.Controls.Add(nodeDetails);

            BuildNodeMessagePanel();
            BuildNodePingPanel();

            nodes.Dock = DockStyle.Fill;
            nodes.View = View.Details;
            nodes.FullRowSelect = true;
            nodes.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            AddNodeColumn("Node", 72);
            AddNodeColumn("SNR", 44);
            AddNodeColumn("Hop", 28);
            AddNodeColumn("BAT", 38);
            AddNodeColumn("Last", 46);
            nodes.SelectedIndexChanged += new EventHandler(NodeSelectedIndexChanged);

            nodesCanvas.Dock = DockStyle.Fill;
            nodesCanvas.Paint += new PaintEventHandler(NodesCanvasPaint);
            nodesCanvas.MouseDown += new MouseEventHandler(NodesCanvasMouseDown);
            nodesPanel.Controls.Add(nodesCanvas);
            nodesCanvas.BringToFront();
        }

        private void BuildNodeMessagePanel()
        {
            nodeMsgPanel.Left = 0;
            nodeMsgPanel.Top = 34;
            nodeMsgPanel.Width = 240;
            nodeMsgPanel.Height = 138;
            nodeMsgPanel.Visible = false;
            nodeBottomPanel.Controls.Add(nodeMsgPanel);

            Label hint = new Label();
            hint.Left = 4; hint.Top = 0; hint.Width = 220; hint.Height = 18;
            hint.Text = "Direct message to selected item";
            nodeMsgPanel.Controls.Add(hint);

            nodeMsgInput.Left = 4; nodeMsgInput.Top = 20; nodeMsgInput.Width = 170; nodeMsgInput.Height = 28;
            nodeMsgInput.Text = "";
            nodeMsgPanel.Controls.Add(nodeMsgInput);

            Button send = new Button();
            send.Left = 180; send.Top = 20; send.Width = 54; send.Height = 28;
            send.Text = "Send";
            send.Click += new EventHandler(NodeDetailSendClick);
            nodeMsgPanel.Controls.Add(send);

            AddPresetNodeMessage("Test ping", 4, 56);
            AddPresetNodeMessage("Praha 4", 72, 56);
            AddPresetNodeMessage("ACK?", 134, 56);
            AddPresetNodeMessage("GPS ok?", 182, 56);
        }

        private void BuildNodePingPanel()
        {
            nodePingPanel.Left = 0;
            nodePingPanel.Top = 34;
            nodePingPanel.Width = 240;
            nodePingPanel.Height = 138;
            nodePingPanel.Visible = false;
            nodeBottomPanel.Controls.Add(nodePingPanel);

            Button ping = new Button();
            ping.Left = 4; ping.Top = 0; ping.Width = 112; ping.Height = 32;
            ping.Text = "Test ping";
            ping.Click += new EventHandler(NodeDetailPingClick);
            nodePingPanel.Controls.Add(ping);

            Button route = new Button();
            route.Left = 122; route.Top = 0; route.Width = 112; route.Height = 32;
            route.Text = "Traceroute";
            route.Click += new EventHandler(NodeDetailTracerouteClick);
            nodePingPanel.Controls.Add(route);

            Button test = new Button();
            test.Left = 4; test.Top = 38; test.Width = 112; test.Height = 32;
            test.Text = "Test msg";
            test.Click += new EventHandler(NodeDetailTestMessageClick);
            nodePingPanel.Controls.Add(test);

            Button info = new Button();
            info.Left = 122; info.Top = 38; info.Width = 112; info.Height = 32;
            info.Text = "Node info";
            info.Click += new EventHandler(NodeInfoTabClick);
            nodePingPanel.Controls.Add(info);

            nodePingResult.Left = 4; nodePingResult.Top = 78; nodePingResult.Width = 230; nodePingResult.Height = 34;
            nodePingResult.Text = "No result yet - press Test ping";
            nodePingPanel.Controls.Add(nodePingResult);
        }

        private void AddPresetNodeMessage(string text, int left, int top)
        {
            Button button = new Button();
            button.Left = left;
            button.Top = top;
            button.Width = 62;
            button.Height = 24;
            button.Text = text;
            button.Tag = text;
            button.Click += new EventHandler(NodeMessagePresetClick);
            nodeMsgPanel.Controls.Add(button);
        }

        private void BuildChannelPanel()
        {
            BuildMeshCoreChannelsPanel();

            channelDetails.Height = 104;
            channelDetails.Text = "No channel selected.";
            channelPanel.Controls.Add(channelDetails);

            channelList.View = View.Details;
            channelList.FullRowSelect = true;
            channelList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            AddChannelColumn("Slot", 34);
            AddChannelColumn("Name", 76);
            AddChannelColumn("Role", 66);
            AddChannelColumn("Key", 58);
            channelList.SelectedIndexChanged += new EventHandler(ChannelSelectedIndexChanged);
            channelPanel.Controls.Add(channelList);

            meshtasticChannelActions.Height = 34;
            meshtasticChannelActions.BackColor = uiBg;
            channelPanel.Controls.Add(meshtasticChannelActions);
            ConfigureMeshtasticChannelButton(meshtasticChannelAddButton, "Add", MeshtasticChannelAddClick);
            ConfigureMeshtasticChannelButton(meshtasticChannelEditButton, "Edit", MeshtasticChannelEditClick);
            ConfigureMeshtasticChannelButton(meshtasticChannelDeleteButton, "Del", MeshtasticChannelDeleteClick);
            ConfigureMeshtasticChannelButton(meshtasticChannelSyncButton, "Sync", MeshtasticChannelSyncClick);
            meshtasticChannelActions.Controls.Add(meshtasticChannelAddButton);
            meshtasticChannelActions.Controls.Add(meshtasticChannelEditButton);
            meshtasticChannelActions.Controls.Add(meshtasticChannelDeleteButton);
            meshtasticChannelActions.Controls.Add(meshtasticChannelSyncButton);
            channelPanel.Resize += new EventHandler(MeshtasticChannelPanelResize);
            LayoutMeshtasticChannelPanel();

            EnsureChannelRows();
            RefreshMeshCoreChannelList();
            UpdateChannelPanelMode();
        }

        private void BuildMeshCoreChannelsPanel()
        {
            meshCoreChannelsPanel.Dock = DockStyle.Fill;
            meshCoreChannelsPanel.BackColor = uiBg;
            meshCoreChannelsPanel.Visible = false;
            meshCoreChannelsPanel.Paint += new PaintEventHandler(MeshCoreChannelsPanelPaint);
            meshCoreChannelsPanel.MouseDown += new MouseEventHandler(MeshCoreChannelsPanelMouseDown);
            meshCoreChannelsPanel.Resize += new EventHandler(MeshCoreChannelsPanelResize);
            channelPanel.Controls.Add(meshCoreChannelsPanel);

            meshCoreChannelInput.Left = 8; meshCoreChannelInput.Top = 8; meshCoreChannelInput.Width = 136;
            meshCoreChannelInput.Text = "#test";
            meshCoreChannelsPanel.Controls.Add(meshCoreChannelInput);

            meshCoreChannelAdd.Left = 150; meshCoreChannelAdd.Top = 6; meshCoreChannelAdd.Width = 76; meshCoreChannelAdd.Height = 28;
            meshCoreChannelAdd.Text = "Add";
            meshCoreChannelAdd.Click += new EventHandler(MeshCoreChannelAddClick);
            meshCoreChannelsPanel.Controls.Add(meshCoreChannelAdd);

            meshCoreChannelUse.Left = 8; meshCoreChannelUse.Top = 42; meshCoreChannelUse.Width = 68; meshCoreChannelUse.Height = 28;
            meshCoreChannelUse.Text = "Open";
            meshCoreChannelUse.Click += new EventHandler(MeshCoreChannelUseClick);
            meshCoreChannelsPanel.Controls.Add(meshCoreChannelUse);

            meshCoreChannelDelete.Left = 84; meshCoreChannelDelete.Top = 42; meshCoreChannelDelete.Width = 68; meshCoreChannelDelete.Height = 28;
            meshCoreChannelDelete.Text = "Forget";
            meshCoreChannelDelete.Click += new EventHandler(MeshCoreChannelDeleteClick);
            meshCoreChannelsPanel.Controls.Add(meshCoreChannelDelete);

            meshCoreChannelList.Left = 8; meshCoreChannelList.Top = 78; meshCoreChannelList.Width = 220; meshCoreChannelList.Height = 132;
            meshCoreChannelList.SelectedIndexChanged += new EventHandler(MeshCoreChannelSelectedIndexChanged);
            meshCoreChannelList.Visible = false;
            meshCoreChannelsPanel.Controls.Add(meshCoreChannelList);

            meshCoreChannelDetails.Left = 8; meshCoreChannelDetails.Top = 218; meshCoreChannelDetails.Width = 220; meshCoreChannelDetails.Height = 82;
            meshCoreChannelDetails.Text = "";
            meshCoreChannelDetails.Visible = false;
            meshCoreChannelsPanel.Controls.Add(meshCoreChannelDetails);
            BuildChannelRefreshButton();
            LayoutMeshCoreChannelControls();
        }

        private void MeshCoreChannelsPanelResize(object sender, EventArgs e)
        {
            LayoutMeshCoreChannelControls();
            int max = GetMeshCoreChannelMaxScroll();
            if (meshCoreChannelScrollOffset > max) meshCoreChannelScrollOffset = max;
            if (meshCoreChannelScrollOffset < 0) meshCoreChannelScrollOffset = 0;
            meshCoreChannelsPanel.Invalidate();
        }

        private void LayoutMeshCoreChannelControls()
        {
            int width = meshCoreChannelsPanel.ClientSize.Width;
            if (width <= 0) return;
            int margin = 8;
            int buttonWidth = smallDisplayProfile ? 62 : 76;
            int inputWidth = width - margin * 3 - buttonWidth;
            if (inputWidth < 88) inputWidth = 88;
            meshCoreChannelInput.Left = margin;
            meshCoreChannelInput.Top = 8;
            meshCoreChannelInput.Width = inputWidth;
            meshCoreChannelAdd.Left = meshCoreChannelInput.Right + margin;
            meshCoreChannelAdd.Top = 6;
            meshCoreChannelAdd.Width = buttonWidth;
            meshCoreChannelAdd.Height = 28;
            meshCoreChannelUse.Left = margin;
            meshCoreChannelUse.Top = 42;
            meshCoreChannelUse.Width = buttonWidth;
            meshCoreChannelUse.Height = 28;
            meshCoreChannelDelete.Left = meshCoreChannelUse.Right + margin;
            meshCoreChannelDelete.Top = 42;
            meshCoreChannelDelete.Width = buttonWidth;
            meshCoreChannelDelete.Height = 28;
            channelRefresh.Left=meshCoreChannelDelete.Right+margin;channelRefresh.Width=Math.Max(38,Math.Min(buttonWidth,width-channelRefresh.Left-margin));
        }

        private void AddChannelColumn(string text, int width)
        {
            ColumnHeader column = new ColumnHeader();
            column.Text = text;
            column.Width = width;
            channelList.Columns.Add(column);
        }

        private void ConfigureMeshtasticChannelButton(Button button, string text, EventHandler handler)
        {
            button.Text = text;
            button.Height = 28;
            button.Click += handler;
        }

        private void MeshtasticChannelPanelResize(object sender, EventArgs e)
        {
            LayoutMeshtasticChannelPanel();
        }

        private void LayoutMeshtasticChannelPanel()
        {
            int width = channelPanel.ClientSize.Width;
            int height = channelPanel.ClientSize.Height;
            if (width <= 0 || height <= 0) return;
            int margin = 3;
            int buttonWidth = Math.Max(32, (width - margin * 5) / 4);
            meshtasticChannelActions.Bounds = new Rectangle(0, 0, width, 34);
            meshtasticChannelAddButton.Bounds = new Rectangle(margin, 2, buttonWidth, 28);
            meshtasticChannelEditButton.Bounds = new Rectangle(margin * 2 + buttonWidth, 2, buttonWidth, 28);
            meshtasticChannelDeleteButton.Bounds = new Rectangle(margin * 3 + buttonWidth * 2, 2, buttonWidth, 28);
            meshtasticChannelSyncButton.Bounds = new Rectangle(margin * 4 + buttonWidth * 3, 2,
                Math.Max(24, width - (margin * 4 + buttonWidth * 3) - margin), 28);
            channelDetails.Bounds = new Rectangle(0, Math.Max(34, height - 104), width, Math.Min(104, Math.Max(48, height - 34)));
            channelList.Bounds = new Rectangle(0, 34, width, Math.Max(20, channelDetails.Top - 34));
            UpdateMeshtasticChannelActions();
        }

        private int FindFreeMeshtasticSecondarySlot()
        {
            int i;
            for (i = 1; i < 8; i++)
            {
                ChannelInfo channel = channelInfosByIndex[i] as ChannelInfo;
                if (channel == null || channel.Role == 0) return i;
            }
            return -1;
        }

        private ChannelInfo GetSelectedMeshtasticChannel()
        {
            if (channelList.SelectedIndices.Count == 0) return null;
            return channelList.Items[channelList.SelectedIndices[0]].Tag as ChannelInfo;
        }

        private void UpdateMeshtasticChannelActions()
        {
            bool connected = activeProtocol == ProtocolMeshtastic && meshtasticConfigurationLoaded && radio.Status == "Connected";
            ChannelInfo selected = GetSelectedMeshtasticChannel();
            meshtasticChannelAddButton.Enabled = connected && FindFreeMeshtasticSecondarySlot() >= 1;
            meshtasticChannelEditButton.Enabled = connected && selected != null && (selected.Role == 1 || selected.Role == 2) && selected.HasPskLength;
            meshtasticChannelDeleteButton.Enabled = connected && selected != null && selected.Role == 2;
            meshtasticChannelSyncButton.Enabled = activeProtocol == ProtocolMeshtastic && radio.Status == "Connected";
        }

        private void MeshtasticChannelAddClick(object sender, EventArgs e)
        {
            int index = FindFreeMeshtasticSecondarySlot();
            if (index < 1) { MessageBox.Show("No free secondary channel slot is available.", "Meshtastic channels"); return; }
            MeshtasticChannelEditorDialog dialog = null;
            try
            {
                dialog = new MeshtasticChannelEditorDialog(null, "");
                using (dialog)
                {
                    if (ShowAlignedDialog(dialog) != DialogResult.OK) return;
                    DialogResult confirm = MessageBox.Show("Add this as secondary channel slot " + index.ToString() + "? Every participating node needs the same PSK.",
                        "Meshtastic channels", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (confirm != DialogResult.Yes) return;
                    byte[] key = dialog.ChannelPsk;
                    try { radio.AddMeshtasticChannel(index, dialog.ChannelName, key); }
                    finally { if (key != null) Array.Clear(key, 0, key.Length); }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Meshtastic channels"); }
        }

        private void MeshtasticChannelEditClick(object sender, EventArgs e)
        {
            ChannelInfo channel = GetSelectedMeshtasticChannel();
            if (channel == null || (channel.Role != 1 && channel.Role != 2)) return;
            try
            {
                using (MeshtasticChannelEditorDialog dialog = new MeshtasticChannelEditorDialog(channel, channel.Name))
                {
                    if (ShowAlignedDialog(dialog) != DialogResult.OK) return;
                    string warning = channel.Role == 1
                        ? "Editing PRIMARY affects which encrypted channel this radio uses. Confirm all users will receive the same PSK before continuing. Save changes?"
                        : "Save this channel's name and PSK on the node? Every participating node needs the same PSK.";
                    if (MessageBox.Show(warning, "Meshtastic channels", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                    byte[] key = dialog.ChannelPsk;
                    try { radio.UpdateMeshtasticChannel(channel.Index, dialog.ChannelName, key); }
                    finally { if (key != null) Array.Clear(key, 0, key.Length); }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Meshtastic channels"); }
        }

        private void MeshtasticChannelDeleteClick(object sender, EventArgs e)
        {
            ChannelInfo channel = GetSelectedMeshtasticChannel();
            if (channel == null || channel.Role != 2) return;
            string name = channel.Name == null || channel.Name.Length == 0 ? "slot " + channel.Index.ToString() : channel.Name;
            if (MessageBox.Show("Remove secondary channel " + name + " from this node?", "Meshtastic channels",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try { radio.DeleteMeshtasticChannel(channel.Index); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Meshtastic channels"); }
        }

        private void MeshtasticChannelSyncClick(object sender, EventArgs e)
        {
            try { radio.RequestConfig(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Meshtastic channels"); }
        }

        private void BuildMapPanel()
        {
            mapPanel.BackColor = Color.White;
            mapPanel.Paint += new PaintEventHandler(MapPanelPaint);
            mapPanel.MouseDown += new MouseEventHandler(MapPanelMouseDown);
            mapPanel.MouseMove += new MouseEventHandler(MapPanelMouseMove);
            mapPanel.MouseUp += new MouseEventHandler(MapPanelMouseUp);
            mapLongPressTimer.Interval = 550;
            mapLongPressTimer.Tick += new EventHandler(MapLongPressTimerTick);

            Button zoomIn = new Button();
            zoomIn.Left = 4; zoomIn.Top = 4; zoomIn.Width = 34; zoomIn.Height = 30; zoomIn.Text = "+";
            zoomIn.Click += new EventHandler(MapZoomInClick);
            mapPanel.Controls.Add(zoomIn);

            Button zoomOut = new Button();
            zoomOut.Left = 42; zoomOut.Top = 4; zoomOut.Width = 34; zoomOut.Height = 30; zoomOut.Text = "-";
            zoomOut.Click += new EventHandler(MapZoomOutClick);
            mapPanel.Controls.Add(zoomOut);

            Button locate = new Button();
            locate.Left = 80; locate.Top = 4; locate.Width = 48; locate.Height = 30; locate.Text = "LOC";
            locate.Click += new EventHandler(MapLocateClick);
            mapPanel.Controls.Add(locate);

            Button legend = new Button();
            legend.Left = 132; legend.Top = 4; legend.Width = 42; legend.Height = 30; legend.Text = "LEG";
            legend.Click += new EventHandler(MapLegendClick);
            mapPanel.Controls.Add(legend);
        }

        private void AddNodeColumn(string text, int width)
        {
            ColumnHeader column = new ColumnHeader();
            column.Text = text;
            column.Width = width;
            nodes.Columns.Add(column);
        }

        private void NodesCanvasPaint(object sender, PaintEventArgs e)
        {
            Rectangle rect = nodesCanvas.ClientRectangle;
            if(rect.Width<=0 || rect.Height<=0)return;
            if(nodesCanvasBuffer==null || nodesCanvasBuffer.Width!=rect.Width || nodesCanvasBuffer.Height!=rect.Height){if(nodesCanvasBuffer!=null)nodesCanvasBuffer.Dispose();nodesCanvasBuffer=new Bitmap(rect.Width,rect.Height);}
            using(Graphics graphics=Graphics.FromImage(nodesCanvasBuffer))RenderNodesCanvas(graphics,rect);
            e.Graphics.DrawImage(nodesCanvasBuffer,0,0);
        }
        private void RenderNodesCanvas(Graphics g,Rectangle rect)
        {
            g.Clear(uiBg);

            if (IsNodeDetailPageOpen())
            {
                DrawMeshCoreContactDetailPage(g, rect);
                return;
            }

            Brush titleBrush = new SolidBrush(uiText);
            Brush mutedBrush = new SolidBrush(uiMuted);
            Brush blueBrush = new SolidBrush(uiBlue);
            ArrayList viewRows = GetNodeViewRecords();
            if (activeProtocol != ProtocolMeshCore)
            {
                string listTitle = "NODES (" + viewRows.Count.ToString() + "/" + nodes.Items.Count.ToString() + ")";
                g.DrawString(listTitle, uiFontBold, titleBrush, 8, 6);
            }
            int listWidth = GetNodeDrawWidth(rect);
            int listX = GetNodeDrawLeft(rect);
            int cardHeight = NodeCardHeight;
            int listTop = GetNodeListTop();
            int i;
            int firstVisible = GetFirstVisibleNodeViewIndex(viewRows);
            for (i = firstVisible; i < viewRows.Count; i++)
            {
                NodeRecord record = viewRows[i] as NodeRecord;
                if (record == null || record.Node == null) continue;
                int y = GetNodeViewTop(i) - nodeListScrollOffset;
                if (y > rect.Height) break;
                if (y + cardHeight >= 0) DrawNodeCard(g, record, i, listX, y, listWidth, cardHeight);
                y += cardHeight;
                int expandedHeight = GetNodeInlineDetailHeight(record);
                if (expandedHeight > 0)
                {
                    if (y + expandedHeight >= 0) DrawExpandedNode(g, record, listX, y, listWidth, expandedHeight);
                    y += expandedHeight;
                }
                y += NodeCardGap;
            }

            if (viewRows.Count == 0)
            {
                int emptyTop = GetNodeListTop() + 6;
                g.DrawRectangle(new Pen(uiBorder), 8, emptyTop, rect.Width - 16, 58);
                g.DrawString(activeProtocol == ProtocolMeshCore ? "No contacts match filter." : "No nodes match filter.", uiFontBold, mutedBrush, 18, emptyTop + 10);
                g.DrawString(activeProtocol == ProtocolMeshCore ? "Use Refresh/Demo/import." : "Use Demo or connect radio.", uiFont, blueBrush, 18, emptyTop + 30);
            }

            DrawNodeToolbar(g, rect);
            DrawNodeScrollBar(g, rect);
        }

        private bool IsNodeDetailPageOpen()
        {
            return expandedNodeRecord != null && expandedNodeRecord.Node != null;
        }

        private int GetNodeInlineDetailHeight(NodeRecord record)
        {
            return 0;
        }

        private void DrawNodeToolbar(Graphics g, Rectangle rect)
        {
            nodeToolbarMyRect=Rectangle.Empty;
            nodeToolbarRefreshRect = Rectangle.Empty;
            nodeToolbarSortRect = Rectangle.Empty;
            nodeToolbarFilterRect = Rectangle.Empty;
            nodeToolbarCountRect = Rectangle.Empty;
            nodeToolbarPrevRect = Rectangle.Empty;
            nodeToolbarNextRect = Rectangle.Empty;
            int y = activeProtocol == ProtocolMeshCore ? 6 : (smallDisplayProfile ? 23 : 24);
            int toolbarBandTop = activeProtocol == ProtocolMeshCore ? 0 : Math.Max(0, y - 3);
            int toolbarBandHeight = Math.Max(0, GetNodeListTop() - toolbarBandTop);
            if (toolbarBandHeight > 0)
            {
                g.FillRectangle(new SolidBrush(uiBg), 0, toolbarBandTop, rect.Width, toolbarBandHeight);
            }
            int gap = smallDisplayProfile ? 3 : 4;
            int x = 8;
            int available = Math.Max(120, rect.Width - 16);
            int refreshW = smallDisplayProfile ? 48 : 54;
            int sortW = smallDisplayProfile ? 62 : 66;
            bool showPageButtons = activeProtocol == ProtocolMeshCore && available >= 300;
            int countW = activeProtocol == ProtocolMeshCore ? (smallDisplayProfile ? 36 : 42) : 0;
            int pageW = showPageButtons ? 22 : 0;
            int filterW = Math.Max(48, available - refreshW - sortW - countW - pageW * 2 - gap * (activeProtocol == ProtocolMeshCore ? (showPageButtons ? 5 : 3) : 2));
            nodeToolbarRefreshRect = new Rectangle(x, y, refreshW, smallDisplayProfile ? 20 : 22);
            DrawSmallToolbarButton(g, x, y, refreshW, "Refresh");
            x += refreshW + gap;
            nodeToolbarSortRect = new Rectangle(x, y, sortW, smallDisplayProfile ? 20 : 22);
            DrawSmallToolbarButton(g, x, y, sortW, "Sort " + GetNodeSortText());
            x += sortW + gap;
            nodeToolbarFilterRect = new Rectangle(x, y, filterW, smallDisplayProfile ? 20 : 22);
            DrawSmallToolbarButton(g, x, y, filterW, "Filter " + GetNodeFilterText());
            x += filterW + gap;
            if (activeProtocol == ProtocolMeshCore)
            {
                string countText = GetNodeViewRecords().Count.ToString();
                nodeToolbarCountRect = new Rectangle(x, y, countW, smallDisplayProfile ? 20 : 22);
                DrawSmallToolbarButton(g, x, y, countW, countText);
                x += countW + gap;
                if (showPageButtons)
                {
                    nodeToolbarPrevRect = new Rectangle(x, y, pageW, smallDisplayProfile ? 20 : 22);
                    DrawSmallToolbarButton(g, x, y, pageW, "<");
                    x += pageW + gap;
                    nodeToolbarNextRect = new Rectangle(x, y, pageW, smallDisplayProfile ? 20 : 22);
                    DrawSmallToolbarButton(g, x, y, pageW, ">");
                }
            }
            nodeToolbarMyRect=new Rectangle(8,GetNodeListTop()-26,Math.Max(80,rect.Width-16),smallDisplayProfile?20:22);
            DrawSmallToolbarButton(g,nodeToolbarMyRect.X,nodeToolbarMyRect.Y,nodeToolbarMyRect.Width,activeProtocol==ProtocolMeshCore?"My detail / advert":"My detail / telemetry");
        }

        private static void DrawCenteredCellText(Graphics g, string text, Font font, Color color, Rectangle bounds)
        {
            DrawCellText(g, UiLanguage.Text(text), font, color, bounds, StringAlignment.Center);
        }

        private static void DrawCellText(Graphics g, string text, Font font, Color color, Rectangle bounds, StringAlignment alignment)
        {
            using (Brush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = alignment;
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(text, font, brush, new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), format);
            }
        }

        private void DrawSmallToolbarButton(Graphics g, int x, int y, int w, string text)
        {
            Color bg = IsLightTheme() ? Color.White : uiPanel;
            int h = smallDisplayProfile ? 20 : 22;
            g.FillRectangle(new SolidBrush(bg), x, y, w, h);
            g.DrawRectangle(new Pen(uiBorder), x, y, w, h);
            DrawCenteredCellText(g, Shorten(text, w < 60 ? 7 : w < 140 ? 11 : 30), uiFont, uiText, new Rectangle(x, y, w, h));
        }

        private string GetNodeSortText()
        {
            if (nodeSortMode == 1) return "Seen";
            if (nodeSortMode == 2) return "Msg";
            return "A-Z";
        }

        private string GetNodeFilterText()
        {
            if (nodeFilterMode == 1) return "Fav";
            if (nodeFilterMode == 2) return "User";
            if (nodeFilterMode == 3) return "Rep";
            if (nodeFilterMode == 4) return "Room";
            if (nodeFilterMode == 5) return "Sens";
            return "All";
        }

        private ArrayList GetNodeViewRecords()
        {
            EnsureNodeViewCache();
            return nodeViewCache;
        }

        private void MarkNodeViewDirty()
        {
            nodeViewCacheDirty = true;
        }

        private int GetNodeListTop()
        {
            if (activeProtocol == ProtocolMeshCore) return (smallDisplayProfile ? 34 : 36)+28;
            return NodeListTop+28;
        }

        private void EnsureNodeViewCache()
        {
            if (!nodeViewCacheDirty) return;
            nodeViewCache.Clear();
            int i;
            for (i = 0; i < nodes.Items.Count; i++)
            {
                NodeRecord record = nodes.Items[i].Tag as NodeRecord;
                if (record == null || record.Node == null) continue;
                if (!ShouldShowNodeRecord(record)) continue;
                nodeViewCache.Add(record);
            }
            SortNodeViewRecords(nodeViewCache);
            RebuildNodeViewLayoutCache();
            nodeViewCacheDirty = false;
        }

        private void RebuildNodeViewLayoutCache()
        {
            nodeViewTopCache = new int[nodeViewCache.Count];
            int y = GetNodeListTop();
            int i;
            for (i = 0; i < nodeViewCache.Count; i++)
            {
                nodeViewTopCache[i] = y;
                NodeRecord record = nodeViewCache[i] as NodeRecord;
                y += NodeCardHeight + GetNodeInlineDetailHeight(record) + NodeCardGap;
            }
            nodeViewContentHeightCache = y + 4;
            int max = nodeViewContentHeightCache - nodesCanvas.Height;
            if (max < 0) max = 0;
            if (nodeListScrollOffset > max) nodeListScrollOffset = max;
            if (nodeListScrollOffset < 0) nodeListScrollOffset = 0;
        }

        private int GetNodeViewTop(int index)
        {
            EnsureNodeViewCache();
            if (index < 0 || index >= nodeViewTopCache.Length) return GetNodeListTop();
            return nodeViewTopCache[index];
        }

        private int GetFirstVisibleNodeViewIndex(ArrayList viewRows)
        {
            EnsureNodeViewCache();
            if (viewRows == null || viewRows.Count == 0) return 0;
            int viewportTop = nodeListScrollOffset + GetNodeListTop();
            int i;
            for (i = 0; i < viewRows.Count; i++)
            {
                NodeRecord record = viewRows[i] as NodeRecord;
                int height = NodeCardHeight + GetNodeInlineDetailHeight(record);
                int top = GetNodeViewTop(i);
                if (top + height >= viewportTop) return i;
            }
            return viewRows.Count;
        }

        private bool ShouldShowNodeRecord(NodeRecord record)
        {
            if (record == null) return false;
            if (nodeFilterMode == 0) return true;
            if (nodeFilterMode == 1) return record.Favorite;
            string kind = GetNodeEntityKind(record);
            if (nodeFilterMode == 2) return kind == "User";
            if (nodeFilterMode == 3) return kind == "Repeater";
            if (nodeFilterMode == 4) return kind == "Room server";
            if (nodeFilterMode == 5) return kind == "Sensor";
            return true;
        }

        private void SortNodeViewRecords(ArrayList records)
        {
            int i;
            int j;
            for (i = 0; i < records.Count; i++)
            {
                for (j = i + 1; j < records.Count; j++)
                {
                    NodeRecord left = records[i] as NodeRecord;
                    NodeRecord right = records[j] as NodeRecord;
                    if (CompareNodeRecords(left, right) > 0)
                    {
                        object temp = records[i];
                        records[i] = records[j];
                        records[j] = temp;
                    }
                }
            }
        }

        private int CompareNodeRecords(NodeRecord left, NodeRecord right)
        {
            if (left == null || left.Node == null) return 1;
            if (right == null || right.Node == null) return -1;
            bool leftLocal = localNodeInfo != null && left.Node.Number == localNodeInfo.Number;
            bool rightLocal = localNodeInfo != null && right.Node.Number == localNodeInfo.Number;
            if (leftLocal != rightLocal) return leftLocal ? -1 : 1;
            if (left.Favorite != right.Favorite) return left.Favorite ? -1 : 1;
            if (nodeSortMode == 1)
            {
                int cmpSeen = CompareDateDesc(left.LastSeen, right.LastSeen);
                if (cmpSeen != 0) return cmpSeen;
            }
            else if (nodeSortMode == 2)
            {
                int cmpMsg = CompareDateDesc(left.LastMessageAt, right.LastMessageAt);
                if (cmpMsg != 0) return cmpMsg;
                int cmpSeen2 = CompareDateDesc(left.LastSeen, right.LastSeen);
                if (cmpSeen2 != 0) return cmpSeen2;
            }
            string a = left.Node.DisplayName == null ? "" : left.Node.DisplayName;
            string b = right.Node.DisplayName == null ? "" : right.Node.DisplayName;
            return string.Compare(a, b, true);
        }

        private static int CompareDateDesc(DateTime left, DateTime right)
        {
            if (left == right) return 0;
            if (left == DateTime.MinValue) return 1;
            if (right == DateTime.MinValue) return -1;
            return left > right ? -1 : 1;
        }

        private void DrawNodeScrollBar(Graphics g, Rectangle rect)
        {
            int contentHeight = GetNodeListContentHeight();
            if (contentHeight <= rect.Height) return;
            int barX = rect.Width - 8;
            int trackTop = GetNodeListTop();
            int trackHeight = rect.Height - trackTop - 4;
            if (trackHeight < 20) return;
            g.DrawRectangle(new Pen(uiBorder), barX, trackTop, 5, trackHeight);
            int thumbHeight = (rect.Height * trackHeight) / contentHeight;
            if (thumbHeight < 18) thumbHeight = 18;
            if (thumbHeight > trackHeight) thumbHeight = trackHeight;
            int maxScroll = GetNodeMaxScroll();
            int thumbTop = trackTop;
            if (maxScroll > 0) thumbTop += (nodeListScrollOffset * (trackHeight - thumbHeight)) / maxScroll;
            g.FillRectangle(new SolidBrush(uiBlue), barX + 1, thumbTop + 1, 4, thumbHeight - 2);
        }

        private int GetNodeListContentHeight()
        {
            EnsureNodeViewCache();
            return nodeViewContentHeightCache;
        }

        private int GetNodeMaxScroll()
        {
            int max = GetNodeListContentHeight() - nodesCanvas.Height;
            return max < 0 ? 0 : max;
        }

        private void ScrollNodesBy(int delta)
        {
            nodeListScrollOffset += delta;
            int max = GetNodeMaxScroll();
            if (nodeListScrollOffset < 0) nodeListScrollOffset = 0;
            if (nodeListScrollOffset > max) nodeListScrollOffset = max;
            LogRamTelemetryPeriodic("contacts scroll");
            nodesCanvas.Invalidate();
        }

        private int GetNodeDrawWidth(Rectangle rect)
        {
            int width = rect.Width - 14;
            if (width > 520) width = 520;
            if (width < 210) width = rect.Width - 10;
            return width;
        }

        private int GetNodeDrawLeft(Rectangle rect)
        {
            int width = GetNodeDrawWidth(rect);
            int left = (rect.Width - width) / 2;
            if (left < 4) left = 4;
            return left;
        }

        private void DrawNodeCard(Graphics g, NodeRecord record, int index, int x, int y, int width, int height)
        {
            NodeInfo node = record.Node;
            bool selected = selectedNodeRecord == record;
            bool expanded = expandedNodeRecord == record;
            Rectangle card = new Rectangle(x, y, width, height);
            Color cardBg = IsLightTheme() ? Color.White : uiPanel;
            Color selectedBg = IsLightTheme() ? Color.FromArgb(244, 249, 255) : Color.FromArgb(18, 39, 62);
            Brush bg = new SolidBrush(selected || expanded ? selectedBg : cardBg);
            Pen border = new Pen(expanded ? uiBlue : (selected ? uiBlue : uiBorder));
            g.FillRectangle(bg, card);
            g.DrawRectangle(border, card);

            if (activeProtocol == ProtocolMeshCore)
            {
                bool compactMesh = smallDisplayProfile || width < 330;
                int avatarSize = compactMesh ? 23 : 26;
                int avatarY = y + (height - avatarSize) / 2;
                DrawMeshCoreContactAvatar(g, record, x + 8, avatarY, avatarSize);
                int nameX = x + avatarSize + 18;
                int arrowX = x + width - 28;
                int nameChars = compactMesh ? 18 : 28;
                Font nameFont = compactMesh ? uiFontBold : uiLargeFont;
                string displayName = ShortenPictogramText(node.DisplayName, nameChars);
                int titleY = compactMesh ? y + 8 : y + 7;
                string pathText = FormatMeshCorePathCompact(GetPathText(node));
                string kindText = FormatMeshCoreKindCompact(GetNodeEntityKind(record));
                string ageText = FormatRecordAgeCompact(record);
                string meta = ageText + " - " + pathText + " - " + kindText;
                int maxNameWidth = Math.Max(64, arrowX - nameX - (compactMesh ? 100 : 138));
                while (displayName.Length > 4 && MeasureTextWidth(g, ReplaceKnownPictogramChars(displayName), nameFont) > maxNameWidth)
                    displayName = ShortenPictogramText(displayName, displayName.Length - 1);
                DrawPictogramTextLine(g, displayName, nameX, titleY, uiText, nameFont);
                int nameW = MeasureTextWidth(g, ReplaceKnownPictogramChars(displayName), nameFont);
                int metaX = nameX + nameW + 5;
                int metaWidth = Math.Max(0, arrowX - metaX - 16);
                Color routeColor = pathText.ToLower().IndexOf("unknown") >= 0 || pathText == "path ?" ? uiYellow : uiGreen;
                if (metaWidth > 24)
                    g.DrawString(FitContactText(g, meta, uiFontBold, metaWidth), uiFontBold, new SolidBrush(routeColor), metaX, compactMesh ? y + 11 : y + 12);
                else
                    g.DrawString(FitContactText(g, ageText + " - " + pathText, uiFontBold, arrowX - nameX - 16), uiFontBold, new SolidBrush(routeColor), nameX, y + 24);
                bool hasUnread = record.ContactRow != null && record.ContactRow.UnreadCount > 0;
                string unread = hasUnread ? (record.ContactRow.UnreadCount > 99 ? "99+" : record.ContactRow.UnreadCount.ToString()) : "";
                int badgeWidth = hasUnread ? Math.Max(20, MeasureTextWidth(g, unread, uiFontBold) + 10) : 0;
                int badgeLeft = arrowX - 18 - badgeWidth;
                string idText = FitContactText(g, GetEntityIdText(node), uiFont, (hasUnread ? badgeLeft - 5 : arrowX - 16) - nameX);
                g.DrawString(idText, uiFont, new SolidBrush(uiMuted), nameX, y + 35);
                if (hasUnread)
                {
                    int badgeHeight = Math.Max(20, (int)Math.Ceiling(g.MeasureString(unread, uiFontBold).Height) + 4);
                    using (Brush fill = new SolidBrush(uiRed)) g.FillEllipse(fill, badgeLeft, y + 33, badgeWidth, badgeHeight);
                    DrawCenteredCellText(g, unread, uiFontBold, Color.White, new Rectangle(badgeLeft, y + 33, badgeWidth, badgeHeight));
                }
                g.DrawLine(new Pen(uiBorder), arrowX - 12, y + 8, arrowX - 12, y + height - 8);
                DrawChevron(g, arrowX, y + 20, false, uiText);
                return;
            }

            DrawNodeKindBadge(g, record, x + 8, y + 11);
            bool compact = smallDisplayProfile || width < 330;
            int nameMax = smallDisplayProfile ? 11 : (compact ? 14 : 18);
            Font nodeNameFont = smallDisplayProfile ? uiFontBold : (compact ? uiFontBold : uiLargeFont);
            int heardX = smallDisplayProfile ? x + Math.Max(104, width - 148) : (compact ? x + Math.Max(108, width - 165) : x + Math.Max(190, width - 230));
            DrawPictogramTextLine(g, ShortenPictogramText(node.DisplayName, nameMax), x + 34, compact ? y + 9 : y + 7, uiText, nodeNameFont);
            g.DrawString(Shorten(node.NumberText, 10), uiFont, new SolidBrush(uiMuted), x + 35, y + 33);
            string heard = FormatRecordAge(record);
            string statusText = activeProtocol == ProtocolMeshCore ? GetMeshCoreContactStatusText(node) : "GPS " + (node.HasPosition ? "OK" : "-");
            string heardLine = heard + " - " + statusText;
            if (smallDisplayProfile) heardLine = Shorten(heardLine, 17);
            g.DrawString(heardLine, uiFontBold, new SolidBrush(node.HasPosition || activeProtocol == ProtocolMeshCore ? uiGreen : uiMuted), heardX, y + 14);

            string rssi = record.HasBestRssi ? record.BestRssi.ToString() + " dBm" : "-";
            int metricY = y + 36;
            int metricsLeft = smallDisplayProfile ? x + Math.Max(92, width - 190) : (compact ? x + Math.Max(84, width - 210) : x + Math.Max(250, width - 260));
            int metricsRight = x + width - 28;
            int metricsWidth = Math.Max(120, metricsRight - metricsLeft);
            int slot = Math.Max(38, metricsWidth / 3);
            DrawNodeMetricCompact(g, metricsLeft, metricY, slot, "RSSI", rssi, record.HasBestRssi ? SignalColor(record.BestRssi) : uiMuted);
            DrawNodeMetricCompact(g, metricsLeft + slot, metricY, slot, "SNR", node.SignalText, node.HasSnr ? SnrColor(node.Snr) : uiMuted);
            DrawNodeMetricCompact(g, metricsLeft + slot * 2, metricY, metricsWidth - slot * 2, "BAT", GetBatteryText(node), BatteryColor(node));
            DrawChevron(g, x + width - 22, y + 18, expanded, expanded ? uiBlue : uiText);
        }

        private void DrawMeshCoreContactAvatar(Graphics g, NodeRecord record, int x, int y, int size)
        {
            string kind = GetNodeEntityKind(record);
            Color color = uiGreen;
            if (kind == "Repeater") color = uiYellow;
            else if (kind == "Room server") color = Color.FromArgb(160, 90, 220);
            else if (kind == "Sensor") color = Color.FromArgb(0, 190, 170);
            if (record != null && record.LastSeen != DateTime.MinValue && GetDisplayNow().Subtract(record.LastSeen).TotalMinutes > 30)
                color = Color.Gray;
            Brush fill = new SolidBrush(color);
            g.FillEllipse(fill, x, y, size, size);
            g.DrawEllipse(new Pen(IsLightTheme() ? uiBorder : Color.Black), x, y, size, size);
            string initial = GetContactInitial(record);
            Font font = size < 25 ? uiFontBold : uiLargeFont;
            DrawCenteredCellText(g, initial, font, color == uiBlue ? uiAccentText : Color.White, new Rectangle(x, y, size, size));
            if (record != null && record.Favorite)
                DrawFavoriteMarker(g, x + size - 9, y - 4);
        }

        private string GetContactInitial(NodeRecord record)
        {
            string name = record == null || record.Node == null ? "" : record.Node.DisplayName;
            name = ReplaceKnownPictogramChars(name == null ? "" : name).Trim();
            if (name.Length == 0) return "?";
            int i;
            for (i = 0; i < name.Length; i++)
            {
                char ch = name[i];
                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9'))
                    return ch.ToString().ToUpper();
            }
            return "?";
        }

        private void DrawNodeKindBadge(Graphics g, NodeRecord record, int x, int y)
        {
            string kind = GetNodeEntityKind(record);
            Color color = Color.FromArgb(104, 132, 146);
            if (kind == "Repeater") color = uiYellow;
            else if (kind == "Room server") color = Color.FromArgb(120, 100, 190);
            else if (kind == "Sensor") color = Color.FromArgb(70, 160, 120);
            string iconKey = GetPictogramKeyForKind(kind);
            Image icon = GetPictogram(iconKey);
            if (icon != null)
                g.DrawImage(icon, new Rectangle(x, y, 22, 22), new Rectangle(0, 0, icon.Width, icon.Height), GraphicsUnit.Pixel);
            else
            {
            g.FillEllipse(new SolidBrush(color), x, y, 22, 22);
            g.DrawEllipse(new Pen(IsLightTheme() ? uiBorder : Color.White), x, y, 22, 22);
            DrawNodeKindGlyph(g, kind, x, y, Color.White);
            }
            if (record != null && record.Favorite)
                DrawFavoriteMarker(g, x + 14, y - 4);
        }

        private static string GetPictogramKeyForKind(string kind)
        {
            if (kind == "Repeater") return "repeater";
            if (kind == "Room server") return "room";
            if (kind == "Sensor") return "sensor";
            return "user";
        }

        private void DrawNodeKindGlyph(Graphics g, string kind, int x, int y, Color color)
        {
            Pen pen = new Pen(color);
            Brush brush = new SolidBrush(color);
            if (kind == "Repeater")
            {
                g.FillEllipse(brush, x + 9, y + 9, 4, 4);
                g.DrawLine(pen, x + 7, y + 8, x + 5, y + 5);
                g.DrawLine(pen, x + 15, y + 8, x + 17, y + 5);
                g.DrawLine(pen, x + 5, y + 14, x + 2, y + 17);
                g.DrawLine(pen, x + 17, y + 14, x + 20, y + 17);
                return;
            }
            if (kind == "Room server")
            {
                g.DrawRectangle(pen, x + 5, y + 5, 12, 9);
                g.DrawLine(pen, x + 8, y + 17, x + 14, y + 17);
                g.DrawLine(pen, x + 11, y + 14, x + 11, y + 17);
                return;
            }
            if (kind == "Sensor")
            {
                g.DrawLine(pen, x + 11, y + 5, x + 11, y + 14);
                g.FillEllipse(brush, x + 8, y + 13, 7, 7);
                g.DrawEllipse(pen, x + 8, y + 4, 6, 12);
                return;
            }
            g.FillEllipse(brush, x + 8, y + 5, 7, 7);
            g.FillEllipse(brush, x + 5, y + 13, 13, 6);
        }

        private void DrawFavoriteStar(Graphics g, int x, int y)
        {
            Pen pen = new Pen(uiYellow);
            g.DrawLine(pen, x + 4, y, x + 5, y + 8);
            g.DrawLine(pen, x, y + 3, x + 9, y + 3);
            g.DrawLine(pen, x + 1, y + 8, x + 8, y + 1);
            g.DrawLine(pen, x + 1, y + 1, x + 8, y + 8);
        }

        private void DrawFavoriteMarker(Graphics g, int x, int y)
        {
            Image star = GetPictogram("star");
            if (star != null)
            {
                g.DrawImage(star, new Rectangle(x, y, 12, 12), new Rectangle(0, 0, star.Width, star.Height), GraphicsUnit.Pixel);
                return;
            }
            DrawFavoriteStar(g, x, y);
        }

        private string FormatRecordAge(NodeRecord record)
        {
            if (record == null) return "-";
            DateTime when = record.MeshCoreContact == null ? record.LastSeen : MessageReceptionInfo.LatestHeard(MeshCoreLastAdvertTime(record.MeshCoreContact), record.MeshCoreContact.LastMessageAt, record.MeshCoreContact.LastTelemetryAt);
            if (nodeSortMode == 2 && record.LastMessageAt != DateTime.MinValue) when = record.LastMessageAt;
            if (record.MeshCoreContact != null && when == DateTime.MinValue) return "unknown";
            return FormatRelativeTime(when);
        }

        private static DateTime MeshCoreLastAdvertTime(MeshCoreContactInfo contact)
        {
            if (contact == null || contact.LastAdvert == 0) return DateTime.MinValue;
            return EpochToLocal(contact.LastAdvert);
        }

        private string FormatMeshCoreLastAdvertAge(MeshCoreContactInfo contact)
        {
            DateTime when = MeshCoreLastAdvertTime(contact);
            return when == DateTime.MinValue ? "unknown" : FormatRelativeTime(when);
        }

        private string FormatRecordAgeCompact(NodeRecord record)
        {
            string text = FormatRecordAge(record);
            if (text.EndsWith(" ago")) text = text.Substring(0, text.Length - 4);
            return text;
        }

        private string FormatRelativeTime(DateTime when)
        {
            if (when == DateTime.MinValue) return "-";
            TimeSpan age = GetDisplayNow().Subtract(when);
            if (age.TotalSeconds < -90) return "clock?";
            if (age.TotalSeconds < 90) return "now";
            if (age.TotalMinutes < 60) return ((int)age.TotalMinutes).ToString() + "m ago";
            if (age.TotalHours < 24) return ((int)age.TotalHours).ToString() + "h ago";
            return when.ToString("MM-dd HH:mm");
        }

        private DateTime GetDisplayNow()
        {
            return DateTime.Now;
        }

        private string FormatMeshCorePathCompact(string path)
        {
            if (path == null || path.Length == 0) return "path ?";
            string lower = path.ToLower();
            if (lower.IndexOf("unknown") >= 0) return "path ?";
            if (lower.IndexOf("direct") >= 0) return "direct";
            if (lower.IndexOf("flood") >= 0) return "flood";
            int hops = ExtractFirstPositiveNumber(path);
            if (hops > 0) return hops.ToString() + (hops == 1 ? "hop" : "hops");
            return Shorten(path, 10);
        }

        private static int ExtractFirstPositiveNumber(string text)
        {
            if (text == null) return 0;
            int value = 0;
            bool found = false;
            int i;
            for (i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (ch >= '0' && ch <= '9')
                {
                    found = true;
                    value = value * 10 + (int)(ch - '0');
                    if (value > 99) return value;
                }
                else if (found)
                {
                    return value;
                }
            }
            return found ? value : 0;
        }

        private string FormatMeshCoreKindCompact(string kind)
        {
            if (kind == "Repeater") return "router";
            if (kind == "Room server") return "room";
            if (kind == "Sensor") return "sensor";
            if (kind == null || kind.Length == 0) return "client";
            return kind.ToLower();
        }

        private void DrawExpandedNode(Graphics g, NodeRecord record, int x, int y, int width, int height)
        {
            NodeInfo node = record.Node;
            Rectangle box = new Rectangle(x, y, width, height);
            Color detailBg = IsLightTheme() ? Color.White : (IsFieldAmberTheme() ? uiPanel : Color.FromArgb(10, 21, 32));
            g.FillRectangle(new SolidBrush(detailBg), box);
            g.DrawRectangle(new Pen(uiBlue), box);

            int tabCount = activeProtocol == ProtocolMeshCore ? 2 : 3;
            int tabW = (width - 12) / tabCount;
            DrawInlineTab(g, x + 6, y + 6, tabW, "Info", nodeDetailMode == "Info");
            DrawInlineTab(g, x + 6 + tabW, y + 6, activeProtocol == ProtocolMeshCore ? width - 12 - tabW : tabW, "Msg", nodeDetailMode == "Msg");
            if (activeProtocol != ProtocolMeshCore)
                DrawInlineTab(g, x + 6 + tabW * 2, y + 6, width - 12 - tabW * 2, "Ping", nodeDetailMode == "Ping");
            g.DrawLine(new Pen(uiBorder), x + 6, y + 34, x + width - 8, y + 34);

            if (nodeDetailMode == "Msg")
            {
                bool meshRoom = activeProtocol == ProtocolMeshCore && GetNodeEntityKind(record) == "Room server";
                g.DrawString((meshRoom ? "Room -> " : (activeProtocol == ProtocolMeshCore ? "Contact message -> " : "Direct message -> ")) + Shorten(node.DisplayName, 18), uiFontBold, new SolidBrush(uiText), x + 10, y + 48);
                if (activeProtocol == ProtocolMeshCore)
                {
                    g.DrawString(meshRoom ? "Open Room chat, then Join with server password." : "Open DM, then use CHAT Send.", uiFont, new SolidBrush(uiMuted), x + 10, y + 68);
                    DrawActionButton(g, x + 10, y + 98, 78, "Open DM");
                    DrawActionButton(g, x + 96, y + 98, 78, meshRoom ? "Join" : "Trace");
                    DrawActionButton(g, x + 182, y + 98, 92, "Route");
                    g.DrawString(Shorten(nodePingResult.Text, 42), uiFont, new SolidBrush(uiMuted), x + 10, y + 136);
                }
                else
                {
                    g.DrawString("Open creates/activates private chat room.", uiFont, new SolidBrush(uiMuted), x + 10, y + 68);
                    DrawActionButton(g, x + 10, y + 98, 78, "Open");
                    DrawActionButton(g, x + 96, y + 98, 78, "Test");
                }
                return;
            }
            if (nodeDetailMode == "Ping")
            {
                DrawActionButton(g, x + 10, y + 48, 80, "Ping");
                DrawActionButton(g, x + 98, y + 48, 96, "Traceroute");
                DrawActionButton(g, x + 10, y + 88, 80, "Test msg");
                g.DrawString(Shorten(nodePingResult.Text, 32), uiFont, new SolidBrush(uiMuted), x + 10, y + 128);
                return;
            }

            int rowY = y + 42;
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, activeProtocol == ProtocolMeshCore ? "Contact ID" : "Node ID", ShortenIdentifierMiddle(GetEntityIdText(node), smallDisplayProfile ? 18 : 30), uiBlue); rowY += 20;
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, "Name", node.DisplayName, uiText); rowY += 20;
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, "Role", NodeRoleText(node), uiText); rowY += 20;
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, activeProtocol == ProtocolMeshCore ? "Path" : "Hops", GetPathText(node), uiText); rowY += 20;
            if (record.HasBestRssi) { DrawNodeDetailRow(g, x + 10, rowY, width - 20, "RSSI", record.BestRssi.ToString() + " dBm", SignalColor(record.BestRssi)); rowY += 20; }
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, "SNR", node.SignalText, node.HasSnr ? SnrColor(node.Snr) : uiMuted); rowY += 20;
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, "Battery", GetBatteryText(node) + " " + node.VoltageText, BatteryColor(node)); rowY += 20;
            DrawNodeDetailRow(g, x + 10, rowY, width - 20, "GPS", node.PositionText, node.HasPosition ? uiGreen : uiMuted); rowY += 20;
            if (record.HasBestDistance) { DrawNodeDetailRow(g, x + 10, rowY, width - 20, "Distance", FormatDistance(record.BestDistanceMeters), uiText); rowY += 20; }
            if (activeProtocol != ProtocolMeshCore || HasVisibleTelemetry(record))
            {
                DrawNodeDetailRow(g, x + 10, rowY, width - 20, "Telemetry", TelemetrySummary(record), uiText);
                rowY += 20;
            }
            if (activeProtocol == ProtocolMeshCore)
                DrawMeshCoreContactActions(g, record, x + 10, Math.Min(y + height - 34, rowY + 4), width - 20, -1);
        }

        private void DrawMeshCoreContactDetailPage(Graphics g, Rectangle rect)
        {
            NodeRecord record = expandedNodeRecord;
            if (record == null || record.Node == null) return;

            int x = GetNodeDrawLeft(rect);
            int width = GetNodeDrawWidth(rect);
            int detailTop = GetMeshCoreContactDetailTop();
            int detailWidth = Math.Max(100, width - 18);
            int contentHeight = GetMeshCoreContactDetailContentHeight(record);
            int viewportHeight = Math.Max(1, rect.Height - detailTop - 3);
            int maxScroll = Math.Max(0, contentHeight - viewportHeight);
            if (meshCoreContactDetailScrollOffset > maxScroll) meshCoreContactDetailScrollOffset = maxScroll;

            // Paint just this contact on the canvas. Building a ListView tree
            // while scrolling would ask rather a lot of a small PDA.
            DrawMeshCoreContactDetailRows(g, record, x + 8, detailTop - meshCoreContactDetailScrollOffset, detailWidth - 16);

            // Repaint the fixed header after the scrollable rows so a long contact
            // cannot paint over it on QVGA.
            g.FillRectangle(new SolidBrush(uiBg), x, 0, width, detailTop);
            DrawMeshCoreContactDetailHeader(g, record, x, width);
            DrawMeshCoreContactDetailScrollBar(g, rect, detailTop, contentHeight, viewportHeight, maxScroll);
        }

        private int GetMeshCoreContactHeaderHeight()
        {
            return smallDisplayProfile ? 72 : 84;
        }

        private int GetMeshCoreContactDetailTop()
        {
            return 4 + 32 + GetMeshCoreContactHeaderHeight() + 8 + 40;
        }

        private int GetMeshCoreContactDetailContentHeight(NodeRecord record)
        {
            if (record == null || record.Node == null) return 0;
            NodeInfo node = record.Node;
            int rows = 5; // Name, ID, role/type, last seen/advert and hops/route.
            if(activeProtocol==ProtocolMeshCore && IsOwnCleanupNode(node))rows+=3;
            if (node.HasPosition) rows++;
            if (record.HasBestDistance) rows++;
            if (record.HasBestRssi) rows++;
            if (node.HasSnr) rows++;
            if (node.HasBatteryLevel || node.HasVoltage) rows++;
            if (HasVisibleTelemetry(record)) rows++;
            return rows * 20 + 2;
        }

        private void DrawMeshCoreContactDetailHeader(Graphics g, NodeRecord record, int x, int width)
        {
            NodeInfo node = record.Node;
            MeshCoreContactInfo contact = record.MeshCoreContact;
            Brush titleBrush = new SolidBrush(uiText);
            Brush mutedBrush = new SolidBrush(uiMuted);
            int y = 4;

            g.DrawString("<", uiLargeFont, titleBrush, x + 6, y + 3);
            g.DrawString(activeProtocol == ProtocolMeshCore ? "Contact" : "Node", uiFontBold, titleBrush, x + 30, y + 9);
            g.DrawString(smallDisplayProfile ? "Back: close" : "Back/Esc: close", uiFont, mutedBrush, x + width - (smallDisplayProfile ? 82 : 104), y + 10);
            y += 32;

            int headerH = GetMeshCoreContactHeaderHeight();
            Rectangle header = new Rectangle(x, y, width, headerH);
            g.FillRectangle(new SolidBrush(IsLightTheme() ? Color.White : uiPanel), header);
            g.DrawRectangle(new Pen(uiBorder), header);
            int avatarSize = smallDisplayProfile ? 38 : 46;
            DrawMeshCoreContactAvatar(g, record, x + 10, y + 12, avatarSize);
            int textX = x + avatarSize + 22;
            int textWidth = Math.Max(18, x + width - 6 - textX);
            string displayName = ShortenPictogramText(node.DisplayName, smallDisplayProfile ? 19 : 28);
            DrawPictogramTextLine(g, FitTextToWidth(g, displayName, uiLargeFont, textWidth), textX, y + 10, uiText, uiLargeFont);
            string entityId = ShortenIdentifierMiddle(GetEntityIdText(node), smallDisplayProfile ? 18 : 26);
            g.DrawString(FitTextToWidth(g, entityId, uiFont, textWidth), uiFont, mutedBrush, textX, y + 34);
            string path = activeProtocol == ProtocolMeshCore
                ? FormatRecordAge(record) + " - " + GetPathText(node)
                : "Seen " + FormatRecordAge(record) + " - Hops " + GetPathText(node);
            path = Shorten(path, smallDisplayProfile ? 22 : 34);
            g.DrawString(FitTextToWidth(g, path, uiFontBold, textWidth), uiFontBold, new SolidBrush(path.ToLower().IndexOf("unknown") >= 0 ? uiYellow : uiGreen), textX, y + 52);
            y += headerH + 8;
            DrawMeshCoreContactActions(g, record, x + 4, y, width - 8, meshCoreContactDetailSelectedAction);
        }

        private void DrawMeshCoreContactDetailRows(Graphics g, NodeRecord record, int x, int y, int width)
        {
            NodeInfo node = record.Node;
            MeshCoreContactInfo contact = record.MeshCoreContact;
            DrawNodeDetailRow(g, x, y, width, "Name", node.DisplayName, uiText); y += 20;
            if (activeProtocol == ProtocolMeshCore)
            {
                bool own=IsOwnCleanupNode(node);if(own)RestoreAdvertHistory();
                string contactId = contact == null ? (own?node.Id:GetEntityIdText(node)) : contact.ContactId;
                DrawNodeDetailRow(g, x, y, width, "Contact ID", ShortenIdentifierMiddle(contactId, smallDisplayProfile ? 18 : 30), uiBlue); y += 20;
                DrawNodeDetailRow(g, x, y, width, "Type", GetNodeEntityKind(record), uiText); y += 20;
                DrawNodeDetailRow(g, x, y, width, own?"Requested":"Last advert", own?(devAdvertRequested==DateTime.MinValue?"none":devAdvertRequested.ToString("MM-dd HH:mm:ss")):FormatMeshCoreLastAdvertAge(contact), uiText); y += 20;
                DrawNodeDetailRow(g, x, y, width, "Route", GetPathText(node), uiText); y += 20;
                if(own){
                    DrawNodeDetailRow(g,x,y,width,"Advert mode",devAdvertMode.Length==0?"none":devAdvertMode,uiText);y+=20;
                    DrawNodeDetailRow(g,x,y,width,"Accepted",devAdvertAccepted==DateTime.MinValue?"none":devAdvertAcceptedMode+" "+devAdvertAccepted.ToString("MM-dd HH:mm:ss"),uiText);y+=20;
                    DrawNodeDetailRow(g,x,y,width,"Result",devAdvertResult.Length==0?"none":devAdvertResult,uiText);y+=20;
                }
            }
            else
            {
                DrawNodeDetailRow(g, x, y, width, "Node ID", ShortenIdentifierMiddle(GetEntityIdText(node), smallDisplayProfile ? 18 : 30), uiBlue); y += 20;
                DrawNodeDetailRow(g, x, y, width, "Role", GetNodeEntityKind(record), uiText); y += 20;
                DrawNodeDetailRow(g, x, y, width, "Last heard", FormatRecordAge(record), uiText); y += 20;
                DrawNodeDetailRow(g, x, y, width, "Hops", GetPathText(node), uiText); y += 20;
            }
            if (node.HasPosition) { DrawNodeDetailRow(g, x, y, width, "Position", node.PositionText, uiGreen); y += 20; }
            if (record.HasBestDistance) { DrawNodeDetailRow(g, x, y, width, "Distance", FormatDistance(record.BestDistanceMeters), uiText); y += 20; }
            if (record.HasBestRssi) { DrawNodeDetailRow(g, x, y, width, "RSSI", record.BestRssi.ToString() + " dBm", SignalColor(record.BestRssi)); y += 20; }
            if (node.HasSnr) { DrawNodeDetailRow(g, x, y, width, "SNR", node.SignalText, SnrColor(node.Snr)); y += 20; }
            if (node.HasBatteryLevel || node.HasVoltage) { DrawNodeDetailRow(g, x, y, width, "Battery", GetBatteryText(node) + " " + node.VoltageText, BatteryColor(node)); y += 20; }
            if (HasVisibleTelemetry(record)) DrawNodeDetailRow(g, x, y, width, "Telemetry", TelemetrySummary(record), uiText);
        }

        private void DrawMeshCoreContactDetailScrollBar(Graphics g, Rectangle rect, int detailTop, int contentHeight, int viewportHeight, int maxScroll)
        {
            if (maxScroll <= 0) return;
            int x = rect.Width - 12;
            int trackY = detailTop + 2;
            int trackH = Math.Max(20, rect.Height - trackY - 3);
            int thumbH = Math.Max(20, (trackH * viewportHeight) / Math.Max(1, contentHeight));
            if (thumbH > trackH) thumbH = trackH;
            int thumbY = trackY + ((trackH - thumbH) * meshCoreContactDetailScrollOffset) / Math.Max(1, maxScroll);
            g.FillRectangle(new SolidBrush(IsLightTheme() ? Color.FromArgb(232, 232, 232) : uiPanel), x, trackY, 8, trackH);
            g.DrawRectangle(new Pen(uiBorder), x, trackY, 8, trackH);
            g.FillRectangle(new SolidBrush(uiMuted), x + 1, thumbY, 6, thumbH);
        }

        private void ScrollMeshCoreContactDetailBy(int delta)
        {
            if (!IsNodeDetailPageOpen()) return;
            int viewportHeight = Math.Max(1, nodesCanvas.ClientRectangle.Height - GetMeshCoreContactDetailTop() - 3);
            int maxScroll = Math.Max(0, GetMeshCoreContactDetailContentHeight(expandedNodeRecord) - viewportHeight);
            ScrollMeshCoreContactDetailTo(meshCoreContactDetailScrollOffset + delta, maxScroll);
        }

        private void ScrollMeshCoreContactDetailTo(int offset, int maxScroll)
        {
            int next = offset;
            if (next < 0) next = 0;
            if (next > maxScroll) next = maxScroll;
            if (next != meshCoreContactDetailScrollOffset)
            {
                meshCoreContactDetailScrollOffset = next;
                nodesCanvas.Invalidate();
            }
        }

        private bool HasVisibleTelemetry(NodeRecord record)
        {
            return record != null && record.Telemetry != null && record.Telemetry.HasAny;
        }

        private int GetMeshCoreContactActionY(NodeRecord record)
        {
            int rowY = 42;
            rowY += 7 * 20;
            if (record != null && record.HasBestRssi) rowY += 20;
            if (record != null && record.HasBestDistance) rowY += 20;
            if (HasVisibleTelemetry(record)) rowY += 20;
            return Math.Min(NodeExpandedHeight - 34, rowY + 4);
        }

        private void DrawMeshCoreContactActions(Graphics g, NodeRecord record, int x, int y, int width, int selectedAction)
        {
            int gap = smallDisplayProfile ? 3 : 5;
            int buttonW = Math.Max(42, (width - gap * 3) / 4);
            DrawMeshCoreContactActionButton(g, x, y, buttonW, "Msg", selectedAction == 0);
            DrawMeshCoreContactActionButton(g, x + buttonW + gap, y, buttonW,
                activeProtocol == ProtocolMeshCore ? (record!=null && IsOwnCleanupNode(record.Node)?"Advert":record != null && record.Favorite ? "Fav*" : "Fav") : "Ping", selectedAction == 1);
            DrawMeshCoreContactActionButton(g, x + (buttonW + gap) * 2, y, buttonW,
                "Tele", selectedAction == 2);
            DrawMeshCoreContactActionButton(g, x + (buttonW + gap) * 3, y, buttonW, "Map", selectedAction == 3);
        }

        private void DrawMeshCoreContactActionButton(Graphics g, int x, int y, int width, string text, bool selected)
        {
            if (!selected)
            {
                DrawActionButton(g, x, y, width, text);
                return;
            }

            g.FillRectangle(new SolidBrush(uiBlue), x, y, width, 28);
            g.DrawRectangle(new Pen(uiBlue), x, y, width, 28);
            DrawCenteredCellText(g, text, uiFontBold, uiAccentText, new Rectangle(x, y, width, 28));
        }

        private void DrawInlineTab(Graphics g, int x, int y, int w, string text, bool active)
        {
            Color inactive = IsLightTheme() ? Color.White : uiPanel;
            Color activeBg = IsLightTheme() ? Color.White : uiBlue;
            g.FillRectangle(new SolidBrush(active ? activeBg : inactive), x, y, w, 26);
            g.DrawRectangle(new Pen(uiBorder), x, y, w, 26);
            if (active) g.FillRectangle(new SolidBrush(uiBlue), x + 4, y + 22, w - 8, 3);
            Color textColor = active ? (IsLightTheme() ? uiBlue : uiAccentText) : uiText;
            DrawCenteredCellText(g, text, uiFontBold, textColor, new Rectangle(x, y, w, 22));
        }

        private void DrawActionButton(Graphics g, int x, int y, int w, string text)
        {
            Color bg = IsLightTheme() ? Color.White : uiPanel;
            g.FillRectangle(new SolidBrush(bg), x, y, w, 28);
            g.DrawRectangle(new Pen(uiBlue), x, y, w, 28);
            DrawCenteredCellText(g, text, uiFontBold, uiText, new Rectangle(x, y, w, 28));
        }

        private void DrawNodeMetricCompact(Graphics g, int x, int y, int width, string label, string value, Color color)
        {
            g.DrawLine(new Pen(uiBorder), x - 5, y - 3, x - 5, y + 17);
            int labelWidth = MeasureTextWidth(g, label + " ", uiFont);
            int valueMaxChars = width < 48 ? 4 : (width < 62 ? 6 : 8);
            string shortValue = Shorten(value, valueMaxChars);
            if (width < 50)
            {
                g.DrawString(label.Substring(0, 1), uiFont, new SolidBrush(uiText), x, y);
                g.DrawString(shortValue, uiFontBold, new SolidBrush(color), x + 10, y);
                return;
            }
            g.DrawString(label + " ", uiFont, new SolidBrush(uiText), x, y);
            int valueX = x + labelWidth;
            if (valueX + MeasureTextWidth(g, shortValue, uiFontBold) > x + width)
                shortValue = Shorten(value, Math.Max(3, valueMaxChars - 2));
            g.DrawString(shortValue, uiFontBold, new SolidBrush(color), valueX, y);
        }

        private void DrawChevron(Graphics g, int x, int y, bool up, Color color)
        {
            Pen pen = new Pen(color);
            if (up)
            {
                g.DrawLine(pen, x, y + 8, x + 7, y);
                g.DrawLine(pen, x + 7, y, x + 14, y + 8);
            }
            else
            {
                g.DrawLine(pen, x, y, x + 7, y + 8);
                g.DrawLine(pen, x + 7, y + 8, x + 14, y);
            }
        }

        private void DrawNodeDetailRow(Graphics g, int x, int y, int w, string label, string value, Color valueColor)
        {
            using (Pen border = new Pen(uiBorder)) g.DrawLine(border, x, y + 17, x + w, y + 17);
            string safe = value == null || value.Length == 0 ? "-" : value;
            int minValueX = x + (smallDisplayProfile ? 76 : 92);
            int right = x + w - 2;
            DrawCellText(g, UiLanguage.Text(label), uiFontBold, uiText,
                new Rectangle(x, y, Math.Max(1, minValueX - x - 4), 17), StringAlignment.Near);
            safe = FitTextToWidth(g, safe, uiFontBold, Math.Max(16, right - minValueX));
            int textHeight = (int)Math.Ceiling(g.MeasureString("Ag", uiFontBold).Height);
            DrawPictogramTextLine(g, safe, minValueX, y + Math.Max(0, (17 - textHeight) / 2), valueColor, uiFontBold);
        }

        private string NodeRoleText(NodeInfo node)
        {
            NodeRecord record = FindNodeRecord(node);
            if (record != null) return GetNodeEntityKind(record);
            if (activeProtocol == ProtocolMeshCore)
            {
                string shortName = node == null || node.ShortName == null ? "" : node.ShortName.ToUpper();
                if (shortName == "ME") return "Local contact";
                if (shortName == "REP") return "Repeater";
                if (shortName == "ROOM") return "Room server";
                if (shortName == "SENS") return "Sensor";
                return "Contact";
            }
            return "Node/Client";
        }

        private NodeRecord FindNodeRecord(NodeInfo node)
        {
            if (node == null) return null;
            ListViewItem row = nodeItemsByNumber[node.Number] as ListViewItem;
            return row == null ? null : row.Tag as NodeRecord;
        }

        private NodeRecord FindNodeRecordByNumber(uint number)
        {
            ListViewItem row = nodeItemsByNumber[number] as ListViewItem;
            return row == null ? null : row.Tag as NodeRecord;
        }

        private string GetNodeEntityKind(NodeRecord record)
        {
            if (record == null || record.Node == null) return activeProtocol == ProtocolMeshCore ? "User" : "Node/Client";
            if (record.EntityKind != null && record.EntityKind.Length > 0) return record.EntityKind;
            NodeInfo node = record.Node;
            if (activeProtocol == ProtocolMeshCore)
            {
                string shortName = node.ShortName == null ? "" : node.ShortName.ToUpper();
                if (shortName == "ME") return "User";
                if (shortName == "REP") return "Repeater";
                if (shortName == "ROOM") return "Room server";
                if (shortName == "SENS") return "Sensor";
                string name = node.DisplayName == null ? "" : node.DisplayName.ToLower();
                if (name.IndexOf("repeater") >= 0) return "Repeater";
                if (name.IndexOf("room") >= 0 || name.IndexOf("bbs") >= 0 || name.IndexOf("server") >= 0) return "Room server";
                if (name.IndexOf("sensor") >= 0 || name.IndexOf("meteo") >= 0 || name.IndexOf("observer") >= 0) return "Sensor";
                return "User";
            }
            if (node.HasPosition || node.HasBatteryLevel || node.HasVoltage) return "Node/Client";
            return "Node/Client";
        }

        private string GetEntityIdText(NodeInfo node)
        {
            if (node == null) return "-";
            if (activeProtocol == ProtocolMeshCore) return "mc:" + node.Number.ToString("x8");
            return node.NumberText;
        }

        private string GetPathText(NodeInfo node)
        {
            if (node == null) return "-";
            if (activeProtocol != ProtocolMeshCore) return node.HopsText;
            MeshCoreContactInfo contact = GetMeshCoreContactForNode(node);
            if (contact != null && contact.PathSummary != null && contact.PathSummary.Length > 0) return contact.PathSummary;
            string shortName = node.ShortName == null ? "" : node.ShortName.ToUpper();
            if (shortName == "ME") return "local";
            if (shortName == "ROOM") return "via server";
            if (shortName == "REP") return "repeater";
            if (node.HasHopsAway && node.HopsAway > 0) return "via " + node.HopsAway.ToString();
            return "direct";
        }

        private string GetMeshCoreContactStatusText(NodeInfo node)
        {
            if (node == null) return "CONTACT";
            MeshCoreContactInfo contact = GetMeshCoreContactForNode(node);
            if (contact != null)
            {
                string route = contact.RouteStatus == null || contact.RouteStatus.Length == 0 ? "unknown" : contact.RouteStatus;
                string routeLower = route.ToLower();
                if (routeLower.IndexOf("unknown") >= 0) return contact.HardwareStatus == "synced" ? "SYNCED" : "PENDING";
                if (routeLower.IndexOf("direct") >= 0) return "DIRECT";
                if (routeLower.IndexOf("route") >= 0) return route.ToUpper();
                return route.ToUpper();
            }
            string shortName = node.ShortName == null ? "" : node.ShortName.ToUpper();
            if (shortName == "ME") return "LOCAL";
            if (shortName == "ROOM") return "ROOM";
            if (shortName == "REP") return "REPEATER";
            if (shortName == "SENS") return "SENSOR";
            return node.HasPosition ? "LOC OK" : "ADV OK";
        }

        private MeshCoreContactInfo GetMeshCoreContactForNode(NodeInfo node)
        {
            if (node == null) return null;
            ListViewItem row = nodeItemsByNumber[node.Number] as ListViewItem;
            if (row == null) return null;
            NodeRecord record = row.Tag as NodeRecord;
            return record == null ? null : record.MeshCoreContact;
        }

        private string SelectEntityFirstText()
        {
            return activeProtocol == ProtocolMeshCore ? "Select a contact first." : "Select a node first.";
        }

        private string TelemetrySummary(NodeRecord record)
        {
            if (record == null || record.Telemetry == null || !record.Telemetry.HasAny) return "-";
            string text = "";
            AppendTelemetryPart(record, "Temp", ref text);
            AppendTelemetryPart(record, "Humidity", ref text);
            AppendTelemetryPart(record, "Pressure", ref text);
            AppendTelemetryPart(record, "Lux", ref text);
            AppendTelemetryPart(record, "Radiation", ref text);
            if (text.Length == 0)
            {
                foreach (DictionaryEntry entry in record.Telemetry.Values)
                {
                    text = entry.Key.ToString() + " " + entry.Value.ToString();
                    break;
                }
            }
            return Shorten(text, 36);
        }

        private void AppendTelemetryPart(NodeRecord record, string key, ref string text)
        {
            if (!record.Telemetry.Values.ContainsKey(key)) return;
            if (text.Length > 0) text += ", ";
            text += key + " " + record.Telemetry.Values[key].ToString();
        }

        private Color SnrColor(float snr)
        {
            if (snr >= 3.0f) return uiGreen;
            if (snr >= 0.0f) return uiYellow;
            return uiRed;
        }

        private void DrawNodeMetric(Graphics g, int x, int y, int w, string label, string value, Color color)
        {
            g.DrawLine(new Pen(uiBorder), x - 4, y - 2, x - 4, y + 26);
            g.DrawString(label, uiFont, new SolidBrush(uiMuted), x, y);
            g.DrawString(Shorten(value, 9), uiFontBold, new SolidBrush(color), x, y + 14);
        }

        /*
         * Legacy helper kept for older layout references.
         */
        private void DrawInlineTabLegacy(Graphics g, int x, int y, int w, string text, bool active)
        {
            Color inactive = IsLightTheme() ? uiInputBg : uiPanel;
            g.FillRectangle(new SolidBrush(active ? uiBlue : inactive), x, y, w, 22);
            g.DrawRectangle(new Pen(uiBorder), x, y, w, 22);
            DrawCenteredCellText(g, text, uiFontBold, active ? uiAccentText : uiText, new Rectangle(x, y, w, 22));
        }

        private Color SignalColor(int rssi)
        {
            if (rssi >= -75) return uiGreen;
            if (rssi >= -95) return uiYellow;
            return uiRed;
        }

        private Color BatteryColor(NodeInfo node)
        {
            if (node == null || !node.HasBatteryLevel) return uiMuted;
            if (node.BatteryLevel >= 50) return uiGreen;
            if (node.BatteryLevel >= 20) return uiYellow;
            return uiRed;
        }

        private void NodesCanvasMouseDown(object sender, MouseEventArgs e)
        {
            if (IsNodeDetailPageOpen())
            {
                HandleMeshCoreContactDetailPageClick(e.X, e.Y);
                return;
            }
            if (e.Y < GetNodeListTop())
            {
                HandleNodeToolbarClick(e.X, e.Y);
                return;
            }
            if (e.X > nodesCanvas.Width - 18)
            {
                if (e.Y < nodesCanvas.Height / 2) ScrollNodesBy(-88);
                else ScrollNodesBy(88);
                return;
            }

            int index;
            NodeRecord record = HitTestNodeCard(e.Y, out index);
            if (record == null || record.Node == null) return;
            Rectangle rect = nodesCanvas.ClientRectangle;
            int listX = GetNodeDrawLeft(rect);
            selectedNodeRecord = record;
            SelectNodeRecord(record);
            if (e.X >= listX && e.X <= listX + 40)
            {
                if (nodeCleanupBusy) return;
                record.Favorite = !record.Favorite;
                protocolStoreDirty = true;
                if (activeProtocol == ProtocolMeshCore && record.MeshCoreContact != null)
                {
                    record.MeshCoreContact.Favorite = record.Favorite;
                    UpdateMeshCoreContactRow(record.MeshCoreContact, record.Node, record);
                    MarkMeshCoreContactStoreDirty();
                    FlushMeshCoreContactStoreIfDirty();
                }
                AppendRawLog((activeProtocol == ProtocolMeshCore ? "CONTACT " : "NODE ") + (record.Favorite ? "favorite " : "unfavorite ") + Shorten(record.Node.DisplayName, 16));
                MarkNodeViewDirty();
                nodesCanvas.Invalidate();
                return;
            }
            expandedNodeRecord = record;
            nodeDetailMode = "Info";
            meshCoreContactDetailScrollOffset = 0;
            meshCoreContactDetailSelectedAction = 0;
            meshCoreDetailOpenedFromMap = false;
            nodesCanvas.Invalidate();
        }

        private void HandleMeshCoreContactDetailPageClick(int x, int y)
        {
            Rectangle rect = nodesCanvas.ClientRectangle;
            int listX = GetNodeDrawLeft(rect);
            int listWidth = GetNodeDrawWidth(rect);
            int detailTop = GetMeshCoreContactDetailTop();
            if (x >= rect.Width - 18 && y >= detailTop)
            {
                int contentHeight = GetMeshCoreContactDetailContentHeight(expandedNodeRecord);
                int viewportHeight = Math.Max(1, rect.Height - detailTop - 3);
                int maxScroll = Math.Max(0, contentHeight - viewportHeight);
                int trackY = detailTop + 2;
                int trackH = Math.Max(20, rect.Height - trackY - 3);
                int thumbH = Math.Max(20, (trackH * viewportHeight) / Math.Max(1, contentHeight));
                if (thumbH > trackH) thumbH = trackH;
                int thumbY = trackY + ((trackH - thumbH) * meshCoreContactDetailScrollOffset) / Math.Max(1, maxScroll);

                // Treat the upper and lower parts of the physical scrollbar as
                // page-up/page-down.  On QVGA the whole scroll track is below
                // the canvas midpoint, so comparing against the midpoint made
                // it impossible to scroll back up with the stylus.
                if (y < thumbY)
                    ScrollMeshCoreContactDetailBy(-72);
                else if (y > thumbY + thumbH)
                    ScrollMeshCoreContactDetailBy(72);
                else if (maxScroll > 0 && trackH > thumbH)
                {
                    int targetThumbY = y - (thumbH / 2);
                    if (targetThumbY < trackY) targetThumbY = trackY;
                    if (targetThumbY > trackY + trackH - thumbH) targetThumbY = trackY + trackH - thumbH;
                    int target = ((targetThumbY - trackY) * maxScroll) / Math.Max(1, trackH - thumbH);
                    ScrollMeshCoreContactDetailTo(target, maxScroll);
                }
                return;
            }
            if (y < 34 || (y < 112 && x < listX + 56))
            {
                CloseMeshCoreContactDetail();
                return;
            }

            int headerH = GetMeshCoreContactHeaderHeight();
            int actionY = 4 + 32 + headerH + 8;
            if (y >= actionY - 2 && y <= actionY + 32)
            {
                int gap = smallDisplayProfile ? 3 : 5;
                int width = Math.Max(120, listWidth - 8);
                int buttonW = Math.Max(42, (width - gap * 3) / 4);
                int localX = x - (listX + 4);
                if (localX < 0) return;
                int slot = localX / (buttonW + gap);
                if (slot < 0 || slot > 3) return;
                meshCoreContactDetailSelectedAction = slot;
                ActivateMeshCoreContactDetailAction(slot);
                nodesCanvas.Invalidate();
                return;
            }
        }

        private void MoveMeshCoreContactDetailAction(int delta)
        {
            int next = meshCoreContactDetailSelectedAction + delta;
            if (next < 0) next = 0;
            if (next > 3) next = 3;
            if (next != meshCoreContactDetailSelectedAction)
            {
                meshCoreContactDetailSelectedAction = next;
                nodesCanvas.Invalidate();
            }
        }

        private void ActivateMeshCoreContactDetailAction(int action)
        {
            if (expandedNodeRecord == null) return;
            selectedNodeRecord = expandedNodeRecord;
            if (action == 0) OpenSelectedNodeChat();
            else if (action == 1)
            {
                if (activeProtocol == ProtocolMeshCore && IsOwnCleanupNode(expandedNodeRecord.Node))SelfAdvertClick(this,EventArgs.Empty);
                else if (activeProtocol == ProtocolMeshCore) ToggleSelectedMeshCoreFavorite();
                else NodeDetailPingClick(this, EventArgs.Empty);
            }
            else if (action == 2)
            {
                if (activeProtocol == ProtocolMeshCore) RequestMeshCoreTelemetryForSelected();
                else ShowTelemetryDialog(GetSelectedNodeRecord());
            }
            else if (action == 3) ShowSelectedNodeOnMap();
        }

        private void CloseMeshCoreContactDetail()
        {
            bool returnToMap = meshCoreDetailOpenedFromMap;
            expandedNodeRecord = null;
            meshCoreContactDetailScrollOffset = 0;
            meshCoreContactDetailSelectedAction = 0;
            meshCoreDetailOpenedFromMap = false;
            if (returnToMap) ShowPanel(mapPanel);
            else nodesCanvas.Invalidate();
        }

        private NodeRecord HitTestNodeCard(int y, out int index)
        {
            int absoluteY = y + nodeListScrollOffset;
            ArrayList viewRows = GetNodeViewRecords();
            int i;
            for (i = 0; i < viewRows.Count; i++)
            {
                NodeRecord record = viewRows[i] as NodeRecord;
                int h = NodeCardHeight + GetNodeInlineDetailHeight(record);
                int current = GetNodeViewTop(i);
                if (absoluteY >= current && absoluteY < current + h)
                {
                    index = i;
                    return record;
                }
            }
            index = -1;
            return null;
        }

        private int HitTestNodeCardTop(int index)
        {
            return GetNodeViewTop(index);
        }

        private void HandleExpandedNodeClick(int x, int y)
        {
            if (y >= 6 && y <= 34)
            {
                int tabW = Math.Max(1, (nodesCanvas.Width - 20) / (activeProtocol == ProtocolMeshCore ? 2 : 3));
                if (x < 10 + tabW) nodeDetailMode = "Info";
                else if (x < 10 + tabW * 2) nodeDetailMode = "Msg";
                else nodeDetailMode = "Ping";
                nodesCanvas.Invalidate();
                return;
            }
            if (nodeDetailMode == "Msg")
            {
                if (activeProtocol == ProtocolMeshCore)
                {
                    NodeRecord clicked = GetSelectedNodeRecord();
                    if (y >= 92 && y <= 130 && x >= 92 && x < 178 && clicked != null && GetNodeEntityKind(clicked) == "Room server")
                        MeshCoreRoomJoinClick();
                    else if (y >= 92 && y <= 130 && x >= 92 && x < 178)
                        NodeDetailTracerouteClick(this, EventArgs.Empty);
                    else if (y >= 92 && y <= 130 && x >= 178)
                        ShowMeshCoreRouteHelp(clicked);
                    else if (y >= 40) OpenSelectedNodeChat();
                }
                else if (y >= 40) OpenSelectedNodeChat();
            }
            else if (nodeDetailMode == "Info" && activeProtocol == ProtocolMeshCore)
            {
                HandleMeshCoreContactActionClick(x, y);
            }
            else if (nodeDetailMode == "Ping")
            {
                if (y >= 42 && y <= 72 && x < 96) NodeDetailPingClick(this, EventArgs.Empty);
                else if (y >= 42 && y <= 72) NodeDetailTracerouteClick(this, EventArgs.Empty);
                else if (y >= 82 && y <= 112) NodeDetailTestMessageClick(this, EventArgs.Empty);
            }
            nodesCanvas.Invalidate();
        }

        private void HandleMeshCoreContactActionClick(int x, int y)
        {
            NodeRecord clicked = GetSelectedNodeRecord();
            if (clicked == null) return;
            int actionY = GetMeshCoreContactActionY(clicked);
            if (y < actionY - 2 || y > actionY + 32) return;
            Rectangle rect = nodesCanvas.ClientRectangle;
            int listX = GetNodeDrawLeft(rect);
            int width = Math.Max(120, GetNodeDrawWidth(rect) - 20);
            int gap = smallDisplayProfile ? 3 : 5;
            int buttonW = Math.Max(42, (width - gap * 3) / 4);
            int localX = x - (listX + 10);
            if (localX < 0) return;
            int slot = localX / (buttonW + gap);
            if (slot <= 0) OpenSelectedNodeChat();
            else if (slot == 1) ToggleSelectedMeshCoreFavorite();
            else if (slot == 2) RequestMeshCoreTelemetryForSelected();
            else if (slot == 3) ShowSelectedNodeOnMap();
        }

        private void ToggleSelectedMeshCoreFavorite()
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.MeshCoreContact == null) return;
            if (nodeCleanupBusy) return;
            record.Favorite = !record.Favorite;
            record.MeshCoreContact.Favorite = record.Favorite;
            UpdateMeshCoreContactRow(record.MeshCoreContact, record.Node, record);
            MarkMeshCoreContactStoreDirty();
            FlushMeshCoreContactStoreIfDirty();
            AppendRawLog("CONTACT " + (record.Favorite ? "favorite " : "unfavorite ") + Shorten(record.Node.DisplayName, 16));
            MarkNodeViewDirty();
            nodesCanvas.Invalidate();
        }

        private void RequestMeshCoreTelemetryForSelected()
        {
            ShowTelemetryDialog(GetSelectedNodeRecord());
        }

        private void ShowSelectedNodeOnMap()
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.Node == null) return;
            if (!record.Node.HasPosition)
            {
                nodePingResult.Text = "No position yet.";
                AppendRawLog("MAP no position " + Shorten(record.Node.DisplayName, 16));
                return;
            }
            mapCenterLat = record.Node.LatitudeI / 10000000.0;
            mapCenterLon = record.Node.LongitudeI / 10000000.0;
            ShowPanel(mapPanel);
            mapPanel.Invalidate();
        }

        private void BuildChatPanel()
        {
            chatPanel.Paint += new PaintEventHandler(ContentPanelPaint);
            chatTargetPanel.Dock = DockStyle.Top; chatTargetPanel.Height = 24;
            chatTarget.Dock = DockStyle.Fill;
            chatTarget.Text = "";
            chatPanel.Controls.Add(chatTargetPanel);
            chatTargetPanel.Controls.Add(chatTarget);
            meshCoreContactAddButton.Dock = DockStyle.Right;
            meshCoreContactAddButton.Width = 88;
            meshCoreContactAddButton.Text = "Add to node";
            meshCoreContactAddButton.Visible = false;
            meshCoreContactAddButton.Click += new EventHandler(MeshCoreContactAddClick);
            chatTargetPanel.Controls.Add(meshCoreContactAddButton);
            BuildRoutingControls();

            chatChannelInfo.Dock = DockStyle.Top;
            chatChannelInfo.Height = 24;
            chatChannelInfo.Text = "Disconnected";
            chatChannelInfo.Click += new EventHandler(ChatChannelPickerClick);
            chatPanel.Controls.Add(chatChannelInfo);

            chatTabsPanel.Dock = DockStyle.Top;
            chatTabsPanel.Height = 30;
            chatTabsPanel.Resize += new EventHandler(ChatTabsPanelResize);
            chatPanel.Controls.Add(chatTabsPanel);

            chatMainTab.Left = 0; chatMainTab.Top = 0; chatMainTab.Width = 60; chatMainTab.Height = 28;
            chatMainTab.Text = "Channels";
            chatMainTab.Click += new EventHandler(ChatMainTabClick);
            chatTabsPanel.Controls.Add(chatMainTab);

            chatPrivateTab.Left = 60; chatPrivateTab.Top = 0; chatPrivateTab.Width = 68; chatPrivateTab.Height = 28;
            chatPrivateTab.Text = "Private";
            chatPrivateTab.Click += new EventHandler(ChatPrivateTabClick);
            chatTabsPanel.Controls.Add(chatPrivateTab);

            chatAdminTab.Left = 128; chatAdminTab.Top = 0; chatAdminTab.Width = 48; chatAdminTab.Height = 28;
            chatAdminTab.Text = "Events";
            chatAdminTab.Click += new EventHandler(ChatAdminTabClick);
            chatTabsPanel.Controls.Add(chatAdminTab);

            chatRoomPrev.Left = 176; chatRoomPrev.Top = 0; chatRoomPrev.Width = 20; chatRoomPrev.Height = 28;
            chatRoomPrev.Text = "<";
            chatRoomPrev.Click += new EventHandler(ChatRoomPrevClick);
            chatTabsPanel.Controls.Add(chatRoomPrev);

            chatRoomNext.Left = 196; chatRoomNext.Top = 0; chatRoomNext.Width = 20; chatRoomNext.Height = 28;
            chatRoomNext.Text = ">";
            chatRoomNext.Click += new EventHandler(ChatRoomNextClick);
            chatTabsPanel.Controls.Add(chatRoomNext);

            chatRoomClose.Left = 216; chatRoomClose.Top = 0; chatRoomClose.Width = 22; chatRoomClose.Height = 28;
            chatRoomClose.Text = "x";
            chatRoomClose.Click += new EventHandler(ChatRoomCloseClick);
            chatTabsPanel.Controls.Add(chatRoomClose);

            chatInputPanel.Dock = DockStyle.Bottom;
            chatInputPanel.Height = 40;
            chatInputPanel.Resize += new EventHandler(ChatInputPanelResize);
            chatPanel.Controls.Add(chatInputPanel);

            chatInput.Left = 4; chatInput.Top = 6; chatInput.Width = 164;
            chatInput.Multiline = true;
            chatInputPanel.Controls.Add(chatInput);

            meshCoreHashtagButton.Left = 168; meshCoreHashtagButton.Top = 6; meshCoreHashtagButton.Width = 58; meshCoreHashtagButton.Height = 28;
            meshCoreHashtagButton.Text = "#";
            meshCoreHashtagButton.Visible = false;
            meshCoreHashtagButton.Click += new EventHandler(MeshCoreHashtagClick);
            chatInputPanel.Controls.Add(meshCoreHashtagButton);

            chatSendButton.Left = 174; chatSendButton.Top = 6; chatSendButton.Width = 62; chatSendButton.Height = 28; chatSendButton.Text = "Send";
            chatSendButton.Click += new EventHandler(ChatSendClick);
            chatInputPanel.Controls.Add(chatSendButton);

            channels.Items.Add("Main");
            channels.Items.Add("Ch2");
            channels.Items.Add("DM");
            channels.Items.Add("KBD");
            channels.SelectedIndex = 0;
            chatCanvas.Dock = DockStyle.Fill;
            chatCanvas.Paint += new PaintEventHandler(ChatCanvasPaint);
            chatCanvas.MouseDown += new MouseEventHandler(ChatCanvasMouseDown);
            chatCanvas.MouseMove += new MouseEventHandler(ChatHistoryMouseMove);
            chatCanvas.MouseUp += new MouseEventHandler(ChatHistoryMouseUp);
            chatSenderHoldTimer.Interval = 700;
            chatSenderHoldTimer.Tick += new EventHandler(ChatSenderHoldTick);
            chatPanel.Controls.Add(chatCanvas);
            BuildChatEmojiControls();
            SetChatTab(0);
            chatTabsPanel.BringToFront();
            chatChannelInfo.BringToFront();
            chatTargetPanel.BringToFront();
            LayoutChatTabs();
            LayoutChatInput();
            chatPanel.Resize += delegate { UpdateChatChannelInfo(); };
        }

        private void ChatTabsPanelResize(object sender, EventArgs e)
        {
            LayoutChatTabs();
        }

        private void ChatInputPanelResize(object sender, EventArgs e)
        {
            LayoutChatInput();
        }

        private void LayoutChatTabs()
        {
            int w = chatTabsPanel.Width;
            if (w <= 0) return;
            int x = 2;
            bool showClose = activeChatTab == 1 && directChatNode != 0;
            chatRoomClose.Visible = showClose;
            int closeW = showClose ? 22 : 0;
            int arrowW = 22;
            int adminW = 48;
            if (w < 260)
            {
                arrowW = 20;
                adminW = 42;
            }
            int room = Math.Max(2, w - 4 - adminW - arrowW * 2 - closeW);
            int privateW = room / 2;
            int longW = room - privateW;
            if (activeProtocol == ProtocolMeshCore)
                chatMainTab.Text = longW < 64 ? "CAN" : "Channels";

            chatMainTab.Left = x; chatMainTab.Top = 1; chatMainTab.Width = longW; chatMainTab.Height = 27; x += longW;
            chatPrivateTab.Left = x; chatPrivateTab.Top = 1; chatPrivateTab.Width = privateW; chatPrivateTab.Height = 27; x += privateW;
            chatAdminTab.Left = x; chatAdminTab.Top = 1; chatAdminTab.Width = adminW; chatAdminTab.Height = 27; x += adminW;
            if (activeProtocol == ProtocolMeshCore) chatAdminTab.Text = chatAdminTab.Width < 58 ? "Room" : "Rooms";
            chatRoomPrev.Left = x; chatRoomPrev.Top = 1; chatRoomPrev.Width = arrowW; chatRoomPrev.Height = 27; x += arrowW;
            chatRoomNext.Left = x; chatRoomNext.Top = 1; chatRoomNext.Width = arrowW; chatRoomNext.Height = 27; x += arrowW;
            chatRoomClose.Left = x; chatRoomClose.Top = 1; chatRoomClose.Width = closeW; chatRoomClose.Height = 27;
            int count = activeChatTab == 1 ? privateChatNodes.Count :
                (activeProtocol == ProtocolMeshCore && activeChatTab == 0 ? GetChatChannelChoices().Count : (activeProtocol==ProtocolMeshCore&&activeChatTab==2?GetRoomChoices().Count:0));
            ChannelInfo current = GetLoadedMeshCoreChannel(GetActiveMeshCoreChatChannelIndex());
            bool canMove = count > 1 || (count == 1 && activeChatTab == 0 &&
                activeProtocol == ProtocolMeshCore && (current == null || current.Role == 0));
            chatRoomPrev.Enabled = canMove;
            chatRoomNext.Enabled = canMove;
        }

        private void LayoutChatInput()
        {
            int w = chatInputPanel.Width;
            if (w <= 0) return;
            int margin = 4;
            bool tallInput = w >= 420;
            int panelH = tallInput ? 84 : 40;
            int inputH = tallInput ? 72 : 28;
            inputH=Math.Max(inputH,GetComposerMetrics().LineHeight+8);panelH=Math.Max(panelH,inputH+12);
            int top = 6;
            int sendW = tallInput ? 58 : (w <= 260 ? 62 : 72);
            bool showHash = false;
            int hashW = showHash ? (w <= 260 ? 48 : 58) : 0;
            if (chatInputPanel.Height != panelH) chatInputPanel.Height = panelH;
            chatSendButton.Left = Math.Max(margin, w - sendW - margin);
            chatSendButton.Top = top;
            chatSendButton.Width = sendW;
            chatSendButton.Height = inputH;
            meshCoreHashtagButton.Visible = showHash;
            meshCoreHashtagButton.Text = Shorten(meshCorePublicHashtag, w <= 260 ? 5 : 8);
            meshCoreHashtagButton.Left = Math.Max(margin, chatSendButton.Left - hashW - margin);
            meshCoreHashtagButton.Top = top;
            meshCoreHashtagButton.Width = hashW;
            meshCoreHashtagButton.Height = inputH;
            chatEmojiButton.Bounds=new Rectangle(Math.Max(margin,chatSendButton.Left-34-margin),top,34,inputH);
            chatComposer.Bounds=new Rectangle(margin,top,Math.Max(50,chatEmojiButton.Left-margin*2),inputH);
            chatInput.Bounds=new Rectangle(-1000,-1000,chatComposer.Width,inputH);
        }

        private void BuildSettingsPanel()
        {
            settingsPanel.AutoScroll = true;
            settingsPanel.Paint += new PaintEventHandler(ContentPanelPaint);
            settingsPanel.Resize += new EventHandler(SettingsPanelResize);
            int y = 8;

            Button topExit = new Button();
            topExit.Left = 8; topExit.Top = y; topExit.Width = 210; topExit.Height = 34; topExit.Text = "EXIT APPLICATION";
            topExit.Tag = "PINNED";
            topExit.Click += new EventHandler(ExitClick);
            settingsPanel.Controls.Add(topExit);
            y += 44;

            Button topDemo = new Button();
            topDemo.Left = 8; topDemo.Top = y; topDemo.Width = 210; topDemo.Height = 34; topDemo.Text = "DEMO MODE";
            topDemo.Tag = "PINNED";
            topDemo.Click += new EventHandler(DemoClick);
            settingsPanel.Controls.Add(topDemo);
            y += 44;

            AddSection("DEV/DIAGNOSTICS", ref y);
            Button openDev = new Button();
            openDev.Left = 8; openDev.Top = y; openDev.Width = 210; openDev.Height = 34; openDev.Text = "Open diagnostics";
            openDev.Click += new EventHandler(OpenDiagnosticsClick);
            settingsPanel.Controls.Add(openDev);
            y += 42;

            Label devHint = new Label();
            devHint.Left = 8; devHint.Top = y; devHint.Width = 210; devHint.Height = 42;
            devHint.Text = "DEV contains local node info, telemetry, reconnect messages and raw communication log.";
            settingsPanel.Controls.Add(devHint);
            y += 52;

            AddSection("CONNECTION", ref y);
            Button openConnection = new Button();
            openConnection.Left = 8; openConnection.Top = y; openConnection.Width = 210; openConnection.Height = 34; openConnection.Text = "Open connection setup";
            openConnection.Click += new EventHandler(OpenConnectionClick);
            settingsPanel.Controls.Add(openConnection);
            y += 42;

            Label connectionHint = new Label();
            connectionHint.Left = 8; connectionHint.Top = y; connectionHint.Width = 210; connectionHint.Height = 54;
            connectionHint.Text = "MeshCore and Meshtastic keep separate connection profiles. Screen and language preferences are shared. Normal mode shows WiFi bridge, BT bridge and direct TCP.";
            settingsPanel.Controls.Add(connectionHint);
            y += 64;

            BuildClockSettingsSection(ref y);
            BuildInfoSettingsSection(ref y);
            BuildAdvertSettingsSection(ref y);

            AddSection("CONTACTS", ref y);
            Label contactsHint = new Label();
            contactsHint.Left = 8; contactsHint.Top = y; contactsHint.Width = 210; contactsHint.Height = 64;
            contactsHint.Text = "MeshCore contact book: alias, note, last message, trust/mute and local SD storage.";
            settingsPanel.Controls.Add(contactsHint);
            y += 74;

            Label contactQrHint = new Label();
            contactQrHint.Left = 8; contactQrHint.Top = y; contactQrHint.Width = 210; contactQrHint.Height = 54;
            contactQrHint.Text = "Show your MeshCore contact as a QR, or import text, an image or a camera photo. For ScanWedge, focus the text field in the import dialog.";
            settingsPanel.Controls.Add(contactQrHint);
            y += 64;

            Button meshCoreSyncPlan = new Button();
            meshCoreSyncPlan.Left = 8; meshCoreSyncPlan.Top = y; meshCoreSyncPlan.Width = 100; meshCoreSyncPlan.Height = 34; meshCoreSyncPlan.Text = "Sync";
            meshCoreSyncPlan.Click += new EventHandler(MeshCoreReadOnlySyncClick);
            settingsPanel.Controls.Add(meshCoreSyncPlan);

            Button meshCoreMyContact = new Button();
            meshCoreMyContact.Left = 118; meshCoreMyContact.Top = y; meshCoreMyContact.Width = 100; meshCoreMyContact.Height = 34; meshCoreMyContact.Text = "My contact";
            meshCoreMyContact.Click += new EventHandler(MeshCoreMyContactClick);
            settingsPanel.Controls.Add(meshCoreMyContact);
            y += 42;

            Button meshCoreImport = new Button();
            meshCoreImport.Left = 8; meshCoreImport.Top = y; meshCoreImport.Width = 210; meshCoreImport.Height = 34; meshCoreImport.Text = "Import contact";
            meshCoreImport.Click += new EventHandler(MeshCoreImportContactClick);
            settingsPanel.Controls.Add(meshCoreImport);
            y += 42;

            AddSection("NETWORK / REGIONS", ref y);
            Button networkRegions=new Button();networkRegions.Left=8;networkRegions.Top=y;networkRegions.Width=210;networkRegions.Height=36;networkRegions.Text="Radio / Flood regions";
            networkRegions.Click+=delegate{ShowMeshCoreNetwork();};settingsPanel.Controls.Add(networkRegions);y+=46;
            AddSection("ROOMS", ref y);
            Label roomsHint = new Label();
            roomsHint.Left = 8; roomsHint.Top = y; roomsHint.Width = 210; roomsHint.Height = 64;
            roomsHint.Text = "MeshCore room server/BBS view: rooms, stored posts and queued message fetch.";
            settingsPanel.Controls.Add(roomsHint);
            y += 74;

            Label roomCapsuleHint = new Label();
            roomCapsuleHint.Left = 8; roomCapsuleHint.Top = y; roomCapsuleHint.Width = 210; roomCapsuleHint.Height = 54;
            roomCapsuleHint.Text = "Rooms are offline capsules only when reachable through mesh routing.";
            settingsPanel.Controls.Add(roomCapsuleHint);
            y += 64;

            Button meshCoreRoomsPlan = new Button();
            meshCoreRoomsPlan.Left = 8; meshCoreRoomsPlan.Top = y; meshCoreRoomsPlan.Width = 210; meshCoreRoomsPlan.Height = 34; meshCoreRoomsPlan.Text = "Open Rooms";
            meshCoreRoomsPlan.Click += new EventHandler(MeshCoreRoomsPlanClick);
            settingsPanel.Controls.Add(meshCoreRoomsPlan);
            y += 44;

            AddSection("NODE", ref y);
            Label nodeNameLabel = new Label();
            nodeNameLabel.Left = 8; nodeNameLabel.Top = y; nodeNameLabel.Width = 210; nodeNameLabel.Text = "Long / short name:";
            settingsPanel.Controls.Add(nodeNameLabel);
            y += 22;

            nodeLongName.Left = 8; nodeLongName.Top = y; nodeLongName.Width = 145;
            settingsPanel.Controls.Add(nodeLongName);
            nodeShortName.Left = 160; nodeShortName.Top = y; nodeShortName.Width = 58;
            settingsPanel.Controls.Add(nodeShortName);
            y += 34;

            regionBox.Left = 8; regionBox.Top = y; regionBox.Width = 100; regionBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FillRegionBox();
            settingsPanel.Controls.Add(regionBox);
            roleBox.Left = 118; roleBox.Top = y; roleBox.Width = 100; roleBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FillRoleBox();
            settingsPanel.Controls.Add(roleBox);
            y += 36;

            Label presetLabel = new Label();
            presetLabel.Left = 8; presetLabel.Top = y; presetLabel.Width = 210; presetLabel.Text = "Modem preset:";
            settingsPanel.Controls.Add(presetLabel);
            y += 22;

            modemPresetBox.Left = 8; modemPresetBox.Top = y; modemPresetBox.Width = 210; modemPresetBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FillModemPresetBox();
            settingsPanel.Controls.Add(modemPresetBox);
            y += 36;

            Label hopsLabel = new Label();
            hopsLabel.Left = 8; hopsLabel.Top = y; hopsLabel.Width = 100; hopsLabel.Text = "Max hops:";
            settingsPanel.Controls.Add(hopsLabel);
            maxHopsBox.Left = 118; maxHopsBox.Top = y; maxHopsBox.Width = 100; maxHopsBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FillMaxHopsBox();
            settingsPanel.Controls.Add(maxHopsBox);
            y += 36;

            Button saveNode = new Button();
            saveNode.Left = 8; saveNode.Top = y; saveNode.Width = 210; saveNode.Height = 34; saveNode.Text = "Save node";
            saveNode.Click += new EventHandler(SaveNodeClick);
            settingsPanel.Controls.Add(saveNode);
            y += 44;

            AddSection("POSITION", ref y);
            positionEnabled.Left = 8; positionEnabled.Top = y; positionEnabled.Width = 210; positionEnabled.Height = 24;
            positionEnabled.Text = "Position enabled";
            positionEnabled.Checked = true;
            settingsPanel.Controls.Add(positionEnabled);
            y += 28;

            Label sourceLabel = new Label();
            sourceLabel.Left = 8; sourceLabel.Top = y; sourceLabel.Width = 100; sourceLabel.Text = "Source:";
            settingsPanel.Controls.Add(sourceLabel);
            positionSourceBox.Left = 118; positionSourceBox.Top = y; positionSourceBox.Width = 100; positionSourceBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(positionSourceBox, "GPS node", 0);
            AddOption(positionSourceBox, "Fixed", 1);
            AddOption(positionSourceBox, "No pos", 2);
            SelectOption(positionSourceBox, 0);
            settingsPanel.Controls.Add(positionSourceBox);
            y += 36;

            fixedLatitude.Left = 8; fixedLatitude.Top = y; fixedLatitude.Width = 68; fixedLatitude.Text = "50.0755";
            settingsPanel.Controls.Add(fixedLatitude);
            fixedLongitude.Left = 82; fixedLongitude.Top = y; fixedLongitude.Width = 68; fixedLongitude.Text = "14.4378";
            settingsPanel.Controls.Add(fixedLongitude);
            fixedAltitude.Left = 156; fixedAltitude.Top = y; fixedAltitude.Width = 62; fixedAltitude.Text = "0";
            settingsPanel.Controls.Add(fixedAltitude);
            y += 34;

            Label intervalLabel = new Label();
            intervalLabel.Left = 8; intervalLabel.Top = y; intervalLabel.Width = 100; intervalLabel.Text = "Broadcast:";
            settingsPanel.Controls.Add(intervalLabel);
            positionIntervalBox.Left = 118; positionIntervalBox.Top = y; positionIntervalBox.Width = 100; positionIntervalBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(positionIntervalBox, "Off", 0);
            AddOption(positionIntervalBox, "30 sec", 30);
            AddOption(positionIntervalBox, "1 min", 60);
            AddOption(positionIntervalBox, "5 min", 300);
            AddOption(positionIntervalBox, "15 min", 900);
            AddOption(positionIntervalBox, "30 min", 1800);
            AddOption(positionIntervalBox, "1 h", 3600);
            SelectOption(positionIntervalBox, 900);
            settingsPanel.Controls.Add(positionIntervalBox);
            y += 36;

            Label gpsUpdateLabel = new Label();
            gpsUpdateLabel.Left = 8; gpsUpdateLabel.Top = y; gpsUpdateLabel.Width = 106; gpsUpdateLabel.Text = "GPS sample:";
            settingsPanel.Controls.Add(gpsUpdateLabel);
            gpsUpdateIntervalBox.Left = 118; gpsUpdateIntervalBox.Top = y; gpsUpdateIntervalBox.Width = 100; gpsUpdateIntervalBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(gpsUpdateIntervalBox, "30 sec", 30);
            AddOption(gpsUpdateIntervalBox, "1 min", 60);
            AddOption(gpsUpdateIntervalBox, "5 min", 300);
            AddOption(gpsUpdateIntervalBox, "Boot only", 2147483647);
            SelectOption(gpsUpdateIntervalBox, 30);
            gpsUpdateIntervalBox.SelectedIndexChanged += new EventHandler(PositionPreferencesChanged);
            settingsPanel.Controls.Add(gpsUpdateIntervalBox);
            y += 36;

            smartPositionEnabled.Left = 8; smartPositionEnabled.Top = y; smartPositionEnabled.Width = 210; smartPositionEnabled.Height = 24;
            smartPositionEnabled.Text = "Smart position";
            smartPositionEnabled.Checked = true;
            settingsPanel.Controls.Add(smartPositionEnabled);
            y += 28;

            Label precisionLabel = new Label();
            precisionLabel.Left = 8; precisionLabel.Top = y; precisionLabel.Width = 108; precisionLabel.Text = "Channel privacy:";
            settingsPanel.Controls.Add(precisionLabel);
            positionPrecisionBox.Left = 118; positionPrecisionBox.Top = y; positionPrecisionBox.Width = 100; positionPrecisionBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(positionPrecisionBox, "Exact", 32);
            AddOption(positionPrecisionBox, "~50 m", 19);
            AddOption(positionPrecisionBox, "~100 m", 18);
            AddOption(positionPrecisionBox, "~250 m", 17);
            AddOption(positionPrecisionBox, "~500 m", 16);
            AddOption(positionPrecisionBox, "Off", 0);
            SelectOption(positionPrecisionBox, 32);
            positionPrecisionBox.SelectedIndexChanged += new EventHandler(PositionPreferencesChanged);
            settingsPanel.Controls.Add(positionPrecisionBox);
            y += 36;

            Label localMapRefreshLabel = new Label();
            localMapRefreshLabel.Left = 8; localMapRefreshLabel.Top = y; localMapRefreshLabel.Width = 106; localMapRefreshLabel.Text = "Local map GPS:";
            settingsPanel.Controls.Add(localMapRefreshLabel);
            localMapRefreshBox.Left = 118; localMapRefreshBox.Top = y; localMapRefreshBox.Width = 100; localMapRefreshBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(localMapRefreshBox, "Off", 0);
            AddOption(localMapRefreshBox, "1 min", 60);
            AddOption(localMapRefreshBox, "5 min", 300);
            AddOption(localMapRefreshBox, "15 min", 900);
            SelectOption(localMapRefreshBox, 0);
            localMapRefreshBox.SelectedIndexChanged += new EventHandler(PositionPreferencesChanged);
            settingsPanel.Controls.Add(localMapRefreshBox);
            y += 22;
            Label gpsRefreshNote = new Label();
            gpsRefreshNote.Left = 8; gpsRefreshNote.Top = y; gpsRefreshNote.Width = 210; gpsRefreshNote.Height = 34;
            gpsRefreshNote.Text = "Local BLE NodeDB reload; does not broadcast position.";
            settingsPanel.Controls.Add(gpsRefreshNote);
            y += 38;

            showPositionOnMap.Left = 8; showPositionOnMap.Top = y; showPositionOnMap.Width = 210; showPositionOnMap.Height = 24;
            showPositionOnMap.Text = "Show position on map";
            showPositionOnMap.Checked = true;
            showPositionOnMap.Click += new EventHandler(PositionLocalSettingChanged);
            showPositionOnMap.Click += new EventHandler(PositionPreferencesChanged);
            settingsPanel.Controls.Add(showPositionOnMap);
            y += 28;

            sharePositionToMesh.Left = 8; sharePositionToMesh.Top = y; sharePositionToMesh.Width = 210; sharePositionToMesh.Height = 24;
            sharePositionToMesh.Text = "Share position to mesh";
            sharePositionToMesh.Checked = true;
            settingsPanel.Controls.Add(sharePositionToMesh);
            y += 28;

            saveTrackToSd.Left = 8; saveTrackToSd.Top = y; saveTrackToSd.Width = 210; saveTrackToSd.Height = 24;
            saveTrackToSd.Text = "Save track to SD";
            settingsPanel.Controls.Add(saveTrackToSd);
            sharePositionToMesh.Click += new EventHandler(PositionPreferencesChanged);
            positionIntervalBox.SelectedIndexChanged += new EventHandler(PositionPreferencesChanged);
            y += 28;

            Button savePosition = new Button();
            savePosition.Left = 8; savePosition.Top = y; savePosition.Width = 210; savePosition.Height = 34; savePosition.Text = "Save position";
            savePosition.Click += new EventHandler(SavePositionClick);
            settingsPanel.Controls.Add(savePosition);
            y += 44;

            AddSection("MAPS", ref y);
            Label mapSourceLabel = new Label();
            mapSourceLabel.Left = 8; mapSourceLabel.Top = y; mapSourceLabel.Width = 210; mapSourceLabel.Text = "Map source:";
            settingsPanel.Controls.Add(mapSourceLabel);
            y += 22;

            mapSourceBox.Left = 8; mapSourceBox.Top = y; mapSourceBox.Width = 210; mapSourceBox.DropDownStyle = ComboBoxStyle.DropDownList;
            mapSourceBox.Items.Add("OSM tiles - storage");
            mapSourceBox.Items.Add("Disabled");
            mapSourceBox.Items.Add("MBTiles - later");
            mapSourceBox.Items.Add("Online HTTP - later");
            mapSourceBox.SelectedIndex = 0;
            settingsPanel.Controls.Add(mapSourceBox);
            y += 36;

            Label insertLabel = new Label();
            insertLabel.Left = 8; insertLabel.Top = y; insertLabel.Width = 210; insertLabel.Text = "Insert / choose from storage:";
            settingsPanel.Controls.Add(insertLabel);
            y += 22;

            mapPath.Left = 8; mapPath.Top = y; mapPath.Width = 108; mapPath.Text = GetDefaultMapRoot();
            settingsPanel.Controls.Add(mapPath);
            Button browseMap = new Button();
            browseMap.Left = 122; browseMap.Top = y; browseMap.Width = 42; browseMap.Height = 26; browseMap.Text = "...";
            browseMap.Click += new EventHandler(BrowseMapClick);
            settingsPanel.Controls.Add(browseMap);
            Button exeMap = new Button();
            exeMap.Left = 170; exeMap.Top = y; exeMap.Width = 48; exeMap.Height = 26; exeMap.Text = "EXE";
            exeMap.Click += new EventHandler(UseExeMapClick);
            settingsPanel.Controls.Add(exeMap);
            y += 34;

            Button testMap = new Button();
            testMap.Left = 8; testMap.Top = y; testMap.Width = 210; testMap.Height = 30; testMap.Text = "Test map folder";
            testMap.Click += new EventHandler(TestMapClick);
            settingsPanel.Controls.Add(testMap);
            y += 38;

            Label datasetLabel = new Label();
            datasetLabel.Left = 8; datasetLabel.Top = y; datasetLabel.Width = 210; datasetLabel.Text = "Map dataset:";
            settingsPanel.Controls.Add(datasetLabel);
            y += 22;

            mapDatasetBox.Left = 8; mapDatasetBox.Top = y; mapDatasetBox.Width = 210; mapDatasetBox.DropDownStyle = ComboBoxStyle.DropDownList;
            mapDatasetBox.SelectedIndexChanged += new EventHandler(MapDatasetChanged);
            settingsPanel.Controls.Add(mapDatasetBox);
            y += 36;

            Label mapHint = new Label();
            mapHint.Left = 8; mapHint.Top = y; mapHint.Width = 210; mapHint.Height = 44;
            mapHint.Text = "Format: offline OSM image tiles, z/x/y.png or jpg.";
            settingsPanel.Controls.Add(mapHint);
            y += 54;

            AddSection("CHAT", ref y);
            Label defaultChatLabel = new Label();
            defaultChatLabel.Left = 8; defaultChatLabel.Top = y; defaultChatLabel.Width = 100; defaultChatLabel.Text = "Default tab:";
            settingsPanel.Controls.Add(defaultChatLabel);
            defaultChatBox.Left = 118; defaultChatBox.Top = y; defaultChatBox.Width = 100; defaultChatBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(defaultChatBox, "Primary", 0);
            AddOption(defaultChatBox, "Private", 1);
            SelectOption(defaultChatBox, 0);
            defaultChatBox.SelectedIndexChanged += new EventHandler(ChatSettingChanged);
            settingsPanel.Controls.Add(defaultChatBox);
            y += 36;

            Label privateModeLabel = new Label();
            privateModeLabel.Left = 8; privateModeLabel.Top = y; privateModeLabel.Width = 100; privateModeLabel.Text = "Private msg:";
            settingsPanel.Controls.Add(privateModeLabel);
            privateMessageModeBox.Left = 118; privateMessageModeBox.Top = y; privateMessageModeBox.Width = 100; privateMessageModeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(privateMessageModeBox, "Notify only", 0);
            AddOption(privateMessageModeBox, "Auto open", 1);
            SelectOption(privateMessageModeBox, 0);
            settingsPanel.Controls.Add(privateMessageModeBox);
            y += 36;

            privateUnreadEnabled.Left = 8; privateUnreadEnabled.Top = y; privateUnreadEnabled.Width = 210; privateUnreadEnabled.Height = 24;
            privateUnreadEnabled.Text = "Show Private unread count";
            privateUnreadEnabled.Checked = true;
            privateUnreadEnabled.Click += new EventHandler(ChatSettingChanged);
            settingsPanel.Controls.Add(privateUnreadEnabled);
            y += 28;

            autoReplyEnabled.Left = 8; autoReplyEnabled.Top = y; autoReplyEnabled.Width = 210; autoReplyEnabled.Height = 24;
            autoReplyEnabled.Text = "Auto reply to ping/test";
            autoReplyEnabled.Tag = TagMeshtasticOnly;
            autoReplyEnabled.Click += new EventHandler(AutoReplyEnabledChanged);
            settingsPanel.Controls.Add(autoReplyEnabled);
            y += 28;

            autoReplyPrivateEnabled.Left = 8; autoReplyPrivateEnabled.Top = y; autoReplyPrivateEnabled.Width = 210; autoReplyPrivateEnabled.Height = 24;
            autoReplyPrivateEnabled.Text = "Also private messages";
            autoReplyPrivateEnabled.Checked = true;
            autoReplyPrivateEnabled.Tag = TagMeshtasticOnly;
            settingsPanel.Controls.Add(autoReplyPrivateEnabled);
            y += 28;

            Label autoReplyLabel = new Label();
            autoReplyLabel.Left = 8; autoReplyLabel.Top = y; autoReplyLabel.Width = 100; autoReplyLabel.Text = "Auto off:";
            autoReplyLabel.Tag = TagMeshtasticOnly;
            settingsPanel.Controls.Add(autoReplyLabel);
            autoReplyMinutesBox.Left = 118; autoReplyMinutesBox.Top = y; autoReplyMinutesBox.Width = 100; autoReplyMinutesBox.DropDownStyle = ComboBoxStyle.DropDownList;
            autoReplyMinutesBox.Tag = TagMeshtasticOnly;
            AddOption(autoReplyMinutesBox, "10 min", 10);
            AddOption(autoReplyMinutesBox, "20 min", 20);
            AddOption(autoReplyMinutesBox, "30 min", 30);
            AddOption(autoReplyMinutesBox, "40 min", 40);
            AddOption(autoReplyMinutesBox, "50 min", 50);
            AddOption(autoReplyMinutesBox, "60 min", 60);
            SelectOption(autoReplyMinutesBox, 10);
            settingsPanel.Controls.Add(autoReplyMinutesBox);
            y += 36;

            Label cooldownLabel = new Label();
            cooldownLabel.Left = 8; cooldownLabel.Top = y; cooldownLabel.Width = 100; cooldownLabel.Text = "Reply again:";
            cooldownLabel.Tag = TagMeshtasticOnly;
            settingsPanel.Controls.Add(cooldownLabel);
            autoReplyCooldownBox.Left = 118; autoReplyCooldownBox.Top = y; autoReplyCooldownBox.Width = 100; autoReplyCooldownBox.DropDownStyle = ComboBoxStyle.DropDownList;
            autoReplyCooldownBox.Tag = TagMeshtasticOnly;
            AddOption(autoReplyCooldownBox, "5 min", 5);
            AddOption(autoReplyCooldownBox, "10 min", 10);
            AddOption(autoReplyCooldownBox, "20 min", 20);
            AddOption(autoReplyCooldownBox, "30 min", 30);
            AddOption(autoReplyCooldownBox, "60 min", 60);
            SelectOption(autoReplyCooldownBox, 30);
            settingsPanel.Controls.Add(autoReplyCooldownBox);
            y += 36;

            Label chatHint = new Label();
            chatHint.Left = 8; chatHint.Top = y; chatHint.Width = 210; chatHint.Height = 42;
            chatHint.Text = "Meshtastic only. MeshCore auto-reply is not shown in normal settings.";
            chatHint.Tag = TagMeshtasticOnly;
            settingsPanel.Controls.Add(chatHint);
            y += 52;

            AddSection("TELEMETRY", ref y);
            telemetryEnabled.Left = 8; telemetryEnabled.Top = y; telemetryEnabled.Width = 210; telemetryEnabled.Height = 24;
            telemetryEnabled.Text = "Decode telemetry";
            telemetryEnabled.Checked = true;
            settingsPanel.Controls.Add(telemetryEnabled);
            y += 28;

            telemetryDevEnabled.Left = 8; telemetryDevEnabled.Top = y; telemetryDevEnabled.Width = 210; telemetryDevEnabled.Height = 24;
            telemetryDevEnabled.Text = "Show in DEV";
            telemetryDevEnabled.Checked = true;
            settingsPanel.Controls.Add(telemetryDevEnabled);
            y += 28;

            telemetryNodeEnabled.Left = 8; telemetryNodeEnabled.Top = y; telemetryNodeEnabled.Width = 210; telemetryNodeEnabled.Height = 24;
            telemetryNodeEnabled.Text = "Show in NODE detail";
            telemetryNodeEnabled.Checked = true;
            settingsPanel.Controls.Add(telemetryNodeEnabled);
            y += 34;

            Label telemetryMeshCoreHint = new Label();
            telemetryMeshCoreHint.Left = 8; telemetryMeshCoreHint.Top = y; telemetryMeshCoreHint.Width = 210; telemetryMeshCoreHint.Height = 66;
            telemetryMeshCoreHint.Text = "MeshCore plan: request sensors on demand, cache on SD, limit by nearest/radius to protect airtime.";
            telemetryMeshCoreHint.Tag = TagMeshCoreOnly;
            settingsPanel.Controls.Add(telemetryMeshCoreHint);
            y += 76;

            AddSection("DATA", ref y);
            Label backupLabel = new Label();
            backupLabel.Left = 8; backupLabel.Top = y; backupLabel.Width = 210; backupLabel.Text = "Backup interval:";
            settingsPanel.Controls.Add(backupLabel);
            y += 22;

            backupIntervalBox.Left = 8; backupIntervalBox.Top = y; backupIntervalBox.Width = 210; backupIntervalBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(backupIntervalBox, "Off", 0);
            AddOption(backupIntervalBox, "Every 5 min", 5);
            AddOption(backupIntervalBox, "Every 10 min", 10);
            AddOption(backupIntervalBox, "Every 30 min", 30);
            SelectOption(backupIntervalBox, 0);
            settingsPanel.Controls.Add(backupIntervalBox);
            y += 36;

            backupPath.Left = 8; backupPath.Top = y; backupPath.Width = 108; backupPath.Text = "\\Storage Card\\MeshPDA-CE\\backup";
            settingsPanel.Controls.Add(backupPath);
            Button browseBackup = new Button();
            browseBackup.Left = 122; browseBackup.Top = y; browseBackup.Width = 42; browseBackup.Height = 26; browseBackup.Text = "...";
            browseBackup.Click += new EventHandler(BrowseBackupClick);
            settingsPanel.Controls.Add(browseBackup);
            Button exeBackup = new Button();
            exeBackup.Left = 170; exeBackup.Top = y; exeBackup.Width = 48; exeBackup.Height = 26; exeBackup.Text = "EXE";
            exeBackup.Click += new EventHandler(UseExeBackupClick);
            settingsPanel.Controls.Add(exeBackup);
            y += 34;

            Button exportData = new Button();
            exportData.Left = 8; exportData.Top = y; exportData.Width = 100; exportData.Height = 34; exportData.Text = "Export CSV";
            exportData.Click += new EventHandler(ExportNodesClick);
            settingsPanel.Controls.Add(exportData);

            Button clearData = new Button();
            clearData.Left = 118; clearData.Top = y; clearData.Width = 100; clearData.Height = 34; clearData.Text = "Clear lists";
            clearData.Click += new EventHandler(ClearNodesClick);
            settingsPanel.Controls.Add(clearData);
            y += 42;

            lastBackup.Left = 8; lastBackup.Top = y; lastBackup.Width = 210; lastBackup.Height = 54;
            lastBackup.Text = "Last backup: never\r\nFolders: meshtastic / meshcore";
            settingsPanel.Controls.Add(lastBackup);
            y += 64;

            AddSection("MEMORY", ref y);
            Label memoryModeLabel = new Label();
            memoryModeLabel.Left = 8; memoryModeLabel.Top = y; memoryModeLabel.Width = 100; memoryModeLabel.Text = "Mode:";
            settingsPanel.Controls.Add(memoryModeLabel);
            memoryModeBox.Left = 118; memoryModeBox.Top = y; memoryModeBox.Width = 100; memoryModeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(memoryModeBox, "Low RAM", 50);
            AddOption(memoryModeBox, "Balanced", 150);
            AddOption(memoryModeBox, "High RAM", 500);
            SelectOption(memoryModeBox, 50);
            memoryModeBox.SelectedIndexChanged += new EventHandler(MemorySettingChanged);
            settingsPanel.Controls.Add(memoryModeBox);
            y += 36;

            sdLoggingEnabled.Left = 8; sdLoggingEnabled.Top = y; sdLoggingEnabled.Width = 210; sdLoggingEnabled.Height = 24;
            sdLoggingEnabled.Text = "Use SD for logs/stats";
            sdLoggingEnabled.Checked = true;
            sdLoggingEnabled.Click += new EventHandler(MemorySettingChanged);
            settingsPanel.Controls.Add(sdLoggingEnabled);
            y += 28;

            dataPath.Left = 8; dataPath.Top = y; dataPath.Width = 108; dataPath.Text = "\\Storage Card\\MeshPDA-CE\\data";
            settingsPanel.Controls.Add(dataPath);
            Button browseData = new Button();
            browseData.Left = 122; browseData.Top = y; browseData.Width = 42; browseData.Height = 26; browseData.Text = "...";
            browseData.Click += new EventHandler(BrowseDataClick);
            settingsPanel.Controls.Add(browseData);
            Button exeData = new Button();
            exeData.Left = 170; exeData.Top = y; exeData.Width = 48; exeData.Height = 26; exeData.Text = "EXE";
            exeData.Click += new EventHandler(UseExeDataClick);
            settingsPanel.Controls.Add(exeData);
            y += 34;

            memoryStatus.Left = 8; memoryStatus.Top = y; memoryStatus.Width = 210; memoryStatus.Height = 62;
            memoryStatus.Text = "RAM chat limit: 50.\r\nActive data: meshtastic";
            settingsPanel.Controls.Add(memoryStatus);
            y += 72;

            lowBatteryVoltage.Text = "3.4";

            BuildAppPreferenceSection(ref y);
            AddSection("SCREEN", ref y);
            Label themeLabel = new Label();
            themeLabel.Left = 8; themeLabel.Top = y; themeLabel.Width = 100; themeLabel.Text = "Theme:";
            settingsPanel.Controls.Add(themeLabel);
            screenThemeBox.Left = 118; screenThemeBox.Top = y; screenThemeBox.Width = 100; screenThemeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(screenThemeBox, "Dark", 0);
            AddOption(screenThemeBox, "Light", 1);
            // Append a stable value: existing saved Dark/Light choices retain
            // their meaning and fresh installations still default to Light.
            AddOption(screenThemeBox, "Field Amber", 2);
            SelectOption(screenThemeBox, 1);
            screenThemeBox.SelectedIndexChanged += new EventHandler(ScreenSettingChanged);
            settingsPanel.Controls.Add(screenThemeBox);
            y += 36;

            Label brightnessLabel = new Label();
            brightnessLabel.Left = 8; brightnessLabel.Top = y; brightnessLabel.Width = 100; brightnessLabel.Text = "App bright:";
            settingsPanel.Controls.Add(brightnessLabel);
            screenBrightnessBox.Left = 118; screenBrightnessBox.Top = y; screenBrightnessBox.Width = 100; screenBrightnessBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(screenBrightnessBox, "25%", 25);
            AddOption(screenBrightnessBox, "50%", 50);
            AddOption(screenBrightnessBox, "75%", 75);
            AddOption(screenBrightnessBox, "100%", 100);
            SelectOption(screenBrightnessBox, 100);
            screenBrightnessBox.SelectedIndexChanged += new EventHandler(ScreenSettingChanged);
            settingsPanel.Controls.Add(screenBrightnessBox);
            y += 36;

            Label fullscreenLabel = new Label();
            fullscreenLabel.Left = 8; fullscreenLabel.Top = y; fullscreenLabel.Width = 100; fullscreenLabel.Text = "Fullscreen:";
            settingsPanel.Controls.Add(fullscreenLabel);
            screenFullscreenBox.Left = 118; screenFullscreenBox.Top = y; screenFullscreenBox.Width = 100; screenFullscreenBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(screenFullscreenBox, "Off", 0);
            AddOption(screenFullscreenBox, "App only", 1);
            AddOption(screenFullscreenBox, "Hide bar", 2);
            SelectOption(screenFullscreenBox, 0);
            screenFullscreenBox.SelectedIndexChanged += new EventHandler(ScreenSettingChanged);
            settingsPanel.Controls.Add(screenFullscreenBox);
            y += 36;

            Label displayLabel = new Label();
            displayLabel.Left = 8; displayLabel.Top = y; displayLabel.Width = 100; displayLabel.Text = "Display:";
            settingsPanel.Controls.Add(displayLabel);
            screenDisplayModeBox.Left = 118; screenDisplayModeBox.Top = y; screenDisplayModeBox.Width = 100; screenDisplayModeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(screenDisplayModeBox, "Native", 0);
            AddOption(screenDisplayModeBox, "QVGA", 1);
            AddOption(screenDisplayModeBox, "VGA 480x640", 2);
            AddOption(screenDisplayModeBox, "PC test", 3);
            AddOption(screenDisplayModeBox, "Zebra WT41N0 320x240", 4);
            SelectOption(screenDisplayModeBox, 0);
            screenDisplayModeBox.SelectedIndexChanged += new EventHandler(ScreenSettingChanged);
            settingsPanel.Controls.Add(screenDisplayModeBox);
            y += 36;

            Label orientationLabel = new Label();
            orientationLabel.Left = 8; orientationLabel.Top = y; orientationLabel.Width = 100; orientationLabel.Text = "Orient:";
            settingsPanel.Controls.Add(orientationLabel);
            screenOrientationBox.Left = 118; screenOrientationBox.Top = y; screenOrientationBox.Width = 100; screenOrientationBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(screenOrientationBox, "Auto", 0);
            AddOption(screenOrientationBox, "Portrait", 1);
            AddOption(screenOrientationBox, "Landscape", 2);
            SelectOption(screenOrientationBox, 0);
            screenOrientationBox.SelectedIndexChanged += new EventHandler(ScreenSettingChanged);
            settingsPanel.Controls.Add(screenOrientationBox);
            y += 36;

            Label scaleLabel = new Label();
            scaleLabel.Left = 8; scaleLabel.Top = y; scaleLabel.Width = 100; scaleLabel.Text = "UI scale:";
            settingsPanel.Controls.Add(scaleLabel);
            screenScaleBox.Left = 118; screenScaleBox.Top = y; screenScaleBox.Width = 100; screenScaleBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(screenScaleBox, "Auto", 0);
            AddOption(screenScaleBox, "100%", 100);
            AddOption(screenScaleBox, "125%", 125);
            AddOption(screenScaleBox, "150%", 150);
            SelectOption(screenScaleBox, 0);
            screenScaleBox.SelectedIndexChanged += new EventHandler(ScreenSettingChanged);
            settingsPanel.Controls.Add(screenScaleBox);
            y += 36;

            Label screenHint = new Label();
            screenHint.Left = 8; screenHint.Top = y; screenHint.Width = 210; screenHint.Height = 72;
            screenHint.Text = "Native keeps PDA size. VGA/PC test can force window size for layout checks. Scale changes fonts only.";
            settingsPanel.Controls.Add(screenHint);
            y += 82;

            AddSection("REMOTE NODE", ref y);
            Button remoteReboot = new Button();
            remoteReboot.Left = 8; remoteReboot.Top = y; remoteReboot.Width = 210; remoteReboot.Height = 36; remoteReboot.Text = "[REBOOT] Radio";
            remoteReboot.Click += new EventHandler(RemoteRebootClick);
            settingsPanel.Controls.Add(remoteReboot);
            y += 42;

            Button remoteShutdown = new Button();
            remoteShutdown.Left = 8; remoteShutdown.Top = y; remoteShutdown.Width = 210; remoteShutdown.Height = 36; remoteShutdown.Text = "[POWER OFF] Radio";
            remoteShutdown.Click += new EventHandler(RemoteShutdownClick);
            settingsPanel.Controls.Add(remoteShutdown);
            y += 42;

            Button remoteConfig = new Button();
            remoteConfig.Left = 8; remoteConfig.Top = y; remoteConfig.Width = 210; remoteConfig.Height = 36; remoteConfig.Text = "[REFRESH] Reload config";
            remoteConfig.Click += new EventHandler(RemoteConfigClick);
            settingsPanel.Controls.Add(remoteConfig);
            y += 42;

            Button remoteFactory = new Button();
            remoteFactory.Left = 8; remoteFactory.Top = y; remoteFactory.Width = 210; remoteFactory.Height = 36; remoteFactory.Text = "[RESET] Factory config";
            remoteFactory.Click += new EventHandler(RemoteFactoryResetClick);
            settingsPanel.Controls.Add(remoteFactory);
            y += 44;

            Label remoteHint = new Label();
            remoteHint.Left = 8; remoteHint.Top = y; remoteHint.Width = 210; remoteHint.Height = 54;
            remoteHint.Text = "Remote actions affect the connected Meshtastic radio, not this PDA. Factory reset asks 1+1 first.";
            settingsPanel.Controls.Add(remoteHint);
            y += 64;

            CaptureSettingsLayout();
            EnsureProtocolDataFolders();
            RefreshMapDatasetList();
            RefreshSettingsLayout();
        }

        private void SettingsPanelResize(object sender, EventArgs e)
        {
            RefreshSettingsLayout();
        }

        private void BuildInfoSettingsSection(ref int y)
        {
            AddSection("INFO", ref y);

            infoVersion.Left = 8; infoVersion.Top = y; infoVersion.Width = 210; infoVersion.Height = 48;
            settingsPanel.Controls.Add(infoVersion);
            y += 54;

            infoChanges.Left = 8; infoChanges.Top = y; infoChanges.Width = 210; infoChanges.Height = 58;
            settingsPanel.Controls.Add(infoChanges);
            y += 64;

            infoHardware.Left = 8; infoHardware.Top = y; infoHardware.Width = 210; infoHardware.Height = 112;
            settingsPanel.Controls.Add(infoHardware);
            y += 118;

            infoStorage.Left = 8; infoStorage.Top = y; infoStorage.Width = 210; infoStorage.Height = 50;
            settingsPanel.Controls.Add(infoStorage);
            y += 56;

            infoInterfaces.Left = 8; infoInterfaces.Top = y; infoInterfaces.Width = 210; infoInterfaces.Height = 44;
            settingsPanel.Controls.Add(infoInterfaces);
            y += 50;

            Button refresh = new Button();
            refresh.Left = 8; refresh.Top = y; refresh.Width = 210; refresh.Height = 30; refresh.Text = "Refresh info";
            refresh.Click += new EventHandler(RefreshInfoClick);
            settingsPanel.Controls.Add(refresh);
            y += 40;

            RefreshInfoLabels();
        }

        private void AddSection(string title, ref int y)
        {
            Button section = new Button();
            section.Left = 6; section.Top = y; section.Width = 224; section.Height = 22;
            section.Text = "  " + title;
            section.Tag = title;
            section.ForeColor = uiBlue;
            section.BackColor = uiPanel;
            section.Click += new EventHandler(SettingsSectionClick);
            settingsPanel.Controls.Add(section);
            settingsSectionLabels.Add(section);
            y += 28;
        }

        private void SettingsSectionClick(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control == null || control.Tag == null) return;
            string title = control.Tag.ToString();
            selectedSettingsSection=title;
            if (expandedSettingsSection == title) expandedSettingsSection = "";
            else expandedSettingsSection = title;
            RefreshSettingsLayout(title);
        }

        private void CaptureSettingsLayout()
        {
            settingsSortedControls = null;
            settingsOriginalTop.Clear();
            settingsOriginalLeft.Clear();
            settingsOriginalWidth.Clear();
            foreach (Control control in settingsPanel.Controls)
            {
                settingsOriginalTop[control] = control.Top;
                settingsOriginalLeft[control] = control.Left;
                settingsOriginalWidth[control] = control.Width;
            }
        }

        private void RefreshSettingsLayout()
        {
            RefreshSettingsLayout("");
        }

        private void RefreshSettingsLayout(string focusSection)
        {
            // AutoScroll can call Resize while we are still moving the controls.
            // Finish this layout before starting the next one.
            if (settingsLayoutBusy) return;
            settingsLayoutBusy = true;
            try
            {
            settingsSectionTop.Clear();
            ArrayList controls = SortedSettingsControls();
            string currentSection = "";
            bool expanded = false;
            int y = 8;
            int lastRowTop = -1;
            int rowY = 0;
            int rowHeight = 0;
            int previousScroll = 0;
            try { previousScroll = Math.Abs(settingsPanel.AutoScrollPosition.Y); } catch { previousScroll = 0; }
            try { settingsPanel.AutoScrollPosition = new Point(0, 0); } catch { }

            int i;
            for (i = 0; i < controls.Count; i++)
            {
                Control control = (Control)controls[i];
                string sectionTitle = control.Tag as string;
                // AddSection owns header identity. A caption whitelist omitted
                // CLOCK / UTC and MY ADVERT, leaving invisible keyboard targets.
                bool isSection = settingsSectionLabels.Contains(control);
                if (sectionTitle == "PINNED")
                {
                    control.Visible = true;
                    LayoutSettingsControl(control, true);
                    if (control.Top != y) control.Top = y;
                    y += control.Height + 10;
                    lastRowTop = -1;
                    rowHeight = 0;
                    currentSection = "";
                    expanded = false;
                    continue;
                }
                if (isSection)
                {
                    if (expanded && lastRowTop >= 0) y = rowY + rowHeight + 8;
                    currentSection = sectionTitle;
                    bool available = IsSettingsSectionAvailable(currentSection);
                    expanded = available && expandedSettingsSection == currentSection;
                    control.Visible = available;
                    if (!available)
                    {
                        lastRowTop = -1;
                        rowHeight = 0;
                        continue;
                    }
                    LayoutSettingsControl(control, true);
                    if (control.Top != y) control.Top = y;
                    settingsSectionTop[currentSection]=y;
                    string caption = UiLanguage.Text((expanded ? "v  " : ">  ") + currentSection);
                    if (control.Text != caption) control.Text = caption;
                    y += 30;
                    lastRowTop = -1;
                    rowHeight = 0;
                    continue;
                }

                if (currentSection.Length == 0 || !expanded)
                {
                    control.Visible = false;
                    continue;
                }

                if (!IsSettingsControlProtocolVisible(control))
                {
                    control.Visible = false;
                    continue;
                }

                int originalTop = GetOriginalTop(control);
                if (lastRowTop != originalTop)
                {
                    if (lastRowTop >= 0) y = rowY + rowHeight + 6;
                    rowY = y;
                    rowHeight = 0;
                    lastRowTop = originalTop;
                }
                if (control.Top != rowY) control.Top = rowY;
                LayoutSettingsControl(control, false);
                control.Visible = true;
                if (control.Height > rowHeight) rowHeight = control.Height;
            }

            if (focusSection != null && focusSection.Length > 0)
                ScrollSettingsSectionIntoView(focusSection);
            else if (previousScroll > 0)
                TrySetSettingsScroll(previousScroll);
            if (!appPreferencesLoading) TranslateAppControls(settingsPanel.Controls);
            RefreshSettingsSelection();
            }
            finally { settingsLayoutBusy = false; }
        }

        private void ScrollSettingsSectionIntoView(string section)
        {
            if (section == null || section.Length == 0) return;
            foreach (Control control in settingsPanel.Controls)
            {
                string tag = control.Tag as string;
                if (tag == section && settingsSectionLabels.Contains(control) && control.Visible)
                {
                    TrySetSettingsScroll(Math.Max(0, control.Top - 4));
                    return;
                }
            }
        }

        private void TrySetSettingsScroll(int y)
        {
            try { settingsPanel.AutoScrollPosition = new Point(0, Math.Max(0, y)); }
            catch { }
        }

        private bool IsSettingsSectionAvailable(string section)
        {
            if (section == null || section.Length == 0) return true;
            if (activeProtocol == ProtocolMeshCore)
            {
                if (section == "NODE") return false;
                if (section == "POSITION") return false;
                if (section == "REMOTE NODE") return false;
                return true;
            }
            if (section == "CONTACTS") return false;
            if (section == "ROOMS") return false;
            if (section == "NETWORK / REGIONS") return false;
            if (section == "MY ADVERT (MeshCore)") return false;
            return true;
        }

        private bool IsSettingsSectionRendered(string section)
        {
            // Visible inherits the parent's state on CE; the layout cache also
            // works while SET is hidden and contains only displayed headers.
            return section != null && settingsSectionTop.Contains(section) &&
                IsSettingsSectionAvailable(section);
        }

        private bool IsSettingsControlProtocolVisible(Control control)
        {
            string tag = control == null ? null : control.Tag as string;
            if (tag == TagMeshtasticOnly) return activeProtocol != ProtocolMeshCore;
            if (tag == TagMeshCoreOnly) return activeProtocol == ProtocolMeshCore;
            return true;
        }

        private void LayoutSettingsControl(Control control, bool fullRow)
        {
            int baseLeft = GetOriginalLeft(control);
            int baseWidth = GetOriginalWidth(control);
            int contentLeft = GetSettingsContentLeft();
            int contentWidth = GetSettingsContentWidth();

            if (fullRow || baseWidth >= 200)
            {
                if (control.Left != contentLeft) control.Left = contentLeft;
                if (control.Width != contentWidth) control.Width = contentWidth;
                return;
            }

            int left = contentLeft + Math.Max(0, baseLeft - 8);
            int width = baseWidth;
            if (left + width > contentLeft + contentWidth)
                width = Math.Max(40, contentLeft + contentWidth - left);
            if (control.Left != left) control.Left = left;
            if (control.Width != width) control.Width = width;
        }

        private int GetSettingsContentWidth()
        {
            int panelWidth = settingsPanel.ClientSize.Width;
            if (panelWidth <= 0) panelWidth = settingsPanel.Width;
            int contentWidth = panelWidth - 24;
            if (contentWidth > 360) contentWidth = 360;
            if (contentWidth < 210) contentWidth = Math.Max(120, panelWidth - 16);
            return contentWidth;
        }

        private int GetSettingsContentLeft()
        {
            int panelWidth = settingsPanel.ClientSize.Width;
            if (panelWidth <= 0) panelWidth = settingsPanel.Width;
            int contentWidth = GetSettingsContentWidth();
            return Math.Max(4, (panelWidth - contentWidth) / 2);
        }

        private ArrayList SortedSettingsControls()
        {
            // Logical order is captured once and is independent of scrolling,
            // expansion, fonts and translated captions.
            if (settingsSortedControls != null) return settingsSortedControls;
            ArrayList list = new ArrayList();
            foreach (Control control in settingsPanel.Controls) list.Add(control);
            int i, j;
            for (i = 0; i < list.Count - 1; i++)
            {
                for (j = i + 1; j < list.Count; j++)
                {
                    Control a = (Control)list[i];
                    Control b = (Control)list[j];
                    if (GetOriginalTop(a) > GetOriginalTop(b))
                    {
                        object tmp = list[i];
                        list[i] = list[j];
                        list[j] = tmp;
                    }
                }
            }
            settingsSortedControls = list;
            return list;
        }

        private int GetOriginalTop(Control control)
        {
            object value = settingsOriginalTop[control];
            if (value is int) return (int)value;
            return control.Top;
        }

        private int GetOriginalLeft(Control control)
        {
            object value = settingsOriginalLeft[control];
            if (value is int) return (int)value;
            return control.Left;
        }

        private int GetOriginalWidth(Control control)
        {
            object value = settingsOriginalWidth[control];
            if (value is int) return (int)value;
            return control.Width;
        }

        private void RefreshInfoClick(object sender, EventArgs e)
        {
            RefreshInfoLabels();
        }

        private void RefreshInfoLabels()
        {
            infoVersion.Text = AppDisplayName + "\r\n" +
                AppChangeTitle + "\r\n" +
                "License: " + AppLicense + "  Build: " + AppBuildDate;

            infoChanges.Text =
                "- Advert: Zero Hop / Flood\r\n" +
                "- Hold sender: contact / message\r\n" +
                "- Channels / Rooms / map counts\r\n" +
                "- Meshtastic channel editor and PSK generation";

            infoHardware.Text =
                "OS: " + SafeText(GetOsText()) + "\r\n" +
                "Screen: " + ClientSize.Width.ToString() + "x" + ClientSize.Height.ToString() + "  " + GetDisplayProfileText() + "\r\n" +
                "Mode: " + GetDisplayModeText() + "\r\n" +
                SafeText(GetRamText()) + "\r\n" +
                SafeText(GetPowerText()) + "\r\n" +
                SafeText(GetLocalNodePowerText());

            infoStorage.Text = "Storage: " + SafeText(GetStorageText());
            infoInterfaces.Text = "Interfaces: " + SafeText(GetInterfacesText());
        }

        private static string SafeText(string text)
        {
            if (text == null || text.Length == 0) return "n/a";
            return text;
        }

        private static string GetOsText()
        {
            return "Windows Mobile / CE";
        }

        private static string GetDeviceModelText()
        {
            return "n/a";
        }

        private static string GetRamText()
        {
            try
            {
                MemoryStatus memory = new MemoryStatus();
                memory.dwLength = (uint)Marshal.SizeOf(typeof(MemoryStatus));
                GlobalMemoryStatus(ref memory);
                return "RAM: " + FormatBytes(memory.dwAvailPhys) + " free / " + FormatBytes(memory.dwTotalPhys) + " total (" + memory.dwMemoryLoad.ToString() + "%)";
            }
            catch
            {
                return "RAM: n/a";
            }
        }

        private void LogRamTelemetry(string reason, bool visible)
        {
            if (meshCoreRawStream != null) LogMeshCoreReaderTelemetry(reason);
            string text = "RAM " + reason + " " + GetRamText() +
                " managed_heap=" + GC.GetTotalMemory(false).ToString() +
                " contacts=" + meshCoreContactIds.Count.ToString() +
                " rows=" + meshCoreContactRowIds.Count.ToString() +
                " view=" + nodeViewCache.Count.ToString() +
                " nodes=" + nodeItemsByNumber.Count.ToString() +
                " mcq=" + meshCoreCommandQueue.Count.ToString() +
                " maps=" + mapTileCache.Count.ToString() +
                " raw_active=" + (meshCoreRawStream != null ? "1" : "0") +
                " raw_tx=" + meshCoreRawTxBytes.ToString() +
                " raw_rx=" + meshCoreRawRxBytes.ToString() +
                " bridge_tx=" + bridgePdaToM5Bytes.ToString() +
                " bridge_rx=" + bridgeM5ToPdaBytes.ToString();
            if (activeProtocol == ProtocolMeshtastic) text += " radio=" + radio.Diagnostics;
            if (visible) AppendRawLog(text);
            else AppendRawLogFileOnly(text);
        }

        private void LogStartupContext()
        {
            string context = "RUNTIME";
            // Leave OperatingSystem.VersionString alone on Windows Mobile.
            // .NET CF lacks it, and even a guarded call can fail at startup/JIT.
            try { context += " clr=" + Environment.Version.ToString(); } catch { }
            try { context += " app=" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(); } catch { }
            try { context += " screen=" + ClientSize.Width.ToString() + "x" + ClientSize.Height.ToString(); } catch { }
            context += " " + GetRamText().Replace("RAM: ", "ram=").Replace(" free / ", " free/").Replace(" total (", " total/").Replace("%)", "%");
            context += " " + GetPowerText().Replace("Power: ", "pda_power=");
            AppendRawLogFileOnly(context);

            string storage = FindStorageCardPath();
            bool storageReady = false;
            try { storageReady = Directory.Exists(storage); } catch { }
            AppendRawLogFileOnly("STORAGE sd_root=" + storage + " exists=" + (storageReady ? "1" : "0") +
                " log=" + (devSessionLogReady ? "ready" : "unavailable") +
                " disks=" + GetStorageText().Replace("\r\n", "; "));
        }

        private void LogRamTelemetryPeriodic(string reason)
        {
            if (DateTime.Now < nextRamTelemetryLog) return;
            nextRamTelemetryLog = DateTime.Now.AddSeconds(15);
            LogRamTelemetry(reason, false);
        }

        private static string GetPowerText()
        {
            try
            {
                SystemPowerStatusEx power = new SystemPowerStatusEx();
                if (!GetSystemPowerStatusEx(ref power, true)) return "Power: n/a";
                string ac = "unknown";
                if (power.ACLineStatus == 0) ac = "battery";
                else if (power.ACLineStatus == 1) ac = "charging/AC";

                string percent = power.BatteryLifePercent == 255 ? "n/a" : power.BatteryLifePercent.ToString() + "%";
                return "Power: " + ac + ", batt " + percent;
            }
            catch
            {
                return "Power: n/a";
            }
        }

        private string GetLocalNodePowerText()
        {
            NodeInfo node = localNodeInfo;
            if (node == null) return "Node power: n/a";
            string battery = GetBatteryText(node);
            string voltage = node.VoltageText == null ? "" : node.VoltageText.Trim();
            string text = "Node power: ";
            if (battery.Length > 0 && battery != "-") text += battery;
            else text += "n/a";
            if (voltage.Length > 0) text += " / " + voltage;
            return text;
        }

        private static string GetStorageText()
        {
            string text = "App: " + FormatDiskInfo(GetAppFolder()) + "\r\n";
            text += "SD: " + FormatDiskInfo(FindStorageCardPath());
            return text;
        }

        private static string GetInterfacesText()
        {
            string text = "IP: " + GetIpAddressesText() + "\r\n";
            text += "WiFi/BT: adapter type n/a\r\n";
            text += "COM/USB: manual / n/a";
            return text;
        }

        private static string GetIpAddressesText()
        {
            return "n/a";
        }

        private static string FindStorageCardPath()
        {
            // Dolphin sometimes calls its SD card Storage Card2. Check that too,
            // or diagnostics may quietly end up on the wrong storage device.
            string[] roots = new string[] { "\\Storage Card2", "\\Storage Card", "\\SD Card", "\\CF Card", "\\Mounted Volume" };
            int i;
            for (i = 0; i < roots.Length; i++)
            {
                try { if (Directory.Exists(roots[i])) return roots[i]; }
                catch { }
            }
            return "\\Storage Card";
        }

        private static string FormatDiskInfo(string path)
        {
            try
            {
                if (path == null || path.Length == 0) return "n/a";
                ulong free;
                ulong total;
                ulong totalFree;
                if (GetDiskFreeSpaceEx(path, out free, out total, out totalFree))
                    return FormatBytes(free) + " free / " + FormatBytes(total);
                if (Directory.Exists(path)) return "exists, free n/a";
            }
            catch { }
            return "n/a";
        }

        private static string FormatBytes(ulong bytes)
        {
            double value = (double)bytes;
            if (value >= 1073741824.0) return (value / 1073741824.0).ToString("0.0") + " GB";
            if (value >= 1048576.0) return (value / 1048576.0).ToString("0.0") + " MB";
            if (value >= 1024.0) return (value / 1024.0).ToString("0.0") + " KB";
            return bytes.ToString() + " B";
        }

        private static string GetAppFolder()
        {
            string folder = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            if (folder == null) return "";
            if (StartsWithIgnoreCase(folder, "file:\\")) folder = folder.Substring(6);
            return folder;
        }

        private void FillRegionBox()
        {
            AddOption(regionBox, "UNSET", 0);
            AddOption(regionBox, "US", 1);
            AddOption(regionBox, "EU_433", 2);
            AddOption(regionBox, "EU_868", 3);
            AddOption(regionBox, "CN", 4);
            AddOption(regionBox, "JP", 5);
            AddOption(regionBox, "ANZ", 6);
            AddOption(regionBox, "KR", 7);
            AddOption(regionBox, "TW", 8);
            AddOption(regionBox, "RU", 9);
            AddOption(regionBox, "IN", 10);
            AddOption(regionBox, "NZ_865", 11);
            AddOption(regionBox, "TH", 12);
            AddOption(regionBox, "LORA_24", 13);
            AddOption(regionBox, "UA_433", 14);
            AddOption(regionBox, "UA_868", 15);
            AddOption(regionBox, "MY_433", 16);
            AddOption(regionBox, "MY_919", 17);
            AddOption(regionBox, "SG_923", 18);
            AddOption(regionBox, "PH_433", 19);
            AddOption(regionBox, "PH_868", 20);
            AddOption(regionBox, "PH_915", 21);
            AddOption(regionBox, "ANZ_433", 22);
            AddOption(regionBox, "KZ_433", 23);
            AddOption(regionBox, "KZ_863", 24);
            AddOption(regionBox, "NP_865", 25);
            AddOption(regionBox, "BR_902", 26);
            AddOption(regionBox, "ITU1_2M", 27);
            AddOption(regionBox, "ITU2_2M", 28);
            AddOption(regionBox, "EU_866", 29);
            AddOption(regionBox, "EU_874", 30);
            AddOption(regionBox, "EU_917", 31);
            AddOption(regionBox, "EU_N_868", 32);
            AddOption(regionBox, "ITU3_2M", 33);
            AddOption(regionBox, "ITU1_70CM", 34);
            AddOption(regionBox, "ITU2_70CM", 35);
            AddOption(regionBox, "ITU3_70CM", 36);
            AddOption(regionBox, "ITU2_125CM", 37);
            SelectOption(regionBox, 3);
        }

        private void FillRoleBox()
        {
            AddOption(roleBox, "CLIENT", 0);
            AddOption(roleBox, "CLIENT_MUTE", 1);
            AddOption(roleBox, "ROUTER", 2);
            AddOption(roleBox, "ROUTER_CLIENT", 3);
            AddOption(roleBox, "REPEATER", 4);
            AddOption(roleBox, "TRACKER", 5);
            AddOption(roleBox, "SENSOR", 6);
            AddOption(roleBox, "TAK", 7);
            AddOption(roleBox, "CLIENT_HIDDEN", 8);
            AddOption(roleBox, "LOST_FOUND", 9);
            AddOption(roleBox, "TAK_TRACKER", 10);
            AddOption(roleBox, "ROUTER_LATE", 11);
            AddOption(roleBox, "CLIENT_BASE", 12);
            SelectOption(roleBox, 0);
        }

        private void FillModemPresetBox()
        {
            AddOption(modemPresetBox, "LONG_FAST", 0);
            AddOption(modemPresetBox, "LONG_SLOW", 1);
            AddOption(modemPresetBox, "VERY_LONG_SLOW", 2);
            AddOption(modemPresetBox, "MEDIUM_SLOW", 3);
            AddOption(modemPresetBox, "MEDIUM_FAST", 4);
            AddOption(modemPresetBox, "SHORT_SLOW", 5);
            AddOption(modemPresetBox, "SHORT_FAST", 6);
            AddOption(modemPresetBox, "LONG_MODERATE", 7);
            AddOption(modemPresetBox, "SHORT_TURBO", 8);
            SelectOption(modemPresetBox, 0);
        }

        private void FillMaxHopsBox()
        {
            AddOption(maxHopsBox, "1", 1);
            AddOption(maxHopsBox, "2", 2);
            AddOption(maxHopsBox, "3", 3);
            AddOption(maxHopsBox, "4", 4);
            AddOption(maxHopsBox, "5", 5);
            AddOption(maxHopsBox, "6", 6);
            AddOption(maxHopsBox, "7", 7);
            SelectOption(maxHopsBox, 3);
        }

        private static void AddOption(ComboBox box, string text, int value)
        {
            box.Items.Add(new OptionItem(text, value));
        }

        private static bool SelectOption(ComboBox box, int value)
        {
            int i;
            for (i = 0; i < box.Items.Count; i++)
                if (((OptionItem)box.Items[i]).Value == value) { box.SelectedIndex = i; return true; }
            if (box.Items.Count > 0) box.SelectedIndex = 0;
            return false;
        }

        private static void AddPlaceholder(Panel panel, string text)
        {
            Label label = new Label();
            label.Dock = DockStyle.Fill;
            label.Text = text;
            panel.Controls.Add(label);
        }

        private void TryLoadAppIcon()
        {
            try
            {
                string appFolder = GetAppFolder();
                string iconFile = Path.Combine(appFolder, "MeshPDACE_icon_simple_32.ico");
                if (!File.Exists(iconFile)) iconFile = Path.Combine(Path.Combine(appFolder, "Assets"), "MeshPDACE_icon_simple_32.ico");
                if (File.Exists(iconFile))
                {
                    FileStream stream = new FileStream(iconFile, FileMode.Open, FileAccess.Read);
                    try { Icon = new Icon(stream); }
                    finally { stream.Close(); }
                }
            }
            catch { }
        }

        private void ApplyTheme()
        {
            UpdateUiFonts();
            UpdateUiColors();
            BackColor = uiBg;
            ForeColor = uiText;
            TrySetFont(this, uiFont);
            ApplyThemeTo(Controls);
            nodes.BackColor = uiBg;
            nodes.ForeColor = uiText;
            nodesCanvas.BackColor = uiBg;
            channelList.BackColor = uiBg;
            channelList.ForeColor = uiText;
            channelPanel.BackColor = uiBg;
            channelDetails.BackColor = uiPanel;
            channelDetails.ForeColor = uiText;
            channels.BackColor = uiBg;
            channels.ForeColor = uiText;
            chatTabsPanel.BackColor = uiPanel;
            chatChannelInfo.BackColor = uiBg;
            chatChannelInfo.ForeColor = uiMuted;
            chatTarget.BackColor = uiBg;
            chatTargetPanel.BackColor = uiBg;
            chatTarget.ForeColor = uiMuted;
            chatMessages.BackColor = uiBg;
            chatMessages.ForeColor = uiText;
            chatCanvas.BackColor = uiBg;
            settingsPanel.BackColor = uiBg;
            connectPanel.BackColor = uiBg;
            devPanel.BackColor = uiBg;
            nodesPanel.BackColor = uiBg;
            chatPanel.BackColor = uiBg;
            reconnectPanel.BackColor = uiPanel;
            reconnectText.BackColor = uiPanel;
            reconnectText.ForeColor = uiText;
            nodeBottomPanel.BackColor = uiPanel;
            nodeMsgPanel.BackColor = uiPanel;
            nodePingPanel.BackColor = uiPanel;
            nodeDetails.BackColor = uiPanel;
            nodeDetails.ForeColor = uiText;
            nodePingResult.BackColor = uiPanel;
            nodePingResult.ForeColor = uiMuted;
            devLocalInfo.BackColor = uiBg;
            devLocalInfo.ForeColor = uiText;
            devTelemetry.BackColor = uiBg;
            devTelemetry.ForeColor = uiMuted;
            status.ForeColor = uiText;
            localNode.ForeColor = uiBlue;
            Color overviewBack = IsLightTheme() ? Color.White : uiPanel;
            overviewPanel.BackColor = overviewBack;
            overviewStatusDot.BackColor = overviewBack;
            overviewStatus.BackColor = overviewBack;
            overviewNodes.BackColor = overviewBack;
            overviewBattery.BackColor = overviewBack;
            overviewBatteryIcon.BackColor = overviewBack;
            overviewPdaBattery.BackColor = overviewBack;
            overviewClock.BackColor = overviewBack;
            TrySetFont(overviewStatus, uiFontBold);
            TrySetFont(overviewNodes, uiFontBold);
            TrySetFont(overviewBattery, uiFontBold);
            TrySetFont(overviewPdaBattery, uiFontBold);
            TrySetFont(overviewClock, uiFontBold);
            LayoutOverviewPanel();
            easterEggPanel.BackColor = Color.Black;
            mapPanel.BackColor = uiBg;
            chatCanvas.Invalidate();
            mapPanel.Invalidate();
            overviewPanel.Invalidate();
            overviewStatusDot.Invalidate();
            overviewBatteryIcon.Invalidate();
            UpdatePdaOverview();
            nodeBottomPanel.Invalidate();
            nodesCanvas.Invalidate();
            RefreshMenuSelection(GetVisibleContentPanel());
            chatMainTab.ForeColor = activeChatTab == 0 ? uiAccentText : uiMuted;
            chatPrivateTab.ForeColor = activeChatTab == 1 ? uiAccentText : uiMuted;
            chatAdminTab.ForeColor = activeChatTab == 2 ? uiAccentText : uiMuted;
            chatMainTab.BackColor = activeChatTab == 0 ? uiBlue : uiPanel;
            chatPrivateTab.BackColor = activeChatTab == 1 ? uiBlue : uiPanel;
            chatAdminTab.BackColor = activeChatTab == 2 ? uiBlue : uiPanel;
            nodeInfoTab.ForeColor = nodeDetailMode == "Info" ? uiAccentText : uiMuted;
            nodeMsgTab.ForeColor = nodeDetailMode == "Msg" ? uiAccentText : uiMuted;
            nodePingTab.ForeColor = nodeDetailMode == "Ping" ? uiAccentText : uiMuted;
            nodeInfoTab.BackColor = nodeDetailMode == "Info" ? uiBlue : uiBg;
            nodeMsgTab.BackColor = nodeDetailMode == "Msg" ? uiBlue : uiBg;
            nodePingTab.BackColor = nodeDetailMode == "Ping" ? uiBlue : uiBg;
            RefreshSettingsSelection();
            // Buffered DEV rows cache colors; rebuild them on a palette change.
            devLayoutDirty = true;
            if (devPanel.Visible) RefreshFixedDevLayout();
            meshCoreChannelsPanel.Invalidate();
        }

        private void UpdateUiFonts()
        {
            OptionItem scale = screenScaleBox.SelectedItem as OptionItem;
            int percent = scale == null ? 0 : scale.Value;
            float size = 8;
            if (percent == 125) size = 9;
            else if (percent == 150) size = 10;
            if (smallDisplayProfile)
            {
                size = 7;
                if (percent == 125) size = 8;
                else if (percent == 150) size = 9;
            }

            try
            {
                uiFont = new Font("Tahoma", size, FontStyle.Regular);
                uiFontBold = new Font("Tahoma", size, FontStyle.Bold);
                uiMapFont = new Font("Tahoma", smallDisplayProfile ? size + 1 : size + 1, FontStyle.Bold);
                uiLargeFont = new Font("Tahoma", smallDisplayProfile ? size + 2 : size + 4, FontStyle.Bold);
                terminalFont = new Font("Courier New", size, FontStyle.Bold);
            }
            catch
            {
                try
                {
                    uiFont = new Font("Tahoma", 8, FontStyle.Regular);
                    uiFontBold = new Font("Tahoma", 8, FontStyle.Bold);
                    uiMapFont = new Font("Tahoma", 9, FontStyle.Bold);
                    uiLargeFont = new Font("Tahoma", 12, FontStyle.Bold);
                    terminalFont = new Font("Courier New", 8, FontStyle.Bold);
                }
                catch { }
            }
        }

        private void MenuPanelPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = ((Control)sender).ClientRectangle;
            g.Clear(uiBg);
            g.DrawLine(new Pen(uiBorder), 0, 0, rect.Width, 0);
            int w = rect.Width / 5;
            int i;
            for (i = 1; i < 5; i++)
                g.DrawLine(new Pen(uiBorder), i * w, 4, i * w, rect.Height - 2);
        }

        private void ContentPanelPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = ((Control)sender).ClientRectangle;
            // CE can leave pixels from the buffered CONTACT canvas behind a
            // newly shown native SET panel; paint the complete SET background.
            if (sender == settingsPanel) g.Clear(uiBg);
            g.DrawRectangle(new Pen(uiBorder), 3, 3, rect.Width - 7, rect.Height - 7);
        }

        private void CardPanelPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = ((Control)sender).ClientRectangle;
            g.Clear(uiPanel);
            g.DrawLine(new Pen(uiBorder), 0, 0, rect.Width, 0);
            g.DrawRectangle(new Pen(uiBorder), 4, 32, rect.Width - 9, rect.Height - 37);
        }

        private void OverviewPanelPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = overviewPanel.ClientRectangle;
            g.Clear(IsLightTheme() ? Color.White : uiPanel);
            if (!IsLightTheme()) DrawPill(g, 4, 4, rect.Width - 8, 28);
            if (IsLightTheme())
            {
                int[] separators = new int[] { overviewNodes.Left - 8, overviewBattery.Left - 8, overviewPdaBattery.Left - 8, overviewClock.Left - 8 };
                int i;
                Pen sepPen = new Pen(uiBorder);
                for (i = 0; i < separators.Length; i++)
                {
                    if (separators[i] > 42 && separators[i] < rect.Width - 20)
                        g.DrawLine(sepPen, separators[i], 7, separators[i], rect.Height - 8);
                }
            }
            g.DrawLine(new Pen(uiBorder), 0, rect.Height - 1, rect.Width, rect.Height - 1);
        }

        private void OverviewStatusDotPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color background = overviewStatusDot.Parent == null ? uiPanel : overviewStatusDot.Parent.BackColor;
            overviewStatusDot.BackColor = background;
            g.Clear(background);
            Color dotColor = overviewStatus.ForeColor;
            string state = overviewStatus.Text == null ? "" : overviewStatus.Text.ToUpper();
            if (state == "ON" || state == "DEMO") dotColor = uiGreen;
            else if (state == "RCN") dotColor = uiYellow;
            else if (state == "OFF") dotColor = uiRed;
            Brush brush = new SolidBrush(dotColor);
            int size = Math.Min(overviewStatusDot.Width, overviewStatusDot.Height) - 3;
            if (size < 10) size = 10;
            int left = (overviewStatusDot.Width - size) / 2;
            int top = (overviewStatusDot.Height - size) / 2;
            g.FillEllipse(brush, left, top, size, size);
            g.DrawEllipse(new Pen(IsLightTheme() ? uiBorder : dotColor), left, top, size, size);
        }

        private void OverviewBatteryIconPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(overviewBatteryIcon.Parent == null ? uiPanel : overviewBatteryIcon.Parent.BackColor);
            DrawBatteryIcon(g, 1, 4, 28, 13, overviewBatteryPercent, overviewBatteryPowered);
        }

        private void DrawBatteryIcon(Graphics g, int x, int y, int w, int h, int percent, bool powered)
        {
            Pen border = new Pen(uiBorder);
            g.DrawRectangle(border, x, y, w, h);
            g.FillRectangle(new SolidBrush(uiBorder), x + w + 1, y + 4, 2, h - 8);

            Color fillColor = BatteryPercentColor(percent, powered);
            int bars = BatteryBarsFromPercent(percent, powered);
            int barWidth = 4;
            int gap = 2;
            int startX = x + 3;
            int i;
            for (i = 0; i < 4; i++)
            {
                Rectangle bar = new Rectangle(startX + i * (barWidth + gap), y + 3, barWidth, h - 5);
                g.DrawRectangle(new Pen(uiBorder), bar);
                if (i < bars) g.FillRectangle(new SolidBrush(fillColor), bar.X + 1, bar.Y + 1, bar.Width - 1, bar.Height - 1);
            }

            if (powered)
            {
                Pen plugPen = new Pen(uiBlue);
                g.DrawLine(plugPen, x + 12, y + 1, x + 8, y + 8);
                g.DrawLine(plugPen, x + 8, y + 8, x + 14, y + 8);
                g.DrawLine(plugPen, x + 14, y + 8, x + 10, y + h + 1);
            }
        }

        private Color BatteryPercentColor(int percent, bool powered)
        {
            if (powered) return uiBlue;
            if (percent < 0) return uiMuted;
            if (percent <= 15) return uiRed;
            if (percent <= 35) return uiYellow;
            if (percent <= 65) return Color.FromArgb(95, 210, 100);
            return uiGreen;
        }

        private static int BatteryBarsFromPercent(int percent, bool powered)
        {
            if (powered) return 4;
            if (percent < 0) return 0;
            if (percent <= 4) return 0;
            if (percent <= 15) return 1;
            if (percent <= 35) return 2;
            if (percent <= 65) return 3;
            return 4;
        }

        private void DrawPill(Graphics g, int x, int y, int w, int h)
        {
            Brush fill = new SolidBrush(IsLightTheme() || IsFieldAmberTheme() ? uiInputBg : Color.FromArgb(16, 24, 33));
            Pen border = new Pen(uiBorder);
            g.FillRectangle(fill, x, y, w, h);
            g.DrawRectangle(border, x, y, w - 1, h - 1);
        }

        private void ScreenSettingChanged(object sender, EventArgs e)
        {
            // InitializeAppPreferences applies all restored screen values once
            // after loading; per-control callbacks must not navigate meanwhile.
            if (appPreferencesLoading) return;
            bool choosingProtocol = protocolChooserPanel.Visible;
            ApplyTheme();
            ApplyScreenMode();
            if (choosingProtocol) ShowProtocolChooser();
            else ShowPanel(GetVisibleContentPanel());
            RefreshInfoLabels();
        }

        private void OverviewTimerTick(object sender, EventArgs e)
        {
            CheckBridgeNodeHeartbeat();
            UpdatePdaOverview();
            MaybePollMeshCoreInbox();
            FlushMeshCoreContactStoreIfDue(false);
        }

        private void RamTelemetryTimerTick(object sender, EventArgs e)
        {
            LogRamTelemetryPeriodic(IsTransportActive() ? "periodic connected" : "periodic");
        }

        private void KeepAwakeTimerTick(object sender, EventArgs e)
        {
            if (keepAwakeConnectedBox.Checked && IsTransportActive())
                TryResetSystemIdleTimer();

            if (bridgeAutoReconnectWanted && DateTime.Now >= nextBridgeAutoReconnect)
                TryBridgeDataAutoReconnect();
        }

        private void MainFormActivated(object sender, EventArgs e)
        {
            TryResetSystemIdleTimer();
            if (powerSuspendActive) HandlePowerResume("activated");
            if (bridgeAutoReconnectWanted && DateTime.Now >= nextBridgeAutoReconnect)
                TryBridgeDataAutoReconnect();
        }

        private void MainFormDeactivated(object sender, EventArgs e)
        {
            SaveAppPreferences();
            // Some WM 5/6 runtimes lack the desktop WndProc power notifications.
            // Deactivate might mean sleep, but a CE message box causes it too.
            // Keep the transport open here; the reader detects a dropped socket,
            // and Activated gives the usual reconnect logic another turn.
            if (!shuttingDown && IsTransportActive())
            {
                powerSuspendActive = true;
                powerResumeReconnectWanted = !demoMode;
                lastPowerEventAt = DateTime.Now;
                lastPowerEvent = "deactivated";
                AppendRawLogFileOnly("POWER form deactivated; transport preserved");
            }
        }

        private bool IsTransportActive()
        {
            if (meshCoreRawStream != null) return true;
            string text = overviewStatus.Text == null ? "" : overviewStatus.Text.ToUpper();
            return text == "ON" || text == "RCN" || text == "DEMO";
        }

        private void TryResetSystemIdleTimer()
        {
            try { SystemIdleTimerReset(); } catch { }
        }

        private void HandlePowerSuspend()
        {
            if (shuttingDown || powerSuspendActive) return;
            powerSuspendActive = true;
            powerResumeReconnectWanted = !demoMode && IsTransportActive();
            lastPowerEventAt = DateTime.Now;
            lastPowerEvent = "suspend";
            AppendRawLog("POWER suspend active=" + (powerResumeReconnectWanted ? "1" : "0"));

            // A stale TCP socket is worse than no socket after WM resumes.
            // Closing only the raw MeshCore leg is fast and lets the common
            // reconnect path rebuild the bridge session cleanly on wake.
            if (meshCoreRawStream != null)
            {
                bridgeAutoReconnectWanted = powerResumeReconnectWanted;
                try { StopMeshCoreRawSession(false); } catch { }
            }
        }

        private void HandlePowerResume(string source)
        {
            if (shuttingDown) return;
            bool hadPotentialSuspend = powerSuspendActive && powerResumeReconnectWanted;
            bool transportAlive = meshCoreRawStream != null;
            if (!transportAlive && activeProtocol == ProtocolMeshtastic)
                transportAlive = !IsRadioOfflineStatus(radio.Status);
            bool reconnect = hadPotentialSuspend && !transportAlive;
            powerSuspendActive = false;
            powerResumeReconnectWanted = false;
            lastPowerEventAt = DateTime.Now;
            lastPowerEvent = "resume " + source;
            TryResetSystemIdleTimer();
            AppendRawLog("POWER resume " + source + " reconnect=" + (reconnect ? "1" : "0"));
            if (!reconnect) return;
            bridgeAutoReconnectWanted = true;
            bridgeAutoReconnectAttempt = 0;
            // Give Wi-Fi time to find its feet before opening TCP again.
            // The ants deny everything. Reconnecting.
            nextBridgeAutoReconnect = DateTime.Now.AddSeconds(3);
            status.Text = "Wake - reconnecting";
            UpdateOverviewStatus("RCN");
        }

        private void TryBridgeDataAutoReconnect()
        {
            if (shuttingDown || demoMode)
            {
                bridgeAutoReconnectWanted = false;
                return;
            }
            bridgeAutoReconnectWanted = false;
            bridgeAutoReconnectAttempt++;
            AppendRawLog("RECONNECT try " + bridgeAutoReconnectAttempt.ToString());

            if (activeProtocol != ProtocolMeshCore)
            {
                if (GetConnectMode() == 2 || GetConnectMode() == 6)
                {
                    ConnectMeshtasticBridgeSerial(GetConnectMode());
                    return;
                }
                if (GetConnectMode() == 3 && !PrepareBridgeBleConnection()) return;
                int radioPort = ParsePortOrDefault(portBox.Text, 4403);
                if (GetConnectMode() == 1 || GetConnectMode() == 3)
                {
                    host.Text = bridgeIp.Text;
                    portBox.Text = bridgePort.Text;
                    radioPort = ParsePortOrDefault(portBox.Text, 4403);
                }
                try
                {
                    radio.Start(host.Text.Trim(), radioPort, GetConnectMode() != 3);
                    status.Text = "Meshtastic reconnecting";
                    UpdateOverviewStatus("RCN");
                    bridgeAutoReconnectAttempt = 0;
                    return;
                }
                catch (Exception ex)
                {
                    AppendRawLog("RECONNECT radio failed " + SafeExceptionText(ex));
                }
            }
            else
            {
                int mode = GetConnectMode();
                if (mode == 6)
                {
                    if (TryReconnectMeshCoreBridgeBtBle())
                    {
                        status.Text = "MeshCore Bluetooth reconnecting";
                        UpdateOverviewStatus("RCN");
                        bridgeAutoReconnectAttempt = 0;
                        return;
                    }
                }
                else
                {
                    if (mode == 3)
                    {
                        host.Text = bridgeIp.Text;
                        portBox.Text = bridgePort.Text;
                    }
                    else if (mode == 4)
                    {
                        ApplyPcUsbProxyDefaults();
                    }
                    int fallbackPort = mode == 4 || mode == 5 ? 4404 : 4403;
                    if (StartMeshCoreRawSession(host.Text.Trim(), ParsePortOrDefault(portBox.Text, fallbackPort), "reconnect"))
                    {
                        // TCP connect runs off the UI thread. The AppStart reply,
                        // not the socket alone, verifies the companion link.
                        return;
                    }
                }
            }

            int delay = 8 + bridgeAutoReconnectAttempt * 5;
            if (delay > 30) delay = 30;
            nextBridgeAutoReconnect = DateTime.Now.AddSeconds(delay);
            bridgeAutoReconnectWanted = true;
            status.Text = "Reconnect pending " + delay.ToString() + "s";
            UpdateOverviewStatus("RCN");
        }

        private void QueueMeshCoreBridgeReconnect(string reason, int minimumDelaySeconds)
        {
            if (shuttingDown || demoMode || activeProtocol != ProtocolMeshCore) return;

            if (bridgeAutoReconnectWanted)
            {
                AppendRawLog("MESHCORE reconnect already queued " + reason);
                return;
            }

            int delay = 8 + bridgeAutoReconnectAttempt * 5;
            if (delay < minimumDelaySeconds) delay = minimumDelaySeconds;
            if (delay > 30) delay = 30;
            bridgeAutoReconnectWanted = true;
            nextBridgeAutoReconnect = DateTime.Now.AddSeconds(delay);
            status.Text = "Reconnect pending " + delay.ToString() + "s";
            AppendRawLog("MESHCORE reconnect queued " + delay.ToString() + "s " + reason);
            UpdateOverviewStatus("RCN");
        }

        private void UpdatePdaOverview()
        {
            overviewClock.Text = DateTime.Now.ToString("HH:mm");
            try
            {
                SystemPowerStatusEx power = new SystemPowerStatusEx();
                if (!GetSystemPowerStatusEx(ref power, true))
                {
                    overviewPdaBattery.Text = "PDA --";
                    overviewPdaBattery.ForeColor = uiMuted;
                    return;
                }
                string text = "PDA ";
                if (power.BatteryLifePercent == 255) text += "--";
                else text += power.BatteryLifePercent.ToString() + "%";
                if (power.ACLineStatus == 1) text += " AC";
                overviewPdaBattery.Text = text;
                overviewPdaBattery.ForeColor = power.ACLineStatus == 1 ? uiBlue : BatteryPercentColor(power.BatteryLifePercent == 255 ? -1 : power.BatteryLifePercent, false);
            }
            catch
            {
                overviewPdaBattery.Text = "PDA --";
                overviewPdaBattery.ForeColor = uiMuted;
            }
        }

        private void ApplyScreenMode()
        {
            ApplyDisplayMode();

            OptionItem item = screenFullscreenBox.SelectedItem as OptionItem;
            int mode = item == null ? 0 : item.Value;
            bool enabled = mode > 0;
            try
            {
                FormBorderStyle = enabled ? FormBorderStyle.None : FormBorderStyle.FixedSingle;
                WindowState = enabled ? FormWindowState.Maximized : FormWindowState.Normal;
            }
            catch { }

            try
            {
                if (mode == 2)
                {
                    SHFullScreen(Handle, SHFS_HIDETASKBAR | SHFS_HIDESIPBUTTON | SHFS_HIDESTARTICON);
                    screenFullScreenApplied = true;
                }
                else if (screenFullScreenApplied)
                {
                    SHFullScreen(Handle, SHFS_SHOWTASKBAR | SHFS_SHOWSIPBUTTON | SHFS_SHOWSTARTICON);
                    screenFullScreenApplied = false;
                }
            }
            catch
            {
                screenFullScreenApplied = false;
            }
        }

        private void ApplyDisplayMode()
        {
            OptionItem display = screenDisplayModeBox.SelectedItem as OptionItem;
            int mode = display == null ? 0 : display.Value;
            if (mode == 0) return;

            int width = 240;
            int height = 320;
            if (mode == 2)
            {
                width = 480;
                height = 640;
            }
            else if (mode == 3)
            {
                width = 480;
                height = 640;
            }
            else if (mode == 4)
            {
                width = 320;
                height = 240;
            }

            OptionItem orientation = screenOrientationBox.SelectedItem as OptionItem;
            int orient = orientation == null ? 0 : orientation.Value;
            if (orient == 2)
            {
                int tmp = width;
                width = height;
                height = tmp;
            }

            try
            {
                OptionItem full = screenFullscreenBox.SelectedItem as OptionItem;
                int fullMode = full == null ? 0 : full.Value;
                if (fullMode == 0)
                {
                    WindowState = FormWindowState.Normal;
                    FormBorderStyle = FormBorderStyle.FixedSingle;
                    Width = width;
                    Height = height;
                }
            }
            catch { }
        }

        private string GetDisplayModeText()
        {
            OptionItem display = screenDisplayModeBox.SelectedItem as OptionItem;
            OptionItem orientation = screenOrientationBox.SelectedItem as OptionItem;
            OptionItem scale = screenScaleBox.SelectedItem as OptionItem;
            string displayText = display == null ? "Native" : display.Text;
            string orientText = orientation == null ? "Auto" : orientation.Text;
            string scaleText = scale == null ? "Auto" : scale.Text;
            return displayText + " / " + orientText + " / " + scaleText;
        }

        private string GetDisplayProfileText()
        {
            UpdateDisplayProfile();
            if (smallDisplayProfile) return "Auto: QVGA/small";
            if (vgaDisplayProfile) return "Auto: VGA/hx4700";
            return "Auto: PC/other";
        }

        private Panel GetVisibleContentPanel()
        {
            foreach (Control control in content.Controls)
            {
                Panel panel = control as Panel;
                if (panel != null && panel.Visible) return panel;
            }
            return chatPanel;
        }

        private void UpdateUiColors()
        {
            OptionItem theme = screenThemeBox.SelectedItem as OptionItem;
            OptionItem brightness = screenBrightnessBox.SelectedItem as OptionItem;
            bool light = IsLightTheme();
            int percent = brightness == null ? 100 : brightness.Value;
            if (percent < 25) percent = 25;
            if (percent > 100) percent = 100;

            uiAccentText = Color.White;
            uiNavSelected = Color.FromArgb(11, 85, 180);
            uiSoftSelected = Color.FromArgb(12, 63, 120);
            uiDevHeading = light ? Color.FromArgb(224, 237, 251) : Color.FromArgb(24, 43, 64);
            uiRawAlternate = light ? Color.FromArgb(240, 242, 245) : Color.FromArgb(32, 40, 50);

            if (IsFieldAmberTheme())
            {
                uiBg = BlendColor(Color.Black, Color.FromArgb(16, 18, 22), percent);
                uiPanel = BlendColor(Color.FromArgb(8, 9, 11), Color.FromArgb(27, 29, 33), percent);
                uiBorder = BlendColor(Color.FromArgb(38, 35, 30), Color.FromArgb(69, 64, 57), percent);
                uiText = BlendColor(Color.FromArgb(190, 184, 174), Color.FromArgb(245, 239, 227), percent);
                uiMuted = BlendColor(Color.FromArgb(126, 122, 114), Color.FromArgb(184, 178, 167), percent);
                uiBlue = BlendColor(Color.FromArgb(200, 142, 61), Color.FromArgb(255, 196, 108), percent);
                uiAccentText = Color.FromArgb(34, 24, 10);
                uiNavSelected = uiBlue;
                uiSoftSelected = Color.FromArgb(61, 44, 22);
                uiDevHeading = Color.FromArgb(51, 40, 25);
                // Native feedback called RAW too dark. Lift both table stripes
                // independently of the graphite cards and warm header bands.
                uiRawAlternate = Color.FromArgb(78, 80, 84);
                uiInputBg = Color.FromArgb(20, 22, 26);
                uiInputText = uiText;
                // Health meaning is independent of the decorative amber accent.
                uiGreen = Color.FromArgb(116, 216, 162);
                uiYellow = Color.FromArgb(255, 214, 110);
                uiRed = Color.FromArgb(255, 127, 120);
            }
            else if (light)
            {
                uiBg = BlendColor(Color.FromArgb(190, 194, 198), Color.FromArgb(246, 248, 250), percent);
                uiPanel = BlendColor(Color.FromArgb(172, 178, 184), Color.FromArgb(225, 229, 234), percent);
                uiBorder = BlendColor(Color.FromArgb(110, 118, 128), Color.FromArgb(175, 184, 193), percent);
                uiText = Color.FromArgb(20, 24, 31);
                uiMuted = Color.FromArgb(86, 95, 108);
                uiBlue = Color.FromArgb(0, 95, 184);
                uiGreen = Color.FromArgb(20, 130, 65);
                uiYellow = Color.FromArgb(142, 96, 0);
                uiRed = Color.FromArgb(176, 32, 32);
                uiInputBg = Color.White;
                uiInputText = Color.FromArgb(20, 24, 31);
            }
            else
            {
                uiBg = BlendColor(Color.Black, Color.FromArgb(7, 18, 30), percent);
                uiPanel = BlendColor(Color.FromArgb(4, 8, 12), Color.FromArgb(16, 28, 40), percent);
                uiBorder = BlendColor(Color.FromArgb(18, 25, 32), Color.FromArgb(58, 70, 82), percent);
                uiText = BlendColor(Color.FromArgb(150, 156, 164), Color.FromArgb(230, 237, 243), percent);
                uiMuted = BlendColor(Color.FromArgb(88, 94, 104), Color.FromArgb(139, 148, 158), percent);
                uiBlue = BlendColor(Color.FromArgb(42, 100, 160), Color.FromArgb(88, 166, 255), percent);
                uiGreen = BlendColor(Color.FromArgb(28, 110, 48), Color.FromArgb(63, 185, 80), percent);
                uiYellow = BlendColor(Color.FromArgb(120, 84, 22), Color.FromArgb(210, 153, 34), percent);
                uiRed = BlendColor(Color.FromArgb(140, 42, 40), Color.FromArgb(248, 81, 73), percent);
                uiInputBg = Color.FromArgb(20, 31, 43);
                uiInputText = uiText;
            }
            uiRawBase = IsFieldAmberTheme() ? Color.FromArgb(52, 54, 58) : (light ? Color.White : uiPanel);
        }

        private bool IsLightTheme()
        {
            OptionItem theme = screenThemeBox.SelectedItem as OptionItem;
            return theme != null && theme.Value == 1;
        }

        private bool IsFieldAmberTheme()
        {
            OptionItem theme = screenThemeBox.SelectedItem as OptionItem;
            return theme != null && theme.Value == 2;
        }

        private static Color BlendColor(Color low, Color high, int percent)
        {
            int p = percent;
            if (p < 0) p = 0;
            if (p > 100) p = 100;
            int r = low.R + ((high.R - low.R) * p) / 100;
            int g = low.G + ((high.G - low.G) * p) / 100;
            int b = low.B + ((high.B - low.B) * p) / 100;
            return Color.FromArgb(r, g, b);
        }

        private void ApplyThemeTo(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                TrySetFont(control, uiFont);
                if (control is Panel)
                {
                    control.BackColor = uiBg;
                    control.ForeColor = uiText;
                }
                else if (control is Label)
                {
                    bool section = IsSectionLabel(control.Text);
                    control.BackColor = section ? uiPanel : (control.Parent == null ? uiBg : control.Parent.BackColor);
                    control.ForeColor = section ? uiBlue : uiText;
                }
                else if (control is Button)
                {
                    control.BackColor = uiPanel;
                    control.ForeColor = uiText;
                    TrySetFont(control, uiFontBold);
                    NativeButtonAlignment.Center((Button)control);
                }
                else if (control is TextBox)
                {
                    control.BackColor = uiInputBg;
                    control.ForeColor = uiInputText;
                }
                else if (control is ComboBox)
                {
                    control.BackColor = uiInputBg;
                    control.ForeColor = uiInputText;
                }
                else if (control is CheckBox)
                {
                    control.BackColor = control.Parent == null ? uiBg : control.Parent.BackColor;
                    control.ForeColor = uiText;
                }
                if (control.Controls.Count > 0) ApplyThemeTo(control.Controls);
            }
        }

        private static void TrySetFont(Control control, Font font)
        {
            try { control.Font = font; }
            catch (NotSupportedException) { }
            catch { }
        }

        private static string RedactBridgeCommand(string command)
        {
            if (StartsWithIgnoreCase(command, "PMB BLEPIN")) return "PMB BLEPIN [redacted]";
            if (StartsWithIgnoreCase(command, "PMB WIFI ") || StartsWithIgnoreCase(command, "PMB WIFISET_HEX ")) return "PMB WIFI [redacted]";
            return command;
        }

        private static bool IsValidBlePin(string value)
        {
            if (value == null || value.Length != 6) return false;
            for (int i = 0; i < value.Length; i++) if (value[i] < '0' || value[i] > '9') return false;
            return true;
        }

        private static string BlePinKey(BridgeBleDeviceItem item)
        {
            if (item == null || (item.Profile != "MESHCORE" && item.Profile != "MESHTASTIC")) return "";
            string address = item.Address.ToUpper();
            if (address.Length != 17) return "";
            for (int i = 0; i < address.Length; i++)
            {
                char c = address[i];
                if (i % 3 == 2) { if (c != ':') return ""; }
                else if (!((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F'))) return "";
            }
            return item.Profile + "|" + address;
        }

        private void LoadBlePins()
        {
            try
            {
                string path = Path.Combine(GetAppFolder(), "ble-pins.ini");
                if (!File.Exists(path)) return;
                using (StreamReader reader = new StreamReader(path))
                {
                    string line;
                    for (int n = 0; n < 128 && (line = reader.ReadLine()) != null; n++)
                    {
                        int split = line.IndexOf('=');
                        if (split < 0) continue;
                        string key = line.Substring(0, split);
                        string pin = line.Substring(split + 1);
                        int separator = key.IndexOf('|');
                        if (separator < 0) continue;
                        BridgeBleDeviceItem item = new BridgeBleDeviceItem(0, key.Substring(0, separator), key.Substring(separator + 1), "", "");
                        if (key == BlePinKey(item) && IsValidBlePin(pin)) blePinsByAddress[key] = pin;
                    }
                }
            }
            catch { AppendRawLog("BLE PIN preferences could not be read"); }
        }

        private void SaveBlePinForKey(string key, string pin)
        {
            if (key.Length == 0 || !IsValidBlePin(pin)) return;
            if ((string)blePinsByAddress[key] == pin) return;
            if (!blePinsByAddress.Contains(key) && blePinsByAddress.Count >= 128) return;
            blePinsByAddress[key] = pin;
            try
            {
                string path = Path.Combine(GetAppFolder(), "ble-pins.ini");
                using (StreamWriter writer = new StreamWriter(path + ".new", false))
                    foreach (DictionaryEntry entry in blePinsByAddress) writer.WriteLine((string)entry.Key + "=" + (string)entry.Value);
                File.Copy(path + ".new", path, true);
                File.Delete(path + ".new");
            }
            catch { AppendRawLog("BLE PIN could not be remembered; current session can still connect"); }
        }

        private void SaveSelectedBlePin()
        {
            if (!loadingBlePin) SaveBlePinForKey(editingBlePinKey, bridgeBlePin.Text);
        }

        private void BridgeBleDeviceSelected(object sender, EventArgs e)
        {
            SaveSelectedBlePin();
            loadingBlePin = true;
            editingBlePinKey = BlePinKey(bridgeBleDevices.SelectedItem as BridgeBleDeviceItem);
            string saved = blePinsByAddress[editingBlePinKey] as string;
            bridgeBlePin.Text = saved == null ? "123456" : saved;
            loadingBlePin = false;
            bridgeBlePin.Enabled = !bridgeBleScanBusy && !applyingBlePin;
            bridgeBlePinDone.Enabled = bridgeBlePin.Enabled;
        }

        private void BlePinDoneClick(object sender, EventArgs e)
        {
            if (!IsValidBlePin(bridgeBlePin.Text))
            { MessageBox.Show("BLE PIN must contain exactly six digits.", "MeshPDA-CE"); return; }
            SaveSelectedBlePin();
            HideTextKeyboard();
            bridgeBleDevices.Focus();
        }

        private void BuildKeyboardDonePanel()
        {
            keyboardDonePanel.Dock = DockStyle.Bottom;
            keyboardDonePanel.Height = 30;
            keyboardDonePanel.Visible = false;
            keyboardDoneButton.Dock = DockStyle.Fill;
            keyboardDoneButton.Text = "Hotovo";
            keyboardDoneButton.Click += new EventHandler(KeyboardDoneClick);
            keyboardDonePanel.Controls.Add(keyboardDoneButton);
            keyboardDonePanel.BackColor = uiPanel;
            ApplyThemeTo(keyboardDonePanel.Controls);
            Controls.Add(keyboardDonePanel);
            sipSpacer.Dock = DockStyle.Bottom;
            sipSpacer.Visible = false;
            Controls.Add(sipSpacer);
            keyboardLayoutTimer.Interval = 200;
            keyboardLayoutTimer.Tick += new EventHandler(KeyboardLayoutTick);
        }

        private void KeyboardDoneClick(object sender, EventArgs e)
        {
            if (activeTextBox == bridgeBlePin) { BlePinDoneClick(sender, e); return; }
            HideTextKeyboard();
            FocusAfterKeyboard();
        }

        private void FocusAfterKeyboard()
        {
            foreach (Control control in mainMenuPanel.Controls)
            {
                Button button = control as Button;
                if (button != null && button.Visible && button.Enabled) { button.Focus(); return; }
            }
        }

        private void ShowTextKeyboard()
        {
            if (shuttingDown || protocolChooserPanel.Visible) return;
            textKeyboardOpen = true;
            nativeKeyboardRequestedAt = DateTime.Now;
            nativeKeyboardOpen = NativeInputPanel.TryShow(true);
            softKeyboardPanel.Visible = !nativeKeyboardOpen;
            keyboardDonePanel.Visible = true;
            mainMenuPanel.Visible = false;
            keyboardLayoutTimer.Enabled = true;
            RefreshTextKeyboardLayout();
        }

        private void HideTextKeyboard()
        {
            if (!textKeyboardOpen) return;
            textKeyboardOpen = false;
            keyboardLayoutTimer.Enabled = false;
            NativeInputPanel.TryShow(false);
            nativeKeyboardOpen = false;
            sipSpacer.Visible = false;
            keyboardDonePanel.Visible = false;
            softKeyboardPanel.Visible = false;
            mainMenuPanel.Visible = !protocolChooserPanel.Visible;
        }

        private void TextBoxLostFocus(object sender, EventArgs e)
        {
            if (sender == bridgeBlePin) SaveSelectedBlePin();
            try { BeginInvoke(new EventHandler(KeyboardFocusSettled), new object[] { sender, EventArgs.Empty }); } catch { }
        }

        private static bool HasFocusedControl(Control root)
        {
            if (root.Focused) return true;
            foreach (Control child in root.Controls) if (HasFocusedControl(child)) return true;
            return false;
        }

        private void KeyboardFocusSettled(object sender, EventArgs e)
        {
            if (!textKeyboardOpen || (activeTextBox != null && activeTextBox.Focused && !activeTextBox.ReadOnly)) return;
            // The fallback key buttons deliberately take focus while editing.
            if (!nativeKeyboardOpen && HasFocusedControl(softKeyboardPanel)) return;
            if (HasFocusedControl(keyboardDonePanel) || bridgeBlePinDone.Focused) return;
            HideTextKeyboard();
        }

        private void KeyboardLayoutTick(object sender, EventArgs e) { RefreshTextKeyboardLayout(); }
        private void SoftKeyboardResize(object sender, EventArgs e) { LayoutFallbackKeyboard(); }

        private void LayoutFallbackKeyboard()
        {
            int width = softKeyboardPanel.Width;
            if (width < 120) return;
            int rowHeight = width >= 450 ? 34 : 24;
            int height = rowHeight * 5 + 4;
            if (softKeyboardPanel.Height != height) softKeyboardPanel.Height = height;
            string[] rows = new string[] { "1234567890", "qwertyuiop", "asdfghjkl", "zxcvbnm" };
            string[] actions = new string[] { "CAP", " ", "BKSP", "\r\n", "HIDE" };
            foreach (Control control in softKeyboardPanel.Controls)
            {
                Button key = control as Button;
                if (key == null) continue;
                string tag = key.Tag as string;
                for (int row = 0; row < rows.Length; row++)
                {
                    if (tag == null || tag.Length != 1 || tag == " ") continue;
                    int col = rows[row].IndexOf(tag);
                    if (col < 0) continue;
                    int cell = (width - 8) / 10;
                    key.Left = 4 + (width - 8 - cell * rows[row].Length) / 2 + col * cell;
                    key.Top = 2 + row * rowHeight;
                    key.Width = cell - 2; key.Height = rowHeight - 2;
                }
                for (int col = 0; col < actions.Length; col++) if (tag == actions[col])
                {
                    int cell = (width - 8) / actions.Length;
                    key.Left = 4 + col * cell; key.Top = 2 + 4 * rowHeight;
                    key.Width = cell - 2; key.Height = rowHeight - 2;
                }
            }
        }

        private void RefreshTextKeyboardLayout()
        {
            if (!textKeyboardOpen || keyboardLayoutBusy) return;
            keyboardLayoutBusy = true;
            try
            {
                if (nativeKeyboardOpen)
                {
                    bool visible; Rectangle desktop;
                    if (NativeInputPanel.TryGetVisibleDesktop(out visible, out desktop))
                    {
                        // SIP activation is asynchronous on some OEM shells.
                        if (!visible)
                        {
                            if (DateTime.Now.Subtract(nativeKeyboardRequestedAt).TotalSeconds < 1) return;
                            HideTextKeyboard(); FocusAfterKeyboard(); return;
                        }
                        int availableBottom = PointToClient(new Point(desktop.Right, desktop.Bottom)).Y;
                        int overlap = Math.Min(ClientSize.Height, Math.Max(0, ClientSize.Height - availableBottom));
                        if (sipSpacer.Height != overlap) sipSpacer.Height = overlap;
                        sipSpacer.Visible = overlap > 0;
                    }
                    else
                    {
                        // A shell with no geometry API cannot safely overlap the editor.
                        NativeInputPanel.TryShow(false);
                        nativeKeyboardOpen = false;
                        sipSpacer.Visible = false;
                        softKeyboardPanel.Visible = true;
                        LayoutFallbackKeyboard();
                    }
                }
                else LayoutFallbackKeyboard();
                int doneHeight = vgaDisplayProfile ? 42 : 28;
                if (keyboardDonePanel.Height != doneHeight) keyboardDonePanel.Height = doneHeight;
                // Work in the actual visible panel, not fixed QVGA coordinates.
                // Includes the PIN's own Done button in the same horizontal row.
                if (activeTextBox != null && activeTextBox.Focused)
                {
                    Panel panel = activeTextBox.Parent as Panel;
                    if (panel != null && panel.AutoScroll && panel.Height > 0)
                    {
                        int top = activeTextBox.Top;
                        int bottom = top + activeTextBox.Height + 8;
                        int current = Math.Abs(panel.AutoScrollPosition.Y);
                        if (bottom > panel.Height) panel.AutoScrollPosition = new Point(0, current + bottom - panel.Height);
                        else if (top < 0) panel.AutoScrollPosition = new Point(0, Math.Max(0, current + top - 4));
                    }
                }
            }
            finally { keyboardLayoutBusy = false; }
        }

        private void RegisterTextBoxes(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                TextBox textBox = control as TextBox;
                if (textBox != null)
                {
                    textBox.GotFocus += new EventHandler(TextBoxGotFocus);
                    textBox.LostFocus += new EventHandler(TextBoxLostFocus);
                }
                if (control.Controls.Count > 0) RegisterTextBoxes(control.Controls);
            }
        }

        private void TextBoxGotFocus(object sender, EventArgs e)
        {
            activeTextBox = sender as TextBox;
            if (activeTextBox != null && !activeTextBox.ReadOnly && Visible && !protocolChooserPanel.Visible)
                ShowTextKeyboard();
        }

        private void SoftKeyboardToggleClick(object sender, EventArgs e)
        {
            if (textKeyboardOpen) { HideTextKeyboard(); FocusAfterKeyboard(); return; }
            if (activeTextBox == null) activeTextBox = chatInput;
            try { activeTextBox.Focus(); } catch { }
            ShowTextKeyboard();
        }

        private void SoftKeyboardKeyClick(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null || button.Tag == null) return;
            string key = button.Tag.ToString();
            if (key == "HIDE")
            {
                HideTextKeyboard();
                return;
            }
            if (activeTextBox == null) activeTextBox = chatInput;
            if (key == "CAP")
            {
                softKeyboardCaps = !softKeyboardCaps;
                button.ForeColor = softKeyboardCaps ? uiGreen : uiBlue;
                return;
            }
            if (key == "BKSP") { SoftKeyboardBackspace(); return; }
            if (key == "\r\n" && activeTextBox != null && !activeTextBox.Multiline)
            { KeyboardDoneClick(this, EventArgs.Empty); return; }
            if (key.Length == 1 && softKeyboardCaps) key = key.ToUpper();
            SoftKeyboardInsert(key);
        }

        private void SoftKeyboardInsert(string text)
        {
            if (activeTextBox == null || text == null) return;
            if(activeTextBox==chatInput){InsertComposer(text);try{chatInput.Focus();}catch{}return;}
            try
            {
                int start = activeTextBox.SelectionStart;
                string value = activeTextBox.Text;
                if (activeTextBox == bridgeBlePin && (text.Length != 1 || text[0] < '0' || text[0] > '9')) return;
                if (activeTextBox.MaxLength > 0 && value.Length + text.Length > activeTextBox.MaxLength) return;
                activeTextBox.Text = value.Substring(0, start) + text + value.Substring(start);
                activeTextBox.SelectionStart = start + text.Length;
            }
            catch
            {
                activeTextBox.Text += text;
            }
            try { activeTextBox.Focus(); } catch { }
        }

        private void SoftKeyboardBackspace()
        {
            if (activeTextBox == null) return;
            if(activeTextBox==chatInput){DeleteComposer(true);try{chatInput.Focus();}catch{}return;}
            try
            {
                int start = activeTextBox.SelectionStart;
                if (start <= 0) return;
                string value = activeTextBox.Text;
                activeTextBox.Text = value.Substring(0, start - 1) + value.Substring(start);
                activeTextBox.SelectionStart = start - 1;
            }
            catch
            {
                if (activeTextBox.Text.Length > 0)
                    activeTextBox.Text = activeTextBox.Text.Substring(0, activeTextBox.Text.Length - 1);
            }
            try { activeTextBox.Focus(); } catch { }
        }

        private void ConnectModeChanged(object sender, EventArgs e)
        {
            UpdateConnectModeUi();
        }

        private void ConnectExpertChanged(object sender, EventArgs e)
        {
            PopulateConnectModes();
            UpdateConnectModeUi();
        }

        private void UpdateConnectControlVisibility(int mode)
        {
            LayoutConnectDynamic(mode);
        }

        private void ConnectHelpClick(object sender, EventArgs e)
        {
            Form form = new Form();
            form.Text = "CONNECT HELP";
            int w = ClientSize.Width > 0 ? ClientSize.Width - 8 : 232;
            int h = ClientSize.Height > 0 ? ClientSize.Height - 8 : 300;
            if (w < 220) w = 220;
            if (h < 240) h = 240;
            if (w > 480) w = 360;
            if (h > 640) h = 460;
            form.Width = w;
            form.Height = h;

            Button close = new Button();
            close.Left = w - 48;
            close.Top = 4;
            close.Width = 38;
            close.Height = 28;
            close.Text = "X";
            close.Click += delegate { form.Close(); };
            form.Controls.Add(close);

            Label title = new Label();
            title.Left = 8;
            title.Top = 8;
            title.Width = w - 62;
            title.Height = 24;
            title.Text = "CONNECT modes";
            form.Controls.Add(title);

            TextBox text = new TextBox();
            text.Left = 8;
            text.Top = 38;
            text.Width = w - 24;
            text.Height = h - 74;
            text.Multiline = true;
            text.ReadOnly = true;
            text.ScrollBars = ScrollBars.Vertical;
            text.Text = BuildConnectHelpText();
            form.Controls.Add(text);

            ShowAlignedDialog(form);
            form.Dispose();
        }

        private string BuildConnectHelpText()
        {
            string protocol = ActiveProtocolName();
            return
                "Selected app: " + protocol + "\r\n\r\n" +
                "Normal modes\r\n" +
                "- WiFi>Bridge>BLE: default M5 bridge path.\r\n" +
                "- WiFi>TCP: PDA connects directly to a node/server IP.\r\n" +
                "- BT>Bridge>BLE: bridge via the paired Bluetooth SPP COM port.\r\n\r\n" +
                "Expert mode\r\n" +
                "- Shows manual bridge IP, COM, upstream target and proxy options.\r\n\r\n" +
                "1) WiFi>TCP\r\n" +
                "- PDA connects directly to a node/server IP and port.\r\n" +
                "- Best for Meshtastic TCP on the same Wi-Fi/LAN.\r\n\r\n" +
                "2) WiFi>Bridge>TCP\r\n" +
                "- PDA joins MeshPDA-Bridge Wi-Fi AP.\r\n" +
                "- Bridge forwards TCP to a Wi-Fi/LAN node.\r\n\r\n" +
                "3) BT>Bridge>TCP\r\n" +
                "- PDA talks to bridge as Bluetooth serial COM.\r\n" +
                "- Bridge forwards to Wi-Fi/TCP target.\r\n" +
                "- Meshtastic support is new in B88 and needs hardware checks.\r\n\r\n" +
                "4) WiFi>Bridge>BLE\r\n" +
                "- PDA joins MeshPDA-Bridge AP.\r\n" +
                "- Bridge talks BLE to SenseCAP/Heltec.\r\n" +
                "- Choose BLE profile and target before Connect.\r\n\r\n" +
                "5) BT>Bridge>BLE\r\n" +
                "- On the M5, use its A button until the display shows BT>Bridge>BLE.\r\n" +
                "- Pair MeshPDA-Bridge in Windows Mobile and select its outgoing SPP COM port below.\r\n" +
                "- BLE Scan and Connect then use that same Bluetooth COM link.\r\n" +
                "- Select the matching BLE profile and exact node.\r\n\r\n" +
                "- MeshCore raw data uses the paired Bluetooth COM stream to the M5, then BLE to the node.\r\n" +
                "- Meshtastic uses this same SPP route with its own framing. Connect opens the full PDA session.\r\n\r\n" +
                "6) PC/USB proxy\r\n" +
                "- PC talks USB/COM to node and exposes local TCP.\r\n" +
                "- Good for development and protocol tests.\r\n\r\n" +
                "7) NT/BLE proxy\r\n" +
                "- Notebook talks BLE and exposes local TCP.\r\n" +
                "- Useful before bridge BLE is finished.\r\n\r\n" +
                "BLE PIN/password\r\n" +
                "- BLE pairing is handled by the bridge.\r\n" +
                "- Enter six digits in BLE PIN below the scanned target. Default: 123456.\r\n" +
                "- Remembered locally by node BLE address; the PDA/M5 SPP PIN stays 1234.\r\n" +
                "- Hotovo, Enter or Esc closes the keyboard; landscape scrolls the focused field.\r\n" +
                "- Do not log PINs into DEV/RAW logs.\r\n\r\n" +
                "Two SenseCAPs nearby\r\n" +
                "- Set profile to Meshtastic or MeshCore.\r\n" +
                "- Press BLE Scan.\r\n" +
                "- Pick exact device from the list.\r\n" +
                "- MeshCore: press Connect once to start bridge and PDA sync.\r\n" +
                "- Meshtastic: press Connect once; it opens the PDA data session too.\r\n\r\n" +
                "Current safe test order\r\n" +
                "- WiFi>TCP\r\n" +
                "- PC/USB proxy\r\n" +
                "- WiFi>Bridge>BLE\r\n" +
                "- Bluetooth bridge routes last.";
        }

        private int GetConnectMode()
        {
            OptionItem mode = connectModeBox.SelectedItem as OptionItem;
            return mode == null ? 3 : mode.Value;
        }

        private void BridgeBleProfileChanged(object sender, EventArgs e)
        {
            bridgeBleDevices.Items.Clear();
            bridgeBleStatus.Text = "BLE profile: " + GetBridgeBleProfileToken() + " - scan required";
        }

        private string GetBridgeBleProfileToken()
        {
            OptionItem item = bridgeBleProfileBox.SelectedItem as OptionItem;
            int value = item == null ? 0 : item.Value;
            if (value == 1) return "MESHTASTIC";
            if (value == 2) return "MESHCORE";
            return "AUTO";
        }

        private void SelectBridgeBleProfileForProtocol()
        {
            if (activeProtocol == ProtocolMeshCore) SelectOption(bridgeBleProfileBox, 2);
            else SelectOption(bridgeBleProfileBox, 1);
            bridgeBleDevices.Items.Clear();
            bridgeBleStatus.Text = "BLE profile: " + GetBridgeBleProfileToken() + " - scan required";
        }

        private void UpdateConnectModeUi()
        {
            int mode = GetConnectMode();
            if (mode == 6 && lastLaidOutConnectMode != 6 && GetSelectedSerialCom() == "COM3")
                SelectOption(bridgeComBox, 4);
            lastLaidOutConnectMode = mode;
            bool bridgeWifiTcp = mode == 1;
            bool bridgeBtTcp = mode == 2;
            bool bridgeWifiBle = mode == 3;
            bool pcUsb = mode == 4;
            bool ntBle = mode == 5;
            bool bridgeBtBle = mode == 6;
            bool bridgeBleMode = bridgeWifiBle || bridgeBtBle;

            UpdateConnectControlVisibility(mode);
            if (bridgeGenericConnectButton != null) bridgeGenericConnectButton.Visible = !bridgeBleMode;

            bridgeIp.Enabled = bridgeWifiTcp || bridgeWifiBle;
            bridgePort.Enabled = bridgeWifiTcp || bridgeWifiBle;
            bridgeComBox.Enabled = bridgeBtTcp || bridgeBtBle || pcUsb;
            bridgeBaudBox.Enabled = bridgeBtTcp || bridgeBtBle || pcUsb;
            bridgeTargetIp.Enabled = bridgeWifiTcp || bridgeBtTcp || pcUsb || ntBle;
            bridgeTargetPort.Enabled = bridgeWifiTcp || bridgeBtTcp || pcUsb || ntBle;
            bridgeBleProfileBox.Enabled = bridgeBleMode;
            bridgeBlePin.Enabled = bridgeBleMode && !bridgeBleScanBusy;
            bridgeBlePinDone.Enabled = bridgeBlePin.Enabled;
            bridgeBleDevices.Enabled = bridgeBleMode;
            bridgeBleStatus.Enabled = bridgeBleMode;

            if (activeProtocol == ProtocolMeshCore)
            {
                if (mode == 0)
                {
                    connectModeTitle.Text = "WiFi>TCP";
                    connectModeDetails.Text = "Preferred if MeshCore companion exposes TCP.\r\nInventory sync first.\r\nPublic/direct TX is guarded and waits for protocol confirm.";
                }
                else if (mode == 1)
                {
                    connectModeTitle.Text = "Expert: WiFi>Bridge>TCP";
                    host.Text = bridgeIp.Text;
                    portBox.Text = bridgePort.Text;
                    connectModeDetails.Text = "PDA joins MeshPDA-Bridge AP.\r\nBridge forwards to TCP target.\r\nUse for Wi-Fi/LAN node or server.";
                }
                else if (mode == 4)
                {
                    connectModeTitle.Text = "3) PC/USB proxy";
                    if (GetSelectedSerialCom() == "COM3") SelectOption(bridgeComBox, 4);
                    ApplyPcUsbProxyDefaults();
                    connectModeDetails.Text = "MeshCore USB client stays on Serial COM.\r\nPC proxy exposes TCP :4404.\r\nFirst step is connection/protocol discovery.";
                }
                else if (mode == 5)
                {
                    connectModeTitle.Text = "3b) NT/BLE proxy";
                    ApplyPcUsbProxyDefaults();
                    connectModeDetails.Text = "Notebook talks MeshCore over BLE companion.\r\nPC proxy exposes TCP 127.0.0.1:4404.\r\nNo COM port is needed.";
                }
                else if (mode == 2)
                {
                    connectModeTitle.Text = "Expert: BT>Bridge>TCP";
                    connectModeDetails.Text = "PDA opens MeshPDA-Bridge as Bluetooth SPP/COM.\r\nBridge forwards to TCP target.\r\nMeshCore TCP route is not enabled.";
                }
                else if (mode == 6)
                {
                    connectModeTitle.Text = "BT>Bridge>BLE";
                    connectModeDetails.Text = "Pair MeshPDA-Bridge and select its outgoing COM port.\r\nOn M5 select BT>Bridge>BLE with A.\r\nBLE Scan -> pick MeshCore -> Connect.";
                }
                else
                {
                    connectModeTitle.Text = "WiFi>Bridge>BLE";
                    ApplyBridgeApDefaults();
                    connectModeDetails.Text = "Default bridge path.\r\nPDA joins MeshPDA-Bridge AP.\r\nBLE Scan -> pick MeshCore -> Connect.";
                }
                return;
            }

            if (mode == 0)
            {
                connectModeTitle.Text = "WiFi>TCP";
                connectModeDetails.Text = "PDA connects to the same Wi-Fi/router as Heltec.\r\nTarget IP/port above is the Meshtastic radio.\r\nThis is the current working mode.";
            }
            else if (mode == 1)
            {
                connectModeTitle.Text = "Expert: WiFi>Bridge>TCP";
                host.Text = bridgeIp.Text;
                portBox.Text = bridgePort.Text;
                connectModeDetails.Text = "PDA joins SSID MeshPDA-Bridge.\r\nOne PDA client in first FW. Bridge forwards to Heltec TCP.\r\nAP security target: WPA for hx4700, WPA2 for Honeywell.";
            }
            else if (mode == 2)
            {
                connectModeTitle.Text = "BT>Bridge>TCP";
                connectModeDetails.Text = "Pair MeshPDA-Bridge and select its outgoing COM port.\r\nOn M5 select BT>Bridge>TCP with A.\r\nSet a TCP-enabled Meshtastic target, then Connect.";
            }
            else if (mode == 3)
            {
                connectModeTitle.Text = "WiFi>Bridge>BLE";
                ApplyBridgeApDefaults();
                connectModeDetails.Text = "Default bridge path.\r\nPDA joins MeshPDA-Bridge AP.\r\nBLE Scan -> pick target -> Connect starts the full session.";
            }
            else if (mode == 4)
            {
                connectModeTitle.Text = "PC/USB proxy";
                ApplyPcUsbProxyDefaults();
                connectModeDetails.Text = "PC talks selected Serial COM to radio and exposes TCP.\r\nAuto-start uses the Serial COM below.\r\nFor local PC test use 127.0.0.1:4403.";
            }
            else if (mode == 5)
            {
                connectModeTitle.Text = "NT/BLE proxy";
                ApplyPcUsbProxyDefaults();
                connectModeDetails.Text = "PC talks BLE and exposes local TCP.\r\nFor MeshCore use 127.0.0.1:4404.";
            }
            else
            {
                connectModeTitle.Text = "BT>Bridge>BLE";
                connectModeDetails.Text = "Pair MeshPDA-Bridge and select its outgoing COM port.\r\nOn M5 select BT>Bridge>BLE with A.\r\nBLE Scan -> pick Meshtastic -> Connect starts the full session.";
            }
        }

        private void ApplyPcUsbProxyDefaults()
        {
            string ip = bridgeIp.Text == null ? "" : bridgeIp.Text.Trim();
            if (ip.Length == 0 || ip == "192.168.77.1") ip = "127.0.0.1";
            string port = bridgePort.Text == null ? "" : bridgePort.Text.Trim();
            if (port.Length == 0 || (activeProtocol == ProtocolMeshCore && port == "4403"))
                port = activeProtocol == ProtocolMeshCore ? "4404" : "4403";
            bridgeIp.Text = ip;
            bridgePort.Text = port;
            host.Text = ip;
            portBox.Text = port;
        }

        private void ApplyBridgeApDefaults()
        {
            bridgeIp.Text = "192.168.77.1";
            bridgePort.Text = "4403";
            host.Text = bridgeIp.Text;
            portBox.Text = bridgePort.Text;
        }

        private void OpenDiagnosticsClick(object sender, EventArgs e)
        {
            ShowPanel(devPanel);
        }

        private void OpenConnectionClick(object sender, EventArgs e)
        {
            ShowPanel(connectPanel);
        }

        private void MeshCoreReadOnlySyncClick(object sender, EventArgs e)
        {
            AppendMeshCoreReadOnlyPlan("manual sync button");
            status.Text = "MeshCore sync staged";
            ShowPanel(devPanel);
        }

        private void MeshCoreRoomsPlanClick(object sender, EventArgs e)
        {
            SetChatTab(2);ShowPanel(chatPanel);ShowRoomPicker();
        }

        private void AppendMeshCoreReadOnlyPlan(string route)
        {
            AppendRawLog("MESHCORE online plan via " + route);
            AppendRawLog("MESHCORE RX 1 device info");
            AppendRawLog("MESHCORE RX 2 contacts");
            AppendRawLog("MESHCORE RX 3 channels/rooms");
            AppendRawLog("MESHCORE RX 4 battery/storage");
            AppendRawLog("MESHCORE RX 5 queued messages");
            AppendRawLog("MESHCORE TX public/direct guarded, retry 3x");
        }

        private string BridgeCommandIp()
        {
            string ip = bridgeIp.Text == null ? "" : bridgeIp.Text.Trim();
            if (ip.Length == 0) ip = "192.168.77.1";
            return ip;
        }

        private string SendBridgeCommand(string command, int timeoutMs)
        {
            return SendBridgeCommand(command, timeoutMs, true);
        }

        private string SendBridgeCommand(string command, int timeoutMs, bool pumpUi)
        {
            return SendBridgeCommandTo(BridgeCommandIp(), command, timeoutMs, pumpUi);
        }

        private string SendBridgeCommandTo(string ip, string command, int timeoutMs, bool pumpUi)
        {
            TcpClient client = null;
            if (ip == null || ip.Trim().Length == 0) ip = "192.168.77.1";
            ip = ip.Trim();
            string lastError = "";
            string safeCommand = RedactBridgeCommand(command);
            int attempt;
            try
            {
                bridgeLastCommand = safeCommand;
                for (attempt = 1; attempt <= 3; attempt++)
                {
                    try
                    {
                        try { if (client != null) client.Close(); } catch { }
                        client = new TcpClient();
                        TcpConnection.Connect(client, ip, 4499);
                        try { client.ReceiveTimeout = 350; } catch { }
                        NetworkStream stream = client.GetStream();
                        byte[] request = System.Text.Encoding.ASCII.GetBytes(command + "\n");
                        stream.Write(request, 0, request.Length);
                        stream.Flush();

                        byte[] buffer = new byte[512];
                        string response = "";
                        int started=Environment.TickCount,lastBytes=started;
                        while (!BridgeCommandReply.Expired(started,Environment.TickCount,timeoutMs))
                        {
                            // Some CF builds ignore TcpClient.ReceiveTimeout.
                            // Check for bytes first so Read cannot park the UI here.
                            if(!stream.DataAvailable){
                                if(BridgeCommandReply.ResponseComplete(response.Length>0,lastBytes,Environment.TickCount))break;
                                if(pumpUi)try{Application.DoEvents();}catch{}
                                System.Threading.Thread.Sleep(10);continue;
                            }
                            try
                            {
                                int read = stream.Read(buffer, 0, buffer.Length);
                                if (read <= 0) break;
                                if (response.Length + read > 16384) { response = "PMB ERR response_too_long"; break; }
                                response += System.Text.Encoding.ASCII.GetString(buffer, 0, read);
                                lastBytes=Environment.TickCount;
                                try { client.ReceiveTimeout = 220; } catch { }
                            }
                            catch (IOException)
                            {
                                if (response.Length > 0) break;
                                if (BridgeCommandReply.Expired(started,Environment.TickCount,timeoutMs)) break;
                                continue;
                            }
                            catch (Exception readEx)
                            {
                                lastError = SafeExceptionText(readEx);
                                if (response.Length > 0) break;
                                break;
                            }
                            if (pumpUi)
                            {
                                try { Application.DoEvents(); } catch { }
                            }
                        }

                        if (response.Length == 0) response = "PMB WARN no_response";
                        bridgeLastResponse = BridgeReplyLogText(command, response);
                        RecordBridgeReply(command, response);
                        if (pumpUi)
                        {
                            UpdateBridgeDiagnosticsFromResponse(response);
                            AppendRawLog("BRIDGE CMD " + safeCommand);
                            AppendRawLog(Shorten(BridgeReplyLogText(command, response).Replace("\r", " ").Replace("\n", " | "), 120));
                        }
                        return response;
                    }
                    catch (Exception attemptEx)
                    {
                        lastError = SafeExceptionText(attemptEx);
                        if (pumpUi) AppendRawLog("BRIDGE CMD attempt " + attempt.ToString() + " failed " + safeCommand + " " + lastError);
                        try { if (client != null) client.Close(); } catch { }
                        client = null;
                        if (attempt < 3)
                        {
                            System.Threading.Thread.Sleep(250);
                            if (pumpUi)
                            {
                                try { Application.DoEvents(); } catch { }
                            }
                        }
                    }
                }
                bridgeLastResponse = "PMB ERR bridge_cmd_unreachable";
                if (pumpUi)
                {
                    UpdateBridgeDiagnosticsFromResponse(bridgeLastResponse);
                    AppendRawLog("BRIDGE CMD failed " + safeCommand + " command port unreachable " + ip + ":4499 " + lastError);
                }
                return "PMB ERR bridge_cmd_unreachable " + ip + ":4499 " + lastError;
            }
            catch (Exception ex)
            {
                string error = "PMB ERR " + SafeExceptionText(ex);
                bridgeLastResponse = error;
                if (pumpUi)
                {
                    UpdateBridgeDiagnosticsFromResponse(error);
                    AppendRawLog("BRIDGE CMD failed " + safeCommand + " " + SafeExceptionText(ex));
                }
                return error;
            }
            finally
            {
                try { if (client != null) client.Close(); } catch { }
            }
        }

        private SerialPort OpenBridgeBtCommandPort(bool pumpUi)
        {
            if (bridgeBtCommandPort != null && bridgeBtCommandPort.IsOpen) return bridgeBtCommandPort;
            string portName = GetSelectedSerialCom();
            int baud = GetSelectedSerialBaud();
            AppendRawLogFileOnly("BRIDGE SPP open begin port=" + portName + " baud=" + baud.ToString());
            SerialPort port = new SerialPort(portName, baud, Parity.None, 8, StopBits.One);
            port.Handshake = Handshake.None;
            port.ReadTimeout = 150;
            port.WriteTimeout = 1500;
            port.NewLine = "\n";
            try
            {
                port.Open();
                bridgeBtCommandPort = port;
                AppendRawLogFileOnly("BRIDGE SPP open ok port=" + portName);
                if (pumpUi) AppendRawLog("BRIDGE SPP open " + portName + " baud=" + baud.ToString());
                else AppendRawLogFileOnly("BRIDGE SPP open " + portName + " baud=" + baud.ToString());
                return port;
            }
            catch (Exception ex)
            {
                AppendRawLogFileOnly("BRIDGE SPP open failed port=" + portName + " baud=" + baud.ToString() + " error=" + SafeExceptionText(ex));
                try { port.Close(); } catch { }
                throw;
            }
        }

        private void CloseBridgeBtCommandPort()
        {
            lock (bridgeBtSerialLock)
            {
                try { if (bridgeBtCommandPort != null) bridgeBtCommandPort.Close(); } catch { }
                bridgeBtCommandPort = null;
            }
        }

        private string SendBridgeBtCommand(string command, int timeoutMs, bool pumpUi)
        {
            lock (bridgeBtSerialLock)
            {
                string portName = GetSelectedSerialCom();
                string safeCommand = RedactBridgeCommand(command);
                string response = "";
                string stage = "prepare";
                AppendRawLogFileOnly("BRIDGE SPP command begin command=" + safeCommand + " port=" + portName + " baud=" + GetSelectedSerialBaud().ToString());
                try
                {
                    stage = "open";
                    SerialPort port = OpenBridgeBtCommandPort(pumpUi);
                    bridgeLastCommand = safeCommand;
                    stage = "discard-input";
                    try { port.DiscardInBuffer(); } catch { }
                    byte[] request = System.Text.Encoding.ASCII.GetBytes(command + "\r\n");
                    stage = "write";
                    port.Write(request, 0, request.Length);
                    AppendRawLogFileOnly("BRIDGE SPP write ok command=" + safeCommand + " bytes=" + request.Length.ToString());
                    DateTime end = DateTime.Now.AddMilliseconds(timeoutMs);
                    DateTime lastByteAt = DateTime.MinValue;
                    byte[] buffer = new byte[512];
                    bool switchingToData = command == "PMB DATA START";
                    stage = "read";
                    while (DateTime.Now < end)
                    {
                        int available = 0;
                        try { available = port.BytesToRead; } catch { }
                        if (available > 0)
                        {
                            int want = available > buffer.Length ? buffer.Length : available;
                            // DATA START switches this port from text to binary.
                            // Stop at the reply newline: the next byte may already
                            // belong to a frame, and the reader needs all of it.
                            if (switchingToData) want = 1;
                            int read = port.Read(buffer, 0, want);
                            if (read > 0)
                            {
                                if (response.Length + read > 16384) { response = "PMB ERR response_too_long"; break; }
                                response += System.Text.Encoding.ASCII.GetString(buffer, 0, read);
                                lastByteAt = DateTime.Now;
                                if (switchingToData && buffer[read - 1] == (byte)'\n') break;
                            }
                        }
                        else if (response.Length > 0 && DateTime.Now.Subtract(lastByteAt).TotalMilliseconds >= 280)
                        {
                            break;
                        }
                        if (pumpUi)
                        {
                            try { Application.DoEvents(); } catch { }
                        }
                        if (!switchingToData || available == 0) System.Threading.Thread.Sleep(20);
                    }
                    if (response.Length == 0) response = "PMB WARN no_response";
                    AppendRawLogFileOnly("BRIDGE SPP read complete command=" + safeCommand + " chars=" + response.Length.ToString());
                    bridgeLastResponse = BridgeReplyLogText(command, response);
                    RecordBridgeReply(command, response);
                    if (pumpUi)
                    {
                        UpdateBridgeDiagnosticsFromResponse(response);
                        AppendRawLog("BRIDGE SPP CMD " + safeCommand);
                        AppendRawLog(Shorten(BridgeReplyLogText(command, response).Replace("\r", " ").Replace("\n", " | "), 120));
                    }
                    else
                    {
                        AppendRawLogFileOnly("BRIDGE SPP CMD " + safeCommand);
                        AppendRawLogFileOnly(Shorten(BridgeReplyLogText(command, response).Replace("\r", " ").Replace("\n", " | "), 160));
                    }
                    return response;
                }
                catch (Exception ex)
                {
                    string detail = SafeExceptionText(ex);
                    string error = "PMB ERR SPP " + portName + " " + detail;
                    bridgeLastResponse = error;
                    AppendRawLogFileOnly("BRIDGE SPP command failed stage=" + stage + " command=" + safeCommand + " port=" + portName + " error=" + detail);
                    if (pumpUi) AppendRawLog("BRIDGE SPP " + portName + " failed " + SafeExceptionText(ex));
                    else AppendRawLogFileOnly("BRIDGE SPP " + portName + " failed " + SafeExceptionText(ex));
                    return error;
                }
            }
        }

        private string SendBridgeCommandForMode(int mode, string ip, string command, int timeoutMs, bool pumpUi)
        {
            if (mode == 2 || mode == 6) return SendBridgeBtCommand(command, timeoutMs, pumpUi);
            return SendBridgeCommandTo(ip, command, timeoutMs, pumpUi);
        }

        private static string BridgeAttr(string line, string key)
        {
            if (line == null || key == null || key.Length == 0) return "";
            string marker = key + "=";
            string[] parts = line.Split(new char[] { ' ' });
            int i;
            for (i = 0; i < parts.Length; i++)
            {
                string part = parts[i];
                if (part.StartsWith(marker))
                    return part.Substring(marker.Length);
            }
            return "";
        }

        private static long ParseLongOrKeep(string value, long fallback)
        {
            try
            {
                if (value == null || value.Length == 0) return fallback;
                return long.Parse(value);
            }
            catch { return fallback; }
        }

        private static string ShortValue(string text, int max)
        {
            if (text == null) return "";
            if (text.Length <= max) return text;
            if (max <= 3) return text.Substring(0, max);
            return text.Substring(0, max - 3) + "...";
        }

        private static string BridgeCounterText(long value)
        {
            return value < 0 ? "-" : value.ToString();
        }

        private void UpdateBridgeDiagnosticsFromResponse(string response)
        {
            if (response == null) response = "";
            string[] lines = response.Replace("\r", "\n").Split(new char[] { '\n' });
            int i;
            for (i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                bridgePdaToM5Bytes = ParseLongOrKeep(BridgeAttr(line, "pda_tx"), bridgePdaToM5Bytes);
                bridgeM5ToPdaBytes = ParseLongOrKeep(BridgeAttr(line, "pda_rx"), bridgeM5ToPdaBytes);
                bridgeBleTxBytes = ParseLongOrKeep(BridgeAttr(line, "ble_tx"), bridgeBleTxBytes);
                bridgeBleRxBytes = ParseLongOrKeep(BridgeAttr(line, "ble_rx"), bridgeBleRxBytes);
                bridgeBleRxDropped = ParseLongOrKeep(BridgeAttr(line, "ble_rx_drop"), bridgeBleRxDropped);
                bridgeBleRxOversized = ParseLongOrKeep(BridgeAttr(line, "ble_rx_large"), bridgeBleRxOversized);
                bridgeBleRxCleared = ParseLongOrKeep(BridgeAttr(line, "ble_rx_clear"), bridgeBleRxCleared);
                bridgePdaForwardedFrames = ParseLongOrKeep(BridgeAttr(line, "pda_frames"), bridgePdaForwardedFrames);
                bridgePdaPartialWrites = ParseLongOrKeep(BridgeAttr(line, "pda_partial"), bridgePdaPartialWrites);
                bridgePdaWriteFailures = ParseLongOrKeep(BridgeAttr(line, "pda_write_fail"), bridgePdaWriteFailures);
                bridgePdaAbortedFrames = ParseLongOrKeep(BridgeAttr(line, "pda_tx_abort"), bridgePdaAbortedFrames);
                bridgePdaPendingBytes = ParseLongOrKeep(BridgeAttr(line, "pda_pending"), bridgePdaPendingBytes);
                string sec = BridgeAttr(line, "sec");
                string auth = BridgeAttr(line, "auth");
                string bond = BridgeAttr(line, "bond");
                string probe = BridgeAttr(line, "mc_probe");
                string ready = BridgeAttr(line, "mc_ready");
                string err = BridgeAttr(line, "err");
                if (sec.Length > 0) bridgeBleSecure = sec;
                if (auth.Length > 0) bridgeBleAuth = auth;
                if (bond.Length > 0) bridgeBleBond = bond;
                if (probe.Length > 0) bridgeMeshCoreProbe = probe;
                if (ready.Length > 0) bridgeMeshCoreReady = ready;
                if (err.Length > 0) bridgeBleError = err;
            }
            BuildBridgeDiagnosticsText();
            RefreshDevBridgeDiagnostics();
        }

        private void BuildBridgeDiagnosticsText()
        {
            string lastResponse = bridgeLastResponse == null ? "" : bridgeLastResponse.Replace("\r", " ").Replace("\n", " | ");
            string current = meshCoreCurrentCommand == null ? "-" :
                meshCoreCurrentCommand.CommandCode.ToString("X2") + FormatMeshCoreQueueLabel(meshCoreCurrentCommand) +
                FormatMeshCoreAttemptLabel(meshCoreCurrentCommand);
            bridgeLastDiagnostics =
                "BRIDGE DATA FLOW\r\n" +
                "PDA->M5: " + bridgePdaToM5Bytes.ToString() + " B\r\n" +
                "M5->PDA: " + bridgeM5ToPdaBytes.ToString() + " B\r\n" +
                "BLE TX/RX: " + bridgeBleTxBytes.ToString() + " / " + bridgeBleRxBytes.ToString() + " B\r\n" +
                "MC raw TX/RX: " + meshCoreRawTxBytes.ToString() + " / " + meshCoreRawRxBytes.ToString() + " B\r\n" +
                "MC RX frames/ch/DM/invalid: " + meshCoreParsedRxFrames.ToString() + " / " +
                meshCoreParsedChannelMessages.ToString() + " / " + meshCoreParsedDirectMessages.ToString() + " / " +
                meshCoreMessageParseErrors.ToString() + "\r\n" +
                "M5 RX drop/large/reset: " + BridgeCounterText(bridgeBleRxDropped) + " / " +
                BridgeCounterText(bridgeBleRxOversized) + " / " + BridgeCounterText(bridgeBleRxCleared) + "\r\n" +
                "M5 frames/partial/fail/abort: " + BridgeCounterText(bridgePdaForwardedFrames) + " / " +
                BridgeCounterText(bridgePdaPartialWrites) + " / " + BridgeCounterText(bridgePdaWriteFailures) + " / " +
                BridgeCounterText(bridgePdaAbortedFrames) + " pending=" + BridgeCounterText(bridgePdaPendingBytes) + " B\r\n" +
                "MC probe: " + (bridgeMeshCoreProbe.Length == 0 ? "-" : bridgeMeshCoreProbe) +
                " ready=" + (bridgeMeshCoreReady.Length == 0 ? "-" : bridgeMeshCoreReady) + "\r\n" +
                "BLE sec/auth/bond: " + (bridgeBleSecure.Length == 0 ? "-" : bridgeBleSecure) +
                "/" + (bridgeBleAuth.Length == 0 ? "-" : bridgeBleAuth) +
                "/" + (bridgeBleBond.Length == 0 ? "-" : bridgeBleBond) + "\r\n" +
                "\r\nMESHCORE LIVE\r\n" +
                "Queue/current: " + meshCoreCommandQueue.Count.ToString() + " / " + ShortValue(current, 34) + "\r\n" +
                "ACK/retry/timeout/fail: " + meshCoreAckCount.ToString() + " / " +
                meshCoreRetryCount.ToString() + " / " + meshCoreTimeoutCount.ToString() + " / " + meshCoreTxFailCount.ToString() + "\r\n" +
                "Last TX: " + ShortValue(meshCoreLastTxLabel, 34) + " " + MeshCoreDebugAge(meshCoreLastTxAt) + "\r\n" +
                "Last RX: " + MeshCoreDebugAge(meshCoreLastRxAt) +
                "  ACK: " + ShortValue(meshCoreLastAck, 18) + " " + MeshCoreDebugAge(meshCoreLastAckAt) + "\r\n" +
                "Last cmd: " + ShortValue(bridgeLastCommand, 26) + "\r\n" +
                "Last rsp: " + ShortValue(lastResponse, 52) +
                (bridgeBleError.Length == 0 ? "" : "\r\nBLE err: " + ShortValue(bridgeBleError, 42));
        }

        private static string MeshCoreDebugAge(DateTime when)
        {
            if (when == DateTime.MinValue) return "-";
            double seconds;
            try { seconds = DateTime.Now.Subtract(when).TotalSeconds; }
            catch { return "-"; }
            if (seconds < 0) seconds = 0;
            if (seconds < 60) return ((int)seconds).ToString() + "s";
            if (seconds < 3600) return ((int)(seconds / 60)).ToString() + "m";
            return ((int)(seconds / 3600)).ToString() + "h";
        }

        private void RefreshDevBridgeDiagnostics()
        {
            if (bridgeLastDiagnostics == null || bridgeLastDiagnostics.Length == 0) return;
            if (activeProtocol == ProtocolMeshCore || GetConnectMode() == 3 || GetConnectMode() == 6)
                devTelemetry.Text = bridgeLastDiagnostics;
        }

        private void ParseBridgeBleList(string response)
        {
            bridgeBleDevices.Items.Clear();
            if (response == null) response = "";
            string[] lines = response.Replace("\r", "\n").Split(new char[] { '\n' });
            string wantedProfile = GetBridgeBleProfileToken();
            int preferredListIndex = -1;
            int i;
            for (i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.IndexOf("PMB BLEDEV") != 0) continue;
                string idxText = BridgeAttr(line, "idx");
                string profile = BridgeAttr(line, "profile");
                string rssi = BridgeAttr(line, "rssi");
                string addr = BridgeAttr(line, "addr");
                string name = BridgeAttr(line, "name");
                int idx = 0;
                try { idx = int.Parse(idxText); } catch { }
                BridgeBleDeviceItem item = new BridgeBleDeviceItem(idx, profile, addr, name, rssi);
                int listIndex = bridgeBleDevices.Items.Add(item);
                if (preferredListIndex < 0)
                {
                    if (wantedProfile == "AUTO" && profile.Length > 0)
                        preferredListIndex = listIndex;
                    else if (String.Compare(profile, wantedProfile, true) == 0)
                        preferredListIndex = listIndex;
                }
            }
            if (bridgeBleDevices.Items.Count > 0)
                bridgeBleDevices.SelectedIndex = preferredListIndex >= 0 ? preferredListIndex : 0;
            if (bridgeBleDevices.Items.Count == 0)
                bridgeBleStatus.Text = "BLE found: 0 / " + wantedProfile;
            else if (preferredListIndex < 0 && wantedProfile != "AUTO")
                bridgeBleStatus.Text = "No " + wantedProfile + " target. Pick manually.";
            else
                bridgeBleStatus.Text = "BLE found: " + bridgeBleDevices.Items.Count.ToString() + " / " + wantedProfile;
        }

        private void BridgeBleScanClick(object sender, EventArgs e)
        {
            try
            {
                if (bridgeBleScanBusy)
                {
                    bridgeBleScanCancelRequested = true;
                    bridgeBleStatus.Text = "Scan cancel requested...";
                    bridgeBleScanButton.Enabled = false;
                    return;
                }
                if (GetConnectMode() == 3) ApplyBridgeApDefaults();
                bridgeBleScanProfile = GetBridgeBleProfileToken();
                bridgeBleScanMode = GetConnectMode();
                bridgeBleScanCommandIp = BridgeCommandIp();
                bridgeBleScanCancelRequested = false;
                bridgeBleScanBusy = true;
                bridgeBleDevices.Items.Clear();
                bridgeBleStatus.Text = "Scanning... please wait";
                SetBridgeScanUi(true);
                System.Threading.Thread worker = new System.Threading.Thread(new System.Threading.ThreadStart(BridgeBleScanWorker));
                worker.Start();
                ShowPanel(connectPanel);
            }
            catch (Exception ex)
            {
                bridgeBleScanBusy = false;
                SetBridgeScanUi(false);
                string error = SafeExceptionText(ex);
                AppendRawLog("BRIDGE BLE scan exception " + error);
                MessageBox.Show("BLE Scan failed:\r\n" + error + "\r\n\r\nBridge: " + BridgeCommandIp() + ":4499", "MeshPDA-CE");
            }
        }

        private void SetBridgeScanUi(bool scanning)
        {
            bridgeBleScanButton.Text = scanning ? "Cancel" : "BLE Scan";
            bridgeBleScanButton.Enabled = true;
            bridgeBleConnectButton.Enabled = !scanning;
            bridgeBleDevices.Enabled = !scanning;
            bridgeBlePin.Enabled = !scanning;
            bridgeBlePinDone.Enabled = bridgeBlePin.Enabled;
        }

        private void SetBridgeProgress(string text)
        {
            if (text == null) text = "";
            try { bridgeBleStatus.Text = text; } catch { }
            try { connectSessionStatus.Text = text; } catch { }
            try { status.Text = text; } catch { }
            try { Application.DoEvents(); } catch { }
        }

        private void SetBridgeProgressFromWorker(string text)
        {
            try { BeginInvoke(new EventHandler(BridgeProgressInvoke), new object[] { new BridgeStatusUpdate(text), EventArgs.Empty }); } catch { }
        }

        private void BridgeProgressInvoke(object sender, EventArgs e)
        {
            BridgeStatusUpdate update = sender as BridgeStatusUpdate;
            if (update == null) return;
            try { bridgeBleStatus.Text = update.Text; } catch { }
        }

        private void BridgeBleScanWorker()
        {
            BridgeBleScanResult result = new BridgeBleScanResult();
            string stage = "initialize";
            try
            {
                string commandIp = bridgeBleScanCommandIp;
                AppendRawLogFileOnly("BRIDGE BLE scan begin mode=" + bridgeBleScanMode.ToString() + " com=" + GetSelectedSerialCom() + " profile=" + bridgeBleScanProfile);
                stage = "profile-command";
                SetBridgeProgressFromWorker("Bridge scan: profile...");
                string profileReply=SendBridgeCommandForMode(bridgeBleScanMode, commandIp, "PMB PROFILE " + bridgeBleScanProfile, 2500, false);
                if(!BridgeCommandReply.Accepts(profileReply,"profile="+bridgeBleScanProfile))throw new InvalidOperationException(BridgeCommandReply.Failure(profileReply,"scan profile"));
                stage = "mode-command";
                SetBridgeProgressFromWorker("Bridge scan: mode...");
                if (bridgeBleScanMode == 3){string modeReply=SendBridgeCommandTo(commandIp,"PMB MODE WIFI_BLE",2500,false);if(!BridgeCommandReply.Accepts(modeReply,"mode=WIFI_BLE"))throw new InvalidOperationException(BridgeCommandReply.Failure(modeReply,"scan mode"));}
                stage = "start-command";
                SetBridgeProgressFromWorker("Scanning... 18s");
                string startResponse = SendBridgeCommandForMode(bridgeBleScanMode, commandIp, "PMB BLESCAN START 8", 3500, false);
                if (!BridgeCommandReply.Accepts(startResponse,"ble_scan_started") && startResponse.IndexOf("PMB WARN ble_scan_already_running")<0)
                {
                    result.Response = startResponse;
                    result.Cancelled = bridgeBleScanCancelRequested;
                    try { BeginInvoke(new EventHandler(BridgeBleScanDone), new object[] { result, EventArgs.Empty }); } catch { }
                    return;
                }

                string statusResponse = startResponse;
                DateTime end = DateTime.Now.AddSeconds(18);
                stage = "status-poll";
                while (DateTime.Now < end)
                {
                    if (bridgeBleScanCancelRequested) break;
                    System.Threading.Thread.Sleep(900);
                    int remain = (int)Math.Ceiling(end.Subtract(DateTime.Now).TotalSeconds);
                    if (remain < 0) remain = 0;
                    SetBridgeProgressFromWorker("Scanning... " + remain.ToString() + "s");
                    statusResponse = SendBridgeCommandForMode(bridgeBleScanMode, commandIp, "PMB BLESCAN STATUS", 3500, false);
                    if (statusResponse.IndexOf("status=done") >= 0 ||
                        statusResponse.IndexOf("status=idle") >= 0 ||
                        statusResponse.IndexOf("PMB ERR") >= 0 ||
                        statusResponse.IndexOf("bridge_cmd_unreachable") >= 0)
                        break;
                }

                if (bridgeBleScanCancelRequested)
                {
                    result.Response = statusResponse;
                    result.Cancelled = true;
                }
                else
                {
                    stage = "read-list";
                    SetBridgeProgressFromWorker("Reading BLE list...");
                    result.Response = SendBridgeCommandForMode(bridgeBleScanMode, commandIp, "PMB BLELIST", 5000, false);
                    if (result.Response == null || result.Response.Length == 0) result.Response = statusResponse;
                }
                result.Cancelled = bridgeBleScanCancelRequested;
            }
            catch (Exception ex)
            {
                result.Error = SafeExceptionText(ex);
                AppendRawLogFileOnly("BRIDGE BLE scan exception stage=" + stage + " mode=" + bridgeBleScanMode.ToString() + " com=" + GetSelectedSerialCom() + " error=" + result.Error);
            }
            try { BeginInvoke(new EventHandler(BridgeBleScanDone), new object[] { result, EventArgs.Empty }); } catch { }
        }

        private void BridgeBleScanDone(object sender, EventArgs e)
        {
            BridgeBleScanResult result = sender as BridgeBleScanResult;
            bridgeBleScanBusy = false;
            SetBridgeScanUi(false);
            if (result == null)
            {
                bridgeBleStatus.Text = "BLE scan failed";
                return;
            }
            if (result.Cancelled)
            {
                bridgeBleStatus.Text = "Scan cancelled";
                AppendRawLog("BRIDGE BLE scan cancelled");
                return;
            }
            if (result.Error != null && result.Error.Length > 0)
            {
                bridgeBleStatus.Text = "BLE scan failed";
                AppendRawLog("BRIDGE BLE scan exception " + result.Error);
                MessageBox.Show("BLE Scan failed:\r\n" + result.Error, "MeshPDA-CE");
                return;
            }
            string response = result.Response == null ? "" : result.Response;
            bridgeLastResponse = response;
            if (response.Length > 0)
            {
                UpdateBridgeDiagnosticsFromResponse(response);
                AppendRawLog("BRIDGE CMD PMB BLESCAN");
                RecordBridgeReply("PMB BLELIST", response);
                AppendRawLog(Shorten(response.Replace("\r", " ").Replace("\n", " | "), 120));
            }
            ParseBridgeBleList(response);
            if (bridgeBleScanMode == 6 &&
                (response.IndexOf("PMB ERR SPP") >= 0 || response.IndexOf("PMB WARN no_response") >= 0))
            {
                bridgeBleStatus.Text = "Bluetooth COM command failed";
                MessageBox.Show("Bluetooth SPP command failed:\r\n" + Shorten(response, 220) + "\r\n\r\nCheck the outgoing COM port, M5 BT>Bridge>BLE mode, pairing and SPP connection.", "MeshPDA-CE");
                ShowPanel(connectPanel);
                return;
            }
            if (response.IndexOf("bridge_cmd_unreachable") >= 0)
            {
                bridgeBleStatus.Text = "Bridge command port not reachable";
                MessageBox.Show("MeshPDA-Bridge command port is not reachable.\r\n\r\nCheck:\r\n- PDA is connected to SSID MeshPDA-Bridge\r\n- bridge IP is 192.168.77.1\r\n- M5 firmware is running", "MeshPDA-CE");
            }
            ShowPanel(connectPanel);
        }

        private bool PrepareBridgeBleConnection()
        {
            return PrepareBridgeBleConnection(true);
        }

        private bool PrepareBridgeBleConnection(bool applyBridgeMode)
        {
            if (applyingBlePin) return false;
            applyingBlePin = true;
            HideTextKeyboard();
            bridgeBleDevices.Enabled = bridgeBleProfileBox.Enabled = bridgeBlePin.Enabled = bridgeBlePinDone.Enabled = false;
            bridgeBleScanButton.Enabled = bridgeBleConnectButton.Enabled = connectModeBox.Enabled = false;
            try { return PrepareBridgeBleConnectionCore(applyBridgeMode); }
            finally
            {
                applyingBlePin = false;
                bridgeBleDevices.Enabled = bridgeBleProfileBox.Enabled = connectModeBox.Enabled = true;
                bridgeBleScanButton.Enabled = bridgeBleConnectButton.Enabled = true;
                bridgeBlePin.Enabled = true;
                bridgeBlePinDone.Enabled = bridgeBlePin.Enabled;
            }
        }

        private bool PrepareBridgeBleConnectionCore(bool applyBridgeMode)
        {
            int mode = GetConnectMode();
            if (mode == 3) ApplyBridgeApDefaults();

            BridgeBleDeviceItem item = bridgeBleDevices.SelectedItem as BridgeBleDeviceItem;
            string connectTarget = item == null ? "LAST" : item.Index.ToString();
            bool applyNodePin = item != null || GetBridgeBleProfileToken() != "AUTO";
            string pin = bridgeBlePin.Text;
            if (applyNodePin && !IsValidBlePin(pin))
            { MessageBox.Show("BLE PIN must contain exactly six digits.", "MeshPDA-CE"); return false; }
            HideTextKeyboard();

            SetBridgeProgress("Bridge 1/5: profile...");
            string commandIp = BridgeCommandIp();
            string profileResponse = SendBridgeCommandForMode(mode, commandIp, "PMB PROFILE " + GetBridgeBleProfileToken(), 2500, true);
            if(!CheckBridgePrepareReply(profileResponse,"profile="+GetBridgeBleProfileToken(),"profile"))return false;
            if (applyBridgeMode && mode == 3)
            {
                SetBridgeProgress("Bridge 2/5: mode...");
                string modeResponse = SendBridgeCommandForMode(mode, commandIp, "PMB MODE WIFI_BLE", 2500, true);
                if(!CheckBridgePrepareReply(modeResponse,"mode=WIFI_BLE","mode"))return false;
            }
            if (item != null)
            {
                SetBridgeProgress("Bridge 3/5: select target...");
                string selectResponse = SendBridgeCommandForMode(mode, commandIp, "PMB BLESELECT " + item.Index.ToString(), 4000, true);
                if(!CheckBridgePrepareReply(selectResponse,"ble_selected","target selection"))return false;
                bridgeBleStatus.Text = "Connecting " + item.Profile + " " + item.Name + "...";
            }
            else
            {
                bridgeBleStatus.Text = "Connecting saved BLE target...";
            }
            if (applyNodePin)
            {
                // Give both transports the same checked PIN. Keep it out of the log.
                string pinResponse = SendBridgeCommandForMode(mode, commandIp, "PMB BLEPIN " + pin, 4000, true);
                if(!CheckBridgePrepareReply(pinResponse,"ble_pin_set","BLE PIN setup"))return false;
                SaveBlePinForKey(BlePinKey(item), pin);
            }
            try { Application.DoEvents(); } catch { }
            // BLE security plus the MeshCore AppStart probe run on the bridge, so keep
            // this serial reply window longer than the bridge's complete readiness check.
            SetBridgeProgress("Bridge 4/5: BLE connect (up to 60s)...");
            string response = SendBridgeCommandForMode(mode, commandIp, "PMB BLECONNECT " + connectTarget, 60000, true);
            bridgeLastResponse = response;
            UpdateBridgeDiagnosticsFromResponse(response);
            bool ok = BridgeCommandReply.Accepts(response,"ble_connected");
            if (ok)
                bridgeBleStatus.Text = "BLE connected";
            else if (bridgeMeshCoreProbe.Length > 0 && bridgeMeshCoreProbe != "-" && bridgeMeshCoreProbe != "idle")
                bridgeBleStatus.Text = "MeshCore " + bridgeMeshCoreProbe;
            else if (bridgeBleError.Length > 0)
                bridgeBleStatus.Text = ShortValue(bridgeBleError, 32);
            else
                bridgeBleStatus.Text = "BLE connect failed";
            if (ok)
            {
                try { System.Threading.Thread.Sleep(350); } catch { }
                SetBridgeProgress("Bridge 5/5: status...");
                try { SendBridgeCommandForMode(mode, commandIp, "PMB STATUS", 2500, true); } catch { }
            }
            return ok;
        }

        private bool CheckBridgePrepareReply(string reply,string token,string step)
        {
            if(BridgeCommandReply.Accepts(reply,token))return true;
            bridgeBleStatus.Text="Bridge stopped at "+step;
            string failure=BridgeCommandReply.Failure(reply,step);
            status.Text=failure;AppendRawLog("BRIDGE prepare stopped at "+step+"; no verified acknowledgement");
            MessageBox.Show(failure,"MeshPDA-Bridge");return false;
        }

        private void BridgeBleConnectClick(object sender, EventArgs e)
        {
            try
            {
                if (bridgeBleDevices.SelectedItem == null)
                {
                    MessageBox.Show(BridgeBleNotReadyText(), "MeshPDA-Bridge");
                    return;
                }
                // Connect is the single action for both protocols: ConnectClick
                // prepares M5->node BLE and then opens the PDA data session.
                ConnectClick(sender, e);
            }
            catch (Exception ex)
            {
                string error = SafeExceptionText(ex);
                AppendRawLog("BRIDGE BLE connect exception " + error);
                MessageBox.Show("Bridge/BLE connection failed:\r\n" + error, "MeshPDA-CE");
            }
        }

        private void ConnectMeshCoreBridgeBle()
        {
            if (GetConnectMode() == 6)
            {
                ConnectMeshCoreBridgeBtBle();
                return;
            }
            host.Text = bridgeIp.Text;
            portBox.Text = bridgePort.Text;
            bool bridgeReady = false;
            try { bridgeReady = PrepareBridgeBleConnection(); }
            catch (Exception ex)
            {
                string error = SafeExceptionText(ex);
                AppendRawLog("MESHCORE bridge prepare exception " + error);
                MessageBox.Show("MeshCore WiFi>Bridge>BLE prepare failed:\r\n" + error, "MeshPDA-CE");
                ShowPanel(connectPanel);
                return;
            }
            if (!bridgeReady)
            {
                MessageBox.Show(BridgeBleNotReadyText(), "MeshPDA-CE");
                ShowPanel(connectPanel);
                return;
            }
            if (!StartMeshCoreRawSession(host.Text.Trim(), ParsePortOrDefault(portBox.Text, 4403), "bridge"))
            {
                status.Text = "MeshCore WiFi>Bridge>BLE data not reachable";
                MessageBox.Show("BLE target is ready, but the bridge TCP data session could not start. Check the M5 data port and try Connect to retry.", "MeshPDA-CE");
                ShowPanel(connectPanel);
            }
            else
            {
                status.Text = "MeshCore bridge data connecting...";
                UpdateOverviewStatus("RCN");
                SetBridgeProgress("Bridge data: connecting...");
            }
        }

        private void SerialSettingsChanged(object sender, EventArgs e)
        {
            OptionItem port = bridgeComBox.SelectedItem as OptionItem;
            if (port != null && port.Text != null && port.Text.Length > 0)
                selectedSerialComCache = port.Text;
            OptionItem baud = bridgeBaudBox.SelectedItem as OptionItem;
            if (baud != null && baud.Value > 0)
                selectedSerialBaudCache = baud.Value;
        }

        private void ConnectMeshCoreBridgeBtBle()
        {
            bool bridgeReady = false;
            try { bridgeReady = PrepareBridgeBleConnection(); }
            catch (Exception ex)
            {
                string error = SafeExceptionText(ex);
                AppendRawLog("MESHCORE BT>Bridge>BLE prepare exception " + error);
                MessageBox.Show("MeshCore BT>Bridge>BLE prepare failed:\r\n" + error + "\r\n\r\nCheck that the M5 is in BT>Bridge>BLE mode and Windows Mobile has a paired outgoing SPP COM port.", "MeshPDA-CE");
                ShowPanel(connectPanel);
                return;
            }
            if (!bridgeReady)
            {
                MessageBox.Show(BridgeBleNotReadyText(), "MeshPDA-CE");
                ShowPanel(connectPanel);
                return;
            }

            string startResponse = SendBridgeBtCommand("PMB DATA START", 3500, true);
            if (startResponse.IndexOf("PMB OK data_started") < 0)
            {
                AppendRawLog("MESHCORE SPP tunnel start failed " + Shorten(startResponse, 80));
                MessageBox.Show("The M5 BLE connection is ready, but it did not start the Bluetooth data tunnel:\r\n" + Shorten(startResponse, 220), "MeshPDA-CE");
                ShowPanel(connectPanel);
                return;
            }

            SerialPort serialPort = bridgeBtCommandPort;
            bridgeBtCommandPort = null;
            if (serialPort != null && StartMeshCoreRawSerialSession(serialPort))
            {
                AppendMeshCoreReadOnlyPlan("BT SPP " + GetSelectedSerialCom() + " > M5 > BLE MeshCore");
                status.Text = "MeshCore Bluetooth bridge connected";
                UpdateOverviewStatus(status.Text);
                AppendRawLog("MESHCORE Bluetooth SPP > M5 > MeshCore BLE data session connected");
            }
            else
            {
                status.Text = "MeshCore Bluetooth stream not reachable";
                MessageBox.Show("The M5 tunnel started, but the Bluetooth SPP data stream could not start. Check the selected COM port and try again.", "MeshPDA-CE");
                ShowPanel(connectPanel);
            }
        }

        private bool TryReconnectMeshCoreBridgeBtBle()
        {
            try
            {
                if (!PrepareBridgeBleConnection()) return false;
                string response = SendBridgeBtCommand("PMB DATA START", 3500, false);
                if (response.IndexOf("PMB OK data_started") < 0)
                {
                    AppendRawLogFileOnly("RECONNECT BT SPP tunnel start failed " + Shorten(response, 100));
                    return false;
                }
                SerialPort port = bridgeBtCommandPort;
                bridgeBtCommandPort = null;
                return port != null && StartMeshCoreRawSerialSession(port);
            }
            catch (Exception ex)
            {
                AppendRawLogFileOnly("RECONNECT BT SPP failed " + SafeExceptionText(ex));
                return false;
            }
        }

        private string BridgeBleNotReadyText()
        {
            if (GetConnectMode() == 6)
                return "BT>Bridge>BLE did not become ready.\r\n\r\nCheck:\r\n- M5 display shows BT>Bridge>BLE (use its A button to cycle modes)\r\n- Windows Mobile Bluetooth is on and paired with MeshPDA-Bridge\r\n- the paired outgoing SPP COM port is selected below\r\n- the M5 is near the selected node and " + ActiveProtocolName() + " is selected.";
            if (bridgeBleDevices.SelectedItem == null)
                return "Bridge BLE target is not selected yet.\r\n\r\nRun BLE Scan, choose the SenseCAP/Heltec target, then press Connect.";
            if (bridgeMeshCoreProbe.Length > 0 && bridgeMeshCoreProbe != "-" && bridgeMeshCoreProbe != "idle")
                return "MeshCore bridge handshake did not finish.\r\n\r\nProbe: " + bridgeMeshCoreProbe +
                    "\r\nReady: " + (bridgeMeshCoreReady.Length == 0 ? "-" : bridgeMeshCoreReady) +
                    "\r\nSecurity/auth/bond: " + (bridgeBleSecure.Length == 0 ? "-" : bridgeBleSecure) +
                    "/" + (bridgeBleAuth.Length == 0 ? "-" : bridgeBleAuth) +
                    "/" + (bridgeBleBond.Length == 0 ? "-" : bridgeBleBond) +
                    (bridgeBleError.Length == 0 ? "" : "\r\nError: " + bridgeBleError);
            return "BLE connect failed.\r\n\r\nCheck:\r\n- PDA is connected to MeshPDA-Bridge Wi-Fi\r\n- phone/app is not already connected to the target\r\n- selected target matches current profile\r\n- M5 bridge is near the node/client.";
        }

        private void BridgeStatusClick(object sender, EventArgs e)
        {
            int mode = GetConnectMode();
            if (mode == 0)
            {
                MessageBox.Show("Direct TCP mode has no bridge. Use Scan/Test/Connect.", "MeshPDA-CE");
                return;
            }
            MessageBox.Show(SendBridgeCommandForMode(mode, BridgeCommandIp(), "PMB STATUS", 4000, true), "MeshPDA-Bridge");
        }

        private void BridgeSetTargetClick(object sender, EventArgs e)
        {
            int mode = GetConnectMode();
            if (mode == 0)
            {
                MessageBox.Show("Direct TCP target is the IP/port above.", "MeshPDA-CE");
                return;
            }
            if (mode == 1 || mode == 3 || mode == 4)
            {
                host.Text = bridgeIp.Text;
                portBox.Text = bridgePort.Text;
            }
            if (mode == 1 || mode == 2)
                MessageBox.Show(SendBridgeCommandForMode(mode, BridgeCommandIp(), "PMB TARGET " + bridgeTargetIp.Text.Trim() + " " + bridgeTargetPort.Text.Trim(), 4000, true), "MeshPDA-Bridge");
            else
                MessageBox.Show("BLE target is selected with BLE Scan / Use.\r\nCurrent profile: " + GetBridgeBleProfileToken(), "MeshPDA-Bridge");
        }

        private void MenuClick(object sender, EventArgs e)
        {
            if (protocolChooserPanel.Visible) return;
            ShowPanel((Panel)((Button)sender).Tag);
        }

        private void ProtocolMeshtasticClick(object sender, EventArgs e)
        {
            SelectProtocol(ProtocolMeshtastic);
        }

        private void ProtocolMeshCoreClick(object sender, EventArgs e)
        {
            SelectProtocol(ProtocolMeshCore);
        }

        private void ShowProtocolChooser()
        {
            HideTextKeyboard();
            // The protocol choice is a launch screen, not an ordinary content
            // panel.  Hide the normal PDA chrome so the artwork can use the
            // whole client area (the Windows title/status bar remains visible).
            overviewPanel.Visible = false;
            mainMenuPanel.Visible = false;
            softKeyboardPanel.Visible = false;
            protocolChooserPanel.Left = 0;
            protocolChooserPanel.Top = 0;
            protocolChooserPanel.Width = ClientSize.Width;
            protocolChooserPanel.Height = ClientSize.Height;
            protocolChooserPanel.Visible = true;
            protocolChooserPanel.BringToFront();
            LayoutProtocolChooser();
            protocolChooserPanel.Invalidate();
        }

        private void SelectProtocol(int protocol)
        {
            if (protocolChosen && protocol != activeProtocol)
            {
                MessageBox.Show("Exit the app before selecting another protocol.", "MeshPDA-CE");
                return;
            }
            activeProtocol = protocol;
            PopulateConnectModes();
            // The M5 bridge is the normal MeshCore path.  Apply it when the
            // user explicitly chooses MeshCore; advanced users may still pick
            // a different route afterwards in CONNECT.
            RestoreProtocolAppPreferences(protocol);
            SelectBridgeBleProfileForProtocol();
            EnsureProtocolDataFolders();
            RestoreProtocolState();
            appPreferencesDirty = true; SaveAppPreferences();
            UpdateMemoryStatus("");
            UpdateProtocolUi();
            if (activeProtocol == ProtocolMeshCore)
            {
                RefreshMeshCoreContactRows();
                status.Text = "MeshCore selected - choose connection";
                localNode.Text = "Local contact: unknown";
                SetOverviewState("MC", uiBlue);
                ShowPanel(connectPanel);
            }
            else
            {
                status.Text = "Meshtastic selected";
                localNode.Text = localNodeInfo == null ? "Local node: unknown" : "Local node: " + localNodeInfo.NumberText;
                SetOverviewState("MT", uiBlue);
                ShowPanel(connectPanel);
            }
        }

        private string ActiveProtocolName()
        {
            return activeProtocol == ProtocolMeshCore ? "MeshCore" : "Meshtastic";
        }

        private string GetOverviewCountText()
        {
            if (activeProtocol == ProtocolMeshCore)
            {
                string text = "C:" + meshCoreContactIds.Count.ToString();
                int unread = meshCoreUnreadDirectCount + meshCoreUnreadPublicCount;
                if (unread > 0) text += "!";
                else if (meshCoreNewContactCount > 0) text += "+";
                return text;
            }
            return "N:" + nodeItemsByNumber.Count.ToString();
        }

        private void UpdateProtocolUi()
        {
            devApiLabel.Text = activeProtocol == ProtocolMeshCore ? "MeshCore Companion API" : "Meshtastic API";
            if (activeProtocol == ProtocolMeshCore)
            {
                chatMainTab.Text = "Channels";
                chatPrivateTab.Text = "Contacts";
                chatAdminTab.Text = chatAdminTab.Width < 58 ? "Room" : "Rooms";
                chatChannelInfo.Text = "MeshCore - live adapter";
                connectModeTitle.Text = "MeshCore bridge / companion";
                connectModeDetails.Text = "MeshCore live preview over LinkTool.\r\nRX sync and guarded public/direct TX are enabled.\r\nTrace, rooms and channel writes stay guarded.";
            }
            else
            {
                chatMainTab.Text = "Channels";
                chatPrivateTab.Text = "Private";
                chatAdminTab.Text = "Events";
                UpdateConnectModeUi();
                UpdateChatChannelInfo();
            }
            UpdateProtocolMenuLabels();
            RelayoutMenuButtons();
            UpdateProtocolSensitiveSettings();
            UpdateChannelPanelMode();
            overviewNodes.Text = GetOverviewCountText();
            RefreshSettingsLayout();
            UpdateConnectModeUi();
            UpdateChatChannelInfo();
            LayoutChatTabs();
            nodesCanvas.Invalidate();
            chatCanvas.Invalidate();
            mapPanel.Invalidate();
        }

        private void UpdateProtocolSensitiveSettings()
        {
            bool meshCore = activeProtocol == ProtocolMeshCore;
            if (meshCore && autoReplyEnabled.Checked)
            {
                autoReplyEnabled.Checked = false;
                autoReplyUntil = DateTime.MinValue;
                autoReplyAnswered.Clear();
            }

            autoReplyEnabled.Enabled = !meshCore;
            autoReplyPrivateEnabled.Enabled = !meshCore;
            autoReplyMinutesBox.Enabled = !meshCore;
            autoReplyCooldownBox.Enabled = !meshCore;
        }

        private void UpdateProtocolMenuLabels()
        {
            Button mapButton = menuButtonsByPanel[mapPanel] as Button;
            if (mapButton != null) mapButton.Text = "MAP";
            Button chatButton = menuButtonsByPanel[chatPanel] as Button;
            if (chatButton != null) chatButton.Text = activeProtocol == ProtocolMeshCore ? "MSG" : "MSG";
            Button nodeButton = menuButtonsByPanel[nodesPanel] as Button;
            if (nodeButton != null)
            {
                if (activeProtocol == ProtocolMeshCore)
                    nodeButton.Text = nodeButton.Width < 64 ? "CONT" : "CONTACTS";
                else
                    nodeButton.Text = "NODE";
            }
            Button channelButton = menuButtonsByPanel[channelPanel] as Button;
            if (channelButton != null)
                channelButton.Text = channelButton.Width < 68 ? "CAN" : (activeProtocol == ProtocolMeshCore ? "CHANNELS" : "CHAN");
            Button connectButton = menuButtonsByPanel[connectPanel] as Button;
            if (connectButton != null) connectButton.Text = "CON";
            Button settingsButton = menuButtonsByPanel[settingsPanel] as Button;
            if (settingsButton != null) settingsButton.Text = "SET";
        }

        private void ShowPanel(Panel panel)
        {
            if (panel != chatPanel) CancelChatPointer();
            CancelChatSenderHold();
            HideTextKeyboard();
            protocolChooserPanel.Visible = false;
            overviewPanel.Visible = true;
            mainMenuPanel.Visible = true;
            int settingsShowTick = Environment.TickCount;
            if (panel == settingsPanel)
            {
                // Prepare native captions/styles while the old page is still
                // intact, not after SET starts painting over CONTACT.
                if (!appPreferencesLoading) TranslateAppControls(settingsPanel.Controls);
                RefreshSettingsSelection();
            }
            foreach (Control control in content.Controls) control.Visible = control == panel;
            RefreshMenuSelection(panel);
            panel.BringToFront();
            if(panel==devPanel){devLayoutDirty=true;RefreshFixedDevLayout();}
            if (panel == settingsPanel && !settingsFirstDisplay)
            {
                settingsFirstDisplay = true;
                settingsPanel.Refresh();
                AppendRawLogFileOnly("UI SET first show complete " + unchecked(Environment.TickCount - settingsShowTick).ToString() + "ms");
            }
            if (panel == chatPanel) UpdateChatChannelInfo();
            if (panel == mapPanel) mapPanel.Invalidate();
            if (!appPreferencesLoading && panel != settingsPanel) TranslateAppControls(panel.Controls);
        }

        private void RefreshMenuSelection(Panel panel)
        {
            foreach (DictionaryEntry entry in menuButtonsByPanel)
            {
                Button button = entry.Value as Button;
                if (button == null) continue;
                bool active = entry.Key == panel ||
                    (panel == devPanel && entry.Key == settingsPanel) ||
                    (panel == connectPanel && entry.Key == settingsPanel);
                button.ForeColor = active ? uiAccentText : uiMuted;
                button.BackColor = active ? uiNavSelected : uiPanel;
            }
        }

        private void MapZoomInClick(object sender, EventArgs e)
        {
            if (mapZoom < 18) mapZoom++;
            ClearMapContactPopup();
            mapPanel.Invalidate();
        }

        private void MapZoomOutClick(object sender, EventArgs e)
        {
            if (mapZoom > 1) mapZoom--;
            ClearMapContactPopup();
            mapPanel.Invalidate();
        }

        private void MapLocateClick(object sender, EventArgs e)
        {
            ClearMapContactPopup();
            if (CenterMapOnLocalNode()) mapPanel.Invalidate();
            else MessageBox.Show("Local node has no GPS position yet.", "MeshPDA-CE");
        }

        private void ClearMapContactPopup()
        {
            mapPopupRecord = null;
            mapPopupBounds = Rectangle.Empty;
            mapPopupDetailButton = Rectangle.Empty;
        }

        private void MapLegendClick(object sender, EventArgs e)
        {
            mapLegendVisible = !mapLegendVisible;
            mapPanel.Invalidate();
        }

        private void MapPanelMouseDown(object sender, MouseEventArgs e)
        {
            mapLongPressTimer.Enabled = false;
            mapLongPressTriggered = false;
            mapPointerMoved=false;
            mapPanel.Capture=true;
            if (!mapPopupBounds.IsEmpty)
            {
                if (mapPopupBounds.Contains(new Point(e.X, e.Y)))
                {
                    mapPointerDown = new Point(e.X, e.Y);
                    mapDragging = false;
                    return;
                }
                mapPopupRecord = null;
                mapPopupBounds = Rectangle.Empty;
                mapPopupDetailButton = Rectangle.Empty;
                mapPanel.Invalidate();
            }
            mapDragging = true;
            mapDragStart = new Point(e.X, e.Y);
            mapPointerDown = new Point(e.X, e.Y);
            mapDragStartPixelX = LonToPixelX(mapCenterLon, mapZoom);
            mapDragStartPixelY = LatToPixelY(mapCenterLat, mapZoom);
            Point ignoredAnchor;
            mapLongPressTimer.Enabled=HitTestMapContact(mapPointerDown,out ignoredAnchor)!=null;
        }

        private void MapPanelMouseMove(object sender, MouseEventArgs e)
        {
            if (!mapDragging) return;
            if(MapPointDistance(new Point(e.X,e.Y),mapPointerDown)>14){mapPointerMoved=true;mapLongPressTimer.Enabled=false;}
            if(!mapPointerMoved)return;
            double centerX = mapDragStartPixelX - (e.X - mapDragStart.X);
            double centerY = mapDragStartPixelY - (e.Y - mapDragStart.Y);
            SetMapCenterFromPixels(centerX, centerY);
            mapPanel.Invalidate();
        }

        private void MapPanelMouseUp(object sender, MouseEventArgs e)
        {
            mapPanel.Capture=false;
            bool activateDetail = !mapPopupBounds.IsEmpty && mapPopupDetailButton.Contains(mapPointerDown) && mapPopupDetailButton.Contains(new Point(e.X, e.Y));
            mapLongPressTimer.Enabled = false;
            mapDragging = false;
            if (mapLongPressTriggered)
            {
                mapLongPressTriggered = false;
                return;
            }
            if (activateDetail)
            {
                OpenMapContactDetail();
                return;
            }
            if(!mapPointerMoved && mapPopupBounds.IsEmpty && MapPointDistance(mapPointerDown,new Point(e.X,e.Y))<=14){
                NodeRecord record=HitTestMapContact(new Point(e.X,e.Y),out mapPopupAnchor);
                if(record!=null){mapPopupRecord=record;mapPanel.Invalidate();return;}
            }
            if (!mapPopupBounds.IsEmpty && !mapPopupBounds.Contains(new Point(e.X, e.Y)))
            {
                mapPopupRecord = null;
                mapPopupBounds = Rectangle.Empty;
                mapPopupDetailButton = Rectangle.Empty;
                mapPanel.Invalidate();
            }
        }

        private void MapLongPressTimerTick(object sender, EventArgs e)
        {
            mapLongPressTimer.Enabled = false;
            if (!mapDragging || mapPointerMoved) return;
            // Map records are protocol-neutral. Keep this gesture available for
            // both MeshCore contacts and Meshtastic nodes in the shared NodeDB.
            NodeRecord record = HitTestMapContact(mapPointerDown, out mapPopupAnchor);
            if (record == null) return;
            mapPopupRecord = record;
            mapDragging = false;
            mapLongPressTriggered = true;
            mapPanel.Invalidate();
        }

        private NodeRecord HitTestMapContact(Point point, out Point markerPoint)
        {
            markerPoint = Point.Empty;
            double centerX = LonToPixelX(mapCenterLon, mapZoom);
            double centerY = LatToPixelY(mapCenterLat, mapZoom);
            double topLeftX = centerX - mapPanel.ClientSize.Width / 2.0;
            double topLeftY = centerY - mapPanel.ClientSize.Height / 2.0;
            int clusterCell = mapZoom <= 10 ? 58 : (mapZoom <= 12 ? 44 : 32);
            ArrayList singles = new ArrayList();
            Hashtable buckets = new Hashtable();
            foreach (DictionaryEntry entry in nodeItemsByNumber)
            {
                ListViewItem row = entry.Value as ListViewItem;
                NodeRecord record = row == null ? null : row.Tag as NodeRecord;
                if (record == null || record.Node == null || !record.Node.HasPosition) continue;
                if (!showPositionOnMap.Checked) continue;
                int x = (int)Math.Round(LonToPixelX(record.Node.LongitudeI / 10000000.0, mapZoom) - topLeftX);
                int y = (int)Math.Round(LatToPixelY(record.Node.LatitudeI / 10000000.0, mapZoom) - topLeftY);
                if (x < -40 || y < -20 || x > mapPanel.Width + 40 || y > mapPanel.Height + 20) continue;
                MapMarkerInfo marker = new MapMarkerInfo();
                marker.X = x;
                marker.Y = y;
                marker.Record = record;
                bool local = localNodeInfo != null && record.Node.Number == localNodeInfo.Number;
                if (local || mapZoom >= 14)
                {
                    singles.Add(marker);
                }
                else
                {
                    string key = (x / clusterCell).ToString() + ":" + (y / clusterCell).ToString();
                    ArrayList bucket = buckets[key] as ArrayList;
                    if (bucket == null)
                    {
                        bucket = new ArrayList();
                        buckets[key] = bucket;
                    }
                    bucket.Add(marker);
                }
            }

            ArrayList hitGroups=new ArrayList();
            foreach(MapMarkerInfo single in singles){ArrayList group=new ArrayList();group.Add(single);hitGroups.Add(group);}
            buckets = MergeMapBuckets(buckets, clusterCell);
            foreach (DictionaryEntry entry in buckets)
            {
                ArrayList bucket = entry.Value as ArrayList;
                if (bucket == null || bucket.Count == 0) continue;
                hitGroups.Add(bucket);
            }
            // The same final groups as painting determine eligibility. Never
            // infer an arbitrary member from a drawn multi-node cluster.
            MapMarkerInfo hit=MapClusterLayout.HitSingle(hitGroups,point.X,point.Y,22) as MapMarkerInfo;
            if(hit==null)return null;
            markerPoint=new Point(hit.X,hit.Y);return hit.Record;
        }

        private static int MapPointDistance(Point a, Point b)
        {
            int dx = a.X - b.X;
            int dy = a.Y - b.Y;
            return (int)Math.Sqrt(dx * dx + dy * dy);
        }

        private void OpenMapContactDetail()
        {
            if (mapPopupRecord == null || mapPopupRecord.Node == null) return;
            selectedNodeRecord = mapPopupRecord;
            expandedNodeRecord = mapPopupRecord;
            nodeDetailMode = "Info";
            meshCoreContactDetailScrollOffset = 0;
            meshCoreContactDetailSelectedAction = 0;
            meshCoreDetailOpenedFromMap = true;
            mapPopupRecord = null;
            mapPopupBounds = Rectangle.Empty;
            mapPopupDetailButton = Rectangle.Empty;
            ShowPanel(nodesPanel);
            nodesCanvas.Invalidate();
        }

        private void MapPanelPaint(object sender, PaintEventArgs e)
        {
            DrawMap(e.Graphics, mapPanel.ClientRectangle);
        }

        private void DrawMap(Graphics graphics, Rectangle rect)
        {
            graphics.Clear(uiBg);
            if (!MapRootHasTilesCached(mapPath.Text))
            {
                DrawNoMapData(graphics, rect);
                if (mapLegendVisible) DrawMapLegend(graphics, rect);
                return;
            }

            EnsureMapTileCacheRoot();
            double centerX = LonToPixelX(mapCenterLon, mapZoom);
            double centerY = LatToPixelY(mapCenterLat, mapZoom);
            double topLeftX = centerX - rect.Width / 2.0;
            double topLeftY = centerY - rect.Height / 2.0;

            int firstTileX = (int)Math.Floor(topLeftX / TileSize);
            int firstTileY = (int)Math.Floor(topLeftY / TileSize);
            int lastTileX = (int)Math.Floor((topLeftX + rect.Width) / TileSize);
            int lastTileY = (int)Math.Floor((topLeftY + rect.Height) / TileSize);
            int maxTile = 1 << mapZoom;

            int tx, ty;
            for (ty = firstTileY; ty <= lastTileY; ty++)
            {
                if (ty < 0 || ty >= maxTile) continue;
                for (tx = firstTileX; tx <= lastTileX; tx++)
                {
                    int wrappedX = tx;
                    while (wrappedX < 0) wrappedX += maxTile;
                    while (wrappedX >= maxTile) wrappedX -= maxTile;
                    int drawX = (int)Math.Round(tx * TileSize - topLeftX);
                    int drawY = (int)Math.Round(ty * TileSize - topLeftY);
                    DrawTile(graphics, wrappedX, ty, drawX, drawY);
                }
            }

            DrawMapNodes(graphics, topLeftX, topLeftY);
            DrawMapBottomInfo(graphics, rect);
            if (mapLegendVisible) DrawMapLegend(graphics, rect);
            DrawMapContactPopup(graphics, rect);
        }

        private void DrawMapContactPopup(Graphics graphics, Rectangle rect)
        {
            if (mapPopupRecord == null || mapPopupRecord.Node == null) return;
            int width = Math.Min(smallDisplayProfile ? 202 : 222, Math.Max(150, rect.Width - 16));
            int height = 112;
            // Keep the preview in a stable, central position. Marker-relative
            // placement jumped between corners and could cover the map HUD.
            int safeTop = 34;
            int safeBottom = 40;
            int x = Math.Max(4, (rect.Width - width) / 2);
            int usableHeight = Math.Max(height, rect.Height - safeTop - safeBottom);
            int y = safeTop + Math.Max(0, (usableHeight - height) / 2);
            if (y + height > rect.Height - safeBottom)
                y = Math.Max(4, rect.Height - safeBottom - height);
            mapPopupBounds = new Rectangle(x, y, width, height);
            mapPopupDetailButton = new Rectangle(x + 7, y + height - 31, width - 14, 24);

            using (Brush shadow = new SolidBrush(Color.FromArgb(90, 90, 90)))
            using (Brush fill = new SolidBrush(IsLightTheme() ? Color.FromArgb(250, 252, 255) : (IsFieldAmberTheme() ? uiPanel : Color.FromArgb(30, 36, 46))))
            using (Pen edge = new Pen(uiBlue, 2))
            using (Brush text = new SolidBrush(uiText))
            using (Brush muted = new SolidBrush(uiMuted))
            using (Brush button = new SolidBrush(uiBlue))
            using (Pen buttonEdge = new Pen(uiBlue))
            using (Pen divider = new Pen(uiBorder))
            {
                graphics.FillRectangle(shadow, x + 3, y + 3, width, height);
                graphics.FillRectangle(fill, mapPopupBounds);
                graphics.DrawRectangle(edge, mapPopupBounds);
                string name = FitTextToWidth(graphics, mapPopupRecord.Node.DisplayName, uiFontBold, width - 16);
                graphics.DrawString(name, uiFontBold, text, x + 8, y + 7);
                graphics.DrawLine(divider, x + 7, y + 27, x + width - 7, y + 27);
                string age = "Last seen  " + GetMapContactLastSeenAge(mapPopupRecord);
                string role = "Role  " + GetNodeEntityKind(mapPopupRecord);
                graphics.DrawString(FitTextToWidth(graphics, age, uiFont, width - 16), uiFont, muted, x + 8, y + 33);
                graphics.DrawString(FitTextToWidth(graphics, role, uiFont, width - 16), uiFont, muted, x + 8, y + 52);
                graphics.FillRectangle(button, mapPopupDetailButton);
                graphics.DrawRectangle(buttonEdge, mapPopupDetailButton);
                string action = activeProtocol == ProtocolMeshCore ? "Contact details  >" : "Node details  >";
                DrawCenteredCellText(graphics, action, uiFontBold, uiAccentText, mapPopupDetailButton);
            }
        }

        private string GetMapContactLastSeenAge(NodeRecord record)
        {
            if (record == null) return "unknown";
            if (record.MeshCoreContact != null)
            {
                DateTime advert = MeshCoreLastAdvertTime(record.MeshCoreContact);
                return advert == DateTime.MinValue ? "unknown" : FormatRelativeTime(advert);
            }
            return record.LastSeen == DateTime.MinValue ? "unknown" : FormatRelativeTime(record.LastSeen);
        }

        private bool MapRootHasTilesCached(string path)
        {
            string root = path == null ? "" : path.Trim();
            if (string.Compare(root, lastMapTileCheckPath, true) == 0) return lastMapTileCheckResult;
            lastMapTileCheckPath = root;
            lastMapTileCheckResult = FindAnyTile(FindBestTileRoot(root)).Length > 0;
            return lastMapTileCheckResult;
        }

        private void DrawNoMapData(Graphics graphics, Rectangle rect)
        {
            Color back = IsLightTheme() ? Color.FromArgb(235, 239, 244) : Color.FromArgb(7, 18, 30);
            graphics.Clear(back);
            string title = "No map tiles available";
            string hint = "Use SET > MAPS or copy maps\\z\\x\\y.jpg";
            int titleWidth = MeasureTextWidth(graphics, title, uiLargeFont);
            int hintWidth = MeasureTextWidth(graphics, hint, uiFontBold);
            int x = Math.Max(8, (rect.Width - Math.Max(titleWidth, hintWidth)) / 2);
            int y = Math.Max(48, rect.Height / 2 - 24);
            graphics.DrawString(title, uiLargeFont, new SolidBrush(uiText), x, y);
            graphics.DrawString(hint, uiFontBold, new SolidBrush(uiMuted), x, y + 24);
        }

        private void DrawMapBottomInfo(Graphics graphics, Rectangle rect)
        {
            int margin = 6;
            int gap = 6;
            int cellWidth = Math.Max(1, Math.Min(132, (rect.Width - margin * 2 - gap) / 2));
            int cellHeight = 30;
            int y = Math.Max(2, rect.Height - cellHeight - 5);
            int left = Math.Max(margin, (rect.Width - cellWidth * 2 - gap) / 2);
            Rectangle coordinateCell = new Rectangle(left, y, cellWidth, cellHeight);
            Rectangle scaleCell = new Rectangle(left + cellWidth + gap, y, cellWidth, cellHeight);
            DrawMapOverlayBox(graphics, coordinateCell);
            DrawMapOverlayBox(graphics, scaleCell);

            string latitude = (mapCenterLat < 0 ? "S " : "N ") + Math.Abs(mapCenterLat).ToString("0.00000");
            string longitude = (mapCenterLon < 0 ? "W " : "E ") + Math.Abs(mapCenterLon).ToString("0.00000");
            using (Brush coordinateBrush = new SolidBrush(uiBlue))
            {
                graphics.DrawString(FitTextToWidth(graphics, latitude, uiMapFont, cellWidth - 10), uiMapFont,
                    coordinateBrush, coordinateCell.Left + 5, coordinateCell.Top + 1);
                graphics.DrawString(FitTextToWidth(graphics, longitude, uiMapFont, cellWidth - 10), uiMapFont,
                    coordinateBrush, coordinateCell.Left + 5, coordinateCell.Top + 14);
            }

            double metersPerPixel = 156543.03392 * Math.Cos(mapCenterLat * Math.PI / 180.0) / (1 << mapZoom);
            int maxPixels = Math.Max(24, scaleCell.Width - 24);
            double maxMeters = metersPerPixel * maxPixels;
            double scaleMeters = NiceScaleMeters(maxMeters);
            int pixels = Math.Min(maxPixels, (int)Math.Round(scaleMeters / metersPerPixel));
            if (pixels < 12) return;
            string scaleText = "Z" + mapZoom.ToString() + "  " + FormatScale(scaleMeters);
            int labelWidth = MeasureTextWidth(graphics, scaleText, uiMapFont);
            graphics.DrawString(scaleText, uiMapFont, new SolidBrush(uiBlue),
                scaleCell.Left + Math.Max(3, (scaleCell.Width - labelWidth) / 2), scaleCell.Top + 3);
            int x = scaleCell.Left + (scaleCell.Width - pixels) / 2;
            int lineY = scaleCell.Top + 23;
            Color overlayText = Color.Black;
            Pen line = new Pen(overlayText);
            graphics.DrawLine(line, x, lineY, x + pixels, lineY);
            graphics.DrawLine(line, x, lineY - 4, x, lineY + 4);
            graphics.DrawLine(line, x + pixels, lineY - 4, x + pixels, lineY + 4);
        }

        private void DrawMapOverlayBox(Graphics graphics, Rectangle box)
        {
            Color fill = Color.FromArgb(250, 252, 255);
            Color edge = Color.FromArgb(118, 134, 152);
            Brush fillBrush = new SolidBrush(fill);
            Pen edgePen = new Pen(edge);
            graphics.FillRectangle(fillBrush, box);
            graphics.DrawRectangle(edgePen, box);
        }

        private void DrawMapOverlayText(Graphics graphics, string text, Font font, Color color, int x, int y)
        {
            Color shadow = IsLightTheme() ? Color.White : Color.Black;
            graphics.DrawString(text, font, new SolidBrush(shadow), x + 1, y + 1);
            graphics.DrawString(text, font, new SolidBrush(color), x, y);
        }

        private static int MeasureTextWidth(Graphics graphics, string text, Font font)
        {
            try { return (int)Math.Ceiling(graphics.MeasureString(text, font).Width); }
            catch { return text == null ? 0 : text.Length * 8; }
        }

            // Public keys do not come with handy word breaks. Measure and clip
            // them so a long ID stays inside the QVGA canvas.
        private static string FitTextToWidth(Graphics graphics, string text, Font font, int maxWidth)
        {
            if (text == null) return "";
            if (maxWidth <= 0) return "";
            if (MeasureTextWidth(graphics, text, font) <= maxWidth) return text;

            const string suffix = "...";
            if (MeasureTextWidth(graphics, suffix, font) >= maxWidth) return suffix;

            int length = text.Length;
            while (length > 0 && MeasureTextWidth(graphics, text.Substring(0, length) + suffix, font) > maxWidth)
                length--;
            return length <= 0 ? suffix : text.Substring(0, length) + suffix;
        }

        private static double NiceScaleMeters(double maxMeters)
        {
            double[] values = new double[] { 5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000, 10000, 20000, 50000 };
            int i;
            for (i = values.Length - 1; i >= 0; i--)
                if (values[i] <= maxMeters) return values[i];
            return 5;
        }

        private static string FormatScale(double meters)
        {
            return DisplayUnits.Distance(meters);
        }

        private void DrawTile(Graphics graphics, int x, int y, int drawX, int drawY)
        {
            string file = FindTileFile(mapZoom, x, y);
            if (file.Length > 0)
            {
                try
                {
                    Bitmap bitmap = GetCachedMapTile(file);
                    graphics.DrawImage(bitmap, drawX, drawY);
                    return;
                }
                catch
                {
                    RemoveCachedMapTile(file);
                }
            }

            Rectangle box = new Rectangle(drawX, drawY, TileSize, TileSize);
            graphics.FillRectangle(new SolidBrush(uiBg), box);
            graphics.DrawRectangle(new Pen(uiBorder), box);
            graphics.DrawString("no tile\r\n" + mapZoom.ToString() + "/" + x.ToString() + "/" + y.ToString(), uiFont, new SolidBrush(uiMuted), drawX + 6, drawY + 6);
        }

        private Bitmap GetCachedMapTile(string file)
        {
            MapTileCacheItem cached = mapTileCache[file] as MapTileCacheItem;
            if (cached != null)
            {
                TouchCachedMapTile(file);
                return cached.Bitmap;
            }

            Bitmap bitmap = new Bitmap(file);
            mapTileCache[file] = new MapTileCacheItem(file, bitmap);
            TouchCachedMapTile(file);
            TrimMapTileCache();
            return bitmap;
        }

        private void TouchCachedMapTile(string file)
        {
            mapTileCacheOrder.Remove(file);
            mapTileCacheOrder.Add(file);
        }

        private void TrimMapTileCache()
        {
            while (mapTileCacheOrder.Count > MapTileCacheLimit)
            {
                string oldest = mapTileCacheOrder[0] as string;
                mapTileCacheOrder.RemoveAt(0);
                if (oldest == null) continue;
                DisposeCachedMapTile(oldest);
            }
        }

        private void RemoveCachedMapTile(string file)
        {
            mapTileCacheOrder.Remove(file);
            DisposeCachedMapTile(file);
        }

        private void DisposeCachedMapTile(string file)
        {
            MapTileCacheItem cached = mapTileCache[file] as MapTileCacheItem;
            if (cached == null) return;
            mapTileCache.Remove(file);
            try { cached.Bitmap.Dispose(); } catch { }
        }

        private void ClearMapTileCache()
        {
            ArrayList keys = new ArrayList();
            foreach (object key in mapTileCache.Keys) keys.Add(key);
            int i;
            for (i = 0; i < keys.Count; i++)
            {
                string file = keys[i] as string;
                if (file != null) DisposeCachedMapTile(file);
            }
            mapTileCache.Clear();
            mapTileCacheOrder.Clear();
        }

        private void EnsureMapTileCacheRoot()
        {
            string root = mapPath.Text == null ? "" : mapPath.Text.Trim();
            if (string.Compare(mapTileCacheRoot, root, true) == 0) return;
            ClearMapTileCache();
            mapTileCacheRoot = root;
        }

        private string FindTileFile(int zoom, int x, int y)
        {
            string root = mapPath.Text.Trim();
            if (root.Length == 0) return "";
            string basePath = Path.Combine(Path.Combine(Path.Combine(root, zoom.ToString()), x.ToString()), y.ToString());
            string png = basePath + ".png";
            if (File.Exists(png)) return png;
            string jpg = basePath + ".jpg";
            if (File.Exists(jpg)) return jpg;
            string jpeg = basePath + ".jpeg";
            if (File.Exists(jpeg)) return jpeg;
            return "";
        }

        private void DrawMapNodes(Graphics graphics, double topLeftX, double topLeftY)
        {
            if (!showPositionOnMap.Checked) return;
            Hashtable buckets = new Hashtable();
            ArrayList singles = new ArrayList();
            int clusterCell = mapZoom <= 10 ? 58 : (mapZoom <= 12 ? 44 : 32);
            foreach (DictionaryEntry entry in nodeItemsByNumber)
            {
                ListViewItem row = entry.Value as ListViewItem;
                if (row == null) continue;
                NodeRecord record = row.Tag as NodeRecord;
                if (record == null || record.Node == null || !record.Node.HasPosition) continue;
                NodeInfo node = record.Node;
                int x = (int)Math.Round(LonToPixelX(node.LongitudeI / 10000000.0, mapZoom) - topLeftX);
                int y = (int)Math.Round(LatToPixelY(node.LatitudeI / 10000000.0, mapZoom) - topLeftY);
                if (x < -40 || y < -20 || x > mapPanel.Width + 40 || y > mapPanel.Height + 20) continue;

                MapMarkerInfo marker = new MapMarkerInfo();
                marker.X = x;
                marker.Y = y;
                marker.Color = GetMapMarkerColor(record);
                marker.Record = record;
                string label = node.ShortName.Length > 0 ? node.ShortName : node.DisplayName;
                if (activeProtocol == ProtocolMeshCore)
                {
                    label = node.DisplayName == null || node.DisplayName.Length == 0 ? label : node.DisplayName;
                    int maxLabel = mapZoom >= 15 ? 9 : 6;
                    if (label.Length > maxLabel) label = label.Substring(0, maxLabel);
                }
                else if (label.Length > 4) label = label.Substring(0, 4);
                marker.Label = label;
                string distance = "";
                double meters;
                if (localNodeInfo != null && NodeRecord.TryDistanceMeters(node, localNodeInfo, out meters))
                    distance = " " + FormatDistance(meters);
                marker.Distance = distance;

                bool local = localNodeInfo != null && node.Number == localNodeInfo.Number;
                if (local || mapZoom >= 14)
                {
                    singles.Add(marker);
                    continue;
                }
                string key = (x / clusterCell).ToString() + ":" + (y / clusterCell).ToString();
                ArrayList bucket = buckets[key] as ArrayList;
                if (bucket == null)
                {
                    bucket = new ArrayList();
                    buckets[key] = bucket;
                }
                bucket.Add(marker);
            }

            buckets = MergeMapBuckets(buckets, clusterCell);
            foreach (DictionaryEntry entry in buckets)
            {
                ArrayList bucket = entry.Value as ArrayList;
                if (bucket == null || bucket.Count == 0) continue;
                if (bucket.Count == 1) DrawSingleMapMarker(graphics, bucket[0] as MapMarkerInfo);
                else DrawMapCluster(graphics, bucket);
            }
            int i;
            for (i = 0; i < singles.Count; i++) DrawSingleMapMarker(graphics, singles[i] as MapMarkerInfo);
        }

        private Hashtable MergeMapBuckets(Hashtable buckets, int cell)
        {
            if (buckets.Count < 2) return buckets;
            ArrayList keys = new ArrayList(buckets.Keys);
            keys.Sort();
            ArrayList groups = new ArrayList();
            foreach (object key in keys) groups.Add(buckets[key]);
            int spacing;
            using (Graphics g = mapPanel.CreateGraphics())
            {
                SizeF size = g.MeasureString("99+", uiFontBold);
                spacing = Math.Max(cell, (int)Math.Ceiling(Math.Max(size.Width, size.Height)) + 8);
            }
            groups = MapClusterLayout.Merge(groups, spacing);
            Hashtable merged = new Hashtable();
            for (int i = 0; i < groups.Count; i++) merged[i] = groups[i];
            return merged;
        }

        private void DrawSingleMapMarker(Graphics graphics, MapMarkerInfo marker)
        {
            if (marker == null) return;
            int x = marker.X;
            int y = marker.Y;
            using (Brush brush = new SolidBrush(marker.Color))
            using (Pen pen = new Pen(Color.White))
            {
                graphics.FillEllipse(brush, x - 5, y - 5, 10, 10);
                graphics.DrawEllipse(pen, x - 5, y - 5, 10, 10);
            }
            string text = (marker.Label == null ? "" : marker.Label) + (marker.Distance == null ? "" : marker.Distance);
            if (text.Length == 0) return;
            using (Brush shadow = new SolidBrush(Color.Black))
            using (Brush labelBrush = new SolidBrush(IsLightTheme() ? Color.Black : uiText))
            {
                graphics.DrawString(text, uiFontBold, shadow, x + 7, y - 7);
                graphics.DrawString(text, uiFontBold, labelBrush, x + 6, y - 8);
            }
        }

        private void DrawMapCluster(Graphics graphics, ArrayList bucket)
        {
            if (bucket == null || bucket.Count == 0) return;
            int sx = 0;
            int sy = 0;
            bool hasBad = false;
            bool hasRouter = false;
            bool hasLocal = false;
            int i;
            for (i = 0; i < bucket.Count; i++)
            {
                MapMarkerInfo marker = bucket[i] as MapMarkerInfo;
                if (marker == null) continue;
                sx += marker.X;
                sy += marker.Y;
                int markerArgb = marker.Color.ToArgb();
                if (markerArgb == uiRed.ToArgb() || markerArgb == Color.Orange.ToArgb()) hasBad = true;
                if (markerArgb == uiYellow.ToArgb() || markerArgb == Color.FromArgb(160, 90, 220).ToArgb()) hasRouter = true;
                if (markerArgb == uiBlue.ToArgb()) hasLocal = true;
            }
            int x = sx / bucket.Count;
            int y = sy / bucket.Count;
            // A role colour is more useful at low zoom than an RSSI warning.  It
            // lets a cluster of repeaters/room servers stay visibly yellow/purple
            // instead of looking like ordinary weak contacts.
            Color clusterColor = hasLocal ? uiBlue : (hasRouter ? uiYellow : (hasBad ? Color.Orange : uiGreen));
            int radius = bucket.Count > 9 ? 10 : 8;
            string count = bucket.Count > 99 ? "99+" : bucket.Count.ToString();
            SizeF textSize = graphics.MeasureString(count, uiFontBold);
            radius = Math.Max(radius, (int)Math.Ceiling(Math.Max(textSize.Width, textSize.Height) / 2) + 2);
            using (Brush fill = new SolidBrush(clusterColor))
            using (Pen pen = new Pen(Color.White))
            using (Brush shadow = new SolidBrush(Color.Black))
            using (Brush label = new SolidBrush(Color.White))
            {
                graphics.FillEllipse(fill, x - radius, y - radius, radius * 2, radius * 2);
                graphics.DrawEllipse(pen, x - radius, y - radius, radius * 2, radius * 2);
                RectangleF textRect = new RectangleF(x - radius, y - radius, radius * 2, radius * 2);
                using (StringFormat centered = new StringFormat())
                {
                    centered.Alignment = StringAlignment.Center;
                    centered.LineAlignment = StringAlignment.Center;
                    RectangleF shadowRect = new RectangleF(textRect.X + 1, textRect.Y + 1, textRect.Width, textRect.Height);
                    graphics.DrawString(count, uiFontBold, shadow, shadowRect, centered);
                    graphics.DrawString(count, uiFontBold, label, textRect, centered);
                }
            }
        }

        private Color GetMapMarkerColor(NodeRecord record)
        {
            if (record == null || record.Node == null) return uiMuted;
            NodeInfo node = record.Node;
            if (localNodeInfo != null && node.Number == localNodeInfo.Number) return uiBlue;
            double staleMinutes = activeProtocol == ProtocolMeshCore ? 1440.0 : 30.0;
            if (record.LastSeen != DateTime.MinValue && GetDisplayNow().Subtract(record.LastSeen).TotalMinutes > staleMinutes) return Color.Gray;
            if (activeProtocol == ProtocolMeshCore)
            {
                string kind = GetNodeEntityKind(record);
                if (kind == "Room server") return Color.FromArgb(160, 90, 220);
                if (kind == "Repeater") return uiYellow;
                if (kind == "Sensor") return Color.FromArgb(0, 190, 170);
            }
            if (GetNodeEntityKind(record) == "Repeater") return uiYellow;
            if (record.HasBestRssi && record.BestRssi <= -115) return uiRed;
            if (node.HasSnr && node.Snr < -5.0f) return uiRed;
            if (record.HasBestRssi && record.BestRssi <= -95) return Color.Orange;
            if (node.HasSnr && node.Snr < 0.0f) return Color.Orange;
            return uiGreen;
        }

        private void DrawMapLegend(Graphics graphics, Rectangle rect)
        {
            bool meshCore = activeProtocol == ProtocolMeshCore;
            int width = Math.Min(smallDisplayProfile ? 188 : 204, rect.Width - 16);
            int rowHeight = 15;
            int rows = meshCore ? 8 : 6;
            int height = 32 + rows * rowHeight;
            int x = Math.Max(4, (rect.Width - width) / 2);
            int y = Math.Max(4, (rect.Height - height) / 2);
            if (y + height > rect.Height - 4) y = Math.Max(4, rect.Height - height - 4);
            Rectangle box = new Rectangle(x, y, width, height);
            DrawMapOverlayBox(graphics, box);
            string title = meshCore ? "MeshCore map" : "Meshtastic map";
            Brush text = new SolidBrush(Color.Black);
            graphics.DrawString(title, uiFontBold, text, x + 8, y + 6);
            int rowY = y + 28;
            if (meshCore)
            {
                DrawMapLegendEntry(graphics, x + 10, rowY, uiGreen, "client/contact"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, uiBlue, "local device"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, uiYellow, "repeater"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, Color.FromArgb(0, 190, 170), "sensor"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, Color.FromArgb(160, 90, 220), "room server"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, Color.Gray, "old / stale"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, uiRed, "bad signal"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, Color.Orange, "cluster / group");
            }
            else
            {
                DrawMapLegendEntry(graphics, x + 10, rowY, uiGreen, "node"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, uiBlue, "this device"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, uiYellow, "router/repeater"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, Color.Gray, "old/unknown node"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, Color.Orange, "weak/stale node"); rowY += rowHeight;
                DrawMapLegendEntry(graphics, x + 10, rowY, uiRed, "bad signal / cluster");
            }
        }

        private void DrawMapLegendEntry(Graphics graphics, int x, int y, Color color, string text)
        {
            graphics.FillEllipse(new SolidBrush(color), x, y + 2, 10, 10);
            graphics.DrawEllipse(new Pen(Color.White), x, y + 2, 10, 10);
            graphics.DrawString(text, uiFont, new SolidBrush(Color.Black), x + 14, y - 1);
        }

        private bool CenterMapOnLocalNode()
        {
            if (localNodeInfo == null || !localNodeInfo.HasPosition) return false;
            mapCenterLat = localNodeInfo.LatitudeI / 10000000.0;
            mapCenterLon = localNodeInfo.LongitudeI / 10000000.0;
            return true;
        }

        private void PanMapPixels(int dx, int dy)
        {
            double x = LonToPixelX(mapCenterLon, mapZoom) + dx;
            double y = LatToPixelY(mapCenterLat, mapZoom) + dy;
            SetMapCenterFromPixels(x, y);
            mapPanel.Invalidate();
        }

        private void SetMapCenterFromPixels(double x, double y)
        {
            mapCenterLon = PixelXToLon(x, mapZoom);
            mapCenterLat = PixelYToLat(y, mapZoom);
            if (mapCenterLat > 85.0) mapCenterLat = 85.0;
            if (mapCenterLat < -85.0) mapCenterLat = -85.0;
        }

        private static double LonToPixelX(double lon, int zoom)
        {
            double scale = TileSize * (1 << zoom);
            return (lon + 180.0) / 360.0 * scale;
        }

        private static double LatToPixelY(double lat, int zoom)
        {
            double sin = Math.Sin(lat * Math.PI / 180.0);
            double scale = TileSize * (1 << zoom);
            return (0.5 - Math.Log((1.0 + sin) / (1.0 - sin)) / (4.0 * Math.PI)) * scale;
        }

        private static double PixelXToLon(double x, int zoom)
        {
            double scale = TileSize * (1 << zoom);
            return x / scale * 360.0 - 180.0;
        }

        private static double PixelYToLat(double y, int zoom)
        {
            double scale = TileSize * (1 << zoom);
            double n = Math.PI - 2.0 * Math.PI * y / scale;
            return 180.0 / Math.PI * Math.Atan(0.5 * (Math.Exp(n) - Math.Exp(-n)));
        }

        private void ConnectClick(object sender, EventArgs e)
        {
            if (bridgeBleScanBusy || applyingBlePin) return;
            connectSessionStatus.Text = "Connecting...";
            FlushProtocolState();
            CleanTransportBeforeConnect();

            if (activeProtocol == ProtocolMeshCore)
            {
                int meshCoreMode = GetConnectMode();
                if (meshCoreMode == 3 || meshCoreMode == 6)
                {
                    ConnectMeshCoreBridgeBle();
                    return;
                }
                if (meshCoreMode == 4 || meshCoreMode == 5)
                {
                    ApplyPcUsbProxyDefaults();
                    if (meshCoreMode == 4) EnsurePcUsbProxyRunning();
                    if (!StartMeshCoreRawSession(host.Text.Trim(), ParsePortOrDefault(portBox.Text, 4404), "proxy"))
                    {
                        AppendRawLog("MESHCORE proxy not reachable");
                        status.Text = "MeshCore proxy not reachable";
                        MessageBox.Show("MeshCore proxy is not reachable yet.\r\nFor NT/BLE start tools\\start_meshcore_ble_proxy.bat first.", "MeshPDA-CE");
                    }
                    else
                    {
                        status.Text = "MeshCore proxy connecting...";
                        UpdateOverviewStatus("RCN");
                    }
                    ShowPanel(connectPanel);
                    return;
                }
                string route;
                if (meshCoreMode == 0) route = "Wi-Fi TCP companion path";
                else if (meshCoreMode == 1) route = "WiFi>Bridge>TCP";
                else if (meshCoreMode == 4) route = "PC/USB proxy path";
                else if (meshCoreMode == 5) route = "NT/BLE proxy path";
                else if (meshCoreMode == 2) route = "BT>Bridge>TCP path";
                else if (meshCoreMode == 3) route = "WiFi>Bridge>BLE";
                else if (meshCoreMode == 6) route = "BT>Bridge>BLE";
                else route = "Bridge BLE/future path";
                AppendMeshCoreReadOnlyPlan(route);
                MessageBox.Show("MeshCore backend is not enabled for this route yet.\r\nSelected route: " + route + "\r\n\r\nWorking online routes now are:\r\n- WiFi>Bridge>BLE\r\n- BT>Bridge>BLE\r\n- PC/USB proxy\r\n- NT/BLE proxy\r\n\r\nPublic auto-reply is not available in normal MeshCore UI.", "MeshPDA-CE");
                status.Text = "MeshCore route staged";
                ShowPanel(connectPanel);
                return;
            }

            int mode = GetConnectMode();
            if (mode == 4)
            {
                ApplyPcUsbProxyDefaults();
                EnsurePcUsbProxyRunning();
            }
            else if (mode == 1 || mode == 3)
            {
                host.Text = bridgeIp.Text;
                portBox.Text = bridgePort.Text;
                if (mode == 1)
                {
                    try
                    {
                        if (!PrepareMeshtasticTcpBridge(mode)) throw new IOException("M5 TCP configuration was not accepted.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("WiFi>Bridge>TCP prepare failed:\r\n" + SafeExceptionText(ex), "MeshPDA-CE");
                        return;
                    }
                }
                if (mode == 3)
                {
                    bool bridgeReady = false;
                    try { bridgeReady = PrepareBridgeBleConnection(); }
                    catch (Exception ex)
                    {
                        string error = SafeExceptionText(ex);
                        AppendRawLog("MESHTASTIC bridge prepare exception " + error);
                        MessageBox.Show("WiFi>Bridge>BLE prepare failed:\r\n" + error, "MeshPDA-CE");
                        ShowPanel(connectPanel);
                        return;
                    }
                    if (!bridgeReady)
                    {
                        MessageBox.Show(BridgeBleNotReadyText(), "MeshPDA-CE");
                        ShowPanel(connectPanel);
                        return;
                    }
                }
            }
            else if (mode == 2 || mode == 6)
            {
                ConnectMeshtasticBridgeSerial(mode);
                return;
            }

            int port;
            try { port = int.Parse(portBox.Text.Trim()); }
            catch { MessageBox.Show("Invalid TCP port.", "MeshPDA-CE"); return; }
            if (port <= 0 || port > 65535)
            {
                MessageBox.Show("TCP port must be 1-65535.", "MeshPDA-CE");
                return;
            }
            if (mode == 0 && IsLocalProxyTarget(host.Text, port))
            {
                EnsurePcUsbProxyRunning();
            }
            radio.Start(host.Text.Trim(), port, mode != 3);
        }

        private void CleanTransportBeforeConnect()
        {
            bridgeAutoReconnectWanted = false;
            try { StopMeshCoreRawSession(false); } catch { }
            try { radio.Stop(); } catch { }
            int mode = GetConnectMode();
            if (mode == 1 || mode == 3)
            {
                try { SendBridgeCommand("PMB STATUS", 1200); } catch { }
            }
            AppendRawLog("CONNECT clean transport");
        }

        private static int ParsePortOrDefault(string text, int fallback)
        {
            try
            {
                int value = int.Parse((text == null ? "" : text.Trim()));
                if (value > 0 && value <= 65535) return value;
            }
            catch { }
            return fallback;
        }

        private void StartProxyClick(object sender, EventArgs e)
        {
            ApplyPcUsbProxyDefaults();
            EnsurePcUsbProxyRunning();
            status.Text = "Proxy start requested: " + host.Text.Trim() + ":" + portBox.Text.Trim();
            UpdateOverviewStatus(status.Text);
        }

        private void EnsurePcUsbProxyRunning()
        {
            string targetHost = host.Text == null ? "" : host.Text.Trim();
            int targetPort = 4403;
            try { targetPort = int.Parse(portBox.Text.Trim()); } catch { targetPort = 4403; }
            if (!IsLocalProxyTarget(targetHost, targetPort)) return;
            if (IsTcpOpen(targetHost, targetPort))
            {
                AppendRawLog("Proxy already listening " + targetHost + ":" + targetPort.ToString());
                return;
            }

            string exeDir = GetExecutableDirectory();
            string logPath = Path.Combine(exeDir, activeProtocol == ProtocolMeshCore ? "meshcore_usb_tcp_proxy.log" : "meshtastic_usb_tcp_proxy.log");
            string serialPort = GetSelectedSerialCom();
            string launcher = "";
            string args = "";
            if (activeProtocol == ProtocolMeshCore)
            {
                string psScript = FindToolScript(exeDir, "meshcore_usb_tcp_proxy.ps1");
                if (File.Exists(psScript))
                {
                    launcher = FindPowerShellExecutable();
                    args = "-ExecutionPolicy Bypass -File " + Quote(psScript) + " -Serial " + serialPort + " -Baud " + GetSelectedSerialBaud().ToString() + " -Listen 127.0.0.1 -Port " + targetPort.ToString() + " -LogFile " + Quote(logPath);
                }
            }
            if (launcher.Length == 0)
            {
                string scriptPath = FindProxyScript(exeDir);
                if (!File.Exists(scriptPath))
                {
                    AddChatLine("Proxy auto-start failed: script missing.");
                    AppendRawLog("Proxy missing " + ShortPath(scriptPath));
                    return;
                }
                launcher = FindPythonExecutable();
                args = Quote(scriptPath) + " --serial " + serialPort + " --baud " + GetSelectedSerialBaud().ToString() + " --listen 127.0.0.1 --port " + targetPort.ToString() + " --log-file " + Quote(logPath);
            }
            try
            {
                System.Diagnostics.Process.Start(launcher, args);
                AppendRawLog((activeProtocol == ProtocolMeshCore ? "MeshCore proxy auto-start " : "Proxy auto-start ") + serialPort);
                int i;
                for (i = 0; i < 12; i++)
                {
                    System.Threading.Thread.Sleep(250);
                    if (IsTcpOpen(targetHost, targetPort))
                    {
                        AppendRawLog("Proxy ready");
                        return;
                    }
                }
                AddChatLine("Proxy auto-start: waiting failed. Start proxy manually if connect fails.");
            }
            catch (Exception ex)
            {
                AddChatLine("Proxy auto-start failed: " + ex.Message);
                AppendRawLog("Proxy start failed");
            }
        }

        private static bool IsLocalProxyTarget(string targetHost, int targetPort)
        {
            if (targetHost == null) return false;
            string text = targetHost.Trim().ToLower();
            return (targetPort == 4403 || targetPort == 4404) && (text == "127.0.0.1" || text == "localhost");
        }

        private string GetSelectedSerialCom()
        {
            return selectedSerialComCache;
        }

        private int GetSelectedSerialBaud()
        {
            return selectedSerialBaudCache;
        }

        private static bool IsTcpOpen(string targetHost, int targetPort)
        {
            TcpClient client = null;
            try
            {
                client = new TcpClient();
                TcpConnection.Connect(client, targetHost, targetPort);
                return true;
            }
            catch { return false; }
            finally
            {
                try { if (client != null) client.Close(); } catch { }
            }
        }

        private bool StartMeshCoreRawSession(string targetHost, int targetPort, string purpose)
        {
            if (meshCoreRawConnectBusy) return false;
            if (targetHost == null || targetHost.Trim().Length == 0 || targetPort < 1 || targetPort > 65535)
                return false;

            StopMeshCoreRawSession(false);
            meshCoreRawStop = false;
            meshCoreRawVerified = false;
            meshCoreRawStartedAt = DateTime.Now;
            MeshCoreRawConnectRequest request = new MeshCoreRawConnectRequest(++meshCoreRawSessionId, targetHost.Trim(), targetPort, purpose);
            meshCoreRawConnectRequest = request;
            meshCoreRawConnectBusy = true;
            try
            {
                // WinSock can spend nearly a minute looking for a dead bridge.
                // Keep DNS/connect off the UI thread and limit each attempt.
                System.Threading.Thread connector = new System.Threading.Thread(new System.Threading.ThreadStart(delegate
                {
                    try
                    {
                        request.Stage = "create-client";
                        request.Client = new TcpClient();
                        request.Stage = "tcp-connect";
                        TcpConnection.Connect(request.Client, request.Host, request.Port);
                        if (request.Cancelled) throw new InvalidOperationException("connect cancelled");
                        request.Stage = "get-stream";
                        request.Stream = request.Client.GetStream();
                        request.Stage = "connected";
                    }
                    catch (Exception ex)
                    {
                        request.Error = ex;
                        try { if (request.Client != null) request.Client.Close(); } catch { }
                    }
                    request.Finished = true;

                    if (request.Cancelled || shuttingDown) return;
                    try
                    {
                        BeginInvoke(new EventHandler(MeshCoreRawConnectCompleted), new object[] { request, EventArgs.Empty });
                    }
                    catch { try { if (request.Client != null) request.Client.Close(); } catch { } }
                }));
                connector.Start();
                System.Threading.Thread timeoutWatcher = new System.Threading.Thread(new System.Threading.ThreadStart(delegate
                {
                    int waitedMs = 0;
                    while (waitedMs < 6000 && !request.Finished && !request.Cancelled && !shuttingDown)
                    {
                        System.Threading.Thread.Sleep(200);
                        waitedMs += 200;
                    }
                    if (request.Finished || request.Cancelled || shuttingDown) return;
                    try { BeginInvoke(new EventHandler(MeshCoreRawConnectTimedOut), new object[] { request, EventArgs.Empty }); }
                    catch { try { if (request.Client != null) request.Client.Close(); } catch { } }
                }));
                timeoutWatcher.Start();
                AppendRawLog("MESHCORE TCP connect started " + request.Host + ":" + request.Port.ToString() + " purpose=" + purpose);
                status.Text = "MeshCore data connecting...";
                UpdateOverviewStatus("RCN");
                return true;
            }
            catch (Exception ex)
            {
                meshCoreRawConnectRequest = null;
                meshCoreRawConnectBusy = false;
                AppendRawLog("MESHCORE raw connect start failed " + SafeExceptionText(ex));
                StopMeshCoreRawSession(false);
                return false;
            }
        }

        private void MeshCoreRawConnectCompleted(object sender, EventArgs e)
        {
            MeshCoreRawConnectRequest request = sender as MeshCoreRawConnectRequest;
            if (request == null) return;
            if (!object.ReferenceEquals(request, meshCoreRawConnectRequest) || request.Cancelled || request.SessionId != meshCoreRawSessionId || shuttingDown)
            {
                try { if (request.Client != null) request.Client.Close(); } catch { }
                return;
            }

            meshCoreRawConnectRequest = null;
            meshCoreRawConnectBusy = false;
            if (request.Error != null || request.Client == null || request.Stream == null)
            {
                string error = request.Error == null ? "no TCP stream returned" : SafeExceptionText(request.Error);
                try { if (request.Client != null) request.Client.Close(); } catch { }
                HandleMeshCoreRawConnectFailure(request, error);
                return;
            }

            try
            {
                meshCoreRawStop = false;
                meshCoreRawClient = request.Client;
                meshCoreRawStream = request.Stream;
                ResetBridgeHealth();
                meshCoreRawStartedAt = DateTime.Now;
                meshCoreRawTxBytes = 0;
                meshCoreRawRxBytes = 0;
                meshCoreParsedRxFrames = 0;
                meshCoreParsedChannelMessages = 0;
                meshCoreParsedDirectMessages = 0;
                meshCoreMessageParseErrors = 0;
                meshCoreTxAttemptCount = 0;
                meshCoreAckCount = 0;
                meshCoreRetryCount = 0;
                meshCoreTimeoutCount = 0;
                meshCoreTxFailCount = 0;
                meshCoreLastTxAt = DateTime.MinValue;
                meshCoreLastRxAt = DateTime.MinValue;
                meshCoreLastAckAt = DateTime.MinValue;
                meshCoreLastRetryAt = DateTime.MinValue;
                meshCoreLastTxLabel = "";
                meshCoreLastAck = "";
                BuildBridgeDiagnosticsText();
                RefreshDevBridgeDiagnostics();
                // Keep the read loop isolated from the UI and from later sessions.
                MeshCoreRawReader reader = new MeshCoreRawReader(this, meshCoreRawStream, request.SessionId);
                meshCoreRawThread = new System.Threading.Thread(new System.Threading.ThreadStart(reader.Run));
                meshCoreRawThread.Start();
                AppendRawLog("MESHCORE TCP stream connected " + request.Host + ":" + request.Port.ToString() + " elapsed_ms=" + ((int)DateTime.Now.Subtract(request.StartedAt).TotalMilliseconds).ToString());
                UpdateChatChannelInfo();
                StartMeshCoreReadOnlySync();

                if (request.Purpose == "reconnect")
                {
                    status.Text = "MeshCore reconnect verifying";
                    UpdateOverviewStatus("RCN");
                }
                else if (request.Purpose == "bridge")
                {
                    AppendMeshCoreReadOnlyPlan("WiFi>Bridge>BLE " + request.Host + ":" + request.Port.ToString());
                    status.Text = "MeshCore WiFi>Bridge>BLE connected";
                    UpdateOverviewStatus(status.Text);
                    AppendRawLog("MESHCORE bridge/BLE and PDA data session connected");
                }
                else
                {
                    int mode = GetConnectMode();
                    string path = mode == 5 ? "NT/BLE proxy -> " : "PC/USB proxy " + GetSelectedSerialCom() + " -> ";
                    AppendMeshCoreReadOnlyPlan(path + request.Host + ":" + request.Port.ToString());
                    AppendRawLog("MESHCORE proxy session connected");
                    status.Text = "MeshCore proxy connected";
                    UpdateOverviewStatus(status.Text);
                }
            }
            catch (Exception ex)
            {
                AppendRawLog("MESHCORE raw session setup failed " + SafeExceptionText(ex));
                StopMeshCoreRawSession(false);
                if (request.Purpose == "reconnect")
                {
                    bridgeAutoReconnectWanted = true;
                    nextBridgeAutoReconnect = DateTime.Now.AddSeconds(15);
                    status.Text = "Reconnect pending 15s";
                    UpdateOverviewStatus("RCN");
                }
                else
                {
                    MessageBox.Show("MeshCore data session could not be started.\r\n" + SafeExceptionText(ex), "MeshPDA-CE");
                }
            }
        }

        private void MeshCoreRawConnectTimedOut(object sender, EventArgs e)
        {
            MeshCoreRawConnectRequest request = sender as MeshCoreRawConnectRequest;
            if (request == null || !object.ReferenceEquals(request, meshCoreRawConnectRequest)) return;
            request.Cancelled = true;
            request.Error = new TimeoutException("TCP connect timed out after 6 seconds at " + request.Host + ":" + request.Port.ToString() + " stage=" + request.Stage);
            meshCoreRawConnectRequest = null;
            meshCoreRawConnectBusy = false;
            try { if (request.Client != null) request.Client.Close(); } catch { }
            HandleMeshCoreRawConnectFailure(request, SafeExceptionText(request.Error));
        }

        private void HandleMeshCoreRawConnectFailure(MeshCoreRawConnectRequest request, string error)
        {
            AppendRawLog("MESHCORE raw connect failed target=" + request.Host + ":" + request.Port.ToString() + " stage=" + request.Stage + " elapsed_ms=" + ((int)DateTime.Now.Subtract(request.StartedAt).TotalMilliseconds).ToString() + " " + error);
            if (request.Purpose == "reconnect")
            {
                int delay = 8 + bridgeAutoReconnectAttempt * 5;
                if (delay > 30) delay = 30;
                nextBridgeAutoReconnect = DateTime.Now.AddSeconds(delay);
                bridgeAutoReconnectWanted = true;
                status.Text = "Reconnect pending " + delay.ToString() + "s";
                UpdateOverviewStatus("RCN");
            }
            else if (request.Purpose == "bridge")
            {
                status.Text = "MeshCore WiFi>Bridge>BLE connection failed";
                UpdateOverviewStatus(status.Text);
                MessageBox.Show("BLE target is ready, but the bridge TCP data session could not start. Check the M5 data port and try Connect again.\r\n\r\n" + error, "MeshPDA-CE");
                ShowPanel(connectPanel);
            }
            else
            {
                AppendRawLog("MESHCORE proxy not reachable " + error);
                status.Text = "MeshCore proxy connection failed";
                UpdateOverviewStatus(status.Text);
                MessageBox.Show("MeshCore proxy is not reachable yet.\r\nFor NT/BLE start tools\\start_meshcore_ble_proxy.bat first.\r\n\r\n" + error, "MeshPDA-CE");
                ShowPanel(connectPanel);
            }
        }

        private bool StartMeshCoreRawSerialSession(SerialPort serialPort)
        {
            StopMeshCoreRawSession(false);
            try
            {
                if (serialPort == null || !serialPort.IsOpen) throw new InvalidOperationException("Bluetooth COM is not open");
                // Command replies use short polls; the SPP data stream can be
                // quiet for much longer. Silence alone is no reason to reconnect.
                serialPort.ReadTimeout = 500;
                meshCoreRawStop = false;
                meshCoreRawVerified = false;
                meshCoreRawStartedAt = DateTime.Now;
                int sessionId = ++meshCoreRawSessionId;
                bridgeBtCommandPort = null;
                meshCoreRawSerialPort = serialPort;
                meshCoreRawStream = serialPort.BaseStream;
                ResetBridgeHealth();
                meshCoreRawTxBytes = 0;
                meshCoreRawRxBytes = 0;
                meshCoreParsedRxFrames = 0;
                meshCoreParsedChannelMessages = 0;
                meshCoreParsedDirectMessages = 0;
                meshCoreMessageParseErrors = 0;
                meshCoreTxAttemptCount = 0;
                meshCoreAckCount = 0;
                meshCoreRetryCount = 0;
                meshCoreTimeoutCount = 0;
                meshCoreTxFailCount = 0;
                meshCoreLastTxAt = DateTime.MinValue;
                meshCoreLastRxAt = DateTime.MinValue;
                meshCoreLastAckAt = DateTime.MinValue;
                meshCoreLastRetryAt = DateTime.MinValue;
                meshCoreLastTxLabel = "";
                meshCoreLastAck = "";
                BuildBridgeDiagnosticsText();
                RefreshDevBridgeDiagnostics();
                MeshCoreRawReader reader = new MeshCoreRawReader(this, meshCoreRawStream, sessionId, true);
                meshCoreRawThread = new System.Threading.Thread(new System.Threading.ThreadStart(reader.Run));
                meshCoreRawThread.Start();
                status.Text = "MeshCore verifying Bluetooth SPP";
                UpdateOverviewStatus(status.Text);
                AppendRawLog("MESHCORE raw stream started Bluetooth SPP " + serialPort.PortName + " idle_poll=500ms");
                UpdateChatChannelInfo();
                StartMeshCoreReadOnlySync();
                return true;
            }
            catch (Exception ex)
            {
                AppendRawLog("MESHCORE SPP stream start failed " + SafeExceptionText(ex));
                try { if (serialPort != null) serialPort.Close(); } catch { }
                meshCoreRawSerialPort = null;
                StopMeshCoreRawSession(false);
                return false;
            }
        }

        private void StopMeshCoreRawSession(bool updateUi)
        {
            LogMeshCoreReaderTelemetry("session stop");
            if (meshCoreRawStream != null)
                AppendRawLog("MESHCORE RX summary bytes=" + meshCoreRawRxBytes.ToString() +
                    " frames=" + meshCoreParsedRxFrames.ToString() + " channel=" + meshCoreParsedChannelMessages.ToString() +
                    " direct=" + meshCoreParsedDirectMessages.ToString() + " invalid=" + meshCoreMessageParseErrors.ToString());
            meshCoreRawStop = true;
            MeshCoreRawConnectRequest connecting = meshCoreRawConnectRequest;
            meshCoreRawConnectRequest = null;
            meshCoreRawConnectBusy = false;
            if (connecting != null)
            {
                connecting.Cancelled = true;
                try { if (connecting.Client != null) connecting.Client.Close(); } catch { }
            }
            // Invalidate any asynchronous callback from the old reader before
            // closing the socket.  It must not tear down a newly opened session.
            meshCoreRawSessionId++;
            ResetBridgeHealth();
            meshCoreRawVerified = false;
            bridgeNodeState.Reset();
            meshCoreWaitingForNode = false;
            meshCoreRawStartedAt = DateTime.MinValue;
            meshCoreNodeContactIds.Clear();
            UpdateContactAddVisibility();
            meshCoreNodeContactSnapshotComplete = false;
            ClearMeshCoreCommandQueue();
            try { if (meshCoreRawStream != null) meshCoreRawStream.Close(); } catch { }
            try { if (meshCoreRawClient != null) meshCoreRawClient.Close(); } catch { }
            try { if (meshCoreRawSerialPort != null) meshCoreRawSerialPort.Close(); } catch { }
            meshCoreRawStream = null;
            meshCoreRawClient = null;
            meshCoreRawSerialPort = null;
            meshCoreRawThread = null;
            meshCoreRxBytes.Clear();
            if (updateUi)
            {
                status.Text = "MeshCore transport disconnected";
                AppendRawLog("MESHCORE transport disconnected");
                UpdateOverviewStatus("Disconnected");
                UpdateChatChannelInfo();
            }
        }

        private void MeshCoreRawReadLoop(MeshCoreRawReadState state)
        {
            if (state == null || state.Stream == null) return;
            byte[] buffer = new byte[256];
            string stopReason = "stream ended";
            try
            {
                while (!meshCoreRawStop && state.SessionId == meshCoreRawSessionId)
                {
                    int read;
                    try
                    {
                        lock (state) { state.Phase = "read"; }
                        read = state.Stream.Read(buffer, 0, buffer.Length);
                    }
                    catch (TimeoutException)
                    {
                        if (!state.SerialPolling) throw;
                        // Keep protocol handshake/command deadlines on the UI
                        // queue. A serial Read timeout only means no bytes yet.
                        System.Threading.Thread.Sleep(10);
                        continue;
                    }
                    if (read <= 0) break;
                    // Close/reconnect can occur while Read was blocked. Tag
                    // every posted chunk; old bytes must not enter a new parser.
                    if (meshCoreRawStop || state.SessionId != meshCoreRawSessionId) break;
                    byte[] copy = new byte[read];
                    Array.Copy(buffer, copy, read);
                    if (!shuttingDown)
                    {
                        lock (state)
                        {
                            state.BytesRead += read;
                            state.PendingUiBytes += read;
                            state.LastReadAt = DateTime.Now;
                            state.Phase = "post-ui";
                        }
                        try { BeginInvoke(new EventHandler(MeshCoreRawBytesReceived), new object[] { new MeshCoreRawReadChunk(state, copy), EventArgs.Empty }); }
                        catch { break; }
                    }
                }
            }
            catch (Exception ex)
            {
                stopReason = SafeExceptionText(ex);
                if (!meshCoreRawStop && state.SessionId == meshCoreRawSessionId)
                    try { BeginInvoke(new EventHandler(MeshCoreRawBytesReceived), new object[] { "MESHCORE raw session stopped " + stopReason, EventArgs.Empty }); } catch { }
            }
            finally
            {
                lock (state) { state.Phase = "stopped"; }
                try
                {
                    if (!meshCoreRawStop && state.SessionId == meshCoreRawSessionId)
                        BeginInvoke(new EventHandler(MeshCoreRawDisconnected), new object[] { new MeshCoreRawDisconnectInfo(state.SessionId, stopReason), EventArgs.Empty });
                }
                catch { }
            }
        }

        private void MeshCoreRawBytesReceived(object sender, EventArgs e)
        {
            MeshCoreRawReadChunk chunk = sender as MeshCoreRawReadChunk;
            byte[] bytes = null;
            if (chunk != null)
            {
                lock (chunk.State) { chunk.State.PendingUiBytes -= chunk.Bytes.Length; }
                if (shuttingDown || meshCoreRawStop || chunk.State.SessionId != meshCoreRawSessionId) return;
                bytes = chunk.Bytes;
            }
            if (bytes != null)
            {
                meshCoreRawRxBytes += bytes.Length;
                meshCoreLastRxAt = DateTime.Now;
                BuildBridgeDiagnosticsText();
                RefreshDevBridgeDiagnostics();
                string rawLine = "MESHCORE raw rx " + bytes.Length.ToString() + " bytes (payload redacted)";
                if (meshCoreContactSyncActive)
                {
                    meshCoreRawRxLogCounter++;
                    if (meshCoreRawRxLogCounter <= 3 || (meshCoreRawRxLogCounter % 20) == 0)
                        AppendRawLog(rawLine);
                    else
                        AppendRawLogFileOnly(rawLine);
                }
                else
                {
                    AppendRawLog(rawLine);
                }
                AppendMeshCoreRxBytes(bytes);
                return;
            }
            string text = sender as string;
            if (text == null) text = "MESHCORE raw rx";
            AppendRawLog(text);
        }

        private void LogMeshCoreReaderTelemetry(string reason)
        {
            MeshCoreRawReadState reader = meshCoreRawReadState;
            if (reader == null) return;
            long bytes;
            int pending;
            DateTime lastRead;
            string phase;
            lock (reader)
            {
                bytes = reader.BytesRead;
                pending = reader.PendingUiBytes;
                lastRead = reader.LastReadAt;
                phase = reader.Phase;
            }
            string age = lastRead == DateTime.MinValue ? "none" :
                ((long)(DateTime.Now - lastRead).TotalMilliseconds).ToString();
            AppendRawLogFileOnly("MESHCORE reader " + reason + " session=" + reader.SessionId.ToString() +
                " phase=" + phase + " read_bytes=" + bytes.ToString() + " ui_bytes=" + meshCoreRawRxBytes.ToString() +
                " pending_ui=" + pending.ToString() + " last_read_age_ms=" + age);
        }

        private void StartMeshCoreReadOnlySync()
        {
            meshCoreRxBytes.Clear();
            ClearMeshCoreCommandQueue();
            autoAdvertGate.Begin(++autoAdvertSessionId); autoAdvertSyncFailed = false;
            meshCoreExpectedContacts = 0;
            meshCoreSyncedContacts = 0;
            meshCoreContactSyncActive = false;
            meshCoreNodeContactIds.Clear();
            UpdateContactAddVisibility();
            meshCoreNodeContactSnapshotComplete = false;
            meshCoreContactRawLogCounter = 0;
            meshCoreRawRxLogCounter = 0;
            meshCoreRequestedChannels = false;
            meshCoreLoadedChannels.Clear();
            meshCoreMaxChannels = 0;
            meshCoreInboxDrainRemaining = 8;
            nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(20);
            AppendRawLog("MESHCORE handshake start");
            try
            {
                // Ask AppStart first. Once its reply proves BLE RX is working,
                // we can ask for the rest without flooding a half-ready companion.
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateAppStart("MeshPDA"), "bridge handshake", 8000, null);
            }
            catch (Exception ex)
            {
                AppendRawLog("MESHCORE handshake failed " + SafeExceptionText(ex));
            }
        }

        private void StartMeshCorePostHandshakeSync()
        {
            if (!meshCoreRawVerified || meshCoreRawStream == null) return;
            AppendRawLog("MESHCORE online sync verified");
            try
            {
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateDeviceQuery(), "device query", 4000, null);
                BeginMeshCoreClockSync();
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateBatteryAndStorageQuery(), "battery/storage", 3000, null);
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateStatsQuery(MeshCoreProtocol.StatsCore), "stats core", 3000, null);
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateStatsQuery(MeshCoreProtocol.StatsRadio), "stats radio", 3000, null);
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateStatsQuery(MeshCoreProtocol.StatsPackets), "stats packets", 3000, null);
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateContactsQuery(), "contacts", 12000, null);
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateSyncNextMessage(), "queued messages drain", 5000, null);
            }
            catch (Exception ex)
            {
                autoAdvertSyncFailed = true;
                AppendRawLog("MESHCORE online sync queue failed " + SafeExceptionText(ex));
            }
        }

        private void SendMeshCoreFrame(byte[] payload)
        {
            EnqueueMeshCoreCommand(payload, "", 3000, null);
        }

        private void EnqueueMeshCoreCommand(byte[] payload, string label, int timeoutMs, ChatMessage chatMessage)
        {
            EnqueueMeshCoreCommand(payload, label, timeoutMs, chatMessage, 1);
        }

        private void EnqueueMeshCoreCommand(byte[] payload, string label, int timeoutMs, ChatMessage chatMessage, int maxAttempts)
        {
            if (payload == null || payload.Length == 0) return;
            MeshCoreQueuedCommand command = new MeshCoreQueuedCommand(payload, label, timeoutMs, chatMessage, maxAttempts);
            meshCoreCommandQueue.Add(command);
            AppendRawLog("MESHCORE q cmd " + command.CommandCode.ToString("X2") + FormatMeshCoreQueueLabel(command) + FormatMeshCoreAttemptLabel(command));
            meshCoreCommandTimer.Enabled = true;
            PumpMeshCoreCommandQueue();
        }

        private string FormatMeshCoreQueueLabel(MeshCoreQueuedCommand command)
        {
            if (command == null || command.Label == null || command.Label.Length == 0) return "";
            return " " + command.Label;
        }

        private string FormatMeshCoreAttemptLabel(MeshCoreQueuedCommand command)
        {
            if (command == null || command.ChatMessage == null || command.MaxAttempts <= 1) return "";
            return " try " + command.Attempt.ToString() + "/" + command.MaxAttempts.ToString();
        }

        private bool RetryMeshCoreCurrentCommand(string reason)
        {
            if (meshCoreCurrentCommand == null) return false;
            if (meshCoreCurrentCommand.ChatMessage == null) return false;
            if (meshCoreCurrentCommand.Attempt >= meshCoreCurrentCommand.MaxAttempts) return false;

            MeshCoreQueuedCommand retry = new MeshCoreQueuedCommand(
                meshCoreCurrentCommand.Payload,
                meshCoreCurrentCommand.Label,
                meshCoreCurrentCommand.TimeoutMs,
                meshCoreCurrentCommand.ChatMessage,
                meshCoreCurrentCommand.MaxAttempts);
            retry.Attempt = meshCoreCurrentCommand.Attempt + 1;
            meshCoreCommandQueue.Insert(0, retry);
            meshCoreRetryCount++;
            meshCoreLastRetryAt = DateTime.Now;
            SetChatMessageStatus(meshCoreCurrentCommand.ChatMessage, retry.Attempt.ToString() + "/" + retry.MaxAttempts.ToString());
            AppendRawLog("MESHCORE retry cmd " + retry.CommandCode.ToString("X2") + FormatMeshCoreQueueLabel(retry) + " " + retry.Attempt.ToString() + "/" + retry.MaxAttempts.ToString() + " " + reason);
            return true;
        }

        private void ClearMeshCoreCommandQueue()
        {
            ResetRoutingSession();
            ClearRepeatTracking();
            FinishTelemetryRequest("Node session stopped; telemetry result unknown. No automatic retry.","UNKNOWN");
            meshCoreAdvertRefresh.Clear();
            if (meshCoreClockSyncBusy) FinishMeshCoreClockSync("Node clock: session stopped before verification");
            ResetChannelRoomSession();
            ResetSelfAdvertSession();
            for(int q=0;q<meshCoreCommandQueue.Count;q++) WipeSensitiveCommand(meshCoreCommandQueue[q] as MeshCoreQueuedCommand);
            WipeSensitiveCommand(meshCoreCurrentCommand);
            meshCoreCommandQueue.Clear();
            meshCoreCurrentCommand = null;
            meshCoreCommandTimer.Enabled = false;
            meshCoreContactAddBusy = false;
            meshCoreContactAddButton.Enabled = true;
            int i;
            for (i = 0; i < chatHistory.Count; i++)
                ((ChatMessage)chatHistory[i]).MeshCoreAckHash = 0;
        }

        private void MeshCoreCommandTimerTick(object sender, EventArgs e)
        {
            PollJoinedRooms();
            PumpMeshCoreCommandQueue();
        }

        private void PumpMeshCoreCommandQueue()
        {
            if (meshCoreWaitingForNode) return;
            if (meshCoreRawStream == null)
            {
                ClearMeshCoreCommandQueue();
                return;
            }

            DateTime now = DateTime.Now;
            if (meshCoreCurrentCommand != null)
            {
                // Fixing the clock must not give a pending command extra lives.
                // Only a contact stream may extend its deadline as its own rows arrive.
                int deadlineTick = meshCoreCurrentCommand.CommandCode == MeshCoreProtocol.CommandGetContacts
                    ? meshCoreCurrentCommand.ActivityTick : meshCoreCurrentCommand.StartedTick;
                if (unchecked((uint)(Environment.TickCount - deadlineTick)) > meshCoreCurrentCommand.TimeoutMs)
                {
                    meshCoreTimeoutCount++;
                    MarkAutoAdvertSyncFailure(meshCoreCurrentCommand);
                    if(meshCoreCurrentCommand.IsTelemetryRequest)FinishTelemetryRequest("Telemetry command timed out; result unknown. No automatic retry.","TIMEOUT");
                    AppendRawLog("MESHCORE timeout cmd " + meshCoreCurrentCommand.CommandCode.ToString("X2") + FormatMeshCoreQueueLabel(meshCoreCurrentCommand));
                    if (meshCoreCurrentCommand.CommandCode == MeshCoreProtocol.CommandAppStart && !meshCoreRawVerified)
                    {
                        // An unanswered handshake means the TCP path exists but
                        // the bridge has no usable MeshCore companion RX path.
                        // Stop here instead of timing out the whole sync queue.
                        meshCoreCurrentCommand = null;
                        ClearMeshCoreCommandQueue();
                        AppendRawLog("MESHCORE handshake timeout - reconnecting later");
                        try { StopMeshCoreRawSession(false); } catch { }
                        QueueMeshCoreBridgeReconnect("handshake timeout", 10);
                        return;
                    }
                    bool retryQueued = RetryMeshCoreCurrentCommand("timeout");
                    if (meshCoreCurrentCommand.AdvertRefreshKey != null)
                        meshCoreAdvertRefresh.BackOff(Environment.TickCount);
                    if (meshCoreCurrentCommand.CommandCode == MeshCoreProtocol.CommandSendSelfAdvert)
                        FinishSelfAdvert("Advert timeout: result unknown. No automatic retry.");
                    if(meshCoreCurrentCommand.ChannelWriteStage!=0) FinishChannelWrite(false,"Channel command timed out; result unverified. Reload the node before retrying.");
                    if(meshCoreCurrentCommand.RoomStage!=0) FailRoomCommand(meshCoreCurrentCommand,"Room command timed out: wrong password, unreachable server or no reply; rejoin manually.");
                    WipeSensitiveCommand(meshCoreCurrentCommand);
                    FailCheckedRouteCommand(meshCoreCurrentCommand,"Command timed out; result unverified.");
                    if (meshCoreCurrentCommand.CommandCode == MeshCoreProtocol.CommandGetContacts)
                    {
                        meshCoreContactSyncActive = false;
                        suppressNodeUiRefresh = false;
                        RefreshMeshCoreContactRows();
                    }
                    if (meshCoreCurrentCommand.ChatMessage != null && !retryQueued)
                    {
                        SetChatMessageStatus(meshCoreCurrentCommand.ChatMessage, "TIMEOUT");
                        AddMeshCoreChatNotice(meshCoreCurrentCommand.ChatMessage, "TX timeout");
                    }
                    if (meshCoreCurrentCommand.ContactToAdd != null)
                        FinishMeshCoreContactAdd(meshCoreCurrentCommand.ContactToAdd, "Contact transfer timed out. Check the node before trying again.");
                    if (meshCoreCurrentCommand.TimeSyncStage != 0)
                    {
                        if (meshCoreCurrentCommand.TimeSyncStage == 2)
                        {
                            meshCoreClockSyncError = "Node UTC acknowledgement timed out; write unverified";
                            QueueMeshCoreClockStep(3, true);
                        }
                        else FinishMeshCoreClockSync("Node clock: command timed out; synchronization unverified");
                    }
                    meshCoreCurrentCommand = null;
                }
                else
                {
                    meshCoreCommandTimer.Enabled = true;
                    return;
                }
            }

            ScheduleMeshCoreAdvertRefresh();
            if (meshCoreCommandQueue.Count == 0)
            {
                if (TryAutomaticSelfAdvert()) return;
                meshCoreCommandTimer.Enabled = HasJoinedRooms() || meshCoreAdvertRefresh.Count > 0;
                return;
            }

            // Companion has one pending asynchronous request slot. Do not let
            // Room/status/path requests replace an awaited telemetry reply.
            MeshCoreQueuedCommand next=meshCoreCommandQueue[0] as MeshCoreQueuedCommand;
            if(telemetryRequestWait!=null && telemetryRequestWait.Accepted && IsMeshCoreAsyncRequest(next)){
                meshCoreCommandTimer.Enabled=true;return;
            }
            meshCoreCurrentCommand = next;
            meshCoreCommandQueue.RemoveAt(0);
            if (meshCoreCurrentCommand == null)
            {
                meshCoreCommandTimer.Enabled = meshCoreCommandQueue.Count > 0;
                return;
            }
            meshCoreCurrentCommand.StartedAt = now;
            meshCoreCurrentCommand.LastActivityAt = now;
            meshCoreCurrentCommand.ActivityTick = Environment.TickCount;
            meshCoreCurrentCommand.StartedTick = meshCoreCurrentCommand.ActivityTick;
            if(meshCoreCurrentCommand.IsTelemetryRequest && object.ReferenceEquals(meshCoreCurrentCommand.TelemetryRequest,telemetryRequestWait) && telemetryRequestWait!=null)telemetryRequestWait.Start(Environment.TickCount,meshCoreCurrentCommand.TimeoutMs);
            meshCoreTxAttemptCount++;
            meshCoreLastTxAt = now;
            meshCoreLastTxLabel = meshCoreCurrentCommand.CommandCode.ToString("X2") + FormatMeshCoreQueueLabel(meshCoreCurrentCommand) + FormatMeshCoreAttemptLabel(meshCoreCurrentCommand);
            if (meshCoreCurrentCommand.ChatMessage != null)
            {
                SetChatMessageStatus(meshCoreCurrentCommand.ChatMessage, meshCoreCurrentCommand.Attempt.ToString() + "/" + meshCoreCurrentCommand.MaxAttempts.ToString());
            }

            try
            {
                if (meshCoreCurrentCommand.TimeSyncStage == 2)
                    WriteUInt32(meshCoreCurrentCommand.Payload, 1, DeviceClock.UnixNow());
                SendMeshCoreFrameNow(meshCoreCurrentCommand.Payload);
            }
            catch (Exception ex)
            {
                meshCoreTxFailCount++;
                MarkAutoAdvertSyncFailure(meshCoreCurrentCommand);
                if(meshCoreCurrentCommand.IsTelemetryRequest)FinishTelemetryRequest("Telemetry write failed; result unknown. No automatic retry.","UNKNOWN");
                AppendRawLog("MESHCORE tx failed " + SafeExceptionText(ex));
                bool retryQueued = RetryMeshCoreCurrentCommand("write failed");
                if (meshCoreCurrentCommand.AdvertRefreshKey != null)
                    meshCoreAdvertRefresh.BackOff(Environment.TickCount);
                if(meshCoreCurrentCommand.ChannelWriteStage!=0) FinishChannelWrite(false,"Channel command could not be sent; check the node before retrying.");
                if(meshCoreCurrentCommand.RoomStage!=0) FailRoomCommand(meshCoreCurrentCommand,"Room command could not be sent");
                WipeSensitiveCommand(meshCoreCurrentCommand);
                FailCheckedRouteCommand(meshCoreCurrentCommand,"Command write failed; result unverified.");
                if (meshCoreCurrentCommand.ChatMessage != null && !retryQueued)
                {
                    SetChatMessageStatus(meshCoreCurrentCommand.ChatMessage, "FAIL");
                    AddMeshCoreChatNotice(meshCoreCurrentCommand.ChatMessage, "TX failed " + ex.Message);
                }
                if (meshCoreCurrentCommand.ContactToAdd != null)
                    FinishMeshCoreContactAdd(meshCoreCurrentCommand.ContactToAdd, "Contact transfer could not be sent. Check the node before trying again.");
                if (meshCoreCurrentCommand.TimeSyncStage != 0)
                    FinishMeshCoreClockSync("Node clock: " + SafeExceptionText(ex));
                meshCoreCurrentCommand = null;
            }

            meshCoreCommandTimer.Enabled = true;
        }

        private void SendMeshCoreFrameNow(byte[] payload)
        {
            if (meshCoreWaitingForNode) throw new InvalidOperationException("Waiting for node");
            if (meshCoreRawStream == null || payload == null) return;
            byte[] frame = MeshCoreProtocol.BuildFrame(payload);
            lock(meshCoreRawWriteLock)
            {
                if(meshCoreRawStream==null)return;
                meshCoreRawStream.Write(frame, 0, frame.Length);
                meshCoreRawStream.Flush();
            }
            meshCoreRawTxBytes += frame.Length;
            BuildBridgeDiagnosticsText();
            RefreshDevBridgeDiagnostics();
            AppendRawLog("MESHCORE tx cmd " + payload[0].ToString("X2") + " queue=" + meshCoreCommandQueue.Count.ToString());
        }

        private static void WriteUInt32(byte[] data, int offset, uint value)
        {
            MeshCoreProtocol.WriteUInt32(data, offset, value);
        }

        private static uint CurrentUnixTime()
        {
            try { return DeviceClock.UnixNow(); }
            catch { return 0; }
        }

        private void BuildClockSettingsSection(ref int y)
        {
            AddSection("CLOCK / UTC", ref y);
            clockStatusLabel.Left = 8; clockStatusLabel.Top = y;
            clockStatusLabel.Width = 210; clockStatusLabel.Height = 72;
            clockStatusLabel.Text = meshCoreClockStatus;
            settingsPanel.Controls.Add(clockStatusLabel); y += 80;
            sntpServer.Left = 8; sntpServer.Top = y; sntpServer.Width = 210;
            sntpServer.Text = "time.cloudflare.com";
            settingsPanel.Controls.Add(sntpServer); y += 32;
            sntpButton.Left = 8; sntpButton.Top = y; sntpButton.Width = 100;
            sntpButton.Height = 34; sntpButton.Text = "SNTP PDA";
            sntpButton.Click += new EventHandler(SntpClockClick);
            settingsPanel.Controls.Add(sntpButton);
            nodeClockButton.Left = 118; nodeClockButton.Top = y; nodeClockButton.Width = 100;
            nodeClockButton.Height = 34; nodeClockButton.Text = "Sync node";
            nodeClockButton.Click += new EventHandler(NodeClockClick);
            settingsPanel.Controls.Add(nodeClockButton); y += 42;
            Label hint = new Label(); hint.Left = 8; hint.Top = y;
            hint.Width = 210; hint.Height = 70;
            hint.Text = "Fresh GPS time has priority. Without GPS, node uses PDA UTC. SNTP needs Internet; M5 access point normally has none. M5 RTC is a backup only.";
            settingsPanel.Controls.Add(hint); y += 80;
        }

        private void SetClockStatus(string text)
        {
            meshCoreClockStatus = text;
            clockStatusLabel.Text = text;
            AppendRawLog("CLOCK " + text);
        }

        private void NodeClockClick(object sender, EventArgs e)
        {
            if (!meshCoreRawVerified || meshCoreRawStream == null)
            { SetClockStatus("Node clock: connect to MeshCore first"); return; }
            BeginMeshCoreClockSync();
        }

        private void BeginMeshCoreClockSync()
        {
            if (meshCoreClockSyncBusy) return;
            meshCoreClockSyncBusy = true; meshCoreClockSyncError = "";
            nodeClockButton.Enabled = false;
            SetClockStatus("Node clock: reading UTC before synchronization");
            QueueMeshCoreClockStep(1, false);
        }

        private void QueueMeshCoreClockStep(int stage, bool first)
        {
            byte[] data = stage == 2 ? new byte[5] : new byte[] { MeshCoreProtocol.CommandGetDeviceTime };
            if (stage == 2) data[0] = MeshCoreProtocol.CommandSetDeviceTime;
            MeshCoreQueuedCommand command = new MeshCoreQueuedCommand(data, "clock step " + stage.ToString(), 5000, null, 1);
            command.TimeSyncStage = stage;
            if (first) meshCoreCommandQueue.Insert(0, command); else meshCoreCommandQueue.Add(command);
            meshCoreCommandTimer.Enabled = true;
            // Completion inserts the next step before the caller pumps the queue.
            if (!first) PumpMeshCoreCommandQueue();
        }

        private void FinishMeshCoreClockSync(string text)
        { FinishMeshCoreClockSync(text, false); }

        private void FinishMeshCoreClockSync(string text, bool verified)
        {
            // A completed queue is not a successful clock readback. Suppress
            // automatic advert on malformed replies or a remaining UTC mismatch.
            if (!verified) autoAdvertSyncFailed = true;
            meshCoreClockSyncBusy = false; nodeClockButton.Enabled = true;
            SetClockStatus(text);
        }

        private void CompleteMeshCoreClockStep(MeshCoreQueuedCommand command, byte response, byte[] data)
        {
            if (command.TimeSyncStage == 2)
            {
                if (response != MeshCoreProtocol.ResponseOk)
                {
                    int error = data.Length > 1 ? data[1] : -1;
                    meshCoreClockSyncError = error == 6 ? "Node refused backward UTC (ERR 6)" :
                        error == 4 ? "Node clock policy refused UTC; GPS may have priority (ERR 4)" :
                        "Node refused UTC (ERR " + error.ToString() + ")";
                    AppendRawLog("CLOCK " + meshCoreClockSyncError);
                }
                QueueMeshCoreClockStep(3, true); return;
            }
            if (response != MeshCoreProtocol.ResponseCurrentTime || data.Length < 5)
            { FinishMeshCoreClockSync("Node clock: time read failed; synchronization unverified"); return; }
            uint node = ReadUInt32(data, 1);
            uint pda;
            try { pda = DeviceClock.UnixNow(); }
            catch (Exception ex) { FinishMeshCoreClockSync("Node clock: " + SafeExceptionText(ex)); return; }
            long offset = (long)node - pda;
            if (command.TimeSyncStage == 1)
            {
                SetClockStatus("Node clock: offset " + offset.ToString() + "s; sending PDA UTC");
                QueueMeshCoreClockStep(2, true); return;
            }
            string result = meshCoreClockSyncError.Length > 0 ? meshCoreClockSyncError :
                Math.Abs(offset) <= 3 ? "Node clock: PDA UTC verified" : "Node clock: UTC mismatch after write";
            FinishMeshCoreClockSync(result + "; offset " + offset.ToString() + "s",
                meshCoreClockSyncError.Length == 0 && Math.Abs(offset) <= 3);
        }

        private sealed class SntpResult
        {
            public DateTime Utc;
            public int ReceivedTick;
            public string Detail;
            public string Error;
        }

        private void SntpClockClick(object sender, EventArgs e)
        {
            if (sntpBusy) return;
            string server = sntpServer.Text.Trim();
            if (server.Length == 0) return;
            sntpBusy = true; sntpButton.Enabled = false;
            SetClockStatus("SNTP: querying " + server + " (Internet required)");
            System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                SntpResult result = new SntpResult();
                try { result.Utc = DeviceClock.QuerySntp((string)state, out result.Detail); result.ReceivedTick = Environment.TickCount; }
                catch (Exception ex) { result.Error = SafeExceptionText(ex); }
                if (shuttingDown) return;
                try { BeginInvoke(new EventHandler(SntpClockCompleted), new object[] { result, EventArgs.Empty }); } catch { }
            }, server);
        }

        private void SntpClockCompleted(object sender, EventArgs e)
        {
            if (shuttingDown) return;
            sntpBusy = false; sntpButton.Enabled = true;
            SntpResult result = (SntpResult)sender;
            if (result.Error != null) { SetClockStatus("SNTP failed: " + result.Error); return; }
            try
            {
                uint elapsed = unchecked((uint)(Environment.TickCount - result.ReceivedTick));
                if (elapsed > 10000) throw new InvalidOperationException("SNTP result expired; try again.");
                DeviceClock.SetUtc(result.Utc.AddMilliseconds(elapsed));
                // Wall-clock schedules are rebased; command deadlines use monotonic ticks.
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(5);
                nextMeshCoreContactStoreSave = DateTime.Now.AddSeconds(12);
                nextBridgeAutoReconnect = DateTime.Now.AddSeconds(3);
                nextRamTelemetryLog = DateTime.Now.AddSeconds(15);
                SetClockStatus("PDA UTC corrected: " + result.Detail);
                if (meshCoreRawVerified && meshCoreRawStream != null && !meshCoreClockSyncBusy) BeginMeshCoreClockSync();
            }
            catch (Exception ex) { SetClockStatus("SNTP apply failed: " + SafeExceptionText(ex)); }
        }

        private uint GetMeshCoreTransmitUnixTime()
        {
            return DeviceClock.UnixNow();
        }

        private static byte[] MeshCoreContactPrefix(MeshCoreContactInfo contact)
        {
            return contact == null ? null : MeshCoreProtocol.ContactPrefix(contact.ContactId);
        }

        private void AppendMeshCoreRxBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return;
            int i;
            for (i = 0; i < bytes.Length; i++) meshCoreRxBytes.Add(bytes[i]);

            ProcessMeshCoreRxFrames(MeshCoreRxFramesPerUiPump);
        }

        private void ProcessMeshCoreRxFrames(int maxFrames)
        {
            if (maxFrames <= 0) maxFrames = 1;
            int parsed = 0;
            byte[] payload;
            while (parsed < maxFrames && MeshCoreProtocol.TryReadFrame(meshCoreRxBytes, out payload))
            {
                try
                {
                    ParseMeshCorePayload(payload);
                }
                catch (Exception ex)
                {
                    AppendRawLog("MESHCORE parse err " + SafeExceptionText(ex));
                }
                parsed++;
            }
            if (parsed >= maxFrames) QueueMeshCoreBufferedPump();
        }

        private void QueueMeshCoreBufferedPump()
        {
            if (meshCoreBufferedPumpQueued) return;
            meshCoreBufferedPumpQueued = true;
            try
            {
                BeginInvoke(new EventHandler(MeshCoreBufferedPump), new object[] { this, EventArgs.Empty });
            }
            catch
            {
                meshCoreBufferedPumpQueued = false;
            }
        }

        private void MeshCoreBufferedPump(object sender, EventArgs e)
        {
            meshCoreBufferedPumpQueued = false;
            ProcessMeshCoreRxFrames(MeshCoreRxFramesPerUiPump);
        }

        private void ParseMeshCorePayload(byte[] payload)
        {
            if (payload == null || payload.Length == 0) return;
            if (new BridgeHealth().Observe(payload,false,Environment.TickCount))
            { ObserveBridgeHealth(payload,true,meshCoreRawSessionId); return; }
            if (HandleBridgeNodeHeartbeat(payload)) return;
            if (meshCoreWaitingForNode) return;
            meshCoreParsedRxFrames++;
            int code = payload[0];
            if (meshCoreCurrentCommand != null && MeshCoreProtocol.IsContactStreamProgress(meshCoreCurrentCommand.CommandCode, (byte)code))
            {
                meshCoreCurrentCommand.LastActivityAt = DateTime.Now;
                meshCoreCurrentCommand.ActivityTick = Environment.TickCount;
            }
            if (code == MeshCoreProtocol.ResponseOk)
            {
                meshCoreAckCount++;
                meshCoreLastAckAt = DateTime.Now;
                meshCoreLastAck = "OK";
                AppendRawLog("MESHCORE OK");
                ChatMessage okMessage = GetMeshCoreCurrentChatMessage();
                if (okMessage != null)
                {
                    SetChatMessageStatus(okMessage, "SENT");
                }
            }
            else if (code == MeshCoreProtocol.ResponseError)
            {
                string err = payload.Length > 1 ? payload[1].ToString() : "?";
                meshCoreLastAckAt = DateTime.Now;
                meshCoreLastAck = "ERR " + err;
                AppendRawLog("MESHCORE ERR " + err);
                ChatMessage failed = GetMeshCoreCurrentChatMessage();
                SetChatMessageStatus(failed, "FAIL");
                if (failed != null)
                {
                    string reason = "TX error " + err;
                    if (err == "2" && failed.Direct)
                        reason = "Contact is missing on this node. Use Add to node, then send again.";
                    else if (err == "2") reason = "Channel is missing on this node.";
                    else if (err == "3") reason = "Node storage or transmit queue is full.";
                    else if (err == "6") reason = "Node rejected the message arguments or size.";
                    AddMeshCoreChatNotice(failed, reason);
                }
                else if (meshCoreCurrentCommand == null || (meshCoreCurrentCommand.ContactToAdd == null && meshCoreCurrentCommand.TimeSyncStage == 0 && meshCoreCurrentCommand.AdvertRefreshKey == null))
                    status.Text = "MeshCore command error " + err + ". See DEV.";
            }
            else if (code == MeshCoreProtocol.ResponseContactsStart && payload.Length >= 5)
            {
                meshCoreExpectedContacts = ReadUInt32(payload, 1) > 1000 ? 0 : (int)ReadUInt32(payload, 1);
                meshCoreSyncedContacts = 0;
                meshCoreContactSyncActive = true;
                meshCoreContactSnapshotChangedDuringSync = false;
                meshCoreNodeContactIds.Clear();
                UpdateContactAddVisibility();
                meshCoreNodeContactSnapshotComplete = false;
                suppressNodeUiRefresh = true;
                meshCoreContactRawLogCounter = 0;
                meshCoreRawRxLogCounter = 0;
                status.Text = "Loading contacts... 0/" + meshCoreExpectedContacts.ToString();
                UpdateOverviewStatus(status.Text);
                AppendRawLog("MESHCORE contacts start " + meshCoreExpectedContacts.ToString());
                AddDevEvent("Loading contacts: "+meshCoreExpectedContacts.ToString()+" expected");
                LogRamTelemetry("contacts start", true);
            }
            else if (code == MeshCoreProtocol.ResponseContact)
            {
                MeshCoreContactInfo contact = ParseMeshCoreContactPayload(payload);
                // Transfer readback is merged only after the requested full key
                // has been verified by CompleteMeshCoreContactAddStep.
                if (contact != null && (meshCoreCurrentCommand == null || (meshCoreCurrentCommand.ContactToAdd == null && meshCoreCurrentCommand.AdvertRefreshKey == null)))
                {
                    UpsertMeshCoreContact(contact, false);
                    if (meshCoreContactSyncActive)
                    {
                        meshCoreSyncedContacts++;
                        if (!MeshCoreHasNodeContact(contact.ContactId)) meshCoreNodeContactIds.Add(contact.ContactId);
                        UpdateContactAddVisibility();
                        LogMeshCoreContactProgress(contact);
                    }
                }
            }
            else if (code == MeshCoreProtocol.ResponseEndOfContacts)
            {
                meshCoreContactSyncActive = false;
                meshCoreNodeContactSnapshotComplete = !meshCoreContactSnapshotChangedDuringSync && meshCoreSyncedContacts == meshCoreExpectedContacts &&
                    meshCoreNodeContactIds.Count == meshCoreExpectedContacts;
                suppressNodeUiRefresh = false;
                // Let the screen paint and scroll before saving the contact list.
                // Anthill Inside. Your contacts are being carried individually.
                // An old SD card can take its time with a large database.
                FlushMeshCoreContactStoreIfDue(false);
                RefreshMeshCoreContactRows();
                status.Text = "MeshCore contacts synced";
                UpdateOverviewStatus(status.Text);
                AppendRawLog("MESHCORE contacts done " + meshCoreSyncedContacts.ToString() + "/" + meshCoreExpectedContacts.ToString());
                AddDevEvent("Contacts received: "+meshCoreSyncedContacts.ToString()+" / "+meshCoreExpectedContacts.ToString()+(meshCoreNodeContactSnapshotComplete?" complete":" incomplete"));
                AppendRawLog("MESHCORE contact snapshot " + (meshCoreNodeContactSnapshotComplete ? "complete" : "incomplete"));
                LogRamTelemetry("contacts end", true);
            }
            else if (code == MeshCoreProtocol.ResponseSelfInfo)
            {
                ParseMeshCoreSelfInfo(payload);
            }
            else if (code == MeshCoreProtocol.ResponseCurrentTime && payload.Length >= 5)
            {
                uint networkTime = ReadUInt32(payload, 1);
                try
                {
                    meshCoreNetworkTimeOffsetSeconds = (long)networkTime - (long)CurrentUnixTime();
                    meshCoreNetworkTimeValid = networkTime > 1000000000;
                    meshCoreNetworkTimeLastSync = DateTime.Now;
                }
                catch { meshCoreNetworkTimeValid = false; }
                AppendRawLog("MESHCORE time " + networkTime.ToString() + (meshCoreNetworkTimeValid ? " offset " + meshCoreNetworkTimeOffsetSeconds.ToString() + "s" : ""));
            }
            else if (code == MeshCoreProtocol.ResponseNoMoreMessages)
            {
                meshCoreInboxDrainRemaining = 0;
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(20);
                AppendRawLog("MESHCORE inbox empty");
            }
            else if (code == MeshCoreProtocol.ResponseBatteryAndStorage && payload.Length >= 11)
            {
                int millivolts = ReadUInt16(payload, 1);
                UpdateMeshCoreBattery(millivolts);
                AppendRawLog("MESHCORE batt " + millivolts.ToString() + "mV");
            }
            else if (code == MeshCoreProtocol.ResponseDeviceInfo)
            {
                ParseMeshCoreDeviceInfo(payload);
            }
            else if (code == MeshCoreProtocol.ResponseChannelInfo)
            {
                ParseMeshCoreChannelInfo(payload);
            }
            else if (code == MeshCoreProtocol.ResponseSent)
            {
                AppendRawLog("MESHCORE sent");
                if(meshCoreCurrentCommand!=null&&meshCoreCurrentCommand.RoomStage==2) RoomLoginSent(meshCoreCurrentCommand);
                ChatMessage sent = GetMeshCoreCurrentChatMessage();
                if (sent != null && payload.Length >= 10)
                {
                    sent.MeshCoreAckHash = ReadUInt32(payload, 2);
                    RecordRouteAcceptance(sent,payload);
                }
                SetChatMessageStatus(sent, "SENT");
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(5);
            }
            else if (code == MeshCoreProtocol.PushSendConfirmed)
            {
                AppendRawLog("MESHCORE ack confirmed");
                // Match this ACK by hash. A late reply still belongs to its own
                // message, even if we have moved on to a battery or inbox request.
                if (payload.Length >= 9)
                {
                    uint ackHash = ReadUInt32(payload, 1);
                    int i;
                    for (i = chatHistory.Count - 1; i >= 0; i--)
                    {
                        ChatMessage confirmed = (ChatMessage)chatHistory[i];
                        if (ackHash != 0 && confirmed.MeshCoreAckHash == ackHash)
                        {
                            SetChatMessageStatus(confirmed, "ACK");
                            confirmed.MeshCoreAckHash = 0;
                            RoomState ackRoom=GetRoom(confirmed.RoomId);if(ackRoom!=null)ackRoom.LastActivityTick=Environment.TickCount;
                            break;
                        }
                    }
                }
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(5);
            }
            else if (code == MeshCoreProtocol.ResponseStats)
            {
                ParseMeshCoreStats(payload);
            }
            else if (code == MeshCoreProtocol.ResponseContactMessage ||
                code == MeshCoreProtocol.ResponseChannelMessage ||
                code == MeshCoreProtocol.ResponseContactMessageV3 ||
                code == MeshCoreProtocol.ResponseChannelMessageV3)
            {
                ParseMeshCoreMessage(payload);
            }
            else if (code == MeshCoreProtocol.PushPathUpdated)
            {
                ParseMeshCorePathUpdated(payload);
            }
            else if (code == MeshCoreProtocol.PushMessageWaiting)
            {
                AppendRawLog("MESHCORE msg waiting");
                StartMeshCoreInboxDrain("push", 12);
            }
            else if (code == MeshCoreProtocol.PushLogData)
            {
                ObserveRepeats(payload);
                AppendRawLog("MESHCORE rf log " + (payload.Length - 1).ToString() + " bytes");
            }
            else if((code==MeshCoreProtocol.PushTelemetryResponse || code==MeshCoreProtocol.PushBinaryResponse) && ParseMeshCoreTelemetryResponse(payload))
            { }
            else if (code == MeshCoreProtocol.PushRawData || code == MeshCoreProtocol.PushStatusResponse ||
                code == MeshCoreProtocol.PushTelemetryResponse || code == MeshCoreProtocol.PushBinaryResponse ||
                code == MeshCoreProtocol.PushControlData)
            {
                AppendRawLog("MESHCORE push " + code.ToString("X2") + " " + payload.Length.ToString() + " bytes");
            }
            else if (code == MeshCoreProtocol.PushLoginSuccess || code == MeshCoreProtocol.PushLoginFail)
            {
                if(meshCoreCurrentCommand==null||meshCoreCurrentCommand.RoomStage!=2) AppendRawLog("MESHCORE unsolicited login push " + code.ToString("X2"));
            }
            else if (code == MeshCoreProtocol.PushTraceData)
            {
                ParseMeshCoreTraceData(payload);
            }
            else if (code == MeshCoreProtocol.PushAdvert)
            {
                QueueMeshCoreAdvertRefresh(payload);
            }
            else if (code == MeshCoreProtocol.PushNewAdvert)
            {
                MeshCoreContactInfo contact = ParseMeshCoreContactPayload(payload);
                if (contact != null)
                {
                    UpsertMeshCoreContact(contact, false);
                    QueueMeshCoreAdvertRefresh(contact.ContactId);
                    FlushMeshCoreContactStoreIfDue(false);
                    AppendRawLog("MESHCORE new advert " + Shorten(contact.DisplayName, 16));
                }
            }
            else if (code == MeshCoreProtocol.PushPathDiscoveryResponse)
            {
                ParseMeshCorePathDiscovery(payload);
            }
            else if (code == MeshCoreProtocol.PushContactDeleted || code == MeshCoreProtocol.PushContactsFull)
            {
                // Keep the PDA copy and favorite; this event only changes node membership.
                if (code == MeshCoreProtocol.PushContactDeleted)
                {
                    meshCoreNodeContactSnapshotComplete = false;
                    if (meshCoreContactSyncActive) meshCoreContactSnapshotChangedDuringSync = true;
                    if (payload.Length == 33) meshCoreNodeContactIds.Remove("mc:" + MeshCoreProtocol.Hex(payload, 1, 32));
                }
                UpdateContactAddVisibility();
                AppendRawLog(code == MeshCoreProtocol.PushContactDeleted ? "MESHCORE contact deleted" : "MESHCORE contacts full");
                RefreshMeshCoreContactRows();
            }
            else
            {
                AppendRawLog("MESHCORE rx code " + code.ToString("X2"));
            }

            CompleteMeshCoreCommandForResponse((byte)code, payload);
        }

        private bool IsMeshCoreRawReady()
        {
            return activeProtocol == ProtocolMeshCore && meshCoreRawStream != null && meshCoreRawVerified && !meshCoreWaitingForNode;
        }

        private void SuspendMeshCoreNodeCommands()
        {
            // The link dropped after we sent the command, so its outcome is unknown.
            // Do not quietly send it again when the node comes back.
            // Do not send twice. The ants remember. The recipient will too.
            if (meshCoreCurrentCommand != null && meshCoreCurrentCommand.ChatMessage != null)
            {
                SetChatMessageStatus(meshCoreCurrentCommand.ChatMessage, "UNKNOWN");
                AddMeshCoreChatNotice(meshCoreCurrentCommand.ChatMessage, "Node disconnected; delivery unverified");
            }
            foreach (MeshCoreQueuedCommand command in meshCoreCommandQueue)
                if (command.ChatMessage != null) SetChatMessageStatus(command.ChatMessage, "NOT SENT");
            meshCoreRawVerified = false;
            ClearMeshCoreCommandQueue();
            meshCoreContactSyncActive = false;
            suppressNodeUiRefresh = false;
        }

        private bool HandleBridgeNodeHeartbeat(byte[] payload)
        {
            int mode = GetConnectMode();
            if (activeProtocol != ProtocolMeshCore || (mode != 3 && mode != 6)) return false;
            bool newSession;
            if (!bridgeNodeState.Observe(payload, Environment.TickCount, out newSession)) return false;
            if (bridgeNodeState.State != 2)
            {
                if (!meshCoreWaitingForNode) SuspendMeshCoreNodeCommands();
                meshCoreWaitingForNode = true;
                bridgeAutoReconnectWanted = false;
                status.Text = bridgeNodeState.State == 1 ? "Waiting for node" : "Node disconnected";
                UpdateOverviewStatus(status.Text);
                UpdateChatChannelInfo();
            }
            else if (meshCoreWaitingForNode || newSession)
            {
                SuspendMeshCoreNodeCommands();
                meshCoreWaitingForNode = false;
                status.Text = "Verifying node connection";
                SetOverviewState("WAIT", uiYellow);
                StartMeshCoreReadOnlySync();
            }
            return true;
        }

        private void CheckBridgeNodeHeartbeat()
        {
            if (activeProtocol != ProtocolMeshCore || meshCoreRawStream == null ||
                !bridgeNodeState.Expired(Environment.TickCount)) return;
            AppendRawLog("MESHCORE bridge heartbeat lost - reopening PDA transport");
            SuspendMeshCoreNodeCommands();
            StopMeshCoreRawSession(false);
            status.Text = "Bridge disconnected";
            SetOverviewState("OFF", uiRed);
            QueueMeshCoreBridgeReconnect("bridge heartbeat lost", 8);
        }

        private bool HasPendingMeshCoreCommand(byte commandCode)
        {
            if (meshCoreCurrentCommand != null && meshCoreCurrentCommand.CommandCode == commandCode) return true;
            int i;
            for (i = 0; i < meshCoreCommandQueue.Count; i++)
            {
                MeshCoreQueuedCommand command = meshCoreCommandQueue[i] as MeshCoreQueuedCommand;
                if (command != null && command.CommandCode == commandCode) return true;
            }
            return false;
        }

        private void StartMeshCoreInboxDrain(string reason, int maxMessages)
        {
            if (!IsMeshCoreRawReady()) return;
            if (maxMessages < 1) maxMessages = 1;
            if (meshCoreInboxDrainRemaining < maxMessages)
                meshCoreInboxDrainRemaining = maxMessages;
            nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(20);
            EnqueueMeshCoreInboxPoll(reason);
        }

        private void EnqueueMeshCoreInboxPoll(string reason)
        {
            if (!IsMeshCoreRawReady()) return;
            if (HasPendingMeshCoreCommand(MeshCoreProtocol.CommandSyncNextMessage)) return;
            lastMeshCoreInboxPoll = DateTime.Now;
            EnqueueMeshCoreCommand(MeshCoreProtocol.CreateSyncNextMessage(), "inbox " + reason, 5000, null);
        }

        private void OnMeshCoreMessageReceivedFromInbox()
        {
            lastMeshCoreInboxRx = DateTime.Now;
            if (meshCoreInboxDrainRemaining > 0) meshCoreInboxDrainRemaining--;
            if (meshCoreInboxDrainRemaining > 0)
                EnqueueMeshCoreInboxPoll("more");
            else
                // Give the UI a turn between batches, then keep draining the inbox.
                // A 15-20 second break is enough to fill the node's small queue.
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(1);
        }

        private void MaybePollMeshCoreInbox()
        {
            if (!IsMeshCoreRawReady()) return;
            if (meshCoreContactSyncActive) return;
            if (DateTime.Now < nextMeshCoreInboxPoll) return;
            if (meshCoreCurrentCommand != null || meshCoreCommandQueue.Count > 0)
            {
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(5);
                return;
            }
            StartMeshCoreInboxDrain("periodic", 4);
        }

        private void LogMeshCoreContactProgress(MeshCoreContactInfo contact)
        {
            string text = "MESHCORE contact " + Shorten(contact == null ? "" : contact.DisplayName, 18);
            meshCoreContactRawLogCounter++;
            bool showInUi = meshCoreContactRawLogCounter <= 5 ||
                (meshCoreContactRawLogCounter % 25) == 0 ||
                (meshCoreExpectedContacts > 0 && meshCoreSyncedContacts >= meshCoreExpectedContacts);
            if (showInUi)
            {
                AppendRawLog(text);
                string progress = "Loading contacts... " + meshCoreSyncedContacts.ToString();
                if (meshCoreExpectedContacts > 0) progress += "/" + meshCoreExpectedContacts.ToString();
                status.Text = progress;
                UpdateOverviewStatus(progress);
            }
            else
            {
                AppendRawLogFileOnly(text);
            }
            if ((meshCoreSyncedContacts % 50) == 0) LogRamTelemetry("contacts " + meshCoreSyncedContacts.ToString(), false);
        }

        private ChatMessage GetMeshCoreCurrentChatMessage()
        {
            return meshCoreCurrentCommand == null ? null : meshCoreCurrentCommand.ChatMessage;
        }

        private void CompleteMeshCoreCommandForResponse(byte responseCode, byte[] payload)
        {
            if (meshCoreCurrentCommand == null) return;
            if (!MeshCoreResponseCompletesCurrentCommand(responseCode, payload)) return;

            MeshCoreQueuedCommand completed = meshCoreCurrentCommand;
            if (responseCode == MeshCoreProtocol.ResponseError) MarkAutoAdvertSyncFailure(completed);
            if(completed.CommandCode==MeshCoreProtocol.CommandSendChannelTextMessage && completed.ChatMessage!=null)AcceptRepeatTracking(completed.ChatMessage,responseCode==MeshCoreProtocol.ResponseOk || responseCode==MeshCoreProtocol.ResponseSent);
            AppendRawLog("MESHCORE done cmd " + completed.CommandCode.ToString("X2") + " resp " + responseCode.ToString("X2"));
            // Most Companion replies are the acknowledgement for a request even
            // when they are not the literal ResponseOk frame.  Record them here so
            // DEV can distinguish a live but quiet node from a stalled command.
            if (responseCode != MeshCoreProtocol.ResponseError && responseCode != MeshCoreProtocol.ResponseOk)
            {
                meshCoreAckCount++;
                meshCoreLastAckAt = DateTime.Now;
                meshCoreLastAck = responseCode.ToString("X2");
            }
            meshCoreCurrentCommand = null;
            if(completed.CheckedReply!=null)completed.CheckedReply(responseCode,payload);
            if (completed.AdvertRefreshKey != null)
                CompleteMeshCoreAdvertRefresh(completed, responseCode, payload);
            if (completed.TimeSyncStage != 0)
                CompleteMeshCoreClockStep(completed, responseCode, payload);
            if (completed.ContactToAdd != null)
                CompleteMeshCoreContactAddStep(completed, responseCode, payload);
            if (completed.IsQrLegacyImport)
                HandleMeshCoreQrLegacyImport(completed, responseCode, payload);
            if(completed.ChannelWriteStage!=0) CompleteChannelStep(completed,responseCode,payload);
            if(completed.RoomStage!=0) CompleteRoomStep(completed,responseCode,payload);
            if(completed.IsTelemetryRequest)CompleteTelemetryCommand(completed,responseCode,payload);
            if (completed.CommandCode == MeshCoreProtocol.CommandSendSelfAdvert)
                FinishSelfAdvert(responseCode == MeshCoreProtocol.ResponseOk
                    ? "Advert accepted by node; remote reception unconfirmed."
                    : "Advert rejected by node (error " + (payload.Length > 1 ? payload[1].ToString() : "?") + ").");
            if (completed.CommandCode == MeshCoreProtocol.CommandSyncNextMessage &&
                (responseCode == MeshCoreProtocol.ResponseContactMessage ||
                 responseCode == MeshCoreProtocol.ResponseChannelMessage ||
                 responseCode == MeshCoreProtocol.ResponseContactMessageV3 ||
                 responseCode == MeshCoreProtocol.ResponseChannelMessageV3))
            {
                // Release the completed command before checking for a pending
                // inbox poll. Previously the next poll suppressed itself here.
                OnMeshCoreMessageReceivedFromInbox();
            }
            if (completed.CommandCode == MeshCoreProtocol.CommandAppStart && !meshCoreRawVerified)
            {
                if (responseCode == MeshCoreProtocol.ResponseError)
                {
                    AppendRawLog("MESHCORE handshake rejected - reconnecting later");
                    try { StopMeshCoreRawSession(false); } catch { }
                    QueueMeshCoreBridgeReconnect("handshake rejected", 10);
                    return;
                }

                meshCoreRawVerified = true;
                bridgeAutoReconnectAttempt = 0;
                bridgeAutoReconnectWanted = false;
                status.Text = "MeshCore connected";
                AppendRawLog("MESHCORE handshake verified");
                UpdateOverviewStatus(status.Text);
                UpdateChatChannelInfo();
                StartMeshCorePostHandshakeSync();
            }
            WipeSensitiveCommand(completed);
            BuildBridgeDiagnosticsText();
            RefreshDevBridgeDiagnostics();
            PumpMeshCoreCommandQueue();
        }

        private bool MeshCoreResponseCompletesCurrentCommand(byte responseCode, byte[] payload)
        {
            if(meshCoreCurrentCommand!=null && meshCoreCurrentCommand.CheckedReply!=null)
                return responseCode==MeshCoreProtocol.ResponseError || (responseCode==meshCoreCurrentCommand.CheckedResponse &&
                    (meshCoreCurrentCommand.CheckedContactKey==null || MeshCoreProtocol.IsContactReplyForKey(payload,meshCoreCurrentCommand.CheckedContactKey)));
            if (meshCoreCurrentCommand == null) return false;
            byte cmd = meshCoreCurrentCommand.CommandCode;
            if(meshCoreCurrentCommand.IsTelemetryRequest){
                if(responseCode==MeshCoreProtocol.ResponseError)return true;
                if(cmd==MeshCoreProtocol.CommandSendBinaryRequest)return responseCode==MeshCoreProtocol.ResponseSent;
                return responseCode==MeshCoreProtocol.PushTelemetryResponse && payload.Length>=8 &&
                    meshCoreCurrentCommand.TelemetryRequest!=null && meshCoreCurrentCommand.TelemetryRequest.Identity.Length>=17 && MeshCoreProtocol.Hex(payload,2,6)==meshCoreCurrentCommand.TelemetryRequest.Identity.Substring(5,12);
            }
            if (meshCoreCurrentCommand.AdvertRefreshKey != null)
                return AdvertRefreshResponseMatches(responseCode, payload);
            if(meshCoreCurrentCommand.RoomStage!=0)return RoomResponseMatches(meshCoreCurrentCommand,responseCode,payload);
            if(meshCoreCurrentCommand.ChannelWriteStage!=0){
                if(responseCode==MeshCoreProtocol.ResponseError)return true;
                if(meshCoreCurrentCommand.ChannelWriteStage==3)return responseCode==MeshCoreProtocol.ResponseOk;
                return responseCode==MeshCoreProtocol.ResponseChannelInfo&&payload.Length>=2&&payload[1]==meshCoreCurrentCommand.Payload[1];
            }

            if (meshCoreCurrentCommand.TimeSyncStage == 1 || meshCoreCurrentCommand.TimeSyncStage == 3)
                return responseCode == MeshCoreProtocol.ResponseError || responseCode == MeshCoreProtocol.ResponseCurrentTime;

            if (responseCode == MeshCoreProtocol.ResponseError) return true;
            if (responseCode == MeshCoreProtocol.ResponseOk) return true;

            switch (cmd)
            {
                case MeshCoreProtocol.CommandAppStart:
                    return responseCode == MeshCoreProtocol.ResponseSelfInfo ||
                        responseCode == MeshCoreProtocol.ResponseDeviceInfo;

                case MeshCoreProtocol.CommandDeviceQuery:
                    return responseCode == MeshCoreProtocol.ResponseDeviceInfo ||
                        responseCode == MeshCoreProtocol.ResponseSelfInfo;

                case MeshCoreProtocol.CommandGetDeviceTime:
                    return responseCode == MeshCoreProtocol.ResponseCurrentTime;

                case MeshCoreProtocol.CommandGetBatteryAndStorage:
                    return responseCode == MeshCoreProtocol.ResponseBatteryAndStorage;

                case MeshCoreProtocol.CommandGetStats:
                    return responseCode == MeshCoreProtocol.ResponseStats;

                case MeshCoreProtocol.CommandGetContacts:
                    return responseCode == MeshCoreProtocol.ResponseEndOfContacts;

                case MeshCoreProtocol.CommandSyncNextMessage:
                    return responseCode == MeshCoreProtocol.ResponseNoMoreMessages ||
                        responseCode == MeshCoreProtocol.ResponseContactMessage ||
                        responseCode == MeshCoreProtocol.ResponseChannelMessage ||
                        responseCode == MeshCoreProtocol.ResponseContactMessageV3 ||
                        responseCode == MeshCoreProtocol.ResponseChannelMessageV3;

                case MeshCoreProtocol.CommandGetChannel:
                    return responseCode == MeshCoreProtocol.ResponseChannelInfo;

                case MeshCoreProtocol.CommandGetContactByKey:
                    return responseCode == MeshCoreProtocol.ResponseContact;

                case MeshCoreProtocol.CommandSendChannelTextMessage:
                case MeshCoreProtocol.CommandSendTextMessage:
                    return responseCode == MeshCoreProtocol.ResponseSent;
            }

            return responseCode < 0x80;
        }

        private MeshCoreContactInfo ParseMeshCoreContactPayload(byte[] data)
        {
            MeshCoreContactFrame frame = MeshCoreProtocol.ParseContact(data);
            if (frame == null) return null;
            MeshCoreContactInfo contact = new MeshCoreContactInfo();
            contact.ContactId = frame.ContactId;
            contact.AdvertType = frame.AdvertType;
            contact.Favorite = (frame.Flags & 1) != 0;
            contact.PathLength = frame.PathLength;
            contact.Alias = frame.Alias.Length > 0 ? CleanMeshCoreDisplayName(frame.Alias, contact.ContactId) : ShortContactId(contact.ContactId);
            contact.RouteStatus = MeshCoreProtocol.ContactRouteStatus(contact.PathLength);
            contact.PathSummary = frame.PathSummary;
            contact.HardwareStatus = "synced";
            contact.LastAdvert = frame.LastAdvert;
            contact.LastModified = frame.LastModified;
            if (frame.HasPosition)
            {
                contact.LatitudeI = frame.LatitudeI * 10;
                contact.LongitudeI = frame.LongitudeI * 10;
                contact.HasPosition = true;
            }
            contact.ImportedAt = EpochToLocal(contact.LastAdvert != 0 ? contact.LastAdvert : contact.LastModified);
            contact.RawPayload = "type=" + MeshCoreProtocol.AdvertTypeName(contact.AdvertType) + "; route=" + contact.RouteStatus + "; path=" + contact.PathSummary + "; key=" + contact.ContactId;
            return contact;
        }

        private void ParseMeshCoreSelfInfo(byte[] data)
        {
            if (data.Length < 58) return;
            NodeInfo node = new NodeInfo();
            node.Number = StableHash(Hex(data, 4, Math.Min(32, data.Length - 4)));
            node.Id = "self:" + Hex(data, 4, Math.Min(32, data.Length - 4));
            node.LongName = data.Length > 58 ? CleanMeshCoreText(ReadUtf8Z(data, 58, data.Length - 58)) : "MeshCore";
            if (node.LongName.Length == 0) node.LongName = "MeshCore";
            node.ShortName = "ME";
            int lat = ReadInt32(data, 36);
            int lon = ReadInt32(data, 40);
            if (lat != 0 || lon != 0)
            {
                node.LatitudeI = lat * 10;
                node.LongitudeI = lon * 10;
                node.HasPosition = true;
            }
            localNodeInfo = node;
            selfAdvertInfoSession = meshCoreRawSessionId;
            selfAdvertLocationPolicy = data[45];
            UpsertNode(node);
            localNode.Text = "Local contact: " + node.DisplayName;
            devLocalInfo.Text = "MESHCORE SELF\r\n" + node.DisplayName + "\r\n" + node.Id + "\r\n" + node.PositionText;
        }

        private void ParseMeshCoreDeviceInfo(byte[] data)
        {
            MeshCoreDeviceInfo info = MeshCoreProtocol.ParseDeviceInfo(data);
            if (info == null) return;
            routeDeviceInfo=info;routeFirmwareCode=info.FirmwareCode;
            meshCoreMaxChannels = info.MaxChannels > 0 ? info.MaxChannels : meshCoreMaxChannels;
            string build = CleanMeshCoreText(info.Build);
            string model = CleanMeshCoreText(info.Model);
            string version = CleanMeshCoreText(info.Version);
            string pathHashSize = info.PathHashMode >= 0 && info.PathHashMode <= 2
                ? (info.PathHashMode + 1).ToString() + "B" : "unknown";
            // Log only the decoded public fields. The full reply has the BLE PIN in it.
            AppendRawLog("MESHCORE device " + model + " " + version +
                " path_hash_mode=" + info.PathHashMode.ToString() + " path_hash_size=" + pathHashSize);
            devTelemetry.Text = "MESHCORE DEVICE\r\n" + model + "\r\n" + version + "\r\nBuild " + build +
                "\r\nFW " + info.FirmwareCode.ToString() + " contacts " + info.ContactSlots.ToString() +
                "\r\nChannels " + meshCoreMaxChannels.ToString() +
                (info.ClientRepeat >= 0 ? "\r\nRepeat " + info.ClientRepeat.ToString() : "") +
                "\r\nDefault path hash: " + pathHashSize;
            RequestMeshCoreChannels();
        }

        private void ParseMeshCoreStats(byte[] data)
        {
            MeshCoreStatsFrame stats = MeshCoreProtocol.ParseStats(data);
            if (stats == null) return;
            if (stats.Subtype == MeshCoreProtocol.StatsCore)
            {
                int millivolts = stats.BatteryMillivolts;
                UpdateMeshCoreBattery(millivolts);
                AppendRawLog("MESHCORE stats uptime " + stats.UptimeSeconds.ToString() + "s q" + stats.QueueLength.ToString() + " " + millivolts.ToString() + "mV");
            }
            else if (stats.Subtype == MeshCoreProtocol.StatsRadio)
            {
                AppendRawLog("MESHCORE radio rssi " + stats.LastRssi.ToString() + " snr " + stats.LastSnr.ToString("0.0"));
            }
        }

        private void RequestMeshCoreChannels()
        {
            if (meshCoreRequestedChannels) return;
            meshCoreRequestedChannels = true;
            int count = meshCoreMaxChannels;
            if (count <= 0) count = 8; // Conservative fallback for older DeviceInfo replies.
            if (count > MeshCoreChannelReadLimit) count = MeshCoreChannelReadLimit;
            int i;
            for (i = 0; i < count; i++)
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateGetChannel(i), "channel " + i.ToString(), 2500, null);
            AppendRawLog("MESHCORE channel scan " + count.ToString() + "/" + meshCoreMaxChannels.ToString());
        }

        private void ParseMeshCoreChannelInfo(byte[] data)
        {
            MeshCoreChannelDetails details = MeshCoreProtocol.ParseChannelInfo(data);
            if (details == null) return;
            if (details.Index < 0 || details.Index >= MeshCoreChannelReadLimit)
            {
                AppendRawLog("MESHCORE ignored channel info index " + details.Index.ToString());
                return;
            }
            string previousTag = GetMeshCoreChannelTag(details.Index);
            byte[] oldKey=meshCoreRepeatKeys[details.Index] as byte[];if(oldKey!=null)Array.Clear(oldKey,0,oldKey.Length);
            meshCoreRepeatKeys[details.Index]=details.Secret;
            ChannelInfo channel = new ChannelInfo();
            channel.Index = details.Index;
            channel.Name = CleanMeshCoreText(details.Name);
            channel.HasPskLength = true;
            channel.PskLength = details.SecretLength;
            channel.Role = channel.Name.Length == 0 && channel.PskLength == 0 ? 0 : (channel.Index == 0 ? 1 : 2);
            meshCoreLoadedChannels[channel.Index] = true;
            UpsertChannel(channel);
            if (channel.Index != MeshCoreProtocol.PublicChannelIndex && channel.Role != 0)
                AddMeshCoreHashtagValue(GetMeshCoreChannelTag(channel.Index));
            string resolvedTag = GetMeshCoreChannelTag(channel.Index);
            if (String.Compare(previousTag, resolvedTag, true) != 0)
            {
                int unread = GetLegacyMeshCoreChannelUnread(previousTag);
                SetMeshCoreChannelUnread(previousTag, 0);
                SetMeshCoreChannelUnread(resolvedTag, GetLegacyMeshCoreChannelUnread(resolvedTag) + unread);
            }
            // A queued message can arrive before the channel-info response.
            // Retain its numeric slot and resolve the display name when known.
            int i;
            for (i = 0; i < chatHistory.Count; i++)
            {
                ChatMessage stored = chatHistory[i] as ChatMessage;
                if (stored != null && stored.MeshCoreChannelIndex == channel.Index)
                    stored.ChannelTag = GetMeshCoreChannelTag(channel.Index);
            }
            RefreshMeshCoreChannelList();
            UpdateChatChannelInfo();
            LayoutChatTabs();
            meshCoreChannelsPanel.Invalidate();
            chatCanvas.Invalidate();
            AppendRawLog("MESHCORE channel " + channel.Index.ToString() + " " + Shorten(channel.Name, 16) + " " + channel.KeyText);
        }

        private void ParseMeshCoreMessage(byte[] data)
        {
            MeshCoreMessageFrame msg = MeshCoreProtocol.ParseMessage(data);
            if (msg == null)
            {
                meshCoreMessageParseErrors++;
                AppendRawLog("MESHCORE invalid message frame len=" + (data == null ? "0" : data.Length.ToString()));
                return;
            }
            if (msg.IsChannel)
            {
                if (msg.ChannelIndex < 0 || msg.ChannelIndex >= MeshCoreChannelReadLimit)
                {
                    meshCoreMessageParseErrors++;
                    AppendRawLog("MESHCORE ignored message channel index " + msg.ChannelIndex.ToString());
                    return;
                }
                if(!AcceptMeshCoreReceivedMessage(msg))return;
                string text = CleanMeshCoreText(msg.Text);
                if (text.Length == 0) text = "message payload " + data.Length.ToString() + " bytes";
                ChatMessage received = AddChatLine("MeshCore -> " + GetMeshCoreChannelDisplayName(msg.ChannelIndex) + ": " + text, 0, false, DateTime.Now, msg.ChannelIndex);
                int senderEnd = text.IndexOf(": ");
                if (senderEnd > 0 && senderEnd <= 32) received.SenderName = text.Substring(0, senderEnd);
                if (msg.Timestamp != 0) received.SenderTime = EpochToLocal(msg.Timestamp);
                received.Reception = RecordMeshCoreReception(msg);
                meshCoreParsedChannelMessages++;
                AppendRawLog("MESHCORE channel msg ch" + msg.ChannelIndex.ToString() + " " + GetMeshCoreChannelDisplayName(msg.ChannelIndex) + " " + MeshCoreProtocol.MessageRouteStatus(msg.PathLength));
                return;
            }

            if(!AcceptMeshCoreReceivedMessage(msg))return;
            string prefix = msg.PublicKeyPrefix;
            if(HandleRoomMessage(msg,FindMeshCoreContactByPrefix(prefix)))return;
            string directText = CleanMeshCoreText(msg.Text);
            if (directText.Length == 0) directText = "message payload " + data.Length.ToString() + " bytes";

            MeshCoreContactInfo contact = FindMeshCoreContactByPrefix(prefix);
            if (contact != null)
            {
                uint node = StableHash(contact.ContactId);
                HandleIncomingPrivate(node, contact.DisplayName);
                DateTime msgTime = DateTime.Now;
                ChatMessage received = AddChatLine(contact.DisplayName + " -> DM: " + directText, node, true, msgTime);
                received.SenderContactId = contact.ContactId;
                received.SenderName = contact.DisplayName;
                if (msg.Timestamp != 0) received.SenderTime = EpochToLocal(msg.Timestamp);
                received.Reception = RecordMeshCoreReception(msg);
                ListViewItem row = nodeItemsByNumber[node] as ListViewItem;
                NodeRecord record = row == null ? null : row.Tag as NodeRecord;
                if (record != null) record.LastMessageAt = msgTime;
                MarkMeshCoreContactMessage(contact, msgTime, activeChatTab != 1 || directChatNode != node || !chatPanel.Visible);
            }
            else
            {
                uint node = StableHash(prefix);
                string display = "MeshCore " + Shorten(prefix, 8);
                HandleIncomingPrivate(node, display);
                ChatMessage received = AddChatLine(display + " -> DM: " + directText, node, true, DateTime.Now);
                received.SenderKeyPrefix = prefix;
                if (msg.Timestamp != 0) received.SenderTime = EpochToLocal(msg.Timestamp);
                received.Reception = RecordMeshCoreReception(msg);
                meshCoreUnreadDirectCount++;
                overviewNodes.Text = GetOverviewCountText();
            }
            meshCoreParsedDirectMessages++;
            AppendRawLog("MESHCORE direct msg " + prefix + " " + MeshCoreProtocol.MessageRouteStatus(msg.PathLength));
        }

        private void ParseMeshCorePathUpdated(byte[] data)
        {
            if (data == null || data.Length < 7) return;
            string prefix = Hex(data, 1, Math.Min(32, data.Length - 1));
            MeshCoreContactInfo contact = FindMeshCoreContactByPrefix(prefix);
            if (contact != null)
            {
                contact.HardwareStatus = "path updated";
                contact.ImportedAt = DateTime.Now;
                UpsertMeshCoreContact(contact, false);
                FlushMeshCoreContactStoreIfDirty();
                AppendRawLog("MESHCORE path updated " + Shorten(contact.DisplayName, 16));
            }
            else
            {
                AppendRawLog("MESHCORE path updated " + Shorten(prefix, 12));
            }
        }

        private void ParseMeshCorePathDiscovery(byte[] data)
        {
            MeshCorePathDiscoveryInfo path = MeshCoreProtocol.ParsePathDiscovery(data);
            if (path == null) return;
            string prefix = path.PublicKeyPrefix;
            string summary = path.Summary;

            MeshCoreContactInfo contact = FindMeshCoreContactByPrefix(prefix);
            if (contact != null)
            {
                contact.PathLength = path.OutPathLength;
                contact.RouteStatus = MeshCoreProtocol.ContactRouteStatus(path.OutPathLength);
                contact.PathSummary = summary;
                contact.ImportedAt = DateTime.Now;
                contact.RawPayload = "type=" + MeshCoreProtocol.AdvertTypeName(contact.AdvertType) + "; route=" + contact.RouteStatus + "; path=" + contact.PathSummary + "; key=" + contact.ContactId;
                UpsertMeshCoreContact(contact, false);
                FlushMeshCoreContactStoreIfDirty();
                AddChatLine("SYSTEM -> MeshCore: path " + contact.DisplayName + " " + summary);
            }
            AppendRawLog("MESHCORE path discovery " + Shorten(prefix, 12) + " " + summary);
        }

        private void ParseMeshCoreTraceData(byte[] data)
        {
            MeshCoreTraceInfo trace = MeshCoreProtocol.ParseTraceData(data);
            if (trace == null) return;
            string text = trace.Summary;
            AddChatLine("SYSTEM -> MeshCore: " + text);
            AppendRawLog("MESHCORE trace " + Shorten(text, 30));
        }

        private MeshCoreContactInfo FindMeshCoreContactByPrefix(string prefixHex)
        {
            if (prefixHex == null || prefixHex.Length == 0) return null;
            prefixHex = prefixHex.ToLower();
            MeshCoreContactInfo match = null;
            int i;
            for (i = 0; i < meshCoreContactIds.Count; i++)
            {
                MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                if (contact == null || contact.ContactId == null) continue;
                string id = contact.ContactId.ToLower();
                if (id.StartsWith("mc:")) id = id.Substring(3);
                if (id.StartsWith(prefixHex))
                {
                    if (match != null) return null; // A truncated key must identify one contact.
                    match = contact;
                }
            }
            return match;
        }

        private void UpdateMeshCoreBattery(int millivolts)
        {
            if (localNodeInfo == null)
            {
                localNodeInfo = new NodeInfo();
                localNodeInfo.Number = StableHash("meshcore-local");
                localNodeInfo.Id = "meshcore-local";
                localNodeInfo.LongName = "MeshCore local";
                localNodeInfo.ShortName = "ME";
            }
            localNodeInfo.Voltage = millivolts / 1000.0f;
            localNodeInfo.HasVoltage = true;
            UpdateOverviewBattery(localNodeInfo);
        }

        private static string FormatHexPreview(byte[] buffer, int count)
        {
            if (buffer == null || count <= 0) return "";
            int limit = count < 8 ? count : 8;
            string text = "[";
            int i;
            for (i = 0; i < limit; i++)
            {
                if (i > 0) text += " ";
                text += buffer[i].ToString("X2");
            }
            if (count > limit) text += " ...";
            return text + "]";
        }

        private static int SignedByte(byte value)
        {
            return MeshCoreProtocol.SignedByte(value);
        }

        private static ushort ReadUInt16(byte[] data, int offset)
        {
            return MeshCoreProtocol.ReadUInt16(data, offset);
        }

        private static uint ReadUInt32(byte[] data, int offset)
        {
            return MeshCoreProtocol.ReadUInt32(data, offset);
        }

        private static int ReadInt32(byte[] data, int offset)
        {
            return MeshCoreProtocol.ReadInt32(data, offset);
        }

        private static string Hex(byte[] data, int offset, int count)
        {
            return MeshCoreProtocol.Hex(data, offset, count);
        }

        private static string ReadUtf8Z(byte[] data, int offset, int count)
        {
            return MeshCoreProtocol.ReadUtf8Z(data, offset, count);
        }

        private static string CleanMeshCoreText(string text)
        {
            if (text == null) return "";
            text = ReplaceKnownPictogramChars(text);
            string cleaned = "";
            int i;
            for (i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (ch < 32) continue;
                int code = (int)ch;
                if (code >= 0xD800 && code <= 0xDBFF)
                {
                    cleaned += " ";
                    if (i + 1 < text.Length)
                    {
                        int nextCode = (int)text[i + 1];
                        if (nextCode >= 0xDC00 && nextCode <= 0xDFFF) i++;
                    }
                    continue;
                }
                if (code >= 0xD800 && code <= 0xDFFF) { cleaned += " "; continue; }
                if (code > 255)
                {
                    char folded = FoldMeshCoreDisplayChar(ch);
                    if (folded != '\0') cleaned += folded;
                    else cleaned += " ";
                    continue;
                }
                cleaned += ch;
            }
            return NormalizeMeshCoreSpaces(cleaned).Trim();
        }

        private static string CleanMeshCoreDisplayName(string text, string fallback)
        {
            string cleaned = CleanMeshCoreText(text);
            cleaned = StripMeshCoreDisplayTokens(cleaned);
            cleaned = cleaned.Trim(new char[] { ' ', '\t', '.', '-', ':', ';', ',', '_' });
            cleaned = NormalizeMeshCoreSpaces(cleaned).Trim();
            if (IsWeakMeshCoreDisplayName(cleaned))
                return ShortContactId(fallback);
            return cleaned;
        }

        private static bool IsWeakMeshCoreDisplayName(string text)
        {
            if (text == null || text.Length == 0) return true;
            bool hasLetterOrDigit = false;
            int i;
            for (i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9'))
                    hasLetterOrDigit = true;
            }
            if (!hasLetterOrDigit) return true;
            if (text.Length <= 2 && (text.IndexOf('.') >= 0 || text.IndexOf('?') >= 0)) return true;
            return false;
        }

        private static string StripMeshCoreDisplayTokens(string text)
        {
            if (text == null) return "";
            text = text.Replace(":unknown:", " ");
            text = text.Replace(":online:", " ");
            text = text.Replace(":stale:", " ");
            text = text.Replace(":offline:", " ");
            text = text.Replace(":user:", " ");
            text = text.Replace(":radio:", " ");
            text = text.Replace(":room:", " ");
            text = text.Replace(":sensor:", " ");
            text = text.Replace(":star:", " ");
            return text;
        }

        private static string NormalizeMeshCoreSpaces(string text)
        {
            if (text == null) return "";
            string result = "";
            bool lastSpace = false;
            int i;
            for (i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                bool space = ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n';
                if (space)
                {
                    if (!lastSpace) result += " ";
                    lastSpace = true;
                }
                else
                {
                    result += ch;
                    lastSpace = false;
                }
            }
            return result;
        }

        private static char FoldMeshCoreDisplayChar(char ch)
        {
            switch (ch)
            {
                case '\u00C0': case '\u00C1': case '\u00C2': case '\u00C3': case '\u00C4': case '\u00C5': return 'A';
                case '\u00E0': case '\u00E1': case '\u00E2': case '\u00E3': case '\u00E4': case '\u00E5': return 'a';
                case '\u010C': return 'C';
                case '\u010D': return 'c';
                case '\u010E': return 'D';
                case '\u010F': return 'd';
                case '\u00C8': case '\u00C9': case '\u00CA': case '\u00CB': case '\u011A': return 'E';
                case '\u00E8': case '\u00E9': case '\u00EA': case '\u00EB': case '\u011B': return 'e';
                case '\u00CC': case '\u00CD': case '\u00CE': case '\u00CF': return 'I';
                case '\u00EC': case '\u00ED': case '\u00EE': case '\u00EF': return 'i';
                case '\u0147': return 'N';
                case '\u0148': return 'n';
                case '\u00D2': case '\u00D3': case '\u00D4': case '\u00D5': case '\u00D6': return 'O';
                case '\u00F2': case '\u00F3': case '\u00F4': case '\u00F5': case '\u00F6': return 'o';
                case '\u0158': return 'R';
                case '\u0159': return 'r';
                case '\u0160': return 'S';
                case '\u0161': return 's';
                case '\u0164': return 'T';
                case '\u0165': return 't';
                case '\u00D9': case '\u00DA': case '\u00DB': case '\u00DC': case '\u016E': return 'U';
                case '\u00F9': case '\u00FA': case '\u00FB': case '\u00FC': case '\u016F': return 'u';
                case '\u00DD': return 'Y';
                case '\u00FD': case '\u00FF': return 'y';
                case '\u017D': return 'Z';
                case '\u017E': return 'z';
                default: return '\0';
            }
        }

        private static string ReplaceKnownPictogramChars(string text)
        {
            if (text == null || text.Length == 0) return "";
            text = text.Replace("\u2B50", " :star:");
            text = text.Replace("\uD83D\uDC64", " :user:");
            text = text.Replace("\uD83D\uDCE1", " :radio:");
            text = text.Replace("\uD83D\uDDA5", " :room:");
            text = text.Replace("\uD83C\uDF21", " :sensor:");
            text = text.Replace("\uD83D\uDFE2", " :online:");
            text = text.Replace("\uD83D\uDFE1", " :stale:");
            text = text.Replace("\uD83D\uDD34", " :offline:");
            return text;
        }

        private static string ShortenPictogramText(string text, int max)
        {
            if (text == null) return "";
            string normalized = ReplaceKnownPictogramChars(text);
            if (normalized.Length <= max) return normalized;
            if (max <= 1) return normalized.Substring(0, max);
            return normalized.Substring(0, max - 1) + ".";
        }

        private static DateTime EpochToLocal(uint seconds)
        {
            if (seconds == 0) return DateTime.MinValue;
            try { return new DateTime(1970, 1, 1).AddSeconds(seconds).ToLocalTime(); }
            catch { return DateTime.MinValue; }
        }

        private void MeshCoreRawDisconnected(object sender, EventArgs e)
        {
            MeshCoreRawDisconnectInfo info = sender as MeshCoreRawDisconnectInfo;
            if (info != null && info.SessionId != meshCoreRawSessionId) return;
            string reason = info == null ? "stream ended" : info.Reason;
            StopMeshCoreRawSession(false);
            status.Text = "MeshCore bridge disconnected";
            AppendRawLog("MESHCORE raw session disconnected " + reason);
            if (!shuttingDown && activeProtocol == ProtocolMeshCore && !demoMode)
            {
                QueueMeshCoreBridgeReconnect("raw " + reason, 8);
            }
            UpdateOverviewStatus("Disconnected");
            UpdateChatChannelInfo();
        }

        private static string GetExecutableDirectory()
        {
            try
            {
                string path = System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase;
                if (path != null && path.StartsWith("file:\\"))
                    path = path.Substring(6);
                if (path != null && path.StartsWith("file://"))
                    path = path.Substring(7);
                if (path != null) path = path.Replace('/', '\\');
                if (path != null && path.Length > 0) return Path.GetDirectoryName(path);
            }
            catch { }
            return ".";
        }

        private string FindProxyScript(string exeDir)
        {
            string scriptName = activeProtocol == ProtocolMeshCore ? "meshcore_usb_tcp_proxy.py" : "meshtastic_usb_tcp_proxy.py";
            return FindToolScript(exeDir, scriptName);
        }

        private static string FindToolScript(string exeDir, string scriptName)
        {
            string toolsScript = Path.Combine("tools", scriptName);
            string[] starts = new string[]
            {
                exeDir,
                Directory.GetCurrentDirectory(),
                Path.GetFullPath(".")
            };

            int i;
            for (i = 0; i < starts.Length; i++)
            {
                string dir = starts[i];
                int depth;
                for (depth = 0; depth < 6 && dir != null && dir.Length > 0; depth++)
                {
                    string candidate = Path.Combine(dir, toolsScript);
                    if (File.Exists(candidate)) return candidate;
                    DirectoryInfo parent = null;
                    try { parent = new DirectoryInfo(dir).Parent; } catch { }
                    if (parent == null) break;
                    dir = parent.FullName;
                }
            }
            return Path.Combine(Path.Combine(exeDir == null || exeDir.Length == 0 ? "." : exeDir, "tools"), scriptName);
        }

        private static string FindPowerShellExecutable()
        {
            string systemRoot = "";
            try { systemRoot = ReadDesktopEnvironment("WINDIR"); } catch { }
            if (systemRoot != null && systemRoot.Length > 0)
            {
                string full = Path.Combine(systemRoot, "System32\\WindowsPowerShell\\v1.0\\powershell.exe");
                if (File.Exists(full)) return full;
            }
            return "powershell.exe";
        }

        private static string FindPythonExecutable()
        {
            string localRoot = "";
            try { localRoot = ReadDesktopEnvironment("LOCALAPPDATA"); } catch { }
            if (localRoot != null && localRoot.Length > 0)
            {
                string localWindowless = Path.Combine(localRoot, "Python\\pythoncore-3.14-64\\pythonw.exe");
                if (File.Exists(localWindowless)) return localWindowless;
                string local = Path.Combine(localRoot, "Python\\pythoncore-3.14-64\\python.exe");
                if (File.Exists(local)) return local;
            }
            return "python.exe";
        }

        private static string Quote(string text)
        {
            if (text == null) text = "";
            return "\"" + text.Replace("\"", "") + "\"";
        }
        private static string ReadDesktopEnvironment(string name)
        {
            // This helper is only useful for desktop proxy tools. CF does not
            // expose GetEnvironmentVariable, so do not link it directly.
            System.Reflection.MethodInfo method = typeof(Environment).GetMethod("GetEnvironmentVariable", new Type[] { typeof(string) });
            return method == null ? "" : method.Invoke(null, new object[] { name }) as string;
        }

        private void EditIpPortClick(object sender, EventArgs e)
        {
            Form form = new Form();
            form.Text = "IP / Port";
            form.Width = 230;
            form.Height = 170;
            form.MinimizeBox = false;

            Label ipLabel = new Label(); ipLabel.Left = 8; ipLabel.Top = 8; ipLabel.Width = 200; ipLabel.Text = "IP address:"; form.Controls.Add(ipLabel);
            string[] parts = host.Text.Trim().Split('.');
            TextBox ip1 = MakeSmallTextBox(form, 8, 28, parts.Length > 0 ? parts[0] : "192");
            TextBox ip2 = MakeSmallTextBox(form, 58, 28, parts.Length > 1 ? parts[1] : "168");
            TextBox ip3 = MakeSmallTextBox(form, 108, 28, parts.Length > 2 ? parts[2] : "1");
            TextBox ip4 = MakeSmallTextBox(form, 158, 28, parts.Length > 3 ? parts[3] : "100");

            Label portLabel = new Label(); portLabel.Left = 8; portLabel.Top = 62; portLabel.Width = 60; portLabel.Text = "Port:"; form.Controls.Add(portLabel);
            TextBox portEdit = new TextBox(); portEdit.Left = 70; portEdit.Top = 58; portEdit.Width = 70; portEdit.Text = portBox.Text; form.Controls.Add(portEdit);
            Button def = new Button(); def.Left = 146; def.Top = 56; def.Width = 62; def.Height = 28; def.Text = "4403"; form.Controls.Add(def);
            def.Click += delegate { portEdit.Text = "4403"; };

            Button ok = new Button(); ok.Left = 48; ok.Top = 104; ok.Width = 62; ok.Height = 30; ok.Text = "OK"; form.Controls.Add(ok);
            Button cancel = new Button(); cancel.Left = 118; cancel.Top = 104; cancel.Width = 70; cancel.Height = 30; cancel.Text = "Cancel"; form.Controls.Add(cancel);
            ok.Click += delegate
            {
                host.Text = NormalizeIpPart(ip1.Text) + "." + NormalizeIpPart(ip2.Text) + "." + NormalizeIpPart(ip3.Text) + "." + NormalizeIpPart(ip4.Text);
                portBox.Text = NormalizePort(portEdit.Text);
                form.DialogResult = DialogResult.OK;
                form.Close();
            };
            cancel.Click += delegate { form.DialogResult = DialogResult.Cancel; form.Close(); };
            ShowAlignedDialog(form);
            form.Dispose();
        }

        private void ScanIpPortClick(object sender, EventArgs e)
        {
            Form form = new Form();
            form.Text = "Scan mesh TCP";
            form.Width = 240;
            form.Height = 300;
            form.MinimizeBox = false;

            Label prefixLabel = new Label(); prefixLabel.Left = 6; prefixLabel.Top = 8; prefixLabel.Width = 70; prefixLabel.Text = "Subnet:"; form.Controls.Add(prefixLabel);
            TextBox prefix = new TextBox(); prefix.Left = 78; prefix.Top = 4; prefix.Width = 90; prefix.Text = GetHostPrefix(host.Text); form.Controls.Add(prefix);
            Label slash = new Label(); slash.Left = 172; slash.Top = 8; slash.Width = 50; slash.Text = ".1-254"; form.Controls.Add(slash);

            Label portsLabel = new Label(); portsLabel.Left = 6; portsLabel.Top = 38; portsLabel.Width = 70; portsLabel.Text = "Ports:"; form.Controls.Add(portsLabel);
            TextBox ports = new TextBox(); ports.Left = 78; ports.Top = 34; ports.Width = 142; ports.Text = UniquePortList(portBox.Text); form.Controls.Add(ports);

            Label scanStatus = new Label(); scanStatus.Left = 6; scanStatus.Top = 66; scanStatus.Width = 216; scanStatus.Height = 28; scanStatus.Text = "Ready. Default Meshtastic TCP is 4403."; form.Controls.Add(scanStatus);

            ListBox results = new ListBox(); results.Left = 6; results.Top = 98; results.Width = 216; results.Height = 110; form.Controls.Add(results);

            Button scan = new Button(); scan.Left = 6; scan.Top = 216; scan.Width = 66; scan.Height = 30; scan.Text = "Scan"; form.Controls.Add(scan);
            Button use = new Button(); use.Left = 80; use.Top = 216; use.Width = 66; use.Height = 30; use.Text = "Use"; form.Controls.Add(use);
            Button cancel = new Button(); cancel.Left = 154; cancel.Top = 216; cancel.Width = 66; cancel.Height = 30; cancel.Text = "Cancel"; form.Controls.Add(cancel);

            scan.Click += delegate
            {
                results.Items.Clear();
                string subnet = NormalizeSubnetPrefix(prefix.Text);
                if (subnet.Length == 0)
                {
                    MessageBox.Show("Subnet must look like 192.168.1", "MeshPDA-CE");
                    return;
                }
                int[] portValues = ParsePortList(ports.Text);
                if (portValues.Length == 0)
                {
                    MessageBox.Show("Enter at least one TCP port.", "MeshPDA-CE");
                    return;
                }
                scanStatus.Text = "Scanning " + subnet + ".x ...";
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    int found = ScanSubnet(subnet, portValues, results, scanStatus);
                    scanStatus.Text = found.ToString() + " device(s) found.";
                    if (found == 0) MessageBox.Show("No TCP service found. Check WiFi, subnet and port.", "MeshPDA-CE");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            };

            use.Click += delegate
            {
                ScanResultItem item = results.SelectedItem as ScanResultItem;
                if (item == null)
                {
                    MessageBox.Show("Select a result first.", "MeshPDA-CE");
                    return;
                }
                host.Text = item.Host;
                portBox.Text = item.Port.ToString();
                form.DialogResult = DialogResult.OK;
                form.Close();
            };
            cancel.Click += delegate { form.DialogResult = DialogResult.Cancel; form.Close(); };

            ShowAlignedDialog(form);
            form.Dispose();
        }

        private static string GetHostPrefix(string value)
        {
            try
            {
                string text = value == null ? "" : value.Trim();
                string[] parts = text.Split('.');
                if (parts.Length >= 3)
                    return NormalizeIpPart(parts[0]) + "." + NormalizeIpPart(parts[1]) + "." + NormalizeIpPart(parts[2]);
            }
            catch { }
            return "192.168.1";
        }

        private static string NormalizeSubnetPrefix(string value)
        {
            try
            {
                string[] parts = (value == null ? "" : value.Trim()).Split('.');
                if (parts.Length != 3) return "";
                return NormalizeIpPart(parts[0]) + "." + NormalizeIpPart(parts[1]) + "." + NormalizeIpPart(parts[2]);
            }
            catch { }
            return "";
        }

        private static string UniquePortList(string text)
        {
            int port = 4403;
            try { port = int.Parse((text == null ? "" : text.Trim())); } catch { port = 4403; }
            if (port < 1 || port > 65535) port = 4403;
            if (port == 4403) return "4403";
            return port.ToString() + ",4403";
        }

        private static int[] ParsePortList(string text)
        {
            ArrayList values = new ArrayList();
            string[] parts = (text == null ? "" : text).Split(',');
            int i;
            for (i = 0; i < parts.Length; i++)
            {
                int port;
                if (!TryParseInt32(parts[i], out port)) continue;
                if (port < 1 || port > 65535) continue;
                bool exists = false;
                int j;
                for (j = 0; j < values.Count; j++)
                    if ((int)values[j] == port) exists = true;
                if (!exists) values.Add(port);
            }
            int[] result = new int[values.Count];
            for (i = 0; i < values.Count; i++) result[i] = (int)values[i];
            return result;
        }

        private int ScanSubnet(string subnet, int[] ports, ListBox results, Label scanStatus)
        {
            int found = 0;
            int last;
            for (last = 1; last <= 254; last++)
            {
                string ip = subnet + "." + last.ToString();
                int p;
                for (p = 0; p < ports.Length; p++)
                {
                    if (TestTcpPort(ip, ports[p], 120))
                    {
                        results.Items.Add(new ScanResultItem(ip, ports[p]));
                        found++;
                    }
                }
                if ((last % 8) == 0)
                {
                    scanStatus.Text = "Scanning " + ip + "  found " + found.ToString();
                    Application.DoEvents();
                }
            }
            if (results.Items.Count == 1) results.SelectedIndex = 0;
            return found;
        }

        private static bool TestTcpPort(string ip, int port, int timeoutMs)
        {
            Socket socket = null;
            try
            {
                IPAddress address = IPAddress.Parse(ip);
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IAsyncResult result = socket.BeginConnect(new IPEndPoint(address, port), null, null);
                bool ok = result.AsyncWaitHandle.WaitOne(timeoutMs, false);
                if (!ok) return false;
                socket.EndConnect(result);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                try { if (socket != null) socket.Close(); } catch { }
            }
        }

        private TextBox MakeSmallTextBox(Form form, int left, int top, string value)
        {
            TextBox box = new TextBox();
            box.Left = left; box.Top = top; box.Width = 42; box.Text = NormalizeIpPart(value);
            form.Controls.Add(box);
            return box;
        }

        private static string NormalizeIpPart(string text)
        {
            int value = 0;
            try { value = int.Parse(text.Trim()); } catch { value = 0; }
            if (value < 0) value = 0;
            if (value > 255) value = 255;
            return value.ToString();
        }

        private static string NormalizePort(string text)
        {
            int value = 4403;
            try { value = int.Parse(text.Trim()); } catch { value = 4403; }
            if (value < 1) value = 4403;
            if (value > 65535) value = 65535;
            return value.ToString();
        }

        private void DisconnectClick(object sender, EventArgs e)
        {
            bridgeAutoReconnectWanted = false;
            int mode = GetConnectMode();
            if (activeProtocol == ProtocolMeshCore)
            {
                StopMeshCoreRawSession(true);
            }
            else
            {
                radio.Stop();
            }

            if (mode == 3 || mode == 6)
                DisconnectBridgeBleTarget(mode);
        }

        private void DisconnectBridgeBleTarget(int mode)
        {
            string response = "";
            try
            {
                response = SendBridgeCommandForMode(mode, BridgeCommandIp(), "PMB BLEDISCONNECT", 5000, true);
                if (response.IndexOf("PMB OK ble_disconnected") >= 0)
                {
                    AppendRawLog("BRIDGE BLE target disconnect confirmed");
                    return;
                }
            }
            catch (Exception ex)
            {
                response = SafeExceptionText(ex);
            }

            AppendRawLog("BRIDGE BLE target disconnect not confirmed " + Shorten(response.Replace("\r", " ").Replace("\n", " "), 100));
            MessageBox.Show("The PDA data session is closed, but the M5 did not confirm that its BLE connection to the node was closed. The node may remain connected.\r\n\r\n" + Shorten(response, 220), "MeshPDA-Bridge");
        }

        private void DemoClick(object sender, EventArgs e)
        {
            if (demoMode)
            {
                RestoreAfterDemo();
                return;
            }
            SaveStateBeforeDemo();
            LoadDemoNodes();
            demoMode = true;
        }

        private void LoadDemoNodes()
        {
            nodeItemsByNumber.Clear();
            nodes.Items.Clear();
            selectedNodeRecord = null;
            expandedNodeRecord = null;
            nodeListScrollOffset = 0;

            NodeInfo local = MakeDemoNode(0x12345678, "MeshPDA-CE Praha", "PM", 50.0755, 14.4378, 9.5f, 0, 87, 3.92f);
            NodeInfo roofNode;

            if (activeProtocol == ProtocolMeshCore)
            {
                local.LongName = "My Contact Praha";
                local.ShortName = "ME";
                UpsertNode(local);
                localNodeInfo = local;
                localNode.Text = "Local contact: " + GetEntityIdText(local) + "  (DEMO)";

                NodeInfo contact = MakeDemoNode(0xa1b2c3d4, "Alice Field", "CNT", 50.0870, 14.4200, 8.4f, 0, 92, 4.05f);
                NodeInfo repeater = MakeDemoNode(0xb2c3d4e5, "Ridge Repeater", "REP", 50.0610, 14.4650, 5.8f, 1, 63, 3.74f);
                NodeInfo room = MakeDemoNode(0xd4e5f607, "Village Room", "ROOM", 50.0930, 14.4460, 6.6f, 1, 100, 4.10f);
                roofNode = MakeDemoNode(0xc3d4e5f6, "WX Sensor", "SENS", 50.1010, 14.3900, 3.2f, 2, 41, 3.51f);
                UpsertNode(contact);
                UpsertNode(repeater);
                UpsertNode(room);
                UpsertNode(roofNode);
            }
            else
            {
                UpsertNode(local);
                localNodeInfo = local;
                localNode.Text = "Local node: " + local.NumberText + "  (DEMO)";

                NodeInfo baseNode = MakeDemoNode(0xa1b2c3d4, "Praha Base", "BASE", 50.0870, 14.4200, 8.4f, 1, 92, 4.05f);
                NodeInfo carNode = MakeDemoNode(0xb2c3d4e5, "Mobile Car", "CAR", 50.0610, 14.4650, 5.8f, 2, 63, 3.74f);
                roofNode = MakeDemoNode(0xc3d4e5f6, "Roof Sensor", "ROOF", 50.1010, 14.3900, 3.2f, 3, 41, 3.51f);
                UpsertNode(baseNode);
                UpsertNode(carNode);
                UpsertNode(roofNode);
            }

            TelemetryInfo telemetry = new TelemetryInfo();
            telemetry.Set("Temp", "24.6C");
            telemetry.Set("Humidity", "51%");
            telemetry.Set("Pressure", "1012hPa");
            telemetry.Set("Voltage", "3.92V");
            UpsertTelemetry(local.Number, telemetry, true, -61, true, 9.5f);

            TelemetryInfo roofTelemetry = new TelemetryInfo();
            roofTelemetry.Set("Radiation", "0.12uR/h");
            roofTelemetry.Set("Temp", "22.1C");
            roofTelemetry.Set("Battery", "41%");
            UpsertTelemetry(roofNode.Number, roofTelemetry, true, -88, true, 3.2f);

            overviewStatus.Text = "DEMO";
            overviewStatus.ForeColor = uiBlue;
            overviewStatus.BackColor = uiPanel;
            overviewStatusDot.Invalidate();
            overviewNodes.Text = GetOverviewCountText();
            UpdateOverviewBattery(local);
            mapCenterLat = 50.0755;
            mapCenterLon = 14.4378;
            if (activeProtocol == ProtocolMeshCore)
            {
                AddChatLine("DEMO: MeshCore contact demo loaded");
                AddChatLine("Alice Field -> Public: Ahoj z MeshCore demo");
            }
            else
            {
                AddChatLine("DEMO: node simulation loaded");
                AddChatLine("!a1b2c3d4 -> CH: Ahoj, test ping?");
            }
            MarkNodeViewDirty();
            ShowPanel(nodesPanel);
        }

        private void SaveStateBeforeDemo()
        {
            savedLocalNodeBeforeDemo = localNodeInfo;
            savedNodeItemsBeforeDemo = (Hashtable)nodeItemsByNumber.Clone();
            savedNodeRowsBeforeDemo.Clear();
            int i;
            for (i = 0; i < nodes.Items.Count; i++) savedNodeRowsBeforeDemo.Add(nodes.Items[i]);
        }

        private void RestoreAfterDemo()
        {
            nodeItemsByNumber.Clear();
            nodes.Items.Clear();
            if (savedNodeItemsBeforeDemo != null)
            {
                foreach (DictionaryEntry entry in savedNodeItemsBeforeDemo)
                    nodeItemsByNumber[entry.Key] = entry.Value;
            }
            int i;
            for (i = 0; i < savedNodeRowsBeforeDemo.Count; i++)
                nodes.Items.Add((ListViewItem)savedNodeRowsBeforeDemo[i]);
            localNodeInfo = savedLocalNodeBeforeDemo;
            selectedNodeRecord = null;
            expandedNodeRecord = null;
            nodeListScrollOffset = 0;
            demoMode = false;
            savedNodeRowsBeforeDemo.Clear();
            savedNodeItemsBeforeDemo = null;
            localNode.Text = localNodeInfo == null
                ? (activeProtocol == ProtocolMeshCore ? "Local contact: unknown" : "Local node: unknown")
                : (activeProtocol == ProtocolMeshCore ? "Local contact: " + GetEntityIdText(localNodeInfo) : "Local node: " + localNodeInfo.NumberText);
            overviewStatus.Text = "OFF";
            overviewStatus.ForeColor = uiRed;
            overviewStatusDot.Invalidate();
            overviewNodes.Text = GetOverviewCountText();
            if (localNodeInfo == null) UpdateOverviewBatteryUnknown();
            else UpdateOverviewBattery(localNodeInfo);
            AddChatLine("DEMO: off - restored normal view");
            UpdateDevLocalInfo();
            mapPanel.Invalidate();
            MarkNodeViewDirty();
            nodesCanvas.Invalidate();
            ShowPanel(devPanel);
        }

        private static NodeInfo MakeDemoNode(uint number, string longName, string shortName, double lat, double lon, float snr, uint hops, int battery, float voltage)
        {
            NodeInfo node = new NodeInfo();
            node.Number = number;
            node.Id = "!" + number.ToString("x8");
            node.LongName = longName;
            node.ShortName = shortName;
            node.LatitudeI = (int)(lat * 10000000.0);
            node.LongitudeI = (int)(lon * 10000000.0);
            node.HasPosition = true;
            node.Snr = snr;
            node.HasSnr = true;
            node.HopsAway = hops;
            node.HasHopsAway = true;
            node.BatteryLevel = battery;
            node.HasBatteryLevel = true;
            node.Voltage = voltage;
            node.HasVoltage = true;
            uint now = (uint)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            node.LastHeard = now;
            return node;
        }

        private void ChatSendClick(object sender, EventArgs e)
        {
            string text = chatInput.Text.Trim();
            if (text.Length == 0) return;
            try
            {
                if (activeProtocol == ProtocolMeshCore && !demoMode)
                {
                    if (SendMeshCoreChatText(text)) chatInput.Text = "";
                    return;
                }
                uint target = activeProtocol == ProtocolMeshtastic ? MeshtasticChatRoute.Target(activeChatTab, directChatNode) : (directChatNode == 0 ? 0xffffffff : directChatNode);
                int mtChannel = activeProtocol == ProtocolMeshtastic && activeChatTab == 0 ? RequireMeshtasticChatChannel() : 0;
                if (directChatNode != 0) EnsurePrivateRoom(directChatNode, GetNodeName(directChatNode));
                string prefix = directChatNode == 0 ? "ME -> " + GetActiveChatName() + ": " : "ME -> " + GetDirectChatDisplayName(directChatNode) + ": ";
                ChatMessage sent = AddOutgoingChatLine(prefix + text, directChatNode, directChatNode != 0, demoMode ? "OK" : "1/3");
                if (activeProtocol == ProtocolMeshtastic) sent.ChannelTag = MeshtasticChatRoute.Tag(mtChannel);
                if (!demoMode)
                {
                    bool ok = SendMeshtasticChat(sent, target, text);
                    if (!ok) return;
                }
                if (demoMode && directChatNode != 0) ShowDemoReply(directChatNode, GetPrivateRoomName(directChatNode));
                else if (demoMode) AddChatLine("DEMO: channel message not sent to radio");
                chatInput.Text = "";
            }
            catch (Exception ex)
            {
                AppendRawLog("TX failed " + ex.Message);
                AddChatLine("TX failed: " + ex.Message);
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void ChatChannelClick(object sender, EventArgs e)
        {
            directChatNode = 0;
            chatTarget.Text = "Target: Channel";
        }

        private void ChatMainTabClick(object sender, EventArgs e)
        {
            SetChatTab(0);
        }

        private void ChatPrivateTabClick(object sender, EventArgs e)
        {
            if (directChatNode == 0 && privateChatNodes.Count > 0)
                directChatNode = privateChatNodes.Contains(lastPrivateChatNode) ? lastPrivateChatNode : (uint)privateChatNodes[0];
            SetChatTab(1);
        }

        private void ChatAdminTabClick(object sender, EventArgs e)
        {
            SetChatTab(2);
            if(activeProtocol==ProtocolMeshCore&&selectedRoomId.Length==0)ShowRoomPicker();
        }

        private void ChatRoomPrevClick(object sender, EventArgs e)
        {
            MoveChatConversation(-1);
        }

        private void ChatRoomNextClick(object sender, EventArgs e)
        {
            MoveChatConversation(1);
        }

        private void ChatRoomCloseClick(object sender, EventArgs e)
        {
            if (activeChatTab == 1 && directChatNode != 0) ClosePrivateRoom(directChatNode);
        }

        private void SetChatTab(int tab)
        {
            CancelChatSenderHold();
            activeChatTab = tab;
            UpdateContactAddVisibility();
            chatRouteButton.Visible=activeProtocol==ProtocolMeshCore && (tab==0 || (tab==1 && directChatNode!=0));
            meshCoreContactAddButton.Text="Add to node";
            meshCoreContactAddButton.Enabled=!meshCoreContactAddBusy;
            chatSendButton.Enabled = activeProtocol == ProtocolMeshtastic ? (tab == 0 || (tab == 1 && directChatNode != 0)) : tab == 0 || (tab == 1 && directChatNode != 0) || (tab==2&&CanPostRoom());
            if (tab != 1)
            {
                directChatNode = 0;
            }
            if (tab == 1)
            {
                if (directChatNode != 0) lastPrivateChatNode = directChatNode;
                privateUnreadCount = 0;
                if (activeProtocol == ProtocolMeshCore && directChatNode != 0)
                    ClearMeshCoreUnreadForNode(directChatNode);
            }

            chatMainTab.BackColor = tab == 0 ? uiBlue : uiPanel;
            chatPrivateTab.BackColor = tab == 1 ? uiBlue : uiPanel;
            chatAdminTab.BackColor = tab == 2 ? uiBlue : uiPanel;
            chatMainTab.ForeColor = tab == 0 ? uiAccentText : uiMuted;
            chatPrivateTab.ForeColor = tab == 1 ? uiAccentText : uiMuted;
            chatAdminTab.ForeColor = tab == 2 ? uiAccentText : uiMuted;

            if (tab == 1)
            {
                chatTargetPanel.Visible = true;
                chatTargetPanel.Height = 24;
                UpdateDirectChatTargetText();
            }
            else
            {
                chatTarget.Text = "";
                chatTargetPanel.Height = 0;
                chatTargetPanel.Visible = false;
            }
            UpdatePrivateTabText();
            UpdateChatChannelInfo();
            LayoutChatTabs();
            overviewNodes.Text = GetOverviewCountText();
            LayoutChatInput();
            RefreshRoomUi();
            chatCanvas.Invalidate();
        }

        private void ApplyDefaultChatTab()
        {
            OptionItem item = defaultChatBox.SelectedItem as OptionItem;
            SetChatTab(item == null ? 0 : item.Value);
        }

        private void ChatSettingChanged(object sender, EventArgs e)
        {
            ApplyDefaultChatTab();
        }

        private void HandleIncomingPrivate(uint fromNode)
        {
            HandleIncomingPrivate(fromNode, GetNodeName(fromNode));
        }

        private void HandleIncomingPrivate(uint fromNode, string displayName)
        {
            EnsurePrivateRoom(fromNode, displayName);
            OptionItem mode = privateMessageModeBox.SelectedItem as OptionItem;
            bool autoOpen = mode != null && mode.Value == 1;
            if (autoOpen)
            {
                directChatNode = fromNode;
                SetChatTab(1);
                ShowPanel(chatPanel);
            }
            else
            {
                if (activeChatTab != 1 || directChatNode != fromNode || !chatPanel.Visible) privateUnreadCount++;
                UpdatePrivateTabText();
                UpdateChatChannelInfo();
            }
        }

        private void UpdatePrivateTabText()
        {
            string defaultText = activeProtocol == ProtocolMeshCore ? "Contacts" : "Private";
            if (privateUnreadEnabled.Checked && privateUnreadCount > 0 && activeChatTab != 1)
                chatPrivateTab.Text = (activeProtocol == ProtocolMeshCore ? "Cnt(" : "Priv(") + privateUnreadCount.ToString() + ")";
            else if (activeChatTab == 1 && directChatNode != 0)
                chatPrivateTab.Text = Shorten(GetPrivateRoomName(directChatNode), 8);
            else
                chatPrivateTab.Text = defaultText;
        }

        private string GetActiveChatName()
        {
            if (activeChatTab == 0) return activeProtocol == ProtocolMeshtastic ? MeshtasticChatChannelName() : chatMainTab.Text;
            if (activeChatTab == 1) return directChatNode == 0 ? (activeProtocol == ProtocolMeshCore ? "Contacts" : "Private") : GetPrivateRoomName(directChatNode);
            return chatAdminTab.Text;
        }

        private string GetDirectChatDisplayName(uint node)
        {
            if (node == 0) return GetActiveChatName();
            if (activeProtocol == ProtocolMeshCore) return GetPrivateRoomName(node);
            return "!" + node.ToString("x8");
        }

        private void UpdateDirectChatTargetText()
        {
            UpdateContactAddVisibility();
            if (directChatNode == 0)
            {
                chatTarget.Text = activeProtocol == ProtocolMeshCore ? "Contact: select contact in CONTACTS" : "Private: select node in NODE";
                return;
            }

            string name = GetPrivateRoomName(directChatNode);
            if (activeProtocol == ProtocolMeshCore)
                chatTarget.Text = "Contact: " + Shorten(name, Math.Max(8, (chatTarget.Width - 8) / 7));
            else
                chatTarget.Text = "Private: " + name + " !" + directChatNode.ToString("x8");
        }

        private void EnsurePrivateRoom(uint node, string name)
        {
            if (node == 0) return;
            if (!privateChatNodes.Contains(node)) privateChatNodes.Add(node);
            if (name == null || name.Length == 0) name = "!" + node.ToString("x8");
            privateChatNames[node] = name;
            UpdatePrivateTabText();
        }

        private string GetPrivateRoomName(uint node)
        {
            object value = privateChatNames[node];
            if (value != null) return value.ToString();
            return GetNodeName(node);
        }

        private string GetNodeName(uint node)
        {
            ListViewItem row = (ListViewItem)nodeItemsByNumber[node];
            if (row != null)
            {
                NodeRecord record = row.Tag as NodeRecord;
                if (record != null && record.Node != null) return record.Node.DisplayName;
                if (row.Text != null && row.Text.Length > 0) return row.Text;
            }
            return "!" + node.ToString("x8");
        }

        private void MovePrivateRoom(int delta)
        {
            if (privateChatNodes.Count == 0) return;
            int index = 0;
            int i;
            for (i = 0; i < privateChatNodes.Count; i++)
            {
                if ((uint)privateChatNodes[i] == directChatNode) { index = i; break; }
            }
            index += delta;
            if (index < 0) index = privateChatNodes.Count - 1;
            if (index >= privateChatNodes.Count) index = 0;
            directChatNode = (uint)privateChatNodes[index];
            SetChatTab(1);
        }

        private void ClosePrivateRoom(uint node)
        {
            int index = privateChatNodes.IndexOf(node);
            if (index >= 0) privateChatNodes.RemoveAt(index);
            privateChatNames.Remove(node);
            if (privateChatNodes.Count == 0) directChatNode = 0;
            else
            {
                if (index >= privateChatNodes.Count) index = privateChatNodes.Count - 1;
                if (index < 0) index = 0;
                directChatNode = (uint)privateChatNodes[index];
            }
            SetChatTab(1);
            chatViewStates.Remove(activeProtocol.ToString() + ":1:" + node.ToString("x8"));
        }

        private void UpdateChatChannelInfo()
        {
            UpdateRouteButton();
            ActivateChatViewState();
            if (activeProtocol == ProtocolMeshCore)
            {
                if(activeChatTab==2){RefreshRoomUi();return;}
                if (activeChatTab == 0)
                {
                    string tag = NormalizeMeshCoreHashtag(meshCorePublicHashtag);
                    ArrayList choices = GetChatChannelChoices();
                    int selected = GetActiveMeshCoreChatChannelIndex();
                    int position = -1;
                    for (int i = 0; i < choices.Count; i++)
                        if (((ChatChannelChoice)choices[i]).Index == selected) { position = i; break; }
                    int slot = GetActiveMeshCoreChatChannelIndex();
                    string name = slot >= 0 ? GetMeshCoreChannelDisplayName(slot) : (tag.Length == 0 ? "Public" : tag);
                    string suffix = position >= 0 ? "  " + (position + 1).ToString() + "/" + choices.Count.ToString() + " v" : "  v";
                    int chars = Math.Max(10, (chatChannelInfo.Width - suffix.Length * 7 - 12) / 7);
                    chatChannelInfo.Text = Shorten(name, chars) + suffix;
                }
                else
                {
                    chatChannelInfo.Text = "MeshCore - " + GetActiveChatName();
                }
                return;
            }
            string state = radio.Status == null ? "Disconnected" : radio.Status;
            string shortState = state.IndexOf("Connected") >= 0 ? "Connected" : (state.IndexOf("Connecting") >= 0 ? "Connecting" : "Disconnected");
            string region = "-";
            OptionItem item = regionBox.SelectedItem as OptionItem;
            if (item != null) region = item.Text;
            chatChannelInfo.Text = activeChatTab == 2 ? "Events / older unclassified history (read-only)" : shortState + " - " + GetActiveChatName() + (activeChatTab == 0 ? " v" : "");
        }

        private string GetChatViewStateKey()
        {
            string prefix = activeProtocol.ToString() + ":" + activeChatTab.ToString() + ":";
            if(activeProtocol==ProtocolMeshCore&&activeChatTab==2)return prefix+selectedRoomId;
            if (activeChatTab == 1) return prefix + directChatNode.ToString("x8");
            if (activeProtocol == ProtocolMeshCore && activeChatTab == 0)
            {
                string tag = MeshCoreChannelUnreadKey(meshCorePublicHashtag).ToLower();
                // An explicit slot makes duplicate names safe to choose and send to.
                if (meshCoreChatSlotIsAmbiguous && meshCoreChatChannelIndex >= 0)
                    tag += ":slot:" + meshCoreChatChannelIndex.ToString();
                return prefix + tag;
            }
            return prefix + GetActiveChatName();
        }

        private void SaveChatViewState()
        {
            if (displayedChatStateKey.Length == 0) return;
            // The selected channel may already be changed by the caller.
            // Save the old anchor without measuring it through the new filter.
            if (chatInput.Text.Length == 0 && chatScrollOffset == 0)
            {
                chatViewStates.Remove(displayedChatStateKey);
                return;
            }
            ChatViewState state = new ChatViewState();
            state.Draft = chatInput.Text;
            state.ScrollOffset = chatScrollOffset;
            state.ReadingPosition = chatReadingPosition;
            chatViewStates[displayedChatStateKey] = state;
        }

        private void ActivateChatViewState()
        {
            string key = GetChatViewStateKey();
            if (key != displayedChatStateKey)
            {
                SaveChatViewState();
                CancelChatPointer();
                HideTextKeyboard();
                if (chatInput.Focused && chatPanel.Visible) chatMainTab.Focus();
                displayedChatStateKey = key;
                ChatViewState state = chatViewStates[key] as ChatViewState;
                chatInput.Text = state == null ? "" : state.Draft;
                chatScrollOffset = state == null ? 0 : state.ScrollOffset;
                chatReadingPosition = state == null ? null : state.ReadingPosition;
            }
            if (activeProtocol == ProtocolMeshCore && activeChatTab == 0 && chatPanel.Visible)
                ClearActiveMeshCoreChannelUnread();
        }

        private ArrayList GetChatChannelChoices()
        {
            ArrayList choices = new ArrayList();
            for (int i = 0; i < MeshCoreChannelReadLimit; i++)
            {
                ChannelInfo channel = GetLoadedMeshCoreChannel(i);
                if (channel == null || channel.Role == 0) continue;
                ChatChannelChoice choice = new ChatChannelChoice();
                choice.Index = i;
                choice.Tag = GetMeshCoreChannelTag(i);
                choice.Name = GetMeshCoreChannelDisplayName(i);
                object unread = meshCoreChannelUnreadSlots[i];
                choice.Unread = (unread is int ? (int)unread : 0) + GetLegacyMeshCoreChannelUnread(choice.Tag);
                choices.Add(choice);
            }
            return choices;
        }

        private int GetActiveMeshCoreChatChannelIndex()
        {
            ChannelInfo pinned = GetLoadedMeshCoreChannel(meshCoreChatChannelIndex);
            if (pinned != null && pinned.Role != 0 && String.Compare(GetMeshCoreChannelTag(pinned.Index),
                NormalizeMeshCoreHashtag(meshCorePublicHashtag), true) == 0) return pinned.Index;
            return FindMeshCoreChannelIndex(meshCorePublicHashtag);
        }

        private void OpenMeshCoreChannelSlot(int slot)
        {
            ChannelInfo channel = GetLoadedMeshCoreChannel(slot);
            if (channel == null || channel.Role == 0) return;
            OpenMeshCoreChannel(GetMeshCoreChannelTag(slot), slot);
        }

        private void MoveChatConversation(int delta)
        {
            if(activeProtocol==ProtocolMeshCore&&activeChatTab==2){MoveRoom(delta);return;}
            if (activeChatTab == 1) { MovePrivateRoom(delta); return; }
            if (activeProtocol != ProtocolMeshCore || activeChatTab != 0) return;
            ArrayList choices = GetChatChannelChoices();
            if (choices.Count == 0) return;
            int current = GetActiveMeshCoreChatChannelIndex();
            int position = -1;
            for (int i = 0; i < choices.Count; i++)
                if (((ChatChannelChoice)choices[i]).Index == current) { position = i; break; }
            int next = position < 0 ? (delta < 0 ? choices.Count - 1 : 0) :
                (position + delta + choices.Count) % choices.Count;
            OpenMeshCoreChannelSlot(((ChatChannelChoice)choices[next]).Index);
        }

        private void ChatChannelPickerClick(object sender, EventArgs e)
        {
            if(activeProtocol==ProtocolMeshCore&&activeChatTab==2){ShowRoomPicker();return;}
            if (activeProtocol == ProtocolMeshtastic && activeChatTab == 0) { PickMeshtasticChatChannel(); return; }
            if (activeProtocol != ProtocolMeshCore || activeChatTab != 0) return;
            HideTextKeyboard();
            ArrayList choices = GetChatChannelChoices();
            if (choices.Count == 0)
            {
                MessageBox.Show("No configured channels have been read from the node yet. Connect and wait for channel sync.", "Channels");
                return;
            }
            using (Form picker = new Form())
            {
                picker.Text = "Channels";
                picker.Width = Math.Min(ClientSize.Width, 420);
                picker.Height = Math.Min(ClientSize.Height, smallDisplayProfile ? 300 : 460);
                picker.BackColor = uiBg;
                Label info = new Label();
                info.Text = "Node channels - (unread messages)";
                info.ForeColor = uiText;
                info.Font = uiFont;
                ListBox list = new ListBox();
                list.Font = uiFont;
                list.BackColor = uiInputBg;
                list.ForeColor = uiInputText;
                int selected = GetActiveMeshCoreChatChannelIndex();
                for (int i = 0; i < choices.Count; i++)
                {
                    ChatChannelChoice choice = (ChatChannelChoice)choices[i];
                    list.Items.Add(choice);
                    if (choice.Index == selected) list.SelectedIndex = i;
                }
                if (list.SelectedIndex < 0) list.SelectedIndex = 0;
                Button open = new Button();
                open.Text = "Open";
                open.Font = uiFontBold;
                open.BackColor = uiPanel;
                open.ForeColor = uiText;
                Button cancel = new Button();
                cancel.Text = "Cancel";
                cancel.Font = uiFontBold;
                cancel.BackColor = uiPanel;
                cancel.ForeColor = uiText;
                picker.Controls.Add(info);
                picker.Controls.Add(list);
                picker.Controls.Add(open);
                picker.Controls.Add(cancel);
                EventHandler layout = delegate
                {
                    int w = picker.ClientSize.Width;
                    int h = picker.ClientSize.Height;
                    int bottom = smallDisplayProfile ? 32 : 42;
                    info.Bounds = new Rectangle(4, 2, Math.Max(1, w - 8), 24);
                    list.Bounds = new Rectangle(4, 28, Math.Max(1, w - 8), Math.Max(20, h - bottom - 36));
                    open.Bounds = new Rectangle(4, h - bottom - 4, Math.Max(1, (w - 12) / 2), bottom);
                    cancel.Bounds = new Rectangle(open.Right + 4, open.Top, open.Width, bottom);
                };
                picker.Resize += layout;
                layout(picker, EventArgs.Empty);
                open.Click += delegate { picker.DialogResult = DialogResult.OK; picker.Close(); };
                cancel.Click += delegate { picker.DialogResult = DialogResult.Cancel; picker.Close(); };
                list.KeyDown += delegate(object source, KeyEventArgs key)
                {
                    if (key.KeyCode == Keys.Return)
                    { picker.DialogResult = DialogResult.OK; picker.Close(); key.Handled = true; }
                    else if (key.KeyCode == Keys.Escape)
                    { picker.DialogResult = DialogResult.Cancel; picker.Close(); key.Handled = true; }
                };
                if (picker.ShowDialog() == DialogResult.OK)
                {
                    ChatChannelChoice choice = list.SelectedItem as ChatChannelChoice;
                    if (choice != null) OpenMeshCoreChannelSlot(choice.Index);
                }
            }
        }

        private void ApplyChannelToChatTabs(ChannelInfo channel)
        {
            if (activeProtocol == ProtocolMeshCore) return;
            if (channel == null) return;
            chatMainTab.Text = "Channels";
            chatAdminTab.Text = "Events";
            ChannelInfo current = channelInfosByIndex[meshtasticChatChannelIndex] as ChannelInfo;
            if ((current == null || current.IsCached || current.Role == 0) && channel.Role == 1 && !channel.IsCached)
                meshtasticChatChannelIndex = channel.Index;
            SetChatTab(activeChatTab);
        }

        private void EnsureChannelRows()
        {
            int i;
            for (i = 0; i < 8; i++)
            {
                if (channelInfosByIndex[i] == null)
                {
                    ChannelInfo channel = new ChannelInfo();
                    channel.Index = i;
                    channel.Role = 0;
                    channelInfosByIndex[i] = channel;
                    AddOrUpdateChannelRow(channel);
                }
            }
        }

        private void UpsertChannel(ChannelInfo channel)
        {
            if (channel == null) return;
            if (channel.Index < 0 || channel.Index > 7) return;
            channelInfosByIndex[channel.Index] = channel;
            if (channel.Role == 1 && channel.HasPositionPrecision && channel.PositionPrecision>0)
            {
                bool loading=appPreferencesLoading;appPreferencesLoading=true;
                SelectOption(positionPrecisionBox, channel.PositionPrecision);
                appPreferencesLoading=loading;
            }
            RefreshMeshtasticPositionPrivacy();
            AddOrUpdateChannelRow(channel);
            ApplyChannelToChatTabs(channel);
            RefreshSelectedChannelDetails();
            UpdateMeshtasticChannelActions();
        }

        private void AddOrUpdateChannelRow(ChannelInfo channel)
        {
            ListViewItem row = FindChannelRow(channel.Index);
            string name = GetChannelListName(channel);
            if (row == null)
            {
                row = new ListViewItem(channel.Index.ToString());
                row.SubItems.Add(name);
                row.SubItems.Add(channel.RoleText);
                row.SubItems.Add(channel.KeyText);
                row.Tag = channel;
                channelList.Items.Add(row);
            }
            else
            {
                row.Text = channel.Index.ToString();
                row.SubItems[1].Text = name;
                row.SubItems[2].Text = channel.RoleText;
                row.SubItems[3].Text = channel.KeyText;
                row.Tag = channel;
            }
        }

        private string GetChannelListName(ChannelInfo channel)
        {
            if (channel == null) return "- empty slot -";
            if (channel.Name != null && channel.Name.Length > 0) return channel.Name;
            if (channel.Index == 0 && channel.Role == 1) return "Public / Primary";
            return "- empty slot -";
        }

        private ListViewItem FindChannelRow(int index)
        {
            int i;
            for (i = 0; i < channelList.Items.Count; i++)
            {
                ChannelInfo channel = channelList.Items[i].Tag as ChannelInfo;
                if (channel != null && channel.Index == index) return channelList.Items[i];
            }
            return null;
        }

        private void ChannelSelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSelectedChannelDetails();
            UpdateMeshtasticChannelActions();
        }

        private void UpdateChannelPanelMode()
        {
            bool meshCore = activeProtocol == ProtocolMeshCore;
            meshCoreChannelsPanel.Visible = meshCore;
            channelList.Visible = !meshCore;
            channelDetails.Visible = !meshCore;
            if (meshCore) meshCoreChannelsPanel.BringToFront();
            UpdateMeshtasticChannelActions();
        }

        private void EnsureDefaultMeshCoreHashtags()
        {
            int i;
            for (i = 0; i < meshCoreHashtagCatalog.Length; i++)
                AddMeshCoreHashtagValue(meshCoreHashtagCatalog[i]);
        }

        private bool AddMeshCoreHashtagValue(string value)
        {
            string tag = NormalizeMeshCoreHashtag(value);
            if (tag.Length == 0) return false;
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
            {
                if (String.Compare(meshCoreHashtags[i].ToString(), tag, true) == 0) return false;
            }
            meshCoreHashtags.Add(tag);
            return true;
        }

        private void RefreshMeshCoreChannelList()
        {
            if (meshCoreChannelList == null) return;
            meshCoreChannelList.Items.Clear();
            int selected = -1;
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
            {
                string tag = meshCoreHashtags[i].ToString();
                meshCoreChannelList.Items.Add(tag);
                if (String.Compare(tag, meshCorePublicHashtag, true) == 0) selected = i;
            }
            if (selected >= 0) meshCoreChannelList.SelectedIndex = selected;
            else if (meshCoreChannelList.Items.Count > 0) meshCoreChannelList.SelectedIndex = 0;
            RefreshMeshCoreChannelDetails();
        }

        private void MeshCoreChannelSelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshMeshCoreChannelDetails();
        }

        private void RefreshMeshCoreChannelDetails()
        {
            string selected = SelectedMeshCoreHashtag();
            if (selected.Length == 0)
            {
                meshCoreChannelDetails.Text = "Public\r\n\r\nMessages are sent to and received from Public on your node. Select another channel to open its chat.";
                return;
            }
            string active = String.Compare(selected, meshCorePublicHashtag, true) == 0 ? "ACTIVE" : "tap Use to activate";
            int channelIndex = FindMeshCoreChannelIndex(selected);
            meshCoreChannelDetails.Text = selected + "  " + active + (channelIndex < 0
                ? "\r\n\r\nThis saved shortcut is not configured on the connected node. Use Add to configure it on this node before sending."
                : "\r\n\r\nMessages use this channel on your node. Message text is kept as typed.");
            meshCoreChannelsPanel.Invalidate();
        }

        private string SelectedMeshCoreHashtag()
        {
            if (selectedMeshCoreChannel == null || selectedMeshCoreChannel.Length == 0) return "";
            if (!meshCoreChannelList.Visible) return selectedMeshCoreChannel;
            if (meshCoreChannelList.SelectedItem == null) return "";
            return meshCoreChannelList.SelectedItem.ToString();
        }

        private void MeshCoreChannelAddClick(object sender, EventArgs e)
        {
            AddNodeChannel();
        }

        private void MeshCoreChannelUseClick(object sender, EventArgs e)
        {
            string tag = SelectedMeshCoreHashtag();
            OpenMeshCoreChannel(tag);
        }

        private void MeshCoreChannelDeleteClick(object sender, EventArgs e)
        {
            string tag = SelectedMeshCoreHashtag();
            if (tag.Length == 0)
            {
                MessageBox.Show("Public cannot be deleted.", "MeshPDA-CE");
                return;
            }
            if (meshCoreHashtags.Count <= 1)
            {
                MessageBox.Show("Keep at least one hashtag channel.", "MeshPDA-CE");
                return;
            }
            int index = -1;
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
            {
                if (String.Compare(meshCoreHashtags[i].ToString(), tag, true) == 0) { index = i; break; }
            }
            if (index >= 0) meshCoreHashtags.RemoveAt(index);
            if (String.Compare(meshCorePublicHashtag, tag, true) == 0)
            {
                meshCorePublicHashtag = "";
                meshCoreChatChannelIndex = -1;
                meshCoreChatSlotIsAmbiguous = false;
            }
            selectedMeshCoreChannel = meshCorePublicHashtag;
            SaveMeshCoreHashtags();
            RefreshMeshCoreChannelList();
            UpdateChatChannelInfo();
            LayoutChatInput();
            meshCoreChannelsPanel.Invalidate();
        }

        private void MeshCoreChannelsPanelPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = meshCoreChannelsPanel.ClientRectangle;
            g.Clear(uiBg);

            DrawMeshCoreChannelRow(g, "Public", "", 0, "public room");
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
            {
                string tag = meshCoreHashtags[i].ToString();
                DrawMeshCoreChannelRow(g, tag, tag, i + 1, "node channel");
            }
            DrawMeshCoreChannelScrollBar(g, rect);
        }

        private void DrawMeshCoreChannelRow(Graphics g, string label, string tag, int index, string subtitle)
        {
            Rectangle tile = MeshCoreChannelRowRect(index);
            if (tile.Bottom < MeshCoreChannelListTop || tile.Top > meshCoreChannelsPanel.Height) return;
            bool selected = String.Compare(NormalizeMeshCoreHashtag(tag), NormalizeMeshCoreHashtag(selectedMeshCoreChannel), true) == 0;
            bool active = String.Compare(NormalizeMeshCoreHashtag(tag), NormalizeMeshCoreHashtag(meshCorePublicHashtag), true) == 0;
            Color fill = active ? uiBlue : (selected ? uiSoftSelected : uiPanel);
            DrawSoftBubble(g, tile.Left, tile.Top, tile.Width, tile.Height, fill);
            Brush mainBrush = active ? new SolidBrush(uiAccentText) : new SolidBrush(uiText);
            Brush subBrush = active ? new SolidBrush(uiAccentText) : new SolidBrush(uiMuted);
            string display = label.Length == 0 ? "Public" : label;
            // Private channel names are displayed without adding #.
            g.DrawString(Shorten(display, smallDisplayProfile ? 18 : 28), uiFontBold, mainBrush, tile.Left + 8, tile.Top + 5);
            string hint = FindMeshCoreChannelIndex(tag) < 0 ? "not on node" : (active ? "ACTIVE" : (selected ? "selected" : subtitle));
            string subLine = hint;
            if (tag.Length > 0) subLine = hint + " - " + Shorten(tag, smallDisplayProfile ? 18 : 28);
            g.DrawString(Shorten(subLine, smallDisplayProfile ? 28 : 44), uiFont, subBrush, tile.Left + 8, tile.Top + 24);
            int unread = GetMeshCoreChannelUnread(tag);
            if (unread > 0)
            {
                string badge = unread > 99 ? "99+" : unread.ToString();
                int badgeWidth = Math.Max(22, MeasureTextWidth(g, badge, uiFontBold) + 8);
                int badgeHeight = Math.Max(22, (int)Math.Ceiling(g.MeasureString(badge, uiFontBold).Height) + 4);
                int bx = tile.Right - 26 - badgeWidth;
                int by = tile.Top + 9;
                using (Brush badgeFill = new SolidBrush(Color.FromArgb(230, 80, 60))) g.FillEllipse(badgeFill, bx, by, badgeWidth, badgeHeight);
                DrawCenteredCellText(g, badge, uiFontBold, Color.White, new Rectangle(bx, by, badgeWidth, badgeHeight));
            }
            DrawChevron(g, tile.Right - 20, tile.Top + tile.Height / 2 - 5, false, active ? uiAccentText : uiText);
        }

        private Rectangle MeshCoreChannelRowRect(int index)
        {
            int width = Math.Max(120, meshCoreChannelsPanel.Width - 26);
            int top = MeshCoreChannelListTop + index * MeshCoreChannelRowHeight - meshCoreChannelScrollOffset;
            return new Rectangle(8, top, width, MeshCoreChannelRowHeight - 4);
        }

        private int GetMeshCoreChannelCount()
        {
            return meshCoreHashtags.Count + 1;
        }

        private int GetMeshCoreChannelContentHeight()
        {
            return MeshCoreChannelListTop + GetMeshCoreChannelCount() * MeshCoreChannelRowHeight + 8;
        }

        private int GetMeshCoreChannelMaxScroll()
        {
            int max = GetMeshCoreChannelContentHeight() - meshCoreChannelsPanel.Height;
            return max < 0 ? 0 : max;
        }

        private void ScrollMeshCoreChannelsBy(int delta)
        {
            meshCoreChannelScrollOffset += delta;
            int max = GetMeshCoreChannelMaxScroll();
            if (meshCoreChannelScrollOffset < 0) meshCoreChannelScrollOffset = 0;
            if (meshCoreChannelScrollOffset > max) meshCoreChannelScrollOffset = max;
            meshCoreChannelsPanel.Invalidate();
        }

        private void DrawMeshCoreChannelScrollBar(Graphics g, Rectangle rect)
        {
            int contentHeight = GetMeshCoreChannelContentHeight();
            if (contentHeight <= rect.Height) return;
            int barX = rect.Width - 12;
            int trackTop = MeshCoreChannelListTop;
            int trackHeight = rect.Height - trackTop - 4;
            if (trackHeight < 20) return;
            g.DrawRectangle(new Pen(uiBorder), barX, trackTop, 9, trackHeight);
            int thumbHeight = (rect.Height * trackHeight) / contentHeight;
            if (thumbHeight < 20) thumbHeight = 20;
            if (thumbHeight > trackHeight) thumbHeight = trackHeight;
            int maxScroll = GetMeshCoreChannelMaxScroll();
            int thumbTop = trackTop;
            if (maxScroll > 0) thumbTop += (meshCoreChannelScrollOffset * (trackHeight - thumbHeight)) / maxScroll;
            g.FillRectangle(new SolidBrush(uiBlue), barX + 1, thumbTop + 1, 8, thumbHeight - 2);
        }

        private void MeshCoreChannelsPanelMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y < MeshCoreChannelListTop) return;
            if (e.X >= meshCoreChannelsPanel.Width - 24 && e.Y >= MeshCoreChannelListTop)
            {
                if (e.Y < meshCoreChannelsPanel.Height / 2) ScrollMeshCoreChannelsBy(-MeshCoreChannelRowHeight * 2);
                else ScrollMeshCoreChannelsBy(MeshCoreChannelRowHeight * 2);
                return;
            }
            Rectangle publicTile = MeshCoreChannelRowRect(0);
            if (publicTile.Contains(e.X, e.Y))
            {
                OpenMeshCoreChannel("");
                return;
            }
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
            {
                Rectangle tile = MeshCoreChannelRowRect(i + 1);
                if (tile.Contains(e.X, e.Y))
                {
                    string tag = meshCoreHashtags[i].ToString();
                    OpenMeshCoreChannel(tag);
                    return;
                }
            }
        }

        private void OpenMeshCoreChannel(string tag)
        {
            OpenMeshCoreChannel(tag, -1);
        }

        private void OpenMeshCoreChannel(string tag, int slot)
        {
            tag = NormalizeMeshCoreHashtag(tag);
            if (slot <= MeshCoreProtocol.PublicChannelIndex && tag == "#public") tag = "";
            if (tag.Length > 0) AddMeshCoreHashtagValue(tag);
            meshCoreChatChannelIndex = slot;
            meshCoreChatSlotIsAmbiguous = slot >= 0 && FindMeshCoreChannelIndex(tag) != slot;
            selectedMeshCoreChannel = tag;
            meshCorePublicHashtag = tag;
            ClearActiveMeshCoreChannelUnread();
            SaveMeshCoreHashtags();
            RefreshMeshCoreChannelList();
            SetChatTab(0);
            UpdateChatChannelInfo();
            LayoutChatInput();
            meshCoreChannelsPanel.Invalidate();
            chatCanvas.Invalidate();
            ShowPanel(chatPanel);
        }

        private int GetMeshCoreChannelUnread(string tag)
        {
            int count = GetLegacyMeshCoreChannelUnread(tag);
            for (int i = 0; i < MeshCoreChannelReadLimit; i++)
            {
                if (String.Compare(GetMeshCoreChannelTag(i), NormalizeMeshCoreHashtag(tag), true) != 0) continue;
                object value = meshCoreChannelUnreadSlots[i];
                if (value is int) count += (int)value;
            }
            return count;
        }

        private int GetLegacyMeshCoreChannelUnread(string tag)
        {
            object value = meshCoreChannelUnread[MeshCoreChannelUnreadKey(tag)];
            if (value is int) return (int)value;
            return 0;
        }

        private void SetMeshCoreChannelUnread(string tag, int value)
        {
            string key = MeshCoreChannelUnreadKey(tag);
            if (value <= 0) meshCoreChannelUnread.Remove(key);
            else meshCoreChannelUnread[key] = value;
            UpdateMeshCoreChannelUnreadTotal();
        }

        private void ClearActiveMeshCoreChannelUnread()
        {
            meshCoreChannelUnread.Remove(MeshCoreChannelUnreadKey(meshCorePublicHashtag));
            meshCoreChannelUnreadSlots.Remove(GetActiveMeshCoreChatChannelIndex());
            UpdateMeshCoreChannelUnreadTotal();
            meshCoreChannelsPanel.Invalidate();
        }

        private void UpdateMeshCoreChannelUnreadTotal()
        {
            meshCoreUnreadPublicCount = 0;
            foreach (DictionaryEntry entry in meshCoreChannelUnread)
                if (entry.Value is int) meshCoreUnreadPublicCount += (int)entry.Value;
            foreach (DictionaryEntry entry in meshCoreChannelUnreadSlots)
                if (entry.Value is int) meshCoreUnreadPublicCount += (int)entry.Value;
            overviewNodes.Text = GetOverviewCountText();
        }

        private void IncrementMeshCoreChannelUnread(string tag, int slot)
        {
            tag = NormalizeMeshCoreHashtag(tag);
            bool active = slot >= 0 ? slot == GetActiveMeshCoreChatChannelIndex() :
                String.Compare(tag, meshCorePublicHashtag, true) == 0;
            if (active && activeChatTab == 0 && chatPanel.Visible) return;
            if (slot >= 0)
            {
                object value = meshCoreChannelUnreadSlots[slot];
                meshCoreChannelUnreadSlots[slot] = (value is int ? (int)value : 0) + 1;
                UpdateMeshCoreChannelUnreadTotal();
            }
            else SetMeshCoreChannelUnread(tag, GetLegacyMeshCoreChannelUnread(tag) + 1);
            meshCoreChannelsPanel.Invalidate();
        }

        private string MeshCoreChannelUnreadKey(string tag)
        {
            tag = NormalizeMeshCoreHashtag(tag);
            return tag.Length == 0 || tag == "#public" ? "__public__" : tag;
        }

        private void SaveMeshCoreHashtags()
        {
            try
            {
                string file = Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-hashtags.txt");
                StreamWriter writer = new StreamWriter(file, false, System.Text.Encoding.UTF8);
                try
                {
                    writer.WriteLine("active\t" + meshCorePublicHashtag);
                    int i;
                    for (i = 0; i < meshCoreHashtags.Count; i++)
                        writer.WriteLine(meshCoreHashtags[i].ToString());
                }
                finally { writer.Close(); }
            }
            catch { }
        }

        private void LoadMeshCoreHashtags()
        {
            try
            {
                string file = Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-hashtags.txt");
                if (!File.Exists(file))
                {
                    string legacy = Path.Combine(GetBaseDataFolder(), "meshcore-hashtags.txt");
                    if (File.Exists(legacy)) file = legacy;
                }
                if (!File.Exists(file)) return;
                StreamReader reader = new StreamReader(file, System.Text.Encoding.UTF8);
                try
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.StartsWith("active\t"))
                        {
                            meshCorePublicHashtag = NormalizeMeshCoreHashtag(line.Substring(7));
                            selectedMeshCoreChannel = meshCorePublicHashtag;
                        }
                        else
                        {
                            AddMeshCoreHashtagValue(line);
                        }
                    }
                }
                finally { reader.Close(); }
            }
            catch { }
        }

        private void RefreshSelectedChannelDetails()
        {
            if (channelList.SelectedIndices.Count == 0)
            {
                channelDetails.Text = "Select a channel.";
                return;
            }
            ChannelInfo channel = channelList.Items[channelList.SelectedIndices[0]].Tag as ChannelInfo;
            if (channel == null)
            {
                channelDetails.Text = "No channel data.";
                return;
            }
            channelDetails.Text = BuildChannelDetailText(channel);
        }

        private string BuildChannelDetailText(ChannelInfo channel)
        {
            string name = GetChannelListName(channel);
            string text = "Slot " + channel.Index.ToString() + "  " + name + "\r\n";
            text += "Role: " + channel.RoleText + "  Key: " + channel.KeyText + "\r\n";
            if (channel.Index == 0 && channel.Role == 1 && (channel.Name == null || channel.Name.Length == 0))
                text += "Display label only: slot 0 is primary and has no custom name. LoRa preset is configured separately.\r\n";
            text += "Uplink: " + BoolText(channel.HasUplinkEnabled, channel.UplinkEnabled) + "  Downlink: " + BoolText(channel.HasDownlinkEnabled, channel.DownlinkEnabled) + "\r\n";
            text += "Muted: " + BoolText(channel.HasMuted, channel.Muted) + "  Pos precision: " + (channel.HasPositionPrecision ? channel.PositionPrecision.ToString() : "-") + "\r\n";

            ChannelStats stats = channelStatsByIndex[channel.Index] as ChannelStats;
            if (stats == null || stats.RxPackets == 0)
            {
                text += "Stats: no packets yet.";
                return text;
            }
            text += "RX: " + stats.RxPackets.ToString() + "  Msg: " + stats.Messages.ToString() + "  Tel: " + stats.TelemetryPackets.ToString() + "\r\n";
            text += "Nodes: " + stats.Nodes.Count.ToString() + "  Direct: " + stats.DirectMessages.ToString() + "  AvgRSSI: " + AverageRssiText(stats) + "\r\n";
            text += "AvgSNR: " + AverageSnrText(stats) + "  Last: " + stats.LastSeen.ToString("HH:mm:ss");
            return text;
        }

        private static string BoolText(bool hasValue, bool value)
        {
            if (!hasValue) return "-";
            return value ? "ON" : "OFF";
        }

        private static string AverageRssiText(ChannelStats stats)
        {
            if (stats == null || stats.RssiSamples == 0) return "-";
            return (stats.RssiTotal / stats.RssiSamples).ToString() + " dBm";
        }

        private static string AverageSnrText(ChannelStats stats)
        {
            if (stats == null || stats.SnrSamples == 0) return "-";
            return (stats.SnrTotal / stats.SnrSamples).ToString("0.0") + " dB";
        }

        private void UpdateChannelStats(FromRadioItem item)
        {
            if (item == null) return;
            if (item.Kind != FromRadioKind.TextMessage && item.Kind != FromRadioKind.Telemetry) return;
            int index = item.HasChannelIndex ? item.ChannelIndex : 0;
            if (index < 0 || index > 7) index = 0;
            ChannelStats stats = channelStatsByIndex[index] as ChannelStats;
            if (stats == null)
            {
                stats = new ChannelStats();
                channelStatsByIndex[index] = stats;
            }
            DateTime now = DateTime.Now;
            if (stats.FirstSeen == DateTime.MinValue) stats.FirstSeen = now;
            stats.LastSeen = now;
            stats.RxPackets++;
            if (item.Kind == FromRadioKind.TextMessage)
            {
                stats.Messages++;
                if (item.ToNode != 0 && item.ToNode != 0xffffffff) stats.DirectMessages++;
            }
            else if (item.Kind == FromRadioKind.Telemetry) stats.TelemetryPackets++;
            if (item.HasRssi) { stats.RssiTotal += item.Rssi; stats.RssiSamples++; }
            if (item.HasSnr) { stats.SnrTotal += item.Snr; stats.SnrSamples++; }
            if (item.Number != 0) stats.Nodes[item.Number] = true;
            RefreshSelectedChannelDetails();
            if (sdLoggingEnabled.Checked && (lastChannelStatsLog == DateTime.MinValue || now.Subtract(lastChannelStatsLog).TotalSeconds >= 60))
                AppendChannelStatsSnapshot();
        }

        private void AppendChannelStatsSnapshot()
        {
            try
            {
                string file = Path.Combine(GetDataFolder(), "channel-stats-" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
                bool header = !File.Exists(file);
                StreamWriter writer = new StreamWriter(file, true, System.Text.Encoding.UTF8);
                try
                {
                    if (header) writer.WriteLine("Time,Slot,Name,Role,Key,RxPackets,Messages,DirectMessages,TelemetryPackets,UniqueNodes,AvgRSSI,AvgSNR,LastSeen");
                    int i;
                    for (i = 0; i < 8; i++)
                    {
                        ChannelStats stats = channelStatsByIndex[i] as ChannelStats;
                        if (stats == null || stats.RxPackets == 0) continue;
                        ChannelInfo channel = channelInfosByIndex[i] as ChannelInfo;
                        string name = channel == null ? "" : channel.Name;
                        string role = channel == null ? "" : channel.RoleText;
                        string key = channel == null ? "" : channel.KeyText;
                        writer.Write(EscapeCsv(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))); writer.Write(",");
                        writer.Write(EscapeCsv(i.ToString())); writer.Write(",");
                        writer.Write(EscapeCsv(name)); writer.Write(",");
                        writer.Write(EscapeCsv(role)); writer.Write(",");
                        writer.Write(EscapeCsv(key)); writer.Write(",");
                        writer.Write(EscapeCsv(stats.RxPackets.ToString())); writer.Write(",");
                        writer.Write(EscapeCsv(stats.Messages.ToString())); writer.Write(",");
                        writer.Write(EscapeCsv(stats.DirectMessages.ToString())); writer.Write(",");
                        writer.Write(EscapeCsv(stats.TelemetryPackets.ToString())); writer.Write(",");
                        writer.Write(EscapeCsv(stats.Nodes.Count.ToString())); writer.Write(",");
                        writer.Write(EscapeCsv(AverageRssiText(stats))); writer.Write(",");
                        writer.Write(EscapeCsv(AverageSnrText(stats))); writer.Write(",");
                        writer.WriteLine(EscapeCsv(stats.LastSeen == DateTime.MinValue ? "" : stats.LastSeen.ToString("yyyy-MM-dd HH:mm:ss")));
                    }
                }
                finally { writer.Close(); }
                lastChannelStatsLog = DateTime.Now;
                UpdateMemoryStatus("Stats saved: " + lastChannelStatsLog.ToString("HH:mm:ss"));
            }
            catch (Exception ex)
            {
                UpdateMemoryStatus("Stats log failed: " + ex.Message);
            }
        }

        private void AppendTrackLog(NodeInfo node)
        {
            if (!saveTrackToSd.Checked || node == null || !node.HasPosition) return;
            try
            {
                string file = Path.Combine(GetDataFolder(), "track-" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
                bool header = !File.Exists(file);
                StreamWriter writer = new StreamWriter(file, true, System.Text.Encoding.UTF8);
                try
                {
                    if (header) writer.WriteLine("Time,NodeID,Latitude,Longitude,Altitude,Battery");
                    writer.Write(EscapeCsv(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))); writer.Write(",");
                    writer.Write(EscapeCsv(node.NumberText)); writer.Write(",");
                    writer.Write(EscapeCsv((node.LatitudeI / 10000000.0).ToString("0.000000"))); writer.Write(",");
                    writer.Write(EscapeCsv((node.LongitudeI / 10000000.0).ToString("0.000000"))); writer.Write(",");
                    writer.Write(EscapeCsv("")); writer.Write(",");
                    writer.WriteLine(EscapeCsv(GetBatteryText(node)));
                }
                finally { writer.Close(); }
            }
            catch (Exception ex)
            {
                UpdateMemoryStatus("Track log failed: " + ex.Message);
            }
        }

        private void ChatChannelSelected(object sender, EventArgs e)
        {
            if (channels.SelectedItem == null) return;
            string item = channels.SelectedItem.ToString();
            if (item == "KBD")
            {
                SoftKeyboardToggleClick(this, EventArgs.Empty);
                channels.SelectedIndex = 0;
                return;
            }
            if (item == "Main")
            {
                directChatNode = 0;
                chatTarget.Text = "Main channel";
            }
            else if (item == "Ch2")
            {
                directChatNode = 0;
                chatTarget.Text = "Secondary channel";
            }
            else if (item == "DM")
            {
                UpdateDirectChatTargetText();
            }
        }

        private void AutoReplyEnabledChanged(object sender, EventArgs e)
        {
            if (activeProtocol == ProtocolMeshCore)
            {
                autoReplyEnabled.Checked = false;
                autoReplyUntil = DateTime.MinValue;
                autoReplyAnswered.Clear();
                MessageBox.Show("MeshCore auto-reply is not available in normal settings.\r\nReason: public/#test bots waste airtime and reduce delivery probability.\r\nIf it ever returns, it must be hidden, private-only and strongly rate-limited.", "MeshPDA-CE");
                AppendRawLog("MESHCORE auto-reply blocked");
                return;
            }

            if (autoReplyEnabled.Checked)
            {
                autoReplyAnswered.Clear();
                OptionItem minutes = autoReplyMinutesBox.SelectedItem as OptionItem;
                int value = minutes == null ? 10 : minutes.Value;
                autoReplyUntil = DateTime.Now.AddMinutes(value);
                AddChatLine("AUTO: enabled for " + value.ToString() + " min");
            }
            else
            {
                autoReplyUntil = DateTime.MinValue;
                AddChatLine("AUTO: disabled");
            }
        }

        private void AutoReplyTimerTick(object sender, EventArgs e)
        {
            if (!autoReplyEnabled.Checked) return;
            if (autoReplyUntil != DateTime.MinValue && DateTime.Now >= autoReplyUntil)
            {
                autoReplyEnabled.Checked = false;
                autoReplyAnswered.Clear();
                AddChatLine("AUTO: timer expired");
            }
        }

        private void MaybeAutoReply(uint fromNode, uint toNode, string text)
        {
            if (activeProtocol == ProtocolMeshCore) return;
            if (!autoReplyEnabled.Checked || fromNode == 0 || text == null) return;
            if (fromNode == radio.LocalNodeNumber) return;
            bool isPrivate = toNode != 0 && toNode != 0xffffffff;
            if (isPrivate && !autoReplyPrivateEnabled.Checked) return;
            if (isPrivate && toNode != radio.LocalNodeNumber) return;
            if (autoReplyUntil != DateTime.MinValue && DateTime.Now >= autoReplyUntil)
            {
                autoReplyEnabled.Checked = false;
                return;
            }

            string normalized = text.Trim().ToLower();
            if (!ContainsAutoReplyTrigger(normalized)) return;
            object lastObject = autoReplyAnswered[fromNode];
            if (lastObject is DateTime)
            {
                DateTime lastReply = (DateTime)lastObject;
                OptionItem cooldown = autoReplyCooldownBox.SelectedItem as OptionItem;
                int minutes = cooldown == null ? 30 : cooldown.Value;
                if (DateTime.Now.Subtract(lastReply).TotalMinutes < minutes) return;
            }

            try
            {
                EnsurePrivateRoom(fromNode, GetNodeName(fromNode));
                ChatMessage reply = AddOutgoingChatLine("ME -> !" + fromNode.ToString("x8") + ": Pong - Praha - auto reply", fromNode, true, "SENDING");
                if (SendMeshtasticChat(reply, fromNode, "Pong - Praha - auto reply")) autoReplyAnswered[fromNode] = DateTime.Now;
            }
            catch (Exception ex)
            {
                AddChatLine("AUTO failed: " + ex.Message);
            }
        }

        private static bool ContainsAutoReplyTrigger(string text)
        {
            if (text == null || text.Length == 0) return false;
            return ContainsWord(text, "ping") || ContainsWord(text, "test");
        }

        private static bool ContainsWord(string text, string word)
        {
            int index = text.IndexOf(word);
            while (index >= 0)
            {
                bool beforeOk = index == 0 || !IsWordChar(text[index - 1]);
                int after = index + word.Length;
                bool afterOk = after >= text.Length || !IsWordChar(text[after]);
                if (beforeOk && afterOk) return true;
                index = text.IndexOf(word, index + 1);
            }
            return false;
        }

        private static bool IsWordChar(char value)
        {
            return (value >= 'a' && value <= 'z') || (value >= '0' && value <= '9');
        }

        private void NodeInfoTabClick(object sender, EventArgs e)
        {
            ShowNodeTab("Info");
        }

        private void NodeMsgTabClick(object sender, EventArgs e)
        {
            ShowNodeTab("Msg");
        }

        private void NodePingTabClick(object sender, EventArgs e)
        {
            ShowNodeTab("Ping");
        }

        private void ShowNodeTab(string mode)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record != null) selectedNodeRecord = record;
            if (selectedNodeRecord == null || selectedNodeRecord.Node == null)
            {
                nodeBottomPanel.Visible = false;
                return;
            }

            nodeBottomPanel.Visible = false;
            expandedNodeRecord = selectedNodeRecord;
            nodeDetailMode = mode;
            nodeDetails.Visible = mode == "Info";
            nodeMsgPanel.Visible = mode == "Msg";
            nodePingPanel.Visible = mode == "Ping";

            nodeInfoTab.BackColor = mode == "Info" ? uiBlue : uiBg;
            nodeMsgTab.BackColor = mode == "Msg" ? uiBlue : uiBg;
            nodePingTab.BackColor = mode == "Ping" ? uiBlue : uiBg;
            nodeInfoTab.ForeColor = mode == "Info" ? uiAccentText : uiMuted;
            nodeMsgTab.ForeColor = mode == "Msg" ? uiAccentText : uiMuted;
            nodePingTab.ForeColor = mode == "Ping" ? uiAccentText : uiMuted;

            if (mode == "Info") ShowNodeDetails(selectedNodeRecord.Node);
            if (mode == "Msg") { try { nodeMsgInput.Focus(); } catch { } }
            nodeBottomPanel.Invalidate();
            nodesCanvas.Invalidate();
        }

        private void NodeMessagePresetClick(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null || button.Tag == null) return;
            nodeMsgInput.Text = button.Tag.ToString();
            nodeMsgInput.Focus();
        }

        private void NodeDetailSendClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record != null) selectedNodeRecord = record;
            if (selectedNodeRecord == null || selectedNodeRecord.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            string text = nodeMsgInput.Text.Trim();
            if (text.Length == 0) return;
            try
            {
                if (activeProtocol == ProtocolMeshCore && !demoMode)
                {
                    if (selectedNodeRecord.MeshCoreContact == null)
                        throw new InvalidOperationException("Selected contact has no MeshCore contact key.");
                    SendMeshCoreDirectText(selectedNodeRecord.MeshCoreContact, text);
                    nodePingResult.Text = "MeshCore message queued " + DateTime.Now.ToString("HH:mm:ss");
                    nodeMsgInput.Text = "";
                    return;
                }
                EnsurePrivateRoom(selectedNodeRecord.Node.Number, selectedNodeRecord.Node.DisplayName);
                ChatMessage sent = AddChatLine("ME -> " + selectedNodeRecord.Node.DisplayName + ": " + text, selectedNodeRecord.Node.Number, true);
                if (!demoMode && !SendMeshtasticChat(sent, selectedNodeRecord.Node.Number, text)) return;
                nodePingResult.Text = (demoMode ? "Demo message saved " : "Message sent ") + DateTime.Now.ToString("HH:mm:ss");
                nodeMsgInput.Text = "";
                if (demoMode) ShowDemoReply(selectedNodeRecord.Node.Number, selectedNodeRecord.Node.DisplayName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void NodeDetailPingClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record != null) selectedNodeRecord = record;
            if (selectedNodeRecord == null || selectedNodeRecord.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            try
            {
                if (activeProtocol == ProtocolMeshCore && !demoMode)
                {
                    ShowMeshCoreTxBlocked("Ping", selectedNodeRecord);
                    return;
                }
                if (!demoMode) radio.SendPing(selectedNodeRecord.Node.Number);
                nodePingResult.Text = (demoMode ? "Demo ping " : "Ping sent ") + DateTime.Now.ToString("HH:mm:ss") + "\r\nWaiting for reply in chat/status.";
                EnsurePrivateRoom(selectedNodeRecord.Node.Number, selectedNodeRecord.Node.DisplayName);
                AddChatLine("PING -> " + selectedNodeRecord.Node.DisplayName + " " + DateTime.Now.ToString("HH:mm:ss"), selectedNodeRecord.Node.Number, true);
                if (demoMode) AddChatLine("!" + selectedNodeRecord.Node.Number.ToString("x8") + " -> DM: Pong (demo)", selectedNodeRecord.Node.Number, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void NodeDetailTestMessageClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record != null) selectedNodeRecord = record;
            if (selectedNodeRecord == null || selectedNodeRecord.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            try
            {
                string text = "MeshPDA-CE test " + DateTime.Now.ToString("HH:mm:ss");
                if (activeProtocol == ProtocolMeshCore && !demoMode)
                {
                    if (selectedNodeRecord.MeshCoreContact == null)
                        throw new InvalidOperationException("Selected contact has no MeshCore contact key.");
                    SendMeshCoreDirectText(selectedNodeRecord.MeshCoreContact, text);
                    nodePingResult.Text = "MeshCore test queued " + DateTime.Now.ToString("HH:mm:ss");
                    return;
                }
                EnsurePrivateRoom(selectedNodeRecord.Node.Number, selectedNodeRecord.Node.DisplayName);
                ChatMessage sent = AddChatLine("TEST -> " + selectedNodeRecord.Node.DisplayName + ": " + text, selectedNodeRecord.Node.Number, true);
                if (!demoMode && !SendMeshtasticChat(sent, selectedNodeRecord.Node.Number, text)) return;
                nodePingResult.Text = (demoMode ? "Demo test message " : "Test message submitted ") + DateTime.Now.ToString("HH:mm:ss");
                if (demoMode) ShowDemoReply(selectedNodeRecord.Node.Number, selectedNodeRecord.Node.DisplayName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void NodeDetailTracerouteClick(object sender, EventArgs e)
        {
            if (activeProtocol == ProtocolMeshCore)
            {
                NodeRecord record = GetSelectedNodeRecord();
                string route = record == null || record.MeshCoreContact == null ? "unknown" : record.MeshCoreContact.PathSummary;
                nodePingResult.Text = "MeshCore trace planned.\r\nLast route: " + route;
                MessageBox.Show("MeshCore trace is prepared as the next TX step.\r\n\r\nTarget:\r\n" + (record == null || record.Node == null ? "-" : record.Node.DisplayName) + "\r\n\r\nKnown route:\r\n" + route + "\r\nReverse:\r\n" + ReverseRouteText(route) + "\r\n\r\nI will enable this after the route/path payload is confirmed.", "MeshPDA-CE");
            }
            else
                nodePingResult.Text = "Traceroute is planned.\r\nNeeds route packet + reply parser.";
        }

        private void ShowMeshCoreRouteHelp(NodeRecord record)
        {
            if (record == null || record.MeshCoreContact == null)
            {
                MessageBox.Show("No MeshCore route data for this contact yet.", "MeshPDA-CE");
                return;
            }
            string route = record.MeshCoreContact.PathSummary;
            MessageBox.Show("Route mode plan:\r\n\r\nCurrent: " + route + "\r\nReverse: " + ReverseRouteText(route) + "\r\n\r\nNext UI step:\r\n- Flood\r\n- Direct\r\n- Route via known repeaters\r\n- Copy/reverse route\r\n\r\nManual route editing will be added after trace replies are parsed.", "MeshPDA-CE");
        }

        private bool SendMeshCoreChatText(string text)
        {
            if (meshCoreRawStream == null)
                throw new InvalidOperationException("MeshCore proxy is not connected.");
            if (activeChatTab == 2) return SendRoomText(text);
            if (activeChatTab == 1 && directChatNode == 0)
                throw new InvalidOperationException("Select a contact before sending a private message.");
            if (activeChatTab == 0)
            {
                int channelIndex = RequireMeshCoreChannelIndex(meshCorePublicHashtag);
                string outgoing = text == null ? "" : text.Trim();
                ChatMessage sent = AddChatLine("ME -> " + GetMeshCoreChannelDisplayName(channelIndex) + ": " + outgoing, 0, false, DateTime.MinValue, channelIndex);
                SetChatMessageStatus(sent, "QUEUED");
                lastPendingTxMessage = sent;
                ResetChatScrollToLatest();
                SendMeshCorePublicText(outgoing, sent);
                return true;
            }

            NodeRecord record = FindNodeRecordByNumber(directChatNode);
            if (record == null || record.MeshCoreContact == null)
                throw new InvalidOperationException("Selected contact has no MeshCore contact key.");
            EnsurePrivateRoom(directChatNode, record.Node.DisplayName);
            ChatMessage direct = AddOutgoingChatLine("ME -> " + record.Node.DisplayName + ": " + text, directChatNode, true, "QUEUED");
            SendMeshCoreDirectText(record.MeshCoreContact, text, direct);
            return true;
        }

        private void SendMeshCorePublicText(string text)
        {
            SendMeshCorePublicText(text, null);
        }

        private void SendMeshCorePublicText(string text, ChatMessage message)
        {
            try
            {
                byte[] textBytes = System.Text.Encoding.UTF8.GetBytes(text);
                int channelIndex = message != null && message.MeshCoreChannelIndex >= 0
                    ? message.MeshCoreChannelIndex : RequireMeshCoreChannelIndex(meshCorePublicHashtag);
                byte[] payload = MeshCoreProtocol.CreatePublicText(text, channelIndex, GetMeshCoreTransmitUnixTime());
                RegisterRepeatTracking(message,payload);
                QueueRoutedText(null,payload,message,"channel:"+channelIndex.ToString());
                nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(5);
            }
            catch
            {
                SetChatMessageStatus(message, "FAIL");
                throw;
            }
        }

        private void SendMeshCoreDirectText(MeshCoreContactInfo contact, string text)
        {
            if (contact == null) throw new InvalidOperationException("Selected contact is missing.");
            uint peer = MeshCoreContactToNode(contact).Number;
            EnsurePrivateRoom(peer, contact.DisplayName);
            directChatNode = peer;
            SetChatTab(1);
            ChatMessage message = AddOutgoingChatLine("ME -> " + contact.DisplayName + ": " + text, peer, true, "QUEUED");
            ShowPanel(chatPanel);
            SendMeshCoreDirectText(contact, text, message);
        }

        private void SendMeshCoreDirectText(MeshCoreContactInfo contact, string text, ChatMessage chatMessage)
        {
            try
            {
                byte[] prefix = MeshCoreContactPrefix(contact);
                if (prefix == null) throw new InvalidOperationException("Contact key prefix is missing.");
                byte[] payload = MeshCoreProtocol.CreateDirectText(prefix, text, GetMeshCoreTransmitUnixTime());
                QueueRoutedText(contact,payload,chatMessage,contact.ContactId);
            }
            catch
            {
                SetChatMessageStatus(chatMessage, "FAIL");
                throw;
            }
            nextMeshCoreInboxPoll = DateTime.Now.AddSeconds(5);
        }

        private void MeshCoreContactAddClick(object sender, EventArgs e)
        {
            if(activeProtocol==ProtocolMeshCore&&activeChatTab==2){RoomActionClick();return;}
            if (meshCoreContactAddBusy) return;
            try
            {
                if (!IsMeshCoreRawReady()) throw new InvalidOperationException("Connect to a MeshCore node first.");
                NodeRecord record = FindNodeRecordByNumber(directChatNode);
                if (record == null || record.MeshCoreContact == null)
                    throw new InvalidOperationException("Select a stored MeshCore contact first.");
                // Validate and capture this target before the user can switch chats.
                byte[] query = MeshCoreProtocol.CreateGetContactByKey(record.MeshCoreContact.ContactId);
                meshCoreContactAddBusy = true;
                meshCoreContactAddButton.Enabled = false;
                QueueMeshCoreContactAddStep(record.MeshCoreContact, 1, query);
            }
            catch (Exception ex)
            {
                meshCoreContactAddBusy = false;
                meshCoreContactAddButton.Enabled = true;
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void QueueMeshCoreContactAddStep(MeshCoreContactInfo contact, int stage, byte[] payload)
        {
            MeshCoreQueuedCommand command = new MeshCoreQueuedCommand(payload,
                "contact add step " + stage.ToString(), 5000, null, 1);
            command.ContactToAdd = contact;
            command.ContactAddStage = stage;
            meshCoreCommandQueue.Add(command);
            AppendRawLog("MESHCORE q cmd " + command.CommandCode.ToString("X2") + FormatMeshCoreQueueLabel(command));
            meshCoreCommandTimer.Enabled = true;
            PumpMeshCoreCommandQueue();
        }

        private void CompleteMeshCoreContactAddStep(MeshCoreQueuedCommand command, byte responseCode, byte[] payload)
        {
            MeshCoreContactInfo contact = command.ContactToAdd;
            try
            {
                if (command.ContactAddStage == 4)
                {
                    if (responseCode == MeshCoreProtocol.ResponseOk && command.ContactToRemove != null)
                    {
                        meshCoreNodeContactIds.Remove(command.ContactToRemove.ContactId);
                        UpdateContactAddVisibility();
                // Sync again before evicting another contact. One old snapshot gets one deletion.
                        meshCoreNodeContactSnapshotComplete = false;
                        AppendRawLog("MESHCORE QR removed repeater from node; PDA copy retained " + Shorten(command.ContactToRemove.ContactId, 12));
                        QueueMeshCoreContactAddStep(contact, 2, MeshCoreProtocol.CreateAddContact(contact));
                        return;
                    }
                    FinishMeshCoreContactAdd(contact, "The node could not remove the selected repeater. The QR contact remains saved on the PDA.");
                    return;
                }
                if (command.ContactAddStage == 1 && responseCode == MeshCoreProtocol.ResponseError &&
                    payload.Length >= 2 && payload[1] == 2)
                {
                    QueueMeshCoreContactAddStep(contact, 2, MeshCoreProtocol.CreateAddContact(contact));
                    return;
                }
                if (command.ContactAddStage == 2 && responseCode == MeshCoreProtocol.ResponseError &&
                    payload.Length >= 2 && payload[1] == 3)
                {
                    MeshCoreContactInfo candidate = FindSafeMeshCoreRouterForQrEviction();
                    if (candidate == null)
                    {
                        FinishMeshCoreContactAdd(contact, meshCoreNodeContactSnapshotComplete
                            ? "Node contact storage is full. No repeater meets the safe removal rules (non-favourite, no unread/direct-message history, last heard at least 30 days ago). The QR contact is saved on the PDA."
                            : "Node contact storage is full, but its complete contact list has not been verified in this session. No contact was removed; the QR contact is saved on the PDA.");
                        return;
                    }
                    if (!ConfirmMeshCoreQrRouterEviction(candidate))
                    {
                        FinishMeshCoreContactAdd(contact, "No node contact was removed. The QR contact is saved on the PDA.");
                        return;
                    }
                    QueueMeshCoreQrEviction(contact, candidate);
                    return;
                }
                if (command.ContactAddStage == 2 && responseCode == MeshCoreProtocol.ResponseOk)
                {
                    QueueMeshCoreContactAddStep(contact, 3, MeshCoreProtocol.CreateGetContactByKey(contact.ContactId));
                    return;
                }
                if ((command.ContactAddStage == 1 || command.ContactAddStage == 3) &&
                    responseCode == MeshCoreProtocol.ResponseContact)
                {
                    MeshCoreContactFrame readback = MeshCoreProtocol.ParseContact(payload);
                    byte[] wanted = MeshCoreProtocol.FullPublicKey(contact.ContactId);
                    byte[] actual = readback == null ? null : MeshCoreProtocol.FullPublicKey(readback.ContactId);
                    bool same = wanted != null && actual != null;
                    int i;
                    for (i = 0; same && i < 32; i++) if (wanted[i] != actual[i]) same = false;
                    if (!same) throw new InvalidOperationException("Contact readback key did not match; transfer is not verified.");
                    MeshCoreContactInfo verified = ParseMeshCoreContactPayload(payload);
                    if (verified != null) UpsertMeshCoreContact(verified, false);
                    if (!MeshCoreHasNodeContact(contact.ContactId)) meshCoreNodeContactIds.Add(contact.ContactId);
                    UpdateContactAddVisibility();
                    FinishMeshCoreContactAdd(contact, command.ContactAddStage == 1
                        ? "Contact is already stored on this node. You can send again."
                        : "Contact added to this node and verified. You can send again.");
                    return;
                }
                string reason = responseCode == MeshCoreProtocol.ResponseError && payload.Length >= 2
                    ? (payload[1] == 3 ? "Node contact storage is full." : "Node rejected contact transfer (error " + payload[1].ToString() + ").")
                    : "Unexpected contact transfer response. Check DEV.";
                FinishMeshCoreContactAdd(contact, reason);
            }
            catch (Exception ex) { FinishMeshCoreContactAdd(contact, "Contact transfer failed: " + ex.Message); }
        }

        private void FinishMeshCoreContactAdd(MeshCoreContactInfo contact, string text)
        {
            meshCoreContactAddBusy = false;
            meshCoreContactAddButton.Enabled = true;
            UpdateContactAddVisibility();
            if (contact == null) return;
            uint peer = MeshCoreContactToNode(contact).Number;
            EnsurePrivateRoom(peer, contact.DisplayName);
            AddChatLine("SYSTEM -> MeshCore: " + text, peer, true, DateTime.Now);
            AppendRawLog("MESHCORE contact transfer " + text);
        }

        private void MeshCoreRoomJoinClick()
        {
            NodeRecord record=GetSelectedNodeRecord();
            if(record!=null&&record.MeshCoreContact!=null) BeginRoomLogin(record.MeshCoreContact);
        }

        private void ShowMeshCoreTxBlocked(string action, NodeRecord record)
        {
            string target = record == null || record.Node == null ? "-" : record.Node.DisplayName;
            AppendRawLog("MESHCORE TX blocked " + action + " " + Shorten(target, 16));
            MessageBox.Show(action + " is not sent yet.\r\n\r\nTarget:\r\n" + target + "\r\n\r\nPublic/direct text TX is enabled, but this action still needs one more guarded step: route/path choice, command payload and explicit confirm.", "MeshPDA-CE");
        }

        private void NodeInfoClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            ShowNodeDetails(record.Node);
            MessageBox.Show(GetEntityIdText(record.Node) + "\r\n" + record.Node.DisplayName + "\r\nRole: " + NodeRoleText(record.Node) + "\r\nGPS: " + record.Node.PositionText + "\r\nSNR: " + record.Node.SignalText, activeProtocol == ProtocolMeshCore ? "Contact info" : "Node info");
        }

        private void NodeMessageClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            if(activeProtocol==ProtocolMeshCore&&record.MeshCoreContact!=null&&record.MeshCoreContact.AdvertType==3){OpenRoom(record.MeshCoreContact);return;}
            directChatNode = record.Node.Number;
            EnsurePrivateRoom(record.Node.Number, record.Node.DisplayName);
            SetChatTab(1);
            UpdateDirectChatTargetText();
            ShowPanel(chatPanel);
        }

        private void NodePingClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            try
            {
                if (!demoMode) radio.SendPing(record.Node.Number);
                EnsurePrivateRoom(record.Node.Number, record.Node.DisplayName);
                AddChatLine("PING -> " + record.Node.DisplayName + " " + DateTime.Now.ToString("HH:mm:ss"), record.Node.Number, true);
                if (demoMode) AddChatLine("!" + record.Node.Number.ToString("x8") + " -> DM: Pong (demo)", record.Node.Number, true);
                ShowPanel(chatPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void NodeTestClick(object sender, EventArgs e)
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.Node == null)
            {
                MessageBox.Show(SelectEntityFirstText(), "MeshPDA-CE");
                return;
            }
            try
            {
                string text = "MeshPDA-CE test " + DateTime.Now.ToString("HH:mm:ss");
                EnsurePrivateRoom(record.Node.Number, record.Node.DisplayName);
                ChatMessage sent = AddChatLine("TEST -> " + record.Node.DisplayName + ": " + text, record.Node.Number, true);
                if (!demoMode && !SendMeshtasticChat(sent, record.Node.Number, text)) return;
                if (demoMode) ShowDemoReply(record.Node.Number, record.Node.DisplayName);
                ShowPanel(chatPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private NodeRecord GetSelectedNodeRecord()
        {
            if (selectedNodeRecord != null) return selectedNodeRecord;
            if (nodes.SelectedIndices.Count == 0) return null;
            return nodes.Items[nodes.SelectedIndices[0]].Tag as NodeRecord;
        }

        private void SelectNodeIndex(int index)
        {
            if (index < 0 || index >= nodes.Items.Count) return;
            try
            {
                int i;
                for (i = 0; i < nodes.Items.Count; i++) nodes.Items[i].Selected = false;
                nodes.Items[index].Selected = true;
                nodes.Items[index].Focused = true;
                selectedNodeRecord = nodes.Items[index].Tag as NodeRecord;
            }
            catch
            {
                selectedNodeRecord = nodes.Items[index].Tag as NodeRecord;
            }
        }

        private int GetSelectedNodeIndex()
        {
            int i;
            for (i = 0; i < nodes.Items.Count; i++)
            {
                NodeRecord record = nodes.Items[i].Tag as NodeRecord;
                if (record != null && record == selectedNodeRecord) return i;
            }
            if (nodes.SelectedIndices.Count > 0) return nodes.SelectedIndices[0];
            return -1;
        }

        private void OpenSelectedNodeChat()
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null || record.Node == null) return;
            directChatNode = record.Node.Number;
            EnsurePrivateRoom(record.Node.Number, record.Node.DisplayName);
            SetChatTab(1);
            UpdateDirectChatTargetText();
            ShowPanel(chatPanel);
        }

        private void ShowDemoReply(uint nodeNumber, string displayName)
        {
            if (!demoMode) return;
            if (displayName == null || displayName.Length == 0) displayName = "!" + nodeNumber.ToString("x8");
            string from = activeProtocol == ProtocolMeshCore ? displayName : "!" + nodeNumber.ToString("x8");
            AddChatLine(from + " -> " + (activeProtocol == ProtocolMeshCore ? "Contact" : "DM") + ": Demo ACK from " + Shorten(displayName, 12), nodeNumber, true);
        }

        private ChatMessage AddChatLine(string text)
        {
            return AddChatLine(text, 0, false);
        }

        private ChatMessage AddChatLine(string text, uint peerNode, bool hasPeerNode)
        {
            return AddChatLine(text, peerNode, hasPeerNode, DateTime.MinValue);
        }

        private ChatMessage AddChatLine(string text, uint peerNode, bool hasPeerNode, DateTime when)
        {
            return AddChatLine(text, peerNode, hasPeerNode, when, -1);
        }

        private ChatMessage AddChatLine(string text, uint peerNode, bool hasPeerNode, DateTime when, int meshCoreChannelIndex)
        {
            string rawText = text == null ? "" : text;
            ChatMessage message = new ChatMessage();
            // Append in arrival order. Everyone else's clock gets a vote in the label only.
            message.Time = when == DateTime.MinValue ? DateTime.Now : when;
            message.Status = "";
            message.From = "";
            message.Text = rawText;
            message.Outgoing = message.Text.StartsWith("ME ->") || message.Text.StartsWith("AUTO") || message.Text.StartsWith("TEST ->") || message.Text.StartsWith("PING ->");
            // Route from packet/caller metadata. "ADMIN" in public text is still public.
            message.Direct = hasPeerNode;
            message.HasPeerNode = hasPeerNode;
            message.PeerNode = peerNode;
            if (hasPeerNode) message.Direct = true;
            message.MeshCoreChannelIndex = meshCoreChannelIndex;
            if (meshCoreChannelIndex >= 0) message.Direct = false;
            if (message.Outgoing) message.Status = "OK";
            int colon = message.Text.IndexOf(": ");
            if (colon > 0 && colon < 48)
            {
                message.From = message.Text.Substring(0, colon);
                message.Text = message.Text.Substring(colon + 2);
            }
            // Network channel identity comes from the frame, never from text.
            message.ChannelTag = meshCoreChannelIndex >= 0 ? GetMeshCoreChannelTag(meshCoreChannelIndex) : ExtractLeadingHashtag(message.Text);
            if (activeProtocol == ProtocolMeshCore && !message.Direct)
            {
                if (message.ChannelTag.Length > 0 && (meshCoreChannelIndex < 0 || GetLoadedMeshCoreChannel(meshCoreChannelIndex) != null))
                    AddMeshCoreHashtagValue(message.ChannelTag);
                if (!message.Outgoing) IncrementMeshCoreChannelUnread(message.ChannelTag, meshCoreChannelIndex);
                if (message.ChannelTag.Length > 0 && meshCoreChannelIndex < 0)
                {
                    string displayText = RemoveLeadingHashtagForDisplay(message.Text, message.ChannelTag);
                    if (displayText.Length > 0) message.Text = displayText;
                }
                RefreshMeshCoreChannelList();
            }
            chatHistory.Add(message);
            protocolStoreDirty = true;
            if (hasPeerNode)
            {
                ListViewItem row = nodeItemsByNumber[peerNode] as ListViewItem;
                NodeRecord record = row == null ? null : row.Tag as NodeRecord;
                if (record != null) record.LastMessageAt = message.Time;
            }
            TrimChatHistory();
            AppendChatLog(rawText);
            AppendRawLog((message.Outgoing ? "TX " : "RX ") + Shorten(rawText, 35));
            chatCanvas.Invalidate();
            meshCoreChannelsPanel.Invalidate();
            return message;
        }

        private ChatMessage AddOutgoingChatLine(string text, uint peerNode, bool hasPeerNode, string status)
        {
            ChatMessage message = AddChatLine(text, peerNode, hasPeerNode);
            SetChatMessageStatus(message, status);
            lastPendingTxMessage = message;
            if (ShouldShowChatMessage(message)) ResetChatScrollToLatest();
            return message;
        }

        private void AddMeshCoreChatNotice(ChatMessage message, string text)
        {
            if (message == null) return;
            ChatMessage notice = AddChatLine("SYSTEM -> MeshCore: " + text, message.PeerNode,
                message.HasPeerNode, DateTime.Now, message.MeshCoreChannelIndex);
            notice.Direct = message.Direct;
            notice.ChannelTag = message.ChannelTag;
            notice.RoomId=message.RoomId;
            chatCanvas.Invalidate();
        }

        private void SetChatMessageStatus(ChatMessage message, string status)
        {
            if (message == null) return;
            message.Status = status == null ? "" : status;
            protocolStoreDirty = true;
            chatCanvas.Invalidate();
        }

        private bool TrySendWithChatRetry(ChatMessage message, SendAttemptDelegate send, string label)
        {
            Exception lastError = null;
            int attempt;
            for (attempt = 1; attempt <= 3; attempt++)
            {
                SetChatMessageStatus(message, attempt.ToString() + "/3");
                try
                {
                    if (send != null) send();
                    SetChatMessageStatus(message, "OK");
                    return true;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    AppendRawLog(label + " retry " + attempt.ToString() + "/3 " + ex.Message);
                    if (attempt < 3)
                    {
                        try { System.Threading.Thread.Sleep(150); } catch { }
                    }
                }
            }

            SetChatMessageStatus(message, "FAIL");
            string error = lastError == null ? "unknown error" : lastError.Message;
            AddChatLine("TX failed: " + error);
            return false;
        }

        private void AppendRawLog(string text)
        {
            string clean = RedactSensitiveLogText(text == null ? "" : text);
            string fileLine = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [BT-BRIDGE] " + clean;
            AppendDevSessionLog(fileLine);

            string uiLine = DateTime.Now.ToString("HH:mm:ss") + " [BT-BRIDGE] " + clean;
            devRawLines.Add(uiLine);
            while (devRawLines.Count > 25) devRawLines.RemoveAt(0);
            string all = "";
            int i;
            for (i = 0; i < devRawLines.Count; i++)
            {
                if (i > 0) all += "\r\n";
                all += (string)devRawLines[i];
            }
            devRawLog.Text = all;
            devLayoutDirty=true;
        }

        private void AppendRawLogFileOnly(string text)
        {
            string clean = RedactSensitiveLogText(text == null ? "" : text);
            string fileLine = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [BT-BRIDGE] " + clean;
            AppendDevSessionLog(fileLine);
        }

        private void InitializeDevSessionLog()
        {
            string primary = GetDevSessionLogFolder();
            string fallback = Path.Combine(Path.Combine(GetExecutableDirectory(), "logs"),
                protocolChosen ? GetProtocolStorageName(activeProtocol) : "bootstrap");
            string[] folders = new string[] { primary, fallback };
            int i;
            for (i = 0; i < folders.Length; i++)
            {
                string folder = folders[i];
                if (folder == null || folder.Length == 0) continue;
                if (i > 0 && String.Compare(folder, folders[0], true) == 0) continue;
                try
                {
                    Directory.CreateDirectory(folder);
                    devSessionLogFile = Path.Combine(folder, "dev-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
                    StreamWriter writer = new StreamWriter(devSessionLogFile, true, System.Text.Encoding.UTF8);
                    try
                    {
                        writer.WriteLine("MeshPDA-CE DEV session log");
                        writer.WriteLine("Start: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        writer.WriteLine("App: " + AppDisplayName + " - " + AppChangeTitle);
                        writer.WriteLine("Protocol: " + (protocolChosen ? ActiveProtocolName() : "bootstrap"));
                        writer.WriteLine("Path: " + devSessionLogFile);
                        writer.WriteLine("----");
                    }
                    finally { writer.Close(); }
                    devSessionLogReady = true;
                    devSessionLogFailed = false;
                    devSessionLogFailureReason = "";
                    return;
                }
                catch (Exception ex)
                {
                    devSessionLogFailureReason = ex.GetType().Name + ": " + ex.Message;
                }
            }
            devSessionLogReady = false;
            devSessionLogFailed = true;
            UpdateMemoryStatus("DEV log unavailable: " + devSessionLogFailureReason);
        }

        private string GetDevSessionLogFolder()
        {
            string storage = FindStorageCardPath();
            try
            {
                if (storage != null && storage.Length > 0 && Directory.Exists(storage))
                    return Path.Combine(Path.Combine(Path.Combine(storage, "MeshPDA-CE"), "logs"),
                        protocolChosen ? GetProtocolStorageName(activeProtocol) : "bootstrap");
            }
            catch { }
            return Path.Combine(Path.Combine(GetExecutableDirectory(), "logs"),
                protocolChosen ? GetProtocolStorageName(activeProtocol) : "bootstrap");
        }

        private void AppendDevSessionLog(string line)
        {
            if (!devSessionLogReady || devSessionLogFile == null || devSessionLogFile.Length == 0) return;
            try
            {
                lock (devSessionLogLock)
                {
                    StreamWriter writer = new StreamWriter(devSessionLogFile, true, System.Text.Encoding.UTF8);
                    try { writer.WriteLine(line); }
                    finally { writer.Close(); }
                }
            }
            catch (Exception ex)
            {
                devSessionLogReady = false;
                devSessionLogFailed = true;
                devSessionLogFailureReason = ex.GetType().Name + ": " + ex.Message;
                UpdateMemoryStatus("DEV log write failed: " + devSessionLogFailureReason);
            }
        }

        private static string RedactSensitiveLogText(string text)
        {
            if (text == null || text.Length == 0) return "";
            string lower = text.ToLower();
            if (lower.IndexOf("pmb wifi ") >= 0 || lower.IndexOf("pmb wifiset_hex ") >= 0) return "[redacted bridge Wi-Fi credentials]";
            if (lower.IndexOf("secret") >= 0 ||
                ContainsSensitivePskToken(lower) ||
                lower.IndexOf("private_key") >= 0 ||
                lower.IndexOf("private key") >= 0 ||
                lower.IndexOf("channel_secret") >= 0 ||
                lower.IndexOf("channel secret") >= 0)
            {
                return "[redacted sensitive MeshCore data]";
            }
            return text;
        }

        private static bool ContainsSensitivePskToken(string lower)
        {
            if (lower == null || lower.Length == 0) return false;
            if (lower.IndexOf("wpa-psk") >= 0 || lower.IndexOf("wpa2-psk") >= 0) return false;
            return lower.IndexOf("psk=") >= 0 ||
                lower.IndexOf("psk:") >= 0 ||
                lower.IndexOf("psk ") >= 0 ||
                lower.IndexOf("psk_") >= 0 ||
                lower.IndexOf("pre-shared") >= 0;
        }

        private void TrimChatHistory()
        {
            int limit = GetChatRamLimit();
            while (chatHistory.Count > limit)
            {
                ChatMessage removed = (ChatMessage)chatHistory[0];
                chatHistory.RemoveAt(0);
                // Stored views must not keep evicted messages alive indefinitely.
                if (chatReadingPosition != null && object.ReferenceEquals(chatReadingPosition.Identity, removed)) chatReadingPosition = null;
                foreach (ChatViewState state in chatViewStates.Values)
                    if (state.ReadingPosition != null && object.ReferenceEquals(state.ReadingPosition.Identity, removed)) state.ReadingPosition = null;
            }
        }

        private int GetChatRamLimit()
        {
            OptionItem item = memoryModeBox.SelectedItem as OptionItem;
            if (item == null || item.Value <= 0) return 50;
            return item.Value;
        }

        private void MemorySettingChanged(object sender, EventArgs e)
        {
            TrimChatHistory();
            UpdateMemoryStatus("");
            chatCanvas.Invalidate();
        }

        private void UpdateMemoryStatus(string suffix)
        {
            if (memoryStatus == null) return;
            string text = "RAM chat limit: " + GetChatRamLimit().ToString() + ". SD logs: " + (sdLoggingEnabled.Checked ? "ON" : "OFF") + ".\r\n" +
                "Active data: " + GetProtocolStorageName(activeProtocol);
            if (suffix != null && suffix.Length > 0) text += "\r\n" + suffix;
            memoryStatus.Text = text;
        }

        private void AppendChatLog(string text)
        {
            if (!sdLoggingEnabled.Checked) return;
            try
            {
                string file = Path.Combine(GetDataFolder(), "chat-" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
                bool header = !File.Exists(file);
                StreamWriter writer = new StreamWriter(file, true, System.Text.Encoding.UTF8);
                try
                {
                    if (header) writer.WriteLine("Time,Text");
                    writer.Write(EscapeCsv(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))); writer.Write(",");
                    writer.WriteLine(EscapeCsv(text));
                }
                finally { writer.Close(); }
            }
            catch (Exception ex)
            {
                UpdateMemoryStatus("SD log failed: " + ex.Message);
            }
        }

        private string GetDataFolder()
        {
            return GetDataFolderForProtocol(activeProtocol);
        }

        private string GetDataFolderForProtocol(int protocol)
        {
            string folder = Path.Combine(GetBaseDataFolder(), GetProtocolStorageName(protocol));
            Directory.CreateDirectory(folder);
            return folder;
        }

        private string GetBaseDataFolder()
        {
            string folder = dataPath.Text.Trim();
            if (folder.Length == 0) folder = "\\Storage Card\\MeshPDA-CE\\data";
            Directory.CreateDirectory(folder);
            return folder;
        }

        private string GetBackupFolderForProtocol(int protocol)
        {
            string folder = backupPath.Text.Trim();
            if (folder.Length == 0) folder = "\\Storage Card\\MeshPDA-CE\\backup";
            Directory.CreateDirectory(folder);
            folder = Path.Combine(folder, GetProtocolStorageName(protocol));
            Directory.CreateDirectory(folder);
            return folder;
        }

        private string GetProtocolStorageName(int protocol)
        {
            return protocol == ProtocolMeshCore ? "meshcore" : "meshtastic";
        }

        private void EnsureProtocolDataFolders()
        {
            try
            {
                string baseData = GetBaseDataFolder();
                string mt = Path.Combine(baseData, "meshtastic");
                string mc = Path.Combine(baseData, "meshcore");
                Directory.CreateDirectory(mt);
                Directory.CreateDirectory(mc);
                Directory.CreateDirectory(Path.Combine(mt, "maps"));
                Directory.CreateDirectory(Path.Combine(mt, "logs"));
                Directory.CreateDirectory(Path.Combine(mc, "contacts"));
                Directory.CreateDirectory(Path.Combine(mc, "rooms"));
                Directory.CreateDirectory(Path.Combine(mc, "logs"));
                GetBackupFolderForProtocol(ProtocolMeshtastic);
                GetBackupFolderForProtocol(ProtocolMeshCore);
            }
            catch { }
        }

        private static string ShortContactId(string contactId)
        {
            if (contactId == null) return "";
            if (contactId.Length <= 18) return contactId;
            return contactId.Substring(0, 18);
        }

        private static uint StableHash(string text)
        {
            if (text == null) text = "";
            uint hash = 2166136261u;
            int i;
            for (i = 0; i < text.Length; i++)
            {
                hash ^= (byte)text[i];
                hash *= 16777619u;
            }
            if (hash == 0) hash = 1;
            return hash;
        }

        private void UpsertMeshCoreContact(MeshCoreContactInfo contact, bool fromImport)
        {
            if (contact == null || contact.ContactId == null || contact.ContactId.Length == 0) return;
            MeshCoreContactInfo existing = meshCoreContactsById[contact.ContactId] as MeshCoreContactInfo;
            bool isNew = existing == null;
            DateTime now = DateTime.Now;
            if (existing != null)
            {
                if (contact.Alias == null || contact.Alias.Length == 0) contact.Alias = existing.Alias;
                if (contact.Note == null || contact.Note.Length == 0) contact.Note = existing.Note;
                if (contact.RouteStatus == null || contact.RouteStatus.Length == 0) contact.RouteStatus = existing.RouteStatus;
                if (contact.PathSummary == null || contact.PathSummary.Length == 0) contact.PathSummary = existing.PathSummary;
                if (contact.HardwareStatus == null || contact.HardwareStatus.Length == 0) contact.HardwareStatus = existing.HardwareStatus;
                if (contact.RawPayload == null || contact.RawPayload.Length == 0) contact.RawPayload = existing.RawPayload;
                if (contact.ImportedAt == DateTime.MinValue) contact.ImportedAt = existing.ImportedAt;
                if (!contact.HasPosition && existing.HasPosition)
                {
                    contact.HasPosition = true;
                    contact.LatitudeI = existing.LatitudeI;
                    contact.LongitudeI = existing.LongitudeI;
                }
                if (contact.LastAdvert == 0) contact.LastAdvert = existing.LastAdvert;
                if (contact.LastModified == 0) contact.LastModified = existing.LastModified;
                if (contact.AdvertType == 0) contact.AdvertType = existing.AdvertType;
                // A full readback may explicitly reset the route to flood/unknown.
                if (contact.PathLength < 0 && contact.HardwareStatus != "synced") contact.PathLength = existing.PathLength;
                if (existing.Favorite) contact.Favorite = true;
                contact.FirstSeen = existing.FirstSeen;
                contact.TimesSeen = existing.TimesSeen;
                contact.UnreadCount = existing.UnreadCount;
                contact.LastMessageAt = existing.LastMessageAt;
                contact.LastTelemetryAt = existing.LastTelemetryAt;
                contact.TelemetryRequestedAt = existing.TelemetryRequestedAt;
            }
            contact.LastSeen = MessageReceptionInfo.LatestHeard(MeshCoreLastAdvertTime(contact), contact.LastMessageAt, contact.LastTelemetryAt);
            if (contact.ImportedAt == DateTime.MinValue) contact.ImportedAt = now;
            if (contact.FirstSeen == DateTime.MinValue) contact.FirstSeen = contact.ImportedAt;
            if (!loadingMeshCoreContactStore)
            {
                contact.TimesSeen++;
                if (isNew) meshCoreNewContactCount++;
            }
            meshCoreContactsById[contact.ContactId] = contact;
            if (!meshCoreContactIds.Contains(contact.ContactId)) meshCoreContactIds.Add(contact.ContactId);

            NodeInfo node = MeshCoreContactToNode(contact);
            UpsertNode(node);
            ListViewItem row = nodeItemsByNumber[node.Number] as ListViewItem;
            NodeRecord record = row == null ? null : row.Tag as NodeRecord;
            if (record != null)
            {
                record.MeshCoreContact = contact;
                record.Favorite = contact.Favorite;
                record.LastSeen = contact.LastSeen;
                record.EntityKind = InferMeshCoreEntityKind(contact.DisplayName, contact.RawPayload, node.ShortName);
                if (contact.LastMessageAt != DateTime.MinValue) record.LastMessageAt = contact.LastMessageAt;
                UpdateMeshCoreContactRow(contact, node, record);
            }
            MarkMeshCoreContactStoreDirty();
            MarkNodeViewDirty();
            if (fromImport) AddChatLine("SYSTEM -> Contacts: imported " + contact.DisplayName);
        }

        private void UpdateMeshCoreContactRow(MeshCoreContactInfo contact, NodeInfo node, NodeRecord record)
        {
            if (contact == null || node == null) return;
            ContactRow row = meshCoreContactRowsById[contact.ContactId] as ContactRow;
            if (row == null)
            {
                row = new ContactRow();
                row.ContactId = contact.ContactId;
                meshCoreContactRowsById[contact.ContactId] = row;
                if (!meshCoreContactRowIds.Contains(contact.ContactId)) meshCoreContactRowIds.Add(contact.ContactId);
            }
            row.NodeNumber = node.Number;
            row.Name = contact.DisplayName;
            row.ShortId = ShortContactId(contact.ContactId);
            row.Kind = record == null ? InferMeshCoreEntityKind(contact.DisplayName, contact.RawPayload, node.ShortName) : GetNodeEntityKind(record);
            row.Route = contact.RouteStatus == null ? "" : contact.RouteStatus;
            row.Path = contact.PathSummary == null ? "" : contact.PathSummary;
            row.Battery = GetBatteryText(node);
            row.Position = node.PositionText;
            row.HasPosition = node.HasPosition;
            row.Favorite = contact.Favorite;
            row.UnreadCount = contact.UnreadCount;
            row.HasUnread = contact.UnreadCount > 0;
            row.TimesSeen = contact.TimesSeen;
            row.FirstSeen = contact.FirstSeen;
            row.LastSeen = contact.LastSeen;
            row.LastMessageAt = contact.LastMessageAt;
            row.LastTelemetryAt = contact.LastTelemetryAt;
            row.TelemetryRequestedAt = contact.TelemetryRequestedAt;
            row.SearchText = (row.Name + " " + row.ShortId + " " + row.Kind + " " + row.Route + " " + row.Path).ToLower();
            if (record != null) record.ContactRow = row;
        }

        private void MarkMeshCoreContactStoreDirty()
        {
            if (loadingMeshCoreContactStore) return;
            meshCoreContactStoreDirty = true;
            // Adverts tend to arrive in a crowd. Saving the full TSV for each one
            // makes a 350-contact import look frozen on CE. Keep the changes in RAM
            // and save a snapshot once the burst settles. Close/export still wait
            // for a final save, so nothing gets left behind.
            if (nextMeshCoreContactStoreSave == DateTime.MinValue)
                nextMeshCoreContactStoreSave = DateTime.Now.AddSeconds(meshCoreContactSyncActive ? 25 : 12);
        }

        private void FlushMeshCoreContactStoreIfDirty()
        {
            FlushMeshCoreContactStoreIfDue(true);
        }

        private void FlushMeshCoreContactStoreIfDue(bool force)
        {
            if (!meshCoreContactStoreDirty || loadingMeshCoreContactStore) return;
            if (!force)
            {
                if (meshCoreContactSyncActive) return;
                if (nextMeshCoreContactStoreSave == DateTime.MinValue || DateTime.Now < nextMeshCoreContactStoreSave) return;
            }
            if (SaveMeshCoreContacts())
            {
                meshCoreContactStoreDirty = false;
                lastMeshCoreContactStoreSave = DateTime.Now;
                nextMeshCoreContactStoreSave = DateTime.MinValue;
                AppendRawLogFileOnly("CONTACT STORE saved " + meshCoreContactIds.Count.ToString() + " rows");
            }
            else
            {
                meshCoreContactStoreDirty = true;
                nextMeshCoreContactStoreSave = DateTime.Now.AddSeconds(30);
                AppendRawLogFileOnly("CONTACT STORE save failed; retry queued");
            }
        }

        private void MarkMeshCoreContactMessage(MeshCoreContactInfo contact, DateTime when, bool unread)
        {
            if (contact == null) return;
            if (when == DateTime.MinValue) when = DateTime.Now;
            contact.LastMessageAt = when;
            contact.LastSeen = MessageReceptionInfo.LatestHeard(MeshCoreLastAdvertTime(contact), when, contact.LastTelemetryAt);
            if (unread) contact.UnreadCount++;
            uint node = StableHash(contact.ContactId);
            ListViewItem row = nodeItemsByNumber[node] as ListViewItem;
            NodeRecord record = row == null ? null : row.Tag as NodeRecord;
            if (record != null)
            {
                record.LastMessageAt = when;
                record.LastSeen = contact.LastSeen;
                UpdateMeshCoreContactRow(contact, record.Node, record);
            }
            meshCoreUnreadDirectCount = CountMeshCoreUnreadDirect();
            MarkMeshCoreContactStoreDirty();
            overviewNodes.Text = GetOverviewCountText();
            MarkNodeViewDirty();
            nodesCanvas.Invalidate();
        }

        private void ClearMeshCoreUnreadForNode(uint node)
        {
            if (node == 0) return;
            ListViewItem row = nodeItemsByNumber[node] as ListViewItem;
            NodeRecord record = row == null ? null : row.Tag as NodeRecord;
            if (record == null || record.MeshCoreContact == null) return;
            record.MeshCoreContact.UnreadCount = 0;
            UpdateMeshCoreContactRow(record.MeshCoreContact, record.Node, record);
            meshCoreUnreadDirectCount = CountMeshCoreUnreadDirect();
            MarkMeshCoreContactStoreDirty();
        }

        private int CountMeshCoreUnreadDirect()
        {
            int count = 0;
            int i;
            for (i = 0; i < meshCoreContactIds.Count; i++)
            {
                MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                if (contact != null && contact.UnreadCount > 0) count += contact.UnreadCount;
            }
            return count;
        }

        private void RefreshMeshCoreContactRows()
        {
            RebuildMeshCoreContactRows();
            overviewNodes.Text = GetOverviewCountText();
            MarkNodeViewDirty();
            nodesCanvas.Invalidate();
        }

        private void RebuildMeshCoreContactRows()
        {
            bool previousSuppress = suppressNodeUiRefresh;
            suppressNodeUiRefresh = true;
            int i;
            try
            {
                for (i = 0; i < meshCoreContactIds.Count; i++)
                {
                    MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                    if (contact == null) continue;
                    NodeInfo node = MeshCoreContactToNode(contact);
                    UpsertNode(node);
                    ListViewItem row = nodeItemsByNumber[node.Number] as ListViewItem;
                    NodeRecord record = row == null ? null : row.Tag as NodeRecord;
                    if (record != null)
                    {
                        record.MeshCoreContact = contact;
                        record.Favorite = contact.Favorite;
                        record.EntityKind = InferMeshCoreEntityKind(contact.DisplayName, contact.RawPayload, node.ShortName);
                        if (contact.LastMessageAt != DateTime.MinValue) record.LastMessageAt = contact.LastMessageAt;
                        UpdateMeshCoreContactRow(contact, node, record);
                    }
                }
            }
            finally
            {
                suppressNodeUiRefresh = previousSuppress;
            }
        }

        private bool HandleNodeToolbarClick(int x, int y)
        {
            if(nodeToolbarMyRect.Contains(x,y)){OpenOwnDetail();return true;}
            if (nodeToolbarRefreshRect.Contains(x, y))
            {
                SoftRefreshNodeView();
                return true;
            }
            if (nodeToolbarSortRect.Contains(x, y))
            {
                nodeSortMode++;
                if (nodeSortMode > 2) nodeSortMode = 0;
                RefreshNodeView();
                return true;
            }
            if (nodeToolbarFilterRect.Contains(x, y))
            {
                nodeFilterMode++;
                if (nodeFilterMode > 5) nodeFilterMode = 0;
                RefreshNodeView();
                return true;
            }
            if (nodeToolbarCountRect.Contains(x, y))
            {
                nodeFilterMode = 0;
                RefreshNodeView();
                return true;
            }
            if (nodeToolbarPrevRect.Contains(x, y))
            {
                ScrollNodesBy(-(nodesCanvas.Height - GetNodeListTop() - 12));
                return true;
            }
            if (nodeToolbarNextRect.Contains(x, y))
            {
                ScrollNodesBy(nodesCanvas.Height - GetNodeListTop() - 12);
                return true;
            }
            return false;
        }

        private void MeshCoreHashtagClick(object sender, EventArgs e)
        {
            ShowMeshCoreHashtagDialog();
        }

        private void ShowMeshCoreHashtagDialog()
        {
            Form form = new Form();
            form.Text = "MeshCore hashtags";
            form.Width = 250;
            form.Height = 270;

            Label info = new Label();
            info.Left = 8; info.Top = 8; info.Width = 226; info.Height = 34;
            info.Text = "Public zpravy se poslou jako #kanal text.";
            form.Controls.Add(info);

            ListBox list = new ListBox();
            list.Left = 8; list.Top = 46; list.Width = 226; list.Height = 112;
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
            {
                string tag = meshCoreHashtags[i].ToString();
                list.Items.Add(tag);
                if (String.Compare(tag, meshCorePublicHashtag, true) == 0) list.SelectedIndex = i;
            }
            if (list.SelectedIndex < 0 && list.Items.Count > 0) list.SelectedIndex = 0;
            form.Controls.Add(list);

            Label customLabel = new Label();
            customLabel.Left = 8; customLabel.Top = 164; customLabel.Width = 226; customLabel.Height = 18;
            customLabel.Text = "Custom:";
            form.Controls.Add(customLabel);

            TextBox custom = new TextBox();
            custom.Left = 8; custom.Top = 184; custom.Width = 226;
            custom.Text = meshCorePublicHashtag;
            form.Controls.Add(custom);

            Button use = new Button();
            use.Left = 8; use.Top = 218; use.Width = 70; use.Height = 28; use.Text = "Use";
            form.Controls.Add(use);

            Button clear = new Button();
            clear.Left = 86; clear.Top = 218; clear.Width = 70; clear.Height = 28; clear.Text = "No tag";
            form.Controls.Add(clear);

            Button cancel = new Button();
            cancel.Left = 164; cancel.Top = 218; cancel.Width = 70; cancel.Height = 28; cancel.Text = "Cancel";
            form.Controls.Add(cancel);

            list.SelectedIndexChanged += delegate
            {
                if (list.SelectedItem != null) custom.Text = list.SelectedItem.ToString();
            };
            use.Click += delegate
            {
                string tag = NormalizeMeshCoreHashtag(custom.Text);
                if (tag.Length > 0)
                {
                    AddMeshCoreHashtagValue(tag);
                    meshCorePublicHashtag = tag;
                    SaveMeshCoreHashtags();
                    RefreshMeshCoreChannelList();
                }
                UpdateChatChannelInfo();
                LayoutChatInput();
                form.Close();
            };
            clear.Click += delegate
            {
                meshCorePublicHashtag = "";
                SaveMeshCoreHashtags();
                RefreshMeshCoreChannelList();
                UpdateChatChannelInfo();
                LayoutChatInput();
                form.Close();
            };
            cancel.Click += delegate { form.Close(); };

            ShowAlignedDialog(form);
            form.Dispose();
        }

        private string NormalizeMeshCoreHashtag(string value)
        {
            // Display/routing identity must preserve private names and exact # case.
            // No key derivation uses this helper: ChannelKey hashes exact UTF-8.
            return value == null ? "" : value.Trim();
        }

        private ChannelInfo GetLoadedMeshCoreChannel(int channelIndex)
        {
            if (channelIndex < 0 || channelIndex >= MeshCoreChannelReadLimit) return null;
            if (!meshCoreLoadedChannels.Contains(channelIndex)) return null;
            return channelInfosByIndex[channelIndex] as ChannelInfo;
        }

        private string GetMeshCoreChannelTag(int channelIndex)
        {
            if (channelIndex == MeshCoreProtocol.PublicChannelIndex) return "";
            ChannelInfo channel = GetLoadedMeshCoreChannel(channelIndex);
            string tag = channel == null ? "" : NormalizeMeshCoreHashtag(channel.Name);
            return tag.Length > 0 ? tag : "#channel-" + channelIndex.ToString();
        }

        private string GetMeshCoreChannelDisplayName(int channelIndex)
        {
            ChannelInfo channel = GetLoadedMeshCoreChannel(channelIndex);
            if (channel != null && channel.Name != null && channel.Name.Length > 0) return channel.Name;
            return channelIndex == MeshCoreProtocol.PublicChannelIndex ? "Public" : "Channel " + channelIndex.ToString();
        }

        private int FindMeshCoreChannelIndex(string tag)
        {
            tag = NormalizeMeshCoreHashtag(tag);
            if (tag.Length == 0 || tag == "#public") return MeshCoreProtocol.PublicChannelIndex;
            int match = -1;
            int i;
            for (i = 1; i < MeshCoreChannelReadLimit; i++)
            {
                ChannelInfo channel = GetLoadedMeshCoreChannel(i);
                if (channel == null || channel.Role == 0) continue;
                if (String.Compare(GetMeshCoreChannelTag(i), tag, true) != 0) continue;
                if (match >= 0) return -1; // Do not route ambiguous names to an arbitrary slot.
                match = i;
            }
            return match;
        }

        private int RequireMeshCoreChannelIndex(string tag)
        {
            int index = String.Compare(NormalizeMeshCoreHashtag(tag), NormalizeMeshCoreHashtag(meshCorePublicHashtag), true) == 0
                ? GetActiveMeshCoreChatChannelIndex() : FindMeshCoreChannelIndex(tag);
            if (index < 0) throw new InvalidOperationException("The selected channel is not configured or has an ambiguous name on the connected node. Select a configured channel in CAN.");
            ChannelInfo channel = GetLoadedMeshCoreChannel(index);
            if (channel == null || channel.Role == 0)
                throw new InvalidOperationException("This channel has not been loaded from the connected node. Wait for channel sync before sending.");
            return index;
        }

        private string ExtractLeadingHashtag(string text)
        {
            if (text == null) return "";
            text = text.Trim();
            if (text.Length == 0 || text[0] != '#') return "";
            int end = 1;
            while (end < text.Length)
            {
                char c = text[end];
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_' || c == '-')) break;
                end++;
            }
            if (end <= 1) return "";
            return NormalizeMeshCoreHashtag(text.Substring(0, end));
        }

        private string RemoveLeadingHashtagForDisplay(string text, string tag)
        {
            if (text == null) return "";
            if (tag == null || tag.Length == 0) return text;
            string normalized = NormalizeMeshCoreHashtag(tag);
            string trimmed = text.Trim();
            if (trimmed.Length <= normalized.Length) return "";
            if (string.Compare(trimmed, 0, normalized, 0, normalized.Length, true) != 0) return text;
            char next = trimmed[normalized.Length];
            if (next != ' ' && next != '\t' && next != ':' && next != '-') return text;
            return trimmed.Substring(normalized.Length).TrimStart(new char[] { ' ', '\t', ':', '-' });
        }

        private void RefreshNodeView()
        {
            nodeListScrollOffset = 0;
            MarkNodeViewDirty();
            AppendRawLog("VIEW sort " + GetNodeSortText() + " filter " + GetNodeFilterText());
            nodesCanvas.Invalidate();
        }

        private void SoftRefreshNodeView()
        {
            AppendRawLog("VIEW refresh");
            nodesCanvas.Invalidate();
        }

        private static NodeInfo MeshCoreContactToNode(MeshCoreContactInfo contact)
        {
            NodeInfo node = new NodeInfo();
            node.Number = StableHash(contact.ContactId);
            node.Id = contact.ContactId;
            node.LongName = contact.DisplayName;
            node.ShortName = InferMeshCoreEntityShortName(contact.DisplayName, contact.RawPayload);
            node.HasHopsAway = false;
            node.LastHeard = contact.LastAdvert;
            if (contact.HasPosition)
            {
                node.LatitudeI = contact.LatitudeI;
                node.LongitudeI = contact.LongitudeI;
                node.HasPosition = true;
            }
            return node;
        }

        private static string InferMeshCoreEntityShortName(string name, string payload)
        {
            string kind = InferMeshCoreEntityKind(name, payload, "");
            if (kind == "Repeater") return "REP";
            if (kind == "Room server") return "ROOM";
            if (kind == "Sensor") return "SENS";
            return "CNT";
        }

        private static string InferMeshCoreEntityKind(string name, string payload, string shortName)
        {
            string shortText = shortName == null ? "" : shortName.ToUpper();
            if (shortText == "REP") return "Repeater";
            if (shortText == "ROOM") return "Room server";
            if (shortText == "SENS") return "Sensor";
            string text = ((name == null ? "" : name) + " " + (payload == null ? "" : payload)).ToLower();
            if (text.IndexOf("type=repeater") >= 0) return "Repeater";
            if (text.IndexOf("type=room-server") >= 0) return "Room server";
            if (text.IndexOf("type=sensor") >= 0) return "Sensor";
            if (text.IndexOf("repeater") >= 0 || text.IndexOf("router") >= 0) return "Repeater";
            if (text.IndexOf("room") >= 0 || text.IndexOf("bbs") >= 0 || text.IndexOf("server") >= 0) return "Room server";
            if (text.IndexOf("sensor") >= 0 || text.IndexOf("meteo") >= 0 || text.IndexOf("observer") >= 0) return "Sensor";
            return "User";
        }

        private bool SaveMeshCoreContacts()
        {
            try
            {
                if (!meshCoreContactStoreLoadStarted || meshCoreContactStoreLoadTimer.Enabled || loadingMeshCoreContactStore ||
                    meshCoreContactStoreLoadSkipped > 0 || meshCoreContactStoreLoadFailure.Length > 0)
                    throw new IOException("Local contact load is incomplete; original saved contacts are protected.");
                string file = Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-contacts.tsv");
                ArrayList rows = new ArrayList();
                foreach (string id in meshCoreContactIds)
                {
                    MeshCoreContactInfo contact = meshCoreContactsById[id] as MeshCoreContactInfo;
                    if (contact != null) rows.Add(MeshCoreContactStoreRow(contact, contact.Favorite));
                }
                SafeTextSnapshot.Write(file, MeshCoreContactStoreHeader, rows);
                SaveMeshCoreContactSubset(Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-favorites.tsv"), "favorite");
                SaveMeshCoreContactSubset(Path.Combine(GetDataFolderForProtocol(ProtocolMeshCore), "meshcore-routers.tsv"), "router");
                return true;
            }
            catch (Exception ex)
            {
                UpdateMemoryStatus("Contact save failed: " + ex.Message);
                AppendRawLogFileOnly("CONTACT STORE write failed " + ex.GetType().Name + ": " + ex.Message);
                return false;
            }
        }

        private void SaveMeshCoreContactSubset(string file, string subset)
        {
            ArrayList rows = new ArrayList();
                int i;
                for (i = 0; i < meshCoreContactIds.Count; i++)
                {
                    MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                    if (contact == null) continue;
                    NodeInfo node = MeshCoreContactToNode(contact);
                    string kind = InferMeshCoreEntityKind(contact.DisplayName, contact.RawPayload, node.ShortName);
                    if (subset == "favorite" && !contact.Favorite) continue;
                    if (subset == "router" && kind != "Repeater" && kind != "Room server") continue;
                    rows.Add(EncodeStore(contact.ContactId) + "\t" +
                        EncodeStore(contact.DisplayName) + "\t" +
                        EncodeStore(kind) + "\t" +
                        EncodeStore(contact.RouteStatus) + "\t" +
                        EncodeStore(contact.PathSummary) + "\t" +
                        (contact.Favorite ? "1" : "0") + "\t" +
                        EncodeStore(DateToStore(contact.LastSeen)) + "\t" +
                        contact.TimesSeen.ToString() + "\t" +
                        contact.UnreadCount.ToString());
                }
            SafeTextSnapshot.Write(file, "ContactId\tName\tKind\tRoute\tPath\tFavorite\tLastSeen\tTimesSeen\tUnread", rows);
        }

        private void SelectNodeRecord(NodeRecord record)
        {
            if (record == null) return;
            selectedNodeRecord = record;
            // Both protocol views are painted by nodesCanvas; the backing
            // ListView is never shown. Avoid changing native selection during
            // hardware-key navigation, which only causes extra repaints.
        }

        private void LoadPictogramImages()
        {
            string[] names = new string[] { "star", "user", "repeater", "room", "sensor", "online", "stale", "offline" };
            int i;
            for (i = 0; i < names.Length; i++)
            {
                try
                {
                    Bitmap embedded = LoadEmbeddedBitmap("Assets.Pictograms." + names[i] + ".png");
                    if (embedded != null)
                    {
                        pictogramImages[names[i]] = embedded;
                        continue;
                    }
                    string file = FindPictogramFile(names[i] + ".png");
                    if (file.Length == 0) continue;
                    pictogramImages[names[i]] = new Bitmap(file);
                }
                catch { }
            }
        }

        private string FindPictogramFile(string fileName)
        {
            try
            {
                string appFolder = GetAppFolder();
                string file = Path.Combine(Path.Combine(Path.Combine(appFolder, "Assets"), "Pictograms"), fileName);
                if (File.Exists(file)) return file;
                file = Path.Combine(Path.Combine(appFolder, "Pictograms"), fileName);
                if (File.Exists(file)) return file;
            }
            catch { }
            return "";
        }

        private Image GetPictogram(string key)
        {
            if (key == null) return null;
            // Decode emoji when a bubble, preview or picker actually needs them.
            // The smiley faces can wait their turn during startup.
            if(key.StartsWith("emoji_") && !pictogramImages.Contains(key)){
                Bitmap icon=null;try{icon=LoadEmbeddedBitmap("Assets.Pictograms."+key+".png");}catch{}
                pictogramImages[key]=icon;
            }
            return pictogramImages[key] as Image;
        }

        private static string EncodeStore(string value)
        {
            if (value == null) value = "";
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        }

        private static string DateToStore(DateTime value)
        {
            if (value == DateTime.MinValue) return "";
            return value.ToString("s");
        }

        private static DateTime ParseDateOrMin(string value)
        {
            if (value == null || value.Length == 0) return DateTime.MinValue;
            try { return DateTime.Parse(value); }
            catch { return DateTime.MinValue; }
        }

        private static string DecodeStore(string value)
        {
            if (value == null || value.Length == 0) return "";
            try
            {
                byte[] bytes = Convert.FromBase64String(value);
                return System.Text.Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }
            catch { return ""; }
        }

        private void UseExeDataClick(object sender, EventArgs e)
        {
            string folder = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase), "data");
            if (StartsWithIgnoreCase(folder, "file:\\")) folder = folder.Substring(6);
            dataPath.Text = folder;
            try { Directory.CreateDirectory(folder); EnsureProtocolDataFolders(); } catch { }
            UpdateMemoryStatus("Data path set: " + dataPath.Text);
        }

        private void ChatCanvasMouseDown(object sender, MouseEventArgs e)
        {
            BeginChatPointer(e);
        }

        private void ScrollChatAtPoint(int x, int y)
        {
            int visibleHeight = GetChatCanvasVisibleHeight();
            if (visibleHeight <= 0) visibleHeight = chatCanvas.Height;
            int contentHeight = GetChatContentHeight();
            int maxScroll = Math.Max(0, contentHeight - visibleHeight);
            if (maxScroll > 0 && x >= chatCanvas.Width - 24)
            {
                Rectangle thumb = GetChatScrollThumb(visibleHeight, contentHeight, maxScroll);
                if (y < thumb.Top) ScrollChatBy(Math.Max(40, visibleHeight - 24));
                else if (y >= thumb.Bottom) ScrollChatBy(-Math.Max(40, visibleHeight - 24));
                return;
            }
            ScrollChatBy(y < GetChatCanvasVisibleTop() + visibleHeight / 2 ? 40 : -40);
        }

        private int GetChatContentHeight()
        {
            return ChatRowsHeight(GetChatScrollRows());
        }

        private void ScrollChatBy(int delta)
        {
            ArrayList rows = GetChatScrollRows();
            int maxScroll = DevScrollMath.Maximum(ChatRowsHeight(rows), GetChatCanvasVisibleHeight());
            RestoreChatReadingPosition(rows, maxScroll);
            chatScrollOffset = DevScrollMath.Clamp((long)chatScrollOffset + delta, maxScroll);
            chatReadingPosition = ChatScrollPosition.Capture(rows, chatScrollOffset);
            chatSenderHits.Clear();
            chatCanvas.Invalidate();
        }

        private Rectangle GetChatScrollThumb(int visibleHeight, int contentHeight, int maxScroll)
        {
            int trackHeight = Math.Max(1, visibleHeight - 4);
            int thumbHeight = DevScrollMath.ThumbLength(trackHeight, visibleHeight, contentHeight, 20);
            int top = GetChatCanvasVisibleTop() + 2 + DevScrollMath.ThumbOffset(maxScroll - chatScrollOffset, maxScroll, trackHeight - thumbHeight);
            return new Rectangle(chatCanvas.Width - 11, top, 8, thumbHeight);
        }

        private int GetChatCanvasVisibleHeight()
        {
            int visibleHeight = chatCanvas.ClientRectangle.Height;
            try
            {
                if (chatInputPanel.Visible && chatInputPanel.Parent == chatCanvas.Parent)
                {
                    int inputTopInCanvas = chatInputPanel.Top - chatCanvas.Top;
                    if (inputTopInCanvas > 0 && inputTopInCanvas < visibleHeight)
                        visibleHeight = inputTopInCanvas;
                }
            }
            catch { }
            return Math.Max(0, visibleHeight - GetChatCanvasVisibleTop());
        }

        private void ChatCanvasPaint(object sender, PaintEventArgs e)
        {
            chatSenderHits.Clear();
            Graphics g = e.Graphics;
            Rectangle rect = chatCanvas.ClientRectangle;
            g.Clear(uiBg);
            int visibleHeight = GetChatCanvasVisibleHeight();
            if (visibleHeight <= 0) visibleHeight = rect.Height;
            int visibleTop = GetChatCanvasVisibleTop(), visibleBottom = visibleTop + visibleHeight;
            int lineHeight = GetChatLineHeight();
            ArrayList rows = GetChatScrollRows();
            int contentHeight = ChatRowsHeight(rows);
            int maxScroll = Math.Max(0, contentHeight - visibleHeight);
            RestoreChatReadingPosition(rows, maxScroll);
            int chatWidth = maxScroll > 0 ? rect.Width - 16 : rect.Width;
            int y = visibleBottom - 10 + chatScrollOffset;
            int i;
            for (i = chatHistory.Count - 1; i >= 0; i--)
            {
                ChatMessage msg = (ChatMessage)chatHistory[i];
                if (!ShouldShowChatMessage(msg)) continue;
                string statusText = msg.Status == null ? "" : msg.Status;
                bool tickStatus = msg.Outgoing && (statusText == "OK" || statusText == "SENT" || statusText == "ACK");
                bool deliveryRow=HasDeliveryRow(msg);
                string shownStatus = statusText == "ACK" ? "DELIVERED" : statusText;
                // Show the stored local date/time for both MC and MT messages.
                // Remote timestamps can be stale or use
                // an unsynchronized node clock; SenderTime remains stored as metadata.
                string meta = msg.Time.ToString("dd.MM.yyyy HH:mm") +
                    ((!deliveryRow && shownStatus.Length > 0 && (shownStatus == "SENT" || !tickStatus)) ? " " + shownStatus : "");
                int repeats;if(msg.RepeatStatus.Length>0 && TryParseInt32(msg.RepeatStatus.Split(new char[]{' '})[0],out repeats))meta+=" R"+repeats.ToString();
                int metaWidth = MeasureTextWidth(g, meta, uiFont);
                if (tickStatus) metaWidth += statusText == "ACK" ? 18 : 10;
                ArrayList lines = GetChatMessageLines(msg);
                int bubbleW = metaWidth + 12;
                string delivery=deliveryRow?DeliveryText(msg):"";
                if(deliveryRow)bubbleW=Math.Max(bubbleW,MeasureTextWidth(g,delivery,uiFont)+12);
                int li;
                for (li = 0; li < lines.Count; li++)
                {
                    int w = 14;string line=(string)lines[li];for(int ti=0;ti<line.Length;){string icon;int unit;if(!TryMatchPictogramToken(line,ti,out icon,out unit))unit=1;w+=MeasureChatToken(line.Substring(ti,unit));ti+=unit;}
                    if (w > bubbleW) bubbleW = w;
                }
                if (bubbleW < 44) bubbleW = 44;
                if (bubbleW > chatWidth - 38) bubbleW = Math.Max(44, chatWidth - 38);

                int bubbleH = lines.Count * lineHeight + lineHeight + 6+(deliveryRow?lineHeight:0);
                y -= bubbleH + lineHeight;
                if (y > visibleBottom) continue;
                if (y + bubbleH + lineHeight < visibleTop) break;

                int x = msg.Outgoing ? chatWidth - bubbleW - 8 : 8;
                Color bubbleColor = GetChatBubbleColor(msg.Outgoing);
                DrawSoftBubble(g, x, y + lineHeight - 2, bubbleW, bubbleH, bubbleColor);

                if (!msg.Outgoing && msg.From.Length > 0)
                    g.DrawString(Shorten(msg.From, 18), uiFont, new SolidBrush(uiMuted), x, y);

                int textY = y + lineHeight + 2;
                AddChatSenderHit(g, msg, x, y, bubbleW, bubbleH + lineHeight, visibleBottom);
                for (li = 0; li < lines.Count; li++)
                {
                    DrawPictogramTextLine(g, (string)lines[li], x + 6, textY, GetChatTextColor(msg.Outgoing));
                    textY += lineHeight;
                }

                // A single drawn tick means that the local MeshCore client accepted
                // the message.  A second tick is reserved for a later delivery ACK.
                int metaX = x + bubbleW - metaWidth - 6;
                if (metaX < x + 4) metaX = x + 4;
                int metaY = y + lines.Count * lineHeight + lineHeight + 4;
                Color metaColor = statusText == "FAIL" ? uiRed : uiMuted;
                if(deliveryRow){using(Brush brush=new SolidBrush(statusText=="ACK"?uiGreen:statusText=="NO ACK"?uiYellow:uiMuted))g.DrawString(delivery,uiFont,brush,x+6,metaY);metaY+=lineHeight;}
                g.DrawString(meta, uiFont, new SolidBrush(metaColor), metaX, metaY);
                if (tickStatus)
                {
                    int tickX = metaX + MeasureTextWidth(g, meta, uiFont) + 4;
                    DrawChatStatusTicks(g, tickX, metaY + 7, statusText == "ACK");
                }
            }
            if (maxScroll > 0)
            {
                using (Pen border = new Pen(uiBorder))
                    g.DrawRectangle(border, rect.Width - 12, visibleTop + 2, 9, Math.Max(1, visibleHeight - 4));
                using (SolidBrush thumb = new SolidBrush(uiBlue))
                    g.FillRectangle(thumb, GetChatScrollThumb(visibleHeight, contentHeight, maxScroll));
            }
        }

        private Color GetChatBubbleColor(bool outgoing)
        {
            if (IsLightTheme())
            {
                if (outgoing) return Color.FromArgb(207, 228, 255);
                return Color.White;
            }
            if (IsFieldAmberTheme()) return outgoing ? uiSoftSelected : uiPanel;
            return outgoing ? Color.FromArgb(13, 65, 157) : Color.FromArgb(33, 38, 45);
        }

        private Color GetChatTextColor(bool outgoing)
        {
            if (IsLightTheme() || IsFieldAmberTheme()) return uiText;
            return Color.White;
        }

        private void DrawChatStatusTicks(Graphics g, int x, int y, bool ack)
        {
            Pen pen = new Pen(uiMuted);
            DrawSingleChatTick(g, pen, x, y);
            if (ack) DrawSingleChatTick(g, pen, x + 6, y);
        }

        private static void DrawSingleChatTick(Graphics g, Pen pen, int x, int y)
        {
            g.DrawLine(pen, x, y + 3, x + 3, y + 6);
            g.DrawLine(pen, x + 3, y + 6, x + 8, y);
        }

        private void DrawPictogramTextLine(Graphics g, string text, int x, int y, Color textColor)
        {
            DrawPictogramTextLine(g, text, x, y, textColor, uiFont);
        }

        private void DrawPictogramTextLine(Graphics g, string text, int x, int y, Color textColor, Font font)
        {
            if (text == null) text = "";
            int currentX = x;
            int index = 0;
            while (index < text.Length)
            {
                string key;
                int tokenLength;
                if (TryMatchPictogramToken(text, index, out key, out tokenLength))
                {
                    Image image = GetPictogram(key);
                    if (image != null)
                    {
                        g.DrawImage(image, new Rectangle(currentX, y - 1, 14, 14), new Rectangle(0, 0, image.Width, image.Height), GraphicsUnit.Pixel);
                        currentX += 16;
                    }
                    else
                    {
                        DrawUnknownPictogram(g, currentX, y - 1);
                        currentX += 16;
                    }
                    index += tokenLength;
                    continue;
                }

                int next = index + 1;
                while (next < text.Length)
                {
                    string ignoredKey;
                    int ignoredLength;
                    if (TryMatchPictogramToken(text, next, out ignoredKey, out ignoredLength)) break;
                    next++;
                }
                string segment = text.Substring(index, next - index);
                g.DrawString(segment, font, new SolidBrush(textColor), currentX, y);
                currentX += MeasureTextWidth(g, segment, font);
                index = next;
            }
        }

        private void DrawUnknownPictogram(Graphics g, int x, int y)
        {
            Rectangle box = new Rectangle(x + 1, y + 1, 12, 12);
            g.FillRectangle(new SolidBrush(IsLightTheme() ? Color.White : uiPanel), box);
            g.DrawRectangle(new Pen(uiYellow), box);
            g.DrawString("?", uiFontBold, new SolidBrush(uiYellow), x + 4, y);
        }

        private static bool TryMatchPictogramToken(string text, int index, out string key, out int length)
        {
            key = "";
            length = 0;
            if (text == null || index < 0 || index >= text.Length) return false;
            if(EmojiCatalog.Match(text,index,out key,out length))return true;
            if (MatchToken(text, index, ":star:", "star", out key, out length)) return true;
            if (MatchToken(text, index, "[fav]", "star", out key, out length)) return true;
            if (MatchToken(text, index, ":user:", "user", out key, out length)) return true;
            if (MatchToken(text, index, "[user]", "user", out key, out length)) return true;
            if (MatchToken(text, index, ":radio:", "repeater", out key, out length)) return true;
            if (MatchToken(text, index, ":repeater:", "repeater", out key, out length)) return true;
            if (MatchToken(text, index, "[rep]", "repeater", out key, out length)) return true;
            if (MatchToken(text, index, ":room:", "room", out key, out length)) return true;
            if (MatchToken(text, index, "[room]", "room", out key, out length)) return true;
            if (MatchToken(text, index, ":sensor:", "sensor", out key, out length)) return true;
            if (MatchToken(text, index, "[sensor]", "sensor", out key, out length)) return true;
            if (MatchToken(text, index, ":online:", "online", out key, out length)) return true;
            if (MatchToken(text, index, ":stale:", "stale", out key, out length)) return true;
            if (MatchToken(text, index, ":offline:", "offline", out key, out length)) return true;
            if (MatchToken(text, index, ":unknown:", "unknown", out key, out length)) return true;
            if (MatchToken(text, index, "[?]", "unknown", out key, out length)) return true;
            if (MatchToken(text, index, "\u2B50", "star", out key, out length)) return true;
            if (MatchToken(text, index, "\uD83D\uDC64", "user", out key, out length)) return true;
            if (MatchToken(text, index, "\uD83D\uDCE1", "repeater", out key, out length)) return true;
            if (MatchToken(text, index, "\uD83D\uDDA5", "room", out key, out length)) return true;
            if (MatchToken(text, index, "\uD83C\uDF21", "sensor", out key, out length)) return true;
            return false;
        }

        private static bool MatchToken(string text, int index, string token, string tokenKey, out string key, out int length)
        {
            key = "";
            length = 0;
            if (index + token.Length > text.Length) return false;
            if (string.Compare(text, index, token, 0, token.Length, true) != 0) return false;
            key = tokenKey;
            length = token.Length;
            return true;
        }

        private void DrawSoftBubble(Graphics g, int x, int y, int w, int h, Color color)
        {
            Brush brush = new SolidBrush(color);
            Pen border = new Pen(IsLightTheme() ? uiBorder : color);
            if (w < 8 || h < 8)
            {
                g.FillRectangle(brush, x, y, w, h);
                g.DrawRectangle(border, x, y, w, h);
                return;
            }
            g.FillRectangle(brush, x + 2, y, w - 4, h);
            g.FillRectangle(brush, x, y + 2, w, h - 4);
            g.DrawLine(border, x + 2, y, x + w - 3, y);
            g.DrawLine(border, x + 2, y + h, x + w - 3, y + h);
            g.DrawLine(border, x, y + 2, x, y + h - 3);
            g.DrawLine(border, x + w, y + 2, x + w, y + h - 3);
        }

        private bool ShouldShowChatMessage(ChatMessage msg)
        {
            if (msg == null) return false;
            if(activeProtocol==ProtocolMeshCore){if(activeChatTab==2)return msg.RoomId.Length>0&&msg.RoomId==selectedRoomId;if(msg.RoomId.Length>0)return false;}
            if (activeChatTab == 1)
            {
                if (!msg.Direct) return false;
                if (directChatNode == 0) return true;
                return msg.HasPeerNode && msg.PeerNode == directChatNode;
            }
            if (activeChatTab == 0 && activeProtocol == ProtocolMeshCore)
            {
                if (msg.Direct) return false;
                string active = NormalizeMeshCoreHashtag(meshCorePublicHashtag);
                string tag = NormalizeMeshCoreHashtag(msg.ChannelTag);
                if (msg.MeshCoreChannelIndex >= 0)
                {
                    int selectedChannelIndex = GetActiveMeshCoreChatChannelIndex();
                    return selectedChannelIndex >= 0 ? msg.MeshCoreChannelIndex == selectedChannelIndex : String.Compare(tag, active, true) == 0;
                }
                if (active.Length == 0 || active == "#public") return tag.Length == 0;
                if (tag.Length == 0) return true;
                return String.Compare(tag, active, true) == 0;
            }
            if (activeChatTab == 0) return !msg.Direct && MeshtasticChatRoute.Index(msg.ChannelTag) == meshtasticChatChannelIndex;
            return !msg.Direct && MeshtasticChatRoute.Index(msg.ChannelTag) < 0;
        }

        private static ArrayList WrapChatText(string text, int maxChars)
        {
            return ChatTextLayout.Wrap(text, maxChars);
        }

        private static string Shorten(string text, int max)
        {
            if (text == null) return "";
            if (text.Length <= max) return text;
            return text.Substring(0, max);
        }

        // Preserve the beginning and end of long contact/public-key IDs.  The
        // middle is less useful on a small PDA display and is replaced by dots.
        private static string ShortenIdentifierMiddle(string text, int max)
        {
            if (String.IsNullOrEmpty(text)) return "-";
            text = text.Trim();
            if (text.Length <= max) return text;
            if (max < 9) return Shorten(text, max);

            int visible = max - 3;
            int head = visible / 2;
            int tail = visible - head;
            return text.Substring(0, head) + "..." + text.Substring(text.Length - tail);
        }

        private static string SafeExceptionText(Exception ex)
        {
            if (ex == null) return "Unknown error";
            string type = ex.GetType().Name;
            string message = "";
            try { message = ex.Message; }
            catch { message = ""; }
            if (message == null) message = "";
            string lower = message.ToLower();
            if (lower.IndexOf("netcfv35.messages") >= 0 ||
                lower.IndexOf("cannot be displayed") >= 0)
            {
                message = "";
            }
            SocketException socket = ex as SocketException;
            if (socket != null)
            {
                try
                {
                    string code = socket.ErrorCode.ToString();
                    if (code.Length > 0) message = message + " (socket " + code + ")";
                }
                catch { }
            }
            if (message.Length == 0) message = "no detail available on this PDA";
            return type + ": " + message;
        }

        private void ClearNodesClick(object sender, EventArgs e)
        {
            ChooseListCleanup();
        }

        private void ExportNodesClick(object sender, EventArgs e)
        {
            try
            {
                string file = ExportNodesCsv(false);
                MessageBox.Show("Data exported:\r\n" + file, "MeshPDA-CE");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void BackupTimerTick(object sender, EventArgs e)
        {
            OptionItem interval = backupIntervalBox.SelectedItem as OptionItem;
            if (interval == null || interval.Value <= 0) return;
            if (nodeItemsByNumber.Count == 0) return;
            if (lastBackupTime != DateTime.MinValue && DateTime.Now.Subtract(lastBackupTime).TotalMinutes < interval.Value) return;

            try { ExportNodesCsv(true); }
            catch (Exception ex) { lastBackup.Text = "Last backup failed: " + ex.Message; }
        }

        private string ExportNodesCsv(bool automatic)
        {
            if (activeProtocol == ProtocolMeshCore) return ExportMeshCoreContacts(automatic);
            if (nodeItemsByNumber.Count == 0) throw new InvalidOperationException("No nodes to export.");

            EnsureProtocolDataFolders();
            string folder = GetBackupFolderForProtocol(activeProtocol);

            string type = activeProtocol == ProtocolMeshCore ? "contacts" : "nodes";
            string prefix = GetProtocolStorageName(activeProtocol) + "-" + type + (automatic ? "-auto-" : "-");
            string file = Path.Combine(folder, prefix + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".csv");
            StreamWriter writer = new StreamWriter(file, false, System.Text.Encoding.UTF8);
            try
            {
                writer.WriteLine("NodeID,LongName,ShortName,Hardware,Firmware,Role,FirstSeen,LastSeen,TimesSeen,BestRSSI,BestSNR,BestDistance,Latitude,Longitude,Altitude");
                int i;
                for (i = 0; i < nodes.Items.Count; i++)
                {
                    NodeRecord record = nodes.Items[i].Tag as NodeRecord;
                    if (record == null || record.Node == null) continue;
                    NodeInfo node = record.Node;
                    writer.Write(EscapeCsv(node.NumberText)); writer.Write(",");
                    writer.Write(EscapeCsv(node.LongName)); writer.Write(",");
                    writer.Write(EscapeCsv(node.ShortName)); writer.Write(",");
                    writer.Write(EscapeCsv("")); writer.Write(",");
                    writer.Write(EscapeCsv("")); writer.Write(",");
                    writer.Write(EscapeCsv("")); writer.Write(",");
                    writer.Write(EscapeCsv(record.FirstSeen == DateTime.MinValue ? "" : record.FirstSeen.ToString("yyyy-MM-dd HH:mm:ss"))); writer.Write(",");
                    writer.Write(EscapeCsv(record.LastSeen == DateTime.MinValue ? "" : record.LastSeen.ToString("yyyy-MM-dd HH:mm:ss"))); writer.Write(",");
                    writer.Write(EscapeCsv(record.TimesSeen.ToString())); writer.Write(",");
                    writer.Write(EscapeCsv("")); writer.Write(",");
                    writer.Write(EscapeCsv(record.HasBestSnr ? record.BestSnr.ToString("0.0") : "")); writer.Write(",");
                    writer.Write(EscapeCsv(record.HasBestDistance ? DisplayUnits.MetricDistance(record.BestDistanceMeters) : "")); writer.Write(",");
                    writer.Write(EscapeCsv(node.HasPosition ? (node.LatitudeI / 10000000.0).ToString("0.000000") : "")); writer.Write(",");
                    writer.Write(EscapeCsv(node.HasPosition ? (node.LongitudeI / 10000000.0).ToString("0.000000") : "")); writer.Write(",");
                    writer.WriteLine(EscapeCsv(""));
                }
            }
            finally { writer.Close(); }

            lastBackupTime = DateTime.Now;
            lastBackup.Text = "Last backup: " + lastBackupTime.ToString("HH:mm:ss") + " " + GetProtocolStorageName(activeProtocol) +
                "\r\n" + folder;
            return file;
        }

        private string ExportMeshCoreContacts(bool automatic)
        {
            if (meshCoreContactIds.Count == 0) throw new InvalidOperationException("No contacts to export.");

            EnsureProtocolDataFolders();
            FlushMeshCoreContactStoreIfDirty();
            string folder = GetBackupFolderForProtocol(ProtocolMeshCore);
            string prefix = "meshcore-contacts" + (automatic ? "-auto-" : "-") + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string csvFile = Path.Combine(folder, prefix + ".csv");
            string tsvFile = Path.Combine(folder, prefix + ".tsv");

            StreamWriter csv = new StreamWriter(csvFile, false, System.Text.Encoding.UTF8);
            StreamWriter tsv = new StreamWriter(tsvFile, false, System.Text.Encoding.UTF8);
            try
            {
                string[] headers = new string[] { "ContactId", "Name", "Kind", "Route", "Path", "Favorite", "FirstSeen", "LastSeen", "TimesSeen", "LastMessageAt", "Unread", "Latitude", "Longitude", "Raw" };
                WriteCsvRow(csv, headers);
                WriteTsvRow(tsv, headers);
                int i;
                for (i = 0; i < meshCoreContactIds.Count; i++)
                {
                    MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                    if (contact == null) continue;
                    NodeInfo node = MeshCoreContactToNode(contact);
                    string kind = InferMeshCoreEntityKind(contact.DisplayName, contact.RawPayload, node.ShortName);
                    string[] values = new string[] {
                        contact.ContactId,
                        contact.DisplayName,
                        kind,
                        contact.RouteStatus,
                        contact.PathSummary,
                        contact.Favorite ? "1" : "0",
                        contact.FirstSeen == DateTime.MinValue ? "" : contact.FirstSeen.ToString("yyyy-MM-dd HH:mm:ss"),
                        contact.LastSeen == DateTime.MinValue ? "" : contact.LastSeen.ToString("yyyy-MM-dd HH:mm:ss"),
                        contact.TimesSeen.ToString(),
                        contact.LastMessageAt == DateTime.MinValue ? "" : contact.LastMessageAt.ToString("yyyy-MM-dd HH:mm:ss"),
                        contact.UnreadCount.ToString(),
                        contact.HasPosition ? (contact.LatitudeI / 10000000.0).ToString("0.000000") : "",
                        contact.HasPosition ? (contact.LongitudeI / 10000000.0).ToString("0.000000") : "",
                        contact.RawPayload
                    };
                    WriteCsvRow(csv, values);
                    WriteTsvRow(tsv, values);
                }
            }
            finally
            {
                csv.Close();
                tsv.Close();
            }

            lastBackupTime = DateTime.Now;
            lastBackup.Text = "Last backup: " + lastBackupTime.ToString("HH:mm:ss") + " meshcore\r\n" + folder;
            return csvFile + "\r\n" + tsvFile;
        }

        private static void WriteCsvRow(StreamWriter writer, string[] values)
        {
            int i;
            for (i = 0; i < values.Length; i++)
            {
                if (i > 0) writer.Write(",");
                writer.Write(EscapeCsv(values[i]));
            }
            writer.WriteLine();
        }

        private static void WriteTsvRow(StreamWriter writer, string[] values)
        {
            int i;
            for (i = 0; i < values.Length; i++)
            {
                if (i > 0) writer.Write("\t");
                writer.Write(CleanTsvExport(values[i]));
            }
            writer.WriteLine();
        }

        private static string CleanTsvExport(string value)
        {
            if (value == null) return "";
            return value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }

        private static string EscapeCsv(string value)
        {
            if (value == null) value = "";
            value = value.Replace("\"", "\"\"");
            return "\"" + value + "\"";
        }

        private static string FormatDistance(double meters)
        {
            return DisplayUnits.Distance(meters);
        }

        private void BrowseMapClick(object sender, EventArgs e)
        {
            string selected = ShowFolderPicker("MAP FOLDER", mapPath.Text, true);
            if (selected.Length == 0) return;
            mapPath.Text = FindBestTileRoot(NormalizeTileRoot(selected));
            ResetMapTileCheck();
            ClearMapTileCache();
            mapTileCacheRoot = mapPath.Text == null ? "" : mapPath.Text.Trim();
            RefreshMapDatasetList();
            MessageBox.Show("Map source set:\r\n" + mapPath.Text + "\r\n" + TestMapFolderText(mapPath.Text), "MeshPDA-CE");
            mapPanel.Invalidate();
        }

        private void UseExeMapClick(object sender, EventArgs e)
        {
            string folder = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase), "maps");
            if (StartsWithIgnoreCase(folder, "file:\\")) folder = folder.Substring(6);
            mapPath.Text = FindBestTileRoot(folder);
            ResetMapTileCheck();
            ClearMapTileCache();
            mapTileCacheRoot = mapPath.Text == null ? "" : mapPath.Text.Trim();
            RefreshMapDatasetList();
            MessageBox.Show("Map source set: " + mapPath.Text + "\r\n" + TestMapFolderText(mapPath.Text), "MeshPDA-CE");
            mapPanel.Invalidate();
        }

        private void BrowseBackupClick(object sender, EventArgs e)
        {
            string selected = ShowFolderPicker("BACKUP FOLDER", backupPath.Text, false);
            if (selected.Length == 0) return;
            backupPath.Text = selected;
            EnsureProtocolDataFolders();
            MessageBox.Show("Backup path set:\r\n" + backupPath.Text, "MeshPDA-CE");
        }

        private void UseExeBackupClick(object sender, EventArgs e)
        {
            string folder = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase), "backup");
            if (StartsWithIgnoreCase(folder, "file:\\")) folder = folder.Substring(6);
            backupPath.Text = folder;
            try { Directory.CreateDirectory(folder); EnsureProtocolDataFolders(); } catch { }
            MessageBox.Show("Backup path set: " + backupPath.Text, "MeshPDA-CE");
        }

        private void BrowseDataClick(object sender, EventArgs e)
        {
            string selected = ShowFolderPicker("DATA FOLDER", dataPath.Text, false);
            if (selected.Length == 0) return;
            dataPath.Text = selected;
            try { Directory.CreateDirectory(selected); EnsureProtocolDataFolders(); } catch { }
            UpdateMemoryStatus("Data path set: " + dataPath.Text);
        }

        private void TestMapClick(object sender, EventArgs e)
        {
            RefreshMapDatasetList();
            MessageBox.Show(TestMapFolderText(mapPath.Text), "MeshPDA-CE");
        }

        private void MapDatasetChanged(object sender, EventArgs e)
        {
            if (updatingMapDatasets) return;
            MapDatasetItem item = mapDatasetBox.SelectedItem as MapDatasetItem;
            if (item == null || item.Path == null || item.Path.Length == 0) return;
            mapPath.Text = item.Path;
            ResetMapTileCheck();
            ClearMapTileCache();
            mapTileCacheRoot = mapPath.Text == null ? "" : mapPath.Text.Trim();
            mapPanel.Invalidate();
        }

        private string GetDefaultMapRoot()
        {
            string exeMaps = Path.Combine(GetAppFolder(), "maps");
            string bestExe = FindBestTileRoot(exeMaps);
            if (FindAnyTile(bestExe).Length > 0) return bestExe;

            string storage = "\\Storage Card\\MeshPDA-CE\\maps";
            string bestStorage = FindBestTileRoot(storage);
            if (FindAnyTile(bestStorage).Length > 0) return bestStorage;

            return storage;
        }

        private void ResetMapTileCheck()
        {
            lastMapTileCheckPath = "";
            lastMapTileCheckResult = false;
        }

        private void RefreshMapDatasetList()
        {
            updatingMapDatasets = true;
            try
            {
                string current = mapPath.Text == null ? "" : mapPath.Text.Trim();
                string baseFolder = FindMapBaseFolder(current);
                mapDatasetBox.Items.Clear();
                if (baseFolder.Length == 0)
                {
                    mapDatasetBox.Items.Add(new MapDatasetItem("Auto", current));
                    mapDatasetBox.SelectedIndex = 0;
                    return;
                }

                string best = FindBestTileRoot(baseFolder);
                mapDatasetBox.Items.Add(new MapDatasetItem("Auto / first valid", best));

                try
                {
                    string[] dirs = Directory.GetDirectories(baseFolder);
                    int i;
                    for (i = 0; i < dirs.Length; i++)
                    {
                        string candidate = FindBestTileRoot(dirs[i]);
                        if (FindAnyTile(candidate).Length > 0)
                            mapDatasetBox.Items.Add(new MapDatasetItem(Path.GetFileName(dirs[i]), candidate));
                    }
                }
                catch { }

                int selected = 0;
                int x;
                for (x = 0; x < mapDatasetBox.Items.Count; x++)
                {
                    MapDatasetItem item = mapDatasetBox.Items[x] as MapDatasetItem;
                    if (item != null && string.Compare(item.Path, current, true) == 0)
                    {
                        selected = x;
                        break;
                    }
                }
                mapDatasetBox.SelectedIndex = selected;
            }
            finally
            {
                updatingMapDatasets = false;
            }
        }

        private string FindMapBaseFolder(string path)
        {
            try
            {
                if (path == null || path.Length == 0) return "";
                if (File.Exists(path)) path = Path.GetDirectoryName(path);
                if (path == null || path.Length == 0) return "";
                string name = Path.GetFileName(path);
                int dummy;
                if (TryParseInt32(name, out dummy))
                {
                    string parent = Path.GetDirectoryName(path);
                    if (parent != null && parent.Length > 0) path = parent;
                    name = Path.GetFileName(path);
                    if (TryParseInt32(name, out dummy))
                    {
                        parent = Path.GetDirectoryName(path);
                        if (parent != null && parent.Length > 0) path = parent;
                    }
                }
                string parentPath = Path.GetDirectoryName(path);
                if (parentPath != null && parentPath.Length > 0)
                {
                    string parentName = Path.GetFileName(parentPath);
                    if (string.Compare(parentName, "maps", true) == 0) return parentPath;
                }
                return path;
            }
            catch
            {
                return path;
            }
        }

        private string ShowFolderPicker(string title, string startPath, bool mapMode)
        {
            string currentPath = startPath == null ? "" : startPath.Trim();
            if (currentPath.Length == 0 || !Directory.Exists(currentPath)) currentPath = FindStorageCardPath();
            string result = "";

            Form form = new Form();
            form.Text = title;
            form.Width = 240;
            form.Height = 300;
            form.MinimizeBox = false;

            Label pathLabel = new Label();
            pathLabel.Left = 4; pathLabel.Top = 4; pathLabel.Width = 228; pathLabel.Height = 32;
            form.Controls.Add(pathLabel);

            Button sd = new Button(); sd.Left = 4; sd.Top = 40; sd.Width = 48; sd.Height = 26; sd.Text = "SD"; form.Controls.Add(sd);
            Button exe = new Button(); exe.Left = 56; exe.Top = 40; exe.Width = 48; exe.Height = 26; exe.Text = "EXE"; form.Controls.Add(exe);
            Button doc = new Button(); doc.Left = 108; doc.Top = 40; doc.Width = 48; doc.Height = 26; doc.Text = "DOC"; form.Controls.Add(doc);
            Button up = new Button(); up.Left = 160; up.Top = 40; up.Width = 48; up.Height = 26; up.Text = "UP"; form.Controls.Add(up);

            ListBox list = new ListBox();
            list.Left = 4; list.Top = 72; list.Width = 228; list.Height = 132;
            form.Controls.Add(list);

            Label statusLabel = new Label();
            statusLabel.Left = 4; statusLabel.Top = 208; statusLabel.Width = 228; statusLabel.Height = 30;
            form.Controls.Add(statusLabel);

            Button open = new Button(); open.Left = 4; open.Top = 242; open.Width = 60; open.Height = 30; open.Text = "Open"; form.Controls.Add(open);
            Button use = new Button(); use.Left = 70; use.Top = 242; use.Width = 70; use.Height = 30; use.Text = "USE"; form.Controls.Add(use);
            Button cancel = new Button(); cancel.Left = 148; cancel.Top = 242; cancel.Width = 78; cancel.Height = 30; cancel.Text = "Cancel"; form.Controls.Add(cancel);

            FolderPickerRefresh(currentPath, pathLabel, list, statusLabel, mapMode);

            sd.Click += delegate { currentPath = FindStorageCardPath(); FolderPickerRefresh(currentPath, pathLabel, list, statusLabel, mapMode); };
            exe.Click += delegate { currentPath = GetAppFolder(); FolderPickerRefresh(currentPath, pathLabel, list, statusLabel, mapMode); };
            doc.Click += delegate { currentPath = "\\My Documents"; FolderPickerRefresh(currentPath, pathLabel, list, statusLabel, mapMode); };
            up.Click += delegate {
                try
                {
                    string parent = Path.GetDirectoryName(currentPath);
                    if (parent != null && parent.Length > 0) currentPath = parent;
                }
                catch { }
                FolderPickerRefresh(currentPath, pathLabel, list, statusLabel, mapMode);
            };
            open.Click += delegate {
                if (list.SelectedItem == null) return;
                string name = list.SelectedItem.ToString();
                if (StartsWithIgnoreCase(name, "> ")) name = name.Substring(2);
                currentPath = Path.Combine(currentPath, name);
                FolderPickerRefresh(currentPath, pathLabel, list, statusLabel, mapMode);
            };
            use.Click += delegate { result = currentPath; form.DialogResult = DialogResult.OK; form.Close(); };
            cancel.Click += delegate { form.DialogResult = DialogResult.Cancel; form.Close(); };

            DialogResult dr = ShowAlignedDialog(form);
            form.Dispose();
            if (dr == DialogResult.OK) return result;
            return "";
        }

        private void FolderPickerRefresh(string path, Label pathLabel, ListBox list, Label statusLabel, bool mapMode)
        {
            pathLabel.Text = ShortPath(path);
            list.Items.Clear();
            try
            {
                string[] dirs = Directory.GetDirectories(path);
                int i;
                for (i = 0; i < dirs.Length; i++)
                    list.Items.Add("> " + Path.GetFileName(dirs[i]));
            }
            catch { }
            statusLabel.Text = mapMode ? TestMapFolderText(path) : "Folder: " + (Directory.Exists(path) ? "OK" : "missing");
        }

        private string ShortPath(string path)
        {
            if (path == null) return "";
            if (path.Length <= 32) return path;
            return "..." + path.Substring(path.Length - 29);
        }

        private string TestMapFolderText(string folder)
        {
            string root = FindBestTileRoot(folder);
            string found = FindAnyTile(root);
            if (found.Length > 0) return "OK: tiles found " + found;
            return "No tiles found. Expected z/x/y.jpg";
        }

        private string FindBestTileRoot(string folder)
        {
            try
            {
                if (folder == null || folder.Length == 0 || !Directory.Exists(folder)) return folder;
                if (FindAnyTile(folder).Length > 0) return folder;
                string[] dirs = Directory.GetDirectories(folder);
                int i;
                for (i = 0; i < dirs.Length; i++)
                {
                    if (FindAnyTile(dirs[i]).Length > 0) return dirs[i];
                }
            }
            catch { }
            return folder;
        }

        private string FindAnyTile(string folder)
        {
            try
            {
                if (folder == null || folder.Length == 0 || !Directory.Exists(folder)) return "";
                string[] zooms = Directory.GetDirectories(folder);
                int zi;
                for (zi = 0; zi < zooms.Length; zi++)
                {
                    int z;
                    if (!TryParseInt32(Path.GetFileName(zooms[zi]), out z)) continue;
                    string[] xs = Directory.GetDirectories(zooms[zi]);
                    int xi;
                    for (xi = 0; xi < xs.Length; xi++)
                    {
                        int x;
                        if (!TryParseInt32(Path.GetFileName(xs[xi]), out x)) continue;
                        string[] files = Directory.GetFiles(xs[xi]);
                        int fi;
                        for (fi = 0; fi < files.Length; fi++)
                        {
                            string ext = Path.GetExtension(files[fi]).ToLower();
                            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                                return Path.GetFileName(zooms[zi]) + "/" + Path.GetFileName(xs[xi]) + "/" + Path.GetFileName(files[fi]);
                        }
                    }
                }
            }
            catch { }
            return "";
        }

        private static bool StartsWithIgnoreCase(string value, string prefix)
        {
            if (value == null || prefix == null || value.Length < prefix.Length) return false;
            return string.Compare(value.Substring(0, prefix.Length), prefix, true) == 0;
        }

        private static bool TryParseInt32(string text, out int value)
        {
            value = 0;
            if (text == null) return false;
            try
            {
                text = text.Trim();
                if (text.Length == 0) return false;
                value = int.Parse(text);
                return true;
            }
            catch
            {
                value = 0;
                return false;
            }
        }

        private static int ParseInt32OrZero(string text)
        {
            int value;
            return TryParseInt32(text, out value) ? value : 0;
        }

        private static uint ParseUInt32OrZero(string text)
        {
            if (text == null) return 0;
            try
            {
                text = text.Trim();
                if (text.Length == 0) return 0;
                return uint.Parse(text);
            }
            catch { return 0; }
        }

        private static bool ConfirmSelectedPath(string title, string pickedFile, string finalPath)
        {
            string text = "Selected file:\r\n" + pickedFile + "\r\n\r\nUse folder:\r\n" + finalPath + "?";
            DialogResult result = MessageBox.Show(text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            return result == DialogResult.Yes;
        }

        private static bool IsSectionLabel(string value)
        {
            if (value == null) return false;
            string text = UiLanguage.English(value).Trim();
            if (text.Length > 2 && (text.Substring(0, 1) == ">" || text.Substring(0, 1) == "v"))
                text = text.Substring(1).Trim();
            if (text.Length < 3) return false;
            if (text == "INFO" || text == "CONNECT" || text == "CONNECTION" || text == "DEV/DIAGNOSTICS" || text == "NODE" || text == "POSITION") return true;
            if (text == "CONTACTS" || text == "ROOMS" || text == "NETWORK / REGIONS") return true;
            if (text == "MAPS" || text == "CHAT" || text == "TELEMETRY" || text == "DATA") return true;
            if (text == "MEMORY" || text == "SYSTEM" || text == "SCREEN" || text == "REMOTE NODE") return true;
            if (text == "EXIT") return true;
            if (text == "LANGUAGE / UNITS") return true;
            return false;
        }

        private string NormalizeTileRoot(string path)
        {
            if (path == null) return "";
            path = path.Trim();
            if (File.Exists(path)) path = Path.GetDirectoryName(path);
            string name = Path.GetFileName(path);
            int dummy;
            if (TryParseInt32(name, out dummy))
            {
                string parent = Path.GetDirectoryName(path);
                if (parent != null && parent.Length > 0) path = parent;
                name = Path.GetFileName(path);
                if (TryParseInt32(name, out dummy))
                {
                    parent = Path.GetDirectoryName(path);
                    if (parent != null && parent.Length > 0) path = parent;
                }
            }
            return path;
        }

        private void SaveNodeClick(object sender, EventArgs e)
        {
            string longName = nodeLongName.Text.Trim();
            string shortName = nodeShortName.Text.Trim();
            if (longName.Length == 0)
            {
                MessageBox.Show("Enter node name.", "MeshPDA-CE");
                return;
            }
            if (shortName.Length == 0) shortName = MakeShortName(longName);
            if (longName.Length > 24)
            {
                MessageBox.Show("Long name must be max. 24 chars.", "MeshPDA-CE");
                return;
            }
            if (shortName.Length > 4)
            {
                MessageBox.Show("Short name must be max. 4 chars.", "MeshPDA-CE");
                return;
            }

            OptionItem region = regionBox.SelectedItem as OptionItem;
            OptionItem role = roleBox.SelectedItem as OptionItem;
            OptionItem preset = modemPresetBox.SelectedItem as OptionItem;
            OptionItem hops = maxHopsBox.SelectedItem as OptionItem;
            if (region == null || role == null || preset == null || hops == null) return;

            DialogResult result = MessageBox.Show("Write settings to node? Radio may restart.", "MeshPDA-CE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;

            try
            {
                expectingRadioRestart = true;
                reconnectNoticeDismissed = false;
                radio.ApplyNodeSettings(longName, shortName, role.Value, region.Value, preset.Value, hops.Value);
                status.Text = "Reading current settings; write and readback pending";
                ShowReconnectNotice("Settings update started. Wait for verification in DEV; the node may reboot after applying changes.");
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void RemoteConfigClick(object sender, EventArgs e)
        {
            try
            {
                radio.RequestConfig();
                status.Text = "Config reload requested";
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void SavePositionClick(object sender, EventArgs e)
        {
            OptionItem source = positionSourceBox.SelectedItem as OptionItem;
            OptionItem interval = positionIntervalBox.SelectedItem as OptionItem;
            if (source == null || interval == null) return;

            double lat = 0;
            double lon = 0;
            int alt = 0;
            bool fixedMode = source.Value == 1;
            fixedMode=fixedMode && positionEnabled.Checked;
            if (fixedMode)
            {
                if (!TryParseDouble(fixedLatitude.Text, out lat) || !TryParseDouble(fixedLongitude.Text, out lon))
                {
                    MessageBox.Show("Enter valid fixed latitude/longitude.", "MeshPDA-CE");
                    return;
                }
                try { alt = int.Parse(fixedAltitude.Text.Trim()); }
                catch { alt = 0; }
                if(double.IsNaN(lat) || double.IsInfinity(lat) || double.IsNaN(lon) || double.IsInfinity(lon) || lat < -90 || lat>90 || lon < -180 || lon>180){MessageBox.Show("Coordinates must be within latitude -90..90 and longitude -180..180.","Position");return;}
            }

            DialogResult result = MessageBox.Show("Apply GPS and mesh sharing to this node? Sharing Off sets position precision to 0 on every active channel. GPS sampling and local map refresh are independent. Changes will be checked by reading them back from the node.", "Position", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;

            try
            {
                bool gpsEnabled = positionEnabled.Checked && source.Value == 0;
                bool noPosition = !positionEnabled.Checked || source.Value == 2;
                int gpsMode = noPosition ? 0 : (gpsEnabled ? 1 : 0);
                bool share=sharePositionToMesh.Checked && !noPosition;
                int broadcastSecs = PositionSharingPolicy.Broadcast(share,interval.Value);
                OptionItem gpsUpdate = gpsUpdateIntervalBox.SelectedItem as OptionItem;
                OptionItem precision = positionPrecisionBox.SelectedItem as OptionItem;
                if (gpsUpdate == null || precision == null) return;
                if(!meshtasticConfigurationLoaded)throw new InvalidOperationException("Wait for a complete node configuration before changing position privacy.");
                radio.ApplyPositionAndPrivacy(FindActiveMeshtasticChannelIndices(),PositionSharingPolicy.Precision(share,interval.Value,precision.Value),broadcastSecs,PositionSharingPolicy.Smart(share,interval.Value,smartPositionEnabled.Checked),fixedMode,gpsMode,gpsUpdate.Value,lat,lon,alt);
                SavePositionPreferences();
                status.Text = "Position update requested; awaiting channel/config readback";
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private int[] FindActiveMeshtasticChannelIndices()
        {
            ArrayList active = new ArrayList();
            int i;
            for (i = 0; i < 8; i++)
            {
                ChannelInfo channel = channelInfosByIndex[i] as ChannelInfo;
                if (channel != null && (channel.Role == 1 || channel.Role == 2)) active.Add(i);
            }
            if (active.Count == 0)throw new InvalidOperationException("No active channel snapshot is available. Reload configuration first.");
            int[] result = new int[active.Count];
            for (i = 0; i < result.Length; i++) result[i] = (int)active[i];
            return result;
        }

        private void LocalGpsRefreshTimerTick(object sender, EventArgs e)
        {
            radio.PollPositionOperationTimeout();
            OptionItem refresh = localMapRefreshBox.SelectedItem as OptionItem;
            if (refresh == null || refresh.Value <= 0 || !showPositionOnMap.Checked ||
                activeProtocol != ProtocolMeshtastic || !radio.CanReadLocalConfig || telemetryRequestWait!=null) return;
            if (lastLocalGpsRefreshAt != DateTime.MinValue &&
                DateTime.Now.Subtract(lastLocalGpsRefreshAt).TotalSeconds < refresh.Value) return;
            try
            {
                radio.RequestConfig();
                lastLocalGpsRefreshAt = DateTime.Now;
                AppendRawLog("GPS local NodeDB refresh over the node link; no RF position packet requested");
            }
            catch (Exception ex) { AppendRawLog("GPS local refresh failed " + ex.GetType().Name); }
        }

        private DateTime lastLocalGpsRefreshAt = DateTime.MinValue;

        private string PositionPreferencesPath
        {
            get { return Path.Combine(GetAppFolder(), "position-settings.ini"); }
        }

        private void LoadPositionPreferences()
        {
            loadingPositionPreferences = true;
            try
            {
                string file = PositionPreferencesPath;
                if (!File.Exists(file)) return;
                ArrayList lines = new ArrayList();
                using (StreamReader reader = new StreamReader(file))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null) lines.Add(line);
                }
                int i;
                for (i = 0; i < lines.Count; i++)
                {
                    string line = (string)lines[i];
                    int split = line.IndexOf('=');
                    if (split < 1) continue;
                    string key = line.Substring(0, split).Trim();
                    int value;
                    string storedValue = line.Substring(split + 1).Trim();
                    if (key == "SharePositionToMesh")
                    {
                        if (string.Compare(storedValue, "true", true) == 0) sharePositionToMesh.Checked = true;
                        else if (string.Compare(storedValue, "false", true) == 0) sharePositionToMesh.Checked = false;
                        continue;
                    }
                    if (key == "ShowPositionOnMap")
                    {
                        if (string.Compare(storedValue, "true", true) == 0) showPositionOnMap.Checked = true;
                        else if (string.Compare(storedValue, "false", true) == 0) showPositionOnMap.Checked = false;
                        continue;
                    }
                    if (!TryParseInt32(storedValue, out value)) continue;
                    if (key == "LocalMapRefresh") SelectOption(localMapRefreshBox, value);
                    else if (key == "GpsUpdateInterval") SelectOption(gpsUpdateIntervalBox, value);
                    else if (key == "PositionPrecision") SelectOption(positionPrecisionBox, value);
                    else if (key == "BroadcastInterval") SelectOption(positionIntervalBox, value);
                }
            }
            catch (Exception ex) { AppendRawLog("Position preferences load failed " + ex.GetType().Name); }
            finally { loadingPositionPreferences = false; }
        }

        private void PositionPreferencesChanged(object sender, EventArgs e)
        {
            if (loadingPositionPreferences) return;
            SavePositionPreferences();
            mapPanel.Invalidate();
        }

        private void SavePositionPreferences()
        {
            if (appPreferencesLoading || loadingPositionPreferences) return;
            // Keep the old file as migration/rollback input; new position
            // choices belong to the selected protocol's checked snapshot.
            appPreferencesDirty = true; SaveAppPreferences();
        }

        private static bool TryParseDouble(string text, out double value)
        {
            value = 0;
            if (text == null) return false;
            text = text.Trim().Replace(',', '.');
            try
            {
                value = double.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
                return true;
            }
            catch { return false; }
        }

        private void PositionLocalSettingChanged(object sender, EventArgs e)
        {
            mapPanel.Invalidate();
        }

        private void RemoteRebootClick(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Reboot connected Meshtastic radio?", "MeshPDA-CE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            try
            {
                expectingRadioRestart = true;
                reconnectNoticeDismissed = false;
                radio.RebootRadio(2);
                ShowReconnectNotice("Reboot command sent. MeshPDA-CE will reconnect automatically.");
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void RemoteShutdownClick(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Shutdown connected Meshtastic radio? You may need physical power to turn it on again.", "MeshPDA-CE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            try
            {
                expectingRadioRestart = true;
                reconnectNoticeDismissed = false;
                radio.ShutdownRadio(2);
                ShowReconnectNotice("Shutdown command sent. Radio may go offline.");
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private void RemoteFactoryResetClick(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Factory reset radio config? This can erase Meshtastic settings.", "MeshPDA-CE", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            if (!AskFactoryResetChecksum()) return;

            try
            {
                expectingRadioRestart = true;
                reconnectNoticeDismissed = false;
                radio.FactoryResetConfig(2);
                ShowReconnectNotice("Factory reset command sent. Radio may reboot or go offline.");
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeshPDA-CE");
            }
        }

        private bool AskFactoryResetChecksum()
        {
            Form prompt = new Form();
            prompt.Text = "Factory reset";
            prompt.Width = 220;
            prompt.Height = 130;
            prompt.MinimizeBox = false;

            Label label = new Label();
            label.Left = 8; label.Top = 8; label.Width = 190; label.Height = 38;
            label.Text = "Control sum: 1+1=?";
            prompt.Controls.Add(label);

            TextBox answer = new TextBox();
            answer.Left = 8; answer.Top = 48; answer.Width = 80;
            prompt.Controls.Add(answer);

            Button ok = new Button();
            ok.Left = 96; ok.Top = 46; ok.Width = 46; ok.Height = 28; ok.Text = "OK";
            ok.DialogResult = DialogResult.OK;
            prompt.Controls.Add(ok);

            Button cancel = new Button();
            cancel.Left = 148; cancel.Top = 46; cancel.Width = 62; cancel.Height = 28; cancel.Text = "Cancel";
            cancel.DialogResult = DialogResult.Cancel;
            prompt.Controls.Add(cancel);

            DialogResult result = prompt.ShowDialog();
            bool accepted = result == DialogResult.OK && answer.Text.Trim() == "2";
            if (!accepted && result == DialogResult.OK) MessageBox.Show("Wrong answer. Factory reset cancelled.", "MeshPDA-CE");
            prompt.Dispose();
            return accepted;
        }

        private static string MakeShortName(string value)
        {
            string compact = value.Replace(" ", "");
            if (compact.Length > 4) compact = compact.Substring(0, 4);
            return compact.ToUpper();
        }

        private float GetLowBatteryVoltage()
        {
            string text = lowBatteryVoltage.Text.Trim().Replace(',', '.');
            try
            {
                float value = float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
                if (value < 2.5f || value > 4.3f) return 3.4f;
                return value;
            }
            catch
            {
                return 3.4f;
            }
        }

        private string GetBatteryText(NodeInfo node)
        {
            return node.GetBatteryText(GetLowBatteryVoltage());
        }

        private string GetBatteryBarsText(NodeInfo node)
        {
            return node.GetBatteryBarsText(GetLowBatteryVoltage());
        }

        private void UpdateOverviewBatteryUnknown()
        {
            overviewBatteryPercent = -1;
            overviewBatteryPowered = false;
            overviewBattery.Text = "NODE --";
            overviewBattery.ForeColor = uiMuted;
            overviewBatteryIcon.Invalidate();
        }

        private void UpdateOverviewBattery(NodeInfo node)
        {
            if (node == null)
            {
                UpdateOverviewBatteryUnknown();
                return;
            }

            overviewBatteryPowered = node.HasBatteryLevel && node.BatteryLevel > 100;
            if (node.HasBatteryLevel && node.BatteryLevel <= 100)
            {
                overviewBatteryPercent = node.BatteryLevel;
                overviewBattery.Text = "NODE " + node.BatteryLevel.ToString() + "%";
            }
            else if (overviewBatteryPowered)
            {
                overviewBatteryPercent = 100;
                overviewBattery.Text = "NODE AC";
            }
            else if (node.HasVoltage)
            {
                overviewBatteryPercent = -1;
                overviewBattery.Text = "NODE " + node.Voltage.ToString("0.0") + "V";
            }
            else
            {
                overviewBatteryPercent = -1;
                overviewBattery.Text = "NODE --";
            }
            overviewBattery.ForeColor = BatteryPercentColor(overviewBatteryPercent, overviewBatteryPowered);
            overviewBatteryIcon.Invalidate();
        }

        private void UpdateOverviewBatteryFromTelemetry(TelemetryInfo telemetry)
        {
            if (telemetry == null)
            {
                UpdateOverviewBatteryUnknown();
                return;
            }
            string battery = telemetry.Get("Battery");
            string voltage = telemetry.Get("Voltage");
            if (battery.Length > 0)
            {
                string raw = battery.Replace("%", "").Trim();
                int value;
                if (TryParseInt32(raw, out value))
                {
                    overviewBatteryPowered = value > 100;
                    overviewBatteryPercent = overviewBatteryPowered ? 100 : value;
                    overviewBattery.Text = overviewBatteryPowered ? "NODE AC" : "NODE " + value.ToString() + "%";
                    overviewBattery.ForeColor = BatteryPercentColor(overviewBatteryPercent, overviewBatteryPowered);
                    overviewBatteryIcon.Invalidate();
                    return;
                }
                overviewBattery.Text = "NODE " + Shorten(battery, 4);
            }
            else if (voltage.Length > 0)
            {
                overviewBatteryPercent = -1;
                overviewBatteryPowered = false;
                overviewBattery.Text = "NODE " + Shorten(voltage, 4);
            }
            else
            {
                UpdateOverviewBatteryUnknown();
                return;
            }
            overviewBattery.ForeColor = BatteryPercentColor(overviewBatteryPercent, overviewBatteryPowered);
            overviewBatteryIcon.Invalidate();
        }

        private void LowBatteryVoltageChanged(object sender, EventArgs e)
        {
            RefreshBatteryDisplays();
        }

        private void RefreshBatteryDisplays()
        {
            int i;
            for (i = 0; i < nodes.Items.Count; i++)
            {
                ListViewItem row = nodes.Items[i];
                NodeRecord record = row.Tag as NodeRecord;
                if (record == null || record.Node == null) continue;
                NodeInfo node = record.Node;
                row.SubItems[3].Text = GetBatteryText(node);
                if (node.Number == radio.LocalNodeNumber && (node.HasBatteryLevel || node.HasVoltage))
                    UpdateOverviewBattery(node);
            }
            if (nodes.SelectedIndices.Count > 0)
            {
                NodeRecord selected = nodes.Items[nodes.SelectedIndices[0]].Tag as NodeRecord;
                if (selected != null && selected.Node != null) ShowNodeDetails(selected.Node);
            }
        }

        private void ExitClick(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Exit MeshPDA-CE?", "MeshPDA-CE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;

            shuttingDown = true;
            StopMeshCoreRawSession(false);
            radio.Stop();
            Application.Exit();
            Close();
        }

        private void RadioStatusChanged(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                // Capture the payload independently of the runtime's EventHandler
                // invocation arguments, which may be replaced by EventArgs.Empty.
                BeginInvoke(new EventHandler(delegate(object ignored, EventArgs unused) { RadioStatusChanged(sender, e); }));
                return;
            }
            RadioStatusEventArgs change = e as RadioStatusEventArgs;
            if (activeProtocol != ProtocolMeshtastic || change == null || change.SessionId != radio.SessionId) return;
            PollMeshtasticDelivery();
            if (IsRadioOfflineStatus(change.Status)) EndMeshtasticDelivery();
            if(devMtSession!=change.SessionId){devMtSession=change.SessionId;meshtasticNodeDbReported=meshtasticNodeDbParsed=meshtasticNodeDbInvalid=0;meshtasticConfigurationLoaded=false;}
            AddDevEvent(change.Status);
            if (change.Status == "Connected, loading configuration" || change.Status == "Config requested")
                BeginMeshtasticConfiguration();
            ObserveNodeCleanupStatus(change.Status);
            status.Text = change.Status;
            AppendRawLog("STATUS session=" + change.SessionId.ToString() + " " + change.Status);
            UpdateOverviewStatus(change.Status);
            UpdateChatChannelInfo();
            UpdateReconnectNotice(change.Status);
            UpdateMeshtasticChannelActions();
        }

        private void UpdateOverviewStatus(string value)
        {
            connectSessionStatus.Text = status.Text;
            if (value == null) value = "";
            if(CurrentBridgeHealth())
            {
                bool verified=activeProtocol==ProtocolMeshCore?meshCoreRawVerified && !meshCoreWaitingForNode:radio.IsConnected;
                if(bridgeHealth.Expired(Environment.TickCount))SetOverviewState("OFF",uiRed);
                else if(bridgeHealth.Link==1 && bridgeHealth.Node==6 && verified)SetOverviewState("ON",uiGreen);
                else SetOverviewState("WAIT",uiYellow);
                return;
            }
            if (activeProtocol == ProtocolMeshCore && meshCoreRawStream != null)
            {
                if (meshCoreWaitingForNode)
                    SetOverviewState(bridgeNodeState.State == 0 ? "OFF" : "WAIT", bridgeNodeState.State == 0 ? uiRed : uiYellow);
                else if (meshCoreRawVerified) SetOverviewState("ON", uiGreen);
                else SetOverviewState("WAIT", uiYellow);
                return;
            }
            if (IsRadioOfflineStatus(value))
            {
                SetOverviewState("OFF", uiRed);
            }
            else if (IsRadioConnectingStatus(value))
            {
                SetOverviewState("RCN", uiYellow);
            }
            else if (IsRadioOnlineStatus(value))
            {
                SetOverviewState("ON", uiGreen);
            }
        }

        private static bool IsRadioOfflineStatus(string value)
        {
            if (value == null) return true;
            string text = value.ToLower();
            return text.IndexOf("connection failed") >= 0 || text.IndexOf("disconnected") >= 0;
        }

        private static bool IsRadioConnectingStatus(string value)
        {
            if (value == null) return false;
            string text = value.ToLower();
            return text.IndexOf("connecting") >= 0;
        }

        private static bool IsRadioOnlineStatus(string value)
        {
            if (value == null) return false;
            string text = value.ToLower();
            if (text.IndexOf("disconnected") >= 0 || text.IndexOf("failed") >= 0) return false;
            if (text.IndexOf("connected") >= 0) return true;
            if (text.IndexOf("loading") >= 0) return true;
            if (text.IndexOf("synced") >= 0) return true;
            if (text.IndexOf("accepted") >= 0) return true;
            if (text.IndexOf("sent") >= 0) return true;
            if (text.IndexOf("requested") >= 0) return true;
            return false;
        }

        private void SetOverviewState(string text, Color color)
        {
            overviewStatus.Text = text;
            overviewStatus.BackColor = uiInputBg;
            overviewStatus.ForeColor = color;
            overviewStatusDot.Invalidate();
        }

        private void CloseReconnectClick(object sender, EventArgs e)
        {
            reconnectNoticeDismissed = true;
            reconnectPanel.Visible = false;
            devReconnectShown=false;devLayoutDirty=true;
        }

        private void ShowReconnectNotice(string text)
        {
            if (reconnectNoticeDismissed) return;
            reconnectText.Text = text;
            devReconnectShown=true;devLayoutDirty=true;
        }

        private void UpdateReconnectNotice(string value)
        {
            if (value == null) return;
            if (IsRadioOnlineStatus(value))
            {
                HideReconnectNotice();
                return;
            }

            if (value.IndexOf("Connection failed") >= 0)
            {
                expectingRadioRestart = true;
                ShowReconnectNotice(GetConnectMode() == 2 || GetConnectMode() == 3 || GetConnectMode() == 6 ?
                    "Bridge session ended. Use Connect to open a new bridge data session." :
                    "Connection lost. Reconnecting automatically...");
            }
            else if (expectingRadioRestart && value.IndexOf("Connecting") >= 0)
            {
                ShowReconnectNotice("Radio is restarting or offline. Reconnecting...");
            }
            else if (expectingRadioRestart && value.IndexOf("loading") >= 0)
            {
                ShowReconnectNotice("Radio found. Loading configuration...");
            }
        }

        private void HideReconnectNotice()
        {
            expectingRadioRestart = false;
            reconnectNoticeDismissed = false;
            reconnectPanel.Visible = false;
            devReconnectShown=false;devLayoutDirty=true;
        }

        private void RadioItemReceived(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new EventHandler(delegate(object ignored, EventArgs unused) { RadioItemReceived(sender, e); }));
                return;
            }
            FromRadioEventArgs received = e as FromRadioEventArgs;
            if (activeProtocol != ProtocolMeshtastic || received == null || received.SessionId != radio.SessionId) return;
            FromRadioItem item = received.Item;
            if (item == null) return;
            ObserveMeshtasticDelivery(item, received.SessionId);
            protocolStoreDirty = true;
            if (item.Kind == FromRadioKind.MyInfo) meshtasticConfigurationLoaded = false;
            if (item.Kind == FromRadioKind.ConfigComplete && item.Number == radio.ConfigurationNonce){meshtasticConfigurationLoaded = true;RefreshMeshtasticPositionPrivacy();}
            if(item.Kind==FromRadioKind.ConfigComplete && item.Number==radio.ConfigurationNonce)AddDevEvent("Configuration synchronization complete");
            string rxDescription = "RX session=" + received.SessionId.ToString() + " len=" + received.PayloadLength.ToString() +
                " " + item.Kind.ToString() + " variant=" + item.FromRadioVariant + " !" + item.Number.ToString("x8");
            if (item.PortNum >= 0) rxDescription += " port=" + MeshtasticCodec.PortNumName(item.PortNum) + "(" + item.PortNum.ToString() + ")";
            if (item.PacketId != 0) rxDescription += " packet_id=" + item.PacketId.ToString("x8");
            if (item.Kind == FromRadioKind.TextMessage) rxDescription += " to=!" + item.ToNode.ToString("x8") + " channel=" + item.ChannelIndex.ToString();
            AppendRawLog(rxDescription);
            if (item.Kind == FromRadioKind.MyInfo)
            {
                meshtasticNodeDbReported = (int)item.ExpectedNodeCount;
                localNode.Text = "Local node: !" + item.Number.ToString("x8") + "  (nodes: " + item.ExpectedNodeCount.ToString() + ")";
                UpdateDevLocalInfo();
                HideReconnectNotice();
            }
            else if (item.Kind == FromRadioKind.Node && item.Node != null)
            {
                meshtasticLastNodeRx = DateTime.Now;
                if (item.Node.Number == 0)
                {
                    meshtasticNodeDbInvalid++;
                    AppendRawLog("RX Node !00000000 ignored");
                    UpdateDevLocalInfo();
                    return;
                }
                meshtasticNodeDbParsed++;
                ApplyMeshtasticNodePacket(item.Node, false);
            }
            else if ((item.Kind == FromRadioKind.UserInfo || item.Kind == FromRadioKind.Position) && item.Node != null)
            {
                if (item.Node.Number == 0)
                {
                    AppendRawLog("RX " + item.Kind.ToString() + " from !00000000 ignored");
                    return;
                }
                meshtasticLastNodeRx = DateTime.Now;
                ApplyMeshtasticNodePacket(item.Node, true);
            }
            else if (item.Kind == FromRadioKind.Telemetry && item.Telemetry != null && (telemetryEnabled.Checked || telemetryRequestWait!=null))
            {
                UpdateChannelStats(item);
                UpsertTelemetry(item.Number, item.Telemetry, item.HasRssi, item.Rssi, item.HasSnr, item.Snr);
                ObserveMeshtasticTelemetry(item);
            }
            else if(item.Kind==FromRadioKind.TelemetryRequest)ObserveMeshtasticTelemetryRequest(item);
            else if (item.Kind == FromRadioKind.TextMessage && item.Text != null)
            {
                UpdateChannelStats(item);
                bool isPrivate = item.ToNode != 0 && item.ToNode != 0xffffffff;
                if (isPrivate) HandleIncomingPrivate(item.Number);
                ChatMessage message = AddChatLine("!" + item.Number.ToString("x8") + (isPrivate ? " -> DM: " : " -> CH: ") + item.Text, item.Number, isPrivate);
                int receivedChannel = item.HasChannelIndex ? item.ChannelIndex : 0;
                message.ChannelTag = receivedChannel >= 0 && receivedChannel <= 7 ? MeshtasticChatRoute.Tag(receivedChannel) : "mt:unknown";
                message.Reception = MessageReceptionInfo.FromMeshtastic(item);
                MaybeAutoReply(item.Number, item.ToNode, item.Text);
            }
            else if (item.Kind == FromRadioKind.UnsupportedText)
            {
                status.Text = "Compressed Meshtastic text received; decompression is not supported.";
                AppendRawLog("MT compressed text not displayed or auto-answered; see protocol review notes.");
            }
            else if (item.Kind == FromRadioKind.Channel && item.Channel != null)
            {
                UpsertChannel(item.Channel);
            }
            else if (item.Kind == FromRadioKind.AdminChannel && item.Channel != null)
            {
                UpsertChannel(item.Channel);
            }
            else if (item.Kind == FromRadioKind.Config && item.Config != null)
            {
                ApplyRadioConfigToSettings(item.Config);
            }
        }

        private void ApplyMeshtasticNodePacket(NodeInfo incoming, bool markHeardNow)
        {
            if (incoming == null || incoming.Number == 0) return;
            NodeInfo node = MergeMeshtasticNodeData(incoming);
            if (markHeardNow)
                node.LastHeard = unchecked((uint)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds));
            UpsertNode(node);
            if (node.Number == radio.LocalNodeNumber)
            {
                if (node.LongName.Length > 0) nodeLongName.Text = node.LongName;
                if (node.ShortName.Length > 0) nodeShortName.Text = node.ShortName;
            }
        }

        private NodeInfo MergeMeshtasticNodeData(NodeInfo incoming)
        {
            ListViewItem row = (ListViewItem)nodeItemsByNumber[incoming.Number];
            NodeRecord record = row == null ? null : row.Tag as NodeRecord;
            NodeInfo existing = record == null ? null : record.Node;
            NodeInfo merged = new NodeInfo();
            if (existing != null)
            {
                merged.Id = existing.Id;
                merged.IsNodeFavorite = existing.IsNodeFavorite; merged.HasNodeFavorite = existing.HasNodeFavorite;
                merged.LongName = existing.LongName;
                merged.ShortName = existing.ShortName;
                merged.Snr = existing.Snr; merged.HasSnr = existing.HasSnr;
                merged.LastHeard = existing.LastHeard;
                merged.HopsAway = existing.HopsAway; merged.HasHopsAway = existing.HasHopsAway;
                merged.LatitudeI = existing.LatitudeI; merged.LongitudeI = existing.LongitudeI; merged.HasPosition = existing.HasPosition;
                merged.BatteryLevel = existing.BatteryLevel; merged.HasBatteryLevel = existing.HasBatteryLevel;
                merged.Voltage = existing.Voltage; merged.HasVoltage = existing.HasVoltage;
            }
            merged.Number = incoming.Number;
            if (incoming.HasNodeFavorite) { merged.IsNodeFavorite = incoming.IsNodeFavorite; merged.HasNodeFavorite = true; }
            if (incoming.Id != null && incoming.Id.Length > 0) merged.Id = incoming.Id;
            if (incoming.LongName != null && incoming.LongName.Length > 0) merged.LongName = incoming.LongName;
            if (incoming.ShortName != null && incoming.ShortName.Length > 0) merged.ShortName = incoming.ShortName;
            if (incoming.HasSnr) { merged.Snr = incoming.Snr; merged.HasSnr = true; }
            if (incoming.LastHeard != 0) merged.LastHeard = incoming.LastHeard;
            if (incoming.HasHopsAway) { merged.HopsAway = incoming.HopsAway; merged.HasHopsAway = true; }
            if (incoming.HasPosition)
            {
                merged.LatitudeI = incoming.LatitudeI;
                merged.LongitudeI = incoming.LongitudeI;
                merged.HasPosition = true;
            }
            if (incoming.HasBatteryLevel) { merged.BatteryLevel = incoming.BatteryLevel; merged.HasBatteryLevel = true; }
            if (incoming.HasVoltage) { merged.Voltage = incoming.Voltage; merged.HasVoltage = true; }
            if (merged.Id == null || merged.Id.Length == 0) merged.Id = "!" + merged.Number.ToString("x8");
            return merged;
        }

        private void SelectReportedOption(ComboBox box, int value)
        {
            for (int i = 0; i < box.Items.Count; i++)
            {
                OptionItem option = box.Items[i] as OptionItem;
                if (option != null && option.Value == value) { box.SelectedIndex = i; return; }
            }
            // Future firmware values must not look like the previous node's setting.
            AddOption(box, "Unknown (" + value.ToString() + ")", value);
            box.SelectedIndex = box.Items.Count - 1;
        }

        private void ApplyRadioConfigToSettings(RadioConfigInfo config)
        {
            if (config == null || !config.HasAny) return;
            bool loading=appPreferencesLoading;appPreferencesLoading=true;
            try{

            if (config.HasRole) SelectReportedOption(roleBox, config.Role);
            if (config.HasRegion) SelectReportedOption(regionBox, config.Region);
            if (config.HasModemPreset) SelectReportedOption(modemPresetBox, config.ModemPreset);
            if (config.HasHopLimit) SelectReportedOption(maxHopsBox, config.HopLimit);

            if (config.HasPositionBroadcastSecs)
            {
                // Protobuf zero selects the firmware's 15-minute default. It
                // never proves that sharing is disabled; channels do that.
                SelectNearestPositionInterval(config.PositionBroadcastSecs==int.MaxValue?0:config.PositionBroadcastSecs==0?900:config.PositionBroadcastSecs);
            }
            if (config.HasGpsUpdateInterval) SelectNearestGpsUpdateInterval(config.GpsUpdateInterval);
            if (config.HasSmartPosition) smartPositionEnabled.Checked = config.SmartPosition;
            if (config.HasGpsMode || config.HasFixedPosition) positionEnabled.Checked = config.GpsMode == 1 || config.FixedPosition;
            if (config.HasFixedPosition || config.HasGpsMode)
            {
                if (config.HasFixedPosition && config.FixedPosition) SelectOption(positionSourceBox, 1);
                else if (config.HasGpsMode && config.GpsMode != 1) SelectOption(positionSourceBox, 2);
                else SelectOption(positionSourceBox, 0);
            }

            }finally{appPreferencesLoading=loading;}
            RefreshMeshtasticPositionPrivacy();
            UpdateMemoryStatus("Radio config loaded " + DateTime.Now.ToString("HH:mm:ss"));
            AppendRawLog("CFG applied to SET");
        }

        private void RefreshMeshtasticPositionPrivacy()
        {
            if(activeProtocol!=ProtocolMeshtastic || !meshtasticConfigurationLoaded)return;
            bool shared=false,known=false;
            for(int i=0;i<8;i++){
                ChannelInfo channel=channelInfosByIndex[i] as ChannelInfo;
                if(channel==null || channel.Role==0)continue;
                if(!channel.HasPositionPrecision)return; // An absent snapshot is unknown.
                known=true;shared|=channel.PositionPrecision>0;
            }
            if(!known)return;
            bool loading=appPreferencesLoading;appPreferencesLoading=true;
            sharePositionToMesh.Checked=shared;appPreferencesLoading=loading;
        }

        private void SelectNearestGpsUpdateInterval(int seconds)
        {
            int[] values = new int[] { 30, 60, 300, 2147483647 };
            int best = values[0];
            long bestDiff = Math.Abs((long)seconds - best);
            int i;
            for (i = 1; i < values.Length; i++)
            {
                long diff = Math.Abs((long)seconds - values[i]);
                if (diff < bestDiff) { best = values[i]; bestDiff = diff; }
            }
            SelectOption(gpsUpdateIntervalBox, best);
        }

        private void SelectNearestPositionInterval(int seconds)
        {
            int[] values = new int[] { 0, 30, 60, 300, 900, 1800, 3600 };
            int best = values[0];
            int bestDiff = Math.Abs(seconds - best);
            int i;
            for (i = 1; i < values.Length; i++)
            {
                int diff = Math.Abs(seconds - values[i]);
                if (diff < bestDiff)
                {
                    best = values[i];
                    bestDiff = diff;
                }
            }
            SelectOption(positionIntervalBox, best);
        }

        private void UpsertTelemetry(uint nodeNumber, TelemetryInfo telemetry, bool hasRssi, int rssi, bool hasSnr, float snr)
        {
            ListViewItem row = (ListViewItem)nodeItemsByNumber[nodeNumber];
            NodeRecord record;
            if (row == null)
            {
                NodeInfo placeholder = new NodeInfo();
                placeholder.Number = nodeNumber;
                record = new NodeRecord();
                record.Node = placeholder;
                row = new ListViewItem(placeholder.DisplayName);
                row.SubItems.Add("-");
                row.SubItems.Add("-");
                row.SubItems.Add("-");
                row.SubItems.Add(DateTime.Now.ToString("HH:mm"));
                row.Tag = record;
                nodeItemsByNumber[nodeNumber] = row;
                nodes.Items.Add(row);
            }
            else
            {
                record = row.Tag as NodeRecord;
                if (record == null)
                {
                    record = new NodeRecord();
                    record.Node = new NodeInfo();
                    record.Node.Number = nodeNumber;
                    row.Tag = record;
                }
            }

            record.UpdateTelemetry(telemetry, hasRssi, rssi, hasSnr, snr);
            row.SubItems[4].Text = DateTime.Now.ToString("HH:mm");
            overviewNodes.Text = GetOverviewCountText();

            if (nodeNumber == radio.LocalNodeNumber)
            {
                if (telemetry.Get("Battery").Length > 0 || telemetry.Get("Voltage").Length > 0)
                    UpdateOverviewBatteryFromTelemetry(telemetry);
                UpdateDevLocalInfo();
            }

            if (nodes.SelectedIndices.Count > 0)
            {
                NodeRecord selected = nodes.Items[nodes.SelectedIndices[0]].Tag as NodeRecord;
                if (selected == record && record.Node != null) ShowNodeDetails(record.Node);
            }
            MarkNodeViewDirty();
            nodesCanvas.Invalidate();
        }

        private void UpsertNode(NodeInfo node)
        {
            ListViewItem row = (ListViewItem)nodeItemsByNumber[node.Number];
            NodeRecord record;
            if (row == null)
            {
                record = new NodeRecord();
                record.Update(node, localNodeInfo);
                row = new ListViewItem(node.DisplayName);
                row.SubItems.Add(node.SignalText);
                row.SubItems.Add(node.HopsText);
                row.SubItems.Add(GetBatteryText(node));
                row.SubItems.Add(node.LastHeardText);
                row.Tag = record;
                nodeItemsByNumber[node.Number] = row;
                nodes.Items.Add(row);
            }
            else
            {
                record = row.Tag as NodeRecord;
                if (record == null) record = new NodeRecord();
                record.Update(node, localNodeInfo);
                row.Text = node.DisplayName;
                row.SubItems[1].Text = node.SignalText;
                row.SubItems[2].Text = node.HopsText;
                row.SubItems[3].Text = GetBatteryText(node);
                row.SubItems[4].Text = node.LastHeardText;
                row.Tag = record;
            }

            if (node.Number == radio.LocalNodeNumber)
            {
                localNodeInfo = node;
                RecalculateDistances();
                AppendTrackLog(node);
                UpdateDevLocalInfo();
            }
            MarkNodeViewDirty();
            if (suppressNodeUiRefresh || loadingMeshCoreContactStore) return;
            overviewNodes.Text = GetOverviewCountText();
            if (node.Number == radio.LocalNodeNumber && (node.HasBatteryLevel || node.HasVoltage))
                UpdateOverviewBattery(node);
            if (selectedNodeRecord == record && nodeDetailMode == "Info") ShowNodeDetails(node);
            if (mapPanel.Visible && node.HasPosition) mapPanel.Invalidate();
            nodesCanvas.Invalidate();
        }

        private void NodeSelectedIndexChanged(object sender, EventArgs e)
        {
            if (nodes.SelectedIndices.Count == 0) return;
            ListViewItem row = nodes.Items[nodes.SelectedIndices[0]];
            NodeRecord record = row.Tag as NodeRecord;
            if (record != null && record.Node != null)
            {
                selectedNodeRecord = record;
                ShowNodeTab("Info");
            }
        }

        private void ShowNodeDetails(NodeInfo node)
        {
            ListViewItem row = (ListViewItem)nodeItemsByNumber[node.Number];
            NodeRecord record = row == null ? null : row.Tag as NodeRecord;
            if (record != null) selectedNodeRecord = record;

            string text = (activeProtocol == ProtocolMeshCore ? "CONTACT DETAIL" : "NODE DETAIL") + "\r\n";
            text += DetailRow(activeProtocol == ProtocolMeshCore ? "Contact ID" : "Node ID", GetEntityIdText(node));
            text += DetailRow("Name", node.DisplayName);
            text += DetailRow("Type", record == null ? NodeRoleText(node) : GetNodeEntityKind(record));
            text += DetailRow("Favorite", record != null && record.Favorite ? "YES" : "no");
            text += DetailRow("Seen", record == null ? node.LastHeardText : FormatRecordAge(record));
            if (record != null && record.LastMessageAt != DateTime.MinValue) text += DetailRow("Last msg", FormatRelativeTime(record.LastMessageAt));
            text += DetailRow(activeProtocol == ProtocolMeshCore ? "Path" : "Hops", GetPathText(node));
            if (activeProtocol == ProtocolMeshCore)
            {
                string route = GetPathText(node);
                text += DetailRow("Route", route);
                text += DetailRow("Reverse", ReverseRouteText(route));
            }
            if (record != null && record.HasBestRssi) text += DetailRow("RSSI", record.BestRssi.ToString() + " dBm");
            text += DetailRow("SNR", node.SignalText);
            text += DetailRow("Battery", GetBatteryBarsText(node) + " " + GetBatteryText(node) + " " + node.VoltageText);
            text += DetailRow("GPS", node.PositionText);
            if (record != null && record.HasBestDistance) text += DetailRow("Distance", FormatDistance(record.BestDistanceMeters));
            if (telemetryNodeEnabled.Checked && record != null && record.Telemetry.HasAny)
                text += "TELEMETRY\r\n" + AllTelemetryText(record.Telemetry);
            nodeDetails.Text = text;
        }

        private static string DetailRow(string label, string value)
        {
            if (value == null || value.Length == 0) value = "-";
            if (value.Length > 18) value = value.Substring(0, 18);
            string left = label + ":";
            while (left.Length < 10) left += " ";
            return left + value + "\r\n";
        }

        private string BuildTelemetryText(TelemetryInfo telemetry, int maxLines)
        {
            if (telemetry == null || !telemetry.HasAny) return "";
            string[] preferred = new string[] { "Temp", "Humidity", "Pressure", "Radiation", "Battery", "Voltage", "Channel", "Air TX", "CO2", "PM2.5 env", "PM10 env", "Lux", "Wind", "Rain 1h", "Soil Moist", "Uptime" };
            string text = "";
            int count = 0;
            int i;
            for (i = 0; i < preferred.Length && count < maxLines; i++)
            {
                string value = telemetry.Get(preferred[i]);
                if (value.Length == 0) continue;
                text += DetailRow(preferred[i], value);
                count++;
            }
            if (telemetry.LastTelemetry != DateTime.MinValue && count < maxLines)
            {
                text += DetailRow("Tel", telemetry.LastTelemetry.ToString("HH:mm"));
            }
            return text;
        }

        private void UpdateDevLocalInfo()
        {
            NodeInfo node = localNodeInfo;
            if (node == null || radio.LocalNodeNumber == 0)
            {
                if (activeProtocol == ProtocolMeshtastic)
                    devLocalInfo.Text = "Local node detail: waiting for data.\r\n\r\n" + BuildMeshtasticNodeDbDiagnostics();
                else
                    devLocalInfo.Text = "Local contact/detail: waiting for data.";
                if (activeProtocol == ProtocolMeshtastic) devTelemetry.Text = "";
                return;
            }

            ListViewItem row = (ListViewItem)nodeItemsByNumber[node.Number];
            NodeRecord record = row == null ? null : row.Tag as NodeRecord;
            string text = "LOCAL NODE\r\n";
            text += "ID: " + node.NumberText + "\r\n";
            text += "Name: " + node.DisplayName + "\r\n";
            text += "Short: " + node.ShortName + "\r\n";
            text += "GPS: " + node.PositionText + "\r\n";
            text += "Hops: " + node.HopsText + "  SNR: " + node.SignalText + "\r\n";
            if (record != null && record.HasBestRssi) text += "Best RSSI: " + record.BestRssi.ToString() + " dBm\r\n";
            text += "Battery: " + GetBatteryBarsText(node) + " " + GetBatteryText(node) + " " + node.VoltageText + "\r\n";
            text += "Last heard: " + node.LastHeardText;
            if (activeProtocol == ProtocolMeshtastic) text += "\r\n\r\n" + BuildMeshtasticNodeDbDiagnostics();
            devLocalInfo.Text = text;

            if (record != null && record.Telemetry.HasAny)
                devTelemetry.Text = "SENSORS / TELEMETRY\r\n" + BuildTelemetryLines(record.Telemetry);
            else
                devTelemetry.Text = "SENSORS / TELEMETRY\r\nNo telemetry yet.";
        }

        private string BuildMeshtasticNodeDbDiagnostics()
        {
            string lastRx = meshtasticLastNodeRx == DateTime.MinValue ? "-" : meshtasticLastNodeRx.ToString("HH:mm:ss");
            return "NODEDB\r\n" +
                "Radio reported: " + meshtasticNodeDbReported.ToString() + "\r\n" +
                "Parsed: " + meshtasticNodeDbParsed.ToString() + "\r\n" +
                "Ignored zero/invalid: " + meshtasticNodeDbInvalid.ToString() + "\r\n" +
                "Last RX Node: " + lastRx;
        }

        private string BuildTelemetryLines(TelemetryInfo telemetry)
        {
            if (telemetry == null || !telemetry.HasAny) return "No telemetry yet.";
            string[] preferred = new string[] { "Battery", "Voltage", "Channel", "Air TX", "Temp", "Humidity", "Pressure", "Gas Resistance", "Radiation", "CO2", "PM1.0 env", "PM2.5 env", "PM10 env", "PM1.0 std", "PM2.5 std", "PM10 std", "Lux", "UV Lux", "IR Lux", "White Lux", "Wind", "Wind Dir", "Rain 1h", "Rain 24h", "Soil Moist", "Soil Temp", "Weight", "Distance", "Uptime", "Online Nodes", "Total Nodes", "Packets TX", "Packets RX", "Bad RX", "TX Dropped", "Heap Free" };
            Hashtable used = new Hashtable();
            string text = "";
            int i;
            for (i = 0; i < preferred.Length; i++)
            {
                string value = telemetry.Get(preferred[i]);
                if (value.Length == 0) continue;
                text += preferred[i] + ": " + value + "\r\n";
                used[preferred[i]] = true;
            }
            foreach (DictionaryEntry entry in telemetry.Values)
            {
                string key = entry.Key == null ? "" : entry.Key.ToString();
                if (key.Length == 0 || used[key] != null) continue;
                text += key + ": " + entry.Value.ToString() + "\r\n";
            }
            if (telemetry.LastTelemetry != DateTime.MinValue)
                text += "Last telemetry: " + telemetry.LastTelemetry.ToString("yyyy-MM-dd HH:mm:ss");
            return text;
        }

        private void RecalculateDistances()
        {
            if (localNodeInfo == null) return;
            int i;
            for (i = 0; i < nodes.Items.Count; i++)
            {
                NodeRecord record = nodes.Items[i].Tag as NodeRecord;
                if (record == null || record.Node == null) continue;
                double distance;
                if (NodeRecord.TryDistanceMeters(record.Node, localNodeInfo, out distance) && (!record.HasBestDistance || distance < record.BestDistanceMeters))
                {
                    record.BestDistanceMeters = distance;
                    record.HasBestDistance = true;
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            chatComposerTimer.Enabled=false;chatComposerTimer.Dispose();
            if(composerBuffer!=null){composerBuffer.Dispose();composerBuffer=null;}
            meshCoreContactStoreLoadTimer.Enabled = false;
            if (meshCoreContactStoreReader != null)
            {
                try { meshCoreContactStoreReader.Close(); } catch { }
                meshCoreContactStoreReader = null;
            }
            FlushMeshCoreContactStoreIfDirty();
            RestoreScreenMode();
            ClearMapTileCache();
            radio.Stop();
            if (protocolGuideImage != null)
            {
                protocolGuideImage.Dispose();
                protocolGuideImage = null;
            }
            foreach (DictionaryEntry entry in pictogramImages)
            {
                Image image = entry.Value as Image;
                if (image == null) continue;
                try { image.Dispose(); } catch { }
            }
            pictogramImages.Clear();
            int i;
            for (i = 0; i < embeddedImageStreams.Count; i++)
            {
                Stream stream = embeddedImageStreams[i] as Stream;
                if (stream == null) continue;
                try { stream.Close(); } catch { }
            }
            embeddedImageStreams.Clear();
            base.OnClosed(e);
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            devLayoutTimer.Enabled=false;
            if(devCanvasBuffer!=null){devCanvasBuffer.Dispose();devCanvasBuffer=null;}
            if(devRawLineBuffer!=null){devRawLineBuffer.Dispose();devRawLineBuffer=null;}
            if(devRawWindowBuffer!=null){devRawWindowBuffer.Dispose();devRawWindowBuffer=null;}
            if(nodesCanvasBuffer!=null){nodesCanvasBuffer.Dispose();nodesCanvasBuffer=null;}
            if(devHeadingFont!=null){devHeadingFont.Dispose();devHeadingFont=null;}
            bridgeHealthTimer.Enabled=false;
            SaveAppPreferences();
            appPreferenceTimer.Enabled = false;
            FlushProtocolState();
            protocolStoreTimer.Enabled = false;
            CloseMeshtasticStoreReader();
            CancelChatSenderHold();
            chatSenderHoldTimer.Dispose();
            if (chatSenderMenu != null) { chatSenderMenu.Dispose(); chatSenderMenu = null; }
            localGpsRefreshTimer.Enabled = false;
            ramTelemetryTimer.Enabled = false;
            meshCoreContactStoreLoadTimer.Enabled = false;
            HideTextKeyboard();
            keyboardLayoutTimer.Enabled = false;
            SaveSelectedBlePin();
            AppendRawLog("APP closing");
            try { StopMeshCoreRawSession(false); } catch { }
            CloseBridgeBtCommandPort();
            if (meshCoreContactStoreReader != null)
            {
                try { meshCoreContactStoreReader.Close(); } catch { }
                meshCoreContactStoreReader = null;
            }
            loadingMeshCoreContactStore = false;
            FlushMeshCoreContactStoreIfDirty();
            RestoreScreenMode();
            if (shuttingDown) radio.Stop();
            base.OnClosing(e);
        }

        private void RestoreScreenMode()
        {
            try
            {
                if (screenFullScreenApplied)
                    SHFullScreen(Handle, SHFS_SHOWTASKBAR | SHFS_SHOWSIPBUTTON | SHFS_SHOWSTARTICON);
            }
            catch { }
            screenFullScreenApplied = false;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (textKeyboardOpen && e.KeyCode == Keys.Escape)
            { HideTextKeyboard(); FocusAfterKeyboard(); e.Handled = true; return; }
            if(HandleComposerKey(e.KeyData)){e.Handled=true;return;}
            if (activeTextBox != null && activeTextBox.Focused && !activeTextBox.ReadOnly &&
                !(activeTextBox == chatInput && CanNavigateChatHistory()))
            {
                if (e.KeyCode == Keys.Return && !activeTextBox.Multiline)
                { KeyboardDoneClick(this, EventArgs.Empty); e.Handled = true; return; }
                base.OnKeyDown(e); return;
            }
            if(devPanel.Visible && HandleDevArrow(e.KeyCode)){e.Handled=true;return;}
            if (CanNavigateChatHistory())
            {
                int page = Math.Max(40, GetChatCanvasVisibleHeight() - 24);
                if (e.KeyCode == Keys.Up) { ScrollChatBy(72); e.Handled = true; return; }
                if (e.KeyCode == Keys.Down) { ScrollChatBy(-72); e.Handled = true; return; }
                if (e.KeyCode == Keys.PageUp) { ScrollChatBy(page); e.Handled = true; return; }
                if (e.KeyCode == Keys.PageDown) { ScrollChatBy(-page); e.Handled = true; return; }
                if (e.KeyCode == Keys.Home) { ScrollChatBy(GetChatContentHeight()); e.Handled = true; return; }
                if (e.KeyCode == Keys.End) { ResetChatScrollToLatest(); e.Handled = true; return; }
                if (e.KeyCode == Keys.Left) { MoveChatConversation(-1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Right) { MoveChatConversation(1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Return && activeProtocol == ProtocolMeshCore && (activeChatTab == 0 || activeChatTab == 2))
                { ChatChannelPickerClick(this, EventArgs.Empty); e.Handled = true; return; }
            }
            if (mapPanel.Visible)
            {
                if (e.KeyCode == Keys.Left) { PanMapPixels(-80, 0); e.Handled = true; return; }
                if (e.KeyCode == Keys.Right) { PanMapPixels(80, 0); e.Handled = true; return; }
                if (e.KeyCode == Keys.Up) { PanMapPixels(0, -80); e.Handled = true; return; }
                if (e.KeyCode == Keys.Down) { PanMapPixels(0, 80); e.Handled = true; return; }
                if (e.KeyCode == Keys.Return) { MapLocateClick(this, EventArgs.Empty); e.Handled = true; return; }
            }
            if (nodesPanel.Visible)
            {
                if (IsNodeDetailPageOpen())
                {
                    if (e.KeyCode == Keys.Up) { ScrollMeshCoreContactDetailBy(-72); e.Handled = true; return; }
                    if (e.KeyCode == Keys.Down) { ScrollMeshCoreContactDetailBy(72); e.Handled = true; return; }
                    if (e.KeyCode == Keys.Left) { MoveMeshCoreContactDetailAction(-1); e.Handled = true; return; }
                    if (e.KeyCode == Keys.Right) { MoveMeshCoreContactDetailAction(1); e.Handled = true; return; }
                    if (e.KeyCode == Keys.Return) { ActivateMeshCoreContactDetailAction(meshCoreContactDetailSelectedAction); e.Handled = true; return; }
                    if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape) { CloseMeshCoreContactDetail(); e.Handled = true; return; }
                }
                if (e.KeyCode == Keys.Up) { MoveNodeSelection(-1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Down) { MoveNodeSelection(1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Return) { ToggleSelectedNodeExpanded(); e.Handled = true; return; }
                if (e.KeyCode == Keys.Left) { MoveNodeTab(-1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Right) { MoveNodeTab(1); e.Handled = true; return; }
            }
            if (settingsPanel.Visible)
            {
                // Preserve native keys after the user focuses an actual setting
                // (combo, checkbox or action button), rather than a menu header.
                foreach(Control setting in settingsPanel.Controls)if(setting.Focused && !settingsSectionLabels.Contains(setting)){base.OnKeyDown(e);return;}
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Left) { MoveSettingsSection(-1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Right) { MoveSettingsSection(1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Return) { EnsureSettingsSectionOpen(); e.Handled = true; return; }
            }
            if (channelPanel.Visible && activeProtocol == ProtocolMeshCore)
            {
                if (e.KeyCode == Keys.Up) { MoveMeshCoreChannelSelection(-1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Down) { MoveMeshCoreChannelSelection(1); e.Handled = true; return; }
                if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Right) { OpenMeshCoreChannel(SelectedMeshCoreHashtag()); e.Handled = true; return; }
                if (e.KeyCode == Keys.Left) { ShowPanel(nodesPanel); e.Handled = true; return; }
            }
            base.OnKeyDown(e);
        }

        private void MoveMeshCoreChannelSelection(int delta)
        {
            int count = GetMeshCoreChannelCount();
            if (count <= 0) return;
            int index = GetSelectedMeshCoreChannelIndex();
            index += delta;
            if (index < 0) index = 0;
            if (index >= count) index = count - 1;
            SetSelectedMeshCoreChannelByIndex(index);
            EnsureMeshCoreChannelVisible(index);
            RefreshMeshCoreChannelDetails();
            meshCoreChannelsPanel.Invalidate();
        }

        private int GetSelectedMeshCoreChannelIndex()
        {
            string selected = NormalizeMeshCoreHashtag(selectedMeshCoreChannel);
            if (selected.Length == 0) return 0;
            int i;
            for (i = 0; i < meshCoreHashtags.Count; i++)
                if (String.Compare(meshCoreHashtags[i].ToString(), selected, true) == 0) return i + 1;
            return 0;
        }

        private void SetSelectedMeshCoreChannelByIndex(int index)
        {
            if (index <= 0)
            {
                selectedMeshCoreChannel = "";
                return;
            }
            int hashtagIndex = index - 1;
            if (hashtagIndex >= 0 && hashtagIndex < meshCoreHashtags.Count)
                selectedMeshCoreChannel = meshCoreHashtags[hashtagIndex].ToString();
        }

        private void EnsureMeshCoreChannelVisible(int index)
        {
            int rowTop = MeshCoreChannelListTop + index * MeshCoreChannelRowHeight;
            int rowBottom = rowTop + MeshCoreChannelRowHeight;
            if (rowTop - meshCoreChannelScrollOffset < MeshCoreChannelListTop)
                meshCoreChannelScrollOffset = rowTop - MeshCoreChannelListTop;
            if (rowBottom - meshCoreChannelScrollOffset > meshCoreChannelsPanel.Height - 4)
                meshCoreChannelScrollOffset = rowBottom - (meshCoreChannelsPanel.Height - 4);
            int max = GetMeshCoreChannelMaxScroll();
            if (meshCoreChannelScrollOffset < 0) meshCoreChannelScrollOffset = 0;
            if (meshCoreChannelScrollOffset > max) meshCoreChannelScrollOffset = max;
        }

        private void MoveNodeSelection(int delta)
        {
            ArrayList viewRows = GetNodeViewRecords();
            if (viewRows.Count == 0) return;
            int index = GetSelectedNodeViewIndex(viewRows);
            if (index < 0) index = 0;
            else index += delta;
            if (index < 0) index = 0;
            if (index >= viewRows.Count) index = viewRows.Count - 1;
            selectedNodeRecord = viewRows[index] as NodeRecord;
            SelectNodeRecord(selectedNodeRecord);
            EnsureNodeVisible(index);
            nodesCanvas.Invalidate();
        }

        private static string ReverseRouteText(string route)
        {
            if (route == null || route.Length == 0) return "-";
            if (route.IndexOf("->") < 0) return route;
            ArrayList pieces = new ArrayList();
            int start = 0, separator;
            while ((separator = route.IndexOf("->", start)) >= 0)
            { pieces.Add(route.Substring(start, separator - start)); start = separator + 2; }
            pieces.Add(route.Substring(start));
            string[] parts = (string[])pieces.ToArray(typeof(string));
            string text = "";
            int i;
            for (i = parts.Length - 1; i >= 0; i--)
            {
                string part = parts[i] == null ? "" : parts[i].Trim();
                if (part.Length == 0) continue;
                if (text.Length > 0) text += " -> ";
                text += part;
            }
            return text.Length == 0 ? route : text;
        }

        private int GetSelectedNodeViewIndex(ArrayList viewRows)
        {
            if (viewRows == null) return -1;
            int i;
            for (i = 0; i < viewRows.Count; i++)
                if (viewRows[i] == selectedNodeRecord) return i;
            return -1;
        }

        private void EnsureNodeVisible(int index)
        {
            ArrayList viewRows = GetNodeViewRecords();
            if (index < 0 || index >= viewRows.Count) return;
            int top = HitTestNodeCardTop(index);
            int height = NodeCardHeight;
            NodeRecord record = viewRows[index] as NodeRecord;
            height += GetNodeInlineDetailHeight(record);
            int listTop = GetNodeListTop();
            int viewTop = nodeListScrollOffset + listTop;
            int viewBottom = nodeListScrollOffset + nodesCanvas.Height - 4;
            if (top < viewTop) nodeListScrollOffset = top - listTop;
            else if (top + height > viewBottom) nodeListScrollOffset = top + height - nodesCanvas.Height + 12;
            int max = GetNodeMaxScroll();
            if (nodeListScrollOffset < 0) nodeListScrollOffset = 0;
            if (nodeListScrollOffset > max) nodeListScrollOffset = max;
        }

        private void ToggleSelectedNodeExpanded()
        {
            NodeRecord record = GetSelectedNodeRecord();
            if (record == null) return;
            if (expandedNodeRecord == record) expandedNodeRecord = null;
            else { expandedNodeRecord = record; nodeDetailMode = "Info"; }
            MarkNodeViewDirty();
            EnsureNodeVisible(GetSelectedNodeViewIndex(GetNodeViewRecords()));
            nodesCanvas.Invalidate();
        }

        private void MoveNodeTab(int delta)
        {
            string[] modes = new string[] { "Info", "Msg", "Ping" };
            int index = 0;
            int i;
            for (i = 0; i < modes.Length; i++) if (modes[i] == nodeDetailMode) index = i;
            index += delta;
            if (index < 0) index = 0;
            if (index >= modes.Length) index = modes.Length - 1;
            nodeDetailMode = modes[index];
            if (expandedNodeRecord == null) expandedNodeRecord = GetSelectedNodeRecord();
            MarkNodeViewDirty();
            nodesCanvas.Invalidate();
        }

        private void MoveSettingsSection(int delta)
        {
            RefreshSettingsSelection();
            int index=GetSettingsSectionIndex(selectedSettingsSection);
            if(index<0)return;
            for(int next=index+delta;next>=0 && next<settingsSectionLabels.Count;next+=delta){
                Control control=(Control)settingsSectionLabels[next];string title=control.Tag as string;
                if(!IsSettingsSectionRendered(title))continue;
                selectedSettingsSection=title;RefreshSettingsSelection();
                // Moving the selection should stay cheap. Leave expansion and
                // layout alone while the user steps through settings with the keys.
                object topValue=settingsSectionTop[title];
                if(topValue is int){int top=(int)topValue,scroll=Math.Abs(settingsPanel.AutoScrollPosition.Y);
                    if(top<scroll+4)TrySetSettingsScroll(Math.Max(0,top-4));
                    else if(top+control.Height>scroll+settingsPanel.ClientSize.Height-4)TrySetSettingsScroll(top+control.Height-settingsPanel.ClientSize.Height+4);
                }
                control.Focus();return;
            }
        }
        private void RefreshSettingsSelection()
        {
            if(GetSettingsSectionIndex(selectedSettingsSection)<0 || !IsSettingsSectionRendered(selectedSettingsSection)){
                selectedSettingsSection="";
                foreach(Control control in settingsSectionLabels){string title=control.Tag as string;if(IsSettingsSectionRendered(title)){selectedSettingsSection=title;break;}}
            }
            foreach(Control control in settingsSectionLabels){bool selected=(string)control.Tag==selectedSettingsSection;
                Color back=selected?uiBlue:uiPanel,fore=selected?uiAccentText:uiText;
                if(control.BackColor!=back)control.BackColor=back;if(control.ForeColor!=fore)control.ForeColor=fore;
            }
        }

        private int GetSettingsSectionIndex(string title)
        {
            int i;
            for (i = 0; i < settingsSectionLabels.Count; i++)
            {
                Control control = (Control)settingsSectionLabels[i];
                if (control.Tag != null && control.Tag.ToString() == title) return i;
            }
            return -1;
        }

        private void EnsureSettingsSectionOpen()
        {
            RefreshSettingsSelection();
            if(selectedSettingsSection.Length==0 || expandedSettingsSection==selectedSettingsSection)return;
            expandedSettingsSection=selectedSettingsSection;
            RefreshSettingsLayout(selectedSettingsSection);
        }
    }
}
