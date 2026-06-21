namespace ASCOM.MiFocuser
{
    partial class SetupDialogForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.ComboBox comboBoxComPort;
        private System.Windows.Forms.Label labelBaud;
        private System.Windows.Forms.TextBox textBoxBaudRate;
        private System.Windows.Forms.CheckBox checkBoxTrace;
        private System.Windows.Forms.CheckBox checkBoxTempCompSupported;
        private System.Windows.Forms.CheckBox checkBoxTempCompEnabled;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;

        private void InitializeComponent()
        {
            this.labelPort = new System.Windows.Forms.Label();
            this.comboBoxComPort = new System.Windows.Forms.ComboBox();
            this.labelBaud = new System.Windows.Forms.Label();
            this.textBoxBaudRate = new System.Windows.Forms.TextBox();
            this.checkBoxTrace = new System.Windows.Forms.CheckBox();
            this.checkBoxTempCompSupported = new System.Windows.Forms.CheckBox();
            this.checkBoxTempCompEnabled = new System.Windows.Forms.CheckBox();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // labelPort
            //
            this.labelPort.AutoSize = true;
            this.labelPort.Location = new System.Drawing.Point(12, 15);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(63, 13);
            this.labelPort.Text = "Puerto COM:";
            //
            // comboBoxComPort
            //
            this.comboBoxComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxComPort.Location = new System.Drawing.Point(100, 12);
            this.comboBoxComPort.Name = "comboBoxComPort";
            this.comboBoxComPort.Size = new System.Drawing.Size(150, 21);
            //
            // labelBaud
            //
            this.labelBaud.AutoSize = true;
            this.labelBaud.Location = new System.Drawing.Point(12, 45);
            this.labelBaud.Name = "labelBaud";
            this.labelBaud.Size = new System.Drawing.Size(50, 13);
            this.labelBaud.Text = "Baudios:";
            //
            // textBoxBaudRate
            //
            this.textBoxBaudRate.Location = new System.Drawing.Point(100, 42);
            this.textBoxBaudRate.Name = "textBoxBaudRate";
            this.textBoxBaudRate.Size = new System.Drawing.Size(150, 20);
            //
            // checkBoxTrace
            //
            this.checkBoxTrace.AutoSize = true;
            this.checkBoxTrace.Location = new System.Drawing.Point(15, 75);
            this.checkBoxTrace.Name = "checkBoxTrace";
            this.checkBoxTrace.Size = new System.Drawing.Size(120, 17);
            this.checkBoxTrace.Text = "Activar trace log";
            //
            // checkBoxTempCompSupported
            //
            this.checkBoxTempCompSupported.AutoSize = true;
            this.checkBoxTempCompSupported.Location = new System.Drawing.Point(15, 98);
            this.checkBoxTempCompSupported.Name = "checkBoxTempCompSupported";
            this.checkBoxTempCompSupported.Size = new System.Drawing.Size(167, 17);
            this.checkBoxTempCompSupported.Text = "Firmware soporta TempComp";
            this.checkBoxTempCompSupported.CheckedChanged += new System.EventHandler(this.checkBoxTempCompSupported_CheckedChanged);
            //
            // checkBoxTempCompEnabled
            //
            this.checkBoxTempCompEnabled.AutoSize = true;
            this.checkBoxTempCompEnabled.Location = new System.Drawing.Point(34, 121);
            this.checkBoxTempCompEnabled.Name = "checkBoxTempCompEnabled";
            this.checkBoxTempCompEnabled.Size = new System.Drawing.Size(126, 17);
            this.checkBoxTempCompEnabled.Text = "Activar compensacion";
            //
            // buttonOk
            //
            this.buttonOk.Location = new System.Drawing.Point(94, 150);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(75, 23);
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
            //
            // buttonCancel
            //
            this.buttonCancel.Location = new System.Drawing.Point(175, 150);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.Text = "Cancelar";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            //
            // SetupDialogForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(270, 190);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.checkBoxTempCompEnabled);
            this.Controls.Add(this.checkBoxTempCompSupported);
            this.Controls.Add(this.checkBoxTrace);
            this.Controls.Add(this.textBoxBaudRate);
            this.Controls.Add(this.labelBaud);
            this.Controls.Add(this.comboBoxComPort);
            this.Controls.Add(this.labelPort);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SetupDialogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuracion Mi Focuser Teensy";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
