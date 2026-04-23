namespace Blood_Bank_Sys
{
    partial class DonorsForm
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
            this.btnBackDNR = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.comboBoxBloodType = new System.Windows.Forms.ComboBox();
            this.comboBoxGender = new System.Windows.Forms.ComboBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.dataGridVieDonors = new System.Windows.Forms.DataGridView();
            this.btnAddDonors = new System.Windows.Forms.Button();
            this.btnUpdateDonors = new System.Windows.Forms.Button();
            this.btnDeletDonors = new System.Windows.Forms.Button();
            this.id = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridVieDonors)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBackDNR
            // 
            this.btnBackDNR.Location = new System.Drawing.Point(1129, 419);
            this.btnBackDNR.Name = "btnBackDNR";
            this.btnBackDNR.Size = new System.Drawing.Size(75, 23);
            this.btnBackDNR.TabIndex = 0;
            this.btnBackDNR.Text = "Back";
            this.btnBackDNR.UseVisualStyleBackColor = true;
            this.btnBackDNR.Click += new System.EventHandler(this.btnBackDNR_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(106, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Full Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(269, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Phone Number";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(443, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Blood Group";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(611, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Gender";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(81, 99);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(100, 20);
            this.txtFullName.TabIndex = 7;
            // 
            // comboBoxBloodType
            // 
            this.comboBoxBloodType.FormattingEnabled = true;
            this.comboBoxBloodType.Location = new System.Drawing.Point(426, 98);
            this.comboBoxBloodType.Name = "comboBoxBloodType";
            this.comboBoxBloodType.Size = new System.Drawing.Size(82, 21);
            this.comboBoxBloodType.TabIndex = 10;
            // 
            // comboBoxGender
            // 
            this.comboBoxGender.FormattingEnabled = true;
            this.comboBoxGender.Location = new System.Drawing.Point(588, 98);
            this.comboBoxGender.Name = "comboBoxGender";
            this.comboBoxGender.Size = new System.Drawing.Size(88, 21);
            this.comboBoxGender.TabIndex = 11;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(244, 98);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(115, 20);
            this.txtPhone.TabIndex = 12;
            // 
            // dataGridVieDonors
            // 
            this.dataGridVieDonors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridVieDonors.Location = new System.Drawing.Point(30, 190);
            this.dataGridVieDonors.Name = "dataGridVieDonors";
            this.dataGridVieDonors.Size = new System.Drawing.Size(731, 272);
            this.dataGridVieDonors.TabIndex = 13;
            this.dataGridVieDonors.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridVieDonors_CellClick);
            this.dataGridVieDonors.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridVieDonors_CellContentClick);
            // 
            // btnAddDonors
            // 
            this.btnAddDonors.Location = new System.Drawing.Point(906, 173);
            this.btnAddDonors.Name = "btnAddDonors";
            this.btnAddDonors.Size = new System.Drawing.Size(75, 23);
            this.btnAddDonors.TabIndex = 14;
            this.btnAddDonors.Text = "Add";
            this.btnAddDonors.UseVisualStyleBackColor = true;
            this.btnAddDonors.Click += new System.EventHandler(this.btnAddDonors_Click);
            // 
            // btnUpdateDonors
            // 
            this.btnUpdateDonors.Location = new System.Drawing.Point(906, 222);
            this.btnUpdateDonors.Name = "btnUpdateDonors";
            this.btnUpdateDonors.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateDonors.TabIndex = 15;
            this.btnUpdateDonors.Text = "Update";
            this.btnUpdateDonors.UseVisualStyleBackColor = true;
            this.btnUpdateDonors.Click += new System.EventHandler(this.btnUpdateDonors_Click);
            // 
            // btnDeletDonors
            // 
            this.btnDeletDonors.Location = new System.Drawing.Point(906, 285);
            this.btnDeletDonors.Name = "btnDeletDonors";
            this.btnDeletDonors.Size = new System.Drawing.Size(75, 23);
            this.btnDeletDonors.TabIndex = 16;
            this.btnDeletDonors.Text = "Delete";
            this.btnDeletDonors.UseVisualStyleBackColor = true;
            this.btnDeletDonors.Click += new System.EventHandler(this.btnDeletDonors_Click);
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(742, 98);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(100, 20);
            this.id.TabIndex = 17;
            // 
            // DonorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 483);
            this.Controls.Add(this.id);
            this.Controls.Add(this.btnDeletDonors);
            this.Controls.Add(this.btnUpdateDonors);
            this.Controls.Add(this.btnAddDonors);
            this.Controls.Add(this.dataGridVieDonors);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.comboBoxGender);
            this.Controls.Add(this.comboBoxBloodType);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBackDNR);
            this.Name = "DonorsForm";
            this.Text = "DonorsForm";
            this.Load += new System.EventHandler(this.DonorsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridVieDonors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBackDNR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.ComboBox comboBoxBloodType;
        private System.Windows.Forms.ComboBox comboBoxGender;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.DataGridView dataGridVieDonors;
        private System.Windows.Forms.Button btnAddDonors;
        private System.Windows.Forms.Button btnUpdateDonors;
        private System.Windows.Forms.Button btnDeletDonors;
        private System.Windows.Forms.TextBox id;
    }
}