using System;
using System.IO;
using System.IO.Ports;
using System.Runtime.InteropServices;
using ASCOM.DeviceInterface;
using ASCOM.Utilities;
using ASCOM.Utilities.Exceptions;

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
                else
                {
                    try
                    {
                        p.Unregister(DriverId);
                    }
                    catch (DriverNotRegisteredException)
                    {
                        // Idempotente: si ya no esta registrado, desregistrar igualmente se considera OK.
                    }
                }
            }
        }

        internal void ReadProfile()
        {
            using (var p = new Profile())
            {
                p.DeviceType = DeviceType;
                var traceValue = p.GetValue(DriverId, TraceStateProfileName, string.Empty, TraceStateDefault);
                if (!bool.TryParse(traceValue, out traceState)) traceState = Convert.ToBoolean(TraceStateDefault);

                var portValue = p.GetValue(DriverId, ComPortProfileName, string.Empty, ComPortDefault);
                comPort = string.IsNullOrWhiteSpace(portValue) ? ComPortDefault : portValue;

                var baudValue = p.GetValue(DriverId, BaudRateProfileName, string.Empty, BaudRateDefault);
                if (!int.TryParse(baudValue, out baudRate) || baudRate <= 0)
                    baudRate = Convert.ToInt32(BaudRateDefault);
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
            try { DisconnectInternal(); } catch { }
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

        private void DisconnectInternal()
        {
            try { link?.Close(); } catch { }
            try { link?.Dispose(); } catch { }
            link = null;
            connectedState = false;
        }

        private string SendCommandChecked(string member, string command)
        {
            CheckConnected(member);
            try
            {
                return link.SendCommand(command);
            }
            catch (TimeoutException ex)
            {
                DisconnectInternal();
                throw new ASCOM.DriverException(member + ": timeout de comunicacion serie", ex);
            }
            catch (InvalidOperationException ex)
            {
                DisconnectInternal();
                throw new ASCOM.NotConnectedException(member + ": puerto serie no disponible", ex);
            }
            catch (IOException ex)
            {
                DisconnectInternal();
                throw new ASCOM.NotConnectedException(member + ": enlace serie cerrado", ex);
            }
        }

        internal static string[] GetAvailablePorts()
        {
            try
            {
                var ports = SerialPort.GetPortNames();
                Array.Sort(ports, StringComparer.OrdinalIgnoreCase);
                return ports;
            }
            catch
            {
                return new string[0];
            }
        }
    }
}
