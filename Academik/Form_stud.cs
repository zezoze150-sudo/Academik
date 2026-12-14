using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Academik
{
    public partial class Form_stud : Form
    {
        public int hh;
        public int hh1;
        public int hh2;
        public string hh3;

        public Form_stud()
        {
            InitializeComponent();
        }

        private void Form_stud_Load(object sender, EventArgs e)
        {
            subject1 sub = new subject1();
            Form_stud stu = new Form_stud();
            sub.textBox6.Text = hh.ToString();
            sub.textBox7.Text = hh3;
            sub.textBox3.Text = hh1.ToString();

            groupBox1.Controls.Add(sub);
        }
    }
}
