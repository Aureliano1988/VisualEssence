using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class CNoise
        {
            CStorage storage;
            public CStorage.CInitialProperty grid;

            public CNoise(CStorage Storage)
            {
                storage = Storage;
                grid = storage.Vizualization.CurrentProperty;
            }

            public void Process()
            {
                bool prevEd = storage.Edited;
                storage.Edited = true;
                //for (int k = 0; k < storage.GridInfo.NK; k++)
                Parallel.For(0, storage.GridInfo.NK + (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK, k =>
                {
                    for (int i = 0; i < storage.GridInfo.NI; i++)
                        for (int j = 0; j < storage.GridInfo.NJ; j++)
                        {
                            float prevVal = grid.Value(i, j, k);
                            if (prevVal>0)
                                prevVal = grid.Value(i, j, k);
                            float minVal = float.MaxValue;
                            float maxVal = 0;
                            for (int i0 = i - 1; i0 <= i + 1; i0++)
                                for (int j0 = j - 1; j0 <= j + 1; j0++)
                                {
                                    if (i0 >= 0 && i0 < storage.GridInfo.NI && j0 >= 0 && j0 < storage.GridInfo.NJ)
                                        if (storage.GridInfo.actnum[i0, j0, k] != 0)
                                        {
                                            if (i0 != i || j0 != j)
                                            {
                                                minVal = Math.Min(minVal, grid.Value(i0,j0,k));
                                                maxVal = Math.Max(maxVal, grid.Value(i0, j0, k));
                                            }
                                        }
                                }
                            if (maxVal > minVal)
                                if (prevVal > maxVal || prevVal < minVal)
                                {
                                    float sumW = 0;
                                    float d = 0;
                                    for (int i0 = i - 1; i0 <= i + 1; i0++)
                                        for (int j0 = j - 1; j0 <= j + 1; j0++)
                                        {
                                            if (i0 >= 0 && i0 < storage.GridInfo.NI && j0 >= 0 && j0 < storage.GridInfo.NJ)
                                                if (storage.GridInfo.actnum[i0, j0, k] != 0)
                                                {
                                                    float R = Math.Abs(i0 - i) + Math.Abs(j0 - j);
                                                    if (R > 0)
                                                    {
                                                        R = 1 / R;
                                                        d += R * grid.Value(i0, j0, k);
                                                        sumW += R;
                                                    }
                                                }
                                        }
                                    if (sumW > 0)
                                    {
                                        d /= sumW;
                                        grid.Mult[i, j, k] = 0;
                                        grid.Add[i, j, k] = d;
                                    }
                                }
                        }
                });
                storage.Edited = prevEd;
            }

            public void Read(string str)
            {
                string[] split = str.Split(' ');
                grid = storage.Props.Static.PropN[split[1]];
            }

            public void Save()
            {
                string name = "Noise " + grid.Name;
                System.Windows.Forms.TreeNode tn = new System.Windows.Forms.TreeNode(name);
                tn.Tag = "NO " + grid.Name;
                tn.Checked = true;
                tn.ImageIndex = 8;
                if (!storage.MF.TV_boxes.Nodes.Contains(tn))
                    storage.MF.TV_boxes.AddNode(tn);
            }

            public string GetName()
            {
                return "Noise " + grid.Name;
            }

            public string GetTag()
            {
                return "NO " + grid.Name;
            }
        }
    }
}
