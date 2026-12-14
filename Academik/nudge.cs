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


    public partial class nudge : UserControl
    {
        public int sat;
        private SqlDataAdapter da;
        public CurrencyManager currmanger;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public int ser_par;
        public byte ser_par1;
        public int ser_parent;
        public int cc;
        public int cc1;
        public int count_subject;
        public string date1;
        public string date2;
        public string da2;
        public int se = 0;
        public int SecNo1;
        public int Secparent_6;
        public int Secparent_6_1;
        public int Secparent_7;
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
        public int Secparent_10;
        public int Secparent_10_1;
        public int Secparent_10_2;
        public string NodeName;
        public string NodeName1;
        public string SecPrnt1;
        public int SecNo;
        public string SecType;
        public string SecType_nadg;
        public string SecType11;
        public string SecName2;
        public string SecName3;
        //public string ds;
        public int sd;
        public int upd;
        //TreeNode tnp = new TreeNode();


        public nudge()
        {
            InitializeComponent();
        }

        private void UserControl5_Load(object sender, EventArgs e)
        {
            connection conn = new connection();
            button2.Visible = false;
            textBox1.Hide();
            textBox4.Hide();
            textBox5.Hide();
            if (upd == 3)
          
            {
               
                da = new SqlDataAdapter("select part.[name_part] from part ", conn.con);
                ds = new DataSet();
                da.Fill(ds);

                comboBox2.DataSource = ds.Tables[0];

                comboBox2.DisplayMember = "name_part";

                comboBox2.Text = DateTime.Now.Date.Year.ToString() + "/" + (DateTime.Now.Date.Year + 1).ToString();
            }
           




            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


            SqlCommand cmd = new SqlCommand("SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Type='" + "تخصص" + "'", conn.con);
            SqlDataReader dr = cmd.ExecuteReader();

            dr.Read();

            if (dr.HasRows == false)
            {
                MessageBox.Show("لا يوجد تصنيف  يجب إضافة التصنيف الرئيسي ");

            }

            else
            {


                int SecNo = dr.GetInt32(0);
                string SecName = dr.GetString(1);
                SecPrnt = dr.GetInt32(2).ToString();
                string SecType = dr.GetString(3);

                GetSections();

            }
        }

        private void GetSections()
        {
          
            //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Type='" + "تخصص" + "'";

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
                    //treeView1.Nodes.Add(SecName);

                    //tn = treeView1.Nodes.Add(SecName);

                    TreeNode tn = treeView1.Nodes.Add(SecName);



                    tn.Tag = SecPrnt;

                    if (SecType == (Convert.ToInt32(0)).ToString())
                    {
                        tn.ImageIndex = 136;
                        tn.SelectedImageIndex = 136;

                    }

                    else { tn.ImageIndex = 1; }


                    /*  if (SecType == 0)
                      {
                          tnp.ImageIndex = 0;
                      }
                      else 
                      {tnp.ImageIndex = 1; }*/
                    GetSections1(tn, SecNo);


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
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + c + "";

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
                    //treeView1.Nodes.Add(SecName);

                    TreeNode tnp = tn.Nodes.Add(SecName);


                    tnp.Tag = SecPrnt;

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
                    //GetSections1(tnp, SecNo);


                }
                // دفعة sss = new دفعة();
                // sss.comboBoxTree1;

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.con.Close(); }

        }

        private void button3_Click(object sender, EventArgs e)
        {



        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            connection conn = new connection();
            string sql;
            if (MessageBox.Show("هل تريد تهيئة دفعة جديدة ", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {


                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                if (checkBox1.Checked == true)
                {
                    sat = 1;

                }
                else if (checkBox1.Checked == false)
                {
                    sat = 0;

                }

                sql = ("INSERT INTO Sections ([Sec_Name],[Sec_Parent],[Sec_Type],[stit]) VALUES ('" + (textBox2.Text.Trim() + " " + comboBox2.Text.Trim()) + "','" + textBox5.Text.Trim() + "','" + textBox1.Text.Trim() + "'," + sat + " ) ");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();

                //MessageBox.Show("ssss");
                conn.con.Close();

                string sqlSec = ("select sec_no from Sections where sec_name='" + (textBox2.Text +" "+ comboBox2.Text) + "'and sec_parent='" + textBox5.Text + "'");
                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {


                    ser_par = drr1.GetInt32(0);
                    // Form2 ss = new Form2();
                    // listView3.Controls.Clear();


                }

                conn.con.Close();

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                if (checkBox1.Checked == true)
                {
                    sat = 1;

                }
                else if (checkBox1.Checked == false)
                {
                    sat = 0;

                }

                sql = ("INSERT INTO nudge ([sce_no],[data_nudge],[stit]) VALUES (" + ser_par + ",'" + comboBox2.Text + "'," + sat + " ) ");
                SqlCommand Command2 = new SqlCommand(sql, conn.con);
                Command2.ExecuteNonQuery();

                MessageBox.Show("تمت العملية بنجاح");
                conn.con.Close();

            }
            else
            { MessageBox.Show("تمت إلغاء العملية"); }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

            //textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

            string sql, sql1;
            if (MessageBox.Show("هل تريد بالفعل تعديل بيانات الدفعة  ", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                checkBox1.Enabled = false;
                if (checkBox1.Checked == true)
                {
                    sat = 1;

                }
                else if (checkBox1.Checked == false)
                {
                    sat = 0;

                }
                sql = ("UPDATE Sections SET [Sec_name]='" + (textBox2.Text.Trim() + comboBox2.Text.Trim()) + "',[stit]=" + sat + " where Sec_No=" + Convert.ToInt32(textBox4.Text.Trim()) + "");
                SqlCommand command = new SqlCommand(sql, conn.con);
                command.ExecuteNonQuery();
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                sql1 = ("UPDATE nudge SET [data_nudge]='" + (textBox2.Text.Trim() + comboBox2.Text.Trim()) + "' where sce_No=" + Convert.ToInt32(textBox4.Text) + "");
                SqlCommand command1 = new SqlCommand(sql1, conn.con);
                command1.ExecuteNonQuery();
                conn.con.Close();
                MessageBox.Show("تمت العملية بنجاح");
            }
            else
            { MessageBox.Show("تمت إلغاء العملية"); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            /* connection conn = new connection();
             if (conn.con.State == ConnectionState.Open)
             {
                 conn.con.Close();
             }
             conn.con.Open();

             da = new SqlDataAdapter("select max(no_nudge) from nudge ", conn.con);
             ds = new DataSet();
             da.Fill(ds);
             do1 = ds.Tables[0].Rows[0];
             int z = Convert.ToInt32(do1[0]);
             no_nudge_textBox3.Text = Convert.ToString(z + 1);*/
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            if (treeView1.Visible == false)
                treeView1.Visible = true;
            else if (treeView1.Visible == true)
                treeView1.Visible = false;
        }

        private void تعديلبياناتالدفعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            nudge ss = new nudge();
            string sqlSec = "SELECT Sec_No,Sec_Name,stit FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;

            while (drr.Read())
            {
                SecNo = drr.GetInt32(0);
                if (drr.GetBoolean(2) == Convert.ToBoolean(1))
                {
                    ss.checkBox1.Checked = true;
                }
                else if (drr.GetBoolean(2) == Convert.ToBoolean(0))
                {
                    ss.checkBox1.Checked = false;
                }
                //ser_par = drr.GetByte(2);
            }

            conn.con.Close();
            ////


            string sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;

            while (drr1.Read())
            {
                SecNo1 = drr1.GetInt32(2);
                SecType = drr1.GetString(1);
            }

            conn.con.Close();
            ////


            sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type,stit FROM Sections WHERE Sec_No=" + SecNo1 + "";

            SqlCommand cmd2 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;

            while (drr2.Read())
            {
                //SecNo1 = drr1.GetInt32(0);
                SecType11 = drr2.GetString(1);
                // SecNo = drr2.GetInt32(0);
                Secparent_7 = drr2.GetInt32(0);
                if (drr2.GetBoolean(4) == Convert.ToBoolean(1))
                {
                    checkBox1.Checked = true;
                }
                else if (drr2.GetBoolean(4) == Convert.ToBoolean(0))
                {
                    checkBox1.Checked = false;
                }

            }
            conn.con.Close();

            sqlSec1 = "SELECT data_nudge FROM nudge WHERE sce_no=" + SecNo + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;
            textBox4.Text = SecNo.ToString();
            SecNo = 1;
            while (drr3.Read())
            {
                //SecNo1 = drr1.GetInt32(0);

                date2 = drr3.GetString(0);

            }
            




            checkBox1.Enabled = true;
            textBox5.Text = SecPrnt.ToString();
            textBox2.Text = NodeName;
            comboBox2.Text = date2;
            comboBox1.Text = SecType11 + " " + SecType + " " + "ال" + NodeName;
            //  ss.textBox1.Text = SecType;
            // ss.textBox4.Text = SecNo.ToString();
            // ss.f = 0;
           
            //ddd.Controls.Add(ss);
            //ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            // faTabStrip1.SelectedTab = ddd;
          //  ddd.Width = Convert.ToInt32("100".ToString());
           // ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 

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
                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Name='" + NodeName + "' ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();
                while (drr2.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);

                    sd = drr2.GetInt32(0);
                }
                conn.con.Close();

                // string No1 = "دفعة";
                
                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Name='" + NodeName + "' ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    SecType_nadg = drr.GetString(3);
                    //SecNo1 = drr.GetInt32(0);
                    if (SecType_nadg == "دفعة")
                        contextMenuStrip1.Show(treeView1, e.Location);


                }

                conn.con.Close();
                SecType_nadg = "";

            }


        }

        private void button5_Click(object sender, EventArgs e)
        {

        }



    }
}