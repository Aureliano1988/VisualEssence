using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        public class Adaptation
        {
            CStorage storage;
            public TargetFunction func;
            public ListModifier modifiers;
            public Evolution EvolMethod;
            public bool IsSec = true;
            public Adaptation(CStorage Storage)
            {
                storage = Storage;
                func = new TargetFunction(storage);
                modifiers = new ListModifier();
                EvolMethod = new Evolution(storage, func, modifiers, 2.0f, 0.75f, 4);
            }

            public Adaptation(CStorage Storage, bool Is)
            {
                storage = Storage;
                func = new TargetFunction(storage);
                modifiers = new ListModifier();
                EvolMethod = new Evolution(storage, func, modifiers, 2.0f, 0.75f, 4);
                IsSec = Is;
            }
            public void AddMod(Modifier mod)
            {
                modifiers.Add(mod);
                EvolMethod.SendMod(modifiers);
            }

            public class TargetFunction
            {
                public List<Target> ft;
                public List<CStorage.CWell> wells;
                public List<int> steps;
                CStorage storage;
                public bool IsRelative = true;
                public bool IsSec = true;
                public TargetFunction(CStorage Storage)
                {
                    storage = Storage;
                    if (!Storage.IsInitialized)
                        return;
                    ft = new List<Target>();
                    wells = new List<CStorage.CWell>();
                    steps = new List<int>();
                    foreach (CStorage.CWell well in Storage.Wells)
                    {
                        if (well.IsInSec)
                            wells.Add(well);
                    }
                    ft.Add(new Target(FunctionType.wct, 1));
                    foreach (DateTime date in Storage.Vectors.Dates)
                        steps.Add(Storage.Vectors.IndexOfDate(date.ToString()));
                }

                public TargetFunction(CStorage Storage, bool Is)
                {
                    storage = Storage;
                    if (!Storage.IsInitialized)
                        return;
                    ft = new List<Target>();
                    wells = new List<CStorage.CWell>();
                    steps = new List<int>();
                    IsSec = Is;
                    foreach (CStorage.CWell well in Storage.Wells)
                    {
                        if (IsSec)
                        {
                            if (well.IsInSec)
                                wells.Add(well);
                        }
                        else
                        {
                            wells.Add(well);
                        }
                    }
                    ft.Add(new Target(FunctionType.wct, 1));
                    foreach (DateTime date in Storage.Vectors.Dates)
                        steps.Add(Storage.Vectors.IndexOfDate(date.ToString()));
                }
                public float CalculateFunc()
                {
                    CStorage.CVector vec = (IsSec) ? storage.SecVec : storage.Vectors;

                    float sum = 0;
                    foreach (int step in steps)
                    {
                        if (step >= vec.PARAMS.Count)
                            break;
                        foreach (CStorage.CWell well in wells)
                        {
                            int num = vec.IndexOfWell(well.Name);
                            if (num != -1)
                                foreach (Target word in ft)
                                {
                                    float calc = 0, hist = 0;
                                    string letter = (well.Type > 4) ? "G" : "W";
                                    if (well.Name.Equals("FIELD"))
                                        letter = "F";
                                    #region define hist&calc
                                    switch (word.type)
                                    {
                                        case FunctionType.bhp:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "BHP")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "BHPH")];
                                            if (hist == 0)
                                                calc = 0;
                                            break;
                                        case FunctionType.lpr:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "LPR")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "LPRH")];
                                            break;
                                        case FunctionType.lpt:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "LPT")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "LPTH")];
                                            break;
                                        case FunctionType.opr:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "OPR")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "OPRH")];
                                            break;
                                        case FunctionType.opt:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "OPT")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "OPTH")];
                                            break;
                                        case FunctionType.wct:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "WCT")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "WCTH")];
                                            break;
                                        case FunctionType.wpr:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "WPR")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "WPRH")];
                                            break;
                                        case FunctionType.wpt:
                                            calc = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "WPT")];
                                            hist = vec.PARAMS[step][vec.IndexOfWord(well.Name, letter + "WPTH")];
                                            break;
                                        case FunctionType.time:
                                            int numer = Math.Max(vec.IndexOfWord("ELAPSED", "ELAPSED"), vec.IndexOfWord("ELAPSED", "TCPU"));
                                            hist = vec.PARAMS[step][numer];
                                            calc = hist * (float)(1.5 + Math.Sqrt(1.25));
                                            break;
                                    }
                                    #endregion
                                    float diff = (hist - calc) * (hist - calc);
                                    if (IsRelative)
                                        diff *= (hist == 0) ? 0 : (1 / (hist * hist));
                                    sum += diff;
                                }
                        }
                    }
                    return sum;
                }

                public void Dispose()
                {
                    if (ft != null)
                        ft.Clear();
                    if (wells != null)
                        wells.Clear();
                    if (steps != null)
                        steps.Clear();
                }
            }

            public enum FunctionType
            {
                opr,
                wpr,
                lpr,
                opt,
                wpt,
                lpt,
                wct,
                bhp,
                time
            }

            public class Target
            {
                public float weight = 1;
                public FunctionType type;
                public Target(FunctionType T, float W)
                {
                    type = T;
                    weight = W;
                }
            }

            public class Modifier
            {
                public float val;
                public float left;
                public float right;
                public bool IsInt = false;
                public string FullPath;
                public string Tag;
                public int pos;
                public bool IsInterp = false;
                public bool IsRPP = false;
                /// <summary>
                /// Definition for new modifier
                /// </summary>
                /// <param name="Val"></param> modifier value
                /// <param name="Left"></param> left border
                /// <param name="Right"></param> right border
                /// <param name="Is"></param> integer flag
                /// <param name="Full"></param> fullPath for Node
                /// <param name="T"></param> Node Tag
                /// <param name="p"></param> position in Tag
                public Modifier(float Val, float Left, float Right, bool Is, string Full, string T, int p)
                {
                    val = Val;
                    left = Left;
                    right = Right;
                    IsInt = Is;
                    FullPath = Full;
                    Tag = T;
                    pos = p;
                    IsInterp = Full.ToUpper().Contains("INTERP");
                }

                public Modifier(float Val, float Left, float Right, bool Is, string Full, string T, int p, bool IsRel)
                {
                    val = Val;
                    left = Left;
                    right = Right;
                    IsInt = Is;
                    FullPath = Full;
                    Tag = T;
                    pos = p;
                    IsInterp = Full.ToUpper().Contains("INTERP");
                    IsRPP = IsRel;
                }
            }

            public class ListModifier : List<Modifier>
            {
                public float TargetFunction = 0;
                public ListModifier()
                {
                }
                public ListModifier(int n)
                {
                    for (int i = 0; i < n; i++)
                    {
                        this.Add(new Modifier(0, 0, 0, false, "", "", 0));
                    }
                }
                public bool IsInterp(out int num)
                {
                    foreach (Modifier mf in this)
                    {
                        if (mf.IsInterp)
                        {
                            num = Convert.ToInt32(mf.Tag.Split(' ')[1]);
                            return true;
                        }
                    }
                    num = -1;
                    return false;
                }
            }

            public class Evolution
            {
                CStorage storage;
                public TargetFunction func;
                public ListModifier modifiers;
                bool IsSec = true;
                /// <summary>
                /// Parameters of evolution algorythm
                /// </summary>
                /// F - mixing parameter, p - crossover probability
                float F, p;
                int n;
                int numOfLaunch = 0;
                int TotalLaunch = 0;
                bool Optimize = false;
                public Evolution(CStorage Storage, TargetFunction tf, ListModifier mod, float f, float prob, int num)
                {
                    storage = Storage;
                    func = tf;
                    modifiers = mod;
                    F = f;
                    p = prob;
                    n = num;
                    foreach (Modifier m in modifiers)
                    {
                        if (m.Tag.Split(' ')[0].Contains("TU"))
                        {
                            Optimize = true;
                            break;
                        }
                    }
                }

                public Evolution(CStorage Storage, TargetFunction tf, ListModifier mod, float f, float prob, int num, bool Is)
                {
                    storage = Storage;
                    func = tf;
                    modifiers = mod;
                    F = f;
                    p = prob;
                    n = num;
                    foreach (Modifier m in modifiers)
                    {
                        if (m.Tag.Split(' ')[0].Contains("TU"))
                        {
                            Optimize = true;
                            break;
                        }
                    }
                    IsSec = Is;
                }
                public void SendParam(float f, float prob, int num)
                {
                    F = f;
                    p = prob;
                    n = num;
                }

                public void SendMod(ListModifier mod)
                {
                    modifiers = mod;
                }

                public void SendFunc(TargetFunction tf)
                {
                    func = tf;
                }

                ListModifier[] Generate()
                {
                    ListModifier[] res = new ListModifier[n];
                    Parallel.For(0, n, i =>
                        {
                            res[i] = new ListModifier();
                        });
                    res[0] = modifiers;
                    Random rnd = new Random();
                    Parallel.For(1, n, i =>
                    {
                        foreach (Modifier mod in modifiers)
                        {
                            float val = ((float)rnd.NextDouble()) * (mod.right - mod.left) + mod.left;
                            val = (mod.IsInt) ? (int)val : val;
                            Modifier temp = new Modifier(val, mod.left, mod.right, mod.IsInt, mod.FullPath, mod.Tag, mod.pos);
                            res[i].Add(temp);
                        }
                    });
                    for (int i = 0; i < n; i++)
                    {
                        if (!storage.MF.apr.Run)
                            break;
                        ApplyModifier(res[i], true);
                        if (IsSec)
                        {
                            if (!Optimize)
                                storage.MF.ReExportTextFiles();
                            storage.MF.RunSector();
                            storage.MF.ReloadSecVec();
                        }
                        else
                        {
                            storage.MF.RunFullModel();
                            storage.MF.UpdateVectors();
                        }
                        res[i].TargetFunction = func.CalculateFunc();
                        storage.MF.apr.FillTable(res[i]);
                        numOfLaunch++;
                        storage.MF.apr.CurrentLaunch.Text = numOfLaunch.ToString();
                        storage.MF.apr.LeftToFinish.Text = (TotalLaunch - numOfLaunch).ToString();
                    }
                    return res;
                }

                ListModifier[] NextGeneration(ListModifier[] Prev)
                {
                    ListModifier[] res = new ListModifier[Prev.Count()];
                    //Parallel.For(0, res.Count(), i =>
                    for (int i = 0; i < res.Count(); i++)
                    {
                        res[i] = new ListModifier();
                        ListModifier v = new ListModifier();
                        Random rnd = new Random();
                        int n1, n2, n3;
                        do
                        {
                            n1 = rnd.Next(Prev.Count());
                            n2 = rnd.Next(Prev.Count());
                            n3 = rnd.Next(Prev.Count());
                        } while (n1 == i || n2 == i || n3 == i);

                        for (int j = 0; j < Prev[i].Count; j++)
                        {
                            Modifier mf = new Modifier(Prev[n1][j].val + F * (Prev[n2][j].val - Prev[n3][j].val), Prev[i][j].left, Prev[i][j].right, Prev[i][j].IsInt, Prev[i][j].FullPath, Prev[i][j].Tag, Prev[i][j].pos);
                            mf.val = Math.Min(mf.val, mf.right);
                            mf.val = Math.Max(mf.val, mf.left);
                            mf.val = (mf.IsInt) ? (int)mf.val : mf.val;
                            v.Add(mf);
                        }
                        res[i] = CrossOver(Prev[i], v);
                    }
                    //});
                    for (int i = 0; i < res.Count(); i++)
                    {
                        if (!storage.MF.apr.Run)
                            break;
                        ApplyModifier(res[i], true);
                        if (!Optimize)
                            storage.MF.ReExportTextFiles();
                        storage.MF.RunSector();
                        storage.MF.ReloadSecVec();
                        res[i].TargetFunction = func.CalculateFunc();
                        storage.MF.apr.FillTable(res[i]);
                        res[i] = (res[i].TargetFunction < Prev[i].TargetFunction) ? res[i] : Prev[i];
                        numOfLaunch++;
                        storage.MF.apr.CurrentLaunch.Text = numOfLaunch.ToString();
                        storage.MF.apr.LeftToFinish.Text = (TotalLaunch - numOfLaunch).ToString();
                    }
                    return res;
                }

                ListModifier CrossOver(ListModifier prev, ListModifier curr)
                {
                    ListModifier res = new ListModifier();
                    Random rnd = new Random();
                    //Parallel.For(0, prev.Count, i =>
                    for (int i = 0; i < prev.Count; i++)
                    {
                        res.Add((rnd.NextDouble() < p) ? curr[i] : prev[i]);
                        //});
                    }
                    return res;
                }

                public void Run(int total)
                {
                    TotalLaunch = total + n;
                    int GenNum = (int)total / n;
                    if (!storage.MF.apr.Run)
                        return;
                    ListModifier[] First = Generate();
                    if (!storage.MF.apr.Run)
                        return;
                    ListModifier[] Next = NextGeneration(First);
                    for (int i = 2; i <= GenNum; i++)
                    {
                        if (!storage.MF.apr.Run)
                            break;
                        ListModifier[] Prev = Next;
                        Next = NextGeneration(Prev);

                    }
                }

                public void ApplyModifier(ListModifier lm, bool IsBack)
                {

                    List<int[]> nums = new List<int[]>();
                    if (!Optimize)
                    {
                        foreach (Modifier mf in lm)
                        {
                            ChangeTags(mf, storage.MF.TV_boxes.Nodes);
                        }
                        int num = -1;
                        if (lm.IsInterp(out num))
                        {
                            storage.Instruments.Interpolate.Process(num);
                        }

                        storage.MF.Finished = false;
                        if (storage.MF.BW_ProcessNodes.IsBusy)
                            storage.MF.BW_ProcessNodes.CancelAsync();
                        else
                            storage.MF.BW_ProcessNodes.RunWorkerAsync();
                        while (!storage.MF.Finished)
                        {

                        }
                        if (IsBack)
                            foreach (Modifier mf in lm)
                            {
                                ChangeTagsBack(mf, storage.MF.TV_boxes.Nodes);
                            }
                    }
                    else
                    {
                        bool IsTuning = false;
                        bool IsDP = false;
                        foreach (Modifier mf in lm)
                        {
                            IsTuning = IsTuning || mf.Tag.Contains("TU1") || mf.Tag.Contains("TU2") || mf.Tag.Contains("TU3");
                            IsDP = IsDP || mf.Tag.Contains("TUDP");
                        }
                        string[] secData = File.ReadAllLines(storage.MF.SecFile.Data);
                        List<string> Data = secData.ToList();
                        int SchNum = StringNumWord(secData, "SCHEDULE");
                        int tuNum = StringNumWord(secData, "TUNING");
                        int DPNum = StringNumWord(secData, "TUNINGDP");
                        foreach (Modifier mf in lm)
                        {
                            if (mf.Tag.Split(' ')[0].Equals("TU1") || mf.Tag.Split(' ')[0].Equals("TU2") || mf.Tag.Split(' ')[0].Equals("TU3"))
                            {
                                int shift = Convert.ToInt32(mf.Tag.Split(' ')[0].Substring(2, 1));
                                if (tuNum >= 0)
                                {
                                    shift += tuNum;
                                    Data[shift] = ReplacePos(Data[shift], mf.val.ToString(), mf.pos - 1);
                                }
                                else
                                {
                                    shift += SchNum + 1;
                                    Data.Insert(SchNum + 1, "TUNING");
                                    Data.Insert(SchNum + 1, DefaultString(10));
                                    Data.Insert(SchNum + 1, DefaultString(12));
                                    Data.Insert(SchNum + 1, DefaultString(10));
                                    Data[shift] = ReplacePos(Data[shift], mf.val.ToString(), mf.pos + 1);
                                }
                            }
                            if (mf.Tag.Split(' ')[0].Equals("TUDP"))
                            {
                                if (DPNum >= 0)
                                {
                                    Data[DPNum + 1] = ReplacePos(Data[DPNum + 1], mf.val.ToString(), mf.pos + 1);
                                }
                                else
                                {
                                }
                            }
                        }
                        File.WriteAllLines(storage.MF.SecFile.Data, Data);
                    }
                }

                private int StringNumWord(string[] data, string word)
                {
                    for (int i = 0; i < data.Count(); i++)
                    {
                        if (data[i].Trim().ToUpper().Split(' ', '\t')[0].Equals(word))
                        {
                            return i;
                        }
                    }
                    return -1;
                }

                private string DefaultString(int num)
                {
                    string temp = "";
                    for (int i = 0; i < num; i++)
                    {
                        temp += "1* ";
                    }
                    return temp + "/";
                }

                private string ReplacePos(string before, string val, int num)
                {
                    string[] split = before.Split(' ', '\t');
                    if (before.Contains("*"))
                    {
                        for (int i = 0; i < split.Count(); i++)
                        {
                            if (split[i].Contains("*"))
                            {
                                int count = Convert.ToInt32(split[i].Substring(0, split[i].Length - 1));
                                if (count == 1)
                                    continue;
                                split[i] = "";
                                for (int j = 0; j < count; j++)
                                {
                                    split[i] += " 1*";
                                }
                            }
                        }
                        string temp = Concat(split);
                        split = temp.Split(' ');
                    }
                    if (num < split.Length - 1)
                        split[num] = val;
                    else
                    {
                        string temp = Concat(split);
                        temp = temp.Replace("/", DefaultString(num - split.Length + 2));
                        split = temp.Split(' ');
                        split[num] = val;
                    }
                    return Concat(split);
                }

                private string Concat(string[] split)
                {
                    string res = "";
                    for (int i = 0; i < split.Length; i++)
                        res += split[i] + " ";
                    return res.Trim();
                }

                private void ChangeTags(Modifier mf, TreeNodeCollection tnc)
                {
                    foreach (TreeNode tn in tnc)
                    {
                        if (tn.Nodes.Count == 0)
                        {
                            if (mf.FullPath.Equals(tn.FullPath))
                            {
                                if (tn.FullPath.ToUpper().Contains("INTERPOLATION"))
                                {
                                    string[] split = tn.Tag.ToString().Split(' ');
                                    int num = Convert.ToInt32(split[1]);
                                    storage.Instruments.Interpolate.Interpolates[num].Strings[mf.pos].mult = mf.val;
                                }
                                else
                                {
                                    string[] split = tn.Tag.ToString().Split(' ');
                                    split[mf.pos] = mf.val.ToString();
                                    string temp = "";
                                    for (int i = 0; i < split.Count(); i++)
                                    {
                                        temp += " " + split[i];
                                    }
                                    tn.Tag = temp.Trim();
                                }
                                break;
                            }
                        }
                        else
                        {
                            ChangeTags(mf, tn.Nodes);
                        }
                    }
                }

                private void ChangeTagsBack(Modifier mf, TreeNodeCollection tnc)
                {
                    if (!Optimize)
                    {
                        foreach (TreeNode tn in tnc)
                        {
                            if (tn.Nodes.Count == 0)
                            {
                                if (mf.FullPath.Equals(tn.FullPath))
                                {
                                    if (tn.FullPath.ToUpper().Contains("INTERPOLATION"))
                                    {

                                    }
                                    else
                                        tn.Tag = mf.Tag;
                                }
                            }
                            else
                            {
                                ChangeTagsBack(mf, tn.Nodes);
                            }
                        }
                    }
                    else
                    {

                    }
                }

                public void Clear()
                {
                    modifiers.Clear();
                    func.Dispose();
                }
            }
        }
    }
}
