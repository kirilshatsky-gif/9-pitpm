namespace _9
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtX;
        private Button btnCompute;
        private Button btnIntegrationTest;
        private DataGridView dataGridView1;
        private Label lblSin, lblCos, lblTan, lblCsc, lblSec, lblCot;
        private Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtX = new TextBox();
            this.btnCompute = new Button();
            this.btnIntegrationTest = new Button();
            this.dataGridView1 = new DataGridView();
            this.lblSin = new Label();
            this.lblCos = new Label();
            this.lblTan = new Label();
            this.lblCsc = new Label();
            this.lblSec = new Label();
            this.lblCot = new Label();
            this.label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // txtX
            this.txtX.Location = new System.Drawing.Point(120, 20);
            this.txtX.Size = new Size(150, 23);
            this.txtX.Text = "0.785398"; // π/4

            // label1
            this.label1.Text = "x (радианы):";
            this.label1.Location = new Point(20, 23);
            this.label1.AutoSize = true;

            // btnCompute
            this.btnCompute.Text = "Вычислить";
            this.btnCompute.Location = new Point(300, 18);
            this.btnCompute.Size = new Size(100, 30);
            this.btnCompute.Click += new EventHandler(this.btnCompute_Click);

            // btnIntegrationTest
            this.btnIntegrationTest.Text = "Интеграционный тест";
            this.btnIntegrationTest.Location = new Point(420, 18);
            this.btnIntegrationTest.Size = new Size(150, 30);
            this.btnIntegrationTest.Click += new EventHandler(this.btnIntegrationTest_Click);

            // Labels результатов
            lblSin = CreateResultLabel("Sin: ", 20, 70);
            lblCos = CreateResultLabel("Cos: ", 20, 100);
            lblTan = CreateResultLabel("Tan: ", 20, 130);
            lblCsc = CreateResultLabel("Csc: ", 20, 160);
            lblSec = CreateResultLabel("Sec: ", 20, 190);
            lblCot = CreateResultLabel("Cot: ", 20, 220);

            // DataGridView
            this.dataGridView1.Location = new Point(20, 260);
            this.dataGridView1.Size = new Size(750, 300);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ReadOnly = true;

            // Form1
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.btnIntegrationTest);
            this.Controls.Add(lblSin);
            this.Controls.Add(lblCos);
            this.Controls.Add(lblTan);
            this.Controls.Add(lblCsc);
            this.Controls.Add(lblSec);
            this.Controls.Add(lblCot);
            this.Controls.Add(this.dataGridView1);
            this.Text = "Лабораторная работа №9 – Интеграционное тестирование";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label CreateResultLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(300, 25);
            return lbl;
        }
    }
}