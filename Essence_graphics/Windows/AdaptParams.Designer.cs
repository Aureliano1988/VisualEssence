namespace Essence_graphics.Windows
{
    partial class AdaptParams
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdaptParams));
            this.msTV = new Essence_graphics.MultiSelectTreeView();
            this.Next = new System.Windows.Forms.Button();
            this.Prev = new System.Windows.Forms.Button();
            this.Accept = new System.Windows.Forms.Button();
            this.Params = new System.Windows.Forms.DataGridView();
            this.Parameters = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Left = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Right = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Checked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.IsInt = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Pos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.OFType = new System.Windows.Forms.ToolStripComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.Params)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // msTV
            // 
            this.msTV.Dock = System.Windows.Forms.DockStyle.Top;
            this.msTV.Location = new System.Drawing.Point(0, 27);
            this.msTV.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.msTV.Name = "msTV";
            this.msTV.SelectedNodes = ((System.Collections.ArrayList)(resources.GetObject("msTV.SelectedNodes")));
            this.msTV.Size = new System.Drawing.Size(379, 344);
            this.msTV.TabIndex = 0;
            // 
            // Next
            // 
            this.Next.Location = new System.Drawing.Point(9, 370);
            this.Next.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(174, 41);
            this.Next.TabIndex = 1;
            this.Next.Text = "NEXT>";
            this.Next.UseVisualStyleBackColor = true;
            this.Next.Click += new System.EventHandler(this.Next_Click);
            // 
            // Prev
            // 
            this.Prev.Location = new System.Drawing.Point(196, 370);
            this.Prev.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Prev.Name = "Prev";
            this.Prev.Size = new System.Drawing.Size(174, 41);
            this.Prev.TabIndex = 2;
            this.Prev.Text = "<PREV";
            this.Prev.UseVisualStyleBackColor = true;
            this.Prev.Click += new System.EventHandler(this.Prev_Click);
            // 
            // Accept
            // 
            this.Accept.Location = new System.Drawing.Point(188, 372);
            this.Accept.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Accept.Name = "Accept";
            this.Accept.Size = new System.Drawing.Size(10, 26);
            this.Accept.TabIndex = 3;
            this.Accept.Text = "button1";
            this.Accept.UseVisualStyleBackColor = true;
            this.Accept.Visible = false;
            // 
            // Params
            // 
            this.Params.AllowUserToAddRows = false;
            this.Params.AllowUserToDeleteRows = false;
            this.Params.AllowUserToResizeRows = false;
            this.Params.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Params.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Parameters,
            this.Value,
            this.Left,
            this.Right,
            this.Checked,
            this.IsInt,
            this.Pos});
            this.Params.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.Params.Location = new System.Drawing.Point(0, 0);
            this.Params.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Params.Name = "Params";
            this.Params.RowHeadersVisible = false;
            this.Params.RowTemplate.Height = 24;
            this.Params.Size = new System.Drawing.Size(379, 344);
            this.Params.TabIndex = 4;
            this.Params.Visible = false;
            this.Params.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Params_CellContentClick);
            // 
            // Parameters
            // 
            this.Parameters.HeaderText = "Parameters";
            this.Parameters.Name = "Parameters";
            this.Parameters.ReadOnly = true;
            this.Parameters.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Value
            // 
            this.Value.HeaderText = "Value";
            this.Value.Name = "Value";
            this.Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Left
            // 
            this.Left.HeaderText = "Left";
            this.Left.Name = "Left";
            this.Left.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Right
            // 
            this.Right.HeaderText = "Right";
            this.Right.Name = "Right";
            this.Right.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Checked
            // 
            this.Checked.HeaderText = "Checked";
            this.Checked.Name = "Checked";
            this.Checked.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // IsInt
            // 
            this.IsInt.HeaderText = "IsInt";
            this.IsInt.Name = "IsInt";
            this.IsInt.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.IsInt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.IsInt.Visible = false;
            // 
            // Pos
            // 
            this.Pos.HeaderText = "Pos";
            this.Pos.Name = "Pos";
            this.Pos.Visible = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OFType});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(379, 27);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // OFType
            // 
            this.OFType.Items.AddRange(new object[] {
            "Absolute",
            "Relative"});
            this.OFType.Name = "OFType";
            this.OFType.Size = new System.Drawing.Size(92, 23);
            this.OFType.SelectedIndexChanged += new System.EventHandler(this.OFType_SelectedIndexChanged);
            // 
            // AdaptParams
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(379, 419);
            this.Controls.Add(this.Accept);
            this.Controls.Add(this.Prev);
            this.Controls.Add(this.Next);
            this.Controls.Add(this.msTV);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Params);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AdaptParams";
            this.Text = "AdaptParams";
            this.Load += new System.EventHandler(this.AdaptParams_Load);
            this.Resize += new System.EventHandler(this.AdaptParams_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.Params)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MultiSelectTreeView msTV;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.Button Prev;
        private System.Windows.Forms.Button Accept;
        public System.Windows.Forms.DataGridView Params;
        private System.Windows.Forms.DataGridViewTextBoxColumn Parameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn Value;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Checked;
        private System.Windows.Forms.DataGridViewCheckBoxColumn IsInt;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pos;
        private new System.Windows.Forms.DataGridViewTextBoxColumn Left;
        private new System.Windows.Forms.DataGridViewTextBoxColumn Right;
        private System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripComboBox OFType;
    }
}