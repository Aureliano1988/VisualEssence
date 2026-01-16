using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class CCutOFF
        {
            CStorage storage;
            public CStorage.CInitialProperty prop;
            public float max = 0, min = 0;

            public CCutOFF(CStorage Storage)
            {
                storage = Storage;
            }

            public void Read(string tag)
            {
                string[] split = tag.Split(' ');
                prop = storage.Props.Static.PropN[split[1]];
                min = (float)Convert.ToDouble(split[2]);
                max = (float)Convert.ToDouble(split[3]);
            }

            public void Process()
            {
                bool prevEd = storage.Edited;
                storage.Edited = true;
                //for (int i = 0; i < storage.GridInfo.NI; i++)
                Parallel.For(0, storage.GridInfo.NI, i =>
                {
                    for (int j = 0; j < storage.GridInfo.NJ; j++)
                        for (int k = (storage.Vizualization.Nmult - 1) * storage.GridInfo.NK; k < storage.GridInfo.NK+(storage.Vizualization.Nmult-1)*storage.GridInfo.NK; k++)
                        {
                            if (prop.Value(i, j, k) < min)
                            {
                                prop.Mult[i, j, k] = 0;
                                prop.Add[i, j, k] = min;
                            }
                            if (prop.Value(i, j, k) > max)
                            {
                                prop.Mult[i, j, k] = 0;
                                prop.Add[i, j, k] = max;
                            }
                        }
                });
                //}
                prop.Max = max;
                prop.Min = min;
                storage.Edited = prevEd;
            }

            public void UpdateTable(DataGridView dgv)
            {
                if (!dgv.Tag.Equals("CO"))
                {
                    dgv.Rows.Clear();
                    dgv.Tag = "CO";
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[0].Cells[0].Value = "Min value";
                    dgv.Rows[0].Cells[1].Value = min;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[1].Cells[0].Value = "Max value";
                    dgv.Rows[1].Cells[1].Value = max;
                }
                else
                {
                    dgv.Rows[0].Cells[1].Value = min;
                    dgv.Rows[1].Cells[1].Value = max;
                }
            }

            public void SaveCutOFF()
            {
                string pr = prop.Name;
                string str = "Cutoff " + pr + "; min: " + min.ToString() + "; max: " + max.ToString();
                System.Windows.Forms.TreeNode tn = new System.Windows.Forms.TreeNode(str);
                tn.Tag = "CO " + pr + ' ' + min.ToString() + ' ' + max.ToString();
                tn.Checked = true;
                tn.ImageIndex = 7;
                tn.SelectedImageIndex = 7;
                if (storage.Instruments.CutIndex == -1)
                    storage.Instruments.CutIndex = storage.MF.TV_boxes.Nodes.Count;
                if (!storage.MF.TV_boxes.Nodes.Contains(tn))
                    storage.MF.TV_boxes.AddNode(tn);
            }

            public string GetName()
            {
                return "Cutoff " + prop.Name + "; min: " + min.ToString() + "; max: " + max.ToString();
            }

            public string GetTag()
            {
                return "CO " + prop.Name + ' ' + min.ToString() + ' ' + max.ToString();
            }
        }
    }
}
