using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6._1.Adapter
{
    public class GasTank
    {
        public double Volume { get; set; }
        public double Mass { get; set; }
        public double Molar { get; set; }

        public double GetPressure(int T)
        {
            const double R = 8.31;
            return (AmountOfMatter() * R * T) / Volume;
        }

        public double AmountOfMatter() => Mass / Molar;

        public override string ToString() =>
            $"Объём: {Volume} м³, Масса: {Mass} кг, Молярная масса: {Molar} кг/моль";
    }
}

