namespace SMNFitnessTracking
{
    partial class Activity
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Activity));
            this.lblUserName = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoelliptical = new System.Windows.Forms.RadioButton();
            this.rdojogging = new System.Windows.Forms.RadioButton();
            this.rdcycling = new System.Windows.Forms.RadioButton();
            this.rdoyoga = new System.Windows.Forms.RadioButton();
            this.rdoSwimming = new System.Windows.Forms.RadioButton();
            this.rdoWalking = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboMetric3 = new System.Windows.Forms.ComboBox();
            this.txtMertric2 = new System.Windows.Forms.TextBox();
            this.txtMetric1 = new System.Windows.Forms.TextBox();
            this.lblMetric3 = new System.Windows.Forms.Label();
            this.lblMetric2 = new System.Windows.Forms.Label();
            this.lblMetric1 = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotalCalorie = new System.Windows.Forms.Label();
            this.lblTodayCalorie = new System.Windows.Forms.Label();
            this.lblGoal = new System.Windows.Forms.Label();
            this.lbldate = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pbimage = new System.Windows.Forms.PictureBox();
            this.lblact = new System.Windows.Forms.Label();
            this.btnload = new System.Windows.Forms.Button();
            this.btnquit = new System.Windows.Forms.Button();
            this.lblactivity = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbimage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.lblUserName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblUserName.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.Navy;
            this.lblUserName.Location = new System.Drawing.Point(36, 19);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(103, 20);
            this.lblUserName.TabIndex = 15;
            this.lblUserName.Text = "User Name=";
            this.lblUserName.Click += new System.EventHandler(this.lblUserName_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("groupBox1.BackgroundImage")));
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox1.Controls.Add(this.rdoelliptical);
            this.groupBox1.Controls.Add(this.rdojogging);
            this.groupBox1.Controls.Add(this.rdcycling);
            this.groupBox1.Controls.Add(this.rdoyoga);
            this.groupBox1.Controls.Add(this.rdoSwimming);
            this.groupBox1.Controls.Add(this.rdoWalking);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Navy;
            this.groupBox1.Location = new System.Drawing.Point(36, 55);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(469, 133);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Activities";
            // 
            // rdoelliptical
            // 
            this.rdoelliptical.AutoSize = true;
            this.rdoelliptical.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.rdoelliptical.Location = new System.Drawing.Point(190, 91);
            this.rdoelliptical.Name = "rdoelliptical";
            this.rdoelliptical.Size = new System.Drawing.Size(157, 22);
            this.rdoelliptical.TabIndex = 5;
            this.rdoelliptical.TabStop = true;
            this.rdoelliptical.Text = "Elliptical Exercise";
            this.rdoelliptical.UseVisualStyleBackColor = true;
            this.rdoelliptical.CheckedChanged += new System.EventHandler(this.rdoelliptical_CheckedChanged);
            // 
            // rdojogging
            // 
            this.rdojogging.AutoSize = true;
            this.rdojogging.Location = new System.Drawing.Point(377, 91);
            this.rdojogging.Name = "rdojogging";
            this.rdojogging.Size = new System.Drawing.Size(86, 22);
            this.rdojogging.TabIndex = 4;
            this.rdojogging.TabStop = true;
            this.rdojogging.Text = "Jogging";
            this.rdojogging.UseVisualStyleBackColor = true;
            this.rdojogging.CheckedChanged += new System.EventHandler(this.rdojogging_CheckedChanged);
            // 
            // rdcycling
            // 
            this.rdcycling.AutoSize = true;
            this.rdcycling.Location = new System.Drawing.Point(36, 91);
            this.rdcycling.Name = "rdcycling";
            this.rdcycling.Size = new System.Drawing.Size(82, 22);
            this.rdcycling.TabIndex = 3;
            this.rdcycling.TabStop = true;
            this.rdcycling.Text = "Cycling";
            this.rdcycling.UseVisualStyleBackColor = true;
            this.rdcycling.CheckedChanged += new System.EventHandler(this.rdcycling_CheckedChanged);
            // 
            // rdoyoga
            // 
            this.rdoyoga.AutoSize = true;
            this.rdoyoga.Location = new System.Drawing.Point(377, 26);
            this.rdoyoga.Name = "rdoyoga";
            this.rdoyoga.Size = new System.Drawing.Size(63, 22);
            this.rdoyoga.TabIndex = 2;
            this.rdoyoga.TabStop = true;
            this.rdoyoga.Text = "Yoga";
            this.rdoyoga.UseVisualStyleBackColor = true;
            this.rdoyoga.CheckedChanged += new System.EventHandler(this.rdoyoga_CheckedChanged);
            // 
            // rdoSwimming
            // 
            this.rdoSwimming.AutoSize = true;
            this.rdoSwimming.Location = new System.Drawing.Point(190, 26);
            this.rdoSwimming.Name = "rdoSwimming";
            this.rdoSwimming.Size = new System.Drawing.Size(105, 22);
            this.rdoSwimming.TabIndex = 1;
            this.rdoSwimming.TabStop = true;
            this.rdoSwimming.Text = "Swimming";
            this.rdoSwimming.UseVisualStyleBackColor = true;
            this.rdoSwimming.CheckedChanged += new System.EventHandler(this.rdoSwimming_CheckedChanged);
            // 
            // rdoWalking
            // 
            this.rdoWalking.AutoSize = true;
            this.rdoWalking.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoWalking.Location = new System.Drawing.Point(36, 26);
            this.rdoWalking.Name = "rdoWalking";
            this.rdoWalking.Size = new System.Drawing.Size(86, 22);
            this.rdoWalking.TabIndex = 0;
            this.rdoWalking.TabStop = true;
            this.rdoWalking.Text = "Walking";
            this.rdoWalking.UseVisualStyleBackColor = true;
            this.rdoWalking.CheckedChanged += new System.EventHandler(this.rdoWalking_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("groupBox2.BackgroundImage")));
            this.groupBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox2.Controls.Add(this.cboMetric3);
            this.groupBox2.Controls.Add(this.txtMertric2);
            this.groupBox2.Controls.Add(this.txtMetric1);
            this.groupBox2.Controls.Add(this.lblMetric3);
            this.groupBox2.Controls.Add(this.lblMetric2);
            this.groupBox2.Controls.Add(this.lblMetric1);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Navy;
            this.groupBox2.Location = new System.Drawing.Point(36, 240);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(308, 201);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Calorie Burn Formula";
            // 
            // cboMetric3
            // 
            this.cboMetric3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.cboMetric3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMetric3.ForeColor = System.Drawing.Color.Navy;
            this.cboMetric3.FormattingEnabled = true;
            this.cboMetric3.Location = new System.Drawing.Point(135, 154);
            this.cboMetric3.Name = "cboMetric3";
            this.cboMetric3.Size = new System.Drawing.Size(97, 26);
            this.cboMetric3.TabIndex = 18;
            // 
            // txtMertric2
            // 
            this.txtMertric2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.txtMertric2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMertric2.ForeColor = System.Drawing.Color.Navy;
            this.txtMertric2.Location = new System.Drawing.Point(135, 98);
            this.txtMertric2.Name = "txtMertric2";
            this.txtMertric2.Size = new System.Drawing.Size(119, 26);
            this.txtMertric2.TabIndex = 4;
            // 
            // txtMetric1
            // 
            this.txtMetric1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.txtMetric1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMetric1.ForeColor = System.Drawing.Color.Navy;
            this.txtMetric1.Location = new System.Drawing.Point(135, 39);
            this.txtMetric1.Name = "txtMetric1";
            this.txtMetric1.Size = new System.Drawing.Size(119, 26);
            this.txtMetric1.TabIndex = 3;
            this.txtMetric1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblMetric3
            // 
            this.lblMetric3.AutoSize = true;
            this.lblMetric3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMetric3.Location = new System.Drawing.Point(18, 160);
            this.lblMetric3.Name = "lblMetric3";
            this.lblMetric3.Size = new System.Drawing.Size(45, 20);
            this.lblMetric3.TabIndex = 2;
            this.lblMetric3.Text = "MET";
            this.lblMetric3.Click += new System.EventHandler(this.lblMetric3_Click);
            // 
            // lblMetric2
            // 
            this.lblMetric2.AutoSize = true;
            this.lblMetric2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMetric2.Location = new System.Drawing.Point(17, 101);
            this.lblMetric2.Name = "lblMetric2";
            this.lblMetric2.Size = new System.Drawing.Size(74, 20);
            this.lblMetric2.TabIndex = 1;
            this.lblMetric2.Text = "Time(hr)";
            // 
            // lblMetric1
            // 
            this.lblMetric1.AutoSize = true;
            this.lblMetric1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMetric1.Location = new System.Drawing.Point(18, 42);
            this.lblMetric1.Name = "lblMetric1";
            this.lblMetric1.Size = new System.Drawing.Size(91, 20);
            this.lblMetric1.TabIndex = 0;
            this.lblMetric1.Text = "Weight(kg)";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.btnCalculate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCalculate.BackgroundImage")));
            this.btnCalculate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCalculate.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.ForeColor = System.Drawing.Color.Navy;
            this.btnCalculate.Location = new System.Drawing.Point(127, 455);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(107, 50);
            this.btnCalculate.TabIndex = 18;
            this.btnCalculate.Text = "Caculate";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("groupBox3.BackgroundImage")));
            this.groupBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox3.Controls.Add(this.lblStatus);
            this.groupBox3.Controls.Add(this.lblTotalCalorie);
            this.groupBox3.Controls.Add(this.lblTodayCalorie);
            this.groupBox3.Controls.Add(this.lblGoal);
            this.groupBox3.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.Navy;
            this.groupBox3.Location = new System.Drawing.Point(511, 240);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(308, 201);
            this.groupBox3.TabIndex = 19;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Result Show";
            this.groupBox3.Visible = false;
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblStatus.Location = new System.Drawing.Point(19, 160);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(72, 20);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status =";
            // 
            // lblTotalCalorie
            // 
            this.lblTotalCalorie.AutoSize = true;
            this.lblTotalCalorie.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTotalCalorie.Location = new System.Drawing.Point(19, 124);
            this.lblTotalCalorie.Name = "lblTotalCalorie";
            this.lblTotalCalorie.Size = new System.Drawing.Size(164, 20);
            this.lblTotalCalorie.TabIndex = 2;
            this.lblTotalCalorie.Text = "Total Burnt Calorie =";
            // 
            // lblTodayCalorie
            // 
            this.lblTodayCalorie.AutoSize = true;
            this.lblTodayCalorie.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTodayCalorie.Location = new System.Drawing.Point(19, 91);
            this.lblTodayCalorie.Name = "lblTodayCalorie";
            this.lblTodayCalorie.Size = new System.Drawing.Size(173, 20);
            this.lblTodayCalorie.TabIndex = 1;
            this.lblTodayCalorie.Text = "Today Burnt Calorie =";
            // 
            // lblGoal
            // 
            this.lblGoal.AutoSize = true;
            this.lblGoal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblGoal.Location = new System.Drawing.Point(19, 56);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new System.Drawing.Size(128, 20);
            this.lblGoal.TabIndex = 0;
            this.lblGoal.Text = "Target Calorie =";
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.lbldate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbldate.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldate.ForeColor = System.Drawing.Color.Navy;
            this.lbldate.Location = new System.Drawing.Point(460, 19);
            this.lbldate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(45, 20);
            this.lbldate.TabIndex = 20;
            this.lbldate.Text = "Date";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pbimage
            // 
            this.pbimage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbimage.Location = new System.Drawing.Point(524, 55);
            this.pbimage.Name = "pbimage";
            this.pbimage.Size = new System.Drawing.Size(305, 133);
            this.pbimage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbimage.TabIndex = 21;
            this.pbimage.TabStop = false;
            this.pbimage.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lblact
            // 
            this.lblact.AutoSize = true;
            this.lblact.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblact.ForeColor = System.Drawing.Color.Navy;
            this.lblact.Location = new System.Drawing.Point(505, 455);
            this.lblact.Name = "lblact";
            this.lblact.Size = new System.Drawing.Size(0, 18);
            this.lblact.TabIndex = 22;
            // 
            // btnload
            // 
            this.btnload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.btnload.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnload.BackgroundImage")));
            this.btnload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnload.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnload.ForeColor = System.Drawing.Color.Navy;
            this.btnload.Location = new System.Drawing.Point(511, 455);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(168, 50);
            this.btnload.TabIndex = 23;
            this.btnload.Text = "Showing Table";
            this.btnload.UseVisualStyleBackColor = false;
            this.btnload.Visible = false;
            this.btnload.Click += new System.EventHandler(this.btnload_Click);
            // 
            // btnquit
            // 
            this.btnquit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.btnquit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnquit.BackgroundImage")));
            this.btnquit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnquit.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnquit.ForeColor = System.Drawing.Color.Navy;
            this.btnquit.Location = new System.Drawing.Point(712, 455);
            this.btnquit.Name = "btnquit";
            this.btnquit.Size = new System.Drawing.Size(107, 50);
            this.btnquit.TabIndex = 24;
            this.btnquit.Text = "Quit";
            this.btnquit.UseVisualStyleBackColor = false;
            this.btnquit.Visible = false;
            this.btnquit.Click += new System.EventHandler(this.btnquit_Click);
            // 
            // lblactivity
            // 
            this.lblactivity.AutoSize = true;
            this.lblactivity.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblactivity.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblactivity.ForeColor = System.Drawing.Color.Navy;
            this.lblactivity.Location = new System.Drawing.Point(608, 200);
            this.lblactivity.Name = "lblactivity";
            this.lblactivity.Size = new System.Drawing.Size(145, 20);
            this.lblactivity.TabIndex = 25;
            this.lblactivity.Text = "Name of Activities";
            // 
            // Activity
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(869, 535);
            this.Controls.Add(this.lblactivity);
            this.Controls.Add(this.btnquit);
            this.Controls.Add(this.btnload);
            this.Controls.Add(this.lblact);
            this.Controls.Add(this.pbimage);
            this.Controls.Add(this.lbldate);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblUserName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Activity";
            this.Text = "Fitness Tracking";
            this.Load += new System.EventHandler(this.Activity_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbimage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdoWalking;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdoelliptical;
        private System.Windows.Forms.RadioButton rdojogging;
        private System.Windows.Forms.RadioButton rdcycling;
        private System.Windows.Forms.RadioButton rdoyoga;
        private System.Windows.Forms.RadioButton rdoSwimming;
        private System.Windows.Forms.Label lblMetric2;
        private System.Windows.Forms.Label lblMetric1;
        private System.Windows.Forms.TextBox txtMetric1;
        private System.Windows.Forms.Label lblMetric3;
        private System.Windows.Forms.ComboBox cboMetric3;
        private System.Windows.Forms.TextBox txtMertric2;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTotalCalorie;
        private System.Windows.Forms.Label lblTodayCalorie;
        private System.Windows.Forms.Label lblGoal;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pbimage;
        private System.Windows.Forms.Label lblact;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.Button btnquit;
        private System.Windows.Forms.Label lblactivity;
    }
}