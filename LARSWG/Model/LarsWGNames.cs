using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LARSWG
{
    /// <summary> LarsWGNames is a singleton for global access LARSWG runtime parameters </summary>
    public sealed class LarsWGNames
    {
        /// <summary>Allocate once, a private constructor, so no one else can create an instance.</summary>
        static LarsWGNames instance = null;

        /// <summary> padlock garantees safe multithread execution </summary>
        static readonly object padlock = new object();

        // LARSWG parameters

         public String
            SFSPassword,            // sfs pasword
            LarswgDir,              // root directory for LARS-WG
            IniFilePath,            // Full path to Larswg.ini file
            SiteDB,                 // e.g. Larswg.rex for keeping records for processed sites
            LarswgVersion,          // Version tag

            TagWGext,               // *.wgx extension for WG file
            TagSTAext,              // *.stx extension for STA file
            TagTSText,              // *.tst extension for TST file

            HelpDir,                // Full path to Help dir
            StatDir,                // Dir to save WG and STA files from Site Analysis
            GenDir,                 // Dir with WG files used in Generator
            OutDir,                 // FUll path Output directory
            ScenDir,ScenDirName,     // relative Dir for GCMs scenarios and Regional data

            SFSENSFile,             // Name or Dir of ENS Files, e.g. CMIP6.stg or CMIP6
            SFSENSPath,             // Full path to SFSENSFile, e.g. (LARSWG)/Scenarios/CMIP65.stg or (LARSWG)/Scenarios/CMIP6/
            RegionName,             // Name of the Region file, e.g. Europe; NONE if not available
            SFSRegionPath,          // Full path to Regions.stg file, e.g. (LARSWG)/Scenarios/Region.stg or (LARSWG)/Scenarios/Region

            LastSite,               // Full path to the last st-file analised
            LastScenario,           // Full path to to the last sce-file used
            ErrorFile;              // Full path to error file in the root directory, e.g. (LARSWG)/Error.txt

        public bool
            WinRun,             // If WinRun = true, then errors goes to MessageBox.
            FLElpis,            // If FLElpis = true, then only 1985-2015 are processed
            RegionAvailable,    // true, if RegionName != NONE
            EnsembleAvailable,  // true, if EnsembleName != NONE
            BatchAvailable;     // true, if [BATCH] == "true"

        bool LicenceFlag;

        /// <summary>  Access LarsWGNames. Instance to get a reference to the LarsWGNames singleton object.
        /// Then call methods on that instance.
        /// </summary>
        public static LarsWGNames Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null) instance = new LarsWGNames();
                    return instance;
                }
            }
        }


        /// <summary> This is a private constructor, executed only once </summary> 
        private LarsWGNames()
        {
            
            List<String> fileData = new List<String>();
            String x;

 
            SFSPassword = ".r0thamsted.";
            LarswgDir = Directory.GetCurrentDirectory() +"\\";
            ErrorFile = LarswgDir + "Error.txt";
            IniFilePath = LarswgDir + "Larswg.ini";
            // IniFilePath = LarswgDir + "LARSWG.stg";
            SiteDB = "Larswg.rex";
            LarswgVersion = "LARS-WG8";
            TagWGext = ".wgx";
            TagSTAext = ".stx";
            TagTSText = ".tst";
            HelpDir = LarswgDir + "Help\\";
            LicenceFlag = true;
            
            // Read remaining parameters from Larswg.ini file
            
           
            fileData =   LWGFunctions.ReadFileToStringList(IniFilePath);

            // Check model version
            x = LWGFunctions.ReadStrFmSection(fileData, "[Version]");
            if (LarswgVersion != x)
            {
                MessageBox.Show("Incorrect version of LARS-WG.stg file", "Error", MessageBoxButtons.OK);
                throw new Exception("Incorrect version of LARS-WG.stg file");
            }

            
            StatDir = LWGFunctions.ReadStrFmSection(fileData, "[STATDIR]");
            if (!Directory.Exists(StatDir)) StatDir = LarswgDir + "Sitebase\\";

            GenDir = LWGFunctions.ReadStrFmSection(fileData, "[GENDIR]");
            if (!Directory.Exists(GenDir)) GenDir = LarswgDir + "Sitebase\\";

            // This is a location of GCMs files in LARSWG directory, i.e. "Scenario"
            ScenDirName = LWGFunctions.ReadStrFmSection(fileData, "[SCEDIR]");
            ScenDir = ScenDirName +"\\";

            SFSENSFile = LWGFunctions.ReadStrFmSection(fileData, "[ENSEMBLE]");
            if (SFSENSFile != "NONE")
            {
                SFSENSPath = LarswgDir + ScenDir + SFSENSFile + "\\";
                EnsembleAvailable = true;
            }
            else EnsembleAvailable = false;
 
            RegionName = LWGFunctions.ReadStrFmSection(fileData, "[REGIONS]");
            if (RegionName != "NONE")
            {
                SFSRegionPath = LarswgDir + ScenDir + RegionName+ "\\";
                RegionAvailable = true;
            }
            else RegionAvailable = false;

            x = LWGFunctions.ReadStrFmSection(fileData, "[BATCH]");
            if (x == "true" || x == null) BatchAvailable = true;
            else BatchAvailable = false;


            OutDir = LWGFunctions.ReadStrFmSection(fileData, "[OUTDIR]");
            if (!Directory.Exists(OutDir)) OutDir = LarswgDir + "Output\\";
            if (!Directory.Exists(OutDir)) Directory.CreateDirectory(OutDir);

            LastSite = LWGFunctions.ReadStrFmSection(fileData, "[LASTSITE]");
            
            // If FLElpis = true, LARS-WG site parameters are calculated for new baseline [1985-2015]
            if (LWGFunctions.ReadStrFmSection(fileData, "[BS19852015]") == "True") FLElpis = true; else FLElpis = false;

            // true = no Regions and no BatchRun for public version, false = a full version

            if (false)
            {
                RegionAvailable = false;
                BatchAvailable = false;
            }


            WinRun = true;

        }

        /// <summary>Save values updated during the run in Larswg.ini on exit from LARS-WG</summary>
        public void Save()
       { 

            StringBuilder s = new StringBuilder();

            s.AppendLine("[Version]");
            s.AppendLine(LarswgVersion);
            s.AppendLine("[STATDIR]");
            s.AppendLine(StatDir);
            s.AppendLine("[GENDIR]");
            s.AppendLine(GenDir);
            s.AppendLine("[SCEDIR]");
            s.AppendLine(ScenDirName);
            s.AppendLine("[ENSEMBLE]");
            s.AppendLine(SFSENSFile);
            s.AppendLine("[REGIONS]");
            s.AppendLine(RegionName);
            s.AppendLine("[BATCH]");
            if (BatchAvailable) s.AppendLine("true"); else s.AppendLine("false");
            s.AppendLine("[OUTDIR]");
            s.AppendLine(OutDir);
            s.AppendLine("[LASTSITE]");
            if (LastSite.Length > 0) s.AppendLine(LastSite);
            else s.AppendLine("none");
            s.AppendLine("[BS19852015]");
            s.AppendLine(FLElpis.ToString());
            s.AppendLine("[END]");

         
            LWGFunctions.WriteToFile(s.ToString(), IniFilePath);
            
       }

        public static CultureInfo commaCulture = new CultureInfo("en")
        {
            NumberFormat =
            {
                NumberDecimalSeparator = ","
            }
        };

        public static CultureInfo pointCulture = new CultureInfo("en")
        {
            NumberFormat =
            {
                NumberDecimalSeparator = "."
            }
        };
    }
}
