using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace laba3
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Поиск мероприятия";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 11);
            this.BackColor = Color.FromArgb(240, 245, 249);

            var titleLabel = new Label
            {
                Text = "Поиск мероприятий",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(300, 40),
                Location = new Point(20, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            int labelLeft = 30;
            int inputLeft = 200;
            int topStart = 80;
            int spacing = 55;

            var lblTitle = CreateLabel("Название:", topStart, labelLeft);
            var txtTitle = CreateTextBox(topStart, inputLeft);

            var lblLocation = CreateLabel("Место:", topStart + spacing, labelLeft);
            var txtLocation = CreateTextBox(topStart + spacing, inputLeft);

            var lblDate = CreateLabel("Дата:", topStart + spacing * 2, labelLeft);
            var datePicker = new DateTimePicker
            {
                Top = topStart + spacing * 2,
                Left = inputLeft,
                Width = 200,
                Height = 35,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };

            var btnSearch = new Button
            {
                Text = "Найти мероприятия",
                Top = topStart + spacing * 3 + 10,
                Left = 220,
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            var resultsPanel = new Panel
            {
                Location = new Point(30, topStart + spacing * 4 + 30),
                Size = new Size(570, 180),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            var lblResults = new Label
            {
                Text = "Результаты поиска:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(200, 25),
                Location = new Point(5, 5)
            };

            var lstResults = new ListBox
            {
                Location = new Point(5, 40),
                Size = new Size(545, 130),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            resultsPanel.Controls.AddRange(new Control[] { lblResults, lstResults });

            btnSearch.Click += (s, e) =>
            {
                var title = txtTitle.Text.Trim().ToLower();
                var location = txtLocation.Text.Trim().ToLower();
                var date = datePicker.Value.Date;

                var results = DataStore.Events.Where(ev =>
                    (string.IsNullOrEmpty(title) || ev.Title.ToLower().Contains(title)) &&
                    (string.IsNullOrEmpty(location) || ev.Location.ToLower().Contains(location)) &&
                    ev.DateTime.Date == date
                ).ToList();

                lstResults.Items.Clear();
                if (results.Any())
                {
                    foreach (var ev in results)
                        lstResults.Items.Add($"{ev.DateTime:dd.MM.yyyy HH:mm} - {ev.Title}");
                    lstResults.ForeColor = Color.FromArgb(44, 62, 80);
                }
                else
                {
                    lstResults.Items.Add("Мероприятия не найдены");
                    lstResults.ForeColor = Color.Gray;
                }
            };

            this.Controls.AddRange(new Control[] {
                titleLabel,
                lblTitle, txtTitle,
                lblLocation, txtLocation,
                lblDate, datePicker,
                btnSearch, resultsPanel
            });
        }

        private Label CreateLabel(string text, int top, int left)
        {
            return new Label
            {
                Text = text,
                Top = top,
                Left = left,
                Width = 150,
                Height = 35,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private TextBox CreateTextBox(int top, int left)
        {
            return new TextBox
            {
                Top = top,
                Left = left,
                Width = 300,
                Height = 35,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}