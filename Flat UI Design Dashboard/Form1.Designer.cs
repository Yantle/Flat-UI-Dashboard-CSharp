namespace Flat_UI_Design_Dashboard
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            pnlNav = new Panel();
            btnSettings = new Button();
            btnContactUs = new Button();
            btnCalender = new Button();
            btnAnalytics = new Button();
            btnDashboard = new Button();
            panel2 = new Panel();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            panel3 = new Panel();
            pictureBox2 = new PictureBox();
            label6 = new Label();
            label4 = new Label();
            label5 = new Label();
            panel4 = new Panel();
            pictureBox3 = new PictureBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            panel5 = new Panel();
            progressBar1 = new ProgressBar();
            label12 = new Label();
            errorProvider1 = new ErrorProvider(components);
            label10 = new Label();
            panel6 = new Panel();
            label14 = new Label();
            pictureBox4 = new PictureBox();
            panel7 = new Panel();
            label15 = new Label();
            label11 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(24, 30, 54);
            panel1.Controls.Add(pnlNav);
            panel1.Controls.Add(btnSettings);
            panel1.Controls.Add(btnContactUs);
            panel1.Controls.Add(btnCalender);
            panel1.Controls.Add(btnAnalytics);
            panel1.Controls.Add(btnDashboard);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(196, 600);
            panel1.TabIndex = 0;
            // 
            // pnlNav
            // 
            pnlNav.BackColor = Color.FromArgb(0, 126, 249);
            pnlNav.Location = new Point(0, 162);
            pnlNav.Name = "pnlNav";
            pnlNav.Size = new Size(3, 100);
            pnlNav.TabIndex = 6;
            // 
            // btnSettings
            // 
            btnSettings.Dock = DockStyle.Bottom;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSettings.ForeColor = Color.FromArgb(0, 126, 249);
            btnSettings.Image = Properties.Resources.icons8_settings_30;
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(0, 550);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(196, 50);
            btnSettings.TabIndex = 5;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            btnSettings.Leave += btnSettings_Leave;
            // 
            // btnContactUs
            // 
            btnContactUs.Dock = DockStyle.Top;
            btnContactUs.FlatAppearance.BorderSize = 0;
            btnContactUs.FlatStyle = FlatStyle.Flat;
            btnContactUs.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContactUs.ForeColor = Color.FromArgb(0, 126, 249);
            btnContactUs.Image = Properties.Resources.icons8_contact_us_30;
            btnContactUs.ImageAlign = ContentAlignment.MiddleLeft;
            btnContactUs.Location = new Point(0, 325);
            btnContactUs.Name = "btnContactUs";
            btnContactUs.Size = new Size(196, 56);
            btnContactUs.TabIndex = 4;
            btnContactUs.Text = "Contact Us";
            btnContactUs.UseVisualStyleBackColor = true;
            btnContactUs.Click += btnContactUs_Click;
            btnContactUs.Leave += btnContactUs_Leave;
            // 
            // btnCalender
            // 
            btnCalender.Dock = DockStyle.Top;
            btnCalender.FlatAppearance.BorderSize = 0;
            btnCalender.FlatStyle = FlatStyle.Flat;
            btnCalender.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalender.ForeColor = Color.FromArgb(0, 126, 249);
            btnCalender.Image = Properties.Resources.icons8_calender_64;
            btnCalender.ImageAlign = ContentAlignment.MiddleLeft;
            btnCalender.Location = new Point(0, 270);
            btnCalender.Name = "btnCalender";
            btnCalender.Size = new Size(196, 55);
            btnCalender.TabIndex = 3;
            btnCalender.Text = "Calender";
            btnCalender.UseVisualStyleBackColor = true;
            btnCalender.Click += btnCalender_Click;
            btnCalender.Leave += btnCalender_Leave;
            // 
            // btnAnalytics
            // 
            btnAnalytics.Dock = DockStyle.Top;
            btnAnalytics.FlatAppearance.BorderSize = 0;
            btnAnalytics.FlatStyle = FlatStyle.Flat;
            btnAnalytics.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnalytics.ForeColor = Color.FromArgb(0, 126, 249);
            btnAnalytics.Image = Properties.Resources.icons8_combo_chart_50;
            btnAnalytics.ImageAlign = ContentAlignment.MiddleLeft;
            btnAnalytics.Location = new Point(0, 213);
            btnAnalytics.Name = "btnAnalytics";
            btnAnalytics.Size = new Size(196, 57);
            btnAnalytics.TabIndex = 2;
            btnAnalytics.Text = "Analytics";
            btnAnalytics.UseVisualStyleBackColor = true;
            btnAnalytics.Click += btnAnalytics_Click;
            btnAnalytics.Leave += btnAnalytics_Leave;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.FromArgb(0, 126, 249);
            btnDashboard.Image = Properties.Resources.icons8_home_481;
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(0, 156);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(196, 57);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            btnDashboard.Leave += btnDashboard_Leave;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(196, 156);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(158, 161, 178);
            label2.Location = new Point(25, 117);
            label2.Name = "label2";
            label2.Size = new Size(147, 16);
            label2.TabIndex = 2;
            label2.Text = "Some User text here";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 49, 210);
            label1.Location = new Point(44, 77);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 1;
            label1.Text = "User Name";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(74, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(47, 46);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft PhagsPa", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(158, 161, 176);
            label3.Location = new Point(221, 28);
            label3.Name = "label3";
            label3.Size = new Size(199, 46);
            label3.TabIndex = 1;
            label3.Text = "Dashboard";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(74, 79, 99);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = SystemColors.ScrollBar;
            textBox1.Location = new Point(652, 46);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(292, 28);
            textBox1.TabIndex = 2;
            textBox1.Text = "Search for something";
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(972, 46);
            button1.Name = "button1";
            button1.Size = new Size(25, 25);
            button1.TabIndex = 3;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(27, 42, 64);
            panel3.Controls.Add(pictureBox2);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(234, 115);
            panel3.Name = "panel3";
            panel3.Size = new Size(311, 155);
            panel3.TabIndex = 4;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.icons8_earning_64;
            pictureBox2.Location = new Point(211, 37);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(74, 73);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Nirmala UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(159, 151, 176);
            label6.Location = new Point(15, 98);
            label6.Name = "label6";
            label6.Size = new Size(178, 23);
            label6.TabIndex = 2;
            label6.Text = "Details of Last 28 days";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 146, 249);
            label4.Location = new Point(15, 45);
            label4.Name = "label4";
            label4.Size = new Size(123, 39);
            label4.TabIndex = 1;
            label4.Text = "R1234";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Nirmala UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(15, 14);
            label5.Name = "label5";
            label5.Size = new Size(102, 31);
            label5.TabIndex = 0;
            label5.Text = "Earnings";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(27, 42, 64);
            panel4.Controls.Add(pictureBox3);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(label9);
            panel4.Location = new Point(586, 115);
            panel4.Name = "panel4";
            panel4.Size = new Size(311, 155);
            panel4.TabIndex = 5;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(211, 37);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(74, 73);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Nirmala UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(159, 151, 176);
            label7.Location = new Point(15, 98);
            label7.Name = "label7";
            label7.Size = new Size(178, 23);
            label7.TabIndex = 2;
            label7.Text = "Details of Last 28 days";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(50, 226, 178);
            label8.Location = new Point(15, 45);
            label8.Name = "label8";
            label8.Size = new Size(102, 39);
            label8.TabIndex = 1;
            label8.Text = "12K+";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Nirmala UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(15, 14);
            label9.Name = "label9";
            label9.Size = new Size(118, 31);
            label9.TabIndex = 0;
            label9.Text = "Download";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(27, 42, 64);
            panel5.Controls.Add(label10);
            panel5.Controls.Add(progressBar1);
            panel5.Controls.Add(label12);
            panel5.Location = new Point(234, 305);
            panel5.Name = "panel5";
            panel5.Size = new Size(311, 230);
            panel5.TabIndex = 6;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(82, 84);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(125, 29);
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 1;
            progressBar1.Click += progressBar1_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Nirmala UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.White;
            label12.Location = new Point(15, 14);
            label12.Name = "label12";
            label12.Size = new Size(165, 31);
            label12.TabIndex = 0;
            label12.Text = "Some Progress";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Nirmala UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(159, 151, 176);
            label10.Location = new Point(43, 139);
            label10.Name = "label10";
            label10.Size = new Size(215, 46);
            label10.TabIndex = 4;
            label10.Text = "Enter some Text related to \r\nApplication or Progress\r\n";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(27, 42, 64);
            panel6.Controls.Add(pictureBox4);
            panel6.Controls.Add(label14);
            panel6.Location = new Point(586, 305);
            panel6.Name = "panel6";
            panel6.Size = new Size(528, 208);
            panel6.TabIndex = 6;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Nirmala UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Location = new Point(15, 14);
            label14.Name = "label14";
            label14.Size = new Size(148, 31);
            label14.TabIndex = 0;
            label14.Text = "Some graphs";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(31, 64);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(473, 121);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 4;
            pictureBox4.TabStop = false;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(27, 42, 64);
            panel7.Controls.Add(label11);
            panel7.Controls.Add(label15);
            panel7.Location = new Point(927, 117);
            panel7.Name = "panel7";
            panel7.Size = new Size(187, 153);
            panel7.TabIndex = 6;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Nirmala UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.White;
            label15.Location = new Point(15, 14);
            label15.Name = "label15";
            label15.Size = new Size(118, 31);
            label15.TabIndex = 0;
            label15.Text = "Download";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Nirmala UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(159, 151, 176);
            label11.Location = new Point(15, 53);
            label11.Name = "label11";
            label11.Size = new Size(130, 92);
            label11.TabIndex = 4;
            label11.Text = "Some extra text\r\nhere to make\r\nthe tab more\r\nattractive";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(1171, 600);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private Button btnDashboard;
        private Button btnContactUs;
        private Button btnCalender;
        private Button btnAnalytics;
        private Button btnSettings;
        private Panel pnlNav;
        private Label label3;
        private TextBox textBox1;
        private Button button1;
        private Panel panel3;
        private Label label6;
        private Label label4;
        private Label label5;
        private PictureBox pictureBox2;
        private Panel panel4;
        private PictureBox pictureBox3;
        private Label label7;
        private Label label8;
        private Label label9;
        private Panel panel5;
        private Label label12;
        private ErrorProvider errorProvider1;
        private ProgressBar progressBar1;
        private Label label10;
        private Panel panel6;
        private PictureBox pictureBox4;
        private Label label14;
        private Panel panel7;
        private Label label11;
        private Label label15;
    }
}
