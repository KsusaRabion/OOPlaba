using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Facade
{
    public class Flat : IProperty
    {
        public double Area { get; set; }
        public int Residents { get; set; }
        public int YearBuilt { get; set; }
        public double Depreciation { get; set; }

        public double CalculateBaseRate() =>
            Area * 10 + Residents * 50 - Depreciation * 2;

        public string GetInfo() =>
            $"Квартира: {Area} м², {Residents} чел., {YearBuilt} г., износ {Depreciation}%";
    }
}

