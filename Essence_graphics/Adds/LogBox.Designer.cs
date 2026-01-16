namespace Essence_graphics.Windows
{
    partial class LogBox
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
            this.label1 = new System.Windows.Forms.Label();
            this.LogInfo = new System.Windows.Forms.TextBox();
            this.BClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(4, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Log";
            // 
            // LogInfo
            // 
            this.LogInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LogInfo.BackColor = System.Drawing.SystemColors.ControlLight;
            this.LogInfo.Cursor = System.Windows.Forms.Cursors.Default;
            this.LogInfo.Location = new System.Drawing.Point(0, 26);
            this.LogInfo.Margin = new System.Windows.Forms.Padding(4);
            this.LogInfo.Multiline = true;
            this.LogInfo.Name = "LogInfo";
            this.LogInfo.ReadOnly = true;
            this.LogInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.LogInfo.Size = new System.Drawing.Size(259, 205);
            this.LogInfo.TabIndex = 1;
            this.LogInfo.TabStop = false;
            // 
            // BClear
            // 
            this.BClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BClear.Location = new System.Drawing.Point(192, 0);
            this.BClear.Margin = new System.Windows.Forms.Padding(4);
            this.BClear.Name = "BClear";
            this.BClear.Size = new System.Drawing.Size(67, 25);
            this.BClear.TabIndex = 2;
            this.BClear.Text = "Clear";
            this.BClear.UseVisualStyleBackColor = true;
            this.BClear.Click += new System.EventHandler(this.button1_Click);
            // 
            // LogBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.BClear);
            this.Controls.Add(this.LogInfo);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "LogBox";
            this.Size = new System.Drawing.Size(259, 231);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox LogInfo;
        private System.Windows.Forms.Button BClear;
    }
}
