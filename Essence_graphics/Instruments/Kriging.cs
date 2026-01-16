using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Diagnostics;
using System.IO;
using ZedGraph;
using BytesRoad;
using System.Reflection;
using System.Net;
using System.Net.Sockets;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class Kriging
        {
            CStorage storage;

            public Kriging(CStorage Storage)
            {
                storage = Storage;
            }

            public class Kr
            {
                public CStorage.CInitialProperty Property;
                public TreeNode tn;
                public List<CString> Strings = new List<CString>();

                public class CString
                {
                    public CString(string Comment, int I, int J, int K1, int K2, float Mult)
                    {
                        this.comment = Comment;
                        this.i = I;
                        this.j = J;
                        this.k1 = K1;
                        this.k2 = K2;
                        this.mult = Mult;
                    }
                    public string comment;
                    public int i;
                    public int j;
                    public int k1;
                    public int k2;
                    public float mult;
                }
                public class Variogramm
                {
                    public class Pair
                    {
                        public double x, y;
                        public Pair()
                        {
                            x = 0;
                            y = 0;
                        }
                        public Pair (double X, double Y)
                        {
                            x = X;
                            y = Y;
                        }
                    }
                    
                    public double MaxR;

                    public double minR;

                    public double Angle;

                    public List<Pair> Var = new List<Pair>();

                    public int ContainDist(double h)
                    {
                        foreach (Pair p in Var)
                        {
                            if (Math.Abs(p.x-h)<0.01)
                            {
                                return Var.IndexOf(p);
                            }
                        }
                        return -1;
                    }
                    public Variogramm()
                    {
                        
                    }
                }

            }

            public void BuildVariogram(List<Kr.CString> Strings)
            {
                foreach (Kr.CString str in Strings)
                {
                    int num = Strings.IndexOf(str);
                    for (int i = 0; i < Strings.Count; i++)
                    {
                        if (i != num)
                        {
                            float dist = GDP(str.i,str.j,Strings[i].i,Strings[i].j);

                         }
                    }
                }
            }
            public float GDP(int i1, int j1, int i2, int j2)
            {
                return (storage.Cell.CenterX(i1, j1) - storage.Cell.CenterX(i2, j2)) * (storage.Cell.CenterX(i1, j1) - storage.Cell.CenterX(i2, j2)) + (storage.Cell.CenterY(i1, j1) - storage.Cell.CenterY(i2, j2)) * (storage.Cell.CenterY(i1, j1) - storage.Cell.CenterY(i2, j2));
            }
        }

    }

}
