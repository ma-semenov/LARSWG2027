namespace LARSWG
{
    partial class LARSWG6Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LARSWG6Form));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.analysisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.siteAnalysisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.climateSensitivityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generatorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.siteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.regionMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.europeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.multiRunMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MRAnalysisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mRGeneratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.euroGeneratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sceGeneratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.toolTipLARSWG = new System.Windows.Forms.ToolTip(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.analysisToolStripMenuItem,
            this.generatorToolStripMenuItem,
            this.regionMenuItem,
            this.multiRunMenuItem,
            this.optionsToolStripMenuItem,
            this.helpToolStripMenuItem,
            this.eToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(508, 26);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // analysisToolStripMenuItem
            // 
            this.analysisToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.siteAnalysisToolStripMenuItem,
            this.climateSensitivityToolStripMenuItem});
            this.analysisToolStripMenuItem.Name = "analysisToolStripMenuItem";
            this.analysisToolStripMenuItem.Size = new System.Drawing.Size(76, 22);
            this.analysisToolStripMenuItem.Text = "Analysis";
            // 
            // siteAnalysisToolStripMenuItem
            // 
            this.siteAnalysisToolStripMenuItem.AutoToolTip = true;
            this.siteAnalysisToolStripMenuItem.Name = "siteAnalysisToolStripMenuItem";
            this.siteAnalysisToolStripMenuItem.Size = new System.Drawing.Size(209, 26);
            this.siteAnalysisToolStripMenuItem.Text = "Site Analysis";
            this.siteAnalysisToolStripMenuItem.ToolTipText = "Compute site parameters";
            this.siteAnalysisToolStripMenuItem.Click += new System.EventHandler(this.siteAnalysisToolStripMenuItem_Click);
            // 
            // climateSensitivityToolStripMenuItem
            // 
            this.climateSensitivityToolStripMenuItem.Enabled = false;
            this.climateSensitivityToolStripMenuItem.Name = "climateSensitivityToolStripMenuItem";
            this.climateSensitivityToolStripMenuItem.Size = new System.Drawing.Size(209, 26);
            this.climateSensitivityToolStripMenuItem.Text = "Climate Sensitivity";
            this.climateSensitivityToolStripMenuItem.ToolTipText = "Compute CSIndex";
            this.climateSensitivityToolStripMenuItem.Visible = false;
            this.climateSensitivityToolStripMenuItem.Click += new System.EventHandler(this.climateSensitivityToolStripMenuItem_Click);
            // 
            // generatorToolStripMenuItem
            // 
            this.generatorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.siteToolStripMenuItem});
            this.generatorToolStripMenuItem.Name = "generatorToolStripMenuItem";
            this.generatorToolStripMenuItem.Size = new System.Drawing.Size(89, 22);
            this.generatorToolStripMenuItem.Text = "Generator";
            // 
            // siteToolStripMenuItem
            // 
            this.siteToolStripMenuItem.AutoToolTip = true;
            this.siteToolStripMenuItem.Name = "siteToolStripMenuItem";
            this.siteToolStripMenuItem.Size = new System.Drawing.Size(115, 26);
            this.siteToolStripMenuItem.Text = "Site";
            this.siteToolStripMenuItem.ToolTipText = "Generate climate scenario";
            this.siteToolStripMenuItem.Click += new System.EventHandler(this.siteToolStripMenuItem_Click);
            // 
            // regionMenuItem
            // 
            this.regionMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.europeToolStripMenuItem});
            this.regionMenuItem.Name = "regionMenuItem";
            this.regionMenuItem.Size = new System.Drawing.Size(69, 22);
            this.regionMenuItem.Text = "Region";
            // 
            // europeToolStripMenuItem
            // 
            this.europeToolStripMenuItem.Name = "europeToolStripMenuItem";
            this.europeToolStripMenuItem.Size = new System.Drawing.Size(138, 26);
            this.europeToolStripMenuItem.Text = "Europe";
            this.europeToolStripMenuItem.Click += new System.EventHandler(this.europeToolStripMenuItem_Click);
            // 
            // multiRunMenuItem
            // 
            this.multiRunMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MRAnalysisToolStripMenuItem,
            this.mRGeneratorToolStripMenuItem,
            this.euroGeneratorToolStripMenuItem,
            this.sceGeneratorToolStripMenuItem});
            this.multiRunMenuItem.Name = "multiRunMenuItem";
            this.multiRunMenuItem.Size = new System.Drawing.Size(80, 22);
            this.multiRunMenuItem.Text = "MultiRun";
            // 
            // MRAnalysisToolStripMenuItem
            // 
            this.MRAnalysisToolStripMenuItem.Name = "MRAnalysisToolStripMenuItem";
            this.MRAnalysisToolStripMenuItem.Size = new System.Drawing.Size(198, 26);
            this.MRAnalysisToolStripMenuItem.Text = "MR.Analysis";
            this.MRAnalysisToolStripMenuItem.ToolTipText = "Calculate site parameters for observed weather";
            this.MRAnalysisToolStripMenuItem.Click += new System.EventHandler(this.mRToolStripMenuItem_Click);
            // 
            // mRGeneratorToolStripMenuItem
            // 
            this.mRGeneratorToolStripMenuItem.Name = "mRGeneratorToolStripMenuItem";
            this.mRGeneratorToolStripMenuItem.Size = new System.Drawing.Size(198, 26);
            this.mRGeneratorToolStripMenuItem.Text = "WGX.Generator";
            this.mRGeneratorToolStripMenuItem.ToolTipText = "Generate scenarios for site x GCM x RCP x period";
            this.mRGeneratorToolStripMenuItem.Click += new System.EventHandler(this.mRGeneratorToolStripMenuItem_Click);
            // 
            // euroGeneratorToolStripMenuItem
            // 
            this.euroGeneratorToolStripMenuItem.Name = "euroGeneratorToolStripMenuItem";
            this.euroGeneratorToolStripMenuItem.Size = new System.Drawing.Size(198, 26);
            this.euroGeneratorToolStripMenuItem.Text = "ELP.Generator";
            this.euroGeneratorToolStripMenuItem.ToolTipText = "Generate scenarios for Europe using ELPIS (x,y,z)";
            this.euroGeneratorToolStripMenuItem.Click += new System.EventHandler(this.euroGeneratorToolStripMenuItem_Click);
            // 
            // sceGeneratorToolStripMenuItem
            // 
            this.sceGeneratorToolStripMenuItem.Name = "sceGeneratorToolStripMenuItem";
            this.sceGeneratorToolStripMenuItem.Size = new System.Drawing.Size(198, 26);
            this.sceGeneratorToolStripMenuItem.Text = "SCE.Generator";
            this.sceGeneratorToolStripMenuItem.ToolTipText = "Generate scenarios using user-defined sce-files";
            this.sceGeneratorToolStripMenuItem.Click += new System.EventHandler(this.sceGeneratorToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(74, 22);
            this.optionsToolStripMenuItem.Text = "Options";
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.optionsToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contentToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(52, 22);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // contentToolStripMenuItem
            // 
            this.contentToolStripMenuItem.Name = "contentToolStripMenuItem";
            this.contentToolStripMenuItem.Size = new System.Drawing.Size(142, 26);
            this.contentToolStripMenuItem.Text = "Content";
            this.contentToolStripMenuItem.Click += new System.EventHandler(this.contentToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(142, 26);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // eToolStripMenuItem
            // 
            this.eToolStripMenuItem.Name = "eToolStripMenuItem";
            this.eToolStripMenuItem.Size = new System.Drawing.Size(46, 22);
            this.eToolStripMenuItem.Text = "Exit";
            this.eToolStripMenuItem.Click += new System.EventHandler(this.eToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 506);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(508, 22);
            this.statusStrip1.TabIndex = 1;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(0, 16);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 16);
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(0, 16);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Analysis (*.clp)|*.clp|Generator (*.clg)|*.clg|Europe (*.cle)|*.cle|Sce(*.cls)|*." +
    "cls";
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Location = new System.Drawing.Point(0, 30);
            this.panel1.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel1.Size = new System.Drawing.Size(507, 476);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // LARSWG6Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(508, 528);
            this.ControlBox = false;
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LARSWG6Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LARS-WG 8 Stochastic Weather Generator";
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.LARSWG6Form_MouseClick);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem analysisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem siteAnalysisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem climateSensitivityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generatorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem siteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem regionMenuItem;
        private System.Windows.Forms.ToolStripMenuItem europeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem multiRunMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MRAnalysisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mRGeneratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem contentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolTip toolTipLARSWG;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem euroGeneratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sceGeneratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
    }
}