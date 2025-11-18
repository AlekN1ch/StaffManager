using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StaffManager
{
    public partial class Form1 : Form
    {
        Autorization autorization = new Autorization();
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            autorization.curentCheckIndex = 1;
            autorization.ShowDialog();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            autorization.curentCheckIndex = 2;
            autorization.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            autorization.curentCheckIndex = 3;
            autorization.ShowDialog();
        }
    }
}
