using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Essence_graphics.Windows
{
    public partial class StatisticsControl : UserControl
    {
        CStorage Storage;
        public bool Handly = false;

        public StatisticsControl()
        {
            InitializeComponent();
        }

        public void BindStorage(CStorage storage)
        {
            Storage = storage;
        }

        public void UpdateInfo()
        {
            if (Storage == null || !Storage.IsInitialized) return;
            if (Handly)
            {
                MapMin.Text = Storage.Vizualization.Map.Min.ToString();
                MapMax.Text = Storage.Vizualization.Map.Max.ToString();

                CubeMin.Text = Storage.Vizualization.CurrentProperty.Min.ToString();
                CubeMax.Text = Storage.Vizualization.CurrentProperty.Max.ToString();
            }
            else
            {
                MapMin.Text = Storage.Vizualization.Map.Min.ToString();
                MapMax.Text = Storage.Vizualization.Map.Max.ToString();

                CubeMin.Text = Storage.Vizualization.CurrentProperty.Min.ToString();
                CubeMax.Text = Storage.Vizualization.CurrentProperty.Max.ToString();
            }
            this.Invalidate();
            Handly = false;
        }

        public void SwitchPalette()
        {
            if ((string)MapPalette.Tag == "HSV")
            {
                MapPalette.Image = global::Essence_graphics.Properties.Resources.BTR_palette;
                //IntePalette.Image = global::Essence_graphics.Properties.Resources.BTR_palette;
                MapPalette.Tag = "BTR";
            }
            else
            {
                MapPalette.Image = global::Essence_graphics.Properties.Resources.HSV_palette;
                //IntePalette.Image = global::Essence_graphics.Properties.Resources.HSV_palette;
                MapPalette.Tag = "HSV";
            }
            this.Invalidate();
        }

        public void InvertPalette()
        {
            if ((string)MapPalette.Tag == "BTR")
            {
                MapPalette.Image = (Supports.GetColor.inversed) ? global::Essence_graphics.Properties.Resources.BTR_palette_invert : global::Essence_graphics.Properties.Resources.BTR_palette;
            }
            else
            {
                MapPalette.Image = (Supports.GetColor.inversed) ? global::Essence_graphics.Properties.Resources.HSV_palette_invert : global::Essence_graphics.Properties.Resources.HSV_palette;
            }
        }

        private void PlotHisto_Click(object sender, EventArgs e)
        {
            if (Storage == null || !Storage.IsInitialized) return;
            Windows.HistogramPlot plot = new HistogramPlot(Storage);
            plot.ShowDialog();
            plot.Dispose();
        }

        private void MapPalette_Click(object sender, EventArgs e)
        {
            Storage.MF.statisticsControl1_DoubleClick(sender, e);
        }

        private void MapMax_Click(object sender, EventArgs e)
        {
            Storage.MF.statisticsControl1_DoubleClick(sender, e);
        }

        private void MapMin_Click(object sender, EventArgs e)
        {
            Storage.MF.statisticsControl1_DoubleClick(sender, e);
        }

        private void StatisticsControl_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Storage.MF.statisticsControl1_DoubleClick(sender, e);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Storage.MF.statisticsControl1_DoubleClick(sender, e);
        }
    }
}
