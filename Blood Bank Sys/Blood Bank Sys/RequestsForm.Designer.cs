namespace Blood_Bank_Sys
{
    partial class RequestsForm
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
            this.btnBackRQOS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBackRQOS
            // 
            this.btnBackRQOS.Location = new System.Drawing.Point(720, 52);
            this.btnBackRQOS.Name = "btnBackRQOS";
            this.btnBackRQOS.Size = new System.Drawing.Size(75, 23);
            this.btnBackRQOS.TabIndex = 0;
            this.btnBackRQOS.Text = "Back";
            this.btnBackRQOS.UseVisualStyleBackColor = true;
            this.btnBackRQOS.Click += new System.EventHandler(this.btnBackRQOS_Click);
            // 
            // RequestsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBackRQOS);
            this.Name = "RequestsForm";
            this.Text = "RequestsForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBackRQOS;
    }
}