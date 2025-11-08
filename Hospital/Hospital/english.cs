using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital
{
    public partial class english : Form
    {
        public english()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            surgery s1 = new surgery();
            s1.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            pharmacy pharmacy = new pharmacy();
            pharmacy.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            neurology neurology = new neurology();
            neurology.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Language l1 = new Language();
            l1.Show();
        }
    }
}
