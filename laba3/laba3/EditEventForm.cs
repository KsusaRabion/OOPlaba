using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace laba3
{
    public partial class EditEventForm : Form
    {
        private TextBox txtTitle, txtLocation, txtReminder;
        private DateTimePicker datePicker, timePicker;
        private Button btnSave, btnDelete;
        private Event selectedEvent;

        public EditEventForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        public void SetEventToEdit(Event eventToEdit)
        {
            selectedEvent = eventToEdit;
            LoadEventData();
        }

        private void InitializeUI()
        {
            this.Text = "Редактировать мероприятие";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 11);
            this.BackColor = Color.FromArgb(240, 245, 249);

            var titleLabel = new Label
            {
                Text = "Редактирование мероприятия",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(350, 40),
                Location = new Point(20, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var infoPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(540, 60),
                BackColor = Color.FromArgb(220, 237, 247),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            var infoLabel = new Label
            {
                Text = "Выберите мероприятие в календаре справа для редактирования",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(500, 40),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            infoPanel.Controls.Add(infoLabel);

            var editPanel = new Panel
            {
                Location = new Point(20, 150),
                Size = new Size(540, 280),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            int labelLeft = 10;
            int inputLeft = 180;
            int topStart = 20;
            int spacing = 50;

            var lblTitle = CreateLabel("Название мероприятия:", topStart, labelLeft);
            txtTitle = CreateTextBox(topStart, inputLeft);

            var lblDate = CreateLabel("Дата проведения:", topStart + spacing, labelLeft);
            datePicker = CreateDateTimePicker(topStart + spacing, inputLeft);

            var lblTime = CreateLabel("Время проведения:", topStart + spacing * 2, labelLeft);
            timePicker = new DateTimePicker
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
            txtLocation = CreateTextBox(topStart + spacing * 3, inputLeft);

            var lblReminder = CreateLabel("Напоминание:", topStart + spacing * 4, labelLeft);
            txtReminder = CreateTextBox(topStart + spacing * 4, inputLeft);

            editPanel.Controls.AddRange(new Control[] {
                lblTitle, txtTitle,
                lblDate, datePicker,
                lblTime, timePicker,
                lblLocation, txtLocation,
                lblReminder, txtReminder
            });

            var buttonsPanel = new Panel
            {
                Location = new Point(0, 430),
                Size = new Size(540, 50),
                BackColor = Color.Transparent
            };

            btnSave = new Button
            {
                Text = "Сохранить изменения",
                Size = new Size(180, 40),
                Location = new Point(80, 5),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnDelete = new Button
            {
                Text = "Удалить мероприятие",
                Size = new Size(180, 40),
                Location = new Point(280, 5),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnSave.Click += (s, e) => SaveChanges();
            btnDelete.Click += (s, e) => DeleteEvent();

            buttonsPanel.Controls.AddRange(new Control[] { btnSave, btnDelete });

            this.Controls.AddRange(new Control[] {
                titleLabel,
                infoPanel,
                editPanel,
                buttonsPanel
            });
        }

        private void LoadEventData()
        {
            if (selectedEvent != null)
            {
                txtTitle.Text = selectedEvent.Title;
                datePicker.Value = selectedEvent.DateTime.Date;
                timePicker.Value = selectedEvent.DateTime;
                txtLocation.Text = selectedEvent.Location;
                txtReminder.Text = selectedEvent.Reminder;
            }
            else
            {
                ClearFields();
            }
        }

        private void ClearFields()
        {
            txtTitle.Text = "";
            txtLocation.Text = "";
            txtReminder.Text = "";
            datePicker.Value = DateTime.Now.Date;
            timePicker.Value = DateTime.Now;
        }

        private Label CreateLabel(string text, int top, int left)
        {
            return new Label
            {
                Text = text,
                Top = top,
                Left = left,
                Width = 160,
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
                Width = 220,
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
                Width = 150,
                Height = 35,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };
        }

        private void SaveChanges()
        {
            if (selectedEvent == null)
            {
                MessageBox.Show("Сначала выберите мероприятие в календаре.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtLocation.Text) ||
                string.IsNullOrWhiteSpace(txtReminder.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedEvent.Title = txtTitle.Text;
            selectedEvent.DateTime = datePicker.Value.Date + timePicker.Value.TimeOfDay;
            selectedEvent.Location = txtLocation.Text;
            selectedEvent.Reminder = txtReminder.Text;

            DataStore.SaveEvents();
            MessageBox.Show("Изменения успешно сохранены!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteEvent()
        {
            if (selectedEvent == null)
            {
                MessageBox.Show("Сначала выберите мероприятие в календаре.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Вы уверены, что хотите удалить мероприятие:\n\"{selectedEvent.Title}\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                DataStore.Events.Remove(selectedEvent);
                DataStore.SaveEvents();
                MessageBox.Show("Мероприятие успешно удалено.", "Удалено",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                selectedEvent = null;
            }
        }
    }
}