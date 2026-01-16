using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essence_graphics.Windows
{
    public partial class Export : Form
    {
        Main_Form MF;
        CStorage Storage;

        public Export(object sender, object storage)
        {
            MF = (Main_Form)sender;
            Storage = (CStorage)storage;
            InitializeComponent();
            foreach (CStorage.CInitialProperty prop in Storage.Props.Static.Prop)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView1);
                row.Cells[0].Value = prop.Name;
                row.Cells[1].Value = prop.Name + textBox1.Text;
                row.Cells[2].Value = true;
                dataGridView1.Rows.Add(row);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            foreach (CStorage.CInitialProperty prop in Storage.Props.Static.Prop)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView1);
                row.Cells[0].Value = prop.Name;
                row.Cells[1].Value = prop.Name + textBox1.Text;
                dataGridView1.Rows.Add(row);
            }
        }

        private void Select_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[2].Value = Select.Checked;
            }
        }

        private void Dir_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.SelectedPath = MF.ExportPath;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    MF.ExportPath = dialog.SelectedPath;
                    textBox2.Text = MF.ExportPath;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Export_Load(object sender, EventArgs e)
        {
            textBox2.Text = MF.ExportPath;
            textBox1.Text = MF.suffix;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
