using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Internal;
 

namespace Academik
{
    public partial class Form0 : Form
    {
        public Form0()
        {
            InitializeComponent();
            timer1.Start();
            progressBar1.Value = 93;
        }

        private void Form0_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

          // progressBar1.Minimum=3;
            progressBar1.Increment(1);
           int p=122;
           if (progressBar1.Value==progressBar1.Maximum)
           {

               timer1.Stop();
               The_BOOT lo = new The_BOOT();
               lo.Show();
               this.Hide();

           }
           
               
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
