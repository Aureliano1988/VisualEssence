using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Diagnostics;
using System.IO;
using ZedGraph;
using BytesRoad;
using System.Reflection;
using System.Net;
using System.Net.Sockets;

namespace Essence_graphics
{

    public partial class Main_Form : Form
    {
        public Stopwatch sw = new Stopwatch();
        #region Переменные
        public CStorage Storage;
        public BackgroundWorker BW_ProcessNodes = new BackgroundWorker();
        public bool Finished = false;
        public Windows.Brush brush;
        public Windows.AdaptProcess apr;

        string[] PrevTree;
        string BuildDate = "09.08.2018";
        bool IsAutoSave = false;
        BackgroundWorker BW_AutoSaving = new BackgroundWorker();

        Font font = new Font(FontFamily.GenericSansSerif, 10);

        FileStream EssFile;
        StreamWriter EssFileWrite;
        StreamReader EssFileRead;
        bool IsExport = false;

        ContextMenuStrip CMS = new ContextMenuStrip();

        public Windows.DataChartScreen plot;
        public List<Windows.DataChartScreen> plots;
        public List<int> Updated;
        public string ExportPath = null;
        public string suffix = "_out.inc";
        public int count = 0;
        public string simPath = "eclrun.exe";
        public string simArg = "eclipse -v 2013.2 --np=";
        string tNavPath = "";
        bool InvWater = true;
        bool Inverted = false;
        bool ResetColor = false;
        public simType Launcher = simType.ecl;

        public enum simType
        {
            ecl,
            tnav
        }
        /// <summary>
        /// Флаг инициализации окна разреза I
        /// </summary>
        bool _loaded_intI = false;
        /// <summary>
        /// Флаг инициализации окна разреза J
        /// </summary>
        bool _loaded_intJ = false;
        /// <summary>
        /// Флаг инициализации окна карты
        /// </summary>
        bool _loaded_map = false;
        /// <summary>
        /// Флаг отображения и загрузки траекторий
        /// </summary>
        /// 
        bool show_trajectory = false;

        bool KRange = false;

        public bool events = false;

        double ratio;
        /// <summary>
        /// Последнее выбранное значение индексов карты
        /// </summary>
        public int[] IJ = new int[2];
        /// <summary>
        /// Флаг обработки смещения карты
        /// </summary>
        private bool moving;
        /// <summary>
        /// Предыдущее положение мыши
        /// </summary>
        private Point prevLoc;
        /// <summary>
        /// Хэндл для DrawList'a окна Map
        /// </summary>
        int hDLMap;
        /// <summary>
        /// Хэндл для DrawList'a окна Intersection-I
        /// </summary>
        int hDLInteI;
        /// <summary>
        /// Хэндл для DrawList'a окна Intersection-J
        /// </summary>
        int hDLInteJ;
        /// <summary>
        /// Хэндл для DrawList'a пересечения текущего выбора IJ
        /// </summary>
        int hDLCross;
        /// <summary>
        /// Хэндл для DrawList'a скважин
        /// </summary>
        int hDLWells;
        /// <summary>
        /// Соотношение размеров окон до схлопывания.
        /// </summary>
        float int_h_prev;
        /// <summary>
        /// Хэндл для DrawList'a SL
        /// </summary>
        int hDLSL;
        /// <summary>
        /// Хэндл для DrawList'a сектора
        /// </summary>
        int hDLSec;

        int hDLSlI;
        int hDLSlJ;
        /// <summary>
        /// коэффициенты масштабирования разрезов
        /// </summary>
        double Ai = 1, Bi = 0, Aj = 1, Bj = 0;
        /// <summary>
        /// флаг карты TOF
        /// </summary>
        bool IsTOF = false;
        int K1 = 0, K2 = 0;

        string CurrentWell = "";
        /// <summary>
        /// Текущий инструмент
        /// </summary>
        public int mode = 0;
        /// <summary>
        /// Ссылка на редактируемый нод
        /// </summary>
        /// 
        static class editingNode
        {
            public static TreeNode node;
            public static bool renameable = false;
            public static byte type = 0;
            public static void Clear()
            {
                node = null;
                renameable = false;
                type = 0;
            }
        }
        double intersectionZmin = 0;
        double intersectionZmax = 0;
        double intersectionJZmin = 0;
        double intersectionJZmax = 0;
        public FileStructure DataFile;
        public FileStructure SecFile;

        public double mult = 1;
        public double Injmult = 1;
        public float tr = 0.4f;

        public bool rates = true;
        public bool total = true;
        public int type = 0;

        public bool IsEgrid = true;
        public bool IsInit = true;
        public bool IsUnrst = true;
        public bool IsSmspec = true;
        public bool IsUnsmry = true;

        /// <summary>
        /// Sectors exporting history
        /// </summary>
        public List<TSecParam> ExportedSec;

        public class TSecParam
        {
            public string path;
            public int i1, i2, j1, j2;
            public TSecParam(string Path, int I1, int I2, int J1, int J2)
            {
                path = Path;
                i1 = I1;
                j1 = J1;
                i2 = I2;
                j2 = J2;
            }
        }

        public bool Iinvert = false;
        public bool Jinvert = false;
        #endregion

        #region Hot-Keys processing
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Right:
                    if (comboBox1.Items != null && comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = Math.Min(comboBox1.SelectedIndex + 1, comboBox1.Items.Count - 1);
                    return true;
                case Keys.Left:
                    if (comboBox1.Items != null && comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = Math.Max(comboBox1.SelectedIndex - 1, 0);
                    return true;
                case Keys.Right | Keys.Control:
                    if (comboBox1.Items != null && comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = Math.Min(comboBox1.SelectedIndex + 6, comboBox1.Items.Count - 1);
                    return true;
                case Keys.Left | Keys.Control:
                    if (comboBox1.Items != null && comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = Math.Max(comboBox1.SelectedIndex - 6, 0);
                    return true;
                case Keys.Home:
                    if (comboBox1.Items != null && comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = 0;
                    return true;
                case Keys.End:
                    if (comboBox1.Items != null && comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = comboBox1.Items.Count - 1;
                    return true;
                case Keys.Down | Keys.Control:
                    mult *= 0.9;
                    glc_map.Invalidate();
                    if (DiagCheck.Checked)
                        PaintDiagrams();
                    return true;
                case Keys.Up | Keys.Control:
                    mult *= 1.1;
                    glc_map.Invalidate();
                    if (DiagCheck.Checked)
                        PaintDiagrams();
                    return true;
                case Keys.D1 | Keys.Control:
                    type = 0;
                    glc_map.Invalidate();
                    if (DiagCheck.Checked)
                        PaintDiagrams();
                    return true;
                case Keys.D2 | Keys.Control:
                    type = 1;
                    glc_map.Invalidate();
                    if (DiagCheck.Checked)
                        PaintDiagrams();
                    return true;
                case Keys.S | Keys.Control:
                    SaveEditors(null, null);
                    return true;
                case Keys.Add:
                    if (!Storage.IsInitialized) return true;
                    Storage.Vizualization.ZoomMap = Storage.Vizualization.ZoomMap / 1.1;
                    SetupViewport(ref glc_map);
                    glc_map.Invalidate();
                    return true;
                case Keys.OemMinus:
                    if (!Storage.IsInitialized) return true;
                    Storage.Vizualization.ZoomMap = Storage.Vizualization.ZoomMap * 1.1;
                    SetupViewport(ref glc_map);
                    glc_map.Invalidate();
                    return true;
                case Keys.U | Keys.Control:
                    if (Storage.IsInitialized)
                    {
                        BinReaders br = new BinReaders();
                        br.UpdateProps(DataFile.XN, Storage, DataFile);
                    }
                    return true;

                case Keys.O | Keys.Control:
                    newToolStripMenuItem_Click(null, null);
                    return true;

                case Keys.R | Keys.Control:
                    TSButtonResetView_Click(null, null);
                    return true;

                case Keys.Escape:
                    Storage.FW.Hide();
                    Button_Cancel_Click(null, null);
                    return true;

                case Keys.F2:
                    renameToolStripMenuItem_Click(TV_boxes, null);
                    return true;

                case Keys.G | Keys.Control:
                    groupToolStripMenuItem_Click(TV_boxes, null);
                    return true;

                case Keys.E:
                    if (Storage.SelectedJ < (Storage.GridInfo.NJ - 1))
                    {
                        Storage.SelectedJ = Storage.SelectedJ + 1;
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        updateDL_SlI();
                        updateDL_SlJ();
                        SetupViewport(ref glc_intersectionI);
                        SetupViewport(ref glc_intersectionJ);
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        UpdateDL_Cross();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.D:
                    if (Storage.SelectedJ > 0)
                    {
                        Storage.SelectedJ = Storage.SelectedJ - 1;
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        updateDL_SlI();
                        updateDL_SlJ();
                        SetupViewport(ref glc_intersectionI);
                        SetupViewport(ref glc_intersectionJ);
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        UpdateDL_Cross();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.S:
                    if (Storage.SelectedI > 0)
                    {
                        Storage.SelectedI = Storage.SelectedI - 1;
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        updateDL_SlI();
                        updateDL_SlJ();
                        SetupViewport(ref glc_intersectionI);
                        SetupViewport(ref glc_intersectionJ);
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        UpdateDL_Cross();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.F:
                    if (Storage.SelectedI < (Storage.GridInfo.NI - 1))
                    {
                        Storage.SelectedI = Storage.SelectedI + 1;
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        updateDL_SlI();
                        updateDL_SlJ();
                        SetupViewport(ref glc_intersectionI);
                        SetupViewport(ref glc_intersectionJ);
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        UpdateDL_Cross();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.PageUp:
                    if (Storage.Vizualization.KRange[0] == Storage.Vizualization.KRange[1])
                    {
                        if (Storage.Vizualization.KRange[0] > 0)
                        {
                            Storage.Vizualization.KRange[0]--;
                            Storage.Vizualization.KRange[1]--;
                            TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                            Storage.Vizualization.Map.Update();
                            UpdateDL_Map();
                            UpdateDL_SL();
                            updateDL_SlI();
                            updateDL_SlJ();
                            glc_map.Invalidate();
                        }
                    }
                    return true;
                case Keys.PageDown:
                    if (Storage.Vizualization.KRange[0] == Storage.Vizualization.KRange[1])
                    {
                        if (Storage.Vizualization.KRange[0] < Storage.GridInfo.NK - 1)
                        {
                            Storage.Vizualization.KRange[0]++;
                            Storage.Vizualization.KRange[1]++;
                            TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                            Storage.Vizualization.Map.Update();
                            UpdateDL_Map();
                            UpdateDL_SL();
                            updateDL_SlI();
                            updateDL_SlJ();
                            glc_map.Invalidate();
                        }
                    }
                    return true;
                case Keys.Shift | Keys.PageUp:
                    if (Storage.Vizualization.KRange[0] < Storage.Vizualization.KRange[1])
                    {
                        Storage.Vizualization.KRange[0]++;
                        TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                        Storage.Vizualization.Map.Update();
                        UpdateDL_Map();
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        UpdateDL_SL();
                        updateDL_SlI();
                        updateDL_SlJ();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.Control | Keys.PageDown:
                    if (Storage.Vizualization.KRange[1] < Storage.GridInfo.NK - 1)
                    {
                        Storage.Vizualization.KRange[1]++;
                        TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                        Storage.Vizualization.Map.Update();
                        UpdateDL_Map();
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        UpdateDL_SL();
                        updateDL_SlI();
                        updateDL_SlJ();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.Control | Keys.PageUp:
                    if (Storage.Vizualization.KRange[0] > 0)
                    {
                        Storage.Vizualization.KRange[0]--;
                        TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                        Storage.Vizualization.Map.Update();
                        UpdateDL_Map();
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        UpdateDL_SL();
                        updateDL_SlI();
                        updateDL_SlJ();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.Shift | Keys.PageDown:
                    if (Storage.Vizualization.KRange[1] > Storage.Vizualization.KRange[0])
                    {
                        Storage.Vizualization.KRange[1]--;
                        TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                        Storage.Vizualization.Map.Update();
                        UpdateDL_Map();
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        UpdateDL_SL();
                        updateDL_SlI();
                        updateDL_SlJ();
                        glc_map.Invalidate();
                    }
                    return true;
                case Keys.Q:
                    TSButtonPicker_Click(null, null);
                    return true;
                case Keys.W:
                    TSButtonBullEye_Click(null, null);
                    return true;
                case Keys.R:
                    TSButtonReduce_Click(null, null);
                    return true;
                case Keys.T:
                    TSButtonRestore_Click(null, null);
                    return true;
                case Keys.L | Keys.Control:
                    SLButton_Click(null, null);
                    return true;
                case Keys.Control | Keys.F:
                    if (!Storage.FW.Created)
                    {
                        Storage.FW = new Windows.FindWells(Storage);
                        Storage.FW.SendWells();
                    }
                    Storage.FW.Show();
                    Storage.FW.BringToFront();
                    return true;
            }

            // base implementation
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion

        public void ReportProgress(object sender, ProgressChangedEventArgs e)
        {
            StatusPBar.Value = e.ProgressPercentage;
            if (e.UserState != null) State.Text = (string)e.UserState;
        }

        #region OnLoad/OnClose

        public Main_Form()
        {
            Storage = new CStorage(this);
            plots = new List<Windows.DataChartScreen>();
            Updated = new List<int>();
            ExportedSec = new List<TSecParam>();
            //trackBar1.Height = 30;
            InitializeComponent();
            //plot = new Windows.DataChartScreen(Storage);

            if (Properties.Settings.Default.Palette.Equals("HSV"))
            {
                Supports.GetColor.CurrentPalette = Supports.GetColor.Palettes.BTR;
                Supports.GetColor.CurrentPalette = Supports.GetColor.Palettes.HSV;
            }
            else
            {
                statisticsControl1.SwitchPalette();
                Supports.GetColor.CurrentPalette = Supports.GetColor.Palettes.BTR;
            }

            glc_intersectionI.Enabled = false;
            glc_intersectionJ.Enabled = false;
            glc_map.Enabled = false;

            glc_intersectionI.Visible = false;
            glc_intersectionJ.Visible = false;
            glc_map.Visible = false;

            BW_ProcessNodes.WorkerSupportsCancellation = true;
            BW_ProcessNodes.DoWork += BW_ProcessNodesEntryPoint;
            BW_ProcessNodes.RunWorkerCompleted += BW_ProcessNodesComplited;

            BW_AutoSaving.WorkerSupportsCancellation = true;
            BW_AutoSaving.DoWork += BW_AutoSaving_DoWork;
            BW_AutoSaving.RunWorkerCompleted += BW_AutoSaving_RunWorkerCompleted;

            splitContainer3.SplitterDistance = splitContainer3.Width / 2;

            if (File.Exists("config.txt"))
            {
                tNavPath = File.ReadAllText("config.txt");
                //simulator.SelectedIndex = 1;
                //simPath = tNavPath;
                //simArg = "--bc-dont-correct -d --base-dest-dir=  -n ";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Compiled 29.08.2025");
            //Updating(false);
            if (File.Exists("download.exe"))
                File.Delete("download.exe");
            //base.OnLoad(e);
            if (File.Exists("palette.txt"))
            {
                string str = File.ReadAllText("palette.txt");
                if (str.Equals("false"))
                    InvWater = false;
            }
            for (int i = 0; i < Environment.ProcessorCount; i++)
                ThreadNum.Items.Add(i + 1);
            ThreadNum.SelectedIndex = (int)((ThreadNum.Items.Count - 1) / 2);
            Storage.Threads = (int)((ThreadNum.Items.Count - 1) / 2);
            if (simulator.SelectedIndex == -1)
                simulator.SelectedIndex = 0;
            ChooseFLUXtype.SelectedIndex = 0;
            FLUXcat.SelectedIndex = 0;
        }

        #region GLC Init
        /// <summary>
        /// Событие закгрузки окна карты
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_map_Load(object sender, EventArgs e)
        {
            _loaded_map = true;
            hDLMap = GL.GenLists(1);
            hDLCross = GL.GenLists(1);
            hDLSL = GL.GenLists(1);
            hDLSec = GL.GenLists(1);
            hDLWells = GL.GenLists(1);
            glc_map.MakeCurrent();
            GL.ClearColor(Storage.Vizualization.BlackBack ? Color.Black : Color.WhiteSmoke);
            //GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Blend);
            //GL.Enable(EnableCap.DepthTest);
            //GL.DepthFunc(DepthFunction.Equal);
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
            //GL.BlendEquation(BlendEquationMode.FuncAdd);
            GL.BlendFunc(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha);
            GL.ShadeModel(ShadingModel.Smooth);
            SetupViewport(ref glc_map);
        }

        /// <summary>
        /// Событие загрузки окна разреза
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_intersection_Load(object sender, EventArgs e)
        {
            _loaded_intI = true;
            hDLInteI = GL.GenLists(1);
            hDLSlI = GL.GenLists(1);
            glc_intersectionI.MakeCurrent();
            GL.ClearColor(Storage.Vizualization.BlackBack ? Color.Black : Color.WhiteSmoke);
            //GL.Enable(EnableCap.Texture2D);
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
            GL.Enable(EnableCap.Blend);
            //GL.BlendEquation(BlendEquationMode.FuncAdd);
            GL.BlendFunc(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha);
            SetupViewport(ref glc_intersectionI);
        }

        private void glc_intersectionJ_Load(object sender, EventArgs e)
        {
            _loaded_intJ = true;
            hDLInteJ = GL.GenLists(1);
            hDLSlJ = GL.GenLists(1);
            glc_intersectionJ.MakeCurrent();
            GL.ClearColor(Storage.Vizualization.BlackBack ? Color.Black : Color.WhiteSmoke);
            //GL.Enable(EnableCap.Texture2D);
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
            GL.Enable(EnableCap.Blend);
            //GL.BlendEquation(BlendEquationMode.FuncAdd);
            GL.BlendFunc(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha);
            SetupViewport(ref glc_intersectionJ);
        }
        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (Storage.IsInitialized)
            {
                DialogResult x = MessageBox.Show("Save changes?", "Exit", MessageBoxButtons.YesNo);
                //if (x == DialogResult.Cancel) return;
                if (x == DialogResult.Yes)
                    SaveEditors(null, null);
                if (Storage.Wells != null)
                    foreach (CStorage.CWell well in Storage.Wells)
                        GL.DeleteTexture(well.texHandle);
            }

            if (hDLCross != 0)
            {
                GL.DeleteLists(hDLCross, 1);
                GL.DeleteLists(hDLInteI, 1);
                GL.DeleteLists(hDLInteJ, 1);
                GL.DeleteLists(hDLMap, 1);
                GL.DeleteLists(hDLSec, 1);
                GL.DeleteLists(hDLSL, 1);
            }

            glc_intersectionI.Dispose();
            glc_intersectionJ.Dispose();
            glc_map.Dispose();

            base.OnFormClosing(e);
        }
        #endregion

        #region OnPaint
        /// <summary>
        /// Событие отрисовки окна разреза
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_intersection_Paint(object sender, PaintEventArgs e)
        {
            if (!Storage.IsInitialized || !_loaded_intI) return;

            glc_intersectionI.MakeCurrent();
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            GL.CallList(hDLInteI);
            GL.CallList(hDLSlI);

            glc_intersectionI.SwapBuffers();
        }

        /// <summary>
        /// Событие отрисовки окна разреза
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_intersectionJ_Paint(object sender, PaintEventArgs e)
        {
            if (!Storage.IsInitialized || !_loaded_intJ) return;

            glc_intersectionJ.MakeCurrent();
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            GL.CallList(hDLInteJ);
            GL.CallList(hDLSlJ);
            glc_intersectionJ.SwapBuffers();
        }

        /// <summary>
        /// Событие отрисовки окна карты
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_map_Paint(object sender, PaintEventArgs e)
        {
            if (!Storage.IsInitialized || !_loaded_map) return;
            glc_map.MakeCurrent();
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            GL.CallList(hDLMap); // draw map

            if (SLButton.Checked) GL.CallList(hDLSL); // draw SL

            if (Storage.Instruments.SectorExporter.Draw) GL.CallList(hDLSec); // Draw Sector

            if (Properties.Settings.Default.DrawWellNames)
            {
                GL.CallList(hDLWells); // draw wells
                UpdateTextMap(); // draw text-textures
            }

            GL.CallList(hDLCross); // draw IJ cross

            if (Storage.Instruments.Bulleye.state > 0) Storage.Instruments.Bulleye.Draw();
            if (Storage.Instruments.Reduce.state > 0) Storage.Instruments.Reduce.Draw();
            if (Storage.Instruments.Restore.state > 0) Storage.Instruments.Restore.Draw();
            if (Storage.Instruments.Smooth.Checked) Storage.Instruments.Smooth.Draw();
            if (Storage.Instruments.Fill.Checked) Storage.Instruments.Fill.Draw();
            if (Storage.Instruments.Erase.Checked) Storage.Instruments.Erase.Draw();
            glc_map.SwapBuffers();
        }
        #endregion

        #region Supports
        /// <summary>
        /// Настройка области отображения
        /// </summary>
        /// <param name="GLC">ссылка на GL-control объект</param>
        public void SetupViewport(ref CustomGLControl GLC)
        {
            if (!Storage.IsInitialized) return;
            GLC.MakeCurrent();
            int w = GLC.Width;
            int h = GLC.Height;
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            double ratio = GLC.AspectRatio;
            double x0 = 0, x1 = 0, y0 = 0, y1 = 0;
            double zmin = double.MaxValue, zmax = double.MinValue;
            K2 = Storage.GridInfo.NK - 1;
            switch (GLC.Name)
            {
                #region Map
                case "glc_map":
                    double dx = (Storage.Vizualization.xmax - Storage.Vizualization.xmin) / 2;
                    double dy = (Storage.Vizualization.ymax - Storage.Vizualization.ymin) / 2;
                    if (w / dx > h / dy)
                    {
                        x0 = Storage.Vizualization.ViewCenter.X + Storage.Vizualization.ViewOffset.X - dy * ratio * Storage.Vizualization.ZoomMap;
                        x1 = Storage.Vizualization.ViewCenter.X + Storage.Vizualization.ViewOffset.X + dy * ratio * Storage.Vizualization.ZoomMap;
                        y0 = Storage.Vizualization.ViewCenter.Y + Storage.Vizualization.ViewOffset.Y - dy * Storage.Vizualization.ZoomMap;
                        y1 = Storage.Vizualization.ViewCenter.Y + Storage.Vizualization.ViewOffset.Y + dy * Storage.Vizualization.ZoomMap;
                        GL.Ortho(Storage.Vizualization.InvertX ? x1 : x0, Storage.Vizualization.InvertX ? x0 : x1, Storage.Vizualization.InvertY ? y1 : y0, Storage.Vizualization.InvertY ? y0 : y1, -1, 1);
                    }
                    else
                    {
                        x0 = Storage.Vizualization.ViewCenter.X + Storage.Vizualization.ViewOffset.X - dx * Storage.Vizualization.ZoomMap;
                        x1 = Storage.Vizualization.ViewCenter.X + Storage.Vizualization.ViewOffset.X + dx * Storage.Vizualization.ZoomMap;
                        y0 = Storage.Vizualization.ViewCenter.Y + Storage.Vizualization.ViewOffset.Y - dx / ratio * Storage.Vizualization.ZoomMap;
                        y1 = Storage.Vizualization.ViewCenter.Y + Storage.Vizualization.ViewOffset.Y + dx / ratio * Storage.Vizualization.ZoomMap;
                        GL.Ortho(Storage.Vizualization.InvertX ? x1 : x0, Storage.Vizualization.InvertX ? x0 : x1, Storage.Vizualization.InvertY ? y1 : y0, Storage.Vizualization.InvertY ? y0 : y1, -1, 1);
                    }
                    break;
                #endregion
                #region Intersections
                case "glc_intersectionI":
                    for (int x = Storage.SelectedI - Storage.Vizualization.IJRange; x <= Storage.SelectedI + Storage.Vizualization.IJRange; x++)
                        if (x >= 0 && x < Storage.GridInfo.NI)
                        {
                            if (Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, 0) < zmin) zmin = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, 0);
                            if (Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, 0) < zmin) zmin = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, 0);
                            if (Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1);
                            if (Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1);
                        }
                    for (int x = Storage.SelectedJ - Storage.Vizualization.IJRange; x <= Storage.SelectedJ + Storage.Vizualization.IJRange; x++)
                        if (x >= 0 && x < Storage.GridInfo.NJ)
                        {
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, 0) < zmin) zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, 0);
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, 0) < zmin) zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, 0);
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, Storage.GridInfo.NK * 2 - 1);
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, Storage.GridInfo.NK * 2 - 1);
                        }

                    y0 = zmax;
                    y1 = zmin;

                    x0 = -Storage.Vizualization.IJRange * Storage.GridInfo.CellSizeI;
                    x1 = (Storage.Vizualization.IJRange + 1) * Storage.GridInfo.CellSizeI;

                    intersectionZmin = zmin;
                    intersectionZmax = zmax;

                    //y0 = Storage.Vizualization.ViewCenter.Z + Storage.Vizualization.ViewOffset.Z - (zmin - zmax) / 2 * Storage.Vizualization.ZoomIntersection;
                    //y1 = Storage.Vizualization.ViewCenter.Z + Storage.Vizualization.ViewOffset.Z + (zmin - zmax) / 2 * Storage.Vizualization.ZoomIntersection;

                    GL.Ortho(x0, x1, y0, y1, -1, 1);
                    break;
                case "glc_intersectionJ":
                    for (int x = Storage.SelectedI - Storage.Vizualization.IJRange; x <= Storage.SelectedI + Storage.Vizualization.IJRange; x++)
                        if (x >= 0 && x < Storage.GridInfo.NI)
                        {
                            if (Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, 0) < zmin) zmin = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, 0);
                            if (Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, 0) < zmin) zmin = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, 0);
                            if (Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1);
                            if (Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, Storage.GridInfo.NK * 2 - 1);
                        }
                    for (int x = Storage.SelectedJ - Storage.Vizualization.IJRange; x <= Storage.SelectedJ + Storage.Vizualization.IJRange; x++)
                        if (x >= 0 && x < Storage.GridInfo.NJ)
                        {
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, 0) < zmin) zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, 0);
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, 0) < zmin) zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, 0);
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, Storage.GridInfo.NK * 2 - 1);
                            if (Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, Storage.GridInfo.NK * 2 - 1) > zmax) zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, Storage.GridInfo.NK * 2 - 1);
                        }

                    y0 = zmax;
                    y1 = zmin;

                    x0 = -Storage.Vizualization.IJRange * Storage.GridInfo.CellSizeJ;
                    x1 = (Storage.Vizualization.IJRange + 1) * Storage.GridInfo.CellSizeJ;

                    intersectionJZmin = zmin;
                    intersectionJZmax = zmax;

                    //y0 = Storage.Vizualization.ViewCenter.Z + Storage.Vizualization.ViewOffset.Z - (zmin - zmax) / 2 * Storage.Vizualization.ZoomIntersection;
                    //y1 = Storage.Vizualization.ViewCenter.Z + Storage.Vizualization.ViewOffset.Z + (zmin - zmax) / 2 * Storage.Vizualization.ZoomIntersection;
                    GL.Ortho(x0, x1, y0, y1, -1, 1);
                    break;
                #endregion
            }
            GL.Viewport(0, 0, w, h);
        }

        /// <summary>
        /// Событие изменения размеров окна (переразметка GL-окон)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Form_Resize(object sender, EventArgs e)
        {
            trackBar1.Width = Storage.MF.Width - comboBox1.Left - 200;
            splitContainer3.SplitterDistance = splitContainer3.Width / 2;
            if (!Storage.IsInitialized) return;
            if (!_loaded_intI || !_loaded_intJ || !_loaded_map) return;

            SetupViewport(ref glc_map);
            //Inter_Container.SplitterDistance = (Inter_Container.Width - 3) / 2;
            SetupViewport(ref glc_intersectionI);
            SetupViewport(ref glc_intersectionJ);
            Storage.MF.UpdateDL_Map();
            Storage.MF.UpdateDL_InterI();
            Storage.MF.UpdateDL_InterJ();
            Storage.MF.UpdateDL_Cross();
            if (DiagCheck.Checked)
            {
                PaintDiagrams();
            }
        }
        #endregion

        #region Mouse Events
        /// <summary>
        /// координаты геологические
        /// </summary>
        double glX, glY;
        double glXold, glYold;
        /// <summary>
        /// Обработка событий мыши.
        /// Определение смещения центра отображения при флаге moving.
        /// Определение текущих координат.
        /// Обновление строки статуса.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_map_MouseMove(object sender, MouseEventArgs e)
        {
            if (!Storage.IsInitialized) return;
            ratio = glc_map.AspectRatio;
            double dx = (Storage.Vizualization.xmax - Storage.Vizualization.xmin) / 2;
            double dy = (Storage.Vizualization.ymax - Storage.Vizualization.ymin) / 2;
            #region Map moving calcs
            if (moving)
            {
                if (glc_map.Width / dx > glc_map.Height / dy)
                {
                    Storage.Vizualization.ViewOffset.X = Storage.Vizualization.ViewOffset.X - ((double)(e.X - prevLoc.X)) / glc_map.Width * dy * 2 * ratio * Storage.Vizualization.ZoomMap * (Storage.Vizualization.InvertX ? -1 : 1);
                    Storage.Vizualization.ViewOffset.Y = Storage.Vizualization.ViewOffset.Y + ((double)(e.Y - prevLoc.Y)) / glc_map.Height * dy * 2 * Storage.Vizualization.ZoomMap * (Storage.Vizualization.InvertY ? -1 : 1);
                }
                else
                {
                    Storage.Vizualization.ViewOffset.X = Storage.Vizualization.ViewOffset.X - ((double)(e.X - prevLoc.X)) / glc_map.Width * dx * 2 * Storage.Vizualization.ZoomMap * (Storage.Vizualization.InvertX ? -1 : 1);
                    Storage.Vizualization.ViewOffset.Y = Storage.Vizualization.ViewOffset.Y + ((double)(e.Y - prevLoc.Y)) / glc_map.Height * dx * 2 / ratio * Storage.Vizualization.ZoomMap * (Storage.Vizualization.InvertY ? -1 : 1);
                }
                prevLoc = e.Location;
                SetupViewport(ref glc_map);
                glc_map.Invalidate();
                return;
            }
            #endregion

            #region Calculating geo-coord of mouse pointer
            if (glc_map.Width / dx > glc_map.Height / dy)
            {
                glX = Storage.Vizualization.ViewCenter.X + Storage.Vizualization.ViewOffset.X - dy * ratio * Storage.Vizualization.ZoomMap + ((Storage.Vizualization.InvertX) ? (double)(glc_map.Width - e.X) : (double)e.X) / (glc_map.Width) * dy * 2 * ratio * Storage.Vizualization.ZoomMap;
                glY = Storage.Vizualization.ViewCenter.Y + Storage.Vizualization.ViewOffset.Y - dy * Storage.Vizualization.ZoomMap + (Storage.Vizualization.InvertY ? (double)(e.Y) : (double)(glc_map.Height - e.Y)) / (glc_map.Height) * dy * 2 * Storage.Vizualization.ZoomMap;
            }
            else
            {
                glX = Storage.Vizualization.ViewCenter.X + Storage.Vizualization.ViewOffset.X - dx * Storage.Vizualization.ZoomMap + (Storage.Vizualization.InvertX ? (double)(glc_map.Width - e.X) : (double)e.X) / (glc_map.Width) * dx * 2 * Storage.Vizualization.ZoomMap;
                glY = Storage.Vizualization.ViewCenter.Y + Storage.Vizualization.ViewOffset.Y - dx / ratio * Storage.Vizualization.ZoomMap + (Storage.Vizualization.InvertY ? (double)(e.Y) : (double)(glc_map.Height - e.Y)) / (glc_map.Height) * dx * 2 / ratio * Storage.Vizualization.ZoomMap;
            }

            IJ = Storage.FindIJ_Map(glX, glY);
            #endregion

            #region BullEye processing
            if (mode == 1 && Storage.Instruments.Bulleye.state > 0 && e.Location != Storage.Instruments.Bulleye.prevLoc)
            {
                double glXc = Storage.Cell.CenterX(Storage.Instruments.Bulleye.i0, Storage.Instruments.Bulleye.j0);
                double glYc = Storage.Cell.CenterY(Storage.Instruments.Bulleye.i0, Storage.Instruments.Bulleye.j0);

                if (Storage.Instruments.Bulleye.state == 1)
                {
                    Storage.Instruments.Bulleye.r1 = (float)Math.Pow(Math.Pow(glX - glXc, 2d) + Math.Pow(glY - glYc, 2d), 0.5d);
                    Storage.Instruments.Bulleye.angle = (float)(Math.Asin((glY - glYc) / Storage.Instruments.Bulleye.r1) / Math.PI * 180d);
                    if (glX - glXc < 0) Storage.Instruments.Bulleye.angle = 180 - Storage.Instruments.Bulleye.angle;
                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                    glXold = glX; glYold = glY;
                }
                if (Storage.Instruments.Bulleye.state == 2)
                {
                    //Storage.Instruments.Bulleye.r2 = Math.Pow(Math.Pow(glX - glXc, 2d) + Math.Pow(glY - glYc, 2d), 0.5d);
                    Storage.Instruments.Bulleye.r2 = (float)Math.Abs((glYold - glYc) * (glX - glXc) + (glXc - glXold) * (glY - glYc)) / Storage.Instruments.Bulleye.r1;
                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                }

                Storage.Instruments.Bulleye.curLoc = e.Location;
                glc_map.Invalidate();
            }
            #endregion

            #region Reduce processing
            if (mode == 2 && Storage.Instruments.Reduce.state > 0 && e.Location != Storage.Instruments.Reduce.prevLoc)
            {
                double glXc = Storage.Cell.CenterX(Storage.Instruments.Reduce.i0, Storage.Instruments.Reduce.j0);
                double glYc = Storage.Cell.CenterY(Storage.Instruments.Reduce.i0, Storage.Instruments.Reduce.j0); ;

                if (Storage.Instruments.Reduce.state == 1)
                {
                    Storage.Instruments.Reduce.r1 = (float)Math.Pow(Math.Pow(glX - glXc, 2) + Math.Pow(glY - glYc, 2), 0.5);
                    Storage.Instruments.Reduce.angle = (float)(Math.Asin((glY - glYc) / Storage.Instruments.Reduce.r1) / Math.PI * 180);
                    if (glX - glXc < 0) Storage.Instruments.Reduce.angle = 180 - Storage.Instruments.Reduce.angle;
                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                    glXold = glX; glYold = glY;
                }
                if (Storage.Instruments.Reduce.state == 2)
                {
                    //Storage.Instruments.Reduce.r2 = Math.Pow(Math.Pow(glX - glXc, 2d) + Math.Pow(glY - glYc, 2d), 0.5d);
                    Storage.Instruments.Reduce.r2 = (float)Math.Abs((glYold - glYc) * (glX - glXc) + (glXc - glXold) * (glY - glYc)) / Storage.Instruments.Reduce.r1;
                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                }
                if (Storage.Instruments.Reduce.state == 3)
                {
                    float r = (float)Math.Pow(Math.Pow(glX - glXc, 2d) + Math.Pow(glY - glYc, 2d), 0.5d);
                    float ang = (float)(Math.Asin((glY - glYc) / r) / Math.PI * 180);
                    if (glX - glXc < 0) ang = 180 - ang;
                    ang = ang - Storage.Instruments.Reduce.angle;
                    r = (float)(r * ((Math.Abs(Math.Cos(ang / 180 * Math.PI) / Storage.Instruments.Reduce.r1) > Math.Abs(Math.Sin(ang / 180 * Math.PI) / Storage.Instruments.Reduce.r2)) ? Math.Abs(Math.Cos(ang / 180 * Math.PI) / Storage.Instruments.Reduce.r1) : Math.Abs(Math.Sin(ang / 180 * Math.PI) / Storage.Instruments.Reduce.r2)));
                    Storage.Instruments.Reduce.r_inter = r > 1 ? 1 : r;
                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                }
                //Storage.Instruments.Reduce.curLoc = e.Location;
                glc_map.Invalidate();
            }
            #endregion

            #region Restore processing
            if (mode == 3 && Storage.Instruments.Restore.state > 0 && (IJ[0] != Storage.Instruments.Restore.i1 || IJ[1] != Storage.Instruments.Restore.j1))
            {
                if (Storage.Instruments.Restore.state == 1)
                {
                    Storage.Instruments.Restore.i2 = IJ[0];
                    Storage.Instruments.Restore.j2 = IJ[1];
                    Storage.Instruments.Restore.UpdateTable(dataGridProps);
                }
                if (Storage.Instruments.Restore.state == 2)
                {
                    //Storage.Instruments.Restore.width = Math.Abs(Storage.Instruments.Restore.i2 - IJ[0]) + Math.Abs(Storage.Instruments.Restore.j2 - IJ[1]);
                    //Storage.Instruments.Restore.UpdateTable(dataGridProps);
                }
                glc_map.Invalidate();
            }
            #endregion

            #region Fill&Smooth&Erase processing
            if (mode == 4 || mode == 5 || mode == 6)
            {
                if (e.Button == MouseButtons.Left)
                    SendPickedCells();
                GL.NewList(hDLWells, ListMode.Compile);
                switch (brush.Text)
                {
                    #region Fill
                    case "Fill":
                        if (e.Button == MouseButtons.Left)
                        {
                            Storage.Instruments.Fill.SendCells();
                            Storage.Instruments.Fill.Processing();
                            //if (!Storage.Instruments.Fill.ActOnly)
                            //    Storage.GridInfo.actnum.CheckNTGPORO();
                            Storage.Vizualization.Map.Update();
                        }
                        GL.Color4(150, 0, 0, 0.75);
                        break;
                    #endregion
                    #region Smooth
                    case "Smooth":
                        if (e.Button == MouseButtons.Left)
                        {
                            Storage.Instruments.Smooth.SendCells();
                            Storage.Instruments.Smooth.Processing();
                            Storage.Vizualization.Map.Update();
                        }
                        GL.Color4(150, 150, 0, 0.75);
                        break;
                    #endregion
                    #region Erase
                    case "Erase":
                        GL.Color4(150, 150, 150, 0.75);
                        if (e.Button == MouseButtons.Left)
                        {
                            Storage.Instruments.Erase.SendCells();
                            Storage.Instruments.Erase.Processing();
                            //Storage.GridInfo.actnum.CheckNTGPORO();
                            Storage.Vizualization.Map.Update();
                        }
                        break;
                    #endregion
                }
                //Storage.GridInfo.actnum.CheckNTGPORO();
                DrawCircleSector(glX, glY, brush.CircleSize.Value * Storage.GridInfo.CellSizeI, 360);
                GL.EndList();
                //glc_intersectionI.Invalidate();
                //glc_intersectionJ.Invalidate();
                glc_map.Invalidate();
            }
            #endregion
            #region Update state-string
            if (IJ[0] != -1)
                State.Text = "I:" + (IJ[0] + 1) + ", J:" + (IJ[1] + 1) + "; X:" + Math.Round(glX, 0) + ", Y:" + Math.Round(glY, 0) + "; Value = " + Math.Round(Storage.Vizualization.Map.Value[IJ[0], IJ[1]], 3);
            #endregion
        }

        private void glc_map_MouseDown(object sender, MouseEventArgs e)
        {
            if (!Storage.IsInitialized) return;

            #region Right-Button Moving flag
            if (e.Button == MouseButtons.Right)
            {
                moving = true;
                prevLoc = e.Location;
                CurrentWell = Storage.CellContainWell(IJ[0], IJ[1]);
                if (CurrentWell == "")
                {
                    contextMenuStrip3.Enabled = false;
                    contextMenuStrip3.Visible = false;
                    showEventsToolStripMenuItem.Visible = false;
                }
                else
                {
                    contextMenuStrip3.Enabled = events;
                    contextMenuStrip3.Visible = events;
                    showEventsToolStripMenuItem.Visible = events;
                }
            }
            #endregion

            #region Left button processing
            if (e.Button == MouseButtons.Left)
            {
                if (brush != null)
                    if (brush.IsPick)
                    {
                        Storage.Instruments.Fill.i0 = IJ[0];
                        Storage.Instruments.Fill.j0 = IJ[1];
                        Storage.Instruments.Fill.k0 = Storage.Vizualization.KRange[0];
                        brush.I0.Text = (IJ[0] + 1).ToString();
                        brush.J0.Text = (IJ[0] + 1).ToString();
                        brush.K0.Text = (Storage.Instruments.Fill.k0 + 1).ToString();
                        brush.IsPick = false;
                    }
                switch (mode)
                {
                    #region case Picker
                    case 0:
                        if (IJ[0] != -1)
                        {
                            Storage.SelectedI = IJ[0];
                            Storage.SelectedJ = IJ[1];
                            UpdateDL_Cross();
                            UpdateDL_InterI();
                            UpdateDL_InterJ();
                            updateDL_SlI();
                            updateDL_SlJ();
                            SetupViewport(ref glc_intersectionI);
                            SetupViewport(ref glc_intersectionJ);
                            glc_map.Invalidate();
                            glc_intersectionI.Invalidate();
                            glc_intersectionJ.Invalidate();
                        }
                        break;
                    #endregion
                    #region case BullEye
                    case 1:
                        switch (Storage.Instruments.Bulleye.state)
                        {
                            case 0:
                                if (IJ[0] != -1)
                                {
                                    Storage.Instruments.Bulleye.New();
                                    Storage.Instruments.Bulleye.i0 = IJ[0];
                                    Storage.Instruments.Bulleye.j0 = IJ[1];
                                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                                    Storage.Instruments.Bulleye.prevLoc = e.Location;
                                    Button_Cancel.Visible = true;
                                    Storage.Instruments.Bulleye.state++;
                                }
                                break;
                            case 1:
                                Storage.Instruments.Bulleye.prevLoc = e.Location;
                                Storage.Instruments.Bulleye.state++;
                                break;
                            case 2:
                                Windows.BullEye_Request dialog = new Windows.BullEye_Request();
                                dialog.ShowDialog();
                                while (dialog.DialogResult == DialogResult.None)
                                    dialog.ShowDialog();
                                if (dialog.DialogResult == DialogResult.OK)
                                {
                                    Storage.Instruments.Bulleye.a = Convert.ToSingle(dialog.Mult.Text);
                                    Storage.Instruments.Bulleye.c = Convert.ToSingle(dialog.Add.Text);
                                    Storage.Instruments.Bulleye.state++;
                                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                                    Button_OK.Visible = true;
                                    Button_OK_Click(this, null);
                                }
                                else
                                {
                                    Button_Cancel.Visible = false;
                                    Button_Cancel_Click(sender, e);
                                }
                                dialog.Dispose();
                                break;
                            case 3:
                                // edition case
                                // make logic for editing center, angle and r1/r2
                                break;
                            case 10:
                                Storage.Instruments.Bulleye.New();
                                Storage.Instruments.Bulleye.i0 = IJ[0];
                                Storage.Instruments.Bulleye.j0 = IJ[1];
                                Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                                Storage.Instruments.Bulleye.prevLoc = e.Location;
                                Button_Cancel.Visible = true;
                                Storage.Instruments.Bulleye.state = 1;
                                break;
                        }
                        break;
                    #endregion
                    #region case Reduce
                    case 2:
                        switch (Storage.Instruments.Reduce.state)
                        {
                            case 0:
                                //center
                                if (IJ[0] != -1)
                                {
                                    Storage.Instruments.Reduce.New();
                                    Storage.Instruments.Reduce.i0 = IJ[0];
                                    Storage.Instruments.Reduce.j0 = IJ[1];
                                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                                    Storage.Instruments.Reduce.prevLoc = e.Location;
                                    Button_Cancel.Visible = true;
                                    Storage.Instruments.Reduce.state++;
                                }
                                break;
                            case 1:
                                // r1 and angle
                                Storage.Instruments.Reduce.prevLoc = e.Location;
                                Storage.Instruments.Reduce.state++;
                                break;
                            case 2:
                                // r2
                                Storage.Instruments.Reduce.prevLoc = e.Location;
                                Storage.Instruments.Reduce.state++;
                                break;
                            case 3:
                                Windows.Reduce_Request dialog = new Windows.Reduce_Request();
                                while (dialog.DialogResult == DialogResult.None)
                                    dialog.ShowDialog();
                                if (dialog.DialogResult == DialogResult.OK)
                                {
                                    Storage.Instruments.Reduce.M = Convert.ToSingle(dialog.M.Text);
                                    Storage.Instruments.Reduce.dis = Convert.ToSingle(dialog.dis.Text);
                                    Storage.Instruments.Reduce.freq = Convert.ToSingle(dialog.freq.Text);
                                    Storage.Instruments.Reduce.mincoef = Convert.ToSingle(dialog.mincoef.Text);
                                    Storage.Instruments.Reduce.maxcoef = Convert.ToSingle(dialog.maxcoef.Text);
                                    Storage.Instruments.Reduce.state++;
                                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                                    //Storage.Instruments.Reduce.state++;
                                    Button_OK.Visible = true;
                                    Button_OK_Click(this, null);
                                }
                                else
                                {
                                    Button_Cancel.Visible = false;
                                    Button_Cancel_Click(sender, e);
                                }
                                dialog.Dispose();
                                break;
                            case 4:
                                // edition case 
                                break;
                            case 10:
                                Storage.Instruments.Reduce.New();
                                Storage.Instruments.Reduce.i0 = IJ[0];
                                Storage.Instruments.Reduce.j0 = IJ[1];
                                Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                                Storage.Instruments.Reduce.prevLoc = e.Location;
                                Button_Cancel.Visible = true;
                                Storage.Instruments.Reduce.state = 1;
                                break;
                        }
                        break;
                    #endregion
                    #region case Restore
                    case 3:
                        switch (Storage.Instruments.Restore.state)
                        {
                            case 0:
                                if (IJ[0] != -1)
                                {
                                    Storage.Instruments.Restore.New();
                                    Storage.Instruments.Restore.i1 = IJ[0];
                                    Storage.Instruments.Restore.j1 = IJ[1];
                                    Storage.Instruments.Restore.UpdateTable(dataGridProps);
                                    Button_Cancel.Visible = true;
                                    Storage.Instruments.Restore.state++;
                                }
                                break;
                            case 1:
                                if (IJ[0] != -1)
                                {
                                    Storage.Instruments.Restore.i2 = IJ[0];
                                    Storage.Instruments.Restore.j2 = IJ[1];
                                    Storage.Instruments.Restore.state++;
                                    Windows.Restore_Request dialog = new Windows.Restore_Request();
                                    while (dialog.DialogResult == DialogResult.None)
                                        dialog.ShowDialog();
                                    if (dialog.DialogResult == DialogResult.OK)
                                    {
                                        Storage.Instruments.Restore.width = Convert.ToInt32(dialog.textBox1.Text);
                                        Storage.Instruments.Restore.state++;
                                        Storage.Instruments.Restore.UpdateTable(dataGridProps);
                                        Button_OK.Visible = true;
                                        Button_OK_Click(this, null);
                                    }
                                    else
                                    {
                                        Button_Cancel.Visible = false;
                                        Button_Cancel_Click(sender, e);
                                    }
                                    dialog.Dispose();
                                }
                                break;
                            case 2:
                                break;
                            case 10:
                                Storage.Instruments.Restore.New();
                                Storage.Instruments.Restore.i1 = IJ[0];
                                Storage.Instruments.Restore.j1 = IJ[1];
                                Storage.Instruments.Restore.UpdateTable(dataGridProps);
                                Button_Cancel.Visible = true;
                                Storage.Instruments.Restore.state = 1;
                                break;
                        }
                        break;
                    #endregion
                    #region Fill
                    case 4:
                        SendPickedCells();
                        Storage.Instruments.Fill.SendCells();
                        Storage.Instruments.Fill.Processing();
                        Storage.GridInfo.actnum.CheckNTGPORO();
                        Storage.Vizualization.Map.Update();
                        Storage.Instruments.Fill.UpdateTable(dataGridProps);
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        glc_map.Invalidate();
                        break;
                    #endregion
                    #region Smooth
                    case 5:
                        SendPickedCells();
                        Storage.Instruments.Smooth.SendCells();
                        Storage.Instruments.Smooth.Processing();
                        //Storage.Instruments.Smooth.Checked = true;
                        Storage.Instruments.Smooth.UpdateTable(dataGridProps);
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        glc_map.Invalidate();
                        break;
                    #endregion
                    #region Erase
                    case 6:
                        SendPickedCells();
                        Storage.Instruments.Erase.SendCells();
                        Storage.Instruments.Erase.Processing();
                        Storage.GridInfo.actnum.CheckNTGPORO();
                        Storage.Vizualization.Map.Update();
                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        glc_map.Invalidate();
                        break;
                    #endregion
                    #region CutOff
                    case 7:
                        break;
                    #endregion
                    #region case Sector
                    case 15:
                        Storage.Instruments.SectorExporter.PassIJ(IJ);
                        break;
                    #endregion
                }
            }
            #endregion
        }

        double Distance(int i1, int j1, int i2, int j2)
        {
            return (Storage.Cell.CenterX(i1, j1) - Storage.Cell.CenterX(i2, j2)) * (Storage.Cell.CenterX(i1, j1) - Storage.Cell.CenterX(i2, j2)) + (Storage.Cell.CenterY(i1, j1) - Storage.Cell.CenterY(i2, j2)) * (Storage.Cell.CenterY(i1, j1) - Storage.Cell.CenterY(i2, j2));
        }

        public void SendPickedCells()
        {
            int rad = brush.CircleSize.Value;
            Windows.Brush.CChecked chk = new Windows.Brush.CChecked();
            chk.maxRow = rad;
            double x = Storage.GridInfo.CellSizeI;
            x *= x;
            rad *= rad;
            if (!(IJ[0] >= 0 && IJ[1] >= 0 && IJ[0] < Storage.GridInfo.NI && IJ[1] < Storage.GridInfo.NJ))
                return;
            //Parallel.For(Storage.Vizualization.KRange[0], Storage.Vizualization.KRange[1], k =>
            for (int k = Storage.Vizualization.KRange[0] * Storage.Vizualization.Nmult; k <= Storage.Vizualization.KRange[1] * Storage.Vizualization.Nmult; k++)
            {
                bool Add = false;
                if (brush.k1 > k || brush.k2 < k)
                {
                    brush.k1 = Math.Min(k, brush.k1);
                    brush.k2 = Math.Max(k, brush.k2);
                    Add = true;
                }
                bool prevAdd = Add;
                for (int i = 0; i < rad; i++)
                {
                    for (int j = 0; j < rad; j++)
                    {
                        #region SouthWest
                        if (IJ[0] - i >= 0 && IJ[1] - j >= 0)
                            if (Distance(IJ[0], IJ[1], IJ[0] - i, IJ[1] - j) <= x * rad)
                            {
                                bool process = true;
                                if (Storage.FilterNum != -1)
                                    process = Storage.Filters[Storage.FilterNum].Filtered[IJ[0] - i, IJ[1] - j, k];
                                if (process)
                                {
                                    Windows.Brush.CIJK ijk = new Windows.Brush.CIJK(IJ[0] - i, IJ[1] - j, k);
                                    Windows.Brush.CIJ ij = new Windows.Brush.CIJ(IJ[0] - i, IJ[1] - j);

                                    if (!brush.IJ.Contain(ij))
                                    {
                                        Add = true;
                                        brush.IJ.Add(ij);
                                    }

                                    bool AlreadyExist = false;
                                    if (!Add)
                                        foreach (Windows.Brush.CChecked check in brush.Checked)
                                            if (check.Contain(ijk))
                                            {
                                                AlreadyExist = true;
                                                break;
                                            }

                                    if (!AlreadyExist || Add)
                                    //if (Add)
                                    {
                                        ijk.row = Math.Max(i, j);
                                        ijk.act = Storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k];
                                        ijk.added = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                        ijk.mult = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                        for (int ii = 0; ii < ijk.added.Length; ii++)
                                        {
                                            if (ii < Storage.Props.Static.Prop.Count)
                                            {
                                                ijk.added[ii] = Storage.Props.Static.Prop[ii].Add[ijk.i, ijk.j, ijk.k];
                                                ijk.mult[ii] = Storage.Props.Static.Prop[ii].Mult[ijk.i, ijk.j, ijk.k];
                                            }
                                            else
                                            {
                                                ijk.added[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Add[ijk.i, ijk.j, ijk.k];
                                                ijk.mult[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Mult[ijk.i, ijk.j, ijk.k];
                                            }
                                        }

                                        chk.Add(ijk);
                                    }
                                }
                            }
                        #endregion

                        Add = prevAdd;

                        if (i + j > 0)
                        {
                            #region NorthEast
                            if (IJ[0] + i < Storage.GridInfo.NI && IJ[1] + j < Storage.GridInfo.NJ)
                                if (Distance(IJ[0], IJ[1], IJ[0] + i, IJ[1] + j) <= x * rad)
                                {
                                    bool process = true;
                                    if (Storage.FilterNum != -1)
                                        process = Storage.Filters[Storage.FilterNum].Filtered[IJ[0] + i, IJ[1] + j, k];
                                    if (process)
                                    {
                                        Windows.Brush.CIJK ijk = new Windows.Brush.CIJK(IJ[0] + i, IJ[1] + j, k);
                                        Windows.Brush.CIJ ij = new Windows.Brush.CIJ(IJ[0] + i, IJ[1] + j);
                                        if (!brush.IJ.Contain(ij))
                                        {
                                            Add = true;
                                            brush.IJ.Add(ij);
                                        }

                                        bool AlreadyExist = false;
                                        if (!Add)
                                            foreach (Windows.Brush.CChecked check in brush.Checked)
                                                if (check.Contain(ijk))
                                                {
                                                    AlreadyExist = true;
                                                    break;
                                                }

                                        if (!AlreadyExist || Add)
                                        //if (Add)
                                        {
                                            ijk.row = Math.Max(i, j);
                                            ijk.act = Storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k];
                                            ijk.added = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                            ijk.mult = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                            for (int ii = 0; ii < ijk.added.Length; ii++)
                                            {
                                                if (ii < Storage.Props.Static.Prop.Count)
                                                {
                                                    ijk.added[ii] = Storage.Props.Static.Prop[ii].Add[ijk.i, ijk.j, ijk.k];
                                                    ijk.mult[ii] = Storage.Props.Static.Prop[ii].Mult[ijk.i, ijk.j, ijk.k];
                                                }
                                                else
                                                {
                                                    ijk.added[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Add[ijk.i, ijk.j, ijk.k];
                                                    ijk.mult[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Mult[ijk.i, ijk.j, ijk.k];
                                                }
                                            }

                                            chk.Add(ijk);
                                        }
                                    }
                                }
                            #endregion

                            Add = prevAdd;

                            #region NorthWest
                            if (IJ[0] - i >= 0 && IJ[1] + j < Storage.GridInfo.NJ)
                                if (Distance(IJ[0], IJ[1], IJ[0] - i, IJ[1] + j) <= x * rad)
                                {
                                    bool process = true;
                                    if (Storage.FilterNum != -1)
                                        process = Storage.Filters[Storage.FilterNum].Filtered[IJ[0] - i, IJ[1] + j, k];
                                    if (process)
                                    {
                                        Windows.Brush.CIJK ijk = new Windows.Brush.CIJK(IJ[0] - i, IJ[1] + j, k);
                                        Windows.Brush.CIJ ij = new Windows.Brush.CIJ(IJ[0] - i, IJ[1] + j);
                                        if (!brush.IJ.Contain(ij))
                                        {
                                            Add = true;
                                            brush.IJ.Add(ij);
                                        }
                                        bool AlreadyExist = false;
                                        if (!Add)
                                            foreach (Windows.Brush.CChecked check in brush.Checked)
                                                if (check.Contain(ijk))
                                                {
                                                    AlreadyExist = true;
                                                    break;
                                                }

                                        if (!AlreadyExist || Add)
                                        //if (Add)
                                        {
                                            ijk.row = Math.Max(i, j);
                                            ijk.act = Storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k];
                                            ijk.added = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                            ijk.mult = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                            for (int ii = 0; ii < ijk.added.Length; ii++)
                                            {
                                                if (ii < Storage.Props.Static.Prop.Count)
                                                {
                                                    ijk.added[ii] = Storage.Props.Static.Prop[ii].Add[ijk.i, ijk.j, ijk.k];
                                                    ijk.mult[ii] = Storage.Props.Static.Prop[ii].Mult[ijk.i, ijk.j, ijk.k];
                                                }
                                                else
                                                {
                                                    ijk.added[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Add[ijk.i, ijk.j, ijk.k];
                                                    ijk.mult[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Mult[ijk.i, ijk.j, ijk.k];
                                                }
                                            }

                                            chk.Add(ijk);
                                        }
                                    }
                                }
                            #endregion

                            Add = prevAdd;

                            #region SouthEast
                            if (IJ[0] + i < Storage.GridInfo.NI && IJ[1] - j >= 0)
                                if (Distance(IJ[0], IJ[1], IJ[0] + i, IJ[1] - j) <= x * rad)
                                {
                                    bool process = true;
                                    if (Storage.FilterNum != -1)
                                        process = Storage.Filters[Storage.FilterNum].Filtered[IJ[0] + i, IJ[1] - j, k];
                                    if (process)
                                    {
                                        Windows.Brush.CIJK ijk = new Windows.Brush.CIJK(IJ[0] + i, IJ[1] - j, k);
                                        Windows.Brush.CIJ ij = new Windows.Brush.CIJ(IJ[0] + i, IJ[1] - j);
                                        if (!brush.IJ.Contain(ij))
                                        {
                                            Add = true;
                                            brush.IJ.Add(ij);
                                        }
                                        bool AlreadyExist = false;
                                        if (!Add)
                                            foreach (Windows.Brush.CChecked check in brush.Checked)
                                                if (check.Contain(ijk))
                                                {
                                                    AlreadyExist = true;
                                                    break;
                                                }

                                        if (!AlreadyExist || Add)
                                        //if (Add)
                                        {
                                            ijk.row = Math.Max(i, j);
                                            ijk.act = Storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k];
                                            ijk.added = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                            ijk.mult = new float[Storage.Props.Static.Prop.Count + Storage.Props.Created.Prop.Count];
                                            for (int ii = 0; ii < ijk.added.Length; ii++)
                                            {
                                                if (ii < Storage.Props.Static.Prop.Count)
                                                {
                                                    ijk.added[ii] = Storage.Props.Static.Prop[ii].Add[ijk.i, ijk.j, ijk.k];
                                                    ijk.mult[ii] = Storage.Props.Static.Prop[ii].Mult[ijk.i, ijk.j, ijk.k];
                                                }
                                                else
                                                {
                                                    ijk.added[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Add[ijk.i, ijk.j, ijk.k];
                                                    ijk.mult[ii] = Storage.Props.Created.Prop[ii - Storage.Props.Static.Prop.Count].Mult[ijk.i, ijk.j, ijk.k];
                                                }
                                            }

                                            chk.Add(ijk);
                                        }
                                    }
                                }
                            #endregion

                            Add = prevAdd;
                        }
                    }
                }
            }
            //});
            if (chk.Count > 0)
                brush.Checked.Add(chk);
        }

        private void glc_map_MouseUp(object sender, MouseEventArgs e)
        {
            moving = false;
        }

        private void glc_intersection_MouseDown(object sender, MouseEventArgs e)
        {
            if (!Storage.IsInitialized) return;

            #region Right button Moving flag
            if (e.Button == MouseButtons.Right)
            {
                moving = true;
                prevLoc = e.Location;
            }
            #endregion

            #region Left button processing
            if (e.Button == MouseButtons.Left)
            {
                prevLoc = e.Location;
            }
            #endregion
        }

        private void glc_intersection_MouseMove(object sender, MouseEventArgs e)
        {
            if (!Storage.IsInitialized) return;
            ratio = glc_intersectionI.AspectRatio;

            #region Calculating IJK
            int j = Storage.SelectedJ;
            int k = -1;
            int ii = Storage.SelectedI + Convert.ToInt32(((double)(e.X - glc_intersectionI.Width / 2) / glc_intersectionI.Width) * (Storage.Vizualization.IJRange * 2 + 1));
            if (ii >= 0 && ii < Storage.GridInfo.NI)
            {
                double shift = ((double)(e.X) / (glc_intersectionI.Width)) % (1d / (Storage.Vizualization.IJRange * 2 + 1)) * (Storage.Vizualization.IJRange * 2 + 1);
                double z = (double)(e.Y) / (glc_intersectionI.Height) * (intersectionZmax - intersectionZmin) + intersectionZmin;
                //z = Ai * z + Bi;

                for (int kk = K1 +(Storage.Vizualization.Nmult-1)*Storage.GridInfo.NK; kk <= K2 + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK; kk++)
                {
                    double z00 = Storage.GridInfo.zcorn(ii * 2, j * 2, kk * 2);
                    double z01 = Storage.GridInfo.zcorn(ii * 2 + 1, j * 2, kk * 2);
                    double z10 = Storage.GridInfo.zcorn(ii * 2, j * 2, kk * 2 + 1);
                    double z11 = Storage.GridInfo.zcorn(ii * 2 + 1, j * 2, kk * 2 + 1);

                    z00 = Ai * z00 + Bi;
                    z01 = Ai * z01 + Bi;
                    z10 = Ai * z10 + Bi;
                    z11 = Ai * z11 + Bi;

                    if (z >= (z00 + (z01 - z00) * shift) && z < (z10 + (z11 - z10) * shift))
                    {
                        k = kk;
                        break;
                    }
                }
            }
            if (k != -1)
                if (Storage.GridInfo.actnum[ii, j, k] == 1)
                    State.Text = "I:" + (ii + 1) + ", J:" + (j + 1) + ", K:" + (k + 1) + "; Value = " + Math.Round(Storage.Cell[ii, Storage.SelectedJ, k], 3);
                else
                    State.Text = "I:" + (ii + 1) + ", J:" + (j + 1) + ", K:" + (k + 1) + "; Value = NaN";
            else
                State.Text = "";
            #endregion

            if (moving)
            {
                Storage.Vizualization.ViewOffset.Z = Storage.Vizualization.ViewOffset.Z - (double)(e.Y - prevLoc.Y) / glc_intersectionI.Height * (Storage.Vizualization.zmax - Storage.Vizualization.zmin) * Storage.Vizualization.ZoomIntersection / (ratio < 1 ? (ratio) : 1);
                prevLoc = e.Location;
                SetupViewport(ref glc_intersectionI);
                SetupViewport(ref glc_intersectionJ);
                glc_intersectionI.Invalidate();
                glc_intersectionJ.Invalidate();
                return;
            }
        }

        private void glc_intersectionJ_MouseMove(object sender, MouseEventArgs e)
        {
            if (!Storage.IsInitialized) return;
            ratio = glc_intersectionJ.AspectRatio;

            #region Calculating IJK
            int i = Storage.SelectedI;
            int k = -1;
            int jj = Storage.SelectedJ + Convert.ToInt32(((double)(e.X - glc_intersectionJ.Width / 2) / glc_intersectionJ.Width) * (Storage.Vizualization.IJRange * 2 + 1));
            if (jj >= 0 && jj < Storage.GridInfo.NJ)
            {
                double shift = ((double)(e.X) / (glc_intersectionJ.Width)) % (1d / (Storage.Vizualization.IJRange * 2 + 1)) * (Storage.Vizualization.IJRange * 2 + 1);
                double z = (double)(e.Y) / (glc_intersectionJ.Height) * (intersectionJZmax - intersectionJZmin) + intersectionJZmin;

                //z = Aj * z + Bj;

                for (int kk = K1 + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK; kk <= K2 + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK; kk++)
                {
                    double z00 = Storage.GridInfo.zcorn(i * 2, jj * 2, kk * 2);
                    double z01 = Storage.GridInfo.zcorn(i * 2, jj * 2 + 1, kk * 2);
                    double z10 = Storage.GridInfo.zcorn(i * 2, jj * 2, kk * 2 + 1);
                    double z11 = Storage.GridInfo.zcorn(i * 2, jj * 2 + 1, kk * 2 + 1);

                    z00 = Aj * z00 + Bj;
                    z01 = Aj * z01 + Bj;
                    z10 = Aj * z10 + Bj;
                    z11 = Aj * z11 + Bj;

                    if (z >= (z00 + (z01 - z00) * shift) && z < (z10 + (z11 - z10) * shift))
                    {
                        k = kk;
                        break;
                    }
                }
            }
            if (k != -1)
                if (Storage.GridInfo.actnum[i, jj, k] == 1)
                    State.Text = "I:" + (i + 1) + ", J:" + (jj + 1) + ", K:" + (k + 1) + "; Value = " + Math.Round(Storage.Cell[Storage.SelectedI, jj, k], 3);
                else
                    State.Text = "I:" + (i + 1) + ", J:" + (jj + 1) + ", K:" + (k + 1) + "; Value = NaN";
            else
                State.Text = "";
            #endregion

            if (moving)
            {
                Storage.Vizualization.ViewOffset.Z = Storage.Vizualization.ViewOffset.Z - (double)(e.X - prevLoc.X) / glc_intersectionJ.Height * (Storage.Vizualization.zmax - Storage.Vizualization.zmin) * Storage.Vizualization.ZoomIntersection / (ratio < 1 ? (ratio) : 1);
                prevLoc = e.Location;
                SetupViewport(ref glc_intersectionI);
                SetupViewport(ref glc_intersectionJ);
                glc_intersectionI.Invalidate();
                glc_intersectionJ.Invalidate();
                return;
            }
        }

        private void glc_intersection_MouseUp(object sender, MouseEventArgs e)
        {
            moving = false;
        }

        #region useless shit :D
        private void glc_map_MouseEnter(object sender, EventArgs e)
        {
            ActiveControl = glc_map;
        }

        private void glc_intersection_MouseEnter(object sender, EventArgs e)
        {
            ActiveControl = glc_intersectionI;
        }

        private void glc_intersectionJ_MouseEnter(object sender, EventArgs e)
        {
            ActiveControl = glc_intersectionJ;
        }

        private void TV_boxes_MouseEnter(object sender, EventArgs e)
        {
            //ActiveControl = TV_boxes;
        }

        private void TV_Props_MouseEnter(object sender, EventArgs e)
        {
            //ActiveControl = TV_Props;
        }

        private void MapType_MouseEnter(object sender, EventArgs e)
        {
            ActiveControl = MapType.Control;
        }
        #endregion

        #region Zoom
        /// <summary>
        /// Обработка колесика мыши на окне карты (зум)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_map_MouseWheel(object sender, MouseEventArgs e)
        {
            if (!Storage.IsInitialized) return;
            if (e.Delta > 0) { Storage.Vizualization.ZoomMap = Storage.Vizualization.ZoomMap / 1.1; } else { Storage.Vizualization.ZoomMap = Storage.Vizualization.ZoomMap * 1.1; };
            SetupViewport(ref glc_map);
            glc_map.Invalidate();
        }

        /// <summary>
        /// Обработка колесика мыши на окне разреза (зум)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void glc_intersection_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0) { Storage.Vizualization.IJRange = Storage.Vizualization.IJRange - 1; } else { Storage.Vizualization.IJRange = Storage.Vizualization.IJRange + 1; };
            UpdateDL_Cross();
            UpdateDL_InterI();
            UpdateDL_InterJ();
            SetupViewport(ref glc_intersectionI);
            SetupViewport(ref glc_intersectionJ);
            glc_map.Invalidate();
            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            TB_IJRange.Text = Storage.Vizualization.IJRange.ToString();
        }
        #endregion

        #endregion

        #region Form Controls
        public void FillPropsList()
        {
            TV_Props.BeginUpdate();
            TV_Props.Nodes.Clear();

            TV_Props.Nodes.Insert(0, "INPUT");
            TV_Props.Nodes.Insert(1, "OUTPUT");
            TV_Props.Nodes.Insert(2, "DYNAMIC");

            for (int i = 0; i < Storage.Props.Static.Prop.Count; i++)
            {
                TreeNode tn = new TreeNode();
                tn.Tag = "i" + i;
                tn.Text = Storage.Props.Static.Prop[i].Name;
                tn.Name = "i" + Storage.Props.Static.Prop[i].Name;
                TV_Props.Nodes[0].Nodes.Add(tn);
                tn = new TreeNode();
                tn.Tag = "o" + i;
                tn.Text = Storage.Props.Static.Prop[i].Name;
                tn.Name = "o" + Storage.Props.Static.Prop[i].Name;
                TV_Props.Nodes[1].Nodes.Add(tn);
            }
            if (Storage.Props.Dynamic.Step.Count > 0)
                for (int i = 0; i < Storage.Props.Dynamic.Step[0].Prop.Count; i++)
                {
                    if (!Storage.Props.Dynamic.Step[0].Prop[i].Name.Contains("FLO"))
                    {
                        TreeNode tn = new TreeNode();
                        tn.Tag = "d" + i;
                        tn.Text = Storage.Props.Dynamic.Step[0].Prop[i].Name;
                        tn.Name = "d" + Storage.Props.Dynamic.Step[0].Prop[i].Name;
                        TV_Props.Nodes[2].Nodes.Add(tn);
                    }
                }
            TV_Props.ExpandAll();
            ResetColor = true;
            TV_Props.SelectedNode = TV_Props.Nodes[1].Nodes[0];
            ResetPropsColor(TV_Props.Nodes);
            TV_Props.SelectedNode.BackColor = Color.LightGray;
            TV_Props.EndUpdate();

            Storage.Vizualization.CurrentProperty = Storage.Props.Static.Prop[0];
            //Storage.BW_UpdateMap.RunWorkerAsync();

            //TS_KRange.Text = "1-" + Storage.NZ;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Storage.IsInitialized)
            {
                DialogResult x = MessageBox.Show("Save changes?", "Open new file", MessageBoxButtons.YesNoCancel);

                if (x == DialogResult.Cancel) return;
                if (x == DialogResult.Yes)
                    SaveEditors(null, null);
            }
            openFileDialog1.Filter = "Data-File|*.data|Patterns|*.patterns";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (Storage.Wells != null)
                    foreach (CStorage.CWell well in Storage.Wells)
                        GL.DeleteTexture(well.texHandle);

                Storage.Equil.Clear();
                Storage.IsTab = false;
                for (int i = 0; i < plots.Count; i++)
                {
                    plots[i].Close();
                }
                plots.Clear();
                Updated.Clear();
                ExportedSec.Clear();
                // TODO Storage.dispose?
                sw.Start();

                trackBar1.Maximum = 0;
                comboBox1.Items.Clear();

                TV_boxes.SelectedNodes = new ArrayList();
                TV_boxes.Nodes.Clear();
                TV_Props.Nodes.Clear();

                glc_intersectionI.Enabled = false;
                glc_intersectionJ.Enabled = false;
                glc_map.Enabled = false;

                glc_intersectionI.Visible = false;
                glc_intersectionJ.Visible = false;
                glc_map.Visible = false;

                DataFile = new FileStructure(openFileDialog1.FileName);
                ExportPath = DataFile.Dir;

                openFileDialog1.Dispose();

                if (!DataFile.DataPresent)
                {
                    MessageBox.Show("No EGRID- and/or INIT-file found. \n Stopped futher processing.");
                    DataFile = null;
                    return;
                }

                Windows.LoadFiles lf = new Windows.LoadFiles(Storage);
                lf.SendNames();
                if (lf.ShowDialog() == DialogResult.OK)
                {

                // check for reworking existing project
                if (!Directory.Exists(DataFile.Dir + "\\Essence"))
                {
                    if (DataFile.DataPresent)
                    {
                        State.Text = "Creating backup of input data...";
                        Directory.CreateDirectory(DataFile.Dir + "\\Essence");

                        File.Copy(DataFile.EGRID, DataFile.Dir + "\\Essence" + DataFile.EGRID.Substring(DataFile.EGRID.LastIndexOf('\\')));
                        DataFile.EGRID = DataFile.Dir + "\\Essence" + DataFile.EGRID.Substring(DataFile.EGRID.LastIndexOf('\\'));

                        File.Copy(DataFile.INIT, DataFile.Dir + "\\Essence" + DataFile.INIT.Substring(DataFile.INIT.LastIndexOf('\\')));
                        DataFile.INIT = DataFile.Dir + "\\Essence" + DataFile.INIT.Substring(DataFile.INIT.LastIndexOf('\\'));
                    }
                }

                    if (DataFile.DataPresent)
                    {
                        Storage = new CStorage(this);

                        GarbageCollector_Click(sender, e);

                        BinReaders BR = new BinReaders();
                        CMS.Items.Add("Update");
                        State.Text = "Reading binary files";
                        BR.ProcessReading(DataFile, Storage);
                        Storage.FW.SendWells();
                        statisticsControl1.BindStorage(Storage);

                        FillPropsList();

                        if (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sec"))
                        {
                            reExportAdditionalFilesToolStripMenuItem.Enabled = true;
                            reExportFLUXFileToolStripMenuItem.Enabled = true;
                            Storage.Instruments.SectorExporter = new CInstruments.CSectorExporter(Storage, DataFile);
                            string[] sec = File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sec");
                            string[] split = sec[1].Split(' ');
                            Storage.Instruments.SectorExporter.SetupBox(Convert.ToInt32(split[0]), Convert.ToInt32(split[1]), Convert.ToInt32(split[2]), Convert.ToInt32(split[3]));
                            Storage.Instruments.SectorExporter.Sector.name = sec[0];
                            SecFile = new FileStructure(sec[0] + "\\" + Path.GetFileName(DataFile.Name));
                            //if (SecFile.SMSPEC != null && SecFile.UNSMRY != null)
                            //{
                            //    BR.ReadSMSPEC(SecFile.SMSPEC, Storage.SecVec);
                            //    BR.ReadUNSMRY(SecFile.UNSMRY, Storage.SecVec);
                            //}
                            loadReloadSectorVectorsToolStripMenuItem.Enabled = true;
                            caclulateSectorToolStripMenuItem.Enabled = true;
                            //autoAdaptationToolStripMenuItem.Enabled = true;
                        }

                        if (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".lgrd"))
                        {
                            TV_Props.BeginUpdate();
                            TV_Props.Nodes.Insert(3, "LOAD");
                            string[] load = File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".lgrd");
                            for (int i = 0; i < load.Length; i++)
                            {
                                string[] param = load[i].Split(' ');
                                if (param[1].Equals("CREATE"))
                                {
                                    CreateGrid(i);
                                    //float[] val = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                                    //Storage.Props.Created.Prop.Add(new CStorage.CInitialProperty(param[0], val, Storage));
                                    TreeNode tn = new TreeNode();
                                    tn.Tag = "l" + i;
                                    tn.Text = param[0];
                                    tn.Name = "l" + i;
                                    TV_Props.Nodes[3].Nodes.Add(tn);
                                }
                                else
                                {
                                    ReadGrid(param[0], param[2], TV_Props.Nodes[3].Nodes.Count);
                                    TreeNode tn = new TreeNode();
                                    tn.Tag = "l" + i;
                                    tn.Text = "NEW" + i;
                                    tn.Name = "l" + i;
                                    TV_Props.Nodes[3].Nodes.Add(tn);
                                }
                            }
                            TV_Props.EndUpdate();
                        }
                        ChooseFLUXtype.SelectedIndex = 0;
                        UpdateDL_Cross();
                        UpdateDL_Map();
                        UpdateDL_InterI();
                        UpdateDL_InterJ();
                        State.Text = "Creating/reading service files";
                        EssFile = new FileStream(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".ess", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        EssFileRead = new StreamReader(EssFile);
                        if (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sch"))
                        {
                            Storage.sch = new CStorage.Schedule(Storage, DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sch");
                            events = true;
                            loadSchToolStripMenuItem.BackColor = Color.Green;
                        }

                        ReadEssFile(EssFile.Name, false);
                        EssFileRead.Dispose();
                        if (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".exp"))
                        {
                            string temp = File.ReadAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".exp");
                            ExportPath = temp.Split(' ')[0];
                            suffix = temp.Split(' ')[1];
                        }

                        //if (TV_boxes.Nodes.Count > 0) 
                        BW_ProcessNodes.RunWorkerAsync();

                        glc_intersectionI.Enabled = true;
                        glc_intersectionJ.Enabled = true;
                        glc_map.Enabled = true;

                        glc_intersectionI.Visible = true;
                        glc_intersectionJ.Visible = true;
                        glc_map.Visible = true;

                        SetupViewport(ref glc_map);
                        SetupViewport(ref glc_intersectionI);
                        SetupViewport(ref glc_intersectionJ);

                        glc_intersectionI.Invalidate();
                        glc_intersectionJ.Invalidate();
                        glc_map.Invalidate();

                        TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
                        statisticsControl1.UpdateInfo();

                        int Eqlnum = -1;

                        try
                        {
                            Eqlnum = (int)Storage.Props.Static.PropN["EQLNUM"].Max;
                        }
                        catch
                        {
                        }

                        if (Storage.IsTab || Eqlnum >= 0)
                            ReadEquil(DataFile.Data, Eqlnum);

                        sw.Stop();
                        LogBox.Add("Loaded in " + sw.Elapsed);
                        State.Text = "Ready";
                        Text = DataFile.Data;
                        sw.Reset();
                    }
                    else
                    {
                        DataFile = null;
                        return;
                    }
                    if (Storage.GridInfo.DualPorosity>0)
                    {
                        mediumChange.Visible = true;
                        mediumChange.SelectedIndex = 0;
                    }
                }
            }
        }

        private void ReadEquil(string FileName, int Eql)
        {
            bool Solution = false;
            if (!File.Exists(FileName))
                return;
            StreamReader sr = new StreamReader(FileName.Replace('/', '\\'));
            string str = sr.ReadLine();
            string[] split;
            while (str != null)
            {
                split = Str(str, false).Split(' ');
                if (split[0].Equals("SOLUTION"))
                    Solution = true;
                if (split[0].Equals("INCLUDE") && Solution)
                {
                    do
                    {
                        str = Str(sr.ReadLine(), false);
                    } while (str == "");
                    split = str.Split(' ');
                    ReadEquil(DataFile.Dir + "\\" + split[0].Replace("'", ""), Eql);
                    if (Storage.Equil.Count > 0)
                    {
                        sr.Close();
                        sr.Dispose();
                        return;
                    }
                }
                if (split[0].Equals("EQUIL"))
                {
                    int count = Eql;
                    for (int i = 0; i < count; i++)
                    {
                        do
                        {
                            str = Str(sr.ReadLine(), true);
                        } while (str == "");
                        split = str.Split(' ');
                        if (!split[0].Equals("/"))
                        {
                            float Href = (float)Convert.ToDouble(split[0]);
                            float Pref = (float)Convert.ToDouble(split[1]);
                            float OWC = (float)Convert.ToDouble(split[2]);
                            float Pow = (split.Length <= 3) ? 0 : ((split[3].Equals("/")) ? 0 : (float)Convert.ToDouble(split[3]));
                            float OGC = (split.Length <= 4) ? 0 : ((split[4].Equals("/")) ? 0 : (float)Convert.ToDouble(split[4]));
                            float Pog = (split.Length <= 5) ? 0 : ((split[5].Equals("/")) ? 0 : (float)Convert.ToDouble(split[5]));
                            Storage.Equil.Add(new CStorage.CEquil(Href, Pref, OWC, Pow, OGC, Pog));
                        }
                    }
                    return;
                }
                str = sr.ReadLine();
            }
            sr.Close();
            sr.Dispose();
            return;
        }

        private string Str(string str, bool DeAst)
        {

            string res = str.Replace('\t', ' ');
            do
            {
                res = res.Replace("  ", " ");
            } while (res.Contains("  "));
            if (res.Contains("--"))
                res = res.Substring(0, res.IndexOf("--"));
            if (res.Contains("*") && DeAst)
            {
                string temp = "";
                string[] split = res.Split(' ');
                for (int i = 0; i < split.Length; i++)
                {
                    if (split[i].Contains("*"))
                    {
                        string num = "";
                        string val = "";
                        int count = 0;
                        bool already = false;
                        for (int j = 0; j < split[i].Length; j++)
                        {
                            if (split[i][j].Equals('*'))
                            {
                                already = true;
                                count = Convert.ToInt32(num);
                            }
                            else
                                if (!already)
                                    num += split[i][j];
                                else
                                    val += split[i][j];
                        }
                        if (val.Equals(""))
                            val = "0";
                        for (int k = 0; k < count; k++)
                            temp += " " + val;
                    }
                    else
                        temp += " " + split[i];
                }
                res = temp.Trim(); ;
            }
            return res.ToUpper().Trim();
        }
        /// <summary>
        /// Обработка изменения комбобокса с типом карты
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MapType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            switch (MapType.SelectedIndex)
            {
                case 0:
                    Storage.Vizualization.Map.SetType(CMap.Type.Average);
                    break;
                case 1:
                    Storage.Vizualization.Map.SetType(CMap.Type.Minimum);
                    break;
                case 2:
                    Storage.Vizualization.Map.SetType(CMap.Type.Maximum);
                    break;
                case 3:
                    Storage.Vizualization.Map.SetType(CMap.Type.Summ);
                    break;
            }
            /*UpdateDL_Map();
            glc_map.Invalidate();
            glc_intersectionI.Invalidate();*/
        }

        private void ButtonSwitchIJ_Click(object sender, EventArgs e)
        {
            //Storage.PaintI = !Storage.PaintI;
            UpdateDL_InterI();
            SetupViewport(ref glc_intersectionI);
            glc_intersectionI.Invalidate();
            //glc_map.Invalidate();
        }

        private void ButtonShowGrid_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Storage.Vizualization.IsBordered = !Storage.Vizualization.IsBordered;
            UpdateDL_Map();
            UpdateDL_InterI();
            UpdateDL_InterJ();
            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            glc_map.Invalidate();
        }

        private void ButtonSwitchBack_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Storage.Vizualization.BlackBack = !Storage.Vizualization.BlackBack;

            UpdateDL_Map();
            UpdateDL_InterI();
            UpdateDL_InterJ();

            glc_intersectionI.MakeCurrent();
            GL.ClearColor(Storage.Vizualization.BlackBack ? Color.Black : Color.WhiteSmoke);
            glc_intersectionJ.MakeCurrent();
            GL.ClearColor(Storage.Vizualization.BlackBack ? Color.Black : Color.WhiteSmoke);
            glc_map.MakeCurrent();
            GL.ClearColor(Storage.Vizualization.BlackBack ? Color.Black : Color.WhiteSmoke);

            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            glc_map.Invalidate();
        }

        private void InvertX_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Storage.Vizualization.InvertX = !Storage.Vizualization.InvertX;
            SetupViewport(ref glc_map);
            glc_map.Invalidate();
        }

        private void InvertY_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Storage.Vizualization.InvertY = !Storage.Vizualization.InvertY;
            SetupViewport(ref glc_map);
            glc_map.Invalidate();
        }

        private void ResetPropsColor(TreeNodeCollection nodes)
        {
            foreach (TreeNode tn in nodes)
            {
                if (tn.Nodes.Count > 0)
                    ResetPropsColor(tn.Nodes);
                else
                    tn.BackColor = Color.White;
            }
        }

        private void TV_Props_AfterSelect(object sender, TreeViewEventArgs e)
        {
            statisticsControl1.Handly = false;
            if (!Storage.IsInitialized) return;
            if (e.Node.Text.Equals("INPUT") || e.Node.Text.Equals("OUTPUT") || e.Node.Text.Equals("DYNAMIC") || e.Node.Text.Equals("LOAD")) return;
            IsTOF = false;
            Storage.Vizualization.Tag = e.Node.Tag.ToString().Substring(0, 1);
            Storage.Vizualization.PropName = e.Node.Text;
            if (Storage.Vizualization.Tag == "d")
            {
                Storage.Vizualization.CurrentPropertyD = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN[e.Node.Text];
                e.Node.ContextMenuStrip = CMS;
            }
            else
            {
                if (Storage.Vizualization.Tag.Equals("l"))
                {
                    int num = Convert.ToInt32(e.Node.Tag.ToString().Substring(1));
                    Storage.Vizualization.CurrentProperty = Storage.Props.Created.Prop[num];
                }
                else
                    Storage.Vizualization.CurrentProperty = Storage.Props.Static.PropN[e.Node.Text]; //[Convert.ToInt32(e.Node.Tag.ToString().Substring(1, e.Node.Tag.ToString().Length - 1))];
            }
            if (Storage.Vizualization.Tag.Equals("i")) Storage.Edited = false; else Storage.Edited = true;
            // RecalculateValues();
            if (e.Node.Text.Contains("SWAT"))
            {
                Supports.GetColor.inversed = InvWater;
                statisticsControl1.InvertPalette();
            }
            else
            {
                Supports.GetColor.inversed = Inverted;
                statisticsControl1.InvertPalette();
            }
            if (e.Node.Text.Contains("PERM"))
            {
                Supports.GetColor.isLog = true;
            }
            else
            {
                Supports.GetColor.isLog = false;
            }
            Storage.Vizualization.Map.Update();
            glc_map.Invalidate();
            if (!ResetColor)
            {
                TV_Props.BeginUpdate();
                ResetPropsColor(TV_Props.Nodes);
                e.Node.BackColor = Color.LightGray;
                TV_Props.EndUpdate();
            }

        }

        private void HideIntersection_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            if (glc_intersectionI.Visible == true)
            {
                int_h_prev = (float)DrawContainer.SplitterDistance / DrawContainer.Height;
                DrawContainer.SplitterDistance = DrawContainer.Height;
                glc_intersectionI.Visible = false;
                DrawContainer.IsSplitterFixed = true;
            }
            else
            {
                DrawContainer.SplitterDistance = Convert.ToInt32(int_h_prev * DrawContainer.Height);
                glc_intersectionI.Visible = true;
                DrawContainer.IsSplitterFixed = false;
            }
        }

        private void TSButtonResetView_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Storage.Vizualization.ViewOffset.X = 0;
            Storage.Vizualization.ViewOffset.Y = 0;
            Storage.Vizualization.ViewOffset.Z = 0;
            Storage.Vizualization.ZoomIntersection = 1.05d;
            Storage.Vizualization.ZoomMap = 1.05d;
            SetupViewport(ref glc_map);
            SetupViewport(ref glc_intersectionI);
            SetupViewport(ref glc_intersectionJ);
            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            glc_map.Invalidate();
        }

        private void TSButtonPicker_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Button_Cancel_Click(null, null);
            TSButtonPicker.Checked = true;
            TSButtonReduce.Checked = false;
            TSButtonRestore.Checked = false;
            TSButtonBullEye.Checked = false;
            mode = 0;
            Storage.Picker.UpdateTable(dataGridProps);
        }

        private void TSButtonBullEye_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            //TNC = new TreeNode[TV_boxes.Nodes.Count];
            //TV_boxes.Nodes.CopyTo(TNC, 0);
            Button_Cancel_Click(null, null);
            if (TSButtonBullEye.Checked)
            {
                TSButtonPicker.Checked = true;
                TSButtonBullEye.Checked = false;
                mode = 0;
                Storage.Picker.UpdateTable(dataGridProps);
            }
            else
            {
                TSButtonBullEye.Checked = true;
                TSButtonPicker.Checked = false;
                mode = 1;
                State.Text = "Pick center for Bulleye";
                Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
            }
            TSButtonReduce.Checked = false;
            TSButtonRestore.Checked = false;
        }

        private void TSButtonReduce_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            Button_Cancel_Click(null, null);
            if (TSButtonReduce.Checked == true)
            {
                TSButtonPicker.Checked = true;
                TSButtonReduce.Checked = false;
                mode = 0;
                Storage.Picker.UpdateTable(dataGridProps);
            }
            else
            {
                TSButtonReduce.Checked = true;
                TSButtonPicker.Checked = false;
                mode = 2;
                Storage.Instruments.Reduce.UpdateTable(dataGridProps);
            }
            TSButtonBullEye.Checked = false;
            TSButtonRestore.Checked = false;
        }

        private void TSButtonRestore_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            Button_Cancel_Click(null, null);
            if (TSButtonRestore.Checked == true)
            {
                TSButtonPicker.Checked = true;
                TSButtonRestore.Checked = false;
                mode = 0;
                Storage.Picker.UpdateTable(dataGridProps);
            }
            else
            {
                TSButtonRestore.Checked = true;
                TSButtonPicker.Checked = false;
                mode = 3;
                Storage.Instruments.Restore.UpdateTable(dataGridProps);
            }
            TSButtonBullEye.Checked = false;
            TSButtonReduce.Checked = false;
        }

        private void Button_OK_Click(object sender, EventArgs e)
        {
            TreeNode tn = new TreeNode();
            tn.Checked = true;
            switch (mode)
            {
                case 0:
                    tn = editingNode.node;
                    // Editing stance for selected node
                    // TODO remaking node
                    switch (editingNode.type)
                    {
                        case 1: // BE
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Bulleye.GetName();
                                tn.Name = Storage.Instruments.Bulleye.GetName();
                            }
                            tn.Tag = Storage.Instruments.Bulleye.GetTag() + ' ' + '\t' + SystemInformation.UserName;
                            break;
                        case 2: // RD
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Reduce.GetName();
                                tn.Name = Storage.Instruments.Reduce.GetName();
                            }
                            tn.Tag = Storage.Instruments.Reduce.GetTag() + ' ' + '\t' + SystemInformation.UserName;
                            break;
                        case 3: // RS
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Restore.GetName();
                                tn.Name = Storage.Instruments.Restore.GetName();
                            }
                            tn.Tag = Storage.Instruments.Restore.GetTag() + ' ' + '\t' + SystemInformation.UserName;
                            break;
                        case 4: //FI
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Fill.GetName();
                                tn.Name = Storage.Instruments.Fill.GetName();
                            }
                            tn.Tag = Storage.Instruments.Fill.GetTag();
                            break;
                        case 5: //SM
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Smooth.GetName();
                                tn.Name = Storage.Instruments.Smooth.GetName();
                            }
                            tn.Tag = Storage.Instruments.Smooth.GetTag();
                            break;
                        case 6: //ER
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Erase.GetName();
                                tn.Name = Storage.Instruments.Erase.GetName();
                            }
                            tn.Tag = Storage.Instruments.Erase.GetTag();
                            break;
                        case 7: //CO
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Cut.GetName();
                                tn.Name = Storage.Instruments.Cut.GetName();
                            }
                            tn.Tag = Storage.Instruments.Cut.GetTag();
                            break;
                        case 8: //NO
                            if (editingNode.renameable)
                            {
                                tn.Text = Storage.Instruments.Noise.GetName();
                                tn.Name = Storage.Instruments.Noise.GetName();
                            }
                            tn.Tag = Storage.Instruments.Noise.GetTag();
                            break;
                    }

                    editingNode.node.BackColor = TV_boxes.BackColor;
                    TV_boxes.Invalidate();
                    editingNode.Clear();
                    Storage.Picker.UpdateTable(dataGridProps);
                    break;
                case 1: // BE
                    //Storage.Instruments.Bulleye.Process();
                    tn.Text = Storage.Instruments.Bulleye.GetName();
                    tn.Name = Storage.Instruments.Bulleye.GetName();
                    tn.Tag = Storage.Instruments.Bulleye.GetTag() + ' ' + '\t' + SystemInformation.UserName;
                    TV_boxes.AddNode(tn);
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                    break;
                case 2: // RD
                    //Storage.Instruments.Reduce.Process();
                    tn.Text = Storage.Instruments.Reduce.GetName();
                    tn.Name = Storage.Instruments.Reduce.GetName();
                    tn.Tag = Storage.Instruments.Reduce.GetTag() + ' ' + '\t' + SystemInformation.UserName;
                    TV_boxes.AddNode(tn);
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                    break;
                case 3: // RS
                    //Storage.Instruments.Restore.Process();
                    tn.Text = Storage.Instruments.Restore.GetName();
                    tn.Name = Storage.Instruments.Restore.GetName();
                    tn.Tag = Storage.Instruments.Restore.GetTag() + ' ' + '\t' + SystemInformation.UserName;
                    TV_boxes.AddNode(tn);
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Restore.UpdateTable(dataGridProps);
                    break;
                case 4: //FI

                    break;
                case 5: //SM

                    break;
                case 6: //ER

                    break;
                case 7: // CO

                    break;
                case 8: // NO

                    break;
            }
            Storage.GridInfo.actnum.CheckNTGPORO();
            //Storage.Vizualization.Map.ResetProperty();
            //if (mode == 0) BW_ProcessNodes.RunWorkerAsync(); else Storage.Vizualization.Map.Update();
            if (BW_ProcessNodes.IsBusy)
                BW_ProcessNodes.CancelAsync();
            else
                BW_ProcessNodes.RunWorkerAsync();

            Button_OK.Visible = false;
            Button_Cancel.Visible = false;
            TSButtonPicker_Click(this, null);
        }

        private void Button_Cancel_Click(object sender, EventArgs e)
        {
            switch (mode)
            {
                case 0:
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Picker.UpdateTable(dataGridProps);
                    if (editingNode.node != null)
                    {
                        editingNode.node.BackColor = TV_boxes.BackColor;
                        TV_boxes.Invalidate();
                        editingNode.Clear();
                    }
                    break;
                case 1:
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                    break;
                case 2:
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                    break;
                case 3:
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Restore.UpdateTable(dataGridProps);
                    break;
                case 4:
                    Storage.Instruments.Fill.Dispose();
                    break;
                case 5:
                    Storage.Instruments.Smooth.Dispose();
                    break;
                case 6:
                    Storage.Instruments.Erase.Dispose();
                    break;
            }
            Button_OK.Visible = false;
            Button_Cancel.Visible = false;
            glc_map.Invalidate();
        }

        private void B_KRangeApply_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            if (TB_Krange.Text != "")
            {
                string[] str = TB_Krange.Text.Split(' ', '\t', '-', ',', '.');
                if (str.Length < 3)
                {
                    int[] kr = new int[2];
                    if (str.Length == 2)
                    {
                        kr[0] = Convert.ToInt32(str[0]) - 1;
                        kr[1] = Convert.ToInt32(str[1]) - 1;

                    }
                    else
                    {
                        kr[0] = Convert.ToInt32(str[0]) - 1;
                        kr[1] = Convert.ToInt32(str[0]) - 1;
                    }
                    Storage.Vizualization.KRange = kr;
                    UpdateDL_Map();
                    UpdateDL_SL();
                    updateDL_SlI();
                    updateDL_SlJ();
                    glc_map.Invalidate();

                }
            }
            TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
        }

        private void B_KRangeReset_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            int[] kr = new int[2];
            kr[0] = 0;
            kr[1] = Storage.GridInfo.NK - 1;
            Storage.Vizualization.KRange = kr;
            TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);

            UpdateDL_Map();
            glc_map.Invalidate();
        }

        private void dataGridProps_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!Storage.IsInitialized) return;
            float temp; int itemp;
            // TODO Combobox values...
            if (!float.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out temp))
                if ((string)dataGridProps.Tag == "BE" && e.RowIndex == 9)
                { }
                else { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }

            switch (dataGridProps.Tag.ToString())
            {
                #region Bulleye
                case "BE":
                    if (e.RowIndex == 0) Storage.Instruments.Bulleye.a = temp;
                    if (e.RowIndex == 1) Storage.Instruments.Bulleye.c = temp;
                    if (e.RowIndex == 2)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Bulleye.i0 = itemp - 1;
                    }
                    if (e.RowIndex == 3)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Bulleye.j0 = itemp - 1;
                    }
                    if (e.RowIndex == 4)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Bulleye.k1 = itemp - 1;
                    }
                    if (e.RowIndex == 5)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Bulleye.k2 = itemp - 1;
                    }
                    if (e.RowIndex == 6) Storage.Instruments.Bulleye.angle = temp;
                    if (e.RowIndex == 7) Storage.Instruments.Bulleye.r1 = temp;
                    if (e.RowIndex == 8) Storage.Instruments.Bulleye.r2 = temp;
                    if (e.RowIndex == 9)
                    {
                        switch ((dataGridProps.Rows[9].Cells[1] as DataGridViewComboBoxCell).Value.ToString())
                        {
                            case "Set":
                                Storage.Instruments.Bulleye.mode = 0;
                                break;
                            case "Merge":
                                Storage.Instruments.Bulleye.mode = 1;
                                break;
                            case "Min":
                                Storage.Instruments.Bulleye.mode = 2;
                                break;
                            case "Max":
                                Storage.Instruments.Bulleye.mode = 3;
                                break;
                        }
                    }
                    break;
                #endregion
                #region Reduce
                case "RD":
                    switch (e.RowIndex)
                    {
                        case 0:
                            if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                            Storage.Instruments.Reduce.i0 = itemp - 1;
                            break;
                        case 1:
                            if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                            Storage.Instruments.Reduce.j0 = itemp - 1;
                            break;
                        case 2:
                            if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                            Storage.Instruments.Reduce.k1 = itemp - 1;
                            break;
                        case 3:
                            if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                            Storage.Instruments.Reduce.k2 = itemp - 1;
                            break;
                        case 4:
                            Storage.Instruments.Reduce.r1 = temp;
                            break;
                        case 5:
                            Storage.Instruments.Reduce.r2 = temp;
                            break;
                        case 6:
                            Storage.Instruments.Reduce.r_inter = temp;
                            break;
                        case 7:
                            Storage.Instruments.Reduce.angle = temp;
                            break;
                        case 8:
                            Storage.Instruments.Reduce.M = temp;
                            break;
                        case 9:
                            Storage.Instruments.Reduce.dis = temp;
                            break;
                        case 10:
                            Storage.Instruments.Reduce.freq = temp;
                            break;
                        case 11:
                            Storage.Instruments.Reduce.mincoef = temp;
                            break;
                        case 12:
                            Storage.Instruments.Reduce.maxcoef = temp;
                            break;
                    }
                    break;
                #endregion
                #region Restore
                case "RS":
                    if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                    switch (e.RowIndex)
                    {
                        case 0:
                            Storage.Instruments.Restore.i1 = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                        case 1:
                            Storage.Instruments.Restore.j1 = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                        case 2:
                            Storage.Instruments.Restore.i2 = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                        case 3:
                            Storage.Instruments.Restore.j2 = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                        case 4:
                            Storage.Instruments.Restore.k1 = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                        case 5:
                            Storage.Instruments.Restore.k2 = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                        case 6:
                            Storage.Instruments.Restore.width = Convert.ToInt32(dataGridProps.Rows[e.RowIndex].Cells[1].Value) - 1;
                            break;
                    }
                    break;
                #endregion
                #region FILL
                case "FI":
                    if (e.RowIndex == 0)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Fill.i0 = itemp;
                    }
                    if (e.RowIndex == 1)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Fill.j0 = itemp;
                    }
                    if (e.RowIndex == 2)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Fill.k1 = itemp - 1;
                    }
                    if (e.RowIndex == 3)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Fill.k2 = itemp - 1;
                    }
                    if (e.RowIndex == 4)
                    {
                        Storage.Instruments.Fill.Val = temp;
                    }
                    if (e.RowIndex == 5)
                    {
                        switch ((dataGridProps.Rows[5].Cells[1] as DataGridViewComboBoxCell).Value.ToString())
                        {
                            case "Cell":
                                Storage.Instruments.Fill.IsVal = false;
                                break;
                            case "Value":
                                Storage.Instruments.Fill.IsVal = true;
                                break;
                        }
                    }
                    break;
                #endregion
                #region SMOOTH
                case "SM":
                    if (e.RowIndex == 0)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Smooth.radius = itemp;
                    }
                    if (e.RowIndex == 1)
                    {
                        Storage.Instruments.Smooth.weight = temp;
                    }
                    if (e.RowIndex == 2)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Fill.k1 = itemp - 1;
                    }
                    if (e.RowIndex == 3)
                    {
                        if (!int.TryParse(dataGridProps.Rows[e.RowIndex].Cells[1].Value.ToString(), out itemp)) { MessageBox.Show("Entered Value is not recognized.\nReenter please."); return; }
                        Storage.Instruments.Fill.k2 = itemp - 1;
                    }
                    break;
                #endregion
                #region ERASE
                case "ER":

                    break;
                #endregion
                #region CUTOFF&Noise
                case "CO":
                    if (e.RowIndex == 0)
                    {
                        Storage.Instruments.Cut.min = temp;
                    }
                    if (e.RowIndex == 1)
                    {
                        Storage.Instruments.Cut.max = temp;
                    }
                    break;
                case "NO":

                    break;
                #endregion
            }

            dataGridProps.Rows[e.RowIndex].InheritedStyle.BackColor = dataGridProps.BackgroundColor;
            dataGridProps.Invalidate();
            glc_map.Invalidate();
            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
        }

        private void ResetBoxesColor(TreeNodeCollection tnc)
        {
            foreach (TreeNode tn in tnc)
            {
                if (tn.Nodes.Count > 0)
                    ResetBoxesColor(tn.Nodes);
                else
                    tn.BackColor = Color.White;
            }
        }

        private void TV_boxes_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TV_boxes.BeginUpdate();
            ResetBoxesColor(TV_boxes.Nodes);
            e.Node.BackColor = Color.LightGray;
            TV_boxes.EndUpdate();
            if (!Storage.IsInitialized) return;
            int[] kr = Storage.Vizualization.KRange;
            string propName = "";
            switch (Storage.Left(e.Node.Tag.ToString(), 2))
            {
                case "BE":
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Bulleye.Read(e.Node.Tag.ToString());
                    Storage.Instruments.Bulleye.state = 10;
                    kr[0] = (Storage.Instruments.Bulleye.k1<Storage.GridInfo.NK)? Storage.Instruments.Bulleye.k1 : (Storage.Instruments.Bulleye.k1 - Storage.GridInfo.NK);
                    kr[1] = (Storage.Instruments.Bulleye.k2 < Storage.GridInfo.NK) ? Storage.Instruments.Bulleye.k2 : (Storage.Instruments.Bulleye.k2 - Storage.GridInfo.NK);
                    propName = Storage.Instruments.Bulleye.prop.Name;
                    break;
                case "RD":
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Reduce.Read(e.Node.Tag.ToString());
                    Storage.Instruments.Reduce.state = 10;
                    kr[0] = (Storage.Instruments.Reduce.k1 > Storage.GridInfo.NK)? (Storage.Instruments.Reduce.k1 - Storage.GridInfo.NK) : Storage.Instruments.Reduce.k1;
                    kr[1] = (Storage.Instruments.Reduce.k2 > Storage.GridInfo.NK) ? (Storage.Instruments.Reduce.k2 - Storage.GridInfo.NK) : Storage.Instruments.Reduce.k2;
                    propName = Storage.Instruments.Reduce.prop.Name;
                    break;
                case "RS":
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Restore.Read(e.Node.Tag.ToString());
                    Storage.Instruments.Restore.state = 10;
                    kr[0] = (Storage.Instruments.Restore.k1 > Storage.GridInfo.NK)? (Storage.Instruments.Restore.k1 - Storage.GridInfo.NK) : (Storage.Instruments.Restore.k1);
                    kr[1] = (Storage.Instruments.Restore.k2 > Storage.GridInfo.NK) ? (Storage.Instruments.Restore.k2 - Storage.GridInfo.NK) : (Storage.Instruments.Restore.k2);
                    propName = Storage.Vizualization.CurrentProperty.Name;
                    break;
                case "FI":
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Fill.Read(e.Node.Tag.ToString());
                    Storage.Instruments.Fill.Checked = true;
                    kr[0] = (Storage.Instruments.Fill.k1 > Storage.GridInfo.NK)? (Storage.Instruments.Fill.k1 - Storage.GridInfo.NK) : (Storage.Instruments.Fill.k1);
                    kr[1] = (Storage.Instruments.Fill.k2 > Storage.GridInfo.NK) ? (Storage.Instruments.Fill.k2 - Storage.GridInfo.NK) : (Storage.Instruments.Fill.k2);
                    propName = (Storage.Instruments.Fill.type.Equals("o")) ? ((Storage.Instruments.Fill.prop == -1) ? Storage.Vizualization.CurrentProperty.Name : Storage.Props.Static.Prop[Storage.Instruments.Fill.prop].Name) : Storage.Props.Created.Prop[Storage.Instruments.Fill.prop].Name;
                    break;
                case "ER":
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Erase.Read(e.Node.Tag.ToString());
                    Storage.Instruments.Erase.Checked = true;
                    kr[0] = (Storage.Instruments.Erase.k1 > Storage.GridInfo.NK)? (Storage.Instruments.Erase.k1 - Storage.GridInfo.NK) : (Storage.Instruments.Erase.k1);
                    kr[1] = (Storage.Instruments.Erase.k2 > Storage.GridInfo.NK) ? (Storage.Instruments.Erase.k2 - Storage.GridInfo.NK) : (Storage.Instruments.Erase.k2);
                    propName = (Storage.Instruments.Erase.prop == -1) ? Storage.Vizualization.CurrentProperty.Name : Storage.Props.Static.Prop[Storage.Instruments.Erase.prop].Name;
                    break;
                case "SM":
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Checked = true;
                    Storage.Instruments.Smooth.Read(e.Node.Tag.ToString());
                    kr[0] = (Storage.Instruments.Smooth.k1 > Storage.GridInfo.NK) ? (Storage.Instruments.Smooth.k1 - Storage.GridInfo.NK) : (Storage.Instruments.Smooth.k1);
                    kr[1] = (Storage.Instruments.Smooth.k2 > Storage.GridInfo.NK) ? (Storage.Instruments.Smooth.k2 - Storage.GridInfo.NK) : (Storage.Instruments.Smooth.k2);
                    propName = Storage.Instruments.Smooth.prop.Name;
                    break;
                case "CO":
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Cut.Read(e.Node.Tag.ToString());
                    propName = Storage.Instruments.Cut.prop.Name;
                    break;
                case "NO":
                    Storage.Instruments.Bulleye.New();
                    Storage.Instruments.Restore.New();
                    Storage.Instruments.Reduce.New();
                    Storage.Instruments.Fill.Dispose();
                    Storage.Instruments.Erase.Dispose();
                    Storage.Instruments.Smooth.Dispose();
                    Storage.Instruments.Noise.Read(e.Node.Tag.ToString());
                    propName = Storage.Instruments.Noise.grid.Name;
                    break;
            }
            if (Storage.FilterNum != -1)
            {
                Storage.Filters[Storage.FilterNum].Define();
            }

            Storage.Vizualization.KRange = kr;
            TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);

            if (propName != "")
            {
                statisticsControl1.Handly = (propName.Equals(Storage.Vizualization.CurrentProperty)) && statisticsControl1.Handly;
                if (propName.Substring(0, 3).Equals("NEW"))
                {
                    Storage.Vizualization.CurrentProperty = Storage.Props.Created.Prop[Convert.ToInt32(propName.Substring(3))];
                    TV_Props.SelectedNode = TV_Props.Nodes[1].Nodes["o" + propName];
                }
                else
                {
                    Storage.Vizualization.CurrentProperty = Storage.Props.Static.PropN[propName];
                    TV_Props.SelectedNode = TV_Props.Nodes[1].Nodes["o" + propName];
                }
                //Storage.Edited = true;
                Storage.Vizualization.Map.Update();

            }
            UpdateDL_Map();
            glc_map.Invalidate();
        }

        private void GarbageCollector_Click(object sender, EventArgs e)
        {
            Storage.AllVectors.Clear();
            GC.Collect();
        }

        #region Save-Load
        private void MenuFileSave_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            while (BW_ProcessNodes.IsBusy)
            {
                //Monitor.Wait();
            }

            Windows.Export exportForm = new Windows.Export(this, Storage);
            if (exportForm.ShowDialog() == DialogResult.OK)
            {
                //bool prevEd = Storage.Edited;
                ExportPath = exportForm.textBox2.Text;
                suffix = exportForm.textBox1.Text;
                File.WriteAllText(DataFile.Dir + "\\" + "Essence" + "\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".exp", ExportPath + ' ' + suffix);
                //Storage.Edited = false;

                if (exportForm.textBox2.Text != "")
                    if (!Directory.Exists(ExportPath))
                        Directory.CreateDirectory(ExportPath);
                if (exportForm.IsActnum.Checked)
                {
                    #region Export Actnum
                    FileStream fs = new FileStream(ExportPath + "\\" +
                        "ACTNUM" + exportForm.textBox1.Text, FileMode.Create, FileAccess.Write);
                    StreamWriter sw = new StreamWriter(fs);
                    //sw.FormatProvider = Application.CurrentCulture;

                    sw.WriteLine("-- Exported at " + DateTime.Now);
                    sw.WriteLine("-- by Visual Essence, user " + Environment.MachineName);
                    sw.WriteLine("ACTNUM");
                    StringBuilder sb = new StringBuilder();
                    byte counter = 0;
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                sb.Append(Storage.GridInfo.actnum[i, j, k].ToString() + " ");
                                counter++;
                                if (counter == 4)
                                {
                                    sw.WriteLine(sb.ToString());
                                    sb.Clear();
                                    counter = 0;
                                }
                            }
                    sw.WriteLine(sb.ToString());
                    sw.WriteLine("/");
                    sw.Flush();
                    sw.Dispose();
                    fs.Dispose();
                    #endregion
                }
                #region Export grids
                for (int prop = 0; prop < Storage.Props.Static.Prop.Count; prop++)
                {
                    if ((bool)exportForm.dataGridView1.Rows[prop].Cells[2].EditedFormattedValue)
                    {
                        ExportGrid(ExportPath + "\\" +
                            exportForm.dataGridView1.Rows[prop].Cells[1].Value.ToString(), Storage.Props.Static.Prop[prop].Name, "o");
                        //FileStream fsi = new FileStream(ExportPath + "\\" +
                        //    exportForm.dataGridView1.Rows[prop].Cells[1].Value.ToString(), FileMode.Create, FileAccess.Write);
                        //StreamWriter swi = new StreamWriter(fsi);
                        ////sw.FormatProvider = Application.CurrentCulture;

                        //swi.WriteLine("-- Exported at " + DateTime.Now);
                        //swi.WriteLine("-- by Visual Essence, user " + Environment.MachineName);
                        //swi.WriteLine(Storage.Props.Static.Prop[prop].Name);
                        //StringBuilder sbi = new StringBuilder();
                        //byte counteri = 0;
                        //for (int k = 0; k < Storage.GridInfo.NK; k++)
                        //    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        //        for (int i = 0; i < Storage.GridInfo.NI; i++)
                        //        {
                        //            sbi.Append((Storage.Props.Static.Prop[prop].Value(i, j, k) * Storage.Props.Static.Prop[prop].Mult[i, j, k] + Storage.Props.Static.Prop[prop].Add[i, j, k]).ToString() + " ");
                        //            counteri++;
                        //            if (counteri == 4)
                        //            {
                        //                swi.WriteLine(sbi.ToString());
                        //                sbi.Clear();
                        //                counteri = 0;
                        //            }
                        //        }
                        //swi.WriteLine(sbi.ToString());
                        //swi.WriteLine("/");
                        //swi.Flush();
                        //swi.Dispose();
                        //fsi.Dispose();
                    }
                }
                #endregion
                //Storage.Edited = prevEd;
            }
            exportForm.Dispose();
        }

        public void ExportGrid(string path, string name, string tag)
        {
            bool IsEd = Storage.Edited;
            Storage.Edited = false;
            FileStream fsi = new FileStream(path, FileMode.Create, FileAccess.Write);
            StreamWriter swi = new StreamWriter(fsi);
            //sw.FormatProvider = Application.CurrentCulture;
            int num = 0;
            if (tag.Equals("l"))
            {
                for (int i = 0; i < Storage.Props.Created.Prop.Count; i++)
                {
                    if (Storage.Props.Created.Prop[i].Name.Equals(name))
                    {
                        num = i;
                        break;
                    }
                }
            }
            swi.WriteLine("-- Exported at " + DateTime.Now);
            swi.WriteLine("-- by Visual Essence, user " + Environment.MachineName);
            swi.WriteLine(name);
            StringBuilder sbi = new StringBuilder();
            byte counteri = 0;
            for (int k = 0; k < Storage.GridInfo.NK; k++)
            {
                if (!Jinvert)
                {
                    #region J normal
                    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        if (!Iinvert)
                        {
                            #region I normal
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                float val = 0;
                                if (tag.Equals("l"))
                                    val = Storage.Props.Created.Prop[num].Value(i, j, k);
                                else
                                {
                                    val = Storage.Props.Static.PropN[name].Value(i, j, k);
                                    if (tag.Equals("o"))
                                    {
                                        val = val * Storage.Props.Static.PropN[name].Mult[i, j, k] + Storage.Props.Static.PropN[name].Add[i, j, k];
                                        val = (name.Contains("NUM"))? (float)Math.Round(val,0): val;
                                    }
                                }
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                    else
                        {
                            #region I invert
                            for (int i = Storage.GridInfo.NI-1; i >=0; i--)
                            {
                                float val = 0;
                                if (tag.Equals("l"))
                                    val = Storage.Props.Created.Prop[num].Value(i, j, k);
                                else
                                {
                                    val = Storage.Props.Static.PropN[name].Value(i, j, k);
                                    if (tag.Equals("o"))
                                        val = val * Storage.Props.Static.PropN[name].Mult[i, j, k] + Storage.Props.Static.PropN[name].Add[i, j, k];
                                }
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                    #endregion
                }
                else
                {
                    #region J invert
                    for (int j = Storage.GridInfo.NJ-1; j>=0; j--)
                        if (!Iinvert)
                        {
                            #region I normal
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                float val = 0;
                                if (tag.Equals("l"))
                                    val = Storage.Props.Created.Prop[num].Value(i, j, k);
                                else
                                {
                                    val = Storage.Props.Static.PropN[name].Value(i, j, k);
                                    if (tag.Equals("o"))
                                        val = val * Storage.Props.Static.PropN[name].Mult[i, j, k] + Storage.Props.Static.PropN[name].Add[i, j, k];
                                }
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region I invert
                            for (int i = Storage.GridInfo.NI - 1; i >= 0; i--)
                            {
                                float val = 0;
                                if (tag.Equals("l"))
                                    val = Storage.Props.Created.Prop[num].Value(i, j, k);
                                else
                                {
                                    val = Storage.Props.Static.PropN[name].Value(i, j, k);
                                    if (tag.Equals("o"))
                                        val = val * Storage.Props.Static.PropN[name].Mult[i, j, k] + Storage.Props.Static.PropN[name].Add[i, j, k];
                                }
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                    #endregion
                }
            }
            swi.WriteLine(sbi.ToString());
            swi.WriteLine("/");
            swi.Flush();
            swi.Dispose();
            fsi.Dispose();
            Storage.Edited = IsEd;
        }

        public void ReadEssFile(string filename, bool old)
        {
            EssFile.Position = 0;
            TV_boxes.BeginUpdate();
            ReadEssFileBody(TV_boxes.Nodes, ref EssFileRead, filename, old);
            TV_boxes.EndUpdate();
            IsExport = false;
        }

        private void ReadEssFileBody(TreeNodeCollection nodeCollection, ref StreamReader reader, string filename, bool old)
        {
            string curStr;
            string[] split;
            string Name;
            string Tag;
            bool Checked;
            curStr = reader.ReadLine();
            string T = "", t = "";
            if (old)
            {
                curStr = ConvertOldToNew(curStr, T, out t, false);
                T = t;
                if (t == "")
                    curStr = "";
            }
            while (curStr != null)
            {
                bool already = false;
                split = curStr.Split('\t');
                if (split[0] != "")
                {
                    if (split.Length > 2)
                    {
                        if (!split[2].Equals("Group"))
                            foreach (TreeNode trn in nodeCollection)
                            {
                                if (split[2].Equals(trn.Tag.ToString()))
                                {
                                    already = true;
                                    break;
                                }
                            }
                    }
                    else
                    {
                        already = true;
                    }
                    if (!already)
                    {
                        if (split[0].Equals("True")) Checked = true; else Checked = false;
                        Name = split[1];
                        Tag = split[2];
                        string[] param = Tag.Split(' ');
                        bool IsAd = true;
                        TreeNode tn = new TreeNode();
                        tn.Text = Name;
                        tn.Name = Name;
                        tn.Tag = Tag;
                        tn.Checked = Checked;

                        if (Tag.Equals("endgroup"))
                            return;

                        if (Tag.Equals("Group"))
                        {
                            ReadEssFileBody(tn.Nodes, ref reader, filename, old);
                        }

                        if (Tag.Equals("INTERPOLATION"))
                        {
                            ReadInterpolation(ref reader);
                            tn.Tag = "INTERP " + (Storage.Instruments.Interpolate.Interpolates.Count - 1) + ' ' + '\t' + SystemInformation.UserName;
                            tn.SelectedImageIndex = 3;
                            tn.ImageIndex = 3;
                            Storage.Instruments.Interpolate.Interpolates[Storage.Instruments.Interpolate.Interpolates.Count - 1].AsociatedNode = tn;
                        }

                        if (tn.Tag.ToString().Split(' ')[0].Contains("BE"))
                        {
                            tn.ImageIndex = 0;
                            tn.SelectedImageIndex = 0;
                        }
                        if (tn.Tag.ToString().Split(' ')[0].Contains("RD"))
                        {
                            tn.ImageIndex = 1;
                            tn.SelectedImageIndex = 1;
                        }
                        if (tn.Tag.ToString().Split(' ')[0].Contains("RS"))
                        {
                            tn.ImageIndex = 2;
                            tn.SelectedImageIndex = 2;
                        }
                        #region SMOOTH&ERASE&FILL
                        if (tn.Tag.ToString().Split(' ')[0].Equals("FI"))
                        {
                            if (!File.Exists(filename.Replace(".ess", ".fll")))
                            {
                                curStr = reader.ReadLine();
                                if (old)
                                {
                                    curStr = ConvertOldToNew(curStr, T, out t, (T != ""));
                                    T = t;
                                    if (t == "" && curStr != null)
                                        curStr = "";
                                }
                                continue;
                            }
                            tn.ImageIndex = 4;
                            tn.SelectedImageIndex = 4;
                            if (IsExport)
                            {
                                if (param[param.Length - 1].Equals("l"))
                                    IsAd = false;
                                if (IsAd)
                                {
                                    string[] newCells = File.ReadAllLines(filename.Replace(".ess", ".fll"));
                                    string[] cells = (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll")) ?
                                        File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll") : new string[0];
                                    int start = Convert.ToInt32(param[8]);
                                    int end = start - 1;
                                    List<string> current = new List<string>();
                                    while (!newCells[end].Equals(" "))
                                    {
                                        current.Add(newCells[end]);
                                        //File.AppendAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll", newCells[start] + '\n');
                                        end++;
                                    }
                                    newCells = new string[end - start + 1];
                                    current.CopyTo(newCells);
                                    File.AppendAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll", newCells);
                                    File.AppendAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll", " " + '\n');
                                    param[8] = (cells.Length + 1).ToString();
                                    tn.Tag = "";
                                    for (int i = 0; i < param.Length; i++)
                                    {
                                        tn.Tag += ' ' + param[i];
                                    }
                                    tn.Tag = tn.Tag.ToString().Substring(1);
                                }
                            }
                        }
                        if (tn.Tag.ToString().Split(' ')[0].Equals("ER"))
                        {
                            tn.ImageIndex = 5;
                            tn.SelectedImageIndex = 5;
                            if (IsExport)
                            {
                                if (param[param.Length - 1].Equals("l"))
                                    IsAd = false;
                                if (IsAd)
                                {
                                    string[] newCells = File.ReadAllLines(filename.Replace(".ess", ".era"));
                                    string[] cells = (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".era")) ?
                                        File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".era") : new string[0];
                                    int start = Convert.ToInt32(param[5]);
                                    int end = start - 1;
                                    List<string> current = new List<string>();
                                    while (!newCells[end].Equals(" "))
                                    {
                                        current.Add(newCells[end]);
                                        //File.AppendAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll", newCells[start] + '\n');
                                        end++;
                                    }
                                    newCells = new string[end - start + 1];
                                    current.CopyTo(newCells);
                                    File.AppendAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".era", newCells);
                                    File.AppendAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".era", " " + '\n');
                                    param[5] = (cells.Length + 1).ToString();
                                    tn.Tag = "";
                                    for (int i = 0; i < param.Length; i++)
                                    {
                                        tn.Tag += ' ' + param[i];
                                    }
                                    tn.Tag = tn.Tag.ToString().Substring(1);
                                }
                            }
                        }
                        if (tn.Tag.ToString().Split(' ')[0].Equals("SM"))
                        {
                            tn.ImageIndex = 6;
                            tn.SelectedImageIndex = 6;
                            if (IsExport)
                            {
                                if (param[1].Substring(0, 3).Equals("NEW"))
                                    IsAd = false;
                                if (IsAd)
                                {
                                    string[] newCells = File.ReadAllLines(filename.Replace(".ess", ".smo"));
                                    string[] cells = (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".smo")) ?
                                        File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".smo") : new string[0];
                                    int start = Convert.ToInt32(param[5]);
                                    int end = start - 1;
                                    List<string> current = new List<string>();
                                    while (!newCells[end].Equals(" "))
                                    {
                                        current.Add(newCells[end]);
                                        //File.AppendAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".fll", newCells[start] + '\n');
                                        end++;
                                    }
                                    newCells = new string[end - start + 1];
                                    current.CopyTo(newCells);
                                    File.AppendAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".smo", newCells);
                                    File.AppendAllText(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".smo", " " + '\n');
                                    param[5] = (cells.Length + 1).ToString();
                                    tn.Tag = "";
                                    for (int i = 0; i < param.Length; i++)
                                    {
                                        tn.Tag += ' ' + param[i];
                                    }
                                    tn.Tag = tn.Tag.ToString().Substring(1);
                                }
                            }
                        }
                        #endregion
                        if (tn.Tag.ToString().Split(' ')[0].Equals("CO"))
                        {
                            tn.ImageIndex = 7;
                            tn.SelectedImageIndex = 7;
                        }
                        if (tn.Tag.ToString().Split(' ')[0].Equals("NO"))
                        {
                            tn.ImageIndex = 8;
                            tn.SelectedImageIndex = 8;
                        }
                        tn.ToolTipText = "";
                        if (IsAd)
                        {
                            nodeCollection.Add(tn);
                        }
                    }
                }
                curStr = reader.ReadLine();
                if (old)
                {
                    curStr = ConvertOldToNew(curStr, T, out t, (T != ""));
                    T = t;
                    if (t == "" && curStr != null)
                        curStr = "";
                }
            }
            if (IsExport)
            {
                if (BW_ProcessNodes.IsBusy)
                {
                    BW_ProcessNodes.CancelAsync();
                    return;
                }

                BW_ProcessNodes.RunWorkerAsync();
            }
        }

        private void ReadInterpolation(ref StreamReader reader)
        {
            string curStr;
            string[] split;
            curStr = reader.ReadLine();
            split = curStr.Split(' ');
            CInstruments.CInterpolate.CInt Interp = new CInstruments.CInterpolate.CInt(Storage.Props.Static.PropN[split[0]], Storage);
            Interp.pow = Convert.ToInt32(split[1]);
            Interp.distance = Convert.ToInt32(split[2]);

            curStr = reader.ReadLine();
            while (curStr != "INTERPEND")
            {
                split = curStr.Split('\t');

                Interp.Strings.Add(new CInstruments.CInterpolate.CInt.CString(split[0], Convert.ToInt32(split[1]), Convert.ToInt32(split[2]), Convert.ToInt32(split[3]), Convert.ToInt32(split[4]), Convert.ToSingle(split[5])));

                curStr = reader.ReadLine();
            }

            Storage.Instruments.Interpolate.Interpolates.Add(Interp);
            Storage.Instruments.Interpolate.Process(Storage.Instruments.Interpolate.Interpolates.Count - 1);
        }

        public void WriteEssFile(bool IsSaving)
        {
            if (!Storage.IsInitialized) return;
            EssFile.Dispose();
            if (IsSaving)
                EssFile = new FileStream(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".ess", FileMode.Create, FileAccess.Write);
            else
                EssFile = new FileStream("temp.ess", FileMode.Create, FileAccess.Write);
            EssFileWrite = new StreamWriter(EssFile);

            WriteEssFileBody(TV_boxes.Nodes, ref EssFileWrite);

            EssFileWrite.Flush();
            EssFileWrite.Dispose();

        }

        private void WriteEssFileBody(TreeNodeCollection nodeCollection, ref StreamWriter writer)
        {
            foreach (TreeNode node in nodeCollection)
            {
                if (node.Nodes.Count == 0)
                    if (!node.Tag.ToString().Contains("INTE"))
                        writer.WriteLine(node.Checked + "\t" + node.Text + "\t" + node.Tag);
                    else
                    {
                        // Save Interpolation
                        int Index = Convert.ToInt32(node.Tag.ToString().Split(' ')[1]);
                        writer.WriteLine(node.Checked + "\t" + node.Text + "\tINTERPOLATION\r\n" + Storage.Instruments.Interpolate.Interpolates[Index].Property.Name + " " + Storage.Instruments.Interpolate.Interpolates[Index].pow + " " + Storage.Instruments.Interpolate.Interpolates[Index].distance);
                        foreach (CInstruments.CInterpolate.CInt.CString str in Storage.Instruments.Interpolate.Interpolates[Index].Strings)
                            writer.WriteLine(str.comment + "\t" + str.i + "\t" + str.j + "\t" + str.k1 + "\t" + str.k2 + "\t" + str.mult);
                        writer.WriteLine("INTERPEND");
                    }
                else
                {
                    writer.WriteLine(node.Checked + "\t" + node.Text + "\t" + node.Tag);
                    WriteEssFileBody(node.Nodes, ref writer);
                    writer.WriteLine(node.Checked + "\t" + node.Text + "\t" + "endgroup");
                }
            }
        }

        private void SaveEditors(object sender, EventArgs e)
        {
            WriteEssFile(true);
            Properties.Settings.Default.Save();
        }
        #endregion
        #endregion

        #region DrawLists
        /// <summary>
        /// Обновляет DrawList для Map-окна
        /// Исполнять при изменении свойства/типа карты
        /// </summary>
        public void UpdateDL_Map()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled) return;
            int x = 0, y = 0;
            GL.NewList(hDLMap, ListMode.Compile);
            #region draw cells
            GL.Begin(PrimitiveType.Triangles);
            for (x = 0; x < Storage.GridInfo.NI; x++)
                for (y = 0; y < Storage.GridInfo.NJ; y++)
                    if (!float.IsNaN(Storage.Vizualization.Map.Value[x, y]))
                    {
                        GL.Color4(Storage.Vizualization.Map.Color[x, y]);
                        GL.Vertex2(Storage.GridInfo.coordX(x, y, 0), Storage.GridInfo.coordY(x, y, 0));
                        GL.Vertex2(Storage.GridInfo.coordX(x + 1, y, 0), Storage.GridInfo.coordY(x + 1, y, 0));
                        GL.Vertex2(Storage.GridInfo.coordX(x, y + 1, 0), Storage.GridInfo.coordY(x, y + 1, 0));
                        GL.Vertex2(Storage.GridInfo.coordX(x + 1, y, 0), Storage.GridInfo.coordY(x + 1, y, 0));
                        GL.Vertex2(Storage.GridInfo.coordX(x, y + 1, 0), Storage.GridInfo.coordY(x, y + 1, 0));
                        GL.Vertex2(Storage.GridInfo.coordX(x + 1, y + 1, 0), Storage.GridInfo.coordY(x + 1, y + 1, 0));
                    }
            GL.End();
            #endregion
            #region draw borders
            if (Storage.Vizualization.IsBordered)
            {
                GL.LineWidth(1f);
                if (!Storage.Vizualization.BlackBack) GL.Color3(Color.Black); else GL.Color3(Color.WhiteSmoke);
                GL.Begin(PrimitiveType.Lines);
                for (x = 0; x < Storage.GridInfo.NI; x++)
                    for (y = 0; y < Storage.GridInfo.NJ; y++)
                        if (!double.IsNaN(Storage.Vizualization.Map.Value[x, y]))
                        {
                            GL.Vertex2(Storage.GridInfo.coordX(x, y, 0), Storage.GridInfo.coordY(x, y, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x + 1, y, 0), Storage.GridInfo.coordY(x + 1, y, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x + 1, y, 0), Storage.GridInfo.coordY(x + 1, y, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x + 1, y + 1, 0), Storage.GridInfo.coordY(x + 1, y + 1, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x + 1, y + 1, 0), Storage.GridInfo.coordY(x + 1, y + 1, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x, y + 1, 0), Storage.GridInfo.coordY(x, y + 1, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x, y + 1, 0), Storage.GridInfo.coordY(x, y + 1, 0));
                            GL.Vertex2(Storage.GridInfo.coordX(x, y, 0), Storage.GridInfo.coordY(x, y, 0));
                        }
                GL.End();
            }
            #endregion
            # region draw NNC
            GL.Color3(Color.Green);
            GL.LineWidth(4.0f);
            if (drawNNC && Storage.GridInfo.NNClist.Count > 0)
                foreach (CStorage.CGridInfo.СNNC NNC in Storage.GridInfo.NNClist)
                    if ((NNC.K1 >= Storage.Vizualization.KRange[0] && NNC.K1 <= Storage.Vizualization.KRange[1]) || (NNC.K2 >= Storage.Vizualization.KRange[0] && NNC.K2 <= Storage.Vizualization.KRange[1]))
                    {
                        GL.Begin(PrimitiveType.LineStrip);

                        double xw, yw;
                        xw = Storage.Cell.CenterX(NNC.I1, NNC.J1, 0);
                        yw = Storage.Cell.CenterY(NNC.I1, NNC.J1, 0);
                        GL.Vertex2(xw, yw);

                        xw = Storage.Cell.CenterX(NNC.I2, NNC.J2, 0);
                        yw = Storage.Cell.CenterY(NNC.I2, NNC.J2, 0);
                        GL.Vertex2(xw, yw);

                        GL.End();
                    }
            #endregion
            #region trajectories
            if (show_trajectory)
            {
                GL.Color3(Color.Black);
                GL.LineWidth(2.0f);
                foreach (CStorage.CWell well in Storage.Wells)
                {
                    if (well.trajectory != null)
                    {
                        GL.Begin(PrimitiveType.LineStrip);
                        foreach (CStorage.tXYZ point in well.trajectory)
                        {
                            //if (point.Z >= Storage.GridInfo.zcorn(0, 0, Storage.Vizualization.KRange[0]) & point.Z <= Storage.GridInfo.zcorn(0, 0, Storage.Vizualization.KRange[1]))
                            GL.Vertex2(point.X, -1 * point.Y);
                        }
                        GL.End();
                    }
                }
            }
            #endregion
            GL.EndList();
            UpdateDL_Wells();
        }

        public void UpdateDL_Wells()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled) return;
            GL.NewList(hDLWells, ListMode.Compile);

            #region draw wells
            if (Storage.WellsByStep == null)
            {
                GL.EndList();
                return;
            }

            if (Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells != null)
            {
                GL.Color3(Color.Black);
                GL.LineWidth(4.0f);
                foreach (CStorage.CWell well in Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells)
                    if (well.Connections != null)
                    {
                        if (!well.InFilter) continue;

                        GL.Begin(PrimitiveType.LineStrip);
                        double xw, yw;
                        foreach (CStorage.CWell.Connection con in well.Connections)
                            if (con.K >= Storage.Vizualization.KRange[0] && con.K <= Storage.Vizualization.KRange[1])
                            {
                                xw = Storage.Cell.CenterX(con.I, con.J, 0);
                                yw = Storage.Cell.CenterY(con.I, con.J, 0);
                                GL.Vertex2(xw, yw);
                            }
                        GL.End();
                    }
                GL.PointSize(8.0f);
                GL.Begin(PrimitiveType.Points);
                foreach (CStorage.CWell well in Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells)
                    if (well.Connections != null)
                    {
                        if (!well.InFilter) continue;

                        double xw, yw;
                        foreach (CStorage.CWell.Connection con in well.Connections)
                            if (con.K >= Storage.Vizualization.KRange[0] && con.K <= Storage.Vizualization.KRange[1])
                            {
                                xw = Storage.Cell.CenterX(con.I, con.J, 0);
                                yw = Storage.Cell.CenterY(con.I, con.J, 0);
                                GL.Vertex2(xw, yw);
                            }
                    }
                GL.End();
                //GL.PointSize((float)(4.0f / Storage.Vizualization.ZoomMap));
                GL.PointSize((4.0f));
                GL.Begin(PrimitiveType.Points);
                foreach (CStorage.CWell well in Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells)
                    if (well.Connections != null)
                    {
                        double xw, yw;
                        foreach (CStorage.CWell.Connection con in well.Connections)
                        {
                            if (!well.InFilter) continue;

                            if (con.K >= Storage.Vizualization.KRange[0] && con.K <= Storage.Vizualization.KRange[1])
                            {
                                if (well.Type == 1)
                                    GL.Color3(Color.Red);
                                if (well.Type == 3)
                                    GL.Color3(Color.Cyan);
                                if (well.Type == 4)
                                    GL.Color3(Color.Green);
                                if (!well.IsOpened)
                                    GL.Color3(Color.Gray);
                                xw = Storage.Cell.CenterX(con.I, con.J, 0);
                                yw = Storage.Cell.CenterY(con.I, con.J, 0);
                                GL.Vertex2(xw, yw);
                            }
                        }
                    }
                GL.End();
            }
            #endregion

            GL.EndList();
        }

        /// <summary>
        /// Перекрестие IJ
        /// </summary>
        public void UpdateDL_Cross()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled) return;
            GL.NewList(hDLCross, ListMode.Compile);

            GL.LineWidth(3);

            GL.Color4(1, 0, 0, 0.5);
            GL.Begin(PrimitiveType.LineStrip);
            for (int x = -Storage.Vizualization.IJRange; x <= Storage.Vizualization.IJRange; x++)
                if ((Storage.SelectedI + x) >= 0 && (Storage.SelectedI + x) < Storage.GridInfo.NI)
                {
                    GL.Vertex2(Storage.Cell.CenterX(Storage.SelectedI + x, Storage.SelectedJ), Storage.Cell.CenterY(Storage.SelectedI + x, Storage.SelectedJ));
                }
            GL.End();

            GL.Color4(0, 0, 1, 0.5);
            GL.Begin(PrimitiveType.LineStrip);
            for (int x = -Storage.Vizualization.IJRange; x <= Storage.Vizualization.IJRange; x++)
                if ((Storage.SelectedJ + x) >= 0 && (Storage.SelectedJ + x) < Storage.GridInfo.NJ)
                {
                    GL.Vertex2(Storage.Cell.CenterX(Storage.SelectedI, Storage.SelectedJ + x), Storage.Cell.CenterY(Storage.SelectedI, Storage.SelectedJ + x));
                }
            GL.End();
            GL.EndList();
        }

        public void UpdateTextMap()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled || !Properties.Settings.Default.DrawWellNames) return;
            if (Storage.Wells == null) return;

            #region Scale
            double dx = (Storage.Vizualization.xmax - Storage.Vizualization.xmin);
            double dy = (Storage.Vizualization.ymax - Storage.Vizualization.ymin);
            double scale;

            if (glc_map.Width / dx > glc_map.Height / dy)
            {
                //scale = (double)(1) / (glc_map.Width) * dy * ratio * Storage.Vizualization.ZoomMap;
                scale = (double)(1) / (glc_map.Height) * dy * Storage.Vizualization.ZoomMap;
            }
            else
            {
                scale = (double)(1) / (glc_map.Width) * dx * Storage.Vizualization.ZoomMap;
                //scale = (double)(1) / (glc_map.Height) * dx / ratio * Storage.Vizualization.ZoomMap;
            }
            #endregion
            GL.PushMatrix();
            GL.Color4(Color.Black);
            GL.Enable(EnableCap.Texture2D);

            foreach (CStorage.CWell well in Storage.Wells)
            {
                if (!well.InFilter) continue;

                if (well.texHandle == 0) well.texHandle = GenTexture(well.Name);
                double xw, yw;
                xw = Storage.Cell.CenterX(well.Connections[0].I, well.Connections[0].J, 0) + 0 * scale;
                yw = Storage.Cell.CenterY(well.Connections[0].I, well.Connections[0].J, 0) + 0 * scale;

                GL.BindTexture(TextureTarget.Texture2D, well.texHandle);

                GL.Begin(PrimitiveType.Quads);
                GL.TexCoord2(Properties.Settings.Default.InvertX ? 1.0 : 0.0, Properties.Settings.Default.InvertY ? 0.0 : 1.0); GL.Vertex2(xw, yw);
                GL.TexCoord2(Properties.Settings.Default.InvertX ? 0.0 : 1.0, Properties.Settings.Default.InvertY ? 0.0 : 1.0); GL.Vertex2(xw + well.Name.Length * (int)font.Size * scale + 2, yw);
                GL.TexCoord2(Properties.Settings.Default.InvertX ? 0.0 : 1.0, Properties.Settings.Default.InvertY ? 1.0 : 0.0); GL.Vertex2(xw + well.Name.Length * (int)font.Size * scale + 2, yw + font.Height * scale + 2);
                GL.TexCoord2(Properties.Settings.Default.InvertX ? 1.0 : 0.0, Properties.Settings.Default.InvertY ? 1.0 : 0.0); GL.Vertex2(xw, yw + font.Height * scale + 2);
                GL.End();
            }
            //GL.Enable(EnableCap.Blend);
            GL.Disable(EnableCap.Texture2D);
            GL.PopMatrix();
            //GL.BlendEquation(BlendEquationMode.FuncAdd);
        }

        /// <summary>
        /// Обновляет DrawList для IntersectionI-окна
        /// Исполнять при изменении свойства/разреза
        /// </summary>
        public void UpdateDL_InterI()
        {
            if (!_loaded_intI || !Storage.IsInitialized || !glc_intersectionI.Enabled) return;

            int xxx = Math.Max(0, Storage.SelectedI - Storage.Vizualization.IJRange);
            xxx = Math.Min(xxx, Storage.GridInfo.NI - 1);

            double zmin = Storage.GridInfo.zcorn(xxx * 2, Storage.SelectedJ * 2, Storage.Vizualization.KRange[0] * 2);
            double zmax = Storage.GridInfo.zcorn(xxx * 2, Storage.SelectedJ * 2, Storage.Vizualization.KRange[1] * 2 + 1);
            double Zmin = Storage.GridInfo.zcorn(xxx * 2, Storage.SelectedJ * 2, 0);
            double Zmax = Storage.GridInfo.zcorn(xxx * 2, Storage.SelectedJ * 2, (Storage.GridInfo.NK - 1) * 2 + 1);

            for (int xx = Storage.SelectedI - Storage.Vizualization.IJRange; xx <= Storage.SelectedI + Storage.Vizualization.IJRange; xx++)
                if (xx >= 0 && xx < Storage.GridInfo.NI)
                {
                    if (zmin > Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, Storage.Vizualization.KRange[0] * 2))
                        zmin = Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, Storage.Vizualization.KRange[0] * 2);
                    if (zmax < Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, Storage.Vizualization.KRange[1] * 2 + 1))
                        zmax = Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, Storage.Vizualization.KRange[1] * 2 + 1);
                    if (Zmin > Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, 0))
                        Zmin = Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, 0);
                    if (Zmax < Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, (Storage.GridInfo.NK - 1) * 2 + 1))
                        Zmax = Storage.GridInfo.zcorn(xx * 2, Storage.SelectedJ * 2, (Storage.GridInfo.NK - 1) * 2 + 1);
                }

            double delta = zmax - zmin;
            if (KRange)
            {
                Ai = (Zmax - Zmin) / delta;
                Bi = Zmin - Ai * zmin;
            }
            else
            {
                Ai = 1;
                Bi = 0;
            }

            Storage.Vizualization.Intersection.makeCurrent();

            GL.NewList(hDLInteI, ListMode.Compile);

            #region cells
            GL.Begin(PrimitiveType.Triangles);

            for (int x = Storage.SelectedI - Storage.Vizualization.IJRange; x <= Storage.SelectedI + Storage.Vizualization.IJRange; x++)
                if (x >= 0 && x < Storage.GridInfo.NI)
                {

                    for (int z = K1; z <= K2; z++)
                    {
                        if ((Storage.GridInfo.actnum[x, Storage.SelectedJ, z]) != 0)
                        {
                            if (Storage.FilterNum != -1)
                                if (!Storage.Filters[Storage.FilterNum].Filtered[x, Storage.SelectedJ, z])
                                    continue;
                            double x00, x01, x10, x11, z00, z01, z10, z11;
                            x00 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI);
                            x01 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI + 1);
                            x10 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI);
                            x11 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI + 1);
                            z00 = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, z * 2);
                            z01 = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, z * 2);
                            z10 = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, z * 2 + 1);
                            z11 = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, z * 2 + 1);

                            z00 = Ai * z00 + Bi;
                            z01 = Ai * z01 + Bi;
                            z10 = Ai * z10 + Bi;
                            z11 = Ai * z11 + Bi;

                            //GL.Color3(Storage.GetColor(x, Storage.SelectedJ, z));
                            GL.Color4(Storage.Vizualization.Intersection.GetColor(x, Storage.SelectedJ, z));
                            GL.Vertex2(x00, z00);
                            GL.Vertex2(x01, z01);
                            GL.Vertex2(x10, z10);
                            GL.Vertex2(x01, z01);
                            GL.Vertex2(x10, z10);
                            GL.Vertex2(x11, z11);
                        }
                    }
                }
            GL.End();
            #endregion
            #region borders
            if (Storage.Vizualization.IsBordered)
            {
                if (!Storage.Vizualization.BlackBack) GL.Color3(Color.Black); else GL.Color3(Color.WhiteSmoke);
                GL.LineWidth(1f);

                for (int x = Storage.SelectedI - Storage.Vizualization.IJRange; x <= Storage.SelectedI + Storage.Vizualization.IJRange; x++)
                    if (x >= 0 && x < Storage.GridInfo.NI)
                    {
                        for (int z = K1; z <= K2; z++)
                        {
                            if (Storage.GridInfo.actnum[x, Storage.SelectedJ, z] != 0)
                            {
                                if (Storage.FilterNum != -1)
                                    if (!Storage.Filters[Storage.FilterNum].Filtered[x, Storage.SelectedJ, z])
                                        continue;
                                double x00, x01, x10, x11, z00, z01, z10, z11;

                                x00 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI);
                                x01 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI + 1);
                                x10 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI);
                                x11 = Storage.GridInfo.CellSizeI * (x - Storage.SelectedI + 1);
                                z00 = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, z * 2);
                                z01 = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, z * 2);
                                z10 = Storage.GridInfo.zcorn(x * 2, Storage.SelectedJ * 2, z * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(x * 2 + 1, Storage.SelectedJ * 2, z * 2 + 1);

                                z00 = Ai * z00 + Bi;
                                z01 = Ai * z01 + Bi;
                                z10 = Ai * z10 + Bi;
                                z11 = Ai * z11 + Bi;

                                GL.Begin(PrimitiveType.LineStrip);
                                GL.Vertex2(x00, z00);
                                GL.Vertex2(x01, z01);
                                GL.Vertex2(x11, z11);
                                GL.Vertex2(x10, z10);
                                GL.Vertex2(x00, z00);
                                GL.End();
                            }
                        }
                    }
            }
            #endregion
            #region wells
            if (Storage.WellsByStep == null)
            {
            }
            else
                if (Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells != null)
                {

                    foreach (CStorage.CWell well in Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells)
                        if (well.Connections != null)
                        {
                            if (!well.InFilter) continue;

                            #region Line
                            if (Storage.Vizualization.BlackBack) GL.Color3(Color.White); else GL.Color3(Color.Black);
                            GL.LineWidth(3.0f);
                            GL.Begin(PrimitiveType.LineStrip);

                            foreach (CStorage.CWell.Connection con in well.Connections)
                                if (con.J == Storage.SelectedJ)
                                {
                                    double xw, yw;
                                    double x00, x01, x10, x11, z00, z01, z10, z11;
                                    x00 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI);
                                    x01 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI + 1);
                                    x10 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI);
                                    x11 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI + 1);
                                    z00 = Storage.GridInfo.zcorn(con.I * 2, con.J * 2, con.K * 2);
                                    z01 = Storage.GridInfo.zcorn(con.I * 2 + 1, con.J * 2, con.K * 2);
                                    z10 = Storage.GridInfo.zcorn(con.I * 2, con.J * 2, con.K * 2 + 1);
                                    z11 = Storage.GridInfo.zcorn(con.I * 2 + 1, con.J * 2, con.K * 2 + 1);

                                    z00 = Ai * z00 + Bi;
                                    z01 = Ai * z01 + Bi;
                                    z10 = Ai * z10 + Bi;
                                    z11 = Ai * z11 + Bi;

                                    xw = (x00 + x01 + x10 + x11) * 0.25;
                                    yw = (z00 + z01 + z10 + z11) * 0.25;

                                    GL.Vertex2(xw, yw);
                                }
                            GL.End();
                            #endregion
                            #region black dot
                            foreach (CStorage.CWell.Connection con in well.Connections)
                                if (con.J == Storage.SelectedJ)
                                {

                                    double xw, yw;
                                    double x00, x01, x10, x11, z00, z01, z10, z11;
                                    x00 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI);
                                    x01 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI + 1);
                                    x10 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI);
                                    x11 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI + 1);
                                    z00 = Storage.GridInfo.zcorn(con.I * 2, con.J * 2, con.K * 2);
                                    z01 = Storage.GridInfo.zcorn(con.I * 2 + 1, con.J * 2, con.K * 2);
                                    z10 = Storage.GridInfo.zcorn(con.I * 2, con.J * 2, con.K * 2 + 1);
                                    z11 = Storage.GridInfo.zcorn(con.I * 2 + 1, con.J * 2, con.K * 2 + 1);

                                    z00 = Ai * z00 + Bi;
                                    z01 = Ai * z01 + Bi;
                                    z10 = Ai * z10 + Bi;
                                    z11 = Ai * z11 + Bi;

                                    xw = (x00 + x01 + x10 + x11) * 0.25;
                                    yw = (z00 + z01 + z10 + z11) * 0.25;

                                    GL.Color3(Color.Black);
                                    GL.PointSize(8.0f);
                                    GL.Begin(PrimitiveType.Points);
                                    GL.Vertex2(xw, yw);
                                    GL.End();
                                }
                            #endregion
                            #region white dot
                            foreach (CStorage.CWell.Connection con in well.Connections)
                                if (con.J == Storage.SelectedJ)
                                {
                                    if (well.Type == 1)
                                        GL.Color3(Color.Red);
                                    if (well.Type == 3)
                                        GL.Color3(Color.Cyan);
                                    if (well.Type == 4)
                                        GL.Color3(Color.Green);
                                    if (!con.Open)
                                        GL.Color3(Color.Gray);

                                    double xw, yw;
                                    double x00, x01, x10, x11, z00, z01, z10, z11;
                                    x00 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI);
                                    x01 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI + 1);
                                    x10 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI);
                                    x11 = Storage.GridInfo.CellSizeI * (con.I - Storage.SelectedI + 1);
                                    z00 = Storage.GridInfo.zcorn(con.I * 2, con.J * 2, con.K * 2);
                                    z01 = Storage.GridInfo.zcorn(con.I * 2 + 1, con.J * 2, con.K * 2);
                                    z10 = Storage.GridInfo.zcorn(con.I * 2, con.J * 2, con.K * 2 + 1);
                                    z11 = Storage.GridInfo.zcorn(con.I * 2 + 1, con.J * 2, con.K * 2 + 1);

                                    z00 = Ai * z00 + Bi;
                                    z01 = Ai * z01 + Bi;
                                    z10 = Ai * z10 + Bi;
                                    z11 = Ai * z11 + Bi;

                                    xw = (x00 + x01 + x10 + x11) * 0.25;
                                    yw = (z00 + z01 + z10 + z11) * 0.25;

                                    //GL.Color3(Color.White);
                                    GL.PointSize(3.0f);
                                    GL.Begin(PrimitiveType.Points);
                                    GL.Vertex2(xw, yw);
                                    GL.End();
                                }

                            #endregion
                        }
                }
            #endregion
            #region NNC
            if (drawNNC && Storage.GridInfo.NNClist.Count > 0)
            {
                GL.Color3(Color.Green);
                GL.LineWidth(2.0f);
                foreach (CStorage.CGridInfo.СNNC NNC in Storage.GridInfo.NNClist)
                    if (NNC.I1 >= Storage.SelectedI - Storage.Vizualization.IJRange && NNC.I1 <= Storage.SelectedI + Storage.Vizualization.IJRange && NNC.I2 >= Storage.SelectedI - Storage.Vizualization.IJRange && NNC.I2 <= Storage.SelectedI + Storage.Vizualization.IJRange && NNC.J1 == Storage.SelectedJ && NNC.J2 == Storage.SelectedJ)
                    {
                        GL.Begin(PrimitiveType.LineStrip);

                        double xw, yw;
                        xw = Storage.GridInfo.CellSizeI * (NNC.I1 - Storage.SelectedI) + Storage.GridInfo.CellSizeI * 0.5;
                        yw = 0.5 * (Storage.GridInfo.zcorn(NNC.I1 * 2, NNC.J1 * 2, NNC.K1 * 2 + 1) + Storage.GridInfo.zcorn(NNC.I1 * 2, NNC.J1 * 2, NNC.K1 * 2));
                        yw = Ai * yw + Bi;
                        GL.Vertex2(xw, yw);

                        xw = Storage.GridInfo.CellSizeI * (NNC.I2 - Storage.SelectedI) + Storage.GridInfo.CellSizeI * 0.5;
                        yw = 0.5 * (Storage.GridInfo.zcorn(NNC.I2 * 2, NNC.J2 * 2, NNC.K2 * 2 + 1) + Storage.GridInfo.zcorn(NNC.I2 * 2, NNC.J2 * 2, NNC.K2 * 2));
                        yw = Ai * yw + Bi;
                        GL.Vertex2(xw, yw);

                        GL.End();
                    }
            }
            #endregion
            #region trajectories
            if (show_trajectory)
            {
                foreach (CStorage.CWell well in Storage.Wells)
                {
                    if (well.trajectory != null)
                    {
                        GL.Color3(Color.Black);
                        GL.LineWidth(2.0f);
                        GL.Begin(PrimitiveType.LineStrip);
                        foreach (CStorage.tXYZ point in well.trajectory)
                        {
                            if (point.Z * Ai + Bi < zmax & point.Z * Ai + Bi > zmin)
                            {
                                double x = 0;
                                if (point.X > Storage.GridInfo.coordX(Math.Max(Storage.SelectedI - Storage.Vizualization.IJRange, 0), Storage.SelectedJ, K1) &
                                    point.X < Storage.GridInfo.coordX(Math.Min(Storage.SelectedI + Storage.Vizualization.IJRange, Storage.GridInfo.NI - 1), Storage.SelectedJ, K1) &
                                    Math.Abs(point.Y + Storage.GridInfo.coordY(Storage.SelectedI, Storage.SelectedJ, K1)) < Storage.GridInfo.CellSizeJ)
                                {
                                    x = Storage.GridInfo.coordX(well.Connections[0].I, Storage.SelectedJ, Storage.Vizualization.KRange[0]);
                                    x = (Storage.Vizualization.InvertX) ? x + point.X : x - point.X;
                                    GL.Vertex2(-1 * x, point.Z * Ai + Bi);
                                }
                            }
                        }
                        GL.End();
                    }
                }
            }
            #endregion

            GL.EndList();

        }

        public void updateDL_SlI()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled || Storage.Streamlines.Lines == null || Storage.Streamlines.Lines.Count == 0) return;

            GL.NewList(hDLSlI, ListMode.Compile);
            if (Storage.Streamlines.Lines.Count != 0)
            {
                foreach (CStorage.CStreamline.CLine line in Storage.Streamlines.Lines)
                {
                    for (int i = 0; i < line.Points.Count - 1; i++)
                    {
                        CStorage.CStreamline.CLine.CPoint point = line.Points[i];
                        CStorage.CStreamline.CLine.CPoint nextpoint = line.Points[i + 1];
                        if (point.Index.i >= (Storage.SelectedI - Storage.Vizualization.IJRange) && point.Index.i <= (Storage.SelectedI + Storage.Vizualization.IJRange) && point.Index.j == Storage.SelectedJ && point.Index.k >= K1 && point.Index.k <= K2)
                            if (nextpoint.Index.i >= (Storage.SelectedI - Storage.Vizualization.IJRange) && nextpoint.Index.i <= (Storage.SelectedI + Storage.Vizualization.IJRange) && nextpoint.Index.j == Storage.SelectedJ && nextpoint.Index.k >= K1 && nextpoint.Index.k <= K2)
                            {
                                double x00, x01, x10, x11, z00, z01, z10, z11;
                                x00 = Storage.GridInfo.CellSizeI * (point.Index.i - Storage.SelectedI);
                                x01 = Storage.GridInfo.CellSizeI * (point.Index.i - Storage.SelectedI + 1);
                                x10 = Storage.GridInfo.CellSizeI * (point.Index.i - Storage.SelectedI);
                                x11 = Storage.GridInfo.CellSizeI * (point.Index.i - Storage.SelectedI + 1);

                                z00 = Storage.GridInfo.zcorn(point.Index.i * 2, Storage.SelectedJ * 2, point.Index.k * 2);
                                z10 = Storage.GridInfo.zcorn(point.Index.i * 2 + 1, Storage.SelectedJ * 2, point.Index.k * 2);
                                z01 = Storage.GridInfo.zcorn(point.Index.i * 2, Storage.SelectedJ * 2, point.Index.k * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(point.Index.i * 2 + 1, Storage.SelectedJ * 2, point.Index.k * 2 + 1);

                                z00 = Ai * z00 + Bi;
                                z01 = Ai * z01 + Bi;
                                z10 = Ai * z10 + Bi;
                                z11 = Ai * z11 + Bi;

                                double xx00, xx01, xx10, xx11, zz00, zz01, zz10, zz11;
                                xx00 = Storage.GridInfo.CellSizeI * (nextpoint.Index.i - Storage.SelectedI);
                                xx01 = Storage.GridInfo.CellSizeI * (nextpoint.Index.i - Storage.SelectedI + 1);
                                xx10 = Storage.GridInfo.CellSizeI * (nextpoint.Index.i - Storage.SelectedI);
                                xx11 = Storage.GridInfo.CellSizeI * (nextpoint.Index.i - Storage.SelectedI + 1);
                                zz00 = Storage.GridInfo.zcorn(nextpoint.Index.i * 2, Storage.SelectedJ * 2, nextpoint.Index.k * 2);
                                zz10 = Storage.GridInfo.zcorn(nextpoint.Index.i * 2 + 1, Storage.SelectedJ * 2, nextpoint.Index.k * 2);
                                zz01 = Storage.GridInfo.zcorn(nextpoint.Index.i * 2, Storage.SelectedJ * 2, nextpoint.Index.k * 2 + 1);
                                zz11 = Storage.GridInfo.zcorn(nextpoint.Index.i * 2 + 1, Storage.SelectedJ * 2, nextpoint.Index.k * 2 + 1);

                                zz00 = Ai * zz00 + Bi;
                                zz01 = Ai * zz01 + Bi;
                                zz10 = Ai * zz10 + Bi;
                                zz11 = Ai * zz11 + Bi;

                                double al = nextpoint.Coords.a;
                                double ga = nextpoint.Coords.c;

                                double xa0 = x00 + point.Coords.a * (x01 - x00);
                                double xa1 = xx00 + al * (xx01 - xx00);
                                double za0 = (1 - point.Coords.a) * (1 - point.Coords.c) * z00 + (point.Coords.a) * (1 - point.Coords.c) * z10 + (1 - point.Coords.a) * (point.Coords.c) * z01 + (point.Coords.a) * (point.Coords.c) * z11;
                                double za1 = (1 - al) * (1 - ga) * zz00 + (al) * (1 - ga) * zz10 + (1 - al) * (ga) * zz01 + (al) * (ga) * zz11;

                                GL.LineWidth(1);
                                GL.Color4(line.color);
                                GL.Begin(PrimitiveType.Lines);
                                GL.Vertex2(xa0, za0);
                                GL.Vertex2(xa1, za1);
                                GL.End();

                                GL.LineWidth(3);
                                GL.Color4(Color.Black);
                                GL.Begin(PrimitiveType.Points);
                                GL.Vertex2(xa0, za0);
                                GL.Vertex2(xa1, za1);
                                GL.End();
                            }
                    }
                }
            }
            GL.EndList();
        }

        public void updateDL_SlJ()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled || Storage.Streamlines.Lines == null || Storage.Streamlines.Lines.Count == 0) return;

            GL.NewList(hDLSlJ, ListMode.Compile);
            if (Storage.Streamlines.Lines.Count != 0)
            {
                foreach (CStorage.CStreamline.CLine line in Storage.Streamlines.Lines)
                {
                    for (int i = 0; i < line.Points.Count - 1; i++)
                    {
                        CStorage.CStreamline.CLine.CPoint point = line.Points[i];
                        CStorage.CStreamline.CLine.CPoint nextpoint = line.Points[i + 1];
                        if (point.Index.i == Storage.SelectedI && point.Index.j > (Storage.SelectedJ - Storage.Vizualization.IJRange) && point.Index.j < (Storage.SelectedJ + Storage.Vizualization.IJRange) && point.Index.k >= K1 && point.Index.k <= K2)
                            if (nextpoint.Index.i == Storage.SelectedI && nextpoint.Index.j > (Storage.SelectedJ - Storage.Vizualization.IJRange) && nextpoint.Index.j < (Storage.SelectedJ + Storage.Vizualization.IJRange) && nextpoint.Index.k >= K1 && nextpoint.Index.k <= K2)
                            {
                                double x00, x01, x10, x11, z00, z01, z10, z11;
                                x00 = Storage.GridInfo.CellSizeJ * (point.Index.j - Storage.SelectedJ);
                                x01 = Storage.GridInfo.CellSizeJ * (point.Index.j - Storage.SelectedJ + 1);
                                x10 = Storage.GridInfo.CellSizeJ * (point.Index.j - Storage.SelectedJ);
                                x11 = Storage.GridInfo.CellSizeJ * (point.Index.j - Storage.SelectedJ + 1);
                                z00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, point.Index.j * 2, point.Index.k * 2);
                                z10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, point.Index.j * 2 + 1, point.Index.k * 2);
                                z01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, point.Index.j * 2, point.Index.k * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, point.Index.j * 2 + 1, point.Index.k * 2 + 1);

                                z00 = Aj * z00 + Bj;
                                z01 = Aj * z01 + Bj;
                                z10 = Aj * z10 + Bj;
                                z11 = Aj * z11 + Bj;

                                double xx00, xx01, xx10, xx11, zz00, zz01, zz10, zz11;
                                xx00 = Storage.GridInfo.CellSizeJ * (nextpoint.Index.j - Storage.SelectedJ);
                                xx01 = Storage.GridInfo.CellSizeJ * (nextpoint.Index.j - Storage.SelectedJ + 1);
                                xx10 = Storage.GridInfo.CellSizeJ * (nextpoint.Index.j - Storage.SelectedJ);
                                xx11 = Storage.GridInfo.CellSizeJ * (nextpoint.Index.j - Storage.SelectedJ + 1);
                                zz00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, nextpoint.Index.j * 2, nextpoint.Index.k * 2);
                                zz10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, nextpoint.Index.j * 2 + 1, nextpoint.Index.k * 2);
                                zz01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, nextpoint.Index.j * 2, nextpoint.Index.k * 2 + 1);
                                zz11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, nextpoint.Index.j * 2 + 1, nextpoint.Index.k * 2 + 1);

                                zz00 = Aj * zz00 + Bj;
                                zz01 = Aj * zz01 + Bj;
                                zz10 = Aj * zz10 + Bj;
                                zz11 = Aj * zz11 + Bj;

                                double al = nextpoint.Coords.b;
                                double ga = nextpoint.Coords.c;

                                double xa0 = x00 + point.Coords.b * (x01 - x00);
                                double xa1 = xx00 + al * (xx01 - xx00);
                                double za0 = (1 - point.Coords.b) * (1 - point.Coords.c) * z00 + (point.Coords.b) * (1 - point.Coords.c) * z10 + (1 - point.Coords.b) * (point.Coords.c) * z01 + (point.Coords.b) * (point.Coords.c) * z11;
                                double za1 = (1 - al) * (1 - ga) * zz00 + (al) * (1 - ga) * zz10 + (1 - al) * (ga) * zz01 + (al) * (ga) * zz11;


                                GL.LineWidth(1);
                                GL.Color4(line.color);
                                GL.Begin(PrimitiveType.Lines);
                                GL.Vertex2(xa0, za0);
                                GL.Vertex2(xa1, za1);
                                GL.End();

                                GL.LineWidth(3);
                                GL.Color4(Color.Black);
                                GL.Begin(PrimitiveType.Points);
                                GL.Vertex2(xa0, za0);
                                GL.Vertex2(xa1, za1);
                                GL.End();
                            }
                    }
                }
            }
            GL.EndList();
        }

        /// <summary>
        /// Обновляет DrawList для IntersectionJ-окна
        /// Исполнять при изменении свойства/разреза
        /// </summary>
        public void UpdateDL_InterJ()
        {
            if (!_loaded_intI || !Storage.IsInitialized || !glc_intersectionJ.Enabled) return;
            Storage.Vizualization.Intersection.makeCurrent();

            GL.NewList(hDLInteJ, ListMode.Compile);

            int xxx = Math.Max(0, Storage.SelectedJ - Storage.Vizualization.IJRange);
            xxx = Math.Min(xxx, Storage.GridInfo.NJ - 1);

            double zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xxx * 2, Storage.Vizualization.KRange[0] * 2);
            double zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xxx * 2, Storage.Vizualization.KRange[1] * 2 + 1);
            double Zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xxx * 2, 0);
            double Zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xxx * 2, (Storage.GridInfo.NK - 1) * 2 + 1);

            for (int xx = Storage.SelectedJ - Storage.Vizualization.IJRange; xx <= Storage.SelectedJ + Storage.Vizualization.IJRange; xx++)
                if (xx >= 0 && xx < Storage.GridInfo.NJ)
                {
                    if (zmin > Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, Storage.Vizualization.KRange[0] * 2))
                        zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, Storage.Vizualization.KRange[0] * 2);
                    if (zmax < Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, Storage.Vizualization.KRange[1] * 2 + 1))
                        zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, Storage.Vizualization.KRange[1] * 2 + 1);
                    if (Zmin > Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, 0))
                        Zmin = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, 0);
                    if (Zmax < Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, (Storage.GridInfo.NK - 1) * 2 + 1))
                        Zmax = Storage.GridInfo.zcorn(Storage.SelectedI * 2, xx * 2, (Storage.GridInfo.NK - 1) * 2 + 1);
                }

            double delta = zmax - zmin;
            if (KRange)
            {
                Aj = (Zmax - Zmin) / delta;
                Bj = Zmin - Aj * zmin;
            }
            else
            {
                Aj = 1;
                Bj = 0;
            }

            #region cells
            GL.Begin(PrimitiveType.Triangles);
            for (int x = Storage.SelectedJ - Storage.Vizualization.IJRange; x <= Storage.SelectedJ + Storage.Vizualization.IJRange; x++)
                if (x >= 0 && x < Storage.GridInfo.NJ)
                {
                    for (int z = K1; z <= K2; z++)
                    {
                        if (Storage.GridInfo.actnum[Storage.SelectedI, x, z] != 0)
                        {
                            if (Storage.FilterNum != -1)
                                if (!Storage.Filters[Storage.FilterNum].Filtered[Storage.SelectedI, x, z])
                                    continue;
                            double x00, x01, x10, x11, z00, z01, z10, z11;
                            x00 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ);
                            x01 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ + 1);
                            x10 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ);
                            x11 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ + 1);
                            z00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, z * 2);
                            z01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, z * 2);
                            z10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, z * 2 + 1);
                            z11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, z * 2 + 1);

                            z00 = Aj * z00 + Bj;
                            z01 = Aj * z01 + Bj;
                            z10 = Aj * z10 + Bj;
                            z11 = Aj * z11 + Bj;

                            //GL.Color3(Storage.GetColor(Storage.SelectedI, x, z));
                            GL.Color4(Storage.Vizualization.Intersection.GetColor(Storage.SelectedI, x, z));
                            GL.Vertex2(x00, z00);
                            GL.Vertex2(x01, z01);
                            GL.Vertex2(x10, z10);
                            GL.Vertex2(x01, z01);
                            GL.Vertex2(x10, z10);
                            GL.Vertex2(x11, z11);
                        }
                    }
                }
            GL.End();
            #endregion
            #region borders
            if (Storage.Vizualization.IsBordered)
            {
                if (!Storage.Vizualization.BlackBack) GL.Color3(Color.Black); else GL.Color3(Color.WhiteSmoke);
                GL.LineWidth(1f);

                for (int x = Storage.SelectedJ - Storage.Vizualization.IJRange; x <= Storage.SelectedJ + Storage.Vizualization.IJRange; x++)
                    if (x >= 0 && x < Storage.GridInfo.NJ)
                    {
                        for (int z = K1; z <= K2; z++)
                        {
                            if (Storage.GridInfo.actnum[Storage.SelectedI, x, z] != 0)
                            {
                                if (Storage.FilterNum != -1)
                                    if (!Storage.Filters[Storage.FilterNum].Filtered[Storage.SelectedI, x, z])
                                        continue;
                                double x00, x01, x10, x11, z00, z01, z10, z11;

                                x00 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ);
                                x01 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ + 1);
                                x10 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ);
                                x11 = Storage.GridInfo.CellSizeJ * (x - Storage.SelectedJ + 1);
                                z00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, z * 2);
                                z01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, z * 2);
                                z10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2, z * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, x * 2 + 1, z * 2 + 1);

                                z00 = Aj * z00 + Bj;
                                z01 = Aj * z01 + Bj;
                                z10 = Aj * z10 + Bj;
                                z11 = Aj * z11 + Bj;

                                GL.Begin(PrimitiveType.LineStrip);
                                GL.Vertex2(x00, z00);
                                GL.Vertex2(x01, z01);
                                GL.Vertex2(x11, z11);
                                GL.Vertex2(x10, z10);
                                GL.Vertex2(x00, z00);
                                GL.End();
                            }
                        }
                    }
            }
            #endregion
            #region wells
            if (Storage.Wells != null)
            {
                foreach (CStorage.CWell well in Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells)
                    if (well.Connections != null)
                    {
                        if (!well.InFilter) continue;
                        #region Line
                        if (Storage.Vizualization.BlackBack) GL.Color3(Color.White); else GL.Color3(Color.Black);
                        GL.LineWidth(3.0f);
                        GL.Begin(PrimitiveType.LineStrip);

                        foreach (CStorage.CWell.Connection con in well.Connections)
                            if (con.I == Storage.SelectedI)
                            {
                                double xw, yw;
                                double x00, x01, x10, x11, z00, z01, z10, z11;
                                x00 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ);
                                x01 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ + 1);
                                x10 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ);
                                x11 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ + 1);
                                z00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2, con.K * 2);
                                z01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2 + 1, con.K * 2);
                                z10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2, con.K * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2 + 1, con.K * 2 + 1);

                                z00 = Aj * z00 + Bj;
                                z01 = Aj * z01 + Bj;
                                z10 = Aj * z10 + Bj;
                                z11 = Aj * z11 + Bj;

                                xw = (x00 + x01 + x10 + x11) * 0.25;
                                yw = (z00 + z01 + z10 + z11) * 0.25;

                                GL.Vertex2(xw, yw);
                            }

                        GL.End();
                        #endregion
                        #region black dot
                        foreach (CStorage.CWell.Connection con in well.Connections)
                            if (con.I == Storage.SelectedI)
                            {
                                double xw, yw;
                                double x00, x01, x10, x11, z00, z01, z10, z11;
                                x00 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ);
                                x01 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ + 1);
                                x10 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ);
                                x11 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ + 1);
                                z00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2, con.K * 2);
                                z01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2 + 1, con.K * 2);
                                z10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2, con.K * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2 + 1, con.K * 2 + 1);

                                z00 = Aj * z00 + Bj;
                                z01 = Aj * z01 + Bj;
                                z10 = Aj * z10 + Bj;
                                z11 = Aj * z11 + Bj;

                                xw = (x00 + x01 + x10 + x11) * 0.25;
                                yw = (z00 + z01 + z10 + z11) * 0.25;

                                GL.Color3(Color.Black);
                                GL.PointSize(8.0f);
                                GL.Begin(PrimitiveType.Points);
                                GL.Vertex2(xw, yw);
                                GL.End();
                            }
                        #endregion
                        #region white dot
                        foreach (CStorage.CWell.Connection con in well.Connections)
                            if (con.I == Storage.SelectedI)
                            {
                                if (well.Type == 1)
                                    GL.Color3(Color.Red);
                                if (well.Type == 3)
                                    GL.Color3(Color.Cyan);
                                if (well.Type == 4)
                                    GL.Color3(Color.Green);
                                if (!con.Open)
                                    GL.Color3(Color.Gray);

                                double xw, yw;
                                double x00, x01, x10, x11, z00, z01, z10, z11;
                                x00 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ);
                                x01 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ + 1);
                                x10 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ);
                                x11 = Storage.GridInfo.CellSizeJ * (con.J - Storage.SelectedJ + 1);
                                z00 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2, con.K * 2);
                                z01 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2 + 1, con.K * 2);
                                z10 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2, con.K * 2 + 1);
                                z11 = Storage.GridInfo.zcorn(Storage.SelectedI * 2, con.J * 2 + 1, con.K * 2 + 1);

                                z00 = Aj * z00 + Bj;
                                z01 = Aj * z01 + Bj;
                                z10 = Aj * z10 + Bj;
                                z11 = Aj * z11 + Bj;

                                xw = (x00 + x01 + x10 + x11) * 0.25;
                                yw = (z00 + z01 + z10 + z11) * 0.25;

                                //GL.Color3(Color.White);
                                GL.PointSize(3.0f);
                                GL.Begin(PrimitiveType.Points);
                                GL.Vertex2(xw, yw);
                                GL.End();
                            }
                        #endregion
                    }
            }
            #endregion
            #region NNC
            if (drawNNC && Storage.GridInfo.NNClist.Count > 0)
            {
                GL.Color3(Color.Green);
                GL.LineWidth(2.0f);
                foreach (CStorage.CGridInfo.СNNC NNC in Storage.GridInfo.NNClist)
                    if (NNC.J1 >= Storage.SelectedJ - Storage.Vizualization.IJRange && NNC.J1 <= Storage.SelectedJ + Storage.Vizualization.IJRange && NNC.J2 >= Storage.SelectedJ - Storage.Vizualization.IJRange && NNC.J2 <= Storage.SelectedJ + Storage.Vizualization.IJRange && NNC.I1 == Storage.SelectedI && NNC.I2 == Storage.SelectedI)
                    {
                        GL.Begin(PrimitiveType.LineStrip);

                        double xw, yw;
                        xw = Storage.GridInfo.CellSizeJ * (NNC.J1 - Storage.SelectedJ) + Storage.GridInfo.CellSizeJ * 0.5;
                        yw = 0.5 * (Storage.GridInfo.zcorn(NNC.I1 * 2, NNC.J1 * 2, NNC.K1 * 2 + 1) + Storage.GridInfo.zcorn(NNC.I1 * 2, NNC.J1 * 2, NNC.K1 * 2));
                        yw = Aj * yw + Bj;
                        GL.Vertex2(xw, yw);

                        xw = Storage.GridInfo.CellSizeJ * (NNC.J2 - Storage.SelectedJ) + Storage.GridInfo.CellSizeJ * 0.5;
                        yw = 0.5 * (Storage.GridInfo.zcorn(NNC.I2 * 2, NNC.J2 * 2, NNC.K2 * 2 + 1) + Storage.GridInfo.zcorn(NNC.I2 * 2, NNC.J2 * 2, NNC.K2 * 2));
                        yw = Aj * yw + Bj;
                        GL.Vertex2(xw, yw);

                        GL.End();
                    }
            }
            #endregion

            #region trajectories
            if (show_trajectory)
            {
                foreach (CStorage.CWell well in Storage.Wells)
                {
                    if (well.trajectory != null)
                    {
                        GL.Color3(Color.Black);
                        GL.LineWidth(3.0f);
                        GL.Begin(PrimitiveType.LineStrip);
                        foreach (CStorage.tXYZ point in well.trajectory)
                        {
                            if (point.Z * Ai + Bi < zmax & point.Z * Ai + Bi > zmin)
                            {
                                double y = 0;
                                if (-1 * point.Y < Storage.GridInfo.coordY(Storage.SelectedI, Math.Max(0, Storage.SelectedJ - Storage.Vizualization.IJRange), K1) &
                                    -1 * point.Y > Storage.GridInfo.coordY(Storage.SelectedI, Math.Min(Storage.SelectedJ + Storage.Vizualization.IJRange, Storage.GridInfo.NJ - 1), K1) &
                                    Math.Abs(point.X - Storage.GridInfo.coordX(Storage.SelectedI, Storage.SelectedJ, K1)) < Storage.GridInfo.CellSizeI)
                                {
                                    y = Storage.GridInfo.coordX(Storage.SelectedI, well.Connections[0].J, K1);
                                    y = (Storage.Vizualization.InvertY) ? y - point.Y : y + point.Y;
                                    GL.Vertex2(-1 * y, point.Z * Ai + Bi);
                                }
                            }
                        }
                        GL.End();
                    }
                }
            }
            #endregion

            GL.EndList();

        }

        /// <summary>
        /// Создание текстур с имененем скважин для последующей отрисовки
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public int GenTexture(string Name)
        {
            Bitmap BM;
            int _texHandle;
            GL.ActiveTexture(TextureUnit.Texture0);
            //GL.Disable(EnableCap.DepthTest);
            BM = new Bitmap(Name.Length * (int)font.Size + 2, font.Height + 2);
            using (Graphics gfx = Graphics.FromImage(BM))
            {
                gfx.Clear(Color.Transparent);
                gfx.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                gfx.DrawString(Name, font, new SolidBrush(Color.Black), new PointF(1, 1));
            }
            GL.Enable(EnableCap.Texture2D);
            GL.TexEnv(TextureEnvTarget.TextureEnv, TextureEnvParameter.TextureEnvMode, (float)TextureEnvMode.Replace);

            GL.GenTextures(1, out _texHandle);

            System.Drawing.Imaging.BitmapData data = BM.LockBits(
                new Rectangle(0, 0, BM.Width, BM.Height),
                System.Drawing.Imaging.ImageLockMode.ReadOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            GL.BindTexture(TextureTarget.Texture2D, _texHandle);

            GL.TexImage2D(TextureTarget.Texture2D, 0,
                PixelInternalFormat.Rgba,
                BM.Width, BM.Height,
                0, PixelFormat.Bgra,
                PixelType.UnsignedByte,
                data.Scan0);

            /*GL.TexSubImage2D(TextureTarget.Texture2D, 0, 
                0, 0, BM.Width, BM.Height, 
                PixelFormat.Bgra, 
                PixelType.UnsignedByte, 
                data.Scan0);*/

            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
            GL.Finish();
            BM.UnlockBits(data);
            BM.Dispose();

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
            GL.Disable(EnableCap.Texture2D);
            return _texHandle;
        }

        public void UpdateDL_SL()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled || Storage.Streamlines.Lines == null || Storage.Streamlines.Lines.Count == 0) return;

            GL.NewList(hDLSL, ListMode.Compile);

            GL.LineWidth(1);

            foreach (CStorage.CStreamline.CLine line in Storage.Streamlines.Lines)
            {
                GL.Color4(line.color);
                GL.Begin(PrimitiveType.LineStrip);
                foreach (CStorage.CStreamline.CLine.CPoint point in line.Points)
                {
                    double x, y; // point.Index.k == 2 &&
                    if (point.Index.i >= 0 && point.Index.j >= 0 && point.Index.i < Storage.GridInfo.NI && point.Index.j < Storage.GridInfo.NJ && point.Index.k >= Storage.Vizualization.KRange[0] && point.Index.k <= Storage.Vizualization.KRange[1])
                    {
                        x = (1 - point.Coords.a) * (1 - point.Coords.b) * Storage.GridInfo.coordX(point.Index.i, point.Index.j, 0) +
                            (point.Coords.a) * (1 - point.Coords.b) * Storage.GridInfo.coordX(point.Index.i + 1, point.Index.j, 0) +
                            (1 - point.Coords.a) * (point.Coords.b) * Storage.GridInfo.coordX(point.Index.i, point.Index.j + 1, 0) +
                            (point.Coords.a) * (point.Coords.b) * Storage.GridInfo.coordX(point.Index.i + 1, point.Index.j + 1, 0);
                        y = (1 - point.Coords.a) * (1 - point.Coords.b) * Storage.GridInfo.coordY(point.Index.i, point.Index.j, 0) +
                            (point.Coords.a) * (1 - point.Coords.b) * Storage.GridInfo.coordY(point.Index.i + 1, point.Index.j, 0) +
                            (1 - point.Coords.a) * (point.Coords.b) * Storage.GridInfo.coordY(point.Index.i, point.Index.j + 1, 0) +
                            (point.Coords.a) * (point.Coords.b) * Storage.GridInfo.coordY(point.Index.i + 1, point.Index.j + 1, 0);

                        GL.Vertex2(x, y);
                    }
                }
                GL.End();
            }
            GL.EndList();
        }

        public void UpdateDL_Sector()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled || Storage.Instruments.SectorExporter.Sector == null) return;
            //if (Storage.Instruments.SectorExporter.Sector.NI < 3 || Storage.Instruments.SectorExporter.Sector.NJ < 3) return;

            int x = 0, y = 0;
            GL.NewList(hDLSec, ListMode.Compile);
            //GL.Enable(EnableCap.Blend);
            /*GL.LineWidth(1);
            GL.Color4(0, 255, 0, 130);
            GL.Begin(PrimitiveType.Triangles);
            for (x = Storage.Instruments.SectorExporter.Sector.iMin + 1; x < Storage.Instruments.SectorExporter.Sector.iMax; x++)
                for (y = Storage.Instruments.SectorExporter.Sector.jMin + 1; y < Storage.Instruments.SectorExporter.Sector.jMax; y++)
                {
                    GL.Vertex2(Storage.GridInfo.coordX(x, y, 0), Storage.GridInfo.coordY(x, y, 0));
                    GL.Vertex2(Storage.GridInfo.coordX(x + 1, y, 0), Storage.GridInfo.coordY(x + 1, y, 0));
                    GL.Vertex2(Storage.GridInfo.coordX(x, y + 1, 0), Storage.GridInfo.coordY(x, y + 1, 0));
                    GL.Vertex2(Storage.GridInfo.coordX(x + 1, y, 0), Storage.GridInfo.coordY(x + 1, y, 0));
                    GL.Vertex2(Storage.GridInfo.coordX(x, y + 1, 0), Storage.GridInfo.coordY(x, y + 1, 0));
                    GL.Vertex2(Storage.GridInfo.coordX(x + 1, y + 1, 0), Storage.GridInfo.coordY(x + 1, y + 1, 0));
                }
            GL.End();
            GL.Color4(255, 0, 0, 130);
            GL.Begin(PrimitiveType.Triangles);
            for (x = Storage.Instruments.SectorExporter.Sector.iMin + 1; x < Storage.Instruments.SectorExporter.Sector.iMax; x++)
            {
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMin, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMin, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMin, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMin, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMin, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMin, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0));

                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMax, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMax, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMax, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMax, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMax, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMax, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0));
            }
            GL.End();
            GL.Color4(255, 0, 0, 130);
            GL.Begin(PrimitiveType.Triangles);
            for (y = Storage.Instruments.SectorExporter.Sector.jMin + 1; y < Storage.Instruments.SectorExporter.Sector.jMax; y++)
            {
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin, y, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin + 1, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin + 1, y, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin, y + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin + 1, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin + 1, y, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin, y + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin + 1, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin + 1, y + 1, 0));

                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.jMin, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.jMin, y, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.jMin + 1, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.jMin + 1, y, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.jMin, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.jMin, y + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.jMin + 1, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.jMin + 1, y, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.jMin, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.jMin, y + 1, 0));
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.jMin + 1, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.jMin + 1, y + 1, 0));
            }
            GL.End();
            */

            // outer boundary
            GL.LineWidth(5);
            GL.Color3(Color.Black);
            GL.Begin(PrimitiveType.LineLoop);
            GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin, Storage.Instruments.SectorExporter.Sector.jMin, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin, Storage.Instruments.SectorExporter.Sector.jMin, 0));
            for (x = Storage.Instruments.SectorExporter.Sector.iMin; x <= Storage.Instruments.SectorExporter.Sector.iMax; x++)
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMin, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMin, 0));

            for (y = Storage.Instruments.SectorExporter.Sector.jMin; y <= Storage.Instruments.SectorExporter.Sector.jMax; y++)
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMax + 1, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMax + 1, y + 1, 0));

            for (x = Storage.Instruments.SectorExporter.Sector.iMax; x >= Storage.Instruments.SectorExporter.Sector.iMin; x--)
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMax + 1, 0));

            for (y = Storage.Instruments.SectorExporter.Sector.jMax; y >= Storage.Instruments.SectorExporter.Sector.jMin; y--)
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin, y, 0));
            GL.End();

            // inner boundary
            GL.LineWidth(5);
            GL.Color3(Color.LightGreen);
            GL.Begin(PrimitiveType.LineLoop);
            GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin + 1, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin + 1, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0));

            for (x = Storage.Instruments.SectorExporter.Sector.iMin + 1; x < Storage.Instruments.SectorExporter.Sector.iMax; x++)
                GL.Vertex2(Storage.GridInfo.coordX(x + 1, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0), Storage.GridInfo.coordY(x + 1, Storage.Instruments.SectorExporter.Sector.jMin + 1, 0));

            for (y = Storage.Instruments.SectorExporter.Sector.jMin + 1; y < Storage.Instruments.SectorExporter.Sector.jMax; y++)
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMax, y + 1, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMax, y + 1, 0));

            for (x = Storage.Instruments.SectorExporter.Sector.iMax - 1; x > Storage.Instruments.SectorExporter.Sector.iMin; x--)
                GL.Vertex2(Storage.GridInfo.coordX(x, Storage.Instruments.SectorExporter.Sector.jMax, 0), Storage.GridInfo.coordY(x, Storage.Instruments.SectorExporter.Sector.jMax, 0));

            for (y = Storage.Instruments.SectorExporter.Sector.jMax - 1; y > Storage.Instruments.SectorExporter.Sector.jMin; y--)
                GL.Vertex2(Storage.GridInfo.coordX(Storage.Instruments.SectorExporter.Sector.iMin + 1, y, 0), Storage.GridInfo.coordY(Storage.Instruments.SectorExporter.Sector.iMin + 1, y, 0));
            GL.End();

            GL.EndList();
        }

        public void PaintDiagrams()
        {
            if (!_loaded_map || !Storage.IsInitialized || !glc_map.Enabled) return;

            GL.NewList(hDLWells, ListMode.Compile);

            #region draw circles
            if (Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells != null && Storage.Vectors.PARAMS.Count > Storage.MF.comboBox1.SelectedIndex)
            {
                GL.Color3(Color.White);
                foreach (CStorage.CWell well in Storage.WellsByStep[Storage.MF.comboBox1.SelectedIndex].Wells)
                    if (well.Connections != null && well.InFilter)
                    {
                        switch (well.Type)
                        {
                            case 1:
                                //GL.Color3(Color.Brown);
                                GL.Color4(150, 75, 0, tr);
                                break;
                            case 2:
                                GL.Color4(150, 75, 0, tr);
                                break;
                            case 3:
                                //GL.Color3(Color.Cyan);
                                GL.Color4(0, 255, 255, tr);
                                break;
                            default:
                                GL.Color4(150, 75, 0, tr);
                                //GL.Color4(0.30f, 1.0f, 0.59f, 0.25f);
                                break;
                        }

                        if (well.Type == 1 || well.Type == 3 || DiagType.SelectedIndex == 1)
                        {
                            GL.LineWidth(4.0f);
                            double xw, yw;
                            int step = Storage.MF.comboBox1.SelectedIndex;
                            double wopr = (type == 0) ? Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WOPR")] : Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WOPRH")];
                            double wopt = (type == 0) ? Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WOPT")] : Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WOPTH")];
                            double wwpr = (type == 0) ? Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWPR")] : Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWPRH")];
                            double wwpt = (type == 0) ? Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWPT")] : Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWPTH")];
                            double wwir = (type == 0) ? Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWIR")] : Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWIRH")];
                            double wwit = (type == 0) ? Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWIT")] : Storage.Vectors.PARAMS[step][Storage.Vectors.IndexOfWord(well.Name, "WWITH")];
                            wwir *= Injmult;
                            wwit *= Injmult;
                            double rate = (DiagType.SelectedIndex == 0) ? (well.Type == 1) ? (wopr + wwpr) : (well.Type == 3) ? wwir : 0 : (wopt + wwpt);
                            double r = rate * trackBar2.Value * mult;
                            r = (DiagType.SelectedIndex == 1) ? r * 0.001 : r;
                            double wat = (DiagType.SelectedIndex == 0) ? (wopr + wwpr > 0) ? 360 * wwpr / (wopr + wwpr) : 0 : (wopt + wwpt > 0) ? 360 * wwpt / (wopt + wwpt) : 0;
                            wat = Math.Round(wat);
                            xw = Storage.Cell.CenterX(well.Connections[0].I, well.Connections[0].J, 0);
                            yw = Storage.Cell.CenterY(well.Connections[0].I, well.Connections[0].J, 0);
                            DrawCircleSector(xw, yw, r, 360.0f);
                            if (well.Type == 1 || DiagType.SelectedIndex == 1)
                            {
                                GL.Color4(0, 0, 255, tr);
                                DrawCircleSector(xw, yw, r, (float)wat);
                            }
                            if (DiagType.SelectedIndex == 1)
                            {
                                r = wwit * trackBar2.Value * 0.001 * mult;
                                GL.Color4(0, 255, 255, tr);
                                DrawCircleSector(xw, yw, r, 360.0f);
                            }
                            GL.Color3(Color.Black);
                            GL.LineWidth(2.0f);
                            GL.Begin(PrimitiveType.LineStrip);
                            double xi, yi;
                            for (float a = 0.0f; a <= 360.0f; a += 1.0f)
                            {
                                xi = xw + r * Math.Cos(Math.PI * a / 180);
                                yi = yw + r * Math.Sin(Math.PI * a / 180);
                                GL.Vertex2(xi, yi);
                            }
                            GL.End();

                            GL.Color3(Color.Black);
                            GL.PointSize(8.0f);
                            GL.Begin(PrimitiveType.Points);
                            GL.Vertex2(xw, yw);
                            GL.End();
                        }
                    }
            }
            #endregion

            GL.EndList();
        }
        #endregion

        #region TreeView
        private void TV_boxes_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (BW_ProcessNodes.IsBusy)
                BW_ProcessNodes.CancelAsync();
            else
                BW_ProcessNodes.RunWorkerAsync();
        }

        private void BW_ProcessNodesComplited(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                BW_ProcessNodes.RunWorkerAsync();
                return;
            }
            Storage.GridInfo.actnum.CheckNTGPORO();

            sw.Stop();
            LogBox.Add("Nodes Recalculated in " + sw.Elapsed);
            sw.Reset();

            if (Storage.Edited)
            {
                Storage.Vizualization.Map.Update(); // RecalculateValues();
            }
        }

        private void BW_ProcessNodesEntryPoint(object sender, DoWorkEventArgs e)
        {
            Finished = false;
            sw.Start();
            foreach (CStorage.CInitialProperty prop in Storage.Props.Static.Prop)
            {
                for (int i = 0; i < Storage.GridInfo.NI; i++)
                    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        for (int k = 0; k < Storage.GridInfo.Nmult*Storage.GridInfo.NK; k++)
                        {
                            prop.Mult[i, j, k] = 1.0f;
                            prop.Add[i, j, k] = 0.0f;
                        }
                prop.MinMaxReset();
            }

            Storage.GridInfo.actnum.Reset();

            //for (int i = 0; i < Storage.Instruments.Interpolate.Interpolates.Count; i++)
            //Storage.Instruments.Interpolate.Process(i);

            foreach (CInstruments.CInterpolate.CInt interp in Storage.Instruments.Interpolate.Interpolates)
                if (interp.AsociatedNode.Checked)
                    interp.Property.Mult = (float[, ,])interp.Mult.Clone();

            foreach (TreeNode tn in TV_boxes.Nodes)
            {
                if (e.Cancel) return;
                if (tn.Checked == true)
                {
                    if (!tn.Tag.ToString().Contains("INTE"))
                        ProcessNodes(tn, e);
                    //else
                    //Storage.Instruments.Interpolate.Process(Convert.ToInt32(tn.Tag.ToString().Split(' ')[1]));
                }
            }
            Finished = true;
        }

        private void ProcessNodes(TreeNode tn, DoWorkEventArgs e)
        {
            if (tn.Nodes.Count == 0)
            {
                if (Storage.Left(tn.Tag.ToString(), 2) == "BE")
                {
                    Storage.Instruments.Bulleye.Read(tn.Tag.ToString());
                    Storage.Instruments.Bulleye.Process();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "RD")
                {
                    Storage.Instruments.Reduce.Read(tn.Tag.ToString());
                    Storage.Instruments.Reduce.Process();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "RS")
                {
                    Storage.Instruments.Restore.Read(tn.Tag.ToString());
                    Storage.Instruments.Restore.Process();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "FI")
                {
                    Storage.Instruments.Fill.Read(tn.Tag.ToString());
                    Storage.Instruments.Fill.Processing();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "ER")
                {
                    Storage.Instruments.Erase.Read(tn.Tag.ToString());
                    Storage.Instruments.Erase.Processing();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "SM")
                {
                    Storage.Instruments.Smooth.Read(tn.Tag.ToString());
                    Storage.Instruments.Smooth.Processing();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "CO")
                {
                    Storage.Instruments.Cut.Read(tn.Tag.ToString());
                    Storage.Instruments.Cut.Process();
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "NO")
                {
                    Storage.Instruments.Noise.Read(tn.Tag.ToString());
                    Storage.Instruments.Noise.Process();
                }
            }
            else
                foreach (TreeNode node in tn.Nodes)
                    if (node.Checked == true)
                    {
                        if (e.Cancel) return;
                        ProcessNodes(node, e);
                    }
        }

        private void ReadNode(TreeNode tn)
        {
            if (tn.Nodes.Count == 0)
            {
                if (Storage.Left(tn.Tag.ToString(), 2) == "BE")
                {
                    Storage.Instruments.Bulleye.Read(tn.Tag.ToString());
                    Storage.Instruments.Bulleye.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Bulleye.GetName() == tn.Text)
                        editingNode.renameable = true;
                    editingNode.type = 1;
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "RD")
                {
                    Storage.Instruments.Reduce.Read(tn.Tag.ToString());
                    Storage.Instruments.Reduce.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Reduce.GetName() == tn.Text)
                        editingNode.renameable = true;
                    editingNode.type = 2;
                }
                if (Storage.Left(tn.Tag.ToString(), 2) == "RS")
                {
                    Storage.Instruments.Restore.Read(tn.Tag.ToString());
                    Storage.Instruments.Restore.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Restore.GetName() == tn.Text)
                        editingNode.renameable = true;
                    editingNode.type = 3;
                }
                if (tn.Tag.ToString().Split(' ')[0] == "INTERP")
                {
                    Button_OK.Visible = false;
                    Button_Cancel.Visible = false;

                    Windows.Interpolate IForm = new Windows.Interpolate(Storage);
                    IForm.ReFill(Convert.ToInt32(tn.Tag.ToString().Split(' ')[1]));

                    IForm.ShowDialog();

                    if (IForm.DialogResult == DialogResult.OK)
                        Button_OK_Click(null, null);
                    else
                        Button_Cancel_Click(null, null);

                    IForm.Dispose();
                }
                if (tn.Tag.ToString().Split(' ')[0] == "FI")
                {
                    Storage.Instruments.Fill.Read(tn.Tag.ToString());
                    Storage.Instruments.Fill.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Fill.GetName() == tn.Text)
                        editingNode.renameable = true;
                    editingNode.type = 4;
                }
                if (tn.Tag.ToString().Split(' ')[0] == "ER")
                {
                    Storage.Instruments.Erase.Read(tn.Tag.ToString());
                    if (Storage.Instruments.Erase.GetName() == tn.Text)
                        editingNode.renameable = true;
                    editingNode.type = 6;
                }
                if (tn.Tag.ToString().Split(' ')[0] == "SM")
                {
                    Storage.Instruments.Smooth.Read(tn.Tag.ToString());
                    Storage.Instruments.Smooth.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Smooth.GetName() == tn.Text)
                        editingNode.renameable = true;
                    editingNode.type = 5;
                }

                if (tn.Tag.ToString().Split(' ')[0].Equals("CO"))
                {
                    Storage.Instruments.Cut.Read(tn.Tag.ToString());
                    Storage.Instruments.Cut.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Cut.GetName().Equals(tn.Text))
                        editingNode.renameable = true;
                    editingNode.type = 7;
                }

                if (tn.Tag.ToString().Split(' ')[0].Equals("NO"))
                {
                    Storage.Instruments.Noise.Read(tn.Tag.ToString());
                    //Storage.Instruments.Noise.UpdateTable(dataGridProps);
                    if (Storage.Instruments.Noise.GetName().Equals(tn.Text))
                        editingNode.renameable = true;
                    editingNode.type = 8;
                }
            }
        }

        private void groupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TV_boxes.SelectedNodes.Count == 0) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TV_boxes.GroupNodes();

            if (BW_ProcessNodes.IsBusy)
            {
                BW_ProcessNodes.CancelAsync();
                return;
            }

            BW_ProcessNodes.RunWorkerAsync();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TV_boxes.SelectedNodes.Count == 0) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            string[] split = TV_boxes.SelectedNode.Tag.ToString().Split(' ');
            switch (split[0])
            {
                case "FI":
                    break;
                case "ER":
                    break;
                case "SM":
                    break;
            }
            TV_boxes.DelNodes();

            if (BW_ProcessNodes.IsBusy)
            {
                BW_ProcessNodes.CancelAsync();
                return;
            }
            BW_ProcessNodes.RunWorkerAsync();
        }

        private void ungroupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TV_boxes.SelectedNodes.Count == 0) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TV_boxes.UngroupNodes();
        }

        private void renameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TV_boxes.SelectedNodes.Count == 0) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            Windows.Rename_Form Form = new Windows.Rename_Form();
            Form.Owner = this;
            Form.textBox1.Text = (TV_boxes.SelectedNodes[0] as TreeNode).Text;
            if (Form.ShowDialog(this) == DialogResult.OK)
                foreach (TreeNode tn in TV_boxes.SelectedNodes)
                    tn.Text = Form.textBox1.Text;
            Form.Dispose();
        }

        #region Drag n Drop
        bool drag = false;
        Point prevloc;

        private void TV_boxes_MouseDown(object sender, MouseEventArgs e)
        {
            TreeViewHitTestInfo hitInfo = TV_boxes.HitTest(new Point(e.X, e.Y));
            if (hitInfo.Node == null)
                TV_boxes.ClearSelection();

            /*      {
          if (TV_boxes.SelectedNodes.Count == 0) TV_boxes.SelectedNodes.Add(hitInfo.Node);
      }
      else*/

            if (e.Button == MouseButtons.Left && !drag)
            {
                drag = true;
            }
            prevloc = TV_boxes.PointToClient(new Point(e.X, e.Y));
        }

        private void TV_boxes_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                Point pt = TV_boxes.PointToClient(new Point(e.X, e.Y));
                if (Math.Abs(pt.X - prevloc.X) > 5 || Math.Abs(pt.Y - prevloc.Y) > 5)
                {
                    TV_boxes.DoDragDrop(TV_boxes.SelectedNodes.ToString(), DragDropEffects.Move);
                    drag = false;
                }
            }
        }

        private void TV_boxes_DragDrop(object sender, DragEventArgs e)
        {
            Point pt = TV_boxes.PointToClient(new Point(e.X, e.Y));
            TreeViewHitTestInfo hitInfo = TV_boxes.HitTest(pt);
            if (hitInfo.Node != null)
            {
                TV_boxes.BeginUpdate();
                TreeNodeCollection target = TV_boxes.Nodes;

                if (hitInfo.Node.Tag.Equals("Group"))
                    if (MessageBox.Show("Drop in folder?", "Folder Drop", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        target = hitInfo.Node.Nodes;
                    else
                        target = hitInfo.Node.Parent == null ? TV_boxes.Nodes : hitInfo.Node.Parent.Nodes;

                ArrayList sels = new ArrayList();
                for (int i = 0; i < TV_boxes.SelectedNodes.Count; i++)
                    if (!(TV_boxes.SelectedNodes[i] as TreeNode).Tag.ToString().Contains("INTERP"))
                    {
                        TreeNode tn = (TV_boxes.SelectedNodes[i] as TreeNode);
                        TreeNode ex = (TreeNode)tn.Clone();
                        sels.Add(ex);
                        target.Insert(hitInfo.Node.Index + 1, ex);
                        if (tn.Parent != null) tn.Parent.Nodes.Remove(tn); else TV_boxes.Nodes.Remove(tn);
                    }

                TV_boxes.ClearSelection();
                TV_boxes.SelectedNodes = sels;
                TV_boxes.EndUpdate();
            }
        }

        private void TV_boxes_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }

        private void TV_boxes_DragLeave(object sender, EventArgs e)
        {

        }

        private void TV_boxes_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }
        #endregion

        private void duplicateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            //TODO Dialog with props to dup
            Color fore = TV_boxes.ForeColor;
            Color back = TV_boxes.BackColor;
            foreach (TreeNode tn in TV_boxes.SelectedNodes)
            {
                TreeNodeCollection appendTo = ((tn as TreeNode).Parent == null) ? TV_boxes.Nodes : (tn as TreeNode).Parent.Nodes;
                TreeNode appendNode = (TreeNode)tn.Clone();
                appendNode.Checked = false;
                appendNode.BackColor = back;
                appendNode.ForeColor = fore;
                appendTo.Insert(tn.Index + TV_boxes.SelectedNodes.Count, appendNode);
            }
        }

        private void TV_boxes_DoubleClick(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            // TODO Read node, update table and enter the modification mode
            // Works only with Picker-Instrument
            if (mode == 0 && TV_boxes.SelectedNodes.Count > 0 && TV_boxes.SelectedNode.Nodes.Count == 0)
            {
                if (editingNode.node != null)
                {
                    editingNode.node.BackColor = TV_boxes.BackColor;
                    editingNode.Clear();
                }
                editingNode.node = TV_boxes.SelectedNode;
                editingNode.node.BackColor = Color.Red;
                TV_boxes.Invalidate();
                Button_OK.Visible = true;
                Button_Cancel.Visible = true;
                ReadNode(TV_boxes.SelectedNode);
            }
        }
        #endregion

        /*private void setupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.Setups FormSetup = new Windows.Setups(Storage);
            FormSetup.ShowDialog();

            if (FormSetup.DialogResult == DialogResult.OK)
            {
                //TODO renew the flags and save the setup-file!
            }

            FormSetup.Dispose();
        }
        */

        /*private void toolStripButton1_Click(object sender, EventArgs e)
        {
            //Windows.TestingRange TR = new Windows.TestingRange(Storage.Wells[0].BMName);
            //TR.ShowDialog();
            //TR.Dispose();
        }*/

        private void contextMenuStrip1_VisibleChanged(object sender, EventArgs e)
        {
            if (TV_boxes.SelectedNodes.Count == 0)
            {
                duplicateToolStripMenuItem.Enabled = false;
                renameToolStripMenuItem.Enabled = false;
                groupToolStripMenuItem.Enabled = false;
                ungroupToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
                return;
            }

            duplicateToolStripMenuItem.Enabled = true;
            renameToolStripMenuItem.Enabled = true;
            groupToolStripMenuItem.Enabled = true;
            ungroupToolStripMenuItem.Enabled = true;
            deleteToolStripMenuItem.Enabled = true;
            return;

        }

        private void InputChecker(object sender, KeyEventArgs e)
        {
            if (e.Shift) { e.SuppressKeyPress = true; return; }
            switch (e.KeyCode)
            {
                case Keys.D0:
                case Keys.D1:
                case Keys.D2:
                case Keys.D3:
                case Keys.D4:
                case Keys.D5:
                case Keys.D6:
                case Keys.D7:
                case Keys.D8:
                case Keys.D9:
                case Keys.NumPad0:
                case Keys.NumPad1:
                case Keys.NumPad2:
                case Keys.NumPad3:
                case Keys.NumPad4:
                case Keys.NumPad5:
                case Keys.NumPad6:
                case Keys.NumPad7:
                case Keys.NumPad8:
                case Keys.NumPad9:
                case Keys.OemPeriod:
                case Keys.Oemcomma:
                case Keys.Decimal:
                case Keys.Left:
                case Keys.Right:
                case Keys.Back:
                case Keys.Delete:
                case Keys.OemMinus:
                case Keys.Subtract:
                case Keys.Oemplus:
                case Keys.Enter:
                    e.SuppressKeyPress = false;
                    break;
                default:
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void switchPalleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Supports.GetColor.CurrentPalette == Supports.GetColor.Palettes.HSV)
            {
                Properties.Settings.Default.Palette = "BTR";
                Storage.Vizualization.Map.TogglePallete(Supports.GetColor.Palettes.BTR);
            }
            else
            {
                Properties.Settings.Default.Palette = "HSV";
                Storage.Vizualization.Map.TogglePallete(Supports.GetColor.Palettes.HSV);
            }
            Storage.Vizualization.Map.Update();
            statisticsControl1.SwitchPalette();
        }

        private void invertPaletteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Inverted = !Inverted;
            Supports.GetColor.inversed = Inverted;
            statisticsControl1.InvertPalette();
            Storage.Vizualization.Map.Update();
            glc_map.Invalidate();
        }

        private void TB_IJRange_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                int temp = Convert.ToInt32(TB_IJRange.Text);
                if (temp < 1) temp = 1;
                Storage.Vizualization.IJRange = Convert.ToInt32(TB_IJRange.Text);
                TB_IJRange.Text = temp.ToString();
                UpdateDL_InterI();
                UpdateDL_InterJ();
                updateDL_SlI();
                updateDL_SlJ();
                SetupViewport(ref glc_intersectionI);
                SetupViewport(ref glc_intersectionJ);
                UpdateDL_Cross();
                glc_map.Invalidate();
                glc_intersectionI.Invalidate();
                glc_intersectionJ.Invalidate();
                return;
            }
        }

        private void TB_Krange_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
                B_KRangeApply_Click(TB_Krange, null);
        }

        private void B_HideWells_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.DrawWellNames = !Properties.Settings.Default.DrawWellNames;
            glc_map.Invalidate();
        }

        private void GenBEs_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            mode = 1;
            for (int i = 0; i < 1000; i++)
            {
                Storage.Instruments.Bulleye.i0 = rnd.Next(0, Storage.GridInfo.NI - 1);
                Storage.Instruments.Bulleye.j0 = rnd.Next(0, Storage.GridInfo.NJ - 1);
                Storage.Instruments.Bulleye.a = rnd.Next(10);
                Storage.Instruments.Bulleye.r1 = rnd.Next(100, 1000);
                Storage.Instruments.Bulleye.r2 = rnd.Next(100, 1000);
                Storage.Instruments.Bulleye.angle = rnd.Next(0, 180);
                Storage.Instruments.Bulleye.prop = Storage.Props.Static.Prop[rnd.Next(Storage.Props.Static.Prop.Count)];
                Button_OK_Click(this, null);
            }
        }

        private void SLButton_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized || Storage.MF.comboBox1.SelectedIndex == -1) return;

            if (!Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN.ContainsKey("FLOOILI+"))
            {
                MessageBox.Show("No Flows information detected");
                return;
            }
            if (!SLButton.Checked)
            {
                Windows.SL_Request Form = new Windows.SL_Request(Storage);
                if (Form.ShowDialog() == DialogResult.Cancel) return;
                Storage.Streamlines.Density = Convert.ToDouble(Form.Dens.Text);
                Storage.Streamlines.leps = Convert.ToDouble(Form.Eps.Text);
                Storage.Streamlines.MaxTOF = Convert.ToDouble(Form.textBox1.Text);
            }

            if (Storage.Streamlines.Lines.Count == 0)
            {
                Storage.Streamlines.GenInitialState();
                Storage.Streamlines.TraceAll();
                UpdateDL_SL();
                updateDL_SlI();
                updateDL_SlJ();
                //return;
            }

            SLButton.Checked = !SLButton.Checked;
            glc_map.Invalidate();
            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
        }

        private void reExportGeometryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Storage.Instruments.SectorExporter.WriteGeometry();
        }

        private void makeLayoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            Windows.Sector SectorForm = new Windows.Sector(Storage);

            Storage.Instruments.SectorExporter.LinkForm(SectorForm);

            string[] temp = CheckSECfile();

            string[] spl = temp[1].Split(' ', '\t');

            SectorForm.textBox1.Text = (Convert.ToInt32(spl[0]) + 1).ToString();
            SectorForm.textBox2.Text = (Convert.ToInt32(spl[1]) + 1).ToString();
            SectorForm.textBox3.Text = (Convert.ToInt32(spl[2]) + 1).ToString();
            SectorForm.textBox4.Text = (Convert.ToInt32(spl[3]) + 1).ToString();

            Storage.Instruments.SectorExporter.SetupBox(Convert.ToInt32(spl[0]), Convert.ToInt32(spl[2]), Convert.ToInt32(spl[1]), Convert.ToInt32(spl[3]));
            UpdateDL_Sector();
            Storage.Instruments.SectorExporter.Draw = true;
            glc_map.Invalidate();

            SectorForm.Show();
        }

        private void setupWorkingDirectoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;

            Windows.SectorFolderSelector FolderSelector = new Windows.SectorFolderSelector();

            string[] temp = CheckSECfile();
            FolderSelector.textBox1.Text = temp[0];

            if (FolderSelector.ShowDialog() == DialogResult.OK)
            {
                temp[0] = FolderSelector.textBox1.Text.ToString();
                File.WriteAllLines(DataFile.Dir + "\\Essence\\" + DataFile.root + ".sec", temp);
            }

            FolderSelector.Dispose();
        }

        private string[] CheckSECfile()
        {
            string[] temp = new string[2];
            if (!File.Exists(DataFile.Dir + "\\Essence\\" + DataFile.root + ".sec"))
            {
                temp[0] = DataFile.Dir + "\\Sector\\";
                temp[1] = "0 0 0 0";
                File.WriteAllLines(DataFile.Dir + "\\Essence\\" + DataFile.root + ".sec", temp);
            }
            else
            {
                temp = File.ReadAllLines(DataFile.Dir + "\\Essence\\" + DataFile.root + ".sec");
            }

            return temp;
        }

        private void reExportFLUXFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;

            string[] read = File.ReadAllLines(Storage.MF.DataFile.Dir + "\\Essence\\" + Storage.MF.DataFile.root + ".sec");
            string[] box = read[1].Split(' ');
            Storage.Instruments.SectorExporter.SetupBox(Convert.ToInt32(box[0]), Convert.ToInt32(box[2]), Convert.ToInt32(box[1]), Convert.ToInt32(box[3]));
            Storage.Instruments.SectorExporter.Sector.name = read[0];

            BackgroundWorker BW_Flux = new BackgroundWorker();
            BW_Flux.WorkerReportsProgress = true;
            BW_Flux.DoWork += Storage.Instruments.SectorExporter.PerformFLUXExport;

            BW_Flux.RunWorkerAsync();

            State.Text = "FLUX-file exported";
        }

        private void interpolateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            Windows.Interpolate IForm = new Windows.Interpolate(Storage);
            IForm.FillNewTable();

            IForm.ShowDialog();

            if (IForm.DialogResult == DialogResult.OK)
            {
                TreeNode tn = new TreeNode();
                tn.Checked = true;
                tn.Tag = "INTERP " + (Storage.Instruments.Interpolate.Interpolates.Count - 1) + ' ' + '\t' + SystemInformation.UserName;
                tn.Text = "Interpolation for " + Storage.Instruments.Interpolate.Interpolates[Storage.Instruments.Interpolate.Interpolates.Count - 1].Property.Name;
                tn.ImageIndex = 3;
                tn.SelectedImageIndex = 3;
                TV_boxes.Nodes.Insert(Storage.Instruments.Interpolate.Interpolates.Count - 1, tn);
                Storage.Instruments.Interpolate.Interpolates[Storage.Instruments.Interpolate.Interpolates.Count - 1].AsociatedNode = tn;
                BW_ProcessNodes.RunWorkerAsync();
            }

            IForm.Dispose();
        }

        private void caclulateSectorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RunSector();
        }

        public void RunSector()
        {
            if (!Storage.IsInitialized) return;
            if (File.Exists(Storage.Instruments.SectorExporter.Sector.name + "RESULTS\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".lock"))
                File.Delete(Storage.Instruments.SectorExporter.Sector.name + "RESULTS\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".lock");
            string path = Storage.Instruments.SectorExporter.Sector.name + Path.GetFileNameWithoutExtension(DataFile.Name);
            ProcessStartInfo psi = new ProcessStartInfo(simPath, simArg + Storage.Threads.ToString() + ' ' + path);
            try
            {
                Process Calculate = Process.Start(psi);
                Calculate.WaitForExit();
            }
            catch
            {
                MessageBox.Show("Some troubles with launcher. Please check simulator parameters (type, thread number)");
            }
        }

        public void RunFullModel()
        {
            if (!Storage.IsInitialized) return;

            string path = DataFile.Name;
            ProcessStartInfo psi = new ProcessStartInfo(simPath, simArg + Storage.Threads.ToString() + ' ' + path);
            Process Calculate = Process.Start(psi);
        }
        private void glc_map_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (Storage.Vizualization.Map.FlatWellList == null || Storage.Vizualization.Map.FlatWellList.Length == 0)
                return;
            if (Storage.Vizualization.Map.FlatWellList[IJ[0], IJ[1]] != null)
            {
                if (!Storage.IsInitialized || Storage.Wells.Count == 0) return;
                //count++;
                //if (count == 1)
                //{
                //    plot = new Windows.DataChartScreen(Storage, Storage.Vectors, -1);
                //    //plot.Show();
                //    if (File.Exists(DataFile.Dir + "\\Essence\\plot.set"))
                //        plot.ReadSettings(DataFile.Dir + "\\Essence\\plot.set");
                //    plot.listTemplates.SelectedItems.Clear();
                //    plot.listTemplates.SelectedIndex = 1;
                //}
                //plot.Show();
                //plot.listNames.SelectedItems.Clear();
                //plot.listNames.SelectedIndex = plot.listNames.FindString(Storage.Vizualization.Map.FlatWellList[IJ[0], IJ[1]]);
                if (plots.Count == 0)
                {
                    Windows.DataChartScreen plot = new Windows.DataChartScreen(Storage, Storage.Vectors, plots.Count);
                    if (File.Exists(DataFile.Dir + "\\Essence\\plot.set"))
                        plot.ReadSettings(DataFile.Dir + "\\Essence\\plot.set");
                    plot.listTemplates.SelectedItems.Clear();
                    plot.listTemplates.SelectedIndex = 1;
                    plot.listNames.SelectedItems.Clear();
                    plot.listNames.SelectedIndex = plot.listNames.FindString(Storage.Vizualization.Map.FlatWellList[IJ[0], IJ[1]]);
                    plots.Add(plot);
                    plot.Show();
                }
                else
                {
                    int num = -1;
                    for (int i = 0; i < plots.Count; i++)
                    {
                        if (!plots[i].IsSync)
                        {
                            plots[i].Show();
                            plots[i].listNames.SelectedItems.Clear();
                            plots[i].listNames.SelectedIndex = plots[i].listNames.FindString(Storage.Vizualization.Map.FlatWellList[IJ[0], IJ[1]]);
                        }
                        else
                            num = i;
                    }
                    if (num != -1)
                    {
                        plots[num].Show();
                        plots[num].listNames.SelectedItems.Clear();
                        plots[num].listNames.SelectedIndex = plots[num].listNames.FindString(Storage.Vizualization.Map.FlatWellList[IJ[0], IJ[1]]);
                    }
                }

            }
        }

        private void exportTxtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            TV_boxes.SelectedNodes = new ArrayList();
            TV_boxes.Nodes.Clear();
            TV_Props.Nodes.Clear();

            glc_intersectionI.Enabled = false;
            glc_intersectionJ.Enabled = false;
            glc_map.Enabled = false;

            glc_intersectionI.Visible = false;
            glc_intersectionJ.Visible = false;
            glc_map.Visible = false;

            BinReaders BR = new BinReaders();
            BR.ReadINIT_Headers(DataFile.INIT, Storage, DataFile);
            BR.ReadINIT(DataFile.INIT, Storage, DataFile);
            FillPropsList();

            UpdateDL_Cross();
            UpdateDL_Map();
            UpdateDL_InterI();
            UpdateDL_InterJ();

            BW_ProcessNodes.RunWorkerAsync();

            glc_intersectionI.Enabled = true;
            glc_intersectionJ.Enabled = true;
            glc_map.Enabled = true;

            glc_intersectionI.Visible = true;
            glc_intersectionJ.Visible = true;
            glc_map.Visible = true;

            SetupViewport(ref glc_map);
            SetupViewport(ref glc_intersectionI);
            SetupViewport(ref glc_intersectionJ);

            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            glc_map.Invalidate();

            TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1) + "-" + (Storage.Vizualization.KRange[1] + 1);
            statisticsControl1.UpdateInfo();

            sw.Stop();
            LogBox.Add("Loaded in " + sw.Elapsed);
            State.Text = "Ready";
            sw.Reset();

            EssFile = new FileStream(EssFile.Name, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            EssFileRead = new StreamReader(EssFile);

            ReadEssFile(EssFile.Name, false);

            EssFileRead.Dispose();

            return;
        }

        bool drawNNC = false;

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            drawNNC = !drawNNC;
            UpdateDL_Map();
            UpdateDL_InterI();
            UpdateDL_InterJ();
            glc_map.Invalidate();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            IsTOF = true;
            Storage.Vizualization.Map.MakeSLmap();

        }

        private void addProjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            openFileDialog1.Filter = ".ess|*.ess|.txt|*.txt";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                IsExport = true;
                EssFile = new FileStream(openFileDialog1.FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                EssFileRead = new StreamReader(EssFile);
                bool old = openFileDialog1.FileName.ToLower().Contains(".txt");

                ReadEssFile(EssFile.Name, old);

                EssFileRead.Dispose();
                openFileDialog1.Dispose();
            }
        }

        private string ConvertOldToNew(string str, string T, out string t, bool IsRead)
        {
            t = "";
            if (str != null)
            {
                string temp = str.Replace(' ', '\t').Trim();
                do
                {
                    temp = temp.Replace("\t\t", "\t");
                }
                while (temp.Contains("\t\t"));

                string tag = "";
                string[] split = temp.Split('\t');
                temp = "";
                t = T;
                if (split[0] != "" && !split[0].Contains("--"))
                {
                    #region Operators
                    switch (split[0].ToUpper())
                    {
                        case "BULLEYE":
                            t = "BE";
                            break;
                        case "REDUCE":
                            t = "RD";
                            break;
                        case "RESTORE":
                            t = "RS";
                            break;
                        case "ENDBULLEYE":
                            t = "";
                            break;
                        case "ENDRESTORE":
                            t = "";
                            break;
                        case "ENDREDUCE":
                            t = "";
                            break;
                        case "CUTOFF":
                            t = "CO";
                            temp = "True" + '\t';
                            temp += "Cutoff " + split[1] + ' ' + split[3] + ' ' + split[2];
                            temp += '\t';
                            temp += "CO " + split[1] + ' ';
                            if (split[3].ToUpper().Equals("MIN"))
                                temp += split[2] + ' ' + float.MaxValue.ToString();
                            else
                                temp += "0 " + split[2];
                            break;
                        case "NOISE":
                            t = "NO";
                            temp = "True" + '\t';
                            temp += "Noise " + split[1];
                            temp += '\t';
                            temp += "NO " + split[1];
                            break;
                        default:
                            if (IsRead)
                            {
                                temp = "True" + '\t';
                                switch (T)
                                {
                                    #region BE
                                    case "BE":
                                        double x, X, y, Y, x_mean, y_mean, ang, mult, add;
                                        int md = 1, I, J, K1, K2;
                                        string angle = "0", mode = "mode:1";
                                        ang = 0;
                                        foreach (string s in split)
                                        {
                                            if (s.ToUpper().Contains("ANGLE"))
                                            {
                                                angle = s.Substring(s.IndexOf('=') + 1);
                                                ang = Convert.ToDouble(angle);
                                                break;
                                            }
                                        }
                                        switch (split[11].ToUpper())
                                        {
                                            case "MERGE":
                                                mode = "mode:1";
                                                md = 1;
                                                break;
                                            case "RESET":
                                                mode = "mode:0";
                                                md = 0;
                                                break;
                                            case "MAX":
                                                mode = "mode:3";
                                                md = 3;
                                                break;
                                            case "MIN":
                                                mode = "mode:2";
                                                md = 2;
                                                break;

                                        }
                                        I = Convert.ToInt32(split[1]);
                                        J = Convert.ToInt32(split[2]);
                                        K1 = Convert.ToInt32(split[3]);
                                        K2 = Convert.ToInt32(split[4]);
                                        mult = Convert.ToDouble(split[5]);
                                        add = Convert.ToDouble(split[6]);
                                        X = Convert.ToDouble(split[7]);
                                        Y = Convert.ToDouble(split[8]);
                                        x = Convert.ToDouble(split[9]);
                                        y = Convert.ToDouble(split[10]);
                                        x_mean = (x + X) / 2;
                                        y_mean = (y + Y) / 2;
                                        tag = T + ' ' + mult + ' ' + add + ' ' + split[0] + ' ' + (I - 1) + ' ' + (J - 1) + ' ' + (K1 - 1) + ' ' +
                                            (K2 - 1) + ' ' + x_mean + ' ' + y_mean + ' ' + angle + ' ' + md + ' ' + '\t' + SystemInformation.UserName;
                                        temp += "BullEye" + ' ' + split[0] + "*" + mult + "+" + add + ' ' + "Center:" + I + "/" + J + ";"
                                            + ' ' + "K:" + K1 + "/" + K2 + ";" + ' ' + "range:" + x_mean + "/" + y_mean + ";" + ' '
                                            + "angle:" + angle + ";" + ' ' + mode + '\t' + tag;
                                        break;
                                    #endregion
                                    #region RD
                                    case "RD":
                                        int II, JJ, kk1, kk2;
                                        double m, d, freq, XX, xx, YY, yy, x_m, y_m, inner, angl, min, max;
                                        II = Convert.ToInt32(split[1]);
                                        JJ = Convert.ToInt32(split[2]);
                                        kk1 = Convert.ToInt32(split[3]);
                                        kk2 = Convert.ToInt32(split[4]);
                                        m = Convert.ToDouble(split[5]);
                                        d = Convert.ToDouble(split[6]);
                                        freq = Convert.ToDouble(split[7]);
                                        XX = Convert.ToDouble(split[8]);
                                        YY = Convert.ToDouble(split[9]);
                                        xx = Convert.ToDouble(split[10]);
                                        yy = Convert.ToDouble(split[11]);
                                        x_m = (xx + XX) / 2;
                                        y_m = (yy + YY) / 2;
                                        inner = Convert.ToDouble(split[12]);
                                        angl = 0;
                                        max = 0;
                                        min = 0;
                                        foreach (string s in split)
                                        {
                                            if (s.ToUpper().Contains("ANGLE"))
                                                angl = Convert.ToDouble(s.Substring(s.IndexOf('=') + 1));
                                            if (s.ToUpper().Contains("MAX"))
                                                max = Convert.ToDouble(s.Substring(s.IndexOf('=') + 1));
                                            if (s.ToUpper().Contains("MIN"))
                                                min = Convert.ToDouble(s.Substring(s.IndexOf('=') + 1));
                                        }
                                        tag = T + ' ' + split[0] + ' ' + (II - 1) + ' ' + (JJ - 1) + ' ' + (kk1 - 1) + ' ' +
                                            (kk2 - 1) + ' ' + m + ' ' + d + ' ' + freq + ' ' + x_m + ' ' + y_m + ' ' + inner + ' ' + angl + ' ' + min + ' ' + max + ' ' + '\t' + SystemInformation.UserName;
                                        temp += "Reduce" + ' ' + split[0] + ' ' + "I/J:" + ' ' + II + "/" + JJ + " K-Range: " + kk1 + "-" + kk2 +
                                            " M:" + m + " dis:" + d + " freq:" + freq + " Radius: " + x_m + "/" + y_m + "~" + inner + " Angle: " + angl + " Min/Max: " + min + "/" + max + '\t' + tag;
                                        break;
                                    #endregion
                                    #region RS
                                    case "RS":
                                        int I1, J1, I2, J2, k1, k2, width;
                                        I1 = Convert.ToInt32(split[0]);
                                        J1 = Convert.ToInt32(split[1]);
                                        I2 = Convert.ToInt32(split[2]);
                                        J2 = Convert.ToInt32(split[3]);
                                        k1 = Convert.ToInt32(split[4]);
                                        k2 = Convert.ToInt32(split[5]);
                                        width = Convert.ToInt32(split[6]);
                                        tag = T + ' ' + (I1 - 1) + ' ' + (J1 - 1) + ' ' + (I2 - 1) + ' ' + (J2 - 1) + ' ' + (k1 - 1) + ' ' + (k2 - 1) + ' ' + width + ' ' + '\t' + SystemInformation.UserName;
                                        temp += "Restore" + ' ' + I1 + "/" + J1 + ' ' + I2 + "/" + J2 + ' ' + k1 + "-" + k2 + ' ' + "Width: " + width + '\t' + tag;
                                        break;
                                    #endregion
                                    #region FILL
                                    case "MULTIPLY":
                                        break;
                                    case "ADD":
                                        break;
                                    case "EQUALS":
                                        break;
                                    #endregion
                                    default:
                                        break;
                                }
                            }
                            else
                                t = "";
                            break;
                    }
                    #endregion
                }
                if (split[0].Contains("--*GROUP"))
                {
                    t = "Group";
                    temp = "True" + '\t' + split[1].Replace("*--", "") + '\t' + t;
                }
                if (split[0].Contains("--*ENDGROUP"))
                {
                    t = "endgroup";
                    temp = "True" + '\t' + split[1].Replace("*--", "") + '\t' + t;
                }
                //if (split[0].Contains("--*"))
                //{
                //    t = "Group";
                //    temp = "True" + '\t' + split[0].Replace("--*", "").Replace("*--", "") + '\t' + t;
                //}
                return temp;
            }
            else
                return null;
        }

        private void exportEss(TreeNodeCollection Nodes, StreamWriter Ess, string comment)
        {
            string[] bulleye = new string[Nodes.Count];
            string[] reduce = new string[Nodes.Count];
            string[] restore = new string[Nodes.Count];
            //string[] interp;
            int bc = 0, rdc = 0, rsc = 0;
            foreach (TreeNode trn in Nodes)
            {
                if (trn.Checked)
                {
                    string[] split = trn.Tag.ToString().Split(' ');
                    switch (split[0])
                    {
                        #region BULLEYE
                        case "BE":
                            string grid = split[3];
                            string mult = split[1];
                            string add = split[2];
                            string IndI = (Convert.ToInt32(split[4]) + 1).ToString();
                            string IndJ = (Convert.ToInt32(split[5]) + 1).ToString();
                            string K1 = (Convert.ToInt32(split[6]) + 1).ToString();
                            string K2 = (Convert.ToInt32(split[7]) + 1).ToString();
                            string XX = split[8];
                            string YY = split[9];
                            string Angle = "ANGLE=" + split[10];
                            string type = " ";
                            switch (split[11])
                            {
                                case "1":
                                    type = "MERGE";
                                    break;
                                case "0":
                                    type = "RESET";
                                    break;
                                case "2":
                                    type = "MIN";
                                    break;
                                case "3":
                                    type = "MAX";
                                    break;
                            }
                            bulleye[bc] = grid + ' ' + IndI + ' ' + IndJ + ' ' + K1 + ' ' + K2 + ' ' + mult + ' ' + add + ' ' + XX + ' ' + YY + ' ' + XX + ' ' + YY + ' ' + type + ' ' + Angle;
                            bulleye[bc] += comment;
                            bc++;
                            break;
                        #endregion
                        #region RESTORE
                        case "RS":
                            string I1 = (Convert.ToInt32(split[1]) + 1).ToString();
                            string J1 = (Convert.ToInt32(split[2]) + 1).ToString();
                            string I2 = (Convert.ToInt32(split[3]) + 1).ToString();
                            string J2 = (Convert.ToInt32(split[4]) + 1).ToString();
                            string rsK1 = (Convert.ToInt32(split[5]) + 1).ToString();
                            string rsK2 = (Convert.ToInt32(split[6]) + 1).ToString();
                            string width = split[7];
                            restore[rsc] = I1 + ' ' + J1 + ' ' + I2 + ' ' + J2 + ' ' + rsK1 + ' ' + rsK2 + ' ' + width;
                            restore[rsc] += comment;
                            rsc++;
                            break;
                        #endregion
                        #region REDUCE
                        case "RD":
                            string rdGrid = split[1];
                            string rdI = (Convert.ToInt32(split[2]) + 1).ToString();
                            string rdJ = (Convert.ToInt32(split[3]) + 1).ToString();
                            string rdK1 = (Convert.ToInt32(split[4]) + 1).ToString();
                            string rdK2 = (Convert.ToInt32(split[5]) + 1).ToString();
                            string rdMult = split[6];
                            string disp = split[7];
                            string freq = split[8];
                            string rdXX = split[9];
                            string rdYY = split[10];
                            string inner = split[11];
                            string rdAngle = "ANGLE=" + split[12];
                            string MAX = "MAX=" + split[13];
                            string MIN = "MIN=" + split[14];
                            reduce[rdc] = rdGrid + ' ' + rdI + ' ' + rdJ + ' ' + rdK1 + ' ' + rdK2 + ' ' + rdMult + ' ' + disp + ' ' + freq + ' ' + rdXX + ' ' + rdYY + ' ' + rdXX + ' ' + rdYY + ' ' + inner + ' ' + rdAngle + ' ' + MIN + ' ' + MAX;
                            reduce[rdc] += comment;
                            rdc++;
                            break;
                        #endregion
                        #region INTERPOLATION
                        case "INTERP":
                            foreach (CInstruments.CInterpolate.CInt inter in Storage.Instruments.Interpolate.Interpolates)
                            {
                                if (inter.AsociatedNode.Checked)
                                {
                                    string prop = inter.Property.Name;
                                    Ess.WriteLine("INTERPOLATION " + inter.distance.ToString());
                                    foreach (CInstruments.CInterpolate.CInt.CString str in inter.Strings)
                                    {
                                        Ess.WriteLine(str.comment + ' ' + prop + ' ' + (str.i + 1) + ' ' + (str.j + 1) + ' ' + (1 + str.k1) + ' ' + (1 + str.k2) + ' ' + str.mult);
                                    }
                                    Ess.WriteLine("ENDINTERPOLATION");
                                    Ess.WriteLine();
                                }
                            }
                            break;
                        #endregion
                        #region Group
                        case "Group":
                            Ess.WriteLine("--*GROUP " + trn.Text + "*--");
                            //comment = " --" + trn.Text;
                            Ess.WriteLine();
                            exportEss(trn.Nodes, Ess, " --" + trn.Text);
                            //comment = "";
                            break;
                        case "endgroup":
                            Ess.WriteLine();
                            //comment = "";
                            return;
                        #endregion
                        #region CUTOFF
                        case "CO":
                            Ess.WriteLine("CUTOFF " + split[1] + ' ' + split[2] + " MIN");
                            Ess.WriteLine("CUTOFF " + split[1] + ' ' + split[3] + " MAX");
                            Ess.WriteLine();
                            break;
                        #endregion
                        #region NOISE
                        case "NO":
                            Ess.WriteLine("NOISE " + split[1]);
                            Ess.WriteLine();
                            break;
                        #endregion
                    }
                }
            }
            #region WRITE
            if (bc > 0)
            {
                Ess.WriteLine("BULLEYE");
                Ess.WriteLine();
                for (int i = 0; i < bc; i++)
                {
                    Ess.WriteLine(bulleye[i]);
                }
                Ess.WriteLine();
                Ess.WriteLine("ENDBULLEYE");

                Ess.WriteLine();
            }
            if (rsc > 0)
            {
                Ess.WriteLine("RESTORE");
                Ess.WriteLine();
                for (int i = 0; i < rsc; i++)
                {
                    Ess.WriteLine(restore[i]);
                }
                Ess.WriteLine();
                Ess.WriteLine("ENDRESTORE");

                Ess.WriteLine();
            }
            if (rdc > 0)
            {
                Ess.WriteLine("REDUCE");
                Ess.WriteLine();
                for (int i = 0; i < rdc; i++)
                {
                    Ess.WriteLine(reduce[i]);
                }
                Ess.WriteLine();
                Ess.WriteLine("ENDREDUCE");
            }
            #endregion
            if (comment != "")
                Ess.WriteLine("--*ENDGROUP " + comment.Substring(3) + "*--");
        }

        private void exportEssenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream expEss = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write);
                StreamWriter Ess = new StreamWriter(expEss);
                exportEss(TV_boxes.Nodes, Ess, "");

                Ess.Flush();
                Ess.Dispose();
            }
        }

        private void TV_Props_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.FullPath.Contains("DYNAMIC") || e.Node.FullPath.Contains("INPUT")) return;
            Windows.Cutoff Ctf = new Windows.Cutoff(Storage, TV_Props.SelectedNode.Text);
            Ctf.Show(Main_Form.ActiveForm);
            Ctf.Text = TV_Props.SelectedNode.Text;
        }

        private void TB_Krange_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            //TODO Change step for SL
            comboBox1.SelectedIndex = Math.Min(trackBar1.Value, Storage.Vectors.PARAMS.Count - 1);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (comboBox1.SelectedIndex == Storage.Vectors.PARAMS.Count) return;

            if (Storage.Vizualization.Tag == "d")
            {
                Storage.Vizualization.CurrentPropertyD = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN[Storage.Vizualization.PropName];
                Storage.Vizualization.Map.Update();
            }
            if (SLButton.Checked && comboBox1.SelectedIndex > 0)
            {
                trackBar1.Value = comboBox1.SelectedIndex;
                Storage.Streamlines.Lines.Clear();
                Storage.Streamlines.GenInitialState();
                Storage.Streamlines.TraceAll();
                UpdateDL_SL();
                updateDL_SlI();
                updateDL_SlJ();
            }
            glc_map.Invalidate();
            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            //Storage.Vizualization.Map.GenerateFlatWellList(comboBox1.SelectedIndex);
            trackBar1.Value = comboBox1.SelectedIndex;
            UpdateDL_Wells();
            UpdateDL_InterI();
            UpdateDL_InterJ();
            if (DiagCheck.Checked)
            {
                PaintDiagrams();
            }
            if (Storage.ex != null)
                if (Storage.ex.Created)
                {
                    Storage.ex.SendValuesCP();
                    Storage.ex.Text = comboBox1.SelectedItem.ToString();
                    Storage.ex.WellListGraph();
                    Storage.ex.PlotUserCP();
                }
            for (int i = 0; i < plots.Count; i++)
            {
                plots[i].RedLine();
            }
            if (IsTOF)
            {
                Storage.Vizualization.Map.MakeSLmap();
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            timer1.Stop();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Start();
            timer1.Tick += timer1_Tick;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (trackBar1.Value < trackBar1.Maximum)
            {
                trackBar1.Value++;
                comboBox1.SelectedIndex++;
                comboBox1_SelectedIndexChanged(sender, e);
            }
            else
            {
                timer1.Stop();
                timer1.Enabled = false;
            }
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized) return;
            timer1.Stop();
            timer1.Enabled = false;
            trackBar1.Value = 0;
            if (SLButton.Checked)
                SLButton.Checked = false;
            if (comboBox1.Items == null || comboBox1.Items.Count == 0)
                return;
            comboBox1.SelectedIndex = 0;
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Storage.IsInitialized)
            {
                BinReaders br = new BinReaders();
                br.UpdateProps(DataFile.XN, Storage, DataFile);
            }
        }

        private void DiagCheck_CheckedChanged(object sender, EventArgs e)
        {

            if (DiagCheck.Checked)
            {
                trackBar2.Visible = true;
                glc_map.Invalidate();
                DiagType.Visible = rates || total;
                DiagType.SelectedIndex = 0;
                PaintDiagrams();
            }
            else
            {
                trackBar2.Visible = false;
                DiagType.Visible = false;
                glc_map.Invalidate();
                UpdateDL_Wells();
            }
        }

        private void DrawCircleSector(double x0, double y0, double r, float deg)
        {
            GL.Begin(PrimitiveType.TriangleFan);
            GL.Vertex2(x0, y0);
            double xi, yi;
            for (float a = 0.0f; a <= deg; a += 1.0f)
            {
                xi = x0 + r * Math.Cos(a * Math.PI / 180);
                yi = y0 + r * Math.Sin(a * Math.PI / 180);
                GL.Vertex2(xi, yi);
            }
            GL.End();
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            glc_map.Invalidate();
            PaintDiagrams();
        }

        private void diagrammSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void DiagType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void DiagType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (DiagType.SelectedIndex == 0)
                if (rates)
                {
                    glc_map.Invalidate();
                    PaintDiagrams();
                }
                else
                {
                    MessageBox.Show("Нет данных для рисования диаграммы");
                }
            if (DiagType.SelectedIndex == 1)
                if (total)
                {
                    glc_map.Invalidate();
                    PaintDiagrams();
                }
                else
                {
                    MessageBox.Show("Нет данных для рисования диаграммы");
                }

        }

        private void toolStripButton2_Click_1(object sender, EventArgs e)
        {
            if (Storage.Wells == null) return;
            if (!Storage.IsInitialized || Storage.Wells.Count == 0) return;
            Windows.DataChartScreen Plot = new Windows.DataChartScreen(Storage, Storage.Vectors, plots.Count);
            if (File.Exists(DataFile.Dir + "\\Essence\\plot.set"))
                Plot.ReadSettings(DataFile.Dir + "\\Essence\\plot.set");
            if (Plot.listNames.Items.Count > 0)
                Plot.listNames.SelectedIndex = 0;
            if (Plot.listTemplates.Items.Count > 0)
                Plot.listTemplates.SelectedIndex = 0;
            if (Plot.listVectors.Items.Count > 0)
                Plot.listVectors.SelectedIndex = 0;
            plots.Add(Plot);
            plots[plots.Count - 1].Show();
        }

        private void loadVectorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            UpdateVectors();
            //double difference = Math.Abs(File.GetLastWriteTime(DataFile.UNSMRY).ToOADate() - DateTime.Now.ToOADate());
            //BackgroundWorker bgW = new BackgroundWorker();
            //bgW.WorkerSupportsCancellation = true;
            //if (Math.Abs(File.GetLastWriteTime(DataFile.UNSMRY).ToOADate() - DateTime.Now.ToOADate()) < 0.01)
            //    bgW.DoWork += UpdateVectorsBG;
        }

        private void UpdateVectorsBG(object sender, DoWorkEventArgs e)
        {
            do
            {
                BinReaders br = new BinReaders();
                if (DataFile.SMSPEC != null && DataFile.UNSMRY != null)
                {
                    br.ReadSMSPEC(DataFile.SMSPEC, Storage.Vectors);
                    br.ReadUNSMRY(DataFile.UNSMRY, Storage.Vectors);
                    if (plot != null)
                        if (plot.Created)
                            plot.UpdateGridData();
                    State.Text = "Vectors loaded";
                }
            } while (Math.Abs(File.GetLastWriteTime(DataFile.UNSMRY).ToOADate() - DateTime.Now.ToOADate()) < 0.01);
        }

        public void UpdateVectors()
        {
            BinReaders br = new BinReaders();
            if (DataFile.SMSPEC != null && DataFile.UNSMRY != null)
            {
                br.ReadSMSPEC(DataFile.SMSPEC, Storage.Vectors);
                br.ReadUNSMRY(DataFile.UNSMRY, Storage.Vectors);
                if (plot != null)
                    if (plot.Created)
                        plot.UpdateGridData();
                State.Text = "Vectors loaded";
            }
        }

        private void TB_IJRange_Click(object sender, EventArgs e)
        {

        }

        private void insertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //TODO update exe
        }

        private void loadTrajectoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            openFileDialog1.Filter = "*.CNT|*.CNT";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                CStorage.Trajectories tr = new CStorage.Trajectories(Storage, openFileDialog1.FileName);
                showHideTrajectoriesToolStripMenuItem.Visible = true;
                show_trajectory = true;
                UpdateDL_Map();
                UpdateDL_InterI();
                UpdateDL_InterJ();
                loadTrajectoriesToolStripMenuItem.BackColor = Color.Green;
            }
        }

        private void loadSchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            openFileDialog1.Filter = "*.sch|*.sch|*.inc|*.inc|*.txt|*.txt|*.*|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (Storage.sch != null)
                    Storage.sch.Dispose();
                Storage.sch = new CStorage.Schedule(Storage, openFileDialog1.FileName);
                State.Text = "Schedule loaded";
                if (File.Exists(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sch"))
                    File.Delete(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sch");
                File.Copy(openFileDialog1.FileName, DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".sch");
                events = true;
                UpdateDL_Map();
                loadSchToolStripMenuItem.BackColor = Color.Green;
            }
        }

        private void showHideTrajectoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            show_trajectory = !show_trajectory;
            State.Text = "Trajectories loaded";
            UpdateDL_Map();
        }

        private void wellFilterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            Windows.WellFilter WF = new Windows.WellFilter(Storage);
            WF.Show();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            KRange = !KRange;
            if (KRange)
            {
                K1 = Math.Max(Storage.Vizualization.KRange[0], 0);
                K2 = Math.Min(Storage.Vizualization.KRange[1], Storage.GridInfo.NK - 1);
            }
            else
            {
                K1 = 0;
                K2 = Storage.GridInfo.NK - 1;
            }

            glc_intersectionI.Invalidate();
            glc_intersectionJ.Invalidate();
            UpdateDL_InterI();
            UpdateDL_InterJ();
        }

        private void saveMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            Bitmap bmp = new Bitmap(glc_map.Width, glc_map.Height);
            System.Drawing.Imaging.BitmapData data = bmp.LockBits(glc_map.ClientRectangle, System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            GL.ReadPixels(0, 0, glc_map.ClientSize.Width, glc_map.ClientSize.Height, OpenTK.Graphics.OpenGL.PixelFormat.Bgr, PixelType.UnsignedByte, data.Scan0);
            bmp.UnlockBits(data);
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
            saveFileDialog1.Filter = "*.jpeg|*.jpeg|*.png|*.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                bmp.Save(saveFileDialog1.FileName);
            }
            bmp.Dispose();
            //TODO save map as bitmap or as GRD
        }

        private void statisticsControl1_Load(object sender, EventArgs e)
        {

        }

        private void MenuFileExit_Click(object sender, EventArgs e)
        {
            DialogResult x = MessageBox.Show("Close programm?", "Close", MessageBoxButtons.YesNo);
            if (x == DialogResult.Yes)
                Close();
        }

        private void leftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            Bitmap bmp = new Bitmap(glc_intersectionI.Width, glc_intersectionI.Height);
            System.Drawing.Imaging.BitmapData data = bmp.LockBits(glc_intersectionI.ClientRectangle, System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            GL.ReadPixels(0, 0, glc_intersectionI.ClientSize.Width, glc_intersectionI.ClientSize.Height, OpenTK.Graphics.OpenGL.PixelFormat.Bgr, PixelType.UnsignedByte, data.Scan0);
            bmp.UnlockBits(data);
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
            saveFileDialog1.Filter = "*.jpeg|*.jpeg|*.png|*.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                bmp.Save(saveFileDialog1.FileName);
            }
            bmp.Dispose();
        }

        private void rightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            Bitmap bmp = new Bitmap(glc_intersectionJ.Width, glc_intersectionJ.Height);
            System.Drawing.Imaging.BitmapData data = bmp.LockBits(glc_intersectionJ.ClientRectangle, System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            GL.ReadPixels(0, 0, glc_intersectionJ.ClientSize.Width, glc_intersectionJ.ClientSize.Height, OpenTK.Graphics.OpenGL.PixelFormat.Bgr, PixelType.UnsignedByte, data.Scan0);
            bmp.UnlockBits(data);
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
            saveFileDialog1.Filter = "*.jpeg|*.jpeg|*.png|*.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                bmp.Save(saveFileDialog1.FileName);
            }
            bmp.Dispose();
        }

        private void saveIntersectionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {

        }

        private void showEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.WellEvents we = new Windows.WellEvents(Storage);
            we.Text = CurrentWell;
            we.Show();
            //TODO show well events
        }

        private void MenuFile_Click(object sender, EventArgs e)
        {

        }

        #region Fill&Smooth&Erase
        private void Fill_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TSButtonBullEye.Checked = false;
            TSButtonReduce.Checked = false;
            TSButtonRestore.Checked = false;
            Erase.Checked = false;
            TSButtonPicker.Checked = false;
            Smooth.Checked = false;
            TSButtonBullEye.Enabled = false;
            TSButtonPicker.Enabled = false;
            TSButtonReduce.Enabled = false;
            TSButtonRestore.Enabled = false;
            Smooth.Enabled = false;
            Erase.Enabled = false;
            Fill.Checked = true;
            Storage.Instruments.Fill = new CInstruments.CFill(Storage);
            mode = 4;
            brush = new Windows.Brush(Storage);
            brush.Text = "Fill";
            brush.Show();
        }

        private void contextMenuStrip3_Opening(object sender, CancelEventArgs e)
        {

        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TSButtonBullEye.Checked = false;
            TSButtonReduce.Checked = false;
            TSButtonRestore.Checked = false;
            Erase.Checked = false;
            TSButtonPicker.Checked = false;
            Fill.Checked = false;
            TSButtonBullEye.Enabled = false;
            TSButtonPicker.Enabled = false;
            TSButtonReduce.Enabled = false;
            TSButtonRestore.Enabled = false;
            Fill.Enabled = false;
            Erase.Enabled = false;
            Smooth.Checked = true;
            mode = 5;
            brush = new Windows.Brush(Storage);
            brush.Text = "Smooth";
            brush.Show();
        }

        private void toolStripButton10_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TSButtonBullEye.Checked = false;
            TSButtonReduce.Checked = false;
            TSButtonRestore.Checked = false;
            Smooth.Checked = false;
            TSButtonPicker.Checked = false;
            Fill.Checked = false;
            TSButtonBullEye.Enabled = false;
            TSButtonPicker.Enabled = false;
            TSButtonReduce.Enabled = false;
            TSButtonRestore.Enabled = false;
            Fill.Enabled = false;
            Smooth.Enabled = false;
            Erase.Checked = true;
            mode = 6;
            brush = new Windows.Brush(Storage);
            brush.Text = "Erase";
            brush.Show();
        }
        #endregion

        private void updateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Updating(true);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.MessageBox.Show("Current version: " + Application.ProductVersion.ToString() + '\n' +
                "Build date " + BuildDate + '\n' +
                "Questions & suggestions send to MRogozinskij@eastpetrotech.com");
        }

        private void Updating(bool IsManual)
        {
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
                return;
            BytesRoad.Net.Ftp.FtpClient client = new BytesRoad.Net.Ftp.FtpClient();
            client.PassiveMode = true;
            int TimeoutFTP = 30000;
            string FTP_SERVER = "ftp.siamoil.ru";
            int FTP_PORT = 21;
            string FTP_USER = "tnnc_soroch";
            string FTP_PASSWORD = "Ph4Bu8";
            bool IsUpdate = false;
            try
            {
                client.PassiveMode = true;
                client.Connect(TimeoutFTP / 30, FTP_SERVER, FTP_PORT);
                client.Login(TimeoutFTP, FTP_USER, FTP_PASSWORD);

                client.ChangeDirectory(TimeoutFTP, "/RogozinskiyMI/VE");

                #region SendUserList
                client.GetFile(TimeoutFTP, "userList.txt", "userList.txt");
                string[] users = File.ReadAllLines("userList.txt");
                string current = Environment.MachineName + ' ' + DateTime.Now.ToString();
                if (users.Length > 0)
                {
                    bool AlreadyPresent = false;
                    for (int i = 0; i < users.Length; i++)
                    {
                        if (users[i].Contains(Environment.MachineName))
                        {
                            users[i] = current;
                            AlreadyPresent = true;
                        }
                    }
                    File.WriteAllLines("userList.txt", users);
                    if (!AlreadyPresent)
                        File.AppendAllText("userList.txt", current);
                }
                else
                {
                    File.WriteAllText("userList.txt", current);
                }
                client.PutFile(TimeoutFTP, "userList.txt", "userList.txt");
                File.Delete("userList.txt");
                #endregion

                string vers = Application.ProductVersion.ToString();
                client.GetFile(TimeoutFTP, "vers.txt", "vers.txt");
                string[] newvers = File.ReadAllLines("vers.txt");
                File.Delete("vers.txt");
                if (vers.Equals(newvers[0]))
                    if (IsManual)
                        System.Windows.Forms.MessageBox.Show("This version is the newest");
                    else
                        return;
                else
                {
                    int _old = Convert.ToInt32(vers.Replace(".", ""));
                    int _new = Convert.ToInt32(newvers[0].Replace(".", ""));
                    if (_old > _new)
                        if (IsManual)
                            System.Windows.Forms.MessageBox.Show("This version is the newest");
                        else
                            return;
                    else
                    {
                        client.GetFile(TimeoutFTP, "new.txt", "new.txt");
                        string[] message = File.ReadAllLines("new.txt");
                        File.Delete("new.txt");
                        string mess = "";
                        for (int i = 0; i < message.Length; i++)
                        {
                            int v = Convert.ToInt32(message[i].Substring(0, 7).Split(' ')[0].Replace(".", ""));
                            if (v > _old)
                                mess = mess + message[i] + "\n";
                        }
                        DialogResult x = MessageBox.Show(mess + "\n Update?", "New version is available.", MessageBoxButtons.YesNo);
                        if (x == DialogResult.Yes)
                        {
                            client.GetFile(TimeoutFTP, "download.exe", "download.exe");
                            System.Diagnostics.Process.Start("download.exe");
                            IsUpdate = true;
                        }
                    }
                }
                client.Disconnect(TimeoutFTP);
            }
            catch
            {
                return;
            }
            finally
            {
                if (IsUpdate)
                    Close();
            }
        }

        private void reExportAdditionalFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReExportTextFiles();
        }

        public void ReExportTextFiles()
        {
            string[] read = File.ReadAllLines(Storage.MF.DataFile.Dir + "\\Essence\\" + Storage.MF.DataFile.root + ".sec");
            string[] box = read[1].Split(' ');
            Storage.Instruments.SectorExporter.SetupBox(Convert.ToInt32(box[0]), Convert.ToInt32(box[2]), Convert.ToInt32(box[1]), Convert.ToInt32(box[3]));
            Storage.Instruments.SectorExporter.Sector.name = read[0];
            if (!read[0].EndsWith("\\"))
                Storage.Instruments.SectorExporter.Sector.name += "\\";

            BackgroundWorker BW_Data;

            BW_Data = new BackgroundWorker();
            BW_Data.WorkerReportsProgress = true;
            BW_Data.DoWork += Storage.Instruments.SectorExporter.ProcessDATA;
            BW_Data.RunWorkerAsync();
            while (BW_Data.IsBusy)
            {
                Thread.Sleep(200);
                Application.DoEvents();
            }
            State.Text = "DATA-File exported";
            BW_Data.Dispose();
        }

        private void gridFilterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            Windows.GridFilter GF = new Windows.GridFilter(Storage);
            if (GF.ShowDialog() == DialogResult.OK)
            {
                Storage.FilterNum = Storage.IndexOfFilter(GF.FilterList.Text);
                if (Storage.IndexOfFilter(GF.FilterList.Text) != -1)
                {
                    Storage.Filters[Storage.FilterNum].Define();
                    Storage.Vizualization.KRange[0] = Storage.Filters[Storage.FilterNum].k1;
                    Storage.Vizualization.KRange[1] = Storage.Filters[Storage.FilterNum].k2;
                    TB_Krange.Text = (Storage.Vizualization.KRange[0] + 1).ToString() + '-' + (Storage.Vizualization.KRange[1] + 1).ToString();
                    Storage.Vizualization.Map.Update();
                    UpdateDL_Map();
                    glc_map.Invalidate();
                }
            }
            else
            {
                Storage.FilterNum = -1;
            }
        }

        private void MapType_Click(object sender, EventArgs e)
        {

        }

        private void TV_Props_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                GridsMenu.Items[0].Visible = false;
                GridsMenu.Items[5].Visible = false;
                GridsMenu.Items[6].Visible = false;
                if (TV_Props.SelectedNode.Tag != null)
                {
                    if (TV_Props.SelectedNode.Tag.ToString().Contains("i"))
                    {
                        GridsMenu.Items[0].Text = "Save initial grid";
                        GridsMenu.Items[0].Visible = true;
                    }
                    if (TV_Props.SelectedNode.Tag.ToString().Contains("o"))
                    {
                        GridsMenu.Items[0].Text = "Save modified grid";
                        GridsMenu.Items[0].Visible = true;
                        GridsMenu.Items[5].Visible = true;
                        GridsMenu.Items[6].Visible = true;
                    }
                    if (TV_Props.SelectedNode.Tag.ToString().Contains("d"))
                    {
                        GridsMenu.Items[0].Text = "Save on current step";
                        GridsMenu.Items[0].Visible = true;
                    }
                    if (TV_Props.SelectedNode.Tag.ToString().Contains("l"))
                    {
                        GridsMenu.Items[0].Text = "Save created grid";
                        GridsMenu.Items[0].Visible = true;
                    }
                }
                else
                {
                    if (TV_Props.SelectedNode.Text.Equals("INPUT"))
                    {
                        GridsMenu.Items[0].Text = "Save all initial grids";
                        GridsMenu.Items[0].Visible = true;
                    }
                    if (TV_Props.SelectedNode.Text.Equals("OUTPUT"))
                    {
                        GridsMenu.Items[0].Text = "Save all modified grids";
                        GridsMenu.Items[0].Visible = true;
                    }
                    if (TV_Props.SelectedNode.Text.Equals("DYNAMIC"))
                    {
                        GridsMenu.Items[0].Text = "Save all props on current step";
                        GridsMenu.Items[0].Visible = true;
                    }
                    if (TV_Props.SelectedNode.Text.Equals("LOAD"))
                    {
                        GridsMenu.Items[0].Text = "Save all created grids";
                        GridsMenu.Items[0].Visible = true;
                    }
                }
            }
            else
            {
                ResetColor = false;
            }
        }

        private void saveGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            string path = ExportPath + '\\' + TV_Props.SelectedNode.Text + suffix;
            saveFileDialog1 = new SaveFileDialog();
            if (TV_Props.SelectedNode.Tag != null)
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    path = saveFileDialog1.FileName;
                }
            switch (GridsMenu.Items[0].Text)
            {
                case "Save initial grid":
                    ExportGrid(path, TV_Props.SelectedNode.Text, "i");
                    break;
                case "Save modified grid":
                    ExportGrid(path, TV_Props.SelectedNode.Text, "o");
                    break;
                case "Save all initial grids":
                    foreach (CStorage.CInitialProperty prop in Storage.Props.Static.Prop)
                    {
                        ExportGrid(ExportPath + '\\' + prop.Name + suffix, prop.Name, "i");
                    }
                    break;
                case "Save all modified grids":
                    foreach (CStorage.CInitialProperty prop in Storage.Props.Static.Prop)
                    {
                        ExportGrid(ExportPath + '\\' + prop.Name + suffix, prop.Name, "o");
                    }
                    break;
                case "Save created grid":
                    ExportGrid(path, TV_Props.SelectedNode.Text, "l");
                    break;
                case "Save all created grids":
                    foreach (CStorage.CInitialProperty prop in Storage.Props.Created.Prop)
                    {
                        ExportGrid(ExportPath + '\\' + prop.Name + suffix, prop.Name, "l");
                    }
                    break;
                default:
                    break;
            }
        }

        private void loadGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Windows.Rename_Form rf = new Windows.Rename_Form();
                rf.Text = "Enter Grid Name";
                if (rf.ShowDialog() == DialogResult.OK)
                {
                    TV_Props.BeginUpdate();
                    if (TV_Props.Nodes.Count == 3)
                    {
                        TV_Props.Nodes.Add("LOAD");
                    }
                    int num = TV_Props.Nodes[3].Nodes.Count;
                    string name = rf.textBox1.Text.ToUpper();
                    ReadGrid(name, openFileDialog1.FileName, num);
                    string path = DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".lgrd";
                    //CreateGrid(TV_Props.Nodes[3].Nodes.Count);
                    TreeNode tn = new TreeNode();
                    tn.Tag = "l" + num.ToString();
                    tn.Text = "NEW" + num.ToString();
                    tn.Name = "l" + num.ToString();
                    TV_Props.Nodes[3].Nodes.Add(tn);
                    TV_Props.EndUpdate();
                    File.AppendAllText(path, name + " LOAD " + openFileDialog1.FileName + ' ' + tn.Text + '\n');
                }
            }
        }

        private void ReadGrid(string name, string path, int num)
        {
            if (!File.Exists(path)) return;

            CInstruments.OurReader or = new CInstruments.OurReader(new FileStream(path, FileMode.Open, FileAccess.Read));
            string read = "";
            do
            {
                read = or.ReadLine();
                if (read.IndexOf("--") >= 0)
                    read = read.Substring(0, read.IndexOf("--"));
            } while (!read.Contains(name) && read != null);
            if (read == null)
            {
                MessageBox.Show("There is no data for specified property.");
                return;
            }
            //CInstruments.CSectorExporter.CProp newProp = ReadDProperty(name, or);
            float[, ,] values = ReadDProperty(name, or);
            Storage.Props.Created.Prop.Add(new CStorage.CInitialProperty("NEW" + num, values, Storage, true));
        }

        private float[, ,] ReadDProperty(string Name, CInstruments.OurReader sr)
        {
            //CInstruments.CSectorExporter.CProp props = new CInstruments.CSectorExporter.CProp();
            //props.val = new double[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.NK];
            float[, ,] result = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.NK];
            //props.name = Name;
            int buffLen = 4 * 1024;
            char[] buffer = new char[buffLen];
            int num = 0;
            bool done = false;
            double value = double.NaN;
            bool point = false;
            bool neg = false;
            int x = 0; int y = 0; int z = 0;
            int dimmer = 0;
            int mult = 1;
            bool skipLine = false;
            char ch;
            int j;
            int exp = 0;
            bool isExp = false;
            #region reading
            do
            {
                num = sr.ReadBlock(buffer, 0, buffLen);
                for (j = 0; j < num; j++)
                {
                    ch = buffer[j];
                    switch (ch)
                    {
                        case '-':
                            if ((j + 1 == num ? sr.Peek() : buffer[j + 1]) == '-')
                                skipLine = true; // comments
                            else
                                neg = true; // negative value flag
                            break;
                        case '\n':
                        case '\r':
                            skipLine = false;
                            break;
                    }

                    if (skipLine)
                        continue;

                    switch (ch)
                    {
                        case '/':
                            done = true;
                            break;
                        case '*':
                            mult = Convert.ToInt32(value);
                            value = 0;
                            dimmer = 0;
                            point = false;
                            break;
                        case '.':
                            point = true;
                            break;
                        case 'E':
                        case 'e':
                            isExp = true;
                            value = value * (neg ? -1 : 1);
                            neg = false;
                            break;
                        case ' ':
                        case '\t':
                        case '\n':
                        case '\r':
                            if (double.IsNaN(value)) continue;

                            #region write value
                            value = value * Math.Pow(10, exp - dimmer);
                            for (int i = 0; i < mult; i++)
                            {
                                result[x, y, z] = (float)value;
                                x++;
                                if (x == Storage.GridInfo.NI)
                                {
                                    x = 0;
                                    y++;
                                    if (y == Storage.GridInfo.NJ)
                                    {
                                        y = 0;
                                        z++;
                                    }
                                }
                            }
                            mult = 1;
                            exp = 0;
                            isExp = false;
                            value = double.NaN;
                            point = false;
                            dimmer = 0;
                            neg = false;
                            #endregion

                            break;
                        case '0':
                        case '1':
                        case '2':
                        case '3':
                        case '4':
                        case '5':
                        case '6':
                        case '7':
                        case '8':
                        case '9':
                            if (isExp)
                            {
                                exp = exp * 10 + (ch - 48) * (neg ? -1 : 1);
                                break;
                            }

                            if (double.IsNaN(value)) value = 0;
                            value = value * 10 + ch - 48;
                            if (point)
                                dimmer++;
                            break;
                    }

                    if (done) break;
                }
            } while (!done);
            #endregion
            //----------------------------------------------------
            if (x != 0 || y != 0 || z != Storage.GridInfo.NK)
            {
                MessageBox.Show("Error in " + Name);
                return null;
            }

            //sr.BaseStream.Position = GetActualPosition(sr);
            sr.DiscardBufferedData();

            return result;
        }

        private void createGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            TV_Props.BeginUpdate();
            string path = DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Name) + ".lgrd";
            if (TV_Props.Nodes.Count == 3)
            {
                TV_Props.Nodes.Add("LOAD");
            }
            CreateGrid(TV_Props.Nodes[3].Nodes.Count);
            TreeNode tn = new TreeNode();
            int num = TV_Props.Nodes[3].Nodes.Count;
            tn.Tag = "l" + num.ToString();
            tn.Text = "NEW" + num.ToString();
            tn.Name = "l" + num.ToString();
            TV_Props.Nodes[3].Nodes.Add(tn);
            TV_Props.EndUpdate();
            File.AppendAllText(path, "NEW" + num.ToString() + " CREATE" + '\n');
        }

        public void CreateGrid(int n)
        {
            float[] val = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
            Parallel.For(0, Storage.GridInfo.actnum.actnumIndexes.Count, i =>
                {
                    val[i] = 1;
                });
            Storage.Props.Created.Prop.Add(new CStorage.CInitialProperty("NEW" + n.ToString(), val, Storage, true));
        }

        private void exportGridsForSectorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void statisticsControl1_DoubleClick(object sender, EventArgs e)
        {
            statisticsControl1.Handly = true;
            Windows.Cutoff Ctf = new Windows.Cutoff(Storage, Storage.Vizualization.CurrentProperty.Name);
            Ctf.Show(Main_Form.ActiveForm);
            Ctf.Text = Storage.Vizualization.CurrentProperty.Name;
        }

        private void loadReloadSectorVectorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ExportedSec.Count > 1)
            {
                Windows.DataSet ds = new Windows.DataSet(Storage);
                ds.ShowDialog();
            }
            else
                SecFile = new FileStructure(Storage.Instruments.SectorExporter.Sector.name + Path.GetFileNameWithoutExtension(DataFile.Data) + ".data");
            ReloadSecVec();
        }

        public void ReloadSecVec()
        {
            BinReaders BR = new BinReaders();
            if (SecFile.SMSPEC != null && SecFile.UNSMRY != null)
            {
                if (apr != null)
                {
                    if (apr.Run)
                    {
                        CStorage.CVector vec = new CStorage.CVector(Storage);
                        BR.ReadSMSPEC(SecFile.SMSPEC, vec);
                        BR.ReadUNSMRY(SecFile.UNSMRY, vec);
                        Storage.AllVectors.Add(vec);
                        Storage.SecVec = vec;
                        if (count != 0)
                        {
                            plot.listVectors.Items.Add("adapt:" + Storage.SecVec.creationTime.ToShortTimeString());
                            plot.listVectors.SelectedIndex = plot.listVectors.Items.Count - 1;
                        }
                        for (int i = 0; i < plots.Count; i++)
                        {
                            plots[i].listVectors.Items.Add("adapt:" + Storage.SecVec.creationTime.ToShortTimeString());
                            plots[i].listVectors.SelectedIndex = plots[i].listVectors.Items.Count - 1;
                        }
                    }
                }
                else
                {
                    BR.ReadSMSPEC(SecFile.SMSPEC, Storage.SecVec);
                    BR.ReadUNSMRY(SecFile.UNSMRY, Storage.SecVec);
                }
            }
            else
                MessageBox.Show("UNSMRY or SMSPEC file doesn't exist. Please, calculate sector.");
        }

        private void runFullModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RunFullModel();
        }

        private void diagramSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.DiagSetup DS = new Windows.DiagSetup(Storage);
            DS.RadVal.Text = mult.ToString();
            DS.TranspVal.Text = tr.ToString();
            DS.InjMult.Text = Injmult.ToString();
            DS.Type.SelectedIndex = type;
            DS.Show(Main_Form.ActiveForm);
        }

        private void ThreadNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            Storage.Threads = Math.Max(1, Math.Min(Convert.ToInt32(ThreadNum.Text), Environment.ProcessorCount));
        }

        private void autoAdaptationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.AdaptParams ap = new Windows.AdaptParams(Storage, false);
            if (Storage.Instruments.Adapt.modifiers != null)
                Storage.Instruments.Adapt.modifiers.Clear();
            Storage.Instruments.Adapt.func.Dispose();
            Storage.Instruments.Adapt.EvolMethod.func.Dispose();
            if (Storage.Instruments.Adapt.EvolMethod.modifiers != null)
                Storage.Instruments.Adapt.EvolMethod.modifiers.Clear();
            if (ap.ShowDialog() == DialogResult.OK)
            {
                Storage.Instruments.Adapt.func = ap.tf;
                foreach (CInstruments.Adaptation.Modifier mf in ap.lm)
                {
                    Storage.Instruments.Adapt.AddMod(mf);
                }
                apr = new Windows.AdaptProcess(Storage);
                apr.Show();
            }
        }

        public TreeNodeCollection GetModifiersFromSec(TreeNodeCollection tnc)
        {
            MultiSelectTreeView mstv = new MultiSelectTreeView();
            TreeNodeCollection res = mstv.Nodes;
            res.Clear();
            foreach (TreeNode tn in tnc)
            {
                if (tn.Nodes.Count > 0)
                {
                    TreeNodeCollection temp = GetModifiersFromSec(tn.Nodes);
                    foreach (TreeNode tntemp in temp)
                    {
                        res.Add(tntemp);
                    }
                }
                else
                {
                    if (IsInSec(tn.Tag.ToString()) && !tn.Tag.ToString().Split(' ')[0].Equals("ER"))
                    {
                        TreeNode temp = new TreeNode(tn.FullPath);
                        temp.Tag = tn.Tag;
                        res.Add(temp);
                    }
                }
            }
            return res;
        }

        private bool IsInSec(string tag)
        {
            bool res = true;
            string[] split = tag.Split(' ');
            switch (split[0])
            {
                case "BE":
                    break;
                case "RD":
                    break;
                case "RS":
                    break;
                case "FI":
                    break;
                case "SM":
                    break;
                case "ER":
                    break;
            }
            return res;
        }

        private void simulator_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (simulator.SelectedIndex == 0)
            {
                simPath = "eclrun.exe";
                eclVers.Visible = true;
                eclVers.SelectedIndex = 0;
                simArg = "eclipse -v " + eclVers.Text + " --np=";
            }
            else
            {
                eclVers.Visible = false;
                if (tNavPath.Equals(""))
                {
                    if (MessageBox.Show("Define path to tNav console version") == DialogResult.OK)
                    {
                        openFileDialog1.Filter = "*.exe|*.exe";
                        if (openFileDialog1.ShowDialog() == DialogResult.OK)
                        {
                            tNavPath = openFileDialog1.FileName;
                            File.WriteAllText("config.txt", tNavPath);
                        }
                    }
                }
                if (tNavPath.Equals(""))
                    return;
                simPath = tNavPath;
                simArg = "--bc-dont-correct -d --base-dest-dir=  -n ";
            }
        }

        private void simulator_Click(object sender, EventArgs e)
        {

        }

        private void runOptimizationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.AdaptParams ap = new Windows.AdaptParams(Storage, true);
            if (Storage.Instruments.Adapt.modifiers != null)
                Storage.Instruments.Adapt.modifiers.Clear();
            Storage.Instruments.Adapt.func.Dispose();
            Storage.Instruments.Adapt.EvolMethod.func.Dispose();
            if (Storage.Instruments.Adapt.EvolMethod.modifiers != null)
                Storage.Instruments.Adapt.EvolMethod.modifiers.Clear();
            if (ap.ShowDialog() == DialogResult.OK)
            {
                Storage.Instruments.Adapt.func = ap.tf;
                foreach (CInstruments.Adaptation.Modifier mf in ap.lm)
                {
                    Storage.Instruments.Adapt.AddMod(mf);
                }
                apr = new Windows.AdaptProcess(Storage);
                apr.Show();
            }
        }

        private void deleteGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            if (TV_Props.SelectedNode.Tag != null)
            {
                string tag = TV_Props.SelectedNode.Tag.ToString();
                string name = TV_Props.SelectedNode.Text;
                string[] grids;
                List<string> newGrids;
                switch (tag[0])
                {
                    case 'i':
                        Storage.Props.Static.PropN.Remove(name);
                        RemoveNodeByTag(tag, TV_Props.Nodes);
                        tag = 'o' + tag.Substring(1);
                        RemoveNodeByTag(tag, TV_Props.Nodes);
                        grids = File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Data) + ".grd");
                        newGrids = new List<string>();
                        for (int i = 0; i < grids.Length; i++)
                        {
                            if (grids[i].Equals(name))
                                continue;
                            newGrids.Add(grids[i]);
                        }
                        File.WriteAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Data) + ".grd", newGrids);
                        break;
                    case 'o':
                        Storage.Props.Static.PropN.Remove(name);
                        RemoveNodeByTag(tag, TV_Props.Nodes);
                        tag = 'i' + tag.Substring(1);
                        RemoveNodeByTag(tag, TV_Props.Nodes);
                        grids = File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Data) + ".grd");
                        newGrids = new List<string>();
                        for (int i = 0; i < grids.Length; i++)
                        {
                            if (grids[i].Equals(name))
                                continue;
                            newGrids.Add(grids[i]);
                        }
                        File.WriteAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Data) + ".grd", newGrids);
                        break;
                    case 'l':
                        int num = Convert.ToInt32(tag.Substring(1));
                        Storage.Props.Created.Prop.Remove(Storage.Props.Created.Prop[num]);
                        RemoveNodeByTag(tag, TV_Props.Nodes);
                        DownGridIndexes(TV_Props.Nodes);
                        grids = File.ReadAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Data) + ".lgrd");
                        newGrids = new List<string>();
                        for (int i = 0; i < grids.Length; i++)
                        {
                            if (grids[i].Contains(name))
                                continue;
                            newGrids.Add(grids[i]);
                        }
                        File.WriteAllLines(DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(DataFile.Data) + ".lgrd", newGrids);
                        break;
                    case 'd':
                        break;
                }
            }
        }

        private void RemoveNodeByTag(string tag, TreeNodeCollection tv)
        {
            TV_Props.BeginUpdate();
            for (int i = 0; i < tv.Count; i++)
            {
                if (tv[i].Tag != null)
                {
                    string current = tv[i].Tag.ToString();
                    if (current.Equals(tag))
                    {
                        TV_Props.Nodes.Remove(tv[i]);
                        break;
                    }
                }
                else
                {
                    RemoveNodeByTag(tag, tv[i].Nodes);
                }
            }
            TV_Props.EndUpdate();
            return;
        }

        private void DownGridIndexes(TreeNodeCollection tnc)
        {
            foreach (TreeNode tn in tnc)
            {
                if (tn.Nodes.Count > 0)
                    DownGridIndexes(tn.Nodes);
                else
                {
                    if (tn.Tag != null)
                        if (tn.Tag.ToString()[0].Equals('l'))
                        {
                            int num = Convert.ToInt32(tn.Tag.ToString().Substring(1));
                            num = Math.Max(0, Math.Min(num - 1, tnc.Count - 1));
                            tn.Tag = "l" + num.ToString();
                        }
                }
            }
            return;
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void propertiesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Windows.Tables tab = new Windows.Tables(Storage);
            tab.Show();
        }

        private void Menu1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ThreadNum_Click(object sender, EventArgs e)
        {

        }

        private void logScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Supports.GetColor.isLog = !Supports.GetColor.isLog;
            Storage.Vizualization.Map.Update();
            glc_map.Invalidate();
        }

        private void invertePaletteForWaterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (InvWater)
            {
                invertePaletteForWaterToolStripMenuItem.Image = global::Essence_graphics.Properties.Resources.no;
                InvWater = false;
                File.WriteAllText("palette.txt", "false");
            }
            else
            {
                invertePaletteForWaterToolStripMenuItem.Image = global::Essence_graphics.Properties.Resources.Trust;
                InvWater = true;
                File.WriteAllText("palette.txt", "true");
            }
            if (Storage.Vizualization.CurrentProperty.Name.Contains("SWAT"))
            {
                Supports.GetColor.inversed = InvWater;
                statisticsControl1.InvertPalette();
                Storage.Vizualization.Map.Update();
                glc_map.Invalidate();
            }
        }

        private void moveUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TV_boxes.BeginUpdate();
            ArrayList newSel = new ArrayList();
            for (int i = 0; i < TV_boxes.SelectedNodes.Count; i++)
            {
                TreeNode tn = (TreeNode)TV_boxes.SelectedNodes[i];
                if (tn.Tag.ToString().Contains("INTERP"))
                    continue;
                TreeNode selected = (TreeNode)tn.Clone();
                TV_boxes.Nodes.Insert(Math.Max(0, TV_boxes.Nodes.IndexOf(tn) - 1), selected);
                newSel.Add(selected);
                TV_boxes.Nodes.Remove(tn);
            }
            TV_boxes.SelectedNodes.Clear();
            TV_boxes.SelectedNodes = newSel;
            TV_boxes.EndUpdate();
        }

        private void moveDownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WriteEssFile(false);
            PrevTree = File.ReadAllLines("temp.ess");
            TV_boxes.BeginUpdate();
            ArrayList newSel = new ArrayList();
            for (int i = 0; i < TV_boxes.SelectedNodes.Count; i++)
            {
                TreeNode tn = (TreeNode)TV_boxes.SelectedNodes[i];
                if (tn.Tag.ToString().Contains("INTERP"))
                    continue;
                TreeNode selected = (TreeNode)tn.Clone();
                TV_boxes.Nodes.Insert(Math.Min(TV_boxes.Nodes.IndexOf(tn) + 2, TV_boxes.Nodes.Count), selected);
                newSel.Add(selected);
                TV_boxes.Nodes.Remove(tn);
            }
            TV_boxes.SelectedNodes.Clear();
            TV_boxes.SelectedNodes = newSel;
            TV_boxes.EndUpdate();
        }

        private void autoSaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Storage.IsInitialized)
                return;
            if (IsAutoSave)
            {
                autoSaveToolStripMenuItem.Image = global::Essence_graphics.Properties.Resources.no;
                IsAutoSave = false;
                if (BW_AutoSaving.IsBusy)
                    BW_AutoSaving.CancelAsync();
            }
            else
            {
                //toolStripComboBox1.Visible = true;
                autoSaveToolStripMenuItem.Image = global::Essence_graphics.Properties.Resources.Trust;
                IsAutoSave = true;
                //toolStripComboBox1.SelectedIndex = 2;
                BW_AutoSaving.RunWorkerAsync();
            }
        }

        void BW_AutoSaving_DoWork(object sender, DoWorkEventArgs e)
        {
            AutoSave(sender, e);
            //throw new NotImplementedException();
        }

        void BW_AutoSaving_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void AutoSave(object sender, DoWorkEventArgs e)
        {
            DateTime start = DateTime.Now;
            int minutes = 5;

            do
            {
                if (DateTime.Now.Subtract(new TimeSpan(0, minutes, 0)).CompareTo(start) > 0)
                {
                    start = DateTime.Now;
                    WriteEssFile(true);
                    //MessageBox.Show("Project saved");
                    State.Text = "Project saved in " + start.ToLongTimeString();
                }
            } while (IsAutoSave);
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void createForecastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Storage.IsInitialized)
            {
                Storage.Frcst = new Windows.forecast(Storage);
                Storage.Frcst.ShowDialog();
            }
        }

        private void invertIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Iinvert = !Iinvert;
            invertIToolStripMenuItem.Image = (Iinvert)? (global::Essence_graphics.Properties.Resources.Trust) : (global::Essence_graphics.Properties.Resources.no);
            exportSCHToolStripMenuItem.Enabled = (Iinvert) || (Jinvert);
        }

        private void invertJToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Jinvert = !Jinvert;
            invertJToolStripMenuItem.Image = (Jinvert)? (global::Essence_graphics.Properties.Resources.Trust) : (global::Essence_graphics.Properties.Resources.no);
            exportSCHToolStripMenuItem.Enabled = (Iinvert) || (Jinvert);
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void exportSCHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CInstruments.OurReader or = new CInstruments.OurReader(new FileStream(DataFile.Data, FileMode.Open, FileAccess.Read));
            StreamWriter sw = new StreamWriter(DataFile.Name.Replace(".DATA","")+".sch");
            string temp = or.ReadLine();
            while (!temp.ToUpper().Contains("SCHEDULE"))
            {
                temp = or.ReadLine();
            }
            Storage.Instruments.SectorExporter.ProcessSCHEDULE2(or, sw, DataFile.Name.Replace(".DATA", "") + ".sch");
            sw.Flush();
            sw.Dispose();
            or.Dispose();
            MessageBox.Show("SCH exported");
        }

        private void mediumChange_Click(object sender, EventArgs e)
        {
            
        }

        private void mediumChange_SelectedIndexChanged(object sender, EventArgs e)
        {
            Storage.Vizualization.Nmult = mediumChange.SelectedIndex + 1;
            Storage.Vizualization.Map.Update();
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BW_AutoSaving.IsBusy)
                BW_AutoSaving.CancelAsync();
            BW_AutoSaving.RunWorkerAsync();
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TV_boxes.Nodes.Clear();
            EssFile = new FileStream("temp.ess", FileMode.OpenOrCreate, FileAccess.ReadWrite);
            EssFileRead = new StreamReader(EssFile);
            ReadEssFile("temp.ess", false);
            EssFileRead.Dispose();
        }

        private void cutOffGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Windows.Cutoff Ctf = new Windows.Cutoff(Storage, TV_Props.SelectedNode.Text);
            Ctf.Show(Main_Form.ActiveForm);
            Ctf.Text = TV_Props.SelectedNode.Text;
        }

        private void noiseGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Storage.Instruments.Noise = new CInstruments.CNoise(Storage);
            Storage.Instruments.Noise.Process();
            Storage.Instruments.Noise.Save();
        }

        private void GridsMenu_Opening(object sender, CancelEventArgs e)
        {

        }

        private void eclVers_SelectedIndexChanged(object sender, EventArgs e)
        {
            simArg = "eclipse -v " + eclVers.Text + " --np=";
        }
    }
}