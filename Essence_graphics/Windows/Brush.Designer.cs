namespace Essence_graphics.Windows
{
    partial class Brush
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Brush));
            this.OkBth = new System.Windows.Forms.Button();
            this.CnclBtn = new System.Windows.Forms.Button();
            this.CircleSize = new System.Windows.Forms.TrackBar();
            this.I0 = new System.Windows.Forms.TextBox();
            this.J0 = new System.Windows.Forms.TextBox();
            this.K0 = new System.Windows.Forms.TextBox();
            this.Pick = new System.Windows.Forms.Button();
            this.ChangeType = new System.Windows.Forms.CheckBox();
            this.IsCurrent = new System.Windows.Forms.CheckBox();
            this.Apply = new System.Windows.Forms.Button();
            this.Cell = new System.Windows.Forms.RadioButton();
            this.Val = new System.Windows.Forms.RadioButton();
            this.Undo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.CircleSize)).BeginInit();
            this.SuspendLayout();
            // 
            // OkBth
            // 
            this.OkBth.Location = new System.Drawing.Point(12, 106);
            this.OkBth.Name = "OkBth";
            this.OkBth.Size = new System.Drawing.Size(71, 36);
            this.OkBth.TabIndex = 0;
            this.OkBth.Text = "OK";
            this.OkBth.UseVisualStyleBackColor = true;
            this.OkBth.Click += new System.EventHandler(this.OkBth_Click);
            // 
            // CnclBtn
            // 
            this.CnclBtn.Location = new System.Drawing.Point(196, 106);
            this.CnclBtn.Name = "CnclBtn";
            this.CnclBtn.Size = new System.Drawing.Size(71, 36);
            this.CnclBtn.TabIndex = 1;
            this.CnclBtn.Text = "CANCEL";
            this.CnclBtn.UseVisualStyleBackColor = true;
            this.CnclBtn.Click += new System.EventHandler(this.CnclBtn_Click);
            // 
            // CircleSize
            // 
            this.CircleSize.LargeChange = 2;
            this.CircleSize.Location = new System.Drawing.Point(50, 12);
            this.CircleSize.Maximum = 25;
            this.CircleSize.Minimum = 1;
            this.CircleSize.Name = "CircleSize";
            this.CircleSize.Size = new System.Drawing.Size(141, 56);
            this.CircleSize.TabIndex = 2;
            this.CircleSize.Value = 1;
            // 
            // I0
            // 
            this.I0.Enabled = false;
            this.I0.Location = new System.Drawing.Point(6, 57);
            this.I0.Name = "I0";
            this.I0.Size = new System.Drawing.Size(35, 22);
            this.I0.TabIndex = 3;
            // 
            // J0
            // 
            this.J0.Enabled = false;
            this.J0.Location = new System.Drawing.Point(50, 57);
            this.J0.Name = "J0";
            this.J0.Size = new System.Drawing.Size(35, 22);
            this.J0.TabIndex = 4;
            // 
            // K0
            // 
            this.K0.Enabled = false;
            this.K0.Location = new System.Drawing.Point(94, 57);
            this.K0.Name = "K0";
            this.K0.Size = new System.Drawing.Size(35, 22);
            this.K0.TabIndex = 5;
            // 
            // Pick
            // 
            this.Pick.Location = new System.Drawing.Point(138, 57);
            this.Pick.Name = "Pick";
            this.Pick.Size = new System.Drawing.Size(50, 22);
            this.Pick.TabIndex = 6;
            this.Pick.Text = "PICK";
            this.Pick.UseVisualStyleBackColor = true;
            this.Pick.Click += new System.EventHandler(this.Pick_Click);
            // 
            // ChangeType
            // 
            this.ChangeType.AutoSize = true;
            this.ChangeType.Location = new System.Drawing.Point(197, 57);
            this.ChangeType.Name = "ChangeType";
            this.ChangeType.Size = new System.Drawing.Size(78, 21);
            this.ChangeType.TabIndex = 7;
            this.ChangeType.Text = "Inactive";
            this.ChangeType.UseVisualStyleBackColor = true;
            this.ChangeType.Click += new System.EventHandler(this.ChangeType_Click);
            // 
            // IsCurrent
            // 
            this.IsCurrent.AutoSize = true;
            this.IsCurrent.Checked = true;
            this.IsCurrent.CheckState = System.Windows.Forms.CheckState.Checked;
            this.IsCurrent.Location = new System.Drawing.Point(197, 12);
            this.IsCurrent.Name = "IsCurrent";
            this.IsCurrent.Size = new System.Drawing.Size(77, 21);
            this.IsCurrent.TabIndex = 8;
            this.IsCurrent.Text = "Current";
            this.IsCurrent.UseVisualStyleBackColor = true;
            this.IsCurrent.Click += new System.EventHandler(this.IsCurrent_Click);
            // 
            // Apply
            // 
            this.Apply.Location = new System.Drawing.Point(104, 106);
            this.Apply.Name = "Apply";
            this.Apply.Size = new System.Drawing.Size(71, 36);
            this.Apply.TabIndex = 9;
            this.Apply.Text = "APPLY";
            this.Apply.UseVisualStyleBackColor = true;
            this.Apply.Click += new System.EventHandler(this.Apply_Click);
            // 
            // Cell
            // 
            this.Cell.AutoSize = true;
            this.Cell.Location = new System.Drawing.Point(12, 85);
            this.Cell.Name = "Cell";
            this.Cell.Size = new System.Drawing.Size(52, 21);
            this.Cell.TabIndex = 12;
            this.Cell.TabStop = true;
            this.Cell.Text = "Cell";
            this.Cell.UseVisualStyleBackColor = true;
            this.Cell.CheckedChanged += new System.EventHandler(this.Cell_CheckedChanged);
            this.Cell.Click += new System.EventHandler(this.Cell_Click);
            // 
            // Val
            // 
            this.Val.AutoSize = true;
            this.Val.Location = new System.Drawing.Point(94, 85);
            this.Val.Name = "Val";
            this.Val.Size = new System.Drawing.Size(65, 21);
            this.Val.TabIndex = 13;
            this.Val.TabStop = true;
            this.Val.Text = "Value";
            this.Val.UseVisualStyleBackColor = true;
            this.Val.CheckedChanged += new System.EventHandler(this.Val_CheckedChanged);
            this.Val.Click += new System.EventHandler(this.Val_Click);
            // 
            // Undo
            // 
            this.Undo.Image = ((System.Drawing.Image)(resources.GetObject("Undo.Image")));
            this.Undo.Location = new System.Drawing.Point(6, 10);
            this.Undo.Name = "Undo";
            this.Undo.Size = new System.Drawing.Size(41, 41);
            this.Undo.TabIndex = 14;
            this.Undo.UseVisualStyleBackColor = true;
            this.Undo.Click += new System.EventHandler(this.Undo_Click);
            // 
            // Brush
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(282, 147);
            this.Controls.Add(this.Undo);
            this.Controls.Add(this.Val);
            this.Controls.Add(this.Cell);
            this.Controls.Add(this.Apply);
            this.Controls.Add(this.IsCurrent);
            this.Controls.Add(this.ChangeType);
            this.Controls.Add(this.Pick);
            this.Controls.Add(this.K0);
            this.Controls.Add(this.J0);
            this.Controls.Add(this.I0);
            this.Controls.Add(this.CircleSize);
            this.Controls.Add(this.CnclBtn);
            this.Controls.Add(this.OkBth);
            this.Name = "Brush";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Brush";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Brush_FormClosing);
            this.Load += new System.EventHandler(this.Brush_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CircleSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button OkBth;
        public System.Windows.Forms.TrackBar CircleSize;
        public System.Windows.Forms.Button CnclBtn;
        private System.Windows.Forms.Button Pick;
        public System.Windows.Forms.TextBox I0;
        public System.Windows.Forms.TextBox J0;
        public System.Windows.Forms.TextBox K0;
        public System.Windows.Forms.CheckBox ChangeType;
        public System.Windows.Forms.CheckBox IsCurrent;
        private System.Windows.Forms.Button Apply;
        private System.Windows.Forms.Button Undo;
        public System.Windows.Forms.RadioButton Cell;
        public System.Windows.Forms.RadioButton Val;
    }
}