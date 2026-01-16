using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Essence_graphics
{
    public class CVizualization
    {
        CStorage Storage;

        public int Nmult = 1;
        public CVizualization(CStorage storage, Main_Form mf)
        {
            Storage = storage;
            Map = new CMap(Storage, mf);
            Intersection = new CIntersection(Storage);
        }

        /// <summary>
        /// Флаг инверсии отрисовки по X
        /// </summary>
        public bool InvertX
        {
            get { return Properties.Settings.Default.InvertX; }
            set { Properties.Settings.Default.InvertX = value; }
        }
        /// <summary>
        /// Флаг инверсии отрисовки по Y
        /// </summary>
        public bool InvertY
        {
            get { return Properties.Settings.Default.InvertY; }
            set { Properties.Settings.Default.InvertY = value; }
        }
        /// <summary>
        /// Флаг отрисовки границ ячеек.
        /// </summary>
        public bool IsBordered
        {
            get { return Properties.Settings.Default.ShowGridLines; }
            set { Properties.Settings.Default.ShowGridLines = value; }
        }
        /// <summary>
        /// Флаг установки цвета фона. False - светлый, True - темный.
        /// </summary>
        public bool BlackBack
        {
            get { return Properties.Settings.Default.BlackBack; }
            set { Properties.Settings.Default.BlackBack = value; }
        }
        #region min-max grid sizes
        public double xmin { get; set; }
        public double ymin { get; set; }
        public double zmin { get; set; }
        public double xmax { get; set; }
        public double ymax { get; set; }
        public double zmax { get; set; }
        #endregion

        public CMap Map;
        public CIntersection Intersection;
        public string Tag;
        public string PropName;
        /// <summary>
        /// Массив с нормированными значениями текущего свойства и текущего типа карты. Значения [0..1].
        /// </summary>
        //public Single[,] MapColor;
        /// <summary>
        /// Массив с нормированными значениями текущего свойства для пересечения. Значения [0..1].
        /// </summary>
        //public Single[, ,] InterColor;
        public int[] _KRange = new int[2];
        /// <summary>
        /// K-Range
        /// </summary>
        public int[] KRange
        {
            get
            {
                return _KRange;
            }
            set
            {
                if (value[1] < value[0]) { int t = value[0]; value[0] = value[1]; value[1] = t; }
                if (value[0] < 0) value[0] = 0;
                if (value[1] > Storage.GridInfo.NK - 1) value[1] = Storage.GridInfo.NK - 1;
                _KRange = value;
                if (Storage.FilterNum != -1)
                {
                    if (value[0] < Storage.Filters[Storage.FilterNum].k1)
                        value[0] = Storage.Filters[Storage.FilterNum].k1;
                    if (value[0] > Storage.Filters[Storage.FilterNum].k2)
                        value[0] = Storage.Filters[Storage.FilterNum].k2;
                    if (value[1] < Storage.Filters[Storage.FilterNum].k1)
                        value[1] = Storage.Filters[Storage.FilterNum].k1;
                    if (value[1] > Storage.Filters[Storage.FilterNum].k2)
                        value[1] = Storage.Filters[Storage.FilterNum].k2;
                }
                if (Storage.IsInitialized) Storage.Vizualization.Map.Update();
            }
        }

        CStorage.CInitialProperty _CurrentProperty;

        public CStorage.CInitialProperty CurrentProperty
        {
            get { return _CurrentProperty; }
            set { _CurrentProperty = value; } //Map.ResetProperty(); }
        }

        CStorage.CDynamicProperty _CurrentPropertyD;

        public CStorage.CDynamicProperty CurrentPropertyD
        {
            get { return _CurrentPropertyD; }
            set { _CurrentPropertyD = value; } //Map.ResetProperty(); }
        }

        /*private int _CurrentProperty = 0;
        /// <summary>
        /// Поле текущего выбранного свойства.
        /// При изменении обновляет массивы цветовых параметров карты и разреза.
        /// </summary>
        public int CurrentProperty
        {
            get { return _CurrentProperty; }
            set
            {
                if (_CurrentProperty == value) return;
                _CurrentProperty = value;
                //RecalculateValues();
            }
        }*/

        /*private int _CurrentMapType = 0;
        /// <summary>
        /// Поле текущего выбранного типа карты
        /// При изменении обновляет массив цветовых параметров карты.
        /// </summary>
        public int CurrentMapType
        {
            get { return _CurrentMapType; }
            set
            {
                if (_CurrentMapType == value) return;
                _CurrentMapType = value;
                for (int x = 0; x < Storage.GridInfo.NI; x++)
                    for (int y = 0; y < Storage.GridInfo.NJ; y++)
                        MapColor[x, y] = Convert.ToSingle((Storage.Props.Static.Prop[CurrentProperty].Maps[CurrentMapType].Value[x, y] - Storage.Props.Static.Prop[CurrentProperty].Maps[CurrentMapType].Min) / (Storage.Props.Static.Prop[CurrentProperty].Maps[CurrentMapType].Max - Storage.Props.Static.Prop[CurrentProperty].Maps[CurrentMapType].Min));
            }
        }*/

        private double _ZoomMap = 1.05;
        /// <summary>
        /// Значение текущего зума карты.
        /// </summary>
        public double ZoomMap
        {
            get { return _ZoomMap; }
            set { if (value >= 0.01 && value <= 2) _ZoomMap = value; }
        }

        private double _ZoomIntersection = 1.05;
        /// <summary>
        /// Значение текущего зума разреза.
        /// </summary>
        public double ZoomIntersection
        {
            get { return _ZoomIntersection; }
            set { if (value >= 0.05 && value <= 2) _ZoomIntersection = value; }
        }

        private int _IJRange = 10;
        /// <summary>
        /// Радиус в ячейках для отрисовки разрезов
        /// </summary>
        public int IJRange
        {
            get { return _IJRange; }
            set { if (value >= 1) _IJRange = value; }
        }

        /// <summary>
        /// Значение центра отрисовки.
        /// </summary>
        public CStorage.tXYZ ViewCenter = new CStorage.tXYZ();

        /// <summary>
        /// Значение текущего смещения отрисовки относительно центра.
        /// </summary>
        public CStorage.tXYZ ViewOffset = new CStorage.tXYZ();
    }
}
