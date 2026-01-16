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
using ZedGraph;
using BytesRoad;
using System.Reflection;
using System.Net;
using System.Net.Sockets;
using OpenTK.Graphics;

namespace Essence_graphics
{
    /// <summary>
    /// Объект с информацией для отрисовки карты
    /// </summary>
    public class CMap
    {
        CStorage Storage;
        Main_Form MF;
        public Type CurrentType = Type.Average;

        public CMap(CStorage storage, Main_Form mf)
        {
            Storage = storage;
            MF = mf;

            BW_UpdateMap.WorkerSupportsCancellation = true;
            BW_UpdateMap.DoWork += ResetProperty;
            BW_UpdateMap.RunWorkerCompleted += BW_UpdateMapCompleted;
        }

        private BackgroundWorker BW_UpdateMap = new BackgroundWorker();

        public enum Type { Average, Minimum, Maximum, Summ };

        /// <summary>
        /// Массив значений карты
        /// </summary>
        public float[,] Value;
        /// <summary>
        /// Массив цветов
        /// </summary>
        public Color4[,] Color;
        /// <summary>
        /// Минимальное значение карты
        /// </summary>
        public float Min = float.MaxValue;
        /// <summary>
        /// Максимальное значение карты
        /// </summary>
        public float Max = float.MinValue;

        private void ResetProperty(object sender, DoWorkEventArgs e)
        {
            MF.sw.Start();
            CalculateMap(e);
        }

        public void SetType(Type type)
        {
            CurrentType = type;
            Update();
        }

        public void ToggleLog()
        {
            Supports.GetColor.isLog = !Supports.GetColor.isLog;
            CalculateColors();
        }

        public void TogglePallete(Supports.GetColor.Palettes Pallete)
        {
            Supports.GetColor.CurrentPalette = Pallete;
            CalculateColors();
        }

        private void CalculateMap(DoWorkEventArgs e)
        {
            Value = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ];

            int top = Storage.Vizualization.KRange[0] + (Storage.Vizualization.Nmult-1)*Storage.GridInfo.NK;
            int bot = Storage.Vizualization.KRange[1] + (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK;
            float min = float.MaxValue, max = float.MinValue;
            int num = Storage.Vizualization.CurrentProperty.MapBorders.Contains(CurrentType);
            if (num >= 0)
            {
                Storage.MF.statisticsControl1.Handly = true;
                Min = Storage.Vizualization.CurrentProperty.MapBorders[num].min;
                Max = Storage.Vizualization.CurrentProperty.MapBorders[num].max;
            }
            if (Storage.MF.statisticsControl1.Handly)
            {
                min = Min;
                max = Max;
            }

            switch (CurrentType)
            {
                case Type.Average:
                    //for (int i = 0; i < Storage.GridInfo.NI; i++)
                    Parallel.For(0, Storage.GridInfo.NI, i =>
                    {
                        long counter = 0;
                        float summ = 0;

                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        {
                            Value[i, j] = float.NaN;
                            for (int k = top; k < bot + 1; k++)
                                if (Storage.GridInfo.actnum[i, j, k] != 0)
                                {
                                    if (Storage.FilterNum != -1)
                                        if (!Storage.Filters[Storage.FilterNum].Filtered[i, j, k])
                                            continue;
                                    if (Storage.Vizualization.Tag == "d")
                                    {
                                        summ = Storage.Vizualization.CurrentPropertyD.Value(i, j, k) + summ;
                                    }
                                    else
                                    {
                                        summ = Storage.Vizualization.CurrentProperty.Value(i, j, k) + summ;
                                    }
                                    counter++;
                                    /*if (Storage.Edited)
                                    {
                                        if (Storage.Vizualization.CurrentProperty.Value(i, j, k) > Storage.Vizualization.CurrentProperty.Max) Storage.Vizualization.CurrentProperty.Max = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                        if (Storage.Vizualization.CurrentProperty.Value(i, j, k) < Storage.Vizualization.CurrentProperty.Min) Storage.Vizualization.CurrentProperty.Min = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                    }*/
                                }


                            if (counter > 0)
                            {
                                Value[i, j] = summ / counter;
                                if (!Storage.MF.statisticsControl1.Handly)
                                {
                                    if (Value[i, j] < min) min = Value[i, j];
                                    if (Value[i, j] > max) max = Value[i, j];
                                }
                                else
                                {
                                    //if (Value[i, j] < min) Value[i, j] = min;
                                    //if (Value[i, j] > max) Value[i, j] = max; ;
                                }
                            }
                            else Value[i, j] = float.NaN;
                            summ = 0;
                            counter = 0;

                            if (e.Cancel) return;
                        }
                    //}
                        });
                    break;

                case Type.Maximum:
                    //for (int i = 0; i < Storage.GridInfo.NI; i++)
                    Parallel.For(0, Storage.GridInfo.NI, i =>
                        {
                            long counter = 0;
                            //float summ = 0;

                            for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            {
                                Value[i, j] = float.MinValue;
                                for (int k = top; k < bot + 1; k++)
                                    if (Storage.GridInfo.actnum[i, j, k] != 0)
                                    {
                                        if (Storage.FilterNum != -1)
                                            if (!Storage.Filters[Storage.FilterNum].Filtered[i, j, k])
                                                continue;
                                        if (Storage.Vizualization.Tag == "d")
                                        {
                                            if (Storage.Vizualization.CurrentPropertyD.Value(i, j, k) > Value[i, j])
                                            {
                                                Value[i, j] = Storage.Vizualization.CurrentPropertyD.Value(i, j, k);
                                                counter++;
                                            }
                                        }
                                        else
                                        {
                                            if (Storage.Vizualization.CurrentProperty.Value(i, j, k) > Value[i, j])
                                            {
                                                Value[i, j] = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                                counter++;
                                            }
                                        }
                                    }
                                if (counter > 0)
                                {
                                    if (!Storage.MF.statisticsControl1.Handly)
                                    {
                                        if (Value[i, j] > max) max = Value[i, j];
                                        if (Value[i, j] < min) min = Value[i, j];
                                    }
                                    else
                                    {
                                        //if (Value[i, j] > max) Value[i, j] = max;
                                        //if (Value[i, j] < min) Value[i, j] = min;
                                    }
                                    counter = 0;
                                }
                                else Value[i, j] = float.NaN;
                                if (e.Cancel) return;
                            }
                        });
                    break;

                case Type.Minimum:
                    //for (int i = 0; i < Storage.GridInfo.NI; i++)
                    Parallel.For(0, Storage.GridInfo.NI, i =>
                        {
                            long counter = 0;
                            //float summ = 0;
                            for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            {
                                Value[i, j] = float.MaxValue;
                                for (int k = top; k < bot + 1; k++)
                                    if (Storage.GridInfo.actnum[i, j, k] != 0)
                                    {
                                        if (Storage.FilterNum != -1)
                                            if (!Storage.Filters[Storage.FilterNum].Filtered[i, j, k])
                                                continue;
                                        if (Storage.Vizualization.Tag == "d")
                                        {
                                            if (Storage.Vizualization.CurrentPropertyD.Value(i, j, k) < Value[i, j])
                                            {
                                                Value[i, j] = Storage.Vizualization.CurrentPropertyD.Value(i, j, k);
                                                counter++;
                                            }
                                        }
                                        else
                                        {
                                            if (Storage.Vizualization.CurrentProperty.Value(i, j, k) < Value[i, j])
                                            {
                                                Value[i, j] = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                                counter++;
                                            }
                                        }
                                    }
                                if (counter > 0)
                                {
                                    if (!Storage.MF.statisticsControl1.Handly)
                                    {
                                        if (Value[i, j] > max) max = Value[i, j];
                                        if (Value[i, j] < min) min = Value[i, j];
                                    }
                                    else
                                    {
                                        //if (Value[i, j] > max) Value[i, j] = max;
                                        //if (Value[i, j] < min) Value[i, j] = min;
                                    }
                                    counter = 0;
                                }
                                else Value[i, j] = float.NaN;
                                if (e.Cancel) return;
                            }
                        });
                    break;

                case Type.Summ:
                    //for (int i = 0; i < Storage.GridInfo.NI; i++)
                    Parallel.For(0, Storage.GridInfo.NI, i =>
                        {
                            long counter = 0;
                            float summ = 0;
                            for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            {
                                Value[i, j] = 0;
                                for (int k = top; k < bot + 1; k++)
                                    if (Storage.GridInfo.actnum[i, j, k] != 0)
                                    {
                                        if (Storage.FilterNum != -1)
                                            if (!Storage.Filters[Storage.FilterNum].Filtered[i, j, k])
                                                continue;
                                        if (Storage.Vizualization.Tag == "d")
                                        {
                                            summ = Storage.Vizualization.CurrentPropertyD.Value(i, j, k) + summ;
                                        }
                                        else
                                        {
                                            summ = Storage.Vizualization.CurrentProperty.Value(i, j, k) + summ;
                                        }
                                        counter++;
                                        /*if (Storage.Edited)
                                        {
                                            if (Storage.Vizualization.CurrentProperty.Value(i, j, k) > Storage.Vizualization.CurrentProperty.Max) Storage.Vizualization.CurrentProperty.Max = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                            if (Storage.Vizualization.CurrentProperty.Value(i, j, k) < Storage.Vizualization.CurrentProperty.Min) Storage.Vizualization.CurrentProperty.Min = Storage.Vizualization.CurrentProperty.Value(i, j, k);
                                        }*/
                                    }
                                if (counter > 0)
                                {
                                    Value[i, j] = summ;
                                    if (!Storage.MF.statisticsControl1.Handly)
                                    {
                                        if (Value[i, j] > max) max = Value[i, j];
                                        if (Value[i, j] < min) min = Value[i, j];
                                    }
                                    else
                                    {
                                        //if (Value[i, j] > max) Value[i, j] = max;
                                        //if (Value[i, j] < min) Value[i, j] = min;

                                    }
                                    counter = 0;
                                    summ = 0;
                                }
                                else Value[i, j] = float.NaN;
                                if (e.Cancel) return;
                            }
                        });
                    break;
            }

            if (Storage.Edited)
            {
                Storage.Vizualization.CurrentProperty.Max = float.MinValue;
                Storage.Vizualization.CurrentProperty.Min = float.MaxValue;
                Parallel.For(0, Storage.GridInfo.NI, i =>
                    {
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int k = (Storage.Vizualization.Nmult-1)*Storage.GridInfo.NK; k < Storage.GridInfo.NK*Storage.Vizualization.Nmult; k++)
                            {
                                if (Storage.Vizualization.CurrentProperty.Value((int)i, j, k) > Storage.Vizualization.CurrentProperty.Max) Storage.Vizualization.CurrentProperty.Max = Storage.Vizualization.CurrentProperty.Value((int)i, j, k);
                                if (Storage.Vizualization.CurrentProperty.Value((int)i, j, k) < Storage.Vizualization.CurrentProperty.Min) Storage.Vizualization.CurrentProperty.Min = Storage.Vizualization.CurrentProperty.Value((int)i, j, k);
                            }
                    });
            }

            if (Storage.Vizualization.CurrentProperty.Max == Storage.Vizualization.CurrentProperty.Min)
            {
                Storage.Vizualization.CurrentProperty.Max = Storage.Vizualization.CurrentProperty.Max * 1.01f;
                Storage.Vizualization.CurrentProperty.Min = Storage.Vizualization.CurrentProperty.Min - 1e-6f;
            }
            if (max != min)
            {
                Max = max;
                Min = min;
            }
            else
            {
                Max = max * 1.01f;
                Min = min - 1e-6f;
            }

            CalculateColors();
        }

        private void CalculateColors()
        {
            Color = new Color4[Storage.GridInfo.NI, Storage.GridInfo.NJ];

            Supports.GetColor.min = Min;
            Supports.GetColor.max = Max;

            //for (int i = 0; i < Storage.GridInfo.NI; i++)
            Parallel.For(0, Storage.GridInfo.NI, i =>
              {
                  for (int j = 0; j < Storage.GridInfo.NJ; j++)
                      if (!float.IsNaN(Value[i, j]))
                          Color[i, j] = Supports.GetColor.Color(Value[i, j]);
              });
        }

        public void Update()
        {
            if (BW_UpdateMap.IsBusy)
                BW_UpdateMap.CancelAsync();
            else
                BW_UpdateMap.RunWorkerAsync();
        }

        public void makeCurrent()
        {
            Supports.GetColor.min = Min;
            Supports.GetColor.max = Max;
        }

        private void BW_UpdateMapCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                MF.sw.Restart();
                BW_UpdateMap.RunWorkerAsync();
                return;
            }

            MF.statisticsControl1.UpdateInfo();

            MF.UpdateDL_Map();
            MF.UpdateDL_InterI();
            MF.UpdateDL_InterJ();
            MF.glc_map.Invalidate();
            MF.glc_intersectionI.Invalidate();
            MF.glc_intersectionJ.Invalidate();
            MF.statisticsControl1.UpdateInfo();
            if (MF.DiagCheck.Checked)
                MF.PaintDiagrams();
            MF.sw.Stop();
            //MF.LogBox.Add("Map calculated in " + MF.sw.Elapsed);
            MF.sw.Reset();
        }

        public void MakeSLmap()
        {
            if (Storage.Streamlines.Lines.Count == 0) return;
            float[,] map = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ];
            float[,,] grid = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.NK];
            Min = 0;
            Max = 0;
            for (int i = 0; i < Storage.GridInfo.NI; i++)
                for (int j = 0; j < Storage.GridInfo.NJ; j++)
                {
                    map[i, j] = float.MaxValue;
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                        grid[i, j, k] = float.MaxValue;
                }

            foreach (CStorage.CStreamline.CLine line in Storage.Streamlines.Lines)
            {
                double tmp = 0;
                foreach (CStorage.CStreamline.CLine.CPoint point in line.Points)
                {
                    tmp = tmp + point.rTOF;
                    map[point.Index.i, point.Index.j] = Math.Min((float)tmp, map[point.Index.i, point.Index.j]);
                    grid[point.Index.i,point.Index.j,point.Index.k]= Math.Min((float)tmp, grid[point.Index.i, point.Index.j,point.Index.k]);
                }
            }

            for (int i = 0; i < Storage.GridInfo.NI; i++)
                for (int j = 0; j < Storage.GridInfo.NJ; j++)
                {
                    if (map[i, j] == float.MaxValue) map[i, j] = float.NaN;
                    else
                        Max = Math.Max(map[i, j], Max);
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                    {
                        if (grid[i, j, k] == float.MaxValue) grid[i, j, k] = (float)Storage.Streamlines.MaxTOF;
                    }
                }

            
            this.Value = map;
            this.CalculateColors();
            Storage.MF.UpdateDL_Map();
            Storage.MF.glc_map.Invalidate();
            StreamWriter swi = new StreamWriter(new FileStream(Storage.MF.DataFile.Dir + "\\TOF.grdecl", FileMode.OpenOrCreate, FileAccess.Write));
            swi.WriteLine("-- Exported at " + DateTime.Now);
            swi.WriteLine("-- by Visual Essence, user " + Environment.MachineName);
            swi.WriteLine("TOF");
            StringBuilder sbi = new StringBuilder();
            byte counteri = 0;
            for (int k = 0; k < Storage.GridInfo.NK; k++)
            {
                if (!Storage.MF.Jinvert)
                {
                    #region J normal
                    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        if (!Storage.MF.Iinvert)
                        {
                            #region I normal
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                float val = grid[i,j,k];
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region I invert
                            for (int i = Storage.GridInfo.NI - 1; i >= 0; i--)
                            {
                                float val = grid[i, j, k];
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                    #endregion
                }
                else
                {
                    #region J invert
                    for (int j = Storage.GridInfo.NJ - 1; j >= 0; j--)
                        if (!Storage.MF.Iinvert)
                        {
                            #region I normal
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                float val = grid[i,j,k];
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region I invert
                            for (int i = Storage.GridInfo.NI - 1; i >= 0; i--)
                            {
                                float val = grid[i,j,k];
                                sbi.Append((val).ToString() + " ");
                                counteri++;
                                if (counteri == 4)
                                {
                                    swi.WriteLine(sbi.ToString());
                                    sbi.Clear();
                                    counteri = 0;
                                }
                            }
                            #endregion
                        }
                    #endregion
                }
            }
            swi.WriteLine(sbi.ToString());
            swi.WriteLine("/");
            swi.Flush();
            swi.Dispose();
        }

        /// <summary>
        /// Имена скважин по индексам ячеек
        /// </summary>
        public string[,] FlatWellList;

        public void GenerateFlatWellList()
        {
            FlatWellList = new string[Storage.GridInfo.NI, Storage.GridInfo.NJ];
            foreach (CStorage.CWell well in Storage.Wells)
                if (well.Connections.Count > 0)
                    FlatWellList[well.Connections[0].I, well.Connections[0].J] = well.Name;
        }
    }
}
