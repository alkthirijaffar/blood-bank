namespace Blood_Bank_Sys
{
    partial class DnationsForm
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
            this.btnBackDONT = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBackDONT
            // 
            this.btnBackDONT.Location = new System.Drawing.Point(701, 71);
            this.btnBackDONT.Name = "btnBackDONT";
            this.btnBackDONT.Size = new System.Drawing.Size(75, 23);
            this.btnBackDONT.TabIndex = 0;
            this.btnBackDONT.Text = "Back";
            this.btnBackDONT.UseVisualStyleBackColor = true;
            this.btnBackDONT.Click += new System.EventHandler(this.btnBackDONT_Click);
            // 
            // DnationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBackDONT);
            this.Name = "DnationsForm";
            this.Text = "DnationsForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBackDONT;
    }
}