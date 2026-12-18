using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NUnit.Framework;

/* THis is an example of a scenario file
// LARS-WG7.0
// Climate scenario:  GFDL-ESM4[RR,ssp585,2041-2060]
//	Columns are:
//	[1]	month
//	[2]	relative change in monthly mean rainfall
//	[3]	relative change in duration of wet spell
//	[4]	relative change in duration of dry spell
//	[5]	absolute changes in monthly mean min temperature
//	[6]	absolute changes in monthly mean max temperature
//	[7]	relative changes in daily temperature variability
//	[8]	relative changes in mean monthly radiation
//
[VERSION]
LARS-WG7.0
[NAME]
GFDL-ESM4[RR,ssp585,2041-2060]
[BASELINE]
2000
[FUTURE]
2050
[FUTURECO2]
562.8
[GCM PREDICTIONS]
Jan	1.08	1.00	1.00	0.94	1.06	1.00	1.01
Feb	1.06	1.00	1.00	1.27	1.68	1.00	1.02
Mar	1.11	1.00	1.00	1.43	2.02	1.00	1.02
Apr	1.08	1.00	1.00	1.23	1.84	1.00	1.03
May	1.05	1.00	1.00	0.84	1.42	1.00	1.06
Jun	1.00	1.00	1.00	0.64	1.17	1.00	1.06
Jul	0.93	1.00	1.00	0.95	1.29	1.00	1.05
Aug	0.90	1.00	1.00	1.30	1.48	1.00	1.04
Sep	0.98	1.00	1.00	1.30	1.38	1.00	1.03
Oct	1.12	1.00	1.00	1.15	1.14	1.00	1.03
Nov	1.13	1.00	1.00	1.09	1.06	1.00	1.03
Dec	1.12	1.00	1.00	0.95	0.91	1.00	1.01
[END]

 */

namespace LARSWG
{
    /// <summary>Class to hold Scenario parameters </summary>
    public class Scenario
    {
        public String  Name;            // Scenario name
        public String Version;
        public int Baseline, Future;
        public double FutureCO2;

        public List<String> month = new List<string>
        {
            "Jan","Feb","Mar","Apr","May","Jun","Jul","Aug","Sep","Oct","Nov","Dec"
        }; 

           public LarsWGNames wgn = LarsWGNames.Instance;

        // Deltas calculated from GCM output
        public double[] 
            GCMmrain = new double[12],  // relative changes in monthly rain
            GCMwet = new double[12],	// relative changes in duration of wet series
            GCMdry = new double[12],	// relative changes in duration of dry series
            GCMmin = new double[12],	// absolute changes in min temperature
            GCMmax = new double[12],	// absolute changes in max temperature
            GCMtsd = new double[12],	// relative changes in temperature variability
            GCMrad = new double[12];    //relative changes in radiation mean

        // Deltas in the LARS-WG model parameters, which correspond to deltas predicted by GCMs

        public double[] 
            drain = new double[12],	// relative parameter changes in  daily rain
            wet = new double[12],	// relative parameter changes in duration of wet series
            dry = new double[12],	// relative parameter changes in duration of dry series
            tem = new double[12],   // not used
            tsd = new double[12],	// relative parameter changes in temperature variability
            tmax = new double[12],	// absolute parameter  changes in max temperature
            tmin = new double[12],	// absolute parameter  changes in min temperature
            rad = new double[12];   // relative parameter changes in radiation mean
     

        /// <summary>Default constructor: baseline </summary>
        public Scenario()
        {
            baseline();
        }
 
        /// <summary> Initialise from existing Scenario X </summary>
        public Scenario(Scenario X)
        {
            int m;

            Version = X.Version;
            Name = X.Name;
            Baseline = X.Baseline;
            Future = X.Future;
            FutureCO2 = X.FutureCO2;

            for (m = 0; m < 12; ++m)
            {
                GCMmrain[m] = X.GCMmrain[m];
                GCMwet[m] = X.GCMwet[m];
                GCMdry[m] = X.GCMdry[m];
                GCMmin[m] = X.GCMmin[m];
                GCMmax[m] = X.GCMmax[m];
                GCMtsd[m] = X.GCMtsd[m];
                GCMrad[m] = X.GCMrad[m];

                drain[m] = X.drain[m];
                wet[m] = X.wet[m];
                dry[m] = X.dry[m];
                tem[m] = X.tem[m];
                tsd[m] = X.tsd[m];
                tmax[m] = X.tmax[m];
                tmin[m] = X.tmin[m];
                rad[m] = X.rad[m];
            }
        }

        /// <summary> Initialise from existing ScenFile </summary>
        public Scenario(String ScenFile)
        {
            init(ScenFile); 
        }

        /// <summary>Baseline scenario </summary>
        public void baseline()
        {
            int i;

            // initialise values for baseline scenario, considering CMIP6 baseline as 1985-2015

            Version = wgn.LarswgVersion;
            Name = "BS";
            Baseline = 2000;
            Future = 2000;
            FutureCO2 = WGConsts.BSCO2;
            
            for (i = 0; i < 12; ++i)
            {
                GCMmrain[i] = 1;
                GCMwet[i] = 1;
                GCMdry[i] = 1;
                GCMmin[i] = 0;
                GCMmax[i] = 0;
                GCMtsd[i] = 1;
                GCMrad[i] = 1;

                drain[i] = 1;
                wet[i] = 1;
                dry[i] = 1;
                tem[i] = 0;
                tmin[i] = 0;
                tmax[i] = 0;
                tsd[i] = 1;
                rad[i] = 1;
            }
        }

        /// <summary> Initialise from ScenFile </summary>
        public void init(String ScenFile)
        {
 
            List<String> fileData =  LWGFunctions.ReadFileToStringList(ScenFile);

            try
            {
                Version = LWGFunctions.ReadStrFmSection(fileData, "[VERSION]").Trim();
                if (!Global.CorrectVersion(Version)) throw new Exception("Use the scenario file for " + wgn.LarswgVersion);

                Name = LWGFunctions.ReadStrFmSection(fileData, "[NAME]").Trim();
                Baseline = LWGFunctions.ReadIntFmSection(fileData, "[BASELINE]");
                Future = LWGFunctions.ReadIntFmSection(fileData, "[FUTURE]");
                FutureCO2 = LWGFunctions.ReadDoubleFmSection(fileData, "[FUTURECO2]");

                // Read GCM's deltas
                int index = 1 + LWGFunctions.FindTag(fileData, "[GCM PREDICTIONS]");
                for (int i = 0; i < 12; ++i)
                {
                    List<String> values = fileData[index + i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (values.Count < 8)
                        throw new Exception("Number of fields in sce-file is incorrect in line: " + (i+1).ToString());
                    GCMmrain[i] = LWGFunctions.ConvertToDouble(values[1]);
                    GCMwet[i] = LWGFunctions.ConvertToDouble(values[2]);
                    GCMdry[i] = LWGFunctions.ConvertToDouble(values[3]);
                    GCMmin[i] = LWGFunctions.ConvertToDouble(values[4]);
                    GCMmax[i] = LWGFunctions.ConvertToDouble(values[5]);
                    GCMtsd[i] = LWGFunctions.ConvertToDouble(values[6]);
                    GCMrad[i] = LWGFunctions.ConvertToDouble(values[7]);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        /// <summary> Initialise this by mixing sce1*p1 + sce2*p2 </summary>
        public void init(Scenario sce1, double p1, Scenario sce2, double p2)
        {

            if (sce1.Version != sce2.Version) throw new Exception("Use the scenario files for " + wgn.LarswgVersion);


            Version = sce2.Version;
            Name = sce2.Name;
            Baseline = sce2.Baseline;
            Future = sce2.Future;
            FutureCO2 = sce2.FutureCO2;

            
            for (int m = 0; m < 12; ++m)
            {
                GCMmrain[m] = p1*sce1.GCMmrain[m] + p2 * sce2.GCMmrain[m];
                GCMwet[m] =  p1* sce1.GCMwet[m] + p2 * sce2.GCMwet[m];
                GCMdry[m] =  p1* sce1.GCMdry[m] + p2 * sce2.GCMdry[m];
                GCMmin[m] =  p1* sce1.GCMmin[m] + p2 * sce2.GCMmin[m];
                GCMmax[m] =  p1* sce1.GCMmax[m] + p2 * sce2.GCMmax[m];
                GCMtsd[m] =  p1* sce1.GCMtsd[m] + p2 * sce2.GCMtsd[m];
                GCMrad[m] =  p1* sce1.GCMrad[m] + p2 * sce2.GCMrad[m];
            }
        }

        public void SetName(String NewName)
        {
            Name = NewName;
        }

        /// <summary>Calculate WG-deltas, which correspond to the GCM deltas and the WG site parameters </summary>
        /// <param name="WG">WG parameters</param>
        //   We take into account that BS for 'this' can be different form BS in WG
        public void adjust(WGP WG)
        {
            double MeanWetS, MeanDryS, TMinWet, TMinDry, TMaxWet, TMaxDry;
            double Pxx, PWet,PDry,PWetN,PDryN, Rwet,Rdry;

            // Change the name of the scenario

            Name = WG.SiteName + "_"+Name;

            // Reculcultate deltas in GCM predictions accounting for difference between BS(GCM) and BS(WG)

            int WGBaseline = (WG.FirstYear + WG.LastYear)/2;
            
            adjust4Baseline(WGBaseline);

            // Changes in wet/dry spells will automatically affect a daily rainfall intensities,
            // min and max temperatures and radiation. We should take this into account
            // when calculating WG-deltas for changes in rainfall, temperature and radiation.
            // This calculation depends on a site, where scenario will be used.

           PWet=PDry=PWetN=PDryN=0.5;
           
           for(int i=0;i<12;++i)
           {

               // Do rain first, if RAIN is not present, than abort

              if(!WG.FlagRAIN) throw new Exception("Rain is not present in WG file");

              try
              {
                 MeanWetS = WG.WetS[i].mean(WGConsts.SERIES);
                 MeanDryS = WG.DryS[i].mean(WGConsts.SERIES);
                 Pxx = MeanWetS+MeanDryS;

                 if(Pxx > 0.00001) 
                 {
                    PWet =MeanWetS/Pxx;    // Proportion of wet days
                    PDry =MeanDryS/Pxx;    // Proportion of dry days

                    PWetN =GCMwet[i]*MeanWetS/(GCMwet[i]*MeanWetS+GCMdry[i]*MeanDryS);
                    PDryN =GCMdry[i]*MeanDryS/(GCMwet[i]*MeanWetS+GCMdry[i]*MeanDryS);
                 }
 
                 if(PWetN > 0) drain[i]=GCMmrain[i]*PWet/PWetN;
                 else drain[i] = GCMmrain[i];
              }
              catch
              {
                 drain[i] = GCMmrain[i];
              }

              // Do SERIES  
              wet[i]=GCMwet[i];
              dry[i]=GCMdry[i];

             // if MAX and MIN is present, calculate change for TEMPERTURE

            if(WG.FlagTEM)
            {
                try
                {
                     TMinWet= WG.MinWet[i].mean(WGConsts.MIN);
                     TMaxWet= WG.MaxWet[i].mean(WGConsts.MAX);
                     TMinDry= WG.MinDry[i].mean(WGConsts.MIN);
                     TMaxDry= WG.MaxDry[i].mean(WGConsts.MAX);
                     tsd[i]=GCMtsd[i];

                     // temperature changes are additive
                     tmin[i]=GCMmin[i]-TMinWet*(PWetN-PWet)- TMinDry*(PDryN-PDry);
                     tmax[i]=GCMmax[i]-TMaxWet*(PWetN-PWet)- TMaxDry*(PDryN-PDry);
                }
                catch
                {
                     tmin[i]=GCMmin[i];
                     tmax[i]=GCMmax[i];
                }

            }

            // if RAD is present, calculate change for RAD

            if(WG.FlagRAD && !WG.WetR[i].empty() && !WG.DryR[i].empty() )
            {
                try
                {
                    Rwet = WG.WetR[i].mean(WGConsts.RAD);
                    Rdry = WG.DryR[i].mean(WGConsts.RAD);
                    Pxx = Rwet*PWetN+Rdry*PDryN;

                    if(Pxx > 0.001) rad[i]=GCMrad[i]*(Rwet*PWet+Rdry*PDry)/(Rwet*PWetN+Rdry*PDryN);
                    else   rad[i] = 1;
                }
                catch
                {
                    rad[i]=GCMrad[i];
                }
            }
            else rad[i] = 1;

           }
        }
        
        /// <summary> Adjust GCM's deltas accounting for differences in WGBaseline and Baseline </summary>
        /// <param name="WGBaseline">int WGBaseline </param>
        public void adjust4Baseline(int WGBaseline)
        {
            if (Future < WGBaseline ) throw new Exception("Your future is in the past");

            if (WGBaseline < Baseline) return;

            double RelativeFactor = (double)(Future - WGBaseline)/(double)(Future - Baseline);

            scaleGCM(RelativeFactor);
            
            // Reset Bseline
            Baseline = WGBaseline;
        }

        public void scale(double scale)
            // rescale a scenario file: 0< scale < 1
        { throw new Exception("method is not implemented");}

        /// <summary>GCM scenario can be scaled (0 < scale < 1) for period between BS and FUTURE </summary>
        /// <param name="scale">scale, [0,1]</param>
        public void scaleGCM(double scale)
        {
            int m;

            if(scale < 0 ||  scale > 1) throw  new Exception("Scaling scenario should be within [0,1]");

            for(m=0;m<12;++m)
            {
                GCMmrain[m]=1+scale*(GCMmrain[m]-1);
                GCMwet[m]=1+scale*(GCMwet[m]-1);
                GCMdry[m]=1+scale*(GCMdry[m]-1);
                GCMmin[m]=scale*GCMmin[m];
                GCMmax[m]=scale*GCMmax[m];
                GCMtsd[m]=1+scale*(GCMtsd[m]-1);
                GCMrad[m]=1+scale*(GCMrad[m]-1);
            }
        }

        /// <summary>
        /// Set Wet Series to delta
        /// </summary>
        /// <param name="delta">delta > 0</param>
        public void changeWet(double delta)
        {
            for (int m = 0; m < 12; ++m) GCMwet[m] = delta;
        }

        /// <summary>
        /// Set Dry Series to delta
        /// </summary>
        /// <param name="delta">delta > 0</param>
        public void changeDry(double delta)
        {
            for (int m = 0; m < 12; ++m) GCMdry[m] = delta;
        }

        /// <summary>
        /// Set Tsd to delta
        /// </summary>
        /// <param name="delta">delta > 0</param>
        public void changeTsd(double delta)
        {
            for (int m = 0; m < 12; ++m) GCMtsd[m] = delta;
 
        }

        /// <summary>Save scenario in SceFile </summary>
        public void save(String SceFile)
        {

            StringBuilder str = new StringBuilder();

            str.AppendLine("// " + wgn.LarswgVersion);
            str.AppendLine("// Climate scenario:  " + Name);
            str.AppendLine("//	Columns are:");
            str.AppendLine("//	[1]	month"); 
            str.AppendLine("//	[2]	relative change in monthly mean rainfall");
            str.AppendLine("//	[3]	relative change in duration of wet spell");
            str.AppendLine("//	[4]	relative change in duration of dry spell");
            str.AppendLine("//	[5]	absolute changes in monthly mean min temperature");
            str.AppendLine("//	[6]	absolute changes in monthly mean max temperature");
            str.AppendLine("//	[7]	relative changes in daily temperature variability");
            str.AppendLine("//	[8]	relative changes in mean monthly radiation");
            str.AppendLine("//");

            str.AppendLine("[VERSION]" + Environment.NewLine + wgn.LarswgVersion);
            str.AppendLine("[NAME]"+ Environment.NewLine + Name);
            str.AppendLine("[BASELINE]" + Environment.NewLine + Baseline.ToString());
            str.AppendLine("[FUTURE]" + Environment.NewLine + Future.ToString());
            str.AppendLine("[FUTURECO2]" + Environment.NewLine + String.Format("{0:0.0}", FutureCO2));
            str.AppendLine("[GCM PREDICTIONS]");
            for (int i = 0; i < 12; ++i)
            {
                str.AppendLine(month[i] + '\t' +
                               String.Format("{0:0.00}\t{1:0.00}\t{2:0.00}\t{3:0.00}\t{4:0.00}\t{5:0.00}\t{6:0.00}", 
                                   GCMmrain[i],GCMwet[i],GCMdry[i],GCMmin[i],GCMmax[i],GCMtsd[i],GCMrad[i]));
            }
            str.AppendLine("[END]");

            LWGFunctions.WriteToFile(str.ToString(), SceFile);
        }
    }
}
