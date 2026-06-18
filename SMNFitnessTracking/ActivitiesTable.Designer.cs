namespace SMNFitnessTracking
{
    partial class ActivitiesTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActivitiesTable));
            this.lblUserName = new System.Windows.Forms.Label();
            this.dgwtable = new System.Windows.Forms.DataGridView();
            this.btnload = new System.Windows.Forms.Button();
            this.btnquit = new System.Windows.Forms.Button();
            this.txttable = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgwtable)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.lblUserName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblUserName.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.Navy;
            this.lblUserName.Location = new System.Drawing.Point(32, 29);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(103, 20);
            this.lblUserName.TabIndex = 16;
            this.lblUserName.Text = "User Name=";
            this.lblUserName.Click += new System.EventHandler(this.lblUserID_Click);
            // 
            // dgwtable
            // 
            this.dgwtable.AllowUserToOrderColumns = true;
            this.dgwtable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwtable.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.dgwtable.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgwtable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwtable.GridColor = System.Drawing.Color.Navy;
            this.dgwtable.Location = new System.Drawing.Point(32, 92);
            this.dgwtable.Name = "dgwtable";
            this.dgwtable.ReadOnly = true;
            this.dgwtable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgwtable.Size = new System.Drawing.Size(285, 157);
            this.dgwtable.StandardTab = true;
            this.dgwtable.TabIndex = 17;
            this.dgwtable.Visible = false;
            this.dgwtable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgwtable_CellContentClick);
            // 
            // btnload
            // 
            this.btnload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.btnload.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnload.BackgroundImage")));
            this.btnload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnload.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnload.ForeColor = System.Drawing.Color.Navy;
            this.btnload.Location = new System.Drawing.Point(32, 273);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(133, 50);
            this.btnload.TabIndex = 18;
            this.btnload.Text = "Show Table";
            this.btnload.UseVisualStyleBackColor = false;
            this.btnload.Click += new System.EventHandler(this.btnload_Click);
            // 
            // btnquit
            // 
            this.btnquit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.btnquit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnquit.BackgroundImage")));
            this.btnquit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnquit.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnquit.ForeColor = System.Drawing.Color.Navy;
            this.btnquit.Location = new System.Drawing.Point(210, 273);
            this.btnquit.Name = "btnquit";
            this.btnquit.Size = new System.Drawing.Size(107, 50);
            this.btnquit.TabIndex = 25;
            this.btnquit.Text = "Quit";
            this.btnquit.UseVisualStyleBackColor = false;
            this.btnquit.Click += new System.EventHandler(this.btnquit_Click);
            // 
            // txttable
            // 
            this.txttable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.txttable.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttable.ForeColor = System.Drawing.Color.Navy;
            this.txttable.Location = new System.Drawing.Point(68, 60);
            this.txttable.Name = "txttable";
            this.txttable.Size = new System.Drawing.Size(210, 26);
            this.txttable.TabIndex = 26;
            this.txttable.Text = "Your Activities Goal Result";
            this.txttable.Visible = false;
            // 
            // ActivitiesTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(175)))), ((int)(((byte)(253)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(532, 348);
            this.Controls.Add(this.txttable);
            this.Controls.Add(this.btnquit);
            this.Controls.Add(this.btnload);
            this.Controls.Add(this.dgwtable);
            this.Controls.Add(this.lblUserName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ActivitiesTable";
            this.Text = "Fitness Tracking";
            this.Load += new System.EventHandler(this.ActivitiesTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwtable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.DataGridView dgwtable;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.Button btnquit;
        private System.Windows.Forms.TextBox txttable;
    }
}