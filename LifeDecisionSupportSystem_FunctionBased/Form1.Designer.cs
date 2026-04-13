namespace LifeDecisionSupportSystem_FunctionBased
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.lblImportance = new System.Windows.Forms.Label();
            this.numImportance = new System.Windows.Forms.NumericUpDown();
            this.lblRisk = new System.Windows.Forms.Label();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblResults = new System.Windows.Forms.Label();
            this.txtResults = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numImportance)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Life Decision Support System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(24, 48);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(44, 13);
            this.lblBudget.TabIndex = 1;
            this.lblBudget.Text = "Budget:";
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(140, 45);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(200, 20);
            this.txtBudget.TabIndex = 2;
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(24, 78);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(90, 13);
            this.lblCost.TabIndex = 3;
            this.lblCost.Text = "Estimated Cost:";
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(140, 75);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(200, 20);
            this.txtCost.TabIndex = 4;
            // 
            // lblUrgency
            // 
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(24, 108);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(84, 13);
            this.lblUrgency.TabIndex = 5;
            this.lblUrgency.Text = "Urgency Level:";
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(140, 105);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(200, 21);
            this.cmbUrgency.TabIndex = 6;
            // 
            // lblImportance
            // 
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(24, 140);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(110, 13);
            this.lblImportance.TabIndex = 7;
            this.lblImportance.Text = "Importance (1–10):";
            // 
            // numImportance
            // 
            this.numImportance.Location = new System.Drawing.Point(140, 137);
            this.numImportance.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numImportance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numImportance.Name = "numImportance";
            this.numImportance.Size = new System.Drawing.Size(200, 20);
            this.numImportance.TabIndex = 8;
            this.numImportance.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(24, 172);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(60, 13);
            this.lblRisk.TabIndex = 9;
            this.lblRisk.Text = "Risk Level:";
            // 
            // cmbRisk
            // 
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(140, 169);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(200, 21);
            this.cmbRisk.TabIndex = 10;
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(140, 206);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(95, 28);
            this.btnAnalyze.TabIndex = 11;
            this.btnAnalyze.Text = "Analyze";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(245, 206);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(95, 28);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblResults
            // 
            this.lblResults.AutoSize = true;
            this.lblResults.Location = new System.Drawing.Point(24, 248);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(45, 13);
            this.lblResults.TabIndex = 13;
            this.lblResults.Text = "Results:";
            // 
            // txtResults
            // 
            this.txtResults.Location = new System.Drawing.Point(24, 268);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(536, 160);
            this.txtResults.TabIndex = 14;
            this.txtResults.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 451);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.cmbRisk);
            this.Controls.Add(this.lblRisk);
            this.Controls.Add(this.numImportance);
            this.Controls.Add(this.lblImportance);
            this.Controls.Add(this.cmbUrgency);
            this.Controls.Add(this.lblUrgency);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Life Decision Support System";
            ((System.ComponentModel.ISupportInitialize)(this.numImportance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.NumericUpDown numImportance;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.TextBox txtResults;
    }
}
