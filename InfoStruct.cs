using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace TerminalService
{
    enum tagLZY_ENUM_CTRL_CMD_TYPE  //控制命令类型
    {
        LZY_CTRL_CMD_NONE = 0x00,
        LZY_CTRL_CMD_AIR_MODE = 0x01,
        LZY_CTRL_CMD_AIR_STATU = 0x02,
        LZY_CTRL_CMD_AIR_AUTO = 0x03,
        LZY_CTRL_CMD_DEHUMI = 0x04,
        LZY_CTRL_CMD_DOOR = 0x05,
        LZY_CTRL_CMD_FAN_GROUP = 0x06,
        LZY_CTRL_CMD_LIGHT_GROUP = 0x07,

    }
    enum tagLZY_ENUM_HEADER_CONST
    {
        LZY_PROTOCOL = 0x01,       //协议版本
        LZY_MAGIC = 0x4c5a595f,     //协议标识"LZY_"
    };

    // 请求类型:区分数据部分的枚举类型
    // 消息体部分的第一个字节必须是 AppType,系统将通过这个 AppType 区分各报文类型.
    // 在全局范围内，AppType 不允许重复 messageSize
    enum tagLZY_ENUM_REQUEST_TYPE
    {
        LZY_REQUEST_NONE = 0x00,            // 未定义
        LZY_REQUEST_LOGIN = 0x01,           // 注册/登陆类命令
        LZY_REQUEST_HEART = 0x02,           // 心跳
        LZY_REQUEST_CONFIG = 0x03,          // 配置
        LZY_REQUEST_READ = 0x04,            // 读数据命令
        LZY_REQUEST_CRTL = 0x05,            // 控制命令
    };

    // 答复类型
    enum tagLZY_ENUM_REPLY_TYPE
    {
        LZY_REPLY_NONE = 0xE0,              // 拒绝应答
        LZY_REPLY_LOGIN = 0xE1,             // 登录应答
        LZY_REPLY_HEART = 0xE2,             // 心跳应答
        LZY_REPLY_CONFIG = 0xE3,            // 配置应答
        LZY_REPLY_READ = 0xE4,              // 读数据应答
        LZY_REPLY_CRTL = 0xE5,              // 控制应答
    };



    [StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]

    public struct LZY_HEADER_Struct
    {
        [MarshalAs(UnmanagedType.I4, SizeConst = 4)]
        public Int32 magic;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public char[] deviceName;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte protocol;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte messageType;
    }
    public struct LZY_DATA_Struct
    {
        [MarshalAs(UnmanagedType.U2, SizeConst = 2)]
        public UInt16 humi;
        [MarshalAs(UnmanagedType.I2, SizeConst = 2)]
        public Int16 temp;
        [MarshalAs(UnmanagedType.U2, SizeConst = 2)]
        public UInt16 sf6;
        [MarshalAs(UnmanagedType.U2, SizeConst = 2)]
        public UInt16 o2;
        [MarshalAs(UnmanagedType.U2, SizeConst = 2)]
        public UInt16 o3;
        [MarshalAs(UnmanagedType.U2, SizeConst = 2)]
        public UInt16 airCurrent;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte alarmSmog;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte alarmIntrude;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte alarmWater;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte airCtrlmode;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte airRunstatu;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte airAutorun;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte dehumidity;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte doorGuard;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte fanStatus;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte lightStatus;
    }

    public struct LZY_CTRL_Struct
    {

        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte cmdType;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte airCtrlmode;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte airRunstatu;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte airAutorun;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte dehumidity;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte doorGuard;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte fanStatus;
        [MarshalAs(UnmanagedType.U1, SizeConst = 1)]
        public byte lightStatus;
    }

    public struct LZY_UPLOAD_Struct
    {
        public LZY_HEADER_Struct header;
        public LZY_DATA_Struct info;
    }

    public struct LZY_COMMAND_Struct
    {
        public LZY_HEADER_Struct header;
        public LZY_CTRL_Struct cmd;
    }

}
