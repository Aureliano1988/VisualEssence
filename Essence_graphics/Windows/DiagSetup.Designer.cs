namespace Essence_graphics.Windows
{
    partial class DiagSetup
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
            this.Rad = new System.Windows.Forms.Label();
            this.OK = new System.Windows.Forms.Button();
            this.RadVal = new System.Windows.Forms.TextBox();
            this.TranspVal = new System.Windows.Forms.TextBox();
            this.transp = new System.Windows.Forms.Label();
            this.Cancel = new System.Windows.Forms.Button();
            this.Type = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.InjMult = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Rad
            // 
            this.Rad.AutoSize = true;
            this.Rad.Location = new System.Drawing.Point(2, 3);
            this.Rad.Name = "Rad";
            this.Rad.Size = new System.Drawing.Size(100, 17);
            this.Rad.TabIndex = 0;
            this.Rad.Text = "Common scale";
            // 
            // OK
            // 
            this.OK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OK.Location = new System.Drawing.Point(22, 141);
            this.OK.Name = "OK";
            this.OK.Size = new System.Drawing.Size(75, 23);
            this.OK.TabIndex = 1;
            this.OK.Text = "OK";
            this.OK.UseVisualStyleBackColor = true;
            this.OK.Click += new System.EventHandler(this.OK_Click);
            // 
            // RadVal
            // 
            this.RadVal.Location = new System.Drawing.Point(120, 3);
            this.RadVal.Name = "RadVal";
            this.RadVal.Size = new System.Drawing.Size(100, 22);
            this.RadVal.TabIndex = 2;
            this.RadVal.Text = "1";
            // 
            // TranspVal
            // 
            this.TranspVal.Location = new System.Drawing.Point(120, 65);
            this.TranspVal.Name = "TranspVal";
            this.TranspVal.Size = new System.Drawing.Size(100, 22);
            this.TranspVal.TabIndex = 4;
            this.TranspVal.Text = "0.4";
            // 
            // transp
            // 
            this.transp.AutoSize = true;
            this.transp.Location = new System.Drawing.Point(2, 65);
            this.transp.Name = "transp";
            this.transp.Size = new System.Drawing.Size(96, 17);
            this.transp.TabIndex = 3;
            this.transp.Text = "Transparency";
            // 
            // Cancel
            // 
            this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancel.Location = new System.Drawing.Point(120, 141);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(75, 23);
            this.Cancel.TabIndex = 5;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // Type
            // 
            this.Type.FormattingEnabled = true;
            this.Type.Items.AddRange(new object[] {
            "Calulated",
            "History"});
            this.Type.Location = new System.Drawing.Point(120, 96);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(100, 24);
            this.Type.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "Type";
            // 
            // InjMult
            // 
            this.InjMult.Location = new System.Drawing.Point(120, 34);
            this.InjMult.Name = "InjMult";
            this.InjMult.Size = new System.Drawing.Size(100, 22);
            this.InjMult.TabIndex = 9;
            this.InjMult.Text = "1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "Injection scale";
            // 
            // DiagSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(232, 176);
            this.Controls.Add(this.InjMult);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.TranspVal);
            this.Controls.Add(this.transp);
            this.Controls.Add(this.RadVal);
            this.Controls.Add(this.OK);
            this.Controls.Add(this.Rad);
            this.Name = "DiagSetup";
            this.Text = "DiagSetup";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Rad;
        private System.Windows.Forms.Button OK;
        private System.Windows.Forms.Label transp;
        private System.Windows.Forms.Button Cancel;
        public System.Windows.Forms.TextBox RadVal;
        public System.Windows.Forms.TextBox TranspVal;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.ComboBox Type;
        public System.Windows.Forms.TextBox InjMult;
        private System.Windows.Forms.Label label2;
    }
}