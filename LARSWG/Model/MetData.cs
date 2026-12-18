 
//#define MetdataH

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace LARSWG
{

    /// <summary>Struct to hold single daily record </summary>
    public struct RECORD
    {
        public int year;
        public int day;
        public double max, min, rad, rain;
    };

    /// <summary>MatData reads and holds observed daily records</summary>
    public class MetData
    {

        LarsWGNames wgn = LarsWGNames.Instance;

        int NumFiles;				    // Number of weather files to read
        List<String> WeathrFile;        // list of names of weather files
        public string PathToWeaFiles;   // Path to weather files
		public List<RECORD>  d;         // List of records
		int TotalR;				  	    // total number of records in METDATA
		int CntR;					    // Internal counter, =0 at the beginning
        private bool FLAgMIP = false;   // FLAgMIP = true, for AgMIP-formatted weather files 


	
		public double lat,lon,alt;	 	// latitude, longitude, altitude
        public double CO2;
		public String SiteName ;		// site name
		public int N; 			       	// number of observed years
        public int FirstYear, LastYear; // First and last observed years
        public String ErrorFile;        // error file
 
        // a position of a variable in a FORMAT line and a total number of variable
        // Could be also used as a Flag if a variable is present
        public int Ptotal,Pyear,Pmonth,Pday,Pisodate, Pjday,Pmin,Pmax,Prain,Prad,Psun;

        /// <summary>  A constructor of MetData </summary>
        /// <param name="Site">Full path to a st-file</param>
        public MetData(String Site)
        {
            // Create path to ErrorFile
            ErrorFile = wgn.ErrorFile;    
 

            // Site is a name of st-file
            if (!ReadConfigSite(Site)) throw new Exception("Program terminated: read ERROR.TXT");

            // Read observed weather data
            switch (ReadObservedData())
            {
                case 0:
                    throw new Exception("Program terminated: read ERROR.TXT");
                case 1:
                    // If errors detected in weather records, read Error.txt file and exit the program
                    if (wgn.WinRun)
                    {
                        if (MessageBox.Show("Possible errors: Do you want to read Error.txt?", "Errors in input", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            Process.Start("notepad.exe", ErrorFile);
                    }
                    break;
            }

            // Set internal counter to 0

            CntR = 0;

        }

 
		/// <summary>  ReadConfigSite  </summary>
       public bool ReadConfigSite(String Site)
        {
            List<String> Data, tmp, lineData;
            String line;

            //   File does not exist
            if ( !File.Exists(Site)) 
	        { 
                LWGFunctions.AppendLineToFile("Can not open " + Site + " for input", ErrorFile);
                return(false);
	        }

            PathToWeaFiles = Path.GetDirectoryName(Site);

	
            tmp = LWGFunctions.ReadFileToStringList(Site);
            // remove all empty space in st-file
            Data = new List<String>();
            foreach (var x in tmp) Data.Add(x.Trim());
 
            // Find entry [SITE], [LAT, LON and ALT], [WEATHER FILES] or [END]

            SiteName = LWGFunctions.ReadStrFmSection(Data, "[SITE]"); 
            
            WeathrFile = LWGFunctions.ReadListFmSection(Data, "[WEATHER FILES]");

		    if (Path.GetExtension(WeathrFile[0]) == ".AgMIP") FLAgMIP = true;
		    else FLAgMIP = false;

            NumFiles = WeathrFile.Count();

            
            lat = lon = alt = CO2 = -99;

            line = LWGFunctions.ReadStrFmSection(Data, "[LAT, LON and ALT]");
            lineData = line.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

            try
            {
                lat = LWGFunctions.ConvertToDouble(lineData[0]);
                lon = LWGFunctions.ConvertToDouble(lineData[1]);
                alt = LWGFunctions.ConvertToDouble(lineData[2]);
                line = LWGFunctions.ReadStrFmSection(Data, "[CO2]");
                if (line != null) CO2 = LWGFunctions.ConvertToDouble(line);
                else CO2 = WGConsts.BSCO2;
            }
            catch (Exception ex)
            {
                LWGFunctions.AppendLineToFile("Problem with (lat, lon, alt) or CO2" + ex.ToString(), ErrorFile);
                return (false);
            }
           
            line = LWGFunctions.ReadStrFmSection(Data, "[FORMAT]");
            line = line.ToUpper();
            lineData = line.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

		    Ptotal = lineData.Count;
            Pyear = lineData.IndexOf("YEAR");
            Pmonth = lineData.IndexOf("MONTH");
            Pday = lineData.IndexOf("DAY");
            Pjday = lineData.IndexOf("JDAY");
		    Pisodate = lineData.IndexOf("ISODATE");
            Pmin = lineData.IndexOf("MIN");
            Pmax = lineData.IndexOf("MAX");
            Prain = lineData.IndexOf("RAIN");
            Prad = lineData.IndexOf("RAD");
            Psun = lineData.IndexOf("SUN");

            if(Data.IndexOf("[END]") > 0)
                return true;
            else
                return false;
        }

        /// <summary> Read observed daily weather from files. 
        /// ReadConfigSite must to be called first to obtain FORMAT
        /// </summary>
        /// <returns>
        /// 0, if weather files are missing; 
        /// 1, if there are problems with daily data
        /// 2, everything OK
        /// </returns>
        public int ReadObservedData()
        {
            int k, count, countNumYears=0; 
            int isodate, year, day, month,jday, PrevDAY, PrevYEAR;
            double  min, max, rain, rad, sun, xmin,xmax;
            int ReturnValue=2;
            RECORD dtmp;

            List<String> Data;
            List<String> lineData;

            // Let's do it year by year
             d = new List<RECORD>();
            // 


            for(k=0;k<NumFiles;++k)
            {
                string currentWeaFile = PathToWeaFiles +"\\"+ Path.GetFileName(WeathrFile[k]);
               // Can not open input file, something siriously wrong
                if (!File.Exists(currentWeaFile))
                {
                  LWGFunctions.AppendLineToFile("Can not open " + currentWeaFile + " for input", ErrorFile);
	              return(0);
                }
              
                // Set PrevYEAR/DAY to 0
                PrevYEAR = 0;
                PrevDAY = 0;
                countNumYears =0;

                Data = LWGFunctions.ReadFileToStringList(currentWeaFile);

            #region read data fromWeathrFile[k]

                count = 0;
  
              foreach (string metData in Data)
              {
                  // Skip empty line, or if AgMIP, skip 5 first lines
                  if (metData.Length == 0 || (FLAgMIP && count++ < 5)) continue;
 
                 // read data from line removing empty entries
                 lineData = metData.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                 
                 // if lineData contains less values than Ptotal, skip this line and continue

                 if (Ptotal > lineData.Count) continue;
                 
                 // We assume that all values are missing
                 isodate = year=jday=day=month=-99;
                 min=max=rain=rad=sun=-99;

                    // and then assign actual values
                  try
                  {
                      if (Pisodate > -1)
                      {
                          isodate = Convert.ToInt32(lineData[Pisodate]);
                          LWGFunctions.Isodate2ymd(isodate, out year, out month, out day, out jday);
                      }
                      else
                      {
                          if (Pyear > -1) year = Convert.ToInt32(lineData[Pyear]);
                          if (Pmonth > -1) month = Convert.ToInt32(lineData[Pmonth]);
                          if (Pday > -1) day = Convert.ToInt32(lineData[Pday]);
                          if (Pjday > -1) jday = Convert.ToInt32(lineData[Pjday]);

                          // if Julian day is not in input then calculate from d and month
                          if (Pjday < 0 && (Pday < 0 || Pmonth < 0))
                          {
                              LWGFunctions.AppendLineToFile("JDAY can not be calculated from your weather data", ErrorFile);
                              return (0);
                          }

                          if (Pjday < 0) jday = LWGFunctions.M2Day(month - 1, year) + day - 1;
                      }

                      if (Pmin > -1) min = LWGFunctions.ConvertToDouble(lineData[Pmin]);
                      if (Pmax > -1) max = LWGFunctions.ConvertToDouble(lineData[Pmax]);
                      if (Prain > -1) rain = LWGFunctions.ConvertToDouble(lineData[Prain]);
                      if (Prad > -1) rad = LWGFunctions.ConvertToDouble(lineData[Prad]);
                      if (Psun > -1) sun = LWGFunctions.ConvertToDouble(lineData[Psun]);

                  }
                  catch (Exception ex)
                  {
                      Console.WriteLine(ex.Message);
                  }

                  // validate data 
                 // If ELPIS = true, then skip all records for (year < 1985) or (2015 < year) (CMIP6 baseline 1985-2015)
                 // all generated years are < 1000 and must be processed

                  if (wgn.FLElpis && (1000 < year) && (year < 1985 || 2015 < year)) continue;

                // No chronological order, better to check the input file
	            if( (year == PrevYEAR)&&( jday <= PrevDAY || jday < 1 || jday > 366 ) )
                {
       	            LWGFunctions.AppendLineToFile("No chronological order in weather file "+year.ToString()+"\t"+jday.ToString(), ErrorFile);
       	            return(0);
                }

                // Count number of years in observed data
                if (year != PrevYEAR)  ++countNumYears; 


                // Problems with temperature; 
                // The highest temperature ever recorded on Earth was 136 Fahrenheit (58 Celsius) in the Libyan desert.
                // The coldest temperature ever measured was -126 Fahrenheit (-88 Celsius) at Vostok Station in Antarctica  to account for extreme in F

                if (!LWGFunctions.Missing(min) && (min < -90 || min > 75))
                {
       	           LWGFunctions.AppendLineToFile("Temp min is likely incorrect in" + "\t"+ WeathrFile[k]+ "\tmin=" + min.ToString()+ " on "+ day.ToString() + "."+month.ToString() + "."+ year.ToString(), ErrorFile);
                   min = WGConsts.MissingValue;
                   ReturnValue=1;
                }

                if (!LWGFunctions.Missing(max) && (max < -90 || max > 75))
                {
	                LWGFunctions.AppendLineToFile("Temp max is likely incorrect in " + WeathrFile[k] + "\tmax=" + max.ToString() + " on " + day.ToString() + "." + month.ToString() + "." + year.ToString(), ErrorFile);
                    max = WGConsts.MissingValue;
                    ReturnValue=1;
                }

                if (!LWGFunctions.Missing(min) && !LWGFunctions.Missing(max) && (min > max))
                {
    	            LWGFunctions.AppendLineToFile("Temp min > max " + WeathrFile[k] + "\tmin=" + min.ToString() + " on " + day.ToString() + "." + month.ToString() + "." + year.ToString(), ErrorFile);
                    max = WGConsts.MissingValue;
                    min = WGConsts.MissingValue;
                    ReturnValue=1;
                }

                // Problems with rain
                // Maximum precipitation in 24 hours: 1,825 mm (71.9 in); Foc-Foc, Réunion, 7–8 January 1966, during tropical cyclone Denise
                if (!LWGFunctions.Missing(rain) && (rain < 0 || rain > 1900))
                {
	                LWGFunctions.AppendLineToFile("Precipitation is likely incorrect in " + WeathrFile[k] + "\train=" + rain.ToString() + " on " + day.ToString() + "." + month.ToString() + "." + year.ToString(), ErrorFile);
                    rain = WGConsts.MissingValue;
	                ReturnValue =1;
                }

                    // Problems with radiation
                    // Solar radiation recorded by the Philippine Atmospheric, Geophysical, and Astronomical Services Administration (PAGASA) was 58.94  MJm-2day-1. 
                    if (Prad >= 0 && !LWGFunctions.Missing(rad) && (rad < 0 || rad > 60))
                {
                    LWGFunctions.AppendLineToFile("Rad is likely incorrect in " + WeathrFile[k] + "\trad=" + rad.ToString() + " on " + day.ToString() + "." + month.ToString() + "." + year.ToString(), ErrorFile);
                    rad = WGConsts.MissingValue;
                    ReturnValue=1;
	            }

                // Problems with sunshihne
                if (Psun >= 0 && !LWGFunctions.Missing(sun) && (sun < 0 || sun > 24))
                {
	                LWGFunctions.AppendLineToFile("SunHours are likely incorrect in " + WeathrFile[k] + "\tsun=" + sun.ToString() + " on " + day.ToString() + "." + month.ToString() + "." + year.ToString(), ErrorFile);
                    sun = WGConsts.MissingValue;
	                ReturnValue=1;
    	        }

                if (Psun >= 0 && Prad < 0 && !LWGFunctions.Missing(sun)) 
                    rad = LWGFunctions.Sun2Rad(jday, lat, sun, out xmin, out xmax);


                // Put the record in METDATA when rain is not missing
                // If temperature or radiation are missing it is still OK

                PrevDAY = jday;
                PrevYEAR = year;

                if (!LWGFunctions.Missing(rain))
                {
                    dtmp.year = year;
                    dtmp.day = jday;
                    dtmp.rain = rain;

                    dtmp.min = dtmp.max = dtmp.rad = WGConsts.MissingValue;
                    if (!LWGFunctions.Missing(min)) dtmp.min = min; 
                    if (!LWGFunctions.Missing(max)) dtmp.max = max;
                    if (!LWGFunctions.Missing(rad)) dtmp.rad = rad;

                    // Add current record to METDATA d
                    d.Add(dtmp);
                } 

              }
              #endregion // End reading records from i-weather file
            }   // End of reading weather files

            TotalR = d.Count();
            N = countNumYears;

            FirstYear = d[0].year;
            LastYear = d[TotalR-1].year;
            
            return(ReturnValue);
         }
 
        /// <summary> Move to the next record in METDATA </summary>
        public bool next()
        {
		    if (CntR >= TotalR - 1) return (false);
		    CntR += 1; 
		    return (true);
        }

        /// <summary> Move to the first record in METDATA </summary>
        public void first()
        {
            CntR = 0;
        }

        /// <summary> Move to the last record in METDATA </summary>
        public void last()
        {
            CntR = TotalR - 1; 
        }

        /// <summary> Return size of METDATA </summary>
        /// <returns>Size</returns>
        public int size() { return (TotalR); }

        /// <summary> Return current record number </summary>
        public int current() { return (CntR); }

        /// <summary> Return year </summary>
        public int year() { return (d[CntR].year); }

        /// <summary> Return month </summary>
        public int month(){ return (LWGFunctions.Day2M(d[CntR].day)); }

        /// <summary> Return day of the year (jday) </summary>
        public int day() { return (d[CntR].day); }

        /// <summary> Return current value of iVar variable</summary>
        public double get(int iVar)
        {
            return get(iVar, 0);
        }


        /// <summary> Return current+shift value of iVar variabe</summary>
        public double get(int iVar, int shift)
        {
            
            int Idx = CntR + shift;
            
            if (Idx < 0 || Idx > TotalR-1) throw new Exception("MetData.get(*, shift) out of range");
 
            switch (iVar)
            {
                case WGConsts.MIN:
                    return d[Idx].min;
                case WGConsts.MAX:
                    return d[Idx].max;
                case WGConsts.RAD:
                    return d[Idx].rad;
                case WGConsts.RAIN:
                    return d[Idx].rain;
                default:
                    throw new Exception("Incorrect call to METDATA");
            }
        }


        /// <summary>  Move current record to MDate date </summary>
        /// <param name="date">date</param>
        /// <returns>position in METDATA</returns>
        public void moveto(MDate date)
        {
            // TODO: this might be computationally inefficient

            int ix = d.FindIndex(x => date.SameDate(x.year, x.day));

            if (ix < 0) throw new Exception("moveto: date is out of range");
            CntR = ix;

        }

        /* Old implementations
                     { 
                        int Left, Right, Mid;


                        if (!date.isLaterThan(d[0].year,d[0].day) || date.isLaterThan(d[TotalR-1].year,d[TotalR-1].day)) 
                            throw new Exception("Fatal error: Date is out of range");

                        Left = 0;
                        Right= TotalR-1;

                        if(date.SameDate(d[Left].year,d[Left].day))
                        {
                            CntR=Left;
                            return;
                        }
                        if(date.SameDate(d[Right].year,d[Right].day))
                        {
                            CntR=Right;
                            return;
                        }

                        // Find record with MDate date
                        d.Find()
                        do
                        {
                       Mid = (Right+Left)/2;
                       if(date.isLaterThan(d[Mid].year,d[Mid].day))
                          Left=Mid;
                       else
                          if(date.SameDate(d[Mid].year,d[Mid].day))
                          {
                               CntR = Mid;
                               return 1;
                          } else Right = Mid;

                    } while (Right-Left > 2);

                    CntR=Left+1;

                    if(!date.SameDate(d[CntR].year,d[CntR].day))
                    throw new Exception("Fatal error: Date is out of range");

                    return 0;
                }
        */
        

        public void save(string outputFile)
        {

            StringBuilder str = new StringBuilder();
            string t = "\t";

            
            foreach (var x in d)
            {
                str.AppendLine(x.year.ToString() +t+ x.day.ToString() +t+ String.Format("{0:0.0}", x.min) + t + 
                    String.Format("{0:0.0}", x.max) + t + String.Format("{0:0.0}", x.rain) + t + String.Format("{0:0.0}", x.rad));
            }

            // Overwrite file if exists
            LWGFunctions.WriteToFile(str.ToString(), outputFile);
       }
    }
}
