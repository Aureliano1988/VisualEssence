namespace Essence_graphics.Windows
{
    partial class GridFilter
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
            this.FilterList = new System.Windows.Forms.ComboBox();
            this.FilterData = new System.Windows.Forms.DataGridView();
            this.Grids = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.IsOut = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Condition = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Use = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.OK = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.Add = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.FilterData)).BeginInit();
            this.SuspendLayout();
            // 
            // FilterList
            // 
            this.FilterList.FormattingEnabled = true;
            this.FilterList.Location = new System.Drawing.Point(12, 12);
            this.FilterList.Name = "FilterList";
            this.FilterList.Size = new System.Drawing.Size(121, 24);
            this.FilterList.TabIndex = 0;
            this.FilterList.SelectedIndexChanged += new System.EventHandler(this.FilterList_SelectedIndexChanged);
            // 
            // FilterData
            // 
            this.FilterData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.FilterData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Grids,
            this.IsOut,
            this.Condition,
            this.Value,
            this.Use});
            this.FilterData.Location = new System.Drawing.Point(139, 12);
            this.FilterData.MultiSelect = false;
            this.FilterData.Name = "FilterData";
            this.FilterData.RowHeadersVisible = false;
            this.FilterData.RowTemplate.Height = 24;
            this.FilterData.Size = new System.Drawing.Size(467, 231);
            this.FilterData.TabIndex = 1;
            this.FilterData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FilterData_CellContentClick);
            this.FilterData.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.FilterData_CellEndEdit);
            // 
            // Grids
            // 
            this.Grids.HeaderText = "Grids";
            this.Grids.Name = "Grids";
            // 
            // IsOut
            // 
            this.IsOut.HeaderText = "OUTPUT";
            this.IsOut.Name = "IsOut";
            // 
            // Condition
            // 
            this.Condition.HeaderText = "CONDITION";
            this.Condition.Name = "Condition";
            this.Condition.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Condition.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Value
            // 
            this.Value.HeaderText = "VALUE";
            this.Value.Name = "Value";
            // 
            // Use
            // 
            this.Use.HeaderText = "USE";
            this.Use.Name = "Use";
            // 
            // OK
            // 
            this.OK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OK.Location = new System.Drawing.Point(12, 65);
            this.OK.Name = "OK";
            this.OK.Size = new System.Drawing.Size(121, 40);
            this.OK.TabIndex = 2;
            this.OK.Text = "OK";
            this.OK.UseVisualStyleBackColor = true;
            this.OK.Click += new System.EventHandler(this.OK_Click);
            // 
            // Cancel
            // 
            this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Cancel.Location = new System.Drawing.Point(12, 203);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(121, 40);
            this.Cancel.TabIndex = 3;
            this.Cancel.Text = "CANCEL";
            this.Cancel.UseVisualStyleBackColor = true;
            // 
            // Add
            // 
            this.Add.Location = new System.Drawing.Point(12, 134);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(121, 40);
            this.Add.TabIndex = 4;
            this.Add.Text = "ADD";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // GridFilter
            // 
            this.AcceptButton = this.OK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.CancelButton = this.Cancel;
            this.ClientSize = new System.Drawing.Size(618, 254);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.OK);
            this.Controls.Add(this.FilterData);
            this.Controls.Add(this.FilterList);
            this.Name = "GridFilter";
            this.Text = "Grid Filter";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.GridFilter_Load);
            this.Resize += new System.EventHandler(this.GridFilter_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.FilterData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button OK;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Button Add;
        public System.Windows.Forms.DataGridView FilterData;
        private System.Windows.Forms.DataGridViewComboBoxColumn Grids;
        private System.Windows.Forms.DataGridViewCheckBoxColumn IsOut;
        private System.Windows.Forms.DataGridViewComboBoxColumn Condition;
        private System.Windows.Forms.DataGridViewTextBoxColumn Value;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Use;
        public System.Windows.Forms.ComboBox FilterList;
    }
}