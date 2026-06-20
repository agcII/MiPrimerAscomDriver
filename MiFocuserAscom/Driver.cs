using System;
using System.Runtime.InteropServices;
using ASCOM.DeviceInterface;
using ASCOM.Utilities;

namespace ASCOM.MiFocuser
{
    [Guid("F4B6A0F1-7C3E-4A2D-9B5C-1E8A3D2F5B6C")]
    [ClassInterface(ClassInterfaceType.None)]
    [ProgId(DriverId)]
    public partial class Focuser : IFocuserV3
    {
        internal const string DriverId = "ASCOM.MiFocuser.Focuser";
        internal const string DriverDescription = "Mi Focuser Teensy";
        internal const string DeviceType = "Focuser";

        internal const string ComPortProfileName = "COM Port";
        internal const string ComPortDefault = "COM3";
        internal const string BaudRateProfileName = "Baud Rate";
        internal const string BaudRateDefault = "115200";
        internal const string TraceStateProfileName = "Trace Level";
        internal const string TraceStateDefault = "false";

        internal static string comPort = ComPortDefault;
        internal static int baudRate = 115200;
        internal static bool traceState;

        private SerialLink link;
        private bool connectedState;
        private TraceLogger tl;
        private int cachedMaxStep = 100000;

        public Focuser()
        {
            tl = new TraceLogger("", "MiFocuser");
            ReadProfile();
            tl.Enabled = traceState;
            tl.LogMessage("Focuser", "Inicializando driver");
            tl.LogMessage("Focuser", "Inicializacion completada");
        }

        [ComRegisterFunction]
        public static void RegisterASCOM(Type t) => RegUnregASCOM(true);

        [ComUnregisterFunction]
        public static void UnregisterASCOM(Type t) => RegUnregASCOM(false);

        private static void RegUnregASCOM(bool register)
        {
            using (var p = new Profile())
            {
                p.DeviceType = DeviceType;
                if (register) p.Register(DriverId, DriverDescription);
                else p.Unregister(DriverId);
            }
        }

        internal void ReadProfile()
        {
            using (var p = new Profile())
            {
                p.DeviceType = DeviceType;
                traceState = Convert.ToBoolean(p.GetValue(DriverId, TraceStateProfileName, string.Empty, TraceStateDefault));
                comPort = p.GetValue(DriverId, ComPortProfileName, string.Empty, ComPortDefault);
                baudRate = Convert.ToInt32(p.GetValue(DriverId, BaudRateProfileName, string.Empty, BaudRateDefault));
            }
        }

        internal void WriteProfile()
        {
            using (var p = new Profile())
            {
                p.DeviceType = DeviceType;
                p.WriteValue(DriverId, TraceStateProfileName, traceState.ToString());
                p.WriteValue(DriverId, ComPortProfileName, comPort);
                p.WriteValue(DriverId, BaudRateProfileName, baudRate.ToString());
            }
        }

        public void Dispose()
        {
            try { if (connectedState) Connected = false; } catch { }
            link?.Dispose();
            link = null;
            if (tl != null)
            {
                tl.Enabled = false;
                tl.Dispose();
                tl = null;
            }
        }

        private void CheckConnected(string member)
        {
            if (!connectedState)
                throw new ASCOM.NotConnectedException(member + ": no conectado");
        }
    }
}
