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
    public partial class GridFilter : Form
    {
        CStorage storage;
        int w, h;
        string[] conditions = { "=", "<", "<=", ">", ">=", "<>" };

        public GridFilter(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;

            for (int i = 0; i < storage.Props.Static.Prop.Count; i++)
            {
                Grids.Items.Add(storage.Props.Static.Prop[i].Name);

            }
            Condition.Items.AddRange(conditions);

            if (storage.Filters.Count > 0)
                foreach (CFilters filter in storage.Filters)
                {
                    FilterList.Items.Add(filter.Name);
                }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (FilterList.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Enter filter name");
                return;
            }
            if (storage.IndexOfFilter(FilterList.Text) != -1)
                return;

            CFilters flt = new CFilters(storage);
            flt.filters = new List<CGridFilter>();
            for (int i = 0; i < FilterData.Rows.Count; i++)
            {
                if (FilterData.Rows[i].Cells[4].Value != null)
                    if ((bool)FilterData.Rows[i].Cells[4].Value)
                    {
                        CGridFilter gf = new CGridFilter(storage);
                        gf.Cond = (string)FilterData.Rows[i].Cells[2].Value;
                        gf.grid = storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[(string)FilterData.Rows[i].Cells[0].Value]);
                        gf.tag = (FilterData.Rows[i].Cells[1].Value != null) ? "o" : "i";
                        if ((string)FilterData.Rows[i].Cells[3].Value == "")
                        {
                            System.Windows.Forms.MessageBox.Show("Enter value");
                            return;
                        }
                        gf.value = (float)Convert.ToDouble(FilterData.Rows[i].Cells[3].Value);
                        flt.filters.Add(gf);
                    }
            }
            flt.Name = FilterList.Text;
            if (flt.filters.Count > 0)
                storage.Filters.Add(flt);
        }

        private void FilterList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int num = storage.IndexOfFilter(FilterList.Text);
            if (num == -1)
                return;

            FilterData.Rows.Add(storage.Filters[num].filters.Count);

            for (int i = 0; i < storage.Filters[num].filters.Count; i++)
            {
                FilterData.Rows[i].Cells[0].Value = storage.Props.Static.Prop[storage.Filters[num].filters[i].grid].Name;
                FilterData.Rows[i].Cells[1].Value = storage.Filters[num].filters[i].tag == "o";
                FilterData.Rows[i].Cells[2].Value = storage.Filters[num].filters[i].Cond;
                FilterData.Rows[i].Cells[3].Value = storage.Filters[num].filters[i].value;
                FilterData.Rows[i].Cells[4].Value = true;
            }
        }

        private void FilterData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int num = storage.IndexOfFilter(FilterList.Text);
            if (num == -1)
                return;
            //if (storage.Filters[num].filters.Count < FilterData.Rows.Count - 1)
            //    storage.Filters[num].filters.Add(new CGridFilter(storage));
            storage.Filters[num].filters.Clear();
            for (int i = 0; i < FilterData.Rows.Count - 1; i++)
            {
                if (FilterData[4, i].Value != null)
                    if ((bool)FilterData[4, i].Value)
                    {
                        CGridFilter gf = new CGridFilter(storage);
                        gf.grid = storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[(string)FilterData.Rows[i].Cells[0].Value]);
                        gf.tag = ((bool)FilterData.Rows[i].Cells[1].Value) ? "o" : "i";
                        gf.value = (float)Convert.ToDouble(FilterData.Rows[i].Cells[3].Value);
                        storage.Filters[num].filters.Add(gf);
                        storage.Filters[num].filters[storage.Filters[num].filters.Count - 1].Define();
                    }
            }
        }

        private void FilterData_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            FilterData_CellContentClick(sender, e);
        }

        private void OK_Click(object sender, EventArgs e)
        {
            if (FilterList.Text != "")
            {
                int num = storage.IndexOfFilter(FilterList.Text);
                if (num == -1)
                {
                    Add_Click(sender, e);
                }
                else
                {
                    //storage.Filters[num].filters.Clear();
                    //for (int i = 0; i < FilterData.Rows.Count; i++)
                    //{
                    //    if (FilterData.Rows[i].Cells[4].Value != null)
                    //        if ((bool)FilterData.Rows[i].Cells[4].Value)
                    //        {
                    //            CGridFilter gf = new CGridFilter(storage);
                    //            gf.Cond = (string)FilterData.Rows[i].Cells[2].Value;
                    //            gf.grid = storage.Props.Static.Prop.IndexOf(storage.Props.Static.PropN[(string)FilterData.Rows[i].Cells[0].Value]);
                    //            gf.tag = (FilterData.Rows[i].Cells[1].Value != null) ? "o" : "i";
                    //            if ((string)FilterData.Rows[i].Cells[3].Value == "")
                    //            {
                    //                System.Windows.Forms.MessageBox.Show("Enter value");
                    //                return;
                    //            }
                    //            gf.value = (float)Convert.ToDouble(FilterData.Rows[i].Cells[3].Value);
                    //            storage.Filters[num].filters.Add(gf);
                    //        }
                    //}
                }
            }
        }

        private void GridFilter_Load(object sender, EventArgs e)
        {
            w = Width;
            h = Height;
        }

        private void GridFilter_Resize(object sender, EventArgs e)
        {
            FilterData.Width += Width - w;
            FilterData.Height += Height - h;
            w = Width;
            h = Height;
        }
    }
}
