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
    public partial class HistogramPlot : Form
    {
        CStorage Storage;

        bool log = false;
        float min;
        float max;

        public HistogramPlot(CStorage storage)
        {
            Storage = storage;
            InitializeComponent();

            min = Storage.Vizualization.CurrentProperty.Min;
            max = Storage.Vizualization.CurrentProperty.Max;

            Histo.ChartAreas[0].AxisX.Minimum = Math.Round(Storage.Vizualization.CurrentProperty.Min, 3);
            Histo.ChartAreas[0].AxisX.Maximum = Math.Round(Storage.Vizualization.CurrentProperty.Max, 3);

            if (Storage.Vizualization.CurrentProperty.Name.Contains("PERM")) checkBox1.Checked = true;
            else CalcBins();

            Histo.Titles[0].Text = Storage.Vizualization.CurrentProperty.Name;
        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
        }

        private void CalcBins()
        {
            int TotalBins = Convert.ToInt32(comboBox1.Text);
            float[] Bins = new float[TotalBins];
            long total = 0;


            Parallel.For(0, Storage.GridInfo.NI, i =>
                {
                    float temp = 0;

                    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        for (int k = 0; k < Storage.GridInfo.NK; k++)
                            if (Storage.GridInfo.actnum[i, j, k] == 1)
                            {
                                temp = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                if (log && temp == 0) temp = 0.001f;
                                Bins[FindBin(temp, TotalBins)]++;
                                total++;
                            }
                });

            Histo.Series[0].Points.Clear();
            for (int i = 0; i < TotalBins; i++)
            {
                Bins[i] = Bins[i] / total * 100;
                Histo.Series[0].Points.AddXY(
                    !log ? Math.Round((max - min) * i / (TotalBins - 1) + min, 3) : Math.Round(Math.Pow(10,((max - min) * i / (TotalBins - 1) + min)), 3), 
                    Bins[i]);
            }
        }

        private int FindBin(float value, int Bins)
        {
            value = log ? (float)Math.Log10(value) : value;
            value = (value - min) / (max - min);
            //value = log ? (float)(Math.Pow(10, Math.Log10(value - min) / Math.Log10(max - min))) : ((value - min) / (max - min));
            return (int)(value * (Bins - 1));
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            CalcBins();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (log)
            {
                min = Storage.Vizualization.CurrentProperty.Min;
                max = Storage.Vizualization.CurrentProperty.Max;
            }
            else
            {
                if (min > 0) min = (float)Math.Log10(Storage.Vizualization.CurrentProperty.Min); else min = (float)Math.Log10(0.001f);
                max = (float)Math.Log10(Storage.Vizualization.CurrentProperty.Max);
            }

            log = !log;

            Histo.ChartAreas[0].AxisX.Minimum = Math.Round(log ? Math.Pow(10, min) : min, 3);
            Histo.ChartAreas[0].AxisX.Maximum = Math.Round(Storage.Vizualization.CurrentProperty.Max, 3);

            Histo.ChartAreas[0].AxisX.IsLogarithmic = !Histo.ChartAreas[0].AxisX.IsLogarithmic;

            CalcBins();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked) textBox1.Enabled = true; else textBox1.Enabled = false;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked) textBox2.Enabled = true; else textBox2.Enabled = false;
        }
    }
}
