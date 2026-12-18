using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LARSWG
{
    public partial class FSiteAnalysis : Form
    {

        LarsWGNames wgn = LarsWGNames.Instance;

        public FSiteAnalysis()
        {
            InitializeComponent();
            ESite.Text = wgn.LastSite;
        }

        private void ESite_TextChanged(object sender, EventArgs e)
        {
             wgn.LastSite= ESite.Text;
        }

        private void BExit_Click(object sender, EventArgs e)
        {
            Hide();
        }

        /// <summary> Select st-file </summary>
        private void ESite_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (openFDSite.ShowDialog() == DialogResult.OK) 
            ESite.Text = openFDSite.FileName;
            Refresh();
        }

        /// <summary> Run Statistics for a selected st-file </summary>
        private void BRun_Click(object sender, EventArgs e)
        {

            if (ESite.Text.Length == 0)
            {
                if (openFDSite.ShowDialog() == DialogResult.OK) ESite.Text = openFDSite.FileName;
                Refresh();
            }

            try
            {


                Cursor.Current = Cursors.WaitCursor;

                Global.Statistics(ESite.Text, true);
                // bdWorkerSiteAmalysis.RunWorkerAsync();

                String siteName = LWGFunctions.GetSiteNameFromSTfile(ESite.Text);
                QTest x = new QTest();
                x.RunQTest(siteName);

                Cursor.Current = Cursors.Default;
                MessageBox.Show("That's all, folks!");
                // Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in weather files " + ex.Message);
            }
        }

        /// <summary> Run statistics as BackgroundWorker  </summary>
        private void bdWorkerSiteAmalysis_DoWork(object sender, DoWorkEventArgs e)
        {

            Global.Statistics(ESite.Text, true);
            
        }

        private void bdWorkerSiteAmalysis_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Cursor.Current = Cursors.Default;
            MessageBox.Show("That's all, folks!");
        }

        private void BHelp_Click(object sender, EventArgs e)
        {
			string help = wgn.LarswgDir + "Help//LARSWG-QuickStart.pdf";
            System.Diagnostics.Process.Start("acrobat.exe", help);
        }
    }
}
