using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public class CProps
        {
            public CProps()
            {
                Static = new CStatic();
                Dynamic = new CDynamic();
                Created = new CCreated();
            }

            public CStatic Static;
            public class CStatic
            {
                public CStatic()
                {
                    Prop = new List<CInitialProperty>();
                    PropN = new Dictionary<string, CInitialProperty>();
                }
                public Dictionary<string, CInitialProperty> PropN;
                public List<CInitialProperty> Prop;
            }

            public CDynamic Dynamic;
            public class CDynamic
            {
                /// <summary>
                /// Вспомогательный массив для перевода полной нотации в сокращенный вид
                /// </summary>
                public long[] FullToShortNotation;

                public List<CStep> Step = new List<CStep>();

                public class CStep
                {
                    public DateTime Date;
                    public List<CDynamicProperty> Prop = new List<CDynamicProperty>();
                    public Dictionary<string, CDynamicProperty> PropN = new Dictionary<string, CDynamicProperty>();
                    public bool Contain(string key)
                    {
                        foreach (CDynamicProperty pr in Prop)
                            if (pr.Name == key)
                                return true;
                        return false;
                    }
                }
            }

            public CCreated Created;
            public class CCreated
            {
                public Dictionary<string, CInitialProperty> PropN;
                public List<CInitialProperty> Prop;
                public CCreated()
                {
                    Prop = new List<CInitialProperty>();
                    PropN = new Dictionary<string, CInitialProperty>();
                }
            }
        }

        public class CInitialProperty
        {
            CStorage Storage = null;
            #region конструкторы
            public CInitialProperty(string name, float[] array, CStorage storage, bool IsLoad)
            {
                _Name = name;
                Storage = storage;
                MapBorders = new Borders();
                
                Mult = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult*Storage.GridInfo.NK];
                Add = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                _Value = new float[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                Parallel.For(0, Storage.GridInfo.Nmult * Storage.GridInfo.NK, k =>
                    {
                        for (int j = 0; j < Storage.GridInfo.NJ; j++)
                            for (int i = 0; i < Storage.GridInfo.NI; i++)
                            {
                                Mult[i, j, k] = 1;
                            }
                    });

                if (Storage.GridInfo.actnum.actnumIndexes.Count != array.Length)
                {
                    MessageBox.Show("Grid is not coordinated with current model.");
                }

                for (int i = 0; i < Math.Min(Storage.GridInfo.actnum.actnumIndexes.Count, array.Count()); i++)
                {
                    SetValue(Storage.GridInfo.actnum.actnumIndexes[i].i, Storage.GridInfo.actnum.actnumIndexes[i].j, Storage.GridInfo.actnum.actnumIndexes[i].k, array[i]);
                    //this.Mult[Storage.GridInfo.actnum.actnumIndexes[i].i, Storage.GridInfo.actnum.actnumIndexes[i].j, Storage.GridInfo.actnum.actnumIndexes[i].k] = 1;
                    if (array[i] > Max) Max = array[i];
                    if (array[i] < Min) Min = array[i];
                }
                if (Max == Min) Min = Min * 0.99f;
                if (!IsLoad)
                    Storage.Props.Static.PropN.Add(name, this);
            }
            public CInitialProperty(string name, float[, ,] array, CStorage storage, bool IsLoad)
            {
                _Name = name;
                Storage = storage;
                MapBorders = new Borders();
                Mult = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                Add = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                _Value = new float[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                Parallel.For(0, Storage.GridInfo.Nmult * Storage.GridInfo.NK, k =>
                {
                    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        for (int i = 0; i < Storage.GridInfo.NI; i++)
                        {
                            Mult[i, j, k] = 1;
                            _Value[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] = array[i, j, k];
                            if (array[i, j, k] > Max) Max = array[i, j, k];
                            if (array[i, j, k] < Min) Min = array[i, j, k];
                        }
                });

                if (Max == Min) Min = Min * 0.99f;
                if (!IsLoad)
                    Storage.Props.Static.PropN.Add(name, this);
            }
            public CInitialProperty(string name, int[] array, CStorage storage)
            {
                _Name = name;
                Storage = storage;
                MapBorders = new Borders();
                Mult = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                Add = new float[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                _Value = new float[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.Nmult * Storage.GridInfo.NK];
                for (int i = 0; i < array.Length; i++)
                {
                    SetValue(Storage.GridInfo.actnum.actnumIndexes[i].i, Storage.GridInfo.actnum.actnumIndexes[i].j, Storage.GridInfo.actnum.actnumIndexes[i].k, array[i]);
                    this.Mult[Storage.GridInfo.actnum.actnumIndexes[i].i, Storage.GridInfo.actnum.actnumIndexes[i].j, Storage.GridInfo.actnum.actnumIndexes[i].k] = 1;
                    if (array[i] > Max) Max = array[i];
                    if (array[i] < Min) Min = array[i];
                }
                if (Max == Min) Min = Min * 0.99f;
                Storage.Props.Static.PropN.Add(name, this);
            }
            #endregion
            string _Name;
            /// <summary>
            /// Имя содержащегося свойства.
            /// </summary>
            public string Name { get { return _Name; } }
            float[] _Value;
            /// <summary>
            /// Возвращает значение свойства
            /// </summary>
            public float Value(int i, int j, int k)
            {
                if (!Storage.Edited)
                    return _Value[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ];
                else
                    if (!Name.Contains("NUM"))
                        return _Value[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] * Mult[i, j, k] + Add[i, j, k];
                    else
                        return (float)Math.Round(_Value[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] * Mult[i, j, k] + Add[i, j, k],0);
            }
            void SetValue(int i, int j, int k, float value)
            {
                _Value[i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ] = value;
            }

            /// <summary>
            /// Массив модификаторов-множителей
            /// </summary>
            public float[, ,] Mult;
            /// <summary>
            /// Массив модификаторов-слагаемых
            /// </summary>
            public float[, ,] Add;

            /// <summary>
            /// Минимальное значение свойства
            /// </summary>
            public float Min
            {
                get { return Storage.Edited ? _Min_ed : _Min_ini; }
                set { if (Storage.Edited) _Min_ed = value; else _Min_ini = value; }
            }
            float _Min_ini = float.MaxValue;
            float _Min_ed = float.MaxValue;

            /// <summary>
            /// Максимальное значение свойства
            /// </summary>
            public float Max
            {
                get { return Storage.Edited ? _Max_ed : _Max_ini; }
                set { if (Storage.Edited) _Max_ed = value; else _Max_ini = value; }
            }
            float _Max_ini = float.MinValue;
            float _Max_ed = float.MinValue;

            public void MinMaxReset()
            {
                _Min_ed = _Min_ini;
                _Max_ed = _Max_ini;
            }

            public void SetValuesByCoarse()
            {
                float[] groupValue = new float[Storage.GridInfo.Coarse.CoarseGroups.Count];
                Parallel.For(0, Storage.GridInfo.Coarse.CoarseGroups.Count, i =>
                    {
                        groupValue[i] = 0;
                        foreach (CStorage.CGridInfo.CActnum.tIJK ijk in Storage.GridInfo.Coarse.CoarseGroups[i])
                        {
                            if (Value(ijk.i, ijk.j, ijk.k) > 0)
                            {
                                groupValue[i] = Value(ijk.i, ijk.j, ijk.k);
                                break;
                            }
                        }
                    });
                Parallel.For(0, Storage.GridInfo.Coarse.CoarseGroups.Count, ii =>
                {
                    foreach (CStorage.CGridInfo.CActnum.tIJK cell in Storage.GridInfo.Coarse.CoarseGroups[ii])
                    {
                        if (Value(cell.i, cell.j, cell.k) == 0)
                        {
                            _Value[cell.i + cell.j * Storage.GridInfo.NI + cell.k * Storage.GridInfo.NI * Storage.GridInfo.NJ] = groupValue[ii];
                        }
                    }
                });
            }

            public Borders MapBorders;

            public class Borders : List<MapBorder>
            {
                public int Contains(CMap.Type Type)
                {
                    for (int i = 0; i < this.Count; i++)
                    {
                        if (this[i].MapType == Type)
                            return i;
                    }
                    return -1;
                }
            }

            public class MapBorder
            {
                public float min = float.MinValue;
                public float max = float.MaxValue;
                public float DefMin = float.MinValue;
                public float DefMax = float.MaxValue;

                public CMap.Type MapType = CMap.Type.Average;
                public MapBorder(float Min, float Max, float DMin, float DMax, CMap.Type Type)
                {
                    min = Min;
                    max = Max;
                    DefMin = DMin;
                    DefMax = DMax;
                    MapType = Type;
                }
            }
        }
    }
}
