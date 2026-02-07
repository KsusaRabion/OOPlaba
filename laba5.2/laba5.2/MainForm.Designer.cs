using System.Drawing;
using System.Windows.Forms;

namespace laba5._2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelCanvas;
        private Label labelInfo;

        private void InitializeComponent()
        {
            this.panelCanvas = new Panel();
            this.labelInfo = new Label();
            this.SuspendLayout();

            this.Text = "Тетрис — Factory Method";
            this.BackColor = Color.FromArgb(245, 248, 255);
            this.ClientSize = new Size(330, 550);
            this.Font = new Font("Segoe UI", 10);

            this.labelInfo.Text = "—";
            this.labelInfo.Location = new Point(20, 20);
            this.labelInfo.AutoSize = true;
            this.labelInfo.ForeColor = Color.DarkSlateGray;
            this.labelInfo.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            this.panelCanvas.Location = new Point(20, 60);
            this.panelCanvas.Size = new Size(290, 480);
            this.panelCanvas.BackColor = Color.WhiteSmoke;
            this.panelCanvas.BorderStyle = BorderStyle.FixedSingle;

            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.panelCanvas);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
