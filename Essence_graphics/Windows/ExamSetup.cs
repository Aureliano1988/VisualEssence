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
    public partial class ExamSetup : Form
    {
        public ExamSetup(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;
        }

        CStorage storage;
        string[] vectors = { "WOPT", "WWPT", "WLPT", "WOPR", "WWPR", "WLPR", "WWCT", "WBHP" };

        private void ExamSetup_Load(object sender, EventArgs e)
        {
            List<string> Words = vectors.ToList();
            var exam = storage.ex;
            ORDVal.Text = exam.ord.ToString();
            OTDVal.Text = exam.otd.ToString();
            WRDVal.Text = exam.wrd.ToString();
            WTDVal.Text = exam.wtd.ToString();
            WCDVal.Text = exam.wcd.ToString();
            BHDVal.Text = exam.bhd.ToString();
            PerVal.Text = exam.period.ToString();
            FracVal.Text = exam.fraction.ToString();
            Last1.Items.AddRange(vectors);
            Last2.Items.AddRange(vectors);
            Last3.Items.AddRange(vectors);
            Last4.Items.AddRange(vectors);
            Period1.Items.AddRange(vectors);
            Period2.Items.AddRange(vectors);
            Period3.Items.AddRange(vectors);
            Period4.Items.AddRange(vectors);
            Last1.SelectedIndex = Words.IndexOf(storage.ex.Last1);
            Last2.SelectedIndex = Words.IndexOf(storage.ex.Last2);
            Last3.SelectedIndex = Words.IndexOf(storage.ex.Last3);
            Last4.SelectedIndex = Words.IndexOf(storage.ex.Last4);
            Period1.SelectedIndex = Words.IndexOf(storage.ex.Period1);
            Period2.SelectedIndex = Words.IndexOf(storage.ex.Period2);
            Period3.SelectedIndex = Words.IndexOf(storage.ex.Period3);
            Period4.SelectedIndex = Words.IndexOf(storage.ex.Period4);
        }

        private void CnclBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            var exam = storage.ex;
            exam.ord = Convert.ToDouble(ORDVal.Text);
            exam.otd = Convert.ToDouble(OTDVal.Text);
            exam.wrd = Convert.ToDouble(WRDVal.Text);
            exam.wtd = Convert.ToDouble(WTDVal.Text);
            exam.wcd = Convert.ToDouble(WCDVal.Text);
            exam.bhd = Convert.ToDouble(BHDVal.Text);
            exam.period = Convert.ToInt32(PerVal.Text);
            exam.fraction = Convert.ToDouble(FracVal.Text);
            storage.ex.Last1 = Last1.SelectedItem.ToString();
            storage.ex.Last2 = Last2.SelectedItem.ToString();
            storage.ex.Last3 = Last3.SelectedItem.ToString();
            storage.ex.Last4 = Last4.SelectedItem.ToString();
            storage.ex.Period1 = Period1.SelectedItem.ToString();
            storage.ex.Period2 = Period2.SelectedItem.ToString();
            storage.ex.Period3 = Period3.SelectedItem.ToString();
            storage.ex.Period4 = Period4.SelectedItem.ToString();

            //storage.ex.Load(sender, e);
            storage.ex.SendValuesCP();
            storage.ex.WellListGraph();
            Close();
        }
    }
}
