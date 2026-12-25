namespace ContestBuilder
{
    partial class Form3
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
            this.components = new System.ComponentModel.Container();
            this.lblContestName = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lstProblems = new System.Windows.Forms.ListBox();
            this.btnSolved = new System.Windows.Forms.Button();
            this.btnWrong = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnFinish = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // lblContestName
            //
            this.lblContestName.AutoSize = true;
            this.lblContestName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblContestName.Location = new System.Drawing.Point(12, 12);
            this.lblContestName.Name = "lblContestName";
            this.lblContestName.Text = "Contest";
            //
            // lblTimer
            //
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTimer.Location = new System.Drawing.Point(600, 12);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(185, 25);
            this.lblTimer.Text = "00:00";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lstProblems
            //
            this.lstProblems.Font = new System.Drawing.Font("Consolas", 10F);
            this.lstProblems.FormattingEnabled = true;
            this.lstProblems.HorizontalScrollbar = true;
            this.lstProblems.IntegralHeight = false;
            this.lstProblems.Location = new System.Drawing.Point(12, 50);
            this.lstProblems.Name = "lstProblems";
            this.lstProblems.Size = new System.Drawing.Size(580, 330);
            this.lstProblems.TabIndex = 2;
            //
            // btnSolved
            //
            this.btnSolved.Location = new System.Drawing.Point(610, 50);
            this.btnSolved.Name = "btnSolved";
            this.btnSolved.Size = new System.Drawing.Size(175, 32);
            this.btnSolved.TabIndex = 3;
            this.btnSolved.Text = "Solved";
            this.btnSolved.UseVisualStyleBackColor = true;
            this.btnSolved.Click += new System.EventHandler(this.btnSolved_Click);
            //
            // btnWrong
            //
            this.btnWrong.Location = new System.Drawing.Point(610, 90);
            this.btnWrong.Name = "btnWrong";
            this.btnWrong.Size = new System.Drawing.Size(175, 32);
            this.btnWrong.TabIndex = 4;
            this.btnWrong.Text = "Wrong answer";
            this.btnWrong.UseVisualStyleBackColor = true;
            this.btnWrong.Click += new System.EventHandler(this.btnWrong_Click);
            //
            // btnOpen
            //
            this.btnOpen.Location = new System.Drawing.Point(610, 130);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(175, 32);
            this.btnOpen.TabIndex = 5;
            this.btnOpen.Text = "Open problem";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            //
            // lblScore
            //
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblScore.Location = new System.Drawing.Point(610, 180);
            this.lblScore.Name = "lblScore";
            this.lblScore.Text = "Total: 0";
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(610, 210);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Text = "Solved 0 of 0";
            //
            // btnFinish
            //
            this.btnFinish.Location = new System.Drawing.Point(610, 344);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(175, 36);
            this.btnFinish.TabIndex = 8;
            this.btnFinish.Text = "Finish";
            this.btnFinish.UseVisualStyleBackColor = true;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            //
            // timer1
            //
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // Form3
            //
            this.ClientSize = new System.Drawing.Size(800, 395);
            this.Controls.Add(this.btnFinish);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnWrong);
            this.Controls.Add(this.btnSolved);
            this.Controls.Add(this.lstProblems);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblContestName);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Contest Builder - Contest";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblContestName;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.ListBox lstProblems;
        private System.Windows.Forms.Button btnSolved;
        private System.Windows.Forms.Button btnWrong;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Timer timer1;
    }
}
