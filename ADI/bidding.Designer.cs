namespace ADI
{
    partial class bidding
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
            this.tbctrl_free = new System.Windows.Forms.TabControl();
            this.tbpg_freelan = new System.Windows.Forms.TabPage();
            this.txtsocialID_bid = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnverify_bid = new System.Windows.Forms.Button();
            this.btnsubmit_bid = new System.Windows.Forms.Button();
            this.dtpend_bid = new System.Windows.Forms.DateTimePicker();
            this.dtpstart_bid = new System.Windows.Forms.DateTimePicker();
            this.lblenddate_bid = new System.Windows.Forms.Label();
            this.rtsolndesc_bid = new System.Windows.Forms.RichTextBox();
            this.txtfunding_bid = new System.Windows.Forms.TextBox();
            this.txtprjcat_bid = new System.Windows.Forms.TextBox();
            this.txtprjnme_bid = new System.Windows.Forms.TextBox();
            this.lblfunding_bid = new System.Windows.Forms.Label();
            this.lblsrtdte_bid = new System.Windows.Forms.Label();
            this.lblsolndescrpt_bid = new System.Windows.Forms.Label();
            this.lblprojcateg_bid = new System.Windows.Forms.Label();
            this.lblprojectcat_bid = new System.Windows.Forms.Label();
            this.lbldirfree_bid = new System.Windows.Forms.Label();
            this.tbpg_clients = new System.Windows.Forms.TabPage();
            this.btnreview_bid = new System.Windows.Forms.Button();
            this.lblclisect_bid = new System.Windows.Forms.Label();
            this.grpbxrcntproj_bids = new System.Windows.Forms.GroupBox();
            this.rtRecent_bids = new System.Windows.Forms.RichTextBox();
            this.tbctrl_free.SuspendLayout();
            this.tbpg_freelan.SuspendLayout();
            this.tbpg_clients.SuspendLayout();
            this.grpbxrcntproj_bids.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbctrl_free
            // 
            this.tbctrl_free.Controls.Add(this.tbpg_freelan);
            this.tbctrl_free.Controls.Add(this.tbpg_clients);
            this.tbctrl_free.Location = new System.Drawing.Point(62, 24);
            this.tbctrl_free.Name = "tbctrl_free";
            this.tbctrl_free.SelectedIndex = 0;
            this.tbctrl_free.Size = new System.Drawing.Size(622, 666);
            this.tbctrl_free.TabIndex = 0;
            // 
            // tbpg_freelan
            // 
            this.tbpg_freelan.Controls.Add(this.txtsocialID_bid);
            this.tbpg_freelan.Controls.Add(this.label2);
            this.tbpg_freelan.Controls.Add(this.btnverify_bid);
            this.tbpg_freelan.Controls.Add(this.btnsubmit_bid);
            this.tbpg_freelan.Controls.Add(this.dtpend_bid);
            this.tbpg_freelan.Controls.Add(this.dtpstart_bid);
            this.tbpg_freelan.Controls.Add(this.lblenddate_bid);
            this.tbpg_freelan.Controls.Add(this.rtsolndesc_bid);
            this.tbpg_freelan.Controls.Add(this.txtfunding_bid);
            this.tbpg_freelan.Controls.Add(this.txtprjcat_bid);
            this.tbpg_freelan.Controls.Add(this.txtprjnme_bid);
            this.tbpg_freelan.Controls.Add(this.lblfunding_bid);
            this.tbpg_freelan.Controls.Add(this.lblsrtdte_bid);
            this.tbpg_freelan.Controls.Add(this.lblsolndescrpt_bid);
            this.tbpg_freelan.Controls.Add(this.lblprojcateg_bid);
            this.tbpg_freelan.Controls.Add(this.lblprojectcat_bid);
            this.tbpg_freelan.Controls.Add(this.lbldirfree_bid);
            this.tbpg_freelan.Location = new System.Drawing.Point(4, 29);
            this.tbpg_freelan.Name = "tbpg_freelan";
            this.tbpg_freelan.Padding = new System.Windows.Forms.Padding(3);
            this.tbpg_freelan.Size = new System.Drawing.Size(614, 633);
            this.tbpg_freelan.TabIndex = 0;
            this.tbpg_freelan.Text = "Freelancers";
            this.tbpg_freelan.UseVisualStyleBackColor = true;
            // 
            // txtsocialID_bid
            // 
            this.txtsocialID_bid.Location = new System.Drawing.Point(264, 469);
            this.txtsocialID_bid.Name = "txtsocialID_bid";
            this.txtsocialID_bid.PasswordChar = '*';
            this.txtsocialID_bid.Size = new System.Drawing.Size(189, 26);
            this.txtsocialID_bid.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 475);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 17;
            this.label2.Text = "SocialID :";
            // 
            // btnverify_bid
            // 
            this.btnverify_bid.Location = new System.Drawing.Point(76, 559);
            this.btnverify_bid.Name = "btnverify_bid";
            this.btnverify_bid.Size = new System.Drawing.Size(109, 40);
            this.btnverify_bid.TabIndex = 16;
            this.btnverify_bid.Text = "Verify";
            this.btnverify_bid.UseVisualStyleBackColor = true;
            this.btnverify_bid.Click += new System.EventHandler(this.btnverify_bid_Click);
            // 
            // btnsubmit_bid
            // 
            this.btnsubmit_bid.Location = new System.Drawing.Point(381, 559);
            this.btnsubmit_bid.Name = "btnsubmit_bid";
            this.btnsubmit_bid.Size = new System.Drawing.Size(109, 40);
            this.btnsubmit_bid.TabIndex = 15;
            this.btnsubmit_bid.Text = "Submit";
            this.btnsubmit_bid.UseVisualStyleBackColor = true;
            this.btnsubmit_bid.Click += new System.EventHandler(this.btnsubmit_bid_Click);
            // 
            // dtpend_bid
            // 
            this.dtpend_bid.Location = new System.Drawing.Point(264, 363);
            this.dtpend_bid.Name = "dtpend_bid";
            this.dtpend_bid.Size = new System.Drawing.Size(306, 26);
            this.dtpend_bid.TabIndex = 14;
            // 
            // dtpstart_bid
            // 
            this.dtpstart_bid.Location = new System.Drawing.Point(264, 307);
            this.dtpstart_bid.Name = "dtpstart_bid";
            this.dtpstart_bid.Size = new System.Drawing.Size(306, 26);
            this.dtpstart_bid.TabIndex = 13;
            // 
            // lblenddate_bid
            // 
            this.lblenddate_bid.AutoSize = true;
            this.lblenddate_bid.Location = new System.Drawing.Point(48, 369);
            this.lblenddate_bid.Name = "lblenddate_bid";
            this.lblenddate_bid.Size = new System.Drawing.Size(85, 20);
            this.lblenddate_bid.TabIndex = 12;
            this.lblenddate_bid.Text = "End Date :";
            // 
            // rtsolndesc_bid
            // 
            this.rtsolndesc_bid.Location = new System.Drawing.Point(264, 211);
            this.rtsolndesc_bid.Name = "rtsolndesc_bid";
            this.rtsolndesc_bid.Size = new System.Drawing.Size(189, 60);
            this.rtsolndesc_bid.TabIndex = 11;
            this.rtsolndesc_bid.Text = "";
            // 
            // txtfunding_bid
            // 
            this.txtfunding_bid.Location = new System.Drawing.Point(264, 415);
            this.txtfunding_bid.Name = "txtfunding_bid";
            this.txtfunding_bid.Size = new System.Drawing.Size(189, 26);
            this.txtfunding_bid.TabIndex = 10;
            // 
            // txtprjcat_bid
            // 
            this.txtprjcat_bid.Location = new System.Drawing.Point(264, 149);
            this.txtprjcat_bid.Name = "txtprjcat_bid";
            this.txtprjcat_bid.Size = new System.Drawing.Size(189, 26);
            this.txtprjcat_bid.TabIndex = 9;
            // 
            // txtprjnme_bid
            // 
            this.txtprjnme_bid.Location = new System.Drawing.Point(264, 100);
            this.txtprjnme_bid.Name = "txtprjnme_bid";
            this.txtprjnme_bid.Size = new System.Drawing.Size(189, 26);
            this.txtprjnme_bid.TabIndex = 6;
            // 
            // lblfunding_bid
            // 
            this.lblfunding_bid.AutoSize = true;
            this.lblfunding_bid.Location = new System.Drawing.Point(48, 421);
            this.lblfunding_bid.Name = "lblfunding_bid";
            this.lblfunding_bid.Size = new System.Drawing.Size(75, 20);
            this.lblfunding_bid.TabIndex = 5;
            this.lblfunding_bid.Text = "Funding :";
            // 
            // lblsrtdte_bid
            // 
            this.lblsrtdte_bid.AutoSize = true;
            this.lblsrtdte_bid.Location = new System.Drawing.Point(48, 313);
            this.lblsrtdte_bid.Name = "lblsrtdte_bid";
            this.lblsrtdte_bid.Size = new System.Drawing.Size(91, 20);
            this.lblsrtdte_bid.TabIndex = 4;
            this.lblsrtdte_bid.Text = "Start Date :";
            // 
            // lblsolndescrpt_bid
            // 
            this.lblsolndescrpt_bid.AutoSize = true;
            this.lblsolndescrpt_bid.Location = new System.Drawing.Point(51, 229);
            this.lblsolndescrpt_bid.Name = "lblsolndescrpt_bid";
            this.lblsolndescrpt_bid.Size = new System.Drawing.Size(159, 20);
            this.lblsolndescrpt_bid.TabIndex = 3;
            this.lblsolndescrpt_bid.Text = "Solution Description :";
            // 
            // lblprojcateg_bid
            // 
            this.lblprojcateg_bid.AutoSize = true;
            this.lblprojcateg_bid.Location = new System.Drawing.Point(51, 155);
            this.lblprojcateg_bid.Name = "lblprojcateg_bid";
            this.lblprojcateg_bid.Size = new System.Drawing.Size(134, 20);
            this.lblprojcateg_bid.TabIndex = 2;
            this.lblprojcateg_bid.Text = "Project Category :";
            // 
            // lblprojectcat_bid
            // 
            this.lblprojectcat_bid.AutoSize = true;
            this.lblprojectcat_bid.Location = new System.Drawing.Point(51, 106);
            this.lblprojectcat_bid.Name = "lblprojectcat_bid";
            this.lblprojectcat_bid.Size = new System.Drawing.Size(112, 20);
            this.lblprojectcat_bid.TabIndex = 1;
            this.lblprojectcat_bid.Text = "Project Name :";
            // 
            // lbldirfree_bid
            // 
            this.lbldirfree_bid.AutoSize = true;
            this.lbldirfree_bid.Location = new System.Drawing.Point(138, 40);
            this.lbldirfree_bid.Name = "lbldirfree_bid";
            this.lbldirfree_bid.Size = new System.Drawing.Size(279, 20);
            this.lbldirfree_bid.TabIndex = 0;
            this.lbldirfree_bid.Text = "Suggest and Submit project proposals";
            // 
            // tbpg_clients
            // 
            this.tbpg_clients.Controls.Add(this.btnreview_bid);
            this.tbpg_clients.Controls.Add(this.lblclisect_bid);
            this.tbpg_clients.Location = new System.Drawing.Point(4, 29);
            this.tbpg_clients.Name = "tbpg_clients";
            this.tbpg_clients.Padding = new System.Windows.Forms.Padding(3);
            this.tbpg_clients.Size = new System.Drawing.Size(614, 633);
            this.tbpg_clients.TabIndex = 1;
            this.tbpg_clients.Text = "Clients";
            this.tbpg_clients.UseVisualStyleBackColor = true;
            // 
            // btnreview_bid
            // 
            this.btnreview_bid.Location = new System.Drawing.Point(210, 283);
            this.btnreview_bid.Name = "btnreview_bid";
            this.btnreview_bid.Size = new System.Drawing.Size(112, 56);
            this.btnreview_bid.TabIndex = 1;
            this.btnreview_bid.Text = "Review ";
            this.btnreview_bid.UseVisualStyleBackColor = true;
            this.btnreview_bid.Click += new System.EventHandler(this.btnreview_bid_Click);
            // 
            // lblclisect_bid
            // 
            this.lblclisect_bid.AutoSize = true;
            this.lblclisect_bid.Location = new System.Drawing.Point(214, 57);
            this.lblclisect_bid.Name = "lblclisect_bid";
            this.lblclisect_bid.Size = new System.Drawing.Size(119, 20);
            this.lblclisect_bid.TabIndex = 0;
            this.lblclisect_bid.Text = "Clients Section ";
            // 
            // grpbxrcntproj_bids
            // 
            this.grpbxrcntproj_bids.Controls.Add(this.rtRecent_bids);
            this.grpbxrcntproj_bids.Location = new System.Drawing.Point(752, 180);
            this.grpbxrcntproj_bids.Name = "grpbxrcntproj_bids";
            this.grpbxrcntproj_bids.Size = new System.Drawing.Size(289, 249);
            this.grpbxrcntproj_bids.TabIndex = 1;
            this.grpbxrcntproj_bids.TabStop = false;
            this.grpbxrcntproj_bids.Text = "Recent Bids";
            // 
            // rtRecent_bids
            // 
            this.rtRecent_bids.Location = new System.Drawing.Point(38, 37);
            this.rtRecent_bids.Name = "rtRecent_bids";
            this.rtRecent_bids.Size = new System.Drawing.Size(222, 175);
            this.rtRecent_bids.TabIndex = 19;
            this.rtRecent_bids.Text = "";
            // 
            // bidding
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSeaGreen;
            this.ClientSize = new System.Drawing.Size(1093, 726);
            this.Controls.Add(this.grpbxrcntproj_bids);
            this.Controls.Add(this.tbctrl_free);
            this.Name = "bidding";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bidding Arena";
            this.Load += new System.EventHandler(this.bidding_Load);
            this.tbctrl_free.ResumeLayout(false);
            this.tbpg_freelan.ResumeLayout(false);
            this.tbpg_freelan.PerformLayout();
            this.tbpg_clients.ResumeLayout(false);
            this.tbpg_clients.PerformLayout();
            this.grpbxrcntproj_bids.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbctrl_free;
        private System.Windows.Forms.TabPage tbpg_freelan;
        private System.Windows.Forms.Label lbldirfree_bid;
        private System.Windows.Forms.TabPage tbpg_clients;
        private System.Windows.Forms.Label lblprojectcat_bid;
        private System.Windows.Forms.Label lblprojcateg_bid;
        private System.Windows.Forms.Label lblsolndescrpt_bid;
        private System.Windows.Forms.Label lblsrtdte_bid;
        private System.Windows.Forms.Label lblfunding_bid;
        private System.Windows.Forms.RichTextBox rtsolndesc_bid;
        private System.Windows.Forms.TextBox txtfunding_bid;
        private System.Windows.Forms.TextBox txtprjcat_bid;
        private System.Windows.Forms.TextBox txtprjnme_bid;
        private System.Windows.Forms.Label lblenddate_bid;
        private System.Windows.Forms.DateTimePicker dtpend_bid;
        private System.Windows.Forms.DateTimePicker dtpstart_bid;
        private System.Windows.Forms.Button btnverify_bid;
        private System.Windows.Forms.Button btnsubmit_bid;
        private System.Windows.Forms.Label lblclisect_bid;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtsocialID_bid;
        private System.Windows.Forms.Button btnreview_bid;
        private System.Windows.Forms.GroupBox grpbxrcntproj_bids;
        private System.Windows.Forms.RichTextBox rtRecent_bids;
    }
}