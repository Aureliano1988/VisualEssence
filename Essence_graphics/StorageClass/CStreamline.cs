using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Drawing;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public partial class CStreamline
        {
            CStorage Storage;
            StorageClass.WellPair Pairs;

            public CStreamline(CStorage storage)
            {
                Storage = storage;
                Pairs = new StorageClass.WellPair(Storage);
            }
            public double Density = 1.0d, leps = 0.01d, MaxTOF = 10000d;
            public int method = 2;
            public List<CLine> Lines = new List<CLine>();
            public class CLine
            {
                public CLine(string StartingWell)
                {
                    StartingWellName = StartingWell;
                }

                public readonly string StartingWellName;
                public string EndingWellName;
                public double Rate;
                public double sTOF;
                public double rsTOF;
                public System.Drawing.Color color = Color.White;

                public List<CPoint> Points = new List<CPoint>();
                public class CPoint
                {
                    public CPoint(int i, int j, int k, double x, double y, double z)
                    {
                        Index = new SIndex(i, j, k);
                        Coords = new SCoords(x, y, z);
                        TOF = 1;
                        rTOF = 1;
                    }

                    public SIndex Index;
                    public SCoords Coords;
                    public double TOF;
                    public double rTOF;

                    public struct SIndex
                    {
                        public SIndex(int I, int J, int K)
                        {
                            this.i = I; this.j = J; this.k = K;
                        }
                        public readonly int i, j, k;
                    }
                    public struct SCoords
                    {
                        public SCoords(double A, double B, double C)
                        {
                            this.a = A; this.b = B; this.c = C;
                        }
                        public readonly double a, b, c;
                    }
                }
            }

            public void GetAqu(FileStructure FS)
            {
                string path = FS.Name.Substring(0, FS.Name.Length - 4) + "INIT";
                BinReaders br = new BinReaders();
                br.ReadINIT(path, Storage, FS);
            }

            public void GenInitialState()
            {

                foreach (CStorage.CWell well in Storage.Wells)
                {
                    if (well.Type == 1)
                    {
                        foreach (CStorage.CWell.Connection con in well.Connections)
                        {
                            if (con.Open)
                            {
                                CStorage.CDynamicProperty liqI = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN["FLOLIQI+"];
                                CStorage.CDynamicProperty liqJ = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN["FLOLIQJ+"];
                                CStorage.CDynamicProperty liqK = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN["FLOLIQK+"];
                                double Rate = 0;
                                double RateSum = 0;
                                double iPlus = liqI.Value(con.I, con.J, con.K), iMinus = con.I > 0 ? liqI.Value(con.I - 1, con.J, con.K) : 0;
                                double jPlus = liqJ.Value(con.I, con.J, con.K), jMinus = con.J > 0 ? liqJ.Value(con.I, con.J - 1, con.K) : 0;
                                double kPlus = liqK.Value(con.I, con.J, con.K), kMinus = con.K > 0 ? liqK.Value(con.I, con.J, con.K - 1) : 0;

                                Rate = -iPlus - jPlus - kPlus + iMinus + jMinus + kMinus;
                                RateSum = -Math.Min(iPlus, 0) - Math.Min(jPlus, 0) - Math.Min(kPlus, 0) + Math.Max(iMinus, 0) + Math.Max(jMinus, 0) + Math.Max(kMinus, 0);

                                #region Spawn Initial points
                                if (iPlus < 0) // поток I+ входящий
                                {
                                    int linesNum = (int)Math.Round(Math.Sqrt(Math.Abs(iPlus) / (Density)));
                                    for (int i = 0; i < linesNum; i++)
                                        for (int j = 0; j < linesNum; j++)
                                        {
                                            Lines.Add(new CLine(well.Name));
                                            Lines.Last<CLine>().Points.Add(new CLine.CPoint(con.I + 1, con.J, con.K, 0f,
                                               (double)((i + 0.5) / (linesNum)), (double)((j + 0.5) / (linesNum))));
                                            Lines.Last<CLine>().Rate = iPlus / linesNum / linesNum;
                                        }
                                }

                                if (iMinus > 0) // поток I- выходящий
                                {
                                    int linesNum = (int)Math.Round(Math.Sqrt(Math.Abs(iMinus) / (Density)));
                                    for (int i = 0; i < linesNum; i++)
                                        for (int j = 0; j < linesNum; j++)
                                        {
                                            Lines.Add(new CLine(well.Name));
                                            Lines.Last<CLine>().Points.Add(new CLine.CPoint(con.I - 1, con.J, con.K, 1f,
                                               (double)((i + 0.5) / (linesNum)), (double)((j + 0.5) / (linesNum))));
                                            Lines.Last<CLine>().Rate = iMinus / linesNum / linesNum;
                                        }
                                }

                                if (jPlus < 0) // поток J+ входящий
                                {
                                    int linesNum = (int)Math.Round(Math.Sqrt(Math.Abs(jPlus) / (Density)));
                                    for (int i = 0; i < linesNum; i++)
                                        for (int j = 0; j < linesNum; j++)
                                        {
                                            Lines.Add(new CLine(well.Name));
                                            Lines.Last<CLine>().Points.Add(new CLine.CPoint(con.I, con.J + 1, con.K,
                                                (double)((i + 0.5) / (linesNum)), 0f, (double)((j + 0.5) / (linesNum))));
                                            Lines.Last<CLine>().Rate = jPlus / linesNum / linesNum;
                                        }
                                }

                                if (jMinus > 0) // поток J- выходящий
                                {
                                    int linesNum = (int)Math.Round(Math.Sqrt(Math.Abs(jMinus) / (Density)));
                                    for (int i = 0; i < linesNum; i++)
                                        for (int j = 0; j < linesNum; j++)
                                        {
                                            Lines.Add(new CLine(well.Name));
                                            Lines.Last<CLine>().Points.Add(new CLine.CPoint(con.I, con.J - 1, con.K,
                                                (double)((i + 0.5) / (linesNum)), 1f, (double)((j + 0.5) / (linesNum))));
                                            Lines.Last<CLine>().Rate = jMinus / linesNum / linesNum;
                                        }
                                }

                                if (kPlus < 0) // поток K+ входящий
                                {
                                    int linesNum = (int)Math.Round(Math.Sqrt(Math.Abs(kPlus) / (Density)));
                                    for (int i = 0; i < linesNum; i++)
                                        for (int j = 0; j < linesNum; j++)
                                        {
                                            Lines.Add(new CLine(well.Name));
                                            Lines.Last<CLine>().Points.Add(new CLine.CPoint(con.I, con.J, con.K + 1, (double)((j + 0.5) / (linesNum)),
                                                (double)((i + 0.5) / (linesNum)), 0f));
                                            Lines.Last<CLine>().Rate = kPlus / linesNum / linesNum;
                                        }
                                }

                                if (kMinus > 0) // поток K- выходящий
                                {
                                    int linesNum = (int)Math.Round(Math.Sqrt(Math.Abs(kMinus) / (Density)));
                                    for (int i = 0; i < linesNum; i++)
                                        for (int j = 0; j < linesNum; j++)
                                        {
                                            Lines.Add(new CLine(well.Name));
                                            Lines.Last<CLine>().Points.Add(new CLine.CPoint(con.I, con.J, con.K - 1, (double)((j + 0.5) / (linesNum)),
                                             (double)((i + 0.5) / (linesNum)), 1f));
                                            Lines.Last<CLine>().Rate = kMinus / linesNum / linesNum;
                                        }
                                }
                                #endregion
                            }
                        }

                    }
                }
            }

            public void TraceAll()
            {
                CStorage.CDynamicProperty liqI = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN["FLOLIQI+"];
                CStorage.CDynamicProperty liqJ = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN["FLOLIQJ+"];
                CStorage.CDynamicProperty liqK = Storage.Props.Dynamic.Step[Storage.MF.comboBox1.SelectedIndex].PropN["FLOLIQK+"];
                //StreamWriter sw = new StreamWriter(new FileStream("info.txt", FileMode.Create, FileAccess.Write));
                //sw.WriteLine("lastPoint.Index.i lastPoint.Index.j lastPoint.Index.k Storage.GridInfo.FullNNCgrid.Count iPlus iMinus jPlus jMinus kPlus kMinus NNCrate nnc.I1 nnc.I2 nnc.J1 nnc.J2 nnc.K1 nnc.K2 iPlus iMinus jPlus jMinus kPlus kMinus");

                int neg_count = 0;
                int up_to_flow = 0;
                int by_NNC = 0;
                DateTime start = DateTime.Now;
                # region lines
                //for (int iii = 0; iii < Lines.Count; iii++)
                Parallel.For(0, Lines.Count, iii =>
                {
                    #region Переменные
                    CLine line = Lines[iii];
                    double[] T = new double[6];
                    double ca, cb, cy; // дельта потоков
                    double a, b, y; // аль бета гамма
                    double RateSum = 1;
                    int NextIndex = 0;
                    #endregion
                    do
                    {
                        CStreamline.CLine.CPoint lastPoint = line.Points[line.Points.Count - 1];

                        # region points
                        //if (line.Points.Count > 10) break;

                        //iMinus>0 - отток 
                        //iPlus >0 - приток
                        double iPlus = -liqI.Value(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k);
                        double iMinus = lastPoint.Index.i > 0 ? -liqI.Value(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k) : 0;

                        double jPlus = -liqJ.Value(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k);
                        double jMinus = lastPoint.Index.j > 0 ? -liqJ.Value(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k) : 0;

                        double kPlus = -liqK.Value(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k);
                        double kMinus = lastPoint.Index.k > 0 ? -liqK.Value(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k - 1) : 0;

                        # region NNC
                        if (Storage.GridInfo.FullNNCgrid != null)
                            if (Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k].Count > 0)
                            {
                                //string xx = (lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k].Count + " " + iPlus + " " + iMinus + " " + jPlus + " " + jMinus + " " + kPlus + " " + kMinus);
                                foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                {
                                    if (nnc.nextI1 == -999)
                                    {
                                        nnc.CommonEdges(Storage);
                                        //sw.WriteLine("NNC1: " + (1 + nnc.I1) + " " + (1 + nnc.J1) + " " + (1 + nnc.K1) + "; NNC2:" + (1 + nnc.I2) + " " + (1 + nnc.J2) + " " + (1 + nnc.K2) + "; index1:" + nnc.nextI1 + "; index2:" + nnc.nextI2);
                                    }
                                    if (nnc.nextI1 >= 0) // teleport?
                                    {
                                        double NNCrate = 0;

                                        if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k) // NNC1
                                        {
                                            NNCrate = nnc.FLOLIQN;
                                            switch (nnc.nextI1)
                                            {
                                                case 0:
                                                    iMinus += NNCrate;
                                                    break;
                                                case 1:
                                                    iPlus -= NNCrate;
                                                    break;
                                                case 2:
                                                    jMinus += NNCrate;
                                                    break;
                                                case 3:
                                                    jPlus -= NNCrate;
                                                    break;
                                                case 4:
                                                    kMinus += NNCrate;
                                                    break;
                                                case 5:
                                                    kPlus -= NNCrate;
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            NNCrate = -nnc.FLOLIQN;
                                            switch (nnc.nextI2)
                                            {
                                                case 0:
                                                    iMinus += NNCrate;
                                                    break;
                                                case 1:
                                                    iPlus -= NNCrate;
                                                    break;
                                                case 2:
                                                    jMinus += NNCrate;
                                                    break;
                                                case 3:
                                                    jPlus -= NNCrate;
                                                    break;
                                                case 4:
                                                    kMinus += NNCrate;
                                                    break;
                                                case 5:
                                                    kPlus -= NNCrate;
                                                    break;
                                            }
                                        }

                                    }
                                }
                            };
                        #endregion

                        double eps = leps * Density;

                        RateSum = -Math.Min(iPlus, 0) - Math.Min(jPlus, 0) - Math.Min(kPlus, 0) + Math.Max(iMinus, 0) + Math.Max(jMinus, 0) + Math.Max(kMinus, 0);
                        if (RateSum <= eps) break;

                        ca = iPlus - iMinus; cb = jPlus - jMinus; cy = kPlus - kMinus;
                        if (Math.Abs(ca) < double.Epsilon) ca = 0;
                        if (Math.Abs(cb) < double.Epsilon) cb = 0;
                        if (Math.Abs(cy) < double.Epsilon) cy = 0;

                        #region TOF
                        T[0] = iMinus == 0 ? -1 : getT(iMinus, 0, lastPoint.Coords.a, ca);
                        T[1] = iPlus == 0 ? -1 : getT(iMinus, 1, lastPoint.Coords.a, ca);
                        T[2] = jMinus == 0 ? -1 : getT(jMinus, 0, lastPoint.Coords.b, cb);
                        T[3] = jPlus == 0 ? -1 : getT(jMinus, 1, lastPoint.Coords.b, cb);
                        T[4] = kMinus == 0 ? -1 : getT(kMinus, 0, lastPoint.Coords.c, cy);
                        T[5] = kPlus == 0 ? -1 : getT(kMinus, 1, lastPoint.Coords.c, cy);

                        byte counter = 0;
                        for (int i = 0; i < 6; i++)
                            if (T[i] == 0) counter++;

                        double Te;
                        if (counter > 1)
                        {
                            Te = 0;
                            int skip = 0;
                            if (lastPoint.Coords.a == 0) skip = 0;
                            if (lastPoint.Coords.a == 1) skip = 1;
                            if (lastPoint.Coords.b == 0) skip = 2;
                            if (lastPoint.Coords.b == 1) skip = 3;
                            if (lastPoint.Coords.c == 0) skip = 4;
                            if (lastPoint.Coords.c == 1) skip = 5;

                            for (int i = 0; i < 6; i++)
                            {
                                if (i != skip & T[i] == 0) NextIndex = i;
                            }
                        }
                        else
                        {
                            Te = minPos(T, ref NextIndex);
                            if (Te <= 0) break;
                        }

                        if (Te > 10000) break;

                        lastPoint.TOF = Te;
                        line.sTOF = line.sTOF + lastPoint.TOF;

                        double degA = (Math.Abs(ca * Te) < 0.001) ? Te : ((Math.Exp(ca * Te) - 1) / ca);
                        double degB = (Math.Abs(cb * Te) < 0.001) ? Te : ((Math.Exp(cb * Te) - 1) / cb);
                        double degC = (Math.Abs(cy * Te) < 0.001) ? Te : ((Math.Exp(cy * Te) - 1) / cy);

                        a = (double)(lastPoint.Coords.a + (iMinus + lastPoint.Coords.a * ca) * degA);
                        b = (double)(lastPoint.Coords.b + (jMinus + lastPoint.Coords.b * cb) * degB);
                        y = (double)(lastPoint.Coords.c + (kMinus + lastPoint.Coords.c * cy) * degC);



                        //if (double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(y))
                        //{
                        //    int xsd = 0;
                        //    xsd++;
                        //}

                        a = (Math.Abs(a) < 0.01d) ? 0.01d : a;
                        b = (Math.Abs(b) < 0.01d) ? 0.01d : b;
                        y = (Math.Abs(y) < 0.01d) ? 0.01d : y;

                        a = (Math.Abs(a - 1) < 0.01d) ? 0.99d : a;
                        b = (Math.Abs(b - 1) < 0.01d) ? 0.99d : b;
                        y = (Math.Abs(y - 1) < 0.01d) ? 0.99d : y;

                        if (a > 1 || a < 0 || b > 1 || b < 0 || y > 1 || y < 0)
                        {
                            int xsd = 0;
                            xsd++;
                        }

                        lastPoint.rTOF = getTau4(lastPoint, lastPoint.TOF, iMinus, jMinus, kMinus, ca, cb, cy) * Storage.Props.Static.PropN["PORO"].Value(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k);

                        if (lastPoint.rTOF < 0 || double.IsNaN(lastPoint.rTOF))
                        {
                            //fail = true;
                            //sw.WriteLine("TOF- " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + lastPoint.TOF + " " + lastPoint.rTOF + " " + ca + " " + cb + " " + cy);
                            neg_count++;
                            break;
                        }


                        line.rsTOF += lastPoint.rTOF;

                        if (line.rsTOF > MaxTOF) break;
                        #endregion

                        #region Прорисовка линий тока
                        if (Storage.GridInfo.FullNNCgrid != null)
                            if (Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k].Count == 0)
                            {
                                double[] xyz = new double[3];
                                double[] aby = new double[3];
                                switch (NextIndex)
                                # region switch  if no NNC
                                {
                                    case 0:
                                        xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 0, b, y);
                                        aby = GetABC(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, xyz, NextIndex);
                                        if (aby.Min() >= 0 && aby.Max() <= 1)
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                        }
                                        else
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, 1, b, y));
                                            //sw.WriteLine("NoNNC " + 0 + " " + b + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                        }
                                        break;
                                    case 1:
                                        xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 1, b, y);
                                        aby = GetABC(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, xyz, NextIndex);
                                        if (aby.Min() >= 0 && aby.Max() <= 1)
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                        }
                                        else
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, 0, b, y));
                                            //sw.WriteLine("NoNNC " + 1 + " " + b + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                        }
                                        break;
                                    case 2:
                                        xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 0, y);
                                        aby = GetABC(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, xyz, NextIndex);
                                        if (aby.Min() >= 0 && aby.Max() <= 1)
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                        }
                                        else
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, a, 1, y));
                                            //sw.WriteLine("NoNNC " + a + " " + 0 + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                        }
                                        break;
                                    case 3:
                                        xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 1, y);
                                        aby = GetABC(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, xyz, NextIndex);
                                        if (aby.Min() >= 0 && aby.Max() <= 1)
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                        }
                                        else
                                        {
                                            line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, a, 0, y));
                                            //sw.WriteLine("NoNNC " + a + " " + 1 + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                        }
                                        break;
                                    case 4:
                                        line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k - 1, a, b, 1));
                                        break;
                                    case 5:
                                        line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k + 1, a, b, 0));
                                        break;
                                }
                            }
                                # endregion switch
                            else
                            {
                                # region switch if NNC
                                double[] aby = null;
                                bool done = false;
                                switch (NextIndex)
                                {
                                    case 0: // выход влево (по I-)
                                        #region выход влево
                                        a = 0;
                                        foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                        {
                                            if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k) //мы в первой ячейке
                                            {
                                                if (NextIndex == nnc.nextI1) // направление NNC в сторону I-
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 0, b, y);
                                                    if (OnEdge(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                            //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                            //{
                                                            line.Points.Add(new CLine.CPoint(nnc.I2, nnc.J2, nnc.K2, aby[0], aby[1], aby[2]));
                                                        //line.color = Color.Black;
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I2 + " " + nnc.J2 + " " + nnc.K2);
                                                        done = true;
                                                        by_NNC++;
                                                        break;
                                                    }
                                                }
                                            }
                                            else //мы во второй ячейке
                                            {
                                                if (NextIndex == nnc.nextI2) // направление NNC в сторону I+
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 0, b, y);
                                                    if (OnEdge(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                            //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                            //{
                                                            line.Points.Add(new CLine.CPoint(nnc.I1, nnc.J1, nnc.K1, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I1 + " " + nnc.J1 + " " + nnc.K1);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                    //else
                                                    //sw.WriteLine(nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1));
                                                }
                                            }
                                        }

                                        if (!done)
                                        {
                                            double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 0, b, y);
                                            aby = GetABC(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, xyz, NextIndex);
                                            if (aby.Min() >= 0 && aby.Max() <= 1)
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                            }
                                            else
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, 1, b, y));
                                                //sw.WriteLine("NNC " + a + " " + b + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                            }
                                            up_to_flow++;
                                            //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                        }
                                        break;
                                        #endregion

                                    case 1:// выход вправо (по I+)
                                        #region выход вправо
                                        a = 1;
                                        foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                            if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k)//мы в первой ячейке
                                            {
                                                if (NextIndex == nnc.nextI1) // направление NNC в сторону I-
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 1, b, y);
                                                    if (OnEdge(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                        {
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                        }

                                                        //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                        //{
                                                        line.Points.Add(new CLine.CPoint(nnc.I2, nnc.J2, nnc.K2, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I2 + " " + nnc.J2 + " " + nnc.K2);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                }
                                            }
                                            else //мы во второй ячейке
                                            {
                                                if (NextIndex == nnc.nextI2) // направление NNC в сторону I+
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 1, b, y);
                                                    if (OnEdge(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                        {
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                        }

                                                        //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                        //{
                                                        line.Points.Add(new CLine.CPoint(nnc.I1, nnc.J1, nnc.K1, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I1 + " " + nnc.J1 + " " + nnc.K1);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                    //else
                                                    //sw.WriteLine(nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1));
                                                }
                                            }

                                        if (!done)
                                        {
                                            double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, 1, b, y);
                                            aby = GetABC(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, xyz, NextIndex);
                                            if (aby.Min() >= 0 && aby.Max() <= 1)
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                            }
                                            else
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, 0, b, y));
                                                //sw.WriteLine("NNC " + a + " " + b + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                            }
                                            up_to_flow++;
                                            //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                        }
                                        break;
                                        #endregion

                                    case 2: // выход к нам (по J-)
                                        #region выход к нам
                                        //List<CStorage.CGridInfo.СNNC> tmp = new List<CGridInfo.СNNC>();
                                        b = 0;
                                        foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                            if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k) //мы в первой ячейке
                                            {
                                                if (NextIndex == nnc.nextI1)
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 0, y);
                                                    if (OnEdge(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                        {
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                        }

                                                        //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                        //{
                                                        line.Points.Add(new CLine.CPoint(nnc.I2, nnc.J2, nnc.K2, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I2 + " " + nnc.J2 + " " + nnc.K2);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                }
                                            }
                                            else //мы во второй ячейке
                                            {
                                                if (NextIndex == nnc.nextI2)
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 0, y);
                                                    if (OnEdge(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                        {
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                        }
                                                        //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                        //{
                                                        line.Points.Add(new CLine.CPoint(nnc.I1, nnc.J1, nnc.K1, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I1 + " " + nnc.J1 + " " + nnc.K1);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                    //else
                                                    //sw.WriteLine(nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1));
                                                }
                                            }

                                        if (!done)
                                        {
                                            double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 0, y);
                                            aby = GetABC(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, xyz, NextIndex);
                                            if (aby.Min() >= 0 && aby.Max() <= 1)
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                            }
                                            else
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, a, 1, y));
                                                //sw.WriteLine("NNC " + a + " " + b + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                            }
                                            up_to_flow++;
                                            //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                        }
                                        break;
                                        #endregion

                                    case 3: // выход от нас (по J+)
                                        #region выход от нас
                                        //List<CStorage.CGridInfo.СNNC> tmp = new List<CGridInfo.СNNC>();
                                        b = 1;
                                        foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                            if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k) //мы в первой ячейке
                                            {
                                                if (NextIndex == nnc.nextI1)
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 1, y);
                                                    if (OnEdge(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I2, nnc.J2, nnc.K2, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                        {
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                        }
                                                        //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                        //{
                                                        line.Points.Add(new CLine.CPoint(nnc.I2, nnc.J2, nnc.K2, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I2 + " " + nnc.J2 + " " + nnc.K2);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                }
                                            }
                                            else //мы во второй ячейке
                                            {
                                                if (NextIndex == nnc.nextI2)
                                                {
                                                    double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 1, y);
                                                    if (OnEdge(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex, method))
                                                    {
                                                        aby = GetABC(nnc.I1, nnc.J1, nnc.K1, xyz, NextIndex);
                                                        if (aby.Min() < 0 || aby.Max() > 1)
                                                        {
                                                            //sw.WriteLine("aby= " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                                        }
                                                        //if (aby.Min() >= 0 && aby.Max() <= 1)
                                                        //{
                                                        line.Points.Add(new CLine.CPoint(nnc.I1, nnc.J1, nnc.K1, aby[0], aby[1], aby[2]));
                                                        //sw.WriteLine(lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + nnc.I1 + " " + nnc.J1 + " " + nnc.K1);
                                                        done = true;
                                                        //line.color = Color.Black;
                                                        by_NNC++;
                                                        break;
                                                        //}
                                                        //else
                                                        //    sw.WriteLine("On edge " + nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " but aby=" + aby[0] + " " + aby[1] + " " + aby[2]);
                                                    }
                                                    //else
                                                    //sw.WriteLine(nnc.I1 + " " + nnc.J1 + " " + (nnc.K1 + 1) + " " + nnc.I2 + " " + nnc.J2 + " " + (nnc.K2 + 1));
                                                }
                                            }

                                        if (!done)
                                        {
                                            double[] xyz = getXYZ(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k, a, 1, y);
                                            aby = GetABC(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, xyz, NextIndex);
                                            if (aby.Min() >= 0 && aby.Max() <= 1)
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, aby[0], aby[1], aby[2]));
                                            }
                                            else
                                            {
                                                line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, a, 0, y));
                                                //sw.WriteLine("NNC " + a + " " + b + " " + y + " " + aby[0] + " " + aby[1] + " " + aby[2] + " " + (1 + lastPoint.Index.i) + " " + (1 + lastPoint.Index.j) + " " + (1 + lastPoint.Index.k));
                                            }
                                            up_to_flow++;
                                            //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                        }
                                        break;
                                        #endregion

                                    case 4: // выход вверх (по K-)
                                        #region выход вверх
                                        foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                            if (nnc.I1 - nnc.I2 == 0 && nnc.J1 - nnc.J2 == 0)
                                                if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k)
                                                    if (nnc.K1 - nnc.K2 > 0)
                                                        line.Points.Add(new CLine.CPoint(nnc.I2, nnc.J2, nnc.K2, a, b, 1));
                                                    else
                                                        if (nnc.K1 - nnc.K2 < 0)
                                                            line.Points.Add(new CLine.CPoint(nnc.I1, nnc.J1, nnc.K1, a, b, 1));
                                        break;
                                        #endregion

                                    case 5: // выход вниз (по K+)
                                        #region выход вниз
                                        foreach (CStorage.CGridInfo.СNNC nnc in Storage.GridInfo.FullNNCgrid[lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k])
                                            if (nnc.I1 - nnc.I2 == 0 && nnc.J1 - nnc.J2 == 0)
                                                if (nnc.I1 == lastPoint.Index.i && nnc.J1 == lastPoint.Index.j && nnc.K1 == lastPoint.Index.k)
                                                    if (nnc.K1 - nnc.K2 < 0)
                                                        line.Points.Add(new CLine.CPoint(nnc.I2, nnc.J2, nnc.K2, a, b, 0));
                                                    else
                                                        if (nnc.K1 - nnc.K2 > 0)
                                                            line.Points.Add(new CLine.CPoint(nnc.I1, nnc.J1, nnc.K1, a, b, 0));
                                        break;
                                        #endregion
                                }
                                # endregion
                            }
                        else
                        {
                            switch (NextIndex)
                            # region switch  NNC doesn't exist
                            {
                                case 0:
                                    line.Points.Add(new CLine.CPoint(lastPoint.Index.i - 1, lastPoint.Index.j, lastPoint.Index.k, 1, b, y));
                                    //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                    break;
                                case 1:
                                    line.Points.Add(new CLine.CPoint(lastPoint.Index.i + 1, lastPoint.Index.j, lastPoint.Index.k, 0, b, y));
                                    //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                    break;
                                case 2:
                                    line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j - 1, lastPoint.Index.k, a, 1, y));
                                    //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                    break;
                                case 3:
                                    line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j + 1, lastPoint.Index.k, a, 0, y));
                                    //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                    break;
                                case 4:
                                    line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k - 1, a, b, 1));
                                    //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                    break;
                                case 5:
                                    line.Points.Add(new CLine.CPoint(lastPoint.Index.i, lastPoint.Index.j, lastPoint.Index.k + 1, a, b, 0));
                                    //sw.WriteLine("Up_to_flow " + lastPoint.Index.i + " " + lastPoint.Index.j + " " + lastPoint.Index.k + " " + NextIndex);
                                    break;
                            }
                            # endregion switch

                        }
                        #endregion

                        #region LineColor
                        /*
                        foreach (CStorage.CWell well in Storage.Wells)
                        {
                            bool find = false;
                            foreach (CStorage.CWell.Connection con in well.Connections)
                                if (lastPoint.Index.i == con.I && lastPoint.Index.j == con.J)
                                {
                                    double ColorI = well.Connections[0].I * 255 / Storage.GridInfo.NI;
                                    double ColorJ = well.Connections[0].J * 255 / Storage.GridInfo.NJ;
                                    int newRed = (int)Math.Round(ColorI, 0);
                                    int newGreen = (int)Math.Round(ColorJ, 0);
                                    int newBlue = (newRed + newGreen > 255) ? (newRed + newGreen - 255) : newRed + newGreen;
                                    line.color = System.Drawing.Color.FromArgb((byte)newRed, (byte)newGreen, newBlue);
                                    find = true;
                                    break;
                                }
                            if (find)
                            { break; }
                        }
                        */
                        #endregion LineColor

                        # endregion points

                    } while (true);
                });
                //}
                # endregion lines

                Pairs.DetermineWellsPair(Storage.MF.comboBox1.SelectedIndex);
            }

            double getT(double a, double alfa, double alfa0, double c)
            {
                double T;
                try
                {
                    T = (c != 0) ? Math.Log((a + alfa * c) / (a + alfa0 * c)) / c : ((1 - alfa0) / a);
                }
                catch { T = -1; }

                return T;
            }

            #region comment
            ///// <summary>
            ///// пересчет сферического Т в реальное тау
            ///// </summary>
            ///// <returns></returns>
            //public double getTau(CLine.CPoint Point, double T, double a1, double a2, double a3, double c1, double c2, double c3)
            //{
            //    CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(Point.Index.i, Point.Index.j, Point.Index.k);
            //    // брать из ZCRON внизапна Z
            //    double z000 = (double)coord[0, 0, 0].Z;
            //    double z001 = (double)coord[0, 0, 1].Z;
            //    double z010 = (double)coord[0, 1, 0].Z;
            //    double z011 = (double)coord[0, 1, 1].Z;
            //    double z100 = (double)coord[1, 0, 0].Z;
            //    double z101 = (double)coord[1, 0, 1].Z;
            //    double z110 = (double)coord[1, 1, 0].Z;
            //    double z111 = (double)coord[1, 1, 1].Z;

            //    // брать из COORD иксы
            //    double x000 = (double)coord[0, 0, 0].X;
            //    double x001 = (double)coord[0, 0, 1].X;
            //    double x010 = (double)coord[0, 1, 0].X;
            //    double x011 = (double)coord[0, 1, 1].X;
            //    double x100 = (double)coord[1, 0, 0].X;
            //    double x101 = (double)coord[1, 0, 1].X;
            //    double x110 = (double)coord[1, 1, 0].X;
            //    double x111 = (double)coord[1, 1, 1].X;

            //    // брать из COORD угрики
            //    double y000 = (double)coord[0, 0, 0].Y;
            //    double y001 = (double)coord[0, 0, 1].Y;
            //    double y010 = (double)coord[0, 1, 0].Y;
            //    double y011 = (double)coord[0, 1, 1].Y;
            //    double y100 = (double)coord[1, 0, 0].Y;
            //    double y101 = (double)coord[1, 0, 1].Y;
            //    double y110 = (double)coord[1, 1, 0].Y;
            //    double y111 = (double)coord[1, 1, 1].Y;



            //    // входные координаты альфа, бетта, гамма
            //    double a0 = Point.Coords.x;
            //    double b0 = Point.Coords.y;
            //    double c0 = Point.Coords.z;

            //    // МАХИЯ ПОЧАЛАСЬ!!!

            //    //if (c1 == c2) c1 += 0.000000001f;
            //    double ma1 = (a1 + a0 * c1) / c1;
            //    double ma0 = a0 - ma1;
            //    double mb1 = (a2 + b0 * c2) / c2;
            //    double mb0 = b0 - mb1;
            //    double mc1 = (a3 + c0 * c3) / c3;
            //    double mc0 = c0 - mc1;

            //    double ma = ma1;

            //    double Q1 = ma * mb1 * mc1 * x010 - ma * mb1 * mc1 * x011 + ma * mb1 * mc1 * x100 - ma * mb1 * mc1 * x101 - ma * mb1 * mc1 * x110 - ma * mb1 * mc1 * x000 + ma * mb1 * mc1 * x001 + ma * mb1 * mc1 * x111;
            //    double Q2 = ma * mb1 * mc0 * x001 + ma * mb1 * mc0 * x111 - ma * mb1 * (1 - mc0) * x010 - ma * mb1 * mc0 * x011 - ma * mb1 * (1 - mc0) * x100 - ma * mb1 * mc0 * x101 + ma * mb1 * (1 - mc0) * x110 + ma * mb1 * (1 - mc0) * x000;
            //    double Q3 = ma * mb0 * mc1 * x111 - ma * (1 - mb0) * mc1 * x001 + ma * mb0 * mc1 * x010 - ma * mb0 * mc1 * x011 - ma * (1 - mb0) * mc1 * x100 + ma * (1 - mb0) * mc1 * x101 + ma * (1 - mb0) * mc1 * x000 - ma * mb0 * mc1 * x110;
            //    double Q4 = -ma * (1 - mb0) * (1 - mc0) * x000 + ma * mb0 * (1 - mc0) * x110 + ma * mb0 * mc0 * x111 - ma * (1 - mb0) * mc0 * x001 - ma * mb0 * (1 - mc0) * x010 - ma * mb0 * mc0 * x011 + ma * (1 - mb0) * (1 - mc0) * x100 + ma * (1 - mb0) * mc0 * x101;

            //    double Q5 = ma * mb1 * mc1 * x010 - ma * mb1 * mc1 * x011 + ma * mb1 * mc1 * x100 - ma * mb1 * mc1 * x101 - ma * mb1 * mc1 * x110 - ma * mb1 * mc1 * x000 + ma * mb1 * mc1 * x001 + ma * mb1 * mc1 * x111;
            //    double Q6 = ma * mb1 * mc0 * x001 + ma * mb1 * mc0 * x111 - ma * mb1 * (1 - mc0) * x010 - ma * mb1 * mc0 * x011 - ma * mb1 * (1 - mc0) * x100 - ma * mb1 * mc0 * x101 + ma * mb1 * (1 - mc0) * x110 + ma * mb1 * (1 - mc0) * x000;
            //    double Q7 = ma0 * mb1 * mc1 * x111 - (1 - ma0) * mb1 * mc1 * x001 - (1 - ma0) * mb1 * mc1 * x010 + (1 - ma0) * mb1 * mc1 * x011 + ma0 * mb1 * mc1 * x100 - ma0 * mb1 * mc1 * x101 + (1 - ma0) * mb1 * mc1 * x000 - ma0 * mb1 * mc1 * x110;
            //    double Q8 = -(1 - ma0) * mb1 * (1 - mc0) * x000 + ma0 * mb1 * (1 - mc0) * x110 + ma0 * mb1 * mc0 * x111 - (1 - ma0) * mb1 * mc0 * x001 + (1 - ma0) * mb1 * (1 - mc0) * x010 + (1 - ma0) * mb1 * mc0 * x011 - ma0 * mb1 * (1 - mc0) * x100 - ma0 * mb1 * mc0 * x101;

            //    double Q9 = ma * mb1 * mc1 * x010 - ma * mb1 * mc1 * x011 + ma * mb1 * mc1 * x100 - ma * mb1 * mc1 * x101 - ma * mb1 * mc1 * x110 - ma * mb1 * mc1 * x000 + ma * mb1 * mc1 * x001 + ma * mb1 * mc1 * x111;
            //    double Q10 = ma * mb0 * mc1 * x111 - ma * (1 - mb0) * mc1 * x001 + ma * mb0 * mc1 * x010 - ma * mb0 * mc1 * x011 - ma * (1 - mb0) * mc1 * x100 + ma * (1 - mb0) * mc1 * x101 + ma * (1 - mb0) * mc1 * x000 - ma * mb0 * mc1 * x110;
            //    double Q11 = ma0 * mb1 * mc1 * x111 - (1 - ma0) * mb1 * mc1 * x001 - (1 - ma0) * mb1 * mc1 * x010 + (1 - ma0) * mb1 * mc1 * x011 + ma0 * mb1 * mc1 * x100 - ma0 * mb1 * mc1 * x101 + (1 - ma0) * mb1 * mc1 * x000 - ma0 * mb1 * mc1 * x110;
            //    double Q12 = -(1 - ma0) * (1 - mb0) * mc1 * x000 - ma0 * mb0 * mc1 * x110 + ma0 * mb0 * mc1 * x111 + (1 - ma0) * (1 - mb0) * mc1 * x001 - (1 - ma0) * mb0 * mc1 * x010 + (1 - ma0) * mb0 * mc1 * x011 - ma0 * (1 - mb0) * mc1 * x100 + ma0 * (1 - mb0) * mc1 * x101;

            //    double E1 = ma * mb1 * mc1 * y010 - ma * mb1 * mc1 * y011 + ma * mb1 * mc1 * y100 - ma * mb1 * mc1 * y101 - ma * mb1 * mc1 * y110 - ma * mb1 * mc1 * y000 + ma * mb1 * mc1 * y001 + ma * mb1 * mc1 * y111;
            //    double E2 = ma * mb1 * mc0 * y001 + ma * mb1 * mc0 * y111 - ma * mb1 * (1 - mc0) * y010 - ma * mb1 * mc0 * y011 - ma * mb1 * (1 - mc0) * y100 - ma * mb1 * mc0 * y101 + ma * mb1 * (1 - mc0) * y110 + ma * mb1 * (1 - mc0) * y000;
            //    double E3 = ma * mb0 * mc1 * y111 - ma * (1 - mb0) * mc1 * y001 + ma * mb0 * mc1 * y010 - ma * mb0 * mc1 * y011 - ma * (1 - mb0) * mc1 * y100 + ma * (1 - mb0) * mc1 * y101 + ma * (1 - mb0) * mc1 * y000 - ma * mb0 * mc1 * y110;
            //    double E4 = -ma * (1 - mb0) * (1 - mc0) * y000 + ma * mb0 * (1 - mc0) * y110 + ma * mb0 * mc0 * y111 - ma * (1 - mb0) * mc0 * y001 - ma * mb0 * (1 - mc0) * y010 - ma * mb0 * mc0 * y011 + ma * (1 - mb0) * (1 - mc0) * y100 + ma * (1 - mb0) * mc0 * y101;

            //    double E5 = ma * mb1 * mc1 * y010 - ma * mb1 * mc1 * y011 + ma * mb1 * mc1 * y100 - ma * mb1 * mc1 * y101 - ma * mb1 * mc1 * y110 - ma * mb1 * mc1 * y000 + ma * mb1 * mc1 * y001 + ma * mb1 * mc1 * y111;
            //    double E6 = ma * mb1 * mc0 * y001 + ma * mb1 * mc0 * y111 - ma * mb1 * (1 - mc0) * y010 - ma * mb1 * mc0 * y011 - ma * mb1 * (1 - mc0) * y100 - ma * mb1 * mc0 * y101 + ma * mb1 * (1 - mc0) * y110 + ma * mb1 * (1 - mc0) * y000;
            //    double E7 = ma0 * mb1 * mc1 * y111 - (1 - ma0) * mb1 * mc1 * y001 - (1 - ma0) * mb1 * mc1 * y010 + (1 - ma0) * mb1 * mc1 * y011 + ma0 * mb1 * mc1 * y100 - ma0 * mb1 * mc1 * y101 + (1 - ma0) * mb1 * mc1 * y000 - ma0 * mb1 * mc1 * y110;
            //    double E8 = -(1 - ma0) * mb1 * (1 - mc0) * y000 + ma0 * mb1 * (1 - mc0) * y110 + ma0 * mb1 * mc0 * y111 - (1 - ma0) * mb1 * mc0 * y001 + (1 - ma0) * mb1 * (1 - mc0) * y010 + (1 - ma0) * mb1 * mc0 * y011 - ma0 * mb1 * (1 - mc0) * y100 - ma0 * mb1 * mc0 * y101;

            //    double E9 = ma * mb1 * mc1 * y010 - ma * mb1 * mc1 * y011 + ma * mb1 * mc1 * y100 - ma * mb1 * mc1 * y101 - ma * mb1 * mc1 * y110 - ma * mb1 * mc1 * y000 + ma * mb1 * mc1 * y001 + ma * mb1 * mc1 * y111;
            //    double E10 = ma * mb0 * mc1 * y111 - ma * (1 - mb0) * mc1 * y001 + ma * mb0 * mc1 * y010 - ma * mb0 * mc1 * y011 - ma * (1 - mb0) * mc1 * y100 + ma * (1 - mb0) * mc1 * y101 + ma * (1 - mb0) * mc1 * y000 - ma * mb0 * mc1 * y110;
            //    double E11 = ma0 * mb1 * mc1 * y111 - (1 - ma0) * mb1 * mc1 * y001 - (1 - ma0) * mb1 * mc1 * y010 + (1 - ma0) * mb1 * mc1 * y011 + ma0 * mb1 * mc1 * y100 - ma0 * mb1 * mc1 * y101 + (1 - ma0) * mb1 * mc1 * y000 - ma0 * mb1 * mc1 * y110;
            //    double E12 = -(1 - ma0) * (1 - mb0) * mc1 * y000 - ma0 * mb0 * mc1 * y110 + ma0 * mb0 * mc1 * y111 + (1 - ma0) * (1 - mb0) * mc1 * y001 - (1 - ma0) * mb0 * mc1 * y010 + (1 - ma0) * mb0 * mc1 * y011 - ma0 * (1 - mb0) * mc1 * y100 + ma0 * (1 - mb0) * mc1 * y101;

            //    double W1 = ma * mb1 * mc1 * z010 - ma * mb1 * mc1 * z011 + ma * mb1 * mc1 * z100 - ma * mb1 * mc1 * z101 - ma * mb1 * mc1 * z110 - ma * mb1 * mc1 * z000 + ma * mb1 * mc1 * z001 + ma * mb1 * mc1 * z111;
            //    double W2 = ma * mb1 * mc0 * z001 + ma * mb1 * mc0 * z111 - ma * mb1 * (1 - mc0) * z010 - ma * mb1 * mc0 * z011 - ma * mb1 * (1 - mc0) * z100 - ma * mb1 * mc0 * z101 + ma * mb1 * (1 - mc0) * z110 + ma * mb1 * (1 - mc0) * z000;
            //    double W3 = ma * mb0 * mc1 * z111 - ma * (1 - mb0) * mc1 * z001 + ma * mb0 * mc1 * z010 - ma * mb0 * mc1 * z011 - ma * (1 - mb0) * mc1 * z100 + ma * (1 - mb0) * mc1 * z101 + ma * (1 - mb0) * mc1 * z000 - ma * mb0 * mc1 * z110;
            //    double W4 = -ma * (1 - mb0) * (1 - mc0) * z000 + ma * mb0 * (1 - mc0) * z110 + ma * mb0 * mc0 * z111 - ma * (1 - mb0) * mc0 * z001 - ma * mb0 * (1 - mc0) * z010 - ma * mb0 * mc0 * z011 + ma * (1 - mb0) * (1 - mc0) * z100 + ma * (1 - mb0) * mc0 * z101;

            //    double W5 = ma * mb1 * mc1 * z010 - ma * mb1 * mc1 * z011 + ma * mb1 * mc1 * z100 - ma * mb1 * mc1 * z101 - ma * mb1 * mc1 * z110 - ma * mb1 * mc1 * z000 + ma * mb1 * mc1 * z001 + ma * mb1 * mc1 * z111;
            //    double W6 = ma * mb1 * mc0 * z001 + ma * mb1 * mc0 * z111 - ma * mb1 * (1 - mc0) * z010 - ma * mb1 * mc0 * z011 - ma * mb1 * (1 - mc0) * z100 - ma * mb1 * mc0 * z101 + ma * mb1 * (1 - mc0) * z110 + ma * mb1 * (1 - mc0) * z000;
            //    double W7 = ma0 * mb1 * mc1 * z111 - (1 - ma0) * mb1 * mc1 * z001 - (1 - ma0) * mb1 * mc1 * z010 + (1 - ma0) * mb1 * mc1 * z011 + ma0 * mb1 * mc1 * z100 - ma0 * mb1 * mc1 * z101 + (1 - ma0) * mb1 * mc1 * z000 - ma0 * mb1 * mc1 * z110;
            //    double W8 = -(1 - ma0) * mb1 * (1 - mc0) * z000 + ma0 * mb1 * (1 - mc0) * z110 + ma0 * mb1 * mc0 * z111 - (1 - ma0) * mb1 * mc0 * z001 + (1 - ma0) * mb1 * (1 - mc0) * z010 + (1 - ma0) * mb1 * mc0 * z011 - ma0 * mb1 * (1 - mc0) * z100 - ma0 * mb1 * mc0 * z101;

            //    double W9 = ma * mb1 * mc1 * z010 - ma * mb1 * mc1 * z011 + ma * mb1 * mc1 * z100 - ma * mb1 * mc1 * z101 - ma * mb1 * mc1 * z110 - ma * mb1 * mc1 * z000 + ma * mb1 * mc1 * z001 + ma * mb1 * mc1 * z111;
            //    double W10 = ma * mb0 * mc1 * z111 - ma * (1 - mb0) * mc1 * z001 + ma * mb0 * mc1 * z010 - ma * mb0 * mc1 * z011 - ma * (1 - mb0) * mc1 * z100 + ma * (1 - mb0) * mc1 * z101 + ma * (1 - mb0) * mc1 * z000 - ma * mb0 * mc1 * z110;
            //    double W11 = ma0 * mb1 * mc1 * z111 - (1 - ma0) * mb1 * mc1 * z001 - (1 - ma0) * mb1 * mc1 * z010 + (1 - ma0) * mb1 * mc1 * z011 + ma0 * mb1 * mc1 * z100 - ma0 * mb1 * mc1 * z101 + (1 - ma0) * mb1 * mc1 * z000 - ma0 * mb1 * mc1 * z110;
            //    double W12 = -(1 - ma0) * (1 - mb0) * mc1 * z000 - ma0 * mb0 * mc1 * z110 + ma0 * mb0 * mc1 * z111 + (1 - ma0) * (1 - mb0) * mc1 * z001 - (1 - ma0) * mb0 * mc1 * z010 + (1 - ma0) * mb0 * mc1 * z011 - ma0 * (1 - mb0) * mc1 * z100 + ma0 * (1 - mb0) * mc1 * z101;

            //    double xxx = 1 / ma1 / mb1 / mc1;
            //    double AA = (W2 * Q6 * E12 + Q4 * E6 * W11 - E2 * Q6 * W12 - Q2 * E12 * W6 + Q4 * E8 * W9 - Q4 * E11 * W6 - E2 * Q8 * W10 + W2 * Q8 * E10 + Q2 * E6 * W12 - W2 * E6 * Q12 + E4 * W6 * Q11 + E2 * W8 * Q10 + W4 * Q6 * E11 + Q2 * E8 * W10 - W4 * E8 * Q9 - Q4 * E9 * W8 - W4 * E6 * Q11 - E4 * Q6 * W11 + E4 * W8 * Q9 + W4 * Q8 * E9 - E4 * Q8 * W9 - W2 * E8 * Q10 + E2 * W6 * Q12 - Q2 * E10 * W8); // exp(t * (c1 + c2))
            //    double BB = (Q1 * E5 * W11 + Q1 * E7 * W9 - W1 * E7 * Q9 - Q1 * E11 * W5 + W1 * Q5 * E11 + W1 * Q7 * E9 - E1 * Q5 * W11 + E1 * W7 * Q9 - W1 * E5 * Q11 - E1 * Q7 * W9 - Q1 * E9 * W7 + E1 * W5 * Q11); // exp(t*(c1+2*c2+2*c3))
            //    double CC = (Q2 * E5 * W9 + E2 * W5 * Q9 - W2 * E5 * Q9 + W1 * Q6 * E9 - Q1 * E9 * W6 - Q2 * E9 * W5 + E1 * W6 * Q9 + Q1 * E6 * W9 - E1 * Q6 * W9 + W2 * Q5 * E9 - E2 * Q5 * W9 - W1 * E6 * Q9); // exp(t*(2*c1+2*c2+c3))
            //    double DD = (E1 * W5 * Q9 + Q1 * E5 * W9 - E1 * Q5 * W9 + W1 * Q5 * E9 - Q1 * E9 * W5 - W1 * E5 * Q9); // exp(2*t*(c1+c2+c3))
            //    double EE = (E2 * W7 * Q11 + W1 * Q8 * E11 - W1 * E8 * Q11 + E1 * W8 * Q11 - W2 * E7 * Q11 - E1 * Q8 * W11 - Q2 * E11 * W7 - E2 * Q7 * W11 + Q2 * E7 * W11 - Q1 * E11 * W8 + Q1 * E8 * W11 + W2 * Q7 * E11); // exp(t*(2*c2+c3))
            //    double FF = (Q2 * E6 * W9 - W2 * E6 * Q9 + E2 * W6 * Q9 + W2 * Q6 * E9 - Q2 * E9 * W6 - E2 * Q6 * W9); // exp(2*t*(c1+c2))
            //    double GG = (-W4 * E8 * Q10 - E4 * Q8 * W10 + W4 * Q8 * E10 + Q4 * E8 * W10 + Q4 * E6 * W12 + E4 * W8 * Q10 + W4 * Q6 * E12 - E4 * Q6 * W12 - W4 * E6 * Q12 - Q4 * E12 * W6 + E4 * W6 * Q12 - Q4 * E10 * W8); // exp(c1*t)
            //    double HH = (W2 * Q8 * E12 + W4 * Q8 * E11 - E4 * Q8 * W11 - W2 * E8 * Q12 + E2 * W8 * Q12 - E2 * Q8 * W12 + Q4 * E8 * W11 - Q4 * E11 * W8 + Q2 * E8 * W12 - W4 * E8 * Q11 + E4 * W8 * Q11 - Q2 * E12 * W8); // exp(c2*t)
            //    double II = (W3 * Q8 * E12 + Q4 * E7 * W12 + E4 * W7 * Q12 + W4 * Q7 * E12 - E3 * Q8 * W12 - Q3 * E12 * W8 - Q4 * E12 * W7 + E3 * W8 * Q12 - W4 * E7 * Q12 + Q3 * E8 * W12 - E4 * Q7 * W12 - W3 * E8 * Q12); // exp(c3*t)
            //    double JJ = (-W2 * E6 * Q11 + Q2 * E8 * W9 + W2 * Q6 * E11 - W2 * E8 * Q9 + W2 * Q8 * E9 - E2 * Q6 * W11 + Q2 * E6 * W11 - E2 * Q8 * W9 + E2 * W6 * Q11 - Q2 * E9 * W8 + E2 * W8 * Q9 - Q2 * E11 * W6); // exp(t*(2*c2+c1))
            //    double KK = (Q3 * E7 * W10 - E3 * Q5 * W12 + E3 * W7 * Q10 + W3 * Q5 * E12 + W3 * Q7 * E10 - W3 * E7 * Q10 + E3 * W5 * Q12 - Q3 * E12 * W5 - E3 * Q7 * W10 - Q3 * E10 * W7 - W3 * E5 * Q12 + Q3 * E5 * W12); // exp(t*(2*c3+c1))
            //    double LL = (Q3 * E6 * W12 - W3 * E8 * Q10 + Q4 * E5 * W12 + W3 * Q6 * E12 + Q4 * E7 * W10 - E3 * Q8 * W10 + W3 * Q8 * E10 + W4 * Q7 * E10 - E3 * Q6 * W12 + W4 * Q5 * E12 - W4 * E5 * Q12 - W3 * E6 * Q12 - W4 * E7 * Q10 + E3 * W8 * Q10 + E3 * W6 * Q12 - Q3 * E10 * W8 - Q4 * E12 * W5 - E4 * Q5 * W12 + E4 * W7 * Q10 + E4 * W5 * Q12 - Q3 * E12 * W6 - Q4 * E10 * W7 + Q3 * E8 * W10 - E4 * Q7 * W10); // exp(t*(c1+c3))
            //    double MM = (W1 * Q7 * E11 + Q1 * E7 * W11 - Q1 * E11 * W7 - W1 * E7 * Q11 - E1 * Q7 * W11 + E1 * W7 * Q11); // exp(2*t*(c2+c3))
            //    double NN = (-W3 * E5 * Q11 + W3 * Q5 * E11 + Q1 * E5 * W12 + E3 * W7 * Q9 - E3 * Q7 * W9 - Q1 * E12 * W5 + Q3 * E7 * W9 - Q3 * E9 * W7 + W1 * Q5 * E12 + W3 * Q7 * E9 - W1 * E5 * Q12 - Q1 * E10 * W7 - E1 * Q5 * W12 + Q1 * E7 * W10 + E1 * W7 * Q10 + E1 * W5 * Q12 - W1 * E7 * Q10 - E1 * Q7 * W10 + E3 * W5 * Q11 + W1 * Q7 * E10 + Q3 * E5 * W11 - W3 * E7 * Q9 - Q3 * E11 * W5 - E3 * Q5 * W11); // exp(t*(2*c3+c2+c1))
            //    double OO = (E3 * W5 * Q10 + W3 * Q5 * E10 + Q3 * E5 * W10 - Q3 * E10 * W5 - E3 * Q5 * W10 - W3 * E5 * Q10); // exp(2*t*(c1+c3))
            //    double PP = (-E3 * Q6 * W10 + E4 * W5 * Q10 + E3 * W6 * Q10 - W3 * E6 * Q10 + Q3 * E6 * W10 + Q4 * E5 * W10 + W3 * Q6 * E10 - E4 * Q5 * W10 - W4 * E5 * Q10 + W4 * Q5 * E10 - Q4 * E10 * W5 - Q3 * E10 * W6); // exp(t*(2*c1+c3))
            //    double QQ = (Q3 * E5 * W9 - E1 * Q5 * W10 - W1 * E5 * Q10 - W3 * E5 * Q9 + Q1 * E5 * W10 + W3 * Q5 * E9 + E3 * W5 * Q9 - Q3 * E9 * W5 - Q1 * E10 * W5 + E1 * W5 * Q10 - E3 * Q5 * W9 + W1 * Q5 * E10); // exp(t*(2*c1+c2+2*c3))
            //    double RR = (Q1 * E6 * W12 - Q1 * E12 * W6 + Q1 * E8 * W10 - Q1 * E10 * W8 - Q2 * E10 * W7 - Q2 * E12 * W5 + Q2 * E5 * W12 + Q2 * E7 * W10 + Q3 * E8 * W9 - Q3 * E9 * W8 - Q3 * E11 * W6 + Q3 * E6 * W11 + Q4 * E5 * W11 + Q4 * E7 * W9 - Q4 * E9 * W7 - Q4 * E11 * W5 - E1 * Q6 * W12 + E1 * W8 * Q10 - E1 * Q8 * W10 + E1 * W6 * Q12 + E2 * W5 * Q12 + E2 * W7 * Q10 - E2 * Q5 * W12 - E2 * Q7 * W10 + E3 * W6 * Q11 + E3 * W8 * Q9 - E3 * Q6 * W11 - E3 * Q8 * W9 + E4 * W5 * Q11 + E4 * W7 * Q9 - E4 * Q5 * W11 - E4 * Q7 * W9 + W1 * Q6 * E12 + W1 * Q8 * E10 - W1 * E6 * Q12 - W1 * E8 * Q10 + W2 * Q5 * E12 + W2 * Q7 * E10 - W2 * E5 * Q12 - W2 * E7 * Q10 + W3 * Q6 * E11 + W3 * Q8 * E9 - W3 * E6 * Q11 - W3 * E8 * Q9 + W4 * Q5 * E11 + W4 * Q7 * E9 - W4 * E5 * Q11 - W4 * E7 * Q9); // exp(t*(c1+c2+c3))
            //    double SS = (-Q2 * E10 * W6 + E4 * W6 * Q9 - W4 * E6 * Q9 + Q2 * E6 * W10 + W2 * Q6 * E10 + W4 * Q6 * E9 - E2 * Q6 * W10 - E4 * Q6 * W9 + Q4 * E6 * W9 + E2 * W6 * Q10 - Q4 * E9 * W6 - W2 * E6 * Q10); // exp(t*(2*c1+c2))
            //    double TT = (-W1 * E8 * Q12 - W3 * E8 * Q11 - Q3 * E11 * W8 - W2 * E7 * Q12 + Q1 * E8 * W12 + W1 * Q8 * E12 + Q4 * E7 * W11 - Q2 * E12 * W7 - E3 * Q8 * W11 - Q1 * E12 * W8 + E3 * W8 * Q11 + W3 * Q8 * E11 + Q2 * E7 * W12 + E1 * W8 * Q12 + E2 * W7 * Q12 - E2 * Q7 * W12 + W4 * Q7 * E11 - Q4 * E11 * W7 - E1 * Q8 * W12 - E4 * Q7 * W11 + E4 * W7 * Q11 + Q3 * E8 * W11 - W4 * E7 * Q11 + W2 * Q7 * E12); // exp(t*(c2+c3))
            //    double UU = (-W3 * E7 * Q12 - Q3 * E12 * W7 + Q3 * E7 * W12 + E3 * W7 * Q12 - E3 * Q7 * W12 + W3 * Q7 * E12); // exp(2*c3*t)
            //    double VV = (-E2 * Q8 * W11 + E2 * W8 * Q11 - Q2 * E11 * W8 - W2 * E8 * Q11 + Q2 * E8 * W11 + W2 * Q8 * E11); // exp(2*c2*t)
            //    double WW = (-Q2 * E10 * W5 - W4 * E5 * Q9 - E1 * Q6 * W10 - Q1 * E10 * W6 + E3 * W6 * Q9 + Q1 * E6 * W10 - E4 * Q5 * W9 + W1 * Q6 * E10 + Q2 * E5 * W10 - W3 * E6 * Q9 - W1 * E6 * Q10 + W3 * Q6 * E9 + E2 * W5 * Q10 + W4 * Q5 * E9 + E1 * W6 * Q10 + Q3 * E6 * W9 - E2 * Q5 * W10 - Q4 * E9 * W5 - Q3 * E9 * W6 + Q4 * E5 * W9 - W2 * E5 * Q10 - E3 * Q6 * W9 + W2 * Q5 * E10 + E4 * W5 * Q9); // exp(t*(2*c1+c2+c3))
            //    double XX = (E2 * W5 * Q11 + W1 * Q6 * E11 - E2 * Q5 * W11 - W2 * E7 * Q9 + Q2 * E5 * W11 + E2 * W7 * Q9 - W2 * E5 * Q11 + Q1 * E8 * W9 - Q1 * E11 * W6 - Q2 * E9 * W7 - Q1 * E9 * W8 + W1 * Q8 * E9 + W2 * Q7 * E9 - W1 * E8 * Q9 + W2 * Q5 * E11 + Q2 * E7 * W9 - E1 * Q8 * W9 + Q1 * E6 * W11 - Q2 * E11 * W5 + E1 * W6 * Q11 + E1 * W8 * Q9 - W1 * E6 * Q11 - E2 * Q7 * W9 - E1 * Q6 * W11); // exp(t*(2*c2+c1+c3))
            //    double YY = (E4 * W6 * Q10 + Q4 * E6 * W10 - E4 * Q6 * W10 - W4 * E6 * Q10 - Q4 * E10 * W6 + W4 * Q6 * E10); // exp(2*c1*t)
            //    double ZZ = (-E3 * Q7 * W11 - W1 * E7 * Q12 + W1 * Q7 * E12 - E1 * Q7 * W12 + E3 * W7 * Q11 - W3 * E7 * Q11 + Q3 * E7 * W11 - Q1 * E12 * W7 + W3 * Q7 * E11 + Q1 * E7 * W12 + E1 * W7 * Q12 - Q3 * E11 * W7); // exp(t * (2 * c3 + c2))
            //    double ROLO = (E4 * W8 * Q12 - E4 * Q8 * W12 + Q4 * E8 * W12 - Q4 * E12 * W8 + W4 * Q8 * E12 - W4 * E8 * Q12);

            //    double result = xxx * (ROLO * T + AA * (-1 + Math.Exp(T * (c1 + c2))) / (c1 + c2) + BB * (-1 + Math.Exp(T * (c1 + 2 * c2 + 2 * c3))) / (c1 + 2 * c2 + 2 * c3) + CC * (-1 + Math.Exp(T * (2 * c1 + 2 * c2 + c3))) / (2 * c1 + 2 * c2 + c3) +
            //        DD * (1 / 2) * (-1 + Math.Exp(2 * T * (c1 + c2 + c3))) / (c1 + c2 + c3) + EE * (-1 + Math.Exp(T * (2 * c2 + c3))) / (2 * c2 + c3) + FF * (1 / 2) * (-1 + Math.Exp(2 * T * (c1 + c2))) / (c1 + c2) + GG * (-1 + Math.Exp(c1 * T)) / c1 + HH * (-1 + Math.Exp(c2 * T)) / c2 +
            //        II * (-1 + Math.Exp(c3 * T)) / c3 + JJ * (-1 + Math.Exp(T * (c1 + 2 * c2))) / (c1 + 2 * c2) + KK * (-1 + Math.Exp(T * (2 * c3 + c1))) / (2 * c3 + c1) + LL * (-1 + Math.Exp(T * (c1 + c3))) / (c1 + c3) +
            //        MM * (1 / 2) * (-1 + Math.Exp(2 * T * (c2 + c3))) / (c2 + c3) + NN * (-1 + Math.Exp(T * (2 * c3 + c2 + c1))) / (2 * c3 + c2 + c1) + OO * (1 / 2) * (-1 + Math.Exp(2 * T * (c1 + c3))) / (c1 + c3) + PP * (-1 + Math.Exp(T * (2 * c1 + c3))) / (2 * c1 + c3) +
            //        QQ * (-1 + Math.Exp(T * (2 * c1 + c2 + 2 * c3))) / (2 * c1 + c2 + 2 * c3) + RR * (-1 + Math.Exp(T * (c1 + c2 + c3))) / (c1 + c2 + c3) + SS * (-1 + Math.Exp(T * (2 * c1 + c2))) / (2 * c1 + c2) + TT * (-1 + Math.Exp(T * (c2 + c3))) / (c2 + c3) +
            //        UU * (1 / 2) * (-1 + Math.Exp(2 * c3 * T)) / c3 + VV * (1 / 2) * (-1 + Math.Exp(2 * c2 * T)) / c2 + WW * (-1 + Math.Exp(T * (2 * c1 + c2 + c3))) / (2 * c1 + c2 + c3) + XX * (-1 + Math.Exp(T * (2 * c2 + c1 + c3))) / (2 * c2 + c1 + c3) + YY * (1 / 2) * (-1 + Math.Exp(2 * c1 * T)) / c1 +
            //        ZZ * (-1 + Math.Exp(T * (2 * c3 + c2))) / (2 * c3 + c2) + ROLO * TT);

            //    if (result < 0)
            //    {
            //        int xsd = 0;
            //        xsd++;
            //    }
            //    return (double)result;

            //}
            /*
            public double getTau2(CLine.CPoint Point, double T, double a1, double a2, double a3, double c1, double c2, double c3)
            {
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(Point.Index.i, Point.Index.j, Point.Index.k);
                // брать из ZCRON внизапна Z
                double z000 = (double)coord[0, 0, 0].Z;
                double z001 = (double)coord[0, 0, 1].Z;
                double z010 = (double)coord[0, 1, 0].Z;
                double z011 = (double)coord[0, 1, 1].Z;
                double z100 = (double)coord[1, 0, 0].Z;
                double z101 = (double)coord[1, 0, 1].Z;
                double z110 = (double)coord[1, 1, 0].Z;
                double z111 = (double)coord[1, 1, 1].Z;

                // брать из COORD иксы
                double x000 = (double)coord[0, 0, 0].X;
                double x001 = (double)coord[0, 0, 1].X;
                double x010 = (double)coord[0, 1, 0].X;
                double x011 = (double)coord[0, 1, 1].X;
                double x100 = (double)coord[1, 0, 0].X;
                double x101 = (double)coord[1, 0, 1].X;
                double x110 = (double)coord[1, 1, 0].X;
                double x111 = (double)coord[1, 1, 1].X;

                // брать из COORD угрики
                double y000 = (double)coord[0, 0, 0].Y;
                double y001 = (double)coord[0, 0, 1].Y;
                double y010 = (double)coord[0, 1, 0].Y;
                double y011 = (double)coord[0, 1, 1].Y;
                double y100 = (double)coord[1, 0, 0].Y;
                double y101 = (double)coord[1, 0, 1].Y;
                double y110 = (double)coord[1, 1, 0].Y;
                double y111 = (double)coord[1, 1, 1].Y;



                // входные координаты альфа, бетта, гамма
                double a0 = Point.Coords.a;
                double b0 = Point.Coords.b;
                double c0 = Point.Coords.c;

                double[] q0 = new double[4];
                double[] q1 = new double[4];
                // МАХИЯ НОЧАЛАСЬ!!!
                //if (c1 == 0) c1 = 0.00000001d;
                //if (c2 == 0) c2 = 0.00000001d;
                //if (c3 == 0) c3 = 0.00000001d;

                q1[1] = (a1 + a0 * c1) / c1;
                q0[1] = a0 - q1[1];
                q1[2] = (a2 + b0 * c2) / c2;
                q0[2] = b0 - q1[2];
                q1[3] = (a3 + c0 * c3) / c3;
                q0[3] = c0 - q1[3];
                #region D
                double[, , , , ,] D = new double[4, 4, 4, 2, 2, 2];

                D[1, 1, 1, 1, 1, 1] = (x111 - x011);
                D[1, 2, 2, 1, 1, 1] = (x111 - x101);
                D[1, 3, 3, 1, 1, 1] = (x111 - x110);
                D[1, 1, 1, 1, 0, 1] = (x101 - x001);
                D[1, 1, 1, 1, 1, 0] = (x110 - x010);
                D[1, 2, 2, 0, 1, 1] = (x011 - x001);
                D[1, 2, 2, 1, 1, 0] = (x110 - x100);
                D[1, 3, 3, 0, 1, 1] = (x011 - x010);
                D[1, 3, 3, 1, 0, 1] = (x101 - x100);
                D[1, 1, 1, 1, 0, 0] = (x100 - x000);
                D[1, 2, 2, 0, 1, 0] = (x010 - x000);
                D[1, 3, 3, 0, 0, 1] = (x001 - x000);

                D[2, 1, 1, 1, 1, 1] = (y111 - y011);
                D[2, 2, 2, 1, 1, 1] = (y111 - y101);
                D[2, 3, 3, 1, 1, 1] = (y111 - y110);

                D[2, 1, 1, 1, 0, 1] = (y101 - y001);
                D[2, 1, 1, 1, 1, 0] = (y110 - y010);
                D[2, 2, 2, 0, 1, 1] = (y011 - y001);
                D[2, 2, 2, 1, 1, 0] = (y110 - y100);
                D[2, 3, 3, 0, 1, 1] = (y011 - y010);
                D[2, 3, 3, 1, 0, 1] = (y101 - y100);

                D[2, 1, 1, 1, 0, 0] = (y100 - y000);
                D[2, 2, 2, 0, 1, 0] = (y010 - y000);
                D[2, 3, 3, 0, 0, 1] = (y001 - y000);

                D[3, 1, 1, 1, 1, 1] = (z111 - z011);
                D[3, 2, 2, 1, 1, 1] = (z111 - z101);
                D[3, 3, 3, 1, 1, 1] = (z111 - z110);

                D[3, 1, 1, 1, 0, 1] = (z101 - z001);
                D[3, 1, 1, 1, 1, 0] = (z110 - z010);
                D[3, 2, 2, 0, 1, 1] = (z011 - z001);
                D[3, 2, 2, 1, 1, 0] = (z110 - z100);
                D[3, 3, 3, 0, 1, 1] = (z011 - z010);
                D[3, 3, 3, 1, 0, 1] = (z101 - z100);

                D[3, 1, 1, 1, 0, 0] = (z100 - z000);
                D[3, 2, 2, 0, 1, 0] = (z010 - z000);
                D[3, 3, 3, 0, 0, 1] = (z001 - z000);

                for (int i = 1; i <= 2; i++)
                    for (int j = i + 1; j <= 3; j++)
                        if (i == 1)
                            for (int k = 1; k <= 3; k++)
                            {
                                D[k, 1, j, 1, 1, 1] = D[k, j, j, 1, 1, 1] - D[k, j, j, 0, 1, 1];
                                if (j == 2)
                                    D[k, 1, 2, 1, 1, 0] = D[k, 2, 2, 1, 1, 0] - D[k, 2, 2, 0, 1, 0];
                                else
                                    D[k, 1, 3, 1, 0, 1] = D[k, 3, 3, 1, 0, 1] - D[k, 3, 3, 0, 0, 1];
                                D[k, j, 1, 1, 1, 1] = D[k, 1, j, 1, 1, 1];
                                D[k, j, 1, 1, 0, 1] = D[k, 1, j, 1, 0, 1];
                                D[k, j, 1, 1, 1, 0] = D[k, 1, j, 1, 1, 0];
                            }
                        else
                            for (int k = 1; k <= 3; k++)
                            {
                                D[k, 2, j, 1, 1, 1] = D[k, j, j, 1, 1, 1] - D[k, j, j, 1, 0, 1];
                                D[k, 2, j, 0, 1, 1] = D[k, j, j, 0, 1, 1] - D[k, j, j, 0, 0, 1];
                                D[k, j, 2, 1, 1, 1] = D[k, 2, j, 1, 1, 1];
                                D[k, j, 2, 0, 1, 1] = D[k, 2, j, 0, 1, 1];
                            }

                for (int k = 1; k <= 3; k++)
                {
                    D[k, 1, 0, 1, 1, 1] = D[k, 2, 3, 1, 1, 1] - D[k, 2, 3, 0, 1, 1];
                    D[k, 2, 0, 1, 1, 1] = D[k, 1, 0, 1, 1, 1];
                    D[k, 3, 0, 1, 1, 1] = D[k, 1, 0, 1, 1, 1];
                }
                #endregion
                #region C
                double[, , ,] C = new double[4, 4, 2, 2];
                for (int k = 1; k <= 3; k++)
                {
                    C[k, 1, 0, 0] = D[k, 1, 1, 1, 0, 0] + q0[2] * q0[3] * D[k, 1, 0, 1, 1, 1] + q0[2] * D[k, 2, 1, 1, 1, 0] + q0[3] * D[k, 3, 1, 1, 0, 1];
                    C[k, 1, 0, 1] = q1[3] * (q0[2] * D[k, 1, 0, 1, 1, 1] + D[k, 1, 3, 1, 0, 1]);
                    C[k, 1, 1, 0] = q1[2] * (q0[3] * D[k, 1, 0, 1, 1, 1] + D[k, 1, 2, 1, 1, 0]);
                    C[k, 1, 1, 1] = q1[2] * q1[3] * D[k, 1, 0, 1, 1, 1];

                    C[k, 2, 0, 0] = D[k, 2, 2, 0, 1, 0] + q0[1] * q0[3] * D[k, 2, 0, 1, 1, 1] + q0[1] * D[k, 1, 2, 1, 1, 0] + q0[3] * D[k, 3, 2, 0, 1, 1];
                    C[k, 2, 0, 1] = q1[3] * (q0[1] * D[k, 2, 0, 1, 1, 1] + D[k, 2, 3, 0, 1, 1]);
                    C[k, 2, 1, 0] = q1[1] * (q0[3] * D[k, 2, 0, 1, 1, 1] + D[k, 2, 1, 1, 1, 0]);
                    C[k, 2, 1, 1] = q1[1] * q1[3] * D[k, 2, 0, 1, 1, 1];

                    C[k, 3, 0, 0] = D[k, 3, 3, 0, 0, 1] + q0[1] * q0[2] * D[k, 3, 0, 1, 1, 1] + q0[1] * D[k, 1, 3, 1, 0, 1] + q0[2] * D[k, 2, 3, 0, 1, 1];
                    C[k, 3, 0, 1] = q1[2] * (q0[1] * D[k, 3, 0, 1, 1, 1] + D[k, 3, 2, 0, 1, 1]);
                    C[k, 3, 1, 0] = q1[1] * (q0[2] * D[k, 3, 0, 1, 1, 1] + D[k, 3, 1, 1, 0, 1]);
                    C[k, 3, 1, 1] = q1[1] * q1[2] * D[k, 3, 0, 1, 1, 1];
                }
                #endregion
                #region CC
                double[, , , , ,] CC = new double[3, 3, 3, 4, 4, 4];
                int s;
                for (int u = 1; u <= 3; u++)
                    for (int v = 1; v <= 3; v++)
                        for (int w = 1; w <= 3; w++)
                            if ((u != v) && (u != w) && (v != w))
                            {
                                s = -Math.Sign((u - v) * (u - w) * (v - w));
                                // u - координата дифференцирования по a, v - по b, w - по c
                                CC[0, 0, 0, u, v, w] = s * C[u, 1, 0, 0] * C[v, 2, 0, 0] * C[w, 3, 0, 0];

                                CC[1, 0, 0, u, v, w] = s * C[u, 1, 0, 0] * (C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[v, 2, 0, 0] * C[w, 3, 1, 0]);
                                CC[0, 1, 0, u, v, w] = s * C[v, 2, 0, 0] * (C[u, 1, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 0, 0] * C[w, 3, 0, 1]);
                                CC[0, 0, 1, u, v, w] = s * C[w, 3, 0, 0] * (C[u, 1, 0, 1] * C[v, 2, 0, 0] + C[u, 1, 0, 0] * C[w, 3, 0, 1]);

                                CC[2, 0, 0, u, v, w] = s * C[u, 1, 0, 0] * C[v, 2, 1, 0] * C[w, 3, 1, 0];
                                CC[0, 2, 0, u, v, w] = s * C[u, 1, 1, 0] * C[v, 2, 0, 0] * C[w, 3, 0, 1];
                                CC[0, 0, 2, u, v, w] = s * C[u, 1, 0, 1] * C[v, 2, 0, 1] * C[w, 3, 0, 0];

                                CC[1, 1, 0, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 1, 0] * C[v, 2, 0, 0] * C[w, 3, 1, 0] + C[u, 1, 0, 0] * C[v, 2, 1, 0] * C[w, 3, 0, 1] + C[u, 1, 0, 0] * C[v, 2, 0, 0] * C[w, 3, 1, 1]);
                                CC[1, 0, 1, u, v, w] = s * (C[u, 1, 0, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 0, 1] * C[v, 2, 0, 0] * C[w, 3, 1, 0] + C[u, 1, 0, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 0] * C[v, 2, 1, 1] * C[w, 3, 0, 0]);
                                CC[0, 1, 1, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 0, 1] * C[w, 3, 0, 0] + C[u, 1, 0, 1] * C[v, 2, 0, 0] * C[w, 3, 0, 1] + C[u, 1, 0, 0] * C[v, 2, 0, 1] * C[w, 3, 0, 1] + C[u, 1, 1, 1] * C[v, 2, 0, 0] * C[w, 3, 0, 0]);

                                CC[2, 1, 0, u, v, w] = s * C[v, 2, 1, 0] * (C[u, 1, 0, 0] * C[w, 3, 1, 1] + C[u, 1, 1, 0] * C[w, 3, 1, 0]);
                                CC[2, 0, 1, u, v, w] = s * C[w, 3, 1, 0] * (C[u, 1, 0, 0] * C[v, 2, 1, 1] + C[u, 1, 0, 1] * C[v, 2, 1, 0]);
                                CC[1, 2, 0, u, v, w] = s * C[u, 1, 1, 0] * (C[v, 2, 0, 0] * C[w, 3, 1, 1] + C[v, 2, 1, 0] * C[w, 3, 0, 1]);
                                CC[1, 0, 2, u, v, w] = s * C[u, 1, 0, 1] * (C[v, 2, 1, 1] * C[w, 3, 0, 0] + C[v, 2, 0, 1] * C[w, 3, 1, 0]);
                                CC[0, 2, 1, u, v, w] = s * C[w, 3, 0, 1] * (C[u, 1, 1, 1] * C[v, 2, 0, 0] + C[u, 1, 1, 0] * C[v, 2, 0, 1]);
                                CC[0, 1, 2, u, v, w] = s * C[v, 2, 0, 1] * (C[u, 1, 1, 1] * C[w, 3, 0, 0] + C[u, 1, 0, 1] * C[w, 3, 0, 1]);

                                CC[2, 2, 0, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 1, 0] * C[w, 3, 1, 1]);
                                CC[2, 0, 2, u, v, w] = s * (C[u, 1, 0, 1] * C[v, 2, 1, 1] * C[w, 3, 1, 0]);
                                CC[0, 2, 2, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 0, 1] * C[w, 3, 0, 1]);

                                CC[2, 1, 1, u, v, w] = s * (C[u, 1, 0, 1] * C[v, 2, 1, 0] * C[w, 3, 1, 1] + C[u, 1, 1, 0] * C[v, 2, 1, 1] * C[w, 3, 1, 0]);
                                CC[1, 2, 1, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 1] + C[u, 1, 1, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 1]);
                                CC[1, 1, 2, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 0, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[v, 2, 1, 1] * C[w, 3, 0, 1]);

                                CC[1, 1, 1, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 1] + C[u, 1, 0, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 1] + C[u, 1, 0, 0] * C[v, 2, 1, 1] * C[w, 3, 0, 1] +
                                                C[u, 1, 1, 1] * C[v, 2, 0, 0] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[v, 2, 0, 0] * C[w, 3, 1, 1] + C[u, 1, 1, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 1, 0] * C[v, 2, 1, 1] * C[w, 3, 0, 0]);

                                CC[2, 2, 2, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 1, 1] * C[w, 3, 1, 1]);

                                CC[2, 2, 1, u, v, w] = s * C[w, 3, 1, 1] * (C[u, 1, 1, 1] * C[v, 2, 1, 0] + C[u, 1, 1, 0] * C[v, 2, 1, 1]);
                                CC[2, 1, 2, u, v, w] = s * C[v, 2, 1, 1] * (C[u, 1, 1, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[w, 3, 1, 1]);
                                CC[1, 2, 2, u, v, w] = s * C[u, 1, 1, 1] * (C[v, 2, 1, 1] * C[w, 3, 0, 1] + C[v, 2, 0, 1] * C[w, 3, 1, 1]);
                            }
                #endregion
                double[, ,] Coef = new double[3, 3, 3];
                double J = 0;
                for (int u = 0; u <= 2; u++)
                    for (int v = 0; v <= 2; v++)
                        for (int w = 0; w <= 2; w++)
                        {
                            Coef[u, v, w] = CC[u, v, w, 1, 2, 3] + CC[u, v, w, 1, 3, 2] + CC[u, v, w, 2, 1, 3] + CC[u, v, w, 2, 3, 1] + CC[u, v, w, 3, 1, 2] + CC[u, v, w, 3, 2, 1];
                            if (c1 * u + c2 * v + c3 * w == 0)
                                J = J + Coef[u, v, w] * T;
                            else
                                J = J + Coef[u, v, w] * (Math.Exp((c1 * u + c2 * v + c3 * w) * T) - 1) / (c1 * u + c2 * v + c3 * w);
                        }
                //int qoqo = 0;
                //if (J < 0)
                //    qoqo++;
                if (Storage.GridInfo.Iinv != Storage.GridInfo.Jinv)
                    return -J;
                else return J;
            }
            */
            #endregion
            /// <summary>
            /// Расчет реального времени полета
            /// </summary>
            /// <param name="Point"></param>
            /// <param name="T"></param>
            /// <param name="a1"></param>
            /// <param name="a2"></param>
            /// <param name="a3"></param>
            /// <param name="c1"></param>
            /// <param name="c2"></param>
            /// <param name="c3"></param>
            /// <returns></returns>
            double getTau4(CLine.CPoint Point, double T, double a1, double a2, double a3, double c1, double c2, double c3)
            {
                double epsilon = leps * Density;
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(Point.Index.i, Point.Index.j, Point.Index.k);

                double[, ,] xx = new double[2, 2, 2];
                double[, ,] yy = new double[2, 2, 2];
                double[, ,] zz = new double[2, 2, 2];

                for (int i = 0; i <= 1; i++)
                    for (int j = 0; j <= 1; j++)
                        for (int k = 0; k <= 1; k++)
                        {
                            xx[i, j, k] = (double)coord[i, j, k].X;
                            yy[i, j, k] = (double)coord[i, j, k].Y;
                            zz[i, j, k] = (double)coord[i, j, k].Z;
                        }

                // входные координаты альфа, бетта, гамма
                double a0 = Point.Coords.a;
                double b0 = Point.Coords.b;
                double c0 = Point.Coords.c;

                double[] q0 = new double[4];
                double[] q1 = new double[4];

                bool[] IsSmall = new bool[4];
                //альфа, бетта и гамма представляем ввиде q0+q1*e^(cT)
                //если cT малы, заменяем (e^(cT)-1)/c на T.
                //тогда вместо q0+q1*e^(cT) получаем q0+q1*T
                #region q
                IsSmall[1] = (Math.Abs(c1 * T) <= epsilon);
                IsSmall[2] = (Math.Abs(c2 * T) <= epsilon);
                IsSmall[3] = (Math.Abs(c3 * T) <= epsilon);
                if (!IsSmall[1])
                {
                    q1[1] = (a1 + a0 * c1) / c1;
                    q0[1] = a0 - q1[1];
                }
                else
                {
                    q1[1] = a1 + a0 * c1;
                    q0[1] = a0;
                }
                if (!IsSmall[2])
                {
                    q1[2] = (a2 + b0 * c2) / c2;
                    q0[2] = b0 - q1[2];
                }
                else
                {
                    q1[2] = a2 + b0 * c2;
                    q0[2] = b0;
                }
                if (!IsSmall[3])
                {
                    q1[3] = (a3 + c0 * c3) / c3;
                    q0[3] = c0 - q1[3];
                }
                else
                {
                    q1[3] = a3 + c0 * c3;
                    q0[3] = c0;
                }
                #endregion
                // дельты по ячейке во всех направлениях
                #region D
                double[, , , , ,] D = new double[4, 4, 4, 2, 2, 2];
                for (int i = 0; i <= 1; i++)
                    for (int j = 0; j <= 1; j++)
                        for (int k = 0; k <= 1; k++)
                        {
                            D[1, 1, 1, 1, j, k] = xx[1, j, k] - xx[0, j, k];
                            D[1, 2, 2, i, 1, k] = xx[i, 1, k] - xx[i, 0, k];
                            D[1, 3, 3, i, j, 1] = xx[i, j, 1] - xx[i, j, 0];

                            D[2, 1, 1, 1, j, k] = yy[1, j, k] - yy[0, j, k];
                            D[2, 2, 2, i, 1, k] = yy[i, 1, k] - yy[i, 0, k];
                            D[2, 3, 3, i, j, 1] = yy[i, j, 1] - yy[i, j, 0];

                            D[3, 1, 1, 1, j, k] = zz[1, j, k] - zz[0, j, k];
                            D[3, 2, 2, i, 1, k] = zz[i, 1, k] - zz[i, 0, k];
                            D[3, 3, 3, i, j, 1] = zz[i, j, 1] - zz[i, j, 0];
                        }

                for (int i = 1; i <= 2; i++)
                    for (int j = i + 1; j <= 3; j++)
                        if (i == 1)
                            for (int k = 1; k <= 3; k++)
                            {
                                D[k, 1, j, 1, 1, 1] = D[k, j, j, 1, 1, 1] - D[k, j, j, 0, 1, 1];
                                if (j == 2)
                                    D[k, 1, 2, 1, 1, 0] = D[k, 2, 2, 1, 1, 0] - D[k, 2, 2, 0, 1, 0];
                                else
                                    D[k, 1, 3, 1, 0, 1] = D[k, 3, 3, 1, 0, 1] - D[k, 3, 3, 0, 0, 1];
                                D[k, j, 1, 1, 1, 1] = D[k, 1, j, 1, 1, 1];
                                D[k, j, 1, 1, 0, 1] = D[k, 1, j, 1, 0, 1];
                                D[k, j, 1, 1, 1, 0] = D[k, 1, j, 1, 1, 0];
                            }
                        else
                            for (int k = 1; k <= 3; k++)
                            {
                                D[k, 2, j, 1, 1, 1] = D[k, j, j, 1, 1, 1] - D[k, j, j, 1, 0, 1];
                                D[k, 2, j, 0, 1, 1] = D[k, j, j, 0, 1, 1] - D[k, j, j, 0, 0, 1];
                                D[k, j, 2, 1, 1, 1] = D[k, 2, j, 1, 1, 1];
                                D[k, j, 2, 0, 1, 1] = D[k, 2, j, 0, 1, 1];
                            }

                for (int k = 1; k <= 3; k++)
                {
                    D[k, 1, 0, 1, 1, 1] = D[k, 2, 3, 1, 1, 1] - D[k, 2, 3, 0, 1, 1];
                    D[k, 2, 0, 1, 1, 1] = D[k, 1, 0, 1, 1, 1];
                    D[k, 3, 0, 1, 1, 1] = D[k, 1, 0, 1, 1, 1];
                }
                #endregion
                // коэффициенты в производной при экспонентах
                // первый индекс - координата (X,Y,Z)
                // второй индекс - аргумент дифференцирования (альфа, бетта, гамма)
                // третий и четвертый индексы определяют при какой экспоненте данный коэффициент
                // 0,0 - свободный член; 0,1 - cj*T; 1,0 - ci*T; 1,1 - (ci+cj)*T
                #region C
                double[, , ,] C = new double[4, 4, 2, 2];
                for (int k = 1; k <= 3; k++)
                {
                    C[k, 1, 0, 0] = D[k, 1, 1, 1, 0, 0] + q0[2] * q0[3] * D[k, 1, 0, 1, 1, 1] + q0[2] * D[k, 2, 1, 1, 1, 0] + q0[3] * D[k, 3, 1, 1, 0, 1];
                    C[k, 1, 0, 1] = q1[3] * (q0[2] * D[k, 1, 0, 1, 1, 1] + D[k, 1, 3, 1, 0, 1]);
                    C[k, 1, 1, 0] = q1[2] * (q0[3] * D[k, 1, 0, 1, 1, 1] + D[k, 1, 2, 1, 1, 0]);
                    C[k, 1, 1, 1] = q1[2] * q1[3] * D[k, 1, 0, 1, 1, 1];

                    C[k, 2, 0, 0] = D[k, 2, 2, 0, 1, 0] + q0[1] * q0[3] * D[k, 2, 0, 1, 1, 1] + q0[1] * D[k, 1, 2, 1, 1, 0] + q0[3] * D[k, 3, 2, 0, 1, 1];
                    C[k, 2, 0, 1] = q1[3] * (q0[1] * D[k, 2, 0, 1, 1, 1] + D[k, 2, 3, 0, 1, 1]);
                    C[k, 2, 1, 0] = q1[1] * (q0[3] * D[k, 2, 0, 1, 1, 1] + D[k, 2, 1, 1, 1, 0]);
                    C[k, 2, 1, 1] = q1[1] * q1[3] * D[k, 2, 0, 1, 1, 1];

                    C[k, 3, 0, 0] = D[k, 3, 3, 0, 0, 1] + q0[1] * q0[2] * D[k, 3, 0, 1, 1, 1] + q0[1] * D[k, 1, 3, 1, 0, 1] + q0[2] * D[k, 2, 3, 0, 1, 1];
                    C[k, 3, 0, 1] = q1[2] * (q0[1] * D[k, 3, 0, 1, 1, 1] + D[k, 3, 2, 0, 1, 1]);
                    C[k, 3, 1, 0] = q1[1] * (q0[2] * D[k, 3, 0, 1, 1, 1] + D[k, 3, 1, 1, 0, 1]);
                    C[k, 3, 1, 1] = q1[1] * q1[2] * D[k, 3, 0, 1, 1, 1];
                }
                #endregion
                // раскрытие определителя
                // определитель представляем линейной комбинацией экспонент (полиномов/экспоненты*полиномы в случае малых c*T)
                #region CC
                double[, , , , ,] CC = new double[3, 3, 3, 4, 4, 4];
                int s;
                for (int u = 1; u <= 3; u++)
                    for (int v = 1; v <= 3; v++)
                        for (int w = 1; w <= 3; w++)
                            if ((u != v) && (u != w) && (v != w))
                            {
                                s = -Math.Sign((u - v) * (u - w) * (v - w));
                                // u - координата дифференцирования по a, v - по b, w - по c
                                CC[0, 0, 0, u, v, w] = s * C[u, 1, 0, 0] * C[v, 2, 0, 0] * C[w, 3, 0, 0];

                                CC[1, 0, 0, u, v, w] = s * C[u, 1, 0, 0] * (C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[v, 2, 0, 0] * C[w, 3, 1, 0]);
                                CC[0, 1, 0, u, v, w] = s * C[v, 2, 0, 0] * (C[u, 1, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 0, 0] * C[w, 3, 0, 1]);
                                CC[0, 0, 1, u, v, w] = s * C[w, 3, 0, 0] * (C[u, 1, 0, 1] * C[v, 2, 0, 0] + C[u, 1, 0, 0] * C[w, 3, 0, 1]);

                                CC[2, 0, 0, u, v, w] = s * C[u, 1, 0, 0] * C[v, 2, 1, 0] * C[w, 3, 1, 0];
                                CC[0, 2, 0, u, v, w] = s * C[u, 1, 1, 0] * C[v, 2, 0, 0] * C[w, 3, 0, 1];
                                CC[0, 0, 2, u, v, w] = s * C[u, 1, 0, 1] * C[v, 2, 0, 1] * C[w, 3, 0, 0];

                                CC[1, 1, 0, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 1, 0] * C[v, 2, 0, 0] * C[w, 3, 1, 0] + C[u, 1, 0, 0] * C[v, 2, 1, 0] * C[w, 3, 0, 1] + C[u, 1, 0, 0] * C[v, 2, 0, 0] * C[w, 3, 1, 1]);
                                CC[1, 0, 1, u, v, w] = s * (C[u, 1, 0, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 0, 1] * C[v, 2, 0, 0] * C[w, 3, 1, 0] + C[u, 1, 0, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 0] * C[v, 2, 1, 1] * C[w, 3, 0, 0]);
                                CC[0, 1, 1, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 0, 1] * C[w, 3, 0, 0] + C[u, 1, 0, 1] * C[v, 2, 0, 0] * C[w, 3, 0, 1] + C[u, 1, 0, 0] * C[v, 2, 0, 1] * C[w, 3, 0, 1] + C[u, 1, 1, 1] * C[v, 2, 0, 0] * C[w, 3, 0, 0]);

                                CC[2, 1, 0, u, v, w] = s * C[v, 2, 1, 0] * (C[u, 1, 0, 0] * C[w, 3, 1, 1] + C[u, 1, 1, 0] * C[w, 3, 1, 0]);
                                CC[2, 0, 1, u, v, w] = s * C[w, 3, 1, 0] * (C[u, 1, 0, 0] * C[v, 2, 1, 1] + C[u, 1, 0, 1] * C[v, 2, 1, 0]);
                                CC[1, 2, 0, u, v, w] = s * C[u, 1, 1, 0] * (C[v, 2, 0, 0] * C[w, 3, 1, 1] + C[v, 2, 1, 0] * C[w, 3, 0, 1]);
                                CC[1, 0, 2, u, v, w] = s * C[u, 1, 0, 1] * (C[v, 2, 1, 1] * C[w, 3, 0, 0] + C[v, 2, 0, 1] * C[w, 3, 1, 0]);
                                CC[0, 2, 1, u, v, w] = s * C[w, 3, 0, 1] * (C[u, 1, 1, 1] * C[v, 2, 0, 0] + C[u, 1, 1, 0] * C[v, 2, 0, 1]);
                                CC[0, 1, 2, u, v, w] = s * C[v, 2, 0, 1] * (C[u, 1, 1, 1] * C[w, 3, 0, 0] + C[u, 1, 0, 1] * C[w, 3, 0, 1]);

                                CC[2, 2, 0, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 1, 0] * C[w, 3, 1, 1]);
                                CC[2, 0, 2, u, v, w] = s * (C[u, 1, 0, 1] * C[v, 2, 1, 1] * C[w, 3, 1, 0]);
                                CC[0, 2, 2, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 0, 1] * C[w, 3, 0, 1]);

                                CC[2, 1, 1, u, v, w] = s * (C[u, 1, 0, 1] * C[v, 2, 1, 0] * C[w, 3, 1, 1] + C[u, 1, 1, 0] * C[v, 2, 1, 1] * C[w, 3, 1, 0]);
                                CC[1, 2, 1, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 1] + C[u, 1, 1, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 1]);
                                CC[1, 1, 2, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 0, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[v, 2, 1, 1] * C[w, 3, 0, 1]);

                                CC[1, 1, 1, u, v, w] = s * (C[u, 1, 1, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 1] + C[u, 1, 0, 0] * C[v, 2, 0, 1] * C[w, 3, 1, 1] + C[u, 1, 0, 0] * C[v, 2, 1, 1] * C[w, 3, 0, 1] +
                                                C[u, 1, 1, 1] * C[v, 2, 0, 0] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[v, 2, 0, 0] * C[w, 3, 1, 1] + C[u, 1, 1, 1] * C[v, 2, 1, 0] * C[w, 3, 0, 0] + C[u, 1, 1, 0] * C[v, 2, 1, 1] * C[w, 3, 0, 0]);

                                CC[2, 2, 2, u, v, w] = s * (C[u, 1, 1, 1] * C[v, 2, 1, 1] * C[w, 3, 1, 1]);

                                CC[2, 2, 1, u, v, w] = s * C[w, 3, 1, 1] * (C[u, 1, 1, 1] * C[v, 2, 1, 0] + C[u, 1, 1, 0] * C[v, 2, 1, 1]);
                                CC[2, 1, 2, u, v, w] = s * C[v, 2, 1, 1] * (C[u, 1, 1, 1] * C[w, 3, 1, 0] + C[u, 1, 0, 1] * C[w, 3, 1, 1]);
                                CC[1, 2, 2, u, v, w] = s * C[u, 1, 1, 1] * (C[v, 2, 1, 1] * C[w, 3, 0, 1] + C[v, 2, 0, 1] * C[w, 3, 1, 1]);
                            }
                #endregion
                //StreamWriter sw = new StreamWriter(new FileStream("Coef.txt", FileMode.Append, FileAccess.Write));
                double cc1, cc2, cc3;
                if (IsSmall[1]) cc1 = 0; else cc1 = c1;
                if (IsSmall[2]) cc2 = 0; else cc2 = c2;
                if (IsSmall[3]) cc3 = 0; else cc3 = c3;
                double[, ,] Coef = new double[3, 3, 3];
                double J = 0;
                for (int u = 0; u <= 2; u++)
                    for (int v = 0; v <= 2; v++)
                        for (int w = 0; w <= 2; w++)
                        {
                            int counter = 0;
                            // определяем степень экспоненты
                            double pow = cc1 * u + cc2 * v + cc3 * w;
                            // определяем степень полинома
                            if (IsSmall[1]) counter += u;
                            if (IsSmall[2]) counter += v;
                            if (IsSmall[3]) counter += w;
                            // итоговый коэффициент при соответствующих экспоненте/полиноме
                            Coef[u, v, w] = CC[u, v, w, 1, 2, 3] + CC[u, v, w, 1, 3, 2] + CC[u, v, w, 2, 1, 3] + CC[u, v, w, 2, 3, 1] + CC[u, v, w, 3, 1, 2] + CC[u, v, w, 3, 2, 1];
                            if (pow == 0)
                                if (u + v + w == 0)
                                    // свободный член
                                    J += Coef[u, v, w] * T;
                                else
                                    // полином
                                    J += Coef[u, v, w] * Math.Pow(T, counter + 1) / (counter + 1);
                            else
                            {
                                if (counter != 0) // полином*экспонента
                                {
                                    J += Coef[u, v, w] * Integral(counter, pow, T);
                                }
                                else //экспонента
                                    if (Math.Abs(pow * T) <= epsilon)
                                        J += Coef[u, v, w] * T;
                                    else
                                        J += Coef[u, v, w] * (Math.Exp(pow * T) - 1) / pow;
                            }
                        }
                if (Storage.GridInfo.Iinv != Storage.GridInfo.Jinv)
                {
                    if (J > 0)
                        cc1 = 0;
                    return -J;
                }
                else
                {
                    if (J < 0)
                        cc1 = 0;
                    return J;
                }
            }
            /// <summary>
            /// расчёт интеграла в случае "полином-экспонента"
            /// </summary>
            /// <param name="c"></param>
            /// <param name="pow"></param>
            /// <param name="T"></param>
            /// <returns></returns>
            double Integral(int c, double pow, double T)
            {
                double result = 0;
                if (c == 0)
                    result += (Math.Exp(pow * T) - 1) / pow;
                else
                    result += Math.Pow(T, c) * Math.Exp(pow * T) / pow - (c / pow) * Integral(c - 1, pow, T);

                return result;
            }

            double minPos(double[] input, ref int k)
            {
                double min = double.MaxValue;
                k = 0;
                for (int i = 0; i < input.Length; i++)
                {
                    if (input[i] > 0 && input[i] < min)
                    {
                        min = input[i];
                        k = i;
                    }
                }
                return min == double.MaxValue ? -1 : min;
            }
        }
    }
}