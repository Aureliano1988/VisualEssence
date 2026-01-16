namespace Essence_graphics.Windows
{
    partial class Cutoff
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
            this.MaxLbl = new System.Windows.Forms.Label();
            this.MinLbl = new System.Windows.Forms.Label();
            this.MaxVal = new System.Windows.Forms.TextBox();
            this.MinVal = new System.Windows.Forms.TextBox();
            this.OkBtn = new System.Windows.Forms.Button();
            this.Cube = new System.Windows.Forms.RadioButton();
            this.Map = new System.Windows.Forms.RadioButton();
            this.Reset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MaxLbl
            // 
            this.MaxLbl.AutoSize = true;
            this.MaxLbl.Location = new System.Drawing.Point(12, 16);
            this.MaxLbl.Name = "MaxLbl";
            this.MaxLbl.Size = new System.Drawing.Size(37, 17);
            this.MaxLbl.TabIndex = 0;
            this.MaxLbl.Text = "MAX";
            // 
            // MinLbl
            // 
            this.MinLbl.AutoSize = true;
            this.MinLbl.Location = new System.Drawing.Point(12, 51);
            this.MinLbl.Name = "MinLbl";
            this.MinLbl.Size = new System.Drawing.Size(32, 17);
            this.MinLbl.TabIndex = 1;
            this.MinLbl.Text = "MIN";
            // 
            // MaxVal
            // 
            this.MaxVal.Location = new System.Drawing.Point(55, 16);
            this.MaxVal.Name = "MaxVal";
            this.MaxVal.Size = new System.Drawing.Size(124, 22);
            this.MaxVal.TabIndex = 2;
            // 
            // MinVal
            // 
            this.MinVal.Location = new System.Drawing.Point(55, 48);
            this.MinVal.Name = "MinVal";
            this.MinVal.Size = new System.Drawing.Size(124, 22);
            this.MinVal.TabIndex = 3;
            // 
            // OkBtn
            // 
            this.OkBtn.Location = new System.Drawing.Point(15, 103);
            this.OkBtn.Name = "OkBtn";
            this.OkBtn.Size = new System.Drawing.Size(96, 23);
            this.OkBtn.TabIndex = 4;
            this.OkBtn.Text = "OK";
            this.OkBtn.UseVisualStyleBackColor = true;
            this.OkBtn.Click += new System.EventHandler(this.OkBtn_Click);
            // 
            // Cube
            // 
            this.Cube.AutoSize = true;
            this.Cube.Location = new System.Drawing.Point(117, 76);
            this.Cube.Name = "Cube";
            this.Cube.Size = new System.Drawing.Size(62, 21);
            this.Cube.TabIndex = 5;
            this.Cube.TabStop = true;
            this.Cube.Text = "Cube";
            this.Cube.UseVisualStyleBackColor = true;
            this.Cube.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // Map
            // 
            this.Map.AutoSize = true;
            this.Map.Location = new System.Drawing.Point(55, 76);
            this.Map.Name = "Map";
            this.Map.Size = new System.Drawing.Size(56, 21);
            this.Map.TabIndex = 6;
            this.Map.TabStop = true;
            this.Map.Text = "Map";
            this.Map.UseVisualStyleBackColor = true;
            this.Map.CheckedChanged += new System.EventHandler(this.Map_CheckedChanged);
            // 
            // Reset
            // 
            this.Reset.Location = new System.Drawing.Point(115, 103);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(96, 23);
            this.Reset.TabIndex = 7;
            this.Reset.Text = "Reset";
            this.Reset.UseVisualStyleBackColor = true;
            this.Reset.Click += new System.EventHandler(this.Reset_Click);
            // 
            // Cutoff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(223, 138);
            this.Controls.Add(this.Reset);
            this.Controls.Add(this.Map);
            this.Controls.Add(this.Cube);
            this.Controls.Add(this.OkBtn);
            this.Controls.Add(this.MinVal);
            this.Controls.Add(this.MaxVal);
            this.Controls.Add(this.MinLbl);
            this.Controls.Add(this.MaxLbl);
            this.Location = new System.Drawing.Point(150, 150);
            this.Name = "Cutoff";
            this.Text = "Cutoff";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Cutoff_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label MaxLbl;
        private System.Windows.Forms.Label MinLbl;
        private System.Windows.Forms.TextBox MaxVal;
        private System.Windows.Forms.TextBox MinVal;
        private System.Windows.Forms.Button OkBtn;
        private System.Windows.Forms.RadioButton Cube;
        private System.Windows.Forms.RadioButton Map;
        private System.Windows.Forms.Button Reset;
    }
}