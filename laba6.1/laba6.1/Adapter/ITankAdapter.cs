using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Adapter
{
    public interface ITankAdapter
    {
        void ModifVolume(double dV);
        double GetDp(int T0, int T1);
        string Passport();
    }

}
