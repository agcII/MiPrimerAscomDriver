using System.Globalization;

namespace ASCOM.MiFocuser
{
    public partial class Focuser
    {
        public bool Absolute => true;

        public void Halt()
        {
            CheckConnected("Halt");
            link.SendCommand("H");
        }

        public bool IsMoving
        {
            get
            {
                CheckConnected("IsMoving");
                return link.SendCommand("S") == "1";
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
            link.SendCommand("M" + Position.ToString(CultureInfo.InvariantCulture));
        }

        public int Position
        {
            get
            {
                CheckConnected("Position");
                return int.Parse(link.SendCommand("P"), CultureInfo.InvariantCulture);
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
                CheckConnected("Temperature");
                var r = link.SendCommand("T");
                if (r == "NA")
                    throw new ASCOM.PropertyNotImplementedException("Temperature", false);
                return double.Parse(r, CultureInfo.InvariantCulture);
            }
        }
    }
}
