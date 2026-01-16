using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public class CGrid
        {
            private float[] _coord;
            private float[] _zcorn;
            private int[] _actnum;
            public int NI;
            public int NJ;
            public int NK;
            public int DualPorosity;
            public int Units;

            public void SetCoord(float[] coord)
            {
                _coord = coord;
            }
            public void SetZcorn(float[] zcorn)
            {
                _zcorn = zcorn;
            }
            public void SetActnum(int[] actnum)
            {
                _actnum = actnum;
            }

            public float coord(int i, int j, int k)
            {
                return _coord[i + j * (NI + 1) + k * (NI + 1) * (NJ + 1)];
            }
            public float zcorn(int i, int j, int k)
            {
                return _zcorn[i + j * NI * 2 + k * NI * NJ * 4];
            }
            public float actnum(int i, int j, int k)
            {
                return 0;
            }

            /// <summary>
            /// Возвращает средние размеры ячеек в направлении I. Гео-координаты
            /// </summary>
            public double CellSizeI;
            /// <summary>
            /// Возвращает средние размеры ячеек в направлении J. Гео-координаты
            /// </summary>
            public double CellSizeJ;

            public class CActnum
            {
                public bool isFound = false;
                private byte[] _actnum_ini;
                private byte[] _actnum_ed;
                private CStorage Storage;

                public CActnum(object sender)
                {
                    this.Storage = (CStorage)sender;
                    _actnum_ini = new byte[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];
                    for (int i = 0; i < Storage.GridInfo.NI; i++)
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int k = 0; k < Storage.GridInfo.NK; k++)
                                this[i, j, k] = 1;
                    _actnum_ed = new byte[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];
                    Reset();
                }

                public byte this[int i, int j, int k]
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

                public void Reset()
                {
                    _actnum_ini.CopyTo(_actnum_ed, 0);
                }

                public void CheckNTGPORO()
                {
                    int ntg = -1;
                    int poro = -1;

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
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                                for (int j = 0; j < Storage.GridInfo.NJ; j++)
                                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                                        if (this[i, j, k] == 1)
                                        {
                                            double val = (Storage.Props.Static.Prop[ntg].Value(i, j, k) * Storage.Props.Static.Prop[ntg].Mult[i, j, k] + Storage.Props.Static.Prop[ntg].Add[i, j, k]) * (Storage.Props.Static.Prop[poro].Value(i, j, k) * Storage.Props.Static.Prop[poro].Mult[i, j, k] + Storage.Props.Static.Prop[poro].Add[i, j, k]);
                                            if (val == 0)
                                                this[i, j, k] = 0;
                                        }
                        }
                        else
                        {
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                                for (int j = 0; j < Storage.GridInfo.NJ; j++)
                                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                                        if (this[i, j, k] == 1)
                                        {
                                            double val = (Storage.Props.Static.Prop[ntg].Value(i, j, k)) * (Storage.Props.Static.Prop[poro].Value(i, j, k));
                                            if (val == 0)
                                                this[i, j, k] = 0;
                                        }
                        }
                }
            }
        }
    }
}
