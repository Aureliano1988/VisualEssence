using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Essence_graphics
{
    public partial class CStorage
    {
        public class CWell
        {
            /// <summary>
            /// Содержит массив коннекшенов скважины.
            /// </summary>
            public List<Connection> Connections;
            /// <summary>
            /// Возвращает имя скважины
            /// </summary>
            public string Name;
            /// <summary>
            /// Возвращает двумерный массив с координатой скважины из WELSPECS
            /// </summary>
            public int[] WellHead = new int[2];
            /// <summary>
            /// Хэндл текстуры с именем скважины
            /// </summary>
            public int texHandle;
            /// <summary>
            /// Траектория скважины
            /// </summary>
            /// 
            public List<tXYZ> trajectory;

            public System.Drawing.Color clr = System.Drawing.Color.White;
            public class Connection
            {
                public int I = -1, J = -1, K = -1;
                public Connection(int i, int j, int k)
                {
                    I = i; J = j; K = k;
                }
                public bool Open = true;
            }
            /// <summary>
            /// 1 - prod
            /// 2 - oinj
            /// 3 - winj
            /// 4 - ginj
            /// </summary>
            public int Type = 1;
            public bool IsOpened = true;
            public bool IsInSec = false;
            public bool InFilter = true;

            public int group = 0;

            public int wopr = -1;
            public int wwpr = -1;
            public int wwir = -1;
            public int wnum = -1;
            public int wopt = -1;
            public int wwpt = -1;
            public int wwit = -1;
            public int wwct = -1;
            public int wbhp = -1;

            public int woprh = -1;
            public int wwprh = -1;
            public int wwirh = -1;
            public int wopth = -1;
            public int wwpth = -1;
            public int wwith = -1;
            public int wwcth = -1;
            public int wbhph = -1;

            public List<DateEvent> events = new List<DateEvent>();

            public int ContainDate(DateTime d)
            {
                foreach (DateEvent de in events)
                {
                    if (de.date == d)
                        return events.IndexOf(de);
                }
                return -1;
            }

            public int DateContainWord(int date, string word)
            {
                foreach (Event ev in events[date].operations)
                {
                    if (word == ev.name)
                        return events[date].operations.IndexOf(ev);
                }
                return -1;
            }

            public int ContainConnection(int i, int j, int k)
            {
                foreach (Connection con in Connections)
                {
                    if (con.I == i && con.J == j && con.K == k)
                        return Connections.IndexOf(con);
                }
                return -1;
            }

            public int ContainConnection(int i, int j)
            {
                foreach (Connection con in Connections)
                {
                    if (con.I == i && con.J == j)
                        return Connections.IndexOf(con);
                }
                return -1;
            }
        }

        public class tXYZ
        {
            public double X = 0;
            public double Y = 0;
            public double Z = 0;
        }

        public class DateEvent
        {
            public DateTime date;
            public List<Event> operations;
            public DateEvent(DateTime d, List<Event> op)
            {
                operations = new List<Event>();
                date = d;
                operations.Add(op[0]);
            }
        }

        public class Event
        {
            public string name;
            public List<string[]> arg;
            public int imin = 1000, imax = 0, jmin = 1000, jmax = 0, kmin = 1000, kmax = 0;
            public double param = 0;
            public Event(string n, List<string[]> a)
            {
                arg = new List<string[]>();
                name = n;
                arg.Add(a[0]);
            }
        }

        public class CWellsOnStep
        {
            public List<CWell> Wells;
            public int step;
            public CWellsOnStep()
            {
                Wells = null;
                step = 0;
            }

            public CWellsOnStep(List<CWell> wells, int step)
            {
                this.Wells = wells;
                this.step = step;
            }
        }
    }
}
