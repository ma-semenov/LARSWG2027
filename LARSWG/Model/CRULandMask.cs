using System;
using System.Collections.Generic;
using System.Linq;

namespace LARSWG
{
    /// <summary>
    /// Class CRULandMask
    /// </summary>
    public class CRULandMask
    {
        private const int LonCount = 720;
        private const int LatCount = 360;
        private int[,] G = new int[LonCount, LatCount];

        /// <summary>
        /// Initialise mask using CRU 0.5 degree Land Mask data
        /// </summary>
        public void Init()
        {
            
            int iLa, iLo, i, GridCount, iX, iY;
            List<String> LMfile;
            LarsWGNames wgn = LarsWGNames.Instance;;


            // Set  grids to 0 (water), for land use 1

            for (iLa=0; iLa < LatCount; iLa++)
            for (iLo = 0; iLo < LonCount; iLo++) G[iLo, iLa] = 0;

            // Add land grid-cells using CRU05LandMask.dat

            // Load CRU05LandMask.dat from SFSEnsemble into LMfile

            String LMPath = wgn.SFSENSPath + "CRU05LandMask.dat";

           
            LMfile = LWGFunctions.ReadFileToStringList(LMPath);
         

            // Read GridCount
            GridCount = LWGFunctions.ReadIntFmSection(LMfile, "[GridCount]");
            
            // read from [DATA]
            // iS = LMfile.IndexOf("[DATA]");
            string tempString = LWGFunctions.ReadStrFmSection(LMfile, "[DATA]");

            List<String> variables = tempString.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

            int iData = 0;
            for (i = 0; i < GridCount; ++i)
            {   
                iX = Convert.ToInt16(variables[iData])-1;
                iY = Convert.ToInt16(variables[iData+1])-1;
                G[iX,iY] = 1;
                iData = iData + 2;
            }

            // All done!
        }

        public bool IsLand(double lon, double lat)
        {
            int iX, iY;

            if (lon < -180 || lon > 180 || lat < -90 || lat > 90)
                throw new Exception("(lon,lat) is not in the range ([-180,180],[-90,90])");

            iX = Convert.ToInt32(Math.Floor(2*(lon + 180))) -1;
            iY = Convert.ToInt32(Math.Floor(2*(lat + 90))) -1;

            // CRU Land Mask 0.5 deg. G[,] =1, if grid-cell is land; =0 if grid-cell is water

            if (G[iX, iY] > 0) return true;
            return false;
        }
    }
}
