using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ContestBuilder
{
    // الشاشة التالتة: الكونتست نفسه
    public partial class Form3 : Form
    {
        // كل مسألة في الكونتست بحرفها ونتيجتها
        List<ContestEntry> entries = new List<ContestEntry>();

        int secondsLeft = 0;

        // الـ constructor ده عشان الـ Designer يقدر يفتح الشاشة
        public Form3()
        {
            InitializeComponent();
        }

        public Form3(string contestName, int minutes, List<Problem> problems)
        {
            InitializeComponent();

            lblContestName.Text = contestName;
            secondsLeft = minutes * 60;

            // بنعمل ContestEntry لكل مسألة، والحروف A ثم B ثم C ...
            for (int i = 0; i < problems.Count; i++)
            {
                char letter = (char)('A' + i);
                entries.Add(new ContestEntry(problems[i], letter.ToString()));
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            ShowList();
            UpdateScore();
            timer1.Start();
        }

        // نعرض المسائل بالحرف والحالة
        private void ShowList()
        {
            int index = lstProblems.SelectedIndex;

            lstProblems.Items.Clear();

            foreach (ContestEntry entry in entries)
            {
                lstProblems.Items.Add(entry.Letter + "   " + entry.Problem.Name + "   -   " + entry.State);
            }

            // نرجّع الاختيار زي ما كان
            if (index >= 0 && index < lstProblems.Items.Count)
            {
                lstProblems.SelectedIndex = index;
            }
        }

        // نحسب المجموع وعدد اللي اتحل
        private void UpdateScore()
        {
            int total = 0;
            int solved = 0;

            foreach (ContestEntry entry in entries)
            {
                total = total + entry.Score;

                if (entry.Solved == true)
                {
                    solved = solved + 1;
                }
            }

            lblScore.Text = "Total: " + total;
            lblInfo.Text = "Solved " + solved + " of " + entries.Count;
        }

        private void btnSolved_Click(object sender, EventArgs e)
        {
            int i = lstProblems.SelectedIndex;

            if (i == -1)
            {
                MessageBox.Show("Choose a problem first.");
                return;
            }

            // لو اتحلت خلاص مفيش حاجة تحصل
            if (entries[i].Solved == true)
            {
                return;
            }

            entries[i].Solved = true;

            ShowList();
            UpdateScore();
        }

        private void btnWrong_Click(object sender, EventArgs e)
        {
            int i = lstProblems.SelectedIndex;

            if (i == -1)
            {
                MessageBox.Show("Choose a problem first.");
                return;
            }

            if (entries[i].Solved == true)
            {
                return;
            }

            entries[i].WrongCount = entries[i].WrongCount + 1;

            ShowList();
            UpdateScore();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            int i = lstProblems.SelectedIndex;

            if (i == -1)
            {
                MessageBox.Show("Choose a problem first.");
                return;
            }

            // نفتح نافذة المسألة
            Form4 f4 = new Form4(entries[i]);
            f4.ShowDialog(this);
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            int total = 0;
            int solved = 0;
            int wrong = 0;

            foreach (ContestEntry entry in entries)
            {
                total = total + entry.Score;
                wrong = wrong + entry.WrongCount;

                if (entry.Solved == true)
                {
                    solved = solved + 1;
                }
            }

            string text = "Total score: " + total + "\n";
            text = text + "Solved: " + solved + " of " + entries.Count + "\n";
            text = text + "Wrong attempts: " + wrong + "\n\n";
            text = text + "Close the contest?";

            // لو ضغط Cancel بنرجع للكونتست بنفس النتيجة
            if (MessageBox.Show(text, "Contest summary", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                timer1.Stop();
                Close();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            secondsLeft = secondsLeft - 1;

            if (secondsLeft < 0)
            {
                secondsLeft = 0;
            }

            int minutes = secondsLeft / 60;
            int seconds = secondsLeft % 60;

            lblTimer.Text = minutes.ToString("00") + ":" + seconds.ToString("00");

            // آخر دقيقة اللون يبقى أحمر
            if (secondsLeft <= 60)
            {
                lblTimer.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblTimer.ForeColor = System.Drawing.Color.Black;
            }

            if (secondsLeft == 0)
            {
                timer1.Stop();
                MessageBox.Show("Time is up!");
            }
        }
    }
}
