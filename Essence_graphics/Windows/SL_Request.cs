using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Essence_graphics.Windows
{
    public partial class SL_Request : Form
    {
        CStorage Storage;
        public SL_Request(CStorage storage)
        {
            InitializeComponent();

            Storage = storage;
            Dens.Text = Storage.Streamlines.Density.ToString();
            Eps.Text = Storage.Streamlines.leps.ToString();
            textBox1.Text=storage.Streamlines.MaxTOF.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double den, eps, MaxTof;
            if (!double.TryParse(Dens.Text, out den) || !double.TryParse(Eps.Text, out eps) || !double.TryParse(textBox1.Text, out MaxTof))
            {
                MessageBox.Show("Can't resolve input");
                return;
            }

            if (den != Storage.Streamlines.Density || eps != Storage.Streamlines.leps || MaxTof != Storage.Streamlines.MaxTOF)
            {
                // посчитай мне, посчитай
                Storage.Streamlines.Lines.Clear();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
