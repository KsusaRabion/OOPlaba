using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Facade
{
    public interface IProperty
    {
        double Area { get; }
        int Residents { get; }
        int YearBuilt { get; }
        double Depreciation { get; }

        double CalculateBaseRate();
        string GetInfo();
    }
}

