using System;
using System.Drawing;
using System.Windows.Forms;

namespace laba3
{
    public partial class AddEventForm : Form
    {
        public AddEventForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Добавить мероприятие";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 11);
            this.BackColor = Color.FromArgb(240, 245, 249);

            var titleLabel = new Label
            {
                Text = "Добавление нового мероприятия",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(350, 40),
                Location = new Point(20, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            int labelLeft = 30;
            int inputLeft = 200;
            int topStart = 80;
            int spacing = 55;

            var lblTitle = CreateLabel("Название мероприятия:", topStart, labelLeft);
            var txtTitle = CreateTextBox(topStart, inputLeft);

            var lblDate = CreateLabel("Дата проведения:", topStart + spacing, labelLeft);
            var datePicker = CreateDateTimePicker(topStart + spacing, inputLeft);

            var lblTime = CreateLabel("Время проведения:", topStart + spacing * 2, labelLeft);
            var timePicker = new DateTimePicker
            {
                Top = topStart + spacing * 2,
                Left = inputLeft,
                Width = 150,
                Height = 35,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };

            var lblLocation = CreateLabel("Место проведения:", topStart + spacing * 3, labelLeft);
            var txtLocation = CreateTextBox(topStart + spacing * 3, inputLeft);

            var lblReminder = CreateLabel("Напоминание:", topStart + spacing * 4, labelLeft);
            var txtReminder = CreateTextBox(topStart + spacing * 4, inputLeft);

            var btnSave = new Button
            {
                Text = "Сохранить мероприятие",
                Top = topStart + spacing * 5 + 10,
                Left = 220,
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtLocation.Text) ||
                    string.IsNullOrWhiteSpace(txtReminder.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newEvent = new Event
                {
                    Title = txtTitle.Text,
                    DateTime = datePicker.Value.Date + timePicker.Value.TimeOfDay,
                    Location = txtLocation.Text,
                    Reminder = txtReminder.Text
                };

                DataStore.Events.Add(newEvent);
                DataStore.SaveEvents();

                MessageBox.Show("Мероприятие успешно добавлено!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            };

            this.Controls.AddRange(new Control[] {
                titleLabel,
                lblTitle, txtTitle,
                lblDate, datePicker,
                lblTime, timePicker,
                lblLocation, txtLocation,
                lblReminder, txtReminder,
                btnSave
            });
        }

        private Label CreateLabel(string text, int top, int left)
        {
            return new Label
            {
                Text = text,
                Top = top,
                Left = left,
                Width = 170,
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

        private DateTimePicker CreateDateTimePicker(int top, int left)
        {
            return new DateTimePicker
            {
                Top = top,
                Left = left,
                Width = 200,
                Height = 35,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };
        }
    }
}