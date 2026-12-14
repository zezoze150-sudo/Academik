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
    public partial class subject3 : UserControl
    {
        connection conn = new connection();

        public SqlCommand cmd;
        public SqlDataAdapter da;
        public CurrencyManager currManager;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public SqlCommand Command = new SqlCommand();
        public string IDENTF;
        public int h;
        public int a;
        public int SecNo1;
        public int S;
        public int z;
        public int Secparent_6;
        public string SecName;
        public string SecPrnt;
        public int Secparent_2;
        public string Secparent_2_1;
        public int Secparent_3;
        public int Secparent_31;
        public int Secparent_3_1;
        public int Secparent_4;
        public int Secparent_4_1;
        public int Secparent_5;
        public int Secparent_5_1;
        public string NodeName;
        public string NodeName1;
        public string SecPrnt1;
        public int SecNo;
        public string SecType;
        public subject3()
        {
            InitializeComponent();
        }

        private void UserControl5_Load(object sender, EventArgs e)
        {
            groupBox2.Enabled = false;
            nodename_textBox.Hide();
            secnadg_textBox.Hide();
            secparent_textBox.Hide();

            secpart_textBox.Hide();
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + secparent_textBox.Text + " and Sec_Name='" + nodename_textBox.Text + "'  ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(2);
                Secparent_3 = drr.GetInt32(0);
            }
            conn.con.Close();
            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
               // NodeName = drr1.GetString(1);
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }
            conn.con.Close();
            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                NodeName = drr2.GetString(1);
                Secparent_4_1 = drr2.GetInt32(2);
                Secparent_5 = drr2.GetInt32(0);

            }
            conn.con.Close();
            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Convert.ToInt32(secpart_textBox.Text.ToString()) + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();


            while (drr3.Read())
            {
                NodeName = drr3.GetString(3);
                Secparent_4_1 = drr3.GetInt32(2);
                Secparent_5 = drr3.GetInt32(0);

            }

            // comboBox3.Text = NodeName;
            //////
            //stud4.textBox4.Text = Secparent_2.ToString();
           // control_subject1 dd = new control_subject1();
            //  UserControl4_student ss = new UserControl4_student();
           // Button f = new Button();
           // TabPage newPage = new TabPage(button9.Text);
           // newPage.Width = Convert.ToInt32("200".ToString());
            //newPage.Height = Convert.ToInt32("696".ToString());
            // button29.Visible = true;
            // faTabStripItem1.Controls.Clear();
            //JacksonSoft.CustomTabControl    tabControl2.TabPages.EnableCloseButtons = true;
            // newPage.ImageIndex=Convert.ToInt32(button9.Image);
            // tabControl2.TabPages.Add(newPage);
            // faTabStripItem1.Controls.Add(dd);
            // newPage.Size = ss.Size;
            //dd.textBox3.Text = Secparent_2.ToString();
           // dd.textBox5.Text = Secparent_3.ToString();
           // dd.textBox6.Text = Secparent_4.ToString();
            // newPage.Controls.Add(dd);
            // stud4.textBox4.Text = Secparent_2.ToString();


            //newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            // faTabStrip1.SelectedTab = newPage;
           // tabControl3.SelectedTab = tabPage11;

           // TreeNode zz = treeView1.Nodes.Add(NodeName);
           // zz.Tag = Secparent_4.ToString();
           // treeView1.Controls.Clear();
            GetSections();

            //  tnp.Tag = SecNo1.ToString();
            conn.con.Close();
            
        }
        private void GetSections()
        {
          
            //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();
           
            try
            {
               // S = Convert.ToInt32(c.ToString());
            }
            catch (Exception ex) {  S =0; }
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE (Sec_Type='" + NodeName + "') ";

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
                    SecPrnt = drr.GetInt32(2).ToString();
                    SecType = drr.GetString(3);
                    TreeNode tnp = treeView1.Nodes.Add(SecName);

                    tnp.Tag = SecPrnt;

                    if (SecType == (Convert.ToInt32(0)).ToString())
                    {
                        tnp.ImageIndex = 136;
                       // tn.SelectedImageIndex = 136;

                    }

                    else { tnp.ImageIndex = 1; }


                    /*  if (SecType == 0)
                      {
                          tnp.ImageIndex = 0;
                      }
                      else 
                      {tnp.ImageIndex = 1; }*/
                    GetSections2(tnp,SecNo);
                  


                }
                // دفعة sss = new دفعة();
                // sss.comboBoxTree1;
                 }
           
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            
           
            finally { conn.con.Close(); }
           

        }
        private void GetSections2(TreeNode tn, int c)
        {
           
            //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();

            try
            {
                S = Convert.ToInt32(c.ToString());
            }
            catch (Exception ex) { S = 0; }
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE (Sec_Parent=" + c + ") ";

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
                    SecPrnt = drr.GetInt32(2).ToString();
                    SecType = drr.GetString(3);
                    TreeNode tnp = tn.Nodes.Add(SecName);

                    tnp.Tag = SecPrnt;

                    if (SecType == (Convert.ToInt32(0)).ToString())
                    {
                        tnp.ImageIndex = 136;
                        // tn.SelectedImageIndex = 136;

                    }

                    else { tnp.ImageIndex = 1; }


                    /*  if (SecType == 0)
                      {
                          tnp.ImageIndex = 0;
                      }
                      else 
                      {tnp.ImageIndex = 1; }*/
                    GetSections2(tnp, SecNo);
                    if (SecType == "فصل")
                    {

                        GetSections1(tnp, SecNo);
                    }


                }
                // دفعة sss = new دفعة();
                // sss.comboBoxTree1;
            }

            catch (Exception ex) { MessageBox.Show(ex.Message); }


            finally { conn.con.Close(); }


        }
        private void GetSections1(TreeNode tn, int c)
        {
          
            //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();

            SqlCommand cmd = new SqlCommand("SELECT subject.no_sub,subject.name_sub_ar,subject_sec.sec_class,subject_sec.no_sub FROM subject_sec,subject WHERE (subject_sec.sec_part='" + c.ToString() + "' or subject_sec.sec_class='" + c.ToString() + "') and subject_sec.no_sub= subject.no_sub   ", conn.con);


            // string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + c;

            //  SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            try
            {
                TreeNode tnp = new TreeNode();


                string SecType;
                while (drr.Read())
                {
                    SecNo1 = drr.GetInt32(0);

                    SecName = drr.GetString(1);
                    SecPrnt = drr.GetString(2);
                    SecType = drr.GetInt32(3).ToString();
                    tnp = tn.Nodes.Add(SecName);

                    tnp.Tag = SecNo1.ToString();

                    if (SecType == (Convert.ToInt32(0)).ToString())
                    {
                        tnp.ImageIndex = 136;
                        tn.SelectedImageIndex = 136;

                    }

                    else { tnp.ImageIndex = 1; }


                    /*  if (SecType == 0)
                      {
                          tnp.ImageIndex = 0;
                      }
                      else 
                      {tnp.ImageIndex = 1; }*/



                }
                // GetSections1(tnp, SecNo1);
                // دفعة sss = new دفعة();
                // sss.comboBoxTree1;

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            // finally { conn.con.Close(); }
            conn.con.Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton1.Checked == true)
            {
                groupBox2.Enabled = true;
                groupBox3.Enabled = false;

            }
            
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
             if (radioButton2.Checked == true)
            {
                groupBox2.Enabled = false;
                groupBox3.Enabled = true;
                treeView1.Visible = false;

            }  
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد بالفعل اضافة البيانات?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                // هذا الكود لاضافةالطالب الى جدول الطلاب 
                sql = ("INSERT INTO subject VALUES(@no_sub,@name_sub_ar,@name_sub_en,@no_clock_applied,@no_clock_notional,@user1,@user2)");
                SqlCommand Command = new SqlCommand(sql, conn.con);
               
               Command.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value =Convert.ToInt32(textBox8.Text.ToString());
                Command.Parameters.AddWithValue("@name_sub_ar", SqlDbType.NVarChar).Value = textBox2.Text.ToString();
                Command.Parameters.AddWithValue("@name_sub_en", SqlDbType.NVarChar).Value = textBox3.Text.ToString();
                Command.Parameters.AddWithValue("@no_clock_applied", SqlDbType.NVarChar).Value = textBox4.Text;
                Command.Parameters.AddWithValue("@no_clock_notional", SqlDbType.NVarChar).Value = textBox5.Text;
                Command.Parameters.AddWithValue("@user1", SqlDbType.NVarChar).Value = textBox6.Text;
                Command.Parameters.AddWithValue("@user2", SqlDbType.NVarChar).Value = textBox7.Text;
                Command.ExecuteNonQuery();
                Command.Parameters.Clear();

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                if (checkBox1.Checked == true)
                {
                    a = 1;
                }
                else  if (checkBox1.Checked == false)
                {
                 a = 0;
                }
                sql = ("INSERT INTO subject_sec VALUES(@no_sub,@sec_class,@sec_nudg,@sec_part,@statuss,@forme)");
                    SqlCommand Command1 = new SqlCommand(sql, conn.con);
                    Command1.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = Convert.ToInt32(textBox8.Text.ToString());
                    Command1.Parameters.AddWithValue("@sec_class", SqlDbType.NVarChar).Value = secparent_textBox.Text.ToString();
                    Command1.Parameters.AddWithValue("@sec_nudg", SqlDbType.NVarChar).Value = secnadg_textBox.Text;
                    Command1.Parameters.AddWithValue("@sec_part", SqlDbType.NVarChar).Value = secpart_textBox.Text;
                    Command1.Parameters.AddWithValue("@statuss", SqlDbType.Bit).Value = a;
                    Command1.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;

                    Command1.ExecuteNonQuery();
                    Command1.Parameters.Clear();
                
                MessageBox.Show("تمت اضافة البيانات بنجاح");



               
                textBox8.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";

            }
            else if (h == 2)
            {

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                string sql = " UPDATE subject SET [name_sub_ar]= '" + textBox2.Text + "',[name_sub_en]= '" + textBox3.Text + "',[no_clock_applied]= '" + textBox4.Text + "',[no_clock_notional]= '" + textBox5.Text + "',[user1]= '" + textBox6.Text + "',[user2]= '" + textBox7.Text + "' where [no_sub] = " + textBox8.Text + " ";
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();
                // conn.con.Close();
                MessageBox.Show("تمت اضافة البيانات بنجاح");

                da = new SqlDataAdapter("Select * from subject ", conn.con);
                conn.ds = new DataSet();
                da.Fill(conn.ds);

                // dataGridView1.DataSource = (conn.ds.Tables[0]);

                textBox8.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";

              conn.con.Close();
            }
            }

            else
            { MessageBox.Show("تم الغاء العملية"); }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            h = 1;




            connection conn = new connection();
            try
            {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select max(no_sub) from subject ", conn.con);

            //sqlDataAdapter1.SelectCommand.CommandText = "select * from tb1" ;
            da.Fill(ds);



            do1 = ds.Tables[0].Rows[0];
            


            z = Convert.ToInt32(do1[0]);
            }
            catch (Exception ex) { z = 0; }
            if (z == 0)
            {
                textBox8.Text = (1).ToString();
            }
            else
            {
                textBox8.Text = Convert.ToString(z + 1);
            }
           
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            if (treeView1.Visible == false)
            {
                treeView1.Visible = true;
                treeView1.Height = 130;
            }
            else if (treeView1.Visible == true)
                treeView1.Visible = false; 

        }

        private void اضافةالمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

            SqlCommand cmd = new SqlCommand("SELECT subject.name_sub_ar,subject.name_sub_en,subject.no_clock_applied,subject.no_clock_notional,subject.user1,subject.user2 FROM subject WHERE subject.name_sub_ar='" + NodeName + "'", conn.con);


            // string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + c;

            //  SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();




            try
            {
                string SecType;
                while (drr.Read())
                {
                    if (drr.GetString(0) == "")
                    { }
                    else
                    {
                        string SecNo11 = drr.GetString(0);
                        textBox2.Text = SecNo11;
                    }
                    if (drr.GetString(1) == "")
                    {

                    }
                    else
                    {
                        string SecNo12 = drr.GetString(1);
                        textBox3.Text = SecNo12;

                    }
                    if (drr.GetString(2) == "NULL")
                    {

                    }
                    else
                    {
                        string SecNo13 = drr.GetString(2);
                        textBox4.Text = SecNo13;
                    }
                    if (drr.GetString(3) == "")
                    {

                    }
                    else
                    {
                        string SecNo14 = drr.GetString(3);
                        textBox5.Text = SecNo14;
                    }
                    if (drr.GetString(4) == "")
                    { }
                    else { string SecNo15 = drr.GetString(4); }
                    if (drr.GetString(5) == "")
                    { }
                    else { string SecNo16 = drr.GetString(5); }










                }
            }
            catch (Exception ex) 
            { //MessageBox.Show(ex.Message); 
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

            connection conn = new connection();
            string sqlSec;

            treeView1.SelectedNode = e.Node;
            NodeName = e.Node.Text;
            SecPrnt = e.Node.Tag.ToString();
            if (e.Button == MouseButtons.Right)
            {
               

                sqlSec = "SELECT * FROM subject WHERE name_sub_ar='" + NodeName + "' ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    
                        contextMenuStrip1.Show(treeView1, e.Location);

                }

                conn.con.Close();

            }
            // treeView1.Controls.Clear;

           
          
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
