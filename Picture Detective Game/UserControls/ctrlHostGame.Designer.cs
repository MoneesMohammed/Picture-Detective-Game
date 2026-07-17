namespace Picture_Detective_Game.UserControls
{
    partial class ctrlHostGame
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCopy = new System.Windows.Forms.Button();
            this.txtYourIPAddress = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCreateHost = new System.Windows.Forms.Button();
            this.txtYourNICENAME = new System.Windows.Forms.TextBox();
            this.pbNiceName = new System.Windows.Forms.PictureBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.pbBackground = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNiceName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBackground)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.WindowText;
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnCopy);
            this.groupBox1.Controls.Add(this.txtYourIPAddress);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.btnCreateHost);
            this.groupBox1.Controls.Add(this.txtYourNICENAME);
            this.groupBox1.Controls.Add(this.pbNiceName);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Window;
            this.groupBox1.Location = new System.Drawing.Point(433, 339);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(714, 585);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Host Game";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Picture_Detective_Game.Properties.Resources.IconTIP;
            this.pictureBox2.Location = new System.Drawing.Point(122, 506);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(25, 36);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 20;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.label1.Location = new System.Drawing.Point(153, 518);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(471, 24);
            this.label1.TabIndex = 18;
            this.label1.Text = "Share this IP with your friend so they can join the game.";
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.SystemColors.MenuText;
            this.btnCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopy.ForeColor = System.Drawing.SystemColors.Window;
            this.btnCopy.Location = new System.Drawing.Point(605, 230);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(77, 33);
            this.btnCopy.TabIndex = 10;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // txtYourIPAddress
            // 
            this.txtYourIPAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(11)))));
            this.txtYourIPAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtYourIPAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYourIPAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.txtYourIPAddress.Location = new System.Drawing.Point(253, 230);
            this.txtYourIPAddress.Name = "txtYourIPAddress";
            this.txtYourIPAddress.ReadOnly = true;
            this.txtYourIPAddress.Size = new System.Drawing.Size(303, 22);
            this.txtYourIPAddress.TabIndex = 9;
            this.txtYourIPAddress.Text = "Your IP address Will appear here ...";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::Picture_Detective_Game.Properties.Resources.txtYourIPAddress2;
            this.pictureBox1.Location = new System.Drawing.Point(157, 189);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(423, 88);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // btnCreateHost
            // 
            this.btnCreateHost.BackColor = System.Drawing.Color.Transparent;
            this.btnCreateHost.BackgroundImage = global::Picture_Detective_Game.Properties.Resources.btnCreateHost;
            this.btnCreateHost.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCreateHost.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnCreateHost.FlatAppearance.BorderSize = 0;
            this.btnCreateHost.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCreateHost.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCreateHost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateHost.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateHost.ForeColor = System.Drawing.Color.Transparent;
            this.btnCreateHost.Location = new System.Drawing.Point(165, 398);
            this.btnCreateHost.Name = "btnCreateHost";
            this.btnCreateHost.Size = new System.Drawing.Size(392, 74);
            this.btnCreateHost.TabIndex = 14;
            this.btnCreateHost.UseVisualStyleBackColor = false;
            this.btnCreateHost.Click += new System.EventHandler(this.btnCreateHost_Click);
            // 
            // txtYourNICENAME
            // 
            this.txtYourNICENAME.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(11)))));
            this.txtYourNICENAME.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtYourNICENAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYourNICENAME.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.txtYourNICENAME.Location = new System.Drawing.Point(254, 108);
            this.txtYourNICENAME.Name = "txtYourNICENAME";
            this.txtYourNICENAME.Size = new System.Drawing.Size(303, 22);
            this.txtYourNICENAME.TabIndex = 7;
            this.txtYourNICENAME.Text = "Enter your NiceName ...";
            // 
            // pbNiceName
            // 
            this.pbNiceName.BackColor = System.Drawing.Color.Transparent;
            this.pbNiceName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbNiceName.Image = global::Picture_Detective_Game.Properties.Resources.txtNickName;
            this.pbNiceName.Location = new System.Drawing.Point(157, 68);
            this.pbNiceName.Name = "pbNiceName";
            this.pbNiceName.Size = new System.Drawing.Size(423, 88);
            this.pbNiceName.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbNiceName.TabIndex = 6;
            this.pbNiceName.TabStop = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.BackgroundImage = global::Picture_Detective_Game.Properties.Resources.btnBACK;
            this.btnBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(16, 14);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(123, 53);
            this.btnBack.TabIndex = 2;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pbBackground
            // 
            this.pbBackground.Image = global::Picture_Detective_Game.Properties.Resources.bg;
            this.pbBackground.Location = new System.Drawing.Point(0, 0);
            this.pbBackground.Name = "pbBackground";
            this.pbBackground.Size = new System.Drawing.Size(1628, 1009);
            this.pbBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBackground.TabIndex = 1;
            this.pbBackground.TabStop = false;
            // 
            // ctrlHostGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.pbBackground);
            this.Name = "ctrlHostGame";
            this.Size = new System.Drawing.Size(1628, 1009);
            this.Load += new System.EventHandler(this.ctrlHostGame_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNiceName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBackground)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbBackground;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnCreateHost;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtYourNICENAME;
        private System.Windows.Forms.PictureBox pbNiceName;
        private System.Windows.Forms.TextBox txtYourIPAddress;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
