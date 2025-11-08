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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 log = new Form4();
            Application.Exit();  // Closes all forms and terminates the application
            log.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 log = new Form4();
            Application.Exit();  // Closes all forms and terminates the application
            log.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            checkin c1 = new checkin();
            c1.Show();
        }
    }
}
