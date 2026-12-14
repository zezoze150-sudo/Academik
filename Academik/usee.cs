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
    public partial class usee : UserControl
    {
        connection conn = new connection();
        public SqlDataAdapter da;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public int h;
        public int z;
        public usee()
        {
            InitializeComponent();
        }

        private void usee_Load(object sender, EventArgs e)
        {
            connection conn = new connection();
            conn.con.Open();
            da = new SqlDataAdapter("select * from users", conn.con);
           ds = new DataSet();
           da.Fill(conn.ds);
            dataGridView1.DataSource = (conn.ds.Tables[0]);
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[1].Width = 190;
            dataGridView1.Columns[2].Width = 100;

            conn.con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
          
            if (h == 1)
            {



                string sql;
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();


                /////////////////////////

                sql = ("INSERT INTO users VALUES(@no_user,@name_user,@password)");
                SqlCommand Command = new SqlCommand(sql, conn.con);

                Command.Parameters.AddWithValue("@no_user", SqlDbType.Int).Value = Convert.ToInt32(textBox1.Text.ToString());
                Command.Parameters.AddWithValue("@name_user", SqlDbType.NVarChar).Value = textBox2.Text.ToString();
                Command.Parameters.AddWithValue("@password", SqlDbType.NVarChar).Value = textBox3.Text.ToString();
               
                Command.ExecuteNonQuery();
                Command.Parameters.Clear();

               
                    conn.con.Close();
               
                MessageBox.Show("تمت اضافة البيانات بنجاح");

                da = new SqlDataAdapter("select * from users", conn.con);
                ds = new DataSet();
                da.Fill(conn.ds);
                dataGridView1.DataSource = (conn.ds.Tables[0]);

             

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
               

            }
            else if (h == 2)
            {

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                string sql = " UPDATE users SET [name_user]= '" + textBox2.Text + "',[password]= '" + textBox3.Text + "' where [no_user] = " + textBox1.Text + " ";
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();
                // conn.con.Close();
                MessageBox.Show("تم تعديل بيانات المستخدم بنجاح");

                da = new SqlDataAdapter("select * from users", conn.con);
                ds = new DataSet();
                da.Fill(conn.ds);
                dataGridView1.DataSource = (conn.ds.Tables[0]);
                
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
               
                conn.con.Close();
            }
              }

        private void button3_Click(object sender, EventArgs e)
        {
            h = 1;




            connection conn = new connection();
            try
            {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select max(no_user) from users ", conn.con);

            //sqlDataAdapter1.SelectCommand.CommandText = "select * from tb1" ;
            da.Fill(ds);



            do1 = ds.Tables[0].Rows[0];
            


        z = Convert.ToInt32(do1[0]);
            }
            catch (Exception ex) { z = 0; }
            if (z == 0)
            {
                textBox1.Text = (1).ToString();
            }
            else
            {
                textBox1.Text = Convert.ToString(z + 1);
            }
           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
           
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            connection conn = new connection();


            string sql;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

          
            sql = " DELETE from users  where [no_user] = " + textBox1.Text + " ";
            SqlCommand Command = new SqlCommand(sql, conn.con);
            Command.ExecuteNonQuery();
            conn.con.Close();
            MessageBox.Show("تــمـت عـمـلـية");

            da = new SqlDataAdapter("Select * from users ", conn.con);
            conn.ds = new DataSet();
            da.Fill(conn.ds);


            dataGridView1.DataSource = (conn.ds.Tables[0]);
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
         
          
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                contextMenuStrip1.Show(this, e.Location);
            }

        }

        private void تعديلبياناتالمستخدمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            h = 2;
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();

        }

        private void اضافةصلاحيةمستخدمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Control_users zz = new Control_users();
            zz.textBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            zz.textBox2.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            zz.ShowDialog();

        }

        }
    }

