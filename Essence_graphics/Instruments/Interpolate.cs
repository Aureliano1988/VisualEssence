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
        /// <summary>
        /// Класс, отвечающий за инструмент Interpolate
        /// </summary>
        public class CInterpolate
        {
            CStorage Storage;
            /// <summary>
            /// конструктор
            /// </summary>
            /// <param name="storage"></param>
            public CInterpolate(CStorage storage)
            {
                Storage = storage;
            }

            /// <summary>
            /// Хранилище интерптоляций
            /// </summary>
            public List<CInt> Interpolates = new List<CInt>();
            /// <summary>
            /// Хранилище данных отдельной копии интерполяции
            /// </summary>
            public class CInt
            {
                public CInt(CStorage.CInitialProperty prop, CStorage storage)
                {
                    //AsociatedNode = tn;
                    Property = prop;
                    Mult = new float[storage.GridInfo.NI, storage.GridInfo.NJ, storage.GridInfo.Nmult*storage.GridInfo.NK];
                }

                public float[, ,] Mult;
                /// <summary>
                /// связанная нода в TV_Boxes
                /// </summary>
                public TreeNode AsociatedNode;
                /// <summary>
                /// связанное свойство
                /// </summary>
                public CStorage.CInitialProperty Property;
                /// <summary>
                /// применяемая степень при расчетах
                /// </summary>
                public float pow = 2;
                /// <summary>
                /// ограничение по дистанции
                /// </summary>
                public float distance = 10000;
                /// <summary>
                /// хранилище записей для расчета
                /// </summary>
                public List<CString> Strings = new List<CString>();
                /// <summary>
                /// описание связей
                /// </summary>
                public class CString
                {
                    public CString(string Comment, int I, int J, int K1, int K2, float Mult)
                    {
                        this.comment = Comment;
                        this.i = I;
                        this.j = J;
                        this.k1 = K1;
                        this.k2 = K2;
                        this.mult = Mult;
                    }
                    public string comment;
                    public int i;
                    public int j;
                    public int k1;
                    public int k2;
                    public float mult;
                }
            }

            /// <summary>
            /// Вычисляет куб модификаторов для конкретной интерполяции, исходя из записанных в нее строк
            /// </summary>
            /// <param name="Index"></param>
            public void Process(int Index)
            {
                float actual = Math.Min(Interpolates[Index].distance, (float)(Math.Max(Storage.GridInfo.NI, Storage.GridInfo.NJ) * 0.5 * Storage.GridInfo.CellSizeI));
                float distPowed2 = actual * actual;
                float dd = (float)Math.Pow(actual, Interpolates[Index].pow);
                float[, ,] cumdist = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.NK];
                float[, ,] cummult = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.NK];

                #region calcFromPoints
                foreach (CInt.CString str in Interpolates[Index].Strings)
                {
                    Parallel.For(Math.Max(0, str.i - (int)(Interpolates[Index].distance / Storage.GridInfo.CellSizeI) + 1), Math.Min(Storage.GridInfo.NI, str.i + (int)(Interpolates[Index].distance / Storage.GridInfo.CellSizeI) + 1), i =>
                    //for (int i = Math.Max(0, str.i - (int)(Interpolates[Index].distance / Storage.GridInfo.CellSizeI) + 1); i < Math.Min(Storage.GridInfo.NI, str.i + (int)(Interpolates[Index].distance / Storage.GridInfo.CellSizeI) + 1); i++)
                    {
                        float dist;
                        for (int j = Math.Max(0, str.j - (int)(Interpolates[Index].distance / Storage.GridInfo.CellSizeJ) + 1); j < Math.Min(Storage.GridInfo.NJ, str.j + (int)(Interpolates[Index].distance / Storage.GridInfo.CellSizeJ) + 1); j++)
                        {
                            if (i == str.i && j == str.j)
                            {
                                for (int k = str.k1; k <= str.k2; k++)
                                {
                                    cummult[i, j, k] = str.mult;
                                    cumdist[i, j, k] = float.NaN;
                                }
                                continue;
                            }

                            dist = GetDistancePowed2(i, j, str.i, str.j);

                            if (dist <= distPowed2)
                            {
                                dist = (float)Math.Pow(dist, Interpolates[Index].pow / 2);
                                float tmp = (str.mult * (dd - dist) + dist) / (dd * dist);
                                float tmp1 = 1 / dist;
                                for (int k = str.k1; k <= str.k2; k++)
                                    if (!float.IsNaN(cumdist[i, j, k]))
                                    {
                                        if (!Interpolates[Index].Property.Name.Contains("PERM"))
                                        {
                                            cummult[i, j, k] = cummult[i, j, k] + tmp;
                                            
                                        }
                                        else
                                        {
                                            cummult[i, j, k] = cummult[i, j, k] + tmp;
                                        }
                                        cumdist[i, j, k] = cumdist[i, j, k] + tmp1;
                                    }
                            }
                        }
                    });
                }

                Parallel.For(0, Storage.GridInfo.NI, i =>
                    {
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int k = 0; k < Storage.GridInfo.NK; k++)
                                if (float.IsNaN(cumdist[i, j, k]))
                                    Interpolates[Index].Mult[i, j, k] = cummult[i, j, k];
                                else
                                    if (cumdist[i, j, k] == 0)
                                    Interpolates[Index].Mult[i, j, k] = 1;
                                else
                                    if (!Interpolates[Index].Property.Name.Contains("PERM"))
                                {
                                    Interpolates[Index].Mult[i, j, k] = cummult[i, j, k] / cumdist[i, j, k];
                                }
                                    else
                                {
                                    Interpolates[Index].Mult[i, j, k] = cummult[i, j, k] / cumdist[i, j, k];
                                }
                    });
                #endregion

                #region fullRun
                /*Parallel.For(0, Storage.GridInfo.NK, k =>
                {
                    List<CInt.CString> Mods = new List<CInt.CString>();
                    foreach (CInt.CString str in Interpolates[Index].Strings)
                        if (k >= str.k1 && k <= str.k2)
                            Mods.Add(str);

                    float cumdist; float cummult; float dist; 

                    if (Mods.Count > 0)
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                cumdist = 0;
                                cummult = 0;

                                foreach (CInstruments.CInterpolate.CInt.CString str in Mods)
                                {
                                    if (i == str.i && j == str.j)
                                    {
                                        cummult = str.mult;
                                        cumdist = 1;
                                        break;
                                    }

                                    dist = GetDistancePowed2(i, j, str.i, str.j);

                                    if (dist <= distPowed2)
                                    {
                                        dist = (float)Math.Pow(dist, Interpolates[Index].pow / 2);
                                        cumdist = cumdist + 1 / dist;
                                        cummult = cummult + (str.mult * (dd - dist) + dist) / (dd * dist);
                                    }
                                }

                                if (cumdist == 0)
                                    Interpolates[Index].Property.Mult[i, j, k] = 1;
                                else
                                    Interpolates[Index].Property.Mult[i, j, k] = cummult / cumdist;
                            }
                });*/
                #endregion
            }

            /// <summary>
            /// Возвращает квадрат расстояния
            /// </summary>
            /// <param name="i1"></param>
            /// <param name="j1"></param>
            /// <param name="i2"></param>
            /// <param name="j2"></param>
            /// <returns></returns>
            private float GetDistancePowed2(int i1, int j1, int i2, int j2)
            {
                return (Storage.Cell.CenterX(i1, j1) - Storage.Cell.CenterX(i2, j2)) * (Storage.Cell.CenterX(i1, j1) - Storage.Cell.CenterX(i2, j2)) + (Storage.Cell.CenterY(i1, j1) - Storage.Cell.CenterY(i2, j2)) * (Storage.Cell.CenterY(i1, j1) - Storage.Cell.CenterY(i2, j2));
            }
        }
    }
}
