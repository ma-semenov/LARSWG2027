namespace LARSWG
{
    partial class FDirectory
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelRGN = new System.Windows.Forms.Label();
            this.labelENS = new System.Windows.Forms.Label();
            this.labelOutput = new System.Windows.Forms.Label();
            this.labelGenerator = new System.Windows.Forms.Label();
            this.labelAnalysis = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbBaseline = new System.Windows.Forms.CheckBox();
            this.labelRegion = new System.Windows.Forms.Label();
            this.tbOutput = new System.Windows.Forms.TextBox();
            this.labelEnsemble = new System.Windows.Forms.Label();
            this.tbGenerator = new System.Windows.Forms.TextBox();
            this.tbAnalysis = new System.Windows.Forms.TextBox();
            this.bSave = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelRGN);
            this.panel1.Controls.Add(this.labelENS);
            this.panel1.Controls.Add(this.labelOutput);
            this.panel1.Controls.Add(this.labelGenerator);
            this.panel1.Controls.Add(this.labelAnalysis);
            this.panel1.Location = new System.Drawing.Point(19, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(95, 190);
            this.panel1.TabIndex = 0;
            // 
            // labelRGN
            // 
            this.labelRGN.AutoSize = true;
            this.labelRGN.Location = new System.Drawing.Point(4, 137);
            this.labelRGN.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRGN.Name = "labelRGN";
            this.labelRGN.Size = new System.Drawing.Size(53, 17);
            this.labelRGN.TabIndex = 5;
            this.labelRGN.Text = "Region";
            // 
            // labelENS
            // 
            this.labelENS.AutoSize = true;
            this.labelENS.Location = new System.Drawing.Point(4, 111);
            this.labelENS.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelENS.Name = "labelENS";
            this.labelENS.Size = new System.Drawing.Size(70, 17);
            this.labelENS.TabIndex = 3;
            this.labelENS.Text = "Ensemble";
            // 
            // labelOutput
            // 
            this.labelOutput.AutoSize = true;
            this.labelOutput.Location = new System.Drawing.Point(4, 78);
            this.labelOutput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelOutput.Name = "labelOutput";
            this.labelOutput.Size = new System.Drawing.Size(51, 17);
            this.labelOutput.TabIndex = 2;
            this.labelOutput.Text = "Output";
            // 
            // labelGenerator
            // 
            this.labelGenerator.AutoSize = true;
            this.labelGenerator.Location = new System.Drawing.Point(4, 49);
            this.labelGenerator.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelGenerator.Name = "labelGenerator";
            this.labelGenerator.Size = new System.Drawing.Size(73, 17);
            this.labelGenerator.TabIndex = 1;
            this.labelGenerator.Text = "Generator";
            // 
            // labelAnalysis
            // 
            this.labelAnalysis.AutoSize = true;
            this.labelAnalysis.Location = new System.Drawing.Point(4, 20);
            this.labelAnalysis.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelAnalysis.Name = "labelAnalysis";
            this.labelAnalysis.Size = new System.Drawing.Size(88, 17);
            this.labelAnalysis.TabIndex = 0;
            this.labelAnalysis.Text = "Site Analysis";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.cbBaseline);
            this.panel2.Controls.Add(this.labelRegion);
            this.panel2.Controls.Add(this.tbOutput);
            this.panel2.Controls.Add(this.labelEnsemble);
            this.panel2.Controls.Add(this.tbGenerator);
            this.panel2.Controls.Add(this.tbAnalysis);
            this.panel2.Location = new System.Drawing.Point(121, 1);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(163, 190);
            this.panel2.TabIndex = 1;
            // 
            // cbBaseline
            // 
            this.cbBaseline.AutoSize = true;
            this.cbBaseline.Location = new System.Drawing.Point(0, 165);
            this.cbBaseline.Margin = new System.Windows.Forms.Padding(4);
            this.cbBaseline.Name = "cbBaseline";
            this.cbBaseline.Size = new System.Drawing.Size(155, 21);
            this.cbBaseline.TabIndex = 5;
            this.cbBaseline.Text = "Analysis 1985-2015";
            this.cbBaseline.UseVisualStyleBackColor = true;
            this.cbBaseline.CheckedChanged += new System.EventHandler(this.cbBaseline_CheckedChanged);
            // 
            // labelRegion
            // 
            this.labelRegion.AutoSize = true;
            this.labelRegion.Location = new System.Drawing.Point(4, 137);
            this.labelRegion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRegion.Name = "labelRegion";
            this.labelRegion.Size = new System.Drawing.Size(88, 17);
            this.labelRegion.TabIndex = 4;
            this.labelRegion.Text = "not available";
            // 
            // tbOutput
            // 
            this.tbOutput.Location = new System.Drawing.Point(4, 75);
            this.tbOutput.Margin = new System.Windows.Forms.Padding(4);
            this.tbOutput.Name = "tbOutput";
            this.tbOutput.Size = new System.Drawing.Size(145, 22);
            this.tbOutput.TabIndex = 2;
            this.tbOutput.DoubleClick += new System.EventHandler(this.tbOutput_DoubleClick);
            // 
            // labelEnsemble
            // 
            this.labelEnsemble.AutoSize = true;
            this.labelEnsemble.Location = new System.Drawing.Point(4, 111);
            this.labelEnsemble.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelEnsemble.Name = "labelEnsemble";
            this.labelEnsemble.Size = new System.Drawing.Size(85, 17);
            this.labelEnsemble.TabIndex = 3;
            this.labelEnsemble.Text = "not avaiable";
            this.labelEnsemble.Click += new System.EventHandler(this.labelEnsemble_Click);
            // 
            // tbGenerator
            // 
            this.tbGenerator.Location = new System.Drawing.Point(4, 47);
            this.tbGenerator.Margin = new System.Windows.Forms.Padding(4);
            this.tbGenerator.Name = "tbGenerator";
            this.tbGenerator.Size = new System.Drawing.Size(145, 22);
            this.tbGenerator.TabIndex = 1;
            this.tbGenerator.DoubleClick += new System.EventHandler(this.tbGenerator_DoubleClick);
            // 
            // tbAnalysis
            // 
            this.tbAnalysis.Location = new System.Drawing.Point(4, 17);
            this.tbAnalysis.Margin = new System.Windows.Forms.Padding(4);
            this.tbAnalysis.Name = "tbAnalysis";
            this.tbAnalysis.Size = new System.Drawing.Size(145, 22);
            this.tbAnalysis.TabIndex = 0;
            this.toolTip1.SetToolTip(this.tbAnalysis, "Directory of data from Site Analysis");
            this.tbAnalysis.TextChanged += new System.EventHandler(this.tbAnalysis_TextChanged);
            this.tbAnalysis.DoubleClick += new System.EventHandler(this.tbAnalysis_DoubleClick);
            // 
            // bSave
            // 
            this.bSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bSave.Location = new System.Drawing.Point(292, 17);
            this.bSave.Margin = new System.Windows.Forms.Padding(4);
            this.bSave.Name = "bSave";
            this.bSave.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bSave.Size = new System.Drawing.Size(64, 52);
            this.bSave.TabIndex = 0;
            this.bSave.Text = "Save";
            this.toolTip1.SetToolTip(this.bSave, "Save settings");
            this.bSave.UseVisualStyleBackColor = true;
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // bCancel
            // 
            this.bCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bCancel.Location = new System.Drawing.Point(292, 95);
            this.bCancel.Margin = new System.Windows.Forms.Padding(4);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(64, 52);
            this.bCancel.TabIndex = 2;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // FDirectory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(372, 210);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FDirectory";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Working Directories";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelRGN;
        private System.Windows.Forms.Label labelENS;
        private System.Windows.Forms.Label labelOutput;
        private System.Windows.Forms.Label labelGenerator;
        private System.Windows.Forms.Label labelAnalysis;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelRegion;
        private System.Windows.Forms.TextBox tbOutput;
        private System.Windows.Forms.Label labelEnsemble;
        private System.Windows.Forms.TextBox tbGenerator;
        private System.Windows.Forms.TextBox tbAnalysis;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox cbBaseline;

    }
}