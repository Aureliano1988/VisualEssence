using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OpenTK.Graphics;

namespace Essence_graphics
{
    public class CIntersection
    {
        CStorage Storage;
        public CIntersection(CStorage storage)
        {
            Storage = storage;
        }

        public void makeCurrent()
        {
            if (Storage.Vizualization.Tag == "d")
            {
                Supports.GetColor.min = Storage.Vizualization.CurrentPropertyD._value.Min();
                Supports.GetColor.max = Storage.Vizualization.CurrentPropertyD._value.Max();
            }
            else
            {
                Supports.GetColor.min = Storage.Vizualization.CurrentProperty.Min;
                Supports.GetColor.max = Storage.Vizualization.CurrentProperty.Max;
            }
        }

        public Color4 GetColor(int i, int j, int k)
        {
            return Supports.GetColor.Color(Storage.Cell[i, j, k + (Storage.Vizualization.Nmult-1)*Storage.GridInfo.NK]);
        }
    }
}
