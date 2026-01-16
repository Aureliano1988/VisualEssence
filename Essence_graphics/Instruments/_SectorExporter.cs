using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.IO;

namespace Essence_graphics
{
    public partial class CInstruments
    {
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
            public void PerformFLUXExport()
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                CBinaryReader br = new CBinaryReader();
                CHeader Header;

                int[] actnum = new int[Sector.NI * Sector.NJ * (Storage.GridInfo.NK)];

                List<int> INDXFLUX = new List<int>();
                List<int> FLUXNUM = new List<int>();
                List<int> FLUXNUM2 = new List<int>();
                List<int> UNRSTINDEX = new List<int>();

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
                if (DateTime.Compare(Sector.InitDate, Sector.Steps[0]) != 0)
                {
                    Storage.MF.LogBox.Add("FLUX-File generator: No restart information for step 0 found. Using step 1 data.");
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

                WriteFLUX();

                Sector.ClearArrays();
                sw.Stop();
                Storage.MF.LogBox.Add("FLUX-file exported in " + sw.Elapsed);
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
                bw.openBinaryFile(FS.Data + ".flux");

                Header.Name = "FLUXTYPE";
                Header.Count = 2;
                Header.Type = "CHAR";
                bw.WriteHeader(Header);
                StoWrite = new string[2];
                StoWrite[0] = "E100    ";
                StoWrite[1] = "PRESSURE";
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

                    bw.WriteHeader("SWAT", Sector.PRESSURE[0].Length, "DOUB");
                    bw.WriteDoubleList(Sector.SWAT[i]);

                    if (Sector.SGAS.Count > 0)
                    {
                        bw.WriteHeader("SGAS", Sector.PRESSURE[0].Length, "DOUB");
                        bw.WriteDoubleList(Sector.SGAS[i]);

                        bw.WriteHeader("RS", Sector.PRESSURE[0].Length, "DOUB");
                        bw.WriteDoubleList(Sector.RS[i]);

                        bw.WriteHeader("SOIL", Sector.PRESSURE[0].Length, "DOUB");
                        DtoWrite = new double[Sector.INDXFLUX.Length];
                        for (int it = 0; it < Sector.INDXFLUX.Length; it++)
                            DtoWrite[it] = 1d - (double)Sector.SWAT[i][it] - (double)Sector.SGAS[i][it];
                        bw.WriteDoubleList(DtoWrite);
                    }
                    else
                    {
                        bw.WriteHeader("SOIL", Sector.PRESSURE[0].Length, "DOUB");
                        DtoWrite = new double[Sector.INDXFLUX.Length];
                        for (int it = 0; it < Sector.INDXFLUX.Length; it++)
                            DtoWrite[it] = 1d - (double)Sector.SWAT[i][it];
                        bw.WriteDoubleList(DtoWrite);
                    }
                }

                bw.closeBinaryFile();
            }

            /// <summary>
            /// Хранилище информации для 
            /// </summary>
            public SSector Sector;
            public class SSector
            {
                public int iMin, iMax, jMin, jMax;
                public int NI, NJ;
                //public List<float[]> POIL = new List<float[]>();
                public List<float[]> PRESSURE = new List<float[]>();
                public List<float[]> SWAT = new List<float[]>();
                public List<float[]> SGAS = new List<float[]>();
                public List<float[]> RS = new List<float[]>();
                public int[] INDXFLUX;
                public int[] FLUXNUM;
                public int[] FLUXNUM2;
                public DateTime InitDate;
                public List<DateTime> Steps = new List<DateTime>();

                public void ClearArrays()
                {
                    //POIL.Clear(); POIL.Capacity = 0;
                    PRESSURE.Clear(); PRESSURE.Capacity = 0;
                    SWAT.Clear(); SWAT.Capacity = 0;
                    SGAS.Clear(); SGAS.Capacity = 0;
                    RS.Clear(); RS.Capacity = 0;
                    Steps.Clear(); Steps.Capacity = 0;
                    INDXFLUX = null;
                    FLUXNUM = null;
                    FLUXNUM2 = null;
                }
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

            public void ProcessDATA()
            {
                StreamReader sr = new StreamReader(new FileStream(FS.Data, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                StreamWriter sw = new StreamWriter(new FileStream(FS.Dir + "\\Sector\\" + FS.root + ".data", FileMode.Create, FileAccess.Write, FileShare.Read));

                ProcessRUNSPEC(sr, sw);
                ProcessGRID(sr, sw);
                //ProcessEDIT();
                //ProcessPROPS();
                //ProcessREGIONS();
                //ProcessSOLUTION();
                //ProcessSCHEDULE();

                sw.Flush();
                sw.Dispose();
                sr.Dispose();
            }

            char[] splitArray = { ' ', '\t' };
            private string[] splitter(string str)
            {
                str = System.Text.RegularExpressions.Regex.Replace(str, @"\s+", " ").Trim().ToUpper();
                int coms = str.IndexOf("--");
                if (coms > 0) str = str.Substring(0, coms - 1);
                if (coms == 0)
                    return null;
                else
                {
                    coms = str.IndexOf('\'');
                    if (coms < 0)
                        return str.Split(splitArray, StringSplitOptions.RemoveEmptyEntries);
                    else
                    {
                        List<string> rtemp = new List<string>();
                        bool lo = false;
                        StringBuilder sb = new StringBuilder();
                        for (int i = 0; i < str.Length; i++)
                        {
                            if (str[i] == '\'')
                            {
                                lo = !lo; continue;
                            }

                            if ((str[i] == ' ' || str[i] == '\t') && !lo)
                            {
                                rtemp.Add(sb.ToString());
                                sb.Clear();
                            }
                            sb.Append(str[i]);
                        }
                        return rtemp.ToArray();
                    }
                }
            }

            private void ProcessRUNSPEC(StreamReader sr, StreamWriter sw)
            {
                string str = sr.ReadLine();
                string[] splitted;

                do
                {
                    splitted = splitter(str);

                    if (splitted == null || splitted.Length == 0)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        sw.WriteLine(str);

                        FileStream fsr = new FileStream(FS.Dir + "\\" + splitted[0], FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                        StreamReader swr = new StreamReader(fsr);
                        FileStream fsw = new FileStream(FS.Dir + "\\Sector\\" + splitted[0], FileMode.Create, FileAccess.Write, FileShare.Read);
                        StreamWriter sww = new StreamWriter(fsw);
                        
                        ProcessRUNSPEC(swr, sww);
                        sww.Flush();
                        swr.Dispose();
                        sww.Dispose();
                        fsw.Dispose();
                        fsr.Dispose();
                        str = sr.ReadLine(); continue;

                    }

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

                    if (splitted[0] == "GRID")
                    {
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();
                } while (str != null);
            }

            string[] Editors = { "ADD", "MULTIPLY", "EQUALS", "MINVALUE", "MAXVALUE", "OPERATE", "COPY" };
            private void ProcessGRID(StreamReader sr, StreamWriter sw)
            {
                string str = sr.ReadLine();
                string[] splitted;

                do
                {
                    splitted = splitter(str);

                    if (splitted == null || splitted.Length == 0)
                    {
                        sw.WriteLine(str);
                        str = sr.ReadLine();
                        continue;
                    }

                    if (splitted[0] == "INCLUDE")
                    {
                        do
                        {
                            sw.WriteLine(str);
                            str = sr.ReadLine();
                            splitted = splitter(str);
                        } while (splitted == null);

                        sw.WriteLine(str);

                        FileStream fsr=new FileStream(FS.Dir + "\\" + splitted[0], FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                        StreamReader swr = new StreamReader(fsr);
                        FileStream fsw=new FileStream(FS.Dir + "\\Sector\\" + splitted[0], FileMode.Create, FileAccess.Write, FileShare.Read);
                        StreamWriter sww = new StreamWriter(fsw);
                        ProcessGRID(swr, sww);
                        sww.Flush();
                        swr.Dispose();
                        sww.Dispose();
                        fsw.Dispose();
                        fsr.Dispose();
                        str = sr.ReadLine(); continue;
                    }

                    if (Editors.Contains<string>(splitted[0]))
                    {
                        // REWORK EDITOR-KEYWORDS
                    }

                    if (Storage.Props.Static.PropN.ContainsKey(splitted[0]))
                    {
                        // REPLACE PROPERTY

                        do // skipping input
                        {
                            str = sr.ReadLine();
                        }
                        while (!str.Contains("/"));

                        WriteProperty(sw, splitted[0]);

                        str = sr.ReadLine(); continue;
                    }

                    if (splitted[0] == "SPECGRID")
                    {

                    }

                    if (splitted[0] == "COORD")
                    {
                        // REPLACE COORD

                        do // skipping input
                        {
                            str = sr.ReadLine();
                        }
                        while (!str.Contains("/"));

                        WriteCOORD(sw);
                        str = sr.ReadLine(); continue;
                    }

                    if (splitted[0] == "ZCORN")
                    {
                        // REPLACE ZCORN

                        do // skipping input
                        {
                            str = sr.ReadLine();
                        }
                        while (!str.Contains("/"));

                        WriteZCORN(sw);
                        str = sr.ReadLine(); continue;
                    }

                    if (splitted[0] == "EDIT" || splitted[0] == "PROPS")
                    {
                        sw.WriteLine(str);
                        return;
                    }

                    sw.WriteLine(str);
                    str = sr.ReadLine();
                } while (str != null);
            }

            private void WriteCOORD(StreamWriter sw)
            {
                int counter = 0;

                /*sw.WriteLine("SPECGRID");
                sw.WriteLine(Sector.NI + " " + Sector.NJ + " " + Storage.GridInfo.NK + " 1 F /");
                sw.WriteLine();*/

                sw.WriteLine("COORD");
                for (int j = Sector.jMin; j <= Sector.jMax + 1; j++)
                    for (int i = Sector.iMin; i <= Sector.iMax + 1; i++)
                    {
                        sw.Write(Storage.GridInfo.coordX(i, j, 0) + " " + Storage.GridInfo.coordY(i, j, 0) + " " + Storage.GridInfo.coordZ(i, j, 0) + " "
                            + Storage.GridInfo.coordX(i, j, 1) + " " + Storage.GridInfo.coordY(i, j, 1) + " " + Storage.GridInfo.coordZ(i, j, 1) + " ");
                        counter++;
                        if (counter > 2) { sw.WriteLine(); counter = 0; }
                    }
                sw.WriteLine(" /");
                sw.WriteLine();

            }

            private void WriteZCORN(StreamWriter sw)
            {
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
                sw.WriteLine();
            }

            private void WriteProperty(StreamWriter sw, string Name)
            {
                int counter = 0;
                CStorage.CInitialProperty prop = Storage.Props.Static.PropN[Name.ToUpper()];
                sw.WriteLine(Name.ToUpper());
                bool prevEd = Storage.Edited;
                Storage.Edited = true;

                for (int k = 0; k < Storage.GridInfo.NK; k++)
                    for (int j = Sector.jMin; j <= Sector.jMax; j++)
                        for (int i = Sector.iMin; i <= Sector.iMax; i++)
                        {
                            sw.Write(prop.Value(i, j, k) + "  ");
                            counter++;
                            if (counter > 5) { sw.WriteLine(); counter = 0; }
                        }

                sw.WriteLine(" /");
                sw.WriteLine();

                Storage.Edited = prevEd;
            }
        }
    }
}
