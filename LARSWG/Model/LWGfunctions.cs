using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NUnit.Framework;

namespace LARSWG
{
    public delegate int JDayToPeriod(int n);



    public class LWGFunctions
    {
        public static char[] delimiters = new char[] { ' ', '\t' };
        public static char[] EOL = new char[] { '\n', '\r' };

        private static object TheLock = new object();

  /// <summary>Return sorted list of site names form larswg.rex</summary>
        public static List<String> LoadSiteNames(String path)
        {
            List<string> tmp;
            List<string> lines;
            

            List<string>  sites = new List<string>();

            if (File.Exists(path))
            {
                lines = LWGFunctions.ReadFileToStringList(path);
                
                foreach(var line in lines)
                {
                    if (line.Length > 0)
                    {
                        tmp = line.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                        sites.Add(tmp[0]);
                    }
                }
            }

            sites.Sort();

            return sites;
        }

  /// <summary> Convert string input to double taking into account Culture: comma or point </summary>
  /// <param name="input"></param>
  /// <returns>"double"</returns>
  /// <exception cref="Exception"></exception>
        public static double ConvertToDouble(string input)
        {
            char[] separator = {',', '.'};

            input = input.Trim();

            
            if (input.Split(separator).Length == 1) return Convert.ToDouble(input);

            if (input.Contains(",") && input.Split(',').Length == 2)
            {
                return Convert.ToDouble(input, LarsWGNames.commaCulture);
            }

            if (input.Contains(".") && input.Split('.').Length == 2)
            {
                return Convert.ToDouble(input, LarsWGNames.pointCulture);
            }

            throw new Exception("ConvertToDouble using Culture failed");
        }

        #region Read methods

        /// <summary>Return the line number of a tag from fileData</summary>
        public static int FindTag(List<String> fileData, string tag)
        {
            return fileData.IndexOf(tag);
        }

        /// <summary>Read FileName as list of strings</summary>
        public static List<string> ReadFileToStringList(string FileName)
        {
            if (File.Exists(FileName))
            {
                String fileData = File.ReadAllText(FileName);
                fileData = fileData.Replace("\r\n", "\n");
                return fileData.Split(EOL, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
        
            throw new Exception("Error reading file " + FileName);
        }

        /// <summary> Return string from section, return null if section is not found </summary>
        public static string ReadStrFmSection(List<string> fileData, string section)
        {
            string str = fileData.Find(item => item.Substring(0, Math.Min(item.Length,section.Length)).ToUpper() == section.ToUpper());
            if (str == null) return null;

            // if (str == null) throw new Exception(section + "is not found");

            return fileData[fileData.IndexOf(str) + 1];
        }

        /// <summary>Return List of strings from section </summary>
        public static List<String> ReadListFmSection(List<String> fileData, string section)
        {
            List<String> list = new List<String>();

            string str = fileData.Find(item => item.Substring(0, Math.Min(item.Length, section.Length)).ToUpper() == section.ToUpper());
            if (str == null) throw new Exception(section + "is not found");

            int i= fileData.IndexOf(str) + 1;
            while (fileData.Count() > i && 0 != String.Compare(fileData[i], 0, "[", 0, 1))
            {
                list.Add(fileData[i].Trim());
                i++;
            }

            return list;
        }

        /// <summary> Read int from Section </summary>
        public static int ReadIntFmSection(List<String> fileData, string section)
        {
            string str = fileData.Find(item => item.Substring(0, Math.Min(item.Length, section.Length)).ToUpper() == section.ToUpper());
            if (str == null) throw new Exception(section + "is not found");

            return Convert.ToInt32(fileData[fileData.IndexOf(str) + 1]);
        }

        /// <summary> Read double from Secion </summary>
        public static Double ReadDoubleFmSection(List<String> fileData, string section)
        {
            string str = fileData.Find(item => item.Substring(0, Math.Min(item.Length, section.Length)).ToUpper() == section.ToUpper());
            if (str == null) throw new Exception(section + "is not found");
            return LWGFunctions.ConvertToDouble(fileData[fileData.IndexOf(str) + 1]);
        }


        public static string GetSiteNameFromSTfile(string stFilePath)
        {
            List<string> fileData = new List<string>();

            fileData = ReadFileToStringList(stFilePath);

            string name = ReadStrFmSection(fileData, "[SITE]").Trim();

            return name;

        }


        #endregion

        #region Write to file methods

        /// <summary>Append "text" as line (with Environment.NewLine) to FileName</summary>
        public static void AppendLineToFile(String text, String fileName)
        {
                // Open File for appending data
                using (StreamWriter w = File.AppendText(fileName))
                {
                    w.Write(text + Environment.NewLine);
                    
                }
        }
        
        /// <summary>Append "text" to FileName</summary>
        public static void AppendToFile(String text, String fileName)
        {
                // Open File for appending data
                using (StreamWriter w = File.AppendText(fileName))
                {
                    w.Write(text);
                }
        }
        
        /// <summary>Write to fileName overwriting its content</summary>
        public static void WriteToFile(String text, String fileName)
        {
                // Open File; overwrite its content with text
                using (StreamWriter w = new StreamWriter(fileName, false))
                {
                    w.Write(text);
                }
        }

        #endregion
        
        
 
        #region Compare values
        public static bool AreEqual(double x, double y)
        {
            if (Math.Abs(x - y) < WGConsts.EPSI) return true;
            return false;
        }

        public static bool Missing(double x)
        {
            return AreEqual(x, WGConsts.MissingValue);
        }
        #endregion
        
      
        #region Date manipulation methods
        
        public static bool IsLeapYear(int year)
        {

            if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0) return true;
                    return false;
                }
                return true;
            }
            return false;
        }


        /// <summary>Function translate Julian day to season number </summary>
        public static int Day2S (int day)
        {
            // 0 - winter
            // 1 - spring 
            // 2 - summer
            // 3 - autumn 
        int i, season = -1;

        int [] S = new int[4]{60,152,244,335};
        
	    if(day <= S[0] || day > S[3] ) return(0);

	    for(i=0;i<3;++i)
            if (S[i] < day && day <= S[i + 1])
            {
                season = i + 1;
                break;
            }

        return season;
        }

        /// <summary> Function translate (dayOfYear, Year) to month number, e.g.  5 Jan -> 0 </summary>

        public static int Day2Mnew(int dayOfYear, int year)
        {
            return new DateTime(year, 1, 1).AddDays(dayOfYear - 1).Month - 1;
        }


        // this function does not account for the leap year, so it is not correct for Feb 29
        public static int Day2M(int day)
         {

            int month;
            int[] M = new int[12] { 31, 59, 90, 120, 151, 181, 212, 243, 273, 304, 334, 366 };

            if(day > M[11] || day < 0) throw new Exception("Jday is incorrect");

	        for(month=0;month<12;++month) if(day <= M[month]) break;

            return (month);
         }

        /// <summary>Function computes 3 months k1, k2 and k3 with probabilities p1 (p2=1-p1), 
        // se-D for k1 and k2 will be mix to get se-D for the day d, e.g.
        // if d=14 then k1 = 0, p1 = 29/30, k2=11, p2= 1/30, k3 = 1
        // months are numbered from 0 to 11, k1 is between k2 and k3
        /// </summary>
        public static void SelectMonth4Mix(int d, out int k1, out double p1, out int k2, out int k3)
        {
            int m, day;
            double x;

            // calculate day and month
            m = Day2M(d);
            day = d-M2Day(m,1);

            if(day <= 15) 
            {
                k1 = m;
                k2 = (m == 0) ? 11 : (k1-1);
                k3 = (k1 + 1) % 12;
                x= 1.0 - (15.0 - (double)day)/31.0;
            }
            else
            {
                k1 = m;
                k2 = (k1+1)%12;
                k3 = (m==0)?11:(k1-1);
                x= 1.0-((double)day-15.0)/31.0;
            }

            // p1 is always > 0.5
            p1 = x;
        }

        /// <summary> Translate month into first day of the month as a Julian day, e.g. Fed - 32 </summary>
        public static int M2Day(int month, int year)
        {
            int[] M = new int[] { 1, 32, 60, 91, 121, 152, 182, 213, 244, 274, 305, 335 };
            int[] Mleap = new int[] { 1, 32, 61, 92, 122, 153, 183, 214, 245, 275, 306, 336 };

            if (IsLeapYear(year)) return Mleap[month];
            return (M[month]);
        }


        /// <summary> If moth.8 < day < moth.23, return month, otherwise -1 </summary>
        public static int Day2M8(int day)
        {

            int month;
            int[] M = new int[12]{31,59,90,120,151,181,212,243,273,304,334,366};

            if(day > M[11] || day < 0) throw new Exception("Jday is incorrecrt");

            for(month=0;month<12;++month) if((M[month]-22 <= day) && (day <= M[month]-7)) return month;
            return -1;
        }

        #endregion

        #region Sun hours to radiation
        // Algorithm to translate sun ours to radiation
        // Sun2Rad translates sunshine hours to radiation and
        // calculates max/min radiation and max sun shine hours
        // for the location
        //
        //	day - day in a year
        // latitude - latitude of a site, degree
        // MinRad, MaxRad - radiation, MJ/m2*day
        //	return value is radiation, MJ/m2

        // The following relationship between daily radiation and sun shine hours
        // has been tested in the places between 35 degree S and 65 degree N
        //(Rietveld, Agric.Meteor. 1978, 19, 243-252)
        //
        //	Rad = RadA(a + b*Sun/MaxSun), where RadA - Angot value (radiation on
        // the top of atmosphere), MaxSun astronomical daylenght
        //
        //	The following linear relations have been used:
        //
        //		a = 0.1+0.24*Sun/MaxSun
        //
        //		b = 0.78 -0.44*Sun/MaxSun
        //
        //		where Sun is the relative number of sun shine hours

        /// <summary> Computes radiation from sun hours </summary>
        /// <param name="day">day of year</param>
        /// <param name="lat"latitude></param>
        /// <param name="Sun">sun hours</param>
        /// <param name="MinRad">minimum possible radiation</param>
        /// <param name="MaxRad">maximum possible radiation</param>
        /// <returns>radiation, Mj/m2 per day</returns>
        public static double Sun2Rad(int day, double lat, double Sun, out double MinRad, out double MaxRad)
        {
          double x,sd, h, RadA, xlat, Pi=3.14159265, scon =1370; // W/m2
          double a,b, Rad,MaxSun;
        // Change from degree to radian
	        xlat = lat*2*Pi/360;

        //solar declination
	       sd = 0.41*Math.Cos(2.0*Pi*(day-172.0)/365.0);
           x= -Math.Tan(xlat)*Math.Tan(sd);
           if(x>1) x=1;
           if(x<-1) x=-1;
	        h = Math.Acos(x);

        // This is  daylenght
           MaxSun = 24*h/Pi;

        //radiation at the top of the atmosphere in MJ/m2 per day

	        RadA = 0.000001*(86400.0/Pi)*scon*1.035*(h*Math.Sin(xlat)*Math.Sin(sd)+Math.Cos(xlat)*Math.Cos(sd)*Math.Sin(h));
        // MaxSun = 0

	        if (MaxSun < 0.001)
            {
             MaxRad=0;
             MinRad=0;
             Rad=0;
             return(Rad);
            }

            //If sunshine is zero, then a = 0.10

            MinRad = (RadA * 0.1);     // radiation (MJ/m2) = (ra*a)/1000000

            // If sunshine == daylength, then a= 0.34, b=0.34

            MaxRad = RadA * 0.68;

            // translate sun to radiation
            a = 0.1 + 0.24 * Sun / MaxSun;
            b = 0.78 - 0.44 * Sun / MaxSun;
            Rad = RadA * (a + b * Sun / MaxSun);

            return (Rad);
        }

        /// <summary> Computes radiation from sun hours </summary>
        public static double Sun2Rad(int day,double lat, double Sun)
        {
          double x , y;
          return (Sun2Rad(day, lat, Sun, out x, out y));
        }
        #endregion

        /// <summary>Computes mean and sd of list s </summary>
        public static void MNandSD(List<double> s, out double mean, out double sd)
        {

            double xmean, x, value;
            int nt = s.Count;

            // Compute mean and sd if nt > 0
            if (nt > 0)
            {
                xmean = 0;
                x = 0;
                for (int i = 0; i < nt; ++i)
                {
                    xmean += s[i];
                    x += s[i]*s[i];
                };

                mean = xmean / nt;
                value = x / nt - mean*mean;
                if (value > 0) sd = Math.Sqrt(value); else sd = 0;

            }
            else

                throw new Exception("Vector is empty");

        }

        /// <summary>Initialise Frand with seed </summary>
        public static void FrandInit(Int32 seed)
        {
            Rand2 RAND = Rand2.Instance;
            RAND.init(seed);
        }


        /// <summary>Return random number in [0,1] </summary>
        public static double Frand()
        {
                Rand2 RAND = Rand2.Instance; 
                return(RAND.value()); 
         }

        #region PET: PenmanReduced

        /// <summary> Sirius2005. </summary>
        public static double PenmanReduced(double rad, double tmean, double tmin, double alpha)
        {
            // we assume that vp = HVAPP(tmin) satirated at min temperature and wind = 3 m/s
            double wind = 3;
            var vpd = Math.Max(0, HVAPP(tmean) - HVAPP(tmin));
            return PriestleyTaylorET(rad, tmean, alpha) / alpha + 4.92 * (1.0 + 0.42 * wind) * vpd / (28.4 * (HSLOP(tmean) + 0.66));
        }

        #endregion

        #region PET: PriestleyTaylorET
        /// <summary>Return potential ET using Saturated vapour pressure at temperature T </summary>
        /// <param name="Rad">rad, Mj/m day</param>
        /// <param name="Tmean">tmean, daily mean temperature</param>
        /// <returns></returns>
        public static double PriestleyTaylorET(double rad, double tmean, double alpha)
        {
            double RN, PTAY, hslop;

            // Calculate Priestley/Taylor ET

            // Note, the functions HVAPP(T) and HSLOP(T) return respectively the
            // saturated vapour pressure and slope of the SVP - temperature curve
            // at temperature T

            // sema 11/7/2000 alpha = 1.7 used to account for ET in Arizona
            //                1.4 used for Braun (OTC) and 3.5 for Guis
            //                1.5 elsewhere
            // for Eline      1.35

            RN = -0.1 + 0.241 * rad;
            hslop = LWGFunctions.HSLOP(tmean);
            PTAY = alpha * hslop * RN / (hslop + .66);
            if (PTAY < 0) PTAY = 0;
            return (PTAY);
        }
        /// <summary>Slope of saturated vapour pressure temperature curve at temperature T </summary>
        public static double HSLOP(double T)
        {
           double TT, TK, A;
	        TT= 273.16;
	        TK=273.15+T;
	        A=10.79574*TT/(TK*TK)-5.02800/(Math.Log(10.0)*TT)+
		        1.50475E-4*Math.Pow(10.0, (-8.2969*((TT/TK)-1)))*Math.Log(10.0)*8.2969/TK+
		        0.42873E-3*Math.Pow(10.0, (4.76955*(1.0-(TK/TT))))*Math.Log(10.0)*TK/(TT*TT);

             A=A*LWGFunctions.HVAPP(T)*Math.Log(10.0);
             return A;

        }

        /// <summary>Saturated vapour pressure at temperature T </summary>
        public static double HVAPP(double T)
        {
              double TT, TK, EW;
              TT=273.16;
              TK=T+273.15;
              EW=10.79574*(1.0-TT/TK)-5.028*Math.Log(TK/TT)/Math.Log(10.0)+
	              1.50475E-4*(1.0-Math.Pow(10.0, (-8.2969*(TK/TT-1.0))))+
		            0.42873E-3*(Math.Pow(10.0, (4.76955*(1.0-TT/TK)))-1.0)+.78614;
            return Math.Pow(10.0, EW);
        }
        #endregion

        /// <summary>Calculates distance in km between two points (lon1, lat1) and (lon2, lat2)</summary>
        /// <param name="lon1">Lon, degree</param>
        /// <param name="lat1">Lat, degree</param>
         /// <returns>Distance, km</returns>
        public static double DistanceLatLon(double lon1, double lat1, double lon2, double lat2)
        {
            // The method calculate the distance in (km) between two points on the earth,
            // defined by thier latitude and longitude in degrees (Lon1,Lat1) and
            // (Lon2,Lat2). It calculates the great circle distance on the basis
            // of spherical trigonometry, and assume that 1 min of arc is 1 nautical
            // mile 1.85 km

            double d;

            // convert degrees to radian, because sin() and cos() use radians

            lat1 = lat1*WGConsts.Pi/180.0;
            lon1 = lon1*WGConsts.Pi/180.0;
            lat2 = lat2*WGConsts.Pi/180.0;
            lon2 = lon2*WGConsts.Pi/180.0;

            // calculate distance, acos returns radians

            d = 1.852*60*(180.0/WGConsts.Pi)*Math.Acos(Math.Sin(lat1)*Math.Sin(lat2)+Math.Cos(lat1)*Math.Cos(lat2)*Math.Cos(lon2-lon1));

            return d;

        }
        
        #region  Betta function
        public static double betai(double a, double b, double x)
        {
	        double bt;

	        if (x < 0.0 || x > 1.0) throw new Exception("Bad x in routine betai");

	        if (x == 0.0 || x == 1.0) 
                bt=0.0;
            else
                bt = Math.Exp(gammln(a + b) - gammln(a) - gammln(b) + a * Math.Log(x) + b * Math.Log(1.0 - x));

	        if (x < (a+1.0)/(a+b+2.0))
		        return bt*betacf(a,b,x)/a;
	        else
		        return 1.0-bt*betacf(b,a,1.0-x)/b;
        }
        /* (C) Copr. 1986-92 Numerical Recipes Software*/

        public static double betacf(double a, double b, double x)
        {

	        int m,m2;
	        double aa,c,d,del,h,qab,qam,qap;

	        qab=a+b;
	        qap=a+1.0;
	        qam=a-1.0;
	        c=1.0;
	        d=1.0-qab*x/qap;
	        if (Math.Abs(d) < WGConsts.FPMIN) d=WGConsts.FPMIN;
	        d=1.0/d;
	        h=d;
	        for (m=1;m<=WGConsts.ITMAX;m++) {
		        m2=2*m;
		        aa=m*(b-m)*x/((qam+m2)*(a+m2));
		        d=1.0+aa*d;
		        if (Math.Abs(d) < WGConsts.FPMIN) d=WGConsts.FPMIN;
		        c=1.0+aa/c;
		        if (Math.Abs(c) < WGConsts.FPMIN) c=WGConsts.FPMIN;
		        d=1.0/d;
		        h *= d*c;
		        aa = -(a+m)*(qab+m)*x/((a+m2)*(qap+m2));
		        d=1.0+aa*d;
		        if (Math.Abs(d) < WGConsts.FPMIN) d=WGConsts.FPMIN;
		        c=1.0+aa/c;
		        if (Math.Abs(c) < WGConsts.FPMIN) c=WGConsts.FPMIN;
		        d=1.0/d;
		        del=d*c;
		        h *= del;
		        if (Math.Abs(del-1.0) < WGConsts.EPSI) break;
	        }
	        if (m > WGConsts.ITMAX)
  	        MessageBox.Show("a or b too big/ITMAX too small in betacf", "Error", MessageBoxButtons.OK);

	        return h;
        }
        
        public static double gammln(double xx)
        {
            double x, y, tmp, ser;
            
            double[] cof = new double[6] {76.18009172947146,-86.50532032941677,
		                                24.01409824083091,-1.231739572450155,
		                                0.1208650973866179e-2,-0.5395239384953e-5};
            int j;

            y = x = xx;
            tmp = x + 5.5;
            tmp -= (x + 0.5) * Math.Log(tmp);
            ser = 1.000000000190015;
            for (j = 0; j <= 5; j++)
            {
                ser += cof[j] / ++y;
            }

            return -tmp + Math.Log(2.5066282746310005 * ser / x);
        }

        public static double invxlogx(double y)
        {
	        const double ooe = 0.367879441171442322;
	        double t,u,to=0.0;

	        if (y >= 0.0 || y <= -ooe) 
                throw new Exception("invxlogx: no such inverse value");
 	        if (y < -0.2) 
                u = Math.Log(ooe-Math.Sqrt(2*ooe*(y+ooe)));
	        else 
                u = -10.0;
	        do 
            {
		        u += (t=(Math.Log(y/u)-u)*(u/(1.0+u)));
		        if (t < 1.0e-8 && Math.Abs(t+to)<0.01*Math.Abs(t)) break;
		        to = t;
	        } while (Math.Abs(t/u) > 1.0e-15);	
	    
            return Math.Exp(u);
        }
        #endregion



        public static void Isodate2ymd(int isodate, out int year, out int month, out int day, out int jday)
        {
            day = isodate%100;
            isodate /= 100;
            month = isodate%100;
            isodate /= 100;
            year = isodate;

            jday = LWGFunctions.M2Day(month - 1, year) + day - 1;
        }
    }

    public class MDate
    {

        public int iJDay;
        public int iYear;


        public int Year() { return iYear; }

        public int JDay() { return iJDay; }

        public MDate(int year, int jday) { Init(year, jday); }

        void Init(int year, int jday) { iYear = year; iJDay = jday; }

        /// <summary>  Check if this >= cDate </summary>
        /// <param name="cDate">MDate</param>
        /// <param name="orEquiv">Return true, if orEquiv = true</param>
        /// <returns></returns>
        public bool isLaterThan(MDate cDate, bool orEquiv = false)
        {
            if (iYear > cDate.iYear) return true;
            if ((iYear == cDate.iYear) && orEquiv && (iJDay == cDate.iJDay)) return true;
            if ((iYear == cDate.iYear) && (iJDay > cDate.iJDay)) return true;
            return false;
        }

        /// <summary>  Check if this > (year, day) </summary>
        public bool isLaterThan(int year, int day)
        {
            if (iYear > year) return true;
            if ((iYear == year) && (iJDay > day)) return true;
            return false;
        }

        /// <summary>  Check if this ==  cDate </summary>
        public bool SameDate(MDate Dt)
        {
            return (this.iJDay == Dt.iJDay) && (this.iYear == Dt.iYear);
        }

        /// <summary>  Check if this > (year, day)</summary>
        public bool SameDate(int yr, int jday)
        {
            return (this.iJDay == jday) && (this.iYear == yr);
        }

    }
}
