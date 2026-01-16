using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Essence_graphics.Windows
{
    public partial class Interpolate : Form
    {
        CStorage Storage;
        //bool IsControl = false;

        public Interpolate(CStorage storage)
        {
            Storage = storage;
            InitializeComponent();
        }

        public void FillNewTable()
        {
            this.Tag = "NEW";
            foreach (CStorage.CInitialProperty prop in Storage.Props.Static.Prop)
                //if (!Storage.Instruments.Interpolate.Interpolates.Contains<string>(prop.Name))
                Property.Items.Add(prop.Name);
            Property.SelectedIndex = 0;
            if (Storage.Wells != null)
                foreach (CStorage.CWell well in Storage.Wells)
                {
                    dataGridView1.Rows.Add(new DataGridViewRow());
                    dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[0].Value = well.Name;
                    dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[1].Value = well.Connections[0].I + 1;
                    dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[2].Value = well.Connections[0].J + 1;
                    dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[3].Value = 1 + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK;
                    dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[4].Value = Storage.GridInfo.NK + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK;
                    dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[5].Value = 1;
                }
        }

        private int Index;
        public void ReFill(int index)
        {
            Index = index;
            this.Tag = "EDIT";
            Property.Items.Add(Storage.Instruments.Interpolate.Interpolates[Index].Property.Name);
            Property.Enabled = false;
            Property.SelectedIndex = 0;
            Power.Text = Storage.Instruments.Interpolate.Interpolates[Index].pow.ToString();
            Distance.Text = Storage.Instruments.Interpolate.Interpolates[Index].distance.ToString();

            foreach (CInstruments.CInterpolate.CInt.CString str in Storage.Instruments.Interpolate.Interpolates[Index].Strings)
            {
                dataGridView1.Rows.Add(new DataGridViewRow());
                dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[0].Value = str.comment;
                dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[1].Value = str.i + 1;
                dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[2].Value = str.j + 1;
                dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[3].Value = str.k1 + 1;
                dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[4].Value = str.k2 + 1;
                dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[5].Value = str.mult;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i, j, k1, k2; float mult;
            CInstruments.CInterpolate.CInt Interp = new CInstruments.CInterpolate.CInt(Storage.Props.Static.PropN[Property.Text], Storage);

            float tmp;
            if (!float.TryParse(Power.Text, out tmp)) { MessageBox.Show("Can't resolve the power."); return; }
            Interp.pow = tmp;
            if (!float.TryParse(Distance.Text, out tmp)) { MessageBox.Show("Can't resolve the distance."); return; }
            Interp.distance = tmp;

            foreach (DataGridViewRow row in dataGridView1.Rows)
                if (row.Index < dataGridView1.Rows.Count - 1)
                    if (!int.TryParse(row.Cells[1].Value.ToString(), out i) || !int.TryParse(row.Cells[2].Value.ToString(), out j) || !int.TryParse(row.Cells[3].Value.ToString(), out k1) || !int.TryParse(row.Cells[4].Value.ToString(), out k2) || !float.TryParse(row.Cells[5].Value.ToString(), out mult))
                    {
                        MessageBox.Show("Can't resolve string " + row.Index + ": \r\n" + row.Cells[0] + " " + row.Cells[1] + " " + row.Cells[2] + " " + row.Cells[3] + " " + row.Cells[4] + " " + row.Cells[5]);
                        return;
                    }
                    else
                    {
                        i--; j--; k1--; k2--;
                        if (k1 > k2) { k1 = k1 + k2; k2 = k1 - k2; k1 = k1 - k2; }
                        if (i < 0 || i >= Storage.GridInfo.NI || j < 0 || j >= Storage.GridInfo.NJ || k1 < 0 || k1 >= Storage.GridInfo.NK || k2 < 0 || k2 >= Storage.GridInfo.NK)
                        {
                            MessageBox.Show("Error in indexes at string " + row.Index + ": \r\n" + row.Cells[0] + " " + row.Cells[1] + " " + row.Cells[2] + " " + row.Cells[3] + " " + row.Cells[4] + " " + row.Cells[5]);
                            return;
                        }

                        Interp.Strings.Add(new CInstruments.CInterpolate.CInt.CString(row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : " ", i, j, k1, k2, mult));
                    }

            if ((string)Tag == "NEW")
            {
                Storage.Instruments.Interpolate.Interpolates.Add(Interp);
            }
            else
            {
                Interp.AsociatedNode = Storage.Instruments.Interpolate.Interpolates[Index].AsociatedNode;
                Storage.Instruments.Interpolate.Interpolates[Index] = Interp;
            }

            Storage.Instruments.Interpolate.Process(Index);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.V | Keys.Control:
                    int columns = 0, rows = 0;
                    string[,] table = Storage.GetTableFromClipboard(out columns,out rows);
                    if (MessageBox.Show("Insert " + columns.ToString() + " columns and " + rows.ToString() + " rows in table?") == DialogResult.OK)
                    {
                        int startCol = dataGridView1.SelectedCells[0].ColumnIndex;
                        int startRow = dataGridView1.SelectedCells[0].RowIndex;
                        for (int i = 0; i < rows; i++)
                            for (int j = 0; j < columns; j++)
                            {
                                if (j + startRow >= dataGridView1.RowCount)
                                {
                                    dataGridView1.Rows.Add();
                                }
                                if (i + startCol >= dataGridView1.ColumnCount)
                                    continue;
                                dataGridView1[i + startCol, j + startRow].Value = table[j, i];
                            }
                    }
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
