using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace laba3
{
    public partial class SeeCalendar : Form
    {
        private Panel dynamicPanel;
        private ListBox calendarList;

        public SeeCalendar()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Календарь мероприятий";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 11);
            this.BackColor = Color.FromArgb(240, 245, 249);

            var lblTitle = new Label
            {
                Text = "Календарь мероприятий",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(400, 40),
                Location = new Point(20, 15),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnAdd = CreateStyledButton("Добавить мероприятие", 20, 70, Color.FromArgb(46, 204, 113));
            var btnSearch = CreateStyledButton("Поиск мероприятия", 250, 70, Color.FromArgb(52, 152, 219));
            var btnEdit = CreateStyledButton("Редактировать", 480, 70, Color.FromArgb(155, 89, 182));

            btnAdd.Click += (s, e) => ShowAddPanel();
            btnSearch.Click += (s, e) => ShowSearchPanel();
            btnEdit.Click += (s, e) => ShowEditPanel();

            dynamicPanel = new Panel
            {
                Location = new Point(20, 130),
                Size = new Size(700, 600),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            var calendarPanel = new Panel
        
            {
                Location = new Point(740, 130),
                Size = new Size(420, 600),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            var lblCalendarTitle = new Label
            {
                Text = "Запланированные мероприятия:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Size = new Size(380, 50),
                Location = new Point(10, 10)
            };

            calendarList = new ListBox
            {
                Location = new Point(15, 60),
                Size = new Size(380, 520),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            calendarPanel.Controls.AddRange(new Control[] { lblCalendarTitle, calendarList });
            LoadEventsToCalendar();

            this.Controls.AddRange(new Control[] {
                lblTitle,
                btnAdd, btnSearch, btnEdit,
                dynamicPanel, calendarPanel
            });
        }

        private Button CreateStyledButton(string text, int x, int y, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(200, 45),
                Location = new Point(x, y),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadEventsToCalendar()
        {
            calendarList.Items.Clear();
            if (DataStore.Events.Any())
            {
                foreach (var ev in DataStore.Events.OrderBy(e => e.DateTime))
                    calendarList.Items.Add($"{ev.DateTime:dd.MM.yyyy HH:mm} - {ev.Title}");
            }
            else
            {
                calendarList.Items.Add("Нет запланированных мероприятий");
                calendarList.ForeColor = Color.Gray;
            }
        }

        private void ShowAddPanel()
        {
            dynamicPanel.Controls.Clear();
            var form = new AddEventForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            dynamicPanel.Controls.Add(form);
            form.Show();
            form.FormClosed += (s, e) => LoadEventsToCalendar();
        }

        private void ShowSearchPanel()
        {
            dynamicPanel.Controls.Clear();
            var form = new SearchForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            dynamicPanel.Controls.Add(form);
            form.Show();
        }

        private void ShowEditPanel()
        {
            dynamicPanel.Controls.Clear();
            var form = new EditEventForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            dynamicPanel.Controls.Add(form);
            form.Show();

            calendarList.SelectedIndexChanged += (s, e) =>
            {
                if (calendarList.SelectedIndex != -1)
                {
                    var selectedEvent = DataStore.Events[calendarList.SelectedIndex];
                    form.SetEventToEdit(selectedEvent);
                }
            };

            form.FormClosed += (s, e) => LoadEventsToCalendar();
        }
    }
}