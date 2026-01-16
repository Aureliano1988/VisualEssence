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
        public class Trajectories
        {

            CStorage storage;

            int start = 0;

            int xpos = 0;
            int ypos = 0;
            int zpos = 0;

            char[] separator;

            public Trajectories(CStorage Storage, string CNT)
            {
                separator = new char[2];
                separator[0] = ' ';
                separator[1] = '\t';

                storage = Storage;
                LoadTrajectories(CNT);
            }

            public void LoadTrajectories(string CNT)
            {
                if (storage.Wells == null) return;

                StreamReader sr = new StreamReader(new FileStream(CNT, FileMode.Open, FileAccess.Read));
                string str = sr.ReadLine();
                do
                {
                    string[] split = str.Trim().Replace("  ", " ").Replace("\t\t", "\t").Split(separator, StringSplitOptions.RemoveEmptyEntries);
                    if (str != "")
                    {
                        if (split[0].ToUpper() == "START")
                            start = Convert.ToInt32(split[1]);

                        if (split[0].ToUpper() == "ATTRIBUTE")
                        {
                            switch (split[1].ToUpper())
                            {
                                case "XPOS":
                                    if (split[2].ToUpper() == "POSITION")
                                        xpos = Convert.ToInt32(split[3]) - 1;
                                    break;
                                case "YPOS":
                                    if (split[2].ToUpper() == "POSITION")
                                        ypos = Convert.ToInt32(split[3]) - 1;
                                    break;
                                case "Z":
                                    if (split[2].ToUpper() == "POSITION")
                                        zpos = Convert.ToInt32(split[3]) - 1;
                                    break;
                                case "DEPTH":
                                    if (split[2].ToUpper() == "POSITION")
                                        zpos = Convert.ToInt32(split[3]) - 1;
                                    break;
                            }
                        }

                        if (split[0].ToUpper() == "CALCULATE")
                        {

                        }

                        if (split[0].ToUpper() == "FILE")
                        {
                            int index = storage.FindWell(split[3]);
                            if (index != -1)
                            {
                                string path = Path.GetDirectoryName(CNT) + "\\" + split[1];
                                StreamReader file = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read), Encoding.ASCII);
                                int pos = 0;
                                string s;
                                double x, y, z;

                                do
                                {
                                    s = file.ReadLine();
                                    pos++;
                                } while (pos < start);

                                s = file.ReadLine();

                                storage.Wells[index].trajectory = new List<tXYZ>();
                                //List<tXYZ> points = new List<tXYZ>();

                                do
                                {
                                    split = s.Trim().Replace("  ", " ").Replace("\t\t", "\t").Split(separator, StringSplitOptions.RemoveEmptyEntries);
                                    x = Convert.ToDouble(split[xpos]);
                                    y = Convert.ToDouble(split[ypos]);
                                    z = Convert.ToDouble(split[zpos]);
                                    storage.Wells[index].trajectory.Add(new tXYZ());
                                    storage.Wells[index].trajectory[storage.Wells[index].trajectory.Count - 1].X = x;
                                    storage.Wells[index].trajectory[storage.Wells[index].trajectory.Count - 1].Y = y;
                                    storage.Wells[index].trajectory[storage.Wells[index].trajectory.Count - 1].Z = -1 * z;
                                    s = file.ReadLine();
                                } while (s != null);
                                file.Dispose();
                            }
                        }
                    }
                    str = sr.ReadLine();
                } while (str != null);
                sr.Dispose();
            }
        }
    }
}
