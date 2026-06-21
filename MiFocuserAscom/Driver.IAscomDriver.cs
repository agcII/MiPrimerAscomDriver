using System.Collections;
using System.Reflection;
using System.Windows.Forms;

namespace ASCOM.MiFocuser
{
    public partial class Focuser
    {
        public bool Connected
        {
            get => connectedState;
            set
            {
                if (value == connectedState) return;
                if (value)
                {
                    try
                    {
                        var ports = GetAvailablePorts();
                        if (string.IsNullOrWhiteSpace(comPort))
                            throw new ASCOM.NotConnectedException("No hay puerto COM configurado en el driver.");

                        if (ports.Length > 0 && System.Array.IndexOf(ports, comPort) < 0)
                            throw new ASCOM.NotConnectedException("No se pudo abrir el puerto " + comPort + ". Puertos detectados: " + string.Join(", ", ports));

                        link = new SerialLink(comPort, baudRate);
                        link.Open();
                        var resp = link.SendCommand("X");
                        if (int.TryParse(resp, out int m) && m > 0) cachedMaxStep = m;
                        connectedState = true;
                        tl?.LogMessage("Connected", "Conectado a " + comPort + " @" + baudRate);
                    }
                    catch (System.Exception ex)
                    {
                        DisconnectInternal();
                        var ports = GetAvailablePorts();
                        var detected = ports.Length == 0 ? "ninguno" : string.Join(", ", ports);
                        throw new ASCOM.NotConnectedException("No se pudo abrir el puerto " + comPort + " (" + baudRate + " baudios). Puertos detectados: " + detected, ex);
                    }
                }
                else
                {
                    DisconnectInternal();
                    tl?.LogMessage("Connected", "Desconectado");
                }
            }
        }

        public string Description => "ASCOM IFocuserV3 para enfocador Teensy 4.1 por USB-CDC.";
        public string DriverInfo => "Mi Focuser Teensy ASCOM driver (IFocuserV3). Version " + DriverVersion;
        public string DriverVersion
        {
            get
            {
                var version = Assembly.GetExecutingAssembly().GetName().Version;
                if (version == null) return "1.0";
                return version.Major + "." + version.Minor;
            }
        }
        public short InterfaceVersion => 3;
        public string Name => DriverDescription;

        public ArrayList SupportedActions => new ArrayList();

        public string Action(string ActionName, string ActionParameters)
            => throw new ASCOM.ActionNotImplementedException(ActionName);

        public void CommandBlind(string Command, bool Raw = false)
            => throw new ASCOM.MethodNotImplementedException("CommandBlind");

        public bool CommandBool(string Command, bool Raw = false)
            => throw new ASCOM.MethodNotImplementedException("CommandBool");

        public string CommandString(string Command, bool Raw = false)
            => throw new ASCOM.MethodNotImplementedException("CommandString");

        public void SetupDialog()
        {
            if (connectedState)
            {
                MessageBox.Show("Desconecta el driver antes de cambiar la configuracion.");
                return;
            }
            using (var dlg = new SetupDialogForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    WriteProfile();
            }
        }
    }
}
