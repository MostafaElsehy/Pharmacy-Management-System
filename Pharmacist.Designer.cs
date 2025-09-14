namespace Pharmacy_Management_Sysytem
{
    partial class PharmacistForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnSellMedicine = new System.Windows.Forms.Button();
            this.btnMedicineValidityCheck = new System.Windows.Forms.Button();
            this.btnModifyMedicine = new System.Windows.Forms.Button();
            this.btnViewMedicine = new System.Windows.Forms.Button();
            this.btnAddMedicine = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ucMedicineValidityCheck = new Pharmacy_Management_Sysytem.ucMedicineValidityCheck();
            this.ucModifyMedicine = new Pharmacy_Management_Sysytem.ucModifyMedicine();
            this.ucViewMedicine = new Pharmacy_Management_Sysytem.ucViewUser();
            this.ucAddMedicine = new Pharmacy_Management_Sysytem.AddMedicine();
            this.ucDashboard = new Pharmacy_Management_Sysytem.dashboard();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ucSellMedicine = new Pharmacy_Management_Sysytem.ucSellMedicine();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.panel1.Controls.Add(this.btnLogOut);
            this.panel1.Controls.Add(this.btnSellMedicine);
            this.panel1.Controls.Add(this.btnMedicineValidityCheck);
            this.panel1.Controls.Add(this.btnModifyMedicine);
            this.panel1.Controls.Add(this.btnViewMedicine);
            this.panel1.Controls.Add(this.btnAddMedicine);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 730);
            this.panel1.TabIndex = 0;
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLogOut.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Location = new System.Drawing.Point(-12, 640);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(298, 51);
            this.btnLogOut.TabIndex = 2;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnSellMedicine
            // 
            this.btnSellMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnSellMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSellMedicine.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSellMedicine.ForeColor = System.Drawing.Color.White;
            this.btnSellMedicine.Location = new System.Drawing.Point(-12, 570);
            this.btnSellMedicine.Name = "btnSellMedicine";
            this.btnSellMedicine.Size = new System.Drawing.Size(298, 51);
            this.btnSellMedicine.TabIndex = 2;
            this.btnSellMedicine.Text = "Sell Medicine";
            this.btnSellMedicine.UseVisualStyleBackColor = false;
            this.btnSellMedicine.Click += new System.EventHandler(this.btnSellMedicine_Click);
            // 
            // btnMedicineValidityCheck
            // 
            this.btnMedicineValidityCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnMedicineValidityCheck.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMedicineValidityCheck.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMedicineValidityCheck.ForeColor = System.Drawing.Color.White;
            this.btnMedicineValidityCheck.Location = new System.Drawing.Point(-12, 500);
            this.btnMedicineValidityCheck.Name = "btnMedicineValidityCheck";
            this.btnMedicineValidityCheck.Size = new System.Drawing.Size(298, 51);
            this.btnMedicineValidityCheck.TabIndex = 2;
            this.btnMedicineValidityCheck.Text = "Medicine Validity Check";
            this.btnMedicineValidityCheck.UseVisualStyleBackColor = false;
            this.btnMedicineValidityCheck.Click += new System.EventHandler(this.btnMedicineValidityCheck_Click);
            // 
            // btnModifyMedicine
            // 
            this.btnModifyMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnModifyMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnModifyMedicine.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyMedicine.ForeColor = System.Drawing.Color.White;
            this.btnModifyMedicine.Location = new System.Drawing.Point(-12, 430);
            this.btnModifyMedicine.Name = "btnModifyMedicine";
            this.btnModifyMedicine.Size = new System.Drawing.Size(298, 51);
            this.btnModifyMedicine.TabIndex = 3;
            this.btnModifyMedicine.Tag = "profile";
            this.btnModifyMedicine.Text = "Modify Medicine";
            this.btnModifyMedicine.UseVisualStyleBackColor = false;
            this.btnModifyMedicine.Click += new System.EventHandler(this.btnModifyMedicine_Click);
            // 
            // btnViewMedicine
            // 
            this.btnViewMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnViewMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnViewMedicine.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewMedicine.ForeColor = System.Drawing.Color.White;
            this.btnViewMedicine.Location = new System.Drawing.Point(-12, 359);
            this.btnViewMedicine.Name = "btnViewMedicine";
            this.btnViewMedicine.Size = new System.Drawing.Size(298, 51);
            this.btnViewMedicine.TabIndex = 4;
            this.btnViewMedicine.Tag = "viewUser";
            this.btnViewMedicine.Text = "View Medicine";
            this.btnViewMedicine.UseVisualStyleBackColor = false;
            this.btnViewMedicine.Click += new System.EventHandler(this.btnViewMedicine_Click);
            // 
            // btnAddMedicine
            // 
            this.btnAddMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnAddMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddMedicine.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMedicine.ForeColor = System.Drawing.Color.White;
            this.btnAddMedicine.Location = new System.Drawing.Point(-12, 291);
            this.btnAddMedicine.Name = "btnAddMedicine";
            this.btnAddMedicine.Size = new System.Drawing.Size(298, 51);
            this.btnAddMedicine.TabIndex = 5;
            this.btnAddMedicine.Tag = "addUser";
            this.btnAddMedicine.Text = "Add Medicine";
            this.btnAddMedicine.UseVisualStyleBackColor = false;
            this.btnAddMedicine.Click += new System.EventHandler(this.btnAddMedicine_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDashboard.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(-12, 224);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(298, 51);
            this.btnDashboard.TabIndex = 6;
            this.btnDashboard.Tag = "dashboard";
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(57, 181);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "Pharmacist";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.ucSellMedicine);
            this.panel2.Controls.Add(this.ucMedicineValidityCheck);
            this.panel2.Controls.Add(this.ucModifyMedicine);
            this.panel2.Controls.Add(this.ucViewMedicine);
            this.panel2.Controls.Add(this.ucAddMedicine);
            this.panel2.Controls.Add(this.ucDashboard);
            this.panel2.Location = new System.Drawing.Point(275, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1088, 727);
            this.panel2.TabIndex = 1;
            // 
            // ucMedicineValidityCheck
            // 
            this.ucMedicineValidityCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.ucMedicineValidityCheck.Location = new System.Drawing.Point(0, 0);
            this.ucMedicineValidityCheck.Name = "ucMedicineValidityCheck";
            this.ucMedicineValidityCheck.Size = new System.Drawing.Size(1104, 770);
            this.ucMedicineValidityCheck.TabIndex = 4;
            // 
            // ucModifyMedicine
            // 
            this.ucModifyMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.ucModifyMedicine.Location = new System.Drawing.Point(0, 0);
            this.ucModifyMedicine.Name = "ucModifyMedicine";
            this.ucModifyMedicine.Size = new System.Drawing.Size(1104, 770);
            this.ucModifyMedicine.TabIndex = 3;
            // 
            // ucViewMedicine
            // 
            this.ucViewMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.ucViewMedicine.Location = new System.Drawing.Point(0, 0);
            this.ucViewMedicine.Name = "ucViewMedicine";
            this.ucViewMedicine.Size = new System.Drawing.Size(1104, 770);
            this.ucViewMedicine.TabIndex = 2;
            // 
            // ucAddMedicine
            // 
            this.ucAddMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.ucAddMedicine.Location = new System.Drawing.Point(0, 0);
            this.ucAddMedicine.Name = "ucAddMedicine";
            this.ucAddMedicine.Size = new System.Drawing.Size(1104, 770);
            this.ucAddMedicine.TabIndex = 1;
            this.ucAddMedicine.Load += new System.EventHandler(this.ucAddMedicine_Load);
            // 
            // ucDashboard
            // 
            this.ucDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.ucDashboard.Location = new System.Drawing.Point(0, 0);
            this.ucDashboard.Name = "ucDashboard";
            this.ucDashboard.Size = new System.Drawing.Size(1104, 770);
            this.ucDashboard.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Pharmacy_Management_Sysytem.Properties.Resources.output;
            this.pictureBox1.Location = new System.Drawing.Point(-64, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(386, 181);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // ucSellMedicine
            // 
            this.ucSellMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.ucSellMedicine.Location = new System.Drawing.Point(0, 0);
            this.ucSellMedicine.Name = "ucSellMedicine";
            this.ucSellMedicine.Size = new System.Drawing.Size(1104, 770);
            this.ucSellMedicine.TabIndex = 5;
            // 
            // PharmacistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1362, 721);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "PharmacistForm";
            this.Text = "Pharmacist";
            this.Load += new System.EventHandler(this.PharmacistForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Button btnSellMedicine;
        private System.Windows.Forms.Button btnMedicineValidityCheck;
        private System.Windows.Forms.Button btnModifyMedicine;
        private System.Windows.Forms.Button btnViewMedicine;
        private System.Windows.Forms.Button btnAddMedicine;
        private System.Windows.Forms.Button btnDashboard;
        private dashboard ucDashboard;
        private AddMedicine ucAddMedicine;
        private ucViewUser ucViewMedicine;
        private ucModifyMedicine ucModifyMedicine;
        private ucMedicineValidityCheck ucMedicineValidityCheck;
        private ucSellMedicine ucSellMedicine;
    }
}