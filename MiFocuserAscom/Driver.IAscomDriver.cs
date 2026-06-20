using System.Collections;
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
                    link = new SerialLink(comPort, baudRate);
                    link.Open();
                    try
                    {
                        var resp = link.SendCommand("X");
                        if (int.TryParse(resp, out int m) && m > 0) cachedMaxStep = m;
                    }
                    catch { /* valor por defecto */ }
                    connectedState = true;
                    tl?.LogMessage("Connected", "Conectado a " + comPort);
                }
                else
                {
                    link?.Close();
                    link?.Dispose();
                    link = null;
                    connectedState = false;
                    tl?.LogMessage("Connected", "Desconectado");
                }
            }
        }

        public string Description => DriverDescription;
        public string DriverInfo => "Mi Focuser Teensy ASCOM driver. Version " + DriverVersion;
        public string DriverVersion => "1.0";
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
