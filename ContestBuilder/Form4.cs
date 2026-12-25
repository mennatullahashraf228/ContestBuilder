using System;
using System.IO;
using System.Windows.Forms;

namespace ContestBuilder
{
    // نافذة المسألة: النص والرابط
    public partial class Form4 : Form
    {
        ContestEntry entry;

        // الـ constructor ده عشان الـ Designer يقدر يفتح الشاشة
        public Form4()
        {
            InitializeComponent();
        }

        public Form4(ContestEntry e)
        {
            InitializeComponent();
            entry = e;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            lblTitle.Text = entry.Letter + ". " + entry.Problem.Name;
            lblMeta.Text = "Topic: " + entry.Problem.Topic + "     Difficulty: " + entry.Problem.Difficulty + "     Id: " + entry.Problem.Id;
            txtUrl.Text = entry.Problem.Url;

            // نص المسألة في فولدر statements جنب البرنامج، باسم <Id>.txt
            string path = Path.Combine(Application.StartupPath, "statements", entry.Problem.Id + ".txt");

            if (File.Exists(path) == true)
            {
                txtStatement.Text = File.ReadAllText(path);
            }
            else
            {
                txtStatement.Text = "No statement file for this problem.";
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtUrl.Text);
            MessageBox.Show("Link copied.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
