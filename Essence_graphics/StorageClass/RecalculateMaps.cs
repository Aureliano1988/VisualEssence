using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Essence_graphics
{
    public partial class CStorage
    {
        /*public BackgroundWorker BW_RecalculateValues = new BackgroundWorker();
        
        #region Recalculate Values
        public void RecalculateValues()
        {
            if (BW_RecalculateValues.IsBusy)
                BW_RecalculateValues.CancelAsync();
            else
                BW_RecalculateValues.RunWorkerAsync();
        }

        public void BW_RecalculateValuesCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                BW_RecalculateValues.RunWorkerAsync();
                return;
            }
            MF.UpdateDL_Map();
            MF.UpdateDL_InterI();
            MF.UpdateDL_InterJ();
            MF.glc_map.Invalidate();
            MF.glc_intersectionI.Invalidate();
            MF.glc_intersectionJ.Invalidate();
        }

        public void RecalculateValues(object sender, DoWorkEventArgs e)
        {
            if (Props.Static == null || Props.Static.Prop.Count == 0) return;
            int k1 = Vizualization.KRange[0]; int k2 = Vizualization.KRange[1];
            double[,] c = new double[GridInfo.NI, GridInfo.NJ];
            double ValMin = double.MaxValue;
            double ValMax = double.MinValue;
            double M1min = double.MaxValue;
            double M1max = double.MinValue;
            double M2min = double.MaxValue;
            double M2max = double.MinValue;
            double M3min = double.MaxValue;
            double M3max = double.MinValue;
            double M4min = double.MaxValue;
            double M4max = double.MinValue;
            double temp;

            for (int i = 0; i < GridInfo.NI; i++)
                for (int j = 0; j < GridInfo.NJ; j++)
                {
                    if (e.Cancel) return;
                    Vizualization.CurrentProperty.Maps[1].Value[i, j] = double.MaxValue;
                    Vizualization.CurrentProperty.Maps[2].Value[i, j] = double.MinValue;
                    Vizualization.CurrentProperty.Maps[3].Value[i, j] = 0;
                    for (int k = k1; k <= k2; k++)
                        if (actnum[i, j, k] != 0)
                        {
                            temp = Cell[i, j, k];
                            c[i, j]++;
                            Vizualization.CurrentProperty.Maps[3].Value[i, j] = Vizualization.CurrentProperty.Maps[3].Value[i, j] + temp;
                            if (temp < Vizualization.CurrentProperty.Maps[1].Value[i, j]) Vizualization.CurrentProperty.Maps[1].Value[i, j] = temp;
                            if (temp > Vizualization.CurrentProperty.Maps[2].Value[i, j]) Vizualization.CurrentProperty.Maps[2].Value[i, j] = temp;
                            if (temp < ValMin) ValMin = temp;
                            if (temp > ValMax) ValMax = temp;
                        }
                    if (c[i, j] > 0)
                    {
                        Vizualization.CurrentProperty.Maps[0].Value[i, j] = Vizualization.CurrentProperty.Maps[3].Value[i, j] / c[i, j];
                        if (Vizualization.CurrentProperty.Maps[0].Value[i, j] < M1min) M1min = Vizualization.CurrentProperty.Maps[0].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[0].Value[i, j] > M1max) M1max = Vizualization.CurrentProperty.Maps[0].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[1].Value[i, j] < M2min) M2min = Vizualization.CurrentProperty.Maps[1].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[1].Value[i, j] > M2max) M2max = Vizualization.CurrentProperty.Maps[1].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[2].Value[i, j] < M3min) M3min = Vizualization.CurrentProperty.Maps[2].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[2].Value[i, j] > M3max) M3max = Vizualization.CurrentProperty.Maps[2].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[3].Value[i, j] < M4min) M4min = Vizualization.CurrentProperty.Maps[3].Value[i, j];
                        if (Vizualization.CurrentProperty.Maps[3].Value[i, j] > M4max) M4max = Vizualization.CurrentProperty.Maps[3].Value[i, j];
                    }
                    else
                    {
                        Vizualization.CurrentProperty.Maps[0].Value[i, j] = double.NaN;
                        Vizualization.CurrentProperty.Maps[1].Value[i, j] = double.NaN;
                        Vizualization.CurrentProperty.Maps[2].Value[i, j] = double.NaN;
                        Vizualization.CurrentProperty.Maps[3].Value[i, j] = double.NaN;
                    }
                }

            Vizualization.CurrentProperty.Max = ValMax;
            Vizualization.CurrentProperty.Min = ValMin;
            Vizualization.CurrentProperty.Maps[0].Min = M1min;
            Vizualization.CurrentProperty.Maps[0].Max = M1max;
            Vizualization.CurrentProperty.Maps[1].Min = M2min;
            Vizualization.CurrentProperty.Maps[1].Max = M2max;
            Vizualization.CurrentProperty.Maps[2].Min = M3min;
            Vizualization.CurrentProperty.Maps[2].Max = M3max;
            Vizualization.CurrentProperty.Maps[3].Min = M4min;
            Vizualization.CurrentProperty.Maps[3].Max = M4max;

            if (Vizualization.CurrentProperty.Min == Vizualization.CurrentProperty.Max)
            {
                Vizualization.CurrentProperty.Min = Vizualization.CurrentProperty.Min - 0.1;
                Vizualization.CurrentProperty.Max = Vizualization.CurrentProperty.Max + 0.1;
            }

            for (int i = 0; i < 4; i++)
                if (Vizualization.CurrentProperty.Maps[i].Min == Vizualization.CurrentProperty.Maps[i].Max)
                {
                    Vizualization.CurrentProperty.Maps[i].Min = Vizualization.CurrentProperty.Maps[i].Min - 0.1;
                    Vizualization.CurrentProperty.Maps[i].Max = Vizualization.CurrentProperty.Maps[i].Max + 0.1;
                }

            double d1 = 1 / (Vizualization.CurrentProperty.Maps[Vizualization.CurrentMapType].Max - Vizualization.CurrentProperty.Maps[Vizualization.CurrentMapType].Min);
            double d2 = 1 / (Vizualization.CurrentProperty.Max - Vizualization.CurrentProperty.Min);
            for (int x = 0; x < GridInfo.NI; x++)
                for (int y = 0; y < GridInfo.NJ; y++)
                {
                    if (e.Cancel) return;
                    Vizualization.MapColor[x, y] = Convert.ToSingle((Vizualization.CurrentProperty.Maps[Vizualization.CurrentMapType].Value[x, y] - Vizualization.CurrentProperty.Maps[Vizualization.CurrentMapType].Min) * d1);
                    for (int z = 0; z < GridInfo.NK; z++)
                        Vizualization.InterColor[x, y, z] = Convert.ToSingle((Cell[x, y, z] - Vizualization.CurrentProperty.Min) * d2);
                }
        }
        #endregion
        */
    }
}
