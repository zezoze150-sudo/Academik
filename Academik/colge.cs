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
    public partial class colge : UserControl
    {
      
        public SqlCommand cmd;
        public SqlDataAdapter da;
        string img;
        public colge()
        {

            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           // connection conn = new connection();
            if (MessageBox.Show("هل تريد بالفعل اضافة منشأة جديدة?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                connection conn = new connection();
                string sql;
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                sql = (" INSERT INTO colge ([name_colge],[banner])VALUES('" + textBox2.Text + "' ,'" + img.ToString() + "')");

                SqlCommand cmd = new SqlCommand(sql, conn.con);
                cmd.ExecuteNonQuery();
                conn.con.Close();
                //MessageBox.Show("تم حفظ الصوره");
                /////////////////

               //

                
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                sql = ("INSERT INTO Sections([Sec_Name],[Sec_Parent],[Sec_Type]) VALUES ('" + textBox2.Text + "','" + (0).ToString() + "','" + "كلية" + "')");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();
                conn.con.Close();
                MessageBox.Show("تمت العملية بنجاح");
                frast1 frs = new frast1();
                frs.treeView1.Nodes.Clear();

                frs.str4();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*";
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                pictureBox2.Image = Image.FromFile(OFD.FileName);
                pictureBox2.Image = Image.FromFile(OFD.FileName);

                img = OFD.FileName.ToString();
            }

            ProgressBar pBar = new ProgressBar();
            pBar.Location = new System.Drawing.Point(20, 20);
            pBar.Name = "progressBar1";
            pBar.Width = 200;
            pBar.Height = 30;

            //pBar.Dock = DockStyle.Bottom;

            pBar.Minimum = 0;
            pBar.Maximum = 100;
            pBar.Value = 70;
        }

        private void colge_Load(object sender, EventArgs e)
        {
            connection conn = new connection();




            string sqlSec = "Select name_colge,banner from colge where no_colge=1";
             SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
               

                    SqlDataReader drr2 = cmd.ExecuteReader();
                    // ds = new DataSet();
                    // da.Fill(ds);


                    while(drr2.Read())
                    {


                        //textBox2.Text = drr2.GetString(0);
                       
                      // pictureBox2.Image = Image.FromFile(drr2.GetString(1));
                          }
                    conn.con.Close();
                
           

        }

        private void button5_Click(object sender, EventArgs e)
        {

             
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
         
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
       //  pictureBox2.Image= dataGridView1.CurrentRow.Cells[2];

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            //   string d;
           //  d = pictureBox2.Image;
            connection conn = new connection();
            if (MessageBox.Show("هل تريد بالفعل التعديل?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {


                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                string sql = ("UPDATE  colge SET name_colge ='" + textBox2.Text + "',banner= '" + img.ToString() + "'  where no_colge = " + Convert.ToInt32(textBox1.Text) + " ");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();
                conn.con.Close();
                MessageBox.Show("تمت العملية بنجاح");
            }
            else
            { MessageBox.Show("تم إلغاء العملية"); }
                 
        }
    }
}
