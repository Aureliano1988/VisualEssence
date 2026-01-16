namespace Essence_graphics.Windows
{
    partial class WellFilter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WellFilter));
            this.FilterTree = new Essence_graphics.MultiSelectTreeView();
            this.WellTree = new Essence_graphics.MultiSelectTreeView();
            this.OKBtn = new System.Windows.Forms.Button();
            this.CnclBtn = new System.Windows.Forms.Button();
            this.Inv = new System.Windows.Forms.Button();
            this.Apply = new System.Windows.Forms.Button();
            this.Import = new System.Windows.Forms.Button();
            this.OFD = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // FilterTree
            // 
            this.FilterTree.Dock = System.Windows.Forms.DockStyle.Left;
            this.FilterTree.Location = new System.Drawing.Point(0, 0);
            this.FilterTree.Name = "FilterTree";
            this.FilterTree.SelectedNodes = ((System.Collections.ArrayList)(resources.GetObject("FilterTree.SelectedNodes")));
            this.FilterTree.Size = new System.Drawing.Size(121, 584);
            this.FilterTree.TabIndex = 0;
            this.FilterTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.FilterTree_AfterSelect);
            this.FilterTree.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.FilterTree_NodeMouseClick);
            // 
            // WellTree
            // 
            this.WellTree.Dock = System.Windows.Forms.DockStyle.Right;
            this.WellTree.Location = new System.Drawing.Point(244, 0);
            this.WellTree.Name = "WellTree";
            this.WellTree.SelectedNodes = ((System.Collections.ArrayList)(resources.GetObject("WellTree.SelectedNodes")));
            this.WellTree.Size = new System.Drawing.Size(121, 584);
            this.WellTree.TabIndex = 1;
            this.WellTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.WellTree_AfterSelect);
            // 
            // OKBtn
            // 
            this.OKBtn.Location = new System.Drawing.Point(136, 269);
            this.OKBtn.Name = "OKBtn";
            this.OKBtn.Size = new System.Drawing.Size(92, 35);
            this.OKBtn.TabIndex = 2;
            this.OKBtn.Text = "OK";
            this.OKBtn.UseVisualStyleBackColor = true;
            this.OKBtn.Click += new System.EventHandler(this.OKBtn_Click);
            // 
            // CnclBtn
            // 
            this.CnclBtn.Location = new System.Drawing.Point(136, 310);
            this.CnclBtn.Name = "CnclBtn";
            this.CnclBtn.Size = new System.Drawing.Size(92, 35);
            this.CnclBtn.TabIndex = 3;
            this.CnclBtn.Text = "Cancel";
            this.CnclBtn.UseVisualStyleBackColor = true;
            this.CnclBtn.Click += new System.EventHandler(this.CnclBtn_Click);
            // 
            // Inv
            // 
            this.Inv.Location = new System.Drawing.Point(136, 187);
            this.Inv.Name = "Inv";
            this.Inv.Size = new System.Drawing.Size(92, 35);
            this.Inv.TabIndex = 4;
            this.Inv.Text = "Inverse";
            this.Inv.UseVisualStyleBackColor = true;
            this.Inv.Click += new System.EventHandler(this.Inv_Click);
            // 
            // Apply
            // 
            this.Apply.Location = new System.Drawing.Point(136, 228);
            this.Apply.Name = "Apply";
            this.Apply.Size = new System.Drawing.Size(92, 35);
            this.Apply.TabIndex = 5;
            this.Apply.Text = "Apply";
            this.Apply.UseVisualStyleBackColor = true;
            this.Apply.Click += new System.EventHandler(this.Apply_Click);
            // 
            // Import
            // 
            this.Import.Location = new System.Drawing.Point(136, 146);
            this.Import.Name = "Import";
            this.Import.Size = new System.Drawing.Size(92, 35);
            this.Import.TabIndex = 6;
            this.Import.Text = "Import";
            this.Import.UseVisualStyleBackColor = true;
            this.Import.Click += new System.EventHandler(this.Import_Click);
            // 
            // OFD
            // 
            this.OFD.FileName = "openFileDialog1";
            // 
            // WellFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 584);
            this.Controls.Add(this.Import);
            this.Controls.Add(this.Apply);
            this.Controls.Add(this.Inv);
            this.Controls.Add(this.CnclBtn);
            this.Controls.Add(this.OKBtn);
            this.Controls.Add(this.WellTree);
            this.Controls.Add(this.FilterTree);
            this.Name = "WellFilter";
            this.Text = "WellFilter";
            this.Load += new System.EventHandler(this.WellFilter_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private MultiSelectTreeView FilterTree;
        private MultiSelectTreeView WellTree;
        private System.Windows.Forms.Button OKBtn;
        private System.Windows.Forms.Button CnclBtn;
        private System.Windows.Forms.Button Inv;
        private System.Windows.Forms.Button Apply;
        private System.Windows.Forms.Button Import;
        private System.Windows.Forms.OpenFileDialog OFD;

    }
}