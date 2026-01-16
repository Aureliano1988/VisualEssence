using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Essence_graphics
{
    public partial class CInstruments
    {
        //CStorage Storage;
        public List<int> FillLinks;
        public List<int> EraseLinks;
        public List<int> SmoothLinks;
        public CBulleye Bulleye;
        public CReduce Reduce;
        public CRestore Restore;
        public CFill Fill;
        public CErase Erase;
        public CSmooth Smooth;
        public CCutOFF Cut;
        public CNoise Noise;
        public int CutIndex = -1;
        //public CCutValues CutValues;
        public CSectorExporter SectorExporter;
        public CInterpolate Interpolate;

        public Adaptation Adapt;

        public CInstruments(CStorage storage)
        {
            //Storage = storage;
            Bulleye = new CBulleye(storage);
            Reduce = new CReduce(storage);
            Restore = new CRestore(storage);
            Fill = new CFill(storage);
            Erase = new CErase(storage);
            Smooth = new CSmooth(storage);
            Noise = new CNoise(storage);
            FillLinks = new List<int>();
            EraseLinks = new List<int>();
            SmoothLinks = new List<int>();
            SectorExporter = new CSectorExporter(storage, storage.MF.DataFile);
            Interpolate = new CInterpolate(storage);
            Cut = new CCutOFF(storage);
            Adapt = new Adaptation(storage);
        }
    }
}
