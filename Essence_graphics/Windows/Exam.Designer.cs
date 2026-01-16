namespace Essence_graphics.Windows
{
    partial class Exam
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.GridWells = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.ORCP = new ZedGraph.ZedGraphControl();
            this.CMSPlots = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.saveDataToToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyBitmapToClipboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.OTCP = new ZedGraph.ZedGraphControl();
            this.WRCP = new ZedGraph.ZedGraphControl();
            this.WTCP = new ZedGraph.ZedGraphControl();
            this.WCCP = new ZedGraph.ZedGraphControl();
            this.BCP = new ZedGraph.ZedGraphControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.bhpall = new ZedGraph.ZedGraphControl();
            this.oilperiod = new ZedGraph.ZedGraphControl();
            this.wctall = new ZedGraph.ZedGraphControl();
            this.oilall = new ZedGraph.ZedGraphControl();
            this.bhpperiod = new ZedGraph.ZedGraphControl();
            this.wctperiod = new ZedGraph.ZedGraphControl();
            this.WellExam = new System.Windows.Forms.DataGridView();
            this.WellList = new System.Windows.Forms.ComboBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.End = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Start = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.UserCPType = new System.Windows.Forms.ComboBox();
            this.UserCP = new ZedGraph.ZedGraphControl();
            this.Delta = new System.Windows.Forms.TextBox();
            this.YAxisCP = new System.Windows.Forms.ComboBox();
            this.XaxisCP = new System.Windows.Forms.ComboBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetAxesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GridWells)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.CMSPlots.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WellExam)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 24);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(818, 533);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Selected += new System.Windows.Forms.TabControlEventHandler(this.tabControl1_Selected);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.GridWells);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage1.Size = new System.Drawing.Size(810, 507);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Table";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // GridWells
            // 
            this.GridWells.AllowUserToAddRows = false;
            this.GridWells.AllowUserToDeleteRows = false;
            this.GridWells.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.GridWells.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridWells.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GridWells.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.GridWells.Location = new System.Drawing.Point(2, 2);
            this.GridWells.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GridWells.Name = "GridWells";
            this.GridWells.ReadOnly = true;
            this.GridWells.RowTemplate.Height = 24;
            this.GridWells.Size = new System.Drawing.Size(806, 503);
            this.GridWells.TabIndex = 0;
            this.GridWells.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridWells_CellContentClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.ORCP);
            this.tabPage2.Controls.Add(this.OTCP);
            this.tabPage2.Controls.Add(this.WRCP);
            this.tabPage2.Controls.Add(this.WTCP);
            this.tabPage2.Controls.Add(this.WCCP);
            this.tabPage2.Controls.Add(this.BCP);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage2.Size = new System.Drawing.Size(810, 507);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Crossplot";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // ORCP
            // 
            this.ORCP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ORCP.ContextMenuStrip = this.CMSPlots;
            this.ORCP.Location = new System.Drawing.Point(-3, -1);
            this.ORCP.Name = "ORCP";
            this.ORCP.ScrollGrace = 0D;
            this.ORCP.ScrollMaxX = 0D;
            this.ORCP.ScrollMaxY = 0D;
            this.ORCP.ScrollMaxY2 = 0D;
            this.ORCP.ScrollMinX = 0D;
            this.ORCP.ScrollMinY = 0D;
            this.ORCP.ScrollMinY2 = 0D;
            this.ORCP.Size = new System.Drawing.Size(265, 257);
            this.ORCP.TabIndex = 0;
            this.ORCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.ORCP_MouseDownEvent);
            this.ORCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ORCP_MouseDown);
            this.ORCP.Load += new System.EventHandler(this.ORCP_Load);
            this.ORCP.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ORCP_MouseDoubleClick);
            // 
            // CMSPlots
            // 
            this.CMSPlots.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveDataToToolStripMenuItem,
            this.copyBitmapToClipboardToolStripMenuItem,
            this.setupToolStripMenuItem});
            this.CMSPlots.Name = "CMSPlots";
            this.CMSPlots.Size = new System.Drawing.Size(140, 70);
            // 
            // saveDataToToolStripMenuItem
            // 
            this.saveDataToToolStripMenuItem.Name = "saveDataToToolStripMenuItem";
            this.saveDataToToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.saveDataToToolStripMenuItem.Text = "Save data";
            this.saveDataToToolStripMenuItem.Click += new System.EventHandler(this.saveDataToToolStripMenuItem_Click);
            // 
            // copyBitmapToClipboardToolStripMenuItem
            // 
            this.copyBitmapToClipboardToolStripMenuItem.Name = "copyBitmapToClipboardToolStripMenuItem";
            this.copyBitmapToClipboardToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.copyBitmapToClipboardToolStripMenuItem.Text = "Save bitmap";
            this.copyBitmapToClipboardToolStripMenuItem.Click += new System.EventHandler(this.copyBitmapToClipboardToolStripMenuItem_Click);
            // 
            // setupToolStripMenuItem
            // 
            this.setupToolStripMenuItem.Name = "setupToolStripMenuItem";
            this.setupToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.setupToolStripMenuItem.Text = "Setup";
            this.setupToolStripMenuItem.Click += new System.EventHandler(this.setupToolStripMenuItem_Click);
            // 
            // OTCP
            // 
            this.OTCP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.OTCP.ContextMenuStrip = this.CMSPlots;
            this.OTCP.Location = new System.Drawing.Point(-3, 261);
            this.OTCP.Name = "OTCP";
            this.OTCP.ScrollGrace = 0D;
            this.OTCP.ScrollMaxX = 0D;
            this.OTCP.ScrollMaxY = 0D;
            this.OTCP.ScrollMaxY2 = 0D;
            this.OTCP.ScrollMinX = 0D;
            this.OTCP.ScrollMinY = 0D;
            this.OTCP.ScrollMinY2 = 0D;
            this.OTCP.Size = new System.Drawing.Size(265, 253);
            this.OTCP.TabIndex = 1;
            this.OTCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.OTCP_MouseDownEvent);
            this.OTCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OTCP_MouseDown);
            this.OTCP.DoubleClick += new System.EventHandler(this.OTCP_DoubleClick);
            // 
            // WRCP
            // 
            this.WRCP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.WRCP.ContextMenuStrip = this.CMSPlots;
            this.WRCP.Location = new System.Drawing.Point(266, -1);
            this.WRCP.Name = "WRCP";
            this.WRCP.ScrollGrace = 0D;
            this.WRCP.ScrollMaxX = 0D;
            this.WRCP.ScrollMaxY = 0D;
            this.WRCP.ScrollMaxY2 = 0D;
            this.WRCP.ScrollMinX = 0D;
            this.WRCP.ScrollMinY = 0D;
            this.WRCP.ScrollMinY2 = 0D;
            this.WRCP.Size = new System.Drawing.Size(266, 257);
            this.WRCP.TabIndex = 2;
            this.WRCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.WRCP_MouseDownEvent);
            this.WRCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.WRCP_MouseDown);
            this.WRCP.DoubleClick += new System.EventHandler(this.WRCP_DoubleClick);
            // 
            // WTCP
            // 
            this.WTCP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.WTCP.ContextMenuStrip = this.CMSPlots;
            this.WTCP.Location = new System.Drawing.Point(266, 261);
            this.WTCP.Name = "WTCP";
            this.WTCP.ScrollGrace = 0D;
            this.WTCP.ScrollMaxX = 0D;
            this.WTCP.ScrollMaxY = 0D;
            this.WTCP.ScrollMaxY2 = 0D;
            this.WTCP.ScrollMinX = 0D;
            this.WTCP.ScrollMinY = 0D;
            this.WTCP.ScrollMinY2 = 0D;
            this.WTCP.Size = new System.Drawing.Size(266, 253);
            this.WTCP.TabIndex = 3;
            this.WTCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.WTCP_MouseDownEvent);
            this.WTCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.WTCP_MouseDown);
            this.WTCP.DoubleClick += new System.EventHandler(this.WTCP_DoubleClick);
            // 
            // WCCP
            // 
            this.WCCP.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.WCCP.ContextMenuStrip = this.CMSPlots;
            this.WCCP.Location = new System.Drawing.Point(536, -1);
            this.WCCP.Name = "WCCP";
            this.WCCP.ScrollGrace = 0D;
            this.WCCP.ScrollMaxX = 0D;
            this.WCCP.ScrollMaxY = 0D;
            this.WCCP.ScrollMaxY2 = 0D;
            this.WCCP.ScrollMinX = 0D;
            this.WCCP.ScrollMinY = 0D;
            this.WCCP.ScrollMinY2 = 0D;
            this.WCCP.Size = new System.Drawing.Size(277, 257);
            this.WCCP.TabIndex = 4;
            this.WCCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.WCCP_MouseDownEvent);
            this.WCCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.WCCP_MouseDown);
            this.WCCP.DoubleClick += new System.EventHandler(this.WCCP_DoubleClick);
            // 
            // BCP
            // 
            this.BCP.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BCP.ContextMenuStrip = this.CMSPlots;
            this.BCP.Location = new System.Drawing.Point(536, 261);
            this.BCP.Name = "BCP";
            this.BCP.ScrollGrace = 0D;
            this.BCP.ScrollMaxX = 0D;
            this.BCP.ScrollMaxY = 0D;
            this.BCP.ScrollMaxY2 = 0D;
            this.BCP.ScrollMinX = 0D;
            this.BCP.ScrollMinY = 0D;
            this.BCP.ScrollMinY2 = 0D;
            this.BCP.Size = new System.Drawing.Size(280, 253);
            this.BCP.TabIndex = 5;
            this.BCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.BCP_MouseDownEvent);
            this.BCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BCP_MouseDown);
            this.BCP.DoubleClick += new System.EventHandler(this.BCP_DoubleClick);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.bhpall);
            this.tabPage3.Controls.Add(this.wctall);
            this.tabPage3.Controls.Add(this.oilall);
            this.tabPage3.Controls.Add(this.bhpperiod);
            this.tabPage3.Controls.Add(this.wctperiod);
            this.tabPage3.Controls.Add(this.oilperiod);
            this.tabPage3.Controls.Add(this.WellExam);
            this.tabPage3.Controls.Add(this.WellList);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(810, 507);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Wells";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // bhpall
            // 
            this.bhpall.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bhpall.ContextMenuStrip = this.CMSPlots;
            this.bhpall.Location = new System.Drawing.Point(578, 204);
            this.bhpall.Name = "bhpall";
            this.bhpall.ScrollGrace = 0D;
            this.bhpall.ScrollMaxX = 0D;
            this.bhpall.ScrollMaxY = 0D;
            this.bhpall.ScrollMaxY2 = 0D;
            this.bhpall.ScrollMinX = 0D;
            this.bhpall.ScrollMinY = 0D;
            this.bhpall.ScrollMinY2 = 0D;
            this.bhpall.Size = this.oilperiod.Size;
            this.bhpall.TabIndex = 7;
            this.bhpall.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.bhpall_MouseDownEvent);
            this.bhpall.MouseDown += new System.Windows.Forms.MouseEventHandler(this.bhpall_MouseDown);
            this.bhpall.DoubleClick += new System.EventHandler(this.bhpall_DoubleClick);
            // 
            // oilperiod
            // 
            this.oilperiod.ContextMenuStrip = this.CMSPlots;
            this.oilperiod.Location = new System.Drawing.Point(129, 0);
            this.oilperiod.Name = "oilperiod";
            this.oilperiod.ScrollGrace = 0D;
            this.oilperiod.ScrollMaxX = 0D;
            this.oilperiod.ScrollMaxY = 0D;
            this.oilperiod.ScrollMaxY2 = 0D;
            this.oilperiod.ScrollMinX = 0D;
            this.oilperiod.ScrollMinY = 0D;
            this.oilperiod.ScrollMinY2 = 0D;
            this.oilperiod.Size = new System.Drawing.Size(223, 202);
            this.oilperiod.TabIndex = 2;
            this.oilperiod.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.oilperiod_MouseDownEvent);
            this.oilperiod.MouseDown += new System.Windows.Forms.MouseEventHandler(this.oilperiod_MouseDown);
            this.oilperiod.Load += new System.EventHandler(this.oilperiod_Load);
            this.oilperiod.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.oilperiod_MouseDoubleClick);
            // 
            // wctall
            // 
            this.wctall.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.wctall.ContextMenuStrip = this.CMSPlots;
            this.wctall.Location = new System.Drawing.Point(356, 204);
            this.wctall.Name = "wctall";
            this.wctall.ScrollGrace = 0D;
            this.wctall.ScrollMaxX = 0D;
            this.wctall.ScrollMaxY = 0D;
            this.wctall.ScrollMaxY2 = 0D;
            this.wctall.ScrollMinX = 0D;
            this.wctall.ScrollMinY = 0D;
            this.wctall.ScrollMinY2 = 0D;
            this.wctall.Size = this.oilperiod.Size;
            this.wctall.TabIndex = 6;
            this.wctall.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.wctall_MouseDownEvent);
            this.wctall.MouseDown += new System.Windows.Forms.MouseEventHandler(this.wctall_MouseDown);
            this.wctall.DoubleClick += new System.EventHandler(this.wctall_DoubleClick);
            // 
            // oilall
            // 
            this.oilall.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.oilall.ContextMenuStrip = this.CMSPlots;
            this.oilall.Location = new System.Drawing.Point(129, 204);
            this.oilall.Name = "oilall";
            this.oilall.ScrollGrace = 0D;
            this.oilall.ScrollMaxX = 0D;
            this.oilall.ScrollMaxY = 0D;
            this.oilall.ScrollMaxY2 = 0D;
            this.oilall.ScrollMinX = 0D;
            this.oilall.ScrollMinY = 0D;
            this.oilall.ScrollMinY2 = 0D;
            this.oilall.Size = this.oilperiod.Size;
            this.oilall.TabIndex = 5;
            this.oilall.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.oilall_MouseDownEvent);
            this.oilall.MouseDown += new System.Windows.Forms.MouseEventHandler(this.oilall_MouseDown);
            this.oilall.DoubleClick += new System.EventHandler(this.oilall_DoubleClick);
            // 
            // bhpperiod
            // 
            this.bhpperiod.ContextMenuStrip = this.CMSPlots;
            this.bhpperiod.Location = new System.Drawing.Point(578, 0);
            this.bhpperiod.Name = "bhpperiod";
            this.bhpperiod.ScrollGrace = 0D;
            this.bhpperiod.ScrollMaxX = 0D;
            this.bhpperiod.ScrollMaxY = 0D;
            this.bhpperiod.ScrollMaxY2 = 0D;
            this.bhpperiod.ScrollMinX = 0D;
            this.bhpperiod.ScrollMinY = 0D;
            this.bhpperiod.ScrollMinY2 = 0D;
            this.bhpperiod.Size = this.oilperiod.Size;
            this.bhpperiod.TabIndex = 4;
            this.bhpperiod.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.bhpperiod_MouseDownEvent);
            this.bhpperiod.MouseDown += new System.Windows.Forms.MouseEventHandler(this.bhpperiod_MouseDown);
            this.bhpperiod.DoubleClick += new System.EventHandler(this.bhpperiod_DoubleClick);
            // 
            // wctperiod
            // 
            this.wctperiod.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.wctperiod.ContextMenuStrip = this.CMSPlots;
            this.wctperiod.Location = new System.Drawing.Point(356, 0);
            this.wctperiod.Name = "wctperiod";
            this.wctperiod.ScrollGrace = 0D;
            this.wctperiod.ScrollMaxX = 0D;
            this.wctperiod.ScrollMaxY = 0D;
            this.wctperiod.ScrollMaxY2 = 0D;
            this.wctperiod.ScrollMinX = 0D;
            this.wctperiod.ScrollMinY = 0D;
            this.wctperiod.ScrollMinY2 = 0D;
            this.wctperiod.Size = this.oilperiod.Size;
            this.wctperiod.TabIndex = 3;
            this.wctperiod.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.wctperiod_MouseDownEvent);
            this.wctperiod.MouseDown += new System.Windows.Forms.MouseEventHandler(this.wctperiod_MouseDown);
            this.wctperiod.DoubleClick += new System.EventHandler(this.wctperiod_DoubleClick);
            // 
            // WellExam
            // 
            this.WellExam.AllowUserToAddRows = false;
            this.WellExam.AllowUserToDeleteRows = false;
            this.WellExam.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.WellExam.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders;
            this.WellExam.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.WellExam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.WellExam.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.WellExam.Location = new System.Drawing.Point(0, 24);
            this.WellExam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.WellExam.Name = "WellExam";
            this.WellExam.ReadOnly = true;
            this.WellExam.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.WellExam.RowTemplate.Height = 24;
            this.WellExam.Size = new System.Drawing.Size(124, 484);
            this.WellExam.TabIndex = 1;
            // 
            // WellList
            // 
            this.WellList.FormattingEnabled = true;
            this.WellList.Location = new System.Drawing.Point(0, 0);
            this.WellList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.WellList.MaxDropDownItems = 10;
            this.WellList.Name = "WellList";
            this.WellList.Size = new System.Drawing.Size(126, 21);
            this.WellList.TabIndex = 0;
            this.WellList.SelectedIndexChanged += new System.EventHandler(this.WellList_SelectedIndexChanged);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.End);
            this.tabPage4.Controls.Add(this.label2);
            this.tabPage4.Controls.Add(this.Start);
            this.tabPage4.Controls.Add(this.label1);
            this.tabPage4.Controls.Add(this.UserCPType);
            this.tabPage4.Controls.Add(this.UserCP);
            this.tabPage4.Controls.Add(this.Delta);
            this.tabPage4.Controls.Add(this.YAxisCP);
            this.tabPage4.Controls.Add(this.XaxisCP);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(810, 507);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "User";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // End
            // 
            this.End.FormattingEnabled = true;
            this.End.Location = new System.Drawing.Point(2, 163);
            this.End.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.End.Name = "End";
            this.End.Size = new System.Drawing.Size(92, 21);
            this.End.TabIndex = 8;
            this.End.Visible = false;
            this.End.SelectedIndexChanged += new System.EventHandler(this.End_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(0, 147);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Period To";
            this.label2.Visible = false;
            // 
            // Start
            // 
            this.Start.FormattingEnabled = true;
            this.Start.Location = new System.Drawing.Point(2, 119);
            this.Start.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Start.Name = "Start";
            this.Start.Size = new System.Drawing.Size(92, 21);
            this.Start.TabIndex = 6;
            this.Start.Visible = false;
            this.Start.SelectedIndexChanged += new System.EventHandler(this.Start_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 103);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Period From";
            this.label1.Visible = false;
            // 
            // UserCPType
            // 
            this.UserCPType.FormattingEnabled = true;
            this.UserCPType.Items.AddRange(new object[] {
            "Current Date",
            "Period"});
            this.UserCPType.Location = new System.Drawing.Point(2, 51);
            this.UserCPType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.UserCPType.Name = "UserCPType";
            this.UserCPType.Size = new System.Drawing.Size(92, 21);
            this.UserCPType.TabIndex = 4;
            this.UserCPType.SelectedIndexChanged += new System.EventHandler(this.UserCPType_SelectedIndexChanged);
            // 
            // UserCP
            // 
            this.UserCP.ContextMenuStrip = this.CMSPlots;
            this.UserCP.Location = new System.Drawing.Point(98, 2);
            this.UserCP.Name = "UserCP";
            this.UserCP.ScrollGrace = 0D;
            this.UserCP.ScrollMaxX = 0D;
            this.UserCP.ScrollMaxY = 0D;
            this.UserCP.ScrollMaxY2 = 0D;
            this.UserCP.ScrollMinX = 0D;
            this.UserCP.ScrollMinY = 0D;
            this.UserCP.ScrollMinY2 = 0D;
            this.UserCP.Size = new System.Drawing.Size(712, 509);
            this.UserCP.TabIndex = 3;
            this.UserCP.MouseDownEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.UserCP_MouseDownEvent);
            this.UserCP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.UserCP_MouseDown);
            this.UserCP.DoubleClick += new System.EventHandler(this.UserCP_DoubleClick);
            // 
            // Delta
            // 
            this.Delta.Location = new System.Drawing.Point(2, 76);
            this.Delta.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Delta.Name = "Delta";
            this.Delta.Size = new System.Drawing.Size(92, 20);
            this.Delta.TabIndex = 2;
            this.Delta.Text = "0.1";
            this.Delta.TextChanged += new System.EventHandler(this.Delta_TextChanged);
            // 
            // YAxisCP
            // 
            this.YAxisCP.FormattingEnabled = true;
            this.YAxisCP.Location = new System.Drawing.Point(2, 27);
            this.YAxisCP.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.YAxisCP.Name = "YAxisCP";
            this.YAxisCP.Size = new System.Drawing.Size(92, 21);
            this.YAxisCP.TabIndex = 1;
            this.YAxisCP.SelectedIndexChanged += new System.EventHandler(this.YAxisCP_SelectedIndexChanged);
            // 
            // XaxisCP
            // 
            this.XaxisCP.FormattingEnabled = true;
            this.XaxisCP.Location = new System.Drawing.Point(2, 2);
            this.XaxisCP.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.XaxisCP.Name = "XaxisCP";
            this.XaxisCP.Size = new System.Drawing.Size(92, 21);
            this.XaxisCP.TabIndex = 0;
            this.XaxisCP.SelectedIndexChanged += new System.EventHandler(this.XaxisCP_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionsToolStripMenuItem,
            this.exportToolStripMenuItem,
            this.saveSettingsToolStripMenuItem,
            this.resetAxesToolStripMenuItem,
            this.showToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(818, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.optionsToolStripMenuItem.Text = "Options";
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.optionsToolStripMenuItem_Click);
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            this.exportToolStripMenuItem.Text = "Export";
            // 
            // saveSettingsToolStripMenuItem
            // 
            this.saveSettingsToolStripMenuItem.Name = "saveSettingsToolStripMenuItem";
            this.saveSettingsToolStripMenuItem.Size = new System.Drawing.Size(88, 20);
            this.saveSettingsToolStripMenuItem.Text = "Save Settings";
            // 
            // resetAxesToolStripMenuItem
            // 
            this.resetAxesToolStripMenuItem.Name = "resetAxesToolStripMenuItem";
            this.resetAxesToolStripMenuItem.Size = new System.Drawing.Size(74, 20);
            this.resetAxesToolStripMenuItem.Text = "Reset Axes";
            this.resetAxesToolStripMenuItem.Click += new System.EventHandler(this.resetAxesToolStripMenuItem_Click);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.showToolStripMenuItem.Text = "Hide Signs";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // Exam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(818, 557);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Exam";
            this.Text = "Examination";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Exam_Load);
            this.Shown += new System.EventHandler(this.Exam_Shown);
            this.Resize += new System.EventHandler(this.Exam_Resize);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GridWells)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.CMSPlots.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.WellExam)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.TabPage tabPage3;
        public System.Windows.Forms.DataGridView GridWells;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        public ZedGraph.ZedGraphControl ORCP;
        public ZedGraph.ZedGraphControl WRCP;
        public ZedGraph.ZedGraphControl BCP;
        public ZedGraph.ZedGraphControl OTCP;
        public ZedGraph.ZedGraphControl WTCP;
        public ZedGraph.ZedGraphControl WCCP;
        private System.Windows.Forms.ComboBox WellList;
        private System.Windows.Forms.DataGridView WellExam;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
        public ZedGraph.ZedGraphControl bhpall;
        public ZedGraph.ZedGraphControl wctall;
        public ZedGraph.ZedGraphControl oilall;
        public ZedGraph.ZedGraphControl bhpperiod;
        public ZedGraph.ZedGraphControl wctperiod;
        public ZedGraph.ZedGraphControl oilperiod;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.ComboBox YAxisCP;
        private System.Windows.Forms.ComboBox XaxisCP;
        private System.Windows.Forms.TextBox Delta;
        public ZedGraph.ZedGraphControl UserCP;
        private System.Windows.Forms.ComboBox UserCPType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox Start;
        private System.Windows.Forms.ComboBox End;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ContextMenuStrip CMSPlots;
        private System.Windows.Forms.ToolStripMenuItem saveDataToToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyBitmapToClipboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resetAxesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
    }
}