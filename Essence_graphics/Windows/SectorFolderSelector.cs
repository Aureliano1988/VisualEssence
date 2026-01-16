using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Essence_graphics.Windows
{
    public partial class SectorFolderSelector : Form
    {
        public SectorFolderSelector()
        {
            InitializeComponent();
            folderBrowserDialog1.SelectedPath = textBox1.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = folderBrowserDialog1.SelectedPath;
            }
        }
    }
}
