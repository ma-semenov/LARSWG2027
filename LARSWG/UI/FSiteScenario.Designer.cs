namespace LARSWG
{
    partial class FSiteScenario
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CBoxSite = new System.Windows.Forms.ComboBox();
            this.rButtonBaseline = new System.Windows.Forms.RadioButton();
            this.rButtonSceFile = new System.Windows.Forms.RadioButton();
            this.tBoxSceFile = new System.Windows.Forms.TextBox();
            this.rButtonCMIP5 = new System.Windows.Forms.RadioButton();
            this.cBoxGCM = new System.Windows.Forms.ComboBox();
            this.cBoxEmission = new System.Windows.Forms.ComboBox();
            this.cBoxPeriod = new System.Windows.Forms.ComboBox();
            this.labelGCM = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tBoxNumYears = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cBoxRandSeed = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bExit = new System.Windows.Forms.Button();
            this.bHelp = new System.Windows.Forms.Button();
            this.bEdit = new System.Windows.Forms.Button();
            this.bRun = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select site";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(33, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(207, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Select climate scenario";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(33, 344);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(247, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Select num.years, rand.seed";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(48, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Site";
            // 
            // CBoxSite
            // 
            this.CBoxSite.FormattingEnabled = true;
            this.CBoxSite.Location = new System.Drawing.Point(109, 53);
            this.CBoxSite.Name = "CBoxSite";
            this.CBoxSite.Size = new System.Drawing.Size(184, 24);
            this.CBoxSite.TabIndex = 4;
            this.toolTip1.SetToolTip(this.CBoxSite, "Select st-file");
            this.CBoxSite.Enter += new System.EventHandler(this.CBoxSite_Enter);
            // 
            // rButtonBaseline
            // 
            this.rButtonBaseline.AutoSize = true;
            this.rButtonBaseline.Location = new System.Drawing.Point(52, 129);
            this.rButtonBaseline.Name = "rButtonBaseline";
            this.rButtonBaseline.Size = new System.Drawing.Size(80, 20);
            this.rButtonBaseline.TabIndex = 5;
            this.rButtonBaseline.TabStop = true;
            this.rButtonBaseline.Text = "baseline";
            this.rButtonBaseline.UseVisualStyleBackColor = true;
            // 
            // rButtonSceFile
            // 
            this.rButtonSceFile.AutoSize = true;
            this.rButtonSceFile.Location = new System.Drawing.Point(52, 164);
            this.rButtonSceFile.Name = "rButtonSceFile";
            this.rButtonSceFile.Size = new System.Drawing.Size(71, 20);
            this.rButtonSceFile.TabIndex = 6;
            this.rButtonSceFile.TabStop = true;
            this.rButtonSceFile.Text = "sce-file";
            this.rButtonSceFile.UseVisualStyleBackColor = true;
            // 
            // tBoxSceFile
            // 
            this.tBoxSceFile.Location = new System.Drawing.Point(137, 161);
            this.tBoxSceFile.Name = "tBoxSceFile";
            this.tBoxSceFile.Size = new System.Drawing.Size(156, 22);
            this.tBoxSceFile.TabIndex = 7;
            this.toolTip1.SetToolTip(this.tBoxSceFile, "Select your own sce-file");
            this.tBoxSceFile.TextChanged += new System.EventHandler(this.tBoxSceFile_TextChanged);
            this.tBoxSceFile.DoubleClick += new System.EventHandler(this.tBoxSceFile_DoubleClick);
            // 
            // rButtonCMIP5
            // 
            this.rButtonCMIP5.AutoSize = true;
            this.rButtonCMIP5.Location = new System.Drawing.Point(52, 208);
            this.rButtonCMIP5.Name = "rButtonCMIP5";
            this.rButtonCMIP5.Size = new System.Drawing.Size(60, 20);
            this.rButtonCMIP5.TabIndex = 8;
            this.rButtonCMIP5.TabStop = true;
            this.rButtonCMIP5.Text = "CMIP";
            this.rButtonCMIP5.UseVisualStyleBackColor = true;
            this.rButtonCMIP5.CheckedChanged += new System.EventHandler(this.rButtonCMIP5_CheckedChanged);
            // 
            // cBoxGCM
            // 
            this.cBoxGCM.FormattingEnabled = true;
            this.cBoxGCM.Location = new System.Drawing.Point(137, 232);
            this.cBoxGCM.Name = "cBoxGCM";
            this.cBoxGCM.Size = new System.Drawing.Size(157, 24);
            this.cBoxGCM.TabIndex = 9;
            this.cBoxGCM.SelectedIndexChanged += new System.EventHandler(this.cBoxGCM_SelectedIndexChanged);
            // 
            // cBoxEmission
            // 
            this.cBoxEmission.FormattingEnabled = true;
            this.cBoxEmission.Location = new System.Drawing.Point(137, 267);
            this.cBoxEmission.Name = "cBoxEmission";
            this.cBoxEmission.Size = new System.Drawing.Size(157, 24);
            this.cBoxEmission.TabIndex = 10;
            // 
            // cBoxPeriod
            // 
            this.cBoxPeriod.FormattingEnabled = true;
            this.cBoxPeriod.Location = new System.Drawing.Point(137, 304);
            this.cBoxPeriod.Name = "cBoxPeriod";
            this.cBoxPeriod.Size = new System.Drawing.Size(157, 24);
            this.cBoxPeriod.TabIndex = 11;
            // 
            // labelGCM
            // 
            this.labelGCM.AutoSize = true;
            this.labelGCM.Location = new System.Drawing.Point(91, 239);
            this.labelGCM.Name = "labelGCM";
            this.labelGCM.Size = new System.Drawing.Size(37, 16);
            this.labelGCM.TabIndex = 12;
            this.labelGCM.Text = "GCM";
            this.labelGCM.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(68, 273);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "emission";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(84, 307);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "period";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(49, 383);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 16);
            this.label7.TabIndex = 15;
            this.label7.Text = "num.years";
            this.label7.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tBoxNumYears
            // 
            this.tBoxNumYears.Location = new System.Drawing.Point(129, 378);
            this.tBoxNumYears.Name = "tBoxNumYears";
            this.tBoxNumYears.Size = new System.Drawing.Size(75, 22);
            this.tBoxNumYears.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(47, 412);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(68, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "rand.seed";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cBoxRandSeed
            // 
            this.cBoxRandSeed.FormattingEnabled = true;
            this.cBoxRandSeed.Location = new System.Drawing.Point(129, 412);
            this.cBoxRandSeed.Name = "cBoxRandSeed";
            this.cBoxRandSeed.Size = new System.Drawing.Size(164, 24);
            this.cBoxRandSeed.TabIndex = 18;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bExit);
            this.panel1.Controls.Add(this.bHelp);
            this.panel1.Controls.Add(this.bEdit);
            this.panel1.Controls.Add(this.bRun);
            this.panel1.Location = new System.Drawing.Point(331, 53);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(60, 372);
            this.panel1.TabIndex = 19;
            // 
            // bExit
            // 
            this.bExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bExit.Location = new System.Drawing.Point(0, 225);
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
            this.bHelp.Location = new System.Drawing.Point(0, 159);
            this.bHelp.Name = "bHelp";
            this.bHelp.Size = new System.Drawing.Size(52, 42);
            this.bHelp.TabIndex = 2;
            this.bHelp.Text = "Help";
            this.bHelp.UseVisualStyleBackColor = true;
            this.bHelp.Click += new System.EventHandler(this.bHelp_Click);
            // 
            // bEdit
            // 
            this.bEdit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bEdit.Location = new System.Drawing.Point(0, 100);
            this.bEdit.Name = "bEdit";
            this.bEdit.Size = new System.Drawing.Size(52, 42);
            this.bEdit.TabIndex = 1;
            this.bEdit.TabStop = false;
            this.bEdit.Text = "View Sce";
            this.toolTip1.SetToolTip(this.bEdit, "View GCM scenario");
            this.bEdit.UseVisualStyleBackColor = true;
            this.bEdit.Click += new System.EventHandler(this.bEdit_Click);
            // 
            // bRun
            // 
            this.bRun.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bRun.Location = new System.Drawing.Point(0, 42);
            this.bRun.Name = "bRun";
            this.bRun.Size = new System.Drawing.Size(52, 42);
            this.bRun.TabIndex = 0;
            this.bRun.Text = "Run";
            this.toolTip1.SetToolTip(this.bRun, "Generate climate scenario");
            this.bRun.UseVisualStyleBackColor = true;
            this.bRun.Click += new System.EventHandler(this.bRun_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // FSiteScenario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 474);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cBoxRandSeed);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tBoxNumYears);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.labelGCM);
            this.Controls.Add(this.cBoxPeriod);
            this.Controls.Add(this.cBoxEmission);
            this.Controls.Add(this.cBoxGCM);
            this.Controls.Add(this.rButtonCMIP5);
            this.Controls.Add(this.tBoxSceFile);
            this.Controls.Add(this.rButtonSceFile);
            this.Controls.Add(this.rButtonBaseline);
            this.Controls.Add(this.CBoxSite);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FSiteScenario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Site Scenario";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox CBoxSite;
        private System.Windows.Forms.RadioButton rButtonBaseline;
        private System.Windows.Forms.RadioButton rButtonSceFile;
        private System.Windows.Forms.TextBox tBoxSceFile;
        private System.Windows.Forms.RadioButton rButtonCMIP5;
        private System.Windows.Forms.ComboBox cBoxGCM;
        private System.Windows.Forms.ComboBox cBoxEmission;
        private System.Windows.Forms.ComboBox cBoxPeriod;
        private System.Windows.Forms.Label labelGCM;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tBoxNumYears;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cBoxRandSeed;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button bExit;
        private System.Windows.Forms.Button bHelp;
        private System.Windows.Forms.Button bEdit;
        private System.Windows.Forms.Button bRun;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}