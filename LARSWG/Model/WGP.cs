using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace LARSWG
{
    ///<summary>Class holds LWG site parameters</summary>
    public class WGP
    {
        
        private LarsWGNames wgn = LarsWGNames.Instance;

        #region variables
        
        // Flag = true to output PET as derived variables
        public bool FLPrintET = false;
           

        // Variables used to calculate MIN and MAX temperature and RAD with pre-set Corr and AutoCorr properties 2 (pairs) at a time


        private bool HaveRandVal4Tem, HaveRandVal4Rad;
        private double tn1, tn2, t1, t2;
        private double rn, r;

        public String SiteName;
        public int StartYear;

        public double lat, lon, alt, CO2 = WGConsts.BSCO2;
        public int   FirstYear, LastYear;

        // if the flag = true, then the variable is present
        public bool FlagRAIN, FlagTEM, FlagRAD;

        // Climatic parameter for each of 12 months
        public SEmpirical[] WetS, DryS;
        public SEmpirical[] Pre;
        public SEmpirical[]  MaxWet, MinWet, MaxDry, MinDry;
        double MINRes, MAXRes, RADRes;
        public SEmpirical[] WetR, DryR;
        double[] CorrMinMax, AutoMin, AutoMax, AutoRad;



        #endregion

        #region Implemented Methods

        /// <summary> The mix() initialises this with A1 and A2 with weights p1 and p2. IMPORTANT: p1+p2=1 </summary>
        public void mix(WGP A1, double p1, WGP A2, double p2)
        {
            int m;

            // Check if A1 and A2 contains all variable

            if (!(A1.FlagRAD && A1.FlagRAIN && A1.FlagTEM && A2.FlagRAD && A2.FlagRAIN && A2.FlagTEM))
                throw new Exception("Can not mix WGP-files");
            
            // If p1 = 1 (or p2 = 1), then init(A1) (or init(A2)), but keep original site name

            string OriginalSName = SiteName;

            if (LWGFunctions.AreEqual(p1, 1.0))
            {
                this.init(A1);
                this.SiteName = OriginalSName;

                return;
            }

            if (LWGFunctions.AreEqual(p2, 1.0))
            {
                this.init(A2);
                this.SiteName = OriginalSName;
                return;
            }

            // Important! The WGP-this site name, lat and lon should be defined
            // before this mix procedure; alt is calculated as average of A1 and A2

            // Set up flags
            FlagRAD = FlagRAIN = FlagTEM = true;


            alt = p1 * A1.alt + p2 * A2.alt;
            FirstYear = (int)(p1 * A1.FirstYear + p2 * A2.FirstYear);
            LastYear = (int)(p1 * A1.LastYear + p2 * A2.LastYear);


            // Mix se-Ds   and corr parameters

            for (m = 0; m < 12; ++m)
            {
                this.WetS[m].mix(A1.WetS[m], p1, A2.WetS[m], p2);
                this.DryS[m].mix(A1.DryS[m], p1, A2.DryS[m], p2);
                this.Pre[m].mix(A1.Pre[m], p1, A2.Pre[m], p2);
                this.MaxWet[m].mix(A1.MaxWet[m], p1, A2.MaxWet[m], p2);
                this.MinWet[m].mix(A1.MinWet[m], p1, A2.MinWet[m], p2);
                this.MaxDry[m].mix(A1.MaxDry[m], p1, A2.MaxDry[m], p2);
                this.MinDry[m].mix(A1.MinDry[m], p1, A2.MinDry[m], p2);
                this.WetR[m].mix(A1.WetR[m], p1, A2.WetR[m], p2);
                this.DryR[m].mix(A1.DryR[m], p1, A2.DryR[m], p2);

                this.CorrMinMax[m] = p1 * A1.CorrMinMax[m] + p2 * A2.CorrMinMax[m];
                this.AutoMin[m] = p1 * A1.AutoMin[m] + p2 * A2.AutoMin[m];
                this.AutoMax[m] = p1 * A1.AutoMax[m] + p2 * A2.AutoMax[m];
                this.AutoRad[m] = p1 * A1.AutoRad[m] + p2 * A2.AutoRad[m];
            }
        }

        /// <summary>  Save site parametrs in wgx-file, ParamFile</summary>
        /// <param name="ParamFile">Path to wgx-file</param>
        public void save(String ParamFile)
        {
            int i;

            StringBuilder str = new StringBuilder();


            // Write site name, lat, long and alt to ParamFile
  //          if (File.Exists(ParamFile)) File.Delete(ParamFile);

            str.AppendLine("[VERSION]" + Environment.NewLine + wgn.LarswgVersion);
            str.AppendLine("[NAME]" + Environment.NewLine + SiteName);
            str.AppendLine("[LAT, LON and ALT]" + Environment.NewLine + String.Format("{0:0.00}\t{1:0.00}\t{2:0.00}", lat, lon, alt));
            str.AppendLine("[CO2]" + Environment.NewLine + String.Format("{0:0.0}", CO2));

            str.AppendLine("[YEARS]" + Environment.NewLine + String.Format("{0:0}\t{1:0}", FirstYear, LastYear));

            // Save DRY/WET series  in ParamFile

            str.AppendLine("[SERIES WET]");
            for (i = 0; i < 12; ++i) str.Append(WetS[i].saveToString());

            str.AppendLine("[SERIES DRY]");
            for (i = 0; i < 12; ++i) str.Append(DryS[i].saveToString());

            // Save RAIN

            str.AppendLine("[RAIN]");
            for (i = 0; i < 12; ++i) str.Append(Pre[i].saveToString());

            // Save MAX and MIN

            str.AppendLine("[MAX WET]");
            for (i = 0; i < 12; ++i) str.Append(MaxWet[i].saveToString());
            str.AppendLine("[MAX DRY]");
            for (i = 0; i < 12; ++i) str.Append(MaxDry[i].saveToString());
            str.AppendLine("[MIN WET]");
            for (i = 0; i < 12; ++i) str.Append(MinWet[i].saveToString());
            str.AppendLine("[MIN DRY]");
            for (i = 0; i < 12; ++i) str.Append(MinDry[i].saveToString());

            // Write tem & rad auto-correlation coefficient

 
            str.AppendLine("[CORRELATION MIN.MAX]");
            for (i = 0; i < 12; ++i) str.Append(String.Format("{0:0.000}"+"\t", CorrMinMax[i]));

            str.AppendLine(Environment.NewLine+"[AUTOCORR MIN]");
            for (i = 0; i < 12; ++i) str.Append(String.Format("{0:0.000}"+"\t", AutoMin[i]));

            str.AppendLine(Environment.NewLine+"[AUTOCORR MAX]");
            for (i = 0; i < 12; ++i) str.Append(String.Format("{0:0.000}" + "\t", AutoMax[i]));

            str.AppendLine(Environment.NewLine+"[AUTOCORR RAD]");
            for (i = 0; i < 12; ++i) str.Append(String.Format("{0:0.000}" + "\t", AutoRad[i]));

            LWGFunctions.AppendLineToFile(str.ToString(), ParamFile);

            // Write empirical distribution for daily radiation for WET and DRY

            str.AppendLine(Environment.NewLine + "[RAD WET]");
            for (i = 0; i < 12; ++i) str.Append(WetR[i].saveToString());

            str.AppendLine("[RAD DRY]");
            for (i = 0; i < 12; ++i) str.Append(DryR[i].saveToString());

            str.AppendLine("END");

            LWGFunctions.WriteToFile(str.ToString(), ParamFile);

        }

        /// <summary> Set residuals to 0 </summary>
        void SetResiduals()
        {
            MINRes = MAXRes = RADRes = 0;
        }

        #endregion

        #region Constractors
        /// <summary> Default constructor </summary>
        public WGP()
        {
            init();
        }

        public WGP(List<String> fileData)
        {
            init(fileData);
        }

        public WGP(String ParamFile)
        {
            init(ParamFile);
        }

        public WGP(WGP WG, Scenario SC)
        {
           init(WG, SC); 
        }

        public WGP(WGP WG)
        {
            init(WG);
        }
 
        #endregion

        #region WGP init() methods

        public void init()
        {
            StartYear = 0;
            WetS = new SEmpirical[12];
            DryS = new SEmpirical[12];
            Pre = new SEmpirical[12];
            MaxWet = new SEmpirical[12];
            MinWet = new SEmpirical[12];
            MaxDry = new SEmpirical[12];
            MinDry = new SEmpirical[12];
            WetR = new SEmpirical[12];
            DryR = new SEmpirical[12];
            CorrMinMax = new double[12];
            AutoMin = new double[12];
            AutoMax = new double[12];
            AutoRad = new double[12];

            for (int i = 0; i < 12; ++i)
            {
                WetS[i] = new SEmpirical();
                DryS[i] = new SEmpirical();
                Pre[i] = new SEmpirical();
                MaxWet[i] = new SEmpirical();
                MinWet[i] = new SEmpirical();
                MaxDry[i] = new SEmpirical();
                MinDry[i] = new SEmpirical();
                WetR[i] = new SEmpirical();
                DryR[i] = new SEmpirical();
            }


        }


        /// <summary>
        ///This will create WGP instance which correspond to the WG site and the SC scenario
        /// Depending on changes in wet/dry spells monthly parameters for rainfall,
        /// temperature and radiation will be recalculated
        /// </summary>
        public void init(WGP WG, Scenario SC)
        {
            int m;
              init();

            // Adjust sceanrio parameters for WG site
            SC.adjust(WG);

            // Copy WG parameters into "this"
            this.init(WG);
            
            // Use CO2 defined in SC
            this.CO2 = SC.FutureCO2;

            // Set up a name (adjusted sce name includes site and sce name
            this.SiteName = SC.Name;

            // Change "this" WGP parameters according to scenario changes

            if(!WG.FlagRAIN) throw new Exception("Rain is not present in WG file");
            for(m=0;m<12;++m) 
            {
                Pre[m].AdjustML(SC.drain[m]);
                DryS[m].AdjustML(SC.dry[m]);
                WetS[m].AdjustML(SC.wet[m]);
            }

            if (WG.FlagRAD)
            {
                for (m = 0; m < 12; ++m)
                {
                    WetR[m].AdjustML(SC.rad[m]);
                    DryR[m].AdjustML(SC.rad[m]);
                }

            }
 
            if (WG.FlagTEM)
            {
                for (m = 0; m < 12; ++m)
                {
                    MaxWet[m].AdjustAD(SC.tmax[m]);
                    MinWet[m].AdjustAD(SC.tmin[m]);
                    MaxDry[m].AdjustAD(SC.tmax[m]);
                    MinDry[m].AdjustAD(SC.tmin[m]);

                    MaxWet[m].AdjustSD(SC.tsd[m]);
                    MinWet[m].AdjustSD(SC.tsd[m]);
                    MaxDry[m].AdjustSD(SC.tsd[m]);
                    MinDry[m].AdjustSD(SC.tsd[m]);
                }
 
            }
       }


        /// <summary>Initialize WGP from a wgx-file ParamFile as a list of strings fileData</summary>
        public void init(List<String> fileData)
        {
            int m, i, k;
            double[] a = new double[4];
            double[] b = new double[4];

            String tmpStr;
            init();

            FlagTEM = FlagRAIN = FlagRAD = false;
            MINRes = MAXRes = RADRes = 0;


            // Find [VERSION] entry and read it
            tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[VERSION]");
            if ( !Global.CorrectVersion(tmpStr) ) throw new Exception("Version of wgx- parameter file is incorrect. Re-run analysis");

            // Find [NAME] entry and read it

            SiteName = LWGFunctions.ReadStrFmSection(fileData, "[NAME]");

            // Find [LAT, LON and ALT] entry and read it

            tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[LAT, LON and ALT]");
            List<string> values = tmpStr.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            lat = LWGFunctions.ConvertToDouble(values[0]);
            lon = LWGFunctions.ConvertToDouble(values[1]);
            alt = LWGFunctions.ConvertToDouble(values[2]);

            tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[CO2]");
            if (tmpStr != null) CO2 = LWGFunctions.ConvertToDouble(tmpStr);

            // Find [YEARS] entry and read it

            tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[YEARS]");
            values = tmpStr.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            FirstYear = Convert.ToInt32(values[0]);
            LastYear = Convert.ToInt32(values[1]);

            // We assume that precipitation is always available
            // Read from [SERIES WET] 

            k = 1 + LWGFunctions.FindTag(fileData, "[SERIES WET]");
            for (m = 0; m < 12; ++m) {WetS[m].read(fileData, k); k = WetS[m].empty() ? k + 2:k + 3;}

            // Read from [SERIES DRY] 
            k = 1 + LWGFunctions.FindTag(fileData, "[SERIES DRY]");
            for (m = 0; m < 12; ++m) { DryS[m].read(fileData, k); k = DryS[m].empty() ? k + 2 : k + 3; }


            // Read  from [RAIN]
            k = 1 + LWGFunctions.FindTag(fileData, "[RAIN]");
            for (m = 0; m < 12; ++m) { Pre[m].read(fileData, k); k = Pre[m].empty() ? k + 2 : k + 3; }

            FlagRAIN = true;

            // The MAX and MIN can be missing
            // We assume order MaxWet->MaxDry->MinWet->MinDry

            if ((k = 1 + LWGFunctions.FindTag(fileData, "[MAX WET]")) > 1)
            {
                for (m = 0; m < 12; ++m) { MaxWet[m].read(fileData, k); k = MaxWet[m].empty() ? k + 2 : k + 3; }
                k = 1 + LWGFunctions.FindTag(fileData, "[MAX DRY]");
                for (m = 0; m < 12; ++m) { MaxDry[m].read(fileData, k); k = MaxDry[m].empty() ? k + 2 : k + 3; }
                k = 1 + LWGFunctions.FindTag(fileData, "[MIN WET]");
                for (m = 0; m < 12; ++m) { MinWet[m].read(fileData, k); k = MinWet[m].empty() ? k + 2 : k + 3; }
                k = 1 + LWGFunctions.FindTag(fileData, "[MIN DRY]");
                for (m = 0; m < 12; ++m) { MinDry[m].read(fileData, k); k = MinDry[m].empty() ? k + 2 : k + 3; }

                FlagTEM = true;
            }

            // Read from [WET RAD] 

            if ((k = 1 + LWGFunctions.FindTag(fileData, "[RAD WET]")) > 1)
            {
                for (m = 0; m < 12; ++m) { WetR[m].read(fileData, k); k = WetR[m].empty() ? k + 2 : k + 3; }
                k = 1 + LWGFunctions.FindTag(fileData, "[RAD DRY]");
                for (m = 0; m < 12; ++m) { DryR[m].read(fileData, k); k = DryR[m].empty() ? k + 2 : k + 3; }

                FlagRAD = true;
            }

            // Find [AUTOCORR MIN] entry and read it
            // Start from the beginning of the file

            if (FlagTEM)
            {
                tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[CORRELATION MIN.MAX]");
                values = tmpStr.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                for (i = 0; i < 12; ++i) CorrMinMax[i] = LWGFunctions.ConvertToDouble(values[i]);

                tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[AUTOCORR MIN]");
                values = tmpStr.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                for (i = 0; i < 12; ++i) AutoMin[i] = LWGFunctions.ConvertToDouble(values[i]);

                tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[AUTOCORR MAX]");
                values = tmpStr.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                for (i = 0; i < 12; ++i) AutoMax[i] = LWGFunctions.ConvertToDouble(values[i]);
            }

            // Find [AUTO RAD] entry and read it
            if (FlagRAD)
            {
                tmpStr = LWGFunctions.ReadStrFmSection(fileData, "[AUTOCORR RAD]");
                values = tmpStr.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                for (i = 0; i < 12; ++i) AutoRad[i] = LWGFunctions.ConvertToDouble(values[i]);

            }
        }

        /// <summary>Initialize WGP from a wgx-file ParamFile</summary>
        public void init(String paramFile)
        {
            List<String> fileData;
            init();

            fileData = LWGFunctions.ReadFileToStringList(paramFile);
            init(fileData);
        }

        /// <summary>Initiate this from WGP X </summary>
        public void init(WGP X)
        {
            init();
            SiteName = X.SiteName;
            lat = X.lat;
            lon = X.lon;
            alt = X.alt;
            CO2 = X.CO2;
            FirstYear = X.FirstYear;
            LastYear = X.LastYear;
            MINRes = MAXRes = RADRes = 0;
            FlagRAIN = X.FlagRAIN;
            FlagTEM = X.FlagTEM;
            FlagRAD = X.FlagRAD;
            StartYear = X.StartYear;


            for (int m = 0; m < 12; ++m)
            {
                WetS[m].copy(X.WetS[m]);
                DryS[m].copy(X.DryS[m]);
                Pre[m].copy(X.Pre[m]);
                MaxWet[m].copy(X.MaxWet[m]);
                MinWet[m].copy(X.MinWet[m]);
                MaxDry[m].copy(X.MaxDry[m]);
                MinDry[m].copy(X.MinDry[m]);
                WetR[m].copy(X.WetR[m]);
                DryR[m].copy(X.DryR[m]);

                CorrMinMax[m] = X.CorrMinMax[m];
                AutoMin[m] = X.AutoMin[m];
                AutoMax[m] = X.AutoMax[m];
                AutoRad[m] = X.AutoRad[m];
            }
        }

        public void init(String Site, double xlon, double xlat, double xalt)
        {
            init();
            SiteName = Site;
            lon = xlon;
            lat = xlat;
            alt = xalt;
        }
        /*
                void setSiteName(String Name)
                {}
        */      
        #endregion

        #region Utility functions
        
        /// <summary>Adjust probability to minimize diff between interpolated and obs means of se-Ds</summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="k1">Mnth k1 is between k2 and k3</param>
       /// <param name="VRB">Variable, e.g. RAIN</param>
        /// <param name="STATUS">Status of the day</param>
        void AdjustProbability(out double q1, out double q2, double p1, double p2, int k1, int k2, int k3, int VAR, int STATUS)
        // TODO: understand out q1 and p1, because q1 = p1
        {
            bool mx;
            double p, d12, d31;
            double  alfa = 4;
            double TemCV = 0.25, RainCV = 1, RadCV = 0.25;
            double RainRCV = 0.2, RadRCV = 0.2, meank1;


            //SEMA underdispersion
/*
            q1 = p1;
            q2 = p2;
            return; 
*/
            // END SEMA


            // Initially do not mix
            mx = false;
           


            if(VAR==WGConsts.RAIN)
            {
              if(!Pre[k1].empty() && !Pre[k2].empty() && !Pre[k3].empty())
              {
                   // All Pre[] are not empty, proceed normally

                   d12 = Pre[k1].mean(VAR)-Pre[k2].mean(VAR);
                   d31 = Pre[k3].mean(VAR)-Pre[k1].mean(VAR);
                   meank1 = Pre[k1].mean(VAR);
                   if(d12*d31 > 0)
                   {
                       alfa = -1+Math.Abs(d12-d31)/(4.0*Math.Min(RainCV,RainRCV*meank1));
                       if(alfa < 1) alfa = 1.01;
                       if(alfa > 4) alfa = 4.0;
                       mx = true;
                   }
               }
            }

            // we do not adjust probabilities for Series
            // if (VAR == WGConsts.SERIES) return;
            
            if(VAR == WGConsts.MAX)
            {
                // If k1 is a maximum/minimum, we mix with alfa = 4, because we calculate averages based on 15 days
                mx = true;
                alfa = 4;

                if(STATUS == WGConsts.WET)
                {
                    if(!MaxWet[k1].empty() && !MaxWet[k2].empty() && !MaxWet[k3].empty())
                    {
                        // All MaxWet[] are not empty, proceed normally
                        d12 = MaxWet[k1].mean(VAR)-MaxWet[k2].mean(VAR);
                        d31 = MaxWet[k3].mean(VAR)-MaxWet[k1].mean(VAR);
                        if(d12*d31 > 0) // k1 is not maximum/minimum
                        {
                            alfa = -1+Math.Abs(d12-d31)/(4.0*TemCV);
                            if(alfa < 1) alfa = 1.01;
                            if(alfa > 4) alfa = 4.0;
                        }
                    }
                }
                else
                {
                    if(!MaxDry[k1].empty() && !MaxDry[k2].empty() && !MaxDry[k3].empty())
                    {
                        d12 = MaxDry[k1].mean(VAR)-MaxDry[k2].mean(VAR);
                        d31 = MaxDry[k3].mean(VAR)-MaxDry[k1].mean(VAR);
                        if(d12*d31 > 0)
                        {
                            alfa = -1+Math.Abs(d12-d31)/(4.0*TemCV);
                            if(alfa < 1) alfa = 1.01;
                            if(alfa > 4) alfa = 4.0;
                         }
                    }
                }
            }

            if(VAR == WGConsts.MIN)
            {

               // If k1 is a maximum we mix with alfa = 4, because we calculate averages based on 15 days
               mx = true;
               alfa = 4;

               if(STATUS == WGConsts.WET)
               {
                   if(!MinWet[k1].empty() && !MinWet[k2].empty() && !MinWet[k3].empty())
                   {
                        d12 = MinWet[k1].mean(VAR)-MinWet[k2].mean(VAR);
                        d31 = MinWet[k3].mean(VAR)-MinWet[k1].mean(VAR);
                        if(d12*d31 > 0)
                        {
                           alfa = -1+Math.Abs(d12-d31)/(4.0*TemCV);
                           if(alfa < 1) alfa = 1.01;
                           if(alfa > 4) alfa = 4.0;
                        }
                   }
               }
               else
               {
                    if(!MinDry[k1].empty() && !MinDry[k2].empty() && !MinDry[k3].empty()){
                        d12 = MinDry[k1].mean(VAR)-MinDry[k2].mean(VAR);
                        d31 = MinDry[k3].mean(VAR)-MinDry[k1].mean(VAR);
                         if(d12*d31 > 0){
                           alfa = -1+Math.Abs(d12-d31)/(4.0*TemCV);
                           if(alfa < 1) alfa = 1.01;
                           if(alfa > 4) alfa = 4.0;
                       }
                    }
               }
            }

            if(VAR == WGConsts.RAD)
            {
               mx = true;
               alfa = 4;

               if(STATUS == WGConsts.WET)
               {
                   if(!WetR[k1].empty() && !WetR[k2].empty() && !WetR[k3].empty())
                   {
                     d12 = WetR[k1].mean(VAR)-WetR[k2].mean(VAR);
                     d31 = WetR[k3].mean(VAR)-WetR[k1].mean(VAR);
                     meank1 = WetR[k1].mean(VAR);
                     if(d12*d31 > 0)
                     {
                        alfa = -1+Math.Abs(d12-d31)/(4.0*Math.Min(RadCV,RadRCV*meank1));
                        if(alfa < 1) alfa = 1.01;
                        if(alfa > 4) alfa = 4.0;
                     }
                   }
               }
               else
               {
                   if(!DryR[k1].empty() && !DryR[k2].empty() && !DryR[k3].empty()){
                        d12 = DryR[k1].mean(VAR)-DryR[k2].mean(VAR);
                        d31 = DryR[k3].mean(VAR)-DryR[k1].mean(VAR);
                        meank1 = DryR[k1].mean(VAR);
                        if(d12*d31 > 0){
                           alfa = -1+Math.Abs(d12-d31)/(4.0*Math.Min(RadCV,RadRCV*meank1));
                           if(alfa < 1) alfa = 1.01;
                           if(alfa > 4) alfa = 4.0;
                       }
                   }
               }    
            }

            // Adjust probabilites, note it is always p1 > 0.5
            if(mx)
            {
               if (LWGFunctions.AreEqual(p1, 1.0))
                {
                    p2=1-p1;
                    q1 = p1;
                    q2 = p2;
                    return;
                }

                // Make sure that p1 is between 0.5 and 1.0
                p = p1;

                if(p < 0.49 || p > 1.01) throw new Exception("p < 0.5 or p > 1.0");
                if(p < 0.5) p = 0.50;
                if(p > 1.0) p = 1.00;

                // sema 22 Nov 2011        if(p > 0.4999 && p <= 1.0) *p1 = 1-pow(2., alfa-1)*pow(1-p,alfa);
                p1 = 1-Math.Pow(2.0, alfa-1)*Math.Pow(1-p,alfa);
                p2=1-p1;

            }
            else
            {
                // Do not mix because k1 is a maximum  for RAIN or one of k2 or k3 is empty
                // for Tem and Rad when k1 is a maximum we mix with alfa=4
                p1 = 1; p2 = 0;

            }

            q1 = p1;
            q2 = p2;
  
        }

        // void AdjustTem(float[] ObsMax, float[] ObsMin) {}
        // void AdjustRain(float[] ObsMean) {}
        // void AdjustRad(float[] ObsMean) {}
        #endregion

        #region Generate daily weather

        /// <summary>Generate daily weather for NYears in OutDir directory</summary>
        public void Generate(int NYears, int Seed, String OutDir)
        {

            String OutDataFile, OutStFile;

            StartYear = 0;
            OutDataFile = SiteName + "WG.dat";
            OutStFile = OutDir + SiteName + "WG.st";
            
            // Creat ST file
            CreateSTFile(OutStFile);

            Generate(NYears, Seed, OutDir, OutDataFile, false);

        }


        /// <summary>Generate daily weather for NYears in OutDir directory, do not initialise Frand if Seed < 0 </summary>
        public void Generate(int NYears, int Seed, String OutDir, String OutFile, bool FLAppend)
        {

            
            int YearCount,  day, SERIA, s, i; // This allows to create files with years such 2050, 2051...
            
            String OutDataFile;
            int  year;

            // Randomize a random generator with the Seed   and initialise HaveRandVal4Tem

          // Sema 2021 LWGFunctions.FrandInit(Seed);

            if(Seed > 0) LWGFunctions.FrandInit(Seed);

            HaveRandVal4Tem = false;
            HaveRandVal4Rad = false;
            

            // Create OutDir of it does not exist
            if (!Directory.Exists(OutDir)) Directory.CreateDirectory(OutDir);

            // Create a name for output file

            StringBuilder str = new StringBuilder();

            OutDataFile = OutDir + OutFile;
            
            // Do weather daily for YEAR years 

            YearCount =1;
            day = 1;

            // we start a year with WET or DRY serie
	        if(LWGFunctions.Frand() < 0.5) SERIA = WGConsts.WET;  else SERIA = WGConsts.DRY;

            // Each year contains 365 days, no leap years

            while(YearCount <= NYears)
            {

                year = StartYear+YearCount;

	            switch(SERIA)
                {
	                case WGConsts.WET:
                        s = WetSpell(day);
                        for(i=0;(i<s)&&(YearCount<=NYears);++i)
                        {
                            str.AppendLine(DailyOutput(year,day,SERIA)); 
                            ++day;
                            // To account for the leap year
                            // if((IsLeapYear(year) && day == 367) || (!IsLeapYear(year)&&day == 366 ))
                            // No leap year in a standard version
                            if(day == 366 ) {day = 1; ++YearCount; year = StartYear+YearCount;};
		                }
                        SERIA = WGConsts.DRY;
		                break;

	                case WGConsts.DRY:
		                s = DrySpell(day);


                        for(i=0;(i<s)&&(YearCount<=NYears);++i)
                        {
                             str.AppendLine(DailyOutput(year,day,SERIA)); 
                            ++day;
                            //  if((IsLeapYear(year) && day == 367) || (!IsLeapYear(year)&&day == 366 ))
                            // No leap year in a standard version
                            if(day == 366 ) {day = 1; ++YearCount;year = StartYear+YearCount;};
		                }
                        SERIA = WGConsts.WET;
		                break;
	             }

            }

            // if data file exsit, LARSWG will overwrite or append depending on FLAppend value

            if(FLAppend) LWGFunctions.AppendToFile(str.ToString(), OutDataFile);
            else LWGFunctions.WriteToFile(str.ToString(), OutDataFile);

        }

        /// <summary> Ganerate 1 line of daily output </summary>
        string DailyOutput(int year, int day, int SERIA)
        {
            double Tmean, MinT, MaxT, Rain, Rad, VP, WIND, ETPT, ETPM;
            int OutputFlag;

            Tmean = MinT = MaxT = Rain = Rad = VP = WIND = ETPT = ETPM = -99.0;

            // we assume that vp = HVAPP(tmin) saturated at min temperature and wind = 260 km/day. For Jerry Knox and Tim Hess

            // Precipiataion, mm
            if (FlagRAIN)
            {
                if (SERIA == WGConsts.WET)
                {
                    Rain = Rainfall(day);
                    if (0 < Rain && Rain < WGConsts.MINRAIN) Rain = WGConsts.MINRAIN;
                }
                else Rain = 0;
            }

            // Temperature, C
            if (FlagTEM) MinMax(day, SERIA, out MinT, out MaxT);

            // Radiation,  Mj/m2
            if (FlagRAD) Rad = Radiation(day, SERIA);

            //set up output format 0 for LARS-WG, 1 for DAISY
            OutputFlag = 0;

            StringBuilder str = new StringBuilder();

            switch (OutputFlag)
            {

                case 0: // SIRIUS Wheat Format

                    str.Append(string.Format("{0}\t{1}\t", year, day));
                    if (FlagTEM) str.Append(string.Format("{0:0.0}\t{1:0.0}\t", MinT, MaxT));
                    if (FlagRAIN) str.Append(string.Format("{0:0.0}\t", Rain));
                    if (FlagRAD) str.Append(string.Format("{0:0.0}\t", Rad));
                    

                    

                    if (FLPrintET && FlagRAD && FlagTEM)
                    {
                        Tmean = 0.5 * (MaxT + MinT);
                        WIND = 260;
                        VP = LWGFunctions.HVAPP(MinT);
                        ETPM = LWGFunctions.PenmanReduced(Rad, Tmean, MinT, 1.5);
                        ETPT = LWGFunctions.PriestleyTaylorET(Rad, Tmean, 1.5);
                        // output only ETPM
                        str.Append(string.Format("{0:0.0}\t", ETPM));
                        //str.Append(string.Format("{0:0.0}\t{1:0.0}\t{2:0.0}\t{3:0.0}\t", VP,WIND,ETPM,ETPT));
                    }
                    break;

                case 1: // DAISY form 3 Oct 2010
                    // Year   Month   Day   GlobRad   AirTemp   Precip
                    //  year   month   mday   W/m^2      dgC      mm/d
                    //  1965   1   1    12.6     0.1     1.9
                    // Mj/m2*day =  [W/m2]*(24*3600)/1000000
                    /*
                                        month = LWGFunctions.Day2M(day);
                                        dom = day - LWGFunctions.M2FDayNoLY(month)+1;
                                        out->precision(0);
                                        *out << "\t"<< year<< "\t" << month+1 << "\t" << dom;
                                        out->precision(1);
                                        if(FlagRAD) *out<<"\t"<<Rad*(1000000./(24*3600));
                                        if(FlagTEM) *out <<"\t"<< 0.5*(MinT+MaxT);
                                        if(FlagRAIN) *out<<"\t"<<Rain;
                     */
                    break;

            }

            return str.ToString();

        }

        /// <summary> To generate precipitation for Jday, we mixed two se-Ds for months closest to Jday </summary>
        /// <param name="Jday">Jday - day of the year</param>
        /// <returns></returns>
        public double Rainfall(int Jday)
        {
            double rain;
            int k1, k2, k3;
            double p1, p2;
            SEmpirical RainMix = new SEmpirical();

            // If Pre[] is empty, then return rain = 0;

            if (Pre[LWGFunctions.Day2M(Jday)].empty()) return 0.0;

            // Pre[] is not empty, proceed normally

            LWGFunctions.SelectMonth4Mix(Jday, out k1, out p1, out k2, out k3);
            p2 = 1 - p1;

           AdjustProbability(out p1, out p2, p1, p2, k1, k2, k3, WGConsts.RAIN, WGConsts.WET);

            RainMix.mix(Pre[k1], p1, Pre[k2], p2);

            if (RainMix.empty()) rain = 0; else rain = RainMix.Value(true);

            if (rain < 0) rain = 0;

            return rain;
        }

        /// <summary> Return dry spell lenght for Jday </summary>
        /// <param name="day">Jday - day of year</param>
        public int DrySpell(int Jday)
        {
            int s, m;

            SEmpirical SpellMix = new SEmpirical();

            m = LWGFunctions.Day2M(Jday);

            // Use distribution for the month without mixing

            if (!DryS[m].empty())
            {
                s = (int)(0.5 + DryS[m].Value(false));
                if (s < 1) s = 1;
            }
            else
            {   // DryS is empty, check if Pre[] is empty return s = 0 (i.e. move to WetS)
                s = !Pre[m].empty() ? 0 : 1;
            }

            return s;
        }

        /// <summary>  Returns wet spell lenght for Jday </summary>
        /// <param name="Jday">Jday - day of year</param>
        public int WetSpell(int Jday)
        {
            int s, m;
            SEmpirical SpellMix = new SEmpirical();

            m = LWGFunctions.Day2M(Jday);

            if (!WetS[m].empty())
            {
                s = (int)(0.5 + WetS[m].Value(false));
                if (s < 1) s = 1;
            }
            else
            {   // WetS is empty, check if Pre[] is empty return s = 0 (i.e. move to DryS)
                s = !Pre[m].empty() ? 1 : 0;
            }

            return s;
        }

        /// <summary> Returns MIN and MAX temperatures for Jday accounting for DRY/WET status </summary>
        public void MinMax(int Jday, int DayStatus, out double Min, out double Max)
        {

            double xMean; 
            int k1, k2, k3, month;
            double p1, p2, fp1, fp2, rmin, rmax;
            SEmpirical MaxMix = new SEmpirical();
            SEmpirical MinMix = new SEmpirical();


            // Check if temperature is missing, return missing values
            if (!FlagTEM)
            {
                Min = WGConsts.MissingValue;
                Max = WGConsts.MissingValue;
                return;
            }

            // sema July 2008 For each day Jday we select 3 months k1, k2 and k3, which we mixed with
            // probability p1 and p2; k1 is between k2 and k3

            LWGFunctions.SelectMonth4Mix(Jday, out k1, out fp1, out k2, out k3);
            fp2 = 1 - fp1;

            // Compute two uniformly distributed numbers cross-corr with CorrMinMax[] and autocorr with AutoMax[]
            month = LWGFunctions.Day2M(Jday);
            CorrTemp(CorrMinMax[month], AutoMin[month], AutoMax[month], out rmin, out rmax);

           /* //SEMA underdispersion

            Min = Max = 0;

            switch (DayStatus)
            {
                case WGConsts.WET:

                    Max = MaxWet[month].Value(false);
                    Min = MinWet[month].Value(false);
                    break;

                case WGConsts.DRY:

                    Max = MaxDry[month].Value(false);
                    Min = MinDry[month].Value(false);
                    break;
            }

            return;

            */ // END SEMA

                    switch (DayStatus)
            {

                case WGConsts.WET:

                    if (!MaxWet[month].empty() && !MinWet[month].empty())
                    {
                        // TemWet[] is not empty, proceed normally

                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2,p1,p2, k1, k2, k3, WGConsts.MAX, WGConsts.WET);
                        MaxMix.mix(MaxWet[k1], p1, MaxWet[k2], p2);
                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2, p1,p2, k1, k2, k3, WGConsts.MIN, WGConsts.WET);
                        MinMix.mix(MinWet[k1], p1, MinWet[k2], p2);

                    }
                    else
                    {
                        // TemWet[] is empty, use TemDry[] instead

                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2, p1,p2,k1, k2, k3, WGConsts.MAX, WGConsts.DRY);
 
                        MaxMix.mix(MaxDry[k1], p1, MaxDry[k2], p2);
                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2,p1,p2, k1, k2, k3, WGConsts.MIN, WGConsts.DRY);
                        MinMix.mix(MinDry[k1], p1, MinDry[k2], p2);
                    }
                    break;

                case WGConsts.DRY:
                    if (!MaxDry[month].empty() && !MinDry[month].empty())
                    {
                        // TemDry[] is not empty, proceed normaly

                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2,p1,p2, k1, k2, k3, WGConsts.MAX, WGConsts.DRY);
                        MaxMix.mix(MaxDry[k1], p1, MaxDry[k2], p2);
                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2,p1,p2, k1, k2, k3, WGConsts.MIN, WGConsts.DRY);
                        MinMix.mix(MinDry[k1], p1, MinDry[k2], p2);
                    }
                    else
                    {
                        // TemDry[] is empty, use TemWet[] instead

                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2, p1, p2, k1, k2, k3, WGConsts.MAX, WGConsts.WET);
                        MaxMix.mix(MaxWet[k1], p1, MaxWet[k2], p2);
                        p1 = fp1; p2 = fp2;
                        AdjustProbability(out p1, out p2, p1, p2, k1, k2, k3, WGConsts.MIN, WGConsts.WET);
                        MinMix.mix(MinWet[k1], p1, MinWet[k2], p2);
                    };
                    break;
            };

            //  SEMA TODO Correlation leads to more dense distribution. We will generate temperature without corr, aoutocorr    
            //  Max = MaxMix.Value(false, rmax);
            //  Min = MinMix.Value(false, rmin);

            //SEMA underdispersion

            Max = MaxMix.Value(false);
            Min = MinMix.Value(false);

            //END SEMA


            if (Min > Max)
            {
                xMean = 0.5 * (Min + Max);
                Min = xMean - 1.0;
                Max = xMean + 1.0;
            }

        }

        /// <summary> Generate solar radiation  </summary>
        /// <param name="Jday">day of year</param>
        /// <param name="SERIA">WET or DRY</param>
        /// <returns>daily radiation, Mj/m2 per day</returns>
        public double Radiation(int Jday, int SERIA)
        {
            double xrad, rad;
            int k1, k2, k3, month;
            double p1, p2, xp1, xp2;
            SEmpirical RadMix = new SEmpirical();

            // Check if radiation is missing
            if (!FlagRAD) return (WGConsts.MissingValue);

            // sema July 2008 For each day Jday we select 3 months k1, k2 and k3, which we mixed with
            // probability p1 and p2; k1 is between k2 and k3

            LWGFunctions.SelectMonth4Mix(Jday, out k1, out p1, out k2, out k3);
            p2 = 1 - p1;
            month = LWGFunctions.Day2M(Jday);
            xrad = CorrRad(AutoRad[month]);

            // Jun 2006 Sema Sometimes (Iran) WetR is empty for several months, because of climate
            // or missing values. The solution is to model radiation using DryR
            // Sema May 2008: we asume that radiation is not correlated; we deal with the correlated
            // radation later

            switch (SERIA)
            {

                case WGConsts.WET:

                    if (!WetR[month].empty())
                    {
                        // WetR[] is not empty, proceed normaly
                        xp1 = p1; xp2 = p2;
                        AdjustProbability(out xp1, out xp2, p1, p2, k1, k2, k3, WGConsts.RAD, WGConsts.WET);
                        RadMix.mix(WetR[k1], xp1, WetR[k2], xp2);

                    }
                    else
                    {
                        // WetR[] is empty, use DryR[]
                        xp1 = p1; xp2 = p2;
                        AdjustProbability(out xp1, out xp2, p1, p2, k1, k2, k3, WGConsts.RAD, WGConsts.DRY);
                        RadMix.mix(DryR[k1], xp1, DryR[k2], xp2);
                    }
                    break;

                case WGConsts.DRY:
                    if (!DryR[month].empty())
                    {
                        // DryR[] is not empty, proceed normaly
                        xp1 = p1; xp2 = p2;
                        AdjustProbability(out xp1, out xp2, p1, p2, k1, k2, k3, WGConsts.RAD, WGConsts.DRY);
                        RadMix.mix(DryR[k1], xp1, DryR[k2], xp2);
                    }
                    else
                    {
                        // DryR[] is empty, use WetR[]
                        xp1 = p1; xp2 = p2;
                        AdjustProbability(out xp1, out xp2, p1, p2, k1, k2, k3, WGConsts.RAD, WGConsts.WET);
                        RadMix.mix(WetR[k1], xp1, WetR[k2], xp2);
                    }
                    break;
            };

            //      rad = RadMix.value(false);
            rad = RadMix.Value(false, xrad);

            // we do not need to check RAD, because we used observed SE-distribution for RAD
            // Check if radiation is in the interval [MinRad, MaxRad]

            // double minR, maxR;

            // LWGFunctions.Sun2Rad(Jday, lat,0,out minR, out maxR);

            // if(rad < minR)	 return(minR);
            // if(rad > maxR)	 return(maxR);
            
            if (rad > 0) return (rad);
            
            return (0);
        }

        /// <summary> CorrRad generate x1 and xn1 which are correlated with Corr</summary>
        /// <param name="Corr"></param>
        /// <param name="rad"></param>
        double CorrRad(double Corr)
        {
            double RangeCorr, rad;

            if (!HaveRandVal4Rad)
            {
                // range and Corr/Auto are linked by the following equation
                // derived from the regression analysis of simulated data 10 June 2010
                // 0.1 -> 0.4 for radiation (selected for RR and Sevile

                RangeCorr = 0.8 * (1 - Corr) + 0.4;

                do
                {
                    r = LWGFunctions.Frand();
                    rn = LWGFunctions.Frand();

                } while (Math.Abs(r - rn) > RangeCorr);

                HaveRandVal4Rad = true;
                rad = r;
            }
            else
            {
                HaveRandVal4Rad = false;
                rad = rn;
            }

            return rad;
        }

        /// <summary> CorrTem generate two sets (x1, x2) and (xn1, xn2) for MIN and MAX temperatures
        /// which are correlated with Corr and autocorrelated with Auto
        /// </summary>
        public void CorrTemp(double Corr, double AutoMin, double AutoMax, out double rmin, out double rmax)
        {
            double RangeCorr, RangeAutoMin, RangeAutoMax;

            if (!HaveRandVal4Tem)
            {
                // range and Corr/Auto are linked by the following equation
                // derived from the regression analysis of simulated data 10 June 2010
                // For min&max correlation RangeCorr has been reduced (based on RR & Seville)

                RangeCorr = 0.7 * (1 - Corr) + 0.05;
                RangeAutoMin = 0.8 * (1 - AutoMin) + 0.1;
                RangeAutoMax = 0.8 * (1 - AutoMax) + 0.1;

                // generate new sets (x1, x2) and (xn1, xn2)
                do
                {
                    t1 = LWGFunctions.Frand();
                    t2 = LWGFunctions.Frand();
                    tn1 = LWGFunctions.Frand();
                    tn2 = LWGFunctions.Frand();

                } while (Math.Abs(t1 - t2) > RangeCorr || Math.Abs(t1 - tn1) > RangeAutoMin || Math.Abs(t2 - tn2) > RangeAutoMax);

                HaveRandVal4Tem = true;
                rmin = t1;
                rmax = t2;
            }
            else
            {   // we can sets of values generated during previous call
                rmin = tn1;
                rmax = tn2;
                HaveRandVal4Tem = false;
            }
        }

        /// <summary> Create st-file for generated daily weather </summary>
        /// <param name="OutDir">Full path to st-file</param>
        void CreateSTFile(String OutStFile)
        {
            // Open Site file to create names for WGFile and STAT File

            string WFile;

            WFile=SiteName+"WG.dat";

            StringBuilder str = new StringBuilder();

            str.Append("[SITE]" + Environment.NewLine + SiteName + "WG" + Environment.NewLine);
            str.Append("[LAT, LON and ALT]" + Environment.NewLine + string.Format("{0:0.00}\t{1:0.00}\t{2:0.00}", lat, lon, alt) + Environment.NewLine);
            str.Append("[CO2]" + Environment.NewLine + string.Format("{0:0.0}", CO2) + Environment.NewLine);
            str.Append("[WEATHER FILES]" + Environment.NewLine + WFile + Environment.NewLine);

            str.Append("[FORMAT]" + Environment.NewLine + "YEAR\tJDAY\t");
            if (FlagTEM) str.Append("MIN\tMAX\t");
            if(FlagRAIN) str.Append("RAIN\t");
            if(FlagRAD) str.Append("RAD\t");
           // output only ETPM
            if(FLPrintET && FlagRAD && FlagTEM) str.Append("ETPM");
            // if (FLPrintET && FlagRAD && FlagTEM) str.Append("VP\tWIND\tETPM\tETPT");
            str.Append(Environment.NewLine+"[END]"+Environment.NewLine);
            LWGFunctions.WriteToFile(str.ToString(), OutStFile);
        }
        
        #endregion
    }
}
