using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;


namespace LARSWG
{
    public partial class LARSWG6Form : Form
    {
        public LarsWGNames wgn = LarsWGNames.Instance;
        private FSiteAnalysis fSiteAnalysis;
        private FSiteScenario fSiteScenario;
        private FAbout fAbout;
        private FDirectory fDirectory;
        private FEurope fEurope;

        

        public LARSWG6Form()
        {
            InitializeComponent();
            fSiteAnalysis = new FSiteAnalysis();
            fSiteScenario = new FSiteScenario();
            fAbout = new FAbout();
            fDirectory = new FDirectory();
            if (wgn.RegionAvailable) fEurope = new FEurope();
            else regionMenuItem.Visible = false;
            if (wgn.BatchAvailable) multiRunMenuItem.Visible = true;
            else multiRunMenuItem.Visible = false;
            this.statusLabel.Text = "Working directory: " + wgn.StatDir;
        }

        /// <summary>
        /// Computes Climate Sensitivity Index over land defined by CRU Land Mask for Giorgi's Regions with 1 degree step
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void climateSensitivityToolStripMenuItem_Click(object sender, EventArgs e)
        {
 
            EnsembleGCM  gcm;
            CRULandMask LMask;
                       
            Scenario sce;
            String  emissionName ="ssp585", Name = "tmp";

            List<string> periodNameList = new List<string> { "2081-2100" };
            
            String CSIFile = "CSIndex.dat";
            double LonS, LatS, x, y, w, tw;
         
           // Load availble GCMs from Ensemble, if available

           if (wgn.EnsembleAvailable)
           {
              
               // Work in progress: hourglass cursor
               Cursor.Current = Cursors.WaitCursor;
               this.statusLabel.Text = "Work in progress...";
               this.Refresh();

 
               // Define domain
 
               //             Initialise Giorgi's Regions
               //            
               //         #    Name                     Acronym Lat (°) Lon (°)
               //         1    Australia                AUS     45S±11S 110E±155E
               //         2    Amazon Basin             AMZ     20S±12N 82W±34W
               //         3    Southern South America   SSA     56S±20S 76W±40W
               //         4    Central America          CAM     10N±30N 116W±83W
               //         5    Western North America    WNA     30N±60N 130W±103W
               //         6    Central North America    CNA     30N±50N 103W±85W
               //         7    Eastern North America    ENA     25N±50N 85W±60W
               //         8    Alaska                   ALA     60N±72N 170W±103W
               //         9    Greenland                GRL     50N±85N 103W±10W
               //        10    Mediterranean Basin      MED     30N±48N 10W±40E
               //        11    Northern Europe          NEU     48N±75N 10W±40E
               //        12    Western Africa           WAF     12S±18N 20W±22E
               //        13    Eastern Africa           EAF     12S±18N 22E±52E
               //        14    Southern Africa          SAF     35S±12S 10W±52E
               //        15    Sahara                   SAH     18N±30N 20W±65E
               //        16    Southeast Asia           SEA     11S±20N 95E±155E
               //        17    East Asia                EAS     20N±50N 100E±145E
               //        18    South Asia               SAS     5N±30N 65E±100E
               //        19    Central Asia             CAS     30N±50N 40E±75E
               //        20    Tibet                    TIB     30N±50N 75E±100E
               //        21    North Asia               NAS     50N±70N 40E±180E
               //        22    World                    WLD     85N-85S 180W-180E                    

               EDomain[] dm = new EDomain[22];

               dm[0] = new EDomain("AUS", 110.0, -11.0, 155.0, -45.0);
               dm[1] = new EDomain("AMZ", -82.0, 12.0, -34.0, -20.0);
               dm[2] = new EDomain("SSA", -76.0, -20.0, -40.0, -56.0);
               dm[3] = new EDomain("CAM", -116.0, 30.0, -83.0, 10.0);
               dm[4] = new EDomain("WNA", -130.0, 60.0, -103.0, 30.0);
               dm[5] = new EDomain("CNA", -103.0, 50.0, -85.0, 30.0);
               dm[6] = new EDomain("ENA", -85.0, 50.0, -60.0, 25.0);
               dm[7] = new EDomain("ALA", -170.0, 72.0, -103.0, 60.0);
               dm[8] = new EDomain("GRL", -103.0, 85.0, -10.0, 50.0);
               dm[9] = new EDomain("MED", -10.0, 48.0, 40.0, 30.0);
               dm[10] = new EDomain("NEU", -10.0, 75.0, 40.0, 48.0);
               dm[11] = new EDomain("WAF", -20.0, 18.0, 22.0, -12.0);
               dm[12] = new EDomain("EAF", 22.0, 18.0, 52.0, -12.0);
               dm[13] = new EDomain("SAF", -10.0, -12.0, 52.0, -35.0);
               dm[14] = new EDomain("SAH", -20.0, 30.0, 65.0, 18.0);
               dm[15] = new EDomain("SEA", 95.0, 20.0, 155.0, -11.0);
               dm[16] = new EDomain("EAS", 100.0, 50.0, 145.0, 20.0);
               dm[17] = new EDomain("SAS", 65.0, 30.0, 100.0, 5.0);
               dm[18] = new EDomain("CAS", 40.0, 50.0, 75.0, 30.0);
               dm[19] = new EDomain("TIB", 75.0, 50.0, 100.0, 30.0);
               dm[20] = new EDomain("NAS", 40.0, 70.0, 180.0, 50.0);
               dm[21] = new EDomain("WLD", -179.0, 85.0, 179.0, -85.0);


               // Domains for Europe
               EDomain[] dmEUR = new EDomain[3];

               dmEUR[0] = new EDomain("MED", -10.0, 48.0, 40.0, 30.0);
               dmEUR[1] = new EDomain("NEU", -10.0, 75.0, 40.0, 48.0);
               dmEUR[2] = new EDomain("WLD", -179.0, 85.0, 179.0, -85.0);

               // Grab memory for gcm

               gcm = new EnsembleGCM();

               LMask = new CRULandMask();
               LMask.Init();

               CSIndex csi = new CSIndex();
 
               GCMs ENS = GCMs.Instance;
               
               LonS = 1.0;
               LatS = 1.0;
               
               File.WriteAllText(wgn.OutDir + CSIFile, string.Empty);
 
   
               // Iterate for all regions
               // foreach(EDomain d in dmEUR)
                foreach (EDomain d in dm)
                    {
                    // Iterate for all GCMs from Ensemble
                    foreach(string GCMName in  ENS.gcm )
                    {
                        // Iterate for all periods
                        foreach (string periodName in periodNameList)
                        {
                            gcm.Init(GCMName, emissionName, periodName);
                            csi.Flash(d.Name, GCMName, periodName);

                            tw = 0;
                            // Iterate for lat and lon
                            for (int ila = 0; (y = d.tly - ila*LatS) >= d.bry; ++ila)
                                for (int ilo = 0; (x = d.tlx + ilo*LonS) <= d.brx; ++ilo)
                                {
                                    if (LMask.IsLand(x, y))
                                    {

                                        //convert degrees to radians and calculate weight of the cell
                                        w = Math.Cos(3.14159265*y/180.0);

                                        sce = gcm.GetGCMScenario(Name, x, y);
                                        csi.AddCell(sce, w);
                                        tw += w;
                                    }
                                }

                            // compute average
                            csi.Mean();
                            csi.Save(wgn.OutDir + CSIFile);
                        }
                    }
                }

            }
            else throw new Exception("No Ensemble available for CSIndex");

            Cursor.Current = Cursors.Default;
            this.statusLabel.Text = "Working directory: " + wgn.StatDir;
 

            MessageBox.Show("CSIndex computed!", "Success", MessageBoxButtons.OK );

        }

        private void eToolStripMenuItem_Click(object sender, EventArgs e)
        {
            wgn.Save();
            Application.Exit();
        }

        /// <summary>
        /// Site Analysis
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void siteAnalysisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (wgn.FLElpis) this.statusLabel.Text = "1985-2015 used for analysis";
            else this.statusLabel.Text = " All data used"; 
            
            fSiteAnalysis.ShowDialog(this);

            this.statusLabel.Text = "Working dir: " + wgn.StatDir;
        }

        /// <summary>
        /// Site Scenarios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void siteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fSiteScenario.ShowDialog(this);
        }

        /// <summary>
        /// Show AboutWindow
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAbout.ShowDialog(this);
        }

        /// <summary>
        /// Show DirectoryWindow
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fDirectory.ShowDialog(this);
            statusLabel.Text = "Working directory: " + wgn.StatDir;
        }

        /// <summary>
        /// Scenarios for Europe
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void europeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fEurope.ShowDialog(this);
        }

        /// <summary> Run analysis for multiple sites from clp-file </summary>
        private void mRToolStripMenuItem_Click(object sender, EventArgs e)
        {

            List<string> fileData = new List<string>();
            List<string> sites = new List<string>();
            string siteFileName, PathToCLPFile;
            QTest r = new QTest();

            bool flError;

            flError = false;

            Cursor.Current = Cursors.WaitCursor;
            if (wgn.FLElpis) this.statusLabel.Text = "Analysis for 1985-2015. Work in progress...";
            else this.statusLabel.Text = " All data used. Work in progress..."; 

             this.Refresh();

                wgn.WinRun = false;
                openFileDialog1.FilterIndex = 1;

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    fileData = LWGFunctions.ReadFileToStringList(openFileDialog1.FileName);
                    PathToCLPFile = Path.GetDirectoryName(openFileDialog1.FileName);
                   
                   /* 
                    foreach(var str in fileData) if (str.Substring(0, 2) != "//") sites.Add(str);
                    
                    Parallel.ForEach(sites, (site) =>
                    {
                        Global.Statistics(site, true);
                        r.RunQTest(LWGFunctions.GetSiteNameFromSTfile(site));

                    });
                   */
                   
                    for (int i = 0; i < fileData.Count; ++i)
                    {
                        // Skip line with comments
                        if (fileData[i].Substring(0, 2) == "//") continue;

                        // Process lines with information, add path if missing
                        if(Path.GetDirectoryName(fileData[i]).Length > 1) siteFileName = fileData[i];
                        else siteFileName = PathToCLPFile + "\\" + fileData[i];

                        try
                        {
                            Global.Statistics(siteFileName, true);
                            r.RunQTest(LWGFunctions.GetSiteNameFromSTfile(siteFileName));
                        }
                        catch
                        {
                            flError = true;
                            LWGFunctions.AppendLineToFile("Problem in mr.Generator for " + fileData[i], wgn.ErrorFile);
                        }

                    }

                    if (flError) MessageBox.Show("Some errors found. See Error.txt");
                    else MessageBox.Show("That's all, folks!");


            }




   
            Cursor.Current = Cursors.Default;
            this.statusLabel.Text = "Working directory: " + wgn.StatDir;
            wgn.WinRun = true;
            
        }

        /// <summary>Generate scenarios for multiple sites from clg-file using GCM-based sce.
        /// Get sites from GenDir and saves results in OutDir
        /// </summary>
       private void mRGeneratorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<string> fileData = new List<string>();
            List<string> values;
            string WGSite, GCMname, Emission, Period;
            int NumYears, RandSeed;
            Scenario sce = new Scenario();
            EnsembleGCM GCM = new EnsembleGCM();
            WGP wg =new WGP();
            WGP wgSc = new WGP();
            bool flError;

            flError = false;

            Cursor.Current = Cursors.WaitCursor;
            this.statusLabel.Text = "Work in progress...";
            this.Refresh();

            wgn.WinRun = false;
            openFileDialog1.FilterIndex = 2;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                fileData = LWGFunctions.ReadFileToStringList(openFileDialog1.FileName);

                for (int i = 0; i < fileData.Count; ++i)
                {
                    // Skip line with comments
                    if (fileData[i].Substring(0, 2) == "//") continue;

                    // Process lines with information
                    values = fileData[i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();
                        
                    // WGSite = wgn.GenDir + values[0] + wgn.TagWGext;
                    WGSite = values[0];
                    GCMname = values[1];
                    Emission = values[2];
                    Period = values[3];
                    NumYears = Convert.ToInt32(values[4]);
                    RandSeed = Convert.ToInt32(values[5]);

                    // Generate scenario, if problem, report to ErrorFile and move to the next line in clp-file
                    try
                    {
                        // wg = WGP(WGSite);
                        wg.init(WGSite);

                        // if "baseline", then generate baseline weather
                        if (Period == "baseline")
                        {
                            wg.Generate(NumYears, RandSeed, wgn.OutDir);
                            continue;
                        }

                        // otherwise, create GCM scenario
                        GCM.Init(GCMname, Emission, Period);
                        sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);

                        // Add changes in "climatic variability" parameters: wet or dry series, or tsd - daily temperature variation
                        // For YGV paper by Reimund R. Sema Feb2016
                        
                        /* bool FlagYGV = false;

                        if (FlagYGV)
                        {
                            double deltaWet = 0.75;
                            double deltaDry = 1.25;
                            double deltaTsd = 1.25;

                          //    sce.changeWet(deltaWet); sce.SetName(sce.Name+"Wet");
                          //    sce.changeDry(deltaDry); sce.SetName(sce.Name + "Dry");
                              sce.changeTsd(deltaTsd); sce.SetName(sce.Name + "Tsd");
                            
                            //sce.save("Z:\\mastest.sce");

                         } */
  
                        // and generate a scenario
                        wgSc.init(wg, sce);
                        wgSc.Generate(NumYears, RandSeed, wgn.OutDir);

                    }
                    catch (Exception ex)
                    {
                        flError = true;
                        LWGFunctions.AppendLineToFile("Problem in mr.Generator for " + fileData[i] + ": "+ex.Message, wgn.ErrorFile);
                    }

                }

                 if (flError) MessageBox.Show("Some errors found. See Error.txt");
                 else MessageBox.Show("That's all, folks!");


            }
              

 
            Cursor.Current = Cursors.Default;
            this.statusLabel.Text = "Working directory: " + wgn.StatDir; 
            wgn.WinRun = true;
       }

      
       /// <summary>Generate scenarios for multiple locations (lat,lon,alt) in Europe using GCM-based sce.
       /// Get sites from ELPIS and saves results in OutDir
       /// </summary>
       private void euroGeneratorToolStripMenuItem_Click(object sender, EventArgs e)
       {
           List<string> fileData = new List<string>();
           List<string> values;
           
           string SiteName, GCMname, Emission, Period;
           int NumYears, RandSeed;
           double Lon, Lat, Alt;

           Scenario sce = new Scenario();
           EnsembleGCM GCM;
           WGP wg;
           bool flError;

            
           
           openFileDialog1.FilterIndex = 3;

           if (openFileDialog1.ShowDialog() == DialogResult.OK)
           {

               flError = false;
               Cursor.Current = Cursors.WaitCursor;
               this.statusLabel.Text = "Work in progress...";
               this.Refresh();
               wgn.WinRun = false;
               
               fileData = LWGFunctions.ReadFileToStringList(openFileDialog1.FileName);

               for (int i = 0; i < fileData.Count; ++i)
               {
                   // Skip line with comments
                   if (fileData[i].Substring(0, 2) == "//") continue;

                   // Process lines with information
                   values = fileData[i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

                   // Skip line if it contans != 9 values required
                   if (values.Count != 9) continue;

                   SiteName = values[0];
                   Lon = LWGFunctions.ConvertToDouble(values[1]);
                   Lat = LWGFunctions.ConvertToDouble(values[2]);
                   Alt = LWGFunctions.ConvertToDouble(values[3]);
                   GCMname = values[4];
                   Emission = values[5];
                   Period = values[6];
                   NumYears = Convert.ToInt32(values[7]);
                   RandSeed = Convert.ToInt32(values[8]);

                   // Get WG parameters from ELPIS

                   try
                   {
                       STGRegion ELPIS = STGRegion.Instance;
                       wg = ELPIS.Interpolate(SiteName, Lon, Lat, Alt);
                   }
                   catch (Exception ex)
                   {
                       flError = true;
                       LWGFunctions.AppendLineToFile("Problem in Euro.Generate for " + SiteName + "-" + ex.Message, wgn.ErrorFile);
                       continue;
                   }


                   // Generate scenario, if a problem then report to ErrorFile and move to the next line in clp-file
                   try
                   {

                       // if "baseline", then generate baseline weather
                       if (Period == "baseline")
                       {
                           wg.Generate(NumYears, RandSeed, wgn.OutDir);
                           continue;
                       }

                       // otherwise, create GCM scenario
                       GCM = new EnsembleGCM(GCMname, Emission, Period);
                       sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);

                       // and generate a scenario
                       WGP wgSc = new WGP(wg, sce);
                       wgSc.Generate(NumYears, RandSeed, wgn.OutDir);


                   }
                   catch
                   {
                       flError = true;
                       LWGFunctions.AppendLineToFile("Problem in mr.Generator for " + fileData[i], wgn.ErrorFile);
                   }
               }
               if (flError) MessageBox.Show("Some errors found. See Error.txt");
               MessageBox.Show("That's all, folks!");

               Cursor.Current = Cursors.Default;
               this.statusLabel.Text = "Working directory: " + wgn.StatDir;
               

           }

           wgn.WinRun = true;
        }


       /// <summary>Generate scenarios for multiple sites from cls-file using user-defined sce.
       /// Get sites from GenDir and saves results in OutDir
       /// </summary>
       private void sceGeneratorToolStripMenuItem_Click(object sender, EventArgs e)
       {
           List<string> fileData = new List<string>();
           List<string> values;

           string WGSite, SCEname;
           int NumYears, RandSeed;
           
           Scenario sce = new Scenario();
           WGP wg = new WGP();
           
           bool flError;

           flError = false;

           Cursor.Current = Cursors.WaitCursor;
           this.statusLabel.Text = "Work in progress...";
           this.Refresh();

           wgn.WinRun = false;
           openFileDialog1.FilterIndex = 4;

           if (openFileDialog1.ShowDialog() == DialogResult.OK)
           {
               fileData = LWGFunctions.ReadFileToStringList(openFileDialog1.FileName);

               for (int i = 0; i < fileData.Count; ++i)
               {
                   // Skip line with comments
                   if (fileData[i].Substring(0, 2) == "//") continue;

                   // Process lines with information
                   values = fileData[i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

                   // Skip line if it contans incorrect number of values (4)
                   if (values.Count != 4) continue;

                   WGSite = values[0];
                   SCEname = values[1];
                   NumYears = Convert.ToInt32(values[2]);
                   RandSeed = Convert.ToInt32(values[3]);

                   // Generate scenario; if problem, report to ErrorFile and move to the next line in cl-file
                   try
                   {
                       // Load wgx-file
                       wg.init(WGSite);

                       // Load sce-file
                       sce.init(SCEname);

 
                       // Generate a climate scenario
                       WGP wgSc = new WGP(wg, sce);
                       wgSc.Generate(NumYears, RandSeed, wgn.OutDir);

                   }
                   catch
                   {
                       flError = true;
                       LWGFunctions.AppendLineToFile("Problem in SCE.Generator for " + fileData[i], wgn.ErrorFile);
                   }

               }

               if (flError) MessageBox.Show("Some errors found. See Error.txt");
               else MessageBox.Show("That's all, folks!");

               Cursor.Current = Cursors.Default;
               this.statusLabel.Text = "Working directory: " + wgn.StatDir;
               

            }

           wgn.WinRun = true;
        }

        private void LARSWG6Form_MouseClick(object sender, MouseEventArgs e)
        {
            this.statusLabel.Text = "Working directory: " + wgn.StatDir;
        }

        private void contentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            string help = wgn.LarswgDir+"Help//LARSWG-QuickStart.pdf";
            System.Diagnostics.Process.Start("acrobat.exe", help);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
      
}
