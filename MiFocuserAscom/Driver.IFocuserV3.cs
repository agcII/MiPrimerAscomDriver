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

        public int MaxIncrement => cachedMaxStep;
        public int MaxStep => cachedMaxStep;

        public void Move(int Position)
        {
            CheckConnected("Move");
            if (Position < 0 || Position > cachedMaxStep)
                throw new ASCOM.InvalidValueException("Move", Position.ToString(CultureInfo.InvariantCulture), "0.." + cachedMaxStep);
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
            get => false;
            set => throw new ASCOM.PropertyNotImplementedException("TempComp", true);
        }

        public bool TempCompAvailable => false;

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
