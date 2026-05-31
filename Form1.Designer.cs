namespace CourseWork_OOP
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBoxGrid = new System.Windows.Forms.PictureBox();
            this.panelControl = new System.Windows.Forms.Panel();
            this.btnStartPause = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblTick = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numGridSize = new System.Windows.Forms.NumericUpDown();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGrid)).BeginInit();
            this.panelControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGridSize)).BeginInit();
            this.SuspendLayout();

            // pictureBoxGrid (Полотно симуляції)
            this.pictureBoxGrid.BackColor = System.Drawing.Color.White;
            this.pictureBoxGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxGrid.Location = new System.Drawing.Point(0, 60);
            this.pictureBoxGrid.Name = "pictureBoxGrid";
            this.pictureBoxGrid.Size = new System.Drawing.Size(800, 740);
            this.pictureBoxGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxGrid_Paint);

            // panelControl (Панель керування)
            this.panelControl.BackColor = System.Drawing.Color.LightGray;
            this.panelControl.Controls.Add(this.numGridSize);
            this.panelControl.Controls.Add(this.label1);
            this.panelControl.Controls.Add(this.lblTick);
            this.panelControl.Controls.Add(this.btnReset);
            this.panelControl.Controls.Add(this.btnStartPause);
            this.panelControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl.Location = new System.Drawing.Point(0, 0);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(800, 60);

            // btnStartPause
            this.btnStartPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartPause.Location = new System.Drawing.Point(12, 12);
            this.btnStartPause.Name = "btnStartPause";
            this.btnStartPause.Size = new System.Drawing.Size(120, 35);
            this.btnStartPause.Text = "Старт";
            this.btnStartPause.Click += new System.EventHandler(this.btnStartPause_Click);

            // btnReset
            this.btnReset.Location = new System.Drawing.Point(138, 12);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 35);
            this.btnReset.Text = "Скинути";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(260, 22);
            this.label1.Name = "label1";
            this.label1.Text = "Розмір сітки (n x n):";

            // numGridSize
            this.numGridSize.Increment = new decimal(new int[] { 2, 0, 0, 0 });
            this.numGridSize.Location = new System.Drawing.Point(380, 20);
            this.numGridSize.Maximum = new decimal(new int[] { 201, 0, 0, 0 });
            this.numGridSize.Minimum = new decimal(new int[] { 11, 0, 0, 0 });
            this.numGridSize.Name = "numGridSize";
            this.numGridSize.Size = new System.Drawing.Size(60, 23);
            this.numGridSize.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numGridSize.ValueChanged += new System.EventHandler(this.numGridSize_ValueChanged);

            // lblTick
            this.lblTick.AutoSize = true;
            this.lblTick.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTick.Location = new System.Drawing.Point(470, 18);
            this.lblTick.Name = "lblTick";
            this.lblTick.Text = "Час (Крок): 0";

            // timer1
            this.timer1.Interval = 100; // Швидкість симуляції (100 мс)
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 800);
            this.Controls.Add(this.pictureBoxGrid);
            this.Controls.Add(this.panelControl);
            this.Name = "Form1";
            this.Text = "Курсова Робота (120 балів) - Симуляція епідемії";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGrid)).EndInit();
            this.panelControl.ResumeLayout(false);
            this.panelControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGridSize)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.PictureBox pictureBoxGrid;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.Button btnStartPause;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblTick;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numGridSize;
        private System.Windows.Forms.Timer timer1;
    }
}