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
                        var maxIncrementResp = link.SendCommand("I");
                        if (int.TryParse(maxIncrementResp, out int i) && i > 0) cachedMaxIncrement = i;
                        else cachedMaxIncrement = cachedMaxStep;

                        if (tempCompSupported)
                        {
                            var tempCompCommand = tempCompState ? "C1" : "C0";
                            var tempCompResp = link.SendCommand(tempCompCommand);
                            if (tempCompResp != "OK" && tempCompResp != "1" && tempCompResp != "0")
                                throw new ASCOM.DriverException("TempComp: respuesta invalida del controlador: " + tempCompResp);
                        }

                        // Identifica cliente para trazabilidad de sesion en firmware (best-effort).
                        try { link.SendCommandBlind("CLIENT ASCOM_DRIVER"); } catch { }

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
                    try { link?.SendCommandBlind("BYE"); } catch { }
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

        public ArrayList SupportedActions => new ArrayList { "SerialRaw" };

        public string Action(string ActionName, string ActionParameters)
        {
            if (string.Equals(ActionName, "SerialRaw", System.StringComparison.OrdinalIgnoreCase))
                return CommandString(ActionParameters, true);
            throw new ASCOM.ActionNotImplementedException(ActionName);
        }

        public void CommandBlind(string Command, bool Raw = false)
        {
            if (!Raw)
                throw new ASCOM.MethodNotImplementedException("CommandBlind (Raw=false)");
            if (string.IsNullOrWhiteSpace(Command))
                throw new ASCOM.InvalidValueException("CommandBlind", Command ?? "<null>", "Comando no vacio");
            SendCommandBlindChecked("CommandBlind", Command.Trim());
        }

        public bool CommandBool(string Command, bool Raw = false)
        {
            if (!Raw)
                throw new ASCOM.MethodNotImplementedException("CommandBool (Raw=false)");
            if (string.IsNullOrWhiteSpace(Command))
                throw new ASCOM.InvalidValueException("CommandBool", Command ?? "<null>", "Comando no vacio");

            var response = SendCommandChecked("CommandBool", Command.Trim());
            if (response == "1" || string.Equals(response, "TRUE", System.StringComparison.OrdinalIgnoreCase) || string.Equals(response, "OK", System.StringComparison.OrdinalIgnoreCase))
                return true;
            if (response == "0" || string.Equals(response, "FALSE", System.StringComparison.OrdinalIgnoreCase))
                return false;

            throw new ASCOM.DriverException("CommandBool: respuesta no booleana: " + response);
        }

        public string CommandString(string Command, bool Raw = false)
        {
            if (!Raw)
                throw new ASCOM.MethodNotImplementedException("CommandString (Raw=false)");
            if (string.IsNullOrWhiteSpace(Command))
                throw new ASCOM.InvalidValueException("CommandString", Command ?? "<null>", "Comando no vacio");
            return SendCommandChecked("CommandString", Command.Trim());
        }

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
