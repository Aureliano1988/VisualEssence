using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;
using System.Text.RegularExpressions;


namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class OurReader : StreamReader
        {
            int _CurrentLine = 0;
            public int CurrentLine
            {
                get
                {
                    return _CurrentLine;
                }
                //set;
            }
            public override string ReadLine()
            {
                _CurrentLine++;
                return base.ReadLine();
            }
            public OurReader(FileStream fs)
                : base(fs)
            {
            }
        }
        /// <summary>
        /// Класс-экспортер секторной модели. При каждом обращении считывает актуальные данные из EGRID, INIT и UNRST файлов.
        /// </summary>
        public class CSectorExporter
        {
            public CSectorExporter(CStorage storage, FileStructure fs)
            {
                Storage = storage;
                FS = fs;
            }

            CStorage Storage;
            FileStructure FS;
            Windows.Sector WS;
            public bool Draw { get; set; }
            bool IsEdit = true;
            bool IsSummary = true;

            public void LinkForm(Windows.Sector ws)
            {
                WS = ws;
            }

            /// <summary>
            /// Создает исходную информацию для генерации FLUX-файла
            /// </summary>
            /// <param name="iMin"></param>
            /// <param name="iMax"></param>
            /// <param name="jMin"></param>
            /// <param name="jMax"></param>
            public void PerformFLUXExport(object sender, DoWorkEventArgs e)
            {
                //Stopwatch sw = new Stopwatch();
                //sw.Start();
                CBinaryReader br = new CBinaryReader();
                CHeader Header;

                int[] actnum = new int[Sector.NI * Sector.NJ * (Storage.GridInfo.NK)];

                List<int> INDXFLUX = new List<int>();
                List<int> FLUXNUM = new List<int>();
                List<int> FLUXNUM2 = new List<int>();
                List<int> UNRSTINDEX = new List<int>();

                (sender as BackgroundWorker).ReportProgress(0, "Reading actual ACTNUM");
                int[] MainActnum = new int[1];
                #region Getting actual ACTNUM
                br.openBinaryFile(FS.Dir + "\\" + FS.root + ".EGRID");
                while (br.GetPosition() < br.GetLength() - 24)
                {
                    Header = br.ReadHeader();

                    if (Header.Name == "ACTNUM")
                    {
                        MainActnum = br.ReadIntList(Header.Count);
                        break;
                    }

                    br.SkipData(Header);
                }
                #endregion

                long[] FullToShortArray = new long[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];

                for (long i = 0; i < actnum.Length; i++)
                    actnum[i] = MainActnum[SectorToFullIndex(i)];

                long counter = 0;

                for (long i = 0; i < MainActnum.Length; i++)
                    if (MainActnum[i] == 1)
                    {
                        FullToShortArray[i] = counter;
                        counter++;
                    }
                    else
                        FullToShortArray[i] = -1;

                (sender as BackgroundWorker).ReportProgress(0, "Resolving borders");
                #region Razmetka granic
                for (int it = 0; it < 2; it++)
                {
                    for (int j = 1; j < Sector.NJ - 1; j++)
                    {
                        int i = 0;
                        for (int k = 0; k < Storage.GridInfo.NK; k++)
                        {
                            int modi = k * Sector.NI * Sector.NJ + j * Sector.NI + i;
                            int modi2 = k * Sector.NI * Sector.NJ + j * Sector.NI + i + 1;

                            if (actnum[modi] == 1 && actnum[modi2] == 1)
                                if (it == 0)
                                {
                                    INDXFLUX.Add(modi);
                                    FLUXNUM.Add(1);
                                    FLUXNUM2.Add(2);
                                }
                                else
                                {
                                    INDXFLUX.Add(modi2);
                                    FLUXNUM.Add(1);
                                    FLUXNUM2.Add(0);
                                }
                        }

                        i = Sector.NI - 2;
                        for (int k = 0; k < Storage.GridInfo.NK; k++)
                        {
                            int modi = k * Sector.NI * Sector.NJ + j * Sector.NI + i;
                            int modi2 = k * Sector.NI * Sector.NJ + j * Sector.NI + i + 1;

                            if (actnum[modi] == 1 && actnum[modi2] == 1)
                                if (it == 0)
                                {
                                    INDXFLUX.Add(modi);
                                    FLUXNUM.Add(1);
                                    FLUXNUM2.Add(1);
                                }
                                else
                                {
                                    INDXFLUX.Add(modi2);
                                    FLUXNUM.Add(2);
                                    FLUXNUM2.Add(0);
                                }
                        }
                    }

                    for (int i = 1; i < Sector.NI - 1; i++)
                    {
                        int j = 0;
                        for (int k = 0; k < Storage.GridInfo.NK; k++)
                        {
                            int modi = k * Sector.NI * Sector.NJ + j * Sector.NI + i;
                            int modi2 = k * Sector.NI * Sector.NJ + (j + 1) * Sector.NI + i;

                            if (actnum[modi] == 1 && actnum[modi2] == 1)
                                if (it == 0)
                                {
                                    INDXFLUX.Add(modi);
                                    FLUXNUM.Add(2);
                                    FLUXNUM2.Add(2);
                                }
                                else
                                {
                                    INDXFLUX.Add(modi2);
                                    FLUXNUM.Add(1);
                                    FLUXNUM2.Add(0);
                                }
                        }
                    }

                    for (int i = 1; i < Sector.NI - 1; i++)
                    {
                        int j = Sector.NJ - 2;
                        for (int k = 0; k < Storage.GridInfo.NK; k++)
                        {
                            int modi = k * Sector.NI * Sector.NJ + j * Sector.NI + i;
                            int modi2 = k * Sector.NI * Sector.NJ + (j + 1) * Sector.NI + i;

                            if (actnum[modi] == 1 && actnum[modi2] == 1)
                                if (it == 0)
                                {
                                    INDXFLUX.Add(modi);
                                    FLUXNUM.Add(2);
                                    FLUXNUM2.Add(1);
                                }
                                else
                                {
                                    INDXFLUX.Add(modi2);
                                    FLUXNUM.Add(2);
                                    FLUXNUM2.Add(0);
                                }
                        }
                    }
                }
                #endregion

                (sender as BackgroundWorker).ReportProgress(0, "Reading dynamic data");
                #region Reading UNRST

                foreach (string File in FS.XN)
                {
                    br.openBinaryFile(File);

                    while (br.GetPosition() < br.GetLength() - 24)
                    {
                        Header = br.ReadHeader();

                        if (Header.Name == "INTEHEAD")
                        {
                            int[] arr = br.ReadIntList(Header.Count);

                            Sector.Steps.Add(DateTime.Parse(arr[64] + "." + arr[65] + "." + arr[66]));

                            continue;
                        }

                        if (Header.Name.Contains("PRES") && !Header.Name.Contains("-"))
                        {
                            float[] arr = br.ReadFloatList(Header.Count);

                            float[] Sec = new float[INDXFLUX.Count];

                            for (int i = 0; i < Sec.Length; i++)
                                Sec[i] = arr[FullToShortArray[SectorToFullIndex(INDXFLUX[i])]];

                            Sector.PRESSURE.Add(Sec);

                            continue;
                        }

                        if (Header.Name == "SWAT")
                        {
                            float[] arr = br.ReadFloatList(Header.Count);

                            float[] Sec = new float[INDXFLUX.Count];

                            for (int i = 0; i < Sec.Length; i++)
                                Sec[i] = arr[FullToShortArray[SectorToFullIndex(INDXFLUX[i])]];

                            Sector.SWAT.Add(Sec);

                            continue;
                        }

                        if (Header.Name == "SGAS")
                        {
                            float[] arr = br.ReadFloatList(Header.Count);

                            float[] Sec = new float[INDXFLUX.Count];

                            for (int i = 0; i < Sec.Length; i++)
                                Sec[i] = arr[FullToShortArray[SectorToFullIndex(INDXFLUX[i])]];

                            Sector.SGAS.Add(Sec);

                            continue;
                        }

                        if (Header.Name == "RS")
                        {
                            float[] arr = br.ReadFloatList(Header.Count);

                            float[] Sec = new float[INDXFLUX.Count];

                            for (int i = 0; i < Sec.Length; i++)
                                Sec[i] = arr[FullToShortArray[SectorToFullIndex(INDXFLUX[i])]];

                            Sector.RS.Add(Sec);

                            continue;
                        }

                        if (Header.Name == "RV")
                        {
                            float[] arr = br.ReadFloatList(Header.Count);

                            float[] Sec = new float[INDXFLUX.Count];

                            for (int i = 0; i < Sec.Length; i++)
                                Sec[i] = arr[FullToShortArray[SectorToFullIndex(INDXFLUX[i])]];

                            Sector.RV.Add(Sec);

                            continue;
                        }

                        br.SkipData(Header);
                    }

                    br.closeBinaryFile();
                }
                #endregion

                #region Gettin date from INIT-file
                br.openBinaryFile(FS.Dir + "\\" + FS.root + ".INIT");
                while (br.GetPosition() < br.GetLength() - 24)
                {
                    Header = br.ReadHeader();

                    if (Header.Name == "INTEHEAD")
                    {
                        int[] arr = br.ReadIntList(Header.Count);

                        Sector.InitDate = DateTime.Parse(arr[64] + "." + arr[65] + "." + arr[66]);
                        break;
                    }

                    br.SkipData(Header);
                }
                br.closeBinaryFile();
                #endregion

                #region Checking first step
                if (Sector.Steps.Count > 0)
                    if (DateTime.Compare(Sector.InitDate, Sector.Steps[0]) != 0)
                    {
                        //Storage.MF.LogBox.Add("FLUX-File generator: No restart information for step 0 found. Using step 1 data.");
                        //if (Sector.POIL.Count > 0) Sector.POIL.Insert(0, Sector.POIL[0]);
                        if (Sector.PRESSURE.Count > 0) Sector.PRESSURE.Insert(0, Sector.PRESSURE[0]);
                        if (Sector.SWAT.Count > 0) Sector.SWAT.Insert(0, Sector.SWAT[0]);
                        if (Sector.SGAS.Count > 0) Sector.SGAS.Insert(0, Sector.SGAS[0]);
                        if (Sector.RS.Count > 0) Sector.RS.Insert(0, Sector.RS[0]);
                        Sector.Steps.Insert(0, Sector.InitDate);
                    }
                #endregion

                Sector.INDXFLUX = INDXFLUX.ToArray();
                Sector.FLUXNUM = FLUXNUM.ToArray();
                Sector.FLUXNUM2 = FLUXNUM2.ToArray();

                (sender as BackgroundWorker).ReportProgress(0, "Writing FLUX-file");
                WriteFLUX();

                (sender as BackgroundWorker).ReportProgress(0, "Clearing...");
                Sector.ClearArrays();
                //sw.Stop();

                e.Result = "FLUX";
                //Storage.MF.LogBox.Add("FLUX-file exported in " + sw.Elapsed);
            }

            /// <summary>
            /// Выполняет запись флюкс файла
            /// </summary>
            /// <param name="Sector"></param>
            private void WriteFLUX()
            {
                // TODO передача имени файла для сохранения
                CBinaryWriter bw = new CBinaryWriter();
                CHeader Header = new CHeader();
                string[] StoWrite;
                int[] ItoWrite;
                double[] DtoWrite;
                //StreamReader read =  new StreamReader(FS.Dir + "\\Essence\\" + FS.root + ".sec");
                string[] read = File.ReadAllLines(FS.Dir + "\\Essence\\" + FS.root + ".sec");
                //string path = read.ReadLine();
                if (read[0][read[0].Length - 1] != '\\')
                    read[0] = read[0] + "\\";
                Sector.name = read[0];
                //read.Dispose();
                if (!Directory.Exists(Sector.name)) Directory.CreateDirectory(Sector.name);
                bw.openBinaryFile(Sector.name + FS.root + ".flux");

                Header.Name = "FLUXTYPE";
                Header.Count = 2;
                Header.Type = "CHAR";
                bw.WriteHeader(Header);
                StoWrite = new string[2];
                if (Storage.MF.ChooseFLUXtype.SelectedIndex == 0)
                {
                    StoWrite[0] = "E100    ";
                }
                else
                {
                    StoWrite[0] = "E300    ";
                }
                if (Storage.MF.FLUXcat.SelectedIndex == 0)
                {
                    StoWrite[1] = "PRESSURE";
                }
                else
                {
                    StoWrite[1] = "FLUX    ";
                }
                bw.WriteStringList(StoWrite);

                Header.Name = "RESTART";
                Header.Count = 9;
                Header.Type = "CHAR";
                bw.WriteHeader(Header);
                bw.WriteStringList(new string[9]);

                Header.Name = "RESTNUMB";
                Header.Count = 1;
                Header.Type = "INTE";
                bw.WriteHeader(Header);
                ItoWrite = new int[1];
                ItoWrite[0] = -1;
                bw.WriteIntList(ItoWrite);

                if (Storage.MF.ChooseFLUXtype.SelectedIndex != 1)
                {
                bw.WriteHeader("INTEHEAD", 297, "INTE");
                ItoWrite = new int[297];
                ItoWrite[0] = -1209194012;
                ItoWrite[2] = 1;
                ItoWrite[8] = Sector.NI;
                ItoWrite[9] = Sector.NJ;
                ItoWrite[10] = Storage.GridInfo.NK;
                ItoWrite[209] = 2;
                ItoWrite[64] = Sector.InitDate.Day;
                ItoWrite[65] = Sector.InitDate.Month;
                ItoWrite[66] = Sector.InitDate.Year;
                }
                else
                {
                    bw.WriteHeader("INTEHEAD", 250, "INTE");
                    ItoWrite = new int[297];
                    ItoWrite[0] = 199;
                    ItoWrite[1] = 1;
                    ItoWrite[2] = 1;
                    ItoWrite[8] = Sector.NI;
                    ItoWrite[9] = Sector.NJ;
                    ItoWrite[10] = Storage.GridInfo.NK;
                    ItoWrite[64] = Sector.InitDate.Day;
                    ItoWrite[65] = Sector.InitDate.Month;
                    ItoWrite[66] = Sector.InitDate.Year;
                    ItoWrite[94] = 300;
                }
                bw.WriteIntList(ItoWrite);

                bw.WriteHeader("LOGIHEAD", 101, "LOGI");
                ItoWrite = new int[101];
                ItoWrite[3] = 1;
                ItoWrite[7] = 1;
                ItoWrite[8] = 1;
                ItoWrite[16] = 1;
                ItoWrite[18] = 1;
                ItoWrite[31] = 1;
                ItoWrite[38] = 1;
                ItoWrite[86] = 1;
                ItoWrite[87] = 1;
                ItoWrite[99] = 1;
                bw.WriteIntList(ItoWrite);

                bw.WriteHeader("DOUBHEAD", 220, "DOUB");
                DtoWrite = new double[220];
                for (int i = 0; i < 220; i++)
                    DtoWrite[i] = -1;
                bw.WriteDoubleList(DtoWrite);

                bw.WriteHeader("INDXFLUX", Sector.INDXFLUX.Length * 3, "INTE");
                ItoWrite = new int[Sector.INDXFLUX.Length * 3];
                for (int i = 0; i < Sector.INDXFLUX.Length; i++)
                {
                    ItoWrite[i] = Sector.INDXFLUX[i] + 1;
                    ItoWrite[i + Sector.INDXFLUX.Length] = Sector.FLUXNUM[i];
                    ItoWrite[i + 2 * Sector.INDXFLUX.Length] = Sector.FLUXNUM2[i];
                }
                bw.WriteIntList(ItoWrite);

                for (int i = 0; i < Sector.PRESSURE.Count; i++)
                {
                    bw.WriteHeader("ITIME", 10, "INTE");
                    ItoWrite = new int[10];
                    ItoWrite[0] = i;
                    bw.WriteIntList(ItoWrite);

                    bw.WriteHeader("DTIME", 10, "DOUB");
                    DtoWrite = new double[10];
                    if (i > 0) DtoWrite[0] = Sector.Steps[i - 1].ToOADate() - Sector.InitDate.ToOADate();
                    DtoWrite[1] = Sector.Steps[i].ToOADate() - Sector.InitDate.ToOADate();
                    DtoWrite[2] = 0.26753966229723E+03;
                    DtoWrite[5] = -0.10000000000000E+21;
                    DtoWrite[6] = -0.10000000000000E+21;
                    DtoWrite[7] = -0.10000000000000E+21;
                    DtoWrite[8] = -0.10000000000000E+21;
                    DtoWrite[9] = -0.10000000000000E+21;
                    bw.WriteDoubleList(DtoWrite);

                    bw.WriteHeader("POIL", Sector.PRESSURE[0].Length, "DOUB");
                    bw.WriteDoubleList(Sector.PRESSURE[i]);

                    if (Sector.SWAT.Count > 0)
                    {
                        bw.WriteHeader("SWAT", Sector.PRESSURE[0].Length, "DOUB");
                        bw.WriteDoubleList(Sector.SWAT[i]);
                    }

                    if (Sector.SGAS.Count > 0)
                    {
                        bw.WriteHeader("SGAS", Sector.PRESSURE[0].Length, "DOUB");
                        bw.WriteDoubleList(Sector.SGAS[i]);

                        bw.WriteHeader("RS", Sector.PRESSURE[0].Length, "DOUB");
                        bw.WriteDoubleList(Sector.RS[i]);

                        if (Sector.RV.Count > 0)
                        {
                            bw.WriteHeader("RV", Sector.PRESSURE[0].Length, "DOUB");
                            bw.WriteDoubleList(Sector.RV[i]);
                        }

                        bw.WriteHeader("SOIL", Sector.PRESSURE[0].Length, "DOUB");
                        DtoWrite = new double[Sector.INDXFLUX.Length];
                        for (int it = 0; it < Sector.INDXFLUX.Length; it++)
                            DtoWrite[it] = 1d - (double)Sector.SWAT[i][it] - (double)Sector.SGAS[i][it];
                        bw.WriteDoubleList(DtoWrite);
                    }
                    else
                    {
                        if (Sector.SWAT.Count > 0)
                        {
                            bw.WriteHeader("SOIL", Sector.PRESSURE[0].Length, "DOUB");
                            DtoWrite = new double[Sector.INDXFLUX.Length];
                            for (int it = 0; it < Sector.INDXFLUX.Length; it++)
                                DtoWrite[it] = 1d - (double)Sector.SWAT[i][it];
                            bw.WriteDoubleList(DtoWrite);
                        }
                    }
                }

                bw.closeBinaryFile();
            }

            public void WriteGeometry()
            {
                // TODO передача имени файла
                Stopwatch timer = new Stopwatch();
                timer.Start();

                Storage.MF.LogBox.Add("Exporting geometry.");
                int counter = 0;
                using (StreamWriter sw = new StreamWriter(new FileStream(FS.Data + ".coord", FileMode.Create, FileAccess.Write)))
                {
                    sw.WriteLine("-- Exported at " + DateTime.Now);
                    sw.WriteLine();

                    sw.WriteLine("SPECGRID");
                    sw.WriteLine(Sector.NI + " " + Sector.NJ + " " + Storage.GridInfo.NK + " 1 F /");
                    sw.WriteLine();

                    sw.WriteLine("COORD");
                    for (int j = Sector.jMin; j <= Sector.jMax + 1; j++)
                        for (int i = Sector.iMin; i <= Sector.iMax + 1; i++)
                        {
                            sw.Write(Storage.GridInfo.coordX(i, j, 0) + " " + Storage.GridInfo.coordY(i, j, 0) + " " + Storage.GridInfo.coordZ(i, j, 0) + " "
                                + Storage.GridInfo.coordX(i, j, 1) + " " + Storage.GridInfo.coordY(i, j, 1) + " " + Storage.GridInfo.coordZ(i, j, 1) + " ");
                            counter++;
                            if (counter > 2) { sw.WriteLine(); counter = 0; }
                        }
                    sw.Write(" /");
                    sw.WriteLine(); sw.WriteLine();

                    counter = 0;
                    sw.WriteLine("ZCORN");
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                    {
                        // TOPS
                        for (int j = Sector.jMin; j <= Sector.jMax; j++)
                        {
                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j, 2 * k) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j, 2 * k) + " ");
                                counter++;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }

                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j + 1, 2 * k) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j + 1, 2 * k) + " ");
                                counter++;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }
                        }
                        // BOTS
                        for (int j = Sector.jMin; j <= Sector.jMax; j++)
                        {
                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j, 2 * k + 1) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j, 2 * k + 1) + " ");
                                counter++;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }

                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j + 1, 2 * k + 1) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j + 1, 2 * k + 1) + " ");
                                counter++;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }
                        }
                    }
                    sw.Write(" /");
                    sw.WriteLine();
                }
                timer.Stop();
                Storage.MF.LogBox.ReplaceLast("Geometry exported in " + timer.Elapsed);
            }

            /// <summary>
            /// Хранилище информации для сектора
            /// </summary>
            public SSector Sector;
            public class SSector
            {
                public int iMin, iMax, jMin, jMax;
                public int NI, NJ;
                public List<string> Fault = new List<string>();
                public List<string> Aqu = new List<string>();
                public CWell Well = new CWell();
                //public List<float[]> POIL = new List<float[]>();
                public List<float[]> PRESSURE = new List<float[]>();
                public List<float[]> SWAT = new List<float[]>();
                public List<float[]> SGAS = new List<float[]>();
                public List<float[]> RS = new List<float[]>();
                public List<float[]> RV = new List<float[]>();
                public int[] INDXFLUX;
                public int[] FLUXNUM;
                public int[] FLUXNUM2;
                public DateTime InitDate;
                public string name;
                public List<DateTime> Steps = new List<DateTime>();

                public class CWell : List<string>
                {
                    public int i = 0, j = 0;
                    public CWell()
                    {
                    }

                }

                public void ClearArrays()
                {
                    //POIL.Clear(); POIL.Capacity = 0;
                    PRESSURE.Clear(); PRESSURE.Capacity = 0;
                    SWAT.Clear(); SWAT.Capacity = 0;
                    SGAS.Clear(); SGAS.Capacity = 0;
                    RS.Clear(); RS.Capacity = 0;
                    RV.Clear(); RV.Capacity = 0;
                    Steps.Clear(); Steps.Capacity = 0;
                    INDXFLUX = null;
                    FLUXNUM = null;
                    FLUXNUM2 = null;
                }
            }
            public CProp props;
            public class CProp
            {
                public string name;
                public double[, ,] val;
            }
            public void SetupBox(int i1, int i2, int j1, int j2)
            {
                Sector = new SSector();
                Sector.iMin = Math.Min(i1, i2);
                Sector.iMax = Math.Max(i1, i2);
                Sector.jMax = Math.Max(j1, j2);
                Sector.jMin = Math.Min(j1, j2);
                Sector.NI = Sector.iMax - Sector.iMin + 1;
                Sector.NJ = Sector.jMax - Sector.jMin + 1;
            }

            private List<int> multnum;
            private List<int> fluxnum;
            private List<int> opernum;
            long SectorToFullIndex(long i)
            {
                long k_sec = i / (Sector.NI * Sector.NJ);
                long j_sec = (i - k_sec * Sector.NI * Sector.NJ) / Sector.NI;
                long i_sec = i - j_sec * Sector.NI - k_sec * Sector.NI * Sector.NJ;

                long FullIndex = k_sec * Storage.GridInfo.NI * Storage.GridInfo.NJ + (j_sec + Sector.jMin) * Storage.GridInfo.NI + (i_sec + Sector.iMin);
                return FullIndex;
            }

            public void PassIJ(int[] IJ)
            {
                WS.GetIJ(IJ);
            }

            public void PassSectorToFile()
            {
                string[] temp = File.ReadAllLines(FS.Dir + "\\Essence\\" + FS.root + ".sec");
                temp[1] = Sector.iMin + " " + Sector.jMin + " " + Sector.iMax + " " + Sector.jMax;
                File.WriteAllLines(FS.Dir + "\\Essence\\" + FS.root + ".sec", temp);
            }

            public void ProcessDATA(object sender, DoWorkEventArgs e)
            {
                Sector.Well.Clear();
                Sector.Aqu.Clear();
                multnum = new List<int>();
                fluxnum = new List<int>();
                opernum = new List<int>();
                AquRead = false;
                bool hi = Storage.Edited;
                Storage.Edited = true;
                OurReader sr = new OurReader(new FileStream(FS.Data, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                if (!Directory.Exists(Sector.name)) Directory.CreateDirectory(Sector.name);
                StreamWriter sw = new StreamWriter(new FileStream(Sector.name + FS.root + ".data", FileMode.Create, FileAccess.Write, FileShare.Read));
                File.WriteAllText(Sector.name + FS.root + ".sec", Sector.iMin.ToString() + " " + Sector.iMax.ToString() + " " + Sector.jMin.ToString() + " " + Sector.jMax.ToString() + "\r\n");

                (sender as BackgroundWorker).ReportProgress(1, "Processing RUNSPEC");
                ProcessRUNSPEC(sr, sw, FS.Data);

                (sender as BackgroundWorker).ReportProgress(1, "Processing GRID");
                ProcessGRID(sr, sw, FS.Data);

                if (IsEdit)
                {
                    (sender as BackgroundWorker).ReportProgress(1, "Processing EDIT");
                    ProcessEDIT(sr, sw, FS.Data);
                }

                (sender as BackgroundWorker).ReportProgress(1, "Processing PROPS");
                ProcessPROPS(sr, sw, FS.Data);

                (sender as BackgroundWorker).ReportProgress(1, "Processing REGIONS");
                ProcessREGIONS(sr, sw, FS.Data);

                (sender as BackgroundWorker).ReportProgress(1, "Processing SOLUTION");
                ProcessSOLUTION(sr, sw, FS.Data);
                if (IsSummary)
                {
                    (sender as BackgroundWorker).ReportProgress(1, "Processing SUMMARY");
                    ProcessSUMMARY(sr, sw, FS.Data);
                }

                (sender as BackgroundWorker).ReportProgress(1, "Processing SCHEDULE");
                ProcessSCHEDULE(sr, sw, FS.Data);

                (sender as BackgroundWorker).ReportProgress(1, "Clearing...");

                //foreach (string well in Sector.Well)
                //{
                //    Storage.Wells[Storage.FindWell(well)].IsInSec = true;
                //}
                foreach (CStorage.CWell well in Storage.Wells)
                {
                    if (Sector.Well.Contains(well.Name))
                        well.IsInSec = true;
                    else
                        well.IsInSec = false;
                }
                Storage.Edited = hi;
                sw.Flush();
                sw.Dispose();
                sr.Dispose();
                Sector.Fault.Clear();
                Sector.Aqu.Clear();
                Sector.Well.Clear();
                e.Result = "DATA";
            }
            #region SPLITTER
            char[] splitArray = { ' ', '\t' };
            /// <summary>
            /// Разбивает строку на подстроки с разделителем " " и Tab
            /// </summary>
            /// <param name="str"></param>
            /// <returns></returns>
            private string[] splitter(string str)
            {
                if (str == null) { return null; }
                else
                {
                    int coms = str.IndexOf("--");
                    if (coms > 0) str = str.Substring(0, coms - 1);
                    if (coms == 0)
                        return null;
                    if (str.IndexOf('/') != -1)
                        str = str.Substring(0, str.IndexOf('/') + 1);
                    if (str.Trim().Length == 0) { return null; } else { return str.Trim().ToUpper().Split(splitArray, StringSplitOptions.RemoveEmptyEntries); }
                }
            }
            #endregion
            #region METHODS FOR OPEN&READ INCLUDE-FILES
            /// <summary>
            /// Возвращает директорию, заключенную в '' в строке str
            /// </summary>
            /// <param name="str"></param>
            /// <returns></returns>
            string GetPath(string str)
            {
                string path;
                path = str.Trim().ToUpper();
                if (path.IndexOf("\'") != -1)
                    path = path.Substring(path.IndexOf("'") + 1, path.LastIndexOf("'") - 1);
                path = path.Replace("./", "\\");
                path = path.Replace("/", "\\");
                if (path.IndexOf("\\") == -1) path = ""; else path = path.Substring(0, path.LastIndexOf("\\"));
                return path;
            }
            /// <summary>
            /// Возвращает путь и имя файла, указанного между '' в str
            /// </summary>
            /// <param name="str"></param>
            /// <returns></returns>
            string GetFile(string str)
            {
                string file;
                file = str.Trim().ToUpper();
                if (file.IndexOf("\'") != -1)
                    file = file.Substring(file.IndexOf("'") + 1, file.LastIndexOf("'") - 1);
                else
                {
                    string[] split = splitter(str);
                    file = split[0];
                }
                file = file.Replace("./", "\\");
                file = file.Replace("/", "\\");
                return file;
            }
            #endregion
            #region SECTION RUNSPEC
            /// <summary>
            /// Читает секцию RUNSPEC
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void ProcessRUNSPEC(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;
                bool regdim = false;
                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessRUNSPEC(sr_new, sw_new, write);
                        sw_new.Flush();
                        sw_new.Dispose();
                        sr_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (splitted[0] == "DIMENS")
                    {
                        // RESET SIZE
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        sw.WriteLine("  " + Sector.NI + "  " + Sector.NJ + "  " + Storage.GridInfo.NK + " /");
                        sw.WriteLine("-- originally \"" + str + "\"");
                        sw.WriteLine("-- Box for sector is " + (Sector.iMin + 1) + "-" + (Sector.iMax + 1) + " " + (Sector.jMin + 1) + "-" + (Sector.jMax + 1));
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "REGDIMS")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            str = str.Replace("/", " /");
                            splitted = ReadAst2(str);
                        } while (splitted == null);
                        //splitted[3] = "2";
                        str = "";
                        for (int i = 0; i < splitted.Length; i++)
                        {
                            if (i != 3)
                                str = str + splitted[i] + " ";
                            else
                                str = str + "11 ";
                        }
                        if (splitted.Length == 3)
                            str = str.Replace("/", "11 /");
                        if (splitted.Length == 2)
                            str = str.Replace("/", "1* 11 /");
                        if (splitted.Length == 1)
                            str = str.Replace("/", "2* 11 /");
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        regdim = true;
                        continue;
                    }

                    if (splitted[0] == "GRID")
                    {
                        if (!regdim)
                        {
                            sw.WriteLine("REGDIMS");
                            sw.WriteLine("3* 11 /");
                            sw.WriteLine("");
                        }
                        sw.WriteLine(str);
                        return;
                    }

                    if (splitted[0].Equals("PARALLEL"))
                    {
                        do
                        {
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        }
                        while (splitted[0].Contains("--"));
                        str = sr.ReadLine();
                        continue;
                    }
                    sw.WriteLine(str);
                    str = sr.ReadLine();
                } while (str != null);
            }
            #endregion
            #region METHODS FOR WRITING GEOMETRY&PROPS
            /// <summary>
            /// Записывает значения свойства prop в поток sw, поток sr прогоняется до конца определения свойства
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            /// <param name="prop"></param>
            private void WriteProp(OurReader sr, StreamWriter sw, string prop)
            {
                string s;
                string time = DateTime.Now.ToString();
                do
                {
                    s = sr.ReadLine();
                } while (s.IndexOf("/") == -1);
                int counter = 0;
                sw.WriteLine(prop);
                if (prop.IndexOf("ACTNUM") != -1)
                #region WRITE ACTNUM
                {
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                        for (int j = Sector.jMin; j <= Sector.jMax; j++)
                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                sw.Write(Storage.GridInfo.actnum[i, j, k].ToString() + " ");
                                counter = counter + 1;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }
                    sw.WriteLine("/");
                }
                #endregion
                else
                #region WRITE GRID
                {
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                        for (int j = Sector.jMin; j <= Sector.jMax; j++)
                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                sw.Write(Storage.Props.Static.PropN[prop].Value(i, j, k).ToString() + " ");
                                counter = counter + 1;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }
                    sw.WriteLine("/");
                }
                #endregion
            }
            /// <summary>
            /// Записывает COORD для сектора
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void WriteCoord(OurReader sr, StreamWriter sw)
            {
                string s;
                string time = DateTime.Now.ToString();
                do
                {
                    s = sr.ReadLine();
                } while (s.IndexOf("/") == -1);

                sw.WriteLine("COORD");
                if (!Storage.MF.Jinvert)
                {
                    for (int j = Sector.jMin; j <= Sector.jMax + 1; j++)
                        if (!Storage.MF.Iinvert)
                        {
                            for (int i = Sector.iMin; i <= Sector.iMax + 1; i++)
                            {
                                sw.WriteLine(Storage.GridInfo.coordX(i, j, 0) + " " + Storage.GridInfo.coordY(i, j, 0) + " " + Storage.GridInfo.coordZ(i, j, 0) + " "
                                    + Storage.GridInfo.coordX(i, j, 1) + " " + Storage.GridInfo.coordY(i, j, 1) + " " + Storage.GridInfo.coordZ(i, j, 1) + " ");
                            }
                        }
                    else
                        {
                            for (int i = Sector.iMax+1; i <= Sector.iMin; i--)
                            {
                                sw.WriteLine(Storage.GridInfo.coordX(i, j, 0) + " " + Storage.GridInfo.coordY(i, j, 0) + " " + Storage.GridInfo.coordZ(i, j, 0) + " "
                                    + Storage.GridInfo.coordX(i, j, 1) + " " + Storage.GridInfo.coordY(i, j, 1) + " " + Storage.GridInfo.coordZ(i, j, 1) + " ");
                            }
                        }
                }
                else
                {
                    for (int j = Sector.jMax+1; j <= Sector.jMin; j--)
                        if (!Storage.MF.Iinvert)
                        {
                            for (int i = Sector.iMin; i <= Sector.iMax + 1; i++)
                            {
                                sw.WriteLine(Storage.GridInfo.coordX(i, j, 0) + " " + Storage.GridInfo.coordY(i, j, 0) + " " + Storage.GridInfo.coordZ(i, j, 0) + " "
                                    + Storage.GridInfo.coordX(i, j, 1) + " " + Storage.GridInfo.coordY(i, j, 1) + " " + Storage.GridInfo.coordZ(i, j, 1) + " ");
                            }
                        }
                        else
                        {
                            for (int i = Sector.iMax + 1; i <= Sector.iMin; i--)
                            {
                                sw.WriteLine(Storage.GridInfo.coordX(i, j, 0) + " " + Storage.GridInfo.coordY(i, j, 0) + " " + Storage.GridInfo.coordZ(i, j, 0) + " "
                                    + Storage.GridInfo.coordX(i, j, 1) + " " + Storage.GridInfo.coordY(i, j, 1) + " " + Storage.GridInfo.coordZ(i, j, 1) + " ");
                            }
                        }
                }
                sw.WriteLine(" /");
            }
            /// <summary>
            /// Записывает ZCorn для сектора
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void WriteZCorn(OurReader sr, StreamWriter sw)
            {
                string s;
                string time = DateTime.Now.ToString();
                do
                {
                    s = sr.ReadLine();
                } while (s.IndexOf("/") == -1);
                //MessageBox.Show("ZCORN" + " " + time + " " + DateTime.Now.ToString());
                int counter = 0;
                sw.WriteLine("ZCORN");
                for (int k = 0; k < Storage.GridInfo.NK; k++)
                {
                    // TOPS
                    for (int j = Sector.jMin; j <= Sector.jMax; j++)
                    {
                        for (int i = Sector.iMin; i <= Sector.iMax; i++)
                        {
                            sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j, 2 * k) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j, 2 * k) + " ");
                            counter++;
                            if (counter > 3) { sw.WriteLine(); counter = 0; }
                        }

                        for (int i = Sector.iMin; i <= Sector.iMax; i++)
                        {
                            sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j + 1, 2 * k) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j + 1, 2 * k) + " ");
                            counter++;
                            if (counter > 3) { sw.WriteLine(); counter = 0; }
                        }
                    }
                    // BOTS
                    for (int j = Sector.jMin; j <= Sector.jMax; j++)
                    {
                        for (int i = Sector.iMin; i <= Sector.iMax; i++)
                        {
                            sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j, 2 * k + 1) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j, 2 * k + 1) + " ");
                            counter++;
                            if (counter > 3) { sw.WriteLine(); counter = 0; }
                        }

                        for (int i = Sector.iMin; i <= Sector.iMax; i++)
                        {
                            sw.Write(Storage.GridInfo.zcorn(2 * i, 2 * j + 1, 2 * k + 1) + " " + Storage.GridInfo.zcorn(2 * i + 1, 2 * j + 1, 2 * k + 1) + " ");
                            counter++;
                            if (counter > 3) { sw.WriteLine(); counter = 0; }
                        }
                    }
                }
                sw.WriteLine(" /");
            }
            /// <summary>
            /// Операторы, аргументы которых должны быть переопределены для сектора
            /// </summary>
            string[] Editors = { "ADD", "MULTIPLY", "EQUALS", "MINVALUE", "MAXVALUE", "OPERATE", "FAULTS", "COPY", "BOX", "NNC", "EDITNNC", "EDITNNCR", "AQUANCON", "MULTFLT", "AQUCT", "AQUFETP", "OPERATER", "MULTIREG" };
            /// <summary>
            /// Преобзазует строку s вида n* и n*m в строки 1* 1*... и m m...
            /// </summary>
            /// <param name="s"></param>
            /// <returns></returns>
            string ReadAst(string s)
            {
                if (s == null)
                    return s;
                else
                {
                    if (s.IndexOf("*") >= s.IndexOf("/"))
                        return s;
                    else
                    {
                        string[] split = splitter(s);
                        if (split == null)
                            return s;
                        else
                        {
                            string temp = "";
                            int time = 0;
                            for (int N = 0; N <= split.Length - 1; N++)
                            {
                                if (split[N].IndexOf("*") != -1)
                                {
                                    time = Convert.ToInt32(split[N].Substring(0, split[N].IndexOf("*")));
                                    if (split[N].IndexOf("*") == split[N].Length - 1 || (split[N].IndexOf("*") == split[N].Length - 2 && split[N].IndexOf("/") == split[N].Length - 1))
                                    {
                                        for (int i = 1; i <= time; i++)
                                            temp = temp + " 1* ";
                                        if (split[N][split[N].Length - 1] == '/')
                                            temp = temp + " /";
                                    }
                                    else
                                    {
                                        string val;
                                        if (split[N].IndexOf("/") == -1)
                                            val = split[N].Substring(split[N].IndexOf("*") + 1, split[N].Length - split[N].IndexOf("*") - 1);
                                        else
                                            val = split[N].Substring(split[N].IndexOf("*") + 1, split[N].IndexOf("/") - split[N].IndexOf("*") - 1);
                                        for (int i = 1; i <= time; i++)
                                            temp = temp + " " + val + " ";
                                        if (split[N].IndexOf("/") == -1)
                                            temp = temp + " /";
                                    }
                                }
                                else
                                {
                                    temp = temp + " " + split[N];
                                }
                            }
                            return temp.Trim();
                        }
                    }
                }
            }

            public string[] ReadAst2(string s)
            {
                if (s == null)
                    return null;
                else
                {
                    if (s.IndexOf("*") >= s.IndexOf("/"))
                        return splitter(s);
                    else
                    {
                        string[] split = splitter(s);
                        if (split == null)
                            return split;
                        else
                        {
                            int time = 0;
                            List<string> str = new List<string>();
                            for (int N = 0; N <= split.Length - 1; N++)
                            {
                                if (split[N].Replace("'", "").Equals("*"))
                                {
                                    str.Add(split[N]);
                                    continue;
                                }
                                if (split[N].Contains("*"))
                                {
                                    string temp = split[N].Replace("'", "");
                                    if (temp[0] == '*')
                                        time = 1;
                                    else
                                        time = Convert.ToInt32(split[N].Substring(0, split[N].IndexOf("*")));

                                    if (temp.IndexOf("*") == temp.Length - 1 || (temp.IndexOf("*") == temp.Length - 2 && temp.IndexOf("/") == temp.Length - 1))
                                    {
                                        for (int i = 1; i <= time; i++)
                                            str.Add("1*");
                                        if (temp[temp.Length - 1] == '/')
                                            str.Add("/");
                                    }
                                    else
                                    {
                                        string val;
                                        if (temp.IndexOf("/") == -1)
                                            val = temp.Substring(temp.IndexOf("*") + 1, temp.Length - temp.IndexOf("*") - 1);
                                        else
                                            val = temp.Substring(temp.IndexOf("*") + 1, temp.IndexOf("/") - temp.IndexOf("*") - 1);
                                        for (int i = 1; i <= time; i++)
                                            str.Add(val);
                                        if (temp.IndexOf("/") == -1)
                                            str.Add("/");
                                    }
                                }
                                else
                                {
                                    str.Add(split[N]);
                                }
                            }
                            return str.ToArray();
                        }
                    }
                }
            }
            bool already = false;
            bool AquRead = false;
            List<string> AquParam = new List<string>();
            /// <summary>
            /// Изменяет поля аргументов операторов из Editors
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void ChangeBlock(OurReader sr, StreamWriter sw, string type)
            {
                string s = "";
                string[] split;
                int end = 0;
                #region READ BOX
                if (type.ToUpper() == "BOX")
                {
                    do
                    {
                        sw.WriteLine(s);
                        s = sr.ReadLine();
                        split = splitter(s);
                    } while (split == null);

                    //s = ReadAst(s);
                    split = ReadAst2(s);
                    int i1, i2, j1, j2, k1, k2, count, old_count;
                    if (split[0] == "1*") i1 = Sector.iMin; else i1 = Convert.ToInt32(split[0]);
                    if (split[1] == "1*") i2 = Sector.iMax; else i2 = Convert.ToInt32(split[1]);
                    if (split[2] == "1*") j1 = Sector.jMin; else j1 = Convert.ToInt32(split[2]);
                    if (split[3] == "1*") j2 = Sector.jMax; else j2 = Convert.ToInt32(split[3]);
                    if (split[4] == "1*") k1 = 1; else k1 = Convert.ToInt32(split[4]);
                    if (split[5] == "1*") k2 = Storage.GridInfo.NK; else k2 = Convert.ToInt32(split[5]);
                    old_count = (i2 - i1 + 1) * (j2 - j1 + 1) * (k2 - k1 + 1);
                    if (i1 > Sector.iMax || i2 < Sector.iMin || j1 > Sector.jMax || j2 < Sector.jMin)
                    {
                        i1 = 1;
                        i2 = 0;
                    }
                    else
                    {
                        i1 = Math.Max(i1, Sector.iMin) - Sector.iMin + 1;
                        i2 = Math.Min(i2, Sector.iMax) - Sector.iMin + 1;
                        j1 = Math.Max(j1, Sector.jMin) - Sector.jMin + 1;
                        j2 = Math.Min(j2, Sector.jMax) - Sector.jMin + 1;
                    }
                    count = (i2 - i1 + 1) * (j2 - j1 + 1) * (k2 - k1 + 1);
                    if (count > 0)
                    {
                        sw.WriteLine(type);
                        sw.WriteLine(i1.ToString() + " " + i2.ToString() + " " + j1.ToString() + " " + j2.ToString() + " " + k1.ToString() + " " + k2.ToString() + " /");
                    }
                    else
                    {
                        sw.WriteLine("--" + type);
                        sw.WriteLine("--" + s);
                    }

                    s = sr.ReadLine();
                    bool Isend = false;
                    do
                    {
                        split = splitter(s);

                        if (split == null)
                        {
                            sw.WriteLine(s);
                            s = sr.ReadLine();
                            Isend = (s == null);
                            continue;
                        }

                        if (Editors.Contains(split[0]))
                        {
                            ChangeBlock(sr, sw, split[0]);
                            s = "";
                        }

                        if (Grids.Contains(split[0]))
                        {
                            string prop = split[0];
                            if (count == 0)
                                s = "--" + s;
                            //sw.WriteLine(s);
                            do
                            {
                                s = sr.ReadLine();
                                split = splitter(s);
                            } while (split == null);
                            if (count > 0)
                            {
                                if (count != old_count)
                                    if (s.Contains("*"))
                                    {
                                        sw.WriteLine(prop);
                                        s = split[0].Replace(split[0].Substring(0, split[0].IndexOf("*")), count.ToString()) + " /";
                                    }
                                    else
                                    {
                                        WriteProp(sr, sw, prop);
                                        s = "";
                                    }
                            }
                            else
                                s = "--" + s;
                            sw.WriteLine(s);
                            s = "";
                        }
                        sw.WriteLine(s);
                        Isend = (s == null);
                        if (!Isend)
                            Isend = (s.IndexOf("ENDBOX") != -1) || ololow.Contains(split[0]);
                        s = sr.ReadLine();
                    } while (!Isend);
                    if (count > 0)
                        sw.WriteLine(s);
                }
                #endregion
                #region READ NNC
                if (type.ToUpper() == "NNC" || type.ToUpper() == "EDITNNC" || type.ToUpper() == "EDITNNCR")
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                            if (end != 2)
                            {
                                int i1, i2, j1, j2;
                                i1 = Convert.ToInt32(split[0]);
                                i2 = Convert.ToInt32(split[3]);
                                j1 = Convert.ToInt32(split[1]);
                                j2 = Convert.ToInt32(split[4]);

                                if (i1 > Sector.iMax || i2 < Sector.iMin || j1 > Sector.jMax || j2 < Sector.jMin || i1 < Sector.iMin || i2 > Sector.iMax || j1 < Sector.jMin || j2 > Sector.jMax)
                                    sw.WriteLine("--" + s);
                                else
                                {
                                    i1 = Math.Max(i1, Sector.iMin) - Sector.iMin + 1;
                                    i2 = Math.Min(i2, Sector.iMax) - Sector.iMin + 1;
                                    j1 = Math.Max(j1, Sector.jMin) - Sector.jMin + 1;
                                    j2 = Math.Min(j2, Sector.jMax) - Sector.jMin + 1;
                                    split[0] = i1.ToString();
                                    split[3] = i2.ToString();
                                    split[1] = j1.ToString();
                                    split[4] = j2.ToString();
                                    string temp = "";
                                    for (int i = 0; i <= split.Length - 1; i++)
                                        temp = temp + split[i] + " ";
                                    sw.WriteLine(temp);
                                }
                            }
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                    sw.WriteLine("/");
                }
                #endregion
                #region READ FAULTS
                if (type.ToUpper() == "FAULTS")
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (split.Length <= 3)
                                sw.WriteLine(s);
                            else
                            {
                                int i1, i2, j1, j2;
                                i1 = Convert.ToInt32(split[1]);
                                i2 = Convert.ToInt32(split[2]);
                                j1 = Convert.ToInt32(split[3]);
                                j2 = Convert.ToInt32(split[4]);

                                if (i1 > Sector.iMax || i2 < Sector.iMin || j1 > Sector.jMax || j2 < Sector.jMin)
                                    sw.WriteLine("--" + s);
                                else
                                {
                                    if (!Sector.Fault.Contains(split[0].Replace("\'", "")))
                                    {
                                        Sector.Fault.Capacity = Sector.Fault.Capacity + 1;
                                        Sector.Fault.Add(split[0].Replace("\'", ""));
                                    }
                                    i1 = Math.Max(i1, Sector.iMin) - Sector.iMin + 1;
                                    i2 = Math.Min(i2, Sector.iMax) - Sector.iMin + 1;
                                    j1 = Math.Max(j1, Sector.jMin) - Sector.jMin + 1;
                                    j2 = Math.Min(j2, Sector.jMax) - Sector.jMin + 1;
                                    split[1] = i1.ToString();
                                    split[2] = i2.ToString();
                                    split[3] = j1.ToString();
                                    split[4] = j2.ToString();
                                    string temp = "";
                                    for (int i = 0; i <= split.Length - 1; i++)
                                        temp = temp + split[i] + " ";
                                    sw.WriteLine(temp);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
                #region READ MULTFLT
                if (type.ToUpper() == "MULTFLT")
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s.Replace("\'", ""));
                        if (split != null)
                        {
                            if (split.Length <= 1)
                                sw.WriteLine(s);
                            else
                            {
                                if (Sector.Fault.Contains(split[0]))
                                    sw.WriteLine(s);
                                else
                                    sw.WriteLine("--" + s);
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
                #region READ AQUANCON
                if (type.ToUpper() == "AQUANCON")
                {
                    sw.WriteLine(type);
                    already = true;
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (split.Length <= 3)
                                sw.WriteLine(s);
                            else
                            {
                                int i1, i2, j1, j2;
                                i1 = Convert.ToInt32(split[1]);
                                i2 = Convert.ToInt32(split[2]);
                                j1 = Convert.ToInt32(split[3]);
                                j2 = Convert.ToInt32(split[4]);

                                if (i1 > Sector.iMax || i2 < Sector.iMin || j1 > Sector.jMax || j2 < Sector.jMin)
                                    sw.WriteLine("--" + s);
                                if (!Sector.Aqu.Contains(split[0].Replace("\'", "")))
                                {
                                    //Sector.Aqu.Capacity = Sector.Aqu.Capacity + 1;
                                    Sector.Aqu.Add(split[0].Replace("\'", ""));
                                }
                                else
                                {
                                    if (Sector.Aqu.Contains(split[0].Replace("\'", "")))
                                    {
                                    }
                                    else
                                    {
                                        i1 = Math.Max(i1, Sector.iMin) - Sector.iMin + 1;
                                        i2 = Math.Min(i2, Sector.iMax) - Sector.iMin + 1;
                                        j1 = Math.Max(j1, Sector.jMin) - Sector.jMin + 1;
                                        j2 = Math.Min(j2, Sector.jMax) - Sector.jMin + 1;
                                        split[1] = i1.ToString();
                                        split[2] = i2.ToString();
                                        split[3] = j1.ToString();
                                        split[4] = j2.ToString();
                                        string temp = "";
                                        for (int i = 0; i <= split.Length - 1; i++)
                                            temp = temp + split[i] + " ";
                                        sw.WriteLine(temp);
                                    }
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1)
                                end = 1;
                            if (split[0].IndexOf("/") == 0)
                                end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                    if (AquRead)
                    {
                        sw.WriteLine(AquParam[0]);
                        for (int i = 1; i < AquParam.Count; i++)
                        {
                            split = ReadAst2(AquParam[i].Replace("\'", ""));
                            if (!Sector.Aqu.Contains(split[0]))
                            {
                                sw.WriteLine(AquParam[i]);
                            }
                        }
                        sw.WriteLine("/");
                    }
                }
                #endregion
                #region READ AQUCT&AQUFETP
                if (type.ToUpper() == "AQUCT" || type.ToUpper() == "AQUFETP")
                {
                    if (already)
                        sw.WriteLine(type);
                    else
                        AquParam.Add(type);
                    AquRead = true;
                    string aqu = "";
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        if (s == null)
                        {
                            split = null;
                            end = 2;
                        }
                        else
                            split = ReadAst2(s.Replace("\'", ""));
                        if (split != null)
                        {
                            if (split.Length <= 1)
                                sw.WriteLine(s);
                            else
                            {
                                if (already)
                                {
                                    if (!Sector.Aqu.Contains(split[0]))
                                    {
                                        sw.WriteLine(s);
                                        aqu = aqu + split[0] + " ";
                                    }
                                    else
                                        sw.WriteLine("--" + s);
                                }
                                else
                                {
                                    AquParam.Add(s);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                    //if (IsIn)
                    //    MessageBox.Show("There are aquifers: " + aqu + " in sector!");
                }
                #endregion
                #region READ COPY
                if (type.ToUpper() == "COPY")
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        split = splitter(s);
                        sw.WriteLine(s);
                        if (split != null)
                        {
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                    } while (end != 2);
                }
                #endregion
                #region READ OPERATIONS
                if (type.ToUpper() == "ADD" || type.ToUpper() == "MULTIPLY" || type.ToUpper() == "EQUALS" || type.ToUpper() == "MINVALUE" || type.ToUpper() == "MAXVALUE" || type.ToUpper() == "OPERATE")
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        int num;
                        if (type == "OPERATE") num = 1; else num = 2;
                        if (split != null)
                        {
                            if (split.Length <= 3)
                                sw.WriteLine(s);
                            else
                            {
                                int i1, i2, j1, j2;
                                if (split[num] != "1*") i1 = Convert.ToInt32(split[num]); else i1 = Sector.iMin;
                                if (split[num + 1] != "1*" && split.Length >= 5) i2 = Convert.ToInt32(split[num + 1]); else i2 = Sector.iMax;
                                if (split[num + 2] != "1*" && split.Length >= 6) j1 = Convert.ToInt32(split[num + 2]); else j1 = Sector.jMin;
                                if (split[num + 3] != "1*" && split.Length >= 7) j2 = Convert.ToInt32(split[num + 3]); else j2 = Sector.jMax;

                                if (i1 > Sector.iMax || i2 < Sector.iMin || j1 > Sector.jMax || j2 < Sector.jMin)
                                    sw.WriteLine("--" + s);
                                else
                                {
                                    i1 = Math.Max(i1, Sector.iMin) - Sector.iMin + 1;
                                    i2 = Math.Min(i2, Sector.iMax) - Sector.iMin + 1;
                                    j1 = Math.Max(j1, Sector.jMin) - Sector.jMin + 1;
                                    j2 = Math.Min(j2, Sector.jMax) - Sector.jMin + 1;
                                    split[num] = i1.ToString();
                                    if (split.Length >= 5) split[num + 1] = i2.ToString();
                                    if (split.Length >= 6) split[num + 2] = j1.ToString();
                                    if (split.Length >= 7) split[num + 3] = j2.ToString();
                                    string temp = "";
                                    for (int i = 0; i <= split.Length - 1; i++)
                                        temp = temp + split[i] + " ";
                                    sw.WriteLine(temp);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
                #region READ ARITHMETIC
                /*
                if (type.ToUpper() == "ARITHMETIC")
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        int num;
                        if (type == "OPERATE") num = 1; else num = 2;
                        if (split != null)
                        {
                            if (split.Length <= 3)
                                sw.WriteLine(s);
                            else
                            {
                                int i1, i2, j1, j2;
                                if (split[num] != "1*") i1 = Convert.ToInt32(split[num]); else i1 = Sector.iMin;
                                if (split[num + 1] != "1*" && split.Length >= 5) i2 = Convert.ToInt32(split[num + 1]); else i2 = Sector.iMax;
                                if (split[num + 2] != "1*" && split.Length >= 6) j1 = Convert.ToInt32(split[num + 2]); else j1 = Sector.jMin;
                                if (split[num + 3] != "1*" && split.Length >= 7) j2 = Convert.ToInt32(split[num + 3]); else j2 = Sector.jMax;

                                if (i1 > Sector.iMax || i2 < Sector.iMin || j1 > Sector.jMax || j2 < Sector.jMin)
                                    sw.WriteLine("--" + s);
                                else
                                {
                                    i1 = Math.Max(i1, Sector.iMin) - Sector.iMin + 1;
                                    i2 = Math.Min(i2, Sector.iMax) - Sector.iMin + 1;
                                    j1 = Math.Max(j1, Sector.jMin) - Sector.jMin + 1;
                                    j2 = Math.Min(j2, Sector.jMax) - Sector.jMin + 1;
                                    split[num] = i1.ToString();
                                    if (split.Length >= 5) split[num + 1] = i2.ToString();
                                    if (split.Length >= 6) split[num + 2] = j1.ToString();
                                    if (split.Length >= 7) split[num + 3] = j2.ToString();
                                    string temp = "";
                                    for (int i = 0; i <= split.Length - 1; i++)
                                        temp = temp + split[i] + " ";
                                    sw.WriteLine(temp);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                 */
                #endregion
                #region OPERATER
                if (type.ToUpper().Equals("OPERATER"))
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        split = splitter(s);
                        if (split != null)
                            if (split.Count() < 2)
                                sw.WriteLine(s);
                            else
                            {
                                if (opernum.Contains(Convert.ToInt32(split[1])))
                                    sw.WriteLine(s);
                                else
                                    sw.WriteLine("--" + s);
                            }
                        if (split != null)
                        {
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                    } while (end != 2);
                }
                #endregion
                #region MULTIREG
                if (type.ToUpper().Equals("MULTIREG"))
                {
                    sw.WriteLine(type);
                    do
                    {
                        s = sr.ReadLine();
                        s = s.Replace("/", " /");
                        split = splitter(s);
                        if (split.Length < 4)
                            sw.WriteLine(s);
                        else
                            switch (split[3])
                            {
                                case "M":
                                    if (multnum.Contains(Convert.ToInt32(split[2])))
                                        sw.WriteLine(s);
                                    else
                                        sw.WriteLine("--" + s);
                                    break;
                                case "F":
                                    if (fluxnum.Contains(Convert.ToInt32(split[2])))
                                        sw.WriteLine(s);
                                    else
                                        sw.WriteLine("--" + s);
                                    break;
                                case "O":
                                    if (opernum.Contains(Convert.ToInt32(split[2])))
                                        sw.WriteLine(s);
                                    else
                                        sw.WriteLine("--" + s);
                                    break;
                            }
                        if (split != null)
                        {
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                    } while (end != 2);
                }
                #endregion
            }
            string[] ololow = { "GRID", "EDIT", "PROPS", "REGIONS", "SOLUTION", "SUMMARY", "SCHEDULE" };
            Regex usergrid = new Regex("ARR[a-zA-Z_-]+");
            /// <summary>
            /// Имена свойств для дополнительной подгрузки при выгрузке сектора
            /// </summary>
            string[] Grids = { "ACTNUM", "NTG", "PORO", "PERMX", "PERMY", "PERMZ", "MULTX", "MULTY", "MULTZ", "TRANX", "TRANY", "TRANZ", "MULTX-", "MULTY-", "MULTZ-", "MULTPV",
                                 "KRG", "KRGR", "KRO", "KRORG", "KRORW", "KRW", "KRWR", "SGU", "SGCR", "SOGCR", "SOWCR", "SWATINIT", "SWCR", "SWL", "SWU", "FIPNUM", "SATNUM", "EQLNUM", "PVTNUM", "ROCKNUM", "MULTNUM", "OPERNUM"};
            /// <summary>
            /// Читает дополнительный грид, отстутствующий в проекте, но подключаемый в .data
            /// </summary>
            /// <param name="Name"></param>
            /// <param name="sr"></param>
            /// <returns></returns>
            private bool ReadDProperty(string Name, OurReader sr)
            {
                props = new CProp();
                props.val = new double[Storage.GridInfo.NI, Storage.GridInfo.NJ, Storage.GridInfo.NK];
                props.name = Name;
                int buffLen = 4 * 1024;
                char[] buffer = new char[buffLen];
                int num = 0;
                bool done = false;
                double value = double.NaN;
                bool point = false;
                bool neg = false;
                int x = 0; int y = 0; int z = 0;
                int dimmer = 0;
                int mult = 1;
                bool skipLine = false;
                char ch;
                int j;
                int exp = 0;
                bool isExp = false;
                do
                {
                    num = sr.ReadBlock(buffer, 0, buffLen);
                    for (j = 0; j < num; j++)
                    {
                        ch = buffer[j];
                        switch (ch)
                        {
                            case '-':
                                if ((j + 1 == num ? sr.Peek() : buffer[j + 1]) == '-')
                                    skipLine = true; // comments
                                else
                                    neg = true; // negative value flag
                                break;
                            case '\n':
                            case '\r':
                                skipLine = false;
                                break;
                        }

                        if (skipLine)
                            continue;

                        switch (ch)
                        {
                            case '/':
                                done = true;
                                break;
                            case '*':
                                mult = Convert.ToInt32(value);
                                value = 0;
                                dimmer = 0;
                                point = false;
                                break;
                            case '.':
                                point = true;
                                break;
                            case 'E':
                            case 'e':
                                isExp = true;
                                value = value * (neg ? -1 : 1);
                                neg = false;
                                break;
                            case ' ':
                            case '\t':
                            case '\n':
                            case '\r':
                                if (double.IsNaN(value)) continue;

                                #region write value
                                value = value * Math.Pow(10, exp - dimmer);
                                for (int i = 0; i < mult; i++)
                                {
                                    props.val[x, y, z] = value;
                                    x++;
                                    if (x == Storage.GridInfo.NI)
                                    {
                                        x = 0;
                                        y++;
                                        if (y == Storage.GridInfo.NJ)
                                        {
                                            y = 0;
                                            z++;
                                        }
                                    }
                                }
                                mult = 1;
                                exp = 0;
                                isExp = false;
                                value = double.NaN;
                                point = false;
                                dimmer = 0;
                                neg = false;
                                #endregion

                                break;
                            case '0':
                            case '1':
                            case '2':
                            case '3':
                            case '4':
                            case '5':
                            case '6':
                            case '7':
                            case '8':
                            case '9':
                                if (isExp)
                                {
                                    exp = exp * 10 + (ch - 48) * (neg ? -1 : 1);
                                    break;
                                }

                                if (double.IsNaN(value)) value = 0;
                                value = value * 10 + ch - 48;
                                if (point)
                                    dimmer++;
                                break;
                        }

                        if (done) break;
                    }
                } while (!done);

                //----------------------------------------------------
                if (x != 0 || y != 0 || z != Storage.GridInfo.NK)
                {
                    MessageBox.Show("Error in " + Name);
                    return false;
                }

                //sr.BaseStream.Position = GetActualPosition(sr);
                sr.DiscardBufferedData();

                return true;
            }

            private long GetActualPosition(OurReader reader)
            {
                // The current buffer of decoded characters
                char[] charBuffer = (char[])reader.GetType().InvokeMember("charBuffer"
                    , System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.GetField
                    , null, reader, null);

                // The current position in the buffer of decoded characters
                int charPos = (int)reader.GetType().InvokeMember("charPos"
                    , System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.GetField
                    , null, reader, null);

                // The number of bytes that the already-read characters need when encoded.
                int numReadBytes = reader.CurrentEncoding.GetByteCount(charBuffer, 0, charPos);

                // The number of encoded bytes that are in the current buffer
                int byteLen = (int)reader.GetType().InvokeMember("byteLen"
                    , System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.GetField
                    , null, reader, null);

                return reader.BaseStream.Position - byteLen + numReadBytes;
            }
            /// <summary>
            /// Считывает и записывает дополнительный грид name
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            /// <param name="name"></param>
            private void ReadWriteGrid(OurReader sr, StreamWriter sw, string name)
            {
                if (!ReadDProperty(name, sr))
                {
                    //MessageBox.Show("Error in " + name);
                }
                else
                {
                    bool IsMultNum = props.name.Equals("MULTNUM");
                    if (IsMultNum)
                        multnum.Clear();
                    bool IsFluxNum = props.name.Equals("FLUXNUM");
                    if (IsFluxNum)
                        fluxnum.Clear();
                    bool IsOperNum = props.name.Equals("OPERNUM");
                    if (IsOperNum)
                        opernum.Clear();
                    int counter = 0;
                    sw.WriteLine(name);
                    for (int k = 0; k < Storage.GridInfo.NK; k++)
                        for (int j = Sector.jMin; j <= Sector.jMax; j++)
                            for (int i = Sector.iMin; i <= Sector.iMax; i++)
                            {
                                if (IsMultNum)
                                {
                                    if (!multnum.Contains((int)props.val[i, j, k]))
                                        multnum.Add((int)props.val[i, j, k]);
                                }
                                if (IsFluxNum)
                                {
                                    if (!fluxnum.Contains((int)props.val[i, j, k]))
                                        fluxnum.Add((int)props.val[i, j, k]);
                                }
                                if (IsOperNum)
                                {
                                    if (!opernum.Contains((int)props.val[i, j, k]))
                                        opernum.Add((int)props.val[i, j, k]);
                                }
                                sw.Write(props.val[i, j, k].ToString() + " ");
                                counter = counter + 1;
                                if (counter > 3) { sw.WriteLine(); counter = 0; }
                            }
                    sw.WriteLine("/");
                }
            }
            #endregion
            #region SECTION GRID
            /// <summary>
            /// Читает секцию GRID
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            public void ProcessGRID(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;
                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessGRID(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        //sw.WriteLine(str);
                        ChangeBlock(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")))
                    {
                        WriteProp(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if ((/*Regex.IsMatch(splitted[0], "ARR[a-zA-Z\\_\\-]+") ||*/ Grids.Contains(splitted[0].Replace("\'", ""))) && !Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")) && splitted[0].IndexOf("ACTNUM") == -1)
                    {
                        File.AppendAllText(Sector.name + FS.root + ".sec", splitted[0] + " " + filename + " " + sr.CurrentLine.ToString() + "\r\n");
                        ReadWriteGrid(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0].Replace("\'", "").Equals("ACTNUM"))
                    {
                        WriteProp(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "SPECGRID")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        sw.WriteLine(Sector.NI.ToString() + " " + Sector.NJ.ToString() + " " + Storage.GridInfo.NK + " 1 F /");
                        sw.WriteLine("--//old " + str + "/");
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "COORD")
                    {
                        WriteCoord(sr, sw);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "ZCORN")
                    {
                        WriteZCorn(sr, sw);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "EDIT")
                    {
                        IsEdit = true;
                        sw.WriteLine("--*DefineSector*--");
                        sw.WriteLine("EQUALS");
                        sw.WriteLine("FLUXNUM 1 1 " + Sector.NI.ToString() + " 1 " + Sector.NJ.ToString() + " 1 " + Storage.GridInfo.NK + " /");
                        sw.WriteLine("FLUXNUM 2 2 " + (Sector.NI - 1).ToString() + " 2 " + (Sector.NJ - 1).ToString() + " 1 " + Storage.GridInfo.NK + " /");
                        sw.WriteLine("/");
                        sw.WriteLine("FLUXTYPE");
                        sw.WriteLine("\'PRESSURE\' /");
                        sw.WriteLine("USEFLUX");
                        sw.WriteLine("\'" + FS.root + "\' /");
                        sw.WriteLine("FLUXREG");
                        sw.WriteLine("2 /");
                        sw.WriteLine("--*EndDefine*--");
                        sw.WriteLine("");
                        sw.WriteLine(str);
                        return;
                    }

                    if (splitted[0] == "PROPS")
                    {
                        IsEdit = false;
                        sw.WriteLine("--*DefineSector*--");
                        sw.WriteLine("EQUALS");
                        sw.WriteLine("FLUXNUM 1 1 " + Sector.NI.ToString() + " 1 " + Sector.NJ.ToString() + " 1 " + Storage.GridInfo.NK + " /");
                        sw.WriteLine("FLUXNUM 2 2 " + (Sector.NI - 1).ToString() + " 2 " + (Sector.NJ - 1).ToString() + " 1 " + Storage.GridInfo.NK + " /");
                        sw.WriteLine("/");
                        sw.WriteLine("FLUXTYPE");
                        sw.WriteLine("\'PRESSURE\' /");
                        sw.WriteLine("USEFLUX");
                        sw.WriteLine("\'" + FS.root + "\' /");
                        sw.WriteLine("FLUXREG");
                        sw.WriteLine("2 /");
                        sw.WriteLine("--*EndDefine*--");
                        sw.WriteLine("");
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();
                } while (str != null);
            }
            #endregion
            #region SECTION EDIT
            /// <summary>
            /// Читает секцию EDIT
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void ProcessEDIT(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;

                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessEDIT(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        //sw.WriteLine(str);
                        ChangeBlock(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")))
                    {
                        WriteProp(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Grids.Contains(splitted[0].Replace("\'", "")) && !Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")) && splitted[0].IndexOf("ACTNUM") == -1)
                    {
                        File.AppendAllText(Sector.name + FS.root + ".sec", splitted[0] + " " + filename + " " + sr.CurrentLine.ToString() + "\r\n");
                        ReadWriteGrid(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "PROPS")
                    {
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);

            }
            #endregion
            #region SECTION PROPS
            /// <summary>
            /// Читает секцию PROPS
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void ProcessPROPS(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;

                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessPROPS(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        //sw.WriteLine(str);
                        ChangeBlock(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")))
                    {
                        WriteProp(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Grids.Contains(splitted[0].Replace("\'", "")) && !Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")) && splitted[0].IndexOf("ACTNUM") == -1)
                    {
                        File.AppendAllText(Sector.name + FS.root + ".sec", splitted[0] + " " + filename + " " + sr.CurrentLine.ToString() + "\r\n");
                        ReadWriteGrid(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "REGIONS")
                    {
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);
            }
            #endregion
            #region SECTION REGIONS
            /// <summary>
            /// Читает секцию REGIONS
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void ProcessREGIONS(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;

                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessREGIONS(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        //sw.WriteLine(str);
                        ChangeBlock(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")))
                    {
                        WriteProp(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (Grids.Contains(splitted[0].Replace("\'", "")) && !Storage.Props.Static.PropN.ContainsKey(splitted[0].Replace("\'", "")) && splitted[0].IndexOf("ACTNUM") == -1)
                    {
                        File.AppendAllText(Sector.name + FS.root + ".sec", splitted[0] + " " + filename + " " + sr.CurrentLine.ToString() + "\r\n");
                        ReadWriteGrid(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "SOLUTION")
                    {
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);
            }
            #endregion
            #region SECTION SOLUTION
            /// <summary>
            /// Читает секцию SOLUTION
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            private void ProcessSOLUTION(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;

                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessSOLUTION(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        ChangeBlock(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "SUMMARY")
                    {
                        sw.WriteLine(str);
                        return;
                    }

                    if (splitted[0] == "SCHEDULE")
                    {
                        IsSummary = false;
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);
            }
            #endregion
            #region SECTION SUMMARY
            /// <summary>
            /// Читает секцию SUMMARY
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            /// 

            private string[] WordsForHM = { "WOPR", "WWPR", "WLPR", "WOPT", "WWPT", "WLPT", "WWCT", "WBHP", "WOPRH", "WWPRH", "WLPRH", "WOPTH", "WWPTH", "WLPTH", "WWCTH", "WBHPH", 
                                          "GOPR", "GWPR", "GLPR", "GOPT", "GWPT", "GLPT", "GWCT", "GOPRH", "GWPRH", "GLPRH", "GOPTH", "GWPTH", "GLPTH", "GWCTH",
                                          "FOPR", "FWPR", "FLPR", "FOPT", "FWPT", "FLPT", "FWCT", "FOPRH", "FWPRH", "FLPRH", "FOPTH", "FWPTH", "FLPTH", "FWCTH"};
            private bool[] WordsPresent = new bool[44];
            private void ProcessSUMMARY(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;
                bool Include = false;
                List<string> Words = WordsForHM.ToList();
                #region WordsPresent
                for (int i = 0; i < 44; i++)
                {
                    WordsPresent[i] = false;
                }
                #endregion
                do
                {
                    splitted = splitter(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessSUMMARY(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        Include = true;
                        continue;
                    }
                    #endregion
                    if (splitted[0] == "SCHEDULE" || splitted[0] == "RECU")
                    {
                        if (!Include)
                        {
                            for (int i = 0; i < 44; i++)
                            {
                                if (!WordsPresent[i])
                                    sw.WriteLine(Words[i] + " /");
                            }
                            sw.WriteLine();
                        }
                        sw.WriteLine(str);
                        return;
                    }
                    if (Words.Contains(splitted[0]))
                    {
                        WordsPresent[Words.IndexOf(splitted[0])] = true;
                    }
                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);
                if (Include)
                {
                    for (int i = 0; i < 44; i++)
                    {
                        if (!WordsPresent[i])
                            sw.WriteLine(Words[i] + " /");
                    }
                    sw.WriteLine();
                }
            }
            #endregion
            #region SECTION SCHEDULE
            string[] WellOperate = {"WELSPECS", "COMPDAT", "ACTIONX", "WCONHIST", "WCONINJH", "WEFAC", "WELTARG", "WPIMULT", "WCONPROD", "WCONINJE", "WTADD", "WTMULT", "WECON", 
                                   "ACNIONW", "ACTIONS", "DELAYACT", "WTEST", "WCYCLE", "WELOPEN", "COMPINJK", "WFRACP", "WDFAC", "WELDRAW"};
            /// <summary>
            /// Обрабатывает операции со скважинами. Сохраняет скважины из сектора в Sector.Well
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            /// <param name="name"></param>
            public  void DoWellOperate(OurReader sr, StreamWriter sw, string name)
            {
                string s = "";
                string[] split;
                int end = 0;
                sw.WriteLine(name);
                #region READ ACTION
                if (name == "ACTIONX" || name == "ACTIONW" || name == "ACTIONS")
                {
                    //List<string> buff = new List<string>();
                    if (name == "ACTIONX")
                    {
                        //buff.Add("ACTIONX");
                        s = sr.ReadLine();
                        sw.WriteLine(s);
                    }
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s.Replace("\'", ""));
                        if (split != null)
                        {
                            if (split.Length <= 1)
                                sw.WriteLine(s);
                            else
                            {
                                if (Sector.Well.Contains(split[1]) || split[1] == "FIELD" || split[1] == "*")
                                {
                                    sw.WriteLine(s);
                                }
                                else
                                {
                                    sw.WriteLine("YEAR <= 1900 /");
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
                #region READ COMPDAT&WELSPECS&WELOPEN
                if (name == "WELSPECS" || name == "COMPDAT" || name == "WELOPEN" || name.Equals("COMPINJK") || name.Equals("WFRACP"))
                {
                    //sw.WriteLine(name);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (split.Length <= 3 || name.Equals("WELOPEN"))
                            {
                                if (Sector.Well.Contains(split[0]) || split[0].Contains("/"))
                                    sw.WriteLine(s);
                            }
                            else
                            {
                                int i, j, gap;
                                if (name == "COMPDAT" || name.Equals("COMPINJK") || name.Equals("FWRACP"))
                                    gap = 1;
                                else
                                    gap = 2;
                                if (split[gap].Contains("*"))
                                {
                                    i = Sector.Well.Contains(split[0].Replace("\'", "")) ? Sector.iMin + 1 : Sector.iMin;
                                }
                                else
                                    i = Convert.ToInt32(split[gap]);
                                if (split[gap + 1].Contains("*"))
                                {
                                    j = Sector.Well.Contains(split[0].Replace("\'", "")) ? Sector.jMin + 1 : Sector.jMin;
                                }
                                else
                                    j = Convert.ToInt32(split[gap + 1]);

                                if (i - 1 > Sector.iMax || i - 1 < Sector.iMin || j - 1 > Sector.jMax || j - 1 < Sector.jMin)
                                {
                                    //sw.WriteLine("--" + s);
                                }
                                else
                                {
                                    if (!Sector.Well.Contains(split[0].Replace("\'", "")))
                                    {
                                        Sector.Well.Add(split[0].Replace("\'", ""));
                                    }
                                    i = i - Sector.iMin;
                                    j = j - Sector.jMin;
                                    if (!split[gap].Contains("*"))
                                        split[gap] = i.ToString();
                                    if (!split[gap + 1].Contains("*"))
                                        split[gap + 1] = j.ToString();
                                    string temp = "";
                                    for (int k = 0; k <= split.Length - 1; k++)
                                        temp = temp + split[k] + " ";
                                    sw.WriteLine(temp);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
                #region READ WPIMULT
                if (name == "WPIMULT")
                {
                    //sw.WriteLine(name);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (!Sector.Well.Contains(split[0].Replace("\'", "")))
                            {
                                //sw.WriteLine(s);
                            }
                            else
                            {
                                if (split.Length <= 3)
                                    sw.WriteLine(s);
                                else
                                {
                                    int i, j;
                                    if (split[2] != "1*") i = Convert.ToInt32(split[2]); else i = 0;
                                    if (split[3] != "1*") j = Convert.ToInt32(split[3]); else j = 0;

                                    if (i > Sector.iMax || i < Sector.iMin || j > Sector.jMax || j < Sector.jMin)
                                    {
                                        //sw.WriteLine("--" + s);
                                        if (i == 0 && j == 0)
                                            sw.WriteLine(s);
                                    }
                                    else
                                    {
                                        i = i - Sector.iMin;
                                        j = j - Sector.jMin;
                                        split[2] = i.ToString();
                                        split[3] = j.ToString();
                                        string temp = "";
                                        for (int k = 0; k <= split.Length - 1; k++)
                                            temp = temp + split[k] + " ";
                                        sw.WriteLine(temp);
                                    }
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                    sw.WriteLine("/");
                }
                #endregion
                #region READ OTHERS
                if (name == "WCONHIST" || name == "WCONINJH" || name == "WEFAC" || name == "WELTARG" || name == "WCONINJE" || name == "WTADD" || name == "WTMULT" || name == "WECON" || name == "WTEST" || name == "WCYCLE" || name == "WCONPROD")
                {
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s.Replace("\'", ""));
                        if (split != null)
                        {
                            if (split.Length <= 1)
                                sw.WriteLine(s);
                            else
                            {
                                if (Sector.Well.Contains(split[0]))
                                    sw.WriteLine(s);
                                else
                                {
                                    //sw.WriteLine("--" + s);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
            }
            /// <summary>
            /// Обрабатывает операции со скважинами. Сохраняет скважины из сектора в Sector.Well
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            /// <param name="name"></param>
            public void DoWellOperate2(OurReader sr, StreamWriter sw, string name)
            {
                string s = "";
                string[] split;
                int end = 0;
                sw.WriteLine(name);
                #region READ ACTION
                if (name == "ACTIONX" || name == "ACTIONW" || name == "ACTIONS")
                {
                    //List<string> buff = new List<string>();
                    if (name == "ACTIONX")
                    {
                        //buff.Add("ACTIONX");
                        s = sr.ReadLine();
                        sw.WriteLine(s);
                    }
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s.Replace("\'", ""));
                        if (split != null)
                        {
                            if (split.Length <= 1)
                                sw.WriteLine(s);
                            else
                            {
                                if (Sector.Well.Contains(split[1]) || split[1] == "FIELD" || split[1] == "*")
                                {
                                    sw.WriteLine(s);
                                }
                                else
                                {
                                    sw.WriteLine("YEAR <= 1900 /");
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
                #region READ COMPDAT&WELSPECS&WELOPEN
                if (name == "WELSPECS" || name == "COMPDAT" || name == "WELOPEN" || name.Equals("COMPINJK") || name.Equals("WFRACP"))
                {
                    //sw.WriteLine(name);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (split.Length <= 3 || name.Equals("WELOPEN"))
                            {
                                if (Sector.Well.Contains(split[0]) || split[0].Contains("/"))
                                    sw.WriteLine(s);
                            }
                            else
                            {
                                int i, j, gap;
                                if (name == "COMPDAT" || name.Equals("COMPINJK") || name.Equals("FWRACP"))
                                    gap = 1;
                                else
                                    gap = 2;
                                if (split[gap].Contains("*"))
                                {
                                    i = 1;
                                }
                                else
                                    i = (Storage.MF.Iinvert)? Storage.GridInfo.NI - Convert.ToInt32(split[gap])+1 : Convert.ToInt32(split[gap]);
                                if (split[gap + 1].Contains("*"))
                                {
                                    j = 1;
                                }
                                else
                                    j = (Storage.MF.Jinvert) ? Storage.GridInfo.NJ - Convert.ToInt32(split[gap+1]) + 1 : Convert.ToInt32(split[gap+1]);

                                if (!Sector.Well.Contains(split[0].Replace("\'", "")))
                                    {
                                        Sector.Well.Add(split[0].Replace("\'", ""));
                                    }
                                    if (!split[gap].Contains("*"))
                                        split[gap] = i.ToString();
                                    if (!split[gap + 1].Contains("*"))
                                        split[gap + 1] = j.ToString();
                                    string temp = "";
                                    for (int k = 0; k <= split.Length - 1; k++)
                                        temp = temp + split[k] + " ";
                                    sw.WriteLine(temp);
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s); 
                    } while (end != 2);
                }
                #endregion
                #region READ WPIMULT
                if (name == "WPIMULT")
                {
                    //sw.WriteLine(name);
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s);
                        if (split != null)
                        {
                            if (!Sector.Well.Contains(split[0].Replace("\'", "")))
                            {
                                //sw.WriteLine(s);
                            }
                            else
                            {
                                if (split.Length <= 3)
                                    sw.WriteLine(s);
                                else
                                {
                                    int i, j;
                                    if (split[2] != "1*") i = Convert.ToInt32(split[2]); else i = 0;
                                    if (split[3] != "1*") j = Convert.ToInt32(split[3]); else j = 0;

                                    if (i > Sector.iMax || i < Sector.iMin || j > Sector.jMax || j < Sector.jMin)
                                    {
                                        //sw.WriteLine("--" + s);
                                        if (i == 0 && j == 0)
                                            sw.WriteLine(s);
                                    }
                                    else
                                    {
                                        i = i - Sector.iMin;
                                        j = j - Sector.jMin;
                                        split[2] = i.ToString();
                                        split[3] = j.ToString();
                                        string temp = "";
                                        for (int k = 0; k <= split.Length - 1; k++)
                                            temp = temp + split[k] + " ";
                                        sw.WriteLine(temp);
                                    }
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                    sw.WriteLine("/");
                }
                #endregion
                #region READ OTHERS
                if (name == "WCONHIST" || name == "WCONINJH" || name == "WEFAC" || name == "WELTARG" || name == "WCONINJE" || name == "WTADD" || name == "WTMULT" || name == "WECON" || name == "WTEST" || name == "WCYCLE" || name == "WCONPROD")
                {
                    do
                    {
                        s = sr.ReadLine();
                        //s = ReadAst(s);
                        split = ReadAst2(s.Replace("\'", ""));
                        if (split != null)
                        {
                            if (split.Length <= 1)
                                sw.WriteLine(s);
                            else
                            {
                                if (Sector.Well.Contains(split[0]))
                                    sw.WriteLine(s);
                                else
                                {
                                    //sw.WriteLine("--" + s);
                                }
                            }
                            if (split[split.Length - 1].IndexOf("/") != -1) end = 1;
                            if (split[0].IndexOf("/") == 0) end = end + 1;
                        }
                        else
                            sw.WriteLine(s);
                    } while (end != 2);
                }
                #endregion
            }
            /// <summary>
            /// Читает секцию SCHEDULE
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            public void ProcessSCHEDULE(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;
                do
                {
                    //str = ReadAst(str);
                    splitted = ReadAst2(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = Sector.name.Substring(0, Sector.name.Length - 2);
                            write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = Sector.name + file.Substring(1);
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Create, FileAccess.Write, FileShare.Read));
                        ProcessSCHEDULE(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        ChangeBlock(sr, sw, splitted[0]);
                        str = "";
                        continue;
                    }

                    if (WellOperate.Contains(splitted[0]))
                    {
                        DoWellOperate(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);
            }
            /// <summary>
            /// Читает секцию SCHEDULE
            /// </summary>
            /// <param name="sr"></param>
            /// <param name="sw"></param>
            public void ProcessSCHEDULE2(OurReader sr, StreamWriter sw, string filename)
            {
                string str = sr.ReadLine();
                string[] splitted;
                do
                {
                    //str = ReadAst(str);
                    splitted = ReadAst2(str);

                    if (splitted == null)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #region READ INCLUDE
                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        string path, file, read, write;
                        //path = GetPath(str);
                        file = GetFile(str);
                        if (file.Contains(".\\"))
                        {
                            read = FS.Dir.Substring(0, FS.Dir.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                            write = read.Replace(".","_invert.");
                            //write = write.Substring(0, write.LastIndexOf("\\")) + file.Replace(".\\", "\\");
                        }
                        else
                        {
                            if (file[0] != '\\')
                                file = "\\" + file;
                            read = FS.Dir + file;
                            write = read.Replace(".", "_invert.");
                        }
                        path = write.Substring(0, write.LastIndexOf("\\"));
                        OurReader sr_new = new OurReader(new FileStream(read, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                        StreamWriter sw_new = new StreamWriter(new FileStream(write, FileMode.Append, FileAccess.Write, FileShare.Read));
                        ProcessSCHEDULE2(sr_new, sw_new, write);
                        sw_new.Flush();
                        sr_new.Dispose();
                        sw_new.Dispose();
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }
                    #endregion
                    if (Editors.Contains(splitted[0]))
                    {
                        ChangeBlock(sr, sw, splitted[0]);
                        str = "";
                        continue;
                    }

                    if (WellOperate.Contains(splitted[0]))
                    {
                        //DoWellOperate(sr, sw, splitted[0]);
                        DoWellOperate2(sr, sw, splitted[0]);
                        str = sr.ReadLine();
                        continue;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();

                } while (str != null);
            }
            #endregion

            #region splitters
            string[] splitast(string str)
            {
                string[] splitted = splitter(str);

                if (splitted == null) return null;

                List<string> result = new List<string>();
                foreach (string s in splitted)
                    if (!s.Contains('*')) result.Add(s);
                    else
                        if (s[s.Length - 1] == '*')
                            for (int i = 0; i < Convert.ToInt32(s.Substring(0, s.Length - 1)); i++)
                                result.Add("1*");
                        else
                        {
                            string[] tmp = s.Split('*');
                            for (int i = 0; i < Convert.ToInt32(tmp[0]); i++)
                                result.Add(tmp[1]);
                        }

                return result.ToArray();
            }

            private string[] splitterer(string str)
            {
                if (str == null) { return null; }
                else
                {
                    int coms = str.IndexOf("--");
                    if (coms > 0) str = str.Substring(0, coms - 1);
                    if (coms == 0) return null;
                    if (!str.Contains('\''))
                        return str.Trim().ToUpper().Split(splitArray, StringSplitOptions.RemoveEmptyEntries);
                    else
                    {
                        str.Replace(" '", " '**");
                        str.Replace("\t'", "\t'**");
                        List<string> result = new List<string>();

                        foreach (string s in str.Split('\''))
                            if (!s.Contains("**"))
                                result.AddRange(s.Split(splitArray));
                            else
                                result.Add(s.Substring(2, s.Length - 2));
                        return result.ToArray();
                    }
                }
            }

            private static string[] SplitterLOL(string str)
            {
                if (str == null) { return null; }
                int coms = str.IndexOf("--");
                if (coms > 0) str = str.Substring(0, coms - 1);
                if (coms == 0) return null;

                Queue<string> result = new Queue<string>();

                if (str.IndexOf(' ') == -1 && str.IndexOf('/') == -1) // single-word
                {
                    result.Enqueue(str);
                    return result.ToArray();
                }

                //bool read = true;
                bool noBreak = false;
                //string readed = string.Empty;
                StringBuilder readed = new StringBuilder();

                for (int i = 0; i < str.Length; i++) // split to words
                {
                    if (str[i] == '\'') // 'xxx' flag
                    {
                        noBreak = !noBreak;
                        continue;
                    }

                    if (str[i] == ' ' && !noBreak)
                    {
                        result.Enqueue(readed.ToString());
                        readed.Clear();
                        continue;
                    }

                    if (str[i] == '/' && !noBreak)
                        if (readed.Length != 0)
                        {
                            result.Enqueue(readed.ToString());
                            result.Enqueue("/");
                            return result.ToArray();
                        }
                        else
                        {
                            result.Enqueue("/");
                            return result.ToArray();
                        }

                    readed.Append(str[i]);
                }
                result.Enqueue(readed.ToString());
                return result.ToArray();
                //return null;
            }
            #endregion

        }
    }
}
