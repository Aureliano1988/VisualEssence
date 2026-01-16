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
        public class CSmooth
        {
            CStorage storage;
            public CStorage.CInitialProperty prop;
            public bool IsEmpty = true;
            public int k1 = 1000, k2 = 0;
            public float weight = 0;
            int start;
            public int radius = 0;
            public List<Windows.Brush.CChecked> chk;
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

            public CSmooth(object sender)
            {
                storage = (CStorage)sender;
                k1 = 1000;
                k2 = 0;
                chk = new List<Windows.Brush.CChecked>();
                IJ = new List<CIJ>();
            }

            public void Read(string str)
            {
                string[] splitted = str.Split(' ');
                if (splitted[1].Substring(0, 3).Equals("NEW"))
                    prop = storage.Props.Created.Prop[Convert.ToInt32(splitted[1].Substring(3))];
                else
                    prop = storage.Props.Static.PropN[splitted[1]];
                radius = Convert.ToInt32(splitted[2]);
                k1 = Convert.ToInt32(splitted[3]);
                k2 = Convert.ToInt32(splitted[4]);
                start = Convert.ToInt32(splitted[5]);
                ReadCells();
            }

            public void Draw()
            {
                GL.Color4(150, 150, 0, 0.25);

                foreach (CIJ ijk in IJ)
                {
                    double xc, yc, dx, dy;
                    xc = storage.Cell.CenterX(ijk.i, ijk.j);
                    yc = storage.Cell.CenterY(ijk.i, ijk.j);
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

            public void ReadCells()
            {
                chk = new List<Windows.Brush.CChecked>();
                chk.Add(new Windows.Brush.CChecked());
                //chk[chk.Count - 1] = new List<Windows.Brush.CIJK>();

                string fn = storage.MF.DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Name) + ".smo";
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

                    ijk.act = 1;
                    ijk.added = new float[1];
                    ijk.mult = new float[1];
                    ijk.mult[0] = (float)Convert.ToDouble(split[3]);
                    ijk.added[0] = (float)Convert.ToDouble(split[4]);
                    chk[chk.Count - 1].Add(ijk);
                    i++;
                }
            }

            public void Dispose()
            {
                chk.Clear();
                IJ.Clear();
                k1 = 1000;
                k2 = 0;
                Checked = false;
            }

            public void SendCells()
            {
                chk = storage.MF.brush.Checked;
                if (chk.Count > 0)
                {
                    radius = chk[chk.Count - 1].maxRow;
                    IsEmpty = IsEmpty && (chk[chk.Count - 1].Count == 0);
                }
                k1 = Math.Min(k1, storage.Vizualization.KRange[0] + (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK);
                k2 = Math.Max(k2, storage.Vizualization.KRange[1] + (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK);
                prop = storage.Vizualization.CurrentProperty;

                weight = (float)Convert.ToDouble(storage.MF.brush.K0.Text);
            }

            public void Processing()
            {
                bool prevEd = storage.Edited;
                storage.Edited = true;
                float[, ,] tempAdd = prop.Add;
                float[, ,] tempMult = prop.Mult;
                int rows = radius;
                if (chk.Count > 0)
                    Parallel.For(0, chk[chk.Count - 1].Count - 1, ii =>
                    //foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1].Cells)
                    {
                        Windows.Brush.CIJK ijk = chk[chk.Count - 1][ii];
                        float add = 0;
                        float sumw = 0;
                        float R = 0;
                        for (int i = 0; i <= rows; i++)
                            for (int j = 0; j <= rows; j++)
                            {
                                R = i + j;
                                if (R > 0)
                                {
                                    R = 1 / R;
                                    int i0 = ijk.i - i;
                                    int j0 = ijk.j - j;
                                    if (i0 >= 0 && j0 >= 0)
                                    {
                                        if (storage.GridInfo.actnum[i0, j0, ijk.k] == 1)
                                        {
                                            add += (prop.Value(i0, j0, ijk.k) * prop.Mult[i0, j0, ijk.k] + prop.Add[i0, j0, ijk.k]) * R;
                                            sumw += R;
                                        }
                                    }
                                    i0 = ijk.i + i;
                                    j0 = ijk.j + j;
                                    if (i0 < storage.GridInfo.NI && j0 < storage.GridInfo.NJ)
                                    {
                                        if (storage.GridInfo.actnum[i0, j0, ijk.k] == 1)
                                        {
                                            add += (prop.Value(i0, j0, ijk.k) * prop.Mult[i0, j0, ijk.k] + prop.Add[i0, j0, ijk.k]) * R;
                                            sumw += R;
                                        }
                                    }
                                    if (i * j > 0)
                                    {
                                        i0 = ijk.i - i;
                                        j0 = ijk.j + j;
                                        if (i0 >= 0 && j0 < storage.GridInfo.NJ)
                                        {
                                            if (storage.GridInfo.actnum[i0, j0, ijk.k] == 1)
                                            {
                                                add += (prop.Value(i0, j0, ijk.k) * prop.Mult[i0, j0, ijk.k] + prop.Add[i0, j0, ijk.k]) * R;
                                                sumw += R;
                                            }
                                        }
                                        i0 = ijk.i + i;
                                        j0 = ijk.j - j;
                                        if (i0 < storage.GridInfo.NI && j0 >= 0)
                                        {
                                            if (storage.GridInfo.actnum[i0, j0, ijk.k] == 1)
                                            {
                                                add += (prop.Value(i0, j0, ijk.k) * prop.Mult[i0, j0, ijk.k] + prop.Add[i0, j0, ijk.k]) * R;
                                                sumw += R;
                                            }
                                        }
                                    }
                                }
                            }
                        add *= (sumw > 0) ? (1 / sumw) : 0;
                        tempMult[ijk.i, ijk.j, ijk.k] = weight;
                        tempAdd[ijk.i, ijk.j, ijk.k] = add * (1 - weight);
                        //}
                    });
                prop.Add = tempAdd;
                prop.Mult = tempMult;
                storage.Edited = prevEd;
            }

            public void UpdateTable(DataGridView dgv)
            {
                if (!dgv.Tag.Equals("SM"))
                {
                    dgv.Rows.Clear();
                    dgv.Tag = "SM";
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[0].Cells[0].Value = "Radius";
                    dgv.Rows[0].Cells[1].Value = radius;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[1].Cells[0].Value = "Weight";
                    dgv.Rows[1].Cells[1].Value = weight;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[2].Cells[0].Value = "Top K";
                    dgv.Rows[2].Cells[1].Value = k1 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[3].Cells[0].Value = "Bottom K";
                    dgv.Rows[3].Cells[1].Value = k2 + 1;
                }
                else
                {
                    dgv.Rows[0].Cells[1].Value = radius;
                    dgv.Rows[1].Cells[1].Value = weight;
                    dgv.Rows[2].Cells[1].Value = k1 + 1;
                    dgv.Rows[3].Cells[1].Value = k2 + 1;
                }
            }

            public void SaveCells()
            {
                if (IsEmpty)
                    return;
                start = 1;
                string fn = storage.MF.DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Name) + ".smo";
                if (File.Exists(fn))
                {
                    string[] str = File.ReadAllLines(fn);
                    start = str.Length + 1;
                }
                StreamWriter sw = new StreamWriter(fn, true);
                foreach (Windows.Brush.CChecked c in chk)
                    foreach (Windows.Brush.CIJK ijk in c)
                    {
                        string write = ijk.i.ToString() + ' ' + ijk.j.ToString() + ' ' + ijk.k.ToString();
                        write += ' ' + ijk.mult[0].ToString() + ' ' + ijk.added[0].ToString();
                        sw.WriteLine(write);
                    }
                IsEmpty = false;
                sw.WriteLine(' ');
                sw.Dispose();
            }

            public void SaveSmooth()
            {
                if (IsEmpty)
                    return;
                string pr = prop.Name;
                string str = "Smooth " + pr + "; Radius " + radius.ToString() + "; K-Range " + (k1 + 1).ToString() + '/' + (k2 + 1).ToString();
                System.Windows.Forms.TreeNode tn = new System.Windows.Forms.TreeNode(str);
                tn.Tag = "SM " + pr + ' ' + radius.ToString() + ' ' + k1.ToString() + ' ' + k2.ToString() + ' ' + start.ToString();
                tn.Checked = true;
                tn.ImageIndex = 6;
                tn.SelectedImageIndex = 6;
                if (!storage.MF.TV_boxes.Nodes.Contains(tn))
                    storage.MF.TV_boxes.AddNode(tn);
            }

            public string GetName()
            {
                return "Smooth " + prop.Name + "; Radius " + radius.ToString() + "; K-Range " + (k1 + 1).ToString() + '/' + (k2 + 1).ToString();
            }

            public string GetTag()
            {
                return "SM " + prop.Name + ' ' + radius.ToString() + ' ' + k1.ToString() + ' ' + k2.ToString() + ' ' + start.ToString();
            }
        }
    }
}
