using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using System.Windows.Forms;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class CFill
        {
            CStorage storage;

            public CFill(object sender)
            {
                storage = (CStorage)sender;
                chk = new List<Windows.Brush.CChecked>();
                IJ = new List<CIJ>();
            }

            #region Params
            public bool IsEmpty = true;
            public int k1 = 1000, k2 = 0;
            public long start;
            public int prop = -1;
            public int i0 = 0, j0 = 0, k0 = 0;
            public bool IsVal = false;
            public float Val = 0;
            public bool ActOnly = false;
            public string type = "o";
            public List<Windows.Brush.CChecked> chk;
            bool prevEd;
            public bool Checked = false;
            List<CIJ> IJ;

            class CIJ
            {
                public int i, j;
                public CIJ(int I, int J)
                {
                    i = I;
                    j = J;
                }
            }

            #endregion

            public void Read(string str)
            {
                string[] splitted = str.Split(' ');
                prop = splitted[1].Equals("ALL") ? -1 : ((splitted[1].Contains("NEW")) ? Convert.ToInt32(splitted[1].Substring(3)) : storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[splitted[1]]));
                ActOnly = (splitted[2].Equals("1"));
                i0 = Convert.ToInt32(splitted[3]);
                j0 = Convert.ToInt32(splitted[4]);
                k0 = Convert.ToInt32(splitted[5]);
                k1 = Convert.ToInt32(splitted[6]);
                k2 = Convert.ToInt32(splitted[7]);
                start = Convert.ToInt32(splitted[8]);
                if (splitted.Length > 9)
                {
                    IsVal = splitted[9].Equals("1");
                    Val = (float)Convert.ToDouble(splitted[10]);
                    if (splitted.Length > 11)
                    {
                        type = splitted[11];
                    }
                    else
                        type = "o";
                    if (type.Equals("l"))
                        prop = Convert.ToInt32(splitted[1].Substring(3));
                }
                ReadCells();
            }

            public void ReadCells()
            {
                chk.Clear();
                IJ.Clear();
                chk = new List<Windows.Brush.CChecked>();
                chk.Add(new Windows.Brush.CChecked());
                //chk[chk.Count - 1] = new ;
                IJ = new List<CIJ>();
                string fn = storage.MF.DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Name) + ".fll";
                string[] str = File.ReadAllLines(fn);
                long i = start - 1;
                while (!str[i].Equals(" "))
                {
                    string[] split = str[i].Split(' ');
                    Windows.Brush.CIJK ijk = new Windows.Brush.CIJK(Convert.ToInt32(split[0]), Convert.ToInt32(split[1]), Convert.ToInt32(split[2]));
                    CIJ n = new CIJ(ijk.i, ijk.j);
                    bool already = false;
                    if (IJ.Count > 0)
                    {
                        foreach (CIJ ij in IJ)
                        {
                            if (ij.i == n.i && ij.j == n.j)
                            {
                                already = true;
                                break;
                            }
                        }
                        if (!already)
                            IJ.Add(n);
                    }
                    else
                        IJ.Add(n);
                    ijk.act = Convert.ToInt32(split[3]);
                    if (prop != -1)
                    {
                        ijk.mult = new float[1];
                        ijk.added = new float[1];
                        ijk.mult[0] = (float)Convert.ToDouble(split[5]);
                        ijk.added[0] = (float)Convert.ToDouble(split[6]);
                    }
                    else
                    {
                        int j = 4;
                        List<int> pr = new List<int>();
                        int max = 0;
                        List<float> ad = new List<float>();
                        List<float> mult = new List<float>();
                        while (j < split.Length)
                        {
                            if (storage.Props.Static.PropN.Keys.Contains(split[j]))
                            {
                                int index = storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[split[j]]);
                                pr.Add(index);
                                if (max < pr[pr.Count - 1])
                                    max = pr[pr.Count - 1];
                                ad.Add((float)Convert.ToDouble(split[j + 2]));
                                mult.Add((float)Convert.ToDouble(split[j + 1]));
                            }
                            j += 3;
                        }
                        ijk.added = new float[max + 1];
                        ijk.mult = new float[max + 1];
                        for (int ii = 0; ii < ad.Count; ii++)
                        {
                            ijk.added[pr[ii]] = ad[ii];
                            ijk.mult[pr[ii]] = mult[ii];
                        }
                    }
                    if (chk.Count > 0)
                    {
                        chk[chk.Count - 1].Add(ijk);
                    }
                    else
                    {
                        chk.Add(new Windows.Brush.CChecked());
                        chk[0].Add(ijk);
                    }
                    i++;
                }
            }

            public void UpdateTable(DataGridView dgv)
            {
                if (!dgv.Tag.Equals("FI"))
                {
                    dgv.Rows.Clear();
                    dgv.Tag = "FI";
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[0].Cells[0].Value = "Base Cell I";
                    dgv.Rows[0].Cells[1].Value = i0 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[1].Cells[0].Value = "Base Cell J";
                    dgv.Rows[1].Cells[1].Value = j0 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[2].Cells[0].Value = "Top K";
                    dgv.Rows[2].Cells[1].Value = k1 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[3].Cells[0].Value = "Bottom K";
                    dgv.Rows[3].Cells[1].Value = k2 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[4].Cells[0].Value = "Value";
                    dgv.Rows[4].Cells[1].Value = Val;
                    DataGridViewRow row = new DataGridViewRow();
                    DataGridViewComboBoxCell cell_CB = new DataGridViewComboBoxCell();
                    row.CreateCells(dgv);
                    row.Cells[0].Value = "Fill mode";
                    cell_CB.Items.AddRange(new string[] { "Cell", "Value" });
                    //cell_CB.Selected = 1;
                    row.Cells[1] = cell_CB;
                    row.Cells[1].Value = (IsVal) ? (row.Cells[1] as DataGridViewComboBoxCell).Items[1] : (row.Cells[1] as DataGridViewComboBoxCell).Items[0];
                    dgv.Rows.Add(row);
                }
                else
                {
                    dgv.Rows[0].Cells[1].Value = i0 + 1;
                    dgv.Rows[1].Cells[1].Value = j0 + 1;
                    dgv.Rows[2].Cells[1].Value = k1 + 1;
                    dgv.Rows[3].Cells[1].Value = k2 + 1;
                    dgv.Rows[4].Cells[1].Value = Val;
                    dgv.Rows[5].Cells[1].Value = (IsVal) ? (dgv.Rows[5].Cells[1] as DataGridViewComboBoxCell).Items[1] : (dgv.Rows[5].Cells[1] as DataGridViewComboBoxCell).Items[0];
                }
            }

            public void Draw()
            {
                GL.Color4(150, 0, 0, 0.5);
                foreach (CIJ ij in IJ)
                {
                    double xc, yc, dx, dy;
                    xc = storage.Cell.CenterX(ij.i, ij.j);
                    yc = storage.Cell.CenterY(ij.i, ij.j);
                    dx = storage.GridInfo.CellSizeI;
                    dy = storage.GridInfo.CellSizeJ;
                    GL.Begin(PrimitiveType.Triangles);
                    GL.Vertex2(xc + dx / 2, yc + dy / 2);
                    GL.Vertex2(xc - dx / 2, yc + dy / 2);
                    GL.Vertex2(xc + dx / 2, yc - dy / 2);
                    GL.Vertex2(xc + dx / 2, yc - dy / 2);
                    GL.Vertex2(xc - dx / 2, yc + dy / 2);
                    GL.Vertex2(xc - dx / 2, yc - dy / 2);
                    GL.End();
                }
            }

            public void Processing()
            {
                prevEd = storage.Edited;
                storage.Edited = true;
                if (prop == -1)
                {
                    Parallel.For(0, storage.Props.Static.Prop.Count - 1, ii =>

                    //foreach (CStorage.CInitialProperty pr in storage.Props.Static.Prop)
                    {
                        CStorage.CInitialProperty pr = storage.Props.Static.Prop[ii];
                        float val = pr.Value(i0, j0, k0);
                        //Parallel.For(0, chk[chk.Count - 1].Cells.Count - 1, ii =>
                        foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1])
                        {
                            //Windows.Brush.CIJK ijk = chk[chk.Count - 1].Cells[ii];
                            if (ijk.k != k0)
                                val = pr.Value(i0, j0, ijk.k);
                            if (ActOnly)
                            {
                                if (storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] == 0)
                                {
                                    pr.Mult[ijk.i, ijk.j, ijk.k] = 0;
                                    pr.Add[ijk.i, ijk.j, ijk.k] = (IsVal) ? Val : val;
                                }
                            }
                            else
                            {
                                pr.Mult[ijk.i, ijk.j, ijk.k] = 0;
                                pr.Add[ijk.i, ijk.j, ijk.k] = (IsVal) ? Val : val;
                            }
                        }
                    });
                    //}
                }
                else
                {
                    if (type.Equals("o"))
                    {
                        float val = storage.Props.Static.Prop[prop].Value(i0, j0, k0);
                        //Parallel.For(0, chk[chk.Count - 1].Cells.Count - 1, ii =>
                        foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1])
                        {
                            //Windows.Brush.CIJK ijk = chk[chk.Count - 1].Cells[ii];
                            if (ijk.k != k0)
                                val = storage.Props.Static.Prop[prop].Value(i0, j0, ijk.k);
                            if (ActOnly)
                            {
                                if (storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] == 0)
                                {
                                    storage.Props.Static.Prop[prop].Mult[ijk.i, ijk.j, ijk.k] = 0;
                                    storage.Props.Static.Prop[prop].Add[ijk.i, ijk.j, ijk.k] = (IsVal) ? Val : val;
                                }
                            }
                            else
                            {
                                storage.Props.Static.Prop[prop].Mult[ijk.i, ijk.j, ijk.k] = 0;
                                storage.Props.Static.Prop[prop].Add[ijk.i, ijk.j, ijk.k] = (IsVal) ? Val : val;
                            }
                        }
                    }
                    else
                    {
                        float val = storage.Props.Created.Prop[prop].Value(i0, j0, k0);
                        //Parallel.For(0, chk[chk.Count - 1].Cells.Count - 1, ii =>
                        foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1])
                        {
                            //Windows.Brush.CIJK ijk = chk[chk.Count - 1].Cells[ii];
                            if (ijk.k != k0)
                                val = storage.Props.Static.Prop[prop].Value(i0, j0, ijk.k);
                            if (ActOnly)
                            {
                                if (storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] == 0)
                                {
                                    storage.Props.Created.Prop[prop].Mult[ijk.i, ijk.j, ijk.k] = 0;
                                    storage.Props.Created.Prop[prop].Add[ijk.i, ijk.j, ijk.k] = (IsVal) ? Val : val;
                                }
                            }
                            else
                            {
                                storage.Props.Created.Prop[prop].Mult[ijk.i, ijk.j, ijk.k] = 0;
                                storage.Props.Created.Prop[prop].Add[ijk.i, ijk.j, ijk.k] = (IsVal) ? Val : val;
                            }
                        }
                    }
                    //});
                }
                if (ActOnly)
                {
                    //Parallel.For(0, chk[chk.Count - 1].Cells.Count - 1, ii =>
                    foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1])
                    {
                        //Windows.Brush.CIJK ijk = chk[chk.Count - 1].Cells[ii];
                        if (storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] == 0)
                        {
                            storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] = 1;
                        }
                    }
                    //});
                }
                storage.Edited = prevEd;
            }

            public void SendCells()
            {
                chk = storage.MF.brush.Checked;
                IsEmpty = IsEmpty && (chk[chk.Count - 1].Count == 0);
                k1 = Math.Min(k1, storage.Vizualization.KRange[0] + (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK);
                k2 = Math.Max(k2, storage.Vizualization.KRange[1] + (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK);
                ActOnly = storage.MF.brush.ChangeType.Checked;
                if (storage.Vizualization.CurrentProperty.Name.Substring(0, 3).Equals("NEW"))
                {
                    type = "l";
                    prop = Convert.ToInt32(storage.Vizualization.CurrentProperty.Name.Substring(3));
                }
                else
                {
                    type = "o";
                    prop = storage.MF.brush.IsCurrent.Checked ? storage.Props.Static.Prop.IndexOf(storage.Vizualization.CurrentProperty) : -1;
                }

                IsVal = storage.MF.brush.Val.Checked;
                Val = (IsVal) ? (float)Convert.ToDouble(storage.MF.brush.K0.Text) : 0;
            }

            public void Dispose()
            {
                chk.Clear();
                IJ.Clear();
                k1 = 1000;
                k2 = 0;
                Checked = false;
            }

            public void SaveCells()
            {
                if (IsEmpty)
                    return;
                start = 1;
                string fn = storage.MF.DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Name) + ".fll";
                if (File.Exists(fn))
                {
                    string[] str = File.ReadAllLines(fn);
                    start = str.Length + 1;
                }
                StreamWriter sw = new StreamWriter(fn, true);
                foreach (Windows.Brush.CChecked c in chk)
                    foreach (Windows.Brush.CIJK ijk in c)
                    {
                        string write = ijk.i.ToString() + ' ' + ijk.j.ToString() + ' ' + ijk.k.ToString() + ' ' + ijk.act.ToString();
                        if (prop == -1)
                            for (int i = 0; i < ijk.added.Length; i++)
                            {
                                if (i < storage.Props.Static.Prop.Count)
                                    write += ' ' + storage.Props.Static.Prop[i].Name + ' ' + ijk.mult[i].ToString() + ' ' + ijk.added[i].ToString();
                                else
                                    write += ' ' + storage.Props.Created.Prop[i - storage.Props.Static.Prop.Count].Name + ' ' + ijk.mult[i].ToString() + ' ' + ijk.added[i].ToString();
                            }
                        else
                            write += ' ' + storage.Vizualization.CurrentProperty.Name + ' ' + ijk.mult[0].ToString() + ' ' + ijk.added[0].ToString();
                        sw.WriteLine(write);
                    }
                IsEmpty = false;
                sw.WriteLine(' ');
                sw.Dispose();
            }

            public void SaveFill()
            {
                if (IsEmpty)
                    return;
                string pr = (prop == -1) ? "ALL" : storage.Vizualization.CurrentProperty.Name;
                string str = "Fill " + pr + ((IsVal) ? "; Value: " + Val.ToString() : "; Base cell " + (i0 + 1).ToString() + '/' + (j0 + 1).ToString()) + "; K-Range " + (k1 + 1).ToString() + '/' + (k2 + 1).ToString();
                System.Windows.Forms.TreeNode tn = new System.Windows.Forms.TreeNode(str);
                tn.Tag = "FI " + pr + ' ' + (ActOnly ? "1" : "0") + ' ' + i0.ToString() + ' ' + j0.ToString() + ' ' + k0.ToString() + ' ' + k1.ToString() + ' ' + k2.ToString() + ' ' + start.ToString() + ' ' + (IsVal ? "1" : "0") + ' ' + Val.ToString() + ' ' + type;
                tn.Checked = true;
                tn.ImageIndex = 4;
                tn.SelectedImageIndex = 4;
                if (!storage.MF.TV_boxes.Nodes.Contains(tn))
                    storage.MF.TV_boxes.AddNode(tn);
            }

            public string GetName()
            {
                string pr = (prop == -1) ? "ALL" : (type.Equals("o") ? storage.Props.Static.Prop[prop].Name : storage.Props.Created.Prop[prop].Name);
                return "Fill " + pr + ((IsVal) ? "; Value: " + Val.ToString() : "; Base cell " + (i0 + 1).ToString() + '/' + (j0 + 1).ToString()) + "; K-Range " + (k1 + 1).ToString() + '/' + (k2 + 1).ToString();
            }

            public string GetTag()
            {
                string pr = (prop == -1) ? "ALL" : (type.Equals("o") ? storage.Props.Static.Prop[prop].Name : storage.Props.Created.Prop[prop].Name);
                return "FI " + pr + ' ' + (ActOnly ? "1" : "0") + ' ' + i0.ToString() + ' ' + j0.ToString() + ' ' + k0.ToString() + ' ' + k1.ToString() + ' ' + k2.ToString() + ' ' + start.ToString() + ' ' + (IsVal ? "1" : "0") + ' ' + Val.ToString() + ' ' + type;
            }
        }
    }
}
