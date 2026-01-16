using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Essence_graphics.Windows
{
    public partial class AdaptParams : Form
    {
        CStorage storage;
        public CInstruments.Adaptation.TargetFunction tf;
        public CInstruments.Adaptation.ListModifier lm;
        private List<string[]> candidates;
        int currentMod = 0;
        bool Optimize = false;
        bool IsLocal = true;

        public AdaptParams(CStorage Storage, bool Opt)
        {
            storage = Storage;
            tf = new CInstruments.Adaptation.TargetFunction(storage);
            InitializeComponent();
            lm = new CInstruments.Adaptation.ListModifier();
            candidates = new List<string[]>();
            Params.VirtualMode = false;
            Optimize = Opt;
        }

        private void AdaptParams_Load(object sender, EventArgs e)
        {
            OFType.SelectedIndex = 1;
            msTV.Width = Width - 20;
            Params.Width = msTV.Width;
            msTV.Height = Height - 120;
            Params.Height = msTV.Height;
            Next.Top = Height - 100;
            Prev.Top = Next.Top;
            Next.Width = (int)(Width / 4);
            Prev.Width = Next.Width;

            Next.Left = 20;
            Prev.Left = (int)(Width / 2);

            Text = "Choose vectors";
            if (!Optimize)
            {
                OFType.Items[0] = "Absolute";
                OFType.Items[1] = "Relative";
                OFType.SelectedIndex = 1;
                msTV.Nodes.Add("Oil Rate");
                msTV.Nodes.Add("Water Rate");
                msTV.Nodes.Add("Liquid Rate");
                msTV.Nodes.Add("Oil Total");
                msTV.Nodes.Add("Water Total");
                msTV.Nodes.Add("Liquid Total");
                msTV.Nodes.Add("Water Cut");
                msTV.Nodes.Add("Pressure");
            }
            else
            {
                if (storage.Vectors.IndexOfWord("ELAPSED", "ELAPSED") != -1)
                    msTV.Nodes.Add("ELAPSED");
                if (storage.Vectors.IndexOfWord("ELAPSED", "TCPU") != -1)
                    msTV.Nodes.Add("TCPU");
            }
            //AcceptButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            //AcceptButton = Accept;
        }

        private void Next_Click(object sender, EventArgs e)
        {
            switch (Text)
            {
                #region Vectors
                case "Choose vectors":
                    OFType.Visible = true;
                    tf.ft = new List<CInstruments.Adaptation.Target>();
                    foreach (TreeNode tn in msTV.SelectedNodes)
                    {
                        #region Type
                        switch (tn.Text)
                        {
                            case "Oil Rate":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.opr, 1));
                                break;
                            case "Oil Total":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.opt, 1));
                                break;
                            case "Water Rate":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.wpr, 1));
                                break;
                            case "Water Total":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.wpt, 1));
                                break;
                            case "Liquid Rate":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.lpr, 1));
                                break;
                            case "Liquid Total":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.lpt, 1));
                                break;
                            case "Water Cut":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.wct, 1));
                                break;
                            case "Pressure":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.bhp, 1));
                                break;
                            case "ELAPSED":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.time, 1));
                                break;
                            case "TCPU":
                                tf.ft.Add(new CInstruments.Adaptation.Target(CInstruments.Adaptation.FunctionType.time, 1));
                                break;
                            default:
                                break;
                        }
                        #endregion
                    }
                    if (tf.ft.Count == 0)
                    {
                        MessageBox.Show("At least one vector should be selected");
                        return;
                    }
                    else
                    {
                        //string vector = "";
                        foreach (TreeNode tn in msTV.SelectedNodes)
                        {
                            switch (tn.Text)
                            {
                                case "Oil Rate":
                                    //vector = "OPR";
                                    break;
                                case "Water Rate":
                                    //vector = "WPR";
                                    break;
                                case "Liquid Rate":
                                    //vector = "LPR";
                                    break;
                                case "Oil Total":
                                    //vector = "OPT";
                                    break;
                                case "Water Total":
                                    //vector = "WPT";
                                    break;
                                case "Liquid Total":
                                    //vector = "LPT";
                                    break;
                                case "Water Cut":
                                    //vector = "WCT";
                                    break;
                                case "Pressure":
                                    //vector = "BHP";
                                    break;
                            }
                        }
                        msTV.Nodes.Clear();
                        msTV.SelectedNodes.Clear();
                        tf.IsRelative = (OFType.SelectedIndex == 1);
                        //OFType.Visible = false;
                        if (!Optimize)
                        {
                            Text = "Choose objects";
                            OFType.Items[0] = "Wells";
                            OFType.Items[1] = "Groups";
                            OFType.SelectedIndex = 0;
                            //foreach (CStorage.CWell well in storage.Wells)
                            //{
                            //    if (well.IsInSec && !msTV.Nodes.Contains(new TreeNode(well.Name)))
                            //        msTV.Nodes.Add(well.Name);
                            //}
                        }
                        else
                        {
                            Text = "Choose Objective Type";
                            msTV.Nodes.Add("ELAPSED");
                        }
                    }
                    break;
                #endregion
                #region Objects
                case "Choose objects":
                    tf.wells = new List<CStorage.CWell>();
                    foreach (TreeNode tn in msTV.SelectedNodes)
                    {
                        if (OFType.SelectedIndex == 0)
                            tf.wells.Add(storage.Wells[storage.FindWell(tn.Text)]);
                        else
                        {
                            CStorage.CWell well = new CStorage.CWell();
                            well.Name = tn.Text;
                            well.Type = 5;
                            tf.wells.Add(well);
                        }
                    }
                    if (tf.wells.Count == 0)
                    {
                        MessageBox.Show("At least one object should be selected");
                        return;
                    }
                    else
                    {
                        OFType.Visible = false;
                        Text = "Choose steps";
                        msTV.Nodes.Clear();
                        for (int i = 0; i < storage.Vectors.Dates.Count; i++)
                        {
                            msTV.Nodes.Add(storage.Vectors.Dates[i].ToShortDateString());
                        }
                        msTV.SelectedNodes.Clear();
                    }
                    break;
                #endregion
                #region Optimize
                case "Choose Target Type":
                    tf.wells = new List<CStorage.CWell>();
                    foreach (TreeNode tn in msTV.SelectedNodes)
                    {
                        tf.wells.Add(new CStorage.CWell());
                        tf.wells[tf.wells.Count - 1].IsInSec = true;
                        tf.wells[tf.wells.Count - 1].Name = "ELAPSED";
                        tf.wells[tf.wells.Count - 1].Type = 1;
                    }
                    if (tf.wells.Count == 0)
                    {
                        return;
                    }
                    else
                    {
                        Text = "Choose steps";
                        msTV.Nodes.Clear();
                        for (int i = 0; i < storage.Vectors.Dates.Count; i++)
                        {
                            msTV.Nodes.Add(storage.Vectors.Dates[i].ToShortDateString());
                        }
                        msTV.SelectedNodes.Clear();
                    }
                    break;
                #endregion
                #region Steps
                case "Choose steps":
                    tf.steps = new List<int>();
                    foreach (TreeNode tn in msTV.SelectedNodes)
                    {
                        tf.steps.Add(msTV.Nodes.IndexOf(tn));
                    }
                    if (tf.steps.Count == 0)
                    {
                        MessageBox.Show("At least one date should be selected");
                        return;
                    }
                    else
                    {
                        msTV.SelectedNodes.Clear();
                        msTV.Nodes.Clear();
                        Text = "Choose modifiers";
                        //OFType.Visible = true;
                        OFType.Items[0] = "Local";
                        OFType.Items[1] = "Global";
                        OFType.SelectedIndex = 0;
                        //if (!Optimize)
                        //{
                        //    TreeNodeCollection tnc = storage.MF.GetModifiersFromSec(storage.MF.TV_boxes.Nodes);
                        //    foreach (TreeNode tn in tnc)
                        //    {
                        //        TreeNode temp = new TreeNode(tn.Text);
                        //        temp.Tag = tn.Tag;
                        //        msTV.Nodes.Add(temp);
                        //    }
                        //}
                        //else
                        //{
                        //    msTV.Nodes.Add("TUNING_1");
                        //    msTV.Nodes.Add("TUNING_2");
                        //    msTV.Nodes.Add("TUNING_3");
                        //    msTV.Nodes.Add("TUNINGDP");
                        //    msTV.Nodes[0].Tag = "TU1 1 365 0.1 0.15 3 0.3 0.1 1.25 0.2 -";
                        //    msTV.Nodes[1].Tag = "TU2 1 0.5 1e-7 0.00001 10 0.75 1e-6 0.0001 0.001 0.025 - 0.01 1";
                        //    msTV.Nodes[2].Tag = "TU3 4 1 25 1 8 8 1e+6 1e+6 100 200";
                        //    msTV.Nodes[3].Tag = "TUDP 0.00001 0.0001 1 0.01";
                        //}
                    }
                    break;
                #endregion
                #region Modifiers
                case "Choose modifiers":
                    candidates.Clear();
                    foreach (TreeNode tn in msTV.SelectedNodes)
                    {
                        string[] temp = new string[2];
                        temp[0] = tn.Text;
                        temp[1] = tn.Tag.ToString();
                        candidates.Add(temp);
                    }
                    if (candidates.Count == 0)
                    {
                        MessageBox.Show("At least one modifier should ne selected");
                        return;
                    }
                    else
                    {
                        //Params.Columns.Clear();
                        Params.Rows.Clear();
                        msTV.Nodes.Clear();
                        msTV.Visible = false;
                        Params.Visible = true;
                        Text = "Choose params";
                        SendParamTable(candidates[0][1]);
                        currentMod++;
                        if (currentMod == candidates.Count)
                        {
                            Next.Text = "OK";
                            AcceptButton = Next;
                            AcceptButton.DialogResult = DialogResult.OK;
                        }
                    }
                    break;
                #endregion
                #region Params
                case "Choose params":
                    if (currentMod < candidates.Count)
                    {
                        for (int i = 0; i < Params.Rows.Count; i++)
                        {
                            if ((bool)Params[4, i].Value)
                            {
                                float val = (float)Convert.ToDouble(Params[1, i].Value.ToString());
                                float left = (float)Convert.ToDouble(Params[2, i].Value.ToString());
                                float right = (float)Convert.ToDouble(Params[3, i].Value.ToString());
                                bool Is = (bool)Params[5, i].Value;
                                val = (Is) ? val - 1 : val;
                                left = (Is) ? left - 1 : left;
                                right = (Is) ? right - 1 : right;
                                int p = Convert.ToInt32(Params[6, i].Value.ToString());
                                CInstruments.Adaptation.Modifier mf = new CInstruments.Adaptation.Modifier(val, left, right, Is, candidates[currentMod - 1][0], candidates[currentMod - 1][1], p);
                                lm.Add(mf);
                            }
                        }
                        SendParamTable(candidates[currentMod][1]);
                        currentMod++;
                        if (currentMod == candidates.Count)
                        {
                            Next.Text = "OK";
                            AcceptButton = Next;
                            AcceptButton.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        if (currentMod > candidates.Count) break;
                        for (int i = 0; i < Params.Rows.Count; i++)
                        {
                            if (Params[4, i].Value.ToString().Equals("True"))
                            {
                                float val = (float)Convert.ToDouble(Params[1, i].Value.ToString());
                                float left = (float)Convert.ToDouble(Params[2, i].Value.ToString());
                                float right = (float)Convert.ToDouble(Params[3, i].Value.ToString());
                                bool Is = (bool)Params[5, i].Value;
                                val = (Is) ? val - 1 : val;
                                left = (Is) ? left - 1 : left;
                                right = (Is) ? right - 1 : right;
                                int p = Convert.ToInt32(Params[6, i].Value.ToString());
                                CInstruments.Adaptation.Modifier mf = new CInstruments.Adaptation.Modifier(val, left, right, Is, candidates[currentMod - 1][0], candidates[currentMod - 1][1], p);
                                lm.Add(mf);
                            }
                        }
                        currentMod++;
                    }
                    break;
                #endregion
            }
        }

        private void SendParamTable(string str)
        {
            Params.VirtualMode = false;
            Params.DataSource = null;
            Params.Rows.Clear();
            Params.AutoGenerateColumns = true;
            string[] split = str.Split(' ');
            int v;
            double val;
            if (IsLocal)
                switch (split[0])
                {
                    #region BULLEYE
                    case "BE":
                        Params.RowCount = 11;
                        Params.Rows[0].ReadOnly = true;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "BULLEYE";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        Params[1, 0].ReadOnly = true;
                        Params[2, 0].ReadOnly = true;
                        Params[3, 0].ReadOnly = true;
                        Params[4, 0].ReadOnly = true;
                        //
                        Params[0, 1].Value = "Grid";
                        Params[1, 1].Value = split[3];
                        Params[2, 1].Value = "--";
                        Params[3, 1].Value = "--";
                        Params[4, 1].Value = false;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = 3;
                        Params[1, 1].ReadOnly = true;
                        Params[2, 1].ReadOnly = true;
                        Params[3, 1].ReadOnly = true;
                        Params[4, 1].ReadOnly = true;
                        //
                        Params[0, 2].Value = "Multiplier";
                        val = Convert.ToDouble(split[1]);
                        Params[1, 2].Value = val.ToString();
                        Params[2, 2].Value = (val * 0.5).ToString();
                        Params[3, 2].Value = (val * 1.5).ToString();
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = false;
                        Params[6, 2].Value = 1;
                        //
                        Params[0, 3].Value = "Addendum";
                        val = Convert.ToDouble(split[2]);
                        Params[1, 3].Value = val.ToString();
                        Params[2, 3].Value = (val * 0.5).ToString();
                        Params[3, 3].Value = (val * 1.5).ToString();
                        Params[4, 3].Value = false;
                        Params[5, 3].Value = false;
                        Params[6, 3].Value = 2;
                        //
                        Params[0, 4].Value = "CenterI";
                        val = Convert.ToInt32(split[4]);
                        Params[1, 4].Value = (val + 1).ToString();
                        Params[2, 4].Value = (Math.Max(1, (int)(val * 0.5))).ToString();
                        Params[3, 4].Value = (Math.Min(storage.GridInfo.NI, (int)(val * 1.5))).ToString();
                        Params[4, 4].Value = false;
                        Params[5, 4].Value = true;
                        Params[6, 4].Value = 4;
                        //
                        Params[0, 5].Value = "CenterJ";
                        val = Convert.ToInt32(split[5]);
                        Params[1, 5].Value = (val + 1).ToString();
                        Params[2, 5].Value = (Math.Max(1, (int)(val * 0.5))).ToString();
                        Params[3, 5].Value = (Math.Min(storage.GridInfo.NJ, (int)(val * 1.5))).ToString();
                        Params[4, 5].Value = false;
                        Params[5, 5].Value = true;
                        Params[6, 5].Value = 5;
                        //
                        Params[0, 6].Value = "K1";
                        val = Convert.ToInt32(split[6]);
                        Params[1, 6].Value = (val + 1).ToString();
                        Params[2, 6].Value = "1";
                        Params[3, 6].Value = storage.GridInfo.NK.ToString();
                        Params[4, 6].Value = false;
                        Params[5, 6].Value = true;
                        Params[6, 6].Value = 6;
                        //
                        Params[0, 7].Value = "K2";
                        val = Convert.ToInt32(split[7]);
                        Params[1, 7].Value = (val + 1).ToString();
                        Params[2, 7].Value = "1";
                        Params[3, 7].Value = storage.GridInfo.NK.ToString();
                        Params[4, 7].Value = false;
                        Params[5, 7].Value = true;
                        Params[6, 7].Value = 7;
                        //
                        Params[0, 8].Value = "X";
                        val = Convert.ToDouble(split[8]);
                        Params[1, 8].Value = val.ToString();
                        Params[2, 8].Value = ((val * 0.5)).ToString();
                        Params[3, 8].Value = ((val * 1.5)).ToString();
                        Params[4, 8].Value = true;
                        Params[5, 8].Value = false;
                        Params[6, 8].Value = 8;
                        //
                        Params[0, 9].Value = "Y";
                        val = Convert.ToDouble(split[9]);
                        Params[1, 9].Value = val.ToString();
                        Params[2, 9].Value = ((val * 0.5)).ToString();
                        Params[3, 9].Value = ((val * 1.5)).ToString();
                        Params[4, 9].Value = true;
                        Params[5, 9].Value = false;
                        Params[6, 9].Value = 9;
                        //
                        Params[0, 10].Value = "Angle";
                        val = Convert.ToDouble(split[10]);
                        Params[1, 10].Value = val.ToString();
                        Params[2, 10].Value = "-180";
                        Params[3, 10].Value = "180";
                        Params[4, 10].Value = false;
                        Params[5, 10].Value = false;
                        Params[6, 10].Value = 10;
                        break;
                    #endregion
                    #region RESTORE
                    case "RS":
                        Params.RowCount = 8;
                        Params.Rows[0].ReadOnly = true;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "RESTORE";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        //
                        v = Convert.ToInt32(split[1]);
                        Params[0, 1].Value = "I1";
                        Params[1, 1].Value = (v + 1).ToString();
                        Params[2, 1].Value = (Math.Max(1, (int)(v * 0.5))).ToString();
                        Params[3, 1].Value = (Math.Min(storage.GridInfo.NI, (int)(v * 1.5))).ToString();
                        Params[4, 1].Value = true;
                        Params[5, 1].Value = true;
                        Params[6, 1].Value = 1;
                        //
                        v = Convert.ToInt32(split[2]);
                        Params[0, 2].Value = "J1";
                        Params[1, 2].Value = (v + 1).ToString();
                        Params[2, 2].Value = (Math.Max(1, (int)(v * 0.5))).ToString();
                        Params[3, 2].Value = (Math.Min(storage.GridInfo.NJ, (int)(v * 1.5))).ToString();
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = true;
                        Params[6, 2].Value = 2;
                        //
                        v = Convert.ToInt32(split[3]);
                        Params[0, 3].Value = "I2";
                        Params[1, 3].Value = (v + 1).ToString();
                        Params[2, 3].Value = (Math.Max(1, (int)(v * 0.5))).ToString();
                        Params[3, 3].Value = (Math.Min(storage.GridInfo.NI, (int)(v * 1.5))).ToString();
                        Params[4, 3].Value = true;
                        Params[5, 3].Value = true;
                        Params[6, 3].Value = 3;
                        //
                        v = Convert.ToInt32(split[4]);
                        Params[0, 4].Value = "J2";
                        Params[1, 4].Value = (v + 1).ToString();
                        Params[2, 4].Value = (Math.Max(1, (int)(v * 0.5))).ToString();
                        Params[3, 4].Value = (Math.Min(storage.GridInfo.NJ, (int)(v * 1.5))).ToString();
                        Params[4, 4].Value = true;
                        Params[5, 4].Value = true;
                        Params[6, 4].Value = 4;
                        //
                        v = Convert.ToInt32(split[5]);
                        Params[0, 5].Value = "K1";
                        Params[1, 5].Value = (v + 1).ToString();
                        Params[2, 5].Value = "1";
                        Params[3, 5].Value = storage.GridInfo.NK.ToString();
                        Params[4, 5].Value = false;
                        Params[5, 5].Value = true;
                        Params[6, 5].Value = 5;
                        //
                        v = Convert.ToInt32(split[6]);
                        Params[0, 6].Value = "K2";
                        Params[1, 6].Value = (v + 1).ToString();
                        Params[2, 6].Value = "1";
                        Params[3, 6].Value = storage.GridInfo.NK.ToString();
                        Params[4, 6].Value = false;
                        Params[5, 6].Value = true;
                        Params[6, 6].Value = 6;
                        //
                        v = Convert.ToInt32(split[7]);
                        Params[0, 7].Value = "Width";
                        Params[1, 7].Value = v.ToString();
                        Params[2, 7].Value = ((int)(0.5 * v)).ToString();
                        Params[3, 7].Value = ((int)(1.5 * v)).ToString();
                        Params[4, 7].Value = true;
                        Params[5, 7].Value = true;
                        Params[6, 7].Value = 7;
                        break;
                    #endregion
                    #region REDUCE
                    case "RD":
                        Params.RowCount = 15;
                        Params.Rows[0].ReadOnly = true;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "REDUCE";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        //
                        Params.Rows[1].ReadOnly = true;
                        Params[0, 1].Value = "Grid";
                        Params[1, 1].Value = split[1];
                        Params[2, 1].Value = "--";
                        Params[3, 1].Value = "--";
                        Params[4, 1].Value = false;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = 1;
                        //
                        v = Convert.ToInt32(split[2]);
                        Params[0, 2].Value = "I0";
                        Params[1, 2].Value = (v + 1).ToString();
                        Params[2, 2].Value = Math.Max(1, (int)(0.5 * v)).ToString();
                        Params[3, 2].Value = Math.Min(storage.GridInfo.NI, (int)(1.5 * v)).ToString();
                        Params[4, 2].Value = false;
                        Params[5, 2].Value = true;
                        Params[6, 2].Value = 2;
                        //
                        v = Convert.ToInt32(split[3]);
                        Params[0, 3].Value = "J0";
                        Params[1, 3].Value = (v + 1).ToString();
                        Params[2, 3].Value = Math.Max(1, (int)(0.5 * v)).ToString();
                        Params[3, 3].Value = Math.Min(storage.GridInfo.NJ, (int)(1.5 * v)).ToString();
                        Params[4, 3].Value = false;
                        Params[5, 3].Value = true;
                        Params[6, 3].Value = 3;
                        //
                        v = Convert.ToInt32(split[4]);
                        Params[0, 4].Value = "K1";
                        Params[1, 4].Value = (v + 1).ToString();
                        Params[2, 4].Value = "1";
                        Params[3, 4].Value = storage.GridInfo.NK.ToString();
                        Params[4, 4].Value = false;
                        Params[5, 4].Value = true;
                        Params[6, 4].Value = 4;
                        //
                        v = Convert.ToInt32(split[5]);
                        Params[0, 5].Value = "K2";
                        Params[1, 5].Value = (v + 1).ToString();
                        Params[2, 5].Value = "1";
                        Params[3, 5].Value = storage.GridInfo.NK.ToString();
                        Params[4, 5].Value = false;
                        Params[5, 5].Value = true;
                        Params[6, 5].Value = 5;
                        //
                        val = Convert.ToDouble(split[6]);
                        Params[0, 6].Value = "Multiplier";
                        Params[1, 6].Value = val.ToString();
                        Params[2, 6].Value = (0.5 * val).ToString();
                        Params[3, 6].Value = (1.5 * val).ToString();
                        Params[4, 6].Value = true;
                        Params[5, 6].Value = false;
                        Params[6, 6].Value = 6;
                        //
                        val = Convert.ToDouble(split[7]);
                        Params[0, 7].Value = "Dispersion";
                        Params[1, 7].Value = val.ToString();
                        Params[2, 7].Value = (0.5 * val).ToString();
                        Params[3, 7].Value = (1.5 * val).ToString();
                        Params[4, 7].Value = true;
                        Params[5, 7].Value = false;
                        Params[6, 7].Value = 7;
                        //
                        val = Convert.ToDouble(split[8]);
                        Params[0, 8].Value = "Frequency";
                        Params[1, 8].Value = val.ToString();
                        Params[2, 8].Value = "0";
                        Params[3, 8].Value = "1";
                        Params[4, 8].Value = true;
                        Params[5, 8].Value = false;
                        Params[6, 8].Value = 8;
                        //
                        val = Convert.ToDouble(split[9]);
                        Params[0, 9].Value = "X";
                        Params[1, 9].Value = val.ToString();
                        Params[2, 9].Value = (0.5 * val).ToString();
                        Params[3, 9].Value = (1.5 * val).ToString();
                        Params[4, 9].Value = true;
                        Params[5, 9].Value = false;
                        Params[6, 9].Value = 9;
                        //
                        val = Convert.ToDouble(split[10]);
                        Params[0, 10].Value = "Y";
                        Params[1, 10].Value = val.ToString();
                        Params[2, 10].Value = (0.5 * val).ToString();
                        Params[3, 10].Value = (1.5 * val).ToString();
                        Params[4, 10].Value = true;
                        Params[5, 10].Value = false;
                        Params[6, 10].Value = 10;
                        //
                        val = Convert.ToDouble(split[11]);
                        Params[0, 11].Value = "Inner";
                        Params[1, 11].Value = val.ToString();
                        Params[2, 11].Value = (0.5 * val).ToString();
                        Params[3, 11].Value = (1.5 * val).ToString();
                        Params[4, 11].Value = true;
                        Params[5, 11].Value = false;
                        Params[6, 11].Value = 11;
                        //
                        val = Convert.ToDouble(split[12]);
                        Params[0, 12].Value = "Angle";
                        Params[1, 12].Value = val.ToString();
                        Params[2, 12].Value = "-180";
                        Params[3, 12].Value = "180";
                        Params[4, 12].Value = false;
                        Params[5, 12].Value = false;
                        Params[6, 12].Value = 12;
                        //
                        val = Convert.ToDouble(split[13]);
                        Params[0, 13].Value = "Min";
                        Params[1, 13].Value = val.ToString();
                        Params[2, 13].Value = (0.5 * val).ToString();
                        Params[3, 13].Value = (1.5 * val).ToString();
                        Params[4, 13].Value = true;
                        Params[5, 13].Value = false;
                        Params[6, 13].Value = 13;
                        //
                        val = Convert.ToDouble(split[14]);
                        Params[0, 14].Value = "Max";
                        Params[1, 14].Value = val.ToString();
                        Params[2, 14].Value = (0.5 * val).ToString();
                        Params[3, 14].Value = (1.5 * val).ToString();
                        Params[4, 14].Value = true;
                        Params[5, 14].Value = false;
                        Params[6, 14].Value = 14;
                        break;
                    #endregion
                    #region FILL
                    case "FI":
                        bool IsVal = false;
                        if (split.Count() > 9)
                        {
                            if (split[9].Equals("1"))
                            {
                                Params.RowCount = 5;
                                IsVal = true;
                            }
                            else
                                Params.RowCount = 6;
                        }
                        else
                        {
                            Params.RowCount = 6;
                        }
                        Params.Rows[0].ReadOnly = true;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "FILL";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        //
                        Params.Rows[1].ReadOnly = true;
                        Params[0, 1].Value = "Grid";
                        Params[1, 1].Value = split[1];
                        Params[2, 1].Value = "--";
                        Params[3, 1].Value = "--";
                        Params[4, 1].Value = false;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = 1;
                        //
                        v = Convert.ToInt32(split[6]);
                        Params[0, 2].Value = "K1";
                        Params[1, 2].Value = (v + 1).ToString();
                        Params[2, 2].Value = "1";
                        Params[3, 2].Value = storage.GridInfo.NK.ToString();
                        Params[4, 2].Value = false;
                        Params[5, 2].Value = true;
                        Params[6, 2].Value = 6;
                        //
                        v = Convert.ToInt32(split[7]);
                        Params[0, 3].Value = "K2";
                        Params[1, 3].Value = (v + 1).ToString();
                        Params[2, 3].Value = "1";
                        Params[3, 3].Value = storage.GridInfo.NK.ToString();
                        Params[4, 3].Value = false;
                        Params[5, 3].Value = true;
                        Params[6, 3].Value = 7;
                        //
                        if (IsVal)
                        {
                            val = Convert.ToDouble(split[10]);
                            Params[0, 4].Value = "Value";
                            Params[1, 4].Value = val.ToString();
                            Params[2, 4].Value = (0.5 * val).ToString();
                            Params[3, 4].Value = (1.5 * val).ToString();
                            Params[4, 4].Value = true;
                            Params[5, 4].Value = false;
                            Params[6, 4].Value = 10;
                        }
                        else
                        {
                            v = Convert.ToInt32(split[3]);
                            Params[0, 4].Value = "Base I";
                            Params[1, 4].Value = (v + 1).ToString();
                            Params[2, 4].Value = Math.Max(1, (int)(0.5 * v)).ToString();
                            Params[3, 4].Value = Math.Min(storage.GridInfo.NI, (int)(1.5 * v)).ToString();
                            Params[4, 4].Value = false;
                            Params[5, 4].Value = true;
                            Params[6, 4].Value = 3;
                            //                        
                            v = Convert.ToInt32(split[4]);
                            Params[0, 5].Value = "Base J";
                            Params[1, 5].Value = (v + 1).ToString();
                            Params[2, 5].Value = Math.Max(1, (int)(0.5 * v)).ToString();
                            Params[3, 5].Value = Math.Min(storage.GridInfo.NJ, (int)(1.5 * v)).ToString();
                            Params[4, 5].Value = false;
                            Params[5, 5].Value = true;
                            Params[6, 5].Value = 4;
                        }
                        break;
                    #endregion
                    #region SMOOTH
                    case "SM":
                        Params.RowCount = 5;
                        Params.Rows[0].ReadOnly = true;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "SMOOTH";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        //
                        Params.Rows[1].ReadOnly = true;
                        Params[0, 1].Value = "Grid";
                        Params[1, 1].Value = split[1];
                        Params[2, 1].Value = "--";
                        Params[3, 1].Value = "--";
                        Params[4, 1].Value = false;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = 1;
                        //
                        v = Convert.ToInt32(split[2]);
                        Params[0, 2].Value = "Radius";
                        Params[1, 2].Value = v.ToString();
                        Params[2, 2].Value = ((int)(0.5 * v)).ToString();
                        Params[3, 2].Value = ((int)(1.5 * v)).ToString();
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = true;
                        Params[6, 2].Value = 2;
                        //
                        v = Convert.ToInt32(split[3]);
                        Params[0, 3].Value = "K1";
                        Params[1, 3].Value = (v + 1).ToString();
                        Params[2, 3].Value = "1";
                        Params[3, 3].Value = storage.GridInfo.NK.ToString();
                        Params[4, 3].Value = false;
                        Params[5, 3].Value = true;
                        Params[6, 3].Value = 3;
                        //
                        v = Convert.ToInt32(split[4]);
                        Params[0, 4].Value = "K2";
                        Params[1, 4].Value = (v + 1).ToString();
                        Params[2, 4].Value = "1";
                        Params[3, 4].Value = storage.GridInfo.NK.ToString();
                        Params[4, 4].Value = false;
                        Params[5, 4].Value = true;
                        Params[6, 4].Value = 4;
                        break;
                    #endregion
                    #region INTERPOLATE
                    case "INTERP":
                        int num = Convert.ToInt32(split[1]);
                        Params.RowCount = storage.Instruments.Interpolate.Interpolates[num].Strings.Count + 2;
                        Params.Rows[0].ReadOnly = true;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "INTERPOLATION";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = -1;
                        Params.Rows[1].ReadOnly = true;
                        Params[0, 1].Value = "Grid";
                        Params[1, 1].Value = storage.Instruments.Interpolate.Interpolates[num].Property.Name;
                        Params[2, 1].Value = "--";
                        Params[3, 1].Value = "--";
                        Params[4, 1].Value = false;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = -1;
                        for (int i = 0; i < storage.Instruments.Interpolate.Interpolates[num].Strings.Count; i++)
                        {
                            Params[0, i + 2].Value = storage.Instruments.Interpolate.Interpolates[num].Strings[i].comment;
                            val = Convert.ToDouble(storage.Instruments.Interpolate.Interpolates[num].Strings[i].mult);
                            Params[1, i + 2].Value = val.ToString();
                            Params[2, i + 2].Value = (val * 0.5).ToString();
                            Params[3, i + 2].Value = (val * 1.5).ToString();
                            Params[4, i + 2].Value = true;
                            Params[5, i + 2].Value = false;
                            Params[6, i + 2].Value = i;
                        }
                        break;
                    #endregion
                    #region TUNING_1
                    case "TU1":
                        Params.RowCount = 10;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "TUNING Time Steps";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        Params[1, 0].ReadOnly = true;
                        Params[2, 0].ReadOnly = true;
                        Params[3, 0].ReadOnly = true;
                        Params[4, 0].ReadOnly = true;
                        //
                        val = Convert.ToDouble(split[1]);
                        Params[0, 1].Value = "Max length next time step";
                        Params[1, 1].Value = val.ToString();
                        Params[2, 1].Value = (val * 0.1).ToString();
                        Params[3, 1].Value = (val * 10).ToString();
                        Params[4, 1].Value = true;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = 1;
                        //
                        val = Convert.ToDouble(split[2]);
                        Params[0, 2].Value = "Max length time step after next";
                        Params[1, 2].Value = val.ToString();
                        Params[2, 2].Value = "1";
                        Params[3, 2].Value = "365";
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = false;
                        Params[6, 2].Value = 2;
                        //
                        val = Convert.ToDouble(split[3]);
                        Params[0, 3].Value = "Min length all time steps";
                        Params[1, 3].Value = val.ToString();
                        Params[2, 3].Value = (val * 0.1).ToString();
                        Params[3, 3].Value = (val * 10).ToString();
                        Params[4, 3].Value = true;
                        Params[5, 3].Value = false;
                        Params[6, 3].Value = 3;
                        //
                        val = Convert.ToDouble(split[4]);
                        Params[0, 4].Value = "Min shoppable time step";
                        Params[1, 4].Value = val.ToString();
                        Params[2, 4].Value = (val * 0.1).ToString();
                        Params[3, 4].Value = (val * 10).ToString();
                        Params[4, 4].Value = true;
                        Params[5, 4].Value = false;
                        Params[6, 4].Value = 4;
                        //
                        val = Convert.ToDouble(split[5]);
                        Params[0, 5].Value = "Max time step increase factor";
                        Params[1, 5].Value = val.ToString();
                        Params[2, 5].Value = (val * 0.1).ToString();
                        Params[3, 5].Value = (val * 10).ToString();
                        Params[4, 5].Value = true;
                        Params[5, 5].Value = false;
                        Params[6, 5].Value = 5;
                        //
                        val = Convert.ToDouble(split[6]);
                        Params[0, 6].Value = "Min time step cut factor";
                        Params[1, 6].Value = val.ToString();
                        Params[2, 6].Value = (val * 0.1).ToString();
                        Params[3, 6].Value = (val * 10).ToString();
                        Params[4, 6].Value = true;
                        Params[5, 6].Value = false;
                        Params[6, 6].Value = 6;
                        //
                        val = Convert.ToDouble(split[7]);
                        Params[0, 7].Value = "Factor for time step after failure";
                        Params[1, 7].Value = val.ToString();
                        Params[2, 7].Value = (val * 0.1).ToString();
                        Params[3, 7].Value = (val * 10).ToString();
                        Params[4, 7].Value = false;
                        Params[5, 7].Value = false;
                        Params[6, 7].Value = 7;
                        //
                        val = Convert.ToDouble(split[8]);
                        Params[0, 8].Value = "Max time step increase after failure";
                        Params[1, 8].Value = val.ToString();
                        Params[2, 8].Value = (val * 0.1).ToString();
                        Params[3, 8].Value = (val * 10).ToString();
                        Params[4, 8].Value = false;
                        Params[5, 8].Value = false;
                        Params[6, 8].Value = 8;
                        //
                        val = Convert.ToDouble(split[9]);
                        Params[0, 9].Value = "Max throught ration";
                        Params[1, 9].Value = val.ToString();
                        Params[2, 9].Value = (val * 0.1).ToString();
                        Params[3, 9].Value = (val * 10).ToString();
                        Params[4, 9].Value = false;
                        Params[5, 9].Value = false;
                        Params[6, 9].Value = 9;
                        break;
                    #endregion
                    #region TUNING_2
                    case "TU2":
                        Params.RowCount = 9;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "TUNING Converg&Truncat";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        Params[1, 0].ReadOnly = true;
                        Params[2, 0].ReadOnly = true;
                        Params[3, 0].ReadOnly = true;
                        Params[4, 0].ReadOnly = true;
                        //
                        val = Convert.ToDouble(split[1]);
                        Params[0, 1].Value = "Target Time Trunc Err";
                        Params[1, 1].Value = val.ToString();
                        Params[2, 1].Value = (val * 0.1).ToString();
                        Params[3, 1].Value = (val * 10).ToString();
                        Params[4, 1].Value = true;
                        Params[5, 1].Value = false;
                        Params[6, 1].Value = 1;
                        //
                        val = Convert.ToDouble(split[2]);
                        Params[0, 2].Value = "Target non-linear Conv Err";
                        Params[1, 2].Value = val.ToString();
                        Params[2, 2].Value = (val * 0.1).ToString();
                        Params[3, 2].Value = (val * 10).ToString();
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = false;
                        Params[6, 2].Value = 2;
                        //
                        val = Convert.ToDouble(split[3]);
                        Params[0, 3].Value = "Target MatBal Err";
                        Params[1, 3].Value = val.ToString();
                        Params[2, 3].Value = (val * 0.1).ToString();
                        Params[3, 3].Value = (val * 10).ToString();
                        Params[4, 3].Value = true;
                        Params[5, 3].Value = false;
                        Params[6, 3].Value = 3;
                        //
                        val = Convert.ToDouble(split[4]);
                        Params[0, 4].Value = "Target Linear Conv Err";
                        Params[1, 4].Value = val.ToString();
                        Params[2, 4].Value = (val * 0.1).ToString();
                        Params[3, 4].Value = (val * 10).ToString();
                        Params[4, 4].Value = true;
                        Params[5, 4].Value = false;
                        Params[6, 4].Value = 4;
                        //
                        val = Convert.ToDouble(split[5]);
                        Params[0, 5].Value = "Max Time Trunc Err";
                        Params[1, 5].Value = val.ToString();
                        Params[2, 5].Value = (val * 0.1).ToString();
                        Params[3, 5].Value = (val * 10).ToString();
                        Params[4, 5].Value = true;
                        Params[5, 5].Value = false;
                        Params[6, 5].Value = 5;
                        //
                        val = Convert.ToDouble(split[6]);
                        Params[0, 6].Value = "Max Non-Linear Conv Err";
                        Params[1, 6].Value = val.ToString();
                        Params[2, 6].Value = (val * 0.1).ToString();
                        Params[3, 6].Value = (val * 10).ToString();
                        Params[4, 6].Value = true;
                        Params[5, 6].Value = false;
                        Params[6, 6].Value = 6;
                        //
                        val = Convert.ToDouble(split[7]);
                        Params[0, 7].Value = "Max MatBal Err";
                        Params[1, 7].Value = val.ToString();
                        Params[2, 7].Value = (val * 0.1).ToString();
                        Params[3, 7].Value = (val * 10).ToString();
                        Params[4, 7].Value = false;
                        Params[5, 7].Value = false;
                        Params[6, 7].Value = 7;
                        //
                        val = Convert.ToDouble(split[8]);
                        Params[0, 8].Value = "Max Linear Conv Err";
                        Params[1, 8].Value = val.ToString();
                        Params[2, 8].Value = (val * 0.1).ToString();
                        Params[3, 8].Value = (val * 10).ToString();
                        Params[4, 8].Value = false;
                        Params[5, 8].Value = false;
                        Params[6, 8].Value = 8;
                        break;
                    #endregion
                    #region TUNING_3
                    case "TU3":
                        Params.RowCount = 5;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "TUNING Iterations";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        Params[1, 0].ReadOnly = true;
                        Params[2, 0].ReadOnly = true;
                        Params[3, 0].ReadOnly = true;
                        Params[4, 0].ReadOnly = true;
                        //
                        val = Convert.ToDouble(split[1]);
                        Params[0, 1].Value = "Max num of Newton Iteration for Time Step";
                        Params[1, 1].Value = ((int)val).ToString();
                        Params[2, 1].Value = "1";
                        Params[3, 1].Value = ((int)val * 10).ToString();
                        Params[4, 1].Value = true;
                        Params[5, 1].Value = true;
                        Params[6, 1].Value = 1;
                        //
                        val = Convert.ToDouble(split[2]);
                        Params[0, 2].Value = "Min num of Newton Iteration for Time Step";
                        Params[1, 2].Value = val.ToString();
                        Params[2, 2].Value = "1";
                        Params[3, 2].Value = (val * 10).ToString();
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = false;
                        Params[6, 2].Value = 2;
                        //
                        val = Convert.ToDouble(split[3]);
                        Params[0, 3].Value = "Max num Linear Iterations for Newton Iteration";
                        Params[1, 3].Value = val.ToString();
                        Params[2, 3].Value = "1";
                        Params[3, 3].Value = (val * 10).ToString();
                        Params[4, 3].Value = true;
                        Params[5, 3].Value = false;
                        Params[6, 3].Value = 3;
                        //
                        val = Convert.ToDouble(split[4]);
                        Params[0, 4].Value = "Min num Linear Iterations for Newton Iteration";
                        Params[1, 4].Value = val.ToString();
                        Params[2, 4].Value = "1";
                        Params[3, 4].Value = (val * 10).ToString();
                        Params[4, 4].Value = true;
                        Params[5, 4].Value = false;
                        Params[6, 4].Value = 4;
                        break;
                    #endregion
                    #region TUNINGDP
                    case "TUDP":
                        Params.RowCount = 5;
                        Params[0, 0].Value = "Type";
                        Params[1, 0].Value = "TUNINGDP";
                        Params[2, 0].Value = "--";
                        Params[3, 0].Value = "--";
                        Params[4, 0].Value = false;
                        Params[5, 0].Value = false;
                        Params[6, 0].Value = 0;
                        Params[1, 0].ReadOnly = true;
                        Params[2, 0].ReadOnly = true;
                        Params[3, 0].ReadOnly = true;
                        Params[4, 0].ReadOnly = true;
                        //
                        val = Convert.ToDouble(split[1]);
                        Params[0, 1].Value = "Target Linear Conv Err";
                        Params[1, 1].Value = (val).ToString();
                        Params[2, 1].Value = (val * 0.1).ToString();
                        Params[3, 1].Value = (val * 10).ToString();
                        Params[4, 1].Value = true;
                        Params[5, 1].Value = true;
                        Params[6, 1].Value = 1;
                        //
                        val = Convert.ToDouble(split[2]);
                        Params[0, 2].Value = "Max Linear Conv Err";
                        Params[1, 2].Value = (val).ToString();
                        Params[2, 2].Value = (val * 0.1).ToString();
                        Params[3, 2].Value = (val * 10).ToString();
                        Params[4, 2].Value = true;
                        Params[5, 2].Value = false;
                        Params[6, 2].Value = 2;
                        //
                        val = Convert.ToDouble(split[3]);
                        Params[0, 3].Value = "Max Press Change for Newton Iteration";
                        Params[1, 3].Value = (val).ToString();
                        Params[2, 3].Value = (val * 0.1).ToString();
                        Params[3, 3].Value = (val * 10).ToString();
                        Params[4, 3].Value = true;
                        Params[5, 3].Value = false;
                        Params[6, 3].Value = 3;
                        //
                        val = Convert.ToDouble(split[4]);
                        Params[0, 4].Value = "Max Sat Change for Newton Iteration";
                        Params[1, 4].Value = (val).ToString();
                        Params[2, 4].Value = (val * 0.1).ToString();
                        Params[3, 4].Value = (val * 10).ToString();
                        Params[4, 4].Value = true;
                        Params[5, 4].Value = false;
                        Params[6, 4].Value = 4;
                        break;
                    #endregion
                }
            else
            {

            }
            Params.Invalidate();
        }

        private void Prev_Click(object sender, EventArgs e)
        {
            switch (Text)
            {
                case "Choose vectors":
                    msTV.SelectedNodes.Clear();
                    break;
                case "Choose objects":
                    Text = "Choose vectors";
                    OFType.Items[0] = "Absolute";
                    OFType.Items[1] = "Relative";
                    msTV.Nodes.Clear();
                    msTV.Nodes.Add("Oil Rate");
                    msTV.Nodes.Add("Water Rate");
                    msTV.Nodes.Add("Liquid Rate");
                    msTV.Nodes.Add("Oil Total");
                    msTV.Nodes.Add("Water Total");
                    msTV.Nodes.Add("Liquid Total");
                    msTV.Nodes.Add("Water Cut");
                    msTV.Nodes.Add("Pressure");
                    msTV.SelectedNodes.Clear();
                    break;
                case "Choose steps":
                    Text = "Choose objects";
                    OFType.Visible = true;
                    OFType.Items[0] = "Wells";
                    OFType.Items[1] = "Groups";
                    msTV.Nodes.Clear();
                    foreach (CStorage.CWell well in storage.Wells)
                    {
                        if (well.IsInSec)
                            msTV.Nodes.Add(well.Name);
                    }
                    msTV.SelectedNodes.Clear();
                    break;
                case "Choose modifiers":
                    Text = "Choose steps";
                    msTV.Nodes.Clear();
                    for (int i = 0; i < storage.Vectors.Dates.Count; i++)
                    {
                        msTV.Nodes.Add(storage.Vectors.Dates[i].ToShortDateString());
                    }
                    msTV.SelectedNodes.Clear();

                    break;
                case "Choose params":
                    Next.Text = "NEXT>";
                    //AcceptButton.DialogResult = DialogResult.None;
                    AcceptButton = Accept;
                    Params.Visible = false;
                    msTV.Visible = true;
                    msTV.Nodes.Clear();
                    Text = "Choose modifiers";
                    TreeNodeCollection tnc = storage.MF.GetModifiersFromSec(storage.MF.TV_boxes.Nodes);
                    foreach (TreeNode tn in tnc)
                    {
                        TreeNode temp = new TreeNode(tn.Text);
                        temp.Tag = tn.Tag;
                        msTV.Nodes.Add(temp);
                    }
                    msTV.SelectedNodes.Clear();
                    break;
            }
        }

        private void Params_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AdaptParams_Resize(object sender, EventArgs e)
        {
            msTV.Width = Width - 20;
            Params.Width = msTV.Width;
            msTV.Height = Height - 150;
            Params.Height = msTV.Height;
            Next.Top = Height - 100;
            Prev.Top = Next.Top;
            Next.Width = (int)(Width / 4);
            Prev.Width = Next.Width;

            Next.Left = 20;
            Prev.Left = (int)(Width / 2);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.V:
                    int col = 0, row = 0;
                    string[,] table = storage.GetTableFromClipboard(out col, out row);
                    int startRow = Params.SelectedCells[0].RowIndex;
                    int startCol = Params.SelectedCells[0].ColumnIndex;
                    for (int i = 0; i < row; i++)
                        for (int j = 0; j < col; j++)
                        {
                            if (j + startRow >= Params.RowCount)
                                break;
                            if (i + startCol >= Params.ColumnCount)
                                break;
                            Params[i + startCol, j + startRow].Value = table[j, i];
                        }
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OFType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (OFType.Text.Equals("Wells"))
            {
                msTV.SelectedNodes.Clear();
                msTV.Nodes.Clear();
                foreach (CStorage.CWell well in storage.Wells)
                {
                    if (well.IsInSec)
                        msTV.Nodes.Add(well.Name);
                }
                return;
            }
            if (OFType.Text.Equals("Groups"))
            {
                msTV.SelectedNodes.Clear();
                msTV.Nodes.Clear();
                foreach (CStorage.CVector.CompressedItem item in storage.Vectors.CompressedList)
                {
                    if (item.Type == CStorage.CVector.EclipseNamesOptions.Group)
                        msTV.Nodes.Add(item.Name);
                }
                return;
            }
            if (OFType.Text.Equals("Local"))
            {
                msTV.SelectedNodes.Clear();
                msTV.Nodes.Clear();
                IsLocal = true;
                if (!Optimize)
                {
                    TreeNodeCollection tnc = storage.MF.GetModifiersFromSec(storage.MF.TV_boxes.Nodes);
                    foreach (TreeNode tn in tnc)
                    {
                        TreeNode temp = new TreeNode(tn.Text);
                        temp.Tag = tn.Tag;
                        msTV.Nodes.Add(temp);
                    }
                }
                else
                {
                    msTV.Nodes.Add("TUNING_1");
                    msTV.Nodes.Add("TUNING_2");
                    msTV.Nodes.Add("TUNING_3");
                    msTV.Nodes.Add("TUNINGDP");
                    msTV.Nodes[0].Tag = "TU1 1 365 0.1 0.15 3 0.3 0.1 1.25 0.2 -";
                    msTV.Nodes[1].Tag = "TU2 1 0.5 1e-7 0.00001 10 0.75 1e-6 0.0001 0.001 0.025 - 0.01 1";
                    msTV.Nodes[2].Tag = "TU3 4 1 25 1 8 8 1e+6 1e+6 100 200";
                    msTV.Nodes[3].Tag = "TUDP 0.00001 0.0001 1 0.01";
                }
            }
            if (OFType.Text.Equals("Global"))
            {
                msTV.SelectedNodes.Clear();
                msTV.Nodes.Clear();
                msTV.Nodes.Add("Modifiyng OWC");
                msTV.Nodes.Add("Modifiyng RPP (kro, krw)");
                msTV.Nodes.Add("Modifiyng Aquifer");
                IsLocal = false;
            }
        }
    }
}
