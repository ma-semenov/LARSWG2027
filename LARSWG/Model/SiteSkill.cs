using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LARSWG
{
    /// <summary> Keep p-values of statistical tests; values assigned when computed in QTest </summary>
    public class SiteSkill
    {

       // values of p-values for statistical tests
        public double[] KStDry = new double[4], KStWet = new double[4], KStRain = new double[12], KStMax = new double[12], KStMin = new double[12], KStRad = new double[12];
        public double[] TtRain= new double[12], TtMin= new double[12], TtMax= new double[12], TtRad= new double[12];
        public double BiasRain, BiasMax, BiasMin, BiasRad,pBiasRain, pBiasMax, pBiasMin, pBiasRad;

        // level of confidence, default 1%
        public double ConfLevel = 0.01;

        // Significant results permited
        int NumTestFailed = 2;

        // Site name
        public String SiteName;

        public double Lat, Lon, Alt, ELPAlt;
        public int FirstY, LastY;

        // Name of the log file for skill summary
        public String SkillSummaryFile;

        // Name of the NTestFailed and AlarmRaised files
        public String TestFailedFile, AlarmFile;

        /// <summary> Default constructor  </summary>
        public SiteSkill(String ObsSite, String WGFile, String LARSWGPath)
        {
            int i;
            List<string> fileData;
            List<string> lineData;
            // double x;
    
            // Set up names for output files

            SkillSummaryFile = LARSWGPath+"Skill.PValues.txt";
            AlarmFile = LARSWGPath+"Skill.AlarmRaised.txt";
            TestFailedFile = LARSWGPath+"Skill.NTestsFailed.txt";

            // Read SiteName, lat, long and alt from ObsFile
            fileData = LWGFunctions.ReadFileToStringList(ObsSite);


            SiteName = LWGFunctions.ReadStrFmSection(fileData, "[NAME]").Trim();
            
            lineData = LWGFunctions.ReadStrFmSection(fileData, "[LAT, LON and ALT]").Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            Lat = LWGFunctions.ConvertToDouble(lineData[0]); 
            Lon = LWGFunctions.ConvertToDouble(lineData[1]); 
            Alt = LWGFunctions.ConvertToDouble(lineData[2]);
            
            lineData = LWGFunctions.ReadStrFmSection(fileData, "[YEARS]").Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            FirstY = Convert.ToInt32(lineData[0]); 
            LastY  = Convert.ToInt32(lineData[1]); 
    

            // Read  alt from WGFile for ELPIS

            fileData = LWGFunctions.ReadFileToStringList(WGFile);
            lineData = LWGFunctions.ReadStrFmSection(fileData, "[LAT, LON and ALT]").Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
            ELPAlt = LWGFunctions.ConvertToDouble(lineData[2]);

            // Set all values to 1 to avoid false alrms if se-D is missing;

            for (i = 0; i < 4; ++i)  KStDry[i] = KStWet[i] = 1; 

            for (i = 0; i < 12; ++i)  KStRain[i] = TtRain[i] = TtMin[i] = TtMax[i] = TtRad[i] = KStMax[i] = KStMin[i] = KStRad[i] = 1.0; 

            pBiasRain = pBiasMax = pBiasMin = pBiasRad = 1.0;

          }

        /// <summary> Save skill statistics </summary>
        public void SaveSkill()
        {
            StringBuilder tmp =new StringBuilder();
            int i;


            // Put header if file does not exist
            if (!File.Exists(SkillSummaryFile))
            {
                tmp.Append("p-values for statistical tests\n");
                tmp.Append("Site\tFirstY\tLastY\tLon\tLat\tAlt\tWGAlt\tKStWet[0]\t[1]\t[2]\t[3]\tKStDry[0]\t[1]\t[2]\t[3]\t");
                tmp.Append("KStRain[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("TtRain[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("KStMin[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("TtMin[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("KStMax[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("TtMax[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("KStRad[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("TtRad[0]\t[1]\t[2]\t[3]\t[4]\t[5]\t[6]\t[7]\t[8]\t[9]\t[10]\t[11]\t");
                tmp.Append("BiasRain\tBiasMin\tBiasMax\tBiasRad\n");
                LWGFunctions.WriteToFile(tmp.ToString(), SkillSummaryFile);
            }

            // Add p-values

            tmp.Clear();
            tmp.Append(SiteName);
            tmp.Append("\t" + FirstY.ToString());
            tmp.Append("\t" + LastY.ToString());
            tmp.Append("\t" + string.Format("{0:0.00}", Lon));  
            tmp.Append("\t" + string.Format("{0:0.00}", Lat)); 
            tmp.Append("\t" + string.Format("{0:0.00}", Alt)); 
            tmp.Append("\t" + string.Format("{0:0.00}", ELPAlt)); 

            for (i = 0; i < 4; ++i)  tmp.Append("\t" + string.Format("{0:0.000}",KStWet[i]));
            for (i = 0; i < 4; ++i)  tmp.Append("\t" + string.Format("{0:0.000}", KStDry[i]));
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", KStRain[i]));
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", TtRain[i])); 
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", KStMin[i])); 
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", TtMin[i]));  
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", KStMax[i])); 
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", TtMax[i]));  
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", KStRad[i])); 
            for (i = 0; i < 12; ++i) tmp.Append("\t" +string.Format("{0:0.000}", TtRad[i]));  
            tmp.Append("\t" +string.Format("{0:0.00}", BiasRain));  
            tmp.Append("\t" +string.Format("{0:0.00}", BiasMin));  
            tmp.Append("\t" +string.Format("{0:0.00}", BiasMax));  
            tmp.Append("\t" +string.Format("{0:0.00}", BiasRad));  

            LWGFunctions.AppendLineToFile(tmp.ToString(), SkillSummaryFile);
        }
        
        /// <summary> Raise Alarm </summary>
        public void RaiseAlarm()
        {
            StringBuilder tmp;
            bool flAlarmRaised;
            int i, count;


            tmp = new StringBuilder();

            // Put header if file does not exist
            if (!File.Exists(AlarmFile) || !File.Exists(TestFailedFile))
            {
                tmp.AppendLine("Number of statistical tests failed 1% significance in each catagory");
                tmp.AppendLine("Site\tFirstY\tLastY\tLon\tLat\tAlt\tWGAlt\ttKStWet\tKStDry\tKStRain\tTtRain\tKStMin\tTtMin\tKStMax\tTtMax\tKStRad\tTtRad\tBiasRain\tsgn\tBiasMin\tsgn\tBiasMax\tsgn\tBiasRad\tsgn");

                LWGFunctions.WriteToFile(tmp.ToString(), AlarmFile);
                LWGFunctions.WriteToFile(tmp.ToString(), TestFailedFile);
            }

            // Count number of faild tests, FLTestFailed and create output

            flAlarmRaised = false;

            tmp.Clear();
            tmp.Append(SiteName);
            tmp.Append("\t" + FirstY.ToString());
            tmp.Append("\t" + LastY.ToString());
            tmp.Append("\t" + String.Format("{0:0.00}", Lon));  
            tmp.Append("\t" + String.Format("{0:0.00}", Lat));
            tmp.Append("\t" + String.Format("{0:0.0}", Alt)); 
            tmp.Append("\t" + String.Format("{0:0.0}", ELPAlt));


            #region Count number of failed tests

            for (count = 0, i = 0; i < 4; ++i) if (KStWet[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 4; ++i) if (KStDry[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (KStRain[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;


            for (count = 0, i = 0; i < 12; ++i) if (TtRain[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (KStMin[i] < ConfLevel) ++count; 
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (TtMin[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (KStMax[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (TtMax[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (KStRad[i] < ConfLevel) ++count; 
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            for (count = 0, i = 0; i < 12; ++i) if (TtRad[i] < ConfLevel) ++count;
            tmp.Append("\t" + count.ToString());
            if (count > NumTestFailed) flAlarmRaised = true;

            if (pBiasRain < ConfLevel)
            {
                count = 1;
                flAlarmRaised = true;
            }
            else count = 0;
            tmp.Append('\t' + String.Format("{0:0.00}",BiasRain) + '\t' + String.Format("{0:0.00}",pBiasRain));

            if (pBiasMin < ConfLevel)
            {
                count = 1;
                flAlarmRaised = true;
            }
            else count = 0;
            tmp.Append('\t' + String.Format("{0:0.00}", BiasMin) + '\t' + String.Format("{0:0.00}",pBiasMin));

            if (pBiasMax < ConfLevel)
            {
                count = 1;
                flAlarmRaised = true;
            }
            else count = 0;
            tmp.Append('\t' + String.Format("{0:0.00}", BiasMax) + '\t' + String.Format("{0:0.00}", pBiasMax));

            if (pBiasRad < ConfLevel)
            {
                count = 1;
                flAlarmRaised = true;
            }
            else count = 0;
            tmp.Append('\t' + String.Format("{0:0.00}", BiasRad) + '\t' + String.Format("{0:0.00}", pBiasRad));

            #endregion

            LWGFunctions.AppendLineToFile(tmp.ToString(), TestFailedFile);
            if (flAlarmRaised) LWGFunctions.AppendLineToFile(tmp.ToString(), AlarmFile);
        }
    }
}
