using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Diagnostics;
using System.IO;

namespace Essence_graphics.Windows
{
    public partial class forecast : Form
    {

        CStorage storage;
        public forecast(CStorage Storage)
        {
            InitializeComponent();
            storage = Storage;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void create_Click(object sender, EventArgs e)
        {
            MakeForecast();
            Close();
        }

        void MakeForecast()
        {
            int dateNum = storage.Vectors.IndexOfDate(startDate.Value.ToShortDateString());
            StreamWriter sw = new StreamWriter(new FileStream(storage.MF.DataFile.Dir+ "\\"+ filename.Text, FileMode.OpenOrCreate, FileAccess.Write));
            sw.WriteLine("--forecast created: " + DateTime.Now+ ", in Visual Essence, user: "+ Environment.MachineName);
            sw.WriteLine();
            sw.WriteLine("WCONPROD");
            #region write production wells
            foreach (CStorage.CWell well in storage.Wells)
            {
                if (well.IsOpened && well.Type==1)
                {
                    string control = prod.Items[prod.SelectedIndex].ToString();
                    string str = well.Name + " OPEN " + control;
                    switch (prod.SelectedIndex)
                    {
                        case 0:
                            if (sourceProd.SelectedIndex==0)
                            {
                                str += " 5* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WBHPH")];
                            }
                            else
                            {
                                str += " 5* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WBHP")];
                            }
                            str += " /";
                            break;
                        case 1:
                            if (sourceProd.SelectedIndex == 0)
                            {
                                str += " 3* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WLPRH")];
                            }
                            else
                            {
                                str += " 3* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WLPR")];
                            }
                            str += " /";
                            break;
                        case 2:
                            if (sourceProd.SelectedIndex == 0)
                            {
                                str += " " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WOPRH")];
                            }
                            else
                            {
                                str += " " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WOPR")];
                            }
                            str += " /";
                            break;
                        case 3:
                            if (sourceProd.SelectedIndex == 0)
                            {
                                str += " 1* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WWPRH")];
                            }
                            else
                            {
                                str += " 1* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WWPR")];
                            }
                            str += " /";
                            break;
                    }
                    sw.WriteLine(str);
                }
            }
            sw.WriteLine("/");
            sw.WriteLine();
            #endregion
            sw.WriteLine("WCONINJE");
            #region write injection wells
            foreach (CStorage.CWell well in storage.Wells)
            {
                if (well.IsOpened && well.Type == 3)
                {
                    string control = inj.Items[inj.SelectedIndex].ToString();
                    string str = well.Name + " WATER OPEN " + control;
                    switch (prod.SelectedIndex)
                    {
                        case 0:
                            if (sourceInj.SelectedIndex == 0)
                            {
                                str += " " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WWIRH")];
                            }
                            else
                            {
                                str += " " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WWIR")];
                            }
                            str += " /";
                            break;
                        case 1:
                            if (sourceInj.SelectedIndex == 0)
                            {
                                str += " 2* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WBHPH")];
                            }
                            else
                            {
                                str += " 2* " + storage.Vectors.PARAMS[storage.Vectors.PARAMS.Count - 1][storage.Vectors.IndexOfWord(well.Name, "WBHP")];
                            }
                            str += " /";
                            break;
                    }
                    sw.WriteLine(str);
                }
            }
            sw.WriteLine("/");
            sw.WriteLine();
            #endregion

            DateTime current = startDate.Value;
            do
            {
                sw.WriteLine("DATES");
                if (step.SelectedIndex == 0)
                    current = current.AddMonths(1);
                else
                    current = current.AddYears(1);
                sw.WriteLine(ConvertDateToEcl(current) + " /");
                sw.WriteLine("/");
                sw.WriteLine();
            } while (current < dtp.Value);
            //sw.Flush();
            sw.Close();
            sw.Dispose();
            return;
        }

        string ConvertDateToEcl(DateTime date)
        {
            string res = "";
            res = date.Day.ToString();
            switch (date.Month)
            {
                case 1:
                    res += " 'JAN' ";
                    break;
                case 2:
                    res += " 'FEB' ";
                    break;
                case 3:
                    res += " 'MAR' ";
                    break;
                case 4:
                    res += " 'APR' ";
                    break;
                case 5:
                    res += " 'MAY' ";
                    break;
                case 6:
                    res += " 'JUN' ";
                    break;
                case 7:
                    res += " 'JUL' ";
                    break;
                case 8:
                    res += " 'AUG' ";
                    break;
                case 9:
                    res += " 'SEP' ";
                    break;
                case 10:
                    res += " 'OCT' ";
                    break;
                case 11:
                    res += " 'NOV' ";
                    break;
                case 12:
                    res += " 'DEC' ";
                    break;
            }
            res += " "+date.Year.ToString();
            return res;
        }
        private void canc_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void forecast_Load(object sender, EventArgs e)
        {
            step.SelectedIndex = 0;
            prod.SelectedIndex = 0;
            sourceProd.SelectedIndex = 1;
            inj.SelectedIndex = 0;
            sourceInj.SelectedIndex = 1;
            startDate.Value = storage.Vectors.Dates[storage.Vectors.Dates.Count - 1];
            dtp.Value = startDate.Value.AddYears(5);
            incl.Checked = true;
        }
    }
}
