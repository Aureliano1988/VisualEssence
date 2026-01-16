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
    public partial class Brush : Form
    {
        CStorage storage;
        public bool IsPick = false;
        public List<CChecked> Checked;
        bool IsApply = false;
        public class CIJK
        {
            public int i, j, k, act;
            public float[] added, mult;
            public int row = 0;
            public CIJK(int I, int J, int K)
            {
                i = I;
                j = J;
                k = K;
            }
            public bool Equals(int I, int J, int K)
            {
                return (i == I && j == J && k == K);
            }
        }

        public class CChecked : List<CIJK>
        {
            //public List<CIJK> Cells;
            public int maxRow = 0;
            public bool Contain(CIJK ijk)
            {
                //Parallel.For(0, Cells.Count - 1, i =>
                foreach (CIJK IJK in this)
                {
                    if (IJK.Equals(ijk.i, ijk.j, ijk.k))
                    {
                        return true;
                    }
                }
                //});
                return false;
            }
            public CChecked()
            {

            }
        }

        public ListIJ IJ;

        public class ListIJ : List<CIJ>
        {
            public ListIJ()
            {
            }

            public bool Contain(CIJ IJ)
            {
                foreach (CIJ ij in this)
                {
                    if (ij.i == IJ.i && ij.j == IJ.j)
                        return true;
                }
                return false;
            }
        }

        public int k1 = 1000, k2 = 0;

        public class CIJ
        {
            public int i, j;
            public CIJ(int I, int J)
            {
                i = I;
                j = J;
            }
        }

        public Brush(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;
            IsPick = false;
            IJ = new ListIJ();
        }

        private void CnclBtn_Click(object sender, EventArgs e)
        {
            storage.MF.Smooth.Checked = false;
            storage.MF.Erase.Checked = false;
            storage.MF.Fill.Checked = false;
            storage.MF.TSButtonPicker.Checked = true;

            storage.MF.TSButtonBullEye.Enabled = true;
            storage.MF.TSButtonPicker.Enabled = true;
            storage.MF.TSButtonReduce.Enabled = true;
            storage.MF.TSButtonRestore.Enabled = true;
            storage.MF.Fill.Enabled = true;
            storage.MF.Smooth.Enabled = true;
            storage.MF.Erase.Enabled = true;
            storage.MF.TSButtonPicker.Enabled = true;
            Text = "";
            storage.MF.mode = 0;
            if (Checked != null)
                foreach (CChecked check in Checked)
                {
                    if (check != null)
                        foreach (CIJK ijk in check)
                        {
                            for (int i = 0; i < ijk.added.Length; i++)
                            {
                                if (i < storage.Props.Static.Prop.Count)
                                {
                                    storage.Props.Static.Prop[i].Add[ijk.i, ijk.j, ijk.k] = ijk.added[i];
                                    storage.Props.Static.Prop[i].Mult[ijk.i, ijk.j, ijk.k] = ijk.mult[i];
                                }
                                else
                                {
                                    storage.Props.Created.Prop[i - storage.Props.Static.Prop.Count].Add[ijk.i, ijk.j, ijk.k] = ijk.added[i];
                                    storage.Props.Created.Prop[i - storage.Props.Static.Prop.Count].Mult[ijk.i, ijk.j, ijk.k] = ijk.mult[i];
                                }
                            }
                            storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] = ijk.act;
                        }
                }
            storage.Instruments.Fill.Dispose();
            storage.Instruments.Erase.Dispose();
            storage.Vizualization.Map.Update();
            storage.MF.glc_map.Invalidate();
            Close();
        }

        private void Brush_Load(object sender, EventArgs e)
        {
            K0.Enabled = false;
            IsPick = false;
            Checked = new List<CChecked>();
            switch (Text)
            {
                case "Fill":
                    storage.Instruments.Fill.Dispose();
                    I0.Visible = true;
                    J0.Visible = true;
                    K0.Visible = true;
                    Pick.Visible = true;
                    Cell.Visible = true;
                    Val.Visible = true;
                    Cell.Checked = true;
                    ChangeType.Visible = true;
                    ChangeType.Checked = true;
                    IsCurrent.Visible = true;
                    IsCurrent.Checked = false;
                    I0.Text = (storage.Instruments.Fill.i0 + 1).ToString();
                    J0.Text = (storage.Instruments.Fill.j0 + 1).ToString();
                    K0.Text = (storage.Instruments.Fill.k0 + 1).ToString();
                    break;
                case "Smooth":
                    storage.Instruments.Smooth.Dispose();
                    I0.Visible = false;
                    J0.Visible = false;
                    K0.Visible = true;
                    K0.Enabled = true;
                    Cell.Visible = false;
                    Val.Visible = false;
                    ChangeType.Visible = false;
                    IsCurrent.Visible = false;
                    K0.Text = "0.5";
                    Pick.Visible = false;
                    break;
                case "Erase":
                    storage.Instruments.Erase.Dispose();
                    I0.Visible = false;
                    J0.Visible = false;
                    K0.Visible = false;
                    Pick.Visible = false;
                    Cell.Visible = false;
                    Val.Visible = false;
                    ChangeType.Visible = true;
                    ChangeType.Checked = false;
                    IsCurrent.Visible = true;
                    IsCurrent.Checked = true;
                    break;
            }
        }

        private void Pick_Click(object sender, EventArgs e)
        {
            IsPick = !IsPick;
        }

        private void OkBth_Click(object sender, EventArgs e)
        {
            if (!IsApply)
                Apply_Click(sender, e);
            else
            {
                storage.GridInfo.actnum.CheckNTGPORO();
                storage.Vizualization.Map.Update();
                storage.MF.glc_map.Invalidate();
            }
            storage.MF.Smooth.Checked = false;
            storage.MF.Erase.Checked = false;
            storage.MF.Fill.Checked = false;
            storage.MF.TSButtonPicker.Checked = true;

            storage.MF.TSButtonBullEye.Enabled = true;
            storage.MF.TSButtonPicker.Enabled = true;
            storage.MF.TSButtonReduce.Enabled = true;
            storage.MF.TSButtonRestore.Enabled = true;
            storage.MF.Fill.Enabled = true;
            storage.MF.Smooth.Enabled = true;
            storage.MF.Erase.Enabled = true;
            storage.MF.TSButtonPicker.Enabled = true;
            Text = "";
            storage.MF.mode = 0;
            Close();
        }

        private void Apply_Click(object sender, EventArgs e)
        {
            switch (Text)
            {
                case "Fill":
                    storage.Instruments.Fill.SaveCells();
                    storage.Instruments.Fill.SaveFill();
                    break;
                case "Smooth":
                    storage.Instruments.Smooth.SaveCells();
                    storage.Instruments.Smooth.SaveSmooth();
                    break;
                case "Erase":
                    storage.Instruments.Erase.SaveCells();
                    storage.Instruments.Erase.SaveErase();
                    break;
            }
            storage.Instruments.Fill.Dispose();
            storage.Instruments.Fill.IsEmpty = true;
            storage.Instruments.Erase.Dispose();
            storage.Instruments.Erase.IsEmpty = true;
            storage.Instruments.Smooth.Dispose();
            storage.Instruments.Smooth.IsEmpty = true;
            storage.GridInfo.actnum.CheckNTGPORO();
            storage.Vizualization.Map.Update();
            storage.MF.glc_map.Invalidate();
            IsApply = true;
        }

        private void Brush_FormClosing(object sender, FormClosingEventArgs e)
        {
            storage.MF.Smooth.Checked = false;
            storage.MF.Erase.Checked = false;
            storage.MF.Fill.Checked = false;
            storage.MF.TSButtonPicker.Checked = true;

            storage.MF.TSButtonBullEye.Enabled = true;
            storage.MF.TSButtonPicker.Enabled = true;
            storage.MF.TSButtonReduce.Enabled = true;
            storage.MF.TSButtonRestore.Enabled = true;
            storage.MF.Fill.Enabled = true;
            storage.MF.Smooth.Enabled = true;
            storage.MF.Erase.Enabled = true;
            storage.MF.TSButtonPicker.Enabled = true;
            Text = "";
            storage.MF.mode = 0;
            storage.Instruments.Fill.Dispose();
            storage.Instruments.Erase.Dispose();
        }

        private void Cell_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Val_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Cell_Click(object sender, EventArgs e)
        {
            Cell.Checked = true;
            Val.Checked = false;
            I0.Visible = true;
            J0.Visible = true;
            Pick.Visible = true;
            I0.Text = (storage.Instruments.Fill.i0 + 1).ToString();
            J0.Text = (storage.Instruments.Fill.j0 + 1).ToString();
            K0.Text = (storage.Instruments.Fill.k0 + 1).ToString();
            storage.Instruments.Fill.IsVal = false;
            K0.Enabled = false;
        }

        private void Val_Click(object sender, EventArgs e)
        {
            Val.Checked = true;
            Cell.Checked = false;
            I0.Visible = false;
            J0.Visible = false;
            Pick.Visible = false;
            K0.Text = storage.Instruments.Fill.Val.ToString();
            storage.Instruments.Fill.IsVal = true;
            K0.Enabled = true;
        }

        private void IsCurrent_Click(object sender, EventArgs e)
        {
            if (Text == "Erase")
            {
                IsCurrent.Checked = true;
                ChangeType.Checked = false;
            }
        }

        private void ChangeType_Click(object sender, EventArgs e)
        {
            if (Text == "Erase")
            {
                IsCurrent.Checked = false;
                ChangeType.Checked = true;
            }
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            if (Checked.Count > 0)
            {
                foreach (CIJK ijk in Checked[Checked.Count - 1])
                {
                    for (int i = 0; i < ijk.added.Length; i++)
                    {
                        if (i < storage.Props.Static.Prop.Count)
                        {
                            storage.Props.Static.Prop[i].Add[ijk.i, ijk.j, ijk.k] = ijk.added[i];
                            storage.Props.Static.Prop[i].Mult[ijk.i, ijk.j, ijk.k] = ijk.mult[i];
                        }
                        else
                        {
                            storage.Props.Created.Prop[i - storage.Props.Static.Prop.Count].Add[ijk.i, ijk.j, ijk.k] = ijk.added[i];
                            storage.Props.Created.Prop[i - storage.Props.Static.Prop.Count].Mult[ijk.i, ijk.j, ijk.k] = ijk.mult[i];
                        }
                    }
                    storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] = ijk.act;
                }
                Checked.Remove(Checked[Checked.Count - 1]);
                switch (Text)
                {
                    case "Fill":
                        storage.Instruments.Fill.SendCells();
                        //storage.Instruments.Fill.Processing();
                        break;
                    case "Erase":
                        storage.Instruments.Erase.SendCells();
                        //storage.Instruments.Erase.Processing();
                        break;
                    case "Smooth":
                        storage.Instruments.Smooth.SendCells();
                        //storage.Instruments.Smooth.Processing();
                        break;
                }
                storage.GridInfo.actnum.CheckNTGPORO();
                storage.Vizualization.Map.Update();
                storage.MF.glc_intersectionI.Invalidate();
                storage.MF.glc_intersectionJ.Invalidate();
                storage.MF.glc_map.Invalidate();
            }
        }
    }
}
