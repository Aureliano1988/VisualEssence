using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.IO;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public class CGridInfo
        {
            public CGridInfo(CStorage storage)
            {
                Storage = storage;
            }

            CStorage Storage;

            private float[] _coord;
            private float[] _zcorn;
            /// <summary>
            /// Размерность модели
            /// </summary>
            public int NI, NJ, NK;
            /// <summary>
            /// Флаг двойной пористости
            /// </summary>
            public int DualPorosity;
            public int Units;
            /// <summary>
            /// Флаги инверсии направлений I и J относительно X и Y
            /// </summary>
            public bool Iinv, Jinv;
            /// <summary>
            /// Flag for coarsing
            /// </summary>
            public bool IsCoarse = false;

            public int Nmult = 1;

            public class СNNC
            {
                public int I1, J1, K1, I2, J2, K2, nextI1 = -999, nextI2 = -999;
                public float TranNNC, FLOLIQN = 0;

                public void CommonEdges(CStorage storage)
                {
                    double eps = 1e-5;
                    if ((Math.Abs(I1 - I2) == 1 && J1 == J2) || (Math.Abs(J1 - J2) == 1 && I1 == I2) || (I1 == I2 && J1 == J2)) // teleport?
                    {
                        if (I1 == I2 && J1 == J2)
                        {
                            if (K1 > K2)
                            {
                                nextI1 = 5;
                                nextI2 = 4;
                            }
                            else
                            {
                                nextI1 = 4;
                                nextI2 = 5;
                            }
                        }
                        else
                        {
                            nextI1 = -1;
                            nextI2 = -1;
                            CStorage.tXYZ[][, ,] coord = new tXYZ[2][, ,];
                            coord[0] = storage.Cell.GetFullCoordsCube(I1, J1, K1);
                            coord[1] = storage.Cell.GetFullCoordsCube(I2, J2, K2);

                            #region POINTS
                            double[][, ,][] p = new double[2][, ,][];
                            p[0] = new double[2, 2, 2][];
                            p[1] = new double[2, 2, 2][];
                            for (int i = 0; i < 2; i++)
                                for (int j = 0; j < 2; j++)
                                    for (int k = 0; k < 2; k++)
                                    {
                                        p[0][i, j, k] = new double[3];
                                        p[1][i, j, k] = new double[3];

                                        p[0][i, j, k][0] = coord[0][i, j, k].X;
                                        p[0][i, j, k][1] = coord[0][i, j, k].Y;
                                        p[0][i, j, k][2] = coord[0][i, j, k].Z;

                                        p[1][i, j, k][0] = coord[1][i, j, k].X;
                                        p[1][i, j, k][1] = coord[1][i, j, k].Y;
                                        p[1][i, j, k][2] = coord[1][i, j, k].Z;
                                    }
                            #endregion

                            #region VECTORS
                            double[][] v1 = new double[2][];
                            double[][] v2 = new double[2][];

                            double[][] g1 = new double[4][];
                            double[][] g2 = new double[4][];

                            v1[0] = CStreamline.vect(p[0][0, 0, 1], p[0][0, 0, 0]);
                            v1[1] = CStreamline.vect(p[0][1, 1, 1], p[0][1, 1, 0]);

                            v2[0] = CStreamline.vect(p[1][0, 0, 1], p[1][0, 0, 0]);
                            v2[1] = CStreamline.vect(p[1][1, 1, 1], p[1][1, 1, 0]);

                            for (int i = 0; i < 2; i++)
                                for (int j = 0; j < 2; j++)
                                {
                                    int c1;
                                    if (i == j)
                                    {
                                        c1 = 1;
                                    }
                                    else
                                    {
                                        c1 = 0;
                                    }
                                    g1[2 * i + j] = CStreamline.vect(p[0][c1, 1 - c1, 0], p[0][i, i, 0]);
                                    g2[2 * i + j] = CStreamline.vect(p[1][c1, 1 - c1, 0], p[1][i, i, 0]);
                                }

                            double[][] n1 = new double[4][];
                            double[][] n2 = new double[4][];

                            n1[0] = CStreamline.vect_vect(v1[0], g1[0]);
                            n1[1] = CStreamline.vect_vect(v1[0], g1[1]);
                            n1[2] = CStreamline.vect_vect(v1[1], g1[2]);
                            n1[3] = CStreamline.vect_vect(v1[1], g1[3]);

                            n2[0] = CStreamline.vect_vect(v2[0], g2[0]);
                            n2[1] = CStreamline.vect_vect(v2[0], g2[1]);
                            n2[2] = CStreamline.vect_vect(v2[1], g2[2]);
                            n2[3] = CStreamline.vect_vect(v2[1], g2[3]);
                            #endregion

                            #region DefineValues
                            int ii = Math.Abs(1 - 2 * (I1 - I2) - (J1 - J2));
                            int jj = ii + (I1 - I2) * 2 + (J1 - J2) * 2;
                            int count1 = 0, count2 = 0;
                            while (count1 < 4)
                            {
                                if (ii != jj)
                                {
                                    double[] vect = CStreamline.vect_vect(n1[ii], n2[jj]);
                                    if (Math.Abs(CStreamline.sqal(vect, vect)) < eps)
                                    {
                                        int ci2 = (int)(ii / 2);
                                        int ci1 = Math.Abs(ii - 3 * ci2);
                                        int cj2 = (int)(jj / 2);
                                        int cj1 = Math.Abs(jj - 3 * cj2);
                                        double[] r1 = CStreamline.vect(p[0][ci2, ci1, 1], p[1][cj2, cj1, 0]);
                                        double dist = CStreamline.sqal(n1[ii], r1);
                                        if (Math.Abs(dist) < eps)
                                        {
                                            switch (ii)
                                            {
                                                case 0:
                                                    nextI1 = 2;
                                                    break;
                                                case 1:
                                                    nextI1 = 0;
                                                    break;
                                                case 2:
                                                    nextI1 = 3;
                                                    break;
                                                case 3:
                                                    nextI1 = 1;
                                                    break;
                                            }
                                            switch (jj)
                                            {
                                                case 0:
                                                    nextI2 = 2;
                                                    break;
                                                case 1:
                                                    nextI2 = 0;
                                                    break;
                                                case 2:
                                                    nextI2 = 3;
                                                    break;
                                                case 3:
                                                    nextI2 = 1;
                                                    break;
                                            }
                                        }
                                    }
                                }
                                count2++;
                                jj++;
                                if (jj > 3)
                                    jj = 0;
                                if (count2 > 3)
                                {
                                    count2 = 0;
                                    count1++;
                                    ii++;
                                }
                                if (ii > 3)
                                    ii = 0;
                                if (nextI1 != -1)
                                    count1 = 4;
                            }
                            #endregion
                        }
                    }
                    else
                    {
                        nextI1 = -1;
                        nextI2 = -1;
                    }

                }
            }

            /// <summary>
            /// Хранилище данных о NNC в модели
            /// </summary>
            public List<СNNC> NNClist = new List<СNNC>();

            public void SetCoord(float[] coord)
            {
                if (Storage.GridInfo.DualPorosity == 0)
                {
                    _coord = coord;
                }
                else
                {
                    _coord = new float[2*Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];
                    coord.CopyTo(_coord, 0);
                    coord.CopyTo(_coord, Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK);
                }

                Storage.Vizualization.xmax = Math.Max(coordX(0, 0, 0), coordX(NI, NJ, 0));
                Storage.Vizualization.xmax = Math.Max(Storage.Vizualization.xmax, coordX(NI, 0, 0));
                Storage.Vizualization.xmax = Math.Max(Storage.Vizualization.xmax, coordX(0, NJ, 0));

                Storage.Vizualization.xmin = Math.Min(coordX(0, 0, 0), coordX(NI, NJ, 0));
                Storage.Vizualization.xmin = Math.Min(Storage.Vizualization.xmin, coordX(NI, 0, 0));
                Storage.Vizualization.xmin = Math.Min(Storage.Vizualization.xmin, coordX(0, NJ, 0));

                Storage.Vizualization.ymax = Math.Max(coordY(0, 0, 0), coordY(NI, NJ, 0));
                Storage.Vizualization.ymax = Math.Max(Storage.Vizualization.ymax, coordY(NI, 0, 0));
                Storage.Vizualization.ymax = Math.Max(Storage.Vizualization.ymax, coordY(0, NJ, 0));

                Storage.Vizualization.ymin = Math.Min(coordY(0, 0, 0), coordY(NI, NJ, 0));
                Storage.Vizualization.ymin = Math.Min(Storage.Vizualization.ymin, coordY(NI, 0, 0));
                Storage.Vizualization.ymin = Math.Min(Storage.Vizualization.ymin, coordY(0, NJ, 0));

                Storage.Vizualization.ViewCenter.X = (Storage.Vizualization.xmax + Storage.Vizualization.xmin) * 0.5d;
                Storage.Vizualization.ViewCenter.Y = (Storage.Vizualization.ymin + Storage.Vizualization.ymax) * 0.5d;
                Storage.Vizualization.ViewCenter.Z = (Storage.Vizualization.zmax + Storage.Vizualization.zmin) * 0.5d;

                CellSizeI = 0;
                CellSizeJ = 0;
                for (int i = 0; i < NI; i++)
                    for (int j = 0; j < NJ; j++)
                    {
                        CellSizeI = CellSizeI + Math.Pow(Math.Pow(coordX(i + 1, j, 0) - coordX(i, j, 0), 2) + Math.Pow(coordY(i, j, 0) - coordY(i + 1, j, 0), 2), 0.5);
                        CellSizeJ = CellSizeJ + Math.Pow(Math.Pow(coordX(i, j + 1, 0) - coordX(i, j, 0), 2) + Math.Pow(coordY(i, j, 0) - coordY(i, j + 1, 0), 2), 0.5);
                    }
                CellSizeI = CellSizeI / NI / NJ;
                CellSizeJ = CellSizeJ / NJ / NI;

                if (coordX(1, 0, 0) - coordX(0, 0, 0) > 0) Iinv = false; else Iinv = true; //  && coordY(1, 0, 0) - coordY(0, 0, 0) > 0

                if (coordY(0, 1, 0) - coordY(0, 0, 0) > 0) Jinv = false; else Jinv = true; //coordX(0, 1, 0) - coordX(0, 0, 0) > 0 && 
                //if (coordY(0, 0, 0) - coordY(0, 1, 0) < 0) ; 

            }
            public void SetZcorn(float[] zcorn)
            {
                if (Storage.GridInfo.DualPorosity == 0)
                {
                    _zcorn = zcorn;
                }
                else
                {
                    _zcorn = new float[16*Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];
                    zcorn.CopyTo(_zcorn, 0);
                    zcorn.CopyTo(_zcorn, 8*Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK);
                }
                //_zcorn = zcorn;
            }
            public void SetActnum(int[] _actnum)
            {
                actnum = new CActnum(Storage, _actnum);
            }

            //i + j * (NI + 1) + k * (NI + 1) * (NJ + 1)
            public float coordX(int i, int j, int k)
            {
                return _coord[(i + j * (NI + 1)) * 6 + k * 3];
            }
            public float coordY(int i, int j, int k)
            {
                return _coord[(i + j * (NI + 1)) * 6 + 1 + k * 3];
            }
            public float coordZ(int i, int j, int k)
            {
                return _coord[(i + j * (NI + 1)) * 6 + 2 + k * 3];
            }

            public float zcorn(int i, int j, int k)
            {
                return _zcorn[i + j * NI * 2 + k * NI * NJ * 4];
            }
            /*public float actnum(int i, int j, int k)
            {
                return 0;
            }*/

            /// <summary>
            /// Возвращает средние размеры ячеек в направлении I. Гео-координаты
            /// </summary>
            public double CellSizeI;
            /// <summary>
            /// Возвращает средние размеры ячеек в направлении J. Гео-координаты
            /// </summary>
            public double CellSizeJ;

            public CActnum actnum;
            public class CActnum
            {
                public bool isFound = false;
                private int[] _actnum_ini;
                private int[] _actnum_ed;
                private CStorage Storage;

                public struct tIJK
                {
                    public tIJK(int I, int J, int K)
                    {
                        i = I; j = J; k = K;
                    }
                    public int i;
                    public int j;
                    public int k;
                }
                /// <summary>
                /// Хранилище для перевода схлопнутой конструкции записей из бинарных файлов в индексовку IJK
                /// </summary>
                public List<tIJK> actnumIndexes = new List<tIJK>();

                /// <summary>
                /// конструктор
                /// </summary>
                /// <param name="sender"></param>
                /// <param name="actnum"></param>
                public CActnum(object sender, int[] actnum)
                {
                    int mult = 1;
                    this.Storage = (CStorage)sender;
                    
                    if (Storage.GridInfo.DualPorosity == 0)
                        _actnum_ini = actnum;
                    else
                    {
                        _actnum_ini = new int[2*Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];
                        for (int i=0;i<actnum.Length;i++)
                        {
                            switch (actnum[i])
                            {
                                case 0:
                                    _actnum_ini[i] =0;
                                    _actnum_ini[i+ Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] =0;
                                    break;
                                case 1:
                                    _actnum_ini[i] = 1;
                                    _actnum_ini[i+Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = 0;
                                    break;
                                case 2:
                                    _actnum_ini[i] = 0;
                                    _actnum_ini[i+ Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = 1;
                                    break;
                                case 3:
                                    _actnum_ini[i] = 1;
                                    _actnum_ini[i+ Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = 1;
                                    break;
                                default:
                                    _actnum_ini[i] = 1;
                                    _actnum_ini[i+ Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = 1;
                                    break; 
                            }
                        }
                        //actnum.CopyTo(_actnum_ini, 0);
                        //actnum.CopyTo(_actnum_ini, Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK / 2);
                        mult = 2;
                    }
                    _actnum_ed = new int[mult*Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];
                    _actnum_ini.CopyTo(_actnum_ed, 0);

                    for (int k = 0; k < mult*Storage.GridInfo.NK; k++)
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                                if (this[i, j, k] > 0)
                                    actnumIndexes.Add(new tIJK(i, j, k));
                    //if (actnumIndexes.Count< mult * Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK)
                    //{
                    //    File.WriteAllText("actnum.txt", "");
                    //    for (int i=0; i<actnumIndexes.Count;i++)
                    //    {
                    //        File.AppendAllText("actnum.txt", actnumIndexes[i].i.ToString() + " " + actnumIndexes[i].j.ToString() + " " + actnumIndexes[i].k.ToString() + " \n");
                    //    }
                    //}
                }

                /// <summary>
                /// возвращает актнам ячейки. зависит от флага Edited
                /// </summary>
                /// <param name="i"></param>
                /// <returns></returns>
                public int this[int i, int j, int k]
                {
                    get
                    {
                        return Storage.Edited ? _actnum_ed[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] : _actnum_ini[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ];
                    }
                    set
                    {
                        if (!Storage.Edited)
                            _actnum_ini[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] = value;
                        else
                            _actnum_ed[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] = value;
                    }
                }

                /// <summary>
                /// возвращает актнам ячейки. зависит от флага Edited
                /// </summary>
                /// <param name="i"></param>
                /// <returns></returns>
                public int this[int i]
                {
                    get
                    {
                        return Storage.Edited ? _actnum_ed[i] : _actnum_ini[i];
                    }
                    set
                    {
                        if (!Storage.Edited)
                            _actnum_ini[i] = value;
                        else
                            _actnum_ed[i] = value;
                    }
                }

                /// <summary>
                /// выполняет сброс редактированного актнама на изначальный массив
                /// </summary>
                public void Reset()
                {
                    _actnum_ini.CopyTo(_actnum_ed, 0);
                }

                /// <summary>
                /// Обнуление ACTNUM'а по текущим значениям пористости и песчанистости
                /// </summary>
                public void CheckNTGPORO()
                {
                    int ntg = -1;
                    int poro = -1;
                    bool prevEd = Storage.Edited;
                    Storage.Edited = true;

                    if (Storage.Props.Static != null)
                        for (int i = 0; i < Storage.Props.Static.Prop.Count; i++)
                        {
                            if (Storage.Props.Static.Prop[i].Name == "NTG")
                                ntg = i;
                            if (Storage.Props.Static.Prop[i].Name == "PORO")
                                poro = i;
                        }

                    if (ntg != -1 && poro != -1)
                        if (Storage.Edited)
                        {
                            //for (int i = 0; i < Storage.GridInfo.NI; i++)
                            Parallel.For(0, Storage.GridInfo.NI, i =>
                            {
                                for (int j = 0; j < Storage.GridInfo.NJ; j++)
                                    for (int k = 0; k < Storage.GridInfo.Nmult*Storage.GridInfo.NK; k++)
                                        if (this[i, j, k] == 1)
                                        {
                                            double val = (Storage.Props.Static.Prop[ntg].Value(i, j, k) * Storage.Props.Static.Prop[ntg].Mult[i, j, k] + Storage.Props.Static.Prop[ntg].Add[i, j, k]) * (Storage.Props.Static.Prop[poro].Value(i, j, k) * Storage.Props.Static.Prop[poro].Mult[i, j, k] + Storage.Props.Static.Prop[poro].Add[i, j, k]);
                                            if (val == 0)
                                                this[i, j, k] = 0;
                                        }
                            });
                        }
                        else
                        {
                            //for (int i = 0; i < Storage.GridInfo.NI; i++)
                            Parallel.For(0, Storage.GridInfo.NI, i =>
                            {

                                for (int j = 0; j < Storage.GridInfo.NJ; j++)
                                    for (int k = 0; k < Storage.GridInfo.Nmult * Storage.GridInfo.NK; k++)
                                        if (this[i, j, k] == 1)
                                        {
                                            double val = (Storage.Props.Static.Prop[ntg].Value(i, j, k)) * (Storage.Props.Static.Prop[poro].Value(i, j, k));
                                            if (val == 0)
                                                this[i, j, k] = 0;
                                        }
                            });
                        }
                    Storage.Edited = prevEd;
                }
            }

            public CCoarse Coarse;
            public class CCoarse
            {
                BackgroundWorker BgW = new BackgroundWorker();
                public bool Finished = false;
                private CStorage storage;
                private int[] _coarsnum;
                public int this[int i, int j, int k]
                {
                    get
                    {
                        return _coarsnum[i + j * storage.GridInfo.NI + k * storage.GridInfo.NI * storage.GridInfo.NJ];
                    }
                    set
                    {
                        _coarsnum[i + j * storage.GridInfo.NI + k * storage.GridInfo.NI * storage.GridInfo.NJ] = value;
                    }
                }
                public CCoarse(object sender, int[] coarse)
                {
                    storage = (CStorage)sender;
                    _coarsnum = coarse;
                    storage.GridInfo.IsCoarse = true;
                    CoarseGroups = new List<List<CActnum.tIJK>>();
                    BgW.WorkerSupportsCancellation = true;
                    BgW.DoWork += SendCoarse;
                    BgW.RunWorkerCompleted += SendValuesForCoarse;

                    if (BgW.IsBusy)
                        BgW.CancelAsync();
                    else
                        BgW.RunWorkerAsync();
                    //SendCoarse();
                }

                private void SendCoarse(object sender, DoWorkEventArgs e)
                {
                    Finished = false;
                    Parallel.For(0, _coarsnum.Count(), i =>
                    {
                        if (_coarsnum[i] != 0)
                            storage.GridInfo.actnum[i] = 1;
                    });
                    List<int> already = new List<int>();
                    //already.AsParallel();
                    //CoarseGroups.AsParallel();
                    for (int k = 0; k < storage.GridInfo.NK; k++)
                    //Parallel.For(0, storage.GridInfo.NK, k =>
                    {
                        for (int i = 0; i < storage.GridInfo.NI; i++)
                            for (int j = 0; j < storage.GridInfo.NJ; j++)
                            {
                                int val = _coarsnum[i + j * storage.GridInfo.NI + k * storage.GridInfo.NI * storage.GridInfo.NJ];
                                if (val > 0)
                                {
                                    CActnum.tIJK ijk = new CActnum.tIJK(i, j, k);
                                    if (!already.Contains(val))
                                    {
                                        CoarseGroups.Add(new List<CActnum.tIJK>());
                                        int count = CoarseGroups.Count - 1;
                                        //CoarseGroups[count].AsParallel();
                                        CoarseGroups[count].Add(ijk);
                                        storage.GridInfo.actnum.actnumIndexes.Add(ijk);
                                        already.Add(val);
                                    }
                                    else
                                    {
                                        int num = already.IndexOf(val);
                                        CoarseGroups[num].Add(ijk);
                                        storage.GridInfo.actnum.actnumIndexes.Add(ijk);
                                    }
                                }
                            }
                        //       });
                    }
                    Finished = true;
                }

                private void SendCoarse()
                {
                    Finished = false;
                    Parallel.For(0, _coarsnum.Count(), i =>
                    {
                        if (_coarsnum[i] != 0)
                            storage.GridInfo.actnum[i] = 1;
                    });
                    List<int> already = new List<int>();

                    for (int i = 0; i < storage.GridInfo.NI; i++)
                        for (int j = 0; j < storage.GridInfo.NJ; j++)
                            for (int k = 0; k < storage.GridInfo.NK; k++)
                            {
                                int val = _coarsnum[i + j * storage.GridInfo.NI + k * storage.GridInfo.NI * storage.GridInfo.NJ];
                                if (val > 0)
                                {
                                    CActnum.tIJK ijk = new CActnum.tIJK(i, j, k);
                                    if (!already.Contains(val))
                                    {
                                        CoarseGroups.Add(new List<CActnum.tIJK>());
                                        CoarseGroups[CoarseGroups.Count - 1].Add(ijk);
                                        storage.GridInfo.actnum.actnumIndexes.Add(ijk);
                                        already.Add(val);
                                    }
                                    else
                                    {
                                        int num = already.IndexOf(val);
                                        CoarseGroups[num].Add(ijk);
                                        storage.GridInfo.actnum.actnumIndexes.Add(ijk);
                                    }
                                }
                            }
                    Finished = true;
                }

                private void SendValuesForCoarse(object sender, RunWorkerCompletedEventArgs e)
                {
                    Parallel.For(0, storage.Props.Static.Prop.Count, num =>
                        {
                            storage.Props.Static.Prop[num].SetValuesByCoarse();
                        });
                }

                public List<List<CActnum.tIJK>> CoarseGroups;


            }

            /// <summary>
            /// Конвертер нотации IJK в линейный номер ячейки
            /// </summary>
            /// <param name="IJK"></param>
            /// <returns></returns>
            public long IJKtoLine(int[] IJK)
            {
                return IJK[0] + IJK[1] * NI + IJK[2] * NI * NJ;
            }

            /// <summary>
            /// Конвертер нотации линейного номера в индексы IJK ячейки
            /// </summary>
            /// <param name="i"></param>
            /// <returns></returns>
            public int[] LinetoIJK(long i)
            {
                i--;
                int[] res = new int[3];
                res[2] = (int)(i / NI / NJ);
                res[1] = (int)((i - res[2] * NI * NJ) / NI);
                res[0] = (int)(i - res[1] * NI - res[2] * NI * NJ);
                return res;
            }

            /// <summary>
            /// забиваем массив NNC1 с конвертацией в IJK из EGRID
            /// </summary>
            /// <param name="NNC"></param>
            public void SetNNC1(int[] NNC)
            {
                for (int i = 0; i < NNC.Length; i++)
                {
                    СNNC tem = new СNNC();
                    tem.I1 = LinetoIJK(NNC[i])[0];
                    tem.J1 = LinetoIJK(NNC[i])[1];
                    tem.K1 = LinetoIJK(NNC[i])[2];
                    NNClist.Add(tem);
                }
            }

            /// <summary>
            /// добавляем массив NNC2 с конвертацией в IJK из EGRID
            /// </summary>
            /// <param name="NNC"></param>
            public void SetNNC2(int[] NNC)
            {
                for (int i = 0; i < NNC.Length; i++)
                {
                    //NNCType lol = NNClist[i];
                    NNClist[i].I2 = LinetoIJK(NNC[i])[0];
                    NNClist[i].J2 = LinetoIJK(NNC[i])[1];
                    NNClist[i].K2 = LinetoIJK(NNC[i])[2];
                }
            }
            /// <summary>
            /// считываем PORV для всех ячеек, не только активных 
            /// </summary>
            /// <param name="PORV"></param>
            public void SetPORV(float[] _PORV)
            {
                this.PORV = new CPorv(_PORV, Storage);
            }

            /// <summary>
            /// Хранилище значений порового объема.
            /// </summary>
            public CPorv PORV;
            public class CPorv
            {
                public CPorv(float[] porv, CStorage storage)
                {
                    Storage = storage;
                    _porv = porv;
                }
                CStorage Storage;
                float[] _porv;
                public float this[int i, int j, int k]
                {
                    get
                    {
                        return _porv[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ];
                    }
                }
            }

            /// <summary>
            /// добавляем массив SetTranNNC из INIT
            /// </summary>
            /// <param name="NNC"></param>
            public void SetTranNNC(float[] NNC)
            {
                for (int i = 0; i < NNC.Length; i++)
                {
                    NNClist[i].TranNNC = NNC[i];
                }

                FullNNCgrid = new List<СNNC>[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult*Storage.GridInfo.NK];

                for (int i = 0; i < NI; i++)
                    for (int j = 0; j < NJ; j++)
                        for (int k = 0; k < Nmult*NK; k++)
                            FullNNCgrid[i, j, k] = new List<СNNC>();

                for (int i = 0; i < NNClist.Count; i++)
                {
                    FullNNCgrid[NNClist[i].I1, NNClist[i].J1, NNClist[i].K1].Add(NNClist[i]);
                    FullNNCgrid[NNClist[i].I2, NNClist[i].J2, NNClist[i].K2].Add(NNClist[i]);
                }

            }

            public List<CStorage.CGridInfo.СNNC>[, ,] FullNNCgrid;
        }
    }
}
