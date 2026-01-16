using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essence_graphics
{
    public class CGridFilter
    {
        CStorage storage;
        /// <summary>
        /// Индекс грида.
        /// </summary>
        public int grid = 3;
        /// <summary>
        /// Тэг грида. i - input; o - output, d - dynamic, g - geometry
        /// </summary>
        public string tag = "g";
        public float value;
        public bool IsDefined = false;
        public bool[, ,] Filter;
        public string Cond = "=";
        public int k1 = 1000, k2 = 0;

        public CGridFilter(CStorage Storage)
        {
            storage = Storage;
        }

        bool IsFiltered(int i, int j, int k)
        {
            float val = 0;

            #region Determine the value
            switch (tag)
            {
                case "i":
                    val = storage.Props.Static.Prop[grid].Value(i, j, k);
                    break;
                case "o":
                    val = storage.Props.Static.Prop[grid].Value(i, j, k) * storage.Props.Static.Prop[grid].Mult[i, j, k] + storage.Props.Static.Prop[grid].Add[i, j, k];
                    break;
                case "d":
                    val = storage.Props.Dynamic.Step[storage.MF.trackBar1.Value].Prop[grid].Value(i, j, k);
                    break;
                case "g":
                    switch (grid)
                    {
                        case 1:
                            val = i;
                            break;
                        case 2:
                            val = j;
                            break;
                        case 3:
                            val = k;
                            break;
                    }
                    break;
            }
            #endregion

            switch (Cond)
            {
                case "=":
                    return val == value;
                case "<":
                    return val < value;
                case "<=":
                    return val <= value;
                case ">":
                    return val > value;
                case ">=":
                    return val >= value;
                case "<>":
                    return val != value;
                default:
                    return true;
            }
        }

        public void Define()
        {
            k1 = 1000;
            k2 = 0;
            Filter = new bool[storage.GridInfo.NI, storage.GridInfo.NJ, storage.GridInfo.NK];
            Parallel.For(0, storage.GridInfo.NI - 1, i =>
                {
                    for (int j = 0; j < storage.GridInfo.NJ; j++)
                        for (int k = 0; k < storage.GridInfo.NK; k++)
                        {
                            Filter[i, j, k] = IsFiltered(i, j, k);
                            if (Filter[i, j, k])
                            {
                                k1 = Math.Min(k1, k);
                                k2 = Math.Max(k2, k);
                            }
                        }
                });
            k1 = (k1 == 1000) ? 0 : k1;
            k2 = (k2 == 0) ? storage.GridInfo.NK - 1 : k2;
            IsDefined = true;
        }
    }

    public class CFilters
    {
        CStorage storage;
        public List<CGridFilter> filters;
        public bool[, ,] Filtered;
        public bool IsDefined = false;
        public string Name;
        public int k1 = 1000, k2 = 0;

        public CFilters(CStorage Storage)
        {
            storage = Storage;
            Filtered = new bool[storage.GridInfo.NI, storage.GridInfo.NJ, storage.GridInfo.NK];
        }

        public void Define()
        {
            k1 = 1000;
            k2 = 0;
            Filtered = new bool[storage.GridInfo.NI, storage.GridInfo.NJ, storage.GridInfo.NK];
            foreach (CGridFilter gf in filters)
            {
                if (!gf.IsDefined)
                    gf.Define();
            }
            Parallel.For(0, storage.GridInfo.NI - 1, i =>
                {
                    for (int j = 0; j < storage.GridInfo.NJ; j++)
                        for (int k = 0; k < storage.GridInfo.NK; k++)
                        {
                            Filtered[i, j, k] = true;
                            foreach (CGridFilter gf in filters)
                            {
                                Filtered[i, j, k] = Filtered[i, j, k] && gf.Filter[i, j, k];
                                if (!Filtered[i, j, k])
                                    break;
                                else
                                {
                                    k1 = Math.Min(k1, k);
                                    k2 = Math.Max(k2, k);
                                }
                            }
                        }
                });
            IsDefined = true;
            k1 = (k1 == 1000) ? 0 : k1;
            k2 = (k2 == 0) ? storage.GridInfo.NK - 1 : k2;
        }
    }
}
