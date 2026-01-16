namespace Essence_graphics.Windows
{
    partial class forecast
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
            this.dtp = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.create = new System.Windows.Forms.Button();
            this.canc = new System.Windows.Forms.Button();
            this.prod = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.inj = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.sourceProd = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.sourceInj = new System.Windows.Forms.ComboBox();
            this.incl = new System.Windows.Forms.CheckBox();
            this.filename = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.step = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.startDate = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // dtp
            // 
            this.dtp.Location = new System.Drawing.Point(180, 85);
            this.dtp.MaxDate = new System.DateTime(2200, 12, 31, 0, 0, 0, 0);
            this.dtp.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtp.Name = "dtp";
            this.dtp.Size = new System.Drawing.Size(122, 20);
            this.dtp.TabIndex = 0;
            this.dtp.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Choose the last date";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // create
            // 
            this.create.Location = new System.Drawing.Point(4, 382);
            this.create.Name = "create";
            this.create.Size = new System.Drawing.Size(101, 32);
            this.create.TabIndex = 2;
            this.create.Text = "CREATE";
            this.create.UseVisualStyleBackColor = true;
            this.create.Click += new System.EventHandler(this.create_Click);
            // 
            // canc
            // 
            this.canc.Location = new System.Drawing.Point(201, 382);
            this.canc.Name = "canc";
            this.canc.Size = new System.Drawing.Size(101, 32);
            this.canc.TabIndex = 3;
            this.canc.Text = "CANCEL";
            this.canc.UseVisualStyleBackColor = true;
            this.canc.Click += new System.EventHandler(this.canc_Click);
            // 
            // prod
            // 
            this.prod.FormattingEnabled = true;
            this.prod.Items.AddRange(new object[] {
            "BHP",
            "LRAT",
            "ORAT",
            "WRAT"});
            this.prod.Location = new System.Drawing.Point(180, 176);
            this.prod.Name = "prod";
            this.prod.Size = new System.Drawing.Size(122, 21);
            this.prod.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Production control";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 276);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Injection control";
            // 
            // inj
            // 
            this.inj.FormattingEnabled = true;
            this.inj.Items.AddRange(new object[] {
            "RATE",
            "BHP"});
            this.inj.Location = new System.Drawing.Point(180, 272);
            this.inj.Name = "inj";
            this.inj.Size = new System.Drawing.Size(122, 21);
            this.inj.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 229);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Production source";
            // 
            // sourceProd
            // 
            this.sourceProd.FormattingEnabled = true;
            this.sourceProd.Items.AddRange(new object[] {
            "HISTORY",
            "MODEL"});
            this.sourceProd.Location = new System.Drawing.Point(180, 224);
            this.sourceProd.Name = "sourceProd";
            this.sourceProd.Size = new System.Drawing.Size(122, 21);
            this.sourceProd.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 323);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Injection source";
            // 
            // sourceInj
            // 
            this.sourceInj.FormattingEnabled = true;
            this.sourceInj.Items.AddRange(new object[] {
            "HISTORY",
            "MODEL"});
            this.sourceInj.Location = new System.Drawing.Point(180, 320);
            this.sourceInj.Name = "sourceInj";
            this.sourceInj.Size = new System.Drawing.Size(122, 21);
            this.sourceInj.TabIndex = 10;
            // 
            // incl
            // 
            this.incl.AutoSize = true;
            this.incl.Location = new System.Drawing.Point(15, 359);
            this.incl.Name = "incl";
            this.incl.Size = new System.Drawing.Size(103, 17);
            this.incl.TabIndex = 12;
            this.incl.Text = "Include in model";
            this.incl.UseVisualStyleBackColor = true;
            // 
            // filename
            // 
            this.filename.Location = new System.Drawing.Point(202, 356);
            this.filename.Name = "filename";
            this.filename.Size = new System.Drawing.Size(100, 20);
            this.filename.TabIndex = 13;
            this.filename.Text = "forecast.sch";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 137);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Step";
            // 
            // step
            // 
            this.step.FormattingEnabled = true;
            this.step.Items.AddRange(new object[] {
            "By month",
            "By year"});
            this.step.Location = new System.Drawing.Point(179, 131);
            this.step.Name = "step";
            this.step.Size = new System.Drawing.Size(122, 21);
            this.step.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 49);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 13);
            this.label7.TabIndex = 17;
            this.label7.Text = "Choose start date";
            // 
            // startDate
            // 
            this.startDate.Location = new System.Drawing.Point(180, 43);
            this.startDate.MaxDate = new System.DateTime(2200, 12, 31, 0, 0, 0, 0);
            this.startDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.startDate.Name = "startDate";
            this.startDate.Size = new System.Drawing.Size(122, 20);
            this.startDate.TabIndex = 16;
            // 
            // forecast
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(313, 426);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.startDate);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.step);
            this.Controls.Add(this.filename);
            this.Controls.Add(this.incl);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.sourceInj);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.sourceProd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.inj);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.prod);
            this.Controls.Add(this.canc);
            this.Controls.Add(this.create);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtp);
            this.Name = "forecast";
            this.Text = "FORECASTmaking";
            this.Load += new System.EventHandler(this.forecast_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button create;
        private System.Windows.Forms.Button canc;
        private System.Windows.Forms.ComboBox prod;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox inj;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox sourceProd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox sourceInj;
        private System.Windows.Forms.CheckBox incl;
        private System.Windows.Forms.TextBox filename;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox step;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker startDate;
    }
}