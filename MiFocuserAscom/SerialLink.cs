using System;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace ASCOM.MiFocuser
{
    internal class SerialLink : IDisposable
    {
        private readonly string portName;
        private readonly int baudRate;
        private SerialPort port;
        private readonly object lockObj = new object();

        public int MaxRetries { get; set; } = 2;
        public int RetryDelayMs { get; set; } = 200;
        public int RetryDelayStepMs { get; set; } = 300;

        public SerialLink(string portName, int baudRate)
        {
            this.portName = portName;
            this.baudRate = baudRate;
            port = CreatePort();
        }

        private SerialPort CreatePort()
        {
            return new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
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
            if (port == null)
                port = CreatePort();
            if (port.IsOpen)
                return;

            port.Open();
            // Teensy resetea al asertar DTR; esperar al boot
            Thread.Sleep(1500);
            port.DiscardInBuffer();
        }

        private bool IsTransportException(Exception ex)
            => ex is TimeoutException || ex is IOException || ex is InvalidOperationException;

        private void ReopenPort()
        {
            try
            {
                if (port != null && port.IsOpen)
                    port.Close();
            }
            finally
            {
                port?.Dispose();
                port = CreatePort();
            }

            Open();
        }

        private T ExecuteWithRetry<T>(Func<T> action)
        {
            Exception lastError = null;

            for (var attempt = 0; attempt <= MaxRetries; attempt++)
            {
                try
                {
                    return action();
                }
                catch (Exception ex) when (IsTransportException(ex))
                {
                    lastError = ex;
                    if (attempt >= MaxRetries)
                        throw;

                    try
                    {
                        ReopenPort();
                    }
                    catch (Exception reopenEx)
                    {
                        if (IsTransportException(reopenEx))
                            lastError = reopenEx;
                        else
                            throw;
                    }

                    Thread.Sleep(RetryDelayMs + (attempt * RetryDelayStepMs));
                }
            }

            throw lastError ?? new InvalidOperationException("Fallo de comunicacion serie sin detalle");
        }

        private void ExecuteWithRetry(Action action)
        {
            ExecuteWithRetry<object>(() =>
            {
                action();
                return null;
            });
        }

        public string SendCommand(string cmd)
        {
            lock (lockObj)
            {
                return ExecuteWithRetry(() =>
                {
                    port.DiscardInBuffer();
                    port.WriteLine(cmd);
                    return port.ReadLine().Trim();
                });
            }
        }

        public void SendCommandBlind(string cmd)
        {
            lock (lockObj)
            {
                ExecuteWithRetry(() =>
                {
                    port.WriteLine(cmd);
                });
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
