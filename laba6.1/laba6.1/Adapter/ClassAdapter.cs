using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Adapter
{
    public class ClassAdapter : GasTank, ITankAdapter
    {
        protected double _volume => Volume;
        protected double _mass => Mass;
        protected double _molar => Molar;

        public void ModifVolume(double dV)
        {
            Volume += dV;
        }

        public double GetDp(int T0, int T1)
        {
            return GetPressure(T1) - GetPressure(T0);
        }

        public string Passport()
        {
            return ToString();
        }
    }

}
