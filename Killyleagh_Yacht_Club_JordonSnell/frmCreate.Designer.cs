
namespace Killyleagh_Yacht_Club_JordonSnell
{
    partial class frmCreate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCreate));
            this.mnuCreate = new System.Windows.Forms.MenuStrip();
            this.mnuCreateLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblCreate = new System.Windows.Forms.Label();
            this.lblRequired = new System.Windows.Forms.Label();
            this.lblForename = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.lblAddress1 = new System.Windows.Forms.Label();
            this.lblAddress2 = new System.Windows.Forms.Label();
            this.lblTown = new System.Windows.Forms.Label();
            this.lblCounty = new System.Windows.Forms.Label();
            this.lblPostcode = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.lblMobile = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtForename = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.txtAddress1 = new System.Windows.Forms.TextBox();
            this.txtAddress2 = new System.Windows.Forms.TextBox();
            this.txtAddressTown = new System.Windows.Forms.TextBox();
            this.txtCounty = new System.Windows.Forms.TextBox();
            this.txtPostcode = new System.Windows.Forms.TextBox();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.lblQual1 = new System.Windows.Forms.Label();
            this.lblQual1DO = new System.Windows.Forms.Label();
            this.dtpQual1 = new System.Windows.Forms.DateTimePicker();
            this.chbQual1 = new System.Windows.Forms.CheckBox();
            this.chbQual2 = new System.Windows.Forms.CheckBox();
            this.dtpQual2 = new System.Windows.Forms.DateTimePicker();
            this.lblQual2DO = new System.Windows.Forms.Label();
            this.lblQual2 = new System.Windows.Forms.Label();
            this.chbQual3 = new System.Windows.Forms.CheckBox();
            this.dtpQual3 = new System.Windows.Forms.DateTimePicker();
            this.lblQual3DO = new System.Windows.Forms.Label();
            this.lblQual3 = new System.Windows.Forms.Label();
            this.chbQual4 = new System.Windows.Forms.CheckBox();
            this.dtpQual4 = new System.Windows.Forms.DateTimePicker();
            this.lblQual4DO = new System.Windows.Forms.Label();
            this.lblQual4 = new System.Windows.Forms.Label();
            this.chbQual5 = new System.Windows.Forms.CheckBox();
            this.dtpQual5 = new System.Windows.Forms.DateTimePicker();
            this.lblQual5DO = new System.Windows.Forms.Label();
            this.lblQual5 = new System.Windows.Forms.Label();
            this.chbConfirm = new System.Windows.Forms.CheckBox();
            this.mnuCreate.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuCreate
            // 
            this.mnuCreate.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCreateLogout});
            this.mnuCreate.Location = new System.Drawing.Point(0, 0);
            this.mnuCreate.Name = "mnuCreate";
            this.mnuCreate.Size = new System.Drawing.Size(800, 24);
            this.mnuCreate.TabIndex = 0;
            this.mnuCreate.Text = "menuStrip1";
            // 
            // mnuCreateLogout
            // 
            this.mnuCreateLogout.Name = "mnuCreateLogout";
            this.mnuCreateLogout.Size = new System.Drawing.Size(62, 20);
            this.mnuCreateLogout.Text = "Log Out";
            this.mnuCreateLogout.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.Location = new System.Drawing.Point(12, 408);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(87, 30);
            this.btnReturn.TabIndex = 1;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(105, 408);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(87, 30);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(701, 408);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(87, 30);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblCreate
            // 
            this.lblCreate.AutoSize = true;
            this.lblCreate.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCreate.Location = new System.Drawing.Point(12, 33);
            this.lblCreate.Name = "lblCreate";
            this.lblCreate.Size = new System.Drawing.Size(346, 32);
            this.lblCreate.TabIndex = 4;
            this.lblCreate.Text = "Create a new volunteer record";
            // 
            // lblRequired
            // 
            this.lblRequired.AutoSize = true;
            this.lblRequired.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequired.ForeColor = System.Drawing.Color.DarkRed;
            this.lblRequired.Location = new System.Drawing.Point(12, 388);
            this.lblRequired.Name = "lblRequired";
            this.lblRequired.Size = new System.Drawing.Size(160, 17);
            this.lblRequired.TabIndex = 5;
            this.lblRequired.Text = "* indicates required fields";
            // 
            // lblForename
            // 
            this.lblForename.AutoSize = true;
            this.lblForename.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblForename.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblForename.Location = new System.Drawing.Point(15, 76);
            this.lblForename.Name = "lblForename";
            this.lblForename.Size = new System.Drawing.Size(78, 15);
            this.lblForename.TabIndex = 6;
            this.lblForename.Text = "Forename(s)*";
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurname.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSurname.Location = new System.Drawing.Point(15, 99);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(60, 15);
            this.lblSurname.TabIndex = 7;
            this.lblSurname.Text = "Surname*";
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOB.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDOB.Location = new System.Drawing.Point(14, 121);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(79, 15);
            this.lblDOB.TabIndex = 8;
            this.lblDOB.Text = "Date of Birth*";
            this.lblDOB.Click += new System.EventHandler(this.lblDOB_Click);
            // 
            // lblAddress1
            // 
            this.lblAddress1.AutoSize = true;
            this.lblAddress1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAddress1.Location = new System.Drawing.Point(15, 149);
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.Size = new System.Drawing.Size(87, 15);
            this.lblAddress1.TabIndex = 9;
            this.lblAddress1.Text = "Address Line 1*";
            // 
            // lblAddress2
            // 
            this.lblAddress2.AutoSize = true;
            this.lblAddress2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAddress2.Location = new System.Drawing.Point(15, 172);
            this.lblAddress2.Name = "lblAddress2";
            this.lblAddress2.Size = new System.Drawing.Size(84, 15);
            this.lblAddress2.TabIndex = 10;
            this.lblAddress2.Text = "Address Line 2";
            // 
            // lblTown
            // 
            this.lblTown.AutoSize = true;
            this.lblTown.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTown.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTown.Location = new System.Drawing.Point(15, 195);
            this.lblTown.Name = "lblTown";
            this.lblTown.Size = new System.Drawing.Size(66, 15);
            this.lblTown.TabIndex = 11;
            this.lblTown.Text = "Town/City*";
            // 
            // lblCounty
            // 
            this.lblCounty.AutoSize = true;
            this.lblCounty.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCounty.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCounty.Location = new System.Drawing.Point(15, 219);
            this.lblCounty.Name = "lblCounty";
            this.lblCounty.Size = new System.Drawing.Size(50, 15);
            this.lblCounty.TabIndex = 12;
            this.lblCounty.Text = "County*";
            // 
            // lblPostcode
            // 
            this.lblPostcode.AutoSize = true;
            this.lblPostcode.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPostcode.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPostcode.Location = new System.Drawing.Point(15, 242);
            this.lblPostcode.Name = "lblPostcode";
            this.lblPostcode.Size = new System.Drawing.Size(61, 15);
            this.lblPostcode.TabIndex = 13;
            this.lblPostcode.Text = "Postcode*";
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelephone.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTelephone.Location = new System.Drawing.Point(15, 282);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(67, 15);
            this.lblTelephone.TabIndex = 14;
            this.lblTelephone.Text = "Telephone*";
            // 
            // lblMobile
            // 
            this.lblMobile.AutoSize = true;
            this.lblMobile.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMobile.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMobile.Location = new System.Drawing.Point(15, 308);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(44, 15);
            this.lblMobile.TabIndex = 15;
            this.lblMobile.Text = "Mobile";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblEmail.Location = new System.Drawing.Point(15, 334);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 15);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "Email*";
            // 
            // txtForename
            // 
            this.txtForename.Location = new System.Drawing.Point(130, 74);
            this.txtForename.Name = "txtForename";
            this.txtForename.Size = new System.Drawing.Size(122, 20);
            this.txtForename.TabIndex = 17;
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(130, 97);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(122, 20);
            this.txtSurname.TabIndex = 18;
            // 
            // txtAddress1
            // 
            this.txtAddress1.Location = new System.Drawing.Point(130, 147);
            this.txtAddress1.Name = "txtAddress1";
            this.txtAddress1.Size = new System.Drawing.Size(185, 20);
            this.txtAddress1.TabIndex = 19;
            // 
            // txtAddress2
            // 
            this.txtAddress2.Location = new System.Drawing.Point(130, 170);
            this.txtAddress2.Name = "txtAddress2";
            this.txtAddress2.Size = new System.Drawing.Size(185, 20);
            this.txtAddress2.TabIndex = 20;
            // 
            // txtAddressTown
            // 
            this.txtAddressTown.Location = new System.Drawing.Point(130, 193);
            this.txtAddressTown.Name = "txtAddressTown";
            this.txtAddressTown.Size = new System.Drawing.Size(122, 20);
            this.txtAddressTown.TabIndex = 21;
            // 
            // txtCounty
            // 
            this.txtCounty.Location = new System.Drawing.Point(130, 217);
            this.txtCounty.Name = "txtCounty";
            this.txtCounty.Size = new System.Drawing.Size(122, 20);
            this.txtCounty.TabIndex = 22;
            this.txtCounty.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtPostcode
            // 
            this.txtPostcode.Location = new System.Drawing.Point(130, 240);
            this.txtPostcode.Name = "txtPostcode";
            this.txtPostcode.Size = new System.Drawing.Size(122, 20);
            this.txtPostcode.TabIndex = 23;
            // 
            // txtTelephone
            // 
            this.txtTelephone.Location = new System.Drawing.Point(130, 280);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(122, 20);
            this.txtTelephone.TabIndex = 24;
            // 
            // txtMobile
            // 
            this.txtMobile.Location = new System.Drawing.Point(130, 306);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(122, 20);
            this.txtMobile.TabIndex = 25;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(130, 332);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(122, 20);
            this.txtEmail.TabIndex = 26;
            // 
            // dtpDOB
            // 
            this.dtpDOB.Location = new System.Drawing.Point(130, 121);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(135, 20);
            this.dtpDOB.TabIndex = 27;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRole.Location = new System.Drawing.Point(426, 76);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(35, 15);
            this.lblRole.TabIndex = 28;
            this.lblRole.Text = "Role*";
            // 
            // cboRole
            // 
            this.cboRole.FormattingEnabled = true;
            this.cboRole.Items.AddRange(new object[] {
            "National Race Officer",
            "Regional Race Officer",
            "Senior Instructor",
            "Dinghy Instructor",
            "Assistant Instructor",
            "RIB Driver",
            "First Aider"});
            this.cboRole.Location = new System.Drawing.Point(467, 74);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(254, 21);
            this.cboRole.TabIndex = 29;
            this.cboRole.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lblQual1
            // 
            this.lblQual1.AutoSize = true;
            this.lblQual1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblQual1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual1.Location = new System.Drawing.Point(429, 110);
            this.lblQual1.Name = "lblQual1";
            this.lblQual1.Size = new System.Drawing.Size(2, 17);
            this.lblQual1.TabIndex = 30;
            this.lblQual1.Visible = false;
            // 
            // lblQual1DO
            // 
            this.lblQual1DO.AutoSize = true;
            this.lblQual1DO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual1DO.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual1DO.Location = new System.Drawing.Point(426, 132);
            this.lblQual1DO.Name = "lblQual1DO";
            this.lblQual1DO.Size = new System.Drawing.Size(89, 15);
            this.lblQual1DO.TabIndex = 31;
            this.lblQual1DO.Text = "Date Obtained*";
            this.lblQual1DO.Visible = false;
            // 
            // dtpQual1
            // 
            this.dtpQual1.Location = new System.Drawing.Point(520, 130);
            this.dtpQual1.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpQual1.Name = "dtpQual1";
            this.dtpQual1.Size = new System.Drawing.Size(136, 20);
            this.dtpQual1.TabIndex = 32;
            this.dtpQual1.Visible = false;
            this.dtpQual1.ValueChanged += new System.EventHandler(this.dtpQual1_ValueChanged);
            // 
            // chbQual1
            // 
            this.chbQual1.AutoSize = true;
            this.chbQual1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbQual1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chbQual1.Location = new System.Drawing.Point(672, 132);
            this.chbQual1.Name = "chbQual1";
            this.chbQual1.Size = new System.Drawing.Size(69, 19);
            this.chbQual1.TabIndex = 33;
            this.chbQual1.Text = "Confirm";
            this.chbQual1.UseVisualStyleBackColor = true;
            this.chbQual1.Visible = false;
            // 
            // chbQual2
            // 
            this.chbQual2.AutoSize = true;
            this.chbQual2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbQual2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chbQual2.Location = new System.Drawing.Point(672, 179);
            this.chbQual2.Name = "chbQual2";
            this.chbQual2.Size = new System.Drawing.Size(69, 19);
            this.chbQual2.TabIndex = 37;
            this.chbQual2.Text = "Confirm";
            this.chbQual2.UseVisualStyleBackColor = true;
            this.chbQual2.Visible = false;
            // 
            // dtpQual2
            // 
            this.dtpQual2.Location = new System.Drawing.Point(520, 177);
            this.dtpQual2.Name = "dtpQual2";
            this.dtpQual2.Size = new System.Drawing.Size(136, 20);
            this.dtpQual2.TabIndex = 36;
            this.dtpQual2.Visible = false;
            // 
            // lblQual2DO
            // 
            this.lblQual2DO.AutoSize = true;
            this.lblQual2DO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual2DO.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual2DO.Location = new System.Drawing.Point(426, 179);
            this.lblQual2DO.Name = "lblQual2DO";
            this.lblQual2DO.Size = new System.Drawing.Size(89, 15);
            this.lblQual2DO.TabIndex = 35;
            this.lblQual2DO.Text = "Date Obtained*";
            this.lblQual2DO.Visible = false;
            // 
            // lblQual2
            // 
            this.lblQual2.AutoSize = true;
            this.lblQual2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblQual2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual2.Location = new System.Drawing.Point(429, 157);
            this.lblQual2.Name = "lblQual2";
            this.lblQual2.Size = new System.Drawing.Size(2, 17);
            this.lblQual2.TabIndex = 34;
            this.lblQual2.Visible = false;
            // 
            // chbQual3
            // 
            this.chbQual3.AutoSize = true;
            this.chbQual3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbQual3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chbQual3.Location = new System.Drawing.Point(672, 226);
            this.chbQual3.Name = "chbQual3";
            this.chbQual3.Size = new System.Drawing.Size(69, 19);
            this.chbQual3.TabIndex = 41;
            this.chbQual3.Text = "Confirm";
            this.chbQual3.UseVisualStyleBackColor = true;
            this.chbQual3.Visible = false;
            // 
            // dtpQual3
            // 
            this.dtpQual3.Location = new System.Drawing.Point(520, 224);
            this.dtpQual3.Name = "dtpQual3";
            this.dtpQual3.Size = new System.Drawing.Size(136, 20);
            this.dtpQual3.TabIndex = 40;
            this.dtpQual3.Visible = false;
            // 
            // lblQual3DO
            // 
            this.lblQual3DO.AutoSize = true;
            this.lblQual3DO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual3DO.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual3DO.Location = new System.Drawing.Point(426, 226);
            this.lblQual3DO.Name = "lblQual3DO";
            this.lblQual3DO.Size = new System.Drawing.Size(89, 15);
            this.lblQual3DO.TabIndex = 39;
            this.lblQual3DO.Text = "Date Obtained*";
            this.lblQual3DO.Visible = false;
            // 
            // lblQual3
            // 
            this.lblQual3.AutoSize = true;
            this.lblQual3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblQual3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual3.Location = new System.Drawing.Point(429, 204);
            this.lblQual3.Name = "lblQual3";
            this.lblQual3.Size = new System.Drawing.Size(2, 17);
            this.lblQual3.TabIndex = 38;
            this.lblQual3.Visible = false;
            // 
            // chbQual4
            // 
            this.chbQual4.AutoSize = true;
            this.chbQual4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbQual4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chbQual4.Location = new System.Drawing.Point(672, 272);
            this.chbQual4.Name = "chbQual4";
            this.chbQual4.Size = new System.Drawing.Size(69, 19);
            this.chbQual4.TabIndex = 45;
            this.chbQual4.Text = "Confirm";
            this.chbQual4.UseVisualStyleBackColor = true;
            this.chbQual4.Visible = false;
            // 
            // dtpQual4
            // 
            this.dtpQual4.Location = new System.Drawing.Point(520, 270);
            this.dtpQual4.Name = "dtpQual4";
            this.dtpQual4.Size = new System.Drawing.Size(136, 20);
            this.dtpQual4.TabIndex = 44;
            this.dtpQual4.Visible = false;
            // 
            // lblQual4DO
            // 
            this.lblQual4DO.AutoSize = true;
            this.lblQual4DO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual4DO.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual4DO.Location = new System.Drawing.Point(426, 272);
            this.lblQual4DO.Name = "lblQual4DO";
            this.lblQual4DO.Size = new System.Drawing.Size(89, 15);
            this.lblQual4DO.TabIndex = 43;
            this.lblQual4DO.Text = "Date Obtained*";
            this.lblQual4DO.Visible = false;
            // 
            // lblQual4
            // 
            this.lblQual4.AutoSize = true;
            this.lblQual4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblQual4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual4.Location = new System.Drawing.Point(429, 250);
            this.lblQual4.Name = "lblQual4";
            this.lblQual4.Size = new System.Drawing.Size(2, 17);
            this.lblQual4.TabIndex = 42;
            this.lblQual4.Visible = false;
            // 
            // chbQual5
            // 
            this.chbQual5.AutoSize = true;
            this.chbQual5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbQual5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chbQual5.Location = new System.Drawing.Point(672, 316);
            this.chbQual5.Name = "chbQual5";
            this.chbQual5.Size = new System.Drawing.Size(69, 19);
            this.chbQual5.TabIndex = 49;
            this.chbQual5.Text = "Confirm";
            this.chbQual5.UseVisualStyleBackColor = true;
            this.chbQual5.Visible = false;
            // 
            // dtpQual5
            // 
            this.dtpQual5.Location = new System.Drawing.Point(520, 314);
            this.dtpQual5.Name = "dtpQual5";
            this.dtpQual5.Size = new System.Drawing.Size(136, 20);
            this.dtpQual5.TabIndex = 48;
            this.dtpQual5.Visible = false;
            // 
            // lblQual5DO
            // 
            this.lblQual5DO.AutoSize = true;
            this.lblQual5DO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual5DO.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual5DO.Location = new System.Drawing.Point(426, 316);
            this.lblQual5DO.Name = "lblQual5DO";
            this.lblQual5DO.Size = new System.Drawing.Size(89, 15);
            this.lblQual5DO.TabIndex = 47;
            this.lblQual5DO.Text = "Date Obtained*";
            this.lblQual5DO.Visible = false;
            // 
            // lblQual5
            // 
            this.lblQual5.AutoSize = true;
            this.lblQual5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblQual5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQual5.Location = new System.Drawing.Point(429, 294);
            this.lblQual5.Name = "lblQual5";
            this.lblQual5.Size = new System.Drawing.Size(2, 17);
            this.lblQual5.TabIndex = 46;
            this.lblQual5.Visible = false;
            // 
            // chbConfirm
            // 
            this.chbConfirm.AutoSize = true;
            this.chbConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbConfirm.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chbConfirm.Location = new System.Drawing.Point(463, 380);
            this.chbConfirm.Name = "chbConfirm";
            this.chbConfirm.Size = new System.Drawing.Size(325, 25);
            this.chbConfirm.TabIndex = 50;
            this.chbConfirm.Text = "I confirm all volunteer details are correct";
            this.chbConfirm.UseVisualStyleBackColor = true;
            // 
            // frmCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chbConfirm);
            this.Controls.Add(this.chbQual5);
            this.Controls.Add(this.dtpQual5);
            this.Controls.Add(this.lblQual5DO);
            this.Controls.Add(this.lblQual5);
            this.Controls.Add(this.chbQual4);
            this.Controls.Add(this.dtpQual4);
            this.Controls.Add(this.lblQual4DO);
            this.Controls.Add(this.lblQual4);
            this.Controls.Add(this.chbQual3);
            this.Controls.Add(this.dtpQual3);
            this.Controls.Add(this.lblQual3DO);
            this.Controls.Add(this.lblQual3);
            this.Controls.Add(this.chbQual2);
            this.Controls.Add(this.dtpQual2);
            this.Controls.Add(this.lblQual2DO);
            this.Controls.Add(this.lblQual2);
            this.Controls.Add(this.chbQual1);
            this.Controls.Add(this.dtpQual1);
            this.Controls.Add(this.lblQual1DO);
            this.Controls.Add(this.lblQual1);
            this.Controls.Add(this.cboRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.dtpDOB);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.txtTelephone);
            this.Controls.Add(this.txtPostcode);
            this.Controls.Add(this.txtCounty);
            this.Controls.Add(this.txtAddressTown);
            this.Controls.Add(this.txtAddress2);
            this.Controls.Add(this.txtAddress1);
            this.Controls.Add(this.txtSurname);
            this.Controls.Add(this.txtForename);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblMobile);
            this.Controls.Add(this.lblTelephone);
            this.Controls.Add(this.lblPostcode);
            this.Controls.Add(this.lblCounty);
            this.Controls.Add(this.lblTown);
            this.Controls.Add(this.lblAddress2);
            this.Controls.Add(this.lblAddress1);
            this.Controls.Add(this.lblDOB);
            this.Controls.Add(this.lblSurname);
            this.Controls.Add(this.lblForename);
            this.Controls.Add(this.lblRequired);
            this.Controls.Add(this.lblCreate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.mnuCreate);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mnuCreate;
            this.Name = "frmCreate";
            this.Text = "Killyleagh Yacht Club";
            this.mnuCreate.ResumeLayout(false);
            this.mnuCreate.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuCreate;
        private System.Windows.Forms.ToolStripMenuItem mnuCreateLogout;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblCreate;
        private System.Windows.Forms.Label lblRequired;
        private System.Windows.Forms.Label lblForename;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Label lblAddress1;
        private System.Windows.Forms.Label lblAddress2;
        private System.Windows.Forms.Label lblTown;
        private System.Windows.Forms.Label lblCounty;
        private System.Windows.Forms.Label lblPostcode;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtForename;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtAddress1;
        private System.Windows.Forms.TextBox txtAddress2;
        private System.Windows.Forms.TextBox txtAddressTown;
        private System.Windows.Forms.TextBox txtCounty;
        private System.Windows.Forms.TextBox txtPostcode;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Label lblQual1;
        private System.Windows.Forms.Label lblQual1DO;
        private System.Windows.Forms.DateTimePicker dtpQual1;
        private System.Windows.Forms.CheckBox chbQual1;
        private System.Windows.Forms.CheckBox chbQual2;
        private System.Windows.Forms.DateTimePicker dtpQual2;
        private System.Windows.Forms.Label lblQual2DO;
        private System.Windows.Forms.Label lblQual2;
        private System.Windows.Forms.CheckBox chbQual3;
        private System.Windows.Forms.DateTimePicker dtpQual3;
        private System.Windows.Forms.Label lblQual3DO;
        private System.Windows.Forms.Label lblQual3;
        private System.Windows.Forms.CheckBox chbQual4;
        private System.Windows.Forms.DateTimePicker dtpQual4;
        private System.Windows.Forms.Label lblQual4DO;
        private System.Windows.Forms.Label lblQual4;
        private System.Windows.Forms.CheckBox chbQual5;
        private System.Windows.Forms.DateTimePicker dtpQual5;
        private System.Windows.Forms.Label lblQual5DO;
        private System.Windows.Forms.Label lblQual5;
        private System.Windows.Forms.CheckBox chbConfirm;
    }
}