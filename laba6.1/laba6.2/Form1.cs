using System;
using System.Windows.Forms;
using laba6._1.Adapter;
using laba6._1.Facade;

namespace laba6._2
{
    public partial class Form1 : Form
    {
            public Form1()
            {
                InitializeComponent();

                comboBoxPattern.Items.AddRange(new[] { "Адаптер", "Фасад" });
                comboBoxPattern.SelectedIndex = 0;
            }

            private void btnRun_Click(object sender, EventArgs e)
            {
                if (comboBoxPattern.SelectedItem?.ToString() == "Адаптер")
                {
                    var adapter = new ObjectAdapter
                    {
                        Tank = new GasTank { Volume = 1.0, Mass = 2.0, Molar = 0.028 }
                    };
                    textBoxResult.Text = adapter.Passport() +
                        $"\r\nΔP: {adapter.GetDp(273, 300):F2} Па";
                }
                else if (comboBoxPattern.SelectedItem?.ToString() == "Фасад")
                {
                    var flat = new Flat
                    {
                        Area = 60,
                        Residents = 3,
                        YearBuilt = 2005,
                        Depreciation = 15
                    };
                    var facade = new InsuranceCalculator(flat);
                    textBoxResult.Text = facade.GetFullReport(5);
                }
            }
    }
}
