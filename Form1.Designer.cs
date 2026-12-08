namespace School
{
    partial class Form1
    {
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label1;
        private void InitializeComponent()
        {
            listBox1 = new System.Windows.Forms.ListBox();
            checkBox1 = new System.Windows.Forms.CheckBox();
            label1 = new System.Windows.Forms.Label();
            SuspendLayout();
            listBox1.Location = new System.Drawing.Point(20, 20);
            listBox1.Size = new System.Drawing.Size(300, 164);
            checkBox1.AutoSize = true;
            checkBox1.Location = new System.Drawing.Point(20, 200);
            checkBox1.Text = "Лише присутні";
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(20, 235);
            label1.Text = "Кількість: 0";
            ClientSize = new System.Drawing.Size(340, 275);
            Controls.Add(listBox1);
            Controls.Add(checkBox1);
            Controls.Add(label1);
            Text = "Школа — облік відвідувань";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}