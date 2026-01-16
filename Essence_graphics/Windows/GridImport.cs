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
    public partial class GridImport : Form
    {
        private string[] Except = { "DX", "DY", "DZ", "TOPS", "DEPTH", "TRANX", "TRANY", "TRANZ" };
        public GridImport(FileStructure FS, List<string> GridsFound)
        {
            string[] Already;
            if (File.Exists(FS.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(FS.Name) + ".grd"))
                Already = File.ReadAllLines(FS.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(FS.Name) + ".grd");
            else
                Already = null;
            InitializeComponent();
            checkedListBox1.BeginUpdate();
            checkedListBox1.Items.Clear();
            foreach (string prop in GridsFound)
            {
                if (Except.Contains(prop))
                    checkedListBox1.Items.Add(prop, false);
                else
                    if (Already != null)
                    {
                        if (Already.Contains(prop))
                            checkedListBox1.Items.Add(prop, true);
                        else
                            checkedListBox1.Items.Add(prop, false);
                    }
                    else
                        checkedListBox1.Items.Add(prop, true);
            }
            checkedListBox1.EndUpdate();
            checkedListBox1.CheckOnClick = true;
        }

        private void checkedListBox1_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // TODO uncheck all   
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // TODO invert selection
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                if (checkedListBox1.GetItemChecked(i))
                    checkedListBox1.SetItemChecked(i, false);
                else
                    checkedListBox1.SetItemChecked(i, true);
        }

        private void GridImport_Load(object sender, EventArgs e)
        {

        }
    }
}
