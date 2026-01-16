namespace Essence_graphics.Windows
{
    partial class StatisticsControl
    {
        /// <summary> 
        /// Требуется переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Обязательный метод для поддержки конструктора - не изменяйте 
        /// содержимое данного метода при помощи редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.MapPalette = new System.Windows.Forms.PictureBox();
            this.MapMin = new System.Windows.Forms.Label();
            this.MapMax = new System.Windows.Forms.Label();
            this.CubeMin = new System.Windows.Forms.Label();
            this.CubeMax = new System.Windows.Forms.Label();
            this.PlotHisto = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.MapPalette)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(4, 10);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Map";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(4, 64);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cube";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // MapPalette
            // 
            this.MapPalette.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MapPalette.Image = global::Essence_graphics.Properties.Resources.BTR_palette;
            this.MapPalette.Location = new System.Drawing.Point(64, 31);
            this.MapPalette.Margin = new System.Windows.Forms.Padding(4);
            this.MapPalette.Name = "MapPalette";
            this.MapPalette.Size = new System.Drawing.Size(196, 31);
            this.MapPalette.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.MapPalette.TabIndex = 7;
            this.MapPalette.TabStop = false;
            this.MapPalette.Tag = "HSV";
            this.MapPalette.Click += new System.EventHandler(this.MapPalette_Click);
            // 
            // MapMin
            // 
            this.MapMin.AutoSize = true;
            this.MapMin.Location = new System.Drawing.Point(60, 11);
            this.MapMin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MapMin.MinimumSize = new System.Drawing.Size(67, 0);
            this.MapMin.Name = "MapMin";
            this.MapMin.Size = new System.Drawing.Size(67, 17);
            this.MapMin.TabIndex = 9;
            this.MapMin.Text = "-";
            this.MapMin.Click += new System.EventHandler(this.MapMin_Click);
            // 
            // MapMax
            // 
            this.MapMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.MapMax.AutoSize = true;
            this.MapMax.Location = new System.Drawing.Point(126, 11);
            this.MapMax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MapMax.MinimumSize = new System.Drawing.Size(133, 0);
            this.MapMax.Name = "MapMax";
            this.MapMax.Size = new System.Drawing.Size(133, 17);
            this.MapMax.TabIndex = 10;
            this.MapMax.Text = "-";
            this.MapMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MapMax.Click += new System.EventHandler(this.MapMax_Click);
            // 
            // CubeMin
            // 
            this.CubeMin.AutoSize = true;
            this.CubeMin.Location = new System.Drawing.Point(60, 65);
            this.CubeMin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CubeMin.MinimumSize = new System.Drawing.Size(67, 0);
            this.CubeMin.Name = "CubeMin";
            this.CubeMin.Size = new System.Drawing.Size(67, 17);
            this.CubeMin.TabIndex = 11;
            this.CubeMin.Text = "-";
            // 
            // CubeMax
            // 
            this.CubeMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CubeMax.AutoSize = true;
            this.CubeMax.Location = new System.Drawing.Point(126, 65);
            this.CubeMax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CubeMax.MinimumSize = new System.Drawing.Size(133, 0);
            this.CubeMax.Name = "CubeMax";
            this.CubeMax.Size = new System.Drawing.Size(133, 17);
            this.CubeMax.TabIndex = 12;
            this.CubeMax.Text = "-";
            this.CubeMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PlotHisto
            // 
            this.PlotHisto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PlotHisto.BackColor = System.Drawing.SystemColors.Control;
            this.PlotHisto.Location = new System.Drawing.Point(4, 91);
            this.PlotHisto.Margin = new System.Windows.Forms.Padding(4);
            this.PlotHisto.Name = "PlotHisto";
            this.PlotHisto.Size = new System.Drawing.Size(256, 26);
            this.PlotHisto.TabIndex = 13;
            this.PlotHisto.Text = "Plot Histogram";
            this.PlotHisto.UseVisualStyleBackColor = false;
            this.PlotHisto.Click += new System.EventHandler(this.PlotHisto_Click);
            // 
            // StatisticsControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.PlotHisto);
            this.Controls.Add(this.CubeMax);
            this.Controls.Add(this.CubeMin);
            this.Controls.Add(this.MapMin);
            this.Controls.Add(this.MapPalette);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.MapMax);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "StatisticsControl";
            this.Size = new System.Drawing.Size(264, 121);
            this.Load += new System.EventHandler(this.StatisticsControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MapPalette)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox MapPalette;
        public System.Windows.Forms.Label MapMin;
        public System.Windows.Forms.Label MapMax;
        public System.Windows.Forms.Label CubeMin;
        public System.Windows.Forms.Label CubeMax;
        private System.Windows.Forms.Button PlotHisto;
    }
}
