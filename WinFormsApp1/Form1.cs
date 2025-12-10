namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
           if (MessageBox.Show("Biztos", "kilep",MessageBoxButtons.YesNo) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UserControl1 uc1 = new UserControl1();
            uc1.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(uc1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserControl2 uc1 = new UserControl2();
            uc1.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(uc1);
        }
    }
}
