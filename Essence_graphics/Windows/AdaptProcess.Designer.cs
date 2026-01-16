namespace Essence_graphics.Windows
{
    partial class AdaptProcess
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
            this.Params = new System.Windows.Forms.DataGridView();
            this.Start = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.CurrentLaunch = new System.Windows.Forms.Label();
            this.LeftToFinish = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Params)).BeginInit();
            this.SuspendLayout();
            // 
            // Params
            // 
            this.Params.AllowUserToAddRows = false;
            this.Params.AllowUserToDeleteRows = false;
            this.Params.AllowUserToResizeColumns = false;
            this.Params.AllowUserToResizeRows = false;
            this.Params.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Params.ColumnHeadersVisible = false;
            this.Params.Dock = System.Windows.Forms.DockStyle.Top;
            this.Params.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.Params.Location = new System.Drawing.Point(0, 0);
            this.Params.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Params.Name = "Params";
            this.Params.RowHeadersVisible = false;
            this.Params.RowTemplate.Height = 24;
            this.Params.Size = new System.Drawing.Size(443, 277);
            this.Params.TabIndex = 0;
            this.Params.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Params_CellClick);
            this.Params.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Params_CellContentClick);
            this.Params.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Params_CellValueChanged);
            // 
            // Start
            // 
            this.Start.Location = new System.Drawing.Point(12, 281);
            this.Start.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Start.Name = "Start";
            this.Start.Size = new System.Drawing.Size(121, 60);
            this.Start.TabIndex = 1;
            this.Start.Text = "START";
            this.Start.UseVisualStyleBackColor = true;
            this.Start.Click += new System.EventHandler(this.Start_Click);
            // 
            // Cancel
            // 
            this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancel.Location = new System.Drawing.Point(152, 282);
            this.Cancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(121, 60);
            this.Cancel.TabIndex = 2;
            this.Cancel.Text = "CANCEL";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // CurrentLaunch
            // 
            this.CurrentLaunch.AutoSize = true;
            this.CurrentLaunch.Location = new System.Drawing.Point(389, 289);
            this.CurrentLaunch.Name = "CurrentLaunch";
            this.CurrentLaunch.Size = new System.Drawing.Size(16, 17);
            this.CurrentLaunch.TabIndex = 3;
            this.CurrentLaunch.Text = "0";
            // 
            // LeftToFinish
            // 
            this.LeftToFinish.AutoSize = true;
            this.LeftToFinish.Location = new System.Drawing.Point(389, 325);
            this.LeftToFinish.Name = "LeftToFinish";
            this.LeftToFinish.Size = new System.Drawing.Size(16, 17);
            this.LeftToFinish.TabIndex = 4;
            this.LeftToFinish.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(296, 289);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "Current Run";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(296, 325);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "Left";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // AdaptProcess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Cancel;
            this.ClientSize = new System.Drawing.Size(443, 351);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LeftToFinish);
            this.Controls.Add(this.CurrentLaunch);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.Start);
            this.Controls.Add(this.Params);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AdaptProcess";
            this.Text = "AdaptProcess";
            this.Load += new System.EventHandler(this.AdaptProcess_Load);
            this.Resize += new System.EventHandler(this.AdaptProcess_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.Params)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Start;
        private System.Windows.Forms.Button Cancel;
        public System.Windows.Forms.DataGridView Params;
        public System.Windows.Forms.Label CurrentLaunch;
        public System.Windows.Forms.Label LeftToFinish;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}