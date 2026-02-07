using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Adapter
{
    public class ObjectAdapter : ITankAdapter
    {
        public GasTank Tank { get; set; } = new GasTank();

        public void ModifVolume(double dV) => Tank.Volume += dV;
        public double GetDp(int T0, int T1) => Tank.GetPressure(T1) - Tank.GetPressure(T0);
        public string Passport() => Tank.ToString();
    }
}
