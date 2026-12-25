using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ContestBuilder
{
    // الشاشة التانية: اسم الكونتست ومدته
    public partial class Form2 : Form
    {
        List<Problem> chosen;

        // الحاجتين دول بنقراهم من Form1 بعد ما الشاشة تقفل بـ OK
        public string ContestName { get; set; }
        public int Duration { get; set; }

        // الـ constructor ده عشان الـ Designer يقدر يفتح الشاشة
        public Form2()
        {
            InitializeComponent();
            chosen = new List<Problem>();
        }

        public Form2(List<Problem> problems)
        {
            InitializeComponent();
            chosen = problems;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            foreach (Problem p in chosen)
            {
                lstChosen.Items.Add(p.Name);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // validation بسيط قبل ما نكمل
            if (txtName.Text.Trim() == "")
            {
                lblError.Text = "Please enter a contest name";
                return;
            }

            if (numDuration.Value < 5 || numDuration.Value > 300)
            {
                lblError.Text = "Duration must be between 5 and 300 minutes";
                return;
            }

            ContestName = txtName.Text.Trim();
            Duration = (int)numDuration.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Cancel معناها ارجع للاختيار زي ما هو
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
