using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;

namespace Essence_graphics
{
    public class FileStructure
    {
        public string Name;
        public string Dir;
        public string Data;
        public string SMSPEC;
        public string EGRID;
        public string FEGRID;
        public string GRID;
        public string INIT;
        public string UNRST;
        public string UNSMRY;
        public string SAVE;
        public string FLUX;
        public string LGR;
        public string RSSPEC;
        public string INSPEC;
        public string FSMSPEC;
        public string FGRID;
        public string FINIT;
        public string FUNRST;
        public string FUNSMRY;
        public string FSAVE;
        public string FFLUX;
        public string FLGR;
        public string RFT;
        public string FRFT;
        public string FRSSPEC;
        public string FINSPEC;
        public List<string> SN = new List<string>();
        public List<string> XN = new List<string>();
        public List<string> FN = new List<string>();
        public List<string> AN = new List<string>();
        public bool DataPresent;
        public string GRD;
        public string DGRD;
        public string root;

        public FileStructure(string fileName)
        {
            Name = fileName;
            root = Path.GetFileNameWithoutExtension(Name).ToUpper();
            Dir = Path.GetDirectoryName(Name).ToUpper();
            if (!Directory.Exists(Dir))
                return;
            string[] files = Directory.GetFiles(Dir).ToArray();
            string extension;

            for (int iw = 0; iw < files.Count(); ++iw)
            {
                string fname = Path.GetFileNameWithoutExtension(files[iw]).ToUpper();
                if (fname != root) continue;

                extension = Path.GetExtension(files[iw]).ToUpper();

                if (extension == ".DATA" | extension == ".PATTERNS") Data = files[iw];
                if (extension == ".EGRID") EGRID = files[iw];
                if (extension == ".FEGRID") FEGRID = files[iw];
                if (extension == ".SAVE") SAVE = files[iw];
                if (extension == ".FLUX") FLUX = files[iw];
                if (extension == ".RSSPEC") RSSPEC = files[iw];
                if (extension == ".INSPEC") INSPEC = files[iw];
                if (extension == ".FSAVE") FSAVE = files[iw];
                if (extension == ".FFLUX") FFLUX = files[iw];
                if (extension == ".FRSSPEC") FRSSPEC = files[iw];
                if (extension == ".FINSPEC") FINSPEC = files[iw];
                if (extension == ".SMSPEC") SMSPEC = files[iw];
                if (extension == ".FSMSPEC") FSMSPEC = files[iw];
                if (extension == ".UNSMRY") UNSMRY = files[iw];
                if (extension == ".FUNSMRY") FUNSMRY = files[iw];
                if (extension == ".LGR") LGR = files[iw];
                if (extension == ".FLGR") FLGR = files[iw];
                if (extension == ".GRID") GRID = files[iw];
                if (extension == ".FGRID") FGRID = files[iw];
                if (extension == ".UNRST") UNRST = files[iw];
                if (extension == ".FUNRST") FUNRST = files[iw];
                if (extension == ".INIT") INIT = files[iw];
                if (extension == ".FINIT") FINIT = files[iw];
                if (extension == ".RFT") RFT = files[iw];
                if (extension == ".FRFT") FRFT = files[iw];

                if (Regex.IsMatch(extension, "^.S+[0-9]{4}")) SN.Add(files[iw]);
                if (Regex.IsMatch(extension, "^.A+[0-9]{4}")) AN.Add(files[iw]);
                if (Regex.IsMatch(extension, "^.X+[0-9]{4}")) XN.Add(files[iw]);
                if (Regex.IsMatch(extension, "^.F+[0-9]{4}")) FN.Add(files[iw]);
            }

            if (File.Exists(Dir + "\\Essence\\" + root + ".EGRID"))
                EGRID = Dir + "\\Essence" + EGRID.Substring(EGRID.LastIndexOf('\\'));

            if (File.Exists(Dir + "\\Essence\\" + root + ".INIT"))
                INIT = Dir + "\\Essence" + INIT.Substring(INIT.LastIndexOf('\\'));

            if (File.Exists(Dir + "\\Essence\\" + root + ".grd"))
                GRD = Dir + "\\Essence\\" + root + ".grd";

            if (File.Exists(Dir + "\\Essence\\" + root + ".dgrd"))
                DGRD = Dir + "\\Essence\\" + root + ".dgrd";

            if (UNRST != null && XN.Count == 0)
                XN.Add(UNRST);

            if (UNSMRY != null && SN.Count == 0)
                SN.Add(UNSMRY);

            if (EGRID != null && INIT != null) DataPresent = true; else DataPresent = false;
        }
    }
}
