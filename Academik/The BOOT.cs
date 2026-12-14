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
    public partial class The_BOOT : Form
    {
       
        public string us;
        public string us1;
        public The_BOOT()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + textBox2.Text + "' and  users.password='" + textBox1.Text + "'", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {

                frast1 frs = new frast1();
                frs.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("الرجاء التأكد من كلمة المرور");

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void The_BOOT_Load(object sender, EventArgs e)
        {
            textBox2.Focus();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            connection conn = new connection();
            if (e.KeyChar == (Char)Keys.Enter)
            {


                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + textBox2.Text + "' and  users.password='" + textBox1.Text + "'", conn.con);
                SqlDataReader dr11 = cmd11.ExecuteReader();





                if (dr11.Read())
                {

                    frast1 frs = new frast1();
                    frs.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("الرجاء التأكد من كلمة المرور");

                }


            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            connection conn = new connection();
            if (e.KeyChar == (Char)Keys.Enter)
            {


                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + textBox2.Text + "' and  users.password='" + textBox1.Text + "'", conn.con);
                SqlDataReader dr11 = cmd11.ExecuteReader();





                if (dr11.Read())
                {

                    frast1 frs = new frast1();
                    frs.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("الرجاء التأكد من كلمة المرور");

                }

            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Form4 zz = new Form4();
            zz.ShowDialog();
        }
    }
}
