namespace Picture_Detective_Game.UserControls
{
    partial class ctrlFullMainMenu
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
            this.panelContent = new System.Windows.Forms.Panel();
            this.ctrlMainMenu1 = new Picture_Detective_Game.UserControls.ctrlMainMenu();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.ctrlMainMenu1);
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1628, 1009);
            this.panelContent.TabIndex = 1;
            // 
            // ctrlMainMenu1
            // 
            this.ctrlMainMenu1.Location = new System.Drawing.Point(0, 0);
            this.ctrlMainMenu1.Name = "ctrlMainMenu1";
            this.ctrlMainMenu1.Size = new System.Drawing.Size(1628, 1009);
            this.ctrlMainMenu1.TabIndex = 0;
            this.ctrlMainMenu1.OnHostGame_Click += new System.EventHandler(this.ctrlMainMenu1_OnHostGame_Click);
            this.ctrlMainMenu1.OnJoinGame_Click += new System.EventHandler(this.ctrlMainMenu1_OnJoinGame_Click);
            // 
            // ctrlFullMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelContent);
            this.Name = "ctrlFullMainMenu";
            this.Size = new System.Drawing.Size(1628, 1009);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private ctrlMainMenu ctrlMainMenu1;
    }
}
