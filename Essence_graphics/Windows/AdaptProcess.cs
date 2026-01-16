using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essence_graphics.Windows
{
    public partial class AdaptProcess : Form
    {
        CStorage storage;
        public bool Run = false;
        int selected = -1;
        bool Setting = true;
        public AdaptProcess(CStorage Storage)
        {
            storage = Storage;
            InitializeComponent();
        }

        private void AdaptProcess_Load(object sender, EventArgs e)
        {
            Params.ColumnCount = 2;
            Params.RowCount = 5;
            Params.Columns[0].ReadOnly = true;
            Params[0, 0].Value = "Population Volume";
            Params[0, 0].ToolTipText = "Define number of modification vectors for one generation. Minimum 3 for one generation.";
            Params[1, 0].Value = "4";
            Params[0, 1].Value = "Number of generations";
            Params[0, 1].ToolTipText = "Define number of modification generations. More generations better adapt:)";
            Params[1, 1].Value = "5";
            Params[0, 2].Value = "Total # of launch";
            Params[0, 2].ToolTipText = "The result of multiplying population volume on (number of generation+1).";
            Params[1, 2].Value = "24";
            Params[1, 2].ReadOnly = true;
            Params[0, 3].Value = "F";
            Params[0, 3].ToolTipText = "Algorythm parameter. It defines how will mix vectors from one generation.";
            Params[1, 3].Value = "2";
            Params[0, 4].Value = "p";
            Params[0, 4].ToolTipText = "Algorythm parameter. Probability of replacement the modificators for new generation vectors.";
            Params[1, 4].Value = "0.5";
            Params.Columns[0].Width = (int)(Params.Width / 1.25);
            Params.Columns[1].Width = (int)(Params.Width / 4);

            Params.Rows[0].Height = (int)(Params.Height / 5.25);
            Params.Rows[1].Height = (int)(Params.Height / 5.25);
            Params.Rows[2].Height = (int)(Params.Height / 5.25);
            Params.Rows[3].Height = (int)(Params.Height / 5.25);
            Params.Rows[4].Height = (int)(Params.Height / 5.25);
        }

        private void Params_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Params.Columns[Params.Columns.Count - 1].HeaderText.Equals("Chosen"))
                if (e.ColumnIndex == Params.Columns.Count - 1)
                {
                    if (e.RowIndex == 0 && e.ColumnIndex == Params.Columns.Count - 1)
                    {
                        Params[Params.Columns.Count - 1, 0].Value = false;
                        return;
                    }
                    if (e.RowIndex == selected && e.ColumnIndex == Params.Columns.Count - 1)
                    {
                        if (selected >= 0)
                            Params[Params.Columns.Count - 1, selected].Value = true;
                    }
                    else
                    {
                        Params[Params.Columns.Count - 1, selected].Value = false;
                        selected = e.RowIndex;
                        Params[Params.Columns.Count - 1, selected].Value = true;
                        //for (int i = 0; i < storage.Instruments.Adapt.modifiers.Count; i++)
                        //{
                        //    storage.Instruments.Adapt.modifiers[i].val = (float)Convert.ToDouble(Params[i, selected].Value.ToString());
                        //}
                        //storage.Instruments.Adapt.EvolMethod.ApplyModifier(storage.Instruments.Adapt.modifiers, false);
                        //if (storage.MF.count != 0)
                        //{
                        //    storage.MF.plot.listVectors.SelectedIndex = selected + 1;
                        //}
                        for (int i = 0; i < storage.MF.plots.Count; i++)
                        {
                            storage.MF.plots[i].listVectors.SelectedIndex = selected + 1;
                        }
                    }
                }
        }

        private void Start_Click(object sender, EventArgs e)
        {
            if (Start.Text.Equals("Accept"))
            {
                Run = false;

                for (int i = 0; i < storage.Instruments.Adapt.modifiers.Count; i++)
                {
                    storage.Instruments.Adapt.modifiers[i].val = (float)Convert.ToDouble(Params[i, selected].Value.ToString());
                }
                storage.Instruments.Adapt.EvolMethod.ApplyModifier(storage.Instruments.Adapt.modifiers, false);
                Close();
            }
            if (Start.Text.Equals("START"))
            {
                float f = (float)Convert.ToDouble(Params[1, 3].Value.ToString());
                float p = (float)Convert.ToDouble(Params[1, 4].Value.ToString());
                int pop = Convert.ToInt32(Params[1, 0].Value.ToString());
                int num = pop * (Convert.ToInt32(Params[1, 1].Value.ToString()));
                Run = true;
                LeftToFinish.Text = num.ToString();
                CurrentLaunch.Text = "0";
                Params.ReadOnly = true;
                Params.Rows.Clear();
                Params.Columns.Clear();
                Params.ColumnCount = storage.Instruments.Adapt.modifiers.Count + 1;
                Params.RowCount = 1;
                Params.Rows[0].Height = 25;
                Width = Params.ColumnCount * 60 + 20;
                for (int i = 0; i < Params.ColumnCount - 1; i++)
                {
                    Params.Columns[i].Width = 60;
                    Params[i, 0].Value = "Mod " + i.ToString();
                    Params[i, 0].ToolTipText = storage.Instruments.Adapt.modifiers[i].FullPath;
                }
                Params[Params.ColumnCount - 1, 0].Value = "OF";
                Params.Invalidate();
                Start.Text = "STOP";
                Setting = false;
                storage.Instruments.Adapt.EvolMethod = new CInstruments.Adaptation.Evolution(storage, storage.Instruments.Adapt.func, storage.Instruments.Adapt.modifiers, f, p, pop);
                storage.Instruments.Adapt.EvolMethod.Run(num);
                Params.Columns.Add(new DataGridViewCheckBoxColumn());
                Params.ReadOnly = false;
                Run = false;
                Params.Columns[Params.Columns.Count - 1].ReadOnly = false;
                for (int i = 1; i < Params.Rows.Count; i++)
                {
                    Params[Params.Columns.Count - 1, i].Value = false;
                }
                Params.Columns[Params.Columns.Count - 1].HeaderText = "Chosen";
                Params[Params.Columns.Count - 1, 0].ReadOnly = true;
                selected = MinTF();
                Params[Params.Columns.Count - 1, selected].Value = true;
                Start.Text = "Accept";
            }
            else
                if (Start.Text.Equals("STOP"))
                {
                    Run = false;
                    Start.Text = "START";
                }
        }

        private int MinTF()
        {
            double min = double.MaxValue;
            int num = 0;
            for (int i = 1; i < Params.Rows.Count; i++)
            {
                double temp = Convert.ToDouble(Params[Params.ColumnCount - 2, i].Value.ToString());
                if (min > temp)
                {
                    min = temp;
                    num = i;
                }
            }
            return num;
        }

        private void Params_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Params_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            double val;
            if (!Run)
                if (Params.Columns[Params.Columns.Count - 1].HeaderText.Equals("Chosen"))
                {

                }
                else
                    if (Setting)
                        switch (e.RowIndex)
                        {
                            case 0:
                                if (Params[0, 1].Value != null)
                                {
                                    val = Convert.ToDouble(Params[1, 0].Value.ToString());
                                    Params[1, 0].Value = ((int)Math.Max(4, val)).ToString();
                                    if (Params[1, 1].Value != null)
                                    {
                                        Params[1, 2].Value = Convert.ToInt32(Params[1, 0].Value.ToString()) * (Convert.ToInt32(Params[1, 1].Value.ToString()) + 1);
                                    }
                                }
                                break;
                            case 1:
                                if (Params[1, 1].Value != null && Params[1, 0].Value != null)
                                    Params[1, 2].Value = Convert.ToInt32(Params[1, 0].Value.ToString()) * (Convert.ToInt32(Params[1, 1].Value.ToString()) + 1);
                                break;
                            case 3:
                                if (Params[1, 3].Value != null)
                                {
                                    val = Convert.ToDouble(Params[1, 3].Value.ToString());
                                    Params[1, 3].Value = Math.Max(Math.Min(2, val), 0).ToString();
                                }
                                break;
                            case 4:
                                if (Params[1, 4].Value != null)
                                {
                                    val = Convert.ToDouble(Params[1, 4].Value.ToString());
                                    Params[1, 4].Value = Math.Max(Math.Min(1, val), 0).ToString();
                                }
                                break;
                        }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Run = false;
            Close();
        }

        public void FillTable(CInstruments.Adaptation.ListModifier mf)
        {
            Params.Rows.Add();
            int row = Params.Rows.Count - 1;
            Params.Rows[row].Height = 25;
            for (int i = 0; i < Params.ColumnCount - 1; i++)
            {
                Params[i, row].Value = mf[i].val.ToString();
            }
            Params[Params.ColumnCount - 1, row].Value = mf.TargetFunction;
            Params.Invalidate();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AdaptProcess_Resize(object sender, EventArgs e)
        {
            Params.Height = Height - 150;
            Start.Top = Params.Height + 25;
            Cancel.Top = Start.Top;
            label1.Top = Start.Top;
            label2.Top = label1.Top + 25;
            CurrentLaunch.Top = label1.Top;
            LeftToFinish.Top = label2.Top;
        }
    }
}
