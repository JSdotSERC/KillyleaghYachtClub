
namespace Killyleagh_Yacht_Club_JordonSnell
{
    partial class frmVolunteer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVolunteer));
            this.mnuVolunteer = new System.Windows.Forms.MenuStrip();
            this.mnuVolunteerLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.btnVolunteerReturn = new System.Windows.Forms.Button();
            this.lblVolunteer = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvVolunteers = new System.Windows.Forms.DataGridView();
            this.lblFilterByRole = new System.Windows.Forms.Label();
            this.cboRoleFilter = new System.Windows.Forms.ComboBox();
            this.btnSearchClear = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnVolunteerEdit = new System.Windows.Forms.Button();
            this.mnuVolunteer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVolunteers)).BeginInit();
            this.SuspendLayout();
            // 
            // mnuVolunteer
            // 
            this.mnuVolunteer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVolunteerLogout});
            this.mnuVolunteer.Location = new System.Drawing.Point(0, 0);
            this.mnuVolunteer.Name = "mnuVolunteer";
            this.mnuVolunteer.Size = new System.Drawing.Size(800, 24);
            this.mnuVolunteer.TabIndex = 0;
            this.mnuVolunteer.Text = "menuStrip1";
            // 
            // mnuVolunteerLogout
            // 
            this.mnuVolunteerLogout.Name = "mnuVolunteerLogout";
            this.mnuVolunteerLogout.Size = new System.Drawing.Size(62, 20);
            this.mnuVolunteerLogout.Text = "Log Out";
            this.mnuVolunteerLogout.Click += new System.EventHandler(this.mnuVolunteerLogout_Click);
            // 
            // btnVolunteerReturn
            // 
            this.btnVolunteerReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolunteerReturn.Location = new System.Drawing.Point(12, 408);
            this.btnVolunteerReturn.Name = "btnVolunteerReturn";
            this.btnVolunteerReturn.Size = new System.Drawing.Size(87, 30);
            this.btnVolunteerReturn.TabIndex = 2;
            this.btnVolunteerReturn.Text = "Return";
            this.btnVolunteerReturn.UseVisualStyleBackColor = true;
            this.btnVolunteerReturn.Click += new System.EventHandler(this.btnVolunteerReturn_Click);
            // 
            // lblVolunteer
            // 
            this.lblVolunteer.AutoSize = true;
            this.lblVolunteer.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolunteer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVolunteer.Location = new System.Drawing.Point(12, 33);
            this.lblVolunteer.Name = "lblVolunteer";
            this.lblVolunteer.Size = new System.Drawing.Size(130, 32);
            this.lblVolunteer.TabIndex = 5;
            this.lblVolunteer.Text = "Volunteers";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSearch.Location = new System.Drawing.Point(270, 77);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(46, 15);
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(322, 75);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(155, 20);
            this.txtSearch.TabIndex = 8;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblFilter.Location = new System.Drawing.Point(12, 77);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(62, 15);
            this.lblFilter.TabIndex = 9;
            this.lblFilter.Text = "Search by:";
            // 
            // cboFilter
            // 
            this.cboFilter.FormattingEnabled = true;
            this.cboFilter.Items.AddRange(new object[] {
            "Forename",
            "Surname",
            "Address",
            "Town",
            "County"});
            this.cboFilter.Location = new System.Drawing.Point(93, 75);
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.Size = new System.Drawing.Size(171, 21);
            this.cboFilter.TabIndex = 10;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(483, 69);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(87, 30);
            this.btnSearch.TabIndex = 11;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvVolunteers
            // 
            this.dgvVolunteers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVolunteers.Location = new System.Drawing.Point(12, 157);
            this.dgvVolunteers.Name = "dgvVolunteers";
            this.dgvVolunteers.ReadOnly = true;
            this.dgvVolunteers.Size = new System.Drawing.Size(776, 245);
            this.dgvVolunteers.TabIndex = 12;
            // 
            // lblFilterByRole
            // 
            this.lblFilterByRole.AutoSize = true;
            this.lblFilterByRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterByRole.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblFilterByRole.Location = new System.Drawing.Point(12, 112);
            this.lblFilterByRole.Name = "lblFilterByRole";
            this.lblFilterByRole.Size = new System.Drawing.Size(75, 15);
            this.lblFilterByRole.TabIndex = 13;
            this.lblFilterByRole.Text = "Filter by role:";
            // 
            // cboRoleFilter
            // 
            this.cboRoleFilter.FormattingEnabled = true;
            this.cboRoleFilter.Items.AddRange(new object[] {
            "National Race Officer",
            "Regional Race Officer",
            "Senior Instructor",
            "Dinghy Instructor",
            "Assistant Instructor",
            "RIB Driver",
            "First Aider"});
            this.cboRoleFilter.Location = new System.Drawing.Point(93, 110);
            this.cboRoleFilter.Name = "cboRoleFilter";
            this.cboRoleFilter.Size = new System.Drawing.Size(171, 21);
            this.cboRoleFilter.TabIndex = 14;
            this.cboRoleFilter.SelectedIndexChanged += new System.EventHandler(this.cboRoleFilter_SelectedIndexChanged);
            // 
            // btnSearchClear
            // 
            this.btnSearchClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchClear.Location = new System.Drawing.Point(576, 69);
            this.btnSearchClear.Name = "btnSearchClear";
            this.btnSearchClear.Size = new System.Drawing.Size(102, 30);
            this.btnSearchClear.TabIndex = 15;
            this.btnSearchClear.Text = "Clear Search";
            this.btnSearchClear.UseVisualStyleBackColor = true;
            this.btnSearchClear.Click += new System.EventHandler(this.btnSearchClear_Click_1);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAll.Location = new System.Drawing.Point(483, 104);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(87, 30);
            this.btnShowAll.TabIndex = 16;
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnVolunteerEdit
            // 
            this.btnVolunteerEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolunteerEdit.Location = new System.Drawing.Point(672, 408);
            this.btnVolunteerEdit.Name = "btnVolunteerEdit";
            this.btnVolunteerEdit.Size = new System.Drawing.Size(116, 30);
            this.btnVolunteerEdit.TabIndex = 17;
            this.btnVolunteerEdit.Text = "Edit Records";
            this.btnVolunteerEdit.UseVisualStyleBackColor = true;
            this.btnVolunteerEdit.Click += new System.EventHandler(this.btnVolunteerEdit_Click);
            // 
            // frmVolunteer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVolunteerEdit);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.btnSearchClear);
            this.Controls.Add(this.cboRoleFilter);
            this.Controls.Add(this.lblFilterByRole);
            this.Controls.Add(this.dgvVolunteers);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cboFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblVolunteer);
            this.Controls.Add(this.btnVolunteerReturn);
            this.Controls.Add(this.mnuVolunteer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mnuVolunteer;
            this.Name = "frmVolunteer";
            this.Text = "Killyleagh Yacht Club";
            this.mnuVolunteer.ResumeLayout(false);
            this.mnuVolunteer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVolunteers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuVolunteer;
        private System.Windows.Forms.ToolStripMenuItem mnuVolunteerLogout;
        private System.Windows.Forms.Button btnVolunteerReturn;
        private System.Windows.Forms.Label lblVolunteer;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvVolunteers;
        private System.Windows.Forms.Label lblFilterByRole;
        private System.Windows.Forms.ComboBox cboRoleFilter;
        private System.Windows.Forms.Button btnSearchClear;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnVolunteerEdit;
    }
}