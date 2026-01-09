namespace LectorChequesTest
{
    partial class Form1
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
            this.btName = new System.Windows.Forms.Button();
            this.btCancelScan = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btName
            // 
            this.btName.Location = new System.Drawing.Point(337, 185);
            this.btName.Name = "btName";
            this.btName.Size = new System.Drawing.Size(125, 65);
            this.btName.TabIndex = 0;
            this.btName.Text = "scan";
            this.btName.UseVisualStyleBackColor = true;
            this.btName.Click += new System.EventHandler(this.btName_Click);
            // 
            // btCancelScan
            // 
            this.btCancelScan.Location = new System.Drawing.Point(481, 185);
            this.btCancelScan.Name = "btCancelScan";
            this.btCancelScan.Size = new System.Drawing.Size(125, 65);
            this.btCancelScan.TabIndex = 1;
            this.btCancelScan.Text = "Cancel Scan";
            this.btCancelScan.UseVisualStyleBackColor = true;
            this.btCancelScan.Click += new System.EventHandler(this.btCancelScan_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(35, 25);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(571, 127);
            this.textBox1.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(618, 262);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btCancelScan);
            this.Controls.Add(this.btName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btName;
        private System.Windows.Forms.Button btCancelScan;
        private System.Windows.Forms.TextBox textBox1;
    }
}

