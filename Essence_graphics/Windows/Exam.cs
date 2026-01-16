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
using Excel = Microsoft.Office.Interop.Excel;

namespace Essence_graphics.Windows
{
    public partial class Exam : Form
    {
        public Exam(CStorage Storage, CStorage.CVector vectors)
        {
            InitializeComponent();
            storage = Storage;
            Vectors = vectors;
        }

        #region Params
        CStorage storage;
        CStorage.CVector Vectors;
        System.Drawing.Point prevlock;
        System.Drawing.Size prevsize;
        ZedGraph.ZedGraphControl graph;
        bool IsSign = true;
        public double ord = 0.1;
        public double otd = 0.1;
        public double wrd = 0.1;
        public double wtd = 0.1;
        public double wcd = 0.1;
        public double bhd = 0.1;

        public string Last1 = "WOPT";
        public string Last2 = "WWPT";
        public string Last3 = "WWCT";
        public string Last4 = "WBHP";
        public string Period1 = "WOPR";
        public string Period2 = "WWPR";
        public string Period3 = "WWCT";
        public string Period4 = "WBHP";

        public int period = 12;
        double max = 0;
        public double fraction = 0.5;
        bool IsXaxisFull = false;
        bool IsYaxisFull = false;
        double[,] XAxisVal;
        double[,] YAxisVal;

        double usd = 0.1;

        int wellindex = -999;

        float XSignSc = 0.05f;
        float YSignSc = 0.05f;

        List<CProperty> prop = new List<CProperty>();
        #endregion

        private string HeaderText(string word)
        {
            switch (word)
            {
                case "WOPT":
                    return "Oil Total";
                case "WWPT":
                    return "Water Total";
                case "WLPT":
                    return "Liquid Total";
                case "WWCT":
                    return "Water Cut";
                case "WBHP":
                    return "BHP";
                case "WOPR":
                    return "Oil Rate";
                case "WWPR":
                    return "Water Rate";
                case "WLPR":
                    return "Liquid Rate";
                default:
                    return "Some Vector";
            }
        }

        public void Exam_Load(object sender, EventArgs e)
        {
            Text = storage.MF.comboBox1.SelectedItem.ToString();
            GridWells.ColumnCount = 9;
            GridWells.RowCount = storage.Wells.Count;

            GridWells.VirtualMode = false;
            GridWells.Columns[0].Name = HeaderText(Last1);
            GridWells.Columns[1].Name = HeaderText(Last2);
            GridWells.Columns[2].Name = HeaderText(Last3);
            GridWells.Columns[3].Name = HeaderText(Last4);
            GridWells.Columns[4].Name = HeaderText(Period1) + " period";
            GridWells.Columns[5].Name = HeaderText(Period2) + " period";
            GridWells.Columns[6].Name = HeaderText(Period3) + " period";
            GridWells.Columns[7].Name = HeaderText(Period4) + " period";
            GridWells.Columns[8].Name = "Total";

            GridWells.Columns[0].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[1].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[2].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[3].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[4].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[5].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[6].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[7].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[8].Width = (int)(tabPage1.Width / 10);

            WellExam.ColumnCount = 1;
            WellExam.RowCount = 9;

            WellExam.Rows[0].HeaderCell.Value = Last1;
            WellExam.Rows[1].HeaderCell.Value = Last2;
            WellExam.Rows[2].HeaderCell.Value = Last3;
            WellExam.Rows[3].HeaderCell.Value = Last4;
            WellExam.Rows[4].HeaderCell.Value = Period1;
            WellExam.Rows[5].HeaderCell.Value = Period2;
            WellExam.Rows[6].HeaderCell.Value = Period3;
            WellExam.Rows[7].HeaderCell.Value = Period4;
            WellExam.Rows[8].HeaderCell.Value = "Value";

            WellExam.Rows[0].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[1].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[2].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[3].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[4].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[5].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[6].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[7].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[8].Height = (int)(tabPage3.Height / 10);

            WellExam.Columns[0].HeaderText = "Params";
            //WellExam.AutoResizeRows();
            WellExam.AutoResizeRowHeadersWidth(DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders);

            //WellExam.Columns[0].Width = (int)(WellExam.Width / 3);

            XAxisVal = new double[storage.Wells.Count, Vectors.PARAMS.Count];
            YAxisVal = new double[storage.Wells.Count, Vectors.PARAMS.Count];

            XaxisCP.Items.AddRange(Vectors.WellKeywords.ToArray<string>());
            YAxisCP.Items.AddRange(Vectors.WellKeywords.ToArray<string>());
            Delta.Text = usd.ToString();
            foreach (object item in storage.MF.comboBox1.Items)
            {
                Start.Items.Add(item);
                End.Items.Add(item);
            }

            //Start.SelectedIndex = Start.Items.Count - period + 1;
            //End.SelectedIndex = End.Items.Count - 1;

            XaxisCP.SelectedIndex = 0;// XaxisCP.Items.IndexOf("WBP9");
            YAxisCP.SelectedIndex = 0;// YAxisCP.Items.IndexOf("WTHPH");

            SendXaxisValues();
            SendYaxisValues();

            //UserCPType.SelectedIndex = 0;

            UserCP.GraphPane.Title.Text = Text;
            UserCP.GraphPane.Title.IsVisible = true;
            UserCP.GraphPane.XAxis.MajorGrid.IsVisible = true;
            UserCP.GraphPane.XAxis.MinorGrid.IsVisible = true;
            UserCP.GraphPane.XAxis.MajorGrid.DashOn = 5;
            UserCP.GraphPane.XAxis.MajorGrid.DashOff = 2;
            UserCP.GraphPane.XAxis.MinorGrid.DashOn = 2;
            UserCP.GraphPane.XAxis.MinorGrid.DashOff = 1;
            UserCP.GraphPane.YAxis.MajorGrid.IsVisible = true;
            UserCP.GraphPane.YAxis.MinorGrid.IsVisible = true;
            UserCP.GraphPane.YAxis.MajorGrid.DashOn = 5;
            UserCP.GraphPane.YAxis.MajorGrid.DashOff = 2;
            UserCP.GraphPane.YAxis.MinorGrid.DashOn = 2;
            UserCP.GraphPane.YAxis.MinorGrid.DashOff = 1;
            UserCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            UserCP.GraphPane.YAxis.Tag = YSignSc.ToString();

            for (int i = 0; i < storage.Wells.Count; i++)
            {
                if (storage.Wells[i].InFilter)
                {
                    GridWells.Rows[i].HeaderCell.Value = storage.Wells[i].Name;
                    WellList.Items.Add(storage.Wells[i].Name);
                }
            }

            ORCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            ORCP.GraphPane.YAxis.Tag = YSignSc.ToString();
            OTCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            OTCP.GraphPane.YAxis.Tag = YSignSc.ToString();
            WRCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            WRCP.GraphPane.YAxis.Tag = YSignSc.ToString();
            WTCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            WTCP.GraphPane.YAxis.Tag = YSignSc.ToString();
            WCCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            WCCP.GraphPane.YAxis.Tag = YSignSc.ToString();
            BCP.GraphPane.XAxis.Tag = XSignSc.ToString();
            BCP.GraphPane.YAxis.Tag = YSignSc.ToString();

            foreach (DataGridViewColumn column in GridWells.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            WellExam.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

            WellList.SelectedIndex = 0;

            GridWells.AutoResizeRowHeadersWidth(DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders);

            #region Axes
            ORCP.GraphPane.XAxis.Title.Text = "Calculated";
            OTCP.GraphPane.XAxis.Title.Text = "Calculated";
            WRCP.GraphPane.XAxis.Title.Text = "Calculated";
            WTCP.GraphPane.XAxis.Title.Text = "Calculated";
            WCCP.GraphPane.XAxis.Title.Text = "Calculated";
            BCP.GraphPane.XAxis.Title.Text = "Calculated";

            ORCP.GraphPane.YAxis.Title.Text = "History";
            OTCP.GraphPane.YAxis.Title.Text = "History";
            WRCP.GraphPane.YAxis.Title.Text = "History";
            WTCP.GraphPane.YAxis.Title.Text = "History";
            WCCP.GraphPane.YAxis.Title.Text = "History";
            BCP.GraphPane.YAxis.Title.Text = "History";

            ORCP.GraphPane.XAxis.Title.IsVisible = true;
            OTCP.GraphPane.XAxis.Title.IsVisible = true;
            WRCP.GraphPane.XAxis.Title.IsVisible = true;
            WTCP.GraphPane.XAxis.Title.IsVisible = true;
            WCCP.GraphPane.XAxis.Title.IsVisible = true;
            BCP.GraphPane.XAxis.Title.IsVisible = true;

            ORCP.GraphPane.YAxis.Title.IsVisible = true;
            OTCP.GraphPane.YAxis.Title.IsVisible = true;
            WRCP.GraphPane.YAxis.Title.IsVisible = true;
            WTCP.GraphPane.YAxis.Title.IsVisible = true;
            WCCP.GraphPane.YAxis.Title.IsVisible = true;
            BCP.GraphPane.YAxis.Title.IsVisible = true;

            ORCP.GraphPane.Title.IsVisible = true;
            OTCP.GraphPane.Title.IsVisible = true;
            WRCP.GraphPane.Title.IsVisible = true;
            WTCP.GraphPane.Title.IsVisible = true;
            WCCP.GraphPane.Title.IsVisible = true;
            BCP.GraphPane.Title.IsVisible = true;

            ORCP.GraphPane.Title.Text = HeaderText(Period1) + Text;
            OTCP.GraphPane.Title.Text = HeaderText(Last1) + Text;
            WRCP.GraphPane.Title.Text = HeaderText(Period2) + Text;
            WTCP.GraphPane.Title.Text = HeaderText(Last2) + Text;
            WCCP.GraphPane.Title.Text = HeaderText(Last3) + Text;
            BCP.GraphPane.Title.Text = HeaderText(Last4) + Text;

            ORCP.GraphPane.XAxis.MajorGrid.IsVisible = true;
            OTCP.GraphPane.XAxis.MajorGrid.IsVisible = true;
            WRCP.GraphPane.XAxis.MajorGrid.IsVisible = true;
            WTCP.GraphPane.XAxis.MajorGrid.IsVisible = true;
            WCCP.GraphPane.XAxis.MajorGrid.IsVisible = true;
            BCP.GraphPane.XAxis.MajorGrid.IsVisible = true;

            ORCP.GraphPane.XAxis.MinorGrid.IsVisible = true;
            OTCP.GraphPane.XAxis.MinorGrid.IsVisible = true;
            WRCP.GraphPane.XAxis.MinorGrid.IsVisible = true;
            WTCP.GraphPane.XAxis.MinorGrid.IsVisible = true;
            WCCP.GraphPane.XAxis.MinorGrid.IsVisible = true;
            BCP.GraphPane.XAxis.MinorGrid.IsVisible = true;

            ORCP.GraphPane.XAxis.MajorGrid.DashOn = 5;
            OTCP.GraphPane.XAxis.MajorGrid.DashOn = 5;
            WRCP.GraphPane.XAxis.MajorGrid.DashOn = 5;
            WTCP.GraphPane.XAxis.MajorGrid.DashOn = 5;
            WCCP.GraphPane.XAxis.MajorGrid.DashOn = 5;
            BCP.GraphPane.XAxis.MajorGrid.DashOn = 5;

            ORCP.GraphPane.XAxis.MajorGrid.DashOff = 2;
            OTCP.GraphPane.XAxis.MajorGrid.DashOff = 2;
            WRCP.GraphPane.XAxis.MajorGrid.DashOff = 2;
            WTCP.GraphPane.XAxis.MajorGrid.DashOff = 2;
            WCCP.GraphPane.XAxis.MajorGrid.DashOff = 2;
            BCP.GraphPane.XAxis.MajorGrid.DashOff = 2;

            ORCP.GraphPane.XAxis.MinorGrid.DashOn = 2;
            OTCP.GraphPane.XAxis.MinorGrid.DashOn = 2;
            WRCP.GraphPane.XAxis.MinorGrid.DashOn = 2;
            WTCP.GraphPane.XAxis.MinorGrid.DashOn = 2;
            WCCP.GraphPane.XAxis.MinorGrid.DashOn = 2;
            BCP.GraphPane.XAxis.MinorGrid.DashOn = 2;

            ORCP.GraphPane.XAxis.MinorGrid.DashOff = 1;
            OTCP.GraphPane.XAxis.MinorGrid.DashOff = 1;
            WRCP.GraphPane.XAxis.MinorGrid.DashOff = 1;
            WTCP.GraphPane.XAxis.MinorGrid.DashOff = 1;
            WCCP.GraphPane.XAxis.MinorGrid.DashOff = 1;
            BCP.GraphPane.XAxis.MinorGrid.DashOff = 1;

            ORCP.GraphPane.YAxis.MajorGrid.IsVisible = true;
            OTCP.GraphPane.YAxis.MajorGrid.IsVisible = true;
            WRCP.GraphPane.YAxis.MajorGrid.IsVisible = true;
            WTCP.GraphPane.YAxis.MajorGrid.IsVisible = true;
            WCCP.GraphPane.YAxis.MajorGrid.IsVisible = true;
            BCP.GraphPane.YAxis.MajorGrid.IsVisible = true;

            ORCP.GraphPane.YAxis.MinorGrid.IsVisible = true;
            OTCP.GraphPane.YAxis.MinorGrid.IsVisible = true;
            WRCP.GraphPane.YAxis.MinorGrid.IsVisible = true;
            WTCP.GraphPane.YAxis.MinorGrid.IsVisible = true;
            WCCP.GraphPane.YAxis.MinorGrid.IsVisible = true;
            BCP.GraphPane.YAxis.MinorGrid.IsVisible = true;

            ORCP.GraphPane.YAxis.MajorGrid.DashOn = 5;
            OTCP.GraphPane.YAxis.MajorGrid.DashOn = 5;
            WRCP.GraphPane.YAxis.MajorGrid.DashOn = 5;
            WTCP.GraphPane.YAxis.MajorGrid.DashOn = 5;
            WCCP.GraphPane.YAxis.MajorGrid.DashOn = 5;
            BCP.GraphPane.YAxis.MajorGrid.DashOn = 5;

            ORCP.GraphPane.YAxis.MajorGrid.DashOff = 2;
            OTCP.GraphPane.YAxis.MajorGrid.DashOff = 2;
            WRCP.GraphPane.YAxis.MajorGrid.DashOff = 2;
            WTCP.GraphPane.YAxis.MajorGrid.DashOff = 2;
            WCCP.GraphPane.YAxis.MajorGrid.DashOff = 2;
            BCP.GraphPane.YAxis.MajorGrid.DashOff = 2;

            ORCP.GraphPane.YAxis.MinorGrid.DashOn = 2;
            OTCP.GraphPane.YAxis.MinorGrid.DashOn = 2;
            WRCP.GraphPane.YAxis.MinorGrid.DashOn = 2;
            WTCP.GraphPane.YAxis.MinorGrid.DashOn = 2;
            WCCP.GraphPane.YAxis.MinorGrid.DashOn = 2;
            BCP.GraphPane.YAxis.MinorGrid.DashOn = 2;

            ORCP.GraphPane.YAxis.MinorGrid.DashOff = 1;
            OTCP.GraphPane.YAxis.MinorGrid.DashOff = 1;
            WRCP.GraphPane.YAxis.MinorGrid.DashOff = 1;
            WTCP.GraphPane.YAxis.MinorGrid.DashOff = 1;
            WCCP.GraphPane.YAxis.MinorGrid.DashOff = 1;
            BCP.GraphPane.YAxis.MinorGrid.DashOff = 1;

            //
            // WellExam
            //

            oilall.GraphPane.XAxis.Type = AxisType.Date;
            oilperiod.GraphPane.XAxis.Type = AxisType.Date;
            wctall.GraphPane.XAxis.Type = AxisType.Date;
            wctperiod.GraphPane.XAxis.Type = AxisType.Date;
            bhpall.GraphPane.XAxis.Type = AxisType.Date;
            bhpperiod.GraphPane.XAxis.Type = AxisType.Date;

            oilall.GraphPane.XAxis.Title.Text = "Date";
            oilperiod.GraphPane.XAxis.Title.Text = "Date";
            wctall.GraphPane.XAxis.Title.Text = "Date";
            wctperiod.GraphPane.XAxis.Title.Text = "Date";
            bhpall.GraphPane.XAxis.Title.Text = "Date";
            bhpperiod.GraphPane.XAxis.Title.Text = "Date";

            oilall.GraphPane.YAxis.Title.Text = "";
            oilperiod.GraphPane.YAxis.Title.Text = "";
            wctall.GraphPane.YAxis.Title.Text = "";
            wctperiod.GraphPane.YAxis.Title.Text = "";
            bhpall.GraphPane.YAxis.Title.Text = "";
            bhpperiod.GraphPane.YAxis.Title.Text = "";

            oilall.GraphPane.XAxis.Title.IsVisible = true;
            oilperiod.GraphPane.XAxis.Title.IsVisible = true;
            wctall.GraphPane.XAxis.Title.IsVisible = true;
            wctperiod.GraphPane.XAxis.Title.IsVisible = true;
            bhpall.GraphPane.XAxis.Title.IsVisible = true;
            bhpperiod.GraphPane.XAxis.Title.IsVisible = true;

            oilall.GraphPane.YAxis.Title.IsVisible = false;
            oilperiod.GraphPane.YAxis.Title.IsVisible = false;
            wctall.GraphPane.YAxis.Title.IsVisible = false;
            wctperiod.GraphPane.YAxis.Title.IsVisible = false;
            bhpall.GraphPane.YAxis.Title.IsVisible = false;
            bhpperiod.GraphPane.YAxis.Title.IsVisible = false;

            oilall.GraphPane.Title.IsVisible = true;
            oilperiod.GraphPane.Title.IsVisible = true;
            wctall.GraphPane.Title.IsVisible = true;
            wctperiod.GraphPane.Title.IsVisible = true;
            bhpall.GraphPane.Title.IsVisible = true;
            bhpperiod.GraphPane.Title.IsVisible = true;

            oilall.GraphPane.Title.Text = HeaderText(Last1);
            oilperiod.GraphPane.Title.Text = HeaderText(Period1);
            wctall.GraphPane.Title.Text = HeaderText(Last3);
            wctperiod.GraphPane.Title.Text = HeaderText(Period3);
            bhpall.GraphPane.Title.Text = HeaderText(Last4);
            bhpperiod.GraphPane.Title.Text = HeaderText(Period4);

            oilall.GraphPane.XAxis.MajorGrid.IsVisible = true;
            oilperiod.GraphPane.XAxis.MajorGrid.IsVisible = true;
            wctall.GraphPane.XAxis.MajorGrid.IsVisible = true;
            wctperiod.GraphPane.XAxis.MajorGrid.IsVisible = true;
            bhpall.GraphPane.XAxis.MajorGrid.IsVisible = true;
            bhpperiod.GraphPane.XAxis.MajorGrid.IsVisible = true;

            oilall.GraphPane.XAxis.MinorGrid.IsVisible = true;
            oilperiod.GraphPane.XAxis.MinorGrid.IsVisible = true;
            wctall.GraphPane.XAxis.MinorGrid.IsVisible = true;
            wctperiod.GraphPane.XAxis.MinorGrid.IsVisible = true;
            bhpall.GraphPane.XAxis.MinorGrid.IsVisible = true;
            bhpperiod.GraphPane.XAxis.MinorGrid.IsVisible = true;

            oilall.GraphPane.XAxis.MajorGrid.DashOn = 5;
            oilperiod.GraphPane.XAxis.MajorGrid.DashOn = 5;
            wctall.GraphPane.XAxis.MajorGrid.DashOn = 5;
            wctperiod.GraphPane.XAxis.MajorGrid.DashOn = 5;
            bhpall.GraphPane.XAxis.MajorGrid.DashOn = 5;
            bhpperiod.GraphPane.XAxis.MajorGrid.DashOn = 5;

            oilall.GraphPane.XAxis.MajorGrid.DashOff = 2;
            oilperiod.GraphPane.XAxis.MajorGrid.DashOff = 2;
            wctall.GraphPane.XAxis.MajorGrid.DashOff = 2;
            wctperiod.GraphPane.XAxis.MajorGrid.DashOff = 2;
            bhpall.GraphPane.XAxis.MajorGrid.DashOff = 2;
            bhpperiod.GraphPane.XAxis.MajorGrid.DashOff = 2;

            oilall.GraphPane.XAxis.MinorGrid.DashOn = 2;
            oilperiod.GraphPane.XAxis.MinorGrid.DashOn = 2;
            wctall.GraphPane.XAxis.MinorGrid.DashOn = 2;
            wctperiod.GraphPane.XAxis.MinorGrid.DashOn = 2;
            bhpall.GraphPane.XAxis.MinorGrid.DashOn = 2;
            bhpperiod.GraphPane.XAxis.MinorGrid.DashOn = 2;

            oilall.GraphPane.XAxis.MinorGrid.DashOff = 1;
            oilperiod.GraphPane.XAxis.MinorGrid.DashOff = 1;
            wctall.GraphPane.XAxis.MinorGrid.DashOff = 1;
            wctperiod.GraphPane.XAxis.MinorGrid.DashOff = 1;
            bhpall.GraphPane.XAxis.MinorGrid.DashOff = 1;
            bhpperiod.GraphPane.XAxis.MinorGrid.DashOff = 1;

            oilall.GraphPane.YAxis.MajorGrid.IsVisible = true;
            oilperiod.GraphPane.YAxis.MajorGrid.IsVisible = true;
            wctall.GraphPane.YAxis.MajorGrid.IsVisible = true;
            wctperiod.GraphPane.YAxis.MajorGrid.IsVisible = true;
            bhpall.GraphPane.YAxis.MajorGrid.IsVisible = true;
            bhpperiod.GraphPane.YAxis.MajorGrid.IsVisible = true;

            oilall.GraphPane.YAxis.MinorGrid.IsVisible = true;
            oilperiod.GraphPane.YAxis.MinorGrid.IsVisible = true;
            wctall.GraphPane.YAxis.MinorGrid.IsVisible = true;
            wctperiod.GraphPane.YAxis.MinorGrid.IsVisible = true;
            bhpall.GraphPane.YAxis.MinorGrid.IsVisible = true;
            bhpperiod.GraphPane.YAxis.MinorGrid.IsVisible = true;

            oilall.GraphPane.YAxis.MajorGrid.DashOn = 5;
            oilperiod.GraphPane.YAxis.MajorGrid.DashOn = 5;
            wctall.GraphPane.YAxis.MajorGrid.DashOn = 5;
            wctperiod.GraphPane.YAxis.MajorGrid.DashOn = 5;
            bhpall.GraphPane.YAxis.MajorGrid.DashOn = 5;
            bhpperiod.GraphPane.YAxis.MajorGrid.DashOn = 5;

            oilall.GraphPane.YAxis.MajorGrid.DashOff = 2;
            oilperiod.GraphPane.YAxis.MajorGrid.DashOff = 2;
            wctall.GraphPane.YAxis.MajorGrid.DashOff = 2;
            wctperiod.GraphPane.YAxis.MajorGrid.DashOff = 2;
            bhpall.GraphPane.YAxis.MajorGrid.DashOff = 2;
            bhpperiod.GraphPane.YAxis.MajorGrid.DashOff = 2;

            oilall.GraphPane.YAxis.MinorGrid.DashOn = 2;
            oilperiod.GraphPane.YAxis.MinorGrid.DashOn = 2;
            wctall.GraphPane.YAxis.MinorGrid.DashOn = 2;
            wctperiod.GraphPane.YAxis.MinorGrid.DashOn = 2;
            bhpall.GraphPane.YAxis.MinorGrid.DashOn = 2;
            bhpperiod.GraphPane.YAxis.MinorGrid.DashOn = 2;

            oilall.GraphPane.YAxis.MinorGrid.DashOff = 1;
            oilperiod.GraphPane.YAxis.MinorGrid.DashOff = 1;
            wctall.GraphPane.YAxis.MinorGrid.DashOff = 1;
            wctperiod.GraphPane.YAxis.MinorGrid.DashOff = 1;
            bhpall.GraphPane.YAxis.MinorGrid.DashOff = 1;
            bhpperiod.GraphPane.YAxis.MinorGrid.DashOff = 1;

            DateTime mindate = Vectors.STARTDATE.Date;
            DateTime maxdate = Vectors.STARTDATE.AddDays(Vectors.PARAMS[Vectors.NTIME - 1][0]).Date;

            oilall.GraphPane.XAxis.Scale.Min = new XDate(mindate);
            oilall.GraphPane.XAxis.Scale.Max = new XDate(maxdate);
            wctall.GraphPane.XAxis.Scale.Min = new XDate(mindate);
            wctall.GraphPane.XAxis.Scale.Max = new XDate(maxdate);
            bhpall.GraphPane.XAxis.Scale.Min = new XDate(mindate);
            bhpall.GraphPane.XAxis.Scale.Max = new XDate(maxdate);

            #endregion

            SendValuesCP();

            WellListGraph();

            PlotUserCP();

            Exam_Resize(sender, e);
        }

        private void Exam_Resize(object sender, EventArgs e)
        {
            if (GridWells.ColumnCount == 0) return;

            GridWells.Columns[0].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[1].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[2].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[3].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[4].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[5].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[6].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[7].Width = (int)(tabPage1.Width / 10);
            GridWells.Columns[8].Width = (int)(tabPage1.Width / 10);

            ORCP.Location = new System.Drawing.Point(15, 15);
            OTCP.Location = new System.Drawing.Point(15, (int)(this.tabPage2.Height / 2));

            WRCP.Location = new System.Drawing.Point((int)(this.tabPage2.Width / 3), 15);
            WTCP.Location = new System.Drawing.Point((int)(this.tabPage2.Width / 3), (int)(this.tabPage2.Height / 2));

            WCCP.Location = new System.Drawing.Point((int)(2 * this.tabPage2.Width / 3), 15);
            BCP.Location = new System.Drawing.Point((int)(2 * this.tabPage2.Width / 3), (int)(this.tabPage2.Height / 2));

            ORCP.Width = (int)(tabPage2.Width / 3);
            OTCP.Width = (int)(tabPage2.Width / 3);
            WRCP.Width = (int)(tabPage2.Width / 3);
            WTCP.Width = (int)(tabPage2.Width / 3);
            WCCP.Width = (int)(tabPage2.Width / 3);
            BCP.Width = (int)(tabPage2.Width / 3);

            ORCP.Height = (int)(tabPage2.Height / 2);
            OTCP.Height = (int)(tabPage2.Height / 2);
            WRCP.Height = (int)(tabPage2.Height / 2);
            WTCP.Height = (int)(tabPage2.Height / 2);
            WCCP.Height = (int)(tabPage2.Height / 2);
            BCP.Height = (int)(tabPage2.Height / 2);

            oilall.Height = (int)(tabPage3.Height / 2);
            oilperiod.Height = (int)(tabPage3.Height / 2);
            wctall.Height = (int)(tabPage3.Height / 2);
            wctperiod.Height = (int)(tabPage3.Height / 2);
            bhpall.Height = (int)(tabPage3.Height / 2);
            bhpperiod.Height = (int)(tabPage3.Height / 2);

            oilall.Width = (int)((tabPage3.Width - WellExam.Width) / 3);
            oilperiod.Width = (int)((tabPage3.Width - WellExam.Width) / 3);
            wctall.Width = (int)((tabPage3.Width - WellExam.Width) / 3);
            wctperiod.Width = (int)((tabPage3.Width - WellExam.Width) / 3);
            bhpall.Width = (int)((tabPage3.Width - WellExam.Width) / 3);
            bhpperiod.Width = (int)((tabPage3.Width - WellExam.Width) / 3);

            oilall.Location = new System.Drawing.Point(WellExam.Width, (int)(tabPage3.Height / 2));
            oilperiod.Location = new System.Drawing.Point(WellExam.Width, 15);
            wctall.Location = new System.Drawing.Point(WellExam.Width + oilall.Width, (int)(tabPage3.Height / 2));
            wctperiod.Location = new System.Drawing.Point(WellExam.Width + oilall.Width, 15);
            bhpall.Location = new System.Drawing.Point(WellExam.Width + oilall.Width + wctall.Width, (int)(tabPage3.Height / 2));
            bhpperiod.Location = new System.Drawing.Point(WellExam.Width + oilall.Width + wctall.Width, 15);

            UserCP.Width = tabPage4.Width - XaxisCP.Width;
            UserCP.Height = tabPage4.Height;

            /*
            ORCP.AxisChange();
            ORCP.Invalidate();
            OTCP.AxisChange();
            OTCP.Invalidate();
            WRCP.AxisChange();
            WRCP.Invalidate();
            WTCP.AxisChange();
            WTCP.Invalidate();
            WCCP.AxisChange();
            WCCP.Invalidate();
            BCP.AxisChange();
            BCP.Invalidate();
            */

            WellExam.Height = tabPage3.Height - WellList.Height;

            WellExam.Rows[0].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[1].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[2].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[3].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[4].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[5].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[6].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[7].Height = (int)(tabPage3.Height / 10);
            WellExam.Rows[8].Height = (int)(tabPage3.Height / 10);
        }

        public void SendValuesCP()
        {
            ORCP.GraphPane.Title.Text = HeaderText(Period1) + " " + Text;
            OTCP.GraphPane.Title.Text = HeaderText(Last1) + " " + Text;
            WRCP.GraphPane.Title.Text = HeaderText(Period2) + " " + Text;
            WTCP.GraphPane.Title.Text = HeaderText(Last2) + " " + Text;
            WCCP.GraphPane.Title.Text = HeaderText(Last3) + " " + Text;
            BCP.GraphPane.Title.Text = HeaderText(Last4) + " " + Text;

            GridWells.VirtualMode = false;
            PointPairList or = new PointPairList();
            PointPairList ot = new PointPairList();
            PointPairList wr = new PointPairList();
            PointPairList wt = new PointPairList();
            PointPairList wc = new PointPairList();
            PointPairList bhp = new PointPairList();

            ORCP.GraphPane.CurveList.Clear();
            OTCP.GraphPane.CurveList.Clear();
            WRCP.GraphPane.CurveList.Clear();
            WTCP.GraphPane.CurveList.Clear();
            WCCP.GraphPane.CurveList.Clear();
            BCP.GraphPane.CurveList.Clear();

            ORCP.GraphPane.GraphObjList.Clear();
            OTCP.GraphPane.GraphObjList.Clear();
            WRCP.GraphPane.GraphObjList.Clear();
            WTCP.GraphPane.GraphObjList.Clear();
            WCCP.GraphPane.GraphObjList.Clear();
            BCP.GraphPane.GraphObjList.Clear();

            double maxor = 0;
            double maxwr = 0;
            double maxot = 0;
            double maxwt = 0;
            double maxbhp = 0;
            //int step = Math.Min(Vectors.PARAMS.Count - 1, storage.MF.comboBox1.SelectedIndex);
            int step = Math.Min(Vectors.PARAMS.Count - 1, Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString()));

            #region Determine values
            foreach (CStorage.CWell well in storage.Wells)
            {
                if (!well.InFilter) continue;

                or.Add(Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Period1)], Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Period1 + "H")]);
                or[or.Count - 1].Tag = well.Name;
                ot.Add(Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last1)], Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last1 + "H")]);
                ot[ot.Count - 1].Tag = well.Name;
                wr.Add(Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Period2)], Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Period2 + "H")]);
                wr[wr.Count - 1].Tag = well.Name;
                wt.Add(Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last2)], Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last2 + "H")]);
                wt[wt.Count - 1].Tag = well.Name;
                wc.Add(Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last3)], Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last3 + "H")]);
                wc[wc.Count - 1].Tag = well.Name;
                bhp.Add(Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last4)], Vectors.PARAMS[step][Vectors.IndexOfWord(well.Name, Last4 + "H")]);
                bhp[bhp.Count - 1].Tag = well.Name;

                double otdelta = (ot[ot.Count - 1].Y != 0) ? (ot[ot.Count - 1].X - ot[ot.Count - 1].Y) / ot[ot.Count - 1].Y : 0;
                double wtdelta = (wt[wt.Count - 1].Y != 0) ? (wt[wt.Count - 1].X - wt[wt.Count - 1].Y) / wt[wt.Count - 1].Y : 0;
                double wcdelta = (wc[wc.Count - 1].Y != 0) ? (wc[wc.Count - 1].X - wc[wc.Count - 1].Y) : 0;
                double bhdelta = (bhp[bhp.Count - 1].Y * bhp[bhp.Count - 1].X != 0) ? (bhp[bhp.Count - 1].X - bhp[bhp.Count - 1].Y) / bhp[bhp.Count - 1].Y : 0;

                double ordelta = 0;
                double wrdelta = 0;
                double wcperiod = 0;
                double bhperiod = 0;
                int pointor = 0;
                int pointwr = 0;
                int pointwc = 0;
                int pointbh = 0;
                double est, hist, delta;
                for (int i = Math.Max(step - period + 1, 0); i <= step; i++)
                {
                    est = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period1)];
                    hist = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period1 + "H")];
                    delta = (hist == 0) ? 0 : Math.Abs(est - hist) / hist;
                    if (hist != 0)
                    {
                        pointor++;
                        ordelta = (delta > ord) ? ordelta : ordelta + 1;
                    }
                    est = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period2)];
                    hist = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period2 + "H")];
                    delta = (hist == 0) ? 0 : Math.Abs(est - hist) / hist;
                    if (hist != 0)
                    {
                        pointwr++;
                        wrdelta = (delta > wrd) ? wrdelta : ordelta + 1;
                    }
                    est = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period3)];
                    hist = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period3 + "H")];
                    delta = (hist == 0) ? 0 : Math.Abs(est - hist);
                    if (hist != 0)
                    {
                        pointwc++;
                        wcperiod = (delta > wcd) ? wcperiod : wcperiod + 1;
                    }
                    est = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period4)];
                    hist = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period4 + "H")];
                    delta = (hist * est == 0) ? 0 : Math.Abs(est - hist) / hist;
                    if (hist * est != 0)
                    {
                        pointbh++;
                        bhperiod = (delta > bhd) ? bhperiod : bhperiod + 1;
                    }
                }
                ordelta = (pointor > 0) ? ordelta / pointor : 1;
                wrdelta = (pointwr > 0) ? wrdelta / pointwr : 1;
                wcperiod = (pointwc > 0) ? wcperiod / pointwc : 1;
                bhperiod = (pointbh > 0) ? bhperiod / pointbh : 1;

                int indexwell = storage.Wells.IndexOf(well);

                int count = 0;

                GridWells.Rows[indexwell].Cells[0].Value = (double.IsNaN(otdelta)) ? 0 : Math.Round(otdelta * 100, 2);
                GridWells.Rows[indexwell].Cells[1].Value = (double.IsNaN(wtdelta)) ? 0 : Math.Round(wtdelta * 100, 2);
                GridWells.Rows[indexwell].Cells[2].Value = (double.IsNaN(wcdelta)) ? 0 : Math.Round(wcdelta * 100, 2);
                GridWells.Rows[indexwell].Cells[3].Value = (double.IsNaN(bhdelta)) ? 0 : Math.Round(bhdelta * 100, 2);
                GridWells.Rows[indexwell].Cells[4].Value = (double.IsNaN(ordelta)) ? 0 : Math.Round(ordelta * 100, 2);
                GridWells.Rows[indexwell].Cells[5].Value = (double.IsNaN(wrdelta)) ? 0 : Math.Round(wrdelta * 100, 2);
                GridWells.Rows[indexwell].Cells[6].Value = (double.IsNaN(wcperiod)) ? 0 : Math.Round(wcperiod * 100, 2);
                GridWells.Rows[indexwell].Cells[7].Value = (double.IsNaN(bhperiod)) ? 0 : Math.Round(bhperiod * 100, 2);

                WellExam.Rows[0].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[0].Value;
                WellExam.Rows[1].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[1].Value;
                WellExam.Rows[2].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[2].Value;
                WellExam.Rows[3].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[3].Value;
                WellExam.Rows[4].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[4].Value;
                WellExam.Rows[5].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[5].Value;
                WellExam.Rows[6].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[6].Value;
                WellExam.Rows[7].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[7].Value;

                if (Math.Abs(otdelta) > otd)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[0].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[0].Style.BackColor = Color.White;
                if (Math.Abs(wtdelta) > wtd)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[1].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[1].Style.BackColor = Color.White;
                if (Math.Abs(wcdelta) > wcd)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[2].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[2].Style.BackColor = Color.White;
                if (Math.Abs(bhdelta) > bhd)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[3].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[3].Style.BackColor = Color.White;
                if (ordelta < fraction)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[4].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[4].Style.BackColor = Color.White;
                if (wrdelta < fraction)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[5].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[5].Style.BackColor = Color.White;
                if (wcperiod < fraction)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[6].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[6].Style.BackColor = Color.White;
                if (bhperiod < fraction)
                {
                    count++;
                    GridWells.Rows[indexwell].Cells[7].Style.BackColor = Color.Yellow;
                }
                else
                    GridWells.Rows[indexwell].Cells[7].Style.BackColor = Color.White;

                GridWells.Rows[indexwell].Cells[8].Value = count;
                WellExam.Rows[8].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[8].Value;


                if (maxor < or[or.Count - 1].X)
                    maxor = or[or.Count - 1].X;
                if (maxor < or[or.Count - 1].Y)
                    maxor = or[or.Count - 1].Y;

                if (maxot < ot[ot.Count - 1].X)
                    maxot = ot[ot.Count - 1].X;
                if (maxot < ot[ot.Count - 1].Y)
                    maxot = ot[ot.Count - 1].Y;

                if (maxwr < wr[wr.Count - 1].X)
                    maxwr = wr[wr.Count - 1].X;
                if (maxwr < wr[wr.Count - 1].Y)
                    maxwr = wr[wr.Count - 1].Y;

                if (maxwt < wt[wt.Count - 1].X)
                    maxwt = wt[wt.Count - 1].X;
                if (maxwt < wt[wt.Count - 1].Y)
                    maxwt = wt[wt.Count - 1].Y;

                if (maxbhp < bhp[bhp.Count - 1].X)
                    maxbhp = bhp[bhp.Count - 1].X;
                if (maxbhp < bhp[bhp.Count - 1].Y)
                    maxbhp = bhp[bhp.Count - 1].Y;


            }
            #endregion


            maxor *= 1.1;
            maxot *= 1.1;
            maxwr *= 1.1;
            maxwt *= 1.1;
            maxbhp *= 1.1;

            /*
            ORCP.GraphPane.XAxis.Max = maxor;
            ORCP.GraphPane.YAxis.Max = maxor;

            OTCP.GraphPane.XAxis.Max = maxot;
            OTCP.GraphPane.YAxis.Max = maxot;

            WRCP.GraphPane.XAxis.Max = maxwr;
            WRCP.GraphPane.YAxis.Max = maxwr;

            WTCP.GraphPane.XAxis.Max = maxwt;
            WTCP.GraphPane.YAxis.Max = maxwt;

            WCCP.GraphPane.XAxis.Max = 1;
            WCCP.GraphPane.YAxis.Max = 1;

            BCP.GraphPane.XAxis.Max = maxbhp;
            BCP.GraphPane.YAxis.Max = maxbhp;
            */
            LineItem orate = ORCP.GraphPane.AddCurve("", or, Color.Red, SymbolType.Circle);
            LineItem ototal = OTCP.GraphPane.AddCurve("", ot, Color.Red, SymbolType.Circle);
            LineItem wrate = WRCP.GraphPane.AddCurve("", wr, Color.DarkBlue, SymbolType.Circle);
            LineItem wtotal = WTCP.GraphPane.AddCurve("", wt, Color.DarkBlue, SymbolType.Circle);
            LineItem wct = WCCP.GraphPane.AddCurve("", wc, Color.Blue, SymbolType.Circle);
            LineItem bhpress = BCP.GraphPane.AddCurve("", bhp, Color.Black, SymbolType.Circle);

            #region Signs
            if (IsSign)
                for (int i = 0; i < storage.Wells.Count; i++)
                {
                    if (storage.Wells[i].InFilter)
                    {
                        TextObj ortext = new TextObj(storage.Wells[i].Name, or[i].X + ORCP.GraphPane.XAxis.Scale.Max * XSignSc, or[i].Y + ORCP.GraphPane.YAxis.Scale.Max * YSignSc);
                        ortext.FontSpec.Border.IsVisible = false;
                        ortext.FontSpec.Fill.IsVisible = false;
                        ORCP.GraphPane.GraphObjList.Add(ortext);
                        TextObj ottext = new TextObj(storage.Wells[i].Name, ot[i].X + OTCP.GraphPane.XAxis.Scale.Max * XSignSc, ot[i].Y + OTCP.GraphPane.YAxis.Scale.Max * YSignSc);
                        ottext.FontSpec.Border.IsVisible = false;
                        ottext.FontSpec.Fill.IsVisible = false;
                        OTCP.GraphPane.GraphObjList.Add(ottext);
                        TextObj wrtext = new TextObj(storage.Wells[i].Name, wr[i].X + WRCP.GraphPane.XAxis.Scale.Max * XSignSc, wr[i].Y + WRCP.GraphPane.YAxis.Scale.Max * YSignSc);
                        wrtext.FontSpec.Border.IsVisible = false;
                        wrtext.FontSpec.Fill.IsVisible = false;
                        WRCP.GraphPane.GraphObjList.Add(wrtext);
                        TextObj wttext = new TextObj(storage.Wells[i].Name, wt[i].X + WTCP.GraphPane.XAxis.Scale.Max * XSignSc, wt[i].Y + WTCP.GraphPane.YAxis.Scale.Max * YSignSc);
                        wttext.FontSpec.Border.IsVisible = false;
                        wttext.FontSpec.Fill.IsVisible = false;
                        WTCP.GraphPane.GraphObjList.Add(wttext);
                        TextObj wctext = new TextObj(storage.Wells[i].Name, wc[i].X + WCCP.GraphPane.XAxis.Scale.Max * XSignSc, wc[i].Y + WCCP.GraphPane.YAxis.Scale.Max * YSignSc);
                        wctext.FontSpec.Border.IsVisible = false;
                        wctext.FontSpec.Fill.IsVisible = false;
                        WCCP.GraphPane.GraphObjList.Add(wctext);
                        TextObj bhptext = new TextObj(storage.Wells[i].Name, bhp[i].X + BCP.GraphPane.XAxis.Scale.Max * XSignSc, bhp[i].Y + BCP.GraphPane.YAxis.Scale.Max * YSignSc);
                        bhptext.FontSpec.Border.IsVisible = false;
                        bhptext.FontSpec.Fill.IsVisible = false;
                        BCP.GraphPane.GraphObjList.Add(bhptext);
                    }
                }
            #endregion

            #region Lines&Axes style
            orate.Line.IsVisible = false;
            orate.Symbol.Size = 8.0f;
            orate.Symbol.Fill.Color = orate.Color;
            orate.Symbol.Fill.Type = FillType.Solid;
            orate.Label.Text = HeaderText(Period1) + " " + Text;

            ototal.Line.IsVisible = false;
            ototal.Symbol.Size = 8.0f;
            ototal.Symbol.Fill.Color = ototal.Color;
            ototal.Symbol.Fill.Type = FillType.Solid;
            ototal.Label.Text = HeaderText(Last1) + " " + Text;

            wrate.Line.IsVisible = false;
            wrate.Symbol.Size = 8.0f;
            wrate.Symbol.Fill.Color = wrate.Color;
            wrate.Symbol.Fill.Type = FillType.Solid;
            wrate.Label.Text = HeaderText(Period2) + " " + Text;

            wtotal.Line.IsVisible = false;
            wtotal.Symbol.Size = 8.0f;
            wtotal.Symbol.Fill.Color = wtotal.Color;
            wtotal.Symbol.Fill.Type = FillType.Solid;
            wtotal.Label.Text = HeaderText(Last2) + " " + Text;

            wct.Line.IsVisible = false;
            wct.Symbol.Size = 8.0f;
            wct.Symbol.Fill.Color = wct.Color;
            wct.Symbol.Fill.Type = FillType.Solid;
            wct.Label.Text = HeaderText(Last3) + " " + Text;

            bhpress.Line.IsVisible = false;
            bhpress.Symbol.Size = 8.0f;
            bhpress.Symbol.Fill.Color = bhpress.Color;
            bhpress.Symbol.Fill.Type = FillType.Solid;
            bhpress.Label.Text = HeaderText(Last4) + " " + Text;
            //
            // center line
            //

            //or.Clear();
            PointPairList orL = new PointPairList();
            orL.Add(0, 0);
            orL.Add(maxor, maxor);
            ORCP.GraphPane.AddCurve("", orL, Color.Black, SymbolType.None).Label.Text = "-1";

            //ot.Clear();
            PointPairList otL = new PointPairList();
            otL.Add(0, 0);
            otL.Add(maxot, maxot);
            OTCP.GraphPane.AddCurve("", otL, Color.Black, SymbolType.None).Label.Text = "-1";

            //wr.Clear();
            PointPairList wrL = new PointPairList();
            wrL.Add(0, 0);
            wrL.Add(maxwr, maxwr);
            WRCP.GraphPane.AddCurve("", wrL, Color.Black, SymbolType.None).Label.Text = "-1";

            PointPairList wtL = new PointPairList();
            //wt.Clear();
            wtL.Add(0, 0);
            wtL.Add(maxwt, maxwt);
            WTCP.GraphPane.AddCurve("", wtL, Color.Black, SymbolType.None).Label.Text = "-1";

            //wc.Clear();
            PointPairList wcL = new PointPairList();
            wcL.Add(0, 0);
            wcL.Add(1, 1);
            WCCP.GraphPane.AddCurve("", wcL, Color.Black, SymbolType.None).Label.Text = "-1";

            //bhp.Clear();
            PointPairList bhpL = new PointPairList();
            bhpL.Add(0, 0);
            bhpL.Add(maxbhp, maxbhp);
            BCP.GraphPane.AddCurve("", bhpL, Color.Black, SymbolType.None).Label.Text = "-1";

            //
            // delta lines
            //

            //or.Clear();
            PointPairList orl2 = new PointPairList();
            orl2.Add(0, 0);
            orl2.Add(maxor, maxor * (1 - ord));
            ORCP.GraphPane.AddCurve("", orl2, Color.Black, SymbolType.None).Label.Text = "-1";

            //ot.Clear();
            PointPairList otl2 = new PointPairList();
            otl2.Add(0, 0);
            otl2.Add(maxot, maxot * (1 - otd));
            OTCP.GraphPane.AddCurve("", otl2, Color.Black, SymbolType.None).Label.Text = "-1";

            //wr.Clear();
            PointPairList wrl2 = new PointPairList();
            wrl2.Add(0, 0);
            wrl2.Add(maxwr, maxwr * (1 - wrd));
            WRCP.GraphPane.AddCurve("", wrl2, Color.Black, SymbolType.None).Label.Text = "-1";

            //wt.Clear();
            PointPairList wtl2 = new PointPairList();
            wtl2.Add(0, 0);
            wtl2.Add(maxwt, maxwt * (1 - wtd));
            WTCP.GraphPane.AddCurve("", wtl2, Color.Black, SymbolType.None).Label.Text = "-1";

            //wc.Clear();
            PointPairList wcl2 = new PointPairList();
            wcl2.Add(0, 0);
            wcl2.Add(1, (1 - wcd));
            WCCP.GraphPane.AddCurve("", wcl2, Color.Black, SymbolType.None).Label.Text = "-1";

            //bhp.Clear();
            PointPairList bhpl2 = new PointPairList();
            bhpl2.Add(0, 0);
            bhpl2.Add(maxbhp, maxbhp * (1 - bhd));
            BCP.GraphPane.AddCurve("", bhpl2, Color.Black, SymbolType.None).Label.Text = "-1";

            //or.Clear();
            PointPairList or3 = new PointPairList();
            or3.Add(0, 0);
            or3.Add(maxor * (1 - ord), maxor);
            ORCP.GraphPane.AddCurve("", or3, Color.Black, SymbolType.None).Label.Text = "-1";

            //ot.Clear();
            PointPairList ot3 = new PointPairList();
            ot3.Add(0, 0);
            ot3.Add(maxot * (1 - otd), maxot);
            OTCP.GraphPane.AddCurve("", ot3, Color.Black, SymbolType.None).Label.Text = "-1";

            //wr.Clear();
            PointPairList wr3 = new PointPairList();
            wr3.Add(0, 0);
            wr3.Add(maxwr * (1 - wrd), maxwr);
            WRCP.GraphPane.AddCurve("", wr3, Color.Black, SymbolType.None).Label.Text = "-1";

            //wt.Clear();
            PointPairList wt3 = new PointPairList();
            wt3.Add(0, 0);
            wt3.Add(maxwt * (1 - wtd), maxwt);
            WTCP.GraphPane.AddCurve("", wt3, Color.Black, SymbolType.None).Label.Text = "-1";

            //wc.Clear();
            PointPairList wc3 = new PointPairList();
            wc3.Add(0, 0);
            wc3.Add(1 - wcd, 1);
            WCCP.GraphPane.AddCurve("", wc3, Color.Black, SymbolType.None).Label.Text = "-1";

            //bhp.Clear();
            PointPairList bhp3 = new PointPairList();
            bhp3.Add(0, 0);
            bhp3.Add(maxbhp * (1 - bhd), maxbhp);
            BCP.GraphPane.AddCurve("", bhp3, Color.Black, SymbolType.None).Label.Text = "-1";

            ORCP.GraphPane.Legend.IsVisible = false;
            OTCP.GraphPane.Legend.IsVisible = false;
            WRCP.GraphPane.Legend.IsVisible = false;
            WTCP.GraphPane.Legend.IsVisible = false;
            WCCP.GraphPane.Legend.IsVisible = false;
            BCP.GraphPane.Legend.IsVisible = false;
            #endregion

            #region Scale
            ORCP.GraphPane.XAxis.Scale.Min = 0;
            ORCP.GraphPane.XAxis.Scale.MaxAuto = true;
            ORCP.GraphPane.YAxis.Scale.Min = 0;
            ORCP.GraphPane.YAxis.Scale.MaxAuto = true;

            OTCP.GraphPane.XAxis.Scale.Min = 0;
            OTCP.GraphPane.XAxis.Scale.MaxAuto = true;
            OTCP.GraphPane.YAxis.Scale.Min = 0;
            OTCP.GraphPane.YAxis.Scale.MaxAuto = true;

            WRCP.GraphPane.XAxis.Scale.Min = 0;
            WRCP.GraphPane.XAxis.Scale.MaxAuto = true;
            WRCP.GraphPane.YAxis.Scale.Min = 0;
            WRCP.GraphPane.YAxis.Scale.MaxAuto = true;

            WTCP.GraphPane.XAxis.Scale.Min = 0;
            WTCP.GraphPane.XAxis.Scale.MaxAuto = true;
            WTCP.GraphPane.YAxis.Scale.Min = 0;
            WTCP.GraphPane.YAxis.Scale.MaxAuto = true;

            WCCP.GraphPane.XAxis.Scale.Min = 0;
            WCCP.GraphPane.XAxis.Scale.MaxAuto = true;
            WCCP.GraphPane.YAxis.Scale.Min = 0;
            WCCP.GraphPane.YAxis.Scale.MaxAuto = true;

            BCP.GraphPane.XAxis.Scale.Min = 0;
            BCP.GraphPane.XAxis.Scale.MaxAuto = true;
            BCP.GraphPane.YAxis.Scale.Min = 0;
            BCP.GraphPane.YAxis.Scale.MaxAuto = true;
            #endregion

            ORCP.AxisChange();
            OTCP.AxisChange();
            WRCP.AxisChange();
            WTCP.AxisChange();
            WCCP.AxisChange();
            BCP.AxisChange();

            ORCP.Invalidate();
            OTCP.Invalidate();
            WRCP.Invalidate();
            WTCP.Invalidate();
            WCCP.Invalidate();
            BCP.Invalidate();

            GridWells.Invalidate();
            WellExam.Invalidate();
        }

        private void ORCP_Load(object sender, EventArgs e)
        {

        }

        #region DoubleClick
        private void ORCP_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (ORCP.Size != tabPage2.Size)
            {
                prevsize = ORCP.Size;
                ORCP.Size = tabPage2.Size;
                ORCP.BringToFront();
            }
            else
            {
                ORCP.Size = prevsize;
            }
        }

        private void WRCP_DoubleClick(object sender, EventArgs e)
        {
            if (WRCP.Size != tabPage2.Size)
            {
                prevsize = WRCP.Size;
                WRCP.Size = tabPage2.Size;
                prevlock = WRCP.Location;
                WRCP.Location = ORCP.Location;
                WRCP.BringToFront();
            }
            else
            {
                WRCP.Location = prevlock;
                WRCP.Size = prevsize;
            }
        }

        private void WCCP_DoubleClick(object sender, EventArgs e)
        {
            if (WCCP.Size != tabPage2.Size)
            {
                prevsize = WCCP.Size;
                WCCP.Size = tabPage2.Size;
                prevlock = WCCP.Location;
                WCCP.Location = ORCP.Location;
                WCCP.BringToFront();
            }
            else
            {
                WCCP.Size = prevsize;
                WCCP.Location = prevlock;
            }
        }

        private void OTCP_DoubleClick(object sender, EventArgs e)
        {
            if (OTCP.Size != tabPage2.Size)
            {
                prevsize = OTCP.Size;
                OTCP.Size = tabPage2.Size;
                prevlock = OTCP.Location;
                OTCP.Location = ORCP.Location;
                OTCP.BringToFront();
            }
            else
            {
                OTCP.Size = prevsize;
                OTCP.Location = prevlock;
            }
        }

        private void WTCP_DoubleClick(object sender, EventArgs e)
        {
            if (WTCP.Size != tabPage2.Size)
            {
                prevsize = WTCP.Size;
                WTCP.Size = tabPage2.Size;
                WTCP.BringToFront();
                prevlock = WTCP.Location;
                WTCP.Location = ORCP.Location;
            }
            else
            {
                WTCP.Size = prevsize;
                WTCP.Location = prevlock;
            }
        }

        private void BCP_DoubleClick(object sender, EventArgs e)
        {
            if (BCP.Size != tabPage2.Size)
            {
                prevsize = BCP.Size;
                BCP.Size = tabPage2.Size;
                BCP.BringToFront();
                prevlock = BCP.Location;
                BCP.Location = ORCP.Location;
            }
            else
            {
                BCP.Size = prevsize;
                BCP.Location = prevlock;
            }
        }

        private void oilperiod_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (oilperiod.Size != tabPage3.Size)
            {
                prevsize = oilperiod.Size;
                prevlock = oilperiod.Location;
                oilperiod.Size = tabPage3.Size;
                oilperiod.Location = WellList.Location;
                oilperiod.BringToFront();
            }
            else
            {
                oilperiod.Size = prevsize;
                oilperiod.Location = prevlock;
            }
        }
        private void wctperiod_DoubleClick(object sender, EventArgs e)
        {
            if (wctperiod.Size != tabPage3.Size)
            {
                prevsize = wctperiod.Size;
                prevlock = wctperiod.Location;
                wctperiod.Size = tabPage3.Size;
                wctperiod.Location = WellList.Location;
                wctperiod.BringToFront();
            }
            else
            {
                wctperiod.Size = prevsize;
                wctperiod.Location = prevlock;
            }
        }
        private void bhpperiod_DoubleClick(object sender, EventArgs e)
        {
            if (bhpperiod.Size != tabPage3.Size)
            {
                prevsize = bhpperiod.Size;
                prevlock = bhpperiod.Location;
                bhpperiod.Size = tabPage3.Size;
                bhpperiod.Location = WellList.Location;
                bhpperiod.BringToFront();
            }
            else
            {
                bhpperiod.Size = prevsize;
                bhpperiod.Location = prevlock;
            }
        }
        private void oilall_DoubleClick(object sender, EventArgs e)
        {
            if (oilall.Size != tabPage3.Size)
            {
                prevsize = oilall.Size;
                prevlock = oilall.Location;
                oilall.Size = tabPage3.Size;
                oilall.Location = WellList.Location;
                oilall.BringToFront();
            }
            else
            {
                oilall.Size = prevsize;
                oilall.Location = prevlock;
            }
        }
        private void wctall_DoubleClick(object sender, EventArgs e)
        {
            if (wctall.Size != tabPage3.Size)
            {
                prevsize = wctall.Size;
                prevlock = wctall.Location;
                wctall.Size = tabPage3.Size;
                wctall.Location = WellList.Location;
                wctall.BringToFront();
            }
            else
            {
                wctall.Size = prevsize;
                wctall.Location = prevlock;
            }
        }
        private void bhpall_DoubleClick(object sender, EventArgs e)
        {
            if (bhpall.Size != tabPage3.Size)
            {
                prevsize = bhpall.Size;
                prevlock = bhpall.Location;
                bhpall.Size = tabPage3.Size;
                bhpall.Location = WellList.Location;
                bhpall.BringToFront();
            }
            else
            {
                bhpall.Size = prevsize;
                bhpall.Location = prevlock;
            }
        }
        private void UserCP_DoubleClick(object sender, EventArgs e)
        {

        }
        #endregion

        private void Exam_Shown(object sender, EventArgs e)
        {

        }

        private void tabControl1_Selected(object sender, TabControlEventArgs e)
        {

        }

        private void WellList_SelectedIndexChanged(object sender, EventArgs e)
        {
            WellExam.Rows[0].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[0].Value;
            WellExam.Rows[1].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[1].Value;
            WellExam.Rows[2].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[2].Value;
            WellExam.Rows[3].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[3].Value;
            WellExam.Rows[4].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[4].Value;
            WellExam.Rows[5].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[5].Value;
            WellExam.Rows[6].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[6].Value;
            WellExam.Rows[7].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[7].Value;
            WellExam.Rows[8].Cells[0].Value = GridWells.Rows[WellList.SelectedIndex].Cells[8].Value;

            WellExam.Rows[0].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[0].Style.BackColor;
            WellExam.Rows[1].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[1].Style.BackColor;
            WellExam.Rows[2].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[2].Style.BackColor;
            WellExam.Rows[3].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[3].Style.BackColor;
            WellExam.Rows[4].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[4].Style.BackColor;
            WellExam.Rows[5].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[5].Style.BackColor;
            WellExam.Rows[6].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[6].Style.BackColor;
            WellExam.Rows[7].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[7].Style.BackColor;
            WellExam.Rows[8].Cells[0].Style.BackColor = GridWells.Rows[WellList.SelectedIndex].Cells[8].Style.BackColor;

            WellListGraph();
        }

        public void WellListGraph()
        {
            if (wellindex != WellList.SelectedIndex)
            {
                oilall.GraphPane.CurveList.Clear();
                wctall.GraphPane.CurveList.Clear();
                bhpall.GraphPane.CurveList.Clear();
            }

            oilperiod.GraphPane.CurveList.Clear();
            wctperiod.GraphPane.CurveList.Clear();
            bhpperiod.GraphPane.CurveList.Clear();

            PointPairList oall = new PointPairList();
            PointPairList oper = new PointPairList();
            PointPairList wall = new PointPairList();
            PointPairList wper = new PointPairList();
            PointPairList ball = new PointPairList();
            PointPairList bper = new PointPairList();
            PointPairList oallh = new PointPairList();
            PointPairList operh = new PointPairList();
            PointPairList wallh = new PointPairList();
            PointPairList wperh = new PointPairList();
            PointPairList ballh = new PointPairList();
            PointPairList bperh = new PointPairList();
            PointPairList oerr = new PointPairList();
            PointPairList werr = new PointPairList();
            PointPairList berr = new PointPairList();

            DateTime dates, mindate, maxdate;
            mindate = Vectors.STARTDATE.Date;
            maxdate = mindate;
            double val, val2, vh, vh2;
            int num = storage.FindWell(WellList.SelectedItem.ToString());// WellList.SelectedIndex;
            CStorage.CWell well = storage.Wells[num];
            for (int i = 0; i < Vectors.PARAMS.Count; i++)
            {
                dates = Vectors.STARTDATE.AddDays(Vectors.PARAMS[i][0]).Date;
                val = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Last1)];
                vh = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Last1 + "H")];
                oall.Add(new XDate(dates), val);
                oallh.Add(new XDate(dates), vh);
                val = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Last3)];
                wall.Add(new XDate(dates), val);
                vh = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Last3 + "H")];
                wallh.Add(new XDate(dates), vh);
                val2 = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Last4)];
                ball.Add(new XDate(dates), val2);
                vh2 = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Last4 + "H")];
                ballh.Add(new XDate(dates), vh2);
                //int step = storage.MF.comboBox1.SelectedIndex;
                int step = Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString());
                if (i > step - period && i <= step)
                {
                    wper.Add(new XDate(dates), val);
                    bper.Add(new XDate(dates), val2);
                    wperh.Add(new XDate(dates), vh);
                    werr.Add(new XDate(dates), vh * (1 - wrd), vh * (1 + wrd));
                    bperh.Add(new XDate(dates), vh2);
                    berr.Add(new XDate(dates), vh2 * (1 - bhd), vh2 * (1 + bhd));
                    val = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period1)];
                    oper.Add(new XDate(dates), val);
                    vh = Vectors.PARAMS[i][Vectors.IndexOfWord(well.Name, Period1 + "H")];
                    operh.Add(new XDate(dates), vh);
                    oerr.Add(new XDate(dates), vh * (1 - ord), vh * (1 + ord));
                }
                if (i == step - period + 1)
                    mindate = dates;
                if (i == Math.Min(step, Vectors.PARAMS.Count - 1))
                    maxdate = dates;
            }

            #region Lines

            if (wellindex != WellList.SelectedIndex)
            {
                LineItem oilcmltv = oilall.GraphPane.AddCurve("", oall, Color.Red, SymbolType.None);
                LineItem oilcmltvh = oilall.GraphPane.AddCurve("", oallh, Color.DarkRed, SymbolType.None);

                LineItem wct = wctall.GraphPane.AddCurve("", wall, Color.Cyan, SymbolType.None);
                LineItem wcth = wctall.GraphPane.AddCurve("", wallh, Color.Blue, SymbolType.None);

                LineItem bhp = bhpall.GraphPane.AddCurve("", ball, Color.DarkGray, SymbolType.None);
                LineItem bhph = bhpall.GraphPane.AddCurve("", ballh, Color.Black, SymbolType.Circle);

                oilcmltv.Label.Text = HeaderText(Last1);
                oilcmltvh.Label.Text = HeaderText(Last1) + " Hist";
                wct.Label.Text = HeaderText(Last3);
                wcth.Label.Text = HeaderText(Last3) + " Hist";
                bhp.Label.Text = HeaderText(Last4);
                bhph.Label.Text = HeaderText(Last4) + " Hist";

                oilcmltv.Line.Width = 2.0f;
                oilcmltvh.Line.Width = 2.0f;
                oilcmltvh.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;

                wct.Line.Width = 2.0f;
                wcth.Line.Width = 2.0f;
                wcth.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;

                bhp.Line.Width = 2.0f;
                bhph.Line.IsVisible = false;
                bhph.Symbol.Type = SymbolType.Circle;
                bhph.Symbol.Border.Color = Color.Black;
                bhph.Symbol.Fill.Type = FillType.Solid;
                bhph.Symbol.Fill.Color = Color.Black;
                bhph.Symbol.Size = 6.0f;

                oilall.GraphPane.Title.Text = WellList.SelectedItem.ToString() + " " + HeaderText(Last1);
                wctall.GraphPane.Title.Text = WellList.SelectedItem.ToString() + " " + HeaderText(Last3);
                bhpall.GraphPane.Title.Text = WellList.SelectedItem.ToString() + " " + HeaderText(Last4);

                oilall.GraphPane.Legend.IsVisible = false;
                wctall.GraphPane.Legend.IsVisible = false;
                bhpall.GraphPane.Legend.IsVisible = false;

                oilall.AxisChange();
                wctall.AxisChange();
                bhpall.AxisChange();

                oilall.Invalidate();
                wctall.Invalidate();
                bhpall.Invalidate();

                wellindex = WellList.SelectedIndex;
            }

            LineItem oilrate = oilperiod.GraphPane.AddCurve("", oper, Color.Red, SymbolType.None);
            LineItem oilrateh = oilperiod.GraphPane.AddCurve("", operh, Color.DarkRed, SymbolType.None);

            LineItem wctper = wctperiod.GraphPane.AddCurve("", wper, Color.Cyan, SymbolType.None);
            LineItem wctreph = wctperiod.GraphPane.AddCurve("", wperh, Color.Blue, SymbolType.None);

            LineItem bhpper = bhpperiod.GraphPane.AddCurve("", bper, Color.DarkGray, SymbolType.None);
            LineItem bhpperh = bhpperiod.GraphPane.AddCurve("", bperh, Color.Black, SymbolType.Circle);

            ErrorBarItem oilerror = oilperiod.GraphPane.AddErrorBar("", oerr, Color.Black);
            ErrorBarItem wcterror = wctperiod.GraphPane.AddErrorBar("", werr, Color.Black);
            ErrorBarItem bhperror = bhpperiod.GraphPane.AddErrorBar("", berr, Color.Black);

            oilrate.Label.Text = HeaderText(Period1);
            oilrateh.Label.Text = HeaderText(Period1) + " Hist";

            wctper.Label.Text = HeaderText(Period3);
            wctreph.Label.Text = HeaderText(Period3) + " Hist";

            bhpper.Label.Text = HeaderText(Period4);
            bhpperh.Label.Text = HeaderText(Period1) + " Hist";
            oilerror.Bar.PenWidth = 2.0f;
            wcterror.Bar.PenWidth = 2.0f;
            bhperror.Bar.PenWidth = 2.0f;

            oilrate.Line.Width = 2.0f;
            oilrateh.Line.Width = 2.0f;
            oilrateh.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;

            wctper.Line.Width = 2.0f;
            wctreph.Line.Width = 2.0f;
            wctreph.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;

            bhpper.Line.Width = 2.0f;
            bhpperh.Line.IsVisible = false;
            bhpperh.Symbol.Type = SymbolType.Circle;
            bhpperh.Symbol.Border.Color = Color.Black;
            bhpperh.Symbol.Fill.Type = FillType.Solid;
            bhpperh.Symbol.Fill.Color = Color.Black;
            bhpperh.Symbol.Size = 6.0f;

            /*
            oilperiod.GraphPane.XAxis.Min = new XDate(mindate);
            oilperiod.GraphPane.XAxis.Max = new XDate(maxdate);
            wctperiod.GraphPane.XAxis.Min = new XDate(mindate);
            wctperiod.GraphPane.XAxis.Max = new XDate(maxdate);
            bhpperiod.GraphPane.XAxis.Min = new XDate(mindate);
            bhpperiod.GraphPane.XAxis.Max = new XDate(maxdate);
            */
            #endregion

            wctperiod.GraphPane.Title.Text = WellList.SelectedItem.ToString() + " " + HeaderText(Period3);
            oilperiod.GraphPane.Title.Text = WellList.SelectedItem.ToString() + " " + HeaderText(Period1);
            bhpperiod.GraphPane.Title.Text = WellList.SelectedItem.ToString() + " " + HeaderText(Period4);

            wctperiod.GraphPane.Legend.IsVisible = false;
            oilperiod.GraphPane.Legend.IsVisible = false;
            bhpperiod.GraphPane.Legend.IsVisible = false;

            wctperiod.AxisChange();
            oilperiod.AxisChange();
            bhpperiod.AxisChange();

            oilperiod.Invalidate();
            wctperiod.Invalidate();
            bhpperiod.Invalidate();
        }

        private void oilperiod_Load(object sender, EventArgs e)
        {

        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.ExamSetup exset = new ExamSetup(storage);
            exset.ShowDialog();
        }

        private void Start_SelectedIndexChanged(object sender, EventArgs e)
        {
            PlotUserCP();
        }

        private void UserCPType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Start.Visible = (UserCPType.SelectedIndex == 1);
            End.Visible = (UserCPType.SelectedIndex == 1);
            label1.Visible = (UserCPType.SelectedIndex == 1);
            label2.Visible = (UserCPType.SelectedIndex == 1);
            PlotUserCP();
        }

        private void XaxisCP_SelectedIndexChanged(object sender, EventArgs e)
        {

            SendXaxisValues();
            if (IsYaxisFull) PlotUserCP();
        }

        private void YAxisCP_SelectedIndexChanged(object sender, EventArgs e)
        {
            SendYaxisValues();
            if (IsXaxisFull) PlotUserCP();
        }

        public void PlotUserCP()
        {
            UserCP.GraphPane.CurveList.Clear();
            UserCP.GraphPane.GraphObjList.Clear();
            if (UserCPType.SelectedIndex == -1) return;
            if (UserCPType.SelectedIndex == 1)
            {
                if (Start.SelectedIndex == -1) return;
                if (End.SelectedIndex == 1) return;
            }
            PointPairList points = new PointPairList();
            List<string> wellNames = new List<string>();
            switch (UserCPType.SelectedIndex)
            {
                case 0:
                    UserCP.GraphPane.Title.Text = Text;
                    for (int i = 0; i < storage.Wells.Count; i++)
                    {
                        if (!storage.Wells[i].InFilter) continue;

                        if (Math.Min(XAxisVal[i, Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString())], YAxisVal[i, Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString())]) > 0)
                        {
                            points.Add(XAxisVal[i, Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString())], YAxisVal[i, Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString())]);
                            wellNames.Add(storage.Wells[i].Name);
                        }
                        if (max < Math.Max(points[points.Count - 1].X, points[points.Count - 1].Y))
                            max = Math.Max(points[points.Count - 1].X, points[points.Count - 1].Y);
                    }
                    break;
                case 1:
                    string title = "";
                    title = Start.SelectedItem.ToString() + "-";
                    title += End.SelectedItem.ToString();
                    UserCP.GraphPane.Title.Text = title;//Start.SelectedItem.ToString() + "-" + End.SelectedItem.ToString();
                    for (int i = 0; i < storage.Wells.Count; i++)
                    {
                        if (!storage.Wells[i].InFilter) continue;
                        if (Start.SelectedIndex >= 0 && End.SelectedIndex >= 0)
                            for (int j = Vectors.IndexOfDate(Start.SelectedItem.ToString()); j <= Vectors.IndexOfDate(End.SelectedItem.ToString()); j++)
                            {
                                points.Add(XAxisVal[i, j], YAxisVal[i, j]);
                                wellNames.Add(storage.Wells[i].Name);
                                if (max < Math.Max(points[points.Count - 1].X, points[points.Count - 1].Y))
                                    max = Math.Max(points[points.Count - 1].X, points[points.Count - 1].Y);
                            }
                    }
                    break;
            }
            LineItem plot = UserCP.GraphPane.AddCurve("", points, Color.Black, SymbolType.Circle);
            plot.Label.Text = XaxisCP.SelectedItem.ToString() + " " + YAxisCP.SelectedItem.ToString();
            plot.Line.IsVisible = false;
            plot.Symbol.Size = 4.0f;
            plot.Symbol.Fill.Color = Color.Black;
            plot.Symbol.Fill.Type = FillType.Solid;
            Lines(max);

            UserCP.GraphPane.Legend.IsVisible = false;
            UserCP.GraphPane.XAxis.Scale.Min = 0;
            UserCP.GraphPane.XAxis.Scale.MaxAuto = true;
            UserCP.GraphPane.YAxis.Scale.Min = 0;
            UserCP.GraphPane.YAxis.Scale.MaxAuto = true;
            if (IsSign)
            {
                double scaleX = UserCP.GraphPane.XAxis.Scale.Max * XSignSc;
                double scaleY = UserCP.GraphPane.YAxis.Scale.Max * YSignSc;
                for (int i = 0; i < points.Count; i++)
                {

                    TextObj tb = new TextObj(wellNames[i], points[i].X + scaleX, points[i].Y + scaleY);
                    tb.FontSpec.Fill.IsVisible = false;
                    tb.FontSpec.Border.IsVisible = false;
                    UserCP.GraphPane.GraphObjList.Add(tb);
                }
            }
            UserCP.AxisChange();
            UserCP.Invalidate();
        }

        private void SendXaxisValues()
        {
            //if (XaxisCP.SelectedText == "") return;

            UserCP.GraphPane.XAxis.Title.Text = XaxisCP.SelectedItem.ToString();

            for (int i = 0; i < storage.Wells.Count; i++)
            //Parallel.For(0, storage.Wells.Count, i =>
            {
                if (!storage.Wells[i].InFilter) continue;

                for (int j = 0; j < Vectors.PARAMS.Count; j++)
                //Parallel.For(0, Vectors.PARAMS.Count, j =>
                {
                    XAxisVal[i, j] = Vectors.PARAMS[j][Vectors.IndexOfWord(i, XaxisCP.SelectedItem.ToString())];
                    //  });
                }
                //});
            }
            IsXaxisFull = true;
        }

        private void SendYaxisValues()
        {
            //if (YAxisCP.SelectedText == "") return;

            UserCP.GraphPane.YAxis.Title.Text = YAxisCP.SelectedItem.ToString();

            for (int i = 0; i < storage.Wells.Count; i++)
            //Parallel.For(0, storage.Wells.Count, i =>
            {
                if (!storage.Wells[i].InFilter) continue;

                for (int j = 0; j < Vectors.PARAMS.Count; j++)
                //Parallel.For(0, Vectors.PARAMS.Count, j =>
                {
                    YAxisVal[i, j] = Vectors.PARAMS[j][Vectors.IndexOfWord(i, YAxisCP.SelectedItem.ToString())];
                    //  });
                }
                //});
            }
            IsYaxisFull = true;
        }

        private void End_SelectedIndexChanged(object sender, EventArgs e)
        {
            PlotUserCP();
        }

        private void Lines(double max)
        {
            PointPairList points1 = new PointPairList();
            points1.Add(0, 0);
            points1.Add(max, max);
            UserCP.GraphPane.AddCurve("", points1, Color.Black, SymbolType.None).Label.Text = "-1";
            PointPairList points2 = new PointPairList();
            points2.Add(0, 0);
            points2.Add(max, max * (1 - Convert.ToDouble(Delta.Text)));
            UserCP.GraphPane.AddCurve("", points2, Color.Black, SymbolType.None).Label.Text = "-1";
            PointPairList points3 = new PointPairList();
            points3.Add(0, 0);
            points3.Add(max * (1 - Convert.ToDouble(Delta.Text)), max);
            UserCP.GraphPane.AddCurve("", points3, Color.Black, SymbolType.None).Label.Text = "-1";
        }

        private void Delta_TextChanged(object sender, EventArgs e)
        {
            UserCP.GraphPane.CurveList.RemoveAt(3);
            UserCP.GraphPane.CurveList.RemoveAt(2);
            UserCP.GraphPane.CurveList.RemoveAt(1);
            Lines(max);
            UserCP.AxisChange();
            UserCP.Invalidate();
        }

        private void saveDataToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Excel.Application table = null;
            Excel.Workbook book = null;
            try
            {
                table = new Excel.Application();
                table.SheetsInNewWorkbook = 1;
                table.Workbooks.Add(Type.Missing);
                book = table.Workbooks[1];
                ((Excel._Workbook)book).Activate();
                Excel.Worksheet sheet = table.ActiveWorkbook.Worksheets.get_Item(1);
                sheet.Name = graph.GraphPane.Title.Text;
                int num = 0;
                foreach (LineItem line in graph.GraphPane.CurveList)
                {
                    if (line.Label.Text == "-1") continue;
                    num++;
                    Excel.Range cell;
                    //cell = sheet.Cells[1, 3 * num - 2];
                    cell = sheet.Cells[1, 2 * num];
                    cell.Value = graph.GraphPane.XAxis.Title.Text;
                    cell = sheet.Cells[1, 2 * num + 1];
                    if (graph.GraphPane.XAxis.Title.Text.ToUpper() != "DATE")
                        cell.Value = graph.GraphPane.YAxis.Title.Text;
                    else
                        cell.Value = line.Label.Text;
                    for (int i = 0; i < line.Points.Count; i++)
                    {
                        cell = sheet.Cells[i + 2, 2 * num];
                        cell.Value = line.Points[i].X;
                        cell = sheet.Cells[i + 2, 2 * num + 1];
                        cell.Value = line.Points[i].Y;
                        if (line.Points[i].Tag != null)
                            if (line.Points[i].Tag.ToString() != "")
                            {
                                cell = sheet.Cells[i + 2, 1];
                                cell.Value = line.Points[i].Tag.ToString();
                            }
                    }
                }
                SaveFileDialog dlg = new SaveFileDialog();
                dlg.Filter = "*.xls|*.xls";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    book.SaveAs(dlg.FileName, Excel.XlFileFormat.xlExcel7, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Excel.XlSaveAsAccessMode.xlNoChange, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Error exporting to Excel: {0}", ex.Message), "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Proper cleanup of Excel COM objects
                if (book != null)
                {
                    book.Close(false);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(book);
                }
                if (table != null)
                {
                    table.Workbooks.Close();
                    table.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(table);
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private void copyBitmapToClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveBitMap(graph);
        }

        public void SaveBitMap(ZedGraphControl graph)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "*.png|*.png|*.jpg|*.jpg|*.jpeg|*.jpeg|*.bmp|*.bmp|all files|*.*";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Bitmap bmp = graph.GraphPane.GetImage();
                System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                switch (dlg.FileName.Substring(dlg.FileName.IndexOf(".")))
                {
                    case "png":
                        break;
                    case "jpg":
                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                        break;
                    case "jpeg":
                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                        break;
                    case "bmp":
                        format = System.Drawing.Imaging.ImageFormat.Bmp;
                        break;
                    default:
                        break;
                }
                bmp.Save(dlg.FileName, format);
            }
        }

        #region RightButtonClick
        private bool ORCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = ORCP;
            return default(bool);
        }

        private bool WRCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = WRCP;
            return default(bool);
        }

        private bool WCCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = WCCP;
            return default(bool);
        }

        private bool OTCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = OTCP;
            return default(bool);
        }

        private bool WTCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = WTCP;
            return default(bool);
        }

        private bool BCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = BCP;
            return default(bool);
        }

        private bool oilperiod_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = oilperiod;
            return default(bool);
        }

        private bool wctperiod_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = wctperiod;
            return default(bool);
        }

        private bool bhpperiod_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = bhpperiod;
            return default(bool);
        }

        private bool oilall_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = oilall;
            return default(bool);
        }

        private bool wctall_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = wctall;
            return default(bool);
        }

        private bool bhpall_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = bhpall;
            return default(bool);
        }

        private bool UserCP_MouseDownEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
                graph = UserCP;
            return default(bool);
        }

        private void oilperiod_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = oilperiod;
        }

        private void wctperiod_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = wctperiod;
        }

        private void bhpperiod_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = bhpperiod;
        }

        private void oilall_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = oilall;
        }

        private void wctall_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = wctall;
        }

        private void bhpall_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = bhpall;
        }

        private void ORCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = ORCP;
        }

        private void WRCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = WRCP;
        }

        private void WCCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = WCCP;
        }

        private void OTCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = OTCP;
        }

        private void WTCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = WTCP;
        }

        private void BCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = BCP;
        }

        private void UserCP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                graph = UserCP;
        }

        #endregion

        private void setupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PlotSetup PS = new PlotSetup(graph);
            PS.ShowDialog();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void resetAxesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ORCP.GraphPane.XAxis.Scale.MaxAuto = true;
            ORCP.GraphPane.XAxis.Scale.Min = 0;
            OTCP.GraphPane.XAxis.Scale.MaxAuto = true;
            OTCP.GraphPane.XAxis.Scale.Min = 0;
            WRCP.GraphPane.XAxis.Scale.MaxAuto = true;
            WRCP.GraphPane.XAxis.Scale.Min = 0;
            WTCP.GraphPane.XAxis.Scale.MaxAuto = true;
            WTCP.GraphPane.XAxis.Scale.Min = 0;
            WCCP.GraphPane.XAxis.Scale.MaxAuto = true;
            WCCP.GraphPane.XAxis.Scale.Min = 0;
            BCP.GraphPane.XAxis.Scale.MaxAuto = true;
            BCP.GraphPane.XAxis.Scale.Min = 0;
            UserCP.GraphPane.XAxis.Scale.Min = 0;
            UserCP.GraphPane.XAxis.Scale.MaxAuto = true;
            ORCP.GraphPane.YAxis.Scale.MaxAuto = true;
            ORCP.GraphPane.YAxis.Scale.Min = 0;
            OTCP.GraphPane.YAxis.Scale.MaxAuto = true;
            OTCP.GraphPane.YAxis.Scale.Min = 0;
            WRCP.GraphPane.YAxis.Scale.MaxAuto = true;
            WRCP.GraphPane.YAxis.Scale.Min = 0;
            WTCP.GraphPane.YAxis.Scale.MaxAuto = true;
            WTCP.GraphPane.YAxis.Scale.Min = 0;
            WCCP.GraphPane.YAxis.Scale.MaxAuto = true;
            WCCP.GraphPane.YAxis.Scale.Min = 0;
            BCP.GraphPane.YAxis.Scale.MaxAuto = true;
            BCP.GraphPane.YAxis.Scale.Min = 0;
            UserCP.GraphPane.YAxis.Scale.Min = 0;
            UserCP.GraphPane.YAxis.Scale.MaxAuto = true;

            ORCP.AxisChange();
            ORCP.Invalidate();
            OTCP.AxisChange();
            OTCP.Invalidate();
            WRCP.AxisChange();
            WRCP.Invalidate();
            WTCP.AxisChange();
            WTCP.Invalidate();
            WCCP.AxisChange();
            WCCP.Invalidate();
            BCP.AxisChange();
            BCP.Invalidate();
            UserCP.AxisChange();
            UserCP.Invalidate();
        }


        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (showToolStripMenuItem.Text.Equals("Hide Signs"))
            {
                showToolStripMenuItem.Text = "Show Signs";
                IsSign = false;
                ORCP.GraphPane.GraphObjList.Clear();
                OTCP.GraphPane.GraphObjList.Clear();
                WRCP.GraphPane.GraphObjList.Clear();
                WTCP.GraphPane.GraphObjList.Clear();
                WCCP.GraphPane.GraphObjList.Clear();
                BCP.GraphPane.GraphObjList.Clear();
                UserCP.GraphPane.GraphObjList.Clear();
                ORCP.Invalidate();
                OTCP.Invalidate();
                WRCP.Invalidate();
                WTCP.Invalidate();
                WCCP.Invalidate();
                BCP.Invalidate();
                UserCP.Invalidate();
            }
            else
            {
                showToolStripMenuItem.Text = "Hide Signs";
                IsSign = true;
                SendValuesCP();
                PlotUserCP();
            }
        }

        private void GridWells_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
