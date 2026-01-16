using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class CErase
        {
            CStorage storage;
            public int prop = -1;
            public bool ActOnly = false;
            public int k1 = 1000, k2 = 0;
            public long start;
            public bool IsEmpty = true;
            public List<Windows.Brush.CChecked> chk;
            public bool Checked = false;
            List<CIJ> IJ;
            string type = "o";

            class CIJ
            {
                public int i, j;
                public CIJ(int I, int J)
                {
                    i = I;
                    j = J;
                }
            }

            public CErase(object sender)
            {
                storage = (CStorage)sender;
                chk = new List<Windows.Brush.CChecked>();
                IJ = new List<CIJ>();
            }

            public void Read(string str)
            {
                string[] splitted = str.Split(' ');
                prop = splitted[1].Equals("ALL") ? -1 : storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[splitted[1]]);
                ActOnly = (splitted[2].Equals("1"));
                k1 = Convert.ToInt32(splitted[3]);
                k2 = Convert.ToInt32(splitted[4]);
                start = Convert.ToInt32(splitted[5]);
                if (splitted.Length > 6)
                {
                    type = splitted[6];
                    if (type.Equals("l"))
                        prop = Convert.ToInt32(splitted[1].Substring(3));
                }
                ReadCells();
            }

            public void ReadCells()
            {
                chk = new List<Windows.Brush.CChecked>();
                chk.Add(new Windows.Brush.CChecked());
                //chk[chk.Count - 1].Cells = new List<Windows.Brush.CIJK>();

                string fn = storage.MF.DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Name) + ".era";
                string[] str = File.ReadAllLines(fn);
                long i = start - 1;
                while (!str[i].Equals(" "))
                {
                    string[] split = str[i].Split(' ');
                    Windows.Brush.CIJK ijk = new Windows.Brush.CIJK(Convert.ToInt32(split[0]), Convert.ToInt32(split[1]), Convert.ToInt32(split[2]));
                    CIJ n = new CIJ(ijk.i, ijk.j);
                    bool already = false;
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

                    if (prop != -1)
                    {
                        ijk.mult = new float[1];
                        ijk.added = new float[1];
                        ijk.mult[0] = (float)Convert.ToDouble(split[4]);
                        ijk.added[0] = (float)Convert.ToDouble(split[5]);
                    }
                    else
                    {
                        int j = 3;
                        List<int> pr = new List<int>();
                        int max = 0;
                        List<float> ad = new List<float>();
                        List<float> mult = new List<float>();
                        while (j < split.Length)
                        {
                            if (storage.Props.Static.PropN.Keys.Contains(split[j]))
                            {
                                pr.Add(storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[split[j]]));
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
                    chk[chk.Count - 1].Add(ijk);
                    i++;
                }
            }

            public void Processing()
            {
                bool prevEd = storage.Edited;
                storage.Edited = true;
                if (prop != -1)
                {
                    Parallel.For(0, chk[chk.Count - 1].Count - 1, i =>
                    //foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1].Cells)
                    {
                        if (!ActOnly)
                        {
                            if (type.Equals("o"))
                            {
                                storage.Props.Static.Prop[prop].Mult[chk[chk.Count - 1][i].i, chk[chk.Count - 1][i].j, chk[chk.Count - 1][i].k] = 1;
                                storage.Props.Static.Prop[prop].Add[chk[chk.Count - 1][i].i, chk[chk.Count - 1][i].j, chk[chk.Count - 1][i].k] = 0;
                            }
                            else
                            {
                                storage.Props.Created.Prop[prop].Mult[chk[chk.Count - 1][i].i, chk[chk.Count - 1][i].j, chk[chk.Count - 1][i].k] = 1;
                                storage.Props.Created.Prop[prop].Add[chk[chk.Count - 1][i].i, chk[chk.Count - 1][i].j, chk[chk.Count - 1][i].k] = 0;
                            }
                        }
                        else
                        {
                            //CStorage.CGridInfo.CActnum.tIJK tijk = new CStorage.CGridInfo.CActnum.tIJK(chk[chk.Count - 1].Cells[i].i, chk[chk.Count - 1].Cells[i].j, chk[chk.Count - 1].Cells[i].k);
                            //if (!storage.GridInfo.actnum.actnumIndexes.Contains(tijk))
                            storage.Edited = false;
                            int act = storage.GridInfo.actnum[chk[chk.Count - 1][i].i, chk[chk.Count - 1][i].j, chk[chk.Count - 1][i].k];
                            storage.Edited = true;
                            if (act == 0)
                                storage.GridInfo.actnum[chk[chk.Count - 1][i].i, chk[chk.Count - 1][i].j, chk[chk.Count - 1][i].k] = 0;
                        }
                        // }
                    });
                }
                else
                {
                    //Parallel.For(0, storage.Props.Static.Prop.Count - 1, ii =>
                    //{
                    //CStorage.CInitialProperty pr = storage.Props.Static.Prop[ii];
                    foreach (Windows.Brush.CIJK ijk in chk[chk.Count - 1])
                    {
                        if (!ActOnly)
                            foreach (CStorage.CInitialProperty pr in storage.Props.Static.Prop)
                            {
                                pr.Mult[ijk.i, ijk.j, ijk.k] = 1;
                                pr.Add[ijk.i, ijk.j, ijk.k] = 0;
                            }
                        else
                        {
                            storage.Edited = false;
                            int act = storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k];
                            storage.Edited = true;
                            if (act == 0)
                                storage.GridInfo.actnum[ijk.i, ijk.j, ijk.k] = 0;

                        }
                    }
                    //});
                }
                storage.Edited = prevEd;
            }

            public void Draw()
            {
                GL.Color4(150, 150, 150, 0.75);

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

            public void SendCells()
            {
                chk = storage.MF.brush.Checked;
                IsEmpty = IsEmpty && (chk[chk.Count - 1].Count == 0);
                k1 = Math.Min(k1, storage.Vizualization.KRange[0]+ (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK);
                k2 = Math.Max(k2, storage.Vizualization.KRange[1]+ (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK);
                ActOnly = storage.MF.brush.ChangeType.Checked;
                prop = storage.MF.brush.IsCurrent.Checked ? storage.Props.Static.Prop.IndexOf(storage.Vizualization.CurrentProperty) : -1;
                if (storage.Vizualization.CurrentProperty.Name.Substring(0, 3).Equals("NEW"))
                {
                    type = "l";
                    prop = Convert.ToInt32(storage.Vizualization.CurrentProperty.Name.Substring(3));
                }
            }

            public void Dispose()
            {
                chk.Clear();
                IJ.Clear();
                k1 = 1000;
                k2 = 0;
                Checked = false;
                type = "o";
            }

            public void SaveCells()
            {
                if (IsEmpty)
                    return;
                start = 1;
                string fn = storage.MF.DataFile.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(storage.MF.DataFile.Name) + ".era";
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
                        if (prop == -1)
                            for (int i = 0; i < ijk.added.Length; i++)
                                write += ' ' + storage.Props.Static.Prop[i].Name + ' ' + ijk.mult[i].ToString() + ' ' + ijk.added[i].ToString();
                        else
                            write += ' ' + storage.Vizualization.CurrentProperty.Name + ' ' + ijk.mult[0].ToString() + ' ' + ijk.added[0].ToString();
                        sw.WriteLine(write);
                    }
                sw.WriteLine(' ');
                sw.Dispose();
            }

            public void SaveErase()
            {
                if (IsEmpty)
                    return;
                //k1 = storage.Vizualization.KRange[0];
                //k2 = storage.Vizualization.KRange[1];
                //prop = storage.MF.brush.IsCurrent.Checked ? storage.Props.Static.Prop.IndexOf(storage.Vizualization.CurrentProperty) : -1;
                //ActOnly = storage.MF.brush.ChangeType.Checked;
                string pr = (prop == -1) ? "ALL" : storage.Vizualization.CurrentProperty.Name;
                string str = "Erase " + pr + "; K-Range: " + (k1 + 1).ToString() + '/' + (k2 + 1).ToString();
                System.Windows.Forms.TreeNode tn = new System.Windows.Forms.TreeNode(str);
                tn.Tag = "ER " + pr + ' ' + (ActOnly ? "1" : "0") + ' ' + k1.ToString() + ' ' + k2.ToString() + ' ' + start.ToString() + ' ' + type;
                tn.Checked = true;
                tn.ImageIndex = 5;
                tn.SelectedImageIndex = 5;
                if (!storage.MF.TV_boxes.Nodes.Contains(tn))
                    storage.MF.TV_boxes.AddNode(tn);
            }

            public string GetName()
            {
                string pr = (prop == -1) ? "ALL" : (type.Equals("o") ? storage.Props.Static.Prop[prop].Name : storage.Props.Created.Prop[prop].Name);
                return "Erase " + pr + "; K-Range: " + (k1 + 1).ToString() + '/' + (k2 + 1).ToString();
            }

            public string GetTag()
            {
                string pr = (prop == -1) ? "ALL" : (type.Equals("o") ? storage.Props.Static.Prop[prop].Name : storage.Props.Created.Prop[prop].Name);
                return "ER " + pr + ' ' + (ActOnly ? "1" : "0") + ' ' + k1.ToString() + ' ' + k2.ToString() + ' ' + start.ToString() + ' ' + type;
            }
        }
    }
}
