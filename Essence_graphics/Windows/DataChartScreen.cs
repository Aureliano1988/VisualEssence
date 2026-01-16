using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZedGraph;
using System.IO;

namespace Essence_graphics.Windows
{
    public partial class DataChartScreen : Form
    {
        #region Variables
        CStorage storage;
        CStorage.CVector Vectors;
        CStorage.CVector.EclipseNamesOptions Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Well;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem plotToolStripMenuItem;
        private ToolStripMenuItem tableToolStripMenuItem;
        public StatusStrip statusStrip1;
        int number = -1;
        private Point prevlock;

        private List<List<string>> Templates = new List<List<string>>();
        private ToolStripStatusLabel toolStripStatusLabel1;

        public double scale = 1;
        double xmin = 0;
        private ToolStripMenuItem examinationToolStripMenuItem;
        double xmax = 0;
        double ymin = 0;
        double ymax = 0;
        private ContextMenuStrip CMSChart;
        private IContainer components;
        private ToolStripMenuItem saveBitmapToolStripMenuItem;
        private ToolStripMenuItem setupToolStripMenuItem;
        public ListBox listVectors;
        private ToolStripMenuItem saveSettingsToolStripMenuItem;
        public ToolStripComboBox Synch;
        private ToolStripMenuItem resetAxesToolStripMenuItem;
        public bool IsSync = false;
        private ToolStripMenuItem Scaling;
        public bool Already = false;

        int left;
        private ToolStripMenuItem onTopToolStripMenuItem;
        int width;
        #endregion

        public DataChartScreen(CStorage Storage, CStorage.CVector vectors, int num)
        {
            storage = Storage;
            Vectors = vectors;
            number = num;
            InitializeComponent();
            Type_Box.SelectedIndex = 2;
            CreateTemplates();
            if (listNames.Items.Count > 0) listNames.SelectedIndex = 0;
            Fill_listVectors();
            Synch.SelectedIndex = 1;
        }


        private void AddTemplates(List<string> inputwords)
        {
            List<string> temptemp = new List<string>();
            for (int i = 0; i < inputwords.Count - 1; i++)
                temptemp.Add(inputwords[i]);
            Templates.Add(temptemp);
        }

        private void CreateTemplates()
        {
            #region templates
            List<string> temptemp = new List<string>();

            temptemp.Add("WOPT"); temptemp.Add("WWPT"); temptemp.Add("WWIT"); temptemp.Add("WLPT");//totals             
            temptemp.Add("FOPT"); temptemp.Add("FWPT"); temptemp.Add("FWIT"); temptemp.Add("FLPT");
            temptemp.Add("GOPT"); temptemp.Add("GWPT"); temptemp.Add("GWIT"); temptemp.Add("GLPT");
            temptemp.Add("ROPT"); temptemp.Add("RWPT"); temptemp.Add("RWIT"); temptemp.Add("RLPT");
            temptemp.Add("COPT"); temptemp.Add("CWPT"); temptemp.Add("CWIT"); temptemp.Add("CLPT");
            Templates.Add(temptemp);

            temptemp = new List<string>();
            temptemp.Add("WOPR"); temptemp.Add("WWPR"); temptemp.Add("WWIR"); temptemp.Add("WLPR"); //rates             
            temptemp.Add("FOPR"); temptemp.Add("FWPR"); temptemp.Add("FWIR"); temptemp.Add("FLPR");
            temptemp.Add("GOPR"); temptemp.Add("GWPR"); temptemp.Add("GWIR"); temptemp.Add("GLPR");
            temptemp.Add("ROPR"); temptemp.Add("RWPR"); temptemp.Add("RWIR"); temptemp.Add("RLPR");
            temptemp.Add("COPR"); temptemp.Add("CWPR"); temptemp.Add("CWIR"); temptemp.Add("CLPR");
            Templates.Add(temptemp);

            temptemp = new List<string>();
            temptemp.Add("WBP9"); temptemp.Add("WTHP"); //pressures
            temptemp.Add("WBHP"); temptemp.Add("FPR");
            temptemp.Add("RPR");
            Templates.Add(temptemp);

            temptemp = new List<string>();
            temptemp.Add("WWCT"); //wct
            temptemp.Add("FWCT");
            temptemp.Add("GWCT");
            temptemp.Add("CWCT");
            Templates.Add(temptemp);

            #endregion
        }

        void UpdateVisibleControls()
        {

        }

        private List<int> ListSelectedIndex = new List<int>();

        public void UpdateGridData()
        {
            ListSelectedIndex.Clear();
            gridData.VirtualMode = false;
            gridData.ColumnCount = listNames.SelectedItems.Count * listKeywords.SelectedItems.Count + 1;
            gridData.RowCount = Vectors.PARAMS.Count;
            gridData.Columns[0].HeaderText = "Date";
            ListSelectedIndex.Add(0);
            //zg.CreateGraphics();
            zg.GraphPane.Title.Text = "";
            zg.GraphPane.XAxis.Title.Text = "";
            zg.GraphPane.YAxis.Title.Text = "";
            zg.GraphPane.CurveList.Clear();
            zg.GraphPane.XAxis.Title.Text = "DATE";
            zg.GraphPane.XAxis.Title.IsVisible = true;
            zg.GraphPane.YAxis.Scale.FontSpec.Size = 6.0f;
            zg.GraphPane.XAxis.Scale.FontSpec.Size = 6.0f;
            zg.GraphPane.IsFontsScaled = true;
            zg.GraphPane.Legend.FontSpec.Size = 6.0f;

            int ic = 1;
            foreach (Object selectedwell in listNames.SelectedItems)
                foreach (CStorage.CVector.CompressedItem item in Vectors.CompressedList)
                    if (item.Name == selectedwell.ToString())
                    {
                        foreach (Object selectedkeyword in listKeywords.SelectedItems)
                        {
                            for (int i = 0; i < item.Keyword.Count; i++)
                                if (selectedkeyword.ToString() == item.Keyword[i])
                                {
                                    if (ic >= gridData.ColumnCount)
                                        continue;
                                    gridData.Columns[ic].Name = item.Keyword[i] + ':' + selectedwell.ToString();
                                    ListSelectedIndex.Add(item.Index[i]);
                                    //zg.GraphPane.Title += " " + item.Keyword[i];
                                    double[] x = new double[gridData.Rows.Count];
                                    double[] y = new double[gridData.Rows.Count];
                                    PointPairList values = new PointPairList();
                                    DateTime dates;
                                    ymin = 0;
                                    ymax = 0;
                                    for (int ii = 0; ii < gridData.Rows.Count; ii++)
                                    {
                                        y[ii] = Vectors.PARAMS[ii][ListSelectedIndex[ic]];
                                        if (ymin > y[ii]) ymin = y[ii];
                                        if (ymax < y[ii]) ymax = y[ii];
                                        if (selectedkeyword.ToString().Contains("WIR") || selectedkeyword.ToString().Contains("WIT"))
                                            y[ii] *= storage.MF.Injmult;
                                        dates = Vectors.STARTDATE.AddDays(Vectors.PARAMS[ii][0]);// new DateTime((int)Storage.Vectors.PARAMS[ii][4], (int)Storage.Vectors.PARAMS[ii][3], (int)Storage.Vectors.PARAMS[ii][2]);
                                        values.Add(new XDate(dates), y[ii]);
                                    }
                                    string word = selectedkeyword.ToString().Substring(1);
                                    LineItem line = zg.GraphPane.AddCurve("", values, Color.Black, SymbolType.None);
                                    line.IsY2Axis = true;

                                    #region WORDS
                                    switch (word)
                                    {
                                        case "OPR":
                                            line.Color = Color.Red;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "OPT":
                                            line.Color = Color.Red;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "WPR":
                                            line.Color = Color.Blue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "WPT":
                                            line.Color = Color.Blue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "WIR":
                                            line.Color = Color.DarkBlue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "WIT":
                                            line.Color = Color.DarkBlue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "LPR":
                                            line.Color = Color.Green;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "LPT":
                                            line.Color = Color.Green;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "WCT":
                                            line.Color = Color.Blue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "BHP":
                                            line.Color = Color.LightGray;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "BP9":
                                            line.Color = Color.Black;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.None;
                                            line.Line.Width = 3.0f;
                                            break;
                                        case "OPRH":
                                            line.Color = Color.Red;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Red;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Red;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "OPTH":
                                            line.Color = Color.Red;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Red;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Red;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "WPRH":
                                            line.Color = Color.Blue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Blue;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Blue;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "WPTH":
                                            line.Color = Color.Blue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Blue;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Blue;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "WIRH":
                                            line.Color = Color.DarkBlue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.DarkBlue;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.DarkBlue;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "WITH":
                                            line.Color = Color.DarkBlue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.DarkBlue;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.DarkBlue;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "LPRH":
                                            line.Color = Color.Green;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Border.Color = Color.Green;
                                            line.Symbol.Fill.Color = Color.Green;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "LPTH":
                                            line.Color = Color.Green;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Green;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Green;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "WCTH":
                                            line.Color = Color.Blue;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Blue;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Blue;
                                            line.Symbol.Size = 3.0f;
                                            line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                                            break;
                                        case "BHPH":
                                            line.Color = Color.LightGray;
                                            line.Line.IsVisible = false;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.LightGray;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.LightGray;
                                            line.Symbol.Size = 3.0f;
                                            break;
                                        case "THPH":
                                            line.Color = Color.Black;
                                            line.Line.IsVisible = false;
                                            line.Label.Text = selectedkeyword.ToString();
                                            line.Symbol.Type = SymbolType.Circle;
                                            line.Symbol.Border.Color = Color.Black;
                                            line.Symbol.Fill.Type = FillType.Solid;
                                            line.Symbol.Fill.Color = Color.Black;
                                            line.Symbol.Size = 4.0f;
                                            break;
                                    }
                                    #endregion

                                    ic++;
                                }
                        }
                    }

            zg.GraphPane.XAxis.Type = AxisType.Date;
            xmin = new XDate(Vectors.STARTDATE);
            xmax = new XDate(Vectors.STARTDATE.AddDays(Vectors.PARAMS[Vectors.NTIME - 1][0]));
            //zg.GraphPane.YAxis.Scale.MinAuto = true;
            //zg.GraphPane.YAxis.Scale.MaxAuto = true;
            //zg.GraphPane.XAxis.Scale.MinAuto = true;
            //zg.GraphPane.XAxis.Scale.MaxAuto = true;
            //zg.GraphPane.IsBoundedRanges = true;
            ymin = zg.GraphPane.YAxis.Scale.Min;
            ymax = zg.GraphPane.YAxis.Scale.Max;

            zg.GraphPane.XAxis.MajorGrid.IsVisible = true;
            zg.GraphPane.XAxis.MinorGrid.IsVisible = true;
            zg.GraphPane.XAxis.MajorGrid.DashOn = 10;
            zg.GraphPane.XAxis.MajorGrid.DashOff = 5;
            zg.GraphPane.XAxis.MinorGrid.DashOn = 2;
            zg.GraphPane.XAxis.MinorGrid.DashOff = 1;

            zg.GraphPane.YAxis.MajorGrid.IsVisible = true;
            zg.GraphPane.YAxis.MinorGrid.IsVisible = true;
            zg.GraphPane.YAxis.MajorGrid.DashOn = 10;
            zg.GraphPane.YAxis.MajorGrid.DashOff = 5;
            zg.GraphPane.YAxis.MinorGrid.DashOn = 2;
            zg.GraphPane.YAxis.MinorGrid.DashOff = 1;

            zg.AxisChange();

            PaintEvents();

            RedLine();

            gridData.VirtualMode = true;
        }
        /// <summary>
        /// Paint redline for current date
        /// </summary>
        public void RedLine()
        {
            PointPairList val = new PointPairList();
            DateTime date;
            //int ii = Math.Min(Storage.MF.comboBox1.SelectedIndex, Storage.Vectors.PARAMS.Count - 1);
            int ii = Math.Min(Vectors.IndexOfDate(storage.MF.comboBox1.SelectedItem.ToString()), Vectors.PARAMS.Count - 1);
            if (listKeywords.SelectedItems.Count < zg.GraphPane.CurveList.Count)
                zg.GraphPane.CurveList.RemoveAt(zg.GraphPane.CurveList.Count - 1);
            date = Vectors.Dates[ii];// new DateTime((int)Storage.Vectors.PARAMS[ii][4], (int)Storage.Vectors.PARAMS[ii][3], (int)Storage.Vectors.PARAMS[ii][2]);
            val.Add(new XDate(date), 0);
            val.Add(new XDate(date), zg.GraphPane.YAxis.Scale.Max);
            LineItem red = zg.GraphPane.AddCurve("", val, Color.Red, SymbolType.None);
            red.Line.Width = 1.0f;
            zg.Invalidate();
        }
        /// <summary>
        /// Paint different color squares for each event on a current well
        /// </summary>
        public void PaintEvents()
        {
            if (storage.MF.events)
            {
                if (Type_Box.SelectedIndex != 2) return;
                double size = 0;
                PointPairList squares = new PointPairList();
                foreach (Object selected in listNames.SelectedItems)
                {
                    foreach (CStorage.DateEvent ev in storage.Wells[storage.FindWell(selected.ToString())].events)
                    {
                        foreach (CStorage.Event op in ev.operations)
                        {
                            squares.Clear();
                            double date = new XDate(ev.date);
                            #region Define Square param
                            switch (op.name)
                            {
                                case "COMPDAT":
                                    squares.Add(date, size);
                                    LineItem comp = zg.GraphPane.AddCurve("", squares, Color.Brown, SymbolType.Square);
                                    comp.Line.IsVisible = false;
                                    comp.Symbol.Fill.Color = Color.Brown;
                                    comp.Symbol.Fill.Type = FillType.Solid;
                                    comp.Symbol.Border.Color = Color.Black;
                                    comp.Symbol.Size = 8;
                                    break;
                                case "WPIMULT":
                                    squares.Add(date, size);
                                    LineItem wpi = zg.GraphPane.AddCurve("", squares, Color.Gray, SymbolType.Square);
                                    wpi.Line.IsVisible = false;
                                    wpi.Symbol.Size = 5;
                                    wpi.Symbol.Fill.Type = FillType.Solid;
                                    wpi.Symbol.Fill.Color = Color.Gray;
                                    wpi.Symbol.Border.Color = Color.Black;
                                    break;
                                case "WINJMULT":
                                    squares.Add(date, size);
                                    LineItem winj = zg.GraphPane.AddCurve("", squares, Color.DarkBlue, SymbolType.Square);
                                    winj.Symbol.Size = 5;
                                    winj.Symbol.Fill.Type = FillType.Solid;
                                    winj.Symbol.Fill.Color = Color.DarkBlue;
                                    winj.Symbol.Border.Color = Color.Black;
                                    break;
                                case "WTMULT":
                                    squares.Add(date, size);
                                    LineItem wt = zg.GraphPane.AddCurve("", squares, Color.Black, SymbolType.Square);
                                    wt.Symbol.Size = 5;
                                    wt.Symbol.Fill.Type = FillType.Solid;
                                    wt.Symbol.Fill.Color = Color.Black;
                                    wt.Symbol.Border.Color = Color.Black;
                                    break;
                                case "ACTIONX":
                                    squares.Add(date, size);
                                    LineItem act = zg.GraphPane.AddCurve("", squares, Color.Green, SymbolType.Square);
                                    act.Symbol.Size = 8;
                                    act.Symbol.Fill.Type = FillType.Solid;
                                    act.Symbol.Fill.Color = Color.Green;
                                    act.Symbol.Border.Color = Color.Black;
                                    break;
                                case "WELOPEN":
                                    squares.Add(date, size);
                                    LineItem open = zg.GraphPane.AddCurve("", squares, Color.Red, SymbolType.Square);
                                    open.Symbol.Size = 8;
                                    open.Symbol.Fill.Type = FillType.Solid;
                                    open.Symbol.Fill.Color = Color.Red;
                                    open.Symbol.Border.Color = Color.Black;
                                    break;
                                default:
                                    break;
                            }
                            #endregion
                        }
                    }
                }
            }
        }

        private void gridDataOnCellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                string Date = Vectors.PARAMS[e.RowIndex][2].ToString() +
                    "." + Vectors.PARAMS[e.RowIndex][3].ToString() +
                    "." + Vectors.PARAMS[e.RowIndex][4].ToString();

                e.Value = Date;
            }
            else
                e.Value = Vectors.PARAMS[e.RowIndex][ListSelectedIndex[e.ColumnIndex]];
        }

        private void listNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            string name = "";
            for (int i = 0; i < listNames.SelectedIndices.Count; i++)
            {
                name += listNames.SelectedItems[i].ToString() + "; ";
            }
            if (name != "")
                Text = name.Substring(0, name.Length - 2);
            if (listNames.SelectedIndex == -1) return;
            if (IsSync)
            {
                int selInd = listNames.SelectedIndex;

                for (int i = 0; i < storage.MF.plots.Count; i++)
                {
                    if (!storage.MF.Updated.Contains(i))
                        if (storage.MF.plots[i].IsSync)
                        {
                            storage.MF.Updated.Add(number);
                            storage.MF.plots[i].listNames.SelectedIndices.Clear();
                            storage.MF.plots[i].listNames.SelectedIndex = selInd;
                            //storage.MF.plots[i].listNames.SelectedItem = storage.MF.plots[i].listNames.Items[listNames.SelectedIndex];
                            storage.MF.plots[i].UpdateGridData();
                            storage.MF.plots[i].UpdateTemplate();
                        }
                }
                if (storage.MF.Updated.Count > 0)
                    if (number == storage.MF.Updated[0])
                        storage.MF.Updated.Clear();
                if (storage.MF.count != 0)
                    storage.MF.plot.Already = false;
            }
            UpdateGridData();
            UpdateTemplate();
        }

        private void listKeywords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listKeywords.SelectedIndex == -1) return;
            UpdateGridData();

        }

        private void Type_Box_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region select type of listbox1
            switch (Type_Box.SelectedIndex)
            {
                case -1: break;
                case 0:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Field;
                    break;
                case 1:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Group;
                    break;
                case 2:
                    //  listNames.ContextMenuStrip = WellContextMenu;
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Well;
                    break;
                case 3:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Aquifer;
                    break;
                case 4:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Region;
                    break;
                case 5:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Connection;
                    break;
                case 6:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Other;
                    break;
                default:
                    Type_BoxSelectedType = CStorage.CVector.EclipseNamesOptions.Well;
                    break;
            }
            #endregion
            Fill_listNames();
            Fill_listKeywords();
            if (listNames.Items.Count > 0) listNames.SelectedIndex = 0;
            listTemplates_SelectedIndexChanged(this, e);
        }

        private void Fill_listNames()
        {
            listNames.BeginUpdate();
            listNames.Items.Clear();
            foreach (CStorage.CVector.CompressedItem item in Vectors.CompressedList)
            {
                if (item.Type == Type_BoxSelectedType)
                    if (item.Type == CStorage.CVector.EclipseNamesOptions.Well)
                    {
                        if (item.Name != "")
                            if (storage.FindWell(item.Name) != -1)
                                if (storage.Wells[storage.FindWell(item.Name)].InFilter)
                                    listNames.Items.Add(item.Name);
                    }
                    else
                        listNames.Items.Add(item.Name);
            }
            listNames.EndUpdate();
        }

        public void Fill_listVectors()
        {
            listVectors.BeginUpdate();
            listVectors.Items.Clear();
            listVectors.Items.Add(Vectors.creationTime.ToLongTimeString());
            if (storage.SecVec != null)
                listVectors.Items.Add("sec:" + storage.SecVec.creationTime.ToLongTimeString());
            foreach (CStorage.CVector vec in storage.AllVectors)
            {
                listVectors.Items.Add("adapt" + storage.AllVectors.IndexOf(vec).ToString() + ": " + vec.creationTime.ToLongTimeString());
            }
            listVectors.EndUpdate();
        }

        private void Fill_listKeywords()
        {
            listKeywords.BeginUpdate();
            listKeywords.Items.Clear();
            switch (Type_BoxSelectedType)
            {
                case CStorage.CVector.EclipseNamesOptions.Well:
                    listKeywords.Items.AddRange(Vectors.WellKeywords.ToArray<string>());
                    break;
                case CStorage.CVector.EclipseNamesOptions.Field:
                    listKeywords.Items.AddRange(Vectors.FieldKeywords.ToArray<string>());
                    break;
                case CStorage.CVector.EclipseNamesOptions.Region:
                    listKeywords.Items.AddRange(Vectors.RegionKeywords.ToArray<string>());
                    break;
                case CStorage.CVector.EclipseNamesOptions.Group:
                    listKeywords.Items.AddRange(Vectors.GroupKeywords.ToArray<string>());
                    break;
                case CStorage.CVector.EclipseNamesOptions.Aquifer:
                    listKeywords.Items.AddRange(Vectors.AquiferKeywords.ToArray<string>());
                    break;
                case CStorage.CVector.EclipseNamesOptions.Connection:
                    listKeywords.Items.AddRange(Vectors.ConnectionKeywords.ToArray<string>());
                    break;
                default:
                    listKeywords.Items.Clear();
                    break;
            }
            listKeywords.EndUpdate();
        }

        private void listTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region select type of template
            switch (listTemplates.SelectedIndex)
            {
                case -1: break;

                case 0: // Totals
                    listKeywords.ClearSelected();
                    for (int i = 0; i < listKeywords.Items.Count; i++)
                        for (int j = 0; j < Templates[0].Count; j++)
                            if (listKeywords.Items[i].ToString().Contains(Templates[0][j]))
                                listKeywords.SelectedIndex = i;
                    break;

                case 1: // Rates
                    listKeywords.ClearSelected();
                    for (int i = 0; i < listKeywords.Items.Count; i++)
                        for (int j = 0; j < Templates[1].Count; j++)
                            if (listKeywords.Items[i].ToString().Contains(Templates[1][j]))
                                listKeywords.SelectedIndex = i;
                    break;

                case 2: // Pressures
                    listKeywords.ClearSelected();
                    for (int i = 0; i < listKeywords.Items.Count; i++)
                        for (int j = 0; j < Templates[2].Count; j++)
                            if (listKeywords.Items[i].ToString().Contains(Templates[2][j]))
                                listKeywords.SelectedIndex = i;
                    break;

                case 3://OilRate+WCT
                    listKeywords.ClearSelected();
                    for (int i = 0; i < listKeywords.Items.Count; i++)
                        for (int j = 0; j < Templates[3].Count; j++)
                            if (listKeywords.Items[i].ToString().Contains(Templates[3][j]))
                                listKeywords.SelectedIndex = i;
                    break;
                default:
                    MessageBox.Show("wrong thing selected");
                    break;
            }
            #endregion
            UpdateTemplate();
        }

        public void UpdateTemplate()
        {
            if (listTemplates.SelectedIndex == -1)
                return;
            int num = -1;
            foreach (CProperty pr in prop)
            {
                if (pr.name.Equals(listTemplates.SelectedItem.ToString()))
                {
                    num = prop.IndexOf(pr);
                    break;
                }
            }
            if (num == -1)
            {
                string name = listTemplates.Items[listTemplates.SelectedIndex].ToString();
                prop.Add(new CProperty(name, true, CProperty.GraphType.graph, GetTitle(), GetLineList(), GetSymbolList(), GetXAxis(), GetYAxis()));
            }
            else
            {
                SendLines(prop[num]);
                SendSymbols(prop[num]);
                SendTitle(prop[num]);
                SendXAxis(prop[num]);
                SendYAxis(prop[num]);
            }
        }

        /*
        private void InitializeComponent()
        {
            
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.plotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotToolStripMenuItem,
            this.tableToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(282, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // plotToolStripMenuItem
            // 
            this.plotToolStripMenuItem.Name = "plotToolStripMenuItem";
            this.plotToolStripMenuItem.Size = new System.Drawing.Size(47, 24);
            this.plotToolStripMenuItem.Text = "Plot";
            this.plotToolStripMenuItem.Click += new System.EventHandler(this.plotToolStripMenuItem_Click);
            // 
            // tableToolStripMenuItem
            // 
            this.tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            this.tableToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
            this.tableToolStripMenuItem.Text = "Table";
            this.tableToolStripMenuItem.Click += new System.EventHandler(this.tableToolStripMenuItem_Click);
            // 
            // DataChartScreen
            // 
            this.ClientSize = new System.Drawing.Size(282, 255);
            this.Controls.Add(this.menuStrip1);
            this.Name = "DataChartScreen";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
             

        }
        */
        private void plotToolStripMenuItem_Click(object sender, EventArgs e)
        {
            zg.BringToFront();
        }

        private void tableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            zg.SendToBack();
        }

        private void DataChartScreen_Load(object sender, EventArgs e)
        {
            //zg.ContextMenuStrip.Items.Add(CMSChart.Items[1]);
        }

        private void DataChartScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (number == -1)
                storage.MF.count = 0;
            else
            {
                storage.MF.plots.Remove(storage.MF.plots[number]);
                for (int i = number; i < storage.MF.plots.Count; i++)
                {
                    storage.MF.plots[i].number--;
                }
            }
        }


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gridData = new System.Windows.Forms.DataGridView();
            this.listNames = new System.Windows.Forms.ListBox();
            this.listKeywords = new System.Windows.Forms.ListBox();
            this.Type_Box = new System.Windows.Forms.ComboBox();
            this.listTemplates = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.plotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Scaling = new System.Windows.Forms.ToolStripMenuItem();
            this.tableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.examinationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetAxesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Synch = new System.Windows.Forms.ToolStripComboBox();
            this.onTopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.zg = new ZedGraph.ZedGraphControl();
            this.CMSChart = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.saveBitmapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listVectors = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.CMSChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridData
            // 
            this.gridData.AllowUserToAddRows = false;
            this.gridData.AllowUserToDeleteRows = false;
            this.gridData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridData.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.gridData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridData.Location = new System.Drawing.Point(230, 20);
            this.gridData.Margin = new System.Windows.Forms.Padding(2);
            this.gridData.Name = "gridData";
            this.gridData.ReadOnly = true;
            this.gridData.RowTemplate.Height = 24;
            this.gridData.Size = new System.Drawing.Size(484, 425);
            this.gridData.TabIndex = 0;
            this.gridData.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.gridDataOnCellValueNeeded);
            // 
            // listNames
            // 
            this.listNames.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listNames.FormattingEnabled = true;
            this.listNames.Location = new System.Drawing.Point(9, 25);
            this.listNames.Margin = new System.Windows.Forms.Padding(2);
            this.listNames.Name = "listNames";
            this.listNames.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listNames.Size = new System.Drawing.Size(103, 394);
            this.listNames.TabIndex = 1;
            this.listNames.SelectedIndexChanged += new System.EventHandler(this.listNames_SelectedIndexChanged);
            // 
            // listKeywords
            // 
            this.listKeywords.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listKeywords.FormattingEnabled = true;
            this.listKeywords.Location = new System.Drawing.Point(733, 27);
            this.listKeywords.Margin = new System.Windows.Forms.Padding(2);
            this.listKeywords.Name = "listKeywords";
            this.listKeywords.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listKeywords.Size = new System.Drawing.Size(103, 420);
            this.listKeywords.Sorted = true;
            this.listKeywords.TabIndex = 4;
            this.listKeywords.SelectedIndexChanged += new System.EventHandler(this.listKeywords_SelectedIndexChanged);
            // 
            // Type_Box
            // 
            this.Type_Box.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Type_Box.FormattingEnabled = true;
            this.Type_Box.Items.AddRange(new object[] {
            "Field",
            "Group",
            "Well",
            "Aquifer",
            "Region",
            "Connection",
            "Other"});
            this.Type_Box.Location = new System.Drawing.Point(9, 427);
            this.Type_Box.Margin = new System.Windows.Forms.Padding(2);
            this.Type_Box.Name = "Type_Box";
            this.Type_Box.Size = new System.Drawing.Size(103, 21);
            this.Type_Box.TabIndex = 6;
            this.Type_Box.SelectedIndexChanged += new System.EventHandler(this.Type_Box_SelectedIndexChanged);
            // 
            // listTemplates
            // 
            this.listTemplates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listTemplates.ForeColor = System.Drawing.SystemColors.InfoText;
            this.listTemplates.FormattingEnabled = true;
            this.listTemplates.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.listTemplates.Items.AddRange(new object[] {
            "Totals",
            "Rates",
            "Pressure",
            "WCT"});
            this.listTemplates.Location = new System.Drawing.Point(116, 25);
            this.listTemplates.Margin = new System.Windows.Forms.Padding(2);
            this.listTemplates.Name = "listTemplates";
            this.listTemplates.Size = new System.Drawing.Size(103, 186);
            this.listTemplates.TabIndex = 2;
            this.listTemplates.SelectedIndexChanged += new System.EventHandler(this.listTemplates_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotToolStripMenuItem,
            this.tableToolStripMenuItem,
            this.examinationToolStripMenuItem,
            this.resetAxesToolStripMenuItem,
            this.saveSettingsToolStripMenuItem,
            this.Synch,
            this.onTopToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(844, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // plotToolStripMenuItem
            // 
            this.plotToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Scaling});
            this.plotToolStripMenuItem.Name = "plotToolStripMenuItem";
            this.plotToolStripMenuItem.Size = new System.Drawing.Size(40, 23);
            this.plotToolStripMenuItem.Text = "Plot";
            this.plotToolStripMenuItem.Click += new System.EventHandler(this.plotToolStripMenuItem_Click_1);
            // 
            // Scaling
            // 
            this.Scaling.Name = "Scaling";
            this.Scaling.Size = new System.Drawing.Size(152, 22);
            this.Scaling.Text = "Maximize";
            this.Scaling.Click += new System.EventHandler(this.Scaling_Click);
            // 
            // tableToolStripMenuItem
            // 
            this.tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            this.tableToolStripMenuItem.Size = new System.Drawing.Size(48, 23);
            this.tableToolStripMenuItem.Text = "Table";
            this.tableToolStripMenuItem.Click += new System.EventHandler(this.tableToolStripMenuItem_Click_1);
            // 
            // examinationToolStripMenuItem
            // 
            this.examinationToolStripMenuItem.Name = "examinationToolStripMenuItem";
            this.examinationToolStripMenuItem.Size = new System.Drawing.Size(84, 23);
            this.examinationToolStripMenuItem.Text = "Examination";
            this.examinationToolStripMenuItem.Click += new System.EventHandler(this.examinationToolStripMenuItem_Click);
            // 
            // resetAxesToolStripMenuItem
            // 
            this.resetAxesToolStripMenuItem.Name = "resetAxesToolStripMenuItem";
            this.resetAxesToolStripMenuItem.Size = new System.Drawing.Size(61, 23);
            this.resetAxesToolStripMenuItem.Text = "Settings";
            this.resetAxesToolStripMenuItem.Click += new System.EventHandler(this.resetAxesToolStripMenuItem_Click);
            // 
            // saveSettingsToolStripMenuItem
            // 
            this.saveSettingsToolStripMenuItem.Name = "saveSettingsToolStripMenuItem";
            this.saveSettingsToolStripMenuItem.Size = new System.Drawing.Size(88, 23);
            this.saveSettingsToolStripMenuItem.Text = "Save Settings";
            this.saveSettingsToolStripMenuItem.Click += new System.EventHandler(this.saveSettingsToolStripMenuItem_Click);
            // 
            // Synch
            // 
            this.Synch.Items.AddRange(new object[] {
            "Synchronized",
            "Independently"});
            this.Synch.Name = "Synch";
            this.Synch.Size = new System.Drawing.Size(92, 23);
            this.Synch.SelectedIndexChanged += new System.EventHandler(this.Synch_SelectedIndexChanged);
            this.Synch.Click += new System.EventHandler(this.Synch_Click);
            // 
            // onTopToolStripMenuItem
            // 
            this.onTopToolStripMenuItem.Image = global::Essence_graphics.Properties.Resources.no;
            this.onTopToolStripMenuItem.Name = "onTopToolStripMenuItem";
            this.onTopToolStripMenuItem.Size = new System.Drawing.Size(75, 23);
            this.onTopToolStripMenuItem.Text = "On Top";
            this.onTopToolStripMenuItem.Click += new System.EventHandler(this.onTopToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.statusStrip1.Location = new System.Drawing.Point(0, 444);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
            this.statusStrip1.Size = new System.Drawing.Size(844, 22);
            this.statusStrip1.TabIndex = 6;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 17);
            // 
            // zg
            // 
            this.zg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.zg.Location = new System.Drawing.Point(230, 20);
            this.zg.Name = "zg";
            this.zg.ScrollGrace = 0D;
            this.zg.ScrollMaxX = 0D;
            this.zg.ScrollMaxY = 0D;
            this.zg.ScrollMaxY2 = 0D;
            this.zg.ScrollMinX = 0D;
            this.zg.ScrollMinY = 0D;
            this.zg.ScrollMinY2 = 0D;
            this.zg.Size = this.gridData.Size;
            this.zg.TabIndex = 5;
            this.zg.ContextMenuBuilder += new ZedGraph.ZedGraphControl.ContextMenuBuilderEventHandler(this.zg_ContextMenuBuilder);
            this.zg.ZoomEvent += new ZedGraph.ZedGraphControl.ZoomEventHandler(this.zg_ZoomEvent);
            this.zg.MouseDown += new System.Windows.Forms.MouseEventHandler(this.zg_MouseDown);
            this.zg.MouseUp += new System.Windows.Forms.MouseEventHandler(this.zg_MouseUp);
            this.zg.DoubleClickEvent += new ZedGraph.ZedGraphControl.ZedMouseEventHandler(this.zg_DoubleClickEvent);
            this.zg.Load += new System.EventHandler(this.zg_Load);
            this.zg.DragDrop += new System.Windows.Forms.DragEventHandler(this.zg_DragDrop);
            this.zg.MouseClick += new System.Windows.Forms.MouseEventHandler(this.zg_MouseClick);
            this.zg.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.zg_MouseDoubleClick);
            this.zg.MouseEnter += new System.EventHandler(this.zg_MouseEnter);
            this.zg.MouseMove += new System.Windows.Forms.MouseEventHandler(this.zg_MouseMove);
            this.zg.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.zg_MouseWheel);
            // 
            // CMSChart
            // 
            this.CMSChart.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveBitmapToolStripMenuItem,
            this.setupToolStripMenuItem});
            this.CMSChart.Name = "CMSChart";
            this.CMSChart.Size = new System.Drawing.Size(140, 48);
            // 
            // saveBitmapToolStripMenuItem
            // 
            this.saveBitmapToolStripMenuItem.Name = "saveBitmapToolStripMenuItem";
            this.saveBitmapToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.saveBitmapToolStripMenuItem.Text = "Save bitmap";
            this.saveBitmapToolStripMenuItem.Click += new System.EventHandler(this.saveBitmapToolStripMenuItem_Click);
            // 
            // setupToolStripMenuItem
            // 
            this.setupToolStripMenuItem.Name = "setupToolStripMenuItem";
            this.setupToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.setupToolStripMenuItem.Text = "Setup";
            this.setupToolStripMenuItem.Click += new System.EventHandler(this.setupToolStripMenuItem_Click);
            // 
            // listVectors
            // 
            this.listVectors.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listVectors.ForeColor = System.Drawing.SystemColors.InfoText;
            this.listVectors.FormattingEnabled = true;
            this.listVectors.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.listVectors.Location = new System.Drawing.Point(116, 233);
            this.listVectors.Margin = new System.Windows.Forms.Padding(2);
            this.listVectors.Name = "listVectors";
            this.listVectors.Size = new System.Drawing.Size(103, 186);
            this.listVectors.TabIndex = 3;
            this.listVectors.SelectedIndexChanged += new System.EventHandler(this.listVectors_SelectedIndexChanged);
            // 
            // DataChartScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 466);
            this.Controls.Add(this.listVectors);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.listTemplates);
            this.Controls.Add(this.Type_Box);
            this.Controls.Add(this.listKeywords);
            this.Controls.Add(this.listNames);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.zg);
            this.Controls.Add(this.gridData);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "DataChartScreen";
            this.Text = "Plot";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DataChartScreen_FormClosed);
            this.Load += new System.EventHandler(this.DataChartScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.CMSChart.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.DataGridView gridData;
        public System.Windows.Forms.ListBox listNames;
        private System.Windows.Forms.ListBox listKeywords;
        private System.Windows.Forms.ComboBox Type_Box;
        public System.Windows.Forms.ListBox listTemplates;
        public ZedGraphControl zg;

        private void zg_MouseEnter(object sender, EventArgs e)
        {
            //zg.GraphPane.ReverseTransform();
        }

        private void zg_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
            {

            }
            if (e.Delta < 0)
            {

            }
        }

        private void zg_Load(object sender, EventArgs e)
        {

        }

        private void zg_MouseMove(object sender, MouseEventArgs e)
        {
            CurveItem curve;
            int index;

            double x, y;
            bool result = zg.GraphPane.FindNearestPoint(e.Location, out curve, out index);
            if (result)
            {
                x = curve[index].X;
                y = curve[index].Y;
                //x = Math.Round(x, 2);
                DateTime xx = new XDate(x);
                string date = xx.ToShortDateString();
                y = Math.Round(y, 2);
                string text = string.Format("{0}; X: {1}; Y: {2}", curve.Label.Text, date, y);
                toolStripStatusLabel1.Text = text;
            }
            else
            {
                zg.GraphPane.ReverseTransform(e.Location, out x, out y);
                DateTime xx = new XDate(x);
                string date = xx.ToShortDateString();
                y = Math.Round(y, 2);
                toolStripStatusLabel1.Text = string.Format("X: {0}; Y: {1}", date, y);
            }
        }

        private void zg_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void examinationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            storage.ex = new Windows.Exam(storage, Vectors);
            storage.ex.Show();
        }

        private void zg_DragDrop(object sender, DragEventArgs e)
        {

        }

        private void zg_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                prevlock = e.Location;
            }
        }

        private void zg_MouseUp(object sender, MouseEventArgs e)
        {
            //if (e.Button != MouseButtons.Left) return;
            //if (prevlock != e.Location)
            //{
            //    Point last = new Point(e.X, e.Y);
            //    double newmin, newmax, y1, y2, y0;

            //    zg.GraphPane.ReverseTransform(new PointF(prevlock.X, prevlock.Y), out newmin, out y1);
            //    zg.GraphPane.ReverseTransform(new PointF(last.X, last.Y), out newmax, out y2);
            //    if (newmin > newmax)
            //    {
            //        y0 = newmin;
            //        newmin = newmax;
            //        newmax = y0;
            //    }
            //    newmin = Math.Max(newmin, xmin);
            //    newmax = Math.Min(newmax, xmax);
            //    zg.GraphPane.XAxis.Scale.Min = newmin;
            //    zg.GraphPane.XAxis.Scale.Max = newmax;
            //    zg.AxisChange();
            //    zg.Invalidate();
            //}
        }

        private void zg_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //zg.GraphPane.XAxis.Scale.Min = xmin;
            //zg.GraphPane.XAxis.Scale.Max = xmax;
            //zg.GraphPane.YAxis.Scale.Max = ymax;
            //zg.GraphPane.YAxis.Scale.Min = ymin;
            //UpdateGridData();
            zg.GraphPane.YAxis.Scale.MinAuto = true;
            zg.GraphPane.YAxis.Scale.MaxAuto = true;
            zg.GraphPane.XAxis.Scale.MinAuto = true;
            zg.GraphPane.XAxis.Scale.MaxAuto = true;
            zg.GraphPane.IsBoundedRanges = true;
            zg.AxisChange();
            zg.Invalidate();
        }

        private void saveBitmapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "*.png|*.png|*.jpg|*.jpg|*.jpeg|*.jpeg|*.bmp|*.bmp|all files|*.*";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Bitmap bmp = zg.GraphPane.GetImage();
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

        private void setupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PlotSetup PS = new PlotSetup(zg);
            PS.ShowDialog();
            int num = -1;
            foreach (CProperty pr in prop)
            {
                if (pr.name.Equals(listTemplates.SelectedItem.ToString()))
                {
                    num = prop.IndexOf(pr);
                    break;
                }
            }
            if (num == -1)
                prop.Add(new CProperty(listTemplates.SelectedItem.ToString(), true, CProperty.GraphType.graph, GetTitle(), GetLineList(), GetSymbolList(), GetXAxis(), GetYAxis()));
            else
                prop[num] = new CProperty(listTemplates.SelectedItem.ToString(), true, CProperty.GraphType.graph, GetTitle(), GetLineList(), GetSymbolList(), GetXAxis(), GetYAxis());
        }

        private void listVectors_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listVectors.SelectedIndex == -1)
                return;
            bool IsSec = listVectors.Items[listVectors.SelectedIndex].ToString().Contains("sec");
            bool IsAdapt = listVectors.Items[listVectors.SelectedIndex].ToString().Contains("adapt");
            listNames.SelectedIndex = Math.Max(0, listNames.SelectedIndex);
            listTemplates.SelectedIndex = Math.Max(0, listTemplates.SelectedIndex);
            string well = listNames.Items[listNames.SelectedIndex].ToString();
            string template = listTemplates.Items[listTemplates.SelectedIndex].ToString();
            if (IsSec)
            {
                Vectors = storage.SecVec;
            }
            else
            {
                if (IsAdapt)
                {
                    int num = listVectors.SelectedIndex - 2;
                    Vectors = storage.AllVectors[num];
                }
                else
                    Vectors = storage.Vectors;
            }
            if (Vectors.Dates == null)
                MessageBox.Show("Please, reload vectors (File->Reload vectors or Sectors->Load/Reload Sector vectors)");
            else
            {
                Fill_listKeywords();
                Fill_listNames();
                Fill_listVectors();
                if (listNames.Items.Count == 0)
                    return;
                int wellNum = listNames.Items.IndexOf(well);
                listNames.SelectedIndex = (wellNum >= 0) ? wellNum : 0;
                int templateNum = listTemplates.Items.IndexOf(template);
                listTemplates.SelectedIndex = (templateNum >= 0) ? templateNum : 0;
                listTemplates_SelectedIndexChanged(sender, e);
                UpdateGridData();
            }
        }

        public CProperty.Title GetTitle()
        {
            return new CProperty.Title(zg.GraphPane.Title.IsVisible, zg.GraphPane.Title.FontSpec.Size);
        }

        public void SendTitle(CProperty pr)
        {
            zg.GraphPane.Title.IsVisible = pr.title.IsShow;
            zg.GraphPane.Title.FontSpec.Size = pr.title.Size;
        }

        public List<CProperty.Symbol> GetSymbolList()
        {
            List<CProperty.Symbol> res = new List<CProperty.Symbol>();
            for (int i = 0; i < zg.GraphPane.CurveList.Count; i++)
            {
                LineItem line = (LineItem)zg.GraphPane.CurveList[i];
                res.Add(new CProperty.Symbol(line.Symbol.Type, line.Symbol.Size, line.Symbol.Fill.Color));
            }
            return res;
        }

        public void SendSymbols(CProperty pr)
        {
            for (int i = 0; i < Math.Min(zg.GraphPane.CurveList.Count, pr.line.Count); i++)
            {
                LineItem line = (LineItem)zg.GraphPane.CurveList[i];
                line.Symbol.Type = pr.symbol[i].Type;
                line.Symbol.Size = pr.symbol[i].Size;
                line.Symbol.Fill.Color = pr.symbol[i].color;
            }
        }

        public List<CProperty.Line> GetLineList()
        {
            List<CProperty.Line> res = new List<CProperty.Line>();
            for (int i = 0; i < zg.GraphPane.CurveList.Count; i++)
            {
                LineItem line = (LineItem)zg.GraphPane.CurveList[i];
                res.Add(new CProperty.Line(line.Line.IsVisible, line.Line.Style, line.Line.Width, line.Line.Color));
            }
            return res;
        }

        public void SendLines(CProperty pr)
        {
            for (int i = 0; i < Math.Min(zg.GraphPane.CurveList.Count, pr.line.Count); i++)
            {
                LineItem line = (LineItem)zg.GraphPane.CurveList[i];
                line.Line.IsVisible = pr.line[i].IsVisible;
                line.Line.Style = pr.line[i].Style;
                line.Line.Width = pr.line[i].Width;
                line.Line.Color = pr.line[i].color;
            }
        }

        public CProperty.Axis GetXAxis()
        {
            XAxis axis = zg.GraphPane.XAxis;
            return new CProperty.Axis(axis.Title.FontSpec.Size, axis.Scale.FontSpec.Size, axis.Scale.MajorStep, axis.Scale.MinorStep,
                axis.MajorGrid.IsVisible, axis.MinorGrid.IsVisible, axis.MajorGrid.DashOn, axis.MajorGrid.DashOff, axis.MinorGrid.DashOn, axis.MinorGrid.DashOff);
        }

        public void SendXAxis(CProperty pr)
        {
            zg.GraphPane.XAxis.Title.FontSpec.Size = pr.XA.TitleSize;
            zg.GraphPane.XAxis.Scale.FontSpec.Size = pr.XA.ScaleSize;
            //zg.GraphPane.XAxis.Scale.MajorStep = pr.XA.Step;
            //zg.GraphPane.XAxis.Scale.MinorStep = pr.XA.MinorStep;
            //zg.GraphPane.XAxis.Min = pr.XA.Min;
            //zg.GraphPane.XAxis.Max = pr.XA.Max;
            zg.GraphPane.XAxis.MajorGrid.IsVisible = pr.XA.IsShowGrid;
            zg.GraphPane.XAxis.MinorGrid.IsVisible = pr.XA.IsShowMinorGrid;
            zg.GraphPane.XAxis.MajorGrid.DashOn = pr.XA.DashOn;
            zg.GraphPane.XAxis.MajorGrid.DashOff = pr.XA.DashOff;
            zg.GraphPane.XAxis.MinorGrid.DashOn = pr.XA.MinorDashOn;
            zg.GraphPane.XAxis.MinorGrid.DashOff = pr.XA.MinorDashOff;
        }

        public CProperty.Axis GetYAxis()
        {
            YAxis axis = zg.GraphPane.YAxis;
            return new CProperty.Axis(axis.Title.FontSpec.Size, axis.Scale.FontSpec.Size, axis.Scale.MajorStep, axis.Scale.MinorStep,
    axis.MajorGrid.IsVisible, axis.MinorGrid.IsVisible, axis.MajorGrid.DashOn, axis.MajorGrid.DashOff, axis.MinorGrid.DashOn, axis.MinorGrid.DashOff);
        }

        public void SendYAxis(CProperty pr)
        {
            zg.GraphPane.YAxis.Title.FontSpec.Size = pr.YA.TitleSize;
            zg.GraphPane.YAxis.Scale.FontSpec.Size = pr.YA.ScaleSize;
            //zg.GraphPane.YAxis.Step = pr.YA.Step;
            //zg.GraphPane.YAxis.MinorStep = pr.YA.MinorStep;
            //zg.GraphPane.YAxis.Min = pr.YA.Min;
            //zg.GraphPane.YAxis.Max = pr.YA.Max;
            zg.GraphPane.YAxis.MajorGrid.IsVisible = pr.YA.IsShowGrid;
            zg.GraphPane.YAxis.MinorGrid.IsVisible = pr.YA.IsShowMinorGrid;
            zg.GraphPane.YAxis.MajorGrid.DashOn = pr.YA.DashOn;
            zg.GraphPane.YAxis.MajorGrid.DashOff = pr.YA.DashOff;
            zg.GraphPane.YAxis.MinorGrid.DashOn = pr.YA.MinorDashOn;
            zg.GraphPane.YAxis.MinorGrid.DashOff = pr.YA.MinorDashOff;
        }

        public List<CProperty> prop = new List<CProperty>();

        public void SaveSettings(string name)
        {
            StreamWriter sw = new StreamWriter(name, false);
            foreach (CProperty pr in prop)
            {
                sw.WriteLine("property " + pr.name);
                sw.WriteLine((pr.IsTemplate) ? "template" : "single");
                sw.WriteLine((pr.type.Equals(CProperty.GraphType.graph)) ? "graph" : "plot");
                sw.WriteLine("title");
                sw.WriteLine((pr.title.IsShow) ? "1" : "0");
                sw.WriteLine(pr.title.Size.ToString());
                sw.WriteLine("lines " + pr.line.Count.ToString());
                string LineVisible = "";
                string LineStyle = "";
                string LineWidth = "";
                string LineColor = "";
                foreach (CProperty.Line line in pr.line)
                {
                    LineVisible += (line.IsVisible) ? "1 " : "0 ";
                    LineStyle += line.Style.ToString() + " ";
                    LineWidth += line.Width.ToString() + " ";
                    LineColor += line.color.Name + " ";
                }
                sw.WriteLine(LineVisible.Trim());
                sw.WriteLine(LineStyle.Trim());
                sw.WriteLine(LineWidth.Trim());
                sw.WriteLine(LineColor.Trim());
                string SymType = "";
                string SymSize = "";
                string SymColor = "";
                sw.WriteLine("symbols " + pr.symbol.Count.ToString());
                foreach (CProperty.Symbol sym in pr.symbol)
                {
                    SymType += sym.Type.ToString() + " ";
                    SymSize += sym.Size.ToString() + " ";
                    SymColor += sym.color.Name + " ";
                }
                sw.WriteLine(SymType.Trim());
                sw.WriteLine(SymSize.Trim());
                sw.WriteLine(SymColor.Trim());
                sw.WriteLine("xaxis");
                sw.WriteLine(pr.XA.TitleSize.ToString());
                sw.WriteLine(pr.XA.ScaleSize.ToString());
                sw.WriteLine(pr.XA.Step.ToString());
                sw.WriteLine(pr.XA.MinorStep.ToString());
                sw.WriteLine(pr.XA.Min.ToString());
                sw.WriteLine(pr.XA.Max.ToString());
                sw.WriteLine((pr.XA.IsShowGrid) ? "1" : "0");
                sw.WriteLine((pr.XA.IsShowMinorGrid) ? "1" : "0");
                sw.WriteLine(pr.XA.DashOn.ToString());
                sw.WriteLine(pr.XA.DashOff.ToString());
                sw.WriteLine(pr.XA.MinorDashOn.ToString());
                sw.WriteLine(pr.XA.MinorDashOff.ToString());
                sw.WriteLine("yaxis");
                sw.WriteLine(pr.YA.TitleSize.ToString());
                sw.WriteLine(pr.YA.ScaleSize.ToString());
                sw.WriteLine(pr.YA.Step.ToString());
                sw.WriteLine(pr.YA.MinorStep.ToString());
                //sw.WriteLine(pr.YA.Min.ToString());
                //sw.WriteLine(pr.YA.Max.ToString());
                sw.WriteLine((pr.YA.IsShowGrid) ? "1" : "0");
                sw.WriteLine((pr.YA.IsShowMinorGrid) ? "1" : "0");
                sw.WriteLine(pr.YA.DashOn.ToString());
                sw.WriteLine(pr.YA.DashOff.ToString());
                sw.WriteLine(pr.YA.MinorDashOn.ToString());
                sw.WriteLine(pr.YA.MinorDashOff.ToString());
            }
            sw.Close();
            sw.Dispose();
        }

        public void ReadSettings(string name)
        {
            StreamReader sr = new StreamReader(name);
            string current = sr.ReadLine();
            char[] splitters = new char[1];
            splitters[0] = ' ';
            string[] split;
            string template = "";
            bool IsTemp = true;
            CProperty.GraphType graphtype = new CProperty.GraphType();
            CProperty.Title ttl = new CProperty.Title();
            List<CProperty.Line> line = new List<CProperty.Line>();
            List<CProperty.Symbol> sym = new List<CProperty.Symbol>();
            CProperty.Axis xa = new CProperty.Axis();
            CProperty.Axis ya = new CProperty.Axis();
            do
            {
                split = current.Split(splitters);
                if (split[0].Equals("property"))
                {
                    template = split[1];
                    IsTemp = sr.ReadLine().Equals("template");
                    switch (sr.ReadLine())
                    {
                        case "graph":
                            graphtype = CProperty.GraphType.graph;
                            break;
                        case "plot":
                            graphtype = CProperty.GraphType.plot;
                            break;
                    }
                }
                if (split[0].Equals("title"))
                {
                    string isShow = sr.ReadLine();
                    string size = sr.ReadLine();
                    ttl = new CProperty.Title((isShow.Equals("1")), (float)Convert.ToDouble(size));
                }
                if (split[0].Equals("lines"))
                {
                    string[] visible = sr.ReadLine().Split(splitters);
                    string[] styles = sr.ReadLine().Split(splitters);
                    string[] widthes = sr.ReadLine().Split(splitters);
                    string[] colors = sr.ReadLine().Split(splitters);
                    for (int i = 0; i < visible.Count(); i++)
                    {
                        bool Is = visible[i].Equals("1");
                        System.Drawing.Drawing2D.DashStyle style = new System.Drawing.Drawing2D.DashStyle();
                        #region Style
                        switch (styles[i])
                        {
                            case "Custom":
                                style = System.Drawing.Drawing2D.DashStyle.Custom;
                                break;
                            case "Dash":
                                style = System.Drawing.Drawing2D.DashStyle.Dash;
                                break;
                            case "DashDot":
                                style = System.Drawing.Drawing2D.DashStyle.DashDot;
                                break;
                            case "DashDotDot":
                                style = System.Drawing.Drawing2D.DashStyle.DashDotDot;
                                break;
                            case "Dot":
                                style = System.Drawing.Drawing2D.DashStyle.Dot;
                                break;
                            case "Solid":
                                style = System.Drawing.Drawing2D.DashStyle.Solid;
                                break;
                        }
                        #endregion
                        float width = (float)Convert.ToDouble(widthes[i]);
                        Color color = Color.FromName(colors[i]);
                        line.Add(new CProperty.Line(Is, style, width, color));
                    }
                }
                if (split[0].Equals("symbols"))
                {
                    string[] types = sr.ReadLine().Split(splitters);
                    string[] sizes = sr.ReadLine().Split(splitters);
                    string[] colors = sr.ReadLine().Split(splitters);
                    for (int i = 0; i < types.Count(); i++)
                    {
                        SymbolType type = new SymbolType();
                        #region SymbolType
                        switch (types[i])
                        {
                            case "Circle":
                                type = SymbolType.Circle;
                                break;
                            case "Default":
                                type = SymbolType.Default;
                                break;
                            case "Diamond":
                                type = SymbolType.Diamond;
                                break;
                            case "HDash":
                                type = SymbolType.HDash;
                                break;
                            case "None":
                                type = SymbolType.None;
                                break;
                            case "Plus":
                                type = SymbolType.Plus;
                                break;
                            case "Square":
                                type = SymbolType.Square;
                                break;
                            case "Star":
                                type = SymbolType.Star;
                                break;
                            case "Triangle":
                                type = SymbolType.Triangle;
                                break;
                            case "TriangleDown":
                                type = SymbolType.TriangleDown;
                                break;
                            case "VDash":
                                type = SymbolType.VDash;
                                break;
                            case "XCross":
                                type = SymbolType.XCross;
                                break;
                        }
                        #endregion
                        float size = (float)Convert.ToDouble(sizes[i]);
                        Color color = Color.FromName(colors[i]);
                        sym.Add(new CProperty.Symbol(type, size, color));
                    }
                }
                if (split[0].Equals("xaxis"))
                {
                    float title = (float)Convert.ToDouble(sr.ReadLine());
                    float scale = (float)Convert.ToDouble(sr.ReadLine());
                    double step = Convert.ToDouble(sr.ReadLine());
                    double minstep = Convert.ToDouble(sr.ReadLine());
                    double min = Convert.ToDouble(sr.ReadLine());
                    double max = Convert.ToDouble(sr.ReadLine());
                    bool IsShow = sr.ReadLine().Equals("1");
                    bool IsShowMin = sr.ReadLine().Equals("1");
                    float on = (float)Convert.ToDouble(sr.ReadLine());
                    float off = (float)Convert.ToDouble(sr.ReadLine());
                    float minon = (float)Convert.ToDouble(sr.ReadLine());
                    float minoff = (float)Convert.ToDouble(sr.ReadLine());
                    xa = new CProperty.Axis(title, scale, step, minstep, IsShow, IsShowMin, on, off, minon, minoff);
                }
                if (split[0].Equals("yaxis"))
                {
                    float title = (float)Convert.ToDouble(sr.ReadLine());
                    float scale = (float)Convert.ToDouble(sr.ReadLine());
                    double step = Convert.ToDouble(sr.ReadLine());
                    double minstep = Convert.ToDouble(sr.ReadLine());
                    //double min = Convert.ToDouble(sr.ReadLine());
                    //double max = Convert.ToDouble(sr.ReadLine());
                    bool IsShow = sr.ReadLine().Equals("1");
                    bool IsShowMin = sr.ReadLine().Equals("1");
                    float on = (float)Convert.ToDouble(sr.ReadLine());
                    float off = (float)Convert.ToDouble(sr.ReadLine());
                    float minon = (float)Convert.ToDouble(sr.ReadLine());
                    float minoff = (float)Convert.ToDouble(sr.ReadLine());
                    ya = new CProperty.Axis(title, scale, step, minstep, IsShow, IsShowMin, on, off, minon, minoff);
                    prop.Add(new CProperty(template, IsTemp, graphtype, ttl, line, sym, xa, ya));
                    line.Clear();
                    sym.Clear();
                }
                current = sr.ReadLine();
            } while (current != null);
            sr.Close();
            sr.Dispose();
        }

        private void saveSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveSettings(storage.MF.DataFile.Dir + "\\Essence\\plot.set");
        }

        private void zg_ZoomEvent(ZedGraphControl sender, ZoomState oldState, ZoomState newState)
        {
            //sender.GraphPane.XAxis.Scale.Min = Math.Max(sender.GraphPane.XAxis.Scale.Min, xmin);
            //sender.GraphPane.XAxis.Scale.Max = Math.Min(sender.GraphPane.XAxis.Scale.Max, xmax);
            //sender.GraphPane.YAxis.Scale.Min = Math.Min(1.5 * ymin, Math.Max(sender.GraphPane.YAxis.Scale.Min, ymin));
            //sender.GraphPane.YAxis.Scale.Max = Math.Max(ymax * 0.5, Math.Min(sender.GraphPane.YAxis.Scale.Max, ymax));
        }

        private void resetAxesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            setupToolStripMenuItem_Click(sender, e);
            //zg.GraphPane.XAxis.Scale.Min = xmin;
            //zg.GraphPane.XAxis.Scale.Max = xmax;
            //zg.GraphPane.YAxis.Scale.Max = ymax;
            //zg.GraphPane.YAxis.Scale.Min = ymin;
            //UpdateGridData();
            //zg.GraphPane.XAxis.Scale.MaxAuto = true;
            //zg.GraphPane.YAxis.Scale.MaxAuto = true;
            //zg.GraphPane.XAxis.Scale.MinAuto = true;
            //zg.GraphPane.YAxis.Scale.MinAuto = true;
            //zg.AxisChange();
            //zg.Invalidate();
        }

        private void Synch_Click(object sender, EventArgs e)
        {

        }

        private void Synch_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsSync = (Synch.SelectedIndex == 0);
        }

        private void Scaling_Click(object sender, EventArgs e)
        {
            if (Scaling.Text.Equals("Maximize"))
            {
                left = zg.Left;
                width = Width - zg.Width;
                zg.Left = 0;
                zg.Width = Width - 10;
                Scaling.Text = "Minimize";
            }
            else
            {
                zg.Left = left;
                zg.Width = Width - width;
                Scaling.Text = "Maximize";
            }
        }

        private void onTopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TopMost = !TopMost;
            onTopToolStripMenuItem.Image = (TopMost) ? global::Essence_graphics.Properties.Resources.Trust : global::Essence_graphics.Properties.Resources.no;
        }

        private bool zg_DoubleClickEvent(ZedGraphControl sender, MouseEventArgs e)
        {
            zg.GraphPane.XAxis.Scale.MaxAuto = true;
            zg.GraphPane.YAxis.Scale.MaxAuto = true;
            zg.GraphPane.XAxis.Scale.MinAuto = true;
            zg.GraphPane.YAxis.Scale.MinAuto = true;
            zg.AxisChange();
            zg.Invalidate();
            return default(bool);
        }

        private void zg_ContextMenuBuilder(ZedGraphControl sender, ContextMenuStrip menuStrip, Point mousePt, ZedGraphControl.ContextMenuObjectState objState)
        {
        }
    }

    public class CProperty
    {
        public string name;
        public bool IsTemplate;
        public enum GraphType
        {
            graph, plot
        }
        public GraphType type;
        public class Title
        {
            public bool IsShow;
            public float Size;
            public Title()
            {
                IsShow = true;
                Size = 10;
            }
            public Title(bool Is, float S)
            {
                IsShow = Is;
                Size = S;
            }
        }
        public Title title;
        public class Line
        {
            public bool IsVisible;
            public System.Drawing.Drawing2D.DashStyle Style;
            public float Width;
            public Color color;
            public Line()
            {
                IsVisible = true;
                Style = System.Drawing.Drawing2D.DashStyle.Solid;
                Width = 2;
                color = Color.Red;
            }
            public Line(bool Is, System.Drawing.Drawing2D.DashStyle St, float W, Color Cl)
            {
                IsVisible = Is;
                Style = St;
                Width = W;
                color = Cl;
            }
        }
        public List<Line> line;
        public class Symbol
        {
            public SymbolType Type;
            public float Size;
            public Color color;
            public Symbol()
            {
                Type = SymbolType.None;
                Size = 5;
                color = Color.Red;
            }
            public Symbol(SymbolType ST, float S, Color Cl)
            {
                Type = ST;
                Size = S;
                color = Cl;
            }
        }
        public List<Symbol> symbol;
        public class Axis
        {
            public float TitleSize;
            public float ScaleSize;
            public double Step;
            public double MinorStep;
            public double Min;
            public double Max;
            public bool IsShowGrid;
            public bool IsShowMinorGrid;
            public float DashOn;
            public float DashOff;
            public float MinorDashOn;
            public float MinorDashOff;
            public Axis()
            {
                TitleSize = 10;
                ScaleSize = 10;
                Step = 100;
                MinorStep = 20;
                IsShowGrid = true;
                IsShowMinorGrid = true;
                DashOn = 5;
                DashOff = 2;
                MinorDashOn = 2;
                MinorDashOff = 1;
            }
            public Axis(float TS, float SS, double S, double MS, bool IsS, bool IsSM, float DOn, float DOf, float MDOn, float MDOf)
            {
                TitleSize = TS;
                ScaleSize = SS;
                Step = S;
                MinorStep = MS;
                IsShowGrid = IsS;
                IsShowMinorGrid = IsSM;
                DashOn = DOn;
                DashOff = DOf;
                MinorDashOn = MDOn;
                MinorDashOff = MDOf;
            }
        }
        public Axis XA, YA;
        public CProperty()
        {
            name = "WLPTH";
            IsTemplate = false;
            type = GraphType.graph;
            title = new Title();
            line = new List<Line>();
            line.Add(new Line());
            symbol = new List<Symbol>();
            symbol.Add(new Symbol());
            XA = new Axis();
            YA = new Axis();
        }
        public CProperty(string Name, bool Is, GraphType GT, Title T, List<Line> L, List<Symbol> S, Axis X, Axis Y)
        {
            if (line != null)
                line.Clear();
            if (symbol != null)
                symbol.Clear();
            name = Name;
            IsTemplate = Is;
            type = GT;
            title = T;
            line = new List<Line>();
            foreach (Line l in L)
            {
                line.Add(l);
            }
            symbol = new List<Symbol>();
            foreach (Symbol s in S)
            {
                symbol.Add(s);
            }
            XA = X;
            YA = Y;
        }
    }
}
