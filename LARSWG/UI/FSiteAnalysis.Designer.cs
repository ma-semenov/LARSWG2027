namespace LARSWG
{
    partial class FSiteAnalysis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FSiteAnalysis));
            this.LSite = new System.Windows.Forms.Label();
            this.BRun = new System.Windows.Forms.Button();
            this.ESite = new System.Windows.Forms.TextBox();
            this.BExit = new System.Windows.Forms.Button();
            this.openFDSite = new System.Windows.Forms.OpenFileDialog();
            this.BHelp = new System.Windows.Forms.Button();
            this.bdWorkerSiteAmalysis = new System.ComponentModel.BackgroundWorker();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // LSite
            // 
            this.LSite.AutoSize = true;
            this.LSite.Location = new System.Drawing.Point(16, 18);
            this.LSite.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LSite.Name = "LSite";
            this.LSite.Size = new System.Drawing.Size(32, 17);
            this.LSite.TabIndex = 1;
            this.LSite.Text = "Site";
            // 
            // BRun
            // 
            this.BRun.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BRun.Location = new System.Drawing.Point(71, 63);
            this.BRun.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BRun.Name = "BRun";
            this.BRun.Size = new System.Drawing.Size(53, 28);
            this.BRun.TabIndex = 2;
            this.BRun.Text = "Run";
            this.toolTip1.SetToolTip(this.BRun, "Run site analysis");
            this.BRun.UseVisualStyleBackColor = true;
            this.BRun.Click += new System.EventHandler(this.BRun_Click);
            // 
            // ESite
            // 
            this.ESite.Location = new System.Drawing.Point(71, 15);
            this.ESite.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ESite.Name = "ESite";
            this.ESite.Size = new System.Drawing.Size(244, 22);
            this.ESite.TabIndex = 3;
            this.toolTip1.SetToolTip(this.ESite, "Click to select st-file");
            this.ESite.TextChanged += new System.EventHandler(this.ESite_TextChanged);
            this.ESite.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ESite_MouseDoubleClick);
            // 
            // BExit
            // 
            this.BExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BExit.Location = new System.Drawing.Point(260, 63);
            this.BExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BExit.Name = "BExit";
            this.BExit.Size = new System.Drawing.Size(56, 28);
            this.BExit.TabIndex = 4;
            this.BExit.Text = "Exit";
            this.BExit.UseVisualStyleBackColor = true;
            this.BExit.Click += new System.EventHandler(this.BExit_Click);
            // 
            // openFDSite
            // 
            this.openFDSite.Filter = "Site files (*.st)|*.st";
            // 
            // BHelp
            // 
            this.BHelp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BHelp.Location = new System.Drawing.Point(168, 63);
            this.BHelp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BHelp.Name = "BHelp";
            this.BHelp.Size = new System.Drawing.Size(53, 28);
            this.BHelp.TabIndex = 5;
            this.BHelp.Text = "Help";
            this.BHelp.UseVisualStyleBackColor = true;
            this.BHelp.Click += new System.EventHandler(this.BHelp_Click);
            // 
            // bdWorkerSiteAmalysis
            // 
            this.bdWorkerSiteAmalysis.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bdWorkerSiteAmalysis_DoWork);
            this.bdWorkerSiteAmalysis.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bdWorkerSiteAmalysis_RunWorkerCompleted);
            // 
            // FSiteAnalysis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(353, 139);
            this.ControlBox = false;
            this.Controls.Add(this.BHelp);
            this.Controls.Add(this.BExit);
            this.Controls.Add(this.ESite);
            this.Controls.Add(this.BRun);
            this.Controls.Add(this.LSite);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FSiteAnalysis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Site Analysis";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LSite;
        private System.Windows.Forms.Button BRun;
        private System.Windows.Forms.TextBox ESite;
        private System.Windows.Forms.Button BExit;
        private System.Windows.Forms.OpenFileDialog openFDSite;
        private System.Windows.Forms.Button BHelp;
        private System.ComponentModel.BackgroundWorker bdWorkerSiteAmalysis;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}