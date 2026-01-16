using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public class CDynamicProperty
        {
            CStorage Storage;
            public CDynamicProperty(string name, int step, float[] array, CStorage storage)
            {
                _value = array;
                Name = name;
                Storage = storage;
                if (!Storage.Props.Dynamic.Step[step].Contain(name))
                    Storage.Props.Dynamic.Step[step].PropN.Add(name, this);
            }
            public void SetValue(float[] array)
            {
                _value = array;
            }
            public float[] _value;
            public readonly string Name;

            public float Value(int i, int j, int k)
            {
                long num = i + j * Storage.GridInfo.NI + k * Storage.GridInfo.NI * Storage.GridInfo.NJ;

                if (num >= Storage.Props.Dynamic.FullToShortNotation.Length)
                    return 0f;

                if (Storage.Props.Dynamic.FullToShortNotation[num] != -1)
                {
                    long numer = Storage.Props.Dynamic.FullToShortNotation[num];
                    if (numer >= _value.Length)
                        return 0f;
                    else
                        return _value[numer];
                }
                else
                    return 0f;
            }

            public void SetValuesByCoarse()
            {
                float[] groupValue = new float[Storage.GridInfo.Coarse.CoarseGroups.Count];
                Parallel.For(0, Storage.GridInfo.Coarse.CoarseGroups.Count, i =>
                {
                    groupValue[i] = 0;
                    foreach (CStorage.CGridInfo.CActnum.tIJK ijk in Storage.GridInfo.Coarse.CoarseGroups[i])
                    {
                        int num = ijk.i + ijk.j * Storage.GridInfo.NI + ijk.k * Storage.GridInfo.NI * Storage.GridInfo.NJ;
                        if (_value[num] > 0)
                        {
                            groupValue[i] = _value[num];
                            break;
                        }
                    }
                });
                Parallel.For(0, Storage.GridInfo.Coarse.CoarseGroups.Count, ii =>
                {
                    foreach (CStorage.CGridInfo.CActnum.tIJK cell in Storage.GridInfo.Coarse.CoarseGroups[ii])
                    {
                        _value[cell.i + cell.j * Storage.GridInfo.NI + cell.k * Storage.GridInfo.NI * Storage.GridInfo.NJ] = groupValue[ii];
                    }
                });
            }
        }
    }
}
