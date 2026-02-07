namespace laba6._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox comboBoxPattern;
        private Button btnRun;
        private TextBox textBoxResult;
        private Label lblTitle;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboBoxPattern = new ComboBox();
            this.btnRun = new Button();
            this.textBoxResult = new TextBox();
            this.lblTitle = new Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "Демонстрация паттернов";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.AutoSize = true;
            // 
            // comboBoxPattern
            // 
            this.comboBoxPattern.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxPattern.Location = new System.Drawing.Point(20, 50);
            this.comboBoxPattern.Size = new System.Drawing.Size(200, 30);
            this.comboBoxPattern.BackColor = System.Drawing.Color.LightYellow;
            this.comboBoxPattern.ForeColor = System.Drawing.Color.DarkGreen;
            // 
            // btnRun
            this.btnRun.Location = new System.Drawing.Point(240, 50);
            this.btnRun.Size = new System.Drawing.Size(120, 30);
            this.btnRun.Text = "Выполнить";
            this.btnRun.ForeColor = System.Drawing.Color.Black;       // текст чёрный
            this.btnRun.BackColor = System.Drawing.Color.LightSkyBlue; // фон кнопки
            this.btnRun.FlatStyle = FlatStyle.Flat;                   // убираем объём и обводку
            this.btnRun.FlatAppearance.BorderSize = 0;                // полностью без рамки
            this.btnRun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);

            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(20, 100);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.ScrollBars = ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(460, 200);
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 11F);
            this.textBoxResult.BackColor = System.Drawing.Color.LavenderBlush;
            this.textBoxResult.ForeColor = System.Drawing.Color.DarkSlateBlue;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(500, 330);
            this.BackColor = System.Drawing.Color.MintCream;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.comboBoxPattern);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.textBoxResult);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Демонстрация паттернов";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}