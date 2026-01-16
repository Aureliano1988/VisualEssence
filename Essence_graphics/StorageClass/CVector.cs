using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;


namespace Essence_graphics
{
    public partial class CStorage
    {
        public class CVector
        {
            public CVector(CStorage storage)
            {
                Storage = storage;
                creationTime = DateTime.Now;
            }

            #region Param
            CStorage Storage;
            public DateTime creationTime;
            public int NLIST = -1;
            public int NDIVIX = -1;
            public int NDIVIY = -1;
            public int NDIVIZ = -1;
            public int ISTAR = -1;

            public string[] KEYWORDS;
            public string[] WGNAMES;
            public string[] UNITS;
            public int[] NUMS;
            public string[] MSRMNT;
            public DateTime STARTDATE;
            public List<DateTime> Dates;
            public int NTIME = 0;
            public int TINDEX = 0;

            public List<float[]> PARAMS = new List<float[]>();
            public List<CompressedItem> CompressedList = new List<CompressedItem>();
            #endregion

            public enum EclipseNamesOptions
            {
                Aquifer,
                Block,
                Connection,
                Field,
                Group,
                LGBlock,
                LGCompletion,
                LGWell,
                Network,
                Region,
                RegionFlows,
                RegionComponent,
                WellSegment,
                Well,
                Other
            }

            public class CompressedItem
            {
                public EclipseNamesOptions Type;
                public string Name;
                public int Num;
                public List<int> Index = new List<int>();
                public List<string> Keyword = new List<string>();
                public List<string> KeywordName = new List<string>();
            }

            // these variables are used for list_box (keywords) filling
            public List<string> WellKeywords = new List<string>();
            public List<string> ConnectionKeywords = new List<string>();
            public List<string> FieldKeywords = new List<string>();
            public List<string> GroupKeywords = new List<string>();
            public List<string> RegionKeywords = new List<string>();
            public List<string> AquiferKeywords = new List<string>();
            public List<string> ControlKeywords = new List<string>();

            public void CreateCompressedList()
            {
                //FileStream fs = new FileStream("complist.txt", FileMode.Create);
                //StreamWriter sw = new StreamWriter(fs);
                CompressedList.Clear();
                if (WGNAMES == null)
                    return;
                EclipseNamesOptions type;
                #region main proc/ generates compressed list and makes list of all wellkeywords
                //Stopwatch trololo = new Stopwatch();
                //trololo.Start();
                if (KEYWORDS == null)
                    return;
                for (int iw = 0; iw < KEYWORDS.Length; ++iw)
                {
                    type = EclipseNamesOptions.Other;

                    if (KEYWORDS[iw].StartsWith("W"))
                    {
                        if (WGNAMES[iw] == ":+:+:+:+") continue;
                        type = EclipseNamesOptions.Well;
                        WellKeywords.Add(KEYWORDS[iw]);
                    }

                    if (KEYWORDS[iw].StartsWith("F"))
                    {
                        if (WGNAMES[iw] == ":+:+:+:+") continue;
                        type = EclipseNamesOptions.Field;
                        FieldKeywords.Add(KEYWORDS[iw]);
                    }

                    if (KEYWORDS[iw].StartsWith("G"))
                    {
                        if (WGNAMES[iw] == ":+:+:+:+") continue;
                        type = EclipseNamesOptions.Group;
                        GroupKeywords.Add(KEYWORDS[iw]);
                    }

                    if (KEYWORDS[iw].StartsWith("A"))
                    {
                        type = EclipseNamesOptions.Aquifer;
                        try
                        {
                            WGNAMES[iw] = "A" + NUMS[iw].ToString();
                            AquiferKeywords.Add(KEYWORDS[iw]);
                        }
                        catch
                        {

                        }
                    }

                    if (KEYWORDS[iw].StartsWith("R"))
                    {
                        type = EclipseNamesOptions.Region;
                        try
                        {
                            WGNAMES[iw] = "R" + NUMS[iw].ToString();
                            RegionKeywords.Add(KEYWORDS[iw]);
                        }
                        catch
                        {

                        }
                    }

                    if (KEYWORDS[iw].StartsWith("C"))
                    {
                        if (NUMS[iw] > 0)
                        {
                            type = EclipseNamesOptions.Connection;
                            int nX, nY, nZ;
                            nZ = NUMS[iw] / (Storage.GridInfo.NI * Storage.GridInfo.NJ) + 1;
                            nY = (NUMS[iw] - Storage.GridInfo.NI * Storage.GridInfo.NJ * (nZ - 1)) / Storage.GridInfo.NI + 1;
                            nX = NUMS[iw] - Storage.GridInfo.NI * Storage.GridInfo.NJ * (nZ - 1) - (nY - 1) * Storage.GridInfo.NI;
                            WGNAMES[iw] = "C" + WGNAMES[iw] + ':' + nX.ToString() + ':' + nY.ToString() + ':' + nZ.ToString();
                            ConnectionKeywords.Add(KEYWORDS[iw]);
                        }
                        else continue;
                    }

                    if (KEYWORDS[iw].Equals("TCPU") || KEYWORDS[iw].Equals("ELAPSED"))
                    {
                        type = EclipseNamesOptions.Other;
                        WGNAMES[iw] = "ELAPSED";
                        ControlKeywords.Add(KEYWORDS[iw]);
                    }

                    bool isExist = false;

                    //for (int it = 0; it < CompressedList.Count; ++it)
                    Parallel.For(0, CompressedList.Count, it =>
                    {
                        if (CompressedList[it].Name == WGNAMES[iw] &&
                            CompressedList[it].Num == NUMS[iw] &&
                            CompressedList[it].Type == type)
                        {
                            CompressedList[it].Keyword.Add(KEYWORDS[iw]);
                            CompressedList[it].Index.Add(iw);
                            isExist = true;
                        }
                    });


                    if (!isExist)
                    {
                        CompressedItem item = new CompressedItem();
                        try
                        {
                            item.Name = WGNAMES[iw];
                            item.Num = NUMS[iw];
                            item.Type = type;
                            item.Index.Add(iw);
                            item.Keyword.Add(KEYWORDS[iw]);

                            if (MSRMNT != null)
                            {
                                if (MSRMNT.Count() > iw)
                                    item.KeywordName.Add(MSRMNT[iw]);
                            }
                            else
                                item.KeywordName.Add("");

                            CompressedList.Add(item);
                        }
                        catch
                        {
                            
                        }
                        //sw.WriteLine(item.Name + ' ' + item.Num + ' ' + item.Type);
                        //sw.WriteLine(item.Keyword);
                        //sw.WriteLine(item.KeywordName);
                        //sw.WriteLine();
                    }
                }

                //trololo.Stop();
                //System.Windows.Forms.MessageBox.Show(trololo.ElapsedMilliseconds.ToString());
                // sw.Flush();
                #endregion

                List<int> toRem = new List<int>();
                #region remove duplicates in the WellKeywords list
                WellKeywords.Sort();
                for (int iw = 0; iw < WellKeywords.Count - 1; ++iw)
                    if (WellKeywords[iw].Equals(WellKeywords[iw + 1]))
                        toRem.Add(iw);

                for (int iw = 0; iw < toRem.Count; ++iw)
                    WellKeywords.RemoveAt(toRem[iw] - iw);

                toRem.Clear();
                #endregion

                #region remove duplicates in the FieldKeywords list
                FieldKeywords.Sort();
                for (int iw = 0; iw < FieldKeywords.Count - 1; ++iw)
                    if (FieldKeywords[iw].Equals(FieldKeywords[iw + 1]))
                        toRem.Add(iw);

                for (int iw = 0; iw < toRem.Count; ++iw)
                    FieldKeywords.RemoveAt(toRem[iw] - iw);
                toRem.Clear();
                #endregion

                #region remove duplicates in the GroupKeywords list
                GroupKeywords.Sort();
                for (int iw = 0; iw < GroupKeywords.Count - 1; ++iw)
                    if (GroupKeywords[iw].Equals(GroupKeywords[iw + 1]))
                        toRem.Add(iw);

                for (int iw = 0; iw < toRem.Count; ++iw)
                    GroupKeywords.RemoveAt(toRem[iw] - iw);
                toRem.Clear();
                #endregion

                #region remove duplicates in the RegionKeywords list
                RegionKeywords.Sort();
                for (int iw = 0; iw < RegionKeywords.Count - 1; ++iw)
                    if (RegionKeywords[iw].Equals(RegionKeywords[iw + 1]))
                        toRem.Add(iw);

                for (int iw = 0; iw < toRem.Count; ++iw)
                    RegionKeywords.RemoveAt(toRem[iw] - iw);
                toRem.Clear();
                #endregion

                #region remove duplicates in the AquiferKeywords list
                AquiferKeywords.Sort();
                for (int iw = 0; iw < AquiferKeywords.Count - 1; ++iw)
                    if (AquiferKeywords[iw].Equals(AquiferKeywords[iw + 1]))
                        toRem.Add(iw);

                for (int iw = 0; iw < toRem.Count; ++iw)
                    AquiferKeywords.RemoveAt(toRem[iw] - iw);
                toRem.Clear();
                #endregion

                #region remove duplicates in the ConnectionKeywords list
                ConnectionKeywords.Sort();
                for (int iw = 0; iw < ConnectionKeywords.Count - 1; ++iw)
                    if (ConnectionKeywords[iw].Equals(ConnectionKeywords[iw + 1]))
                        toRem.Add(iw);

                for (int iw = 0; iw < toRem.Count; ++iw)
                    ConnectionKeywords.RemoveAt(toRem[iw] - iw);

                toRem.Clear();
                #endregion
            }
            /// <summary>
            /// поиск указанного вектора для данного номера скважины (глобальный список)
            /// </summary>
            /// <param name="WellNum"></param>
            /// <param name="Word"></param>
            /// <returns></returns>
            public int IndexOfWord(int WellNum, string Word)
            {
                foreach (CStorage.CVector.CompressedItem item in CompressedList)
                {
                    if (item.Name == Storage.Wells[WellNum].Name)
                    {
                        for (int ii = 0; ii < item.Keyword.Count; ii++)
                        {
                            if (Word == item.Keyword[ii])
                            {
                                return item.Index[ii];
                            }
                        }
                        break;
                    }
                }

                return -1;
            }
            /// <summary>
            /// Поиск данного вектора для данного имени скважины в пределах данного набора векторов
            /// </summary>
            /// <param name="WellNum"></param>
            /// <param name="Word"></param>
            /// <returns></returns>
            public int IndexOfWord(string WellNum, string Word)
            {
                foreach (CStorage.CVector.CompressedItem item in CompressedList)
                {
                    if (item.Name == WellNum)
                    {
                        for (int ii = 0; ii < item.Keyword.Count; ii++)
                        {
                            if (Word == item.Keyword[ii])
                            {
                                return item.Index[ii];
                            }
                        }
                        break;
                    }
                }

                return -1;
            }

            public int IndexOfDate(string Date)
            {
                if (Date == "") return 0;
                string[] split = Date.Split(' ')[0].Split(".".ToArray());
                int y = Convert.ToInt32(split[2]);
                int m = Convert.ToInt32(split[1]);
                int d = Convert.ToInt32(split[0]);
                DateTime date = new DateTime(y, m, d);
                int res = Math.Max(0, Storage.Vectors.Dates.IndexOf(date));
                return res;
            }

            public int IndexOfWell(string name)
            {
                foreach (CompressedItem item in CompressedList)
                {
                    if (item.Name.Equals(name))
                        return CompressedList.IndexOf(item);
                }
                return -1;
            }
        }

        public class CVectors : List<CVector>
        {
            public virtual new int Add(CVector Vec)
            {
                this.Insert(this.Count, Vec);
                return this.Count - 1;
            }
        }
    }
}
