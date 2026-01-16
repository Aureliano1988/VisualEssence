using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Essence_graphics.Windows
{
    public partial class DataSet : Form
    {
        CStorage storage;
        public DataSet(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;
        }

        private void DataSet_Load(object sender, EventArgs e)
        {
            foreach (Main_Form.TSecParam sec in storage.MF.ExportedSec)
            {
                listBox1.Items.Add(sec.path);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string path = listBox1.SelectedItem.ToString();
            storage.MF.SecFile = new FileStructure(path + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Data) + ".data");
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
