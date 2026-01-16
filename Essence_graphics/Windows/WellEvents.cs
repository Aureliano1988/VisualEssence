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
    public partial class WellEvents : Form
    {
        CStorage storage;
        public WellEvents(CStorage Storage)
        {
            storage = Storage;
            InitializeComponent();
        }

        private void WellEvents_Load(object sender, EventArgs e)
        {
            CStorage.CWell cw = storage.Wells[storage.FindWell(Text)];
            foreach (CStorage.DateEvent events in cw.events)
            {
                foreach (CStorage.Event ev in events.operations)
                {
                    dGV.Rows[dGV.Rows.Count - 1].Cells[0].Value = events.date.ToShortDateString();
                    dGV.Rows[dGV.Rows.Count - 1].Cells[1].Value = ev.name;
                    dGV.Rows[dGV.Rows.Count - 1].Cells[2].Value = ev.imin.ToString() + " " + ev.imax.ToString() + " " + ev.jmin.ToString() + " " + ev.jmax.ToString() + " " + ev.kmin.ToString() + " " + ev.kmax.ToString();
                    dGV.Rows[dGV.Rows.Count - 1].Cells[3].Value = ev.param.ToString();
                    dGV.Rows.Add();
                }
            }
            dGV.Invalidate();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
