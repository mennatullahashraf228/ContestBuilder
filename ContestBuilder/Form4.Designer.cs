namespace ContestBuilder
{
    partial class Form4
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMeta = new System.Windows.Forms.Label();
            this.txtStatement = new System.Windows.Forms.TextBox();
            this.lblLink = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(111, 32);
            this.lblTitle.TabIndex = 9;
            this.lblTitle.Text = "Problem";
            // 
            // lblMeta
            // 
            this.lblMeta.AutoSize = true;
            this.lblMeta.Location = new System.Drawing.Point(12, 42);
            this.lblMeta.Name = "lblMeta";
            this.lblMeta.Size = new System.Drawing.Size(0, 20);
            this.lblMeta.TabIndex = 8;
            // 
            // txtStatement
            // 
            this.txtStatement.BackColor = System.Drawing.Color.White;
            this.txtStatement.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtStatement.Location = new System.Drawing.Point(12, 70);
            this.txtStatement.Multiline = true;
            this.txtStatement.Name = "txtStatement";
            this.txtStatement.ReadOnly = true;
            this.txtStatement.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtStatement.Size = new System.Drawing.Size(560, 300);
            this.txtStatement.TabIndex = 2;
            // 
            // lblLink
            // 
            this.lblLink.AutoSize = true;
            this.lblLink.Location = new System.Drawing.Point(12, 382);
            this.lblLink.Name = "lblLink";
            this.lblLink.Size = new System.Drawing.Size(42, 20);
            this.lblLink.TabIndex = 7;
            this.lblLink.Text = "Link:";
            // 
            // txtUrl
            // 
            this.txtUrl.Location = new System.Drawing.Point(55, 379);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.ReadOnly = true;
            this.txtUrl.Size = new System.Drawing.Size(517, 26);
            this.txtUrl.TabIndex = 4;
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(590, 70);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(110, 30);
            this.btnCopy.TabIndex = 5;
            this.btnCopy.Text = "Copy link";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(590, 372);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Form4
            // 
            this.ClientSize = new System.Drawing.Size(715, 415);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.lblLink);
            this.Controls.Add(this.txtStatement);
            this.Controls.Add(this.lblMeta);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Contest Builder - Problem";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.TextBox txtStatement;
        private System.Windows.Forms.Label lblLink;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnClose;
    }
}
