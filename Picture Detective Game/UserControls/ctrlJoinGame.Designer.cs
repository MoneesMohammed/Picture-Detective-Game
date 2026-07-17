namespace Picture_Detective_Game.UserControls
{
    partial class ctrlJoinGame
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
            this.label2 = new System.Windows.Forms.Label();
            this.btnJoinGame = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtHostIPAddress = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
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
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnJoinGame);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtHostIPAddress);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.txtYourNICENAME);
            this.groupBox1.Controls.Add(this.pbNiceName);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Window;
            this.groupBox1.Location = new System.Drawing.Point(526, 333);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(714, 585);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Join Game";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(9)))), ((int)(((byte)(9)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(176)))), ((int)(((byte)(172)))));
            this.label2.Location = new System.Drawing.Point(241, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 18);
            this.label2.TabIndex = 20;
            this.label2.Text = "HOST IP ADDRESS";
            // 
            // btnJoinGame
            // 
            this.btnJoinGame.BackColor = System.Drawing.Color.Transparent;
            this.btnJoinGame.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnJoinGame.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnJoinGame.FlatAppearance.BorderSize = 0;
            this.btnJoinGame.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnJoinGame.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnJoinGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJoinGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJoinGame.ForeColor = System.Drawing.Color.Transparent;
            this.btnJoinGame.Image = global::Picture_Detective_Game.Properties.Resources.btnJoinGame1;
            this.btnJoinGame.Location = new System.Drawing.Point(165, 366);
            this.btnJoinGame.Name = "btnJoinGame";
            this.btnJoinGame.Size = new System.Drawing.Size(415, 81);
            this.btnJoinGame.TabIndex = 14;
            this.btnJoinGame.UseVisualStyleBackColor = false;
            this.btnJoinGame.Click += new System.EventHandler(this.btnJoinGame_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Picture_Detective_Game.Properties.Resources.IconTIP;
            this.pictureBox2.Location = new System.Drawing.Point(122, 518);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(25, 36);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 19;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.label1.Location = new System.Drawing.Point(153, 530);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(471, 24);
            this.label1.TabIndex = 18;
            this.label1.Text = "Ask your friend for the Host IP and enter it above to join.";
            // 
            // txtHostIPAddress
            // 
            this.txtHostIPAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(11)))));
            this.txtHostIPAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHostIPAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHostIPAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.txtHostIPAddress.Location = new System.Drawing.Point(253, 184);
            this.txtHostIPAddress.Name = "txtHostIPAddress";
            this.txtHostIPAddress.Size = new System.Drawing.Size(303, 22);
            this.txtHostIPAddress.TabIndex = 9;
            this.txtHostIPAddress.Text = "Your IP address Will appear here ...";
            this.txtHostIPAddress.Enter += new System.EventHandler(this.txtHostIPAddress_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::Picture_Detective_Game.Properties.Resources.txtYourIPAddress2;
            this.pictureBox1.Location = new System.Drawing.Point(157, 143);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(423, 88);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // txtYourNICENAME
            // 
            this.txtYourNICENAME.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(11)))));
            this.txtYourNICENAME.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtYourNICENAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYourNICENAME.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.txtYourNICENAME.Location = new System.Drawing.Point(254, 70);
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
            this.pbNiceName.Location = new System.Drawing.Point(157, 30);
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
            this.btnBack.Location = new System.Drawing.Point(23, 938);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(123, 53);
            this.btnBack.TabIndex = 3;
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
            this.pbBackground.TabIndex = 2;
            this.pbBackground.TabStop = false;
            // 
            // ctrlJoinGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.pbBackground);
            this.Name = "ctrlJoinGame";
            this.Size = new System.Drawing.Size(1628, 1009);
            this.Load += new System.EventHandler(this.ctrlJoinGame_Load);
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
        private System.Windows.Forms.Button btnJoinGame;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtHostIPAddress;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtYourNICENAME;
        private System.Windows.Forms.PictureBox pbNiceName;
        private System.Windows.Forms.Label label2;
    }
}
