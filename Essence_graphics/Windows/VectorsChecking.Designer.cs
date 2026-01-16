namespace Essence_graphics.Windows
{
    partial class VectorsChecking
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
            this.Vec = new System.Windows.Forms.RadioButton();
            this.Sec = new System.Windows.Forms.RadioButton();
            this.OK = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Vec
            // 
            this.Vec.AutoSize = true;
            this.Vec.Location = new System.Drawing.Point(12, 12);
            this.Vec.Name = "Vec";
            this.Vec.Size = new System.Drawing.Size(93, 21);
            this.Vec.TabIndex = 0;
            this.Vec.TabStop = true;
            this.Vec.Text = "Full model";
            this.Vec.UseVisualStyleBackColor = true;
            this.Vec.CheckedChanged += new System.EventHandler(this.Vec_CheckedChanged);
            // 
            // Sec
            // 
            this.Sec.AutoSize = true;
            this.Sec.Location = new System.Drawing.Point(158, 12);
            this.Sec.Name = "Sec";
            this.Sec.Size = new System.Drawing.Size(70, 21);
            this.Sec.TabIndex = 1;
            this.Sec.TabStop = true;
            this.Sec.Text = "Sector";
            this.Sec.UseVisualStyleBackColor = true;
            this.Sec.CheckedChanged += new System.EventHandler(this.Sec_CheckedChanged);
            // 
            // OK
            // 
            this.OK.Location = new System.Drawing.Point(33, 53);
            this.OK.Name = "OK";
            this.OK.Size = new System.Drawing.Size(72, 25);
            this.OK.TabIndex = 2;
            this.OK.Text = "OK";
            this.OK.UseVisualStyleBackColor = true;
            this.OK.Click += new System.EventHandler(this.OK_Click);
            // 
            // Cancel
            // 
            this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancel.Location = new System.Drawing.Point(156, 53);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(72, 25);
            this.Cancel.TabIndex = 3;
            this.Cancel.Text = "CANCEL";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // VectorsChecking
            // 
            this.AcceptButton = this.OK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Cancel;
            this.ClientSize = new System.Drawing.Size(280, 90);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.OK);
            this.Controls.Add(this.Sec);
            this.Controls.Add(this.Vec);
            this.Name = "VectorsChecking";
            this.Text = "VectorsChecking";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button OK;
        private System.Windows.Forms.Button Cancel;
        public System.Windows.Forms.RadioButton Vec;
        public System.Windows.Forms.RadioButton Sec;
    }
}