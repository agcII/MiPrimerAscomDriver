using System;
using System.IO.Ports;
using System.Threading;

namespace ASCOM.MiFocuser
{
    internal class SerialLink : IDisposable
    {
        private SerialPort port;
        private readonly object lockObj = new object();

        public SerialLink(string portName, int baudRate)
        {
            port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
            {
                NewLine = "\n",
                ReadTimeout = 2000,
                WriteTimeout = 2000,
                DtrEnable = true
            };
        }

        public bool IsOpen => port != null && port.IsOpen;

        public void Open()
        {
            port.Open();
            // Teensy resetea al asertar DTR; esperar al boot
            Thread.Sleep(1500);
            port.DiscardInBuffer();
        }

        public string SendCommand(string cmd)
        {
            lock (lockObj)
            {
                port.DiscardInBuffer();
                port.WriteLine(cmd);
                return port.ReadLine().Trim();
            }
        }

        public void SendCommandBlind(string cmd)
        {
            lock (lockObj)
            {
                port.WriteLine(cmd);
            }
        }

        public void Close()
        {
            if (port != null && port.IsOpen) port.Close();
        }

        public void Dispose()
        {
            try { Close(); } catch { }
            port?.Dispose();
            port = null;
        }
    }
}
