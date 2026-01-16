using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class CCutValues
        {
            CStorage Storage;
            public CCutValues(CStorage storage)
            {
                Storage = storage;
            }

            public float Min;
            public float Max;
            public CStorage.CInitialProperty prop;

            public void Process()
            {
                bool prevEd = Storage.Edited;
                Storage.Edited = true;

                Parallel.For(0, Storage.GridInfo.NI, i =>
                {
                    //for (int i=0;i<Storage.GridInfo.NI;i++)
                    for (int j = 0; j < Storage.GridInfo.NJ; j++)
                        for (int k = (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK; k < Storage.GridInfo.NK+ (Storage.Vizualization.Nmult - 1) * Storage.GridInfo.NK; k++)
                            if (Storage.GridInfo.actnum[i, j, k] == 1)
                            {
                                float temp = prop.Value(i, j, k);
                                if (temp > Max) { prop.Mult[i, j, k] = 0; prop.Add[i, j, k] = Max; }
                                if (temp < Min) { prop.Mult[i, j, k] = 0; prop.Add[i, j, k] = Min; }
                            }
                });

                Storage.Edited = prevEd;
            }
        }
    }
}
