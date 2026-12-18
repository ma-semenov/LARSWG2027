namespace LARSWG
{
    partial class FEurope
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
            this.groupBoxSite = new System.Windows.Forms.GroupBox();
            this.cbSites = new System.Windows.Forms.ComboBox();
            this.textBoxAlt = new System.Windows.Forms.TextBox();
            this.textBoxLat = new System.Windows.Forms.TextBox();
            this.textBoxLon = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rbXY = new System.Windows.Forms.RadioButton();
            this.rbSite = new System.Windows.Forms.RadioButton();
            this.groupBoxScenario = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbPeriod = new System.Windows.Forms.ComboBox();
            this.cbEmission = new System.Windows.Forms.ComboBox();
            this.cbGCM = new System.Windows.Forms.ComboBox();
            this.rbEnsemble = new System.Windows.Forms.RadioButton();
            this.rbBaseline = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bViewSCE = new System.Windows.Forms.Button();
            this.bExit = new System.Windows.Forms.Button();
            this.bHelp = new System.Windows.Forms.Button();
            this.bViewWG = new System.Windows.Forms.Button();
            this.bRun = new System.Windows.Forms.Button();
            this.cbRandSeed = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbNumYears = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxSite.SuspendLayout();
            this.groupBoxScenario.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxSite
            // 
            this.groupBoxSite.Controls.Add(this.cbSites);
            this.groupBoxSite.Controls.Add(this.textBoxAlt);
            this.groupBoxSite.Controls.Add(this.textBoxLat);
            this.groupBoxSite.Controls.Add(this.textBoxLon);
            this.groupBoxSite.Controls.Add(this.textBoxName);
            this.groupBoxSite.Controls.Add(this.label4);
            this.groupBoxSite.Controls.Add(this.label3);
            this.groupBoxSite.Controls.Add(this.label2);
            this.groupBoxSite.Controls.Add(this.label1);
            this.groupBoxSite.Controls.Add(this.rbXY);
            this.groupBoxSite.Controls.Add(this.rbSite);
            this.groupBoxSite.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxSite.Location = new System.Drawing.Point(15, 24);
            this.groupBoxSite.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxSite.Name = "groupBoxSite";
            this.groupBoxSite.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxSite.Size = new System.Drawing.Size(279, 197);
            this.groupBoxSite.TabIndex = 0;
            this.groupBoxSite.TabStop = false;
            this.groupBoxSite.Text = "Select site";
            // 
            // cbSites
            // 
            this.cbSites.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSites.FormattingEnabled = true;
            this.cbSites.Location = new System.Drawing.Point(127, 38);
            this.cbSites.Margin = new System.Windows.Forms.Padding(4);
            this.cbSites.Name = "cbSites";
            this.cbSites.Size = new System.Drawing.Size(136, 24);
            this.cbSites.TabIndex = 10;
            this.cbSites.Enter += new System.EventHandler(this.cbSites_Enter);
            // 
            // textBoxAlt
            // 
            this.textBoxAlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxAlt.Location = new System.Drawing.Point(199, 149);
            this.textBoxAlt.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxAlt.Name = "textBoxAlt";
            this.textBoxAlt.Size = new System.Drawing.Size(64, 22);
            this.textBoxAlt.TabIndex = 9;
            // 
            // textBoxLat
            // 
            this.textBoxLat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxLat.Location = new System.Drawing.Point(112, 149);
            this.textBoxLat.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxLat.Name = "textBoxLat";
            this.textBoxLat.Size = new System.Drawing.Size(64, 22);
            this.textBoxLat.TabIndex = 8;
            // 
            // textBoxLon
            // 
            this.textBoxLon.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxLon.Location = new System.Drawing.Point(27, 149);
            this.textBoxLon.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxLon.Name = "textBoxLon";
            this.textBoxLon.Size = new System.Drawing.Size(64, 22);
            this.textBoxLon.TabIndex = 7;
            // 
            // textBoxName
            // 
            this.textBoxName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxName.Location = new System.Drawing.Point(131, 97);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(132, 22);
            this.textBoxName.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(208, 129);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "alt, m";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(141, 129);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "lat";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 129);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "lon";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 104);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "site name";
            // 
            // rbXY
            // 
            this.rbXY.AutoSize = true;
            this.rbXY.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbXY.Location = new System.Drawing.Point(8, 69);
            this.rbXY.Margin = new System.Windows.Forms.Padding(4);
            this.rbXY.Name = "rbXY";
            this.rbXY.Size = new System.Drawing.Size(208, 21);
            this.rbXY.TabIndex = 1;
            this.rbXY.Text = "or enter site coordinates";
            this.rbXY.UseVisualStyleBackColor = true;
            // 
            // rbSite
            // 
            this.rbSite.AutoSize = true;
            this.rbSite.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSite.Location = new System.Drawing.Point(8, 38);
            this.rbSite.Margin = new System.Windows.Forms.Padding(4);
            this.rbSite.Name = "rbSite";
            this.rbSite.Size = new System.Drawing.Size(94, 21);
            this.rbSite.TabIndex = 0;
            this.rbSite.Text = "local site";
            this.rbSite.UseVisualStyleBackColor = true;
            // 
            // groupBoxScenario
            // 
            this.groupBoxScenario.Controls.Add(this.label7);
            this.groupBoxScenario.Controls.Add(this.label6);
            this.groupBoxScenario.Controls.Add(this.label5);
            this.groupBoxScenario.Controls.Add(this.cbPeriod);
            this.groupBoxScenario.Controls.Add(this.cbEmission);
            this.groupBoxScenario.Controls.Add(this.cbGCM);
            this.groupBoxScenario.Controls.Add(this.rbEnsemble);
            this.groupBoxScenario.Controls.Add(this.rbBaseline);
            this.groupBoxScenario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxScenario.Location = new System.Drawing.Point(15, 229);
            this.groupBoxScenario.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxScenario.Name = "groupBoxScenario";
            this.groupBoxScenario.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxScenario.Size = new System.Drawing.Size(277, 191);
            this.groupBoxScenario.TabIndex = 1;
            this.groupBoxScenario.TabStop = false;
            this.groupBoxScenario.Text = "Select cliamte scenario";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(71, 152);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 17);
            this.label7.TabIndex = 7;
            this.label7.Text = "period";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(56, 115);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 17);
            this.label6.TabIndex = 6;
            this.label6.Text = "emission";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(77, 80);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 17);
            this.label5.TabIndex = 5;
            this.label5.Text = "GCM";
            // 
            // cbPeriod
            // 
            this.cbPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPeriod.FormattingEnabled = true;
            this.cbPeriod.Location = new System.Drawing.Point(127, 145);
            this.cbPeriod.Margin = new System.Windows.Forms.Padding(4);
            this.cbPeriod.Name = "cbPeriod";
            this.cbPeriod.Size = new System.Drawing.Size(136, 25);
            this.cbPeriod.TabIndex = 4;
            // 
            // cbEmission
            // 
            this.cbEmission.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbEmission.FormattingEnabled = true;
            this.cbEmission.Location = new System.Drawing.Point(127, 108);
            this.cbEmission.Margin = new System.Windows.Forms.Padding(4);
            this.cbEmission.Name = "cbEmission";
            this.cbEmission.Size = new System.Drawing.Size(136, 25);
            this.cbEmission.TabIndex = 3;
            // 
            // cbGCM
            // 
            this.cbGCM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbGCM.FormattingEnabled = true;
            this.cbGCM.Location = new System.Drawing.Point(127, 72);
            this.cbGCM.Margin = new System.Windows.Forms.Padding(4);
            this.cbGCM.Name = "cbGCM";
            this.cbGCM.Size = new System.Drawing.Size(136, 25);
            this.cbGCM.TabIndex = 2;
            // 
            // rbEnsemble
            // 
            this.rbEnsemble.AutoSize = true;
            this.rbEnsemble.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbEnsemble.Location = new System.Drawing.Point(8, 56);
            this.rbEnsemble.Margin = new System.Windows.Forms.Padding(4);
            this.rbEnsemble.Name = "rbEnsemble";
            this.rbEnsemble.Size = new System.Drawing.Size(61, 21);
            this.rbEnsemble.TabIndex = 1;
            this.rbEnsemble.TabStop = true;
            this.rbEnsemble.Text = "CMIP";
            this.rbEnsemble.UseVisualStyleBackColor = true;
            this.rbEnsemble.CheckedChanged += new System.EventHandler(this.radioButtonCMIP5_CheckedChanged);
            // 
            // rbBaseline
            // 
            this.rbBaseline.AutoSize = true;
            this.rbBaseline.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbBaseline.Location = new System.Drawing.Point(8, 27);
            this.rbBaseline.Margin = new System.Windows.Forms.Padding(4);
            this.rbBaseline.Name = "rbBaseline";
            this.rbBaseline.Size = new System.Drawing.Size(82, 21);
            this.rbBaseline.TabIndex = 0;
            this.rbBaseline.TabStop = true;
            this.rbBaseline.Text = "baseline";
            this.rbBaseline.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bViewSCE);
            this.panel1.Controls.Add(this.bExit);
            this.panel1.Controls.Add(this.bHelp);
            this.panel1.Controls.Add(this.bViewWG);
            this.panel1.Controls.Add(this.bRun);
            this.panel1.Location = new System.Drawing.Point(300, 48);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(60, 372);
            this.panel1.TabIndex = 20;
            // 
            // bViewSCE
            // 
            this.bViewSCE.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bViewSCE.Location = new System.Drawing.Point(3, 180);
            this.bViewSCE.Name = "bViewSCE";
            this.bViewSCE.Size = new System.Drawing.Size(52, 42);
            this.bViewSCE.TabIndex = 4;
            this.bViewSCE.Text = "View SCE";
            this.toolTip1.SetToolTip(this.bViewSCE, "GCM-based sce-file");
            this.bViewSCE.UseVisualStyleBackColor = true;
            this.bViewSCE.Click += new System.EventHandler(this.bViewSCE_Click);
            // 
            // bExit
            // 
            this.bExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bExit.Location = new System.Drawing.Point(3, 293);
            this.bExit.Name = "bExit";
            this.bExit.Size = new System.Drawing.Size(52, 42);
            this.bExit.TabIndex = 3;
            this.bExit.Text = "Exit";
            this.bExit.UseVisualStyleBackColor = true;
            this.bExit.Click += new System.EventHandler(this.bExit_Click);
            // 
            // bHelp
            // 
            this.bHelp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bHelp.Location = new System.Drawing.Point(3, 236);
            this.bHelp.Name = "bHelp";
            this.bHelp.Size = new System.Drawing.Size(52, 42);
            this.bHelp.TabIndex = 2;
            this.bHelp.Text = "Help";
            this.bHelp.UseVisualStyleBackColor = true;
            this.bHelp.Click += new System.EventHandler(this.bHelp_Click);
            // 
            // bViewWG
            // 
            this.bViewWG.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bViewWG.Location = new System.Drawing.Point(3, 123);
            this.bViewWG.Name = "bViewWG";
            this.bViewWG.Size = new System.Drawing.Size(52, 42);
            this.bViewWG.TabIndex = 1;
            this.bViewWG.Text = "View WG";
            this.toolTip1.SetToolTip(this.bViewWG, "Interpolated LARS-WG site parameters");
            this.bViewWG.UseVisualStyleBackColor = true;
            this.bViewWG.Click += new System.EventHandler(this.bViewWG_Click);
            // 
            // bRun
            // 
            this.bRun.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bRun.Location = new System.Drawing.Point(3, 67);
            this.bRun.Name = "bRun";
            this.bRun.Size = new System.Drawing.Size(52, 42);
            this.bRun.TabIndex = 0;
            this.bRun.Text = "Run";
            this.toolTip1.SetToolTip(this.bRun, "Generate climate scenario");
            this.bRun.UseVisualStyleBackColor = true;
            this.bRun.Click += new System.EventHandler(this.bRun_Click);
            // 
            // cbRandSeed
            // 
            this.cbRandSeed.FormattingEnabled = true;
            this.cbRandSeed.Location = new System.Drawing.Point(141, 484);
            this.cbRandSeed.Name = "cbRandSeed";
            this.cbRandSeed.Size = new System.Drawing.Size(136, 24);
            this.cbRandSeed.TabIndex = 25;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(57, 488);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(68, 16);
            this.label8.TabIndex = 24;
            this.label8.Text = "rand.seed";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tbNumYears
            // 
            this.tbNumYears.Location = new System.Drawing.Point(141, 454);
            this.tbNumYears.Name = "tbNumYears";
            this.tbNumYears.Size = new System.Drawing.Size(75, 22);
            this.tbNumYears.TabIndex = 23;
            this.tbNumYears.Text = "100";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(57, 458);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 16);
            this.label9.TabIndex = 22;
            this.label9.Text = "num.years";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(19, 424);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(247, 20);
            this.label10.TabIndex = 21;
            this.label10.Text = "Select num.years, rand.seed";
            // 
            // FEurope
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(367, 523);
            this.ControlBox = false;
            this.Controls.Add(this.cbRandSeed);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbNumYears);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBoxScenario);
            this.Controls.Add(this.groupBoxSite);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FEurope";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Region: Europe";
            this.groupBoxSite.ResumeLayout(false);
            this.groupBoxSite.PerformLayout();
            this.groupBoxScenario.ResumeLayout(false);
            this.groupBoxScenario.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxSite;
        private System.Windows.Forms.ComboBox cbSites;
        private System.Windows.Forms.TextBox textBoxAlt;
        private System.Windows.Forms.TextBox textBoxLat;
        private System.Windows.Forms.TextBox textBoxLon;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbXY;
        private System.Windows.Forms.RadioButton rbSite;
        private System.Windows.Forms.GroupBox groupBoxScenario;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbPeriod;
        private System.Windows.Forms.ComboBox cbEmission;
        private System.Windows.Forms.ComboBox cbGCM;
        private System.Windows.Forms.RadioButton rbEnsemble;
        private System.Windows.Forms.RadioButton rbBaseline;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button bExit;
        private System.Windows.Forms.Button bHelp;
        private System.Windows.Forms.Button bViewWG;
        private System.Windows.Forms.Button bRun;
        private System.Windows.Forms.ComboBox cbRandSeed;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbNumYears;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button bViewSCE;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}