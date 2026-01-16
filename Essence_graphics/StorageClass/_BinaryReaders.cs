using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace Essence_graphics
{
    class BinReaders
    {
        CBinaryReader br = new CBinaryReader();

        public void ProcessReading(FileStructure FS, CStorage Storage)
        {
            //if (FS.EGRID == null || FS.INIT == null) return;
            ReadEGRID(FS.EGRID, Storage);

            if (FS.GRD == null)
                ReadINIT_Headers(FS.INIT, Storage, FS);

            ReadINIT(FS.INIT, Storage, FS);

            if (FS.XN.Count > 0)
                ReadUNRST_wells(FS.XN, Storage);

            Storage.IsInitialized = true;
        }

        public void ReadEGRID(string FileName, CStorage Storage)
        {
            CHeader Header = new CHeader();
            br.openBinaryFile(FileName);

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "FILEHEAD")
                {
                    int[] fileHead = br.ReadIntList(Header.Count);
                    //Storage.GridInfo.GridType = fileHead[4];
                    Storage.GridInfo.DualPorosity = fileHead[5];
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

                br.SkipData(Header);
            }

            br.closeBinaryFile();

            Storage.Vizualization.KRange[1] = Storage.GridInfo.NK - 1;
        }

        public void ReadINIT(string FileName, CStorage Storage, FileStructure FS)
        {
            CHeader Header = new CHeader();
            br.openBinaryFile(FileName);

            List<string> GridsToLoad = new List<string>();

            GridsToLoad.AddRange(File.ReadAllLines(FS.GRD, Encoding.ASCII));

            List<CStorage.CInitialProperty> tempList = new List<CStorage.CInitialProperty>();

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "INTEHEAD")
                {
                    int[] INTEHEAD = br.ReadIntList(Header.Count);

                    continue;
                }

                if (Header.Name == "LOGIHEAD")
                {
                    int[] LOGIHEAD = br.ReadIntList(Header.Count);

                    continue;
                }

                if (Header.Name == "DOUBHEAD" || Header.Name.Contains("LGR") || Header.Name.Contains("TAB")
                    || Header.Name.Contains("CON") || Header.Name.Contains("NUM") || Header.Name.Contains("NNC") || Header.Name == "TRANGL"
                    || Header.Name == "PORV")
                {
                    br.SkipData(Header);
                    continue;
                }

                //Read props
                if (GridsToLoad.Contains(Header.Name))
                {
                    Storage.Props.Static.Prop.Add(new CStorage.CInitialProperty(Header.Name, br.ReadFloatList(Header.Count), Storage));
                    //Storage.Props.GetByName.Add(Header.keyword, Storage.Props.Static.Prop.Last<CStorage.CInitialProperty>());
                }
                else
                    br.SkipData(Header);
            }

            br.closeBinaryFile();
        }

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

                if (Header.Name == "LOGIHEAD" || Header.Name == "INTEHEAD" || Header.Name == "DOUBHEAD" || Header.Name.Contains("LGR") || Header.Name.Contains("TAB")
                    || Header.Name.Contains("CON") || Header.Name.Contains("NUM") || Header.Name.Contains("NNC") || Header.Name == "TRANGL"
                    || Header.Name == "PORV")
                {
                    br.SkipData(Header);
                    continue;
                }

                //Read props
                GridsFound.Add(Header.Name);
                br.SkipData(Header);
            }

            br.closeBinaryFile();

            Windows.GridImport GIF = new Windows.GridImport(GridsFound);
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

        public void ReadUNRST_wells(List<string> Files, CStorage Storage)
        {
            CHeader Header = new CHeader();
            long lastSEQNUM = 0;

            int NWELLS = 0;
            int NIWELZ = 0;
            int NZWELZ = 0;
            int NICONZ = 0;
            int NCWMAX = 0;

            string FileName = Files.Last();

            br.openBinaryFile(FileName);

            List<CStorage.CWell> Wells = null;

            if (Files.Count == 1)
            {
                while (br.GetPosition() < br.GetLength() - 24)
                {
                    Header = br.ReadHeader();

                    if (Header.Name == "SEQNUM")
                        lastSEQNUM = br.GetPosition() - 24;

                    br.SkipData(Header);
                }

                br.SetPosition(lastSEQNUM);
            }

            Storage.Props.Dynamic.Step.Add(new CStorage.CProps.CDynamic.CStep());

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "SEQNUM")
                {

                }

                if (Header.Name == "INTEHEAD")
                {
                    int[] InteHead = br.ReadIntList(Header.Count);
                    NWELLS = InteHead[16];
                    NCWMAX = InteHead[17];
                    NIWELZ = InteHead[24];
                    NZWELZ = InteHead[27];
                    NICONZ = InteHead[32];

                    Wells = new List<CStorage.CWell>(NWELLS);

                    continue;
                }

                if (Header.Name == "IWEL")
                {
                    // general information
                    int[] Iwel = br.ReadIntList(Header.Count);

                    for (int i = 0; i < NWELLS; i++)
                    {
                        CStorage.CWell well = new CStorage.CWell();
                        well.Connections = new List<CStorage.CWell.Connection>(Iwel[NIWELZ * i + 4]);
                        well.Type = Iwel[NIWELZ * i + 6];
                        well.IsOpened = Iwel[NIWELZ * i + 10] > 0 ? true : false;
                        Wells.Add(well);
                    }

                    continue;
                }

                if (Header.Name == "ZWEL")
                {
                    // well names
                    string[] Zwel = br.ReadStringList(Header.Count);
                    for (int i = 0; i < NWELLS; i++)
                        Wells[i].Name = Zwel[i * NZWELZ] + Zwel[i * NZWELZ + 1] + Zwel[i * NZWELZ + 2];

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

                /*if(Header.Name.Contains("FLO"))
                {
                    Storage.Props.Dynamic.Step[0].Prop.Add(new CStorage.CDynamicProperty(Header.Name, 0, br.ReadFloatList(Header.Count), Storage));
                    continue;
                }*/

                br.SkipData(Header);
            }

            /*if (Storage.Props.Dynamic.Step[0].PropN.ContainsKey("FLOOILI+"))
            {
                ReadDynamicProps(Storage.MF.DataFile, Storage, null);

                float[] arrI = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                float[] arrJ = new float[Storage.GridInfo.actnum.actnumIndexes.Count];
                float[] arrK = new float[Storage.GridInfo.actnum.actnumIndexes.Count];

                for (int i = 0; i < Storage.GridInfo.actnum.actnumIndexes.Count; i++)
                {
                    CStorage.CGridInfo.CActnum.tIJK tijk = Storage.GridInfo.actnum.actnumIndexes[i];
                    arrI[i] = Storage.Props.Dynamic.Step[0].PropN["FLOOILI+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[0].PropN["FLOWATI+"].Value(tijk.i, tijk.j, tijk.k);
                    arrJ[i] = Storage.Props.Dynamic.Step[0].PropN["FLOOILJ+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[0].PropN["FLOWATJ+"].Value(tijk.i, tijk.j, tijk.k);
                    arrK[i] = Storage.Props.Dynamic.Step[0].PropN["FLOOILK+"].Value(tijk.i, tijk.j, tijk.k) + Storage.Props.Dynamic.Step[0].PropN["FLOWATK+"].Value(tijk.i, tijk.j, tijk.k);
                }
                Storage.Props.Dynamic.Step[0].Prop.Add(new CStorage.CDynamicProperty("FLOLIQI+", 0, arrI, Storage));
                Storage.Props.Dynamic.Step[0].Prop.Add(new CStorage.CDynamicProperty("FLOLIQJ+", 0, arrJ, Storage));
                Storage.Props.Dynamic.Step[0].Prop.Add(new CStorage.CDynamicProperty("FLOLIQK+", 0, arrK, Storage));
            }*/

            br.closeBinaryFile();

            Storage.Wells = Wells;
        }

        public void ReadDynamicProps(FileStructure FS, CStorage Storage, string[] GridsToLoad)
        {
            CHeader Header = new CHeader();

            br.openBinaryFile(Path.GetDirectoryName(FS.Data) + "\\" + Path.GetFileNameWithoutExtension(FS.Data) + ".EGRID"); // TODO current EGRID opening

            while (br.GetPosition() < br.GetLength() - 24)
            {
                Header = br.ReadHeader();

                if (Header.Name == "ACTNUM")
                {
                    int[] temp = br.ReadIntList(Header.Count);
                    long count=0;

                    Storage.Props.Dynamic.FullToShortNotation = new long[Storage.GridInfo.NI * Storage.GridInfo.NJ * Storage.GridInfo.NK];

                    for (int i = 0; i < temp.Length; i++)
                        Storage.Props.Dynamic.FullToShortNotation[i] = temp[i] == 0 ? -1 : count++;

                    break;
                }

                br.SkipData(Header);
            }

            br.closeBinaryFile();

            // TODO Reading Dynamic Props
            //br.openBinaryFile(FS.UNRST);



            //br.closeBinaryFile();
        }
    }
}
