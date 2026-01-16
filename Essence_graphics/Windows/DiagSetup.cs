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
    public partial class DiagSetup : Form
    {
        CStorage storage;
        public DiagSetup(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;
        }

        private void OK_Click(object sender, EventArgs e)
        {
            storage.MF.mult = Convert.ToDouble(RadVal.Text);
            storage.MF.tr = (float)Convert.ToDouble(TranspVal.Text);
            storage.MF.Injmult = Convert.ToDouble(InjMult.Text);
            storage.MF.type = Type.SelectedIndex;
            storage.MF.glc_map.Invalidate();
            storage.MF.PaintDiagrams();
            Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
