using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LARSWG
{
    /// <summary> Math functions for KS distribution</summary>
    public struct KSdist 
    {
        public double pks(double z)
        {
		    if (z < 0.0) throw new Exception("bad z in KSdist");
		    if (LWGFunctions.AreEqual(z, 0.0)) return 0.0;
		    if (z < 1.18)
            {
		        double y = Math.Exp(-1.23370055013616983/(z*z));
                if(y < 0.00001) return 0.0;
                else return 2.25675833419102515*Math.Sqrt(-Math.Log(y))*(y + Math.Pow(y,9) + Math.Pow(y,25) + Math.Pow(y,49));
		    }
            else
            {
			    double x = Math.Exp(-2.0*(z*z));
			    return 1.0 - 2.0*(x - Math.Pow(x,4) + Math.Pow(x,9));
		    }
	    }

        public double qks(double z)
        {
		    if (z < 0.0) throw new Exception("bad z in KSdist");
            if (LWGFunctions.AreEqual(z, 0.0)) return 1.0;
		    if (z < 1.18) return 1.0-pks(z);
		    double x = Math.Exp(-2.0*(z*z));
		    return 2.0*(x - Math.Pow(x,4) + Math.Pow(x,9));
	    }

	    public double invqks(double q)
        {
	        double y,logy,yp,x,xp,f,ff,u,t;
		    if (q <= 0.0 || q > 1.0) throw new Exception("bad q in KSdist");
            if (LWGFunctions.AreEqual(q, 1.0)) return 0.0;
		    if (q > 0.3)
            {
			    f = -0.392699081698724155*(1.0-q)*(1.0-q);
			    y = LWGFunctions.invxlogx(f);
			    do
                {
			        yp = y;
				    logy = Math.Log(y);
                    double tx = 1.0+ Math.Pow(y,4)+ Math.Pow(y,12);
				    ff = f/(tx*tx);
				    u = (y*logy-ff)/(1.0+logy);
				    y = y - (t=u/Math.Max(0.5,1.0-0.5*u/(y*(1.0+logy))));

			    } while (Math.Abs(t/y)>1.0e-15);

			    return 1.57079632679489662/Math.Sqrt(-Math.Log(y));
		    }
            else
            {
			    x = 0.03;
			    do
                {
				    xp = x;
				    x = 0.5*q+Math.Pow(x,4)-Math.Pow(x,9);
				    if (x > 0.06) x += Math.Pow(x,16)-Math.Pow(x,25);

			    } while (Math.Abs((xp-x)/x)>1.0e-15);

			    return Math.Sqrt(-0.5*Math.Log(x));
		    }
	    }

        public double invpks(double p) 
        {
            return invqks(1.0-p);
        }
    }

   
    /// <summary>Holds monthly mn[] and sd[] with n[] degree of freedom for t- and f-tests </summary>
    class MNSD 
    {

        public bool flag; // true- if success, false -if failed
	    public double[] mn = new double[12], sd = new double[12], n = new double[12];
        //List<string> fileData;

        /// <summary> Reads mn[] and sd[] from InpFile after a tag that contains STR </summary>
        /// <returns>Returns false if STR is not found</returns>
        public bool read(String InpFile, String STR)
        {
            int i, idx;
  
            List<string> fileData = LWGFunctions.ReadFileToStringList(InpFile);

            // Find STR
            idx = -1;
            for (i = 0; i < fileData.Count; i++)
            {
                // string contains STR then return index
                if (fileData[i].Contains(STR))
                {
                    idx = i;
                    break;
                }
            }

            // string not found
            if(idx  < 0 ) return flag = false; 
            
       
            // we reached STR; skip a line with STR and 2 more lines with monthly max and min
            idx = idx + 3;
            // read 3 lines and assign the values
            
            List<String> lineData = fileData[idx].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            for(i=0;i<12;++i) n[i] = LWGFunctions.ConvertToDouble(lineData[i]);
	
            lineData = fileData[idx+1].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            for(i=0;i<12;++i) mn[i] = LWGFunctions.ConvertToDouble(lineData[i]);

            lineData = fileData[idx+2].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            for(i=0;i<12;++i) sd[i] = LWGFunctions.ConvertToDouble(lineData[i]);

            // MNSD has been initialised
            return flag = true;

        }
    }
    

    /// <summary> Holds se-Ds for 4 seasons for Wet/Dry or FROST/HOT </summary>
    class SED4Seasons
    {
        public bool flag; // true- if success, false -if failed
        public SEmpirical[] w = new SEmpirical[4],
                            d = new SEmpirical[4];


        /// <summary> Reads se-D for 4 seasons for Wet/Dry or FROST/HOT </summary>
        /// <returns> true if class has been initialised</returns>
        public bool read(String STR, String InpFile)
        {
            int j, i, idx;
            List<string> fileData;

            if (!File.Exists(InpFile)) throw new Exception("File " + InpFile + " is not found");

            for (i = 0; i < 4; ++i)
            {
                w[i] = new SEmpirical();
                d[i] = new SEmpirical();
            }

            // Find entry STR
            fileData = LWGFunctions.ReadFileToStringList(InpFile);
            
            // Find STR
            idx = -1;
            for (i = 0; i < fileData.Count; i++)
            {
                // string contains STR then return index
                if (fileData[i].Contains(STR))
                {
                    idx = i;
                    break;
                }
            }
            if (idx < 0) return flag = false; 
 
  
            // move to data 
            idx = idx + 1;

            // se-D can be empty, therefore we skip 2 lines; ortherwise we skip 3 lines
            for (j = 0; j < 4; ++j)
            {
                // +1 to skip season name
                idx += 1;
                // read wet series, 3 lines
                w[j].read(fileData, idx); idx = (w[j].nt == 0) ? idx+2:idx+3;
                // read dry series, 3 lines
                d[j].read(fileData, idx); idx = (d[j].nt == 0) ? idx + 2 : idx + 3;
            }

            return flag = true;
        }
    }

    /// <summary> Holds se-Ds for 12 months</summary>
    class SED12Month
    {

        public bool flag; // true- if success, false -if failed
        public SEmpirical[] r = new SEmpirical[12];

        public bool read(String STR, String InpFile)
        {
            int j, i, idx;
            List<string> fileData;

            if (!File.Exists(InpFile)) throw new Exception("File " + InpFile + " is not found");

            for(i=0;i<12;++i) r[i] = new SEmpirical();


            // read file into string list
            fileData = LWGFunctions.ReadFileToStringList(InpFile);
            i = 0;
            // Find STR
            idx = -1;
            for (i = 0; i < fileData.Count; i++)
            {
                // string contains STR then return index
                if (fileData[i].Contains(STR))
                {
                    idx = i;
                    break;
                }
            }
            if (idx < 0) return flag = false; 
 
  
            // move to data 
            idx = idx + 1;

            // read se-Ds for 12 months
            for (j = 0; j < 12; ++j)
            {
                r[j].read(fileData, idx);
                idx = (r[j].nt == 0) ? idx + 2 : idx + 3;
            }

            return flag = true;
        }
    }

    /// <summary>Holds a block of lines from sta</summary>
    class Block2Copy
    {
	    public String block ;


        public void read(String STR, int Count, String InpFile)
        {

            int j, i, idx;
            List<string> fileData;

            if (!File.Exists(InpFile)) throw new Exception("File " + InpFile + " is not found");

            // read file into string list
            fileData = LWGFunctions.ReadFileToStringList(InpFile);

            i = 0;
            // Find STR
            idx = -1;
            for (i = 0; i < fileData.Count; i++)
            {
                // string contains STR then return index
                if (fileData[i].Contains(STR))
                {
                    idx = i;
                    break;
                }
            }
            if (idx < 0) throw new Exception("Block2Copy: String " + STR + " is not found");


            // we reached STR, skip  name
            idx = idx + 1;
            block = "";
            // read se-D for Count month
            for (j = idx; j < idx + Count; ++j)
            {
                block = block + fileData[j] + Environment.NewLine;
            }
        }

    }

    /// <summary> QTest class </summary>
    public class QTest
    {

        #region Statistical tests

        /// <summary> Calculate paired t-test statistic and corresponding p-valueto detect bais in monthly means </summary>
        void PairedTtest(MNSD OBS, MNSD  WG, out double bias, out double t, out double prob)
        {
	        int df, n, i;
	        //double svar;
            double[] diff = new double[12];
            double x, mean, sd;
	        
            // Calculate mean and sd for differences in means
            x = mean = 0;
            n = 12;
            df = n - 1;

            for(i=0;i<n;++i) 
            {
                diff[i] = OBS.mn[i]-WG.mn[i];
                mean += diff[i];
                x += diff[i]*diff[i];
            }

            mean = mean/n;
            bias = mean;
            sd = x/n-mean*mean;
            
            if(sd > 0) sd = Math.Sqrt(sd); 
            else sd = 0;

            // do t-values, if sd = 0 
            if (sd > 0)
            {
               t=mean*Math.Sqrt(n)/sd;
               prob=Math.Min(LWGFunctions.betai(0.5*df,0.5, df/(df+t*t)), 1.0);
            }
            else
            {
                t = 0;
                prob = 1.0;
            }
        }

        /// <summary>Calculate t-test statistics and corresponding p-values for 12 months  </summary>
        void ttest(MNSD OBS, MNSD WG, out double[] t, out double[] prob)
        {
            int i;
            double df;
	        double svar;

            t = new double[12];
            prob = new double[12];

	        for(i=0;i<12;++i)
            {
                // degree of freedom
                df=OBS.n[i]+WG.n[i]-2;

                svar=((OBS.n[i]-1)*OBS.sd[i]*OBS.sd[i]+(WG.n[i]-1)*WG.sd[i]*WG.sd[i])/df;
                
                // do t-values
                if(svar > 0) 
                    t[i]=(OBS.mn[i]-WG.mn[i])/Math.Sqrt(svar*(1.0/OBS.n[i]+1.0/WG.n[i]));
                else
                    // if svar = 0 any difference in means will be significant
                    t[i]=(OBS.mn[i]-WG.mn[i])*1000;

                // do significance level
                prob[i]=Math.Min(LWGFunctions.betai(0.5*df,0.5, df/(df+t[i]*t[i]) ), 1);
	        }
        }

        /// <summary>Calculate F-test statistics and corresponding p-values for 12 months </summary>
        void ftest(MNSD OBS, MNSD WG, out double[] f, out double[] prob)
        {
	        int  i;
	        double df1, df2;

            f = new double[12];
            prob = new double[12];

            for(i=0;i<12;++i)
            {

               if (LWGFunctions.AreEqual(OBS.sd[i], 0.0) || LWGFunctions.AreEqual(WG.sd[i], 0.0))
               {
                   if (LWGFunctions.AreEqual(OBS.sd[i], 0.0) && LWGFunctions.AreEqual(WG.sd[i], 0.0))
                    {
                        f[i] = 1;
      	                prob[i] = 1;
                    }
                    else
                    {
       	                f[i]=1000;
      	                prob[i] =0;
                    }
               }
               else
               {
                    if(OBS.sd[i] > WG.sd[i] ) 
                    {
                        f[i] = OBS.sd[i]/WG.sd[i]; // should be var, not sd
                        f[i] = f[i]*f[i];
                        df1 = OBS.n[i] -1;
                        df2 = WG.n[i] -1;
                    }
                    else
                    {
                        f[i] = WG.sd[i]/OBS.sd[i];
                        f[i] = f[i]*f[i];
                        df2 = OBS.n[i] -1;
                        df1 = WG.n[i] -1;
                    }

                    // do significance level
                    prob[i]=2*LWGFunctions.betai(0.5*df2,0.5*df1, df2/(df2+df1*f[i]) );
                    if (prob[i] > 1.0) prob[i] = 2-prob[i];
               }
           }
        }

        /// <summary> Computes KS-test statistics using s-empirical distributions</summary>
        public static void KSTest2(SEmpirical d1, SEmpirical d2, out double n, out double d, out double prob)
        {
	        int j1,j2,n1, n2;
	        double dt,en1,en2,en,fn1,fn2;
	        KSdist ks;

            n1 = d1.Nbins(); n2 = d2.Nbins();
            en1 = n1; en2 = n2; 
 	        d=0.0; j1=j2=0;
            
            fn1 = d1.x[0];
            fn2 = d2.x[0];
	        
            while (j1 < n1 && j2 < n2) 
            {
 	          if(d1.y[j1] <= d2.y[j2])
              {
                 fn1=d1.x[++j1];
              }
	          if(d2.y[j2] <= d1.y[j1])
              {
	             fn2=d2.x[++j2];
              }
	          if ((dt=Math.Abs(fn2-fn1)) > d)
              {
                  d=dt;
              }
	        }

            n = en1*en2/(en1+en2);
	        en=Math.Sqrt(n);
	        prob=Math.Min(ks.qks((en+0.12+0.11/en)*d), 1);
        }

        public static void KSTest2data(List<double> data1, List<double> data2, out double n, out double d, out double prob)
        {
            int j1 = 0, j2 = 0, n1 = data1.Count, n2 = data2.Count;
            double d1, d2, dt, en1, en2, en, fn1 = 0.0, fn2 = 0.0;
            KSdist ks;
            double eps = 0.00001;

            data1.Sort();
            data2.Sort();

            en1 = n1;
            en2 = n2;
            d = 0.0;
            while (j1 < n1 && j2 < n2)
            {
                if ((d1 = data1[j1]) <= (d2 = data2[j2]))
                    do
                        fn1 = ++j1 / en1;
                    while (j1 < n1 && (Math.Abs(d1 - data1[j1]) < eps));
                if (d2 <= d1)
                    do
                        fn2 = ++j2 / en2;
                    while (j2 < n2 && (Math.Abs(d2 - data2[j2]) < eps));
                if ((dt = Math.Abs(fn2 - fn1)) > d) d = dt;
            }

            n = en1 * en2 / (en1 + en2);
            en = Math.Sqrt(en1 * en2 / (en1 + en2));
            prob = ks.qks((en + 0.12 + 0.11 / en) * d);
        }

        #endregion


        /// <summary>Calculate statistics and corresponding p-values (tst-file) </summary>
        /// <param name="ObsFile">Full path to obs stx-file</param>
        /// <param name="WGFile">Full path to gen stx-file</param>
        public void doTSTFile(String ObsFile, String WGFile)
        {
            LarsWGNames wgn = LarsWGNames.Instance;
           
            SiteSkill Skill;
            String TESTFile;
           
            double[]  t = new double[12], prob = new double[12], ft = new double[12], fprob = new double[12]; 
            double nx, KSv, pr, pt, ppr, bias; 
            int i;

            List<string> season = new  List<string> {"DJF\t","MAM\t","JJA\t","SON\t"};
            List<string> month = new  List<string> {"J\t","F\t","M\t","A\t","M\t","J\t","J\t","A\t","S\t","O\t","N\t","D\t"};
            List<string> fileData;
           
            // Check version of files

            if(!Global.CorrectVersionFile(ObsFile) || !Global.CorrectVersionFile(WGFile))
                throw new Exception("The version of parameter files is incorrect. Re-run analysis");

            // read ObsFile and WGFile

            MNSD TMAXobs = new MNSD(), TMAXwg = new MNSD(), TMINobs = new MNSD(), TMINwg = new MNSD(), 
                RAINobs = new MNSD(), RAINwg = new MNSD(), RADobs = new MNSD(), RADwg = new MNSD();
            SED4Seasons SeriesObs = new SED4Seasons(), SeriesWg = new SED4Seasons(), FrostObs = new SED4Seasons(), FrostWg = new SED4Seasons();
            SED12Month DRainObs = new SED12Month(), DRainWg = new SED12Month(), DMinObs = new SED12Month(), DMinWg = new SED12Month(), 
                        DMaxObs = new SED12Month(), DMaxWg = new SED12Month(), DRadObs = new SED12Month(), DRadWg = new SED12Month();
            Block2Copy xBlock = new Block2Copy();



            SeriesObs.read("[SERIES seasonal", ObsFile);
            SeriesWg.read("[SERIES seasonal", WGFile);
            FrostObs.read("[SPELLS", ObsFile);
            FrostWg.read("[SPELLS", WGFile);

            // Read monthly se-Ds
            DRainObs.read("[RAIN distributions]", ObsFile);
            DRainWg.read("[RAIN distributions]", WGFile);
            DMinObs.read("[MIN distributions]", ObsFile);
            DMinWg.read("[MIN distributions]", WGFile);
            DMaxObs.read("[MAX distributions]", ObsFile);
            DMaxWg.read("[MAX distributions]", WGFile);
            DRadObs.read("[RAD distributions]", ObsFile);
            DRadWg.read("[RAD distributions]", WGFile);

            TMAXobs.read(ObsFile, "[MAX monthly statistics");
            TMAXwg.read(WGFile, "[MAX monthly statistics");
            TMINobs.read(ObsFile, "[MIN monthly statistics");
            TMINwg.read(WGFile, "[MIN monthly statistics");
            RAINobs.read(ObsFile, "[RAIN monthly statistics");
            RAINwg.read(WGFile, "[RAIN monthly statistics");
            RADobs.read(ObsFile, "[RAD monthly statistics");
            RADwg.read(WGFile, "[RAD monthly statistics");

            // Creat name for TESTFile
            TESTFile = ObsFile.Replace(wgn.TagSTAext, wgn.TagTSText);
        
            // Write site name, lat, long and alt to ParamFile and StatFile

             
            // ObsFile - input, TESTFile - output
            if (!File.Exists(ObsFile)) throw new Exception("Calculate QTest: File " + ObsFile + " is not found");
            fileData = LWGFunctions.ReadFileToStringList(ObsFile);

            Skill = new SiteSkill(ObsFile, WGFile, wgn.LarswgDir);

            // 	copy 6 lines with version, site name and lat, lon and alt
            
            // Always overwrite an exsisting file
            LWGFunctions.WriteToFile(fileData[0] + Environment.NewLine, TESTFile);
            
            for(i=1;i<6;++i)
            {
                LWGFunctions.AppendLineToFile(fileData[i],TESTFile );
            }
 
            #region Series
            if(SeriesObs.flag && SeriesWg.flag) 
            {
               LWGFunctions.AppendLineToFile("[KS-test for seasonal wet/dry SERIES distributions: Effective n, KS statistic and p-value]", TESTFile);
               for(i=0;i<4;++i)
               {
                    // wet series
                    if(!SeriesObs.w[i].empty() && !SeriesWg.w[i].empty())
                    {
                          KSTest2(SeriesObs.w[i], SeriesWg.w[i],out nx,out KSv,out pr);

                          LWGFunctions.AppendToFile(season[i] +"wet\t", TESTFile);
                          LWGFunctions.AppendToFile(nx.ToString() + '\t', TESTFile);
                          LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) + '\t', TESTFile);
                          LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);
                
                          Skill.KStWet[i] = pr;
                    }
                    else
                    {
                        LWGFunctions.AppendLineToFile(season[i] +"No wet spells", TESTFile);
                    }


              // dry series
                    if(!SeriesObs.w[i].empty()&&!SeriesWg.w[i].empty())
                    {

                        KSTest2(SeriesObs.d[i], SeriesWg.d[i], out nx, out KSv,out pr);
                        LWGFunctions.AppendToFile(season[i] + "dry" + '\t', TESTFile);
                        LWGFunctions.AppendToFile(nx.ToString() + '\t', TESTFile);
                        LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) + '\t', TESTFile);
                        LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);

                        Skill.KStDry[i] = pr;
                    }
                    else
                    {
                        LWGFunctions.AppendLineToFile(season[i] +"No dry spells", TESTFile);
                    }
               }
            }
            #endregion

            #region Precipitation
            // Calculate values for K-S Test for monthly precipitation distributions
            // if DistObs/Wg is not available, then skip

            if(DRainObs.flag && DRainWg.flag) 
            {
                LWGFunctions.AppendLineToFile("[KS-test for daily RAIN distributions: Effective n, KS statistic and p-value]", TESTFile);
                for(i=0;i<12;++i)
                {
                    if(!DRainObs.r[i].empty()&&!DRainWg.r[i].empty())
                    {
       	                KSTest2(DRainObs.r[i], DRainWg.r[i],out nx,out KSv,out pr);

                        LWGFunctions.AppendToFile(month[i], TESTFile);
                        LWGFunctions.AppendToFile(nx.ToString() + '\t', TESTFile);
                        LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) + '\t', TESTFile);
                        LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);
                        Skill.KStRain[i] = pr;

                    }
                    else
                    {
                        LWGFunctions.AppendToFile( month[i], TESTFile);
                        LWGFunctions.AppendLineToFile("No precipitation", TESTFile);
                    }

                }
            }

            
            // Calculate T- and F- values for precipitation
        
            if(RAINobs.flag && RAINwg.flag) 
            {
                LWGFunctions.AppendLineToFile("[RAIN monthly mean: obs mean & sd, gen mean & sd, t- and f- statistics with p-values]", TESTFile);

                ttest(RAINobs, RAINwg, out t, out prob);
                ftest(RAINobs, RAINwg, out ft,out fprob);

                // Save results in ObsTFile

 	            for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", RAINobs.mn[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

	            for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",RAINobs.sd[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                // Save gebnerated mean values
	            for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}",RAINwg.mn[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",RAINwg.sd[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);


                // Save t-values
	            for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",t[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                // Save probabilities
	            for(i=0;i<12;++i) 
                {
                    LWGFunctions.AppendToFile(String.Format("{0:0.000}",prob[i])+'\t', TESTFile);
                    Skill.TtRain[i] = prob[i];
                }
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                // Save f-values
    	        for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",ft[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",fprob[i])+'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                // Paired t-test for monthly means to detect bias

                PairedTtest(RAINobs, RAINwg, out bias, out pt, out ppr);
                LWGFunctions.AppendLineToFile("[RAIN paired t-test for monthly means to detect bias: bias, t-statistic and p-value]", TESTFile);
                LWGFunctions.AppendLineToFile( String.Format("{0:0.000}",bias)+'\t'+String.Format("{0:0.000}", pt)+'\t'+String.Format("{0:0.000}", ppr), TESTFile);
                Skill.pBiasRain = ppr;
                Skill.BiasRain = bias;


                // Extreme values for RAIN
                try
                {
                    LWGFunctions.AppendLineToFile("[RAIN daily maxima: obs and gen median, 95 percentile and maximum]", TESTFile);
                    xBlock.read("[RAIN daily maxima:", 3, ObsFile);
                    LWGFunctions.AppendToFile( xBlock.block, TESTFile);
                    xBlock.read("[RAIN daily maxima:", 3, WGFile);
                    LWGFunctions.AppendToFile( xBlock.block, TESTFile);
               }
               catch {}
            }
            #endregion


            #region TMIN
            // Calculate T- and F- values for min temperature on MONTHLY and DAILY

            if (TMINobs.flag && TMINwg.flag)
            {

                LWGFunctions.AppendLineToFile("[KS-test for daily MIN distributions: Effective N, KS statistic and p-value]", TESTFile);

                for (i = 0; i < 12; ++i)
                {
                    if (!DMinObs.r[i].empty() && !DMinWg.r[i].empty())
                    {
                        KSTest2(DMinObs.r[i], DMinWg.r[i], out nx, out KSv, out pr);

                        LWGFunctions.AppendToFile(month[i], TESTFile);
                        LWGFunctions.AppendToFile(nx.ToString() + '\t', TESTFile);
                        LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) + '\t', TESTFile);
                        LWGFunctions.AppendToFile(String.Format("{0:0.000}", pr) + Environment.NewLine, TESTFile);
                        Skill.KStMin[i] = pr;
                    }
                    else
                    {
                        LWGFunctions.AppendToFile(month[i], TESTFile);
                        LWGFunctions.AppendLineToFile("No min temperature", TESTFile);
                    }
                }

                LWGFunctions.AppendLineToFile("[MIN monthly mean: obs mean & sd, gen mean & sd, t-statistics with p-values]", TESTFile);

                // LWGFunctions.AppendLineToFile("[MIN monthly mean: obs mean & sd, gen mean & sd, t-statistics with p-values, f-statistics with p-values]", TESTFile);

                ttest(TMINobs, TMINwg, out t, out prob);
                ftest(TMINobs, TMINwg, out ft, out fprob);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", TMINobs.mn[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", TMINobs.sd[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", TMINwg.mn[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", TMINwg.sd[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", t[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i)
                {
                    LWGFunctions.AppendToFile(String.Format("{0:0.000}", prob[i]) + '\t', TESTFile);
                    Skill.TtMin[i] = prob[i];
                }
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                /*
                // Do not save f-values and p-values for f-test for min temperature, because they may confuse users
                
                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", ft[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", fprob[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);
                */

                // Paired t-test for monthly means to detect bias

                PairedTtest(TMINobs, TMINwg, out bias, out pt, out ppr);
                LWGFunctions.AppendLineToFile("[MIN paired t-test for monthly means to detect bias: bias, t-statistic and p-value]", TESTFile);
                LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", bias) + '\t' + String.Format("{0:0.000}", pt) + '\t' + String.Format("{0:0.000}", ppr), TESTFile);
                Skill.pBiasMin = ppr;
                Skill.BiasMin = bias;


                // Extreme values for MIN
                try
                {
                    LWGFunctions.AppendLineToFile("[MIN daily maxima: obs and gen median, 95 percentile and maximum]", TESTFile);
                    xBlock.read("[MIN daily maxima:", 3, ObsFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                    xBlock.read("[MIN daily maxima:", 3, WGFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                }
                catch
                {
                }


                try
                {
                    LWGFunctions.AppendLineToFile("[MIN daily minima: obs and gen median, 5 percentile and minimum]", TESTFile);
                    xBlock.read("[MIN daily minima:", 3, ObsFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                    xBlock.read("[MIN daily minima:", 3, WGFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                }
                catch
                {
                }


            }
            #endregion


            #region TMAX
            // Calculate T- and F- values for max temperature  MONTHLY and DAILY
 
            if(TMAXobs.flag && TMAXwg.flag) 
            {
                LWGFunctions.AppendLineToFile("[KS-test for daily MAX distributions: Effective N, KS statistic and p-value]", TESTFile);
                for(i=0;i<12;++i)
                {
                    if(!DMaxObs.r[i].empty()&&!DMaxWg.r[i].empty())
                    {
       	                KSTest2(DMaxObs.r[i], DMaxWg.r[i],out nx,out KSv,out pr);
                        LWGFunctions.AppendToFile(month[i], TESTFile);
                        LWGFunctions.AppendToFile( nx.ToString() +'\t', TESTFile);
                        LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) +'\t', TESTFile);
                        LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);
                        Skill.KStMax[i] = pr;
                    }
                    else
                    {
                        LWGFunctions.AppendToFile( month[i], TESTFile);
                        LWGFunctions.AppendLineToFile("No max temperature", TESTFile);
                    }
                }


                LWGFunctions.AppendLineToFile("[MAX monthly mean: obs mean & sd, gen mean & sd, t-statistics with p-values]", TESTFile);
                // LWGFunctions.AppendLineToFile("[MAX monthly mean: obs mean & sd, gen mean & sd, t-statistics with p-values, f-statistics with p-values]", TESTFile);

                ttest(TMAXobs, TMAXwg,out t,out prob);
               ftest(TMAXobs, TMAXwg, out ft, out fprob);

    	        for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}",TMAXobs.mn[i]) +'\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",TMAXobs.sd[i]) +'\t', TESTFile);
	            LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}",TMAXwg.mn[i]) +'\t', TESTFile);
	            LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);
                for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}",TMAXwg.sd[i]) +'\t', TESTFile);
	            LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for(i=0;i<12;++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", t[i]) +'\t', TESTFile);
	            LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i)
                {
                    LWGFunctions.AppendToFile(String.Format("{0:0.000}", prob[i]) +'\t', TESTFile);
                    Skill.TtMax[i] = prob[i];
                }
    	        LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                /*
                // Do not save f-values and p-values for f-test for min temperature, because they may confuse users
               
                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", ft[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", fprob[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);
                */

                // Paired t-test for monthly means to detect bias

                PairedTtest(TMAXobs, TMAXwg, out bias, out pt, out ppr);
                LWGFunctions.AppendLineToFile("[MAX paired t-test for monthly means to detect bias: bias, t-statistic and p-value]", TESTFile);
                LWGFunctions.AppendLineToFile( String.Format("{0:0.000}",bias)+'\t'+String.Format("{0:0.000}", pt)+'\t'+String.Format("{0:0.000}", ppr), TESTFile);
                Skill.pBiasMax = ppr;
                Skill.BiasMax = bias;

                try
                {
                    LWGFunctions.AppendLineToFile("[MAX daily maxima: obs and gen median, 95 percentile and maximum]",
                        TESTFile);
                    xBlock.read("[MAX daily maxima:", 3, ObsFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                    xBlock.read("[MAX daily maxima:", 3, WGFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                }
                catch
                {
                    
                }

                try
                {
                    LWGFunctions.AppendLineToFile("[MAX daily minima: obs and gen median, 5 percentile and minimum]",
                        TESTFile);
                    xBlock.read("[MAX daily minima:", 3, ObsFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                    xBlock.read("[MAX daily minima:", 3, WGFile);
                    LWGFunctions.AppendToFile(xBlock.block, TESTFile);
                }
                catch
                {
                    
                }

          }
          #endregion

            #region FROST/HEAT
            // Calculate values for K-S Test for  for FROST/HEAT spells for four seasons
        
            if(FrostObs.flag && FrostWg.flag) 
            {
                LWGFunctions.AppendLineToFile("[KS-test for seasonal frost/heat SPELLS distributions: Effective N, KS statistic and p-value]", TESTFile);
                for(i=0;i<4;++i)
                {
                    // frost spells
                    if(!FrostObs.w[i].empty()&&!FrostWg.w[i].empty())
                    {
                          KSTest2(FrostObs.w[i], FrostWg.w[i],out nx,out KSv,out pr);
                          LWGFunctions.AppendToFile( season[i] + "frost\t", TESTFile);
                          LWGFunctions.AppendToFile( nx.ToString() +'\t', TESTFile);
                          LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) +'\t', TESTFile);
                          LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);
                    }
                    else
                    {
                        LWGFunctions.AppendLineToFile(season[i] + "No frost spells", TESTFile);
                    }
                    
                    // continue with hot spells
                    if(!FrostObs.d[i].empty()&&!FrostWg.d[i].empty())
                    {

                          KSTest2(FrostObs.d[i], FrostWg.d[i],out nx,out KSv,out pr);

                          LWGFunctions.AppendToFile( season[i]+"heat\t", TESTFile);
                          LWGFunctions.AppendToFile( nx.ToString() +'\t', TESTFile);
                          LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) +'\t', TESTFile);
                          LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);
                   }
                   else
                   {
                    LWGFunctions.AppendLineToFile( season[i]+ "No heat spells", TESTFile);
                   }

             }
          }
          #endregion


            #region Radiation
            // Calculate T- and F- values for radiation MONTHLY and DAILY
            if (RADobs.flag && RADwg.flag)
            {

                LWGFunctions.AppendLineToFile("[KS-test for daily RAD distributions: Effective N, KS statistic and p-value]", TESTFile);
                for (i = 0; i < 12; ++i)
                {
                    if (!DRadObs.r[i].empty() && !DRadWg.r[i].empty())
                    {

                        KSTest2(DRadObs.r[i], DRadWg.r[i], out nx, out KSv, out pr);
                        LWGFunctions.AppendToFile(month[i], TESTFile);
                        LWGFunctions.AppendToFile(nx.ToString() + '\t', TESTFile);
                        LWGFunctions.AppendToFile(String.Format("{0:0.000}", KSv) + '\t', TESTFile);
                        LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", pr), TESTFile);
                        Skill.KStRad[i] = pr;
                    }
                    else
                    {
                        LWGFunctions.AppendLineToFile(month[i] + "No radiation", TESTFile);
                    }
                }


                LWGFunctions.AppendLineToFile("[RAD monthly mean: obs mean & sd, gen mean & sd, t- and f- statistics with p-values]", TESTFile);

                ttest(RADobs, RADwg, out t, out prob);
                ftest(RADobs, RADwg, out ft, out fprob);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", RADobs.mn[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", RADobs.sd[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.00}", RADwg.mn[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", RADwg.sd[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", t[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i)
                {
                    LWGFunctions.AppendToFile(String.Format("{0:0.000}", prob[i]) + '\t', TESTFile);
                    Skill.TtRad[i] = prob[i];
                }
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", ft[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

                for (i = 0; i < 12; ++i) LWGFunctions.AppendToFile(String.Format("{0:0.000}", fprob[i]) + '\t', TESTFile);
                LWGFunctions.AppendToFile(Environment.NewLine, TESTFile);

               // Paired t-test for monthly means to detect bias

                PairedTtest(RADobs, RADwg, out bias, out pt, out ppr);
                LWGFunctions.AppendLineToFile("[RAD paired t-test for monthly means to detect bias: bias, t-statistic and p-value]", TESTFile);
                LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", bias) + '\t' + String.Format("{0:0.000}", pt) + '\t' + String.Format("{0:0.000}", ppr), TESTFile);
                Skill.pBiasRad = ppr;
                Skill.BiasRad = bias;


            }
            #endregion

            LWGFunctions.AppendLineToFile("[END]", TESTFile);

           Skill.SaveSkill();
           Skill.RaiseAlarm();
         
        }  // end of Calculate 

        /// <summary> Run QTest for a site SiteName from Sitebase </summary>
        /// <param name="SiteName">Name of the site, e.g. DC</param>
        /// <param name="NumYears">Num of years</param>
        /// <param name="RandSeed">Random seed</param>
        public void RunQTest(string SiteName, int NumYears, int RandSeed)
        {
            string SitePath, STPath, TMPPath;
            string OBSFile, GENFile, TESTFile;

            LarsWGNames wgn = LarsWGNames.Instance;


            try
            {

                // Run Generator and save results in Output\base.dat

                SitePath = wgn.StatDir + SiteName + wgn.TagWGext;
                WGP wg = new WGP(SitePath);

                wg.Generate(NumYears, RandSeed, wgn.OutDir);

                // Do statistics for generated weather; do not register

                STPath = wgn.OutDir + SiteName + "WG.st";
                TMPPath = wgn.OutDir + SiteName + "WG.dat";

                Global.Statistics(STPath, false);

                // delete a temporary wheather files from a disk created by wg.Generate()
                File.Delete(TMPPath);
                File.Delete(STPath);

                // Do K-S, T- and F- test and write results in a file

                OBSFile = wgn.StatDir + SiteName + wgn.TagSTAext;
                GENFile = wgn.StatDir + SiteName + "WG" + wgn.TagSTAext;

                doTSTFile(OBSFile, GENFile);

                // Clean OutDir
                TMPPath = wgn.StatDir + SiteName + "WG" + wgn.TagWGext;

                File.Delete(GENFile);
                File.Delete(TMPPath);

                // Everything looks good

                if (wgn.WinRun)
                {
                    if (MessageBox.Show("Would you like to see performance of LARS-WG at " + SiteName + "?") == DialogResult.OK)
                    {
                        TESTFile = wgn.StatDir + SiteName + wgn.TagTSText;
                        System.Diagnostics.Process.Start("notepad.exe", TESTFile);
                    }

                }

            }
            catch (Exception s)
            {
                 MessageBox.Show(s.Message);
            } 
 
        }
        
        /// <summary> Run QTest with a single parameter: SiteName </summary>
        /// <param name="SiteName">Name of the site, e.g. DC</param>
        public void RunQTest(string SiteName)
        {
            string SitePath;

            LarsWGNames wgn = LarsWGNames.Instance;

            WGP WG;
            int NumYears, RandSeed;
            Random r = new Random();
            
            int [] Primes = new int[6] {541, 1223,1987,2741,3571,4409};

            SitePath= wgn.StatDir+SiteName+wgn.TagWGext;
            WG = new WGP(SitePath);

            NumYears = 10+(WG.LastYear - WG.FirstYear);
            if(NumYears < 40 ) NumYears = 40;
            
            
            RandSeed = Primes[r.Next(6)];

            RunQTest(SiteName, NumYears, RandSeed);


        }
    }
}
