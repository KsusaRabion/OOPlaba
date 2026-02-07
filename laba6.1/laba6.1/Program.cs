using System.Reflection.Emit;
using laba6._1.Adapter;
using System;
using laba6._1.Adapter;
using laba6._1.Facade;

namespace laba6._1
{

    class Program
    {
        static void Main()
        {
            // === Тестируем Адаптер ===
            var adapter = new ObjectAdapter
            {
                Tank = new GasTank { Volume = 1.0, Mass = 2.0, Molar = 0.028 }
            };
            Console.WriteLine(adapter.Passport());
            Console.WriteLine($"ΔP: {adapter.GetDp(273, 300):F2} Па");

            Console.WriteLine("\n============================\n");

            // === Тестируем Фасад ===
            var flat = new Flat
            {
                Area = 60,
                Residents = 3,
                YearBuilt = 2005,
                Depreciation = 15
            };
            var facade = new InsuranceCalculator(flat);
            Console.WriteLine(facade.GetFullReport(5));

            Console.ReadLine(); // чтобы окно не закрылось сразу
        }
    }

}