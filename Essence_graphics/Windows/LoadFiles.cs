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
    public partial class LoadFiles : Form
    {
        CStorage storage;
        public LoadFiles(CStorage Storage)
        {
            storage = Storage;
            InitializeComponent();
        }

        private void LoadFiles_Load(object sender, EventArgs e)
        {
        }

        public void SendNames()
        {
            if (!storage.MF.DataFile.DataPresent)
                return;
            if (storage.MF.DataFile.EGRID != null)
            {
                IsEGRID.Checked = true;
                EGRIDfile.Text = storage.MF.DataFile.EGRID;
            }
            else
            {
                IsEGRID.Checked = false;
            }
            if (storage.MF.DataFile.INIT != null)
            {
                IsINIT.Checked = true;
                INITfile.Text = storage.MF.DataFile.INIT;
            }
            else
            {
                IsINIT.Checked = false;
            }
            if (storage.MF.DataFile.UNRST != null)
            {
                IsUNRST.Checked = true;
                UNRSTfile.Text = storage.MF.DataFile.UNRST;
            }
            else
            {
                IsUNRST.Checked = false;
            }
            if (storage.MF.DataFile.SMSPEC != null)
            {
                IsSMSPEC.Checked = true;
                SMSPECfile.Text = storage.MF.DataFile.SMSPEC;
            }
            else
            {
                IsSMSPEC.Checked = false;
            }
            if (storage.MF.DataFile.UNSMRY != null)
            {
                IsUNSMRY.Checked = true;
                UNSMRYfile.Text = storage.MF.DataFile.UNSMRY;
            }
            else
            {
                IsUNSMRY.Checked = false;
            }
        }
        private void OK_Click(object sender, EventArgs e)
        {
            storage.MF.IsEgrid = IsEGRID.Checked;
            storage.MF.IsInit = IsINIT.Checked;
            storage.MF.IsUnrst = IsUNRST.Checked;
            storage.MF.IsSmspec = IsSMSPEC.Checked;
            storage.MF.IsUnsmry = IsUNSMRY.Checked;

            if (IsEGRID.Checked)
            {
                storage.MF.DataFile.EGRID = EGRIDfile.Text;
            }

            if (IsINIT.Checked)
            {
                storage.MF.DataFile.INIT = INITfile.Text;
            }

            if (IsUNRST.Checked)
            {
                storage.MF.DataFile.UNRST = UNRSTfile.Text;
            }

            if (IsSMSPEC.Checked)
            {
                storage.MF.DataFile.SMSPEC = SMSPECfile.Text;
            }

            if (IsUNSMRY.Checked)
            {
                storage.MF.DataFile.UNSMRY = UNSMRYfile.Text;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CANCEL_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadFiles_Shown(object sender, EventArgs e)
        {
        }

        private void EGRID_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "EGRID|*.EGRID";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                EGRIDfile.Text = ofd.FileName;
            }
            ofd.Dispose();
        }

        private void INIT_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "INIT|*.INIT";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                INITfile.Text = ofd.FileName;
            }
            ofd.Dispose();
        }

        private void UNRST_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "UNRST|*.UNRST";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                UNRSTfile.Text = ofd.FileName;
            }
            ofd.Dispose();
        }

        private void SMSPEC_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "SMSPEC|*.SMSPEC";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                SMSPECfile.Text = ofd.FileName;
            }
            ofd.Dispose();
        }

        private void UNSMRY_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "UNSMRY|*.UNSMRY";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                UNSMRYfile.Text = ofd.FileName;
            }
            ofd.Dispose();
        }
    }
}
