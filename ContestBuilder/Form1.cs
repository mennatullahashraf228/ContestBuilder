using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ContestBuilder
{
    // الشاشة الأولى: اختيار المسائل
    public partial class Form1 : Form
    {
        // كل المسائل اللي في الـ CSV
        List<Problem> problems = new List<Problem>();

        // المسائل اللي المستخدم اختارها
        List<Problem> selected = new List<Problem>();

        public Form1()
        {
            InitializeComponent();
        }

        // أول ما الشاشة تفتح: نقرا الـ CSV ونعبي الـ topics ونعرض المسائل
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProblems();
            FillTopics();
            ShowProblems();
        }

        // نقرا problems.csv اللي جنب البرنامج
        private void LoadProblems()
        {
            problems.Clear();

            string path = Path.Combine(Application.StartupPath, "problems.csv");

            if (File.Exists(path) == false)
            {
                MessageBox.Show("problems.csv is not next to the program.");
                return;
            }

            string[] lines = File.ReadAllLines(path);

            // أول سطر هو العناوين، فبنبدأ من 1
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Trim() == "")
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length < 5)
                {
                    continue;
                }

                int id;
                if (int.TryParse(parts[0], out id) == false)
                {
                    continue;
                }

                Problem p = new Problem();
                p.Id = id;
                p.Name = parts[1];
                p.Topic = parts[2];
                p.Difficulty = parts[3];
                p.Url = parts[4];

                problems.Add(p);
            }
        }

        // نعبي الـ ComboBox بالـ topics من غير تكرار
        private void FillTopics()
        {
            cmbTopic.Items.Clear();
            cmbTopic.Items.Add("All topics");

            foreach (Problem p in problems)
            {
                if (cmbTopic.Items.Contains(p.Topic) == false)
                {
                    cmbTopic.Items.Add(p.Topic);
                }
            }

            cmbTopic.SelectedIndex = 0;
        }

        // نعرض المسائل اللي تناسب الـ topic والبحث
        private void ShowProblems()
        {
            if (cmbTopic.SelectedIndex == -1)
            {
                return;
            }

            lstProblems.Items.Clear();

            string topic = cmbTopic.SelectedItem.ToString();
            string search = txtSearch.Text.Trim().ToLower();

            foreach (Problem p in problems)
            {
                // فلتر الـ topic
                if (topic != "All topics" && p.Topic != topic)
                {
                    continue;
                }

                // فلتر البحث في اسم المسألة
                if (search != "" && p.Name.ToLower().Contains(search) == false)
                {
                    continue;
                }

                lstProblems.Items.Add(p);
            }
        }

        private void cmbTopic_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProblems();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowProblems();
        }

        // نضيف المسألة المختارة للّيستة بتاعة الاختيار
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (lstProblems.SelectedIndex == -1)
            {
                MessageBox.Show("Choose a problem from the list first.");
                return;
            }

            Problem p = (Problem)lstProblems.SelectedItem;

            if (selected.Contains(p) == false)
            {
                selected.Add(p);
            }

            RefreshSelected();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstSelected.SelectedIndex == -1)
            {
                MessageBox.Show("Choose a problem from the selected list first.");
                return;
            }

            selected.RemoveAt(lstSelected.SelectedIndex);
            RefreshSelected();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selected.Clear();
            RefreshSelected();
        }

        // نحدّث الليستة والعدد وزرار Next
        private void RefreshSelected()
        {
            lstSelected.Items.Clear();

            foreach (Problem p in selected)
            {
                lstSelected.Items.Add(p.Name);
            }

            lblSelected.Text = "Selected: " + selected.Count;
            btnNext.Enabled = selected.Count > 0;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (selected.Count == 0)
            {
                MessageBox.Show("Choose at least one problem first.");
                return;
            }

            // بنبعت الاختيار لشاشة الإعدادات
            Form2 f2 = new Form2(selected);

            if (f2.ShowDialog() == DialogResult.OK)
            {
                // لو ضغط OK بنفتح الكونتست
                Form3 f3 = new Form3(f2.ContestName, f2.Duration, selected);
                f3.ShowDialog();
            }
        }
    }
}
