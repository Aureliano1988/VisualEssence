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
    public partial class VectorsChecking : Form
    {
        public VectorsChecking()
        {
            InitializeComponent();
        }

        private void Vec_CheckedChanged(object sender, EventArgs e)
        {
            if (Vec.Checked)
            {
                Sec.Checked = false;
            }
        }

        private void Sec_CheckedChanged(object sender, EventArgs e)
        {
            if (Sec.Checked)
                Vec.Checked = false;
        }

        private void OK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
