using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public class Schedule
        {
            CStorage storage;

            string[] words = { "DATES", "COMPDAT", "WPIMULT", "WINJMULT", "WELTARG", "WTMULT", "ACTIONX", "WELOPEN" };

            public Schedule(CStorage Storage, string file)
            {
                storage = Storage;

                foreach (CWell well in storage.Wells)
                {
                    well.events.Clear();
                }

                string str;
                string[] split;
                string word;
                DateTime current = storage.Vectors.STARTDATE;
                bool inWord = false;
                StreamReader sr = new StreamReader(new FileStream(file, FileMode.Open, FileAccess.Read), Encoding.ASCII);
                str = sr.ReadLine();
                do
                {
                    str = (str.IndexOf("/") >= 0) ? str.Replace(str.Substring(str.IndexOf("/")), "").ToUpper() : str.ToUpper();
                    str = (str.IndexOf("--") >= 0) ? str.Replace(str.Substring(str.IndexOf("--")), "") : str;
                    split = Splitter(str);
                    if (str != "" & str != "/")
                    {
                        if (words.Contains(split[0]))
                        {
                            word = split[0];
                            inWord = true;
                            List<Event> list = new List<Event>();
                            List<string[]> op = new List<string[]>();

                            switch (word)
                            {
                                #region DATE
                                case "DATES":
                                    str = sr.ReadLine();
                                    str = (str.IndexOf("--") >= 0) ? str.Replace(str.Substring(str.IndexOf("--")), "") : str;
                                    str = (str.IndexOf("/") >= 0) ? str.Replace(str.Substring(str.IndexOf("/")), "") : str;
                                    split = Splitter(str);
                                    int year = Convert.ToInt32(split[2]);
                                    int month = 0;
                                    #region month
                                    switch (split[1])
                                    {
                                        case "JAN":
                                            month = 1;
                                            break;
                                        case "FEB":
                                            month = 2;
                                            break;
                                        case "MAR":
                                            month = 3;
                                            break;
                                        case "APR":
                                            month = 4;
                                            break;
                                        case "MAY":
                                            month = 5;
                                            break;
                                        case "JUN":
                                            month = 6;
                                            break;
                                        case "JUL":
                                            month = 7;
                                            break;
                                        case "AUG":
                                            month = 8;
                                            break;
                                        case "SEP":
                                            month = 9;
                                            break;
                                        case "OCT":
                                            month = 10;
                                            break;
                                        case "NOV":
                                            month = 11;
                                            break;
                                        case "DEC":
                                            month = 12;
                                            break;
                                    }
                                    #endregion
                                    int day = Convert.ToInt32(split[0]);
                                    current = new DateTime(year, month, day);
                                    inWord = false;
                                    break;
                                #endregion
                                #region ACTIONX
                                case "ACTIONX":
                                    list.Clear();
                                    op.Clear();
                                    string args = sr.ReadLine();
                                    str = sr.ReadLine();
                                    str = (str.IndexOf("--") >= 0) ? str.Replace(str.Substring(str.IndexOf("--")), "") : str;
                                    str = str.Replace(str.Substring(str.IndexOf("/") + 1), "").ToUpper();
                                    split = Splitter(str);
                                    int index = storage.FindWell(split[1]);
                                    if (index != -1)
                                    {
                                        args = args.Replace(args.Substring(str.IndexOf("/") + 1), "");
                                        split = Splitter(args);
                                        op.Add(split);
                                        Event ev = new Event(word, op);
                                        list.Add(ev);
                                        int num = storage.Wells[index].ContainDate(current);
                                        if (num != -1)
                                        {
                                            int n = storage.Wells[index].DateContainWord(num, word);
                                            if (n == -1)
                                                storage.Wells[index].events[num].operations.Add(ev);
                                            else
                                                storage.Wells[index].events[num].operations[n].arg.Add(split);
                                        }
                                        else
                                        {
                                            DateEvent de = new DateEvent(current, list);
                                            storage.Wells[index].events.Add(de);
                                        }
                                    }
                                    inWord = false;
                                    break;
                                #endregion
                                #region OTHER
                                default:
                                    int end = 0;
                                    do
                                    {
                                        list.Clear();
                                        op.Clear();
                                        str = sr.ReadLine().Trim();
                                        str = (str.IndexOf("--") >= 0) ? str.Replace(str.Substring(str.IndexOf("--")), "") : str;
                                        end = (str.IndexOf("/") > 0) ? 1 : (str.IndexOf("/") == 0) ? end + 1 : 0;
                                        str = (str.IndexOf("/") >= 0) ? str.Replace(str.Substring(str.IndexOf("/")), "").ToUpper() : str.ToUpper();
                                        str = (end == 0) ? str : str + " /";
                                        split = Splitter(str);
                                        int ind = -1;
                                        if (split[0] != "" & split[0] != "/")
                                            ind = storage.FindWell(split[0]);
                                        if (ind != -1)
                                        {
                                            int date = storage.Wells[ind].ContainDate(current);
                                            if (date != -1)
                                            {
                                                int n = storage.Wells[ind].DateContainWord(date, word);
                                                if (n != -1)
                                                {
                                                    storage.Wells[ind].events[date].operations[n].arg.Add(split);
                                                    if (word == "COMPDAT")
                                                    {
                                                        if (storage.Wells[ind].events[date].operations[n].imin > Convert.ToInt32(split[1]))
                                                            storage.Wells[ind].events[date].operations[n].imin = Convert.ToInt32(split[1]);

                                                        if (storage.Wells[ind].events[date].operations[n].imax < Convert.ToInt32(split[1]))
                                                            storage.Wells[ind].events[date].operations[n].imax = Convert.ToInt32(split[1]);

                                                        if (storage.Wells[ind].events[date].operations[n].jmin > Convert.ToInt32(split[2]))
                                                            storage.Wells[ind].events[date].operations[n].jmin = Convert.ToInt32(split[2]);

                                                        if (storage.Wells[ind].events[date].operations[n].jmax < Convert.ToInt32(split[2]))
                                                            storage.Wells[ind].events[date].operations[n].jmax = Convert.ToInt32(split[2]);

                                                        if (storage.Wells[ind].events[date].operations[n].kmin > Convert.ToInt32(split[3]))
                                                            storage.Wells[ind].events[date].operations[n].kmin = Convert.ToInt32(split[3]);

                                                        if (storage.Wells[ind].events[date].operations[n].kmax < Convert.ToInt32(split[4]))
                                                            storage.Wells[ind].events[date].operations[n].kmax = Convert.ToInt32(split[4]);
                                                    }
                                                }
                                                else
                                                {
                                                    op.Add(split);
                                                    Event ev = new Event(word, op);
                                                    storage.Wells[ind].events[date].operations.Add(ev);
                                                    if (word == "COMPDAT")
                                                    {
                                                        n = storage.Wells[ind].events[date].operations.Count - 1;
                                                        if (storage.Wells[ind].events[date].operations[n].imin > Convert.ToInt32(split[1]))
                                                            storage.Wells[ind].events[date].operations[n].imin = Convert.ToInt32(split[1]);

                                                        if (storage.Wells[ind].events[date].operations[n].imax < Convert.ToInt32(split[1]))
                                                            storage.Wells[ind].events[date].operations[n].imax = Convert.ToInt32(split[1]);

                                                        if (storage.Wells[ind].events[date].operations[n].jmin > Convert.ToInt32(split[2]))
                                                            storage.Wells[ind].events[date].operations[n].jmin = Convert.ToInt32(split[2]);

                                                        if (storage.Wells[ind].events[date].operations[n].jmax < Convert.ToInt32(split[2]))
                                                            storage.Wells[ind].events[date].operations[n].jmax = Convert.ToInt32(split[2]);

                                                        if (storage.Wells[ind].events[date].operations[n].kmin > Convert.ToInt32(split[3]))
                                                            storage.Wells[ind].events[date].operations[n].kmin = Convert.ToInt32(split[3]);

                                                        if (storage.Wells[ind].events[date].operations[n].kmax < Convert.ToInt32(split[4]))
                                                            storage.Wells[ind].events[date].operations[n].kmax = Convert.ToInt32(split[4]);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                op.Add(split);
                                                Event ev = new Event(word, op);
                                                list.Add(ev);
                                                DateEvent de = new DateEvent(current, list);
                                                storage.Wells[ind].events.Add(de);
                                            }
                                        }
                                        inWord = (end != 2);
                                    } while (inWord);
                                    break;
                                #endregion
                            }
                        }
                    }
                    str = sr.ReadLine();
                } while (str != null);

                sr.Dispose();
            }

            public void Dispose()
            {
                foreach (CWell well in storage.Wells)
                {
                    well.events.Clear();
                }
            }

            string[] Splitter(string str)
            {
                string temp = str.Trim().Replace('\t', ' ');
                do
                {
                    temp = temp.Replace("  ", " ");
                } while (temp.Contains("  "));

                temp = temp.ToUpper().Replace("'", "");

                return temp.Split(' ');
            }
        }
    }
}
