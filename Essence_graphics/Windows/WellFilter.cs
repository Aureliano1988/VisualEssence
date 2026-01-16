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
    public partial class WellFilter : Form
    {
        public WellFilter(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;
        }

        CStorage storage;

        public class WellList
        {
            public string name;
            public int group;
            public int type;
            public bool selected { get; set; }
            public WellList(string n, int g, int t)
            {
                name = n;
                group = g;
                type = t;
                selected = false;
            }
        }

        List<WellList> wells;

        private int IndexOfWell(string well)
        {
            for (int i = 0; i < wells.Count; i++)
            {
                if (wells[i].name == well)
                    return i;
            }
            return -1;
        }
        private void WellFilter_Load(object sender, EventArgs e)
        {
            wells = new List<WellList>();
            FilterTree.BeginUpdate();
            FilterTree.Nodes.Clear();
            FilterTree.Nodes.Add(new TreeNode("Templates"));
            TreeNodeCollection tn = FilterTree.Nodes[0].Nodes;
            tn.Add("Groups");
            tn[0].Nodes.Add(new TreeNode("FIELD"));

            List<string> groupNames = new List<string>();

            if (storage.groups[0].name == "")
            {
                foreach (CStorage.CVector.CompressedItem item in storage.Vectors.CompressedList)
                {
                    if (item.Type == CStorage.CVector.EclipseNamesOptions.Group && item.Name != "FIELD")
                        groupNames.Add(item.Name);
                }
            }
            for (int i = 0; i < storage.groups.Count - 1; i++)
            {
                if (storage.groups[i].name == "FIELD") continue;
                string name = "";
                if (storage.groups[i].name == "")
                {
                    if (groupNames.Count <= i) continue;
                    name = groupNames[i];
                }
                else
                    name = storage.groups[i].name;
                TreeNode newNode = new TreeNode(name);
                newNode.Text = name;
                switch (storage.groups[i].level)
                {
                    case 0:
                        tn[0].Nodes.Add(newNode);
                        break;
                    default:
                        if (tn[0].Nodes.Count > 0)
                            tn[0].Nodes[0].Nodes.Add(newNode);
                        else
                            tn[0].Nodes.Add(newNode);
                        break;
                }
            }
            tn.Add("Well Type");
            tn[1].Nodes.Add("PROD");
            tn[1].Nodes.Add("INJ");

            FilterTree.ExpandAll();

            FilterTree.SelectedNode = tn[0].Nodes[tn[0].Nodes.Count - 1];

            FilterTree.EndUpdate();

            WellTree.BeginUpdate();
            WellTree.Nodes.Add(new TreeNode("Selected Wells"));
            foreach (CStorage.CWell well in storage.Wells)
            {
                TreeNode newNode = new TreeNode(well.Name);
                newNode.Text = well.Name;
                WellTree.Nodes[0].Nodes.Add(newNode);
                wells.Add(new WellList(well.Name, well.group, well.Type));
            }

            WellTree.ExpandAll();

            WellTree.EndUpdate();
        }

        private void CnclBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FilterTree_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void OKBtn_Click(object sender, EventArgs e)
        {
            Apply_Click(sender, e);
            Close();
        }

        private void WellTree_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void FilterTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            WellTree.SelectedNodes.Clear();
            WellTree.BeginUpdate();
            switch (e.Node.Level)
            {
                case 0:
                    foreach (TreeNode nd in WellTree.Nodes[0].Nodes)
                        WellTree.SelectedNodes.Add(nd);
                    break;
                case 1:
                    foreach (TreeNode nd in WellTree.Nodes[0].Nodes)
                        WellTree.SelectedNodes.Add(nd);
                    break;
                case 2:
                    if (e.Node.Parent.Text == "Well Type")
                    {
                        int type = (e.Node.Text == "PROD") ? 1 : 2;
                        for (int i = 0; i < wells.Count; i++)
                        {
                            if (wells[i].type <= type)
                                WellTree.SelectedNodes.Add(WellTree.Nodes[0].Nodes[i]);
                        }
                    }
                    else
                    {
                        if (e.Node.Text == "FIELD")
                            foreach (TreeNode nd in WellTree.Nodes[0].Nodes)
                                WellTree.SelectedNodes.Add(nd);
                    }
                    break;
                default:
                    int gr = (e.Node.Text != "") ? e.Node.Index : storage.IndexOfGroup(e.Node.Text);
                    switch (storage.groups[gr].type)
                    {
                        case 0:
                            foreach (int num in storage.groups[gr].child)
                                WellTree.SelectedNodes.Add(WellTree.Nodes[0].Nodes[num - 1]);
                            break;
                        default:

                            break;
                    }
                    break;
            }
            WellTree.EndUpdate();
            WellTree.Invalidate();
        }

        public void Apply_Click(object sender, EventArgs e)
        {
            foreach (WellList well in wells)
                well.selected = false;
            foreach (TreeNode node in WellTree.SelectedNodes)
                wells[IndexOfWell(node.Text)].selected = true;

            for (int i = 0; i < storage.Wells.Count; i++)
                storage.Wells[i].InFilter = wells[i].selected;

            Parallel.For(0, storage.MF.comboBox1.Items.Count, i =>
            {
                for (int j = 0; j < storage.WellsByStep[i].Wells.Count; j++)
                    foreach (WellList well in wells)
                    {
                        if (storage.WellsByStep[i].Wells[j].Name == well.name)
                            storage.WellsByStep[i].Wells[j].InFilter = well.selected;
                    }

            });
            storage.MF.glc_map.Invalidate();
            storage.MF.glc_intersectionI.Invalidate();
            storage.MF.glc_intersectionJ.Invalidate();
            storage.MF.UpdateDL_Map();
            storage.MF.UpdateDL_InterI();
            storage.MF.UpdateDL_InterJ();
            storage.MF.UpdateTextMap();
        }

        private void Inv_Click(object sender, EventArgs e)
        {
            foreach (TreeNode node in WellTree.Nodes[0].Nodes)
            {
                if (WellTree.SelectedNodes.Contains(node))
                    WellTree.SelectedNodes.Remove(node);
                else
                    WellTree.SelectedNodes.Add(node);
            }
        }

        private void Import_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "*.txt|*.txt|*.inc|*.inc|*.*|*.*";
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                WellTree.SelectedNodes.Clear();
                StreamReader sr = new StreamReader(new FileStream(OFD.FileName,FileMode.Open,FileAccess.Read));
                string name = sr.ReadLine();
                do
                {
                    name = name.Trim().ToUpper();
                    int num = -1;
                    for (int i = 0; i < WellTree.Nodes[0].Nodes.Count; i++)
                    {
                        if (WellTree.Nodes[0].Nodes[i].Text == name)
                        {
                            num = i;
                            break;
                        }
                    }
                    if (num!=-1)
                        WellTree.SelectedNodes.Add(WellTree.Nodes[0].Nodes[num]);
                    name = sr.ReadLine();
                } while (name != null);
            }
        }
    }
}
