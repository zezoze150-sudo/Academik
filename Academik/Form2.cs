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
    public partial class Form2 : UserControl
    {
        public Form2()
        {
            InitializeComponent();
        }
        

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            comboBox1.Visible = false;
            label3.Visible = false;
            groupBox9.Visible = true;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                comboBox1.Visible = true;
                label3.Visible = true;
                comboBox1.Text = null;
            }
            else
            {
                comboBox1.Visible = false;
                label3.Visible = false;
            }
            if (comboBox1.Text == null & checkBox3.Checked == true)
            {
                label3.Visible = true;
            }
        }

        private void button36_Click(object sender, EventArgs e)
        {
            groupBox9.Visible = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
          


        }

        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (comboBox1.Text == "" & checkBox3.Checked == true)
            {
                label3.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
          TextBox zz=new TextBox();
          Label aa = new Label();
          Button v = new Button();
        //  groupBox1.Controls.Add(zz);
        //  groupBox1.Controls.Add(aa);
          aa.Text = "hashim";

        }

     

        private void button2_Click_1(object sender, EventArgs e)
        {
            Label aa = new Label();
          //  groupBox1.Controls.
        }

        private void comboBox1_MouseClick(object sender, MouseEventArgs e)
        {
            label3.Visible = false;
        }
    }
}
