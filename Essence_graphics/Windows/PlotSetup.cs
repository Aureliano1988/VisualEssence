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
    public partial class PlotSetup : Form
    {
        public PlotSetup(ZedGraph.ZedGraphControl zg)
        {
            InitializeComponent();
            graph = zg;
            XTitle.Text = graph.GraphPane.XAxis.Title.Text;
            XFont.Text = graph.GraphPane.XAxis.Title.FontSpec.Size.ToString();
            XAxesFont.Text = graph.GraphPane.XAxis.Scale.FontSpec.Size.ToString();
            XStep.Text = graph.GraphPane.XAxis.Scale.MajorStep.ToString();// .Step.ToString();
            XMinStep.Text = graph.GraphPane.XAxis.Scale.MinorStep.ToString();// MinorStep.ToString();
            XMin.Text = graph.GraphPane.XAxis.Scale.Min.ToString(); //Min.ToString();
            XMax.Text = graph.GraphPane.XAxis.Scale.Max.ToString();
            XShowGrid.SelectedIndex = graph.GraphPane.XAxis.MajorGrid.IsVisible ? 0 : 1;// IsShowGrid ? 0 : 1;
            XShowMinGrid.SelectedIndex = graph.GraphPane.XAxis.MinorGrid.IsVisible ? 0 : 1;// .IsShowMinorGrid ? 0 : 1;
            XDashOn.Enabled = graph.GraphPane.XAxis.MajorGrid.IsVisible;// IsShowGrid;
            XDashOff.Enabled = graph.GraphPane.XAxis.MajorGrid.IsVisible;// IsShowGrid;
            XDashOn.Text = graph.GraphPane.XAxis.MajorGrid.DashOn.ToString();// GridDashOn.ToString();
            XDashOff.Text = graph.GraphPane.XAxis.MajorGrid.DashOff.ToString();// GridDashOff.ToString();
            XminDashOn.Enabled = graph.GraphPane.XAxis.MinorGrid.IsVisible;// .IsShowMinorGrid;
            XMinDashOff.Enabled = graph.GraphPane.XAxis.MinorGrid.IsVisible;// IsShowMinorGrid;
            XminDashOn.Text = graph.GraphPane.XAxis.MinorGrid.DashOn.ToString();// MinorGridDashOn.ToString();
            XMinDashOff.Text = graph.GraphPane.XAxis.MinorGrid.DashOff.ToString();// MinorGridDashOff.ToString();

            YTitle.Text = graph.GraphPane.YAxis.Title.Text;
            YFont.Text = graph.GraphPane.YAxis.Title.FontSpec.Size.ToString();// .TitleFontSpec.Size.ToString();
            YAxesFont.Text = graph.GraphPane.YAxis.Scale.FontSpec.Size.ToString();
            YStep.Text = graph.GraphPane.YAxis.Scale.MajorStep.ToString();// Step.ToString();
            YMinStep.Text = graph.GraphPane.YAxis.Scale.MinorStep.ToString();// MinorStep.ToString();
            YMin.Text = graph.GraphPane.YAxis.Scale.Min.ToString();
            YMax.Text = graph.GraphPane.YAxis.Scale.Max.ToString();
            YShowGrid.SelectedIndex = graph.GraphPane.YAxis.MajorGrid.IsVisible ? 0 : 1;
            YShowMinGrid.SelectedIndex = graph.GraphPane.YAxis.MinorGrid.IsVisible ? 0 : 1;
            YDashOn.Enabled = graph.GraphPane.YAxis.MajorGrid.IsVisible;
            YDashOff.Enabled = graph.GraphPane.YAxis.MajorGrid.IsVisible;
            YDashOn.Text = graph.GraphPane.YAxis.MajorGrid.DashOn.ToString();
            YDashOff.Text = graph.GraphPane.YAxis.MajorGrid.DashOff.ToString();
            YMinDashOn.Enabled = graph.GraphPane.YAxis.MinorGrid.IsVisible;
            YMinDashOff.Enabled = graph.GraphPane.YAxis.MinorGrid.IsVisible;
            YMinDashOn.Text = graph.GraphPane.YAxis.MinorGrid.DashOn.ToString();
            YMinDashOff.Text = graph.GraphPane.YAxis.MinorGrid.DashOff.ToString();

            ShowTitle.SelectedIndex = (graph.GraphPane.Title.IsVisible) ? 0 : 1;
            Title.Enabled = graph.GraphPane.Title.IsVisible;
            Title.Text = graph.GraphPane.Title.Text;
            TitleFont.Enabled = graph.GraphPane.Title.IsVisible;
            TitleFont.Text = graph.GraphPane.Title.FontSpec.Size.ToString();

            ShowLegend.SelectedIndex = (graph.GraphPane.Legend.IsVisible) ? 0 : 1;
            LegendFont.Enabled = graph.GraphPane.Legend.IsVisible;
            LegendFont.Text = graph.GraphPane.Legend.FontSpec.Size.ToString();

            foreach (ZedGraph.CurveItem Line in graph.GraphPane.CurveList)
            {
                if (Line.IsLine)
                    LineItem.Items.Add(graph.GraphPane.CurveList.IndexOf(Line).ToString() + " - " + Line.Label.Text);
            }
            LineItem.SelectedIndex = 0;

            LinesSettings();

        }
        ZedGraph.ZedGraphControl graph;

        private void button1_Click(object sender, EventArgs e)
        {
            button3_Click(sender, e);

            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {

        }

        private void YShowGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            YDashOn.Enabled = (YShowGrid.SelectedIndex == 0);
            YDashOff.Enabled = (YShowGrid.SelectedIndex == 0);
        }

        private void YShowMinGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            YMinDashOn.Enabled = (YShowMinGrid.SelectedIndex == 0);
            YMinDashOff.Enabled = (YShowMinGrid.SelectedIndex == 0);
        }

        private void XShowGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            XDashOn.Enabled = (XShowGrid.SelectedIndex == 0);
            XDashOff.Enabled = (XShowGrid.SelectedIndex == 0);
        }

        private void XShowMinGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            XminDashOn.Enabled = (XShowMinGrid.SelectedIndex == 0);
            XMinDashOff.Enabled = (XShowMinGrid.SelectedIndex == 0);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            graph.GraphPane.XAxis.Title.Text = XTitle.Text;
            graph.GraphPane.XAxis.Title.IsVisible = (XTitle.Text != "");
            graph.GraphPane.XAxis.Title.FontSpec.Size = (float)Convert.ToDouble(XFont.Text);
            graph.GraphPane.XAxis.Scale.FontSpec.Size = (float)Convert.ToDouble(XAxesFont.Text);
            graph.GraphPane.XAxis.Scale.MajorStep = ((Convert.ToDouble(XStep.Text) > 0) ? Convert.ToDouble(XStep.Text) : 1);
            graph.GraphPane.XAxis.Scale.MinorStep = ((Convert.ToDouble(XMinStep.Text) > 0) ? Convert.ToDouble(XMinStep.Text) : 1);
            graph.GraphPane.XAxis.Scale.Min = Convert.ToDouble(XMin.Text);
            graph.GraphPane.XAxis.Scale.Max = Convert.ToDouble(XMax.Text);
            graph.GraphPane.XAxis.MajorGrid.IsVisible = (XShowGrid.SelectedIndex == 0);
            graph.GraphPane.XAxis.MinorGrid.IsVisible = (XShowMinGrid.SelectedIndex == 0);
            graph.GraphPane.XAxis.MajorGrid.DashOn = (Convert.ToDouble(XDashOn.Text) > 0) ? (float)Convert.ToDouble(XDashOn.Text) : 1;
            graph.GraphPane.XAxis.MajorGrid.DashOff = (Convert.ToDouble(XDashOff.Text) > 0) ? (float)Convert.ToDouble(XDashOff.Text) : 1;
            graph.GraphPane.XAxis.MinorGrid.DashOn = (Convert.ToDouble(XminDashOn.Text) > 0) ? (float)Convert.ToDouble(XminDashOn.Text) : 1;
            graph.GraphPane.XAxis.MinorGrid.DashOff = (Convert.ToDouble(XMinDashOff.Text) > 0) ? (float)Convert.ToDouble(XMinDashOff.Text) : 1;

            graph.GraphPane.YAxis.Title.Text = YTitle.Text;
            graph.GraphPane.YAxis.Title.IsVisible = (YTitle.Text != "");
            graph.GraphPane.YAxis.Title.FontSpec.Size = (Convert.ToDouble(YFont.Text) > 0) ? (float)Convert.ToDouble(YFont.Text) : 1;
            graph.GraphPane.YAxis.Scale.FontSpec.Size = (Convert.ToDouble(YAxesFont.Text) > 0) ? (float)Convert.ToDouble(YAxesFont.Text) : 1;
            graph.GraphPane.YAxis.Scale.MajorStep = (Convert.ToDouble(YStep.Text) > 0) ? Convert.ToDouble(YStep.Text) : 1;
            graph.GraphPane.YAxis.Scale.MinorStep = (Convert.ToDouble(YMinStep.Text) > 0) ? Convert.ToDouble(YMinStep.Text) : 1;
            graph.GraphPane.YAxis.Scale.Min = (Convert.ToDouble(YMin.Text) > 0) ? Convert.ToDouble(YMin.Text) : 1;
            graph.GraphPane.YAxis.Scale.Max = (Convert.ToDouble(YMax.Text) > 0) ? Convert.ToDouble(YMax.Text) : 1;
            graph.GraphPane.YAxis.MajorGrid.IsVisible = (YShowGrid.SelectedIndex == 0);
            graph.GraphPane.YAxis.MinorGrid.IsVisible = (YShowMinGrid.SelectedIndex == 0);
            graph.GraphPane.YAxis.MajorGrid.DashOn = (Convert.ToDouble(YDashOn.Text) > 0) ? (float)Convert.ToDouble(YDashOn.Text) : 1;
            graph.GraphPane.YAxis.MajorGrid.DashOff = (Convert.ToDouble(YDashOff.Text) > 0) ? (float)Convert.ToDouble(YDashOff.Text) : 1;
            graph.GraphPane.YAxis.MinorGrid.DashOn = (Convert.ToDouble(YMinDashOn.Text) > 0) ? (float)Convert.ToDouble(YMinDashOn.Text) : 1;
            graph.GraphPane.YAxis.MinorGrid.DashOff = (Convert.ToDouble(YMinDashOff.Text) > 0) ? (float)Convert.ToDouble(YMinDashOff.Text) : 1;

            ZedGraph.LineItem line = (ZedGraph.LineItem)graph.GraphPane.CurveList[LineItem.SelectedIndex];
            line.Label.Text = ItemTitle.Text;
            line.Line.IsVisible = (ShowLine.SelectedIndex == 0);
            line.Line.Style = (System.Drawing.Drawing2D.DashStyle)LineType.Items[LineType.SelectedIndex];
            line.Line.Width = (Convert.ToDouble(LineWidth.Text) > 0) ? (float)Convert.ToDouble(LineWidth.Text) : 1;
            line.Line.Color = (Color)LineColor.Items[LineColor.SelectedIndex];
            line.Symbol.Type = (ShowPoint.SelectedIndex == 0) ? (SymbolType)PointType.Items[PointType.SelectedIndex] : SymbolType.None;
            line.Symbol.Size = (Convert.ToDouble(PointSize.Text) > 0) ? (float)Convert.ToDouble(PointSize.Text) : 1;
            line.Symbol.Fill.Color = (Color)PointColor.Items[PointColor.SelectedIndex];

            graph.GraphPane.Title.IsVisible = (ShowTitle.SelectedIndex == 0);
            graph.GraphPane.Title.Text = Title.Text;
            graph.GraphPane.Title.FontSpec.Size = (Convert.ToDouble(TitleFont.Text) > 0) ? (float)Convert.ToDouble(TitleFont.Text) : 1;
            graph.GraphPane.Legend.IsVisible = (ShowLegend.SelectedIndex == 0);
            graph.GraphPane.Legend.FontSpec.Size = (Convert.ToDouble(LegendFont.Text) > 0) ? (float)Convert.ToDouble(LegendFont.Text) : 1;

            graph.AxisChange();
            graph.Invalidate();
        }

        private void LinesSettings()
        {
            LineType.Items.Clear();
            LineColor.Items.Clear();
            PointType.Items.Clear();
            PointColor.Items.Clear();

            ZedGraph.LineItem line = (ZedGraph.LineItem)graph.GraphPane.CurveList[LineItem.SelectedIndex];
            ItemTitle.Text = line.Label.Text;
            ShowLine.SelectedIndex = (line.Line.IsVisible) ? 0 : 1;
            LineType.Enabled = line.Line.IsVisible;
            LineWidth.Enabled = LineType.Enabled;
            LineColor.Enabled = LineType.Enabled;
            LineType.Items.Add(System.Drawing.Drawing2D.DashStyle.Custom);
            LineType.Items.Add(System.Drawing.Drawing2D.DashStyle.Dash);
            LineType.Items.Add(System.Drawing.Drawing2D.DashStyle.DashDot);
            LineType.Items.Add(System.Drawing.Drawing2D.DashStyle.DashDotDot);
            LineType.Items.Add(System.Drawing.Drawing2D.DashStyle.Dot);
            LineType.Items.Add(System.Drawing.Drawing2D.DashStyle.Solid);
            LineType.SelectedIndex = LineType.Items.IndexOf(line.Line.Style);
            LineWidth.Text = line.Line.Width.ToString();
            LineColor.Items.Add(Color.Black);
            LineColor.Items.Add(Color.Brown);
            LineColor.Items.Add(Color.DarkBlue);
            LineColor.Items.Add(Color.Blue);
            LineColor.Items.Add(Color.DarkRed);
            LineColor.Items.Add(Color.Red);
            LineColor.Items.Add(Color.Cyan);
            LineColor.Items.Add(Color.Green);
            LineColor.Items.Add(Color.DarkGreen);
            LineColor.Items.Add(Color.Gray);
            LineColor.Items.Add("Custom");
            if (!LineColor.Items.Contains(line.Line.Color)) LineColor.Items.Add(line.Line.Color);
            LineColor.SelectedIndex = LineColor.Items.IndexOf(line.Line.Color);
            ShowPoint.SelectedIndex = (line.Symbol.Type == SymbolType.None) ? 1 : 0;
            PointType.Enabled = (ShowPoint.SelectedIndex == 0);
            PointType.Items.Add(SymbolType.Circle);
            PointType.Items.Add(SymbolType.Default);
            PointType.Items.Add(SymbolType.Diamond);
            PointType.Items.Add(SymbolType.HDash);
            PointType.Items.Add(SymbolType.None);
            PointType.Items.Add(SymbolType.Plus);
            PointType.Items.Add(SymbolType.Square);
            PointType.Items.Add(SymbolType.Star);
            PointType.Items.Add(SymbolType.Triangle);
            PointType.Items.Add(SymbolType.TriangleDown);
            PointType.Items.Add(SymbolType.VDash);
            PointType.Items.Add(SymbolType.XCross);
            PointType.SelectedIndex = PointType.Items.IndexOf(line.Symbol.Type);
            PointSize.Text = line.Symbol.Size.ToString();
            PointSize.Enabled = PointType.Enabled;
            PointColor.Enabled = PointType.Enabled;
            PointColor.Items.Add(Color.Black);
            PointColor.Items.Add(Color.Brown);
            PointColor.Items.Add(Color.DarkBlue);
            PointColor.Items.Add(Color.Blue);
            PointColor.Items.Add(Color.DarkRed);
            PointColor.Items.Add(Color.Red);
            PointColor.Items.Add(Color.Cyan);
            PointColor.Items.Add(Color.Green);
            PointColor.Items.Add(Color.DarkGreen);
            PointColor.Items.Add(Color.Gray);
            PointColor.Items.Add("Custom");

            if (!PointColor.Items.Contains(line.Symbol.Fill.Color)) PointColor.Items.Add(line.Symbol.Fill.Color);

            PointColor.SelectedIndex = PointColor.Items.IndexOf(line.Symbol.Fill.Color);
        }

        private void LineItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            LinesSettings();
        }

        private void ShowPoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            PointType.Enabled = (ShowPoint.SelectedIndex == 0);
            PointSize.Enabled = PointType.Enabled;
            PointColor.Enabled = PointType.Enabled;
        }

        private void LineColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LineColor.Items[LineColor.SelectedIndex].ToString() == "Custom")
            {
                ColorDialog cD = new ColorDialog();
                if (cD.ShowDialog() == DialogResult.OK)
                    if (!LineColor.Items.Contains(cD.Color)) LineColor.Items.Add(cD.Color);
                LineColor.SelectedIndex = LineColor.Items.IndexOf(cD.Color);
            }
        }

        private void ShowLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            LineType.Enabled = (ShowLine.SelectedIndex == 0);
            LineWidth.Enabled = LineType.Enabled;
            LineColor.Enabled = LineType.Enabled;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void ShowTitle_SelectedIndexChanged(object sender, EventArgs e)
        {
            Title.Enabled = ShowTitle.SelectedIndex == 0;
            TitleFont.Enabled = ShowTitle.SelectedIndex == 0;
        }

        private void ShowLegend_SelectedIndexChanged(object sender, EventArgs e)
        {
            LegendFont.Enabled = ShowLegend.SelectedIndex == 0;
        }

        private void PointColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PointColor.Items[PointColor.SelectedIndex].ToString() == "Custom")
            {
                ColorDialog cD = new ColorDialog();
                if (cD.ShowDialog() == DialogResult.OK)
                    if (!PointColor.Items.Contains(cD.Color)) PointColor.Items.Add(cD.Color);
                PointColor.SelectedIndex = PointColor.Items.IndexOf(cD.Color);
            }
        }

        private void LegendFont_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
