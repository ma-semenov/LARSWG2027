using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace LARSWG
{
    /// <summary> SEmpirical distribution holds cummulative probability x[] for values y[].  </summary>
    public class SEmpirical
    {

        #region Variables
        public JDayToPeriod Day2P;

        /// <summary>Total number of observation</summary>
        public int nt;

        /// <summary>Number of bins in se-D </summary>
        private int nb;

        // Total number of elements in x[] is nb+1

        ///<summary>x[] - cummulative probability, x[0]=0, x[nb]=1</summary> 
        public double[] x;

        ///<summary>y[] - observed values, y[0]=min, y[nb]=max</summary>
        public double[] y;

        ///<summary>Mean of observed sample (True)</summary>
        public double TrueMN;

        ///<summary>Mean of se-D (Emp)</summary>
        public double EmpMN;

        // SD is reserved but not used yet
        public double TrueSD, EmpSD;

      
        #endregion

        #region Constractors

        /// <summary>Default constractor for se-D</summary>
        public SEmpirical()
        {
            nt = 0;
            nb = WGConsts.NumberOfBins;
            y = new double[nb + 1];
            x = new double[nb + 1];
 
        }

        #endregion

        #region Misc methods

 
        public int Nbins()
        {
            return(nb);
        }

        public int Ntotal()
        {
            return(nt);
        }

        public double MaxValue()
        {
            return(y[nb]);
        }

        public double MinValue()
        {
            return(y[0]);
        }
        
        /// <summary>Mean of se-D</summary>
        public double mean(int VAR)
        {
            if (!empty()) return TrueMN;
            if (VAR == WGConsts.SERIES || VAR == WGConsts.RAIN || VAR == WGConsts.RAD) return (0);
            throw new Exception("se-D is empty");
        }
        /// <summary>SD of se-D</summary>
        public double sd(int VAR)
        {
            if (!empty()) return TrueSD;
            if (VAR == WGConsts.SERIES || VAR == WGConsts.RAIN || VAR == WGConsts.RAD) return (0);
            throw new Exception("se-D is empty");
        }

        public bool empty()
        {
            if (nt > 0) return false;
            return true;
        }
        #endregion

        #region Value methods
        /// <summary> Linear returns a linear-interpolated value y for probability x. </summary> 
        private double Linear(double tx)
        {
            int c;

            if (tx < -0.0001 || tx > 1.0001) throw new Exception("Linear: problem with argument");

            if (tx < x[0] + 0.00001) return (y[0]);
            if (tx > x[nb] - 0.00001) return (y[nb]);

            c = 0;

            while (tx > x[c] && (c < nb)) ++c;

            if (x[c] == x[c - 1]) return (y[c] + y[c - 1]) / 2.0;

            return (y[c - 1] + (tx - x[c - 1]) * (y[c] - y[c - 1]) / (x[c] - x[c - 1]));
        }

        /// <summary>Evalue calculates unmodified random value from se-D</summary>
        /// <param name="FLRain">Flag=true, if se-D is for RAIN, SERIES or RAD</param>
        public double Evalue(bool Flag)
        {
            double tx = LWGFunctions.Frand();
            return (Evalue(Flag, tx));
        }

        /// <summary>Evalue calculates unmodified value from se-D for x</summary>
        public double Evalue(bool Flag, double tx)
        {
            if (!empty()) return (Linear(tx));
            if (Flag) return (0);
            throw new Exception("se-D is empty");
        }


        /// <summary>Value calculates adjusted random value from se-D</summary>
        /// <param name="FLRain">Flag=true, if se-D is for precipitation</param>
        public double Value(bool Flag)
        {
            double tx = LWGFunctions.Frand();
            return Value(Flag, tx);
        }
        /// <summary>Value calculates adjusted random value from se-D for x</summary>
        /// <param name="FLRain">Flag=true, if se-D is for precipitation</param>
        public double Value(bool Flag, double tx)
        {
            if (!empty())
            {
                double ty = TrueMN + Linear(tx) - EmpMN;
                if(ty < MinValue()) return MinValue();
                if(ty > MaxValue()) return MaxValue(); 
                return ty;
            }
            if (Flag) return (0);
            throw new Exception("se-D is empty");
        }
        #endregion
       
        #region Read/Copy/Save methods
        /// <summary>Save se-D in a file paramFile</summary>
        public void save(String paramFile) 
       {
             LWGFunctions.AppendToFile(saveToString(), paramFile);
         
       }
        /// <summary> Save to string </summary>
        /// <returns></returns>
        public string saveToString()
        {
            int i;

            // Crete String Builder to append data together, later we will save it to disk
            StringBuilder fileData = new StringBuilder();

            // Write nt, nb, TrueMN and EmpMN

            fileData.Append(String.Format("{0:0}\t{1:0}\t", nt, nb));

            // If se-D is empty, this is the end of output
            if (empty())
            {
                fileData.Append(Environment.NewLine + "se-D is empty" + Environment.NewLine);
            }
            else
            {
                fileData.AppendLine(String.Format("{0:0.00}\t{1:0.00}\t{2:0.00}\t{3:0.00}\t", TrueMN, TrueSD, EmpMN, EmpSD));

                // Write x[], y[]
                for (i = 0; i <= nb; ++i) fileData.Append(String.Format("{0:0.000}\t", x[i]));
                fileData.AppendLine();

                for (i = 0; i <= nb; ++i) fileData.Append(String.Format("{0:0.00}\t", y[i]));
                fileData.AppendLine();
            }


            return fileData.ToString();
        }



        /// <summary>Read se-D from the memory-stream</summary>
        public void read(MemoryStream inp)
        {
            throw new Exception("Method is not impleented");
        }

        /// <summary>Read se-D from TStringList fileData starting from line k</summary>
        public void read(List<String> fileData, int k)
        {

            char[] delimiters = new char[] { ' ', '\t', '\r', '\n' };
            string[] parts;

             // Read nt, nb, TrueMN and EmpMN
            
            parts = fileData[k].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
            
            // i++ moves to next element - part[]
            int i = 0;
            nt = Convert.ToInt32(parts[i++]);
            nb = Convert.ToInt32(parts[i++]);
            if (empty()) return;

            TrueMN = LWGFunctions.ConvertToDouble(parts[i++]);
            TrueSD = LWGFunctions.ConvertToDouble(parts[i++]);  
            EmpMN = LWGFunctions.ConvertToDouble(parts[i++]);
            EmpSD = LWGFunctions.ConvertToDouble(parts[i++]);

            // Read x[], y[]

            // Check if x[i] <= 1 (in ELPIS some x[i] > 1)
            parts = fileData[k+1].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
            for (i = 0; i <= nb; ++i) x[i] =Math.Min(1, LWGFunctions.ConvertToDouble(parts[i]));
   
            parts = fileData[k + 2].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
            for (i = 0; i <= nb; ++i) y[i] = LWGFunctions.ConvertToDouble(parts[i]);
        }

        /// <summary>Copy se-D into this.</summary>
        public void copy(SEmpirical A)
        {
            nt = A.nt;
            nb = A.nb;
            TrueMN = A.TrueMN;
            EmpMN = A.EmpMN;
            TrueSD = A.TrueSD;
            EmpSD = A.EmpSD;

            for (int i = 0; i <= nb; ++i)
            {
                x[i] = A.x[i];
                y[i] = A.y[i];
            }

        }
        #endregion

        #region Adjust methods
        // Adjust se-D by multiplying (ML) or adding (AD) change Delta
        // or increase SD of se-D by Delta without changing means

        ///<summary>Adjust se-D multiplying by Delta for RAIN, SERIES or RAD</summary>
        public void AdjustML(double Delta)
        {
            if (Delta < 0) throw new Exception("Delta must be > 0");
            for (int i = 0; i <= nb; ++i) y[i] = y[i] * Delta;
            TrueMN = Delta * TrueMN;
            EmpMN = Delta * EmpMN;
            TrueSD = Delta * TrueSD;
            EmpSD = Delta * EmpSD;
        }

        ///<summary>Adjust se-D adding Delta for MAX or MIN</summary>   
        public void AdjustAD(double Delta)
        {
            for (int i = 0; i <= nb; ++i) y[i] = y[i] + Delta;
            TrueMN = Delta + TrueMN;
            EmpMN = Delta + EmpMN;
        }

        ///<summary>Adjust variability of se-D by Delta</summary>   
        public void AdjustSD(double Delta)
        {
            for (int i = 0; i <= nb; ++i) y[i] = Delta * (y[i] - EmpMN) + EmpMN;

            TrueSD = Delta * TrueSD;
            EmpSD = Delta * EmpSD;

        }

        ///<summary>Initiate se-D by mixing A1*p1 + A2*p2</summary>
        public void mix(SEmpirical A1, double p1, SEmpirical A2, double p2)
        {
            // Only distribution with the same nb could be mixed

            if ((A1.nt < 1 && A2.nt < 1))
            {
                this.nt = 0;
                return;
            }

            if (p1 > 0.999 || A2.nt < 1)
            {
                this.copy(A1);
                return;
            }
            if (p2 > 0.999 || A1.nt < 1)
            {
                this.copy(A2);
                return;
            }

            if (A1.nb == A2.nb)
            {
                nb = A1.nb;
                nt = (int)(p1*A1.nt + p2*A2.nt);
                TrueMN = p1 * A1.TrueMN + p2 * A2.TrueMN;
                EmpMN = p1 * A1.EmpMN + p2 * A2.EmpMN;
                TrueSD = p1 * A1.TrueSD + p2 * A2.TrueSD;
                EmpSD = p1 * A1.EmpSD + p2 * A2.EmpSD;

                for (int i = 0; i <= nb; ++i)
                {
                    x[i] = p1 * A1.x[i] + p2 * A2.x[i];
                    y[i] = p1 * A1.y[i] + p2 * A2.y[i];
                }
            }
            else throw new Exception("Can not mix se-Ds");
        }
        #endregion
       
        #region Initialisation of se-Ds
        /// <summary>
        /// Do sd-D for dry or wet series for selected period
        /// </summary>
        /// <param name="period"> = 0-12 for monthly or 0-3 for seasons</param>
        /// <param name="CurrentDay2P">Function coverts day to period</param>
        /// <param name="DAY">Day status, WET or DRY</param>
        /// <param name="MD">Daily wether data</param>
        /// <returns></returns>
        public bool init(int period, JDayToPeriod CurrentDay2P, int DAY, MetData MD)
        
            //TODO:  alternatively:  public bool init(int period, JDayToPeriod Day2P, int DAY, MetData MD)
            //TODO:  to call init(period, new JDayToPeriod(Day2M), WET, MD)
        {
            double pr;
            int i,j,c;
            int Jday,day, Lwet,Ldry, PrevD;
        
            if (MD.size()  < 1) throw new Exception("METDATA is empty");

            Day2P = new JDayToPeriod(CurrentDay2P);

            // We calculate WetOBS and DryOBS only once for all period when method is  called first time (period = 0).
            // Later, when called for period != 0, we use values stored in WetOBS and DryOBS.
            // Periods, month or season, defined by the Day2P function

            // Populate DryOBS and WetObs

            #region Populate WetObs/DryObs once when period = 0
            if ( period == 0 ) 
            {

                // Make sure that initial values in WetOBS and DryOBS equal 0

                for(i=0;i<12;++i)
                for(j=0;j<WGConsts.MAXSER;++j)
                    Series.WetOBS[i,j]=Series.DryOBS[i,j]=0;

                MD.first();

                // Select first non-missing value
                do
                {
                    MD.next();
                    pr = MD.get(WGConsts.RAIN);
                } while (LWGFunctions.Missing(pr));


                // Start wet or dry series
	            if( pr > WGConsts.EPS) {day=WGConsts.WET; Lwet=1; Ldry=0;}
	            else {day=WGConsts.DRY; Ldry=1; Lwet=0;};

	            // Set up PrevD
	            PrevD = MD.day();

	            // Let's count DRY/WET series
                
                while(MD.next()) 
                {
	                // Get rain
	                pr = MD.get(WGConsts.RAIN);
                    Jday=MD.day();

	                // Check if some records are missing
	                if(  (LWGFunctions.Missing(pr) || (PrevD < 365) && (PrevD + 1 != Jday)) || ((PrevD == 365) && (Jday!=1 && Jday!=366)) || ((PrevD == 366) && (Jday!=1)) )
                    {
	                    // Yes, at least one record is missing, we should start a new series and count what we have already got
	                    switch (day)
                        {
	                        case WGConsts.WET:
		                        c = (Jday-Lwet%365+1);   //  first day of the series
                                if(c < 1) c = 365+c;     // Series started in one of the previous years
                                // Ldry or Lwet series can not be longer then MAXSER
                                // Series longer than MAXSER are not recorded
                                if (Lwet < WGConsts.MAXSER-1) ++Series.WetOBS[Day2P(c), Lwet]; 
                                break;

	                        case WGConsts.DRY:
		                        c = (Jday-Ldry%365+1);
                                if(c < 1) c = 365+c;     // Series started in one of the previous years
                                if (Ldry < WGConsts.MAXSER - 1) ++Series.DryOBS[Day2P(c), Ldry];
		                        break;
	                    }

                        // start new series
                        // Select next non-missing value
                        do
                        {
                            MD.next();
                            pr = MD.get(WGConsts.RAIN);
                        } while (LWGFunctions.Missing(pr));

                        if ( pr > WGConsts.EPS) {day=WGConsts.WET; Lwet=1; Ldry=0;}
	                    else {day=WGConsts.DRY; Ldry=1; Lwet=0;};

	                    PrevD = MD.day();
	                }
                    else // No missing data, count a current day into DryOBS/WetOBS
                    {
                        if (pr > WGConsts.EPS)
                            switch (day)
                            {
	                            case WGConsts.WET:
	       	                        ++Lwet;
		                            break;

                                case WGConsts.DRY:
		                            day=WGConsts.WET;
		                            c = (Jday-Ldry%365+1);      // first day of the serie
                                    if(c < 1) c = 365+c;        // Series started in one of the previous years
                                    if (Ldry < WGConsts.MAXSER - 1) ++Series.DryOBS[Day2P(c), Ldry];  
		                            Lwet=1;
		                            break;
	                       }
	                    else
	                        switch (day)
                            {
                                case WGConsts.DRY:
		                            ++Ldry;
		                            break;

                                case WGConsts.WET:
		                            day= WGConsts.DRY;
		                            c = (Jday-Lwet%365+1);
                                    if(c < 1) c = 365+c;     // Series started one of the previous years
                                    if (Lwet < WGConsts.MAXSER - 1) ++Series.WetOBS[Day2P(c), Lwet];
		                            Ldry=1;
		                            break;
                            }

	                    // reset previous day

	                    PrevD = Jday;

                    } // end if(day missing)

                } // end while

            } // end if( period == 0 ); WetOBS and DryOBS have been populated
            #endregion


            #region Initialise se-D for period
            // Creat a List from observed values for period (e.g. a month or a season)
            List<double> vt = new List<double>();

            if(DAY == WGConsts.DRY )
            {
                for(i=1;i<WGConsts.MAXSER;++i)
                    if (Series.DryOBS[period, i] > 0) 
                        for (j = 0; j < Series.DryOBS[period, i]; ++j) vt.Add((double)i);
            }
            else
            {
                for(i=1;i<WGConsts.MAXSER;++i)
                    if (Series.WetOBS[period, i] > 0)
                        for (j = 0; j < Series.WetOBS[period, i]; ++j) vt.Add((double)i);
            }

            // Do se-D
            this.init(vt,WGConsts.SERIES);
            #endregion

            return true;
     }

        ///<summary>Initilize se-D for VAR from a list of values</summary> 
        public void init(List<double> s, int VAR)
        {

            int i, si;
            double xsi, p;
    
            nt = s.Count();
    
            // Check if se-D is empty
            if(nt == 0) 
            {
                nb = 0;
                return;
            }

            nb = WGConsts.NumberOfBins;

            s.Sort();

            // Compute TrueMN and TrueSD

            LWGFunctions.MNandSD( s, out TrueMN, out TrueSD);


            //Initialise x[]

            x[0]=0.0; 
            x[nb]=1.0;
    
            // If number of observations is small, nt < nb+10, spread x[] uniformly
            if(nt < nb+10)
            {
                for(i=1;i<nb;++i) x[i] = x[i-1] + 1.0/(double)nb;
            }
            else  // Number of observations is large enough
            {
                #region Do RAIN
                if (VAR == WGConsts.RAIN)
                {
                    // Do first two bins for precipitation = 0.5 and 1 mm

                    x[1] = 1.0; // if all Rain < 0.5
                    for(i=0;i<nt;++i)
                        if((s)[i] > 0.5)
                        {
                            x[1]= (double)i/(double)nt;
                            break;
                        }
          
                    x[2] = 1.0; // if all Rain < 1.0
                    for(i=0;i<nt;++i)
                        if((s)[i] > 1.0)
                        {
                            x[2] = (double)i/(double)nt;
                            break;
                        }

                    // uniform x[] with preset probabilities for large & extreme precipitation

                    p = 0.910 - x[2];
                    if(p < 0) p=0.0;

                    for(i=3;i<nb-7;++i)   x[i] = x[i-1] + p/(double)(nb-9);

                    x[nb-7] = Math.Max(0.910,x[nb-8]);
                    x[nb-6] = Math.Max(0.940,x[nb-7]);
                    x[nb-5] = Math.Max(0.965,x[nb-6]);
                    x[nb-4] = Math.Max(0.980,x[nb-5]);
                    x[nb-3] = Math.Max(0.990,x[nb-4]);
                    x[nb-2] = Math.Max(0.996,x[nb-3]);
                    x[nb-1] = Math.Max(0.999,x[nb-2]);
                }
                #endregion

                #region DO MAX or MIN
                if (VAR == WGConsts.MAX || VAR == WGConsts.MIN) 
                {
                    // Values for extreme low 
                    x[1] = 0.01;
                    x[2] = 0.02;

                    // standard values
                    for(i=3;i<nb-2;++i) x[i] = (double)(i-2)/(double)(nb-4);

                    // extreme high temperatures
                    x[nb-2] = 0.98;
                    x[nb-1] = 0.99;
                }
                #endregion

                #region DO  SERIES
                if (VAR == WGConsts.SERIES) 
                {
                    // First two bins for series = 1 and 2 days
                    x[1] = 1.0;   // in case that all series has lenght of 1
                    for(i=0;i<nt;++i)
                        if((s)[i] > 1)
                        {
                            x[1]=(double)i/(double)nt;
                            break;
                        }
          
                    x[2]=1.0;  // in case that all series has lenght less than 1
                    for(i=0;i<nt;++i)
                        if((s)[i] > 2.0)
                        {
                            x[2]=(double)i/(double)nt;
                            break;
                        }
         
                    // uniform x[] with set probabilities for  extreme series
           
                    p = 0.910 - x[2];
                    if(p < 0) p=0.0;

                    for(i=3;i<nb-7;++i)   x[i] = x[i-1] + p/(double)(nb-9);

                    x[nb-7] = Math.Max(0.910,x[nb-8]);
                    x[nb-6] = Math.Max(0.940,x[nb-7]);
                    x[nb-5] = Math.Max(0.965,x[nb-6]);
                    x[nb-4] = Math.Max(0.980,x[nb-5]);
                    x[nb-3] = Math.Max(0.990,x[nb-4]);
                    x[nb-2] = Math.Max(0.996,x[nb-3]);
                    x[nb-1] = Math.Max(0.999,x[nb-2]);


                }
                #endregion

                // DO RAD
                if (VAR == WGConsts.RAD) 
                {
                    for(i=1;i<nb;++i) x[i] = x[i] = x[i-1] + 1.0/(double)nb;
                }
            } // end else  "Number of observations is large enough"



            #region initialise y[]

            y[0] = (s)[0];          // = min
            y[nb] = (s)[nt-1];      // = max

      
            // DO y[] SERIES
    
            if (VAR == WGConsts.SERIES)
            {
                for(i=1;i<nb;++i)
                {
                    si = (int)Math.Floor(x[i]*nt);
                    if(si<nt-1) y[i] = (s)[si]; else y[i] = (s)[nt-1];
                }
            }
            else // all other variables
            {
                for(i=1;i<nb;++i)
                {
                    si = (int)Math.Floor(x[i]*nt+0.00001);
                    xsi = x[i]*nt+0.00001 - si;
                    if(si<nt-1) y[i] = (s)[si]+xsi*((s)[si+1]-(s)[si]);
                    else y[i] = (s)[nt-1];
                }
            }
            #endregion
            
            
            // Compute EmpMN and EmpSD by generating sample of 1000 elements
            
            List<double> ts = new List<double>();
            double ty, tx;
          //  Rand2 Rand = Rand2.Instance;

            // Generate 1000 values from se-D 
            for(i=0;i<1000;++i)
            {
                //tx = Rand.value();

                tx = LWGFunctions.Frand();
                ty = Evalue(true, tx);
                ts.Add(ty);
            }

            // Compute se-D mean and sd
            LWGFunctions.MNandSD(ts, out EmpMN, out EmpSD);
        }

        /// <summary> Initialization of a se-D from METDATA database for VAR for selected month  </summary>
        /// <param name="MD">Daily weather data</param>
        /// <param name="VAR"></param>
        /// <param name="month">=0-12</param>
        public void init(MetData MD, int VAR, int month)
        {
            double xd;

            if (MD.size() < 1) throw new Exception("METDATA is empty "); 

            List<double> vt = new List<double>();
          
            // Create vt with observed data
            
            MD.first();

            while (MD.next())
            {
                if (LWGFunctions.Day2M(MD.day()) == month)
                {
                    // Populate list from observed values for month
                    xd = MD.get(VAR);
                    // For RAIN we should discount values = 0
                    if (VAR != WGConsts.RAIN)
                    {
                        if (!LWGFunctions.Missing(xd)) vt.Add(xd);
                    }
                    else if (xd > 0) vt.Add(xd);
                }
            } //end while

            // Initialise se-D

            init(vt, VAR);

         }

        /// <summary>  Initialise se-D for MAX, or MIN or RAD for "month" and "DAYSTATUS" (WET or DRY) </summary>
        /// <param name="MD">Daily weather data</param>
        /// <param name="VAR">MAX, MIN or RAD</param>
        /// <param name="month">=0-12</param>
        /// <param name="DAYSTATUS">WET or DRY</param>
        public void init(MetData MD, int VAR, int month, int DAYSTATUS)
        {
           double rn, xd;

           if (MD.size() < 1) throw new Exception("METDATA is empty ");

           List<double> vt = new List<double>();

           // Create vt with observed data

           MD.first();

            while (MD.next())
            {
                // Only use days within +-8 days around midle of the month
                if (LWGFunctions.Day2M8(MD.day()) == month)
                {
                    rn = MD.get(WGConsts.RAIN);
                    xd = MD.get(VAR);
                    if (((0 < rn) && (DAYSTATUS == WGConsts.WET) || (rn < 0.001) && (DAYSTATUS == WGConsts.DRY)) && !LWGFunctions.Missing(xd))
                        vt.Add(xd);
                }
            } 

            init(vt, VAR);
        }


        /// <summary> Initiate a seasonal se-D for spells of STATUS=HOT/FROST </summary>
        /// <param name="period">=0-4</param>
        /// <param name="STATUS">HOT or FROST</param>
        /// <param name="MD"></param>
        public void init(int period, int STATUS, MetData MD)
        {
            double tmax, tmin;
	        int i, j, c, Lfrost=0, Lhot=0, PrevD;
            bool FrostON, HotON;
	//        int[,] FrostOBS=new int[12,WGConsts.MAXSER], HotOBS=new int[12,WGConsts.MAXSER];


            if(STATUS != WGConsts.HOT && STATUS != WGConsts.FROST) throw new Exception("STATUS should be HOT or FROST");

 	        if (MD.size() < 1) throw new Exception("METDATA is empty ");

            // We have to populate FrostOBS and HotOBS only first time.
            // Then we should use calculated  ForstOBS and HotOBS.
            // IMPORTANT: This works only if you call period = 0 first

            if( period == 0 ) 
            {

                // Make sure that initial values in FrostOBS and HotOBS equals 0

	            for(i=0;i<4;++i)
                    for (j = 0; j < WGConsts.MAXSER; ++j) Series.FrostOBS[i, j] = Series.HotOBS[i, j] = 0;

	            // Go to the first record in MetDatabase
	            MD.first();

	            // Read temperature from METDATA MD skipping missing values for tmax or tmin
                do
                {
                    MD.next();
                    tmax = MD.get(WGConsts.MAX);
                    tmin = MD.get(WGConsts.MIN);
                } while (LWGFunctions.Missing(tmax) || LWGFunctions.Missing(tmin));


                // Start FROST or HOT spell
                if (tmin < WGConsts.FrostT) {FrostON = true; Lfrost=1;} else FrostON= false;
	            if(tmax > WGConsts.HotT)    {HotON=true; Lhot=1;} else HotON = false;

            	 // Set up PrevD
	            PrevD = MD.day();

	            // Let count FROST/HOT spells

                while(MD.next()) 
                {

                    // Get temp
	                tmax = MD.get(WGConsts.MAX);
                    tmin = MD.get(WGConsts.MIN);
                    var Jday = MD.day();

                    // Check if some records are missing
                    if ( ((PrevD < 365) && (PrevD + 1 != Jday)) || ((PrevD == 365) && (Jday != 1 && Jday != 366)) || ((PrevD == 366) && (Jday != 1)) ||
                        LWGFunctions.Missing(tmax) || LWGFunctions.Missing(tmin) )
                    {
                        // Yes, at least one record is missing, we should start a new spell
		                // and count what we have already got
	                    if(FrostON)
                        {
	    	                c = (MD.day()-Lfrost+1);  //  first day of the serie
                            if(Lfrost < WGConsts.MAXSER-1) ++Series.FrostOBS[LWGFunctions.Day2S(c), Lfrost];
                        }
                        if(HotON)
                        {
	    	                c = (MD.day()-Lhot+1);
                            if (Lhot < WGConsts.MAXSER - 1) ++Series.HotOBS[LWGFunctions.Day2S(c), Lhot];
	                    }

	                    // start new spells
                        if (!LWGFunctions.Missing(tmax) && !LWGFunctions.Missing(tmin))
                        {
                            if (tmin < WGConsts.FrostT) { FrostON = true; Lfrost = 1; } else FrostON = false;
                            if (tmax > WGConsts.HotT) { HotON = true; Lhot = 1; } else HotON = false;
                        }
	                    

	                    PrevD = MD.day();
                    }
                    else
                    {

                        // Count a current day into a HotOBS/FroStOBS; tmax and tmin are not missing
  
	                    switch (FrostON)
                        {
	                        case true:
	                            if(tmin < WGConsts.FrostT) ++Lfrost;
                                else
                                {
                                    c = (MD.day()-Lfrost+1); // first day of the serie
                                    if (Lfrost < WGConsts.MAXSER - 1) ++Series.FrostOBS[LWGFunctions.Day2S(c), Lfrost];
                                    Lfrost = 0;
                                    FrostON = false;
                                }
                                break;
		                    case false:
  		                        if(tmin < WGConsts.FrostT)
                                {
                                    Lfrost=1;
                                    FrostON=true;
                   
                                }
                                break;
                        }
 	                    switch (HotON)
                        {
	                         case true:
	                           if(tmax > WGConsts.HotT) ++Lhot;
                               else
                               {
                                  c = (MD.day()-Lhot+1); // first day of the serie
                                  if (Lhot < WGConsts.MAXSER - 1) ++Series.HotOBS[LWGFunctions.Day2S(c), Lhot];
                                  HotON = false;
                                  Lhot = 0;
                               }
                               break;
		                    case false:
  		                        if(tmax > WGConsts.HotT)
                                {
                                    Lhot=1;
                                    HotON=true;
                                }
                                break;
                        }

                        PrevD = MD.day();
                    } // end if-else day missing

                } // end while

            }  // End if( period == 0 )


            // Create a List from observed values for the period (e.g. a month or a season)

            List<double> vt = new List<double>();
        

            if(STATUS == WGConsts.HOT )
            {
                for(i=1;i<WGConsts.MAXSER;++i)
                    if (Series.HotOBS[period, i] > 0)
                        for (j = 0; j < Series.HotOBS[period, i]; ++j) vt.Add((double)i);
	        }
            else
            {
                for (i = 1; i < WGConsts.MAXSER; ++i)
                    if (Series.FrostOBS[period, i] > 0)
                        for (j = 0; j < Series.FrostOBS[period, i]; ++j) vt.Add((double)i);
            }
       
       
            // Do se-D

            init(vt,WGConsts.SERIES);
        }
       
        #endregion

    }

    /// <summary>// Static memory: to store WET/DRY observed series </summary>
    public struct Series
    {

        public static int[,] WetOBS = new int[12, WGConsts.MAXSER];
        public static int[,] DryOBS = new int[12, WGConsts.MAXSER];
        public static int[,] FrostOBS = new int[4, WGConsts.MAXSER];
        public static int [,] HotOBS = new int[4, WGConsts.MAXSER];

 
    }

    /// <summary> Fourier transformation class </summary>
    public class Fourier
    {
       
	    private int n;	        // a number of terms in Fourier approximation
   	    private double T;       // a period for Fourier integration
        private double omega;
        private double [] a, b;	// a[], b[] Fourier coefficients

        #region Constractors

        /// <summary> Constractor</summary>
        public Fourier()
        {
            n = 4;
            T = 365.0;
            omega = 2*WGConsts.Pi/T;
            a = new double[n];
            b = new double[n];
       	    for(int i = 0; i < n; ++ i)
            {
                a[i] = 0;
	            b[i] = 0;
            }
        }

        #endregion

        #region Initialization
        ///<summary>Calculate Fourier coeficients from a given function y[] of size M</summary>
        public void init(int M, double [] y)
       {
 		    // y[]-  M values of function y on [0,T] at equal intervals
            
            double[] x =  new double[20];
		    int j,k;

            // compute x[] at equal interval T/M starting from T/(2*M)
            for(x[0]=T/(2*M),j=1; j<M; ++j) x[j] = x[j-1] + T/M;

            // calculating of the k-th Fourier coeffisient, k=0,..n-1

	        for(k=0;k<n;++k)
            {
                // This is an integral of a function = (y*cos(omega*k*x)) on [0,T]
      	        a[k]=0;b[k]=0;
		        for(j=0;j<M;++j)
                {
           	        a[k] += y[j]*Math.Cos(omega*k*x[j]);
		 	        b[k] += y[j]*Math.Sin(omega*k*x[j]);
	   	        }

	   	        a[k] = a[k]*2/M;
	   	        b[k] = b[k]*2/M;
	        }
        }

        ///<summary>Initialte Fourier distribution by mixing A1 and A2 with scaling p1 and p2</summary> 
        public void mix(Fourier A1, double p1, Fourier A2, double p2)
        {
                for(int i=0;i<n;++i)
                {
                    a[i] = p1*A1.a[i]+ p2*A2.a[i];
                    b[i] = p1*A1.b[i]+ p2*A2.b[i];
                }
        }

        #endregion

        #region Functions

         /// <summary>Get Fourier value at day</summary>
         public double value(int day)
        {
            int i;
 	        double  value = a[0]/2;;

	        for(i=1;i<n;++i) value += b[i]*Math.Sin(omega*i*day)+a[i]*Math.Cos(omega*i*day);

	        return value;
        }

        ///<summary>Save Fourier coefficient in paramFile</summary>
         public void save(string paramFile)
         {
	        int i;

            for(i=0;i<n;++i) LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", a[i]) + "\t", paramFile);
            LWGFunctions.AppendLineToFile(Environment.NewLine, paramFile);

            for(i=0;i<n;++i) LWGFunctions.AppendLineToFile(String.Format("{0:0.000}", b[i]) + "\t", paramFile);
            LWGFunctions.AppendLineToFile(Environment.NewLine, paramFile);
        }

        #endregion
 
    }
 



}
