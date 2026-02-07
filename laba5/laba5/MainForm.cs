using System;
using System.Windows.Forms;
using laba5.AbstractFactory;
using laba5.English;
using laba5.Russian;

namespace laba5
{
    public partial class MainForm : Form
    {
        public MainForm() => InitializeComponent();

        private void btnOrder_Click(object sender, EventArgs e)
        {
            var selectedMovie = comboBoxMovie.SelectedItem?.ToString();
            var selectedLanguage = comboBoxLanguage.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedMovie) || string.IsNullOrEmpty(selectedLanguage))
            {
                MessageBox.Show("Выберите фильм и язык!");
                return;
            }

            IMovieFactory factory = selectedLanguage switch
            {
                "English" => new EnglishMovieFactory(),
                "Русский" => new RussianMovieFactory(),
                _ => null
            };

            if (factory == null)
            {
                MessageBox.Show("Язык не поддерживается!");
                return;
            }

            var movie = new Movie(factory);
            textBoxResult.Text = movie.GetMovieInfo(selectedMovie);
        }
    }
}
