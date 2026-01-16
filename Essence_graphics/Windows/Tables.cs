using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZedGraph;

namespace Essence_graphics.Windows
{
    public partial class Tables : Form
    {
        CStorage storage;
        int DensCount = 1;
        string[] Fluids;

        public Tables(CStorage Storage)
        {
            storage = Storage;
            InitializeComponent();
        }

        private void Tables_Resize(object sender, EventArgs e)
        {
            ListBox.Height = (int)(Height / 2);
            RegionList.Height = ListBox.Height - 250;
            RegionList.Top = ListBox.Height + 30;
            zg.Left = ListBox.Width + 15;
            zg.Width = Width - ListBox.Width - 15;

            DGV.Left = zg.Left;
            DGV.Top = zg.Top;
            DGV.Width = zg.Width;
            DGV.Height = zg.Height;

            UseCorey.Top = RegionList.Top + RegionList.Height + 10;
            label1.Top = UseCorey.Top + 25;
            NoChange.Top = UseCorey.Top + 25;
            No.Top = label1.Top;
            label2.Top = label1.Top + 25;
            Nw.Top = label2.Top;
            NwChange.Top = Nw.Top;
            label4.Top = label2.Top + 25;
            Eo.Top = label4.Top;
            EoChange.Top = Eo.Top;
            label3.Top = label4.Top + 25;
            Ew.Top = label3.Top;
            EwChange.Top = Ew.Top;
            label6.Top = label3.Top + 25;
            To.Top = label6.Top;
            ToChange.Top = To.Top;
            label5.Top = label6.Top + 25;
            Tw.Top = label5.Top;
            TwChange.Top = Tw.Top;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void zg_Load(object sender, EventArgs e)
        {

        }

        private void Tables_Load(object sender, EventArgs e)
        {
            ListBox.Height = (int)(Height / 2);
            RegionList.Height = ListBox.Height - 250;
            RegionList.Top = ListBox.Height + 30;
            zg.Left = ListBox.Width + 15;
            zg.Width = Width - ListBox.Width - 15;

            DGV.Left = zg.Left;
            DGV.Top = zg.Top;
            DGV.Width = zg.Width;
            DGV.Height = zg.Height;

            UseCorey.Top = RegionList.Top + RegionList.Height + 10;
            label1.Top = UseCorey.Top + 25;
            NoChange.Top = UseCorey.Top + 25;
            No.Top = label1.Top;
            label2.Top = label1.Top + 25;
            Nw.Top = label2.Top;
            NwChange.Top = Nw.Top;
            label4.Top = label2.Top + 25;
            Eo.Top = label4.Top;
            EoChange.Top = Eo.Top;
            label3.Top = label4.Top + 25;
            Ew.Top = label3.Top;
            EwChange.Top = Ew.Top;
            label6.Top = label3.Top + 25;
            To.Top = label6.Top;
            ToChange.Top = To.Top;
            label5.Top = label6.Top + 25;
            Tw.Top = label5.Top;
            TwChange.Top = Tw.Top;

            ListBox.Items.Add("Density");
            ListBox.Items.Add("Equilibrium");
            switch (storage.PhaseFlag)
            {
                case 1:
                    ListBox.Items.Add("PVT Oil");
                    Fluids = new string[1];
                    Fluids[0] = "OIL";
                    break;
                case 2:
                    ListBox.Items.Add("PVT Water");
                    Fluids = new string[1];
                    Fluids[0] = "WATER";
                    break;
                case 3:
                    ListBox.Items.Add("PVT Oil");
                    ListBox.Items.Add("PVT Water");
                    ListBox.Items.Add("RP Oil-Water");
                    DensCount = 2;
                    Fluids = new string[2];
                    Fluids[0] = "OIL";
                    Fluids[1] = "WATER";
                    break;
                case 4:
                    ListBox.Items.Add("PVT Gas");
                    Fluids = new string[1];
                    Fluids[0] = "GAS";
                    break;
                case 5:
                    ListBox.Items.Add("PVT Oil");
                    ListBox.Items.Add("PVT Gas");
                    ListBox.Items.Add("RP Oil-Gas");
                    DensCount = 2;
                    Fluids = new string[2];
                    Fluids[0] = "OIL";
                    Fluids[1] = "GAS";
                    break;
                case 6:
                    ListBox.Items.Add("PVT Gas");
                    ListBox.Items.Add("PVT Water");
                    ListBox.Items.Add("RP Gas-Water");
                    DensCount = 2;
                    Fluids = new string[2];
                    Fluids[0] = "WATER";
                    Fluids[1] = "GAS";
                    DensCount = 2;
                    break;
                case 7:
                    ListBox.Items.Add("PVT Oil");
                    ListBox.Items.Add("PVT Gas");
                    ListBox.Items.Add("PVT Water");
                    ListBox.Items.Add("RP Oil-Water");
                    ListBox.Items.Add("RP Oil-Gas");
                    DensCount = 3;
                    Fluids = new string[3];
                    Fluids[0] = "OIL";
                    Fluids[1] = "WATER";
                    Fluids[2] = "GAS";
                    break;
            }

            ListBox.SelectedIndex = 0;
            //SendDensity();
        }

        private void plotToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DGV.SendToBack();
        }

        private void tableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            zg.SendToBack();
        }

        private void ListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UseCorey.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            No.Visible = false;
            Nw.Visible = false;
            NoChange.Visible = false;
            NwChange.Visible = false;
            Correlation.Visible = false;

            switch (ListBox.SelectedItem.ToString())
            {
                case "Density":
                    plotToolStripMenuItem.Enabled = false;
                    DGV.BringToFront();
                    RegionList.Items.Clear();
                    for (int i = 0; i < storage.Table.NumDens; i++)
                    {
                        RegionList.Items.Add("Region " + (i + 1).ToString());
                    }
                    RegionList.SelectedIndex = 0;
                    SendDensity();
                    break;
                case "Equilibrium":
                    plotToolStripMenuItem.Enabled = false;
                    DGV.BringToFront();
                    RegionList.Items.Clear();
                    for (int i = 0; i < storage.Equil.Count; i++)
                    {
                        RegionList.Items.Add("Region " + (i + 1).ToString());
                    }
                    RegionList.SelectedIndex = 0;
                    SendEquil();
                    break;
                case "PVT Oil":
                    plotToolStripMenuItem.Enabled = true;
                    DGV.SendToBack();
                    break;
                case "PVT Gas":
                    plotToolStripMenuItem.Enabled = true;
                    DGV.SendToBack();
                    break;
                case "PVT Water":
                    plotToolStripMenuItem.Enabled = false;
                    DGV.BringToFront();
                    RegionList.Items.Clear();
                    for (int i = 0; i < storage.Table.PVTW; i++)
                    {
                        RegionList.Items.Add("Region " + (i + 1).ToString());
                    }
                    RegionList.SelectedIndex = 0;
                    SendPVTW();
                    break;
                case "RP Oil-Water":
                    plotToolStripMenuItem.Enabled = true;
                    DGV.SendToBack();
                    RegionList.Items.Clear();
                    for (int i = 0; i < storage.Table.NumSWOF; i++)
                    {
                        RegionList.Items.Add("Region " + (i + 1).ToString());
                    }
                    RegionList.SelectedIndex = 0;
                    SendSWOF();
                    UseCorey.Visible = true;
                    label1.Visible = true;
                    label2.Visible = true;
                    No.Visible = true;
                    Nw.Visible = true;
                    NoChange.Visible = true;
                    NwChange.Visible = true;
                    Correlation.Visible = true;
                    break;
                case "RP Oil-Gas":
                    plotToolStripMenuItem.Enabled = true;
                    DGV.SendToBack();
                    break;
            }
        }

        private void SendDensity()
        {
            DGV.Rows.Clear();
            DGV.Columns.Clear();

            DGV.RowCount = 1;
            DGV.ColumnCount = DensCount;
            for (int i = 1; i <= DensCount; i++)
            {
                DGV.Columns[i - 1].HeaderText = Fluids[i - 1];
                DGV[i - 1, 0].Value = storage.Table.Density(Fluids[i - 1], RegionList.SelectedIndex + 1);
            }
        }

        private void SendEquil()
        {
            DGV.Rows.Clear();
            DGV.Columns.Clear();
            DGV.RowCount = 1;
            DGV.ColumnCount = 6;
            DGV.Columns[0].HeaderText = "Href";
            DGV.Columns[1].HeaderText = "Pref";
            DGV.Columns[2].HeaderText = "OWC";
            DGV.Columns[3].HeaderText = "Pcow";
            DGV.Columns[4].HeaderText = "GOC";
            DGV.Columns[5].HeaderText = "Pcog";
            DGV[0, 0].Value = storage.Equil[RegionList.SelectedIndex].Href;
            DGV[1, 0].Value = storage.Equil[RegionList.SelectedIndex].Pref;
            DGV[2, 0].Value = storage.Equil[RegionList.SelectedIndex].OWC;
            DGV[3, 0].Value = storage.Equil[RegionList.SelectedIndex].Pcow;
            DGV[4, 0].Value = storage.Equil[RegionList.SelectedIndex].GOC;
            DGV[5, 0].Value = storage.Equil[RegionList.SelectedIndex].Pcog;
        }

        private void SendPVTW()
        {
            DGV.Rows.Clear();
            DGV.Columns.Clear();
            DGV.RowCount = 1;
            DGV.ColumnCount = 4;
            DGV.Columns[0].HeaderText = "Pressure";
            DGV.Columns[1].HeaderText = "Bw";
            DGV.Columns[2].HeaderText = "Cw";
            DGV.Columns[3].HeaderText = "Viscosity";
            DGV[0, 0].Value = storage.Table.PVTWPres(RegionList.SelectedIndex + 1);
            DGV[1, 0].Value = storage.Table.PVTWBw(RegionList.SelectedIndex + 1);
            DGV[2, 0].Value = storage.Table.PVTWCw(RegionList.SelectedIndex + 1);
            DGV[3, 0].Value = storage.Table.PVTMw(RegionList.SelectedIndex + 1);
        }

        private void SendPVTO()
        {
            DGV.Rows.Clear();
            DGV.Columns.Clear();

        }

        private void SendPVTG()
        {
        }

        private void SendSWOF()
        {
            zg.GraphPane.CurveList.Clear();
            DGV.Rows.Clear();
            DGV.Columns.Clear();
            DGV.RowCount = storage.Table.NumSw;
            DGV.ColumnCount = 4;
            float[] Sw = new float[DGV.RowCount];
            float swcr = 0;
            float sowcr = 0;
            float krwr = 0;
            float krorw = 0;
            for (int i = 0; i < DGV.RowCount; i++)
            {
                if (i == 0)
                {
                    DGV.Columns[0].HeaderText = "Sw";
                    DGV.Columns[1].HeaderText = "Krw";
                    DGV.Columns[2].HeaderText = "Kro";
                    DGV.Columns[3].HeaderText = "Pc";
                    krwr = (float)storage.Table.Krw(DGV.RowCount - i - 1, RegionList.SelectedIndex + 1);
                    krorw = (float)storage.Table.Kro(DGV.RowCount - i - 1, RegionList.SelectedIndex + 1);
                    swcr = (float)storage.Table.Swat(i, RegionList.SelectedIndex + 1);
                    sowcr = 1 - (float)storage.Table.Swat(DGV.RowCount - i - 1, RegionList.SelectedIndex + 1);
                }
                DGV[0, i].Value = storage.Table.Swat(i, RegionList.SelectedIndex + 1);
                Sw[i] = (float)storage.Table.Swat(i, RegionList.SelectedIndex + 1);
                DGV[1, i].Value = storage.Table.Krw(i, RegionList.SelectedIndex + 1);
                DGV[2, i].Value = storage.Table.Kro(DGV.RowCount - i - 1, RegionList.SelectedIndex + 1);
                DGV[3, i].Value = storage.Table.Pc(i, RegionList.SelectedIndex + 1);
            }
            if (UseCorey.Checked)
            {
                if (Correlation.Text.Equals("Corey"))
                {
                    Corey = new TCorey((float)Convert.ToDouble(No.Text), (float)Convert.ToDouble(Nw.Text), krorw, krwr, swcr, sowcr);
                    Corey.SendSw(Sw);
                }
                else
                {
                    LET = new TLET((float)Convert.ToDouble(No.Text), (float)Convert.ToDouble(Eo.Text), (float)Convert.ToDouble(To.Text),
                        (float)Convert.ToDouble(Nw.Text), (float)Convert.ToDouble(Ew.Text), (float)Convert.ToDouble(Tw.Text), krorw, krwr, swcr, sowcr);
                    LET.SendSw(Sw);
                }
            }
            zg.GraphPane.Title.Text = "SWOF";
            zg.GraphPane.XAxis.Title.Text = "Sw";
            zg.GraphPane.YAxis.Title.Text = "Kr";
            zg.GraphPane.XAxis.Title.IsVisible = true;
            zg.GraphPane.YAxis.Scale.FontSpec.Size = 6.0f;
            zg.GraphPane.XAxis.Scale.FontSpec.Size = 6.0f;
            zg.GraphPane.IsFontsScaled = true;
            zg.GraphPane.Legend.FontSpec.Size = 6.0f;
            zg.GraphPane.XAxis.Scale.Min = (double)DGV[0, 0].Value;
            zg.GraphPane.XAxis.Scale.Max = (double)DGV[0, DGV.RowCount - 1].Value;
            zg.GraphPane.YAxis.Scale.Min = 0;
            zg.GraphPane.YAxis.Scale.Max = Math.Max((double)DGV[1, DGV.RowCount - 1].Value, (double)DGV[2, 0].Value);
            zg.GraphPane.XAxis.MajorGrid.IsVisible = true;
            zg.GraphPane.XAxis.MinorGrid.IsVisible = true;
            zg.GraphPane.YAxis.MajorGrid.IsVisible = true;
            zg.GraphPane.YAxis.MinorGrid.IsVisible = true;

            for (int col = 1; col < 4; col++)
            {
                PointPairList PPL = new PointPairList();
                for (int i = 0; i < DGV.RowCount; i++)
                {
                    PPL.Add((double)DGV[0, i].Value, (double)DGV[col, i].Value);
                }
                LineItem line = zg.GraphPane.AddCurve("", PPL, Color.Green, SymbolType.Circle);
                line.Line.Width = 3.0f;
                switch (col)
                {
                    case 1:
                        line.Color = Color.Blue;
                        break;
                    case 2:
                        line.Color = Color.Red;
                        break;
                    case 3:
                        zg.GraphPane.Y2Axis.Type = AxisType.Linear;
                        zg.GraphPane.Y2Axis.Title.Text = "Pc";
                        zg.GraphPane.Y2Axis.IsVisible = true;
                        zg.GraphPane.Y2Axis.Scale.Min = (double)DGV[col, DGV.RowCount - 1].Value;
                        zg.GraphPane.Y2Axis.Scale.Max = (double)DGV[col, 0].Value;
                        zg.GraphPane.Y2Axis.Scale.FontSpec.Size = 6.0f;

                        line.IsY2Axis = true;
                        break;
                }
                line.Symbol.Fill.Color = line.Color;
                line.Symbol.Fill.Type = FillType.Brush;
                line.Symbol.Size = 3.0f;
            }
            if (UseCorey.Checked)
            {
                PointPairList PPL = new PointPairList();
                for (int i = 0; i < DGV.RowCount; i++)
                {
                    if (Correlation.Text.Equals("Corey"))
                        PPL.Add(Corey.sw[i], Corey.kro[i]);
                    else
                        PPL.Add(LET.sw[i], LET.kro[i]);
                }
                LineItem line = zg.GraphPane.AddCurve("", PPL, Color.DarkRed, SymbolType.Diamond);
                line.Line.Width = 3.0f;
                line.Symbol.Fill.Color = line.Color;
                line.Symbol.Fill.Type = FillType.Brush;
                line.Symbol.Size = 3.0f;

                PPL = new PointPairList();
                for (int i = 0; i < DGV.RowCount; i++)
                {
                    if (Correlation.Text.Equals("Corey"))
                        PPL.Add(Corey.sw[i], Corey.krw[i]);
                    else
                        PPL.Add(LET.sw[i], LET.krw[i]);
                }
                line = zg.GraphPane.AddCurve("", PPL, Color.DarkBlue, SymbolType.Diamond);
                line.Line.Width = 3.0f;
                line.Symbol.Fill.Color = line.Color;
                line.Symbol.Fill.Type = FillType.Brush;
                line.Symbol.Size = 3.0f;
            }
            //zg.Update();
            zg.Invalidate();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void RegionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ListBox.SelectedItem.ToString())
            {
                case "Density":
                    SendDensity();
                    break;
                case "Equilibrium":
                    SendEquil();
                    break;
                case "PVT Oil":
                    break;
                case "PVT Gas":
                    break;
                case "PVT Water":
                    SendPVTW();
                    break;
                case "RP Oil-Water":
                    SendSWOF();
                    break;
                case "RP Oil-Gas":
                    break;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }

        private void NoChange_Scroll(object sender, EventArgs e)
        {
            No.Text = (0.1 * NoChange.Value).ToString();
        }

        private void NwChange_Scroll(object sender, EventArgs e)
        {
            Nw.Text = (0.1 * NwChange.Value).ToString();
        }

        public TCorey Corey;

        public class TCorey
        {
            public float no, nw;
            public float krorw, krwr;
            public float swcr, sowcr;
            public float[] sw;
            public float[] kro;
            public float[] krw;
            public TCorey(float NO, float NW, float KRORW, float KRWR, float SWCR, float SOWCR)
            {
                no = NO;
                nw = NW;
                krorw = KRORW;
                krwr = KRWR;
                swcr = SWCR;
                sowcr = SOWCR;
            }
            public void SendSw(float[] Sw)
            {
                sw = new float[Sw.Count()];
                kro = new float[sw.Count()];
                krw = new float[sw.Count()];
                float minSat = 1 - swcr - sowcr;
                for (int i = 0; i < sw.Count(); i++)
                {
                    sw[i] = Sw[i];
                    kro[i] = krorw * (float)Math.Pow((1 - sw[i] + sowcr) / minSat, no);
                    krw[i] = krwr * (float)Math.Pow((sw[i] - swcr) / minSat, nw);
                }
            }
        }
        public TLET LET;

        public class TLET
        {
            public float lo, eo, to, lw, ew, tw;
            public float krorw, krwr;
            public float swcr, sowcr;
            public float[] sw;
            public float[] kro;
            public float[] krw;
            public TLET(float LO, float EO, float TO, float LW, float EW, float TW, float KRORW, float KRWR, float SWCR, float SOWCR)
            {
                lo = LO;
                eo = EO;
                to = TO;
                lw = LW;
                ew = EW;
                tw = TW;
                krorw = KRORW;
                krwr = KRWR;
                swcr = SWCR;
                sowcr = SOWCR;
            }
            public void SendSw(float[] Sw)
            {
                sw = new float[Sw.Count()];
                kro = new float[sw.Count()];
                krw = new float[sw.Count()];
                float Swmin = 1 - swcr - sowcr;
                for (int i = 0; i < sw.Count(); i++)
                {
                    sw[i] = Sw[i];
                    float swn = (sw[i] - swcr) / Swmin;
                    float son = 1 - swn;
                    kro[i] = (float)(krorw * Math.Pow(son, lo) / (Math.Pow(son, lo) + eo * Math.Pow(swn, to)));
                    krw[i] = (float)(krwr * Math.Pow(swn, lw) / (Math.Pow(swn, lw) + ew * Math.Pow(son, tw)));
                }
            }
        }

        private void Nw_TextChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Correlation_Click(object sender, EventArgs e)
        {
            if (!Correlation.Text.Equals("Corey"))
            {
                label1.Text = "No";
                label2.Text = "Nw";
                label3.Visible = false;
                label4.Visible = false;
                label5.Visible = false;
                label6.Visible = false;
                Eo.Visible = false;
                Ew.Visible = false;
                To.Visible = false;
                Tw.Visible = false;
                EoChange.Visible = false;
                EwChange.Visible = false;
                ToChange.Visible = false;
                TwChange.Visible = false;
                Correlation.Text = "Corey";
            }
            else
            {
                label1.Text = "Lo";
                label2.Text = "Lw";
                label3.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label6.Visible = true;
                Eo.Visible = true;
                Ew.Visible = true;
                To.Visible = true;
                Tw.Visible = true;
                EoChange.Visible = true;
                EwChange.Visible = true;
                ToChange.Visible = true;
                TwChange.Visible = true;
                Correlation.Text = "LET";
            }
            if (UseCorey.Checked)
                SendSWOF();
        }

        private void EoChange_Scroll(object sender, EventArgs e)
        {
            Eo.Text = (EoChange.Value * 0.1).ToString();
        }

        private void EwChange_Scroll(object sender, EventArgs e)
        {
            Ew.Text = (0.1 * EwChange.Value).ToString();
        }

        private void ToChange_Scroll(object sender, EventArgs e)
        {
            To.Text = (ToChange.Value * 0.1).ToString();
        }

        private void TwChange_Scroll(object sender, EventArgs e)
        {
            Tw.Text = (TwChange.Value * 0.1).ToString();
        }

        private void Eo_TextChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }

        private void Ew_TextChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }

        private void To_TextChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }

        private void Tw_TextChanged(object sender, EventArgs e)
        {
            SendSWOF();
        }
    }
}
