namespace Blood_Bank_Sys
{
    partial class BloodStockForm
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
            this.btnBackSTK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBackSTK
            // 
            this.btnBackSTK.Location = new System.Drawing.Point(698, 54);
            this.btnBackSTK.Name = "btnBackSTK";
            this.btnBackSTK.Size = new System.Drawing.Size(75, 23);
            this.btnBackSTK.TabIndex = 0;
            this.btnBackSTK.Text = "Back";
            this.btnBackSTK.UseVisualStyleBackColor = true;
            this.btnBackSTK.Click += new System.EventHandler(this.btnBackSTK_Click);
            // 
            // BloodStockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBackSTK);
            this.Name = "BloodStockForm";
            this.Text = "BloodStockForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBackSTK;
    }
}