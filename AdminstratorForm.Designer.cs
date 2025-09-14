namespace Pharmacy_Management_Sysytem
{
    partial class adminstratorForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnViewUser = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.groupBoxSignUp = new System.Windows.Forms.GroupBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.txtBoxUpdatePassword = new System.Windows.Forms.TextBox();
            this.lblUpdatePassword = new System.Windows.Forms.Label();
            this.txtBoxUpdateUserName = new System.Windows.Forms.TextBox();
            this.lblUpdateUserName = new System.Windows.Forms.Label();
            this.lblUpdateRole = new System.Windows.Forms.Label();
            this.comboBoxUpdate = new System.Windows.Forms.ComboBox();
            this.lblYourProfile = new System.Windows.Forms.Label();
            this.lblDashBoard = new System.Windows.Forms.Label();
            this.panelPharmacist = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPharma = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panelAdminUser = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblViewUser = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txtBoxPasswordRepeatAdd = new System.Windows.Forms.TextBox();
            this.lblRepeatPassword = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtBoxPasswordAdd = new System.Windows.Forms.TextBox();
            this.txtBoxUserNameAdd = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName2 = new System.Windows.Forms.Label();
            this.lblAddUser = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBoxSignUp.SuspendLayout();
            this.panelPharmacist.SuspendLayout();
            this.panelAdminUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.lblUserName);
            this.panel1.Controls.Add(this.btnLogOut);
            this.panel1.Controls.Add(this.btnProfile);
            this.panel1.Controls.Add(this.btnViewUser);
            this.panel1.Controls.Add(this.btnAddUser);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Location = new System.Drawing.Point(0, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(333, 724);
            this.panel1.TabIndex = 0;
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Adobe Fan Heiti Std B", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.Red;
            this.lblUserName.Location = new System.Drawing.Point(12, 144);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(321, 51);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "User Name";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.Color.Black;
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLogOut.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Location = new System.Drawing.Point(35, 559);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(298, 51);
            this.btnLogOut.TabIndex = 0;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.BackColor = System.Drawing.Color.Black;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProfile.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.Location = new System.Drawing.Point(35, 478);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(298, 51);
            this.btnProfile.TabIndex = 0;
            this.btnProfile.Tag = "profile";
            this.btnProfile.Text = "Profile";
            this.btnProfile.UseVisualStyleBackColor = false;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnViewUser
            // 
            this.btnViewUser.BackColor = System.Drawing.Color.Black;
            this.btnViewUser.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnViewUser.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewUser.ForeColor = System.Drawing.Color.White;
            this.btnViewUser.Location = new System.Drawing.Point(35, 396);
            this.btnViewUser.Name = "btnViewUser";
            this.btnViewUser.Size = new System.Drawing.Size(298, 51);
            this.btnViewUser.TabIndex = 0;
            this.btnViewUser.Tag = "viewUser";
            this.btnViewUser.Text = "View User";
            this.btnViewUser.UseVisualStyleBackColor = false;
            this.btnViewUser.Click += new System.EventHandler(this.btnViewUser_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.Black;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddUser.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(35, 313);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(298, 51);
            this.btnAddUser.TabIndex = 0;
            this.btnAddUser.Tag = "addUser";
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.Black;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDashboard.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(35, 234);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(298, 51);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Tag = "dashboard";
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // groupBoxSignUp
            // 
            this.groupBoxSignUp.Controls.Add(this.btnUpdate);
            this.groupBoxSignUp.Controls.Add(this.txtBoxUpdatePassword);
            this.groupBoxSignUp.Controls.Add(this.lblUpdatePassword);
            this.groupBoxSignUp.Controls.Add(this.txtBoxUpdateUserName);
            this.groupBoxSignUp.Controls.Add(this.lblUpdateUserName);
            this.groupBoxSignUp.Controls.Add(this.lblUpdateRole);
            this.groupBoxSignUp.Controls.Add(this.comboBoxUpdate);
            this.groupBoxSignUp.Controls.Add(this.lblYourProfile);
            this.groupBoxSignUp.Controls.Add(this.lblDashBoard);
            this.groupBoxSignUp.Controls.Add(this.panelPharmacist);
            this.groupBoxSignUp.Controls.Add(this.panelAdminUser);
            this.groupBoxSignUp.Controls.Add(this.lblViewUser);
            this.groupBoxSignUp.Controls.Add(this.dataGridView1);
            this.groupBoxSignUp.Controls.Add(this.comboBox1);
            this.groupBoxSignUp.Controls.Add(this.txtBoxPasswordRepeatAdd);
            this.groupBoxSignUp.Controls.Add(this.lblRepeatPassword);
            this.groupBoxSignUp.Controls.Add(this.btnRefresh);
            this.groupBoxSignUp.Controls.Add(this.btnDelete);
            this.groupBoxSignUp.Controls.Add(this.btnAdd);
            this.groupBoxSignUp.Controls.Add(this.txtBoxPasswordAdd);
            this.groupBoxSignUp.Controls.Add(this.txtBoxUserNameAdd);
            this.groupBoxSignUp.Controls.Add(this.lblPassword);
            this.groupBoxSignUp.Controls.Add(this.lblUserRole);
            this.groupBoxSignUp.Controls.Add(this.lblUserName2);
            this.groupBoxSignUp.Controls.Add(this.lblAddUser);
            this.groupBoxSignUp.Location = new System.Drawing.Point(339, -2);
            this.groupBoxSignUp.Name = "groupBoxSignUp";
            this.groupBoxSignUp.Size = new System.Drawing.Size(1011, 711);
            this.groupBoxSignUp.TabIndex = 1;
            this.groupBoxSignUp.TabStop = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Lime;
            this.btnUpdate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(374, 529);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(156, 49);
            this.btnUpdate.TabIndex = 24;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtBoxUpdatePassword
            // 
            this.txtBoxUpdatePassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxUpdatePassword.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxUpdatePassword.Location = new System.Drawing.Point(374, 450);
            this.txtBoxUpdatePassword.Name = "txtBoxUpdatePassword";
            this.txtBoxUpdatePassword.Size = new System.Drawing.Size(251, 35);
            this.txtBoxUpdatePassword.TabIndex = 22;
            this.txtBoxUpdatePassword.TextChanged += new System.EventHandler(this.txtBoxUpdatePassword_TextChanged);
            // 
            // lblUpdatePassword
            // 
            this.lblUpdatePassword.AutoSize = true;
            this.lblUpdatePassword.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdatePassword.Location = new System.Drawing.Point(380, 419);
            this.lblUpdatePassword.Name = "lblUpdatePassword";
            this.lblUpdatePassword.Size = new System.Drawing.Size(107, 28);
            this.lblUpdatePassword.TabIndex = 19;
            this.lblUpdatePassword.Text = "Password";
            // 
            // txtBoxUpdateUserName
            // 
            this.txtBoxUpdateUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxUpdateUserName.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxUpdateUserName.Location = new System.Drawing.Point(374, 362);
            this.txtBoxUpdateUserName.Name = "txtBoxUpdateUserName";
            this.txtBoxUpdateUserName.Size = new System.Drawing.Size(251, 35);
            this.txtBoxUpdateUserName.TabIndex = 23;
            this.txtBoxUpdateUserName.TextChanged += new System.EventHandler(this.txtBoxUpdateUserName_TextChanged);
            // 
            // lblUpdateUserName
            // 
            this.lblUpdateUserName.AutoSize = true;
            this.lblUpdateUserName.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateUserName.Location = new System.Drawing.Point(380, 331);
            this.lblUpdateUserName.Name = "lblUpdateUserName";
            this.lblUpdateUserName.Size = new System.Drawing.Size(122, 28);
            this.lblUpdateUserName.TabIndex = 20;
            this.lblUpdateUserName.Text = "User Name";
            // 
            // lblUpdateRole
            // 
            this.lblUpdateRole.AutoSize = true;
            this.lblUpdateRole.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateRole.Location = new System.Drawing.Point(380, 241);
            this.lblUpdateRole.Name = "lblUpdateRole";
            this.lblUpdateRole.Size = new System.Drawing.Size(55, 28);
            this.lblUpdateRole.TabIndex = 21;
            this.lblUpdateRole.Text = "Role";
            // 
            // comboBoxUpdate
            // 
            this.comboBoxUpdate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUpdate.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxUpdate.FormattingEnabled = true;
            this.comboBoxUpdate.Items.AddRange(new object[] {
            "Administrator",
            "Pharmacist"});
            this.comboBoxUpdate.Location = new System.Drawing.Point(374, 272);
            this.comboBoxUpdate.Name = "comboBoxUpdate";
            this.comboBoxUpdate.Size = new System.Drawing.Size(251, 36);
            this.comboBoxUpdate.TabIndex = 18;
            this.comboBoxUpdate.SelectedIndexChanged += new System.EventHandler(this.comboBoxUpdate_SelectedIndexChanged);
            // 
            // lblYourProfile
            // 
            this.lblYourProfile.AutoSize = true;
            this.lblYourProfile.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYourProfile.Location = new System.Drawing.Point(365, 132);
            this.lblYourProfile.Name = "lblYourProfile";
            this.lblYourProfile.Size = new System.Drawing.Size(280, 52);
            this.lblYourProfile.TabIndex = 17;
            this.lblYourProfile.Text = "Your Profile";
            // 
            // lblDashBoard
            // 
            this.lblDashBoard.AutoSize = true;
            this.lblDashBoard.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashBoard.Location = new System.Drawing.Point(332, 19);
            this.lblDashBoard.Name = "lblDashBoard";
            this.lblDashBoard.Size = new System.Drawing.Size(355, 72);
            this.lblDashBoard.TabIndex = 16;
            this.lblDashBoard.Text = "Dashboard";
            // 
            // panelPharmacist
            // 
            this.panelPharmacist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panelPharmacist.Controls.Add(this.label2);
            this.panelPharmacist.Controls.Add(this.lblPharma);
            this.panelPharmacist.Controls.Add(this.label7);
            this.panelPharmacist.Location = new System.Drawing.Point(578, 111);
            this.panelPharmacist.Name = "panelPharmacist";
            this.panelPharmacist.Size = new System.Drawing.Size(316, 488);
            this.panelPharmacist.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(19, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(288, 240);
            this.label2.TabIndex = 0;
            this.label2.Text = "Task Performed\r\n\r\n\r\n     * Add Medicine\r\n\r\n     * View Medicine\r\n\r\n     * Sell Me" +
    "dicine\r\n\r\n     * Medicine Management\r\n";
            // 
            // lblPharma
            // 
            this.lblPharma.AutoSize = true;
            this.lblPharma.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPharma.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(32)))), ((int)(((byte)(250)))));
            this.lblPharma.Location = new System.Drawing.Point(139, 430);
            this.lblPharma.Name = "lblPharma";
            this.lblPharma.Size = new System.Drawing.Size(33, 34);
            this.lblPharma.TabIndex = 0;
            this.lblPharma.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(64, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 34);
            this.label7.TabIndex = 0;
            this.label7.Text = "Pharmacist";
            // 
            // panelAdminUser
            // 
            this.panelAdminUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panelAdminUser.Controls.Add(this.label8);
            this.panelAdminUser.Controls.Add(this.lblAdmin);
            this.panelAdminUser.Controls.Add(this.label10);
            this.panelAdminUser.Location = new System.Drawing.Point(116, 111);
            this.panelAdminUser.Name = "panelAdminUser";
            this.panelAdminUser.Size = new System.Drawing.Size(316, 488);
            this.panelAdminUser.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(19, 77);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(263, 192);
            this.label8.TabIndex = 0;
            this.label8.Text = "Task Performed\r\n\r\n\r\n     * Add User\r\n\r\n     * View User\r\n\r\n     * Profile Managem" +
    "ent\r\n";
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(32)))), ((int)(((byte)(250)))));
            this.lblAdmin.Location = new System.Drawing.Point(139, 430);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(33, 34);
            this.lblAdmin.TabIndex = 0;
            this.lblAdmin.Text = "0";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(64, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(177, 34);
            this.label10.TabIndex = 0;
            this.label10.Text = "Admin User";
            // 
            // lblViewUser
            // 
            this.lblViewUser.AutoSize = true;
            this.lblViewUser.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewUser.Location = new System.Drawing.Point(310, 20);
            this.lblViewUser.Name = "lblViewUser";
            this.lblViewUser.Size = new System.Drawing.Size(363, 72);
            this.lblViewUser.TabIndex = 13;
            this.lblViewUser.Text = "View Users";
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Location = new System.Drawing.Point(6, 144);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 250;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(999, 466);
            this.dataGridView1.TabIndex = 12;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Administrator",
            "Pharmacist"});
            this.comboBox1.Location = new System.Drawing.Point(420, 223);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(267, 41);
            this.comboBox1.TabIndex = 11;
            // 
            // txtBoxPasswordRepeatAdd
            // 
            this.txtBoxPasswordRepeatAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxPasswordRepeatAdd.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxPasswordRepeatAdd.Location = new System.Drawing.Point(420, 539);
            this.txtBoxPasswordRepeatAdd.Name = "txtBoxPasswordRepeatAdd";
            this.txtBoxPasswordRepeatAdd.PasswordChar = '&';
            this.txtBoxPasswordRepeatAdd.Size = new System.Drawing.Size(267, 40);
            this.txtBoxPasswordRepeatAdd.TabIndex = 10;
            // 
            // lblRepeatPassword
            // 
            this.lblRepeatPassword.AutoSize = true;
            this.lblRepeatPassword.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRepeatPassword.Location = new System.Drawing.Point(414, 501);
            this.lblRepeatPassword.Name = "lblRepeatPassword";
            this.lblRepeatPassword.Size = new System.Drawing.Size(221, 35);
            this.lblRepeatPassword.TabIndex = 9;
            this.lblRepeatPassword.Text = "Repeat Password";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.SpringGreen;
            this.btnRefresh.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRefresh.Location = new System.Drawing.Point(609, 611);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(151, 55);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDelete.Location = new System.Drawing.Point(778, 611);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(151, 55);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAdd.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAdd.Location = new System.Drawing.Point(420, 611);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(151, 55);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtBoxPasswordAdd
            // 
            this.txtBoxPasswordAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxPasswordAdd.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxPasswordAdd.Location = new System.Drawing.Point(420, 435);
            this.txtBoxPasswordAdd.Name = "txtBoxPasswordAdd";
            this.txtBoxPasswordAdd.PasswordChar = '&';
            this.txtBoxPasswordAdd.Size = new System.Drawing.Size(267, 40);
            this.txtBoxPasswordAdd.TabIndex = 6;
            // 
            // txtBoxUserNameAdd
            // 
            this.txtBoxUserNameAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxUserNameAdd.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxUserNameAdd.Location = new System.Drawing.Point(420, 327);
            this.txtBoxUserNameAdd.Name = "txtBoxUserNameAdd";
            this.txtBoxUserNameAdd.Size = new System.Drawing.Size(267, 40);
            this.txtBoxUserNameAdd.TabIndex = 7;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.Location = new System.Drawing.Point(414, 397);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(131, 35);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserRole.Location = new System.Drawing.Point(414, 185);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(136, 35);
            this.lblUserRole.TabIndex = 5;
            this.lblUserRole.Text = "User Role";
            // 
            // lblUserName2
            // 
            this.lblUserName2.AutoSize = true;
            this.lblUserName2.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName2.Location = new System.Drawing.Point(414, 289);
            this.lblUserName2.Name = "lblUserName2";
            this.lblUserName2.Size = new System.Drawing.Size(152, 35);
            this.lblUserName2.TabIndex = 5;
            this.lblUserName2.Text = "User Name";
            // 
            // lblAddUser
            // 
            this.lblAddUser.AutoSize = true;
            this.lblAddUser.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddUser.Location = new System.Drawing.Point(408, 17);
            this.lblAddUser.Name = "lblAddUser";
            this.lblAddUser.Size = new System.Drawing.Size(302, 72);
            this.lblAddUser.TabIndex = 2;
            this.lblAddUser.Text = "Add User";
            // 
            // adminstratorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1362, 721);
            this.Controls.Add(this.groupBoxSignUp);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "adminstratorForm";
            this.Text = "Adminstrator";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.adminstratorForm_FormClosed);
            this.Load += new System.EventHandler(this.adminstratorForm_Load);
            this.panel1.ResumeLayout(false);
            this.groupBoxSignUp.ResumeLayout(false);
            this.groupBoxSignUp.PerformLayout();
            this.panelPharmacist.ResumeLayout(false);
            this.panelPharmacist.PerformLayout();
            this.panelAdminUser.ResumeLayout(false);
            this.panelAdminUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnViewUser;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.GroupBox groupBoxSignUp;
        private System.Windows.Forms.Label lblAddUser;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtBoxPasswordAdd;
        private System.Windows.Forms.TextBox txtBoxUserNameAdd;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUserName2;
        private System.Windows.Forms.TextBox txtBoxPasswordRepeatAdd;
        private System.Windows.Forms.Label lblRepeatPassword;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblViewUser;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Panel panelPharmacist;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPharma;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panelAdminUser;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblDashBoard;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtBoxUpdatePassword;
        private System.Windows.Forms.Label lblUpdatePassword;
        private System.Windows.Forms.TextBox txtBoxUpdateUserName;
        private System.Windows.Forms.Label lblUpdateUserName;
        private System.Windows.Forms.Label lblUpdateRole;
        private System.Windows.Forms.ComboBox comboBoxUpdate;
        private System.Windows.Forms.Label lblYourProfile;
    }
}