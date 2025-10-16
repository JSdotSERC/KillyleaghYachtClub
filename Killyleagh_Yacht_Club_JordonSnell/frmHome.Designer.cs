
namespace Killyleagh_Yacht_Club_JordonSnell
{
    partial class frmHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHome));
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuHomeLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddVol = new System.Windows.Forms.Button();
            this.btnVolRec = new System.Windows.Forms.Button();
            this.btnEditRecords = new System.Windows.Forms.Button();
            this.lblMainMenuKYC = new System.Windows.Forms.Label();
            this.lblMainMenu = new System.Windows.Forms.Label();
            this.mnuHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuHome
            // 
            this.mnuHome.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHomeLogout});
            this.mnuHome.Location = new System.Drawing.Point(0, 0);
            this.mnuHome.Name = "mnuHome";
            this.mnuHome.Size = new System.Drawing.Size(800, 24);
            this.mnuHome.TabIndex = 0;
            this.mnuHome.Text = "menuStrip1";
            // 
            // mnuHomeLogout
            // 
            this.mnuHomeLogout.Name = "mnuHomeLogout";
            this.mnuHomeLogout.Size = new System.Drawing.Size(62, 20);
            this.mnuHomeLogout.Text = "Log Out";
            this.mnuHomeLogout.Click += new System.EventHandler(this.mnuHomeLogout_Click);
            // 
            // btnAddVol
            // 
            this.btnAddVol.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddVol.Location = new System.Drawing.Point(267, 153);
            this.btnAddVol.Name = "btnAddVol";
            this.btnAddVol.Size = new System.Drawing.Size(267, 45);
            this.btnAddVol.TabIndex = 1;
            this.btnAddVol.Text = "Add Volunteer";
            this.btnAddVol.UseVisualStyleBackColor = true;
            this.btnAddVol.Click += new System.EventHandler(this.btnAddVol_Click);
            // 
            // btnVolRec
            // 
            this.btnVolRec.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolRec.Location = new System.Drawing.Point(267, 202);
            this.btnVolRec.Name = "btnVolRec";
            this.btnVolRec.Size = new System.Drawing.Size(267, 45);
            this.btnVolRec.TabIndex = 3;
            this.btnVolRec.Text = "View Records";
            this.btnVolRec.UseVisualStyleBackColor = true;
            this.btnVolRec.Click += new System.EventHandler(this.btnVolRec_Click);
            // 
            // btnEditRecords
            // 
            this.btnEditRecords.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditRecords.Location = new System.Drawing.Point(267, 253);
            this.btnEditRecords.Name = "btnEditRecords";
            this.btnEditRecords.Size = new System.Drawing.Size(267, 45);
            this.btnEditRecords.TabIndex = 4;
            this.btnEditRecords.Text = "Edit Records";
            this.btnEditRecords.UseVisualStyleBackColor = true;
            this.btnEditRecords.Click += new System.EventHandler(this.btnEditRecords_Click);
            // 
            // lblMainMenuKYC
            // 
            this.lblMainMenuKYC.AutoSize = true;
            this.lblMainMenuKYC.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainMenuKYC.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMainMenuKYC.Location = new System.Drawing.Point(279, 37);
            this.lblMainMenuKYC.Name = "lblMainMenuKYC";
            this.lblMainMenuKYC.Size = new System.Drawing.Size(242, 32);
            this.lblMainMenuKYC.TabIndex = 7;
            this.lblMainMenuKYC.Text = "Killyleagh Yacht Club";
            // 
            // lblMainMenu
            // 
            this.lblMainMenu.AutoSize = true;
            this.lblMainMenu.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainMenu.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMainMenu.Location = new System.Drawing.Point(327, 69);
            this.lblMainMenu.Name = "lblMainMenu";
            this.lblMainMenu.Size = new System.Drawing.Size(140, 32);
            this.lblMainMenu.TabIndex = 8;
            this.lblMainMenu.Text = "Main Menu";
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMainMenu);
            this.Controls.Add(this.lblMainMenuKYC);
            this.Controls.Add(this.btnEditRecords);
            this.Controls.Add(this.btnVolRec);
            this.Controls.Add(this.btnAddVol);
            this.Controls.Add(this.mnuHome);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mnuHome;
            this.Name = "frmHome";
            this.Text = "Killyleagh Yacht Club";
            this.Load += new System.EventHandler(this.frmHome_Load);
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuHomeLogout;
        private System.Windows.Forms.Button btnAddVol;
        private System.Windows.Forms.Button btnVolRec;
        private System.Windows.Forms.Button btnEditRecords;
        private System.Windows.Forms.Label lblMainMenuKYC;
        private System.Windows.Forms.Label lblMainMenu;
    }
}