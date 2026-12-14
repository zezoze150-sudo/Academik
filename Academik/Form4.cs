using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Academik
{
    public partial class Form4 : Form
    {
        public SqlConnection con21;
        public SqlConnection con11 = new SqlConnection();
        public static string coo;
        public static string coo1;
        public string da_op;
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "zead")
            {

                textBox2.Visible = true;
                button3.Visible = true;
                button4.Visible = true;
                comboBox2.Visible = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            OpenFileDialog daoo = new OpenFileDialog();
            daoo.Filter = "data Files(*.mdf)|*.mdf;*.GIF|All files (*.*)|*.*";
            daoo.FilterIndex = 0;
            if (daoo.ShowDialog() == DialogResult.OK)
            {
                textBox2.Text = daoo.FileName;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            coo = textBox2.Text;
            ff();
            The_BOOT dd = new The_BOOT();
            this.Hide();
            // textBox2 tr = textBox2();

            //conn.con.DataSource = textBox2.Text.ToString();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
        public void ff()
        {
            // con11 = new SqlConnection(@"Data Source=axz\SQLEXPRESS;AttachDbFilename=|DataDirectory|\'" + con21 + "';Integrated Security=True;User Instance=True");
            coo1 = "" + coo + "";
        }
    }
}
