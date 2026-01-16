namespace Essence_graphics.Windows
{
    partial class Tables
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
            this.components = new System.ComponentModel.Container();
            this.zg = new ZedGraph.ZedGraphControl();
            this.ListBox = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.plotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DGV = new System.Windows.Forms.DataGridView();
            this.RegionList = new System.Windows.Forms.ListBox();
            this.UseCorey = new System.Windows.Forms.CheckBox();
            this.No = new System.Windows.Forms.TextBox();
            this.Nw = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.NoChange = new System.Windows.Forms.TrackBar();
            this.NwChange = new System.Windows.Forms.TrackBar();
            this.Correlation = new System.Windows.Forms.ToolStripMenuItem();
            this.EwChange = new System.Windows.Forms.TrackBar();
            this.EoChange = new System.Windows.Forms.TrackBar();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Ew = new System.Windows.Forms.TextBox();
            this.Eo = new System.Windows.Forms.TextBox();
            this.TwChange = new System.Windows.Forms.TrackBar();
            this.ToChange = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Tw = new System.Windows.Forms.TextBox();
            this.To = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NoChange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NwChange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EwChange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EoChange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TwChange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToChange)).BeginInit();
            this.SuspendLayout();
            // 
            // zg
            // 
            this.zg.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.zg.Dock = System.Windows.Forms.DockStyle.Right;
            this.zg.Location = new System.Drawing.Point(174, 0);
            this.zg.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.zg.Name = "zg";
            this.zg.ScrollGrace = 0D;
            this.zg.ScrollMaxX = 0D;
            this.zg.ScrollMaxY = 0D;
            this.zg.ScrollMaxY2 = 0D;
            this.zg.ScrollMinX = 0D;
            this.zg.ScrollMinY = 0D;
            this.zg.ScrollMinY2 = 0D;
            this.zg.Size = new System.Drawing.Size(859, 648);
            this.zg.TabIndex = 6;
            this.zg.Load += new System.EventHandler(this.zg_Load);
            // 
            // ListBox
            // 
            this.ListBox.FormattingEnabled = true;
            this.ListBox.ItemHeight = 16;
            this.ListBox.Location = new System.Drawing.Point(0, 28);
            this.ListBox.Name = "ListBox";
            this.ListBox.Size = new System.Drawing.Size(174, 292);
            this.ListBox.TabIndex = 7;
            this.ListBox.SelectedIndexChanged += new System.EventHandler(this.ListBox_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotToolStripMenuItem,
            this.tableToolStripMenuItem,
            this.Correlation});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(174, 28);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // plotToolStripMenuItem
            // 
            this.plotToolStripMenuItem.Name = "plotToolStripMenuItem";
            this.plotToolStripMenuItem.Size = new System.Drawing.Size(47, 24);
            this.plotToolStripMenuItem.Text = "Plot";
            this.plotToolStripMenuItem.Click += new System.EventHandler(this.plotToolStripMenuItem_Click);
            // 
            // tableToolStripMenuItem
            // 
            this.tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            this.tableToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
            this.tableToolStripMenuItem.Text = "Table";
            this.tableToolStripMenuItem.Click += new System.EventHandler(this.tableToolStripMenuItem_Click);
            // 
            // DGV
            // 
            this.DGV.AllowUserToAddRows = false;
            this.DGV.AllowUserToDeleteRows = false;
            this.DGV.BackgroundColor = System.Drawing.SystemColors.Window;
            this.DGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV.Location = new System.Drawing.Point(454, 176);
            this.DGV.Name = "DGV";
            this.DGV.ReadOnly = true;
            this.DGV.RowTemplate.Height = 24;
            this.DGV.ShowEditingIcon = false;
            this.DGV.Size = new System.Drawing.Size(240, 150);
            this.DGV.TabIndex = 9;
            // 
            // RegionList
            // 
            this.RegionList.FormattingEnabled = true;
            this.RegionList.ItemHeight = 16;
            this.RegionList.Location = new System.Drawing.Point(0, 326);
            this.RegionList.Name = "RegionList";
            this.RegionList.Size = new System.Drawing.Size(174, 84);
            this.RegionList.TabIndex = 10;
            this.RegionList.SelectedIndexChanged += new System.EventHandler(this.RegionList_SelectedIndexChanged);
            // 
            // UseCorey
            // 
            this.UseCorey.AutoSize = true;
            this.UseCorey.Location = new System.Drawing.Point(12, 416);
            this.UseCorey.Name = "UseCorey";
            this.UseCorey.Size = new System.Drawing.Size(64, 21);
            this.UseCorey.TabIndex = 11;
            this.UseCorey.Text = "Show";
            this.UseCorey.UseVisualStyleBackColor = true;
            this.UseCorey.Visible = false;
            this.UseCorey.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // No
            // 
            this.No.Location = new System.Drawing.Point(41, 443);
            this.No.Name = "No";
            this.No.Size = new System.Drawing.Size(38, 22);
            this.No.TabIndex = 10;
            this.No.Text = "1";
            this.No.Visible = false;
            this.No.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Nw
            // 
            this.Nw.Location = new System.Drawing.Point(41, 478);
            this.Nw.Name = "Nw";
            this.Nw.Size = new System.Drawing.Size(38, 22);
            this.Nw.TabIndex = 11;
            this.Nw.Text = "1";
            this.Nw.Visible = false;
            this.Nw.TextChanged += new System.EventHandler(this.Nw_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 443);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 17);
            this.label1.TabIndex = 14;
            this.label1.Text = "No";
            this.label1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 478);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 17);
            this.label2.TabIndex = 15;
            this.label2.Text = "Nw";
            this.label2.Visible = false;
            // 
            // NoChange
            // 
            this.NoChange.AutoSize = false;
            this.NoChange.LargeChange = 2;
            this.NoChange.Location = new System.Drawing.Point(85, 443);
            this.NoChange.Maximum = 200;
            this.NoChange.Minimum = 10;
            this.NoChange.Name = "NoChange";
            this.NoChange.Size = new System.Drawing.Size(78, 22);
            this.NoChange.TabIndex = 16;
            this.NoChange.Value = 10;
            this.NoChange.Visible = false;
            this.NoChange.Scroll += new System.EventHandler(this.NoChange_Scroll);
            // 
            // NwChange
            // 
            this.NwChange.AutoSize = false;
            this.NwChange.LargeChange = 2;
            this.NwChange.Location = new System.Drawing.Point(85, 478);
            this.NwChange.Maximum = 200;
            this.NwChange.Minimum = 10;
            this.NwChange.Name = "NwChange";
            this.NwChange.Size = new System.Drawing.Size(78, 22);
            this.NwChange.TabIndex = 17;
            this.NwChange.Value = 10;
            this.NwChange.Visible = false;
            this.NwChange.Scroll += new System.EventHandler(this.NwChange_Scroll);
            // 
            // Correlation
            // 
            this.Correlation.Name = "Correlation";
            this.Correlation.Size = new System.Drawing.Size(59, 24);
            this.Correlation.Text = "Corey";
            this.Correlation.Visible = false;
            this.Correlation.Click += new System.EventHandler(this.Correlation_Click);
            // 
            // EwChange
            // 
            this.EwChange.AutoSize = false;
            this.EwChange.LargeChange = 2;
            this.EwChange.Location = new System.Drawing.Point(85, 548);
            this.EwChange.Maximum = 200;
            this.EwChange.Minimum = 10;
            this.EwChange.Name = "EwChange";
            this.EwChange.Size = new System.Drawing.Size(78, 22);
            this.EwChange.TabIndex = 19;
            this.EwChange.Value = 10;
            this.EwChange.Visible = false;
            this.EwChange.Scroll += new System.EventHandler(this.EwChange_Scroll);
            // 
            // EoChange
            // 
            this.EoChange.AutoSize = false;
            this.EoChange.LargeChange = 2;
            this.EoChange.Location = new System.Drawing.Point(85, 513);
            this.EoChange.Maximum = 200;
            this.EoChange.Minimum = 10;
            this.EoChange.Name = "EoChange";
            this.EoChange.Size = new System.Drawing.Size(78, 22);
            this.EoChange.TabIndex = 18;
            this.EoChange.Value = 10;
            this.EoChange.Visible = false;
            this.EoChange.Scroll += new System.EventHandler(this.EoChange_Scroll);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 548);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 17);
            this.label3.TabIndex = 21;
            this.label3.Text = "Ew";
            this.label3.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 513);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(25, 17);
            this.label4.TabIndex = 20;
            this.label4.Text = "Eo";
            this.label4.Visible = false;
            // 
            // Ew
            // 
            this.Ew.Location = new System.Drawing.Point(41, 548);
            this.Ew.Name = "Ew";
            this.Ew.Size = new System.Drawing.Size(38, 22);
            this.Ew.TabIndex = 13;
            this.Ew.Text = "1";
            this.Ew.Visible = false;
            this.Ew.TextChanged += new System.EventHandler(this.Ew_TextChanged);
            // 
            // Eo
            // 
            this.Eo.Location = new System.Drawing.Point(41, 513);
            this.Eo.Name = "Eo";
            this.Eo.Size = new System.Drawing.Size(38, 22);
            this.Eo.TabIndex = 12;
            this.Eo.Text = "1";
            this.Eo.Visible = false;
            this.Eo.TextChanged += new System.EventHandler(this.Eo_TextChanged);
            // 
            // TwChange
            // 
            this.TwChange.AutoSize = false;
            this.TwChange.LargeChange = 2;
            this.TwChange.Location = new System.Drawing.Point(85, 618);
            this.TwChange.Maximum = 200;
            this.TwChange.Minimum = 10;
            this.TwChange.Name = "TwChange";
            this.TwChange.Size = new System.Drawing.Size(78, 22);
            this.TwChange.TabIndex = 21;
            this.TwChange.Value = 10;
            this.TwChange.Visible = false;
            this.TwChange.Scroll += new System.EventHandler(this.TwChange_Scroll);
            // 
            // ToChange
            // 
            this.ToChange.AutoSize = false;
            this.ToChange.LargeChange = 2;
            this.ToChange.Location = new System.Drawing.Point(85, 583);
            this.ToChange.Maximum = 200;
            this.ToChange.Minimum = 10;
            this.ToChange.Name = "ToChange";
            this.ToChange.Size = new System.Drawing.Size(78, 22);
            this.ToChange.TabIndex = 20;
            this.ToChange.Value = 10;
            this.ToChange.Visible = false;
            this.ToChange.Scroll += new System.EventHandler(this.ToChange_Scroll);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 618);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 17);
            this.label5.TabIndex = 27;
            this.label5.Text = "Tw";
            this.label5.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 583);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(25, 17);
            this.label6.TabIndex = 26;
            this.label6.Text = "To";
            this.label6.Visible = false;
            // 
            // Tw
            // 
            this.Tw.Location = new System.Drawing.Point(41, 618);
            this.Tw.Name = "Tw";
            this.Tw.Size = new System.Drawing.Size(38, 22);
            this.Tw.TabIndex = 15;
            this.Tw.Text = "1";
            this.Tw.Visible = false;
            this.Tw.TextChanged += new System.EventHandler(this.Tw_TextChanged);
            // 
            // To
            // 
            this.To.Location = new System.Drawing.Point(41, 583);
            this.To.Name = "To";
            this.To.Size = new System.Drawing.Size(38, 22);
            this.To.TabIndex = 14;
            this.To.Text = "1";
            this.To.Visible = false;
            this.To.TextChanged += new System.EventHandler(this.To_TextChanged);
            // 
            // Tables
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 648);
            this.Controls.Add(this.TwChange);
            this.Controls.Add(this.ToChange);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Tw);
            this.Controls.Add(this.To);
            this.Controls.Add(this.EwChange);
            this.Controls.Add(this.EoChange);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Ew);
            this.Controls.Add(this.Eo);
            this.Controls.Add(this.NwChange);
            this.Controls.Add(this.NoChange);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Nw);
            this.Controls.Add(this.No);
            this.Controls.Add(this.UseCorey);
            this.Controls.Add(this.RegionList);
            this.Controls.Add(this.ListBox);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.DGV);
            this.Controls.Add(this.zg);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Tables";
            this.Text = "RPP & PVT";
            this.Load += new System.EventHandler(this.Tables_Load);
            this.Resize += new System.EventHandler(this.Tables_Resize);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NoChange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NwChange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EwChange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EoChange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TwChange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToChange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public ZedGraph.ZedGraphControl zg;
        public System.Windows.Forms.ListBox ListBox;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem plotToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tableToolStripMenuItem;
        private System.Windows.Forms.DataGridView DGV;
        public System.Windows.Forms.ListBox RegionList;
        private System.Windows.Forms.CheckBox UseCorey;
        private System.Windows.Forms.TextBox No;
        private System.Windows.Forms.TextBox Nw;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TrackBar NoChange;
        public System.Windows.Forms.TrackBar NwChange;
        private System.Windows.Forms.ToolStripMenuItem Correlation;
        public System.Windows.Forms.TrackBar EwChange;
        public System.Windows.Forms.TrackBar EoChange;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Ew;
        private System.Windows.Forms.TextBox Eo;
        public System.Windows.Forms.TrackBar TwChange;
        public System.Windows.Forms.TrackBar ToChange;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox Tw;
        private System.Windows.Forms.TextBox To;
    }
}