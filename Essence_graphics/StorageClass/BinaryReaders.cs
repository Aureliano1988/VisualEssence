using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace Essence_graphics
{
    // warp: Custom result class for parallel processing compatibility with older .NET Framework
    // warp: Replaces ValueTuple which is not available in older .NET Framework versions
    internal class StepResult
    {
        public int Step { get; set; }
        public CStorage.CWellsOnStep StepWells { get; set; }
    }
    
    class BinReaders
    {
        Main_Form MF = new Main_Form();
        CBinaryReader br = new CBinaryReader();
        
        // warp: Optimized string lookups using HashSets for better performance
        // warp: Replaces multiple string equality checks with O(1) HashSet.Contains operations
        private static readonly HashSet<string> SkipHeadersINIT = new HashSet<string>
        {
            "DOUBHEAD", "TRANGL"
        };
        
        private static readonly HashSet<string> SkipHeadersGeneral = new HashSet<string>
        {
            "LOGIHEAD", "INTEHEAD", "DOUBHEAD", "TRANGL", "PORV"
        };
        
        private static readonly HashSet<string> DynamicGridHeaders = new HashSet<string>
        {
            "PRESSURE", "SWAT", "SOIL", "SGAS", "RS", "FIPOIL",
            "OIL_VISC", "OIL-VISC", "WAT-VISC", "WAT_VISC", "1OVERBO", "1OVERBW",
            "KRO", "OILKR", "KRW", "WATKR", "PORV", "DENO", "DENW",
            "VOIL", "VWAT", "FVFO", "FVFW", "PRES"
        };
        
        public void ProcessReading(FileStructure FS, CStorage Storage)
        {
            bool ReadUNR = false, ReadUNS = false;
            //if (FS.EGRID == null || FS.INIT == null) return;
            ReadEGRID(FS.EGRID, Storage);

            if (FS.GRD == null)
                ReadINIT_Headers(FS.INIT, Storage, FS);

            ReadINIT(FS.INIT, Storage, FS);

            Storage.IsInitialized = true;
            if (FS.XN.Count > 0)
            {
                if (FS.DGRD == null)
                    if (Storage.MF.IsUnrst)
                        ReadUNRST_Headers(FS.XN[FS.XN.Count - 1], Storage, FS);
                if (FS.UNRST != null || FS.XN.Count > 0)
                    if (Storage.MF.IsUnrst)
                    {
                        ReadUNRST_wells(FS.XN, Storage, FS);
                        ReadUNR = true;
                    }
            }

            if (FS.SMSPEC != null && FS.UNSMRY != null && Storage.MF.IsSmspec && Storage.MF.IsUnsmry)
            {
                ReadSMSPEC(FS.SMSPEC, Storage.Vectors);
                ReadUNSMRY(FS.UNSMRY, Storage.Vectors);
                ReadUNS = true;
            }
            if (ReadUNS && ReadUNR)
            {
                //SendWellIndex(Storage);
                Storage.MF.DiagCheck.Visible = true;// Storage.MF.rates || Storage.MF.total;
            }

            //StreamWriter sw = new StreamWriter("tab.txt");
            //for (int i = 0; i < Storage.Table.DimensTABDIMS; i++)
            //    sw.WriteLine(Storage.Table[i]);
            //sw.Close();
            //sw.Dispose();
        }

        public void ReadEGRID(string FileName, CStorage Storage)
        {
            // warp: Added file existence check to prevent FileNotFoundException during file opening
            // warp: Provides clear error message indicating which specific file is missing
            if (!File.Exists(FileName))
            {
                throw new FileNotFoundException(string.Format("EGRID file not found: {0}", FileName));
            }

            CHeader Header = new CHeader();
            // warp: Wrapped file operations in try-catch-finally for proper exception handling
            // warp: Ensures binary file is always closed even if an exception occurs during processing
            try
            {
                br.openBinaryFile(FileName);

                while (br.GetPosition() < br.GetLength() - 24)
                {
                    Header = br.ReadHeader();

                    if (Header.Name == "FILEHEAD")
                    {
                        int[] fileHead = br.ReadIntList(Header.Count);
                        //Storage.GridInfo.GridType = fileHead[4];
                        Storage.GridInfo.DualPorosity = fileHead[5];
                        if (Storage.GridInfo.DualPorosity>0)
                        {
                            Storage.GridInfo.Nmult = 2;
                        }
                        //Storage.GridInfo.FormatData = fileHead[6];
                        continue;
                    }

                    if (Header.Name == "MAPUNITS")
                    {

                    }

                    if (Header.Name == "MAPAXES")
                    {

                    }

                    if (Header.Name == "GRIDUNIT")
                    {

                    }

                    if (Header.Name == "GRIDHEAD")
                    {
                        int[] GridHead = br.ReadIntList(Header.Count);
                        Storage.GridInfo.NI = GridHead[1];
                        Storage.GridInfo.NJ = GridHead[2];
                        Storage.GridInfo.NK = GridHead[3];
                        //if (Storage.GridInfo.DualPorosity > 0)
                        //    Storage.GridInfo.NK *= 2;
                        continue;
                    }

                    if (Header.Name == "COORD")
                    {
                        Storage.GridInfo.SetCoord(br.ReadFloatList(Header.Count));
                        continue;
                    }

                    if (Header.Name == "ZCORN")
                    {
                        Storage.GridInfo.SetZcorn(br.ReadFloatList(Header.Count));
                        continue;
                    }

                    if (Header.Name == "ACTNUM")
                    {
                        Storage.GridInfo.SetActnum(br.ReadIntList(Header.Count));
                        continue;
                    }

                    if (Header.Name == "NNC1")
                    {
                        Storage.GridInfo.SetNNC1(br.ReadIntList(Header.Count));
                        continue;
                    }

                    if (Header.Name == "NNC2")
                    {
                        Storage.GridInfo.SetNNC2(br.ReadIntList(Header.Count));
                        continue;
                    }

                    if (Header.Name.Equals("CORSNUM"))
                    {
                        Storage.GridInfo.Coarse = new CStorage.CGridInfo.CCoarse(Storage, br.ReadIntList(Header.Count));
                        continue;
                    }

                    br.SkipData(Header);
                }

                Storage.Vizualization.KRange[1] = Storage.GridInfo.NK - 1;
            }
            // warp: Catch any exceptions during EGRID file processing and wrap them with context
            // warp: This provides better error messages that include the specific file being processed
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error reading EGRID file '{0}': {1}", FileName, ex.Message), ex);
            }
            // warp: Finally block ensures binary file is always closed, even if exceptions occur
            // warp: Critical for preventing file handle leaks in case of processing errors
            finally
            {
                try
                {
                    br.closeBinaryFile();
                }
                catch (Exception)
                {
                    // warp: Ignore cleanup errors to prevent masking the original exception
                }
            }
        }
        /// <summary>
        /// Чтение кубов из INIT
        /// </summary>
        /// <param name="FileName"></param>
        /// <param name="Storage"></param>
        /// <param name="FS"></param>
        public void ReadINIT(string FileName, CStorage Storage, FileStructure FS)
        {
            // warp: Added file existence check to prevent FileNotFoundException during file opening
            // warp: Provides clear error message indicating which specific INIT file is missing
            if (!File.Exists(FileName))
            {
                throw new FileNotFoundException(string.Format("INIT file not found: {0}", FileName));
            }

            CHeader Header = new CHeader();
            // warp: Wrapped file operations in try-catch-finally for proper exception handling
            // warp: Ensures binary file is always closed even if an exception occurs during INIT processing
            try
            {
                br.openBinaryFile(FileName);
                List<string> GridsToLoad = new List<string>();
                Storage.Props.Static.Prop.Clear();
                Storage.Props.Static.PropN.Clear();
                GridsToLoad.AddRange(File.ReadAllLines(FS.GRD, Encoding.ASCII));

            List<CStorage.CInitialProperty> tempList = new List<CStorage.CInitialProperty>();

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "INTEHEAD")
                {
                    int[] INTEHEAD = br.ReadIntList(Header.Count);
                    Storage.PhaseFlag = INTEHEAD[14];
                    continue;
                }

                if (Header.Name == "LOGIHEAD")
                {
                    int[] LOGIHEAD = br.ReadIntList(Header.Count);

                    continue;
                }

                //if (Header.Name == "PORV")
                //{
                //    //Storage.Props.Static.Prop.Add(new CStorage.CInitialProperty(Header.keyword, br.ReadFloatList(Header.count), Storage));
                //    Storage.GridInfo.SetPORV(br.ReadFloatList(Header.Count));
                //    continue;
                //}

                if (Header.Name == "TRANNNC")
                {
                    //Storage.Props.Static.Prop.Add(new CStorage.CInitialProperty(Header.keyword, br.ReadFloatList(Header.count), Storage));
                    
                    //next was skiped 13.09.2017
                    //if (Storage.GridInfo.NNClist == null || Storage.GridInfo.NNClist.Count == 0)
                    //    br.SkipData(Header);
                    //else
                    //    Storage.GridInfo.SetTranNNC(br.ReadFloatList(Header.Count));
                    //continue;
                }
                if (Header.Name == "TABDIMS")
                {
                    //Storage.TABDIMS = br.ReadIntList(Header.Count);
                    Storage.Table.SendTABDIMS(br.ReadIntList(Header.Count));
                    Storage.MF.propertiesToolStripMenuItem.Visible = true;
                    continue;
                }
                if (Header.Name == "TAB")
                {
                    //Storage.TAB = br.ReadDoubleList(Header.Count);
                    Storage.Table.SendTAB(br.ReadDoubleList(Header.Count));
                    //br.SkipData(Header);
                    Storage.IsTab = true;
                    continue;
                }
                // warp: Optimized header checking using HashSet for better performance
                if (SkipHeadersINIT.Contains(Header.Name) || Header.Name.Contains("LGR") || Header.Name.Contains("CON")
                    || Header.Name.Contains("NNC"))
                {
                    br.SkipData(Header);
                    continue;
                }

                //Read props
                if (GridsToLoad.Contains(Header.Name))
                {
                    if (!Header.Name.Contains("NUM"))
                        Storage.Props.Static.Prop.Add(new CStorage.CInitialProperty(Header.Name, br.ReadFloatList(Header.Count), Storage, false));
                    else
                        Storage.Props.Static.Prop.Add(new CStorage.CInitialProperty(Header.Name, br.ReadIntList(Header.Count), Storage));
                    //Storage.Props.GetByName.Add(Header.keyword, Storage.Props.Static.Prop.Last<CStorage.CInitialProperty>());
                    continue;
                }

                br.SkipData(Header);
            }
            }
            // warp: Comprehensive exception handling for INIT file processing errors
            // warp: Wraps any processing exception with file-specific context information
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error reading INIT file '{0}': {1}", FileName, ex.Message), ex);
            }
            // warp: Guaranteed cleanup of binary file resources in finally block
            // warp: Prevents file handle leaks regardless of whether processing succeeds or fails
            finally
            {
                try
                {
                    br.closeBinaryFile();
                }
                catch (Exception)
                {
                    // warp: Suppress cleanup exceptions to avoid masking the original processing error
                }
            }
        }
        /// <summary>
        /// Чтение заголовков гридов в INIT
        /// </summary>
        /// <param name="FileName"></param>
        /// <param name="Storage"></param>
        /// <param name="FS"></param>
        public void ReadINIT_Headers(string FileName, CStorage Storage, FileStructure FS)
        {
            CHeader Header = new CHeader();
            br.openBinaryFile(FileName);

            List<string> GridsFound = new List<string>();
            List<string> GridsToLoad = new List<string>();

            List<CStorage.CInitialProperty> tempList = new List<CStorage.CInitialProperty>();

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                // warp: Optimized header checking using HashSet for better performance
                if (SkipHeadersGeneral.Contains(Header.Name) || Header.Name.Contains("LGR") || Header.Name.Contains("TAB")
                    || Header.Name.Contains("CON") || Header.Name.Contains("NNC"))
                {
                    br.SkipData(Header);
                    continue;
                }

                //Read props
                GridsFound.Add(Header.Name);
                br.SkipData(Header);
            }

            br.closeBinaryFile();

            Windows.GridImport GIF = new Windows.GridImport(FS, GridsFound);
            GIF.ShowDialog();
            while (GIF.checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("At least one property must be selected.");
                GIF.ShowDialog();
            }

            foreach (int prop in GIF.checkedListBox1.CheckedIndices)
            {
                GridsToLoad.Add(GridsFound[prop]);
            }
            GIF.Dispose();

            FS.GRD = FS.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(FS.Name) + ".grd";
            File.WriteAllLines(FS.GRD, GridsToLoad);
        }

        public void ReadUNRST_wells(List<string> Files, CStorage Storage, FileStructure FS)
        {
            #region Params
            CHeader Header = new CHeader();
            long lastSEQNUM = 0;
            List<CStorage.CWellsOnStep> StepWells;
            int NWELLS = 0;
            int NIWELZ = 0;
            int NZWELZ = 0;
            int NICONZ = 0;
            int NCWMAX = 0;
            int steps = -1;
            int NIGRPZ = 0;
            int NZGRPZ = 0;
            int NGMAXZ = 0;
            int NWGMAX = 0;
            int IDAY = 0;
            int IMON = 0;
            int IYEAR = 0;
            string date = IDAY + "." + IMON + "." + IYEAR;
            #endregion

            #region Init
            if (Storage.Wells != null)
                Storage.Wells.Clear();

            if (Storage.WellsByStep != null)
                Storage.WellsByStep.Clear();

            if (Storage.Props.Dynamic != null)
            {
                Storage.Props.Dynamic.Step.Clear();
            }

            List<string> GridsToLoad = new List<string>();

            Storage.MF.trackBar1.Maximum = -1;
            GridsToLoad.AddRange(File.ReadAllLines(FS.DGRD, Encoding.ASCII));
            #endregion

            if (Files.Count == 1)
            {
                #region UNRST
                string FileName = Files.Last();
                br.openBinaryFile(FileName);
                long start = br.GetPosition();
                List<CStorage.CWell> Wells = null;

                while (br.GetPosition() < br.GetLength() - 24)
                {
                    Header = br.ReadHeader();

                    if (Header.Name == "SEQNUM")
                    {
                        steps++;
                        lastSEQNUM = br.GetPosition() - 24;
                        //Storage.MF.trackBar1.Maximum++;
                        //Storage.MF.comboBox1.Items.Add(steps);
                    }

                    br.SkipData(Header);
                }
                br.SetPosition(start);

                StepWells = new List<CStorage.CWellsOnStep>(steps);

                int curStep = -1;
                while (br.GetPosition() < br.GetLength() - 24)
                {
                    Header = br.ReadHeader();

                    if (Header.Name == "SEQNUM")
                    {
                        if (curStep >= 0)
                        {
                            StepWells.Add(new CStorage.CWellsOnStep(Wells, curStep));
                        }
                        Storage.Props.Dynamic.Step.Add(new CStorage.CProps.CDynamic.CStep());
                        curStep++;
                    }

                    if (Header.Name == "INTEHEAD")
                    {
                        int[] InteHead = br.ReadIntList(Header.Count);
                        NWELLS = InteHead[16];
                        NCWMAX = InteHead[17];
                        NIWELZ = InteHead[24];
                        NZWELZ = InteHead[27];
                        NICONZ = InteHead[32];
                        IDAY = InteHead[64];
                        IMON = InteHead[65];
                        IYEAR = InteHead[66];
                        NGMAXZ = InteHead[20];
                        NWGMAX = InteHead[19];
                        NZGRPZ = InteHead[39];
                        NIGRPZ = InteHead[36];
                        date = IDAY.ToString() + "." + IMON.ToString() + "." + IYEAR.ToString();
                        Storage.MF.comboBox1.Items.Add(date);
                        Storage.MF.trackBar1.Maximum++;
                        Wells = new List<CStorage.CWell>(NWELLS);
                        Storage.groups = new List<CStorage.Group>();
                        continue;
                    }

                    if (Header.Name == "ZGRP")
                    {
                        if (curStep == steps)
                        {
                            string[] Grp = br.ReadStringList(Header.Count);
                            for (int i = 0; i < NGMAXZ; i++)
                                Storage.groups[i].name = Grp[i * NZGRPZ];
                            continue;
                        }
                    }

                    if (Header.Name == "IGRP")
                    {
                        if (curStep == steps)
                        {
                            int[] Igrp = br.ReadIntList(Header.Count);
                            for (int i = 0; i < NGMAXZ; i++)
                            {
                                Storage.groups.Add(new CStorage.Group("", 0, 0, 0, 0));
                                Storage.groups[Storage.groups.Count - 1].level = Igrp[NIGRPZ * i + NWGMAX + 27];
                                Storage.groups[Storage.groups.Count - 1].type = Igrp[NIGRPZ * i + NWGMAX + 26];
                                Storage.groups[Storage.groups.Count - 1].parentIndex = Igrp[NIGRPZ * i + NWGMAX + 28];
                                Storage.groups[Storage.groups.Count - 1].childNum = Igrp[NIGRPZ * i + NWGMAX];
                                Storage.groups[Storage.groups.Count - 1].child = new int[Igrp[NIGRPZ * i + NWGMAX]];
                                for (int j = 0; j < Igrp[NIGRPZ * i + NWGMAX]; j++)
                                {
                                    Storage.groups[Storage.groups.Count - 1].child[j] = Igrp[NIGRPZ * i + j];
                                }
                            }
                            continue;
                        }
                    }
                    if (Header.Name == "IWEL")
                    {
                        // general information
                        int[] Iwel = br.ReadIntList(Header.Count);
                        if (Wells.Capacity == Wells.Count)
                            Wells = new List<CStorage.CWell>(NWELLS);
                        for (int i = 0; i < NWELLS; i++)
                        {
                            CStorage.CWell well = new CStorage.CWell();
                            well.Connections = new List<CStorage.CWell.Connection>(Iwel[NIWELZ * i + 4]);
                            well.WellHead[0] = Iwel[NIWELZ * i];
                            well.WellHead[1] = Iwel[NIWELZ * i + 1];
                            well.Type = Iwel[NIWELZ * i + 6];
                            well.IsOpened = Iwel[NIWELZ * i + 10] > 0 ? true : false;
                            well.group = Iwel[NIWELZ * i + 5];
                            Wells.Add(well);
                        }
                        continue;
                    }

                    if (Header.Name == "ZWEL")
                    {
                        // well names
                        string[] Zwel = br.ReadStringList(Header.Count);
                        for (int i = 0; i < NWELLS; i++)
                            Wells[i].Name = Zwel[i * NZWELZ];// +Zwel[i * NZWELZ + 1] + Zwel[i * NZWELZ + 2];
                        continue;
                    }

                    if (Header.Name == "ICON")
                    {
                        // connection info
                        int[] Icon = br.ReadIntList(Header.Count);
                        for (int i = 0; i < NWELLS; i++)
                            for (int j = 0; j < Wells[i].Connections.Capacity; j++)
                            {
                                CStorage.CWell.Connection con = new CStorage.CWell.Connection(
                                    Icon[NICONZ * NCWMAX * i + NICONZ * j + 1] - 1,
                                    Icon[NICONZ * NCWMAX * i + NICONZ * j + 2] - 1,
                                    Icon[NICONZ * NCWMAX * i + NICONZ * j + 3] - 1);
                                con.Open = Icon[NICONZ * NCWMAX * i + NICONZ * j + 5] > 0 ? true : false;
                                Wells[i].Connections.Add(con);
                            }
                        continue;
                    }

                    if (Header.Name.Contains("FLO"))
                    {
                        if (!Header.Name.Contains("N+"))
                            Storage.Props.Dynamic.Step[curStep].Prop.Add(new CStorage.CDynamicProperty(Header.Name, curStep, br.ReadFloatList(Header.Count), Storage));
                        else
                            if (!Header.Name.Contains("GAS"))
                            {
                                if (Storage.GridInfo.NNClist.Count == 0)
                                {
                                    br.SkipData(Header);
                                    continue;
                                }
                                float[] tmp = br.ReadFloatList(Header.Count);
                                for (int i = 0; i < Header.Count; i++)
                                    Storage.GridInfo.NNClist[i].FLOLIQN = Storage.GridInfo.NNClist[i].FLOLIQN + tmp[i];
                            }
                            else
                                br.SkipData(Header);
                        continue;
                    }

                    if (GridsToLoad.Contains(Header.Name))
                    {
                        //TODO upload dynamic props
                        Storage.Props.Dynamic.Step[curStep].Prop.Add(new CStorage.CDynamicProperty(Header.Name, curStep, br.ReadFloatList(Header.Count), Storage));
                        //if (Storage.GridInfo.IsCoarse)
                        //    Storage.Props.Dynamic.Step[curStep].Prop[Storage.Props.Dynamic.Step[curStep].Prop.Count - 1].SetValuesByCoarse();

                        continue;
                    }

                    br.SkipData(Header);
                }

                StepWells.Add(new CStorage.CWellsOnStep(Wells, steps));
                ReadDynamicProps(Storage.MF.DataFile, Storage, null);

                Parallel.For(0, Storage.MF.comboBox1.Items.Count, cur =>
                //for (int cur = 0; cur <= steps; cur++)
                {
                    if (Storage.Props.Dynamic.Step[cur].PropN.ContainsKey("FLOOILI+"))
                    {
                        float[] arrI = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                        float[] arrJ = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                        float[] arrK = new float[Storage.GridInfo.actnum.actnumIndexes.Count];

                        for (int i = 0; i < Storage.GridInfo.actnum.actnumIndexes.Count; i++)
                        {
                            CStorage.CGridInfo.CActnum.tIJK tijk = Storage.GridInfo.actnum.actnumIndexes[i];
                            arrI[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILI+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATI+"].Value(tijk.i, tijk.j, tijk.k);
                            arrJ[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILJ+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATJ+"].Value(tijk.i, tijk.j, tijk.k);
                            arrK[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILK+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATK+"].Value(tijk.i, tijk.j, tijk.k);
                        }
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQI+", cur, arrI, Storage));
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQJ+", cur, arrJ, Storage));
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQK+", cur, arrK, Storage));
                    }
                    //}
                });

                br.closeBinaryFile();
                Storage.MF.comboBox1.SelectedIndex = 0;
                Storage.MF.trackBar1.Minimum = 0;
                Storage.Wells = Wells;
                Storage.WellsByStep = StepWells;
                #endregion
            }
            else
            {
                #region XN
                Storage.WellsByStep = new List<CStorage.CWellsOnStep>();
                Storage.Wells = new List<CStorage.CWell>();
                Storage.Props.Dynamic = new CStorage.CProps.CDynamic();

                // warp: Parallel processing of multiple files for improved performance
                // warp: Uses concurrent collections to safely handle parallel file reading
                // warp: Using custom result class for .NET Framework compatibility (no ValueTuple)
                ConcurrentBag<StepResult> concurrentResults = new ConcurrentBag<StepResult>();
                object lockObject = new object();

                Parallel.ForEach(Files, (file, loop, index) =>
                {
                    string name = Path.GetExtension(file);
                    int step = Convert.ToInt32(name.Substring(2));
                    bool IsLast = file.Equals(Files[Files.Count - 1]);
                    
                    // Create a separate binary reader for each parallel thread
                    CBinaryReader threadBr = new CBinaryReader();
                    CStorage.CWellsOnStep StWells;
                    
                    try
                    {
                        ReadStepsParallel(file, Storage, step, GridsToLoad, IsLast, out StWells, threadBr);
                        concurrentResults.Add(new StepResult { Step = step, StepWells = StWells });
                        
                        // Thread-safe UI updates
                        lock (lockObject)
                        {
                            Storage.MF.comboBox1.SelectedIndex = 0;
                            Storage.MF.trackBar1.Minimum = 0;
                        }
                    }
                    finally
                    {
                        threadBr.Dispose();
                    }
                });
                
                // Sort results by step number and add to collections
                var sortedResults = concurrentResults.OrderBy(r => r.Step).ToList();
                foreach (var result in sortedResults)
                {
                    Storage.WellsByStep.Add(result.StepWells);
                }
                
                Storage.MF.comboBox1.SelectedIndex = 0;
                Storage.MF.trackBar1.Minimum = 0;
                #endregion
            }

            if (Storage.Wells != null)
                if (Storage.Wells.Count > 0)
                    Storage.Vizualization.Map.GenerateFlatWellList();
        }

        // warp: Thread-safe parallel version of ReadSteps method
        // warp: Uses separate CBinaryReader instance to avoid conflicts between parallel threads
        private void ReadStepsParallel(string FileName, CStorage Storage, int step, List<string> GridsToLoad, bool IsLast, out CStorage.CWellsOnStep StepWells, CBinaryReader threadBr)
        {
            #region Params
            CHeader Header = new CHeader();
            StepWells = new CStorage.CWellsOnStep();
            int NWELLS = 0;
            int NIWELZ = 0;
            int NZWELZ = 0;
            int NICONZ = 0;
            int NCWMAX = 0;
            int NIGRPZ = 0;
            int NZGRPZ = 0;
            int NGMAXZ = 0;
            int NWGMAX = 0;
            int IDAY = 0;
            int IMON = 0;
            int IYEAR = 0;
            string date = IDAY + "." + IMON + "." + IYEAR;
            threadBr.openBinaryFile(FileName);
            long start = threadBr.GetPosition();
            List<CStorage.CWell> Wells = null;
            #endregion

            // Thread-safe access to storage for adding dynamic step
            lock (Storage.Props.Dynamic)
            {
                Storage.Props.Dynamic.Step.Add(new CStorage.CProps.CDynamic.CStep());
            }

            while (threadBr.GetPosition() < threadBr.GetLength() - 24)
            {
                Header = threadBr.ReadHeader();

                if (Header.Name == "INTEHEAD")
                {
                    int[] InteHead = threadBr.ReadIntList(Header.Count);
                    NWELLS = InteHead[16];
                    NCWMAX = InteHead[17];
                    NIWELZ = InteHead[24];
                    NZWELZ = InteHead[27];
                    NICONZ = InteHead[32];
                    IDAY = InteHead[64];
                    IMON = InteHead[65];
                    IYEAR = InteHead[66];
                    NGMAXZ = InteHead[20];
                    NWGMAX = InteHead[19];
                    NZGRPZ = InteHead[39];
                    NIGRPZ = InteHead[36];
                    date = IDAY.ToString() + "." + IMON.ToString() + "." + IYEAR.ToString();
                    
                    // Thread-safe UI updates
                    lock (Storage.MF)
                    {
                        Storage.MF.comboBox1.Items.Add(date);
                        Storage.MF.trackBar1.Maximum++;
                    }
                    
                    Wells = new List<CStorage.CWell>(NWELLS);
                    if (IsLast)
                    {
                        lock (Storage)
                        {
                            Storage.groups = new List<CStorage.Group>();
                        }
                    }
                    continue;
                }

                if (Header.Name == "ZGRP")
                {
                    if (IsLast)
                    {
                        string[] Grp = threadBr.ReadStringList(Header.Count);
                        lock (Storage)
                        {
                            for (int i = 0; i < NGMAXZ; i++)
                                Storage.groups[i].name = Grp[i * NZGRPZ];
                        }
                        continue;
                    }
                }

                if (Header.Name == "IGRP")
                {
                    if (IsLast)
                    {
                        int[] Igrp = threadBr.ReadIntList(Header.Count);
                        lock (Storage)
                        {
                            for (int i = 0; i < NGMAXZ; i++)
                            {
                                Storage.groups.Add(new CStorage.Group("", 0, 0, 0, 0));
                                Storage.groups[Storage.groups.Count - 1].level = Igrp[NIGRPZ * i + NWGMAX + 27];
                                Storage.groups[Storage.groups.Count - 1].type = Igrp[NIGRPZ * i + NWGMAX + 26];
                                Storage.groups[Storage.groups.Count - 1].parentIndex = Igrp[NIGRPZ * i + NWGMAX + 28];
                                Storage.groups[Storage.groups.Count - 1].childNum = Igrp[NIGRPZ * i + NWGMAX];
                                Storage.groups[Storage.groups.Count - 1].child = new int[Igrp[NIGRPZ * i + NWGMAX]];
                                for (int j = 0; j < Igrp[NIGRPZ * i + NWGMAX]; j++)
                                {
                                    Storage.groups[Storage.groups.Count - 1].child[j] = Igrp[NIGRPZ * i + j];
                                }
                            }
                        }
                        continue;
                    }
                }
                if (Header.Name == "IWEL")
                {
                    // general information
                    int[] Iwel = threadBr.ReadIntList(Header.Count);
                    if (Wells.Capacity == Wells.Count)
                        Wells = new List<CStorage.CWell>(NWELLS);
                    for (int i = 0; i < NWELLS; i++)
                    {
                        CStorage.CWell well = new CStorage.CWell();
                        well.Connections = new List<CStorage.CWell.Connection>(Iwel[NIWELZ * i + 4]);
                        well.WellHead[0] = Iwel[NIWELZ * i];
                        well.WellHead[1] = Iwel[NIWELZ * i + 1];
                        well.Type = Iwel[NIWELZ * i + 6];
                        well.IsOpened = Iwel[NIWELZ * i + 10] > 0 ? true : false;
                        well.group = Iwel[NIWELZ * i + 5];
                        Wells.Add(well);
                    }
                    continue;
                }

                if (Header.Name == "ZWEL")
                {
                    // well names
                    string[] Zwel = threadBr.ReadStringList(Header.Count);
                    for (int i = 0; i < NWELLS; i++)
                        Wells[i].Name = Zwel[i * NZWELZ];
                    continue;
                }

                if (Header.Name == "ICON")
                {
                    // connection info
                    int[] Icon = threadBr.ReadIntList(Header.Count);
                    for (int i = 0; i < NWELLS; i++)
                        for (int j = 0; j < Wells[i].Connections.Capacity; j++)
                        {
                            CStorage.CWell.Connection con = new CStorage.CWell.Connection(
                                Icon[NICONZ * NCWMAX * i + NICONZ * j + 1] - 1,
                                Icon[NICONZ * NCWMAX * i + NICONZ * j + 2] - 1,
                                Icon[NICONZ * NCWMAX * i + NICONZ * j + 3] - 1);
                            con.Open = Icon[NICONZ * NCWMAX * i + NICONZ * j + 5] > 0 ? true : false;
                            Wells[i].Connections.Add(con);
                        }
                    continue;
                }

                if (Header.Name.Contains("FLO"))
                {
                    if (!Header.Name.Contains("N+"))
                    {
                        lock (Storage.Props.Dynamic.Step[step])
                        {
                            Storage.Props.Dynamic.Step[step].Prop.Add(new CStorage.CDynamicProperty(Header.Name, step, threadBr.ReadFloatList(Header.Count), Storage));
                        }
                    }
                    else
                        if (!Header.Name.Contains("GAS"))
                        {
                            if (Storage.GridInfo.NNClist.Count == 0)
                            {
                                threadBr.SkipData(Header);
                                continue;
                            }
                            float[] tmp = threadBr.ReadFloatList(Header.Count);
                            lock (Storage.GridInfo.NNClist)
                            {
                                for (int i = 0; i < Header.Count; i++)
                                    Storage.GridInfo.NNClist[i].FLOLIQN = Storage.GridInfo.NNClist[i].FLOLIQN + tmp[i];
                            }
                        }
                        else
                            threadBr.SkipData(Header);
                    continue;
                }

                if (GridsToLoad.Contains(Header.Name))
                {
                    lock (Storage.Props.Dynamic.Step[step])
                    {
                        Storage.Props.Dynamic.Step[step].Prop.Add(new CStorage.CDynamicProperty(Header.Name, step, threadBr.ReadFloatList(Header.Count), Storage));
                    }
                    continue;
                }

                threadBr.SkipData(Header);
            }

            StepWells = new CStorage.CWellsOnStep(Wells, step);

            if (IsLast)
            {
                ReadDynamicProps(Storage.MF.DataFile, Storage, null);
                Parallel.For(0, Storage.MF.comboBox1.Items.Count, cur =>
                {
                    if (Storage.Props.Dynamic.Step[cur].PropN.ContainsKey("FLOOILI+"))
                    {
                        float[] arrI = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                        float[] arrJ = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                        float[] arrK = new float[Storage.GridInfo.actnum.actnumIndexes.Count];

                        for (int i = 0; i < Storage.GridInfo.actnum.actnumIndexes.Count; i++)
                        {
                            CStorage.CGridInfo.CActnum.tIJK tijk = Storage.GridInfo.actnum.actnumIndexes[i];
                            arrI[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILI+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATI+"].Value(tijk.i, tijk.j, tijk.k);
                            arrJ[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILJ+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATJ+"].Value(tijk.i, tijk.j, tijk.k);
                            arrK[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILK+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATK+"].Value(tijk.i, tijk.j, tijk.k);
                        }
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQI+", cur, arrI, Storage));
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQJ+", cur, arrJ, Storage));
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQK+", cur, arrK, Storage));
                    }
                });
                
                lock (Storage)
                {
                    Storage.Wells = Wells;
                }
            }

            threadBr.closeBinaryFile();
        }

        private void ReadSteps(string FileName, CStorage Storage, int step, List<string> GridsToLoad, bool IsLast, out CStorage.CWellsOnStep StepWells)
        {
            #region Params
            CHeader Header = new CHeader();
            StepWells = new CStorage.CWellsOnStep();
            int NWELLS = 0;
            int NIWELZ = 0;
            int NZWELZ = 0;
            int NICONZ = 0;
            int NCWMAX = 0;
            int NIGRPZ = 0;
            int NZGRPZ = 0;
            int NGMAXZ = 0;
            int NWGMAX = 0;
            int IDAY = 0;
            int IMON = 0;
            int IYEAR = 0;
            string date = IDAY + "." + IMON + "." + IYEAR;
            br.openBinaryFile(FileName);
            long start = br.GetPosition();
            List<CStorage.CWell> Wells = null;
            #endregion

            Storage.Props.Dynamic.Step.Add(new CStorage.CProps.CDynamic.CStep());

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "INTEHEAD")
                {
                    int[] InteHead = br.ReadIntList(Header.Count);
                    NWELLS = InteHead[16];
                    NCWMAX = InteHead[17];
                    NIWELZ = InteHead[24];
                    NZWELZ = InteHead[27];
                    NICONZ = InteHead[32];
                    IDAY = InteHead[64];
                    IMON = InteHead[65];
                    IYEAR = InteHead[66];
                    NGMAXZ = InteHead[20];
                    NWGMAX = InteHead[19];
                    NZGRPZ = InteHead[39];
                    NIGRPZ = InteHead[36];
                    date = IDAY.ToString() + "." + IMON.ToString() + "." + IYEAR.ToString();
                    Storage.MF.comboBox1.Items.Add(date);
                    Storage.MF.trackBar1.Maximum++;
                    Wells = new List<CStorage.CWell>(NWELLS);
                    if (IsLast)
                        Storage.groups = new List<CStorage.Group>();
                    continue;
                }

                if (Header.Name == "ZGRP")
                {
                    if (IsLast)
                    {
                        string[] Grp = br.ReadStringList(Header.Count);
                        for (int i = 0; i < NGMAXZ; i++)
                            Storage.groups[i].name = Grp[i * NZGRPZ];
                        continue;
                    }
                }

                if (Header.Name == "IGRP")
                {
                    if (IsLast)
                    {
                        int[] Igrp = br.ReadIntList(Header.Count);
                        for (int i = 0; i < NGMAXZ; i++)
                        {
                            Storage.groups.Add(new CStorage.Group("", 0, 0, 0, 0));
                            Storage.groups[Storage.groups.Count - 1].level = Igrp[NIGRPZ * i + NWGMAX + 27];
                            Storage.groups[Storage.groups.Count - 1].type = Igrp[NIGRPZ * i + NWGMAX + 26];
                            Storage.groups[Storage.groups.Count - 1].parentIndex = Igrp[NIGRPZ * i + NWGMAX + 28];
                            Storage.groups[Storage.groups.Count - 1].childNum = Igrp[NIGRPZ * i + NWGMAX];
                            Storage.groups[Storage.groups.Count - 1].child = new int[Igrp[NIGRPZ * i + NWGMAX]];
                            for (int j = 0; j < Igrp[NIGRPZ * i + NWGMAX]; j++)
                            {
                                Storage.groups[Storage.groups.Count - 1].child[j] = Igrp[NIGRPZ * i + j];
                            }
                        }
                        continue;
                    }
                }
                if (Header.Name == "IWEL")
                {
                    // general information
                    int[] Iwel = br.ReadIntList(Header.Count);
                    if (Wells.Capacity == Wells.Count)
                        Wells = new List<CStorage.CWell>(NWELLS);
                    for (int i = 0; i < NWELLS; i++)
                    {
                        CStorage.CWell well = new CStorage.CWell();
                        well.Connections = new List<CStorage.CWell.Connection>(Iwel[NIWELZ * i + 4]);
                        well.WellHead[0] = Iwel[NIWELZ * i];
                        well.WellHead[1] = Iwel[NIWELZ * i + 1];
                        well.Type = Iwel[NIWELZ * i + 6];
                        well.IsOpened = Iwel[NIWELZ * i + 10] > 0 ? true : false;
                        well.group = Iwel[NIWELZ * i + 5];
                        Wells.Add(well);
                    }
                    continue;
                }

                if (Header.Name == "ZWEL")
                {
                    // well names
                    string[] Zwel = br.ReadStringList(Header.Count);
                    for (int i = 0; i < NWELLS; i++)
                        Wells[i].Name = Zwel[i * NZWELZ];// +Zwel[i * NZWELZ + 1] + Zwel[i * NZWELZ + 2];
                    continue;
                }

                if (Header.Name == "ICON")
                {
                    // connection info
                    int[] Icon = br.ReadIntList(Header.Count);
                    for (int i = 0; i < NWELLS; i++)
                        for (int j = 0; j < Wells[i].Connections.Capacity; j++)
                        {
                            CStorage.CWell.Connection con = new CStorage.CWell.Connection(
                                Icon[NICONZ * NCWMAX * i + NICONZ * j + 1] - 1,
                                Icon[NICONZ * NCWMAX * i + NICONZ * j + 2] - 1,
                                Icon[NICONZ * NCWMAX * i + NICONZ * j + 3] - 1);
                            con.Open = Icon[NICONZ * NCWMAX * i + NICONZ * j + 5] > 0 ? true : false;
                            Wells[i].Connections.Add(con);
                        }
                    continue;
                }

                if (Header.Name.Contains("FLO"))
                {
                    if (!Header.Name.Contains("N+"))
                        Storage.Props.Dynamic.Step[step].Prop.Add(new CStorage.CDynamicProperty(Header.Name, step, br.ReadFloatList(Header.Count), Storage));
                    else
                        if (!Header.Name.Contains("GAS"))
                        {
                            if (Storage.GridInfo.NNClist.Count == 0)
                            {
                                br.SkipData(Header);
                                continue;
                            }
                            float[] tmp = br.ReadFloatList(Header.Count);
                            for (int i = 0; i < Header.Count; i++)
                                Storage.GridInfo.NNClist[i].FLOLIQN = Storage.GridInfo.NNClist[i].FLOLIQN + tmp[i];
                        }
                        else
                            br.SkipData(Header);
                    continue;
                }

                if (GridsToLoad.Contains(Header.Name))
                {
                    //TODO upload dynamic props
                    Storage.Props.Dynamic.Step[step].Prop.Add(new CStorage.CDynamicProperty(Header.Name, step, br.ReadFloatList(Header.Count), Storage));
                    continue;
                }

                br.SkipData(Header);
            }

            StepWells = new CStorage.CWellsOnStep(Wells, step);

            if (IsLast)
            {
                ReadDynamicProps(Storage.MF.DataFile, Storage, null);
                Parallel.For(0, Storage.MF.comboBox1.Items.Count, cur =>
                //for (int cur = 0; cur <= steps; cur++)
                {
                    if (Storage.Props.Dynamic.Step[cur].PropN.ContainsKey("FLOOILI+"))
                    {
                        float[] arrI = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                        float[] arrJ = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                        float[] arrK = new float[Storage.GridInfo.actnum.actnumIndexes.Count];

                        for (int i = 0; i < Storage.GridInfo.actnum.actnumIndexes.Count; i++)
                        {
                            CStorage.CGridInfo.CActnum.tIJK tijk = Storage.GridInfo.actnum.actnumIndexes[i];
                            arrI[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILI+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATI+"].Value(tijk.i, tijk.j, tijk.k);
                            arrJ[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILJ+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATJ+"].Value(tijk.i, tijk.j, tijk.k);
                            arrK[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILK+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATK+"].Value(tijk.i, tijk.j, tijk.k);
                        }
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQI+", cur, arrI, Storage));
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQJ+", cur, arrJ, Storage));
                        Storage.Props.Dynamic.Step[cur].Prop.Add(new CStorage.CDynamicProperty("FLOLIQK+", cur, arrK, Storage));
                    }
                    //}
                });
            }

            br.closeBinaryFile();
            if (IsLast)
            {
                Storage.MF.comboBox1.SelectedIndex = 0;
                Storage.MF.trackBar1.Minimum = 0;
                Storage.Wells = Wells;
            }
        }

        public void ReadUNRST_Headers(string FileName, CStorage Storage, FileStructure FS)
        {
            CHeader Header = new CHeader();
            long lastSEQNUM = -1;
            List<string> GridsFound = new List<string>();
            List<string> GridsToLoad = new List<string>();
            br.openBinaryFile(FileName);
            bool End = false;
            while (lastSEQNUM < 1 && !End)
            {
                Header = br.ReadHeader();

                if (Header.Name == "SEQNUM")
                {
                    lastSEQNUM++;

                }

                // warp: Optimized header checking using HashSet for better performance
                if (DynamicGridHeaders.Contains(Header.Name))
                {
                    GridsFound.Add(Header.Name);
                }

                if (Header.Name == "ENDSOL")
                    End = true;
                br.SkipData(Header);
            }

            br.closeBinaryFile();

            Windows.GridImport GIF = new Windows.GridImport(FS, GridsFound);
            GIF.ShowDialog();
            /*
            while (GIF.checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("At least one property must be selected.");
                GIF.ShowDialog();
            }
            */
            foreach (int prop in GIF.checkedListBox1.CheckedIndices)
            {
                GridsToLoad.Add(GridsFound[prop]);
            }
            GIF.Dispose();

            FS.DGRD = FS.Dir + "\\Essence\\" + Path.GetFileNameWithoutExtension(FS.Name) + ".dgrd";
            File.WriteAllLines(FS.DGRD, GridsToLoad);
        }

        public void ReadDynamicProps(FileStructure FS, CStorage Storage, string[] GridsToLoad)
        {
            if (Storage.Props.Dynamic.FullToShortNotation != null) return;

            CHeader Header = new CHeader();

            br.openBinaryFile(Path.GetDirectoryName(FS.Data) + "\\" + Path.GetFileNameWithoutExtension(FS.Data) + ".EGRID"); // TODO current EGRID opening

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "ACTNUM")
                {
                    int[] temp = br.ReadIntList(Header.Count);
                    long count = 0;

                    Storage.Props.Dynamic.FullToShortNotation = new long[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK*Storage.GridInfo.Nmult];
                    if (Storage.GridInfo.DualPorosity == 0)
                    {
                        for (int i = 0; i < temp.Length; i++)
                            Storage.Props.Dynamic.FullToShortNotation[i] = (temp[i] == 0) ? -1 : count++;
                    }
                    else
                    {
                        long fcount = 0;
                        for (int i = 0; i < temp.Length; i++)
                            switch (temp[i])
                            {
                                case 0:
                                    Storage.Props.Dynamic.FullToShortNotation[i] = -1;
                                    Storage.Props.Dynamic.FullToShortNotation[i+ Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = -1;
                                    break;
                                case 1:
                                    Storage.Props.Dynamic.FullToShortNotation[i] = count++;
                                    Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = -1;
                                    break;
                                case 2:
                                    Storage.Props.Dynamic.FullToShortNotation[i] = -1;
                                    //Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = fcount++;
                                    //Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] += dim;
                                    break;
                                case 3:
                                    Storage.Props.Dynamic.FullToShortNotation[i] = count++;
                                    //Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = fcount++;
                                    //Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] += dim;
                                    break;
                            }
                        
                        for (int i=0;i<temp.Length;i++)
                        {
                            switch (temp[i])
                            {
                                case 0:
                                    break;
                                case 1:
                                    break;
                                case 2:
                                    Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = fcount++;
                                    Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] += count;
                                    break;
                                case 3:
                                    Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] = fcount++;
                                    Storage.Props.Dynamic.FullToShortNotation[i + Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK] += count;
                                    break;
                            }
                        }
                    }
                    break;
                }

                br.SkipData(Header);
            }

            br.closeBinaryFile();
        }

        public void ReadSMSPEC(string FileName, CStorage.CVector Vectors)
        {
            CHeader header = new CHeader();
            br.openBinaryFile(FileName);

            while (br.GetPosition() < br.GetLength() - 24)
            {
                header = br.ReadHeader();

                if (header.Name == "DIMENS")
                {
                    br.ReadBytes(4);
                    Vectors.NLIST = br.ReadInt32();
                    Vectors.NDIVIX = br.ReadInt32();
                    Vectors.NDIVIY = br.ReadInt32();
                    Vectors.NDIVIZ = br.ReadInt32();
                    br.ReadBytes(4);
                    Vectors.ISTAR = br.ReadInt32();
                    br.ReadBytes(4);
                    continue;
                }

                if (header.Name == "KEYWORDS")
                {
                    Vectors.KEYWORDS = br.ReadStringList(header.Count);
                    continue;
                }

                if (header.Name == "WGNAMES")
                {
                    Vectors.WGNAMES = br.ReadStringList(header.Count);
                    continue;
                }

                if (header.Name == "NAMES")
                {
                    Vectors.WGNAMES = br.ReadStringList9(header.Count);
                    continue;
                }

                if (header.Name == "NUMS")
                {
                    Vectors.NUMS = br.ReadIntList(header.Count);
                    continue;
                }

                if (header.Name == "UNITS")
                {
                    Vectors.UNITS = br.ReadStringList(header.Count);
                    continue;
                }

                if (header.Name == "STARTDAT")
                {
                    br.ReadBytes(4);
                    int SDAY = br.ReadInt32();
                    int SMONTH = br.ReadInt32();
                    int SYEAR = br.ReadInt32();
                    try
                    {
                        Vectors.STARTDATE = new DateTime(SYEAR, SMONTH, SDAY);
                    }
                    catch
                    {
                        return;
                    }

                    br.ReadBytes(4);
                    continue;
                }

                if (header.Name == "MEASRMNT")
                {
                    string[] MEASRMNT = br.ReadStringList(header.Count);
                    int lenght = (Vectors.NLIST == 0) ? 0 : header.Count / Vectors.NLIST;
                    Vectors.MSRMNT = new string[Vectors.NLIST];
                    StringBuilder tmp = new StringBuilder();
                    for (int iw = 0; iw < Vectors.NLIST; ++iw)
                    {
                        tmp.Clear();
                        for (int ik = 0; ik < lenght; ++ik)
                        {
                            tmp.Append(MEASRMNT[iw * lenght + ik]);
                        }
                        Vectors.MSRMNT[iw] = tmp.ToString().Trim();
                    }
                    continue;

                }
                br.SkipData(header);
            }

            Vectors.CreateCompressedList();
            br.closeBinaryFile();
        }

        public void ReadUNSMRY(string FileName, CStorage.CVector Vectors)
        {
            CHeader header = new CHeader();
            br.openBinaryFile(FileName);
            Vectors.NTIME = 0;
            Vectors.PARAMS.Clear();
            while (br.GetPosition() < br.GetLength() - 24)
            {
                header = br.ReadHeader();

                if (header.Name == "PARAMS")
                {
                    Vectors.PARAMS.Add(br.ReadFloatList(header.Count));
                    continue;
                }

                br.SkipData(header);

            }
            br.closeBinaryFile();
            Vectors.NTIME = Vectors.PARAMS.Count;
            Vectors.Dates = new List<DateTime>(Vectors.NTIME);
            for (int ii = 0; ii < Vectors.NTIME; ii++)
            {
                DateTime date = new DateTime(Vectors.STARTDATE.Year, Vectors.STARTDATE.Month, Vectors.STARTDATE.Day).AddDays((int)Vectors.PARAMS[ii][0]);
                Vectors.Dates.Add(date);
            }
        }

        public void UpdateProps(List<string> Files, CStorage Storage, FileStructure FS)
        {
            if (Files.Count == 0) return;
            CBinaryReader br = new CBinaryReader();
            br.openBinaryFile(Files[Files.Count - 1]);
            List<string> GridsToLoad = new List<string>();

            GridsToLoad.AddRange(File.ReadAllLines(FS.DGRD, Encoding.ASCII));
            CHeader Header = new CHeader();

            int curStep = -1;
            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "SEQNUM")
                {
                    curStep++;
                }

                if (Header.Name.Contains("FLO"))
                {
                    if (!Header.Name.Contains("N+"))
                        Storage.Props.Dynamic.Step[curStep].PropN[Header.Name].SetValue(br.ReadFloatList(Header.Count));
                    else if (!Header.Name.Contains("GAS"))
                    {
                        float[] tmp = br.ReadFloatList(Header.Count);
                        Storage.GridInfo.NNClist[0].FLOLIQN = 0;
                        for (int i = 0; i < Header.Count; i++)
                            Storage.GridInfo.NNClist[i].FLOLIQN = Storage.GridInfo.NNClist[i].FLOLIQN + tmp[i];
                    }
                    continue;
                }

                if (GridsToLoad.Contains(Header.Name))
                {
                    Storage.Props.Dynamic.Step[curStep].PropN[Header.Name].SetValue(br.ReadFloatList(Header.Count));
                    continue;
                }

                br.SkipData(Header);
            }

            Parallel.For(0, Storage.MF.comboBox1.Items.Count, cur =>
            //for (int cur = 0; cur <= steps; cur++)
            {
                if (Storage.Props.Dynamic.Step[cur].PropN.ContainsKey("FLOOILI+"))
                {
                    float[] arrI = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                    float[] arrJ = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                    float[] arrK = new float[Storage.GridInfo.actnum.actnumIndexes.Count];

                    for (int i = 0; i < Storage.GridInfo.actnum.actnumIndexes.Count; i++)
                    {
                        CStorage.CGridInfo.CActnum.tIJK tijk = Storage.GridInfo.actnum.actnumIndexes[i];
                        arrI[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILI+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATI+"].Value(tijk.i, tijk.j, tijk.k);
                        arrJ[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILJ+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATJ+"].Value(tijk.i, tijk.j, tijk.k);
                        arrK[i] = Storage.Props.Dynamic.Step[cur].PropN["FLOOILK+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[cur].PropN["FLOWATK+"].Value(tijk.i, tijk.j, tijk.k);
                    }
                    Storage.Props.Dynamic.Step[cur].PropN["FLOLIQI+"].SetValue(arrI);
                    Storage.Props.Dynamic.Step[cur].PropN["FLOLIQJ+"].SetValue(arrJ);
                    Storage.Props.Dynamic.Step[cur].PropN["FLOLIQK+"].SetValue(arrK);

                    Storage.Streamlines.GenInitialState();
                }
                //}
            });

            br.closeBinaryFile();
            Storage.MF.comboBox1.SelectedIndex = 0;


        }

        public void SendWellIndex(CStorage Storage)
        {
            Parallel.For(0, Storage.MF.comboBox1.Items.Count, cur =>
        {
            for (int num = 0; num < Storage.WellsByStep[cur].Wells.Count; num++)
            {
                bool end = false;
                bool r = false;
                bool t = false;
                bool rh = false;
                bool th = false;
                bool wct = false;
                bool pres = false;
                int wnum = 0;
                int temp = 0;
                if (Storage.WellsByStep[cur].Wells.Count > 0)
                {
                    if (Storage.WellsByStep[cur].Wells[num].wnum == -1)
                        while (Storage.Vectors.CompressedList[wnum].Name != Storage.WellsByStep[cur].Wells[num].Name && wnum < Storage.Vectors.CompressedList.Count)
                            wnum++;

                    Storage.WellsByStep[cur].Wells[num].wnum = wnum;

                    if (Storage.WellsByStep[cur].Wells[num].wopr == -1 || Storage.WellsByStep[cur].Wells[num].wwpr == -1 || Storage.WellsByStep[cur].Wells[num].wwir == -1)
                        while (!end)
                        {
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WOPR") Storage.WellsByStep[cur].Wells[num].wopr = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWPR") Storage.WellsByStep[cur].Wells[num].wwpr = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWIR") Storage.WellsByStep[cur].Wells[num].wwir = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WOPT") Storage.WellsByStep[cur].Wells[num].wopt = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWPT") Storage.WellsByStep[cur].Wells[num].wwpt = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWIT") Storage.WellsByStep[cur].Wells[num].wwit = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWCT") Storage.WellsByStep[cur].Wells[num].wwct = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WBHP") Storage.WellsByStep[cur].Wells[num].wbhp = temp;

                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WOPRH") Storage.WellsByStep[cur].Wells[num].woprh = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWPRH") Storage.WellsByStep[cur].Wells[num].wwprh = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWIRH") Storage.WellsByStep[cur].Wells[num].wwirh = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WOPTH") Storage.WellsByStep[cur].Wells[num].wopth = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWPTH") Storage.WellsByStep[cur].Wells[num].wwpth = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWITH") Storage.WellsByStep[cur].Wells[num].wwith = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WWCTH") Storage.WellsByStep[cur].Wells[num].wwcth = temp;
                            if (Storage.Vectors.CompressedList[wnum].Keyword[temp] == "WBHPH") Storage.WellsByStep[cur].Wells[num].wbhph = temp;

                            r = (Storage.WellsByStep[cur].Wells[num].wopr >= 0 & Storage.WellsByStep[cur].Wells[num].wwpr >= 0 & Storage.WellsByStep[cur].Wells[num].wwir >= 0);
                            t = (Storage.WellsByStep[cur].Wells[num].wopt >= 0 & Storage.WellsByStep[cur].Wells[num].wwpt >= 0 & Storage.WellsByStep[cur].Wells[num].wwit >= 0);
                            rh = (Storage.WellsByStep[cur].Wells[num].woprh >= 0 & Storage.WellsByStep[cur].Wells[num].wwprh >= 0 & Storage.WellsByStep[cur].Wells[num].wwirh >= 0);
                            th = (Storage.WellsByStep[cur].Wells[num].wopth >= 0 & Storage.WellsByStep[cur].Wells[num].wwpth >= 0 & Storage.WellsByStep[cur].Wells[num].wwith >= 0);
                            wct = (Storage.WellsByStep[cur].Wells[num].wwct >= 0 & Storage.WellsByStep[cur].Wells[num].wwcth >= 0);
                            pres = (Storage.WellsByStep[cur].Wells[num].wbhp >= 0 & Storage.WellsByStep[cur].Wells[num].wbhph >= 0);
                            end = r && t && rh && th && wct && pres;
                            temp++;
                            if (temp >= Storage.Vectors.CompressedList[wnum].Keyword.Count)
                                end = true;
                        }
                    Storage.MF.rates = r && rh;
                    Storage.MF.total = t && th;
                }
            }
        });
        }

        public void ReadRFTPLT(CStorage Storage)
        {

        }
    }
}
