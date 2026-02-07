using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Facade
{
    public class Townhouse : IProperty
    {
        public double Area { get; set; }
        public int Residents { get; set; }
        public int YearBuilt { get; set; }
        public double Depreciation { get; set; }

        public double CalculateBaseRate()
        {
            return Area * 12 + Residents * 60 - Depreciation * 2.5;
        }

        public string GetInfo()
        {
            return $"Таун-хаус: {Area} м², {Residents} чел., {YearBuilt} г., износ {Depreciation}%";
        }
    }

}
