using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Essence_graphics.Windows
{
    public partial class Cutoff : Form
    {
        public Cutoff(CStorage storage, string prop)
        {
            InitializeComponent();
            Storage = storage;
            grid = prop;
        }
        CStorage Storage;
        string grid;
        double min = 0, max = 0;
        private void Cutoff_Load(object sender, EventArgs e)
        {
            if (Storage.MF.statisticsControl1.Handly)
            {
                Cube.Visible = true;
                Map.Visible = true;
                Cube.Checked = false;
                Map.Checked = true;
                Cube.Enabled = false;
                MaxVal.Text = Storage.MF.statisticsControl1.MapMax.Text;
                MinVal.Text = Storage.MF.statisticsControl1.MapMin.Text;
            }
            else
            {
                Cube.Visible = false;
                Map.Visible = false;
                MaxVal.Text = Storage.Props.Static.PropN[grid].Max.ToString();
                MinVal.Text = Storage.Props.Static.PropN[grid].Min.ToString();
            }
            max = Convert.ToDouble(MaxVal.Text);
            min = Convert.ToDouble(MinVal.Text);
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            if (!Storage.MF.statisticsControl1.Handly)
            {
                Storage.Instruments.Cut = new CInstruments.CCutOFF(Storage);
                Storage.Instruments.Cut.prop = Storage.Vizualization.CurrentProperty;
                float min;
                try
                {
                    min = (float)Convert.ToDouble(MinVal.Text);
                }
                catch
                {
                    min = Storage.Vizualization.CurrentProperty.Min;
                }
                Storage.Instruments.Cut.min = min;
                float max;
                try
                {
                    max = (float)Convert.ToDouble(MaxVal.Text);
                }
                catch
                {
                    max = Storage.Vizualization.CurrentProperty.Max;
                }
                Storage.Instruments.Cut.max = max;
                Storage.Instruments.Cut.Process();
                Storage.Instruments.Cut.SaveCutOFF();
            }
            else
            {
                if (Map.Checked)
                {
                    int num = Storage.Vizualization.CurrentProperty.MapBorders.Contains(Storage.Vizualization.Map.CurrentType);
                    if (num >= 0)
                    {
                        Storage.Vizualization.CurrentProperty.MapBorders[num].min = (float)Convert.ToDouble(MinVal.Text);
                        Storage.Vizualization.CurrentProperty.MapBorders[num].max = (float)Convert.ToDouble(MaxVal.Text);
                    }
                    else
                    {
                        float DMin = (float)Convert.ToDouble(Storage.MF.statisticsControl1.MapMin.Text);
                        float DMax = (float)Convert.ToDouble(Storage.MF.statisticsControl1.MapMax.Text);
                        Storage.Vizualization.CurrentProperty.MapBorders.Add(new CStorage.CInitialProperty.MapBorder((float)Convert.ToDouble(MinVal.Text), (float)Convert.ToDouble(MaxVal.Text), DMin, DMax, Storage.Vizualization.Map.CurrentType));
                    }
                    Storage.MF.statisticsControl1.MapMax.Text = MaxVal.Text;
                    Storage.MF.statisticsControl1.MapMin.Text = MinVal.Text;
                    Storage.Vizualization.Map.Min = (float)Convert.ToDouble(MinVal.Text);
                    Storage.Vizualization.Map.Max = (float)Convert.ToDouble(MaxVal.Text);
                    Storage.Vizualization.Map.Update();
                }
                if (Cube.Checked)
                {
                    Storage.MF.statisticsControl1.CubeMax.Text = MaxVal.Text;
                    Storage.MF.statisticsControl1.CubeMin.Text = MinVal.Text;
                    Storage.Vizualization.CurrentProperty.Min = (float)Convert.ToDouble(MinVal.Text);
                    Storage.Vizualization.CurrentProperty.Max = (float)Convert.ToDouble(MaxVal.Text);
                    Storage.Vizualization.Map.Update();
                    Storage.MF.statisticsControl1.Handly = false;
                }
            }
            Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (!Cube.Checked)
                return;
            MaxVal.Text = Storage.MF.statisticsControl1.CubeMax.Text;
            MinVal.Text = Storage.MF.statisticsControl1.CubeMin.Text;
            Map.Checked = false;
            Cube.Checked = true;
        }

        private void Map_CheckedChanged(object sender, EventArgs e)
        {
            if (!Map.Checked)
                return;
            Map.Checked = true;
            Cube.Checked = false;
            MaxVal.Text = Storage.MF.statisticsControl1.MapMax.Text;
            MinVal.Text = Storage.MF.statisticsControl1.MapMin.Text;
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            int num = Storage.Vizualization.CurrentProperty.MapBorders.Contains(Storage.Vizualization.Map.CurrentType);
            if (num >= 0)
            {
                MinVal.Text = Storage.Vizualization.CurrentProperty.MapBorders[num].DefMin.ToString();
                MaxVal.Text = Storage.Vizualization.CurrentProperty.MapBorders[num].DefMax.ToString();
            }
        }
    }
}
