using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public partial class CStreamline
        {
            double[] GetABC(int i, int j, int k, double[] xyz, int direction)
            {
                double E = 1E-6;
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(i, j, k);

                //StreamWriter sw = new StreamWriter(new FileStream("aby.txt", FileMode.Append, FileAccess.Write));
                double[] result = new double[3];

                double[][] af = new double[4][];

                af[0] = new double[3];
                af[1] = new double[3];
                af[2] = new double[3];
                af[3] = new double[3];

                int mm = 0, nn = 0, ll = 0;

                double[][] r = new double[3][];
                r[0] = new double[3];
                r[1] = new double[3];
                r[2] = new double[3];

                //int ii = 1, jj = 1, kk = 1;

                double c = 0, d1 = 0, d2 = 0;

                switch (direction)
                # region switch
                {
                    case 0: // I+
                        result[0] = 1;
                        mm = 1;
                        nn = 2;
                        af[0][0] = (double)coord[1, 0, 0].X;
                        af[0][1] = (double)coord[1, 0, 0].Y;
                        af[0][2] = (double)coord[1, 0, 0].Z;
                        af[1][0] = (double)coord[1, 1, 0].X;
                        af[1][1] = (double)coord[1, 1, 0].Y;
                        af[1][2] = (double)coord[1, 1, 0].Z;
                        af[2][0] = (double)coord[1, 0, 1].X;
                        af[2][1] = (double)coord[1, 0, 1].Y;
                        af[2][2] = (double)coord[1, 0, 1].Z;
                        af[3][0] = (double)coord[1, 1, 1].X;
                        af[3][1] = (double)coord[1, 1, 1].Y;
                        af[3][2] = (double)coord[1, 1, 1].Z;
                        break;
                    case 1: //I-
                        result[0] = 0;
                        mm = 1;
                        nn = 2;
                        //ii = 0;
                        af[0][0] = (double)coord[0, 0, 0].X;
                        af[0][1] = (double)coord[0, 0, 0].Y;
                        af[0][2] = (double)coord[0, 0, 0].Z;
                        af[1][0] = (double)coord[0, 1, 0].X;
                        af[1][1] = (double)coord[0, 1, 0].Y;
                        af[1][2] = (double)coord[0, 1, 0].Z;
                        af[2][0] = (double)coord[0, 0, 1].X;
                        af[2][1] = (double)coord[0, 0, 1].Y;
                        af[2][2] = (double)coord[0, 0, 1].Z;
                        af[3][0] = (double)coord[0, 1, 1].X;
                        af[3][1] = (double)coord[0, 1, 1].Y;
                        af[3][2] = (double)coord[0, 1, 1].Z;
                        break;
                    case 2: //J+
                        result[1] = 1;
                        nn = 2;
                        ll = 1;
                        af[0][0] = (double)coord[0, 1, 0].X;
                        af[0][1] = (double)coord[0, 1, 0].Y;
                        af[0][2] = (double)coord[0, 1, 0].Z;
                        af[1][0] = (double)coord[1, 1, 0].X;
                        af[1][1] = (double)coord[1, 1, 0].Y;
                        af[1][2] = (double)coord[1, 1, 0].Z;
                        af[2][0] = (double)coord[0, 1, 1].X;
                        af[2][1] = (double)coord[0, 1, 1].Y;
                        af[2][2] = (double)coord[0, 1, 1].Z;
                        af[3][0] = (double)coord[1, 1, 1].X;
                        af[3][1] = (double)coord[1, 1, 1].Y;
                        af[3][2] = (double)coord[1, 1, 1].Z;
                        break;
                    case 3: //J-
                        result[1] = 0;
                        ll = 1;
                        nn = 2;
                        //jj = 0;
                        af[0][0] = (double)coord[0, 0, 0].X;
                        af[0][1] = (double)coord[0, 0, 0].Y;
                        af[0][2] = (double)coord[0, 0, 0].Z;
                        af[1][0] = (double)coord[1, 0, 0].X;
                        af[1][1] = (double)coord[1, 0, 0].Y;
                        af[1][2] = (double)coord[1, 0, 0].Z;
                        af[2][0] = (double)coord[0, 0, 1].X;
                        af[2][1] = (double)coord[0, 0, 1].Y;
                        af[2][2] = (double)coord[0, 0, 1].Z;
                        af[3][0] = (double)coord[1, 0, 1].X;
                        af[3][1] = (double)coord[1, 0, 1].Y;
                        af[3][2] = (double)coord[1, 0, 1].Z;
                        break;
                    case 4: //K+
                        result[2] = 1;
                        ll = 2;
                        nn = 1;
                        af[0][0] = (double)coord[0, 0, 1].X;
                        af[0][1] = (double)coord[0, 0, 1].Y;
                        af[0][2] = (double)coord[0, 0, 1].Z;
                        af[1][0] = (double)coord[1, 0, 1].X;
                        af[1][1] = (double)coord[1, 0, 1].Y;
                        af[1][2] = (double)coord[1, 0, 1].Z;
                        af[2][0] = (double)coord[0, 1, 1].X;
                        af[2][1] = (double)coord[0, 1, 1].Y;
                        af[2][2] = (double)coord[0, 1, 1].Z;
                        af[3][0] = (double)coord[1, 1, 1].X;
                        af[3][1] = (double)coord[1, 1, 1].Y;
                        af[3][2] = (double)coord[1, 1, 1].Z;
                        break;
                    case 5: //K-
                        result[2] = 0;
                        ll = 2;
                        nn = 1;
                        //kk = 0;
                        af[0][0] = (double)coord[0, 0, 0].X;
                        af[0][1] = (double)coord[0, 0, 0].Y;
                        af[0][2] = (double)coord[0, 0, 0].Z;
                        af[1][0] = (double)coord[1, 0, 0].X;
                        af[1][1] = (double)coord[1, 0, 0].Y;
                        af[1][2] = (double)coord[1, 0, 0].Z;
                        af[2][0] = (double)coord[0, 1, 0].X;
                        af[2][1] = (double)coord[0, 1, 0].Y;
                        af[2][2] = (double)coord[0, 1, 0].Z;
                        af[3][0] = (double)coord[1, 1, 0].X;
                        af[3][1] = (double)coord[1, 1, 0].Y;
                        af[3][2] = (double)coord[1, 1, 0].Z;
                        break;
                }
                # endregion switch

                double[] zero = new double[3];

                zero[0] = af[0][0];
                zero[1] = af[0][1];
                zero[2] = af[0][2];

                af[0] = vect(zero, af[0]);
                af[1] = vect(zero, af[1]);
                af[2] = vect(zero, af[2]);
                af[3] = vect(zero, af[3]);

                d1 = dist(af[1], af[0]);
                d2 = dist(af[2], af[0]);

                double[] norm = vect_vect(af[1], af[2]);

                if (d1 == 0)
                {
                    norm = vect_vect(af[2], af[3]);
                    if (dist_sq(af[0], norm) != 0)
                    {
                        af[1] = vect_scal(ort(vect_vect(norm, af[2])), 0.01);
                    }
                    else
                    {
                        af[1][mm] += 0.01;
                        af[3][mm] += 0.01;
                        af[3][nn] += 0.01;
                    }
                    d1 = 0.01;
                    norm = vect_vect(af[1], af[2]);
                }
                if (d2 == 0)
                {
                    norm = vect_vect(af[1], af[3]);
                    if (dist_sq(norm, af[0]) != 0)
                    {
                        af[2] = vect_scal(ort(vect_vect(norm, af[1])), 0.01);
                        d2 = 0.01;
                    }
                    else
                    {
                        af[2][nn] += 0.01;
                        af[3][nn] += 0.01;
                        af[3][mm] += 0.01;
                        d2 = 0.01;
                    }
                    norm = vect_vect(af[1], af[2]);
                }

                c = sqal(af[1], af[2]);
                c /= (d1 * d2);

                r[mm][0] = 0;
                r[mm][1] = d1;
                r[mm][2] = d2 * c;

                r[nn][0] = 0;
                r[nn][1] = 0;
                r[nn][2] = d2 * Math.Sqrt(1 - c * c) * Math.Sign(af[2][nn]);

                r[ll] = vect_vect(r[mm], r[nn]);

                double[][] coef = new double[3][];
                coef[mm] = new double[3];
                coef[nn] = new double[3];
                double det = mix(norm, af[1], af[2]);
                if (det == 0)
                    return null;

                coef[mm][0] = (r[mm][2] * (norm[1] * af[1][2] - af[1][1] * norm[2]) - r[mm][1] * (norm[1] * af[2][2] - af[2][1] * norm[2])) / det;
                coef[mm][1] = (-r[mm][2] * (norm[0] * af[1][2] - norm[2] * af[1][0]) + r[mm][1] * (norm[0] * af[2][2] - norm[2] * af[2][0])) / det;
                coef[mm][2] = (r[mm][2] * (norm[0] * af[1][1] - norm[1] * af[1][0]) - r[mm][1] * (norm[0] * af[2][1] - norm[1] * af[2][0])) / det;

                coef[nn][0] = (r[nn][2] * (norm[1] * af[1][2] - af[1][1] * norm[2])) / det;
                coef[nn][1] = (-r[nn][2] * (norm[0] * af[1][2] - norm[2] * af[1][0])) / det;
                coef[nn][2] = (r[nn][2] * (norm[0] * af[1][1] - norm[1] * af[1][0])) / det;

                double[,] dot1 = new double[2, 2];
                double[,] dot2 = new double[2, 2];

                dot1[0, 0] = r[mm][0];
                dot1[1, 0] = r[mm][1];
                dot1[0, 1] = r[mm][2];
                dot1[1, 1] = af[3][0] * coef[mm][0] + af[3][1] * coef[mm][1] + af[3][2] * coef[mm][2];

                dot2[0, 0] = 0;
                dot2[1, 0] = 0;
                dot2[0, 1] = r[nn][2];
                dot2[1, 1] = af[3][0] * coef[nn][0] + af[3][1] * coef[nn][1] + af[3][2] * coef[nn][2];

                if (Math.Abs(dot1[1, 1]) < E)
                    dot1[1, 1] = 0;

                if (Math.Abs(dot2[1, 1]) < E)
                    dot2[1, 1] = 0.01;

                double X = (xyz[0] - zero[0]) * coef[mm][0] + (xyz[1] - zero[1]) * coef[mm][1] + (xyz[2] - zero[2]) * coef[mm][2];
                double Y = (xyz[0] - zero[0]) * coef[nn][0] + (xyz[1] - zero[1]) * coef[nn][1] + (xyz[2] - zero[2]) * coef[nn][2];

                if (Math.Abs(X) < E)
                    X = 0;
                if (Math.Abs(Y) < E)
                    Y = 0;

                coef[0] = new double[3];
                coef[1] = new double[3];
                coef[2] = new double[3];

                coef[0][0] = dot1[1, 0];
                coef[0][1] = dot2[1, 0];
                coef[0][2] = dot1[1, 0] * dot2[1, 0];

                coef[1][0] = dot1[0, 1];
                coef[1][1] = dot2[0, 1];
                coef[1][2] = dot1[0, 1] * dot2[0, 1];

                coef[2][0] = dot1[1, 1];
                coef[2][1] = dot2[1, 1];
                coef[2][2] = dot1[1, 1] * dot2[1, 1];

                det = mix(coef[0], coef[1], coef[2]);

                if (det == 0)
                    return null;

                double[] Ca = new double[3]; // detA.Gauss(Aa);
                double[] Cb = new double[3]; // detA.Gauss(Ab);

                Cb[0] = (-(coef[0][1] * coef[2][2] - coef[0][2] * coef[2][1]) + (coef[0][1] * coef[1][2] - coef[0][2] * coef[1][1])) / det;
                Cb[1] = ((coef[0][0] * coef[2][2] - coef[0][2] * coef[2][0]) - (coef[0][0] * coef[1][2] - coef[0][2] * coef[1][0])) / det;
                Cb[2] = (-(coef[0][0] * coef[2][1] - coef[0][1] * coef[2][0]) + (coef[0][0] * coef[1][1] - coef[0][1] * coef[1][0])) / det;

                Ca[0] = ((coef[1][1] * coef[2][2] - coef[1][2] * coef[2][1]) + (coef[0][1] * coef[1][2] - coef[0][2] * coef[1][1])) / det;
                Ca[1] = (-(coef[1][0] * coef[2][2] - coef[1][2] * coef[2][0]) - (coef[0][0] * coef[1][2] - coef[0][2] * coef[1][0])) / det;
                Ca[2] = ((coef[1][0] * coef[2][1] - coef[2][0] * coef[1][1]) + (coef[0][0] * coef[1][1] - coef[1][0] * coef[0][1])) / det;

                result[mm] = Ca[0] * X + Ca[1] * Y + Ca[2] * X * Y;
                result[nn] = Cb[0] * X + Cb[1] * Y + Cb[2] * X * Y;
                //if (result[nn] > 1 || result[nn] < 0)
                //result[nn] = 0.5;
                int sss = 0;
                if (result.Max() > 1 || result.Min() < 0)
                {
                    sss++;
                    string str = X + " " + Y + " " + dot1[1, 0] + " " + dot2[1, 0] + " " + dot1[0, 1] + " " + dot2[0, 1] + " " + dot1[1, 1] + " " + dot2[1, 1];
                    str += " " + xyz[mm] + " " + xyz[nn] + " " + zero[mm] + " " + zero[nn] + " " + (af[1][mm] + zero[mm]) + " " + (af[1][nn] + zero[nn]);
                    str += " " + (af[2][mm] + zero[mm]) + " " + (af[2][nn] + zero[nn]) + " " + (af[3][mm] + zero[mm]) + " " + (af[3][nn] + zero[nn]);
                    //sw.WriteLine(str);
                }
                if (double.IsNaN(result[0]) || double.IsNaN(result[1]) || double.IsNaN(result[2]))
                    sss++;
                //sw.Flush();
                //sw.Close();
                return result;
            }
            /*
            double[] GetABC2(int i, int j, int k, double[] xyz, int direction)
            {
                double E = 1E-6;
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(i, j, k);

                double al, be, ga;

                double[] result = new double[3];

                double[][] af = new double[4][];

                af[0] = new double[3];
                af[1] = new double[3];
                af[2] = new double[3];
                af[3] = new double[3];

                int mm = 0, nn = 0, ll = 0;

                int ii = 1, jj = 1, kk = 1;

                double d1 = 0, d2 = 0, d3 = 0;

                switch (direction)
                # region switch
                {
                    case 0: // I+
                        result[0] = 1;
                        mm = 1;
                        nn = 2;
                        af[0][0] = (double)coord[1, 0, 0].X;
                        af[0][1] = (double)coord[1, 0, 0].Y;
                        af[0][2] = (double)coord[1, 0, 0].Z;
                        af[1][0] = (double)coord[1, 1, 0].X;
                        af[1][1] = (double)coord[1, 1, 0].Y;
                        af[1][2] = (double)coord[1, 1, 0].Z;
                        af[2][0] = (double)coord[1, 0, 1].X;
                        af[2][1] = (double)coord[1, 0, 1].Y;
                        af[2][2] = (double)coord[1, 0, 1].Z;
                        break;
                    case 1: //I-
                        result[0] = 0;
                        mm = 1;
                        nn = 2;
                        ii = 0;
                        af[0][0] = (double)coord[0, 0, 0].X;
                        af[0][1] = (double)coord[0, 0, 0].Y;
                        af[0][2] = (double)coord[0, 0, 0].Z;
                        af[1][0] = (double)coord[0, 1, 0].X;
                        af[1][1] = (double)coord[0, 1, 0].Y;
                        af[1][2] = (double)coord[0, 1, 0].Z;
                        af[2][0] = (double)coord[0, 0, 1].X;
                        af[2][1] = (double)coord[0, 0, 1].Y;
                        af[2][2] = (double)coord[0, 0, 1].Z;
                        break;
                    case 2: //J+
                        result[1] = 1;
                        nn = 2;
                        ll = 1;
                        af[0][0] = (double)coord[0, 1, 0].X;
                        af[0][1] = (double)coord[0, 1, 0].Y;
                        af[0][2] = (double)coord[0, 1, 0].Z;
                        af[1][0] = (double)coord[1, 1, 0].X;
                        af[1][1] = (double)coord[1, 1, 0].Y;
                        af[1][2] = (double)coord[1, 1, 0].Z;
                        af[2][0] = (double)coord[0, 1, 1].X;
                        af[2][1] = (double)coord[0, 1, 1].Y;
                        af[2][2] = (double)coord[0, 1, 1].Z;
                        break;
                    case 3: //J-
                        result[1] = 0;
                        ll = 1;
                        nn = 2;
                        jj = 0;
                        af[0][0] = (double)coord[0, 0, 0].X;
                        af[0][1] = (double)coord[0, 0, 0].Y;
                        af[0][2] = (double)coord[0, 0, 0].Z;
                        af[1][0] = (double)coord[1, 0, 0].X;
                        af[1][1] = (double)coord[1, 0, 0].Y;
                        af[1][2] = (double)coord[1, 0, 0].Z;
                        af[2][0] = (double)coord[0, 0, 1].X;
                        af[2][1] = (double)coord[0, 0, 1].Y;
                        af[2][2] = (double)coord[0, 0, 1].Z;
                        break;
                    case 4: //K+
                        result[2] = 1;
                        ll = 2;
                        nn = 1;
                        af[0][0] = (double)coord[0, 0, 1].X;
                        af[0][1] = (double)coord[0, 0, 1].Y;
                        af[0][2] = (double)coord[0, 0, 1].Z;
                        af[1][0] = (double)coord[1, 0, 1].X;
                        af[1][1] = (double)coord[1, 0, 1].Y;
                        af[1][2] = (double)coord[1, 0, 1].Z;
                        af[2][0] = (double)coord[0, 1, 1].X;
                        af[2][1] = (double)coord[0, 1, 1].Y;
                        af[2][2] = (double)coord[0, 1, 1].Z;
                        break;
                    case 5: //K-
                        result[2] = 0;
                        ll = 2;
                        nn = 1;
                        kk = 0;
                        af[0][0] = (double)coord[0, 0, 0].X;
                        af[0][1] = (double)coord[0, 0, 0].Y;
                        af[0][2] = (double)coord[0, 0, 0].Z;
                        af[1][0] = (double)coord[1, 0, 0].X;
                        af[1][1] = (double)coord[1, 0, 0].Y;
                        af[1][2] = (double)coord[1, 0, 0].Z;
                        af[2][0] = (double)coord[0, 1, 0].X;
                        af[2][1] = (double)coord[0, 1, 0].Y;
                        af[2][2] = (double)coord[0, 1, 0].Z;
                        break;
                }
                # endregion switch

                double[] zero = new double[3];

                zero[0] = af[0][0];
                zero[1] = af[0][1];
                zero[2] = af[0][2];

                af[0] = vect(zero, af[0]);
                af[1] = vect(zero, af[1]);
                af[2] = vect(zero, af[2]);

                af[3][0] = (double)coord[ii, jj, kk].X - zero[0];
                af[3][1] = (double)coord[ii, jj, kk].Y - zero[1];
                af[3][2] = (double)coord[ii, jj, kk].Z - zero[2];

                d1 = dist(af[1], af[0]);
                d2 = dist(af[2], af[0]);
                d3 = dist(af[3], af[0]);

                if (d1 * d2 * d3 != 0)
                {
                    double[] norm = ort(vect_vect(af[1], af[2]));
                    double[] norm1 = new double[3];
                    norm1[mm] = 0;
                    norm1[nn] = 0;
                    norm1[ll] = 1;
                    double[][] coef = new double[3][];
                    coef[0] = new double[3];
                    coef[1] = new double[3];
                    coef[2] = new double[3];
                    double[] node = vect_vect(norm1, norm);

                    if (dist(node, af[0]) == 0)
                    {
                        al = af[1][mm] / d1;
                        double sin_al = Math.Sqrt(1 - al * al) * Math.Sign(af[1][nn]);
                        coef[ll][ll] = 1;
                        coef[ll][mm] = 0;
                        coef[ll][nn] = 0;
                        coef[mm][ll] = 0;
                        coef[nn][ll] = 0;
                        coef[mm][mm] = al;
                        coef[nn][nn] = al;
                        coef[mm][nn] = sin_al;
                        coef[nn][mm] = -sin_al;
                    }
                    else
                    {
                        node = ort(node);
                        al = Math.Abs(node[ll]);
                        be = norm[nn];
                        ga = sqal(af[mm], node) / d1;
                        double sin_al = Math.Sqrt(1 - al * al);
                        double sin_be = Math.Sqrt(1 - be * be);
                        double sin_ga = Math.Sqrt(1 - ga * ga);

                        if (node[mm] * node[ll] < 0)
                        {
                            sin_al *= -1;
                        }

                        double[][] coef2 = new double[3][];
                        coef2[0] = new double[3];
                        coef2[1] = new double[3];
                        coef2[2] = new double[3];

                        coef2[nn][nn] = 1;
                        coef2[nn][mm] = 0;
                        coef2[nn][ll] = 0;
                        coef2[mm][nn] = 0;
                        coef2[ll][nn] = 0;
                        coef2[mm][mm] = be;
                        coef2[ll][ll] = be;
                        coef2[mm][ll] = sin_be;
                        coef2[ll][mm] = -sin_be;

                        coef[mm][mm] = 1;
                        coef[mm][nn] = 0;
                        coef[mm][ll] = 0;
                        coef[nn][mm] = 0;
                        coef[ll][mm] = 0;
                        coef[nn][nn] = al;
                        coef[ll][ll] = al;
                        coef[ll][nn] = sin_al;
                        coef[nn][ll] = -sin_al;

                        coef = matr_matr(coef, coef2);

                        coef2[nn][nn] = 1;
                        coef2[nn][mm] = 0;
                        coef2[nn][ll] = 0;
                        coef2[mm][nn] = 0;
                        coef2[ll][nn] = 0;
                        coef2[mm][mm] = ga;
                        coef2[ll][ll] = ga;
                        coef2[mm][ll] = sin_ga;
                        coef2[ll][mm] = -sin_ga;

                        coef = matr_matr(coef, coef2);
                    }
                    af[1] = matr_vect(coef, af[1]);
                    af[2] = matr_vect(coef, af[2]);
                    af[3] = matr_vect(coef, af[3]);

                    double X = (xyz[0] - zero[0]) * coef[mm][0] + (xyz[1] - zero[1]) * coef[mm][1] + (xyz[2] - zero[2]) * coef[mm][2];
                    double Y = (xyz[0] - zero[0]) * coef[nn][0] + (xyz[1] - zero[1]) * coef[nn][1] + (xyz[2] - zero[2]) * coef[nn][2];

                    coef[0][0] = af[1][mm];
                    coef[0][1] = af[1][nn];
                    coef[0][2] = af[1][mm] * af[1][nn];

                    coef[1][0] = af[2][mm];
                    coef[1][1] = af[2][nn];
                    coef[1][2] = af[2][mm] * af[2][nn];

                    coef[2][0] = af[3][mm];
                    coef[2][1] = af[3][nn];
                    coef[2][2] = af[3][mm] * af[3][nn];

                    double det = mix(coef[0], coef[1], coef[2]);

                    if (det == 0)
                        return null;

                    double[] Ca = new double[3];
                    double[] Cb = new double[3];

                    Cb[0] = (-(coef[0][1] * coef[2][2] - coef[0][2] * coef[2][1]) + (coef[0][1] * coef[1][2] - coef[0][2] * coef[1][1])) / det;
                    Cb[1] = ((coef[0][0] * coef[2][2] - coef[0][2] * coef[2][0]) - (coef[0][0] * coef[1][2] - coef[0][2] * coef[1][0])) / det;
                    Cb[2] = (-(coef[0][0] * coef[2][1] - coef[0][1] * coef[2][0]) + (coef[0][0] * coef[1][1] - coef[0][1] * coef[1][0])) / det;

                    Ca[0] = ((coef[1][1] * coef[2][2] - coef[1][2] * coef[2][1]) + (coef[0][1] * coef[1][2] - coef[0][2] * coef[1][1])) / det;
                    Ca[1] = (-(coef[1][0] * coef[2][2] - coef[1][2] * coef[2][0]) - (coef[0][0] * coef[1][2] - coef[0][2] * coef[1][0])) / det;
                    Ca[2] = ((coef[1][0] * coef[2][1] - coef[2][0] * coef[1][1]) + (coef[0][0] * coef[1][1] - coef[1][0] * coef[0][1])) / det;

                    result[mm] = Ca[0] * X + Ca[1] * Y + Ca[2] * X * Y;
                    result[nn] = Cb[0] * X + Cb[1] * Y + Cb[2] * X * Y;
                }
                else
                {

                }

                return result;
            }
            */
            /// <summary>
            /// Выбор метода определения принадлежности точки грани
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <param name="xyz"></param>
            /// <param name="direction"></param>
            /// <param name="num"></param>
            /// <returns></returns>
            bool OnEdge(int i, int j, int k, double[] xyz, int direction, int num)
            {
                switch (num)
                {
                    case 1:
                        return OnEdge1(i, j, k, xyz, direction);
                    case 2:
                        return OnEdge2(i, j, k, xyz, direction);
                    default:
                        return OnEdge3(i, j, k, xyz, direction);
                }
            }
            /// <summary>
            /// Проверяет методом луча принадлежность точки xyz грани ячейки ijk определяемой direction 
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <param name="xyz"></param>
            /// <param name="direction"></param>
            /// <returns></returns>
            bool OnEdge1(int i, int j, int k, double[] xyz, int direction)
            {
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(i, j, k);
                int i1 = 0, i2 = 1, j1 = 0, j2 = 1, k1 = 0, k2 = 1;

                double[] p1 = new double[3];
                double[] p2 = new double[3];
                double[] p3 = new double[3];
                double[] p4 = new double[3];

                switch (direction)
                # region switch
                {
                    case 0:

                        p1[0] = (double)coord[i2, j1, k1].X;
                        p2[0] = (double)coord[i2, j2, k1].X;
                        p3[0] = (double)coord[i2, j1, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i2, j1, k1].Y;
                        p2[1] = (double)coord[i2, j2, k1].Y;
                        p3[1] = (double)coord[i2, j1, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i2, j1, k1].Z;
                        p2[2] = (double)coord[i2, j2, k1].Z;
                        p3[2] = (double)coord[i2, j1, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 1:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i1, j2, k1].X;
                        p3[0] = (double)coord[i1, j1, k2].X;
                        p4[0] = (double)coord[i1, j2, k2].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i1, j2, k1].Y;
                        p3[1] = (double)coord[i1, j1, k2].Y;
                        p4[1] = (double)coord[i1, j2, k2].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i1, j2, k1].Z;
                        p3[2] = (double)coord[i1, j1, k2].Z;
                        p4[2] = (double)coord[i1, j2, k2].Z;
                        break;
                    case 2:

                        p1[0] = (double)coord[i1, j2, k1].X;
                        p2[0] = (double)coord[i2, j2, k1].X;
                        p3[0] = (double)coord[i1, j2, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i1, j2, k1].Y;
                        p2[1] = (double)coord[i2, j2, k1].Y;
                        p3[1] = (double)coord[i1, j2, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i1, j2, k1].Z;
                        p2[2] = (double)coord[i2, j2, k1].Z;
                        p3[2] = (double)coord[i1, j2, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 3:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i2, j1, k1].X;
                        p3[0] = (double)coord[i1, j1, k2].X;
                        p4[0] = (double)coord[i2, j1, k2].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i2, j1, k1].Y;
                        p3[1] = (double)coord[i1, j1, k2].Y;
                        p4[1] = (double)coord[i2, j1, k2].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i2, j1, k1].Z;
                        p3[2] = (double)coord[i1, j1, k2].Z;
                        p4[2] = (double)coord[i2, j1, k2].Z;
                        break;
                    case 4:

                        p1[0] = (double)coord[i1, j1, k2].X;
                        p2[0] = (double)coord[i2, j1, k2].X;
                        p3[0] = (double)coord[i1, j2, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i1, j1, k2].Y;
                        p2[1] = (double)coord[i2, j1, k2].Y;
                        p3[1] = (double)coord[i1, j2, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i1, j1, k2].Z;
                        p2[2] = (double)coord[i2, j1, k2].Z;
                        p3[2] = (double)coord[i1, j2, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 5:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i2, j1, k1].X;
                        p3[0] = (double)coord[i1, j2, k1].X;
                        p4[0] = (double)coord[i2, j2, k1].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i2, j1, k1].Y;
                        p3[1] = (double)coord[i1, j2, k1].Y;
                        p4[1] = (double)coord[i2, j2, k1].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i2, j1, k1].Z;
                        p3[2] = (double)coord[i1, j2, k1].Z;
                        p4[2] = (double)coord[i2, j2, k1].Z;
                        break;
                }
                # endregion switch

                double[][] l = new double[4][];
                l[0] = vect(p1, p2);
                l[1] = vect(p2, p4);
                l[2] = vect(p4, p3);
                l[3] = vect(p3, p1);

                int non = 0;
                double d1 = Math.Sign(dist(p1, p2));
                double d2 = Math.Sign(dist(p4, p2));
                double d3 = Math.Sign(dist(p4, p3));
                double d4 = Math.Sign(dist(p3, p1));

                if (d1 > 0) non++;
                if (d2 > 0) non++;
                if (d3 > 0) non++;
                if (d4 > 0) non++;

                double[][] m = new double[4][];
                m[0] = vect(p1, xyz);
                m[1] = vect(p2, xyz);
                m[2] = vect(p4, xyz);
                m[3] = vect(p3, xyz);

                if (mix(m[0], m[1], m[2]) > 1E-6)
                    return false;

                double[] c = new double[3];
                c[0] = (d1 * (p1[0] + p2[0]) + d2 * (p2[0] + p4[0]) + d3 * (p3[0] + p4[0]) + d4 * (p1[0] + p3[0])) / (2 * non);
                c[1] = (d1 * (p1[1] + p2[1]) + d2 * (p2[1] + p4[1]) + d3 * (p3[1] + p4[1]) + d4 * (p1[1] + p3[1])) / (2 * non);
                c[2] = (d1 * (p1[2] + p2[2]) + d2 * (p2[2] + p4[2]) + d3 * (p3[2] + p4[2]) + d4 * (p1[2] + p3[2])) / (2 * non);

                double[] r = vect(xyz, c);

                int ii = -1;
                for (int jj = 0; jj <= 2; jj++)
                    if (r[jj] != 0)
                        ii = jj;
                if (ii == -1)
                    return true;

                double[] t = new double[4];
                double[] s = new double[4];

                double[][] n = new double[4][];

                int counter = 0;

                n[0] = vect_vect(r, l[0]);
                n[1] = vect_vect(r, l[1]);
                n[2] = vect_vect(r, l[2]);
                n[3] = vect_vect(r, l[3]);

                if (d1 == 0)
                {
                    t[0] = 2;
                    s[0] = 2;
                }
                else
                {
                    t[0] = mix(m[0], n[0], r) / mix(l[0], n[0], r);
                    s[0] = (l[0][ii] * t[0] - m[0][ii]) / r[ii];
                    if (t[0] >= 0 && t[0] <= 1 && s[0] >= 1)
                        counter++;
                }

                if (d2 == 0)
                {
                    t[1] = 2;
                    s[1] = 2;
                }
                else
                {
                    t[1] = mix(m[1], n[1], r) / mix(l[1], n[1], r);
                    s[1] = (l[1][ii] * t[1] - m[1][ii]) / r[ii];
                    if (t[1] >= 0 && t[1] <= 1 && s[1] >= 1)
                        counter++;
                }

                if (d3 == 0)
                {
                    t[2] = 2;
                    s[2] = 2;
                }
                else
                {
                    t[2] = mix(m[2], n[2], r) / mix(l[2], n[2], r);
                    s[2] = (l[2][ii] * t[2] - m[2][ii]) / r[ii];
                    if (t[2] >= 0 && t[2] <= 1 && s[2] >= 1)
                        counter++;
                }

                if (d4 == 0)
                {
                    t[3] = 2;
                    s[3] = 2;
                }
                else
                {
                    t[3] = mix(m[3], n[3], r) / mix(l[3], n[3], r);
                    s[3] = (l[3][ii] * t[3] - m[3][ii]) / r[ii];
                    if (t[3] >= 0 && t[3] <= 1 && s[3] >= 1)
                        counter++;
                }

                if (counter != 1)
                    counter = 2;
                return (counter == 1);
            }
            /// <summary>
            /// Определяет методом площадей принадлежность точки xyz грани блока ijk, определяемой direction
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <param name="xyz"></param>
            /// <param name="direction"></param>
            /// <returns></returns>
            bool OnEdge2(int i, int j, int k, double[] xyz, int direction)
            {
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(i, j, k);
                int i1 = 0, i2 = 1, j1 = 0, j2 = 1, k1 = 0, k2 = 1;

                double[] p1 = new double[3];
                double[] p2 = new double[3];
                double[] p3 = new double[3];
                double[] p4 = new double[3];

                switch (direction)
                # region switch
                {
                    case 0:

                        p1[0] = (double)coord[i2, j1, k1].X;
                        p2[0] = (double)coord[i2, j2, k1].X;
                        p3[0] = (double)coord[i2, j1, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i2, j1, k1].Y;
                        p2[1] = (double)coord[i2, j2, k1].Y;
                        p3[1] = (double)coord[i2, j1, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i2, j1, k1].Z;
                        p2[2] = (double)coord[i2, j2, k1].Z;
                        p3[2] = (double)coord[i2, j1, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 1:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i1, j2, k1].X;
                        p3[0] = (double)coord[i1, j1, k2].X;
                        p4[0] = (double)coord[i1, j2, k2].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i1, j2, k1].Y;
                        p3[1] = (double)coord[i1, j1, k2].Y;
                        p4[1] = (double)coord[i1, j2, k2].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i1, j2, k1].Z;
                        p3[2] = (double)coord[i1, j1, k2].Z;
                        p4[2] = (double)coord[i1, j2, k2].Z;
                        break;
                    case 2:

                        p1[0] = (double)coord[i1, j2, k1].X;
                        p2[0] = (double)coord[i2, j2, k1].X;
                        p3[0] = (double)coord[i1, j2, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i1, j2, k1].Y;
                        p2[1] = (double)coord[i2, j2, k1].Y;
                        p3[1] = (double)coord[i1, j2, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i1, j2, k1].Z;
                        p2[2] = (double)coord[i2, j2, k1].Z;
                        p3[2] = (double)coord[i1, j2, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 3:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i2, j1, k1].X;
                        p3[0] = (double)coord[i1, j1, k2].X;
                        p4[0] = (double)coord[i2, j1, k2].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i2, j1, k1].Y;
                        p3[1] = (double)coord[i1, j1, k2].Y;
                        p4[1] = (double)coord[i2, j1, k2].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i2, j1, k1].Z;
                        p3[2] = (double)coord[i1, j1, k2].Z;
                        p4[2] = (double)coord[i2, j1, k2].Z;
                        break;
                    case 4:

                        p1[0] = (double)coord[i1, j1, k2].X;
                        p2[0] = (double)coord[i2, j1, k2].X;
                        p3[0] = (double)coord[i1, j2, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i1, j1, k2].Y;
                        p2[1] = (double)coord[i2, j1, k2].Y;
                        p3[1] = (double)coord[i1, j2, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i1, j1, k2].Z;
                        p2[2] = (double)coord[i2, j1, k2].Z;
                        p3[2] = (double)coord[i1, j2, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 5:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i2, j1, k1].X;
                        p3[0] = (double)coord[i1, j2, k1].X;
                        p4[0] = (double)coord[i2, j2, k1].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i2, j1, k1].Y;
                        p3[1] = (double)coord[i1, j2, k1].Y;
                        p4[1] = (double)coord[i2, j2, k1].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i2, j1, k1].Z;
                        p3[2] = (double)coord[i1, j2, k1].Z;
                        p4[2] = (double)coord[i2, j2, k1].Z;
                        break;
                }
                # endregion switch

                #region Geron_square
                double d1 = dist(p1, p2);
                double d2 = dist(p4, p2);
                double d3 = dist(p4, p3);
                double d4 = dist(p3, p1);
                double d0 = dist(p1, p4);
                double[] m = new double[4];
                m[0] = dist(p1, xyz);
                m[1] = dist(p2, xyz);
                m[2] = dist(p4, xyz);
                m[3] = dist(p3, xyz);
                double sq = Geron(d1, d2, d0) + Geron(d0, d3, d4);
                double sq1 = Geron(m[0], m[1], d1) + Geron(m[0], m[3], d4) + Geron(m[1], m[2], d2) + Geron(m[2], m[3], d3);
                #endregion

                /*
                #region Vect_prod_square
                double sq = TriangleSquare(p1, p2, p4) + TriangleSquare(p1, p3, p4);
                double sq1 = TriangleSquare(p1, p2, xyz) + TriangleSquare(p1, p3, xyz) + TriangleSquare(p2, p4, xyz) + TriangleSquare(p3, p4, xyz);
                #endregion
                */

                double control = sq - sq1;
                return (Math.Abs(control) < 1E-6);

            }
            /// <summary>
            /// Определяет методом ориентировки принадлежность точки xyz грани блока ijk, определяемой direction
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="k"></param>
            /// <param name="xyz"></param>
            /// <param name="direction"></param>
            /// <returns></returns>
            bool OnEdge3(int i, int j, int k, double[] xyz, int direction)
            {
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(i, j, k);
                int i1 = 0, i2 = 1, j1 = 0, j2 = 1, k1 = 0, k2 = 1;

                double[] p1 = new double[3];
                double[] p2 = new double[3];
                double[] p3 = new double[3];
                double[] p4 = new double[3];

                switch (direction)
                # region switch
                {
                    case 0:

                        p1[0] = (double)coord[i2, j1, k1].X;
                        p2[0] = (double)coord[i2, j2, k1].X;
                        p3[0] = (double)coord[i2, j1, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i2, j1, k1].Y;
                        p2[1] = (double)coord[i2, j2, k1].Y;
                        p3[1] = (double)coord[i2, j1, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i2, j1, k1].Z;
                        p2[2] = (double)coord[i2, j2, k1].Z;
                        p3[2] = (double)coord[i2, j1, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 1:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i1, j2, k1].X;
                        p3[0] = (double)coord[i1, j1, k2].X;
                        p4[0] = (double)coord[i1, j2, k2].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i1, j2, k1].Y;
                        p3[1] = (double)coord[i1, j1, k2].Y;
                        p4[1] = (double)coord[i1, j2, k2].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i1, j2, k1].Z;
                        p3[2] = (double)coord[i1, j1, k2].Z;
                        p4[2] = (double)coord[i1, j2, k2].Z;
                        break;
                    case 2:

                        p1[0] = (double)coord[i1, j2, k1].X;
                        p2[0] = (double)coord[i2, j2, k1].X;
                        p3[0] = (double)coord[i1, j2, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i1, j2, k1].Y;
                        p2[1] = (double)coord[i2, j2, k1].Y;
                        p3[1] = (double)coord[i1, j2, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i1, j2, k1].Z;
                        p2[2] = (double)coord[i2, j2, k1].Z;
                        p3[2] = (double)coord[i1, j2, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 3:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i2, j1, k1].X;
                        p3[0] = (double)coord[i1, j1, k2].X;
                        p4[0] = (double)coord[i2, j1, k2].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i2, j1, k1].Y;
                        p3[1] = (double)coord[i1, j1, k2].Y;
                        p4[1] = (double)coord[i2, j1, k2].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i2, j1, k1].Z;
                        p3[2] = (double)coord[i1, j1, k2].Z;
                        p4[2] = (double)coord[i2, j1, k2].Z;
                        break;
                    case 4:

                        p1[0] = (double)coord[i1, j1, k2].X;
                        p2[0] = (double)coord[i2, j1, k2].X;
                        p3[0] = (double)coord[i1, j2, k2].X;
                        p4[0] = (double)coord[i2, j2, k2].X;

                        p1[1] = (double)coord[i1, j1, k2].Y;
                        p2[1] = (double)coord[i2, j1, k2].Y;
                        p3[1] = (double)coord[i1, j2, k2].Y;
                        p4[1] = (double)coord[i2, j2, k2].Y;

                        p1[2] = (double)coord[i1, j1, k2].Z;
                        p2[2] = (double)coord[i2, j1, k2].Z;
                        p3[2] = (double)coord[i1, j2, k2].Z;
                        p4[2] = (double)coord[i2, j2, k2].Z;
                        break;
                    case 5:

                        p1[0] = (double)coord[i1, j1, k1].X;
                        p2[0] = (double)coord[i2, j1, k1].X;
                        p3[0] = (double)coord[i1, j2, k1].X;
                        p4[0] = (double)coord[i2, j2, k1].X;

                        p1[1] = (double)coord[i1, j1, k1].Y;
                        p2[1] = (double)coord[i2, j1, k1].Y;
                        p3[1] = (double)coord[i1, j2, k1].Y;
                        p4[1] = (double)coord[i2, j2, k1].Y;

                        p1[2] = (double)coord[i1, j1, k1].Z;
                        p2[2] = (double)coord[i2, j1, k1].Z;
                        p3[2] = (double)coord[i1, j2, k1].Z;
                        p4[2] = (double)coord[i2, j2, k1].Z;
                        break;
                }
                # endregion switch
                double[][] l = new double[4][];
                l[0] = vect(p1, p2);
                l[1] = vect(p2, p4);
                l[2] = vect(p4, p3);
                l[3] = vect(p3, p1);

                int ii = 0;
                double[] N = new double[3];
                do
                {
                    N = vect_vect(l[ii + 1], l[ii]);
                    ii++;
                }
                while (sqal(N, N) == 0 && ii < 4);

                double[][] nn = new double[4][];
                nn[0] = vect_vect(l[0], N);
                nn[1] = vect_vect(l[1], N);
                nn[2] = vect_vect(l[2], N);
                nn[3] = vect_vect(l[3], N);

                double[] sign = new double[4];

                sign[0] = Math.Sign(sqal(nn[0], vect(p1, xyz)));
                sign[1] = Math.Sign(sqal(nn[1], vect(p2, xyz)));
                sign[2] = Math.Sign(sqal(nn[2], vect(p3, xyz)));
                sign[3] = Math.Sign(sqal(nn[3], vect(xyz, p4)));
                if (sign[0] == 0)
                    sign[0] = sign.Max();
                if (sign[1] == 0)
                    sign[1] = sign.Max();
                if (sign[2] == 0)
                    sign[2] = sign.Max();
                if (sign[3] == 0)
                    sign[3] = sign.Max();
                return ((sign[0] > 0 && sign[1] > 0 && sign[2] > 0 && sign[3] > 0) || (sign[0] < 0 && sign[1] < 0 && sign[2] < 0 && sign[3] < 0));
            }

            double Geron(double a, double b, double c)
            {
                double p = (a + b + c) / 2;
                return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            }

            double TriangleSquare(double[] a, double[] b, double[] c)
            {
                double[] v = vect_vect(vect(a, b), vect(a, c));
                return (Math.Sqrt(sqal(v, v))) / 2;
            }
            /// <summary>
            /// Определяет принадлежность точки xyz плоскости, определяемой направляющими для ячейки ij и направлением direction
            /// </summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="xyz"></param>
            /// <param name="direction"></param>
            /// <returns></returns>
            bool InPlane(int i, int j, double[] xyz, int direction)
            {
                int i1 = i, j1 = j, i2 = i + 1, j2 = j + 1;

                switch (direction)
                {
                    case 0:
                        i2--;
                        break;
                    case 1:
                        i1++;
                        break;
                    case 2:
                        j2--;
                        break;
                    case 3:
                        j1++;
                        break;
                }

                double[][] p = new double[3][];
                p[0] = new double[3];
                p[0][0] = Storage.GridInfo.coordX(i1, j1, 0);
                p[0][1] = Storage.GridInfo.coordY(i1, j1, 0);
                p[0][2] = Storage.GridInfo.coordZ(i1, j1, 0);

                p[1] = new double[3];
                p[1][0] = Storage.GridInfo.coordX(i1, j1, 1);
                p[1][1] = Storage.GridInfo.coordY(i1, j1, 1);
                p[1][2] = Storage.GridInfo.coordZ(i1, j1, 1);

                p[2] = new double[3];
                p[2][0] = Storage.GridInfo.coordX(i2, j2, 0);
                p[2][1] = Storage.GridInfo.coordY(i2, j2, 0);
                p[2][2] = Storage.GridInfo.coordZ(i2, j2, 0);

                double[] r1 = vect(p[0], p[1]);
                double[] r2 = vect(p[0], p[2]);
                double[] r3 = vect(p[0], xyz);
                double d = Math.Abs(mix(r1, r2, r3));
                return (d < 1e-6);
            }

            double[] getXYZ(int i, int j, int k, double a, double b, double c)
            {
                double[] result = new double[3];
                CStorage.tXYZ[, ,] coord = Storage.Cell.GetFullCoordsCube(i, j, k);
                result[0] = (1 - a) * (1 - b) * (1 - c) * (double)coord[0, 0, 0].X + (a) * (1 - b) * (1 - c) * (double)coord[1, 0, 0].X + (1 - a) * (b) * (1 - c) * (double)coord[0, 1, 0].X + (1 - a) * (1 - b) * (c) * (double)coord[0, 0, 1].X +
                                (a) * (b) * (1 - c) * (double)coord[1, 1, 0].X + (a) * (1 - b) * (c) * (double)coord[1, 0, 1].X + (1 - a) * (b) * (c) * (double)coord[0, 1, 1].X + (a) * (b) * (c) * (double)coord[1, 1, 1].X;
                result[1] = (1 - a) * (1 - b) * (1 - c) * (double)coord[0, 0, 0].Y + (a) * (1 - b) * (1 - c) * (double)coord[1, 0, 0].Y + (1 - a) * (b) * (1 - c) * (double)coord[0, 1, 0].Y + (1 - a) * (1 - b) * (c) * (double)coord[0, 0, 1].Y +
                                (a) * (b) * (1 - c) * (double)coord[1, 1, 0].Y + (a) * (1 - b) * (c) * (double)coord[1, 0, 1].Y + (1 - a) * (b) * (c) * (double)coord[0, 1, 1].Y + (a) * (b) * (c) * (double)coord[1, 1, 1].Y;
                result[2] = (1 - a) * (1 - b) * (1 - c) * (double)coord[0, 0, 0].Z + (a) * (1 - b) * (1 - c) * (double)coord[1, 0, 0].Z + (1 - a) * (b) * (1 - c) * (double)coord[0, 1, 0].Z + (1 - a) * (1 - b) * (c) * (double)coord[0, 0, 1].Z +
                                (a) * (b) * (1 - c) * (double)coord[1, 1, 0].Z + (a) * (1 - b) * (c) * (double)coord[1, 0, 1].Z + (1 - a) * (b) * (c) * (double)coord[0, 1, 1].Z + (a) * (b) * (c) * (double)coord[1, 1, 1].Z;

                return result;
            }

            public static double dist(double[] a, double[] b)
            {
                return Math.Sqrt(dist_sq(a, b));
            }

            public static double dist_sq(double[] a, double[] b)
            {
                double d = 0;
                for (int i = 0; i <= a.Length - 1; i++)
                    d += (a[i] - b[i]) * (a[i] - b[i]);
                return d;
            }

            public static double sqal(double[] a, double[] b)
            {
                double s = 0;
                for (int i = 0; i <= a.Length - 1; i++)
                    s += a[i] * b[i];
                return s;
            }

            public static double[] vect(double[] a, double[] b)
            {
                double[] v = new double[a.Length];
                for (int i = 0; i <= a.Length - 1; i++)
                {
                    v[i] = b[i] - a[i];
                    if (Math.Abs(v[i]) < 1E-6)
                        v[i] = 0;
                }
                return v;
            }

            public static double mix(double[] a, double[] b, double[] c)
            {
                return (a[0] * b[1] * c[2] + a[1] * b[2] * c[0] + a[2] * b[0] * c[1] - (a[2] * b[1] * c[0] + a[1] * b[0] * c[2] + a[0] * b[2] * c[1]));
            }

            public static double[] ort(double[] a)
            {
                double[] zero = new double[a.Length];
                double d = dist(zero, a);
                for (int i = 0; i <= a.Length - 1; i++)
                    zero[i] = a[i] / d;
                return zero;
            }

            public static double[] vect_scal(double[] a, double b)
            {
                double[] c = new double[a.Length];
                for (int i = 0; i <= a.Length - 1; i++)
                    c[i] = a[i] * b;
                return c;
            }

            public static double[] vect_vect(double[] a, double[] b)
            {
                double[] r = new double[a.Length];
                r[0] = a[1] * b[2] - a[2] * b[1];
                r[1] = a[2] * b[0] - a[0] * b[2];
                r[2] = a[0] * b[1] - a[1] * b[0];
                return r;
            }

            public static double[] matr_vect(double[][] A, double[] b)
            {
                double[] res = new double[b.Length];

                for (int i = 0; i < b.Length; i++)
                    for (int j = 0; j < b.Length; j++)
                        res[i] += A[i][j] * b[j];

                return res;
            }

            public static double[][] matr_matr(double[][] A, double[][] B)
            {
                double[][] res = new double[A[0].Length][];
                for (int i = 0; i < A[0].Length; i++)
                {
                    res[i] = new double[A[0].Length];
                    for (int j = 0; j < A[0].Length; j++)
                        for (int k = 0; k < A[0].Length; k++)
                            res[i][j] += A[i][k] * B[k][j];
                }
                return res;
            }
        }
    }
}
