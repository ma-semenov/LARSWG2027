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
    public partial class FSiteScenario : Form
    {

        private List<String> randNum;
        GCMs ENS = GCMs.Instance;
        LarsWGNames wgn = LarsWGNames.Instance;
        
        
        public FSiteScenario()
        {

            InitializeComponent();

            randNum = new List<string>() {"787", "1777", "2777", "3767", "4787", "5717", "7757"};
            tBoxSceFile.Text = wgn.LastScenario;

            String path = wgn.StatDir + wgn.SiteDB;
            CBoxSite.DataSource = LWGFunctions.LoadSiteNames(path);

            tBoxNumYears.Text = "100";
            cBoxRandSeed.DataSource = randNum;
            rButtonBaseline.Checked = true;
            // rButtonCMIP5.Text = Path.GetFileNameWithoutExtension(wgn.SFSENSFile);
            rButtonCMIP5.Text = wgn.SFSENSFile;
        }

        private void bExit_Click(object sender, EventArgs e)
        {
            
            Hide();
        }

        private void rButtonCMIP5_CheckedChanged(object sender, EventArgs e)
        {

            if (rButtonCMIP5.Checked)
            {
                cBoxGCM.DataSource = ENS.gcm;
                cBoxEmission.DataSource = ENS.rcp[cBoxGCM.SelectedIndex];
                cBoxPeriod.DataSource = ENS.prd[cBoxGCM.SelectedIndex];
            }
            else
            {
                cBoxGCM.DataSource = null;
                cBoxEmission.DataSource = null;
                cBoxPeriod.DataSource = null; 

            }

        }

        private void bEdit_Click(object sender, EventArgs e)
        {

            Scenario sce = new Scenario();
            String SceFile;

            SceFile = wgn.OutDir + "scetmp.sce";

            // Activate WG site
            String WGSite = wgn.GenDir + CBoxSite.Text + wgn.TagWGext;
            WGP wg = new WGP(WGSite);

            // Scenario from the sce-file

            if (rButtonSceFile.Checked)
            {
                sce = new Scenario(tBoxSceFile.Text);
            }

            // Scenario from Ensemble GCM

            if (rButtonCMIP5.Checked)
            {
                // Scenario file should be created for  GCM, Emmision and Period
                EnsembleGCM GCM = new EnsembleGCM(cBoxGCM.Text, cBoxEmission.Text, cBoxPeriod.Text);
                sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);
            }

            sce.save(SceFile);

            System.Diagnostics.Process.Start("notepad.exe", SceFile);

           // File.Delete(SceFile);
        }

        private void bRun_Click(object sender, EventArgs e)
        {
            
            string  WGSite;
            Scenario sce = new Scenario();
            int NumYears, RandSeed;

            LarsWGNames wgn = LarsWGNames.Instance;

            // Activate WG site
            WGSite = wgn.GenDir+CBoxSite.Text+wgn.TagWGext;
            WGP wg = new WGP(WGSite);
            NumYears = Convert.ToInt32(tBoxNumYears.Text);
            RandSeed = Convert.ToInt32(cBoxRandSeed.Text);
            
            // Initialise Frand with RandSeed
            // Frand() initialised in WGP.Generate
            // LWGFunctions.FrandInit(RandSeed);

            // Activate scenario from scenario file or from Ensemble
            // This scenario is not adjusted to wg at a site yet

            Cursor.Current = Cursors.WaitCursor;

            try
            {

                if (rButtonBaseline.Checked) 
                {
                     wg.Generate(NumYears, RandSeed, wgn.OutDir);
                     MessageBox.Show("That's all, folks!");
                     return;
                }

                // Scenario from the sce-file

                if(rButtonSceFile.Checked) 
                {
                    sce = new Scenario(tBoxSceFile.Text);
                }

                // Scenario from Ensemble GCM
  
                if(rButtonCMIP5.Checked) 
                {
                 // Scenario file should be created for  GCM, Emmision and Period
                  EnsembleGCM GCM = new EnsembleGCM(cBoxGCM.Text, cBoxEmission.Text, cBoxPeriod.Text);
                  sce = GCM.GetGCMScenario(wg.SiteName, wg.lon, wg.lat);
                }

                // Generate scenarios
                
                WGP wgSc = new WGP(wg, sce);
                wgSc.Generate(NumYears, RandSeed, wgn.OutDir);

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

        }

        private void cBoxGCM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rButtonCMIP5.Checked)
            {
                cBoxEmission.DataSource = ENS.rcp[cBoxGCM.SelectedIndex];
                cBoxPeriod.DataSource = ENS.prd[cBoxGCM.SelectedIndex];
            }
        }

        private void tBoxSceFile_TextChanged(object sender, EventArgs e)
        {
            wgn.LastScenario = tBoxSceFile.Text;
        }

        private void tBoxSceFile_DoubleClick(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                tBoxSceFile.Text = openFileDialog1.FileName;
                wgn.LastScenario = tBoxSceFile.Text;
            }

        }

        private void CBoxSite_Enter(object sender, EventArgs e)
        {

            // Reload sites
            
            String path = wgn.StatDir + wgn.SiteDB;
            CBoxSite.DataSource = LWGFunctions.LoadSiteNames(path);

        }

        private void bHelp_Click(object sender, EventArgs e)
        {
            string help = wgn.LarswgDir + "Help//LARSWG-QuickStart.pdf";
            System.Diagnostics.Process.Start("acrobat.exe", help);
        }
    }
}
