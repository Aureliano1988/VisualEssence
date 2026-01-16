using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essence_graphics.StorageClass
{

    public class WellPair
    {
        CStorage storage;

        public List<Pair> Wells = new List<Pair>();

        public class Pair
        {
            public string prod;
            public string inj;

            public Pair(string well1, string well2)
            {
                prod = well1;
                inj = well2;
            }

            public Pair()
            {
                prod = "";
                inj = "";
            }
        }

        public WellPair(CStorage Storage)
        {
            storage = Storage;
        }

        public void DetermineWellsPair(int step)
        {
            Wells.Clear();
            Parallel.For(0, storage.Streamlines.Lines.Count, i =>
            {
                CStorage.CStreamline.CLine line = storage.Streamlines.Lines[i];

                foreach (CStorage.CWell well in storage.WellsByStep[step].Wells)
                {
                    if (well.Type == 1)
                        continue;
                    int num = well.ContainConnection(line.Points[line.Points.Count - 1].Index.i, line.Points[line.Points.Count - 1].Index.j, line.Points[line.Points.Count - 1].Index.k);
                    if (num != -1 && well.Connections[num].Open)
                    {
                        line.EndingWellName = well.Name;
                        break;
                    }
                }
                if (line.EndingWellName == null)
                    line.EndingWellName = "res";
            });
        }
    }
}
