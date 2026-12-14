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
    public partial class subject_ : UserControl
    {
        connection conn = new connection();
        public string SecName;
        public string SecPrnt;
        public int Secparent_2;
        public int Secparent_3;
        public string secc;
        public string secc1;
        public string secc2;
        public int Secparent_4;
        public int S = 0;
        public int Secparent_5;
        public int Secparent_5_1;
        public string NodeName;
        public int subcont;
        public int SecNo;
        public int deg4;
        public int deg9;
        public string SecType;
        public int dd, m, ddd, o, k, h, v;
        public subject_()
        {
            InitializeComponent();
        }

        private void subject__Load(object sender, EventArgs e)
        {
            groupBox1.Hide();
           
          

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
 
                    TreeNode tnp = treeView2.Nodes.Add(SecName);

                    tnp.Tag = SecNo;

                }
                conn.con.Close();
               



            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            conn.con.Close();









        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView2.Nodes.Count; i++)
            {
                if (treeView2.Nodes[i].Checked == true)
                {
                    for (int iy = 0; iy < treeView1.Nodes.Count; iy++)
                    {
                       
                         treeView1.Nodes[iy].Remove(); 
                    }
                    treeView1.Nodes.Add(treeView2.Nodes[i].Text.ToString());
                    for (int p = treeView1.Nodes.Count-1; p == treeView1.Nodes.Count-1; p++)
                    {
                        treeView1.Nodes[p].Tag = treeView2.Nodes[i].Tag;
                    }
                    treeView2.Nodes[i].Checked = false;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView2.Nodes.Count; i++)
            {
                if (treeView2.Nodes[i].Checked == true)
                {
                    for (int iy = 0; iy < treeView3.Nodes.Count; iy++)
                    {
                       
                         treeView3.Nodes[iy].Remove(); 
                    }
                    if (treeView1.Nodes.Count == 0)
                    {
                        MessageBox.Show("يرجاء اضافه الماده المراد تبديلها اولاً");
                    }
                    else
                    {    
                    treeView3.Nodes.Add(treeView2.Nodes[i].Text.ToString());
                for (int p = treeView1.Nodes.Count - 1; p == treeView1.Nodes.Count - 1; p++)
                {
                     treeView3.Nodes[p].Tag = treeView2.Nodes[i].Tag;
                   
                }
                treeView2.Nodes[i].Checked = false;
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                if (treeView1.Nodes[i].Checked == true)
                { treeView1.Nodes[i].Remove(); }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView3.Nodes.Count; i++)
            {
                if (treeView3.Nodes[i].Checked == true)
                { treeView3.Nodes[i].Remove(); }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد بالفعل تبديل المادة?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec,subject_sec,degree where stud_sec.sec_class=" + secc + " and subject_sec.sec_class =" + secc + " and degree.no_sub=" + treeView1.Nodes[0].Tag + " and degree.no_sub=subject_sec.no_sub and degree.no_stud=stud_sec.no_stud";
                SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);

                SqlDataReader drr10 = cmd10.ExecuteReader();
                //////////////


                while (drr10.Read())
                {
                    deg4 = drr10.GetInt32(0);

                    zzzz(deg4);

                    // deg9 = drr10.GetString(1);
                }
                conn.con.Close();

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();


                string ss = ("delete from subject_sec WHERE sec_class='" + secc + "' and no_sub=" + treeView1.Nodes[0].Tag + "");

                SqlCommand cmd1 = new SqlCommand(ss, conn.con);
                cmd1.ExecuteNonQuery();
                MessageBox.Show("تم تبديل المواد بنجاح");
            }
            else
            { MessageBox.Show("تم الغاء هذه العملية"); }
          

        }
          public void zzzz(int zz)
          {
              connection conn = new connection();
              conn.con.Open();

              string sql4 = ("UPDATE degree SET no_sub=@no_sub where  no_sub=" + treeView1.Nodes[0].Tag + " and no_stud=" + zz + "");
              SqlCommand Command4 = new SqlCommand(sql4, conn.con);
              Command4.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = treeView3.Nodes[0].Tag;
              try
              {
                  Command4.ExecuteNonQuery();
                  Command4.Parameters.Clear();
              }

              catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.con.Close(); }


            
             



          }

          private void button9_Click(object sender, EventArgs e)
          {

          }

          private void button6_Click(object sender, EventArgs e)
          {

          }

          private void button10_Click(object sender, EventArgs e)
          {

          }

          private void button7_Click(object sender, EventArgs e)
          {

          }
    
    
    
    
  
    }
}
