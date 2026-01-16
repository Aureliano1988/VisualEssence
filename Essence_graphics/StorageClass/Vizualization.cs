using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Essence_graphics
{
    public class Vizualization
    {
        CStorage Storage;
        public Vizualization(CStorage storage)
        {
            Storage = storage;
        }
        /// <summary>
        /// Флаг инверсии отрисовки по X
        /// </summary>
        public bool InvertX { get; set; }
        private bool _InvertY = true;
        /// <summary>
        /// Флаг инверсии отрисовки по Y
        /// </summary>
        public bool InvertY
        {
            get { return _InvertY; }
            set { _InvertY = value; }
        }
        /// <summary>
        /// Флаг отрисовки границ ячеек.
        /// </summary>
        public bool IsBordered { get; set; }
        /// <summary>
        /// Флаг установки цвета фона. False - светлый, True - темный.
        /// </summary>
        public bool BlackBack { get; set; }

        #region min-max grid sizes
        public double xmin { get; private set; }
        public double ymin { get; private set; }
        public double zmin { get; private set; }
        public double xmax { get; private set; }
        public double ymax { get; private set; }
        public double zmax { get; private set; }
        #endregion
        /// <summary>
        /// Массив с нормированными значениями текущего свойства и текущего типа карты. Значения [0..1].
        /// </summary>
        public Single[,] MapColor;
        /// <summary>
        /// Массив с нормированными значениями текущего свойства для пересечения. Значения [0..1].
        /// </summary>
        public Single[, ,] InterColor;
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

                if (Storage.IsInitialized) Storage.RecalculateValues();
            }
        }

        private int _CurrentProperty = 0;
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
        }

        private int _CurrentMapType = 0;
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
        }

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
            set { if (value >= 5) _IJRange = value; }
        }

        /// <summary>
        /// Значение центра отрисовки.
        /// </summary>
        public CStorage.tXYZ ViewCenter;

        /// <summary>
        /// Значение текущего смещения отрисовки относительно центра.
        /// </summary>
        public CStorage.tXYZ ViewOffset;
    }
}
