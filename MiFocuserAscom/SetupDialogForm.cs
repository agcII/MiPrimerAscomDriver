using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace ASCOM.MiFocuser
{
    public partial class SetupDialogForm : Form
    {
        public SetupDialogForm()
        {
            InitializeComponent();
            InitUI();
        }

        private void InitUI()
        {
            comboBoxComPort.Items.Clear();
            comboBoxComPort.Items.AddRange(SerialPort.GetPortNames());
            if (comboBoxComPort.Items.Contains(Focuser.comPort))
                comboBoxComPort.SelectedItem = Focuser.comPort;
            else if (comboBoxComPort.Items.Count > 0)
                comboBoxComPort.SelectedIndex = 0;

            textBoxBaudRate.Text = Focuser.baudRate.ToString();
            checkBoxTrace.Checked = Focuser.traceState;
            checkBoxTempCompSupported.Checked = Focuser.tempCompSupported;
            checkBoxTempCompEnabled.Checked = Focuser.tempCompState;
            checkBoxTempCompEnabled.Enabled = checkBoxTempCompSupported.Checked;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            Focuser.comPort = comboBoxComPort.SelectedItem?.ToString() ?? Focuser.comPort;
            if (int.TryParse(textBoxBaudRate.Text, out int b) && b > 0)
                Focuser.baudRate = b;
            Focuser.traceState = checkBoxTrace.Checked;
            Focuser.tempCompSupported = checkBoxTempCompSupported.Checked;
            Focuser.tempCompState = checkBoxTempCompSupported.Checked && checkBoxTempCompEnabled.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void checkBoxTempCompSupported_CheckedChanged(object sender, EventArgs e)
        {
            checkBoxTempCompEnabled.Enabled = checkBoxTempCompSupported.Checked;
            if (!checkBoxTempCompSupported.Checked)
                checkBoxTempCompEnabled.Checked = false;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
