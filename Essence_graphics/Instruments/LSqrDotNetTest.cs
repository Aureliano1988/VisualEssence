using System;
using LSqrDotNet;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace LSqrDotNetTest
{
    public class Program
    {
        public static void calctest(string[] args)
        {
            // In this example we look for argmin{||Ax - b||^2} where A = (  3 -1 ) and b = ( 2 6 )^T.
            //                                                            ( -1 -1 )
            // The exact solution is x0 = -1, x1 = -5.
            LSqrSparseMatrix A = LSqrSparseMatrix.FromDenseMatrix(new double[,] { { 3, -1 }, { -1, -1 } });
            LSqrSparseMatrix A_transp = LSqrSparseMatrix.TransposeFromDenseMatrix(new double[,] { { 3, -1 }, { -1, -1 } });
            double[] b = new double[] { 2, 6 };
            int A_rows = 2;
            int A_cols = 2;
            // perform the computation
            double[] sol = LSqrDll.DoLSqr(A_cols, A, A_transp, b, A_rows + A_cols + 50);
            string tmp="";
            // output the solution
            for (int i = 0; i < sol.Length; i++)
            {
                tmp = tmp + string.Format("x{0} = {1}", i, sol[i]) + "\r\n";
            }
            // cleanup
            A.Dispose();
            A_transp.Dispose();
            MessageBox.Show(tmp);
        }
    }
}
