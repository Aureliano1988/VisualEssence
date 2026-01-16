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
    public partial class FindWells : Form
    {
        public FindWells(CStorage storage)
        {
            InitializeComponent();
            Storage = storage;
        }
        CStorage Storage;
        string[] WellList = null;

        public void SendWells()
        {
            if (Storage.IsInitialized)
            {
                if (Storage.Wells == null) return;
                if (Storage.Wells.Capacity == 0) return;
                int selected = 0;
                WellList = new string[Storage.Wells.Capacity];
                for (int i = 0; i < Storage.Wells.Capacity; i++)
                {
                    WellList[i] = Storage.Wells[i].Name;
                    if (Storage.SelectedI == Storage.Wells[i].Connections[0].I && Storage.SelectedJ == Storage.Wells[i].Connections[0].J)
                        selected = i;
                }
                listBox1.DataSource = WellList;
                listBox1.SelectedIndex = selected;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;

            Storage.SelectedI = Storage.Wells[listBox1.SelectedIndex].Connections[0].I;
            Storage.SelectedJ = Storage.Wells[listBox1.SelectedIndex].Connections[0].J;

            Storage.MF.IJ[0] = Storage.SelectedI;
            Storage.MF.IJ[1] = Storage.SelectedJ;

            Storage.MF.UpdateDL_InterI();
            Storage.MF.UpdateDL_InterJ();
            Storage.MF.updateDL_SlI();
            Storage.MF.updateDL_SlJ();
            Storage.MF.SetupViewport(ref Storage.MF.glc_map);
            Storage.MF.SetupViewport(ref Storage.MF.glc_intersectionI);
            Storage.MF.SetupViewport(ref Storage.MF.glc_intersectionJ);
            Storage.MF.glc_intersectionI.Invalidate();
            Storage.MF.glc_intersectionJ.Invalidate();
            Storage.MF.UpdateDL_Cross();
            Storage.MF.glc_map.Invalidate();
        }

        private void FindWells_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains(textBox1.Text))
            {
                listBox1.SelectedIndex = listBox1.Items.IndexOf(textBox1.Text);
            }
        }
    }
}
