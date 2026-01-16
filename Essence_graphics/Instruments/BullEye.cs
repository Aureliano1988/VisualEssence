using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        /// <summary>
        /// Объект для работы с BullEye
        /// </summary>
        public class CBulleye
        {
            CStorage Storage;
            public CBulleye(object sender)
            {
                Storage = (CStorage)sender;
                prop = Storage.Vizualization.CurrentProperty;
            }

            #region Параметры
            /// <summary>
            /// Хранит предыдущее положение мыши
            /// </summary>
            public Point prevLoc = new Point();
            /// <summary>
            /// Хранит текущее положение мыши
            /// </summary>
            public Point curLoc = new Point();
            public float a = 1;
            public float c = 0;
            public CStorage.CInitialProperty prop;
            public int i0 = 0;
            public int j0 = 0;
            public int k1 = 0;
            public int k2 = 0;
            public float r1 = 0;
            public float r2 = 0;
            public float angle = 0;
            public int mode = 1;
            public int _state = 0;
            /// <summary>
            /// Хранит текущее состояние создания
            /// </summary>
            public int state
            {
                get { return _state; }
                set { /*if (value > 2) _state = 0; else*/ _state = value; }
            }
            #endregion

            /// <summary>
            /// Скидывает установленные параметры на умолчания
            /// </summary>
            public void New()
            {
                prevLoc = new Point();
                a = 1;
                c = 0;
                prop = Storage.Vizualization.CurrentProperty;
                i0 = 0;
                j0 = 0;
                k1 = Storage.Vizualization.KRange[0]+(Storage.Vizualization.Nmult-1)*Storage.GridInfo.NK;
                k2 = Storage.Vizualization.KRange[1] + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK;
                r1 = 0;
                r2 = 0;
                angle = 0;
                mode = 1;
                state = 0;
            }

            /// <summary>
            /// Выполняет отрисовку BullEye на окне карты
            /// </summary>
            public void Draw()
            {
                if (state > 0)
                {
                    double xc, yc, dx1, dx2, dy1, dy2;
                    dx1 = this.r1 * Math.Cos(this.angle / 180 * Math.PI);
                    dx2 = this.r2 * Math.Cos((this.angle + 90) / 180 * Math.PI);
                    dy1 = this.r1 * Math.Sin(this.angle / 180 * Math.PI);
                    dy2 = this.r2 * Math.Sin((this.angle + 90) / 180 * Math.PI);
                    xc = Storage.Cell.CenterX(i0, j0);
                    yc = Storage.Cell.CenterY(i0, j0);

                    GL.Color4(0.0f, 0.0f, 1.0f, 0.35f);

                    GL.Begin(PrimitiveType.Triangles);
                    GL.Vertex2(xc + dx1 + dx2, yc + dy1 + dy2);
                    GL.Vertex2(xc - dx1 + dx2, yc - dy1 + dy2);
                    GL.Vertex2(xc + dx1 - dx2, yc + dy1 - dy2);
                    GL.Vertex2(xc - dx1 + dx2, yc - dy1 + dy2);
                    GL.Vertex2(xc + dx1 - dx2, yc + dy1 - dy2);
                    GL.Vertex2(xc - dx1 - dx2, yc - dy1 - dy2);
                    GL.End();

                    GL.LineWidth(3f);
                    GL.Color4(1.0f, 0.0f, 0.0f, 0.6f);
                    GL.Begin(PrimitiveType.LineStrip);
                    GL.Vertex2(xc + dx1 + dx2, yc + dy1 + dy2);
                    GL.Vertex2(xc - dx1 + dx2, yc - dy1 + dy2);
                    GL.Vertex2(xc - dx1 - dx2, yc - dy1 - dy2);
                    GL.Vertex2(xc + dx1 - dx2, yc + dy1 - dy2);
                    GL.Vertex2(xc + dx1 + dx2, yc + dy1 + dy2);
                    GL.End();

                    //GL.Disable(EnableCap.Blend);

                    GL.PointSize(15f);
                    GL.Color3(Color.Maroon);

                    GL.Begin(PrimitiveType.Points);
                    GL.Vertex2(xc, yc);
                    GL.End();

                    if (state > 2)
                    {
                        // TODO paint points for editing be-zone
                    }
                }
            }

            /// <summary>
            /// Обновляет поле таблицы в соответствии с параметрами BullEye
            /// </summary>
            /// <param name="dgv"></param>
            public void UpdateTable(DataGridView dgv)
            {
                if ((string)dgv.Tag != "BE")
                {
                    dgv.Rows.Clear();
                    dgv.Tag = "BE";
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[0].Cells[0].Value = "Multiplier";
                    dgv.Rows[0].Cells[1].Value = a;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[1].Cells[0].Value = "Addendum";
                    dgv.Rows[1].Cells[1].Value = c;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[2].Cells[0].Value = "Center cell I";
                    dgv.Rows[2].Cells[1].Value = i0 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[3].Cells[0].Value = "Center cell J";
                    dgv.Rows[3].Cells[1].Value = j0 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[4].Cells[0].Value = "Top K";
                    dgv.Rows[4].Cells[1].Value = k1 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[5].Cells[0].Value = "Bottom K";
                    dgv.Rows[5].Cells[1].Value = k2 + 1;
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[6].Cells[0].Value = "Rotation Angle";
                    dgv.Rows[6].Cells[1].Value = Math.Round(angle, 1);
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[7].Cells[0].Value = "Radius Main";
                    dgv.Rows[7].Cells[1].Value = Math.Round(r1, 1);
                    dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[8].Cells[0].Value = "Radius Additional";
                    dgv.Rows[8].Cells[1].Value = Math.Round(r2, 1);
                    DataGridViewRow row = new DataGridViewRow();
                    DataGridViewComboBoxCell cell_CB = new DataGridViewComboBoxCell();
                    row.CreateCells(dgv);
                    row.Cells[0].Value = "Adding Mode";
                    cell_CB.Items.AddRange(new string[] { "Set", "Merge", "Min", "Max" });
                    //cell_CB.Selected = 1;
                    row.Cells[1] = cell_CB;
                    row.Cells[1].Value = (row.Cells[1] as DataGridViewComboBoxCell).Items[1];
                    dgv.Rows.Add(row);
                    /*dgv.Rows.Add(new DataGridViewRow());
                    dgv.Rows[9].Cells[0].Value = "Adding Mode";
                    dgv.Rows[9].Cells[1].Value = Storage.Bulleye.mode;*/
                }
                else
                {
                    dgv.Rows[0].Cells[1].Value = a;
                    dgv.Rows[1].Cells[1].Value = c;
                    dgv.Rows[2].Cells[1].Value = i0 + 1;
                    dgv.Rows[3].Cells[1].Value = j0 + 1;
                    dgv.Rows[4].Cells[1].Value = k1 + 1;
                    dgv.Rows[5].Cells[1].Value = k2 + 1;
                    dgv.Rows[6].Cells[1].Value = angle;
                    dgv.Rows[7].Cells[1].Value = Math.Round(r1, 1);
                    dgv.Rows[8].Cells[1].Value = Math.Round(r2, 1);
                    (dgv.Rows[9].Cells[1] as DataGridViewComboBoxCell).Value = (dgv.Rows[9].Cells[1] as DataGridViewComboBoxCell).Items[mode];
                }
            }

            /// <summary>
            /// Возвращает строку с полным описанием BE
            /// </summary>
            /// <returns></returns>
            public string GetTag()
            {
                StringBuilder str = new StringBuilder();
                str.Clear();
                str.Append("BE ");
                str.Append(a + " ");
                str.Append(c + " ");
                str.Append(prop.Name + " ");
                str.Append(i0 + " " + j0 + " ");
                str.Append(k1 + " " + k2 + " ");
                str.Append(r1 + " " + r2 + " ");
                str.Append(angle + " ");
                str.Append(mode + " ");

                return str.ToString();
            }

            /// <summary>
            /// Возвращает строку с удобочитаемым описанием BE
            /// </summary>
            /// <returns></returns>
            public string GetName()
            {
                StringBuilder str = new StringBuilder();
                str.Clear();
                str.Append("BullEye ");
                str.Append(prop.Name);
                str.Append("*" + a);
                str.Append("+" + c + " Center:");
                str.Append((i0 + 1) + "/" + (j0 + 1) + "; ");
                str.Append(" K:" + (k1 + 1) + "/" + (k2 + 1) + "; ");
                str.Append(" range:" + Math.Round(r1) + "/" + Math.Round(r2) + "; ");
                str.Append("angle:" + Math.Round(angle) + "; ");
                str.Append("mode:" + mode);

                return str.ToString();
            }

            /// <summary>
            /// Воспроизводит объект из строки с описанием BE
            /// </summary>
            /// <param name="str"></param>
            public void Read(string str)
            {
                string[] split = str.Split(' ');
                a = Convert.ToSingle(split[1]);
                c = Convert.ToSingle(split[2]);
                prop = Storage.Props.Static.PropN[split[3].ToUpper()];
                i0 = Convert.ToInt32(split[4]);
                j0 = Convert.ToInt32(split[5]);
                k1 = Convert.ToInt32(split[6]);
                k2 = Convert.ToInt32(split[7]);
                r1 = Convert.ToSingle(split[8]);
                r2 = Convert.ToSingle(split[9]);
                angle = Convert.ToSingle(split[10]);
                mode = Convert.ToInt32(split[11]);
            }

            /// <summary>
            /// Выполняет модификацию солгасно заданных в объекте параметров
            /// </summary>
            public void Process()
            {
                double r1p = r1 / 0.987283876f; // r1/1.5
                double r2p = r2 / 0.987283876f;
                double dd = r1p > r2p ? r1p : r2p;
                double angleSin = Math.Sin((180 - angle) / 180 * Math.PI);
                double angleCos = Math.Cos((180 - angle) / 180 * Math.PI);
                double cX = Storage.Cell.CenterX(i0, j0);
                double cY = Storage.Cell.CenterY(i0, j0);
                double distM;

                if (a != 1.0d && a != 0.0d)
                    distM = dd * Math.Exp(1.0d / 3.0d) * Math.Log(Math.Abs(Math.Log(Math.Abs((a - 1.0f) / a * 0.01f))));
                else
                    distM = dd;

                int ii = Convert.ToInt32(Math.Round(distM / Storage.GridInfo.CellSizeI)) + 10;// +10
                int jj = Convert.ToInt32(Math.Round(distM / Storage.GridInfo.CellSizeJ)) + 10;// +10

                if (a != 1 || c != 0)
                    //for (i = i0 - ii; i <= i0 + ii; i++)
                    Parallel.For(i0 - ii, i0 + ii + 1, i =>
                        {
                            int j, k;
                            double X, Y;
                            double d;

                            for (j = j0 - jj; j <= j0 + jj; j++)
                                if (i >= 0 && i < Storage.GridInfo.NI && j >= 0 && j < Storage.GridInfo.NJ)
                                {
                                    X = (Storage.Cell.CenterX(i, j) - cX) * angleCos - (Storage.Cell.CenterY(i, j) - cY) * angleSin;
                                    Y = (Storage.Cell.CenterX(i, j) - cX) * angleSin + (Storage.Cell.CenterY(i, j) - cY) * angleCos;

                                    #region Mult
                                    if (a == 0)
                                    {
                                        for (k = k1; k <= k2; k++)
                                            prop.Mult[i, j, k] = 0;
                                    }
                                    else
                                        if (a != 1)
                                        {
                                            d = (a - 1) * Math.Exp(-Math.Pow(Math.Abs(X / r1p), 3) - Math.Pow(Math.Abs(Y / r2p), 3)) + 1;

                                            if (Math.Abs(d - 1) >= 0.05d * Math.Abs(a - 1))
                                                for (k = k1; k <= k2; k++)
                                                    switch (mode)
                                                    {
                                                        case 0: // equals
                                                            prop.Mult[i, j, k] = Convert.ToSingle(d);
                                                            break;
                                                        case 1: // merge
                                                            prop.Mult[i, j, k] = prop.Mult[i, j, k] * Convert.ToSingle(d);
                                                            break;
                                                        case 3: // max
                                                            prop.Mult[i, j, k] = prop.Mult[i, j, k] > Convert.ToSingle(d) ? prop.Mult[i, j, k] : Convert.ToSingle(d);
                                                            break;
                                                        case 2: // min
                                                            prop.Mult[i, j, k] = prop.Mult[i, j, k] < Convert.ToSingle(d) ? prop.Mult[i, j, k] : Convert.ToSingle(d);
                                                            break;
                                                    }
                                        }
                                    #endregion

                                    #region Add
                                    if ((Math.Abs(Math.Pow(X / r1, 3)) + Math.Abs(Math.Pow(Y / r2, 3))) <= 1)// add 0.987283876
                                        for (k = k1; k <= k2; k++)
                                            switch (mode)
                                            {
                                                case 0:
                                                    prop.Add[i, j, k] = Convert.ToSingle(c);
                                                    break;
                                                case 1:
                                                    prop.Add[i, j, k] = prop.Add[i, j, k] + Convert.ToSingle(c);
                                                    break;
                                                case 3:
                                                    prop.Add[i, j, k] = prop.Add[i, j, k] > Convert.ToSingle(c) ? prop.Add[i, j, k] : Convert.ToSingle(c);
                                                    break;
                                                case 2:
                                                    prop.Add[i, j, k] = prop.Add[i, j, k] < Convert.ToSingle(c) ? prop.Add[i, j, k] : Convert.ToSingle(c);
                                                    break;
                                            }
                                    #endregion

                                }
                        });
                #region old
                /*for (k = k1; k <= k2; k++)
                    for (i = i0 - ii; i <= i0 + ii; i++)
                        for (j = j0 - jj; j <= j0 + jj; j++)
                            if (i >= 0 && i < NI && j >= 0 && j < NJ && k >= 0 && k < NK)
                            {
                                X = (Cell.CenterX(i, j) - cX) * angleCos - (Cell.CenterY(i, j) - cY) * angleSin;
                                Y = (Cell.CenterX(i, j) - cX) * angleSin + (Cell.CenterY(i, j) - cY) * angleCos;

                                #region Mult
                                if (a==0)
                                    Props.Static[CurrentProperty].Mult[i, j, k] = 0;
                                else
                                if (a != 1) 
                                {
                                    d = (a - 1) * Math.Exp(-Math.Pow(Math.Abs(X / r1p), 3) - Math.Pow(Math.Abs(Y / r2p), 3)) + 1;
                                    
                                    if (Math.Abs(d - 1) >= 0.05d * Math.Abs(a - 1))
                                        switch (mode)
                                        {
                                            case 0: // equals
                                                Props.Static[CurrentProperty].Mult[i, j, k] = Convert.ToSingle(d);
                                                break;
                                            case 1: // merge
                                                Props.Static[CurrentProperty].Mult[i, j, k] = Props.Static[CurrentProperty].Mult[i, j, k] * Convert.ToSingle(d);
                                                break;
                                            case 2: // max
                                                Props.Static[CurrentProperty].Mult[i, j, k] = Props.Static[CurrentProperty].Mult[i, j, k] > Convert.ToSingle(d) ? Props.Static[CurrentProperty].Mult[i, j, k] : Convert.ToSingle(d);
                                                break;
                                            case 3: // min
                                                Props.Static[CurrentProperty].Mult[i, j, k] = Props.Static[CurrentProperty].Mult[i, j, k] < Convert.ToSingle(d) ? Props.Static[CurrentProperty].Mult[i, j, k] : Convert.ToSingle(d);
                                                break;
                                        }
                                }
                                #endregion

                                #region Add
                                if ((Math.Abs(Math.Pow(X / r1p, 3)) + Math.Abs(Math.Pow(Y / r2p, 3))) <= 0.987283876)// add
                                    switch (mode)
                                    {
                                        case 0:
                                            Props.Static[CurrentProperty].Add[i, j, k] = Convert.ToSingle(c);
                                            break;
                                        case 1:
                                            Props.Static[CurrentProperty].Add[i, j, k] = Props.Static[CurrentProperty].Add[i, j, k] + Convert.ToSingle(c);
                                            break;
                                        case 2:
                                            Props.Static[CurrentProperty].Add[i, j, k] = Props.Static[CurrentProperty].Add[i, j, k] > Convert.ToSingle(c) ? Props.Static[CurrentProperty].Add[i, j, k] : Convert.ToSingle(c);
                                            break;
                                        case 3:
                                            Props.Static[CurrentProperty].Add[i, j, k] = Props.Static[CurrentProperty].Add[i, j, k] < Convert.ToSingle(c) ? Props.Static[CurrentProperty].Add[i, j, k] : Convert.ToSingle(c);
                                            break;
                                    }
                                #endregion
                            }
                 */
                #endregion
                //RecalculateValues();
            }
        }
    }
}
