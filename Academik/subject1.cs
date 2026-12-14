using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Academik
{
    public partial class subject1 : UserControl
    {
        public string SecName;
        public string SecPrnt;
        public int Secparent_2;
        public int Secparent_3;
        public string secc;
        public string secc1;
        public string secc2;
        public int Secparent_4;
        public int S=0;
        public int Secparent_5;
        public int Secparent_5_1;
        public string NodeName;

        public int SecNo;
        public string SecType;
        public int dd,m,ddd,o,k,h,v;
        public subject1()
        {
            InitializeComponent();
        }

        private void control_subject_Load(object sender, EventArgs e)
        {
            groupBox1.Hide();
            groupBox3.Hide();
            connection conn = new connection();

            button4.Enabled = false;

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            secc = textBox6.Text;
            secc1 = textBox5.Text;
            secc2 = textBox3.Text;
            GetSections();
          
          
        }

        private void GetSections()
        {
           // دفعة sss = new دفعة();
          //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();
            string sqlSec = "SELECT subject.no_sub,subject.name_sub_ar,subject_sec.sec_class FROM subject_sec,subject WHERE subject_sec.sec_class='" + secc + "' and subject_sec.no_sub= subject.no_sub ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
          
          
            try
            {
                int SecNo;
                
                string SecType;
                while (drr.Read())
                {
                    SecNo = drr.GetInt32(0);

                    SecName = drr.GetString(1);
                    SecPrnt = drr.GetString(2).ToString();
                  
                   // SecType = drr.GetString(3);
                    TreeNode tnp = treeView2.Nodes.Add(SecName);
                  
                    tnp.Tag = SecNo;
                  
                    
                           
                 
                 
               
                    /*  if (SecType == 0)
                      {
                          tnp.ImageIndex = 0;
                      }
                      else 
                      {tnp.ImageIndex = 1; }*/
                  //  GetSections(tnp, SecNo);
                   
                   
                }
               // دفعة sss = new دفعة();
               // sss.comboBoxTree1;
                conn.con.Close();
               // conn.con.Open();
             //   conn.da = new SqlDataAdapter("SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + secc2 + " ", conn.con);
                  
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
              
              //  SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
               
              //  SqlDataReader drr1 = cmd1.ExecuteReader();


                   // conn.ds = new DataSet();
                   // conn.da.Fill(conn.ds);

                  //  comboBox3.DataSource = (conn.ds.Tables[0]);
                  //  comboBox3.DisplayMember = "Sec_Name";
                    //comboBox3.d
                    // Secparent_31 = drr1.GetInt32(0);
                 //   comboBox3.ValueMember = "Sec_No";

                
              
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
           conn.con.Close(); 

             
               

           
           


          
        }

        private void GetSections11()
        {
            // دفعة sss = new دفعة();
            //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();
            string sqlSec = "SELECT subject.no_sub,subject.name_sub_ar,subject_sec.sec_class FROM subject_sec,subject,student,degree,stud_sec WHERE student.name_stud='" + textBox7.Text + "' and subject_sec.sec_class='" + secc + "' and stud_sec.sec_class='" + secc + "' and degree.no_sub=subject_sec.no_sub and subject_sec.no_sub= subject.no_sub and degree.no_stud=stud_sec.no_stud  and degree.no_stud=" + Convert.ToInt32(textBox3.Text.ToString()) + " and stud_sec.no_stud=student.no_stud  ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            try
            {
                int SecNo;

                string SecType;
                while (drr.Read())
                {
                    SecNo = drr.GetInt32(0);

                    SecName = drr.GetString(1);
                    SecPrnt = drr.GetString(2).ToString();

                    // SecType = drr.GetString(3);
                    TreeNode tnp = treeView1.Nodes.Add(SecName);

                    tnp.Tag = SecNo;







                }
              
                conn.con.Close();




            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            conn.con.Close();









        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
            connection conn = new connection();
            string sql;
            conn.da = new SqlDataAdapter("select subject.no_sub,subject.name_sub,particularism.name_part,dept.name_dept from subject,particularism,dept where subject.name_sub like '%" + textBox3.Text + "%' and dept.no_dept = particularism.no_dept ", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            //dataGridView1.DataSource = conn.ds.Tables[0];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

            string sql;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

         /*   if (comboBox1.Text == "قسم العلوم الطبية")
            { o = 2; }
            else if (comboBox1.Text == "قسم العلوم التقنية")
            { o = 1; }*/

            sql = ("INSERT INTO subject ([name_sub_ar]) VALUES ('" + textBox3.Text + "')");
            SqlCommand Command = new SqlCommand(sql, conn.con);
            Command.ExecuteNonQuery();
            conn.con.Close();
            MessageBox.Show("gooooooooooooooood");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
                  }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           // textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
           // comboBox2.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            //comboBox1.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

            string sql;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

              
             sql = ("UPDATE  subject2 SET no_sub ='" + textBox3.Text + "',no_clas='" + k + "',no_dept='" + o + "',no_part='" + h + "')");
            SqlCommand Command = new SqlCommand(sql, conn.con);
            Command.ExecuteNonQuery();
            conn.con.Close();
            MessageBox.Show("gooooooooooooooood");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView2.Nodes.Count;i++)
            {if(treeView2.Nodes[i].Checked==true)
                treeView1.Nodes.Add(treeView2.Nodes[i].Text.ToString());
            }
            //
        }

        private void treeView2_AfterCheck(object sender, TreeViewEventArgs e)
        {
          // if (treeView2.CheckBoxes == checked(true))
             //  treeView1.Nodes.Add(treeView2.CanSelect.);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            connection conn = new connection();
            treeView1.Controls.Clear();
            // button4.Enabled = false;

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            secc = textBox6.Text;
            secc1 = textBox5.Text;
            secc2 = textBox3.Text;
            treeView1.Nodes.Clear();

            SqlCommand cmd = new SqlCommand("SELECT subject.no_sub,subject.name_sub_ar,subject_sec.sec_part,subject_sec.no_sub FROM subject_sec,subject,Sections WHERE subject_sec.sec_part='" + secc + "' and subject_sec.sec_nudg='" + secc2 + "' and subject_sec.sec_class='" + comboBox3.SelectedValue + "' and subject_sec.no_sub=subject.no_sub   ", conn.con);
            SqlDataReader dr = cmd.ExecuteReader();

            dr.Read();
            try
            {
                while (dr.Read())
                {







                    int SecNo = dr.GetInt32(0);
                    // SecName = dr.GetString(1);
                    SecName = dr.GetString(1);
                    if (SecName != textBox5.Text)
                    {

                        SecName = dr.GetString(1);
                        textBox5.Text = SecName;
                        SecPrnt = dr.GetString(2).ToString();
                        // string SecType = dr.GetString(3);
                        TreeNode tn = treeView1.Nodes.Add(SecName);
                        S = 0;
                        tn.Tag = SecPrnt;
                        tn.ImageIndex = 136;
                        //label1.Text = SecName;
                        tn.SelectedImageIndex = 136;
                    }
                    if (S == 0)
                    {
                        textBox5.Text = dr.GetString(1);
                        S = 1;
                    }
                }
            }
            catch (Exception ex) { }
            conn.con.Close(); 

          //  textBox7.Text = comboBox3.SelectedValue.ToString();
          
        }

        private void comboBox3_SelectedValueChanged(object sender, EventArgs e)
        {
          
        }

        private void comboBox3_DropDownClosed(object sender, EventArgs e)
        {
           
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                if (treeView1.Nodes[i].Checked == true)
                { treeView1.Nodes[i].Remove(); }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {


            connection conn = new connection();

            if (MessageBox.Show("هل تريد بالفعل القيام بهذه العملية?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql, k, d, f;
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();


                sql = ("INSERT INTO subject ([name_sub_ar]) VALUES ('" + textBox3.Text + "')");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();
                conn.con.Close();

                conn.da = new SqlDataAdapter("select max(no_sub) from subject ", conn.con);
                conn.ds = new DataSet();

                conn.da.Fill(conn.ds);



                conn.do1 = conn.ds.Tables[0].Rows[0];
                int z;


                z = Convert.ToInt32(conn.do1[0]);




                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                sql = ("INSERT INTO subject_sec([no_sub],[sec_class],[sec_nudg],[sec_part],[statuss]) VALUES (" + z + "," + textBox3.Text + "," + textBox5.Text + "," + textBox6.Text + "," + textBox3.Text + ")");

                SqlCommand Command1 = new SqlCommand(sql, conn.con);
                Command1.ExecuteNonQuery();
                conn.con.Close();
                MessageBox.Show("تمت العملية بنجاح");
            }
            else
            { MessageBox.Show("تم إلغاء هذه العملية"); }
  
        }

        private void button9_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

            string sql;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


            sql = ("UPDATE  subject2 SET no_sub ='" + textBox3.Text + "',no_clas='" + k + "',no_dept='" + o + "',no_part='" + h + "')");
            SqlCommand Command = new SqlCommand(sql, conn.con);
            Command.ExecuteNonQuery();
            conn.con.Close();
            MessageBox.Show("تمت عملية التعديل بنجاح");
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }


    }
}
