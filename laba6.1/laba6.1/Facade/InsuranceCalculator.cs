using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace laba6._1.Facade
{
    public class InsuranceCalculator
    {
        private readonly IProperty _property;

        public InsuranceCalculator(IProperty property)
        {
            _property = property;
        }

        public double CalculatePremium(int years)
        {
            double baseRate = _property.CalculateBaseRate();
            double ageFactor = DateTime.Now.Year - _property.YearBuilt;
            return Math.Max(baseRate * years * (1 + ageFactor / 100.0), 0);
        }

        public string GetFullReport(int years) =>
            _property.GetInfo() + $"\nСрок страхования: {years} лет\n" +
            $"Страховой взнос: {CalculatePremium(years):F2} руб.";
    }
}
