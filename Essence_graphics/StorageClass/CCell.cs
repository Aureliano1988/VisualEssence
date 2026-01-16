using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Essence_graphics
{
    public partial class CStorage
    {
        /// <summary>
        /// Обслуживающий класс, представляющий ячейки. Обсчитывается при обращении
        /// </summary>
        public class CCell
        {
            private CStorage Storage;

            public CCell(object sender)
            {
                Storage = (CStorage)sender;
            }

            /// <summary>
            /// Возвращает гео-координату X центра ячейки карты
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <returns></returns>
            public float CenterX(int i, int j)
            {
                return (Storage.GridInfo.coordX(i, j, 0) + Storage.GridInfo.coordX(i + 1, j, 0) + Storage.GridInfo.coordX(i, j + 1, 0) + Storage.GridInfo.coordX(i + 1, j + 1, 0)) * 0.25f;
            }
            /// <summary>
            /// возвращает гео-координату X центра ячейки разреза
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <returns></returns>
            public float CenterX(int i, int j, int k)
            {
                return (Storage.GridInfo.coordX(i, j, 0) + Storage.GridInfo.coordX(i + 1, j, 0) + Storage.GridInfo.coordX(i, j + 1, 0) + Storage.GridInfo.coordX(i + 1, j + 1, 0)) * 0.25f;
            }
            /// <summary>
            /// Возвращает гео-координату Y центра ячейки карты
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <returns></returns>
            public float CenterY(int i, int j)
            {
                return (Storage.GridInfo.coordY(i, j, 0) + Storage.GridInfo.coordY(i + 1, j, 0) + Storage.GridInfo.coordY(i, j + 1, 0) + Storage.GridInfo.coordY(i + 1, j + 1, 0)) * 0.25f;
            }
            /// <summary>
            /// Возвращает гео-координату Y центра ячейки разреза
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <returns></returns>
            public float CenterY(int i, int j, int k)
            {
                return (Storage.GridInfo.coordY(i, j, 0) + Storage.GridInfo.coordY(i + 1, j, 0) + Storage.GridInfo.coordY(i, j + 1, 0) + Storage.GridInfo.coordY(i + 1, j + 1, 0)) * 0.25f;
            }
            /// <summary>
            /// Возвращает гео-координату Z ячейки разреза
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <returns></returns>
            public float CenterZ(int i, int j, int k)
            {
                return ((Storage.GridInfo.zcorn(i * 2, j * 2, k * 2) + Storage.GridInfo.zcorn(i * 2 + 1, j * 2, k * 2) + Storage.GridInfo.zcorn(i * 2, j * 2 + 1, k * 2) + Storage.GridInfo.zcorn(i * 2 + 1, j * 2 + 1, k * 2) +
                    Storage.GridInfo.zcorn(i * 2, j * 2, k * 2 + 1) + Storage.GridInfo.zcorn(i * 2 + 1, j * 2, k * 2 + 1) + Storage.GridInfo.zcorn(i * 2, j * 2 + 1, k * 2 + 1) + Storage.GridInfo.zcorn(i * 2 + 1, j * 2 + 1, k * 2 + 1)) * 0.125f);
            }
            /// <summary>
            /// Возвращает значение текущего свойства ячейки
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <returns></returns>
            public float this[int i, int j, int k]
            {
                get
                {
                    if (Storage.Vizualization.Tag == "d")
                    {
                        return Storage.Vizualization.CurrentPropertyD.Value(i, j, k);
                    }
                    else
                    {
                        return Storage.Vizualization.CurrentProperty.Value(i, j, k);
                    }
                }
                private set { }
            }
            /// <summary>
            /// возвращает значение текущего свойства ячейки
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <returns></returns>
            public float Value(int i, int j, int k)
            {
                if (Storage.Vizualization.Tag == "d")
                {
                    return Storage.Vizualization.CurrentPropertyD.Value(i, j, k);
                }
                else
                {
                    return Storage.Vizualization.CurrentProperty.Value(i, j, k);
                }
            }

            /// <summary>
            /// Возвращает трехмерный массив координат углов ячейки
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <returns></returns>
            public CStorage.tXYZ[, ,] GetFullCoordsCube(int i, int j, int k)
            {
                CStorage.tXYZ[, ,] result = new CStorage.tXYZ[2, 2, 2];

                for (int ii = 0; ii < 2; ii++)
                    for (int jj = 0; jj < 2; jj++)
                        for (int kk = 0; kk < 2; kk++)
                        {
                            result[ii, jj, kk] = new tXYZ();
                            if (Storage.GridInfo.coordX(i + ii, j + jj, 0) != Storage.GridInfo.coordX(i + ii, j + jj, 1) && Storage.GridInfo.coordY(i + ii, j + jj, 0) != Storage.GridInfo.coordY(i + ii, j + jj, 1))
                            {
                                result[ii, jj, kk].Z = (double)Storage.GridInfo.zcorn((i) * 2 + ii, (j) * 2 + jj, (k) * 2 + kk);
                                result[ii, jj, kk].X = (double)Storage.GridInfo.coordX(i + ii, j + jj, 0) * (1 - (result[ii, jj, kk].Z - Storage.GridInfo.coordZ(i + ii, j + jj, 0)) / (Storage.GridInfo.coordZ(i + ii, j + jj, 1) - Storage.GridInfo.coordZ(i + ii, j + jj, 0))) + Storage.GridInfo.coordX(i + ii, j + jj, 1) * (result[ii, jj, kk].Z - Storage.GridInfo.coordZ(i + ii, j + jj, 0)) / (Storage.GridInfo.coordZ(i + ii, j + jj, 1) - Storage.GridInfo.coordZ(i + ii, j + jj, 0));
                                result[ii, jj, kk].Y = (double)Storage.GridInfo.coordY(i + ii, j + jj, 0) * (1 - (result[ii, jj, kk].Z - Storage.GridInfo.coordZ(i + ii, j + jj, 0)) / (Storage.GridInfo.coordZ(i + ii, j + jj, 1) - Storage.GridInfo.coordZ(i + ii, j + jj, 0))) + Storage.GridInfo.coordY(i + ii, j + jj, 1) * (result[ii, jj, kk].Z - Storage.GridInfo.coordZ(i + ii, j + jj, 0)) / (Storage.GridInfo.coordZ(i + ii, j + jj, 1) - Storage.GridInfo.coordZ(i + ii, j + jj, 0));
                            }
                            else
                            {
                                result[ii, jj, kk].Z = (double)Storage.GridInfo.zcorn((i) * 2 + ii, (j) * 2 + jj, (k) * 2 + kk);
                                result[ii, jj, kk].X = (double)Storage.GridInfo.coordX(i + ii, j + jj, 0);
                                result[ii, jj, kk].Y = (double)Storage.GridInfo.coordY(i + ii, j + jj, 0);
                            }
                        }

                return result;
            }

        }
    }
}
