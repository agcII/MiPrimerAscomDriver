using System;
using System.Globalization;

namespace ASCOM.MiFocuser
{
    public partial class Focuser
    {
        public bool Absolute => true;

        public void Halt()
        {
            SendCommandChecked("Halt", "H");
        }

        public bool IsMoving
        {
            get
            {
                return SendCommandChecked("IsMoving", "S") == "1";
            }
        }

        public bool Link
        {
            get => Connected;
            set => Connected = value;
        }

        public int MaxIncrement => cachedMaxIncrement;
        public int MaxStep => cachedMaxStep;

        public void Move(int Position)
        {
            CheckConnected("Move");
            var current = this.Position;
            if (Position < 0 || Position > cachedMaxStep)
                throw new ASCOM.InvalidValueException("Move", Position.ToString(CultureInfo.InvariantCulture), "0.." + cachedMaxStep);
            if (Math.Abs(Position - current) > cachedMaxIncrement)
                throw new ASCOM.InvalidValueException("Move", Position.ToString(CultureInfo.InvariantCulture), "incremento maximo permitido: " + cachedMaxIncrement);
            SendCommandChecked("Move", "M" + Position.ToString(CultureInfo.InvariantCulture));
        }

        public int Position
        {
            get
            {
                var response = SendCommandChecked("Position", "P");
                if (!int.TryParse(response, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                    throw new ASCOM.DriverException("Position: respuesta invalida del controlador: " + response);
                return value;
            }
        }

        public double StepSize
            => throw new ASCOM.PropertyNotImplementedException("StepSize", false);

        public bool TempComp
        {
            get
            {
                if (!TempCompAvailable)
                    throw new ASCOM.PropertyNotImplementedException("TempComp", false);

                if (!Connected)
                    return tempCompState;

                var response = SendCommandChecked("TempComp", "C");
                if (response == "1")
                {
                    tempCompState = true;
                    return true;
                }

                if (response == "0")
                {
                    tempCompState = false;
                    return false;
                }

                throw new ASCOM.DriverException("TempComp: respuesta invalida del controlador: " + response);
            }
            set
            {
                if (!TempCompAvailable)
                    throw new ASCOM.PropertyNotImplementedException("TempComp", true);

                tempCompState = value;
                if (!Connected) return;

                var command = value ? "C1" : "C0";
                var response = SendCommandChecked("TempComp", command);
                if (response != "OK" && response != "1" && response != "0")
                    throw new ASCOM.DriverException("TempComp: respuesta invalida del controlador: " + response);
            }
        }

        public bool TempCompAvailable => tempCompSupported;

        public double Temperature
        {
            get
            {
                var r = SendCommandChecked("Temperature", "T");
                if (r == "NA")
                    throw new ASCOM.PropertyNotImplementedException("Temperature", false);
                if (!double.TryParse(r, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var temp))
                    throw new ASCOM.DriverException("Temperature: respuesta invalida del controlador: " + r);
                return temp;
            }
        }
    }
}
