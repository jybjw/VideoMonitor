using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Configuration;
using System.Runtime.InteropServices;
using System.IO;
using System.Drawing.Drawing2D;
using System.Collections.Specialized;

namespace TerminalService
{
    public partial class MainForm : Form
    {
        private int panelLeftWidth,panelMidWidth;
        public static MainForm form1;
        //PTZ
        private ushort wZoomPos;
        //        private ushort wPanPos, wTiltPos, wZoomPos;
        private ushort wZoomPosMax, wZoomPosMin;
        private bool m_ptz;
        //        public int m_lUserID = -1;
        //        public int m_lRealHandle = -1;
        public int m_lChannel = 1;
        private bool bAuto = false;
        //        private uint iLastErr = 0;
        public int PreSetNo = 0;
        public CHCNetSDK.NET_DVR_PTZPOS m_struPtzCfg;
        public CHCNetSDK.NET_DVR_PTZSCOPE m_struPtzCfg1;
        //        public CHCNetSDK.NET_DVR_PRESET_NAME[] m_struPreSetCfg = new CHCNetSDK.NET_DVR_PRESET_NAME[300];

        //PTZ end

        //video start
        private bool m_bInitSDK = false;
        private uint iLastErr = 0;
        private int iListNum = 0;
        private int iChanNum = 0;
        private int iWindowIndex = 0;
        private int m_nCurIndex = -1;
        private int mSelectedIndex = 0;
        private bool[] m_bRecord = new bool[96];
        public  Int32[] m_lUserID = new Int32[96];
        private Int32[] m_lWindowHandle = new Int32[96];
        private Int32[] m_lRealHandle = new Int32[96];
        private PictureBox[] m_pRealPlayWnd = new PictureBox[96];
        private Rectangle[] m_videoform;

        private int m_iHeigh;
        private int m_iWidth;
        private int m_iWndNumRow;
        private int m_iWndNumCol;

        private string str1;
        private string str2;
        private Int32 i = 0;
        private Int32 m_lTree = 0;
        private string str;
        private long iSelIndex = 0;
        private uint dwAChanTotalNum = 0;
        private uint dwDChanTotalNum = 0;
        private Int32 m_lPort = -1;
        private IntPtr m_ptrRealHandle;
        private int[] iIPDevID = new int[96];
        public int[] iChannelNum = new int[96];

        private CHCNetSDK.REALDATACALLBACK RealData = null;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo;
        public CHCNetSDK.NET_DVR_IPPARACFG_V40 m_struIpParaCfgV40;
        public CHCNetSDK.NET_DVR_STREAM_MODE m_struStreamMode;
        public CHCNetSDK.NET_DVR_IPCHANINFO m_struChanInfo;
        public CHCNetSDK.NET_DVR_PU_STREAM_URL m_struStreamURL;
        public CHCNetSDK.NET_DVR_IPCHANINFO_V40 m_struChanInfoV40;
        private PlayCtrl.DECCBFUN m_fDisplayFun = null;
        public delegate void MyDebugInfo(string str);

        //video end

        private static string ServerIP;
        private static int ServerPort;
        private static string[] NvrIP;
        private static string[] NvrPort;
        private static string[] NvrUser;
        private static string[] NvrPassword;

        ToolTip toolTip1 = new ToolTip();

        //video start      
        public void DebugInfo(string str)
        {
            if (str.Length > 0)
            {
                str += "\n";
                Console.WriteLine(str);
            }
        }

        public void InfoIPChannel(Int32 l_lUserID)
        {
            uint dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40);

            IntPtr ptrIpParaCfgV40 = Marshal.AllocHGlobal((Int32)dwSize);
            Marshal.StructureToPtr(m_struIpParaCfgV40, ptrIpParaCfgV40, false);

            uint dwReturn = 0;
            int iGroupNo = 0;  //该Demo仅获取第一组64个通道，如果设备IP通道大于64路，需要按组号0~i多次调用NET_DVR_GET_IPPARACFG_V40获取

            if (!CHCNetSDK.NET_DVR_GetDVRConfig(l_lUserID, CHCNetSDK.NET_DVR_GET_IPPARACFG_V40, iGroupNo, ptrIpParaCfgV40, dwSize, ref dwReturn))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = "NET_DVR_GET_IPPARACFG_V40 failed, error code= " + iLastErr;
                //获取IP资源配置信息失败，输出错误号 Failed to get configuration of IP channels and output the error code
                DebugInfo(str);
            }
            else
            {
                DebugInfo("NET_DVR_GET_IPPARACFG_V40 succ!");

                m_struIpParaCfgV40 = (CHCNetSDK.NET_DVR_IPPARACFG_V40)Marshal.PtrToStructure(ptrIpParaCfgV40, typeof(CHCNetSDK.NET_DVR_IPPARACFG_V40));

                byte byStreamType = 0;
                uint iDChanNum = 64;

                if (dwDChanTotalNum < 64)
                {
                    iDChanNum = dwDChanTotalNum; //如果设备IP通道小于64路，按实际路数获取
                }

                for (i = 0; i < iDChanNum; i++)
                {
                    //iChannelNum[i + dwAChanTotalNum] = i + (int)m_struIpParaCfgV40.dwStartDChan;
                    iChannelNum[iChanNum++] = i + (int)m_struIpParaCfgV40.dwStartDChan;
                    byStreamType = m_struIpParaCfgV40.struStreamMode[i].byGetStreamType;

                    dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40.struStreamMode[i].uGetStream);
                    switch (byStreamType)
                    {
                        //目前NVR仅支持直接从设备取流 NVR supports only the mode: get stream from device directly
                        case 0:
                            IntPtr ptrChanInfo = Marshal.AllocHGlobal((Int32)dwSize);
                            Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrChanInfo, false);
                            m_struChanInfo = (CHCNetSDK.NET_DVR_IPCHANINFO)Marshal.PtrToStructure(ptrChanInfo, typeof(CHCNetSDK.NET_DVR_IPCHANINFO));

                            //列出IP通道 List the IP channel
                            ListIPChannel(i + 1, m_struChanInfo.byEnable, m_struChanInfo.byIPID, l_lUserID);
                            iIPDevID[i] = m_struChanInfo.byIPID + m_struChanInfo.byIPIDHigh * 256 - iGroupNo * 64 - 1;

                            Marshal.FreeHGlobal(ptrChanInfo);
                            break;
                        case 4:
                            IntPtr ptrStreamURL = Marshal.AllocHGlobal((Int32)dwSize);
                            Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrStreamURL, false);
                            m_struStreamURL = (CHCNetSDK.NET_DVR_PU_STREAM_URL)Marshal.PtrToStructure(ptrStreamURL, typeof(CHCNetSDK.NET_DVR_PU_STREAM_URL));

                            //列出IP通道 List the IP channel
                            ListIPChannel(i + 1, m_struStreamURL.byEnable, m_struStreamURL.wIPID, l_lUserID);
                            iIPDevID[i] = m_struStreamURL.wIPID - iGroupNo * 64 - 1;

                            Marshal.FreeHGlobal(ptrStreamURL);
                            break;
                        case 6:
                            IntPtr ptrChanInfoV40 = Marshal.AllocHGlobal((Int32)dwSize);
                            Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrChanInfoV40, false);
                            m_struChanInfoV40 = (CHCNetSDK.NET_DVR_IPCHANINFO_V40)Marshal.PtrToStructure(ptrChanInfoV40, typeof(CHCNetSDK.NET_DVR_IPCHANINFO_V40));

                            //列出IP通道 List the IP channel
                            ListIPChannel(i + 1, m_struChanInfoV40.byEnable, m_struChanInfoV40.wIPID, l_lUserID);
                            iIPDevID[i] = m_struChanInfoV40.wIPID - iGroupNo * 64 - 1;

                            Marshal.FreeHGlobal(ptrChanInfoV40);
                            break;
                        default:
                            break;
                    }
                }
            }
            Marshal.FreeHGlobal(ptrIpParaCfgV40);

        }
        public void ListIPChannel(Int32 iChanNo, byte byOnline, int byIPID, Int32 l_lUserID)
        {
            str1 = String.Format("IPCamera {0}", iChanNo);
            m_lTree++;

            if (byIPID == 0)
            {
                str2 = "X"; //通道空闲，没有添加前端设备 the channel is idle                  
            }
            else
            {
                if (byOnline == 0)
                {
                    str2 = "离线"; //通道不在线 the channel is off-line
                }
                else
                    str2 = "在线"; //通道在线 The channel is on-line
            }
            m_lUserID[iListNum++] = l_lUserID;
            listViewIPChannel.Items.Add(new ListViewItem(new string[] { str1, str2 }));//将通道添加到列表中 add the channel to the list
        }
        public void ListAnalogChannel(Int32 iChanNo, byte byEnable, Int32 l_lUserID)
        {
            str1 = String.Format("Camera {0}", iChanNo);
            m_lTree++;

            if (byEnable == 0)
            {
                str2 = "禁止"; //通道已被禁用 This channel has been disabled               
            }
            else
            {
                str2 = "启用"; //通道处于启用状态 This channel has been enabled
            }

            m_lUserID[iListNum++] = l_lUserID;
            listViewIPChannel.Items.Add(new ListViewItem(new string[] { str1, str2 }));//将通道添加到列表中 add the channel to the list
        }

        //解码回调函数
        private void DecCallbackFUN(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nReserved1, int nReserved2)
        {
            // 将pBuf解码后视频输入写入文件中（解码后YUV数据量极大，尤其是高清码流，不建议在回调函数中处理）
            if (pFrameInfo.nType == 3) //#define T_YV12	3
            {
                //    FileStream fs = null;
                //    BinaryWriter bw = null;
                //    try
                //    {
                //        fs = new FileStream("DecodedVideo.yuv", FileMode.Append);
                //        bw = new BinaryWriter(fs);
                //        byte[] byteBuf = new byte[nSize];
                //        Marshal.Copy(pBuf, byteBuf, 0, nSize);
                //        bw.Write(byteBuf);
                //        bw.Flush();
                //    }
                //    catch (System.Exception ex)
                //    {
                //        MessageBox.Show(ex.ToString());
                //    }
                //    finally
                //    {
                //        bw.Close();
                //        fs.Close();
                //    }
            }
        }

        public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        {
            //下面数据处理建议使用委托的方式
            MyDebugInfo AlarmInfo = new MyDebugInfo(DebugInfo);
            switch (dwDataType)
            {
                case CHCNetSDK.NET_DVR_SYSHEAD:     // sys head
                    if (dwBufSize > 0)
                    {
                        if (m_lPort >= 0)
                        {
                            return; //同一路码流不需要多次调用开流接口
                        }

                        //获取播放句柄 Get the port to play
                        if (!PlayCtrl.PlayM4_GetPort(ref m_lPort))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_GetPort failed, error code= " + iLastErr;
                            this.BeginInvoke(AlarmInfo, str);
                            break;
                        }

                        //设置流播放模式 Set the stream mode: real-time stream mode
                        if (!PlayCtrl.PlayM4_SetStreamOpenMode(m_lPort, PlayCtrl.STREAME_REALTIME))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "Set STREAME_REALTIME mode failed, error code= " + iLastErr;
                            this.BeginInvoke(AlarmInfo, str);
                        }

                        //打开码流，送入头数据 Open stream
                        if (!PlayCtrl.PlayM4_OpenStream(m_lPort, pBuffer, dwBufSize, 2 * 1024 * 1024))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_OpenStream failed, error code= " + iLastErr;
                            this.BeginInvoke(AlarmInfo, str);
                            break;
                        }


                        //设置显示缓冲区个数 Set the display buffer number
                        if (!PlayCtrl.PlayM4_SetDisplayBuf(m_lPort, 15))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_SetDisplayBuf failed, error code= " + iLastErr;
                            this.BeginInvoke(AlarmInfo, str);
                        }

                        //设置显示模式 Set the display mode
                        if (!PlayCtrl.PlayM4_SetOverlayMode(m_lPort, 0, 0/* COLORREF(0)*/)) //play off screen 
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_SetOverlayMode failed, error code= " + iLastErr;
                            this.BeginInvoke(AlarmInfo, str);
                        }

                        //设置解码回调函数，获取解码后音视频原始数据 Set callback function of decoded data
                        m_fDisplayFun = new PlayCtrl.DECCBFUN(DecCallbackFUN);
                        if (!PlayCtrl.PlayM4_SetDecCallBackEx(m_lPort, m_fDisplayFun, IntPtr.Zero, 0))
                        {
                            this.BeginInvoke(AlarmInfo, "PlayM4_SetDisplayCallBack fail");
                        }

                        //开始解码 Start to play                       
                        if (!PlayCtrl.PlayM4_Play(m_lPort, m_ptrRealHandle))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_Play failed, error code= " + iLastErr;
                            this.BeginInvoke(AlarmInfo, str);
                            break;
                        }
                    }
                    break;
                case CHCNetSDK.NET_DVR_STREAMDATA:     // video stream data
                    if (dwBufSize > 0 && m_lPort != -1)
                    {
                        for (int i = 0; i < 999; i++)
                        {
                            //送入码流数据进行解码 Input the stream data to decode
                            if (!PlayCtrl.PlayM4_InputData(m_lPort, pBuffer, dwBufSize))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_InputData failed, error code= " + iLastErr;
                                Thread.Sleep(2);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    break;
                default:
                    if (dwBufSize > 0 && m_lPort != -1)
                    {
                        //送入其他数据 Input the other data
                        for (int i = 0; i < 999; i++)
                        {
                            if (!PlayCtrl.PlayM4_InputData(m_lPort, pBuffer, dwBufSize))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_InputData failed, error code= " + iLastErr;
                                Thread.Sleep(2);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    break;
            }
        }

        //video end

        public MainForm()
        {
            InitializeComponent();
            form1 = this;

            // Set up the delays for the ToolTip.
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 1000;
            toolTip1.ReshowDelay = 500;
            // Force the ToolTip text to be displayed whether or not the form is active.
            toolTip1.ShowAlways = false;
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;

            //video start

            for (int i = 0; i < 16; i++)
            {
                m_bRecord[i] = false;
                m_lUserID[i] = -1;
                m_lWindowHandle[i] = -1;
                m_lRealHandle[i] = -1;
                m_pRealPlayWnd[i] = new PictureBox();
                m_pRealPlayWnd[i].Name = Convert.ToString(i);
                m_pRealPlayWnd[i].BackColor = SystemColors.ActiveCaptionText;
                m_pRealPlayWnd[i].Click += new System.EventHandler(this.RealPlayWnd_Click);
                m_pRealPlayWnd[i].DoubleClick += new System.EventHandler(this.RealPlayWnd_DoubleClick);
                panelVideo.Controls.Add(m_pRealPlayWnd[i]);
            }

            m_iWndNumRow = 2;
            m_iWndNumCol = 2;
            sortPictureBox();
            iWindowIndex = 0;
            SetActiveWnd(iWindowIndex);

            m_bInitSDK = CHCNetSDK.NET_DVR_Init();
            if (m_bInitSDK == false)
            {
                MessageBox.Show("NET_DVR_Init error!");
                return;
            }
            else
            {
                //保存SDK日志 To save the SDK log
                CHCNetSDK.NET_DVR_SetLogToFile(3, ".\\SdkLog\\", true);

                mSelectedIndex = 0;

                for (int i = 0; i < 64; i++)
                {
                    iIPDevID[i] = -1;
                    iChannelNum[i] = -1;
                }
            }

            //            RealPlayWnd.Width = 576;
            //            RealPlayWnd.Height = 324;


            //video end
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //获取Configuration对象
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //根据Key读取<add>元素的Value
            ServerIP = config.AppSettings.Settings["ServerIP"].Value;
            string port = config.AppSettings.Settings["ServerPort"].Value;
            ServerPort = Convert.ToInt32(port);
            string StationID = config.AppSettings.Settings["StationID"].Value;
            NvrIP= config.AppSettings.Settings["NvrIP"].Value.Split(',');
            NvrPort = config.AppSettings.Settings["NvrPort"].Value.Split(',');
            NvrUser = config.AppSettings.Settings["NvrUser"].Value.Split(',');
            NvrPassword = config.AppSettings.Settings["NvrPassword"].Value.Split(',');
            for(int i=0;i<NvrIP.Length;i++)
                NvrLogin(true, i);
        }




        private void btnQuit_Click(object sender, EventArgs e)
        {
            //停止预览
            for (int i = 0; i < 4; i++)
            {
                if (m_lRealHandle[i] >= 0)
                {
                    CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle[i]);
                    m_lRealHandle[i] = -1;
                }
            }

            CHCNetSDK.NET_DVR_Cleanup();

            this.Close();

            Application.Exit();

        }


        private void NvrLogin(bool login, int nvr)
        {
            if (login)
            {
                string DVRIPAddress = NvrIP[nvr]; //设备IP地址或者域名 Device IP
                Int16 DVRPortNumber = Convert.ToInt16(NvrPort[nvr]);//设备服务端口号 Device Port
                string DVRUserName = NvrUser[nvr];//设备登录用户名 User name to login
                string DVRPassword = NvrPassword[nvr];//设备登录密码 Password to login

                //登录设备 Login the device
                Int32 l_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo);
                if (l_lUserID < 0)
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_Login_V30 failed, error code= " + iLastErr; //登录失败，输出错误号 Failed to login and output the error code
                    DebugInfo(str);
                    return;
                }
                else
                {
                    //登录成功
                    DebugInfo("NET_DVR_Login_V30 succ!");

                    dwAChanTotalNum = (uint)DeviceInfo.byChanNum;
                    dwDChanTotalNum = (uint)DeviceInfo.byIPChanNum + 256 * (uint)DeviceInfo.byHighDChanNum;
                    if (dwDChanTotalNum > 0)
                    {
                        InfoIPChannel(l_lUserID);
                    }
                    for (i = 0; i < dwAChanTotalNum; i++)
                    {
                        ListAnalogChannel(i + 1, 1, l_lUserID);
                        iChannelNum[iChanNum++] = i + (int)DeviceInfo.byStartChan;
                    }
                }
            }
            return;

        }

        private void listViewIPChannel_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (listViewIPChannel.SelectedItems.Count > 0)
            {
                iSelIndex = listViewIPChannel.SelectedItems[0].Index;  //当前选中的行
            }
            Int32 l_lUserID = m_lUserID[(int)iSelIndex];
            getPtzRange(l_lUserID);
        }

        private void Preview1Channel(Int32 l_lUserID)
        {
            if (l_lUserID < 0)
            {
                MessageBox.Show("Please login the device firstly!");
                return;
            }

            if (m_bRecord[(int)iSelIndex])
            {
                MessageBox.Show("Please stop recording firstly!");
                return;
            }

            PictureBox RealPlayWnd = new PictureBox();
            RealPlayWnd = this.m_pRealPlayWnd[iWindowIndex];//预览窗口 live view window

            if (m_lRealHandle[(int)iSelIndex] < 0)
            {
                if (m_lWindowHandle[iWindowIndex] >= 0)
                {
                    //停止预览 Stop live view 
                    if (!CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle[m_lWindowHandle[iWindowIndex]]))
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = "NET_DVR_StopRealPlay failed, error code= " + iLastErr;
                        DebugInfo(str);
                        return;
                    }
                    m_lRealHandle[m_lWindowHandle[iWindowIndex]] = -1;
                    m_lWindowHandle[iWindowIndex] = -1;
                }
                CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
                lpPreviewInfo.hPlayWnd = RealPlayWnd.Handle;//预览窗口 live view window
                lpPreviewInfo.lChannel = iChannelNum[(int)iSelIndex];//预览的设备通道 the device channel number
                lpPreviewInfo.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
                lpPreviewInfo.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
                lpPreviewInfo.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
                lpPreviewInfo.dwDisplayBufNum = 15; //播放库显示缓冲区最大帧数

                IntPtr pUser = IntPtr.Zero;//用户数据 user data 

                if (mSelectedIndex == 0)
                {
                    //打开预览 Start live view 
                    m_lRealHandle[(int)iSelIndex] = CHCNetSDK.NET_DVR_RealPlay_V40(l_lUserID, ref lpPreviewInfo, null/*RealData*/, pUser);
                }
                else
                {
                    lpPreviewInfo.hPlayWnd = IntPtr.Zero;//预览窗口 live view window
                    m_ptrRealHandle = RealPlayWnd.Handle;
                    RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);//预览实时流回调函数 real-time stream callback function 
                    m_lRealHandle[(int)iSelIndex] = CHCNetSDK.NET_DVR_RealPlay_V40(l_lUserID, ref lpPreviewInfo, RealData, pUser);
                }

                if (m_lRealHandle[(int)iSelIndex] < 0)
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_RealPlay_V40 failed, error code= " + iLastErr; //预览失败，输出错误号 failed to start live view, and output the error code.
                    DebugInfo(str);
                    return;
                }
                else
                {
                    //预览成功
                    m_lWindowHandle[iWindowIndex] = (int)iSelIndex;
                    DebugInfo("NET_DVR_RealPlay_V40 succ!");
                }
            }
            else
            {
                //停止预览 Stop live view 
                if (!CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle[(int)iSelIndex]))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_StopRealPlay failed, error code= " + iLastErr;
                    DebugInfo(str);
                    return;
                }

                if ((mSelectedIndex == 1) && (m_lPort >= 0))
                {
                    if (!PlayCtrl.PlayM4_Stop(m_lPort))
                    {
                        iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                        str = "PlayM4_Stop failed, error code= " + iLastErr;
                        DebugInfo(str);
                    }
                    if (!PlayCtrl.PlayM4_CloseStream(m_lPort))
                    {
                        iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                        str = "PlayM4_CloseStream failed, error code= " + iLastErr;
                        DebugInfo(str);
                    }
                    if (!PlayCtrl.PlayM4_FreePort(m_lPort))
                    {
                        iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                        str = "PlayM4_FreePort failed, error code= " + iLastErr;
                        DebugInfo(str);
                    }
                    m_lPort = -1;
                }

                DebugInfo("NET_DVR_StopRealPlay succ!");
                m_lRealHandle[(int)iSelIndex] = -1;
                m_lWindowHandle[iWindowIndex] = -1;
                RealPlayWnd.Invalidate();//刷新窗口 refresh the window
            }
            return;
        }


        private void btnBMP_Click(object sender, EventArgs e)
        {
            if (m_lRealHandle[(int)iSelIndex] < 0)
            {
                DebugInfo("Please start live view firstly!"); //BMP抓图需要先打开预览
                return;
            }

            string sBmpPicFileName;
            //图片保存路径和文件名 the path and file name to save

            sBmpPicFileName = string.Format("photo\\{0}.bmp", DateTime.Now.ToString("yyyyMMddHHmmss"));

            if (mSelectedIndex == 0)
            {
                //BMP抓图 Capture a BMP picture
                if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle[(int)iSelIndex], sBmpPicFileName))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_CapturePicture failed, error code= " + iLastErr;
                    DebugInfo(str);
                    return;
                }
                else
                {
                    str = "NET_DVR_CapturePicture succ and the saved file is " + sBmpPicFileName;
                    DebugInfo(str);
                }
            }
            else
            {
                int iWidth = 0, iHeight = 0;
                uint iActualSize = 0;

                if (!PlayCtrl.PlayM4_GetPictureSize(m_lPort, ref iWidth, ref iHeight))
                {
                    iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                    str = "PlayM4_GetPictureSize failed, error code= " + iLastErr;
                    DebugInfo(str);
                    return;
                }

                uint nBufSize = (uint)(iWidth * iHeight) * 5;

                byte[] pBitmap = new byte[nBufSize];

                if (!PlayCtrl.PlayM4_GetBMP(m_lPort, pBitmap, nBufSize, ref iActualSize))
                {
                    iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                    str = "PlayM4_GetBMP failed, error code= " + iLastErr;
                    DebugInfo(str);
                }
                else
                {
                    FileStream fs = new FileStream(sBmpPicFileName, FileMode.Create);
                    fs.Write(pBitmap, 0, (int)iActualSize);
                    fs.Close();
                    str = "PlayM4_GetBMP succ and the saved file is " + sBmpPicFileName;
                    DebugInfo(str);
                }
            }
            return;
        }


        private void btnRecord_Click(object sender, EventArgs e)
        {
            //录像保存路径和文件名 the path and file name to save
            string sVideoFileName;
            sVideoFileName = "test.mp4";

            if (m_bRecord[(int)iSelIndex] == false)
            {
                //强制I帧 Make one key frame
                int lChannel = iChannelNum[(int)iSelIndex]; //通道号 Channel number
                CHCNetSDK.NET_DVR_MakeKeyFrame(m_lUserID[(int)iSelIndex], lChannel);

                //开始录像 Start recording
                if (!CHCNetSDK.NET_DVR_SaveRealData(m_lRealHandle[(int)iSelIndex], sVideoFileName))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_SaveRealData failed, error code= " + iLastErr;
                    DebugInfo(str);
                    return;
                }
                else
                {
                    DebugInfo("NET_DVR_SaveRealData succ!");
                    btnRecord.Text = "停止录像";
                    m_bRecord[(int)iSelIndex] = true;
                }
            }
            else
            {
                //停止录像 Stop recording
                if (!CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle[(int)iSelIndex]))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_StopSaveRealData failed, error code= " + iLastErr;
                    DebugInfo(str);
                    return;
                }
                else
                {
                    str = "NET_DVR_StopSaveRealData succ and the saved file is " + sVideoFileName;
                    DebugInfo(str);
                    btnRecord.Text = "录像";
                    m_bRecord[(int)iSelIndex] = false;
                }
            }
            return;
        }


        private void listViewIPChannel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int iCurChan = iChannelNum[(int)iSelIndex];
                if (iCurChan >= m_struIpParaCfgV40.dwStartDChan)
                {
                    if (DialogResult.OK == MessageBox.Show("是否配置该IP通道！", "配置提示", MessageBoxButtons.OKCancel))
                    {
                        IPChannelConfig dlg = new IPChannelConfig();
                        dlg.m_struIPParaCfgV40 = m_struIpParaCfgV40;
                        dlg.m_lUserID = m_lUserID[(int)iSelIndex];
                        int iCurChanIndex = iCurChan - (int)m_struIpParaCfgV40.dwStartDChan; //通道索引
                        int iCurIPDevIndex = iIPDevID[iCurChanIndex]; //设备ID索引
                        dlg.iIPDevIndex = iCurIPDevIndex;
                        dlg.iChanIndex = iCurChanIndex;
                        dlg.ShowDialog();
                    }
                }
                else
                {

                }
            }
            if (e.Button == MouseButtons.Left)
            {
                Preview1Channel(m_lUserID[(int)iSelIndex]);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //刷新通道列表
            listViewIPChannel.Items.Clear();
            iListNum = 0;
            iChanNum = 0;
            for (int i = 0; i < NvrIP.Length; i++)
                NvrLogin(true, i);
        }


        private void btnHistory_Click(object sender, EventArgs e)
        {
            recordWindow rec = new recordWindow();
            rec.ShowDialog();
        }


        private void pictureBoxUp_MouseDown(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.TILT_UP, 0, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxUp.Image = Image.FromFile("icon\\pushUp.png");
        }

        private void pictureBoxUp_MouseUp(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.TILT_UP, 1, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxUp.Image = Image.FromFile("icon\\popUp.png");
        }

        private void pictureBoxLeft_MouseDown(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.PAN_LEFT, 0, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxLeft.Image = Image.FromFile("icon\\pushLeft.png");
        }

        private void pictureBoxLeft_MouseUp(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.PAN_LEFT, 1, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxLeft.Image = Image.FromFile("icon\\popLeft.png");
        }

        private void pictureBoxDown_MouseDown(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.TILT_DOWN, 0, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxDown.Image = Image.FromFile("icon\\pushDown.png");
        }

        private void pictureBoxDown_MouseUp(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.TILT_DOWN, 1, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxDown.Image = Image.FromFile("icon\\popDown.png");
        }

        private void pictureBoxRight_MouseDown(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.PAN_RIGHT, 1, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxRight.Image = Image.FromFile("icon\\pushRight.png");
        }

        private void pictureBoxRight_MouseUp(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.TILT_DOWN, 0, (uint)comboBoxSpeed.SelectedIndex + 1);
            pictureBoxRight.Image = Image.FromFile("icon\\popRight.png");
        }

        private void pictureBoxCenter_Click(object sender, EventArgs e)
        {
            if (!m_ptz) return;
            if (!bAuto)
            {
                CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.PAN_AUTO, 0, (uint)comboBoxSpeed.SelectedIndex + 1);
                bAuto = true;
            }
            else
            {
                CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle[(int)iSelIndex], CHCNetSDK.PAN_AUTO, 1, (uint)comboBoxSpeed.SelectedIndex + 1);
                bAuto = false;
            }
        }

        private void pztEnable()
        {
            if (m_ptz)
            {
                pictureBoxUp.Image = Image.FromFile("icon\\popUp.png");
                pictureBoxDown.Image = Image.FromFile("icon\\popDown.png");
                pictureBoxLeft.Image = Image.FromFile("icon\\popLeft.png");
                pictureBoxRight.Image = Image.FromFile("icon\\popRight.png");
                pictureBoxCenter.Image = Image.FromFile("icon\\popCenter.png");
                btnZoomIn.Enabled = true;
                btnZoomOut.Enabled = true;
                comboBoxSpeed.Enabled = true;
            }
            else
            {
                pictureBoxUp.Image = Image.FromFile("icon\\dispopUp.png");
                pictureBoxDown.Image = Image.FromFile("icon\\dispopDown.png");
                pictureBoxLeft.Image = Image.FromFile("icon\\dispopLeft.png");
                pictureBoxRight.Image = Image.FromFile("icon\\dispopRight.png");
                pictureBoxCenter.Image = Image.FromFile("icon\\dispopCenter.png");
                btnZoomIn.Enabled = false;
                btnZoomOut.Enabled = false;
                comboBoxSpeed.Enabled = false;
            }
        }

        private void zoomSet()
        {
            while (true)
            {

                Int32 nSize = Marshal.SizeOf(m_struPtzCfg);
                IntPtr ptrPtzCfg = Marshal.AllocHGlobal(nSize);
                Marshal.StructureToPtr(m_struPtzCfg, ptrPtzCfg, false);

                if (!CHCNetSDK.NET_DVR_SetDVRConfig(m_lUserID[(int)iSelIndex], CHCNetSDK.NET_DVR_SET_PTZPOS, 1, ptrPtzCfg, (UInt32)nSize))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_SetDVRConfig failed, error code= " + iLastErr;
                    //设置POS参数失败
                    MessageBox.Show(str);
                    Marshal.FreeHGlobal(ptrPtzCfg);
                    return;
                }
                else
                {
                    MessageBox.Show("设置成功!");
                    Marshal.FreeHGlobal(ptrPtzCfg);
                    return;
                }

            }
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            m_struPtzCfg.wAction = 4;
            if (--wZoomPos < wZoomPosMin)
                wZoomPos = wZoomPosMin;
            m_struPtzCfg.wZoomPos = wZoomPos;
            zoomSet();
        }

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            m_struPtzCfg.wAction = 4;
            if (++wZoomPos > wZoomPosMax)
                wZoomPos = wZoomPosMax;
            m_struPtzCfg.wZoomPos = wZoomPos;
            zoomSet();
        }

        //video start PTZ
        private void getPtzRange(Int32 l_lUserID)
        {
            UInt32 dwReturn = 0;
            Int32 nSize = Marshal.SizeOf(m_struPtzCfg1);
            IntPtr ptrPtzCfg = Marshal.AllocHGlobal(nSize);
            Marshal.StructureToPtr(m_struPtzCfg1, ptrPtzCfg, false);

            //获取参数失败
            if (!CHCNetSDK.NET_DVR_GetDVRConfig(l_lUserID, CHCNetSDK.NET_DVR_GET_PTZSCOPE, -1, ptrPtzCfg, (UInt32)nSize, ref dwReturn))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = "NET_DVR_GetDVRConfig failed, error code= " + iLastErr;
                DebugInfo(str);
                m_ptz = false;
                return;
            }
            else
            {
                m_ptz = true;
                m_struPtzCfg1 = (CHCNetSDK.NET_DVR_PTZSCOPE)Marshal.PtrToStructure(ptrPtzCfg, typeof(CHCNetSDK.NET_DVR_PTZSCOPE));
                //成功获取显示ptz参数范围
                ushort wPanPosMax = Convert.ToUInt16(Convert.ToString(m_struPtzCfg1.wPanPosMax, 16));
                float WPanPosMax = wPanPosMax * 0.1f;
                ushort wTiltPosMax = Convert.ToUInt16(Convert.ToString(m_struPtzCfg1.wTiltPosMax, 16));
                float WTiltPosMax = wTiltPosMax * 0.1f;
                wZoomPosMax = Convert.ToUInt16(Convert.ToString(m_struPtzCfg1.wZoomPosMax, 16));
                float WZoomPosMax = wZoomPosMax * 0.1f;
                ushort wPanPosMin = Convert.ToUInt16(Convert.ToString(m_struPtzCfg1.wPanPosMin, 16));
                float WPanPosMin = wPanPosMin * 0.1f;
                ushort wTiltPosMin = Convert.ToUInt16(Convert.ToString(m_struPtzCfg1.wTiltPosMin, 16));
                float WTiltPosMin = wTiltPosMin * 0.1f;
                wZoomPosMin = Convert.ToUInt16(Convert.ToString(m_struPtzCfg1.wZoomPosMin, 16));
                float WZoomPosMin = wZoomPosMin * 0.1f;

                str = "PMax=" + WPanPosMax + "    TMax=" + WTiltPosMax + "  ZMax=" + WZoomPosMax + "   PMin=" + WPanPosMin + "    TMin=" + WTiltPosMin + "  ZMin=" + WZoomPosMin;
                //                label13.Text = str;

            }
            return;
        }

        private void pictureBoxCenter_MouseDown(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            pictureBoxCenter.Image = Image.FromFile("icon\\pushCenter.png");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void RealPlayWnd_Click(object sender, EventArgs e)
        {
            PictureBox wnd = (PictureBox)sender;
            iWindowIndex = Convert.ToInt32(wnd.Name.ToString());
            SetActiveWnd(iWindowIndex);
        }



        private void RealPlayWnd_DoubleClick(object sender, EventArgs e)
        {
            if (m_pRealPlayWnd[iWindowIndex].Dock == DockStyle.None)
            {
                m_iHeigh = m_pRealPlayWnd[iWindowIndex].Height;
                m_iWidth = m_pRealPlayWnd[iWindowIndex].Width;

                this.panelLeft.Dock = DockStyle.None;
                this.panelMid.Dock = DockStyle.None;
                this.FormBorderStyle = FormBorderStyle.None;
                Rectangle rect = new Rectangle();
                rect = Screen.GetWorkingArea(this);
                m_pRealPlayWnd[iWindowIndex].Width = rect.Width;
                m_pRealPlayWnd[iWindowIndex].Height = rect.Height;
                m_pRealPlayWnd[iWindowIndex].Dock = DockStyle.Fill;
                m_pRealPlayWnd[iWindowIndex].BringToFront();
                fullScreen();

            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.panelLeft.Dock = DockStyle.Left;
                this.panelMid.Dock = DockStyle.Left;
                sortPictureBox();
                m_pRealPlayWnd[iWindowIndex].Width = m_iWidth;
                m_pRealPlayWnd[iWindowIndex].Height = m_iHeigh;
                m_pRealPlayWnd[iWindowIndex].Dock = DockStyle.None;
            }
        }

        private void pictureBoxCenter_MouseUp(object sender, MouseEventArgs e)
        {
            if (!m_ptz) return;
            pictureBoxCenter.Image = Image.FromFile("icon\\popCenter.png");
        }


        private void btnWindow1_Click(object sender, EventArgs e)
        {
            m_iWndNumRow = 1;
            m_iWndNumCol = 1;
            DrawActivePage(false);
            m_nCurIndex = -1;
            sortPictureBox();
        }

        private void btnWindow4_Click(object sender, EventArgs e)
        {
            m_iWndNumRow = 2;
            m_iWndNumCol = 2;
            DrawActivePage(false);
            m_nCurIndex = -1;
            sortPictureBox();
        }

        private void btnWindow9_Click(object sender, EventArgs e)
        {
            m_iWndNumRow = 3;
            m_iWndNumCol = 3;
            DrawActivePage(false);
            m_nCurIndex = -1;
            sortPictureBox();

        }

        private void btnWindow16_Click(object sender, EventArgs e)
        {
            m_iWndNumRow = 4;
            m_iWndNumCol = 4;
            DrawActivePage(false);
            m_nCurIndex = -1;
            sortPictureBox();

        }

        private void MainForm_SizeChanged(object sender, EventArgs e)
        {
            DrawActivePage(false);
            sortPictureBox();
            SetActiveWnd(iWindowIndex);
        }

        //video end

        /*******************************************************************/
        /// <summary>
        /// 返回分割后的rectangle数组
        /// </summary>
        /// <param name="rt">待分割的矩形</param>
        /// <param name="rowCount">行数</param>
        /// <param name="colCount">列数</param>
        /// <returns></returns>
        public Rectangle[] GetSplittedRectangles(Rectangle rt, int rowCount, int colCount)
        {
            Rectangle[] rects = new Rectangle[rowCount * colCount];

            int width = rt.Width / colCount;
            int height = rt.Height / rowCount;

            for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                for (int colIndex = 0; colIndex < colCount; colIndex++)
                {
                    rects[rowIndex * colCount + colIndex] = new Rectangle(colIndex * width,
                        rowIndex * height, width, height);
                }
            }
            return rects;
        }


        private void sortPictureBox()
        {
            m_videoform = GetSplittedRectangles(panelVideo.ClientRectangle, m_iWndNumRow, m_iWndNumCol);

            for (int k = 0; k < 16; k++)
            {
                m_pRealPlayWnd[k].Height = 0;
                m_pRealPlayWnd[k].Width = 0;
            }

            for (int i = 0; i < m_iWndNumRow * m_iWndNumCol; i++)
            {
                m_pRealPlayWnd[i].Top = m_videoform[i].Top+1;
                m_pRealPlayWnd[i].Left = m_videoform[i].Left+1;
                m_pRealPlayWnd[i].Height = m_videoform[i].Height -2;
                m_pRealPlayWnd[i].Width = m_videoform[i].Width - 2;
            }
        }



        public void DrawActivePage(bool bActive)
        {
            if (m_nCurIndex == -1) return;

            Rectangle rt = new Rectangle(m_videoform[m_nCurIndex].Left, m_videoform[m_nCurIndex].Top, m_videoform[m_nCurIndex].Width, m_videoform[m_nCurIndex].Height);

            if (!bActive)
            {
                Graphics graphic = Graphics.FromHwnd(panelVideo.Handle);
                Pen pen = new Pen(SystemColors.Control, 1);
                graphic.DrawRectangle(pen, rt);
            }
            else
            {
                Graphics graphic = Graphics.FromHwnd(panelVideo.Handle);
                Pen pen = new Pen(Color.Red, 1);
                graphic.DrawRectangle(pen, rt);
            }
        }


        public void SetActiveWnd(int nIndex)
        {
            if (-1 != m_nCurIndex && m_nCurIndex != nIndex)
            {
                DrawActivePage(false);
            }
            if (m_nCurIndex != nIndex)
            {
                m_nCurIndex = nIndex;
            }
            DrawActivePage(true);
        }

        private void MainForm_MaximumSizeChanged(object sender, EventArgs e)
        {
            panelLeft.Width = panelLeftWidth;
            panelMid.Width = panelMidWidth;
            DrawActivePage(false);
            sortPictureBox();
            SetActiveWnd(iWindowIndex);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            panelLeftWidth = panelLeft.Width;
            panelMidWidth = panelMid.Width;
            panelLeft.Width = 0;
            panelMid.Width = 0;
            DrawActivePage(false);
            sortPictureBox();
            SetActiveWnd(iWindowIndex);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        }

        private void fullScreen()
        {

            //隐藏窗口边框
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;


            //获取屏幕的宽度和高度

            int w = System.Windows.Forms.SystemInformation.VirtualScreen.Width;
            int h = System.Windows.Forms.SystemInformation.VirtualScreen.Height;

            //设置最大尺寸  和  最小尺寸  （如果没有修改默认值，则不用设置）
            this.MaximumSize = new Size(w, h);
            this.MinimumSize = new Size(w, h);

            //设置窗口位置
            this.Location = new Point(0, 0);

            //设置窗口大小
            this.Width = w;
            this.Height = h;

            //置顶显示
        }
    }
}
