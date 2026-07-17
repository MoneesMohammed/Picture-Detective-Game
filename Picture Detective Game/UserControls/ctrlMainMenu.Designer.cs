namespace Picture_Detective_Game.UserControls
{
    partial class ctrlMainMenu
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
            this.txtNiceName = new System.Windows.Forms.TextBox();
            this.pbNiceName = new System.Windows.Forms.PictureBox();
            this.btnJoinGame = new System.Windows.Forms.Button();
            this.btnHostGame = new System.Windows.Forms.Button();
            this.pbBackground = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbNiceName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBackground)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNiceName
            // 
            this.txtNiceName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(11)))));
            this.txtNiceName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNiceName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNiceName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(112)))), ((int)(((byte)(97)))));
            this.txtNiceName.Location = new System.Drawing.Point(300, 743);
            this.txtNiceName.Name = "txtNiceName";
            this.txtNiceName.Size = new System.Drawing.Size(303, 22);
            this.txtNiceName.TabIndex = 5;
            this.txtNiceName.Text = "Enter your NiceName ...";
            this.txtNiceName.Enter += new System.EventHandler(this.txtNiceName_Enter);
            this.txtNiceName.Leave += new System.EventHandler(this.txtNiceName_Leave);
            // 
            // pbNiceName
            // 
            this.pbNiceName.BackColor = System.Drawing.Color.Transparent;
            this.pbNiceName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbNiceName.Image = global::Picture_Detective_Game.Properties.Resources.txtNickName;
            this.pbNiceName.Location = new System.Drawing.Point(203, 703);
            this.pbNiceName.Name = "pbNiceName";
            this.pbNiceName.Size = new System.Drawing.Size(423, 88);
            this.pbNiceName.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbNiceName.TabIndex = 4;
            this.pbNiceName.TabStop = false;
            // 
            // btnJoinGame
            // 
            this.btnJoinGame.BackColor = System.Drawing.Color.Transparent;
            this.btnJoinGame.BackgroundImage = global::Picture_Detective_Game.Properties.Resources.btnJoinGame;
            this.btnJoinGame.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnJoinGame.FlatAppearance.BorderSize = 0;
            this.btnJoinGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJoinGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJoinGame.Location = new System.Drawing.Point(203, 555);
            this.btnJoinGame.Name = "btnJoinGame";
            this.btnJoinGame.Size = new System.Drawing.Size(423, 90);
            this.btnJoinGame.TabIndex = 3;
            this.btnJoinGame.UseVisualStyleBackColor = false;
            this.btnJoinGame.Click += new System.EventHandler(this.btnJoinGame_Click);
            this.btnJoinGame.MouseEnter += new System.EventHandler(this.btnJoinGame_MouseEnter);
            this.btnJoinGame.MouseLeave += new System.EventHandler(this.btnJoinGame_MouseLeave);
            // 
            // btnHostGame
            // 
            this.btnHostGame.BackColor = System.Drawing.Color.Transparent;
            this.btnHostGame.BackgroundImage = global::Picture_Detective_Game.Properties.Resources.btnHostGame;
            this.btnHostGame.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHostGame.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnHostGame.FlatAppearance.BorderSize = 0;
            this.btnHostGame.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnHostGame.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnHostGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHostGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHostGame.ForeColor = System.Drawing.Color.Transparent;
            this.btnHostGame.Location = new System.Drawing.Point(203, 460);
            this.btnHostGame.Name = "btnHostGame";
            this.btnHostGame.Size = new System.Drawing.Size(423, 90);
            this.btnHostGame.TabIndex = 1;
            this.btnHostGame.UseVisualStyleBackColor = false;
            this.btnHostGame.Click += new System.EventHandler(this.btnHostGame_Click);
            this.btnHostGame.MouseEnter += new System.EventHandler(this.btnHostGame_MouseEnter);
            this.btnHostGame.MouseLeave += new System.EventHandler(this.btnHostGame_MouseLeave);
            // 
            // pbBackground
            // 
            this.pbBackground.Image = global::Picture_Detective_Game.Properties.Resources.bgMain;
            this.pbBackground.Location = new System.Drawing.Point(0, 0);
            this.pbBackground.Name = "pbBackground";
            this.pbBackground.Size = new System.Drawing.Size(1628, 1009);
            this.pbBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBackground.TabIndex = 0;
            this.pbBackground.TabStop = false;
            // 
            // ctrlMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtNiceName);
            this.Controls.Add(this.pbNiceName);
            this.Controls.Add(this.btnJoinGame);
            this.Controls.Add(this.btnHostGame);
            this.Controls.Add(this.pbBackground);
            this.Name = "ctrlMainMenu";
            this.Size = new System.Drawing.Size(1628, 1009);
            ((System.ComponentModel.ISupportInitialize)(this.pbNiceName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBackground)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbBackground;
        private System.Windows.Forms.Button btnHostGame;
        private System.Windows.Forms.Button btnJoinGame;
        private System.Windows.Forms.PictureBox pbNiceName;
        private System.Windows.Forms.TextBox txtNiceName;
    }
}
