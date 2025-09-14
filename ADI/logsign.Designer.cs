namespace ADI
{
    partial class logsign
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
            this.grpbxlogin_losgn = new System.Windows.Forms.GroupBox();
            this.lblinfo_logsig = new System.Windows.Forms.Label();
            this.txtpssde_logsig = new System.Windows.Forms.TextBox();
            this.txtusrnme_logsig = new System.Windows.Forms.TextBox();
            this.lblpsscde_logsig = new System.Windows.Forms.Label();
            this.lblurnalias_logsig = new System.Windows.Forms.Label();
            this.btnclient_logsig = new System.Windows.Forms.Button();
            this.btnfree_logsig = new System.Windows.Forms.Button();
            this.btnhome_logsig = new System.Windows.Forms.Button();
            this.grpbxlogin_losgn.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbxlogin_losgn
            // 
            this.grpbxlogin_losgn.BackColor = System.Drawing.Color.DarkTurquoise;
            this.grpbxlogin_losgn.Controls.Add(this.lblinfo_logsig);
            this.grpbxlogin_losgn.Controls.Add(this.txtpssde_logsig);
            this.grpbxlogin_losgn.Controls.Add(this.txtusrnme_logsig);
            this.grpbxlogin_losgn.Controls.Add(this.lblpsscde_logsig);
            this.grpbxlogin_losgn.Controls.Add(this.lblurnalias_logsig);
            this.grpbxlogin_losgn.Location = new System.Drawing.Point(56, 35);
            this.grpbxlogin_losgn.Name = "grpbxlogin_losgn";
            this.grpbxlogin_losgn.Size = new System.Drawing.Size(395, 229);
            this.grpbxlogin_losgn.TabIndex = 0;
            this.grpbxlogin_losgn.TabStop = false;
            this.grpbxlogin_losgn.Text = "Login";
            // 
            // lblinfo_logsig
            // 
            this.lblinfo_logsig.AutoSize = true;
            this.lblinfo_logsig.Location = new System.Drawing.Point(80, 43);
            this.lblinfo_logsig.Name = "lblinfo_logsig";
            this.lblinfo_logsig.Size = new System.Drawing.Size(211, 20);
            this.lblinfo_logsig.TabIndex = 4;
            this.lblinfo_logsig.Text = "Login as Freelancer or Client";
            // 
            // txtpssde_logsig
            // 
            this.txtpssde_logsig.Location = new System.Drawing.Point(200, 168);
            this.txtpssde_logsig.Name = "txtpssde_logsig";
            this.txtpssde_logsig.PasswordChar = '*';
            this.txtpssde_logsig.Size = new System.Drawing.Size(153, 26);
            this.txtpssde_logsig.TabIndex = 3;
            // 
            // txtusrnme_logsig
            // 
            this.txtusrnme_logsig.Location = new System.Drawing.Point(200, 103);
            this.txtusrnme_logsig.Name = "txtusrnme_logsig";
            this.txtusrnme_logsig.Size = new System.Drawing.Size(153, 26);
            this.txtusrnme_logsig.TabIndex = 2;
            // 
            // lblpsscde_logsig
            // 
            this.lblpsscde_logsig.AutoSize = true;
            this.lblpsscde_logsig.Location = new System.Drawing.Point(28, 168);
            this.lblpsscde_logsig.Name = "lblpsscde_logsig";
            this.lblpsscde_logsig.Size = new System.Drawing.Size(87, 20);
            this.lblpsscde_logsig.TabIndex = 1;
            this.lblpsscde_logsig.Text = "Passcode :";
            // 
            // lblurnalias_logsig
            // 
            this.lblurnalias_logsig.AutoSize = true;
            this.lblurnalias_logsig.Location = new System.Drawing.Point(28, 103);
            this.lblurnalias_logsig.Name = "lblurnalias_logsig";
            this.lblurnalias_logsig.Size = new System.Drawing.Size(129, 20);
            this.lblurnalias_logsig.TabIndex = 0;
            this.lblurnalias_logsig.Text = "Username/Alias :";
            // 
            // btnclient_logsig
            // 
            this.btnclient_logsig.Location = new System.Drawing.Point(320, 295);
            this.btnclient_logsig.Name = "btnclient_logsig";
            this.btnclient_logsig.Size = new System.Drawing.Size(103, 45);
            this.btnclient_logsig.TabIndex = 1;
            this.btnclient_logsig.Text = "Client";
            this.btnclient_logsig.UseVisualStyleBackColor = true;
            this.btnclient_logsig.Click += new System.EventHandler(this.btnclient_logsig_Click);
            // 
            // btnfree_logsig
            // 
            this.btnfree_logsig.Location = new System.Drawing.Point(123, 295);
            this.btnfree_logsig.Name = "btnfree_logsig";
            this.btnfree_logsig.Size = new System.Drawing.Size(103, 45);
            this.btnfree_logsig.TabIndex = 2;
            this.btnfree_logsig.Text = "Freelancer";
            this.btnfree_logsig.UseVisualStyleBackColor = true;
            this.btnfree_logsig.Click += new System.EventHandler(this.btnfree_logsig_Click);
            // 
            // btnhome_logsig
            // 
            this.btnhome_logsig.Location = new System.Drawing.Point(513, 169);
            this.btnhome_logsig.Name = "btnhome_logsig";
            this.btnhome_logsig.Size = new System.Drawing.Size(103, 45);
            this.btnhome_logsig.TabIndex = 3;
            this.btnhome_logsig.Text = "Home";
            this.btnhome_logsig.UseVisualStyleBackColor = true;
            this.btnhome_logsig.Click += new System.EventHandler(this.btnhome_logsig_Click);
            // 
            // logsign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.ClientSize = new System.Drawing.Size(652, 386);
            this.Controls.Add(this.btnhome_logsig);
            this.Controls.Add(this.btnfree_logsig);
            this.Controls.Add(this.btnclient_logsig);
            this.Controls.Add(this.grpbxlogin_losgn);
            this.Name = "logsign";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "login/signup";
            this.grpbxlogin_losgn.ResumeLayout(false);
            this.grpbxlogin_losgn.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbxlogin_losgn;
        private System.Windows.Forms.Button btnclient_logsig;
        private System.Windows.Forms.Button btnfree_logsig;
        private System.Windows.Forms.Label lblurnalias_logsig;
        private System.Windows.Forms.Label lblpsscde_logsig;
        private System.Windows.Forms.TextBox txtpssde_logsig;
        private System.Windows.Forms.TextBox txtusrnme_logsig;
        private System.Windows.Forms.Label lblinfo_logsig;
        private System.Windows.Forms.Button btnhome_logsig;
    }
}