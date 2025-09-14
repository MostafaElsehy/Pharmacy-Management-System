namespace Pharmacy_Management_Sysytem
{
    partial class ucModifyMedicine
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.txtBoxPricePerUnit = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBoxQuantity = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtbExpirationDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.dtbDateOfManufature = new System.Windows.Forms.DateTimePicker();
            this.txtBoxMedicineNumber = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBoxMedicineName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBoxMedicineID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(375, 52);
            this.label1.TabIndex = 2;
            this.label1.Text = "Modify Medicine";
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(225)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(803, 528);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(131, 42);
            this.btnReset.TabIndex = 32;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.SpringGreen;
            this.btnUpdate.Enabled = false;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(651, 528);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(131, 42);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtBoxPricePerUnit
            // 
            this.txtBoxPricePerUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxPricePerUnit.Enabled = false;
            this.txtBoxPricePerUnit.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxPricePerUnit.Location = new System.Drawing.Point(651, 451);
            this.txtBoxPricePerUnit.Name = "txtBoxPricePerUnit";
            this.txtBoxPricePerUnit.Size = new System.Drawing.Size(267, 40);
            this.txtBoxPricePerUnit.TabIndex = 31;
            this.txtBoxPricePerUnit.TextChanged += new System.EventHandler(this.txtBoxPricePerUnit_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(645, 413);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(180, 35);
            this.label8.TabIndex = 30;
            this.label8.Text = "Price per unit";
            // 
            // txtBoxQuantity
            // 
            this.txtBoxQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxQuantity.Enabled = false;
            this.txtBoxQuantity.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxQuantity.Location = new System.Drawing.Point(651, 324);
            this.txtBoxQuantity.Name = "txtBoxQuantity";
            this.txtBoxQuantity.Size = new System.Drawing.Size(267, 40);
            this.txtBoxQuantity.TabIndex = 29;
            this.txtBoxQuantity.TextChanged += new System.EventHandler(this.txtBoxQuantity_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(645, 286);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 35);
            this.label7.TabIndex = 28;
            this.label7.Text = "Quantity";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(645, 170);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(201, 35);
            this.label6.TabIndex = 27;
            this.label6.Text = "Expiration date";
            // 
            // dtbExpirationDate
            // 
            this.dtbExpirationDate.CalendarFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtbExpirationDate.Enabled = false;
            this.dtbExpirationDate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtbExpirationDate.Location = new System.Drawing.Point(651, 208);
            this.dtbExpirationDate.Name = "dtbExpirationDate";
            this.dtbExpirationDate.Size = new System.Drawing.Size(267, 28);
            this.dtbExpirationDate.TabIndex = 26;
            this.dtbExpirationDate.ValueChanged += new System.EventHandler(this.dtbExpirationDate_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(170, 535);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(262, 35);
            this.label5.TabIndex = 25;
            this.label5.Text = "Date of manufacture";
            // 
            // dtbDateOfManufature
            // 
            this.dtbDateOfManufature.CalendarFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtbDateOfManufature.Enabled = false;
            this.dtbDateOfManufature.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtbDateOfManufature.Location = new System.Drawing.Point(176, 573);
            this.dtbDateOfManufature.Name = "dtbDateOfManufature";
            this.dtbDateOfManufature.Size = new System.Drawing.Size(267, 28);
            this.dtbDateOfManufature.TabIndex = 24;
            this.dtbDateOfManufature.ValueChanged += new System.EventHandler(this.dtbDateOfManufature_ValueChanged);
            // 
            // txtBoxMedicineNumber
            // 
            this.txtBoxMedicineNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxMedicineNumber.Enabled = false;
            this.txtBoxMedicineNumber.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxMedicineNumber.Location = new System.Drawing.Point(176, 451);
            this.txtBoxMedicineNumber.Name = "txtBoxMedicineNumber";
            this.txtBoxMedicineNumber.Size = new System.Drawing.Size(267, 40);
            this.txtBoxMedicineNumber.TabIndex = 23;
            this.txtBoxMedicineNumber.TextChanged += new System.EventHandler(this.txtBoxMedicineNumber_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(170, 413);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(229, 35);
            this.label4.TabIndex = 22;
            this.label4.Text = "Medicine Number";
            // 
            // txtBoxMedicineName
            // 
            this.txtBoxMedicineName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxMedicineName.Enabled = false;
            this.txtBoxMedicineName.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxMedicineName.Location = new System.Drawing.Point(176, 324);
            this.txtBoxMedicineName.Name = "txtBoxMedicineName";
            this.txtBoxMedicineName.Size = new System.Drawing.Size(267, 40);
            this.txtBoxMedicineName.TabIndex = 21;
            this.txtBoxMedicineName.TextChanged += new System.EventHandler(this.txtBoxMedicineName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(170, 286);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(203, 35);
            this.label2.TabIndex = 20;
            this.label2.Text = "Medicine Name";
            // 
            // txtBoxMedicineID
            // 
            this.txtBoxMedicineID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxMedicineID.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxMedicineID.Location = new System.Drawing.Point(176, 208);
            this.txtBoxMedicineID.Name = "txtBoxMedicineID";
            this.txtBoxMedicineID.Size = new System.Drawing.Size(267, 40);
            this.txtBoxMedicineID.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(170, 170);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 35);
            this.label3.TabIndex = 18;
            this.label3.Text = "Medicine ID";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Aquamarine;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(338, 254);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(105, 29);
            this.btnSearch.TabIndex = 33;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // ucModifyMedicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.txtBoxPricePerUnit);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtBoxQuantity);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtbExpirationDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtbDateOfManufature);
            this.Controls.Add(this.txtBoxMedicineNumber);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtBoxMedicineName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBoxMedicineID);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "ucModifyMedicine";
            this.Size = new System.Drawing.Size(1104, 770);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtBoxPricePerUnit;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtBoxQuantity;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtbExpirationDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtbDateOfManufature;
        private System.Windows.Forms.TextBox txtBoxMedicineNumber;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBoxMedicineName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBoxMedicineID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSearch;
    }
}
