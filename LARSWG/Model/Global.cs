using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace LARSWG
{


     public static class Global
    {
        //public LarsWGNames wgn;

        #region Common methods
  
         /// <summary>Register site in larswg.reg</summary>
         public static void RegisterSite(string LwgRegFile, string siteName, double lon,double lat, double alt, int years)
         {
             bool uniqueSite = true;

             if (File.Exists(LwgRegFile))
             {
                 List<String> fileData = LWGFunctions.ReadFileToStringList(LwgRegFile);
                 foreach(var str in fileData) if (str.Contains(siteName)) { uniqueSite = false; break; }
             }

             if (uniqueSite)
             {
                LWGFunctions.AppendToFile(siteName+"\t", LwgRegFile);
                LWGFunctions.AppendToFile(string.Format("{0:0.00}\t{1:0.00}\t{2:0.0}\t{3}", lon, lat, alt, years) + Environment.NewLine, LwgRegFile);
             }

         }

         #endregion

        #region TODO: REDUNDANT
        
        /// <summary>  Computes RIAN series and save results in wgx- (ParamFile) and sta-(StatFile) files </summary>
        public static void Precipitation(MetData MD, string paramFile, string statFile)
        {
            SEmpirical Pre = new SEmpirical();
            LWGFunctions.AppendLineToFile("[RAIN]", paramFile);

 	        for(int month=0;month<12;++month)
            {
                Pre.init(MD,WGConsts.RAIN,month);
	            Pre.save(paramFile);
                Pre.save(statFile);
	        }

        }

        /// <summary> Computes Rad SEmpirical and save results in paramFile </summary>
        public static void RadStat(MetData MD, int day, string paramFile)
        {
            SEmpirical Rad = new SEmpirical();

            if (day ==  WGConsts.WET) LWGFunctions.AppendLineToFile("[WET RAD]", paramFile);
            else LWGFunctions.AppendLineToFile("[DRY RAD]", paramFile);

            for (int month = 0; month < 12; ++month)
            {
                Rad.init(MD, WGConsts.RAD, month);
                Rad.save(paramFile);
            }

        }

        #endregion

        #region Initialize SEmpiricals for climatic variables and compute various stats

        /// <summary>Computes WET/DRY series and save results in wgx- (paramFile) and sta-(statFile) files </summary>
        public static void Series(MetData MD, String paramFile, String statFile)
        {

            int season, month, i;
            List<String> NS = new List<String> { "[DJF]", "[MAM]", "[JJA]", "[SON]" };

            double[] wetNum = new double[12],
                wetMax = new double[12],
                wetmn = new double[12],
                wetsd = new double[12],
                dryNum = new double[12],
                dryMax = new double[12],
                drymn = new double[12],
                drysd = new double[12];


            SEmpirical[] WetS = new SEmpirical[12], DryS = new SEmpirical[12];

            for (int j = 0; j < 12; ++j)
            {
                WetS[j] = new SEmpirical();
                DryS[j] = new SEmpirical();
            }


            #region Initialize distributions for DRY/WET monthly series and save in ParamFile

            for (month = 0; month < 12; ++month)
            {

                // if WetS is empty (nt=0) then we assign values from previous month
                WetS[month].init(month, LWGFunctions.Day2M, WGConsts.WET, MD);
                DryS[month].init(month, LWGFunctions.Day2M, WGConsts.DRY, MD);

                // add 0.5 to correct means for series

                if (!WetS[month].empty())
                {
                    wetNum[month] = WetS[month].Ntotal();
                    wetMax[month] = WetS[month].MaxValue();
                    wetmn[month] = WetS[month].mean(WGConsts.SERIES);
                    wetsd[month] = WetS[month].sd(WGConsts.SERIES);
                }
                else
                {
                    wetNum[month] = 0;
                    wetMax[month] = -1;
                    wetmn[month] = -1;
                    wetsd[month] = -1;
                }

                if (!DryS[month].empty())
                {
                    dryNum[month] = DryS[month].Ntotal();
                    dryMax[month] = DryS[month].MaxValue();
                    drymn[month] = DryS[month].mean(WGConsts.SERIES);
                    drysd[month] = DryS[month].sd(WGConsts.SERIES);
                }
                else
                {
                    dryNum[month] = 0;
                    dryMax[month] = -1;
                    drymn[month] = -1;
                    drysd[month] = -1;
                }

            }



            //and save the results to LARS-WG parameter file
            LWGFunctions.AppendLineToFile("[SERIES WET]", paramFile);
            for (month = 0; month < 12; ++month) WetS[month].save(paramFile);

            LWGFunctions.AppendLineToFile("[SERIES DRY]", paramFile);
            for (month = 0; month < 12; ++month) DryS[month].save(paramFile);
            #endregion

            #region Initialize distributions for DRY/WET seasonal series and save in statFile

            for (season = 0; season < 4; ++season)
            {
                LWGFunctions.AppendLineToFile(NS[season], statFile);

                WetS[season].init(season, LWGFunctions.Day2S, WGConsts.WET, MD);
                DryS[season].init(season, LWGFunctions.Day2S, WGConsts.DRY, MD);

                // and save the results to statFile
                WetS[season].save(statFile);
                DryS[season].save(statFile);
            }

            // Print Mean and Sd values of Wet and Dry Series in Sta file

            LWGFunctions.AppendLineToFile("[SERIES statistics: max, N of observations, mean and sd for WET and DRY]", statFile);

            StringBuilder fileData = new StringBuilder();

            // for WET
            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0.00}", wetMax[i]) + "\t");
            fileData.Append(Environment.NewLine);

            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0}", wetNum[i]) + "\t");
            fileData.Append(Environment.NewLine);

            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0.00}", wetmn[i]) + "\t");
            fileData.Append(Environment.NewLine);

            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0.00}", wetsd[i]) + "\t");
            fileData.Append(Environment.NewLine);

            //for DRY
            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0.00}", dryMax[i]) + "\t");
            fileData.Append(Environment.NewLine);

            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0}", dryNum[i]) + "\t");
            fileData.Append(Environment.NewLine);

            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0.00}", drymn[i]) + "\t");
            fileData.Append(Environment.NewLine);

            for (i = 0; i < 12; ++i) fileData.Append(String.Format("{0:0.00}", drysd[i]) + "\t");
            fileData.Append(Environment.NewLine);

            LWGFunctions.AppendToFile(fileData.ToString(), statFile);
            #endregion

        }
       
         
        /// <summary>Computes SEmpirical for VAR and dayStatus; and save results in paramFil with tag  for MIN, MAX and RAD
        /// </summary> 
        public static void VARStat(MetData MD, int VAR, int dayStatus, string tag, string paramFile)
        {
            int month;
            SEmpirical xd = new SEmpirical();

            LWGFunctions.AppendLineToFile(tag, paramFile);
           
            for(month=0;month<12;++month)
            {
                xd.init(MD, VAR, month, dayStatus);
                xd.save(paramFile);
            }
        }

        /// <summary> Computes SEmpirical for VAR and save results in paramFile with tag  for RAIN 
        /// </summary> 
        public static void VARStat(MetData MD, int VAR, string tag, string paramFile)
        {
            int month;
            SEmpirical xd = new SEmpirical();

            LWGFunctions.AppendLineToFile(tag, paramFile);
            for (month = 0; month < 12; ++month)
            {
                xd.init(MD, VAR, month);
                xd.save(paramFile);
            }
        }

        /// <summary>Calculate correlation between VAR1 and VAR2 for each month and save it in paramFile with tag
        /// </summary>
        public static void Correlation(MetData MD, int VAR1, int VAR2, string tag, string paramFile)
        {
            // Size of of data used in Fourier approximation
            const int FM =12;
            int i, day, m;

            // correlation and norm of the normalize time series
            Double cor, norm1, norm2;

            // two values from time series and their normalize equivalents
            Double v1,v2, nx1, nx2;

            // Fourier class for fourier interpolation of mean and sd
            Fourier Fmean1 = new Fourier();
            Fourier Fsd1 = new Fourier();
            Fourier Fmean2 = new Fourier();
            Fourier Fsd2 = new Fourier();
   
            // Total number of days counted
            int [] Num = new int[FM];

            // cummulative values for mean and sd
            double [] vm1 = new double[12];
            double [] vm2 = new double[12];
            double [] vsd1 = new double[12];
            double [] vsd2 = new double[12];

            // VARMN and VARSD, observed mean and Std.D

            double [] Var1mn = new double[12];
            double [] Var2mn = new double[12];
            double [] Var1sd = new double[12];
            double [] Var2sd = new double[12];
 
            // Initialise with ziros

            for(i=0;i<FM;++i)
            {
                Num[i]=0;
                Var1mn[i]=Var1sd[i]=vm1[i]=vsd1[i]=0;
                Var2mn[i]=Var2sd[i]=vm2[i]=vsd2[i]=0;
            };

            LWGFunctions.AppendLineToFile(tag, paramFile);

            // Calculate mean and sd of observed data for VAR1 and VAR2 for each month
	        
            MD.first();
            do 
            {
                if( !LWGFunctions.Missing(v1 = MD.get(VAR1)) && !LWGFunctions.Missing(v2 = MD.get(VAR2)) )
                {
                    m = LWGFunctions.Day2M(MD.day());
                    Num[m] += 1;
                    vm1[m] += v1;
                    vm2[m] += v2;
                    vsd1[m] += (v1*v1);
                    vsd2[m] += (v2*v2);
                }
            }while(MD.next());
	        

            for(i=0;i<FM;++i)
            {
                if(Num[i] > 1)
                {
                    Var1mn[i]=vm1[i]/Num[i];
                    Var2mn[i]=vm2[i]/Num[i];
                    Var1sd[i]=Math.Sqrt(Math.Abs((Var1mn[i]*Var1mn[i]*Num[i]-vsd1[i])/(Num[i]-1)));
                    Var2sd[i]=Math.Sqrt(Math.Abs((Var2mn[i]*Var2mn[i]*Num[i]-vsd2[i])/(Num[i]-1)));
                }
            }

            // Initiate Fourier interpolations for VARMN and VARSD

            Fmean1.init(FM, Var1mn);
            Fsd1.init(FM, Var1sd);
            Fmean2.init(FM, Var2mn);
            Fsd2.init(FM, Var2sd);

            // calculate correlation for each month for  normalize time series

            for(int month=0; month<12;++month)
            {
                cor=norm1=norm2=0;
                MD.first();

                while(MD.next() && !LWGFunctions.Missing(v1 = MD.get(VAR1)) && !LWGFunctions.Missing(v2 = MD.get(VAR2)) ) 
                {
                    day = MD.day();
                    if(LWGFunctions.Day2M(day) == month)
                    {
                        nx1 = (v1 - Fmean1.value(day))/Fsd1.value(day);
                        nx2 = (v2 - Fmean2.value(day))/Fsd2.value(day);
                        cor +=nx1*nx2;
                        norm1 +=nx1*nx1;
                        norm2 +=nx2*nx2;
                    }
                }

                // Calculate autocorrelation for normilised time series
                if(norm1 > 0 && norm2 > 0) cor = cor/(Math.Sqrt(norm1)*Math.Sqrt(norm2)); else cor = 0;

                // save cor in ParamFile, appending data
                LWGFunctions.AppendToFile(String.Format("{0:0.000}", cor) + "\t", paramFile); 
            }

            LWGFunctions.AppendToFile(Environment.NewLine, paramFile);
        }
        
        /// <summary>Calculate autocorrelation for VAR for each month and save it in paramFile with tag
        /// </summary>
        public static void AutoCorrelation(MetData MD, int VAR, string tag, string paramFile)
        {

            // Size of of data used in Fourier approximation
            const int FM=12;
            int i, day;

            // correlation and norm of the normalize time series
            double cor, norm;

            // two values from time series and its normalize equivalents
            double v,vNEXT, nx,nxNEXT;

            // Fourier class for fourier interpolation of mean and sd
            Fourier Fmean = new Fourier();
            Fourier Fsd = new Fourier();

            // Total number of days counted
            int []  Num = new int[FM];

            // *X, *XX cummulative values for mean and sd
            double [] x = new double[FM];
            double [] xx = new double[FM];

            // VARMN and VARSD, observed mean and Std.D
            double [] VARMN = new double[FM];
            double [] VARSD = new double[FM];
            double mx;

            LWGFunctions.AppendLineToFile(tag, paramFile);

            for(i=0;i<FM;++i)
            {
                Num[i]=0;
                VARMN[i]=VARSD[i]=x[i]=xx[i]=0;
            }

            // Calculate VARMN and VARSD mean and sd of observed data for each month (=12)
            MD.first();
            do 
            {
                if ( !LWGFunctions.Missing(mx = MD.get(VAR)) )
                {
                    int m = LWGFunctions.Day2M(MD.day());
                    Num[m] += 1;
                    x[m] += mx;
                    xx[m]+=(mx*mx);
                }
            } while(MD.next());

            //	Calculate Mean and SD
            for(i=0;i<FM;++i)
            {
                if(Num[i] > 1)
                {
                    VARMN[i]=x[i]/Num[i];
                    VARSD[i]=Math.Sqrt(Math.Abs((VARMN[i]*VARMN[i]*Num[i]-xx[i])/(Num[i]-1)));
                }
            }

            // Initiate Fourier interpolations for VARMN and VARSD

            Fmean.init(FM, VARMN);
            Fsd.init(FM, VARSD);


            // calculate autocorrelation for  normalize time series for each month
            for(int month =0; month<12;++month)
            {
                cor=norm=0;
                MD.first();

 
                while(MD.next())
                {

                    v = MD.get(VAR, -1);
                    vNEXT=MD.get(VAR);
                    day = MD.day();

                    if((LWGFunctions.Day2M(day)==month) && !LWGFunctions.Missing(v) && !LWGFunctions.Missing(vNEXT))
                    {
                        // Normalise values
                        nx = (v - Fmean.value(day-1))/Fsd.value(day-1);
                        nxNEXT = (vNEXT - Fmean.value(day))/Fsd.value(day);

                        cor +=nx*nxNEXT;
                        norm +=nx*nx;
                        
                    }   
                }

                // Calculate autocorrelation for normilised time series
                if(norm > 0) cor = cor/norm; else cor = 0;

                // save cor in paramFile, appending data
                LWGFunctions.AppendToFile(String.Format("{0:0.000}", cor) + "\t", paramFile); 
            }

            LWGFunctions.AppendToFile(Environment.NewLine, paramFile);
        }

        /// <summary> Do monthly statistics for statFile for VAR</summary>
        public static void MonthlyStats(MetData MD, int VAR, string tag, string statFile)
        {
            // Total  number of years and days in a month counted
            int [] NumY = new int[12];
            int [] NumD = new int[12];
            int CurrentYear,  i;
            bool MoreRecords;

            double w;
            double [] X = new double[12];
            double [] MN = new double[12];
            double [] SD = new double[12];
            double [] MXV = new double[12];
            double [] MNV = new double[12];

            // Reset all arrays

            for(i=0;i<12;++i)
            {
                MN[i]=SD[i]=NumY[i]=0;
                MXV[i]= -1000;	// real max should be more than -1000
                MNV[i]= 1000;   // real min should be less than 1000
            }
                
            // write tag in statFile
            LWGFunctions.AppendLineToFile(tag, statFile);

            MD.first();
            CurrentYear = MD.year();
            MoreRecords=true;

            while(MoreRecords)
            {
                for(i=0;i<12;++i) { NumD[i] = 0; X[i] = 0;}

                // Do it for each year
                while( (MoreRecords = MD.next()) && (MD.year()== CurrentYear) )
                {
                    double xt = MD.get(VAR);
                    if( !LWGFunctions.Missing(xt) )
                    {
                        int m = LWGFunctions.Day2M(MD.day());

                        // Do monthly total
                        NumD[m] += 1;
                        X[m]	+= xt;
                    }
                } 

                //	Accumulate Mean and Std.D of VAR

                for(i=0;i<12;++i)
                {
                    if(NumD[i] > 1)
                    {
                        ++NumY[i];
                        w = X[i]/NumD[i];

                        if(VAR == WGConsts.RAIN)
                        {
                            // Do maximum and minimum values
                            if ( MXV[i] < X[i])	MXV[i]= X[i];
                            if ( MNV[i] > X[i])	MNV[i]= X[i];
                            MN[i] += X[i];
                            SD[i] += X[i]*X[i];
                        }
                        else
                        {
                            if ( MXV[i] < w)	MXV[i]= w;
                            if ( MNV[i] > w)	MNV[i]= w;
                            MN[i] += w;
                            SD[i] += w*w;
                        }
                    }
                }
                CurrentYear = MD.year();
            } // end while(MoreRecords)

            // Calculate mean and sd

            for (i=0;i<12;++i)
            {
                if(NumY[i] > 0 )  MN[i] = MN[i]/NumY[i];
                if(NumY[i] > 1 )  SD[i] = Math.Sqrt(Math.Abs((MN[i]*MN[i]*NumY[i] - SD[i])/(NumY[i]-1.0)));
                else SD[i]=0;
            }

            // Save results in statFile
            for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.0}", MXV[i]) + "\t", statFile);
            LWGFunctions.AppendToFile(Environment.NewLine, statFile);

            for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.0}", MNV[i]) + "\t", statFile);
            LWGFunctions.AppendToFile(Environment.NewLine, statFile);

            for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0}", NumY[i]) + "\t", statFile);
            LWGFunctions.AppendToFile(Environment.NewLine, statFile);

            for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", MN[i]) + "\t", statFile);
            LWGFunctions.AppendToFile(Environment.NewLine, statFile);

            for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", SD[i]) + "\t", statFile);
            LWGFunctions.AppendToFile(Environment.NewLine, statFile);
        }

        /// <summary>Compute monthly maxima/minima of Var: median, 95-p and absolute maximum  </summary>
        /// <param name="FLMaxima">= true for Maxima, and false for Minima</param>
        public static void Maxima(MetData MD, int Var, string tag, string statFile, bool FLMaxima)
        {
            double ExValue, x;
            int i, year, month;
            List<double> [] Extreme = new List<double>[12];

            
            if (MD.size() < 1) throw new Exception("METDATA is empty");

            for(i=0;i<12;++i) Extreme[i] = new List<double>();

            MD.first();

            // Set Max to the very low value

            if(FLMaxima) ExValue = -1000; else ExValue = 1000;
            year = MD.year();
            month = MD.month();

            // Populate Extreme[] with monthly mixima (FLMaxima = true) or minima (FLMaxima = false)

            while (MD.next())
            {
                do
                {
                    x = MD.get(Var);
                    if (!LWGFunctions.Missing(x))
                    {
                        if (FLMaxima && ExValue < x) ExValue = x;
                        if (!FLMaxima && ExValue > x) ExValue = x;
                    }
                } while (MD.next() && year == MD.year() && month == MD.month());

                // we reach the end of the year
                Extreme[month].Add(ExValue);
                if (FLMaxima) ExValue = -1000;
                else ExValue = 1000;
                year = MD.year();
                month = MD.month();
            }

            // Sort out Extreme
             
            for(i=0;i<12;++i) Extreme[i].Sort();

            // save results in sta file

            // compute indexes for percintiles

            int[] iMedian = new int[12];
            int[] i95p = new int[12];
            int[] iMax = new int[12];
            int[] i05p = new int[12];

            for(i=0;i<12;++i)
            {
                iMax[i] = Extreme[i].Count;
                i05p[i] = (int)(0.05*iMax[i]);
                i95p[i] = (int)(0.95*iMax[i]);
                iMedian[i] = (int)(0.5*iMax[i]);
            }


            LWGFunctions.AppendLineToFile(tag, statFile);

            for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", Extreme[i][iMedian[i]]) + "\t", statFile);
            LWGFunctions.AppendToFile(Environment.NewLine, statFile);
 
             
            if(FLMaxima) 
            {
                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", Extreme[i][i95p[i]]) + "\t", statFile);
                LWGFunctions.AppendToFile(Environment.NewLine, statFile);
                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", Extreme[i][iMax[i] - 1]) + "\t", statFile);
                LWGFunctions.AppendToFile(Environment.NewLine, statFile);
            }
            else
            {
                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", Extreme[i][i05p[i]]) + "\t", statFile);
                LWGFunctions.AppendToFile(Environment.NewLine, statFile);
                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", Extreme[i][0]) + "\t", statFile);
                LWGFunctions.AppendToFile(Environment.NewLine, statFile);
            }

        }
       

        #endregion

        /// <summary>Check file version, including 5.11 for ELPIS compatability, 6.0 and 7.0</summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static bool CorrectVersionFile(String fileName)
        {

            LarsWGNames wgn = LarsWGNames.Instance;

            List<String> fileData;
            String fileVersion;
            fileData = LWGFunctions.ReadFileToStringList(fileName);

            fileVersion = LWGFunctions.ReadStrFmSection(fileData, "[VERSION]");

            if (fileVersion == wgn.LarswgVersion || fileVersion == "LARS-WG5.11" || fileVersion == "LARS-WG6.0" || fileVersion == "LARS-WG7.0") 
                return true; 
            else 
                return false;
        }
        
        public static bool CorrectVersion(String CurrentVersion)
        {

            LarsWGNames wgn = LarsWGNames.Instance;

            if (CurrentVersion == wgn.LarswgVersion || CurrentVersion == "LARS-WG5.11" || CurrentVersion == "LARS-WG6.0" || CurrentVersion == "LARS-WG7.0")
                return true;
            else
                return false;
        }

        /// <summary> Create wgx- and sta- files for the Site st-file  </summary>
        /// <param name="Site">Full path to st-file</param>
        /// <param name="RegFlag">If true, register site in larswg.rex</param>
        public static void Statistics(String Site, bool RegFlag)
        {
            LarsWGNames wgn = LarsWGNames.Instance;
             
            SEmpirical FrostS = new SEmpirical();
            SEmpirical HotS   = new SEmpirical();
            int season;
            List<String> NS = new List<String> {"[DJF]", "[MAM]", "[JJA]","[SON]"};
             
            String paramFile, statFile;

            // Activate MetData

            MetData MD = new MetData(Site);

            // Create file path to *.wgx and *.sta files

            paramFile = wgn.StatDir + MD.SiteName + wgn.TagWGext;
            statFile =  wgn.StatDir + MD.SiteName + wgn.TagSTAext;

            // Always overwrite these files
            // Write Headers in ParamFile and StatFile: site name, lat, long, alt, FirstYear and LastYear

            StringBuilder header = new StringBuilder();

            header.AppendLine("[VERSION]" +Environment.NewLine+ wgn.LarswgVersion);
            header.AppendLine("[NAME]" + Environment.NewLine + MD.SiteName);
            header.AppendLine("[LAT, LON and ALT]" + Environment.NewLine + string.Format("{0:0.00}\t{1:0.00}\t{2:0.0}", MD.lat, MD.lon, MD.alt));
            header.AppendLine("[CO2]" + Environment.NewLine + string.Format("{0:0.0}", MD.CO2));
            header.AppendLine("[YEARS]" + Environment.NewLine + string.Format("{0}\t{1}", MD.FirstYear, MD.LastYear));
            
            // Write to file overwriting its content

            LWGFunctions.WriteToFile(header.ToString(), paramFile);
            LWGFunctions.WriteToFile(header.ToString(), statFile);
             
            // Calculate DRY/WET series distribution and save in paramFile and statFile

            LWGFunctions.AppendLineToFile("[SERIES seasonal distributions: WET and DRY]", statFile);
            Series(MD, paramFile, statFile);

            // Calculate daily rain distribution and save in ParamFile

            LWGFunctions.AppendLineToFile("[RAIN distributions]", statFile);
            Precipitation(MD, paramFile, statFile);



            // Calculate se-D for MAX and MIN for WET and DRY days for paramFile

            if(MD.Pmin > 0 && MD.Pmax > 0) 
            {
                VARStat(MD, WGConsts.MAX, WGConsts.WET, "[MAX WET]", paramFile);
                VARStat(MD, WGConsts.MAX, WGConsts.DRY, "[MAX DRY]", paramFile);
                VARStat(MD, WGConsts.MIN, WGConsts.WET, "[MIN WET]", paramFile);
                VARStat(MD, WGConsts.MIN, WGConsts.DRY, "[MIN DRY]", paramFile);
             
                // Do temperature correlation and autocorrelation

                Correlation(MD, WGConsts.MIN, WGConsts.MAX,"[CORRELATION MIN.MAX]", paramFile);
                AutoCorrelation(MD, WGConsts.MIN, "[AUTOCORR MIN]", paramFile);
                AutoCorrelation(MD, WGConsts.MAX, "[AUTOCORR MAX]", paramFile);
            }

            // Calculate se-D for daily radiation for WET and DRY for ParamFile if Rad is not missing
            if(MD.Prad > 0 || MD.Psun>0)
            {
                AutoCorrelation(MD, WGConsts.RAD,"[AUTOCORR RAD]", paramFile);
                VARStat(MD, WGConsts.RAD, WGConsts.WET,"[RAD WET]", paramFile);
                VARStat(MD, WGConsts.RAD, WGConsts.DRY,"[RAD DRY]", paramFile);
            }

            LWGFunctions.AppendLineToFile("[END]", paramFile);

            // paramFile is completed

            // Continue with statistics for statFile

            // Statistics for RAIN
            MonthlyStats(MD, WGConsts.RAIN, "[RAIN monthly statistics: monthly total max and min, N of observations, monthly mean and sd]", statFile);
            Maxima(MD, WGConsts.RAIN, "[RAIN daily maxima: median, 95 percentile and maximum]", statFile, true);


            // Calculate statistics  for MAX & MIN temperature
            if(MD.Pmax>0)
            {
                VARStat(MD, WGConsts.MAX, "[MAX distributions]", statFile);
                MonthlyStats(MD, WGConsts.MAX, "[MAX monthly statistics: monthly max and min, N of observations, monthly mean and sd]", statFile);
                Maxima(MD, WGConsts.MAX, "[MAX daily maxima: median, 95 percentile and maximum]", statFile, true);
                Maxima(MD, WGConsts.MAX, "[MAX daily minima: median, 5 percentile and minimum]", statFile, false);
            }
            if(MD.Pmin>0)
            {
                VARStat(MD, WGConsts.MIN, "[MIN distributions]", statFile);
                MonthlyStats(MD, WGConsts.MIN, "[MIN monthly statistics: monthly max and min, N of observations, monthly mean and sd]", statFile);
                Maxima(MD, WGConsts.MIN, "[MIN daily maxima: median, 95 percentile and maximum]", statFile, true);
                Maxima(MD, WGConsts.MIN, "[MIN daily minima: median, 5 percentile and minimum]", statFile, false);
            }

            // Do HOT/FROST spells for StatFile

            // Initialize distributions for HOT/FROST spells
            if(MD.Pmin>0 || MD.Pmax>0 )
            {
                LWGFunctions.AppendLineToFile("[SPELLS of FROST and HEAT WAVES (>30 C)]", statFile);
                for(season=0;season<4;++season)
                {
                    LWGFunctions.AppendLineToFile(NS[season], statFile);
                    FrostS.init(season,WGConsts.FROST,MD);
                    HotS.init(season, WGConsts.HOT, MD);
                    FrostS.save(statFile);
                    HotS.save(statFile);
                }
            }

            // Calculate max, min, mean and sd for radiation if Rad is not missing

            if(MD.Prad>0|| MD.Psun>0)
            {
                VARStat(MD, WGConsts.RAD, "[RAD distributions]", statFile);
                MonthlyStats(MD,WGConsts.RAD,"[RAD monthly statistics: monthly max and min, N, monthly mean and sd]",statFile);

            }

            LWGFunctions.AppendLineToFile("[END]", statFile);
             
            // statFile is completed


            // Register site
            if (RegFlag) RegisterSite(wgn.StatDir + wgn.SiteDB, MD.SiteName, MD.lon, MD.lat, MD.alt, MD.N);
        }
    }
}



