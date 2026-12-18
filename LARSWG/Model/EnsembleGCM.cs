using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LARSWG
{
    /// <summary> Holds GCM scenario for a selected GCM, emission and period</summary>
    public class EnsembleGCM
    {
        public LarsWGNames wgn = LarsWGNames.Instance;
        public GCMs CMIPGCMs = GCMs.Instance;

        private GCMsce[,,] G = new GCMsce [12, WGConsts.LatMax, WGConsts.LonMax];
        private bool FLBeenInitilesed;

        public int LonCount, LatCount;
        // private bool FLLonMode360;
        private double[] LonD = new double[WGConsts.LonMax], LatD = new double[WGConsts.LatMax];
        private int BSYear, FTYear;

        private bool TempFL, TmaxFL, TminFL, RainFL, RadFL;  // Flags for availble variables
        // private List<String> Variables;
        public  String Baseline, GCM, Emission, Period;
        public double CO2;

        #region Constractors
        /// <summary> Default constructor </summary>
        public EnsembleGCM()
        {
            FLBeenInitilesed = false;
        }
        /// <summary> Constractor which initialise EnsembleGCM with GCMName, EmmissionName and PeriodName </summary>
        public EnsembleGCM(String GCMName, String EmissionName, String PeriodName)
        {
            Init(GCMName, EmissionName, PeriodName);
        }
        #endregion

        /// <summary> Read values from NCWGData Data to arrayData[,,] </summary>
        private void ReadData(List<String> Data, double[,,] arrayData)
        {
            int iMo, iLa, iLo;
            int iData;

            List<String> Values;
            string tempString = LWGFunctions.ReadStrFmSection(Data, "[Data]");
            Values = tempString.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

            //Sema Feb 2015: Some GCMs contains less elements than required
            if (Values.Count < 12 * LatCount * LonCount-5)
            {
                throw new Exception("Problem with GCM data " + GCM);
            }

            iData = 0;

            for (iMo = 0; iMo < 12; ++iMo)
            for (iLa = 0; iLa < LatCount; ++iLa)
            for (iLo = 0; iLo < LonCount; ++iLo)
            {
                try
                {
                    arrayData[iMo, iLa, iLo] = LWGFunctions.ConvertToDouble(Values[iData]);
                }
                catch
                {
                    arrayData[iMo, iLa, iLo] = WGConsts.MissingValue;
                }

                if (Values.Count - 1 > iData) iData++;

            }
            
        }


 
        /// <summary> Initialise GCMsce for GCMName, EmmissionName and PeriodName </summary>
        public void Init(String GCMName, String EmissionName, String PeriodName)
        {
 
            var bsg = new double [12,WGConsts.LatMax,WGConsts.LonMax];
            var gcmg = new double[12,WGConsts.LatMax,WGConsts.LonMax];
            int iMo, iLa=0, iLo=0; 

            String tempString, BSPath, GCMPath;

          //  lock (_object)
            {
            
                List<String> NCWGfile = new List<String>();

                GCM = GCMName;
                Emission = EmissionName;
                Period = PeriodName;

                if (Emission == "RCP26" ) if (!CMIPGCMs.RCP26.TryGetValue(Period, out CO2)) CO2 = WGConsts.BSCO2;
                if (Emission == "RCP45" ) if (!CMIPGCMs.RCP45.TryGetValue(Period, out CO2)) CO2 = WGConsts.BSCO2;
                if (Emission == "RCP85" ) if (!CMIPGCMs.RCP85.TryGetValue(Period, out CO2)) CO2 = WGConsts.BSCO2;

                if (Emission == "ssp126") if (!CMIPGCMs.ssp126.TryGetValue(Period, out CO2)) CO2 = WGConsts.BSCO2;
                if (Emission == "ssp245") if (!CMIPGCMs.ssp245.TryGetValue(Period, out CO2)) CO2 = WGConsts.BSCO2;
                if (Emission == "ssp585") if (!CMIPGCMs.ssp585.TryGetValue(Period, out CO2)) CO2 = WGConsts.BSCO2;



                // Set all Flags to false;
                TempFL = TmaxFL=TminFL=RainFL=RadFL=false;

                // Set up available variables
           
                String GCMiniPath = wgn.SFSENSPath+ GCM + "\\"+GCM+".ini";
                
                NCWGfile = LWGFunctions.ReadFileToStringList(GCMiniPath);

                List<String> Variables = new List<String>();

                // Set up Baseline and BSYear

                Baseline = LWGFunctions.ReadStrFmSection(NCWGfile, "[BASELINE]");
                BSYear = LWGFunctions.ReadIntFmSection(NCWGfile, "[BSYEAR]");

                // Set up FTYear
                int FTi;
                FTi = NCWGfile.IndexOf(Period) - NCWGfile.IndexOf("[PERIODS]");
                FTYear = Convert.ToInt16(NCWGfile[NCWGfile.IndexOf("[FTYEAR]") + FTi]);

                // Set up flags for available variables
                Variables = LWGFunctions.ReadListFmSection(NCWGfile, "[VARIABLES]");

                // check data types in files
                if (Variables.IndexOf("Temp") > -1) TempFL = true;
                if (Variables.IndexOf("Rain") > -1) RainFL = true;
                if (Variables.IndexOf("Rad") > -1) RadFL = true;
                if (Variables.IndexOf("Tmax") > -1) TmaxFL = true;
                if (Variables.IndexOf("Tmin") > -1) TminFL = true;

                #region precipitation

                // read files with Rain for bs and GCM scenario,
                // set up LonCount, LatCount, LonD, LatD
                // and create GCMsc for Rain
                if (RainFL)
                {
                    // open baseline file
                    BSPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_BS_Rain_" + Baseline + ".ncwg";
                    GCMPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_" + Emission + "_Rain_" + Period + ".ncwg";

                    if (!File.Exists(BSPath) || !File.Exists(GCMPath))
                        throw new Exception("Can not open GCM.Rain file");

                    NCWGfile = LWGFunctions.ReadFileToStringList(BSPath);

                    LatCount = LWGFunctions.ReadIntFmSection(NCWGfile, "[LatCount]");
                    LonCount = LWGFunctions.ReadIntFmSection(NCWGfile, "[LonCount]");


                    // read from [Latitude]

                    tempString = LWGFunctions.ReadStrFmSection(NCWGfile, "[Latitude]");

                    Variables = tempString.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

                    for (iLa = 0; iLa < LatCount; ++iLa) LatD[iLa] = LWGFunctions.ConvertToDouble(Variables[iLa]);

                  // read from [Longitude]
                    tempString = LWGFunctions.ReadStrFmSection(NCWGfile, "[Longitude]");
                    Variables = tempString.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

                    for (iLa = 0; iLa < LonCount; ++iLa) LonD[iLa] = LWGFunctions.ConvertToDouble(Variables[iLa]);


                    // read [Data] from baseline

                    ReadData(NCWGfile, bsg);

                    // read [Data] from GCM

                    NCWGfile = LWGFunctions.ReadFileToStringList(GCMPath);
                    ReadData(NCWGfile, gcmg);

                    // Create scenario for Rain

                    for (iMo = 0; iMo < 12; ++iMo)
                        for (iLa = 0; iLa < LatCount; ++iLa)
                            for (iLo = 0; iLo < LonCount; ++iLo)
                            {
                                if (bsg[iMo, iLa, iLo] > 0.001)
                                    G[iMo, iLa, iLo].Rain = gcmg[iMo, iLa, iLo]/bsg[iMo, iLa, iLo];
                                else G[iMo, iLa, iLo].Rain = 1;

                                // Because multiplicative change factors tend to become noisy and unreliable when either the denominator
                                // or the numerator are very small, change factors for WET, DRY, RAIN and SRAD were limited to the range 0.3 to 2.0.
                                if (G[iMo, iLa, iLo].Rain > 2) G[iMo, iLa, iLo].Rain = 2;
                                if (G[iMo, iLa, iLo].Rain < 0.3) G[iMo, iLa, iLo].Rain = 0.3;
                            }
                }
                else // variable Rain is missing for GCM, set changes to 1 in GCMsce
                {
                    for (iMo = 0; iMo < 12; ++iMo)
                        for (iLa = 0; iLa < LatCount; ++iLa)
                            for (iLo = 0; iLo < LonCount; ++iLo)
                                G[iMo, iLa, iLo].Rain = 1;
                }
                // end of if(Rain)

                #endregion

                #region wet/dry series

                // Create scenario for Wet/Dry Series
                // If information on changes in wet/days or daily precipitation are availble
                // WetS and DryS should be calculated, otherwise changes = 1

                for (iMo = 0; iMo < 12; ++iMo)
                    for (iLa = 0; iLa < LatCount; ++iLa)
                        for (iLo = 0; iLo < LonCount; ++iLo)
                        {
                            G[iMo, iLa, iLo].WetS = 1;
                            G[iMo, iLa, iLo].DryS = 1;
                        }

                #endregion


                #region radiation

                // read files with Rad for baseline and GCMs and
                // and create GCMscE for Rad

                if (RadFL)
                {

                    // open baseline file
                    BSPath = wgn.SFSENSPath+ GCM + "\\" + GCM + "_BS_Rad_" + Baseline + ".ncwg";
                    GCMPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_" + Emission + "_Rad_" + Period + ".ncwg";

                    if (!(File.Exists(BSPath) || !File.Exists(GCMPath)))
                    throw new Exception("Can not open GCM Rad file");

                    // read [Data] from baseline
                    NCWGfile = LWGFunctions.ReadFileToStringList(BSPath);
                    ReadData(NCWGfile, bsg);

                    // read [Data] from GCM
                    NCWGfile = LWGFunctions.ReadFileToStringList(GCMPath);
                    ReadData(NCWGfile, gcmg);

                    // Create scenario for Rad

                    for (iMo = 0; iMo < 12; ++iMo)
                        for (iLa = 0; iLa < LatCount; ++iLa)
                            for (iLo = 0; iLo < LonCount; ++iLo)
                            {
                                if (bsg[iMo, iLa, iLo] > 0.001)
                                    G[iMo, iLa, iLo].Rad = gcmg[iMo, iLa, iLo]/bsg[iMo, iLa, iLo];
                                else G[iMo, iLa, iLo].Rad = 1;

                                // Because multiplicative change factors tend to become noisy and unreliable when either the denominator
                                // or the numerator are very small, change factors for WET, DRY, RAIN and SRAD were limited to the range 0.3 to 2.0.
                                if (G[iMo, iLa, iLo].Rad > 2) G[iMo, iLa, iLo].Rad = 2;
                                if (G[iMo, iLa, iLo].Rad < 0.3) G[iMo, iLa, iLo].Rad = 0.3;

                            }

                }
                else
                {
                    // If variable Rad is missing, set changes to 1 in GCMsc
                    for (iMo = 0; iMo < 12; ++iMo)
                        for (iLa = 0; iLa < LatCount; ++iLa)
                            for (iLo = 0; iLo < LonCount; ++iLo)
                                G[iMo, iLa, iLo].Rad = 1;
                }
                // end of if(RAD)

                #endregion


                #region temperature

                // read files with Temp (Temp or Tmax and Tmin) for baseline and future GCMs 
                // and create GCM Sce for Tmax and Tmin

                if (TmaxFL && TminFL)
                {

                    // Both Tmax and Tmin is availble: Do Tmax first and then Tmin

                    // open baseline and GCM file
                    BSPath = wgn.SFSENSPath+ GCM + "\\" + GCM + "_BS_Tmax_" + Baseline + ".ncwg";
                    GCMPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_" + Emission + "_Tmax_" + Period + ".ncwg";

                    if (!File.Exists(BSPath) || !File.Exists(GCMPath))
                        throw new Exception("Can not open GCM Tmax file");

                    // read [Data] from baseline
                    NCWGfile = LWGFunctions.ReadFileToStringList(BSPath);
                    ReadData(NCWGfile, bsg);

                    // read [Data] from GCM
                    NCWGfile = LWGFunctions.ReadFileToStringList(GCMPath);
                    ReadData(NCWGfile, gcmg);

                    // Create scenario for Tmax, change factor is absolute changes in temperature

                    for (iMo = 0; iMo < 12; ++iMo)
                        for (iLa = 0; iLa < LatCount; ++iLa)
                            for (iLo = 0; iLo < LonCount; ++iLo)
                                if(!LWGFunctions.Missing(gcmg[iMo, iLa, iLo]) && !LWGFunctions.Missing(bsg[iMo, iLa, iLo]) ) 
                                    G[iMo, iLa, iLo].Tmax = gcmg[iMo, iLa, iLo] - bsg[iMo, iLa, iLo];
                                else G[iMo, iLa, iLo].Tmax = 0;

                    // Do Tmin

                    // open baseline and GCM file
                    BSPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_BS_Tmin_" + Baseline + ".ncwg";
                    GCMPath = wgn.SFSENSPath+ GCM + "\\" + GCM + "_" + Emission + "_Tmin_" + Period + ".ncwg";

                    if (!File.Exists(BSPath) || !File.Exists(GCMPath))
                        throw new Exception("Can not open GCM Tmin file");

                    // read [Data] from baseline
                    NCWGfile = LWGFunctions.ReadFileToStringList(BSPath);
                    ReadData(NCWGfile, bsg);

                    // read [Data] from GCM
                    NCWGfile = LWGFunctions.ReadFileToStringList(GCMPath);
                    ReadData(NCWGfile, gcmg);

                    // Create scenario for Tmin, change factor is absolute changes in temperature

                    for (iMo = 0; iMo < 12; ++iMo)
                        for (iLa = 0; iLa < LatCount; ++iLa)
                            for (iLo = 0; iLo < LonCount; ++iLo)
                            if (!LWGFunctions.Missing(gcmg[iMo, iLa, iLo]) && !LWGFunctions.Missing(bsg[iMo, iLa, iLo]))
                                G[iMo, iLa, iLo].Tmin = gcmg[iMo, iLa, iLo] - bsg[iMo, iLa, iLo];
                            else G[iMo, iLa, iLo].Tmin = 0;
                }
                else
                {

                    // Tmax and Tmin are not available: try to use Temp

                    if (TempFL)
                    {

                        // Temp is available: Create GCMsc

                        // open baseline and GCM file
                        BSPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_BS_Temp_" + Baseline + ".ncwg";
                        GCMPath = wgn.SFSENSPath + GCM + "\\" + GCM + "_" + Emission + "_Temp_" + Period + ".ncwg";

                        if (!File.Exists(BSPath) || !File.Exists(GCMPath))
                            throw new Exception("Can not open GCM Temp file");

                        // read [Data] from baseline
                        NCWGfile = LWGFunctions.ReadFileToStringList(BSPath);
                        ReadData(NCWGfile, bsg);

                        // read [Data] from GCM
                        NCWGfile = LWGFunctions.ReadFileToStringList(GCMPath);
                        ReadData(NCWGfile, gcmg);

                        // Create scenario for Tmax and Tmin using single change factor for Temp

                        for (iMo = 0; iMo < 12; ++iMo)
                            for (iLa = 0; iLa < LatCount; ++iLa)
                                for (iLo = 0; iLo < LonCount; ++iLo)
                                {
                                    if (!LWGFunctions.Missing(gcmg[iMo, iLa, iLo]) && !LWGFunctions.Missing(bsg[iMo, iLa, iLo]))
                                        G[iMo, iLa, iLo].Tmax = gcmg[iMo, iLa, iLo] - bsg[iMo, iLa, iLo];
                                    else G[iMo, iLa, iLo].Tmax = 0;
                                    
                                    G[iMo, iLa, iLo].Tmin = G[iMo, iLa, iLo].Tmax;
                                }
                    }
                    else
                    {
                        // Variable Temp is not available

                        // Set changes in Tmax and Tmin to 0

                        for (iMo = 0; iMo < 12; ++iMo)
                            for (iLa = 0; iLa < LatCount; ++iLa)
                                for (iLo = 0; iLo < LonCount; ++iLo)
                                {
                                    G[iMo, iLa, iLo].Tmax = 0;
                                    G[iMo, iLa, iLo].Tmin = 0;
                                }
                        ;
                    } // End of if(TempFL)
                } // End of if(TmaxFL && Tmin)

                #endregion

                // Temperature variability is unchanged (change factor = 1)

                for (iMo = 0; iMo < 12; ++iMo)
                    for (iLa = 0; iLa < LatCount; ++iLa)
                        for (iLo = 0; iLo < LonCount; ++iLo)
                            G[iMo, iLa, iLo].Tsd = 1;

            }
            FLBeenInitilesed=true;
      
        }

        /// <summary> Return scenario for location (Lon, Lat) with SiteName</summary>
        public Scenario GetGCMScenario(String SiteName, double Lon, double Lat)
        {
            Scenario Sc = new Scenario();

            int i, sLo=0, sLa=0;
            double dLa, dLo, rv1, rv2, rh1, rh2;

            if(!FLBeenInitilesed) throw new Exception("EnsembleGCM must be initialise before use");

            // Set a name for the scenario using the site name from WG

            Sc.SetName(GCM+"["+SiteName+","+Emission+","+Period+"]");


            Sc.FutureCO2 = CO2;
            Sc.Version =  wgn.LarswgVersion;
            Sc.Baseline = BSYear;
            Sc.Future =   FTYear;

            // find Grid[iLa, iLo] for (Lat, Lon), i.e. left-bottom corner

            // If Lat is very close to the North or South pole, then data might not be available

            if(Lat < LatD[0] || Lat > LatD[LatCount-1] ) throw new Exception("Site is outside GCM grid window");
            
            for(i=1;i<LatCount;++i)if(Lat < LatD[i])
            {
                sLa = i-1;
                break;
            }
            
            // Process Long, remember that LonD[0] not always = 0; However, LonD[LonCount-1]+LonDelta-360 = LonD[0]

            if(Lon < 0 ) Lon = 360 + Lon;
            if(Lon <= LonD[0] || Lon >= LonD[LonCount-1]) sLo = LonCount-1;
            else
            {
                for(i=1;i<LonCount;++i)
                 if(Lon < LonD[i])
                 {
                    sLo = i-1;
                    break;
                 }
            } 


            // We use the modified nearest neighbour algorithm to interpolate SCENARIO values
            // from the corners of the rectangle {(sLa,sLo),(sLa+1,sLo),(sLa+1,sLo+1),(sLa,sLo+1)}

            // Assume that dLa and dLo are a constant
            dLa =LatD[1]-LatD[0];
            dLo =LonD[1]-LonD[0];

            rv1 = (Lat-LatD[sLa])/dLa;
            rv2 = 1-rv1;

            if(LonD[sLo] <= Lon) rh1 = (Lon-LonD[sLo])/dLo; else rh1 = (Lon+360.0-LonD[sLo])/dLo;
            rh2 = 1-rh1;

            // Construct GCM scenario

            for(int m=0; m<12; ++m)
            {
                  // Changes in rain and rad are relative

                  Sc.GCMmrain[m]=rh2*(rv2*G[m,sLa,sLo].Rain+rv1*G[m,sLa+1,sLo].Rain)+
                                  rh1*(rv1*G[m,sLa+1,(sLo+1)%LonCount].Rain+rv2*G[m,sLa,(sLo+1)%LonCount].Rain);
                  Sc.GCMrad[m]=rh2*(rv2*G[m,sLa,sLo].Rad+rv1*G[m,sLa+1,sLo].Rad)+
                                rh1*(rv1*G[m,sLa+1,(sLo+1)%LonCount].Rad+rv2*G[m,sLa,(sLo+1)%LonCount].Rad);

                  // Changes in temp is absolute in degree C
                  Sc.GCMmax[m]=rh2*(rv2*G[m,sLa,sLo].Tmax+rv1*G[m,sLa+1,sLo].Tmax)+
                                rh1*(rv1*G[m,sLa+1,(sLo+1)%LonCount].Tmax+rv2*G[m,sLa,(sLo+1)%LonCount].Tmax);
                  Sc.GCMmin[m]=rh2*(rv2*G[m,sLa,sLo].Tmin+rv1*G[m,sLa+1,sLo].Tmin)+
                                rh1*(rv1*G[m,sLa+1,(sLo+1)%LonCount].Tmin+rv2*G[m,sLa,(sLo+1)%LonCount].Tmin);
                  Sc.GCMwet[m]=1;
                  Sc.GCMdry[m]=1;
                  Sc.GCMtsd[m]=1;

            }


            // Smooth monthly values for all climatic variables

            SmoothMonthlyValues(Sc.GCMmrain);
            SmoothMonthlyValues(Sc.GCMrad);
            SmoothMonthlyValues(Sc.GCMmax);
            SmoothMonthlyValues(Sc.GCMmin);

            //   SmoothMonthlyValues(Sc.GCMwet);
            //   SmoothMonthlyValues(Sc.GCMdry);
            //   SmoothMonthlyValues(Sc.GCMtsd);

           return Sc;
        }

        /// <summary> Kernal Average Smoothing (KAS) of monthly values </summary>
        public void SmoothMonthlyValues(double[] x)
        {
           double[]  y = new double[12];
           int m;

           if(!FLBeenInitilesed) throw new Exception("EnsembleGCM must be initialise before use");

           for(m=0; m<12;++m) y[m] = 0.25*x[(12+m-1)%12] + 0.5*x[m] +0.25*x[(m+1)%12];
           for(m=0; m<12;++m) x[m] = y[m];
        }
    }

    /// <summary> GCM scenario variables for a single month </summary>
    public struct GCMsce 
    {

        // These are monthly changes derived form a climate model compared to baseline 1960-90

        public double   WetS;  // relative changes in Wet/Dry series
        public double   DryS;
        public double   Rain;  // relative changes in Rain
        public double   Tmax;  // absolute changes in  max or min temperature
        public double   Tmin;
        public double   Tsd;   // relative changes in Temp standard deviation
        public double   Rad;   // relative changes in Rad

    }
}
