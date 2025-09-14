namespace ADI
{
    partial class projects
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
            this.dtgrd_projects = new System.Windows.Forms.DataGridView();
            this.ProjectID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProjectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Timeline = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sector = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpbx_reviews = new System.Windows.Forms.GroupBox();
            this.projidname_proj = new System.Windows.Forms.Label();
            this.lblclients_proj = new System.Windows.Forms.Label();
            this.cmbxreview_rate = new System.Windows.Forms.ComboBox();
            this.txtproj_proj = new System.Windows.Forms.TextBox();
            this.grpbxprojs_proj = new System.Windows.Forms.GroupBox();
            this.cmbsector_proj = new System.Windows.Forms.ComboBox();
            this.dtpproj_pro = new System.Windows.Forms.DateTimePicker();
            this.txtproj_pro = new System.Windows.Forms.TextBox();
            this.txtprojname_proj = new System.Windows.Forms.TextBox();
            this.txtprojID_projs = new System.Windows.Forms.TextBox();
            this.btnadd_proj = new System.Windows.Forms.Button();
            this.lblsocialID_proj = new System.Windows.Forms.Label();
            this.lblprojname_proj = new System.Windows.Forms.Label();
            this.lbltimeline_proj = new System.Windows.Forms.Label();
            this.lblsector_proj = new System.Windows.Forms.Label();
            this.lblprjID_proj = new System.Windows.Forms.Label();
            this.btndelete_projs = new System.Windows.Forms.Button();
            this.btnexit_proj = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgrd_projects)).BeginInit();
            this.grpbx_reviews.SuspendLayout();
            this.grpbxprojs_proj.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtgrd_projects
            // 
            this.dtgrd_projects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgrd_projects.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProjectID,
            this.ProjectName,
            this.Timeline,
            this.Sector});
            this.dtgrd_projects.Location = new System.Drawing.Point(151, 506);
            this.dtgrd_projects.Name = "dtgrd_projects";
            this.dtgrd_projects.RowHeadersWidth = 62;
            this.dtgrd_projects.RowTemplate.Height = 28;
            this.dtgrd_projects.Size = new System.Drawing.Size(659, 150);
            this.dtgrd_projects.TabIndex = 0;
            // 
            // ProjectID
            // 
            this.ProjectID.HeaderText = "ProjectID";
            this.ProjectID.MinimumWidth = 8;
            this.ProjectID.Name = "ProjectID";
            this.ProjectID.Width = 150;
            // 
            // ProjectName
            // 
            this.ProjectName.HeaderText = "ProjectName";
            this.ProjectName.MinimumWidth = 8;
            this.ProjectName.Name = "ProjectName";
            this.ProjectName.Width = 150;
            // 
            // Timeline
            // 
            this.Timeline.HeaderText = "Timeline";
            this.Timeline.MinimumWidth = 8;
            this.Timeline.Name = "Timeline";
            this.Timeline.Width = 150;
            // 
            // Sector
            // 
            this.Sector.HeaderText = "Sector";
            this.Sector.MinimumWidth = 8;
            this.Sector.Name = "Sector";
            this.Sector.Width = 150;
            // 
            // grpbx_reviews
            // 
            this.grpbx_reviews.BackColor = System.Drawing.Color.LightYellow;
            this.grpbx_reviews.Controls.Add(this.projidname_proj);
            this.grpbx_reviews.Controls.Add(this.lblclients_proj);
            this.grpbx_reviews.Controls.Add(this.cmbxreview_rate);
            this.grpbx_reviews.Controls.Add(this.txtproj_proj);
            this.grpbx_reviews.Location = new System.Drawing.Point(847, 45);
            this.grpbx_reviews.Name = "grpbx_reviews";
            this.grpbx_reviews.Size = new System.Drawing.Size(346, 329);
            this.grpbx_reviews.TabIndex = 1;
            this.grpbx_reviews.TabStop = false;
            this.grpbx_reviews.Text = "Reviews and Ratings";
            // 
            // projidname_proj
            // 
            this.projidname_proj.AutoSize = true;
            this.projidname_proj.Location = new System.Drawing.Point(28, 123);
            this.projidname_proj.Name = "projidname_proj";
            this.projidname_proj.Size = new System.Drawing.Size(125, 20);
            this.projidname_proj.TabIndex = 15;
            this.projidname_proj.Text = "ProjectID/Name:";
            // 
            // lblclients_proj
            // 
            this.lblclients_proj.AutoSize = true;
            this.lblclients_proj.Location = new System.Drawing.Point(121, 61);
            this.lblclients_proj.Name = "lblclients_proj";
            this.lblclients_proj.Size = new System.Drawing.Size(57, 20);
            this.lblclients_proj.TabIndex = 14;
            this.lblclients_proj.Text = "Clients";
            // 
            // cmbxreview_rate
            // 
            this.cmbxreview_rate.FormattingEnabled = true;
            this.cmbxreview_rate.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.cmbxreview_rate.Location = new System.Drawing.Point(83, 194);
            this.cmbxreview_rate.Name = "cmbxreview_rate";
            this.cmbxreview_rate.Size = new System.Drawing.Size(180, 28);
            this.cmbxreview_rate.TabIndex = 13;
            this.cmbxreview_rate.Text = "Review Project";
            // 
            // txtproj_proj
            // 
            this.txtproj_proj.Location = new System.Drawing.Point(159, 117);
            this.txtproj_proj.Name = "txtproj_proj";
            this.txtproj_proj.Size = new System.Drawing.Size(160, 26);
            this.txtproj_proj.TabIndex = 7;
            // 
            // grpbxprojs_proj
            // 
            this.grpbxprojs_proj.BackColor = System.Drawing.Color.LightGreen;
            this.grpbxprojs_proj.Controls.Add(this.cmbsector_proj);
            this.grpbxprojs_proj.Controls.Add(this.dtpproj_pro);
            this.grpbxprojs_proj.Controls.Add(this.txtproj_pro);
            this.grpbxprojs_proj.Controls.Add(this.txtprojname_proj);
            this.grpbxprojs_proj.Controls.Add(this.txtprojID_projs);
            this.grpbxprojs_proj.Controls.Add(this.btnadd_proj);
            this.grpbxprojs_proj.Controls.Add(this.lblsocialID_proj);
            this.grpbxprojs_proj.Controls.Add(this.lblprojname_proj);
            this.grpbxprojs_proj.Controls.Add(this.lbltimeline_proj);
            this.grpbxprojs_proj.Controls.Add(this.lblsector_proj);
            this.grpbxprojs_proj.Controls.Add(this.lblprjID_proj);
            this.grpbxprojs_proj.Location = new System.Drawing.Point(56, 54);
            this.grpbxprojs_proj.Name = "grpbxprojs_proj";
            this.grpbxprojs_proj.Size = new System.Drawing.Size(524, 415);
            this.grpbxprojs_proj.TabIndex = 2;
            this.grpbxprojs_proj.TabStop = false;
            this.grpbxprojs_proj.Text = "Add Projeccts";
            // 
            // cmbsector_proj
            // 
            this.cmbsector_proj.FormattingEnabled = true;
            this.cmbsector_proj.Items.AddRange(new object[] {
            "Art",
            "Paint",
            "Mix"});
            this.cmbsector_proj.Location = new System.Drawing.Point(246, 233);
            this.cmbsector_proj.Name = "cmbsector_proj";
            this.cmbsector_proj.Size = new System.Drawing.Size(180, 28);
            this.cmbsector_proj.TabIndex = 12;
            // 
            // dtpproj_pro
            // 
            this.dtpproj_pro.Location = new System.Drawing.Point(246, 178);
            this.dtpproj_pro.Name = "dtpproj_pro";
            this.dtpproj_pro.Size = new System.Drawing.Size(272, 26);
            this.dtpproj_pro.TabIndex = 11;
            // 
            // txtproj_pro
            // 
            this.txtproj_pro.Location = new System.Drawing.Point(246, 294);
            this.txtproj_pro.Name = "txtproj_pro";
            this.txtproj_pro.Size = new System.Drawing.Size(180, 26);
            this.txtproj_pro.TabIndex = 10;
            // 
            // txtprojname_proj
            // 
            this.txtprojname_proj.Location = new System.Drawing.Point(246, 120);
            this.txtprojname_proj.Name = "txtprojname_proj";
            this.txtprojname_proj.Size = new System.Drawing.Size(180, 26);
            this.txtprojname_proj.TabIndex = 9;
            // 
            // txtprojID_projs
            // 
            this.txtprojID_projs.Location = new System.Drawing.Point(246, 63);
            this.txtprojID_projs.Name = "txtprojID_projs";
            this.txtprojID_projs.Size = new System.Drawing.Size(180, 26);
            this.txtprojID_projs.TabIndex = 6;
            // 
            // btnadd_proj
            // 
            this.btnadd_proj.Location = new System.Drawing.Point(166, 348);
            this.btnadd_proj.Name = "btnadd_proj";
            this.btnadd_proj.Size = new System.Drawing.Size(122, 50);
            this.btnadd_proj.TabIndex = 5;
            this.btnadd_proj.Text = "Add";
            this.btnadd_proj.UseVisualStyleBackColor = true;
            this.btnadd_proj.Click += new System.EventHandler(this.btnadd_proj_Click);
            // 
            // lblsocialID_proj
            // 
            this.lblsocialID_proj.AutoSize = true;
            this.lblsocialID_proj.Location = new System.Drawing.Point(41, 300);
            this.lblsocialID_proj.Name = "lblsocialID_proj";
            this.lblsocialID_proj.Size = new System.Drawing.Size(73, 20);
            this.lblsocialID_proj.TabIndex = 1;
            this.lblsocialID_proj.Text = "SocialID:";
            // 
            // lblprojname_proj
            // 
            this.lblprojname_proj.AutoSize = true;
            this.lblprojname_proj.Location = new System.Drawing.Point(41, 126);
            this.lblprojname_proj.Name = "lblprojname_proj";
            this.lblprojname_proj.Size = new System.Drawing.Size(104, 20);
            this.lblprojname_proj.TabIndex = 4;
            this.lblprojname_proj.Text = "ProjectName:";
            // 
            // lbltimeline_proj
            // 
            this.lbltimeline_proj.AutoSize = true;
            this.lbltimeline_proj.Location = new System.Drawing.Point(41, 185);
            this.lbltimeline_proj.Name = "lbltimeline_proj";
            this.lbltimeline_proj.Size = new System.Drawing.Size(71, 20);
            this.lbltimeline_proj.TabIndex = 3;
            this.lbltimeline_proj.Text = "Timeline:";
            // 
            // lblsector_proj
            // 
            this.lblsector_proj.AutoSize = true;
            this.lblsector_proj.Location = new System.Drawing.Point(41, 242);
            this.lblsector_proj.Name = "lblsector_proj";
            this.lblsector_proj.Size = new System.Drawing.Size(56, 20);
            this.lblsector_proj.TabIndex = 2;
            this.lblsector_proj.Text = "Sector";
            // 
            // lblprjID_proj
            // 
            this.lblprjID_proj.AutoSize = true;
            this.lblprjID_proj.Location = new System.Drawing.Point(41, 69);
            this.lblprjID_proj.Name = "lblprjID_proj";
            this.lblprjID_proj.Size = new System.Drawing.Size(79, 20);
            this.lblprjID_proj.TabIndex = 0;
            this.lblprjID_proj.Text = "ProjectID:";
            // 
            // btndelete_projs
            // 
            this.btndelete_projs.Location = new System.Drawing.Point(903, 528);
            this.btndelete_projs.Name = "btndelete_projs";
            this.btndelete_projs.Size = new System.Drawing.Size(122, 50);
            this.btndelete_projs.TabIndex = 13;
            this.btndelete_projs.Text = "Delete";
            this.btndelete_projs.UseVisualStyleBackColor = true;
            this.btndelete_projs.Click += new System.EventHandler(this.btndelete_projs_Click);
            // 
            // btnexit_proj
            // 
            this.btnexit_proj.Location = new System.Drawing.Point(1116, 528);
            this.btnexit_proj.Name = "btnexit_proj";
            this.btnexit_proj.Size = new System.Drawing.Size(122, 50);
            this.btnexit_proj.TabIndex = 14;
            this.btnexit_proj.Text = "Exit";
            this.btnexit_proj.UseVisualStyleBackColor = true;
            this.btnexit_proj.Click += new System.EventHandler(this.btnexit_proj_Click);
            // 
            // projects
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(1282, 698);
            this.Controls.Add(this.btnexit_proj);
            this.Controls.Add(this.btndelete_projs);
            this.Controls.Add(this.grpbxprojs_proj);
            this.Controls.Add(this.grpbx_reviews);
            this.Controls.Add(this.dtgrd_projects);
            this.Name = "projects";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "projects";
            ((System.ComponentModel.ISupportInitialize)(this.dtgrd_projects)).EndInit();
            this.grpbx_reviews.ResumeLayout(false);
            this.grpbx_reviews.PerformLayout();
            this.grpbxprojs_proj.ResumeLayout(false);
            this.grpbxprojs_proj.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgrd_projects;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProjectID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProjectName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Timeline;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sector;
        private System.Windows.Forms.GroupBox grpbx_reviews;
        private System.Windows.Forms.GroupBox grpbxprojs_proj;
        private System.Windows.Forms.Label lblprojname_proj;
        private System.Windows.Forms.Label lbltimeline_proj;
        private System.Windows.Forms.Label lblsector_proj;
        private System.Windows.Forms.Label lblsocialID_proj;
        private System.Windows.Forms.Label lblprjID_proj;
        private System.Windows.Forms.Button btnadd_proj;
        private System.Windows.Forms.TextBox txtproj_proj;
        private System.Windows.Forms.ComboBox cmbsector_proj;
        private System.Windows.Forms.DateTimePicker dtpproj_pro;
        private System.Windows.Forms.TextBox txtproj_pro;
        private System.Windows.Forms.TextBox txtprojname_proj;
        private System.Windows.Forms.TextBox txtprojID_projs;
        private System.Windows.Forms.Label lblclients_proj;
        private System.Windows.Forms.ComboBox cmbxreview_rate;
        private System.Windows.Forms.Label projidname_proj;
        private System.Windows.Forms.Button btndelete_projs;
        private System.Windows.Forms.Button btnexit_proj;
    }
}