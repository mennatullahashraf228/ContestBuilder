namespace ContestBuilder
{
    partial class Form2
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

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblError = new System.Windows.Forms.Label();
            this.lblChosen = new System.Windows.Forms.Label();
            this.lstChosen = new System.Windows.Forms.ListBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            this.SuspendLayout();
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 15);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Contest name:";
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(12, 38);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 20);
            this.txtName.TabIndex = 1;
            //
            // lblDuration
            //
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(12, 78);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Text = "Duration (minutes):";
            //
            // numDuration
            //
            this.numDuration.Location = new System.Drawing.Point(150, 76);
            this.numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numDuration.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(80, 20);
            this.numDuration.TabIndex = 3;
            this.numDuration.Value = new decimal(new int[] { 90, 0, 0, 0 });
            //
            // lblError
            //
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(12, 108);
            this.lblError.Name = "lblError";
            this.lblError.Text = "";
            //
            // lblChosen
            //
            this.lblChosen.AutoSize = true;
            this.lblChosen.Location = new System.Drawing.Point(12, 140);
            this.lblChosen.Name = "lblChosen";
            this.lblChosen.Text = "Problems in this contest:";
            //
            // lstChosen
            //
            this.lstChosen.FormattingEnabled = true;
            this.lstChosen.IntegralHeight = false;
            this.lstChosen.Location = new System.Drawing.Point(12, 163);
            this.lstChosen.Name = "lstChosen";
            this.lstChosen.Size = new System.Drawing.Size(300, 150);
            this.lstChosen.TabIndex = 6;
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(150, 330);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 30);
            this.btnOK.TabIndex = 7;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnBack
            //
            this.btnBack.Location = new System.Drawing.Point(237, 330);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 30);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // Form2
            //
            this.ClientSize = new System.Drawing.Size(330, 375);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lstChosen);
            this.Controls.Add(this.lblChosen);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.numDuration);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Contest Builder - Contest settings";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblChosen;
        private System.Windows.Forms.ListBox lstChosen;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnBack;
    }
}
