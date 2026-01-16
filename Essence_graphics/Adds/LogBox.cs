using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Essence_graphics.Windows
{
    public partial class LogBox : UserControl
    {
        public LogBox()
        {
            InitializeComponent();
        }

        public void Add(string str)
        {
            LogInfo.Text = str + "\r\n" + LogInfo.Text;
            if (LogInfo.Lines.Length > 10) button1_Click(null, null);
        }

        public void ReplaceLast(string str)
        {
            LogInfo.Lines[0] = str;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LogInfo.Text = "";
        }
    }
}
