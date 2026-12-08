using System;
using System.Windows.Forms;

namespace School
{
    public partial class Form1 : Form
    {
        private (string Name, bool Present)[] visits =
        {
            ("Олена", true),
            ("Ігор", false),
            ("Марія", true)
        };

        public Form1()
        {
            InitializeComponent();
            UpdateList();
        }

        private void UpdateList()
        {
            listBox1.Items.Clear();
            foreach (var visit in visits)
            {
                if (!checkBox1.Checked || visit.Present)
                    listBox1.Items.Add(visit.Name);
            }
            label1.Text = "Кількість: " + listBox1.Items.Count;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            UpdateList();
        }
    }
}
