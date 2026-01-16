using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using System.Windows.Forms;
using System.ComponentModel;

namespace Essence_graphics
{
    /// <summary>
    /// Обслуживающий класс
    /// </summary>
    public partial class CStorage
    {
        #region Конструктор
        public CStorage(object sender)
        {
            MF = (Main_Form)sender;
            //ex = new Windows.Exam(this);
            GridInfo = new CGridInfo(this);
            FW = new Windows.FindWells(this);
            Cell = new CCell(this);
            Vizualization = new CVizualization(this, MF);

            Filters = new List<CFilters>();

            Instruments = new CInstruments(this);
            Picker = new CPicker(this);

            Streamlines = new CStreamline(this);

            Vectors = new CVector(this);

            SecVec = new CVector(this);

            AllVectors = new CVectors();

            Equil = new List<CEquil>();

            //checkSetupFile();

            //BackgroundWorkers Setups
            /*BW_Reader.WorkerReportsProgress = true;
            BW_Reader.DoWork += BWReadDataFile;
            BW_Reader.RunWorkerCompleted += BWReadDataFileCompleted;
            BW_Reader.ProgressChanged += MF.ReportProgress;*/
        }
        #endregion

        #region Переменные и классы
        public Main_Form MF;
        public Windows.Exam ex;
        public Windows.FindWells FW;
        public CGridInfo GridInfo;
        public Windows.forecast Frcst;
        public CProps Props = new CProps();
        public List<CFilters> Filters;
        public int FilterNum = -1;
        public int IndexOfFilter(string name)
        {
            for (int i = 0; i < Filters.Count; i++)
            {
                if (Filters[i].Name.Equals(name))
                    return i;
            }
            return -1;
        }

        public List<CWell> Wells;
        public Schedule sch;
        public List<CWellsOnStep> WellsByStep;

        public CVizualization Vizualization;

        public List<Group> groups;
        //public int[] TABDIMS;
        //public double[] TAB;
        public CCell Cell;
        public CInstruments Instruments;
        public CPicker Picker;
        public CStreamline Streamlines;
        public CVector Vectors;
        public CVector SecVec;
        public CVectors AllVectors;

        public class Group
        {
            public string name { get; set; }
            public int level { get; set; }
            public int type { get; set; }
            public int parentIndex { get; set; }
            public int childNum { get; set; }
            public int[] child { get; set; }
            public Group(string n, int l, int t, int pI, int c)
            {
                name = n;
                level = l;
                type = t;
                parentIndex = pI;
                childNum = c;
            }
        }

        public int IndexOfGroup(string group)
        {
            foreach (Group gr in groups)
            {
                if (gr.name == group)
                    return groups.IndexOf(gr);
            }
            return -1;
        }
        #region Flags
        /// <summary>
        /// Флаг инициализации. Включается при задании размерности модели
        /// </summary>
        public bool IsInitialized { get; set; }
        /// <summary>
        /// Возвращает флаг того, что отображаемое в тек. момент свойство - редактированное
        /// </summary>
        private bool _Edited = false;
        public bool Edited
        {
            get { return _Edited; }
            set
            {
                //if (value == _Edited) return;
                _Edited = value;
                //RecalculateValues();
            }
        }
        #endregion

        /// <summary>
        /// Значение индекса I выбранной ячейки для отрисовки разреза
        /// </summary>
        public int SelectedI { get; set; }
        /// <summary>
        /// Значение индекса J выбранной ячейки для отрисовки разреза
        /// </summary>
        public int SelectedJ { get; set; }

        public int Threads = (int)(Environment.ProcessorCount / 2);

        public CTable Table = new CTable();
        public bool IsTab = false;

        public int PhaseFlag;
        public class CTable
        {
            int[] TABDIMS;
            double[] TAB;
            public CTable(int[] Tab, double[] T)
            {
                TABDIMS = Tab;
                TAB = T;
            }
            public CTable()
            {
            }
            public void SendTABDIMS(int[] Tab)
            {
                TABDIMS = Tab;
            }
            public void SendTAB(double[] T)
            {
                TAB = T;
            }

            public int DimensTAB
            {
                get
                {
                    return TAB.Length;
                }
            }

            public double this[int i]
            {
                get
                {
                    return TAB[i];
                }
            }

            public int DimensTABDIMS
            {
                get
                {
                    return TABDIMS.Length;
                }
            }
            /// <summary>
            /// Returns fluid density
            /// </summary>
            /// <param name="fluid"></param> OIL, WATER or GAS
            /// <param name="TabNum"></param> Number of table (starts with 1)
            /// <returns></returns>
            public double Density(string fluid, int TabNum)
            {
                int fluidNum = 0;
                switch (fluid)
                {
                    case "OIL":
                        fluidNum = 0;
                        break;
                    case "WATER":
                        fluidNum = 1;
                        break;
                    case "GAS":
                        fluidNum = 2;
                        break;
                }
                return TAB[TABDIMS[18] + (TabNum - 1) + fluidNum * TABDIMS[19] - 1];
            }
            /// <summary>
            /// Returns pressure from rock compressibility table (word ROCK)
            /// </summary>
            /// <param name="TabNum"></param> Number of table (starts with 1)
            /// <returns></returns>
            public double RockPress(int TabNum)
            {
                return TAB[TABDIMS[1] + (TabNum - 1) * 2 - 1];
            }
            /// <summary>
            /// Returns rock compressibility
            /// </summary>
            /// <param name="TabNum"></param> Number of table (starts with 1)
            /// <returns></returns>
            public double RockComp(int TabNum)
            {
                return TAB[TABDIMS[1] + (TabNum - 1) * 2];
            }
            /// <summary>
            /// Returns pressure value from PVTO (or PVDO) table
            /// </summary>
            /// <param name="ItemNum"></param> Number of item
            /// <param name="TabNum"></param> Number of tables
            /// <returns></returns>
            public double PVTOPress(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[6] + (TabNum - 1) * TABDIMS[9] + ItemNum - 1];
            }
            /// <summary>
            /// Returns value of Bo from selected position in selected table
            /// </summary>
            /// <param name="ItemNum"></param> Number of item
            /// <param name="TabNum"></param> Number of table
            /// <returns></returns>
            public double PVTOBo(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[6] + TABDIMS[10] * TABDIMS[9] + (TabNum - 1) * TABDIMS[9] + ItemNum - 1];
            }
            /// <summary>
            /// Returns value SWAT in SWOF table standing on selected position in selected table
            /// </summary>
            /// <param name="ItemNum"></param> Number of item
            /// <param name="TabNum"></param> Number of table
            /// <returns></returns>
            public double Swat(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[20] + (TabNum - 1) * TABDIMS[21] + ItemNum - 1];
            }

            public double Krw(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[20] + TABDIMS[22] * TABDIMS[21] + (TabNum - 1) * TABDIMS[21] + ItemNum - 1];
            }

            public double Soil(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[26] + (TabNum - 1) * TABDIMS[28] + ItemNum - 1];
            }

            public double Kro(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[26] + TABDIMS[28] * TABDIMS[29] + (TabNum - 1) * TABDIMS[28] + ItemNum - 1];
            }

            public double Pc(int ItemNum, int TabNum)
            {
                return TAB[TABDIMS[20] + TABDIMS[22] * TABDIMS[21] * 2 + (TabNum - 1) * TABDIMS[21] + ItemNum - 1];
            }

            public double PVTWPres(int TabNum)
            {
                return TAB[TABDIMS[11] + (TabNum - 1) - 1];
            }

            public double PVTWBw(int TabNum)
            {
                return 1 / TAB[TABDIMS[11] + (TabNum - 1) + TABDIMS[12] - 1];
            }

            public double PVTWCw(int TabNum)
            {
                return TAB[TABDIMS[11] + (TabNum - 1) + 2 * TABDIMS[12] - 1];
            }

            public double PVTMw(int TabNum)
            {
                return 1 / TAB[TABDIMS[11] + (TabNum - 1) + 3 * TABDIMS[12] - 1];
            }

            public int NumSw
            {
                get
                {
                    int num = 0;
                    while (Math.Abs(TAB[TABDIMS[20] + num - 1]) < 2)
                    {
                        num++;
                    }
                    return num;
                }
            }

            public int NumDens
            {
                get
                {
                    return TABDIMS[19];
                }
            }

            public int PVTW
            {
                get
                {
                    return TABDIMS[12];
                }
            }

            public int NumSWOF
            {
                get
                {
                    return TABDIMS[22];
                }
            }

            public int RegionNum
            {
                get
                {
                    return TABDIMS[42];
                }
            }

        }

        #region Equil(garbage)
        public List<CEquil> Equil;
        public class CEquil
        {
            public float Href;
            public float Pref;
            public float OWC;
            public float Pcow;
            public float GOC;
            public float Pcog;
            public bool IsDefine = false;
            public CEquil(float H, float P, float OW, float Pow, float GO, float Pgo)
            {
                Href = H;
                Pref = P;
                OWC = OW;
                Pcow = Pow;
                GOC = GO;
                Pcog = Pgo;
                IsDefine = true;
            }
        }
        #endregion

        #endregion

        #region FindIJ
        /// <summary>
        /// Возвращает индекс ячейки, определенный по входящим координатам.
        /// Возможны баги :)
        /// В случае непопадания ни в один из объектов возвращает массив {-1,-1}
        /// </summary>
        /// <param name="glX"></param>
        /// <param name="glY"></param>
        /// <returns></returns>
        public int[] FindIJ_Map(double glX, double glY)
        {
            int i1 = 0, i2 = GridInfo.NI - 1, j1 = 0, j2 = GridInfo.NJ - 1;
            int pi2 = i2, pj2 = j2;
            double cX = 0.0d, cY = 0.0d;
            bool CutI;
            int counter = 0;
            do
            {
                if (i2 - i1 >= j2 - j1)
                {
                    pi2 = i2;
                    i2 = i1 + (i2 - i1) / 2; CutI = true;
                }
                else
                {
                    pj2 = j2;
                    j2 = j1 + (j2 - j1) / 2; CutI = false;
                }

                cX = (GridInfo.coordX(i1, j1, 0) + GridInfo.coordX(i1, j2 + 1, 0) + GridInfo.coordX(i2 + 1, j1, 0) + GridInfo.coordX(i2 + 1, j2 + 1, 0)) * 0.25;
                cY = (GridInfo.coordY(i1, j1, 0) + GridInfo.coordY(i1, j2 + 1, 0) + GridInfo.coordY(i2 + 1, j1, 0) + GridInfo.coordY(i2 + 1, j2 + 1, 0)) * 0.25;

                for (int i = i1; i <= i2; i++)
                {
                    if (Cross(GridInfo.coordX(i, j1, 0), GridInfo.coordY(i, j1, 0), GridInfo.coordX(i + 1, j1, 0), GridInfo.coordY(i + 1, j1, 0), cX, cY, glX, glY)) { counter++; }
                    if (Cross(GridInfo.coordX(i, j2 + 1, 0), GridInfo.coordY(i, j2 + 1, 0), GridInfo.coordX(i + 1, j2 + 1, 0), GridInfo.coordY(i + 1, j2 + 1, 0), cX, cY, glX, glY)) { counter++; }
                }
                for (int j = j1; j <= j2; j++)
                {
                    if (Cross(GridInfo.coordX(i1, j, 0), GridInfo.coordY(i1, j, 0), GridInfo.coordX(i1, j + 1, 0), GridInfo.coordY(i1, j + 1, 0), cX, cY, glX, glY)) { counter++; }
                    if (Cross(GridInfo.coordX(i2 + 1, j, 0), GridInfo.coordY(i2 + 1, j, 0), GridInfo.coordX(i2 + 1, j + 1, 0), GridInfo.coordY(i2 + 1, j + 1, 0), cX, cY, glX, glY)) { counter++; }
                }

                if (counter != 1)
                    if (CutI)
                    {
                        i1 = i2 + 1;
                        i2 = pi2;
                    }
                    else
                    {
                        j1 = j2 + 1;
                        j2 = pj2;
                    }
                counter = 0;
            } while ((i2 - i1 > 1) || (j2 - j1 > 1));
            for (int i = i1; i <= i2; i++)
                for (int j = j1; j <= j2; j++)
                {
                    cX = Cell.CenterX(i, j);
                    cY = Cell.CenterY(i, j);
                    if (Cross(GridInfo.coordX(i, j, 0), GridInfo.coordY(i, j, 0), GridInfo.coordX(i + 1, j, 0), GridInfo.coordY(i + 1, j, 0), cX, cY, glX, glY)) { counter++; }
                    if (Cross(GridInfo.coordX(i, j, 0), GridInfo.coordY(i, j, 0), GridInfo.coordX(i, j + 1, 0), GridInfo.coordY(i, j + 1, 0), cX, cY, glX, glY)) { counter++; }
                    if (Cross(GridInfo.coordX(i + 1, j, 0), GridInfo.coordY(i + 1, j, 0), GridInfo.coordX(i + 1, j + 1, 0), GridInfo.coordY(i + 1, j + 1, 0), cX, cY, glX, glY)) { counter++; }
                    if (Cross(GridInfo.coordX(i, j + 1, 0), GridInfo.coordY(i, j + 1, 0), GridInfo.coordX(i + 1, j + 1, 0), GridInfo.coordY(i + 1, j + 1, 0), cX, cY, glX, glY)) { counter++; }
                    if (counter == 1) { return new int[2] { i, j }; } //tada!
                }
            return new int[2] { -1, -1 }; // oi-wei. not in the Storage :(
        }

        /// <summary>
        /// Replica for FindIJ to find same shit in Intersection
        /// TODO...
        /// </summary>
        /// <param name="glX"></param>
        /// <param name="glY"></param>
        /// <returns></returns>
        public int[] FindIJ_Intersection(double glX, double glY)
        {
            //int i = glX;
            /*int i1 = 0, i2 = PaintI?NI-1:NJ-1, j1 = 0, j2 = NK - 1;
            int pi2 = i2, pj2 = j2;
            double cX = 0.0d, cY = 0.0d;
            bool CutI;
            int counter = 0;
            do
            {
                if (i2 - i1 >= j2 - j1)
                {
                    pi2 = i2;
                    i2 = i1 + (i2 - i1) / 2; CutI = true;
                }
                else
                {
                    pj2 = j2;
                    j2 = j1 + (j2 - j1) / 2; CutI = false;
                }

                cX = (coord[PaintI ? i1 : SelectedI, PaintI ? SelectedJ : i1, j1].X + coord[PaintI ? i1 : SelectedI, PaintI ? SelectedJ : i1, j2 + 1].X + coord[PaintI ? i2 + 1 : SelectedI, PaintI ? SelectedJ : i2 + 1, j1].X + coord[PaintI ? i2+1 : SelectedI, PaintI ? SelectedJ : i2+1, j2+1].X) / 4;
                cY = (coord[PaintI ? i1 : SelectedI, PaintI ? SelectedJ : i1, j1].Z + coord[PaintI ? i1 : SelectedI, PaintI ? SelectedJ : i1, j2 + 1].Z + coord[PaintI ? i2 + 1 : SelectedI, PaintI ? SelectedJ : i2 + 1, j1].Z + coord[PaintI ? i2 + 1 : SelectedI, PaintI ? SelectedJ : i2 + 1, j2 + 1].Z) / 4;

                for (int i = i1; i <= i2; i++)
                {
                    if (Cross(coord[i, j1, 0].X, coord[i, j1, 0].Y, coord[i + 1, j1, 0].X, coord[i + 1, j1, 0].Y, cX, cY, glX, glY)) { counter++; }
                    if (Cross(coord[i, j2 + 1, 0].X, coord[i, j2 + 1, 0].Y, coord[i + 1, j2 + 1, 0].X, coord[i + 1, j2 + 1, 0].Y, cX, cY, glX, glY)) { counter++; }
                }
                for (int j = j1; j <= j2; j++)
                {
                    if (Cross(coord[i1, j, 0].X, coord[i1, j, 0].Y, coord[i1, j + 1, 0].X, coord[i1, j + 1, 0].Y, cX, cY, glX, glY)) { counter++; }
                    if (Cross(coord[i2 + 1, j, 0].X, coord[i2 + 1, j, 0].Y, coord[i2 + 1, j + 1, 0].X, coord[i2 + 1, j + 1, 0].Y, cX, cY, glX, glY)) { counter++; }
                }

                if (counter != 1)
                    if (CutI)
                    {
                        i1 = i2 + 1;
                        i2 = pi2;
                    }
                    else
                    {
                        j1 = j2 + 1;
                        j2 = pj2;
                    }
                counter = 0;
            } while ((i2 - i1 > 1) || (j2 - j1 > 1));
            for (int i = i1; i <= i2; i++)
                for (int j = j1; j <= j2; j++)
                {
                    cX = (coord[i, j, 0].X + coord[i, j + 1, 0].X + coord[i + 1, j, 0].X + coord[i + 1, j + 1, 0].X) / 4;
                    cY = (coord[i, j, 0].Y + coord[i, j + 1, 0].Y + coord[i + 1, j, 0].Y + coord[i + 1, j + 1, 0].Y) / 4;
                    if (Cross(coord[i, j, 0].X, coord[i, j, 0].Y, coord[i + 1, j, 0].X, coord[i + 1, j, 0].Y, cX, cY, glX, glY)) { counter++; }
                    if (Cross(coord[i, j, 0].X, coord[i, j, 0].Y, coord[i, j + 1, 0].X, coord[i, j + 1, 0].Y, cX, cY, glX, glY)) { counter++; }
                    if (Cross(coord[i + 1, j, 0].X, coord[i + 1, j, 0].Y, coord[i + 1, j + 1, 0].X, coord[i + 1, j + 1, 0].Y, cX, cY, glX, glY)) { counter++; }
                    if (Cross(coord[i, j + 1, 0].X, coord[i, j + 1, 0].Y, coord[i + 1, j + 1, 0].X, coord[i + 1, j + 1, 0].Y, cX, cY, glX, glY)) { counter++; }
                    if (counter == 1) { return new int[2] { i, j }; } //tada!
                }*/
            return new int[2] { -1, -1 }; // oi-wei. not in the Storage :(
        }

        /// <summary>
        /// Определяет пересечения отрезка [x1,y1]-[x2,y2] с лучом [x3,y3]-(x4,y4)
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="x4"></param>
        /// <param name="y4"></param>
        /// <returns></returns>
        private bool Cross(double x1, double y1, double x2, double y2, double x3, double y3, double x4, double y4)
        {
            double dx2 = x4 - x3;
            double dx1 = x2 - x1;
            double dy1 = y2 - y1;
            double dy2 = y4 - y3;
            double x = dy1 * dx2 - dx1 * dy2;
            if (x == 0) return false; // parallel lines
            double y;
            y = x3 * y4 - y3 * x4;
            x = ((x1 * y2 - y1 * x2) * dx2 - y * dx1) / x;
            if (dx2 != 0) y = (dy2 * x - y) / dx2; else y = dy1 / dx1 * (x - x1) + y1;
            double check1 = dx1 != 0 ? (x - x1) / dx1 : (y - y1) / dy1;
            double check2 = dx2 != 0 ? (x - x4) / dx2 : (y - y4) / dy2;
            return (check1 <= 1 && check1 >= 0 && check2 >= 0);
        }
        #endregion

        #region Instruments
        public class Interpolate
        {
        }

        public class CPicker
        {
            CStorage Storage;
            public CPicker(object sender)
            {
                Storage = (CStorage)sender;
            }

            public void UpdateTable(DataGridView dgv)
            {
                if ((string)dgv.Tag != "PI")
                {
                    dgv.Tag = "PI";
                    dgv.Rows.Clear();
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[0].Cells[0].Value = "I-Size";
                    dgv.Rows[0].Cells[1].Value = Storage.GridInfo.NI;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[1].Cells[0].Value = "J-Size";
                    dgv.Rows[1].Cells[1].Value = Storage.GridInfo.NJ;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[2].Cells[0].Value = "K-Size";
                    dgv.Rows[2].Cells[1].Value = Storage.GridInfo.NK;
                }
                else
                {
                    dgv.Rows[0].Cells[1].Value = Storage.GridInfo.NI;
                    dgv.Rows[1].Cells[1].Value = Storage.GridInfo.NJ;
                    dgv.Rows[2].Cells[1].Value = Storage.GridInfo.NK;

                }
            }
        }
        #endregion

        public string Left(string str, int Num)
        {
            if (str.Length < Num) return str;
            return str.Substring(0, Num);
        }

        public int FindWell(string name)
        {
            foreach (CWell well in Wells)
            {
                if (well.Name == name)
                    return Wells.IndexOf(well);
            }
            return -1;
        }

        public string CellContainWell(int i, int j)
        {
            if (Wells == null || Wells.Count == 0)
                return "";
            foreach (CWell well in Wells)
            {
                if (well.ContainConnection(i, j) != -1)
                    return well.Name;
            }
            return "";
        }

        public string[,] GetTableFromClipboard(out int c, out int r)
        {
            string temp = Clipboard.GetText();
            int columns = temp.Count<char>(x => x == '\r');
            int rows = temp.Count<char>(x => x == '\t');
            rows /= ((columns == 0) ? 1 : columns);
            rows++;
            columns = Math.Max(1, columns);
            string[,] table = new string[columns, rows];
            string[] col = temp.Split('\r');
            for (int i = 0; i < columns; i++)
            {
                if (i > 0)
                    col[i] = col[i].Remove(0, 1);
                string[] row = col[i].Split('\t');
                for (int j = 0; j < rows; j++)
                {

                    table[i, j] = row[j];
                }
            }
            c = columns;
            r = rows;
            return table;
        }
    }
}