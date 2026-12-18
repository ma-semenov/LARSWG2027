using System;
using System.Windows.Forms;
using System.IO;

namespace LARSWG
{
    public partial class FDirectory : Form
    {
        LarsWGNames wgn = LarsWGNames.Instance;
        private String BkSlash = "\\";
        
        public FDirectory()
        {
            InitializeComponent();
            tbAnalysis.Text = wgn.StatDir;
            tbGenerator.Text= wgn.GenDir;
            tbOutput.Text   = wgn.OutDir;
            if (wgn.FLElpis) cbBaseline.Checked = true; else cbBaseline.Checked =false;
 
            if (wgn.RegionAvailable) labelRegion.Text = wgn.RegionName;
            else labelRegion.Text = "Not-available";
            if (wgn.EnsembleAvailable) labelEnsemble.Text = Path.GetFileNameWithoutExtension(wgn.SFSENSFile);
            else labelEnsemble.Text = "Not-available";

        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            tbAnalysis.Text = wgn.StatDir;
            tbGenerator.Text = wgn.GenDir;
            tbOutput.Text = wgn.OutDir;
            Hide();
        }

        private void bSave_Click(object sender, EventArgs e)
        {

            if (!Directory.Exists(tbAnalysis.Text) || !Directory.Exists(tbGenerator.Text) ||
                !Directory.Exists(tbGenerator.Text))
            {
                MessageBox.Show("Some directories do not exsist. Please, check!");
                return;
            }
            wgn.StatDir = tbAnalysis.Text;
            wgn.GenDir = tbGenerator.Text;
            wgn.OutDir = tbOutput.Text;

            wgn.Save();
            
           //  MessageBox.Show("Settings saved");
            Hide();
        }

      
        private void tbAnalysis_DoubleClick(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                tbAnalysis.Text = folderBrowserDialog1.SelectedPath + BkSlash;
            }

        }

        private void tbGenerator_DoubleClick(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                tbGenerator.Text = folderBrowserDialog1.SelectedPath + BkSlash;
            }
        }

        private void tbOutput_DoubleClick(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                tbOutput.Text = folderBrowserDialog1.SelectedPath + BkSlash;
           }
        }

        private void cbBaseline_CheckedChanged(object sender, EventArgs e)
        {
            if (cbBaseline.Checked) wgn.FLElpis = true;
            else wgn.FLElpis = false;

        }

        private void tbAnalysis_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelEnsemble_Click(object sender, EventArgs e)
        {

        }
    }
}
