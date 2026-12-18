using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using System.Xml;
using NUnit.Framework;
using LARSWG;
using System.IO.Compression;

  namespace LARSWG
    {
        [TestFixture]
        public class TestRuns
        {

            [Test]
            // Build a sub-grid from ELPIS
            public void BuildAGrid()
            {

               
                LarsWGNames WGN = LarsWGNames.Instance;

                STGRegion ELPIS = STGRegion.Instance;

                // R distance is 1.5 (150 km)

                ELPIS.region.Grid("Z:\\Grid150xx.txt", 1.50);
            }

            [Test]
            // Build a sub-grid from list of sites
            // Name, lon, lat, alt, num.years (the same as in larswg.rex)
            // e.g. 111132	18.42	52.78	95	22
            public void BuildGridFromListSites()
            {
                // R distance is 1.5 (150 km)

                SiteBase allSites = new SiteBase("x:\\Runs\\Grids\\Germany.25.612.txt");
                allSites.Grid("x:\\Runs\\Grids\\Germany.50.612.txt", 0.5);
            }    

            [Test]
            // Copy selected WGX files for a new EU.2020
            public void CopyWGXFilesToEU2020()
            {
                SiteBase allSites = new SiteBase("X:\\Runs\\Trnka.2023\\Sites.txt");

                for (int i = 0; i < allSites.sites.Count(); ++i)
                {
                    string FileName = allSites.sites[i].Name + ".wgx";
                    File.Copy("X:\\Runs\\Trnka.2023\\wgx\\" + FileName, "X:\\Runs\\Trnka.2023\\wgx.476\\" + FileName);
                }

            }

            [Test]
            // Generate climate scenarios for sensitivity study
            // using list of wgx-files and sce-files
            public void SensitivityScenarios()
            {
                List<String> sites, scenarios;
                String sitesFile, scesFile, OutDir;
                int NumYears, RandSeed;

               
                LarsWGNames WGN = LarsWGNames.Instance;


                Scenario sce = new Scenario();
                WGP wg = new WGP();

                sitesFile = "z:\\Output\\Heidi\\sites1.lst";
                scesFile = "z:\\Output\\Heidi\\sces.lst";
                OutDir = "z:\\Output\\Heidi\\out\\";

                sites = LWGFunctions.ReadFileToStringList(sitesFile);
                scenarios = LWGFunctions.ReadFileToStringList(scesFile);
                NumYears = 100;
                RandSeed = 6067;


                foreach (var site in sites)
                foreach (var scenario in scenarios)
                {

                    // Generate scenario; if problem, report to ErrorFile and move to the next line in cl-file
                    try
                    {
                        // Load wgx-file
                        wg.init(site);

                        // Load sce-file
                        sce.init(scenario);

                        // Generate a climate scenario
                        WGP wgSc = new WGP(wg, sce);
                        wgSc.Generate(NumYears, RandSeed, OutDir);

                    }
                    catch
                    {
                        LWGFunctions.AppendLineToFile("Problem in SCE.Generator for " + site + " " + scenario,
                            OutDir + "Error.txt");
                    }

                }
            }

            [Test]
            // Generate *.sc file for Sirius batch multi-site run
            public void generateSCfile4SiriusMSRun()
            {
                List<String> sites, GCMs, RCPs, Periods;
                String sitesFile, OutFile;

                GCMs = new List<string>()
                {
                    "ACCESS-ESM1-5", "BCC-CSM2-MR", "CanESM5", "CESM2", "CMCC-ESM2", "CNRM-CM6-1", "GFDL-ESM4",
                    "GISS-E2-1-G", "HadGEM3-GC31-LL", "INM-CM5-0", "MIROC6", "MPI-ESM1-2-LR", "MRI-ESM2-0", "TaiESM1",
                    "UKESM1-0-LL"
                };

                Periods = new List<string>() { "2041-2060", "2081-2100" };
                RCPs = new List<string>() { "ssp585" };

                sitesFile = "y:\\Runs\\GW.CMIP6\\GW53SiteName.txt";
                OutFile = "y:\\Runs\\GW.CMIP6\\GW53.CMIP6.irr.sc";

                sites = LWGFunctions.ReadFileToStringList(sitesFile);

                foreach (var site in sites)
                {
                    LWGFunctions.AppendLineToFile("// --" + site + "----------------------------", OutFile);
                    LWGFunctions.AppendLineToFile("sce\\100\\" + site + "WG.st" + " | " + "mng\\irr\\" + site + ".mng",
                        OutFile);
                    foreach (var rcp in RCPs)
                    foreach (var period in Periods)
                    foreach (var gcm in GCMs)
                    {
                        LWGFunctions.AppendLineToFile(
                            "sce\\100\\" + site + "_" + gcm + "[" + site + "," + rcp + "," + period + "]WG.st" + " | " +
                            "mng\\irr\\" + site + ".mng", OutFile);
                    }

                }
            }

            [Test]
            // Generate climate scenarios for specified combinations {GCMs, RCPs, Periods} from a list of wgx-files
            public void GCMsRCPsPeriodScenarios()
            {
                List<String> sites, GCMs, RCPs, Periods;
                String sitesFile, OutDir;
                int NumYears, RandSeed;


               
                LarsWGNames WGN = LarsWGNames.Instance;

                EnsembleGCM GCM = new EnsembleGCM();

                Scenario sce = new Scenario();
                WGP wg = new WGP();

                //========================All GCMs from CMIP5========================

                // CMCC-CM has no  2081-2100

                /*
                GCMs = new List<string>() {"ACCESS1-3", "BCC-CSM1-1", "CanESM2", "CMCC-CM", "CNRM-CM5","CSIRO-MK36","EC-EARTH","GFDL-CM3","GISS-E2-R-CC","HadGEM2-ES",
                                           "INMCM4","IPSL-CM5A-MR","MIROC5","MIROC-ESM","MPI-ESM-MR","MRI-CGCM3","NCAR-CCSM4","NCAR-CESM1-CAM5","NorESM1-M" };
                Periods = new List<string>() {"baseline","2011-2030", "2021-2040","2031-2050","2041-2060","2051-2070", "2061-2080","2071-2090", "2081-2100"};
                RCPs = new List<string>() { "RCP26", "RCP45", "RCP85" };
                */

                //===BARISTA OCT2019================================================

                // GCMs = new List<string>() {"EC-EARTH","GFDL-CM3","HadGEM2-ES","IPSL-CM5A-MR","MIROC-ESM","MPI-ESM-MR","NorESM1-M" };
                // RCPs = new List<string>() { "RCP45", "RCP85" };

                ///======Trnka 2020 -2021================================================
                // GCMs = new List<string>() {"HadGEM2-ES", "CSIRO-MK36", "GISS-E2-R-CC"};

                //========================All GCMs from CMIP6========================


                //  GCMs = new List<string>() {"ACCESS-ESM1-5", "BCC-CSM2-MR", "CanESM5", "CESM2", "CMCC-ESM2", "CNRM-CM6-1","GFDL-ESM4","GISS-E2-1-G", "HadGEM3-GC31-LL",
                //                                  "INM-CM5-0", "MIROC6", "MPI-ESM1-2-LR", "MRI-ESM2-0", "TaiESM1", "UKESM1-0-LL"};

                // 6 GCMs for SoilX 2023
                // GCMs = new List<string>() { "CMCC-ESM2", "CNRM-CM6-1", "GISS-E2-1-G", "HadGEM3-GC31-LL", "MRI-ESM2-0", "UKESM1-0-LL" };
                //
                // 5 GCMs for ISIMIP
                // GCMs = new List<string>() { "GFDL-ESM4", "IPSL-CM6A-LR", "MPI-ESM1-2-LR", "MRI-ESM2-0", "UKESM1-0-LL" }; // IPSL-CM6A-LR not included

                // 3 GCMs for Trnka 2023 European Wheat

                // Periods = new List<string>() {"baseline", "2021-2040", "2031-2050", "2041-2060", "2051-2070", "2061-2080", "2071-2090", "2081-2100" };
                // RCPs = new List<string>() { "ssp126", "ssp245", "ssp585" };

                // Scenarios for RFF 2023: 5 GCMs, 2 ssp and 2 periods

                //GCMs = new List<string>() { "ACCESS-ESM1-5", "BCC-CSM2-MR", "CanESM5", "CESM2", "CMCC-ESM2", "CNRM-CM6-1","GFDL-ESM4","GISS-E2-1-G", "HadGEM3-GC31-LL", 
                //                            "INM-CM5-0", "MIROC6", "MPI-ESM1-2-LR", "MRI-ESM2-0", "TaiESM1", "UKESM1-0-LL"};
                
                GCMs = new List<string>() { "GISS-E2-1-G", "INM-CM5-0", "MIROC6", "MPI-ESM1-2-LR", "TaiESM1", "UKESM1-0-LL" };
                Periods = new List<string>() { "2041-2060", "2071-2090" };
                RCPs = new List<string>() { "ssp126", "ssp245", "ssp585" };
                // RCPs = new List<string>() { "ssp126"};
                
                sitesFile = "x:\\Runs\\Trnka.2023\\EU.476sites.wgx.txt";
                OutDir = "x:\\Runs\\Trnka.2023\\sce\\";

                NumYears = 300;
                RandSeed = 7757;
                LWGFunctions.FrandInit(RandSeed);

                // We will use a continues run without re-initialising Frand for each combination, therefore RSMinus = -1
                int RSMinus = -1;

                sites = LWGFunctions.ReadFileToStringList(sitesFile);

                // Generate baseline scenarios
                
                foreach (var site in sites)
                {
                    wg.init(site);
                    wg.Generate(NumYears, RSMinus, OutDir);
                }
                

                // Generate future climate scenarios

                

                foreach (var gcm in GCMs)
                foreach (var rcp in RCPs)
                foreach (var period in Periods)
                foreach (var site in sites)
                {

                    // Generate scenario; if problem, report to ErrorFile and move to the next line in cl-file
                    try
                    {
                        // Load wgx-file
                        wg.init(site);

                        if (period == "baseline")
                            // baseline scenarios have been generated outside foreach
                            continue;
                        else
                        {
                            // Create GCM scenario
                            GCM.Init(gcm, rcp, period);
                            sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);

                            /*
                               Save sce files for Francois Tardieu study Apr 2018, PNAS
                               String scefile = OutDir + sce.Name + ".sce";
                               sce.save(scefile);
                            */

                            // Generate a climate scenario, suppress if only sce files are required

                            WGP wgSc = new WGP(wg, sce);
                            wgSc.Generate(NumYears, RSMinus, OutDir);

                        }
                    }
                    catch (Exception e)
                    {
                        LWGFunctions.AppendLineToFile(
                            "Problem in SCE.Generator for " + site + " " + gcm + " " + e.Message,
                            OutDir + "Error.txt");
                    }

                }
            }

            [Test]
            // For all sites from a list of wgx-files for all RCPs and periods and for all GCMs save changes
            // precipitation, min and maximum temperature and radiation in var.site.period.rcp.txt
            // GCMname var.jan var.feb .. var.dec
            public void saveGCMsDeltaChanges()
            {
                List<String> sites, GCMs, RCPs, Periods;
                String sitesFile, OutDir, RAINFile, MAXFile, MINFile, RADFile;

            
                LarsWGNames WGN = LarsWGNames.Instance;

                EnsembleGCM GCM = new EnsembleGCM();

                Scenario sce = new Scenario();
                WGP wg = new WGP();

                //========================All GCMs from CMIP5========================

                // CMCC-CM has no  2081-2100, and incorrect MAX and MIN for 2041-2060
                // 

                /*
                GCMs = new List<string>() {"ACCESS1-3", "BCC-CSM1-1", "CanESM2", "CMCC-CM", "CNRM-CM5","CSIRO-MK36","EC-EARTH","GFDL-CM3","GISS-E2-R-CC","HadGEM2-ES",
                //                            "INMCM4","IPSL-CM5A-MR","MIROC5","MIROC-ESM","MPI-ESM-MR","MRI-CGCM3","NCAR-CCSM4","NCAR-CESM1-CAM5","NorESM1-M" };
    
                //Periods = new List<string>() {"baseline","2011-2030", "2021-2040","2031-2050","2041-2060","2051-2070", "2061-2080","2071-2090"};
                // RCPs = new List<string>() { "RCP26", "RCP45", "RCP85" };
                */



                GCMs = new List<string>()
                {
                    "ACCESS1-3", "BCC-CSM1-1", "CanESM2", "CMCC-CM", "CNRM-CM5", "CSIRO-MK36", "EC-EARTH", "GFDL-CM3","GISS-E2-R-CC", "HadGEM2-ES",
                    "INMCM4", "IPSL-CM5A-MR", "MIROC5", "MIROC-ESM", "MPI-ESM-MR", "MRI-CGCM3", "NCAR-CCSM4", "NCAR-CESM1-CAM5", "NorESM1-M"
                };

                RCPs = new List<string>() { "RCP85" };

                Periods = new List<string>() { "2041-2060" };

                sitesFile = "z:\\Out\\EU13\\sitesWGX.txt";
                OutDir = "z:\\Out\\EU13\\";
                String Header = "GCM\tJan\tFeb\tMar\tApr\tMay\tJun\tJul\tAug\tSep\tOct\tNov\tDec";

                sites = LWGFunctions.ReadFileToStringList(sitesFile);

                StringBuilder strRAIN = new StringBuilder();
                StringBuilder strMAX = new StringBuilder();
                StringBuilder strMIN = new StringBuilder();
                StringBuilder strRAD = new StringBuilder();

                // Save DeltaChanges

                foreach (var site in sites)
                foreach (var period in Periods)
                foreach (var rcp in RCPs)
                {
                    strRAIN.Clear();
                    strRAIN.AppendLine(Header);
                    strMAX.Clear();
                    strMAX.AppendLine(Header);
                    strMIN.Clear();
                    strMIN.AppendLine(Header);
                    strRAD.Clear();
                    strRAD.AppendLine(Header);

                    foreach (var gcm in GCMs)
                    {

                        // Generate scenario; if problem, report to ErrorFile and move to the next line in cl-file
                        try
                        {
                            // Load wgx-file
                            wg.init(site);

                            // Create GCM scenario - CMCC-CM produce strange MAX and MIN for 2041-2060. We replace with 2051-2070
                            if (gcm == "CMCC-CM") GCM.Init(gcm, rcp, "2051-2070");
                            else GCM.Init(gcm, rcp, period);

                            sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);

                            strRAIN.Append(gcm + '\t');
                            for (int i = 0; i < 12; ++i) strRAIN.Append(String.Format("{0:0.00}\t", sce.GCMmrain[i]));
                            strRAIN.Append(Environment.NewLine);

                            strMAX.Append(gcm + '\t');
                            for (int i = 0; i < 12; ++i) strMAX.Append(String.Format("{0:0.00}\t", sce.GCMmax[i]));
                            strMAX.Append(Environment.NewLine);

                            strMIN.Append(gcm + '\t');
                            for (int i = 0; i < 12; ++i) strMIN.Append(String.Format("{0:0.00}\t", sce.GCMmin[i]));
                            strMIN.Append(Environment.NewLine);

                            strRAD.Append(gcm + '\t');
                            for (int i = 0; i < 12; ++i) strRAD.Append(String.Format("{0:0.00}\t", sce.GCMrad[i]));
                            strRAD.Append(Environment.NewLine);

                        }
                        catch (Exception e)
                        {
                            LWGFunctions.AppendLineToFile(
                                "Problem in SCE.Generator for " + site + " " + gcm + " " + e.Message,
                                OutDir + "Error.txt");
                        }
                    }

                    RAINFile = OutDir + "RAIN." + wg.SiteName + "." + period + "." + rcp + ".txt";
                    LWGFunctions.WriteToFile(strRAIN.ToString(), RAINFile);
                    MAXFile = OutDir + "MAX." + wg.SiteName + "." + period + "." + rcp + ".txt";
                    LWGFunctions.WriteToFile(strMAX.ToString(), MAXFile);
                    MINFile = OutDir + "MIN." + wg.SiteName + "." + period + "." + rcp + ".txt";
                    LWGFunctions.WriteToFile(strMIN.ToString(), MINFile);
                    RADFile = OutDir + "RAD." + wg.SiteName + "." + period + "." + rcp + ".txt";
                    LWGFunctions.WriteToFile(strRAD.ToString(), RADFile);
                }
            }


            [Test]
            // Generate climate scenarios from ELPIS for specified GCMs, RCPs and periods
            // from a  list of sites: (name lon lat alt)
            /* Example of a list of sites
    
                    // name	LON	LAT	ALT
                    BBRBY	18.023	49.098	350
                    BBYSH	17.667	49.396	317
             */
            public void ELPISScenarios()
            {
                List<String> sites, GCMs, RCPs, Periods, values;
                String sitesFile, OutDir, SiteName;
                int NumYears, RandSeed;
                double lon, lat, alt;

                      LarsWGNames WGN = LarsWGNames.Instance;
                EnsembleGCM GCM = new EnsembleGCM();
                Scenario sce = new Scenario();
                WGP wg = new WGP();


            // Setup for TSARA
            GCMs = new List<string>() { "ACCESS-ESM1-5","CNRM-CM6-1", "HadGEM3-GC31-LL", "MPI-ESM1-2-LR", "MRI-ESM2-0" };
            RCPs = new List<string>() { "ssp126", "ssp245", "ssp585" };
            Periods = new List<string>() { "2041-2060", "2061-2080"};

            sitesFile = "x:\\Runs\\RFF.Landscape.2024\\LandscapeSites.txt";
            OutDir = "x:\\Runs\\RFF.Landscape.2024\\sce\\";

                NumYears = 100;
                RandSeed = 7757;

            // We initialised Frand() only once, and then using one random sequence RandSeed = -1;

                LWGFunctions.FrandInit(RandSeed);
                RandSeed = -1;
                
                sites = LWGFunctions.ReadFileToStringList(sitesFile);

                for (int i = 0; i < sites.Count; ++i)
                {
                    // Skip line with comments
                    if (sites[i].Substring(0, 2) == "//") continue;

                    // Process lines with information
                    values = sites[i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

                    // Skip the line if it contains values != 4  
                    if (values.Count != 4) continue;


                    SiteName = values[0];
                    lon = LWGFunctions.ConvertToDouble(values[1]);
                    lat = LWGFunctions.ConvertToDouble(values[2]);
                    alt = LWGFunctions.ConvertToDouble(values[3]);

                    // Get WG parameters from ELPIS

                    try
                    {
                        STGRegion ELPIS = STGRegion.Instance;
                        wg = ELPIS.Interpolate(SiteName, lon, lat, alt);
                    }
                    catch (Exception ex)
                    {
                        LWGFunctions.AppendLineToFile("Problem in RFF.Generate for " + SiteName + "-" + ex.Message,
                            WGN.ErrorFile);
                        continue;
                    }

                    // Generate baseline

                    wg.Generate(NumYears, RandSeed, OutDir);

                   
                    // Generate scenarios

                    foreach (var period in Periods)
                    foreach (var rcp in RCPs)
                    foreach (var gcm in GCMs)
                    {


                        // Generate scenario; if problem, report to ErrorFile and move to the next line in cl-file
                        try
                        {

                            // Create GCM scenario
                            GCM.Init(gcm, rcp, period);
                            sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);

                            // Generate a climate scenario
                            WGP wgSc = new WGP(wg, sce);
                            wgSc.Generate(NumYears, RandSeed, OutDir);

                        }
                        catch
                        {
                            LWGFunctions.AppendLineToFile("Problem in SCE.Generator for " + SiteName + " " + gcm,
                                OutDir + "Error.txt");
                        }

                    }
                }
            }

            [Test]
            // Generate transient scenarios 2020-2090 by interpolating climate projections for individual years for 2020-2090 starting from mix[0.33*BS.sce, 0.67*2021-2040.sce].
            // Computation accelerated by a factor of 30 by reading GCM[] sce-files only once
            public void TransientScenarios1()
            {
            
                LarsWGNames WGN = LarsWGNames.Instance;

                List<String> sites, GCMs, RCPs, Periods;
                String OutDir, GenSceFile;
                int NumYears, YearPos, rand0;
                double p1, p2;

                WGP wgSc = new WGP();
                WGP wg = new WGP();

                OutDir = "x:\\Runs\\SoilX\\sce\\tmp\\";


                EnsembleGCM[] GCM = new EnsembleGCM[7];
                for (int i = 0; i < 7; ++i) GCM[i] = new EnsembleGCM();

                Scenario[] scex = new Scenario[8];

                Scenario sce = new Scenario();

                // Runs for 5 GCMs from CMIP6 for RFF Oct 2023 

                GCMs = new List<string>() { "ACCESS-ESM1-5", "CNRM-CM6-1", "HadGEM3-GC31-LL", "MPI-ESM1-2-LR", "MRI-ESM2-0" };
                RCPs = new List<string>() { "ssp245", "ssp585" };
                Periods = new List<string>() { "2021-2040", "2031-2050", "2041-2060", "2051-2070", "2061-2080", "2071-2090", "2081-2100" };

                String sitesFile = "x:\\Runs\\SoilX\\SoilX.CA.txt";

                sites = LWGFunctions.ReadFileToStringList(sitesFile);

                List<Int32> LocalRandSeeds = new List<Int32>()
                {
                    2647, 9067, 5807, 3191, 4261, 3389, 3449, 5479, 6421, 8573, 2699, 2707, 2711, 2713, 2719, 2729,
                    2731, 2741, 2749, 2753,
                    2767, 2777, 2789, 2791, 2797, 2801, 2803, 2819, 2833, 2837, 2843, 2851, 2857, 2861, 2879, 2887,
                    2897, 2903, 2909, 2917,
                    2927, 2939, 2953, 2957, 2963, 2969, 2971, 2999, 3001, 3011, 3019, 3023, 3037, 3041, 3049, 3061,
                    3067, 3079, 3083, 3089,
                    3109, 3119, 3121, 3137, 3163, 3167, 3169, 3181, 3187, 3191, 3203, 3209, 3217, 3221, 3229, 3251,
                    3253, 3257, 3259, 3271,
                    3299, 3301, 3307, 3313, 3319, 3323, 3329, 3331, 3343, 3347, 3359, 3361, 3371, 3373, 3389, 3391,
                    3407, 3413, 3433, 3449
                };

                // We initialise FRandInit only once for all transient scenario samples (by setting rand0 = -1), GCMs and RCPs

                LWGFunctions.FrandInit(WGConsts.RandSeeds[0]);
                rand0 = -1;

                foreach (var site in sites)
                {
                    wg.init(site);

                    // generate 100 years of baseline
                    NumYears = 100;
                    wg.Generate(NumYears, rand0, OutDir);

                    // Generate 'SampleSize' number of transient scenarios from 2020 to 2090; if problem, report to ErrorFile

                    int SampleSize = 100;

                    foreach (var rcp in RCPs)
                    foreach (var gcm in GCMs)
                    {
                        scex[0] = new Scenario();

                        for (int i = 0; i < 7; ++i)
                        {
                            GCM[i].Init(gcm, rcp, Periods[i]);
                            scex[i + 1] = GCM[i].GetGCMScenario(wg.SiteName, wg.lon, wg.lat);
                        }

                        for (int count = 1; count <= SampleSize; ++count)
                        {

                            GenSceFile = wg.SiteName + "." + gcm + "." + rcp + "." + count.ToString() + ".dat";
                            YearPos = 2019;

                            // Generate 2020-2090 interpolating SCE for individual years using SCE for Periods[i] and Periods[i+1],
                            // starting from 0.33*BS.sce +0.67*sce[2021-2040] for the year 2020

                            for (int k = 0; k < 7; ++k)
                            {
                                try
                                {
                                    NumYears = 1;

                                    // generate 10 years using individual interpolated sce for each year
                                    for (int j = 0; j < 10; ++j)
                                    {
                                        if (k < 1)
                                        {
                                            // For year 2020, BS.sce (2000, scex[0]) should contribute 1/3 and 2030, scex[1], should contribute 2/3
                                            // therefore p2 = 0.67 + 0.33*Convert.ToDouble(j) / 9.0
                                            //
                                            // This is an empirical adjustment. BS.sce (scex[0]) can contribute less than 0.25
                                            // Otherwise, there is a substantial increase in temp from 2020 to 2030
                                            // TODO: understand why such a big increase from 2020 to 2030 without weighting

                                            // p2 = 0.75 + Convert.ToDouble(j) / 36.0;
                                            p2 = 0.67 + 0.33 * Convert.ToDouble(j) / 9.0;
                                        }
                                        else
                                        {
                                            p2 = Convert.ToDouble(j) / 9.0;
                                        }

                                        if (p2 > 1.0) p2 = 1.0;
                                        p1 = 1.0 - p2;

                                        sce.init(scex[k], p1, scex[k + 1], p2);

                                        /* Test
                                            scex[k].save("x:\\Runs\\SoilX\\sce\\tmp\\sce k=" + Convert.ToString(k));
                                            scex[k+1].save("x:\\Runs\\SoilX\\sce\\tmp\\sce+1 k=" + Convert.ToString(k+1));
                                            sce.save("x:\\Runs\\SoilX\\sce\\tmp\\scemix k=" + Convert.ToString(k)+" j=" + Convert.ToString(j));
                                        */

                                        // Generate climate scenario

                                        wgSc = new WGP(wg, sce);
                                        wgSc.StartYear = YearPos;

                                        // Do not initialise run with random seed, use rand0 = -1 instead
                                        wgSc.Generate(NumYears, rand0, OutDir, GenSceFile, true);

                                        YearPos += NumYears;
                                    }

                                    // Generate one additional year 2090 using sce[7]

                                    if (k > 5)
                                    {
                                        wgSc = new WGP(wg, scex[7]);
                                        wgSc.StartYear = YearPos;

                                        wgSc.Generate(1, rand0, OutDir, GenSceFile, true);
                                    }
                                }
                                catch
                                {
                                    LWGFunctions.AppendLineToFile(
                                        "Problem in SCE.Generator for " + site + " " + gcm + " k=" + k,
                                        OutDir + "Error.txt");
                                }
                            }
                        }
                    }
                }
            }

    [Test]
// Generate transient scenarios 2030-2090 by interpolating climate projections for individual years for 2020-2090 starting from mix[0.33*BS.sce, 0.67*2021-2040.sce].
// Computation accelerated by a factor of 30 by reading GCM[] sce-files only once
public void TransientScenarios2()
    {

    LarsWGNames WGN = LarsWGNames.Instance;

    List<String> sites, GCMs, RCPs, Periods;
    String OutDir, GenSceFile;
    int NumYears, YearPos, rand0;
    double p1, p2;

    WGP wgSc = new WGP();
    WGP wg = new WGP();

    OutDir = "x:\\Runs\\SoilX\\sce\\tmp\\";


    EnsembleGCM[] GCM = new EnsembleGCM[7];
    for (int i = 0; i < 7; ++i) GCM[i] = new EnsembleGCM();

    Scenario[] scex = new Scenario[7];

    Scenario sce = new Scenario();

    // Runs for 5 GCMs from CMIP6 for RFF Oct 2023 

    GCMs = new List<string>() { "ACCESS-ESM1-5", "CNRM-CM6-1", "HadGEM3-GC31-LL", "MPI-ESM1-2-LR", "MRI-ESM2-0" };
    RCPs = new List<string>() { "ssp245", "ssp585" };
    Periods = new List<string>() { "2021-2040", "2031-2050", "2041-2060", "2051-2070", "2061-2080", "2071-2090", "2081-2100" };

    String sitesFile = "x:\\Runs\\SoilX\\SoilX.CA.txt";

    sites = LWGFunctions.ReadFileToStringList(sitesFile);

    List<Int32> LocalRandSeeds = new List<Int32>()
                {
                    2647, 9067, 5807, 3191, 4261, 3389, 3449, 5479, 6421, 8573, 2699, 2707, 2711, 2713, 2719, 2729,2731, 2741, 2749, 2753,
                    2767, 2777, 2789, 2791, 2797, 2801, 2803, 2819, 2833, 2837, 2843, 2851, 2857, 2861, 2879, 2887, 2897, 2903, 2909, 2917,
                    2927, 2939, 2953, 2957, 2963, 2969, 2971, 2999, 3001, 3011, 3019, 3023, 3037, 3041, 3049, 3061, 3067, 3079, 3083, 3089,
                    3109, 3119, 3121, 3137, 3163, 3167, 3169, 3181, 3187, 3191, 3203, 3209, 3217, 3221, 3229, 3251, 3253, 3257, 3259, 3271,
                    3299, 3301, 3307, 3313, 3319, 3323, 3329, 3331, 3343, 3347, 3359, 3361, 3371, 3373, 3389, 3391, 3407, 3413, 3433, 3449
                };

    // We initialise FRandInit only once for all transient scenario samples (by setting rand0 = -1), GCMs and RCPs

    LWGFunctions.FrandInit(WGConsts.RandSeeds[0]);
    rand0 = -1;

    foreach (var site in sites)
    {
        wg.init(site);

        // generate 100 years of baseline
        NumYears = 100;
        wg.Generate(NumYears, rand0, OutDir);

        // Generate 'SampleSize' number of transient scenarios from 2020 to 2090; if problem, report to ErrorFile

        int SampleSize = 100;

        foreach (var rcp in RCPs)
            foreach (var gcm in GCMs)
            {
               
                for (int i = 0; i < 7; ++i)
                {
                    GCM[i].Init(gcm, rcp, Periods[i]);
                    scex[i] = GCM[i].GetGCMScenario(wg.SiteName, wg.lon, wg.lat);
                }

                for (int count = 1; count <= SampleSize; ++count)
                {

                    GenSceFile = wg.SiteName + "." + gcm + "." + rcp + "." + count.ToString() + ".dat";
                    YearPos = 2029;

                    // Generate 2020-2090 interpolating SCE for individual years using SCE for Periods[i] and Periods[i+1],
                    

                    for (int k = 0; k < 6; ++k)
                    {
                        try
                        {
                            NumYears = 1;

                            // generate 10 years using individual interpolated sce for each year
                            for (int j = 0; j < 10; ++j)
                            {
                                
                                p2 = Convert.ToDouble(j) / 9.0;
                                
                                if (p2 > 1.0) p2 = 1.0;
                                p1 = 1.0 - p2;

                                sce.init(scex[k], p1, scex[k + 1], p2);

                                /* Test
                                    scex[k].save("x:\\Runs\\SoilX\\sce\\tmp\\sce k=" + Convert.ToString(k));
                                    scex[k+1].save("x:\\Runs\\SoilX\\sce\\tmp\\sce+1 k=" + Convert.ToString(k+1));
                                    sce.save("x:\\Runs\\SoilX\\sce\\tmp\\scemix k=" + Convert.ToString(k)+" j=" + Convert.ToString(j));
                                */

                                // Generate climate scenario

                                wgSc = new WGP(wg, sce);
                                wgSc.StartYear = YearPos;

                                // Do not initialise run with random seed, use rand0 = -1 instead
                                wgSc.Generate(NumYears, rand0, OutDir, GenSceFile, true);

                                YearPos += NumYears;
                            }

                            // Generate one additional year 2090 using sce[6]

                            if (k == 5)
                            {
                                wgSc = new WGP(wg, scex[6]);
                                wgSc.StartYear = YearPos;

                                wgSc.Generate(1, rand0, OutDir, GenSceFile, true);
                            }
                        }
                        catch
                        {
                            LWGFunctions.AppendLineToFile(
                                "Problem in SCE.Generator for " + site + " " + gcm + " k=" + k,
                                OutDir + "Error.txt");
                        }
                    }
                }
            }
    }
}

// Utilities for Global Wheat Study
[Test]
            // Select ideotypes with rank0 from ideotype design output cultivar cv-file
            public void SelectIdeotypesRank0()
            {
                String cvsInputFile, cvsOutFile;
                List<String> cvs;

                cvsInputFile = "Y:\\Runs\\GW.Ideotypes\\design.25\\iW.bs.GW.bs-30.cv";
                cvsOutFile = "Y:\\Runs\\GW.Ideotypes\\design.25\\iW.bs.GW.bs-30f.cv";

                cvs = LWGFunctions.ReadFileToStringList(cvsInputFile);

                for (var i = 0; i < cvs.Count; ++i)
                {
                    if (cvs[i].Contains("r00"))
                    {
                        LWGFunctions.AppendLineToFile(cvs[i], cvsOutFile);
                        LWGFunctions.AppendLineToFile(cvs[i + 1], cvsOutFile);
                    }
                }
            }

            [Test]
            public void CreateMNGfilesForIdeotypes()
            {

                String mngfile, outmngfile, idname;
                List<String> lines;

                // Name of 52 GLobal Sites
                // List<String> sites = new List<string>()
                // {
                //     "ARBA","ARSR","AUGR","AUME","BDDI","BRLO","BUSA","CAJO","CASC","CHDI","CHLU","CHNJ","CHXC","DETR","EGAS","ETAG","FRCF","FREM","FROR","GEHA","GESC","HUMA","INDH","ININ","INLU","IQMA",
                //      "IRGH","ITMO","ITPO","KZAL","KZKA","MASI","MXTO","NZLI","PAIT","ROAL","RUKR","RUYE","SPLL","SPVH","SYTH","TRAN","TRIZ","TUNA","UKRO","URPO","USLI","USMD","USMN","USWA","UZSA","ZABL"
                // };

                // Name of 13 European sites used DS study
                List<String> sites = new List<string>()
                {
                    "CF",
                    "DC",
                    "HA",
                    "KA",
                    "LL",
                    "MO",
                    "RR",
                    "SL",
                    "SR",
                    "TR",
                    "TU",
                    "VI",
                    "WA"
                };

                //            List<String> runs = new List<string>() {".PO.bs", ".WL.bs", ".PO.2050", ".WL.2050"};

                List<String> runs = new List<string>() { ".WH.2050", ".WHD.2050" };

                String MNGpath = "Y:\\Runs\\JxB\\mng\\";

                foreach (var run in runs)
                foreach (var site in sites)
                {
                    mngfile = MNGpath + site + ".mng";
                    idname = site + run;
                    outmngfile = MNGpath + "ID\\" + idname + ".mng";

                    LWGFunctions.AppendLineToFile("// Generated for JxB drought ideotype design 25 MAY 2018",
                        outmngfile);
                    lines = LWGFunctions.ReadFileToStringList(mngfile);

                    foreach (var line in lines)
                    {
                        if (line.Contains("Cultivar"))
                            LWGFunctions.AppendLineToFile(
                                idname + "  // Cultivar sowing_density? tiller_density? days_offset?", outmngfile);
                        else LWGFunctions.AppendLineToFile(line, outmngfile);
                    }


                }
            }

            [Test]
            // Convert S2 multiyear output to AgMIP multiyear output for multiple sites
            // Each line in file "*.run" contains : "fullpathS2output fullpathAgMIPoutput"
            // no spaces in the pathnames, e.g. "z:\Out\Global\Leeston12.txt	  z:\Out\Global\Leeston12AgMIP.txt"
            public void OutputS2toAgMIP()
            {

                String runs = "Z:\\Out\\Global\\.Test.run";
                String S2Out, AgMIPOut, lineout;
                int y, m, d, year;
                String sow, eme, ant, mat, yield, bioA, bioM, grainNum, maxLAI, wDrain, cumET;
                String soilAvW, transp, cropNan, cropNma, Nleac, grainN, Nmin, soilN, cumPARi;
                List<String> x;
                double z;
                int n;

                var sites = LWGFunctions.ReadFileToStringList(runs);

                foreach (var site in sites)
                {
                    List<String> vals = site.Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries)
                        .ToList();
                    S2Out = vals[0];
                    AgMIPOut = vals[1];

                    String TreatmentName = Path.GetFileNameWithoutExtension(AgMIPOut);

                    var lines = LWGFunctions.ReadFileToStringList(S2Out); //Skip empty lines

                    // S2Out may or may not contain "Vernalised" phase, therefore, if yes, the shift n=0 else n=18

                    if (lines[40].Contains("Vernalised")) n = 0;        // for a complete file without empty lines
                    // if (lines[2].Contains("Vernalised")) n = 0;      // for truncated file with yearly data only
                    else n = 18;

                    // Write a header once, if file exists then overwrite

                    LWGFunctions.WriteToFile("AgMIP_Wheat_4_CI" + Environment.NewLine,
                        AgMIPOut);
                    LWGFunctions.AppendLineToFile("Model:\tS2", AgMIPOut);
                    LWGFunctions.AppendLineToFile("Modeler name:\tSemenov-Senapati", AgMIPOut);
                    LWGFunctions.AppendLineToFile("Simulation:\tCO2", AgMIPOut);
                    LWGFunctions.AppendLineToFile("Site:\t" + TreatmentName, AgMIPOut);
                    LWGFunctions.AppendLineToFile(
                        "Model	Planting.date	Treatment	Yield	Energence	Ant	Mat	FLN	GNumber	Biom-an	Biom-ma	MaxLAI	WDrain	CumET	SoilAvW	Runoff	Transp	CroN-an	CroN-ma	Nleac	GrainN	Nmin	Nvol	Nimmo	SoilN	Nden	CumPARi",
                        AgMIPOut);
                    LWGFunctions.AppendLineToFile(
                        "2letters	(YYYY-MM-DD)	(-)	(t/ha)	(YYYY-MM-DD)	(YYYY-MM-DD)	(YYYY-MM-DD)	(Leaf#/mainstem)	(/m2)	(t/ha)	(t/ha)	(-)	(mm)	(mm)	(mm)	(mm)	(mm)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(Mj/m2)",
                        AgMIPOut);

                for (var i = 42; i < lines.Count; ++i)          // for a complete file without empty lines
                // for (var i = 4; i < lines.Count; ++i)        // for truncated file with yearly data only
                {
                        vals = lines[i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();


                        
                        x = vals[2].Split('/').ToList(); // split, e.g. 27/09/2012

                        d = int.Parse(x[0]);
                        m = int.Parse(x[1]);
                        y = int.Parse(x[2]);
                   
                        if (y > 1900) year = y;
                        else if (y > 25) year = y + 1900;
                        else year = y + 2000;

                       
                        DateTime sowdate = new DateTime(year, m, d);
                    
                        sow = String.Format("{0:0000}-{1:00}-{2:00}", sowdate.Year, sowdate.Month, sowdate.Day);

                        var step = Double.Parse(vals[53]);
                        DateTime date = sowdate.AddDays(step);
                        eme = String.Format("{0:0000}-{1:00}-{2:00}", date.Year, date.Month, date.Day);

                        step = Double.Parse(vals[127 - n]);
                        date = sowdate.AddDays(step);
                        ant = String.Format("{0:0000}-{1:00}-{2:00}", date.Year, date.Month, date.Day);

                        step = Double.Parse(vals[181 - n]);
                        date = sowdate.AddDays(step);
                        mat = string.Format("{0:0000}-{1:00}-{2:00}", date.Year, date.Month, date.Day);

                        z = Double.Parse(vals[23]) / 100; // t/ha
                        yield = String.Format("{0:0.000}", z);

                        z = Double.Parse(vals[133 - n]) / 100; // t/ha
                        bioA = String.Format("{0:0.000}", z);

                        z = Double.Parse(vals[187 - n]) / 100; // t/ha
                        bioM = String.Format("{0:0.000}", z);

                        z = Double.Parse(vals[28]);
                        grainNum = String.Format("{0:0.}", z);

                        z = Double.Parse(vals[143 - n]);
                        maxLAI = String.Format("{0:0.00}", z);

                        z = Double.Parse(vals[9]);
                        wDrain = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[5]);
                        cumET = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[184 - n]);
                        soilAvW = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[183 - n]);
                        transp = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[138 - n]) * 10; //kg N / ha
                        cropNan = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[192 - n]) * 10; //kg N / ha
                        cropNma = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[10]) * 10; //kg N / ha
                        Nleac = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[196 - n]) * 10; //kg N / ha
                        grainN = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[11]) * 10; //kg N / ha
                        Nmin = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[186 - n]) * 10; //kg N / ha
                        soilN = String.Format("{0:0.0}", z);

                        z = Double.Parse(vals[7]);
                        cumPARi = String.Format("{0:0.0}", z);


                        //Model	Planting.date	Treatment	Yield	Energence	Ant	Mat	FLN	GNumber	Biom-an	Biom-ma
                        // 2letters(YYYY - MM - DD)(-)(t / ha)(YYYY - MM - DD)(YYYY - MM - DD)(YYYY - MM - DD)(Leaf#/mainstem)	(/m2)	(t/ha)	(t/ha)	(-)	(mm)	(mm)	(mm)	(mm)	(mm)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(kgN/ha)	(Mj/m2)
                        lineout = "S2\t" + sow + '\t' + "GYP" + '\t' + yield + '\t' + eme + '\t' + ant + '\t' + mat +
                                  '\t' +
                                  "na" + '\t' + grainNum + '\t' + bioA + '\t' + bioM + '\t';

                        //MaxLAI	WDrain	CumET	SoilAvW	Runoff	Transp	CroN-an	CroN-ma	
                        lineout += maxLAI + '\t' + wDrain + '\t' + cumET + '\t' + soilAvW + '\t' + "na" + '\t' +
                                   transp +
                                   '\t' + cropNan + '\t' + cropNma + '\t';

                        //Nleac	GrainN	Nmin	Nvol	Nimmo	SoilN	Nden	CumPARi
                        lineout += Nleac + '\t' + grainN + '\t' + Nmin + '\t' + "na" + '\t' + "na" + '\t' + soilN +
                                   '\t' +
                                   "na" + '\t' + cumPARi;

                        LWGFunctions.AppendLineToFile(lineout, AgMIPOut);

                }
                }

            }

            [Test]
            //Generate st-files for AgMIP phase 4 Global Yield potential
            public void GenStFilesAgMIPGlobal2020()
            {
                char[] siteAgMIPName = new char[4];
                String runs = "Z:\\Out\\GL\\Sites.run";
                String pathOut = "Z:\\Out\\GL\\";
                String scFileG = "Z:\\Out\\GL\\Global.G.sc";
                String scFileI = "Z:\\Out\\GL\\Global.I.sc";

                List<string> gcms45 = new List<string> { "G1", "G2", "GK", "GO", "GR" };
                List<string> gcms85 = new List<string> { "I1", "I2", "IK", "IO", "IR" };

                var sites = LWGFunctions.ReadFileToStringList(runs);

                foreach (var site in sites)
                {
                    var lines = LWGFunctions.ReadFileToStringList(site);
                    var siteNum = Path.GetFileNameWithoutExtension(site);
                    foreach (var gcm in gcms45)
                    {
                        String sitePath = pathOut + siteNum + gcm + ".st";
                        String line = "sce\\rcp4.5\\" + siteNum + gcm + ".st" + " | " + "mng\\" + siteNum + ".mng";
                        LWGFunctions.AppendLineToFile(line, scFileG);

                        lines[2] = siteNum + gcm;
                        lines[6] = "499"; // CO2 RCP4.5 - 499 ppm, RCP8.5 - 571 ppm
                        lines[10].CopyTo(0, siteAgMIPName, 0, 4);
                        lines[10] = new string(siteAgMIPName) + gcm + "XF.AgMIP";

                        for (int i = 1; i < lines.Count; ++i)
                            LWGFunctions.AppendLineToFile(lines[i], sitePath);

                    }



                }

                foreach (var site in sites)
                {
                    var lines = LWGFunctions.ReadFileToStringList(site);
                    var siteNum = Path.GetFileNameWithoutExtension(site);
                    foreach (var gcm in gcms85)
                    {
                        String sitePath = pathOut + siteNum + gcm + ".st";
                        String line = "sce\\rcp8.5\\" + siteNum + gcm + ".st" + " | " + "mng\\" + siteNum + ".mng";
                        LWGFunctions.AppendLineToFile(line, scFileI);

                        lines[2] = siteNum + gcm;
                        lines[6] = "571"; // CO2 RCP4.5 - 499 ppm, RCP8.5 - 571 ppm
                        lines[10].CopyTo(0, siteAgMIPName, 0, 4);
                        lines[10] = new string(siteAgMIPName) + gcm + "XF.AgMIP";

                        for (int i = 1; i < lines.Count; ++i)
                            LWGFunctions.AppendLineToFile(lines[i], sitePath);
                    }

                }


            }

            [Test]
            // Compare results of KS-Tests based on raw daily data and semi-empirical distributions
            public void CompaireKSTests()
            {
                double pr;
                int month, i;


              
                List<double>[] RainObs = new List<double>[12];
                List<double>[] RainGen = new List<double>[12];
                SEmpirical seObs = new SEmpirical();
                SEmpirical seGen = new SEmpirical();

                for (i = 0; i < 12; ++i)
                {
                    RainObs[i] = new List<double>();
                    RainGen[i] = new List<double>();
                }

                MetData MDobs = new MetData("z:\\tmp\\RR.st");
                MetData MDgen = new MetData("z:\\tmp\\RRWG.st");

                MDobs.first();
                while (MDobs.next())
                {
                    pr = MDobs.get(WGConsts.RAIN);
                    month = LWGFunctions.Day2M(MDobs.day());
                    if (pr > 0) RainObs[month].Add(pr);
                }

                MDgen.first();
                while (MDgen.next())
                {
                    pr = MDgen.get(WGConsts.RAIN);
                    month = LWGFunctions.Day2M(MDgen.day());
                    if (pr > 0) RainGen[month].Add(pr);
                }

                for (month = 0; month < 12; ++month)
                {
                    QTest.KSTest2data(RainObs[month], RainGen[month], out double n, out double d, out double prob);
                    Console.WriteLine("Daily:eff N = {0:0.0} KS stat = {1:0.000} p-value {2:0.000}", n, d, prob);

                    seObs.init(RainObs[month], WGConsts.RAIN);
                    seGen.init(RainGen[month], WGConsts.RAIN);

                    QTest.KSTest2(seObs, seGen, out double n1, out double d1, out double prob1);
                    Console.WriteLine("SE:   eff N =  {0:0.0} KS stat = {1:0.000} p-value {2:0.000}", n1, d1, prob1);

                }


            }

            
        }

  }
