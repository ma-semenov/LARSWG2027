using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace LARSWG
{
    public partial class FEurope : Form
    {
        private List<string> randNums;
        private GCMs ENS = GCMs.Instance;
        LarsWGNames wgn = LarsWGNames.Instance;
        
        public FEurope()
        {

            InitializeComponent();

            String path = wgn.StatDir + wgn.SiteDB;
            cbSites.DataSource = LWGFunctions.LoadSiteNames(path);


            randNums = new List<string>();
            randNums = new List<string>() { "787", "1777", "2777", "3767", "4787", "5717", "7757" };
          
            cbRandSeed.DataSource = randNums;
            tbNumYears.Text = "100";

            rbXY.Checked = true;
            rbEnsemble.Checked = true;
            rbEnsemble.Text = Path.GetFileNameWithoutExtension(wgn.SFSENSFile);

        }

        private void bExit_Click(object sender, EventArgs e)
        {
            Hide();
        }
        private void radioButtonCMIP5_CheckedChanged(object sender, EventArgs e)
        {
             if (rbEnsemble.Checked)
            {

                cbGCM.DataSource = ENS.gcm;
                cbEmission.DataSource = ENS.rcp[cbGCM.SelectedIndex];
                cbPeriod.DataSource = ENS.prd[cbGCM.SelectedIndex]; ;
             }
            else
            {
                cbGCM.DataSource = null;
                cbEmission.DataSource = null;
                cbPeriod.DataSource = null;

            }

        }

 
        private void bRun_Click(object sender, EventArgs e)
        {
            Scenario SC = null;
            EnsembleGCM GCM = null;
            WGP WG = null;


            double Lon, Lat, Alt;

            String  SiteName, WGSitePath;

            LarsWGNames wgn = LarsWGNames.Instance;

            // Activate WG from a site parameter file
            if(rbSite.Checked)
            {
                WGSitePath = wgn.GenDir+cbSites.Text+wgn.TagWGext;
                WG = new WGP(WGSitePath);
            }

            // Extract WG file from ELPIS using coordinates
            if(rbXY.Checked)
            {
                SiteName = textBoxName.Text;
                Lon = LWGFunctions.ConvertToDouble(textBoxLon.Text);
                Lat = LWGFunctions.ConvertToDouble(textBoxLat.Text);
                Alt = LWGFunctions.ConvertToDouble(textBoxAlt.Text);

                STGRegion ELPIS = STGRegion.Instance;
                WG = ELPIS.Interpolate(SiteName, Lon, Lat, Alt);
             }


            // Generate baseline scenario

            if(rbBaseline.Checked)
            {
                WG.Generate(Convert.ToInt32(tbNumYears.Text),Convert.ToInt32(cbRandSeed.Text), wgn.OutDir);
                MessageBox.Show("That's all folks!");
                return;
             }

            // Construct scenario from  Ensemble, this scenario is not yet
            // adjusted to WG at a site

            if(rbEnsemble.Checked) 
            {
               // Scenario file should be created for  GCM, Emmision and Period
                GCM = new EnsembleGCM(cbGCM.Text, cbEmission.Text, cbPeriod.Text);
                SC=GCM.GetGCMScenario(WG.SiteName, WG.lon, WG.lat);
            }


            // run generator here
            Cursor.Current = Cursors.WaitCursor;
            this.Refresh();

            try
            {

                WGP wgSc = new WGP(WG, SC);
                wgSc.Generate(Convert.ToInt32(tbNumYears.Text), Convert.ToInt32(cbRandSeed.Text), wgn.OutDir);

                MessageBox.Show("That's all, folks!");

            }
            catch (Exception exc)
            {
                MessageBox.Show("Error in generating scenario " + exc.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        
            Cursor.Current = Cursors.Default;

 
        }

 
        private void bViewSCE_Click(object sender, EventArgs e)
        {
            Scenario SC = null;
            EnsembleGCM GCM = null;
            double Lon = 0, Lat =52, Alt = 5;
            String SiteName = "site", WGSitePath;
            WGP WG;

            LarsWGNames wgn = LarsWGNames.Instance;

            try
            {
                if (rbSite.Checked)
                {
                    WGSitePath = wgn.GenDir + cbSites.Text + wgn.TagWGext;
                    WG = new WGP(WGSitePath);
                    SiteName = WG.SiteName;
                    Lon = WG.lon;
                    Lat = WG.lat;
                    Alt = WG.alt;
                }

                if (rbXY.Checked)
                {
                    SiteName = textBoxName.Text;
                    Lon = LWGFunctions.ConvertToDouble(textBoxLon.Text);
                    Lat = LWGFunctions.ConvertToDouble(textBoxLat.Text);
                    Alt = LWGFunctions.ConvertToDouble(textBoxAlt.Text);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Parameters invalid: "+ex.Message);
                return;
            }

            try
            {
                if (rbBaseline.Checked)
                {
                    SC = new Scenario();
                }

                if (rbEnsemble.Checked)
                {
                    // Scenario file should be created for  GCM, Emmision and Period
                    GCM = new EnsembleGCM(cbGCM.Text, cbEmission.Text, cbPeriod.Text);
                    SC = GCM.GetGCMScenario(SiteName, Lon, Lat);
                 
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot extract scenario: " + ex.Message);
                return;
            }

            String SceFile = wgn.OutDir + "scetmp.sce";
            SC.save(SceFile);
            System.Diagnostics.Process.Start("notepad.exe", SceFile);


        }

        private void bViewWG_Click(object sender, EventArgs e)
        {

            WGP WG = null;
            double Lon, Lat, Alt;
            String SiteName, WGSitePath;

            LarsWGNames wgn = LarsWGNames.Instance;

            // Activate WG from a site parameter file
            if (rbSite.Checked)
            {
                WGSitePath = wgn.GenDir + cbSites.Text + wgn.TagWGext;
                System.Diagnostics.Process.Start("notepad.exe", WGSitePath);
                return;
            }

            // Extract WG file from ELPIS using coordinates
            if (rbXY.Checked)
            {
                SiteName = textBoxName.Text;
                Lon = LWGFunctions.ConvertToDouble(textBoxLon.Text);
                Lat = LWGFunctions.ConvertToDouble(textBoxLat.Text);
                Alt = LWGFunctions.ConvertToDouble(textBoxAlt.Text);

                STGRegion ELPIS = STGRegion.Instance;
                WG = ELPIS.Interpolate(SiteName, Lon, Lat, Alt);

                String ParamFile = wgn.OutDir + "wgtmp.wgx";
                WG.save(ParamFile);
                
                System.Diagnostics.Process.Start("notepad.exe", ParamFile);

                // File.Delete(ParamFile);
            }
        }

        private void cbSites_Enter(object sender, EventArgs e)
        {
            // Reload sites

            String path = wgn.StatDir + wgn.SiteDB;
            cbSites.DataSource = LWGFunctions.LoadSiteNames(path);

        }

        private void bHelp_Click(object sender, EventArgs e)
        {
            string help = wgn.LarswgDir + "Help//LARSWG-QuickStart.pdf";
            System.Diagnostics.Process.Start("acrobat.exe", help);
        }
    }
}
