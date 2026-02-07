using System.Drawing;

namespace laba5
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxMovie;
        private System.Windows.Forms.ComboBox comboBoxLanguage;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox textBoxResult;

        private void InitializeComponent()
        {
            this.comboBoxMovie = new System.Windows.Forms.ComboBox();
            this.comboBoxLanguage = new System.Windows.Forms.ComboBox();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            this.BackColor = Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(700, 300);
            this.Text = "Кинопрокат";
            this.Font = new Font("Segoe UI", 10);

            this.btnOrder.Text = "Заказать ";
            this.btnOrder.Location = new Point(30, 20);
            this.btnOrder.Size = new Size(120, 40);
            this.btnOrder.BackColor = Color.MediumSeaGreen;
            this.btnOrder.ForeColor = Color.White;
            this.btnOrder.FlatStyle = FlatStyle.Flat;
            this.btnOrder.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);

            this.btnClear.Text = "Очистить ";
            this.btnClear.Location = new Point(160, 20);
            this.btnClear.Size = new Size(120, 40);
            this.btnClear.BackColor = Color.Crimson;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnClear.Click += (s, e) => textBoxResult.Clear();

            this.btnExit.Text = "Выход ";
            this.btnExit.Location = new Point(290, 20);
            this.btnExit.Size = new Size(120, 40);
            this.btnExit.BackColor = Color.Orange;
            this.btnExit.ForeColor = Color.White;
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnExit.Click += (s, e) => this.Close();

            this.comboBoxMovie.Items.AddRange(new object[] {
                "Inception",
                "Interstellar",
                "The Matrix",
                "Helsing"
            });
            this.comboBoxMovie.Location = new Point(30, 80);
            this.comboBoxMovie.Size = new Size(200, 30);
            this.comboBoxMovie.BackColor = Color.Lavender;
            this.comboBoxMovie.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.comboBoxMovie.DropDownStyle = ComboBoxStyle.DropDownList;

            this.comboBoxLanguage.Items.AddRange(new object[] {
                "English",
                "Русский"});
            this.comboBoxLanguage.Location = new Point(30, 120);
            this.comboBoxLanguage.Size = new Size(200, 30);
            this.comboBoxLanguage.BackColor = Color.Lavender;
            this.comboBoxLanguage.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.comboBoxLanguage.DropDownStyle = ComboBoxStyle.DropDownList;

            this.textBoxResult.Multiline = true;
            this.textBoxResult.Location = new Point(260, 80);
            this.textBoxResult.Size = new Size(400, 180);
            this.textBoxResult.BackColor = Color.White;
            this.textBoxResult.Font = new Font("Consolas", 10, FontStyle.Regular);
            this.textBoxResult.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxResult.ReadOnly = true;

            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.comboBoxMovie);
            this.Controls.Add(this.comboBoxLanguage);
            this.Controls.Add(this.textBoxResult);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
