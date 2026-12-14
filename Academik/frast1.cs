using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.VisualStyles;
using Microsoft.VisualBasic;
using System.Data;

using System.Net.Sockets;
using System.IO;
using System.Runtime.InteropServices;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;


namespace Academik
{

    public partial class frast1 : Form
    {
        public frast1()
        {
            InitializeComponent();
        }
        // hoom
        //  public void str11();
        public int Secparent_334;
        public int us;
        public int sb = 0;
        public string sb1;
        public string us1;
        public int sbb = 0;
        public string ssh;
        public int report_stud = 0;
        public int deg_class = 0;
        public int add_stud = 0;
        public string add_stud11;
        public string add_stud12;
        public string add_stud13;
        public int add_stud_mq = 0;
        public int subj_stud_mq = 0;
        public int trust_deg_class = 0;
        public int go_to_next_class=0;
        public int change_sub = 0;
        public int deg1;
        public int deg31;
        public int deg2;
        public int deg3;
        public int deg4;
        public int deg32;
        public int deg34;
        public int z;
        public int zz;
        public int sd44;
        public string sd45;

        public int z111;





        public string sd488;
        public int sd46;
        public int deg5;
        public int deg11;
        public int deg6;
        public int deg7;
        public int deg8;
        public int deg12;

        public float deg33;

        public int deg13;
        public int deg19;
        public int deg14;
        public int deg16;
        public int deg17;
        public int deg18;
        public string deg9;
        public string deg15;
        public string deg20;
        public int deg21;
        public int deg23;
        public int deg24;
        public string deg35;
        public string deg22;
        public int deg25;
        public int deg26;

        public int contx1;
        public int contx2;
        public int contx3;
        public int contx4;
        public int contx5;

        public int contx6;
        public int contx7;


        public byte ser_par;
        public int ser_parent;
        public int ser;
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
        public int subcont;
        public int subcont1;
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
        public string SecType11;
        public string SecName2;
        public string SecName3;
        public string ds;
        public int sd;

        private void button9_Click(object sender, EventArgs e)
        {
            // لاضافة طالب الى الفصل المحدد?///////
            if (add_stud_mq == 1)
            {
                connection conn = new connection();



                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    ///no_clas
                    Secparent_2 = drr.GetInt32(0);
                }
                ///
                conn.con.Close();

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    //no_nudge
                    Secparent_3 = drr1.GetInt32(0);
                    //parnt_nudge
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    //no_part
                    Secparent_4 = drr2.GetInt32(0);
                    //parnt_part
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    //no_dept
                    Secparent_6 = drr4.GetInt32(0);
                    //parnt_dept
                    Secparent_6_1 = drr4.GetInt32(2);

                }
                conn.con.Close();


                /////////////////////

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr5 = cmd5.ExecuteReader();


                while (drr5.Read())
                {

                    //collage
                    Secparent_7 = drr5.GetInt32(0);

                }
                //////

                UserControl4_m_student stud4 = new UserControl4_m_student();

                faTabStripItem1.Controls.Clear();


                Button f = new Button();
                TabPage newPage = new TabPage(button9.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());

                faTabStripItem1.Controls.Add(stud4);
                faTabStrip1.SelectedItem = faTabStripItem1;
                faTabStripItem1.Title = اضافةToolStripMenuItem1.Text;


                stud4.textBox3.Text = Secparent_2.ToString();
                //text3 for class
                stud4.textBox2.Text = Secparent_3.ToString();
                //text2 for nudge
                stud4.textBox1.Text = Secparent_4.ToString();
                //text1 for part
                stud4.textBox4.Text = Secparent_6.ToString();
                //text4 for dept      

                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

                conn.con.Close();

            }
            else
            { MessageBox.Show("يرجى اختيار الفصل الدراسي من الدليل الاكاديمي الذي ترغب بإضافة الطالب فيه"); }

        }

        private void customTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (subj_stud_mq == 1)
            {
                connection conn = new connection();
                UserControl4_student stud4 = new UserControl4_student();

                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                    Secparent_4 = drr1.GetInt32(2);
                    Secparent_31 = drr1.GetInt32(0);

                }

                comboBox3.Text = NodeName;
                //////
                //stud4.textBox4.Text = Secparent_2.ToString();
                subject1 dd = new subject1();
                //  UserControl4_student ss = new UserControl4_student();
                Button f = new Button();
                TabPage newPage = new TabPage(button9.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());

                faTabStripItem1.Controls.Clear();

                dd.textBox6.Text = Secparent_3.ToString();
                faTabStripItem1.Title = ادارةموادالفصلللمقاصصToolStripMenuItem.Text;

                faTabStripItem1.Controls.Add(dd);
                faTabStrip1.SelectedItem = faTabStripItem1;



                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            }
            else
            { MessageBox.Show("يرجى اختيار الفصل الدراسي الذي ترغب بإدارة المواد له"); }

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (add_stud == 1)
            {
                // لاضافة طالب الى الفصل المحدد?///////
                connection conn = new connection();



                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    ///no_clas
                    Secparent_2 = drr.GetInt32(0);
                }
                ///
                conn.con.Close();

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    //no_nudge
                    Secparent_3 = drr1.GetInt32(0);
                    //parnt_nudge
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    //no_part
                    Secparent_4 = drr2.GetInt32(0);
                    //parnt_part
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    //no_dept
                    Secparent_6 = drr4.GetInt32(0);
                    //parnt_dept
                    Secparent_6_1 = drr4.GetInt32(2);

                }
                conn.con.Close();


                /////////////////////

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr5 = cmd5.ExecuteReader();


                while (drr5.Read())
                {

                    //collage
                    Secparent_7 = drr5.GetInt32(0);

                }
                //////

                UserControl4_student stud4 = new UserControl4_student();
                faTabStripItem2.Controls.Clear();



                Button f = new Button();
                TabPage newPage = new TabPage(button9.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());

                faTabStripItem2.Controls.Add(stud4);
                faTabStrip1.SelectedItem = faTabStripItem2;


                stud4.textBox3.Text = Secparent_2.ToString();
                //text3 for class
                stud4.textBox2.Text = Secparent_3.ToString();
                //text2 for nudge
                stud4.textBox1.Text = Secparent_4.ToString();
                //text1 for part
                stud4.textBox4.Text = Secparent_6.ToString();
                //text4 for dept      

                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

                conn.con.Close();


            }
            else { MessageBox.Show("يرجى تحديد الفصل الدراسي الاول  من الدليل الاكاديمي لاضافة الطالب"); }

        }





        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

            //customTabControl1.Width = Convert.ToInt32("1100".ToString());
            //customTabControl1.Height = Convert.ToInt32("500".ToString());
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button16.Text);
            card ss = new card();
            faTabStripItem1.Title = button16.Text;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            //  ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            // faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 

        }

        private void button11_Click(object sender, EventArgs e)
        {
            //customTabControl1.Width = Convert.ToInt32("1100".ToString());
            //customTabControl1.Height = Convert.ToInt32("500".ToString());
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button11.Text);
            UserControl4_student ss = new UserControl4_student();
            faTabStripItem1.Title = button11.Text;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            // ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            //  faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 
        }

        private void button32_Click(object sender, EventArgs e)
        {
            // customTabControl1.Width = Convert.ToInt32("1100".ToString());
            // customTabControl1.Height = Convert.ToInt32("500".ToString());
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button32.Text);
            edite_imeg_stud ss = new edite_imeg_stud();
            faTabStripItem1.Title = button32.Text;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            // ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            //  faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void frast_Load(object sender, EventArgs e)
        {
            textBox2.Hide();
            textBox3.Hide();
            Button vv = new Button();

            tabControl1.SelectedTab.Hide();
            //  button29.Visible = false;
            tabControl3.SelectedTab = tabPage10;
            tabControl3.SelectedTab.Text = "بحث";
            tabPage11.Text = "";
            tabPage12.Text = "";
            groupBox1.Visible = true;
            UserControl4_student stud4 = new UserControl4_student();
            faTabStripItem2.Title = "اعدادت الطلاب ";
            // user_st.button4.Visible = false;
            faTabStripItem2.Controls.Add(stud4);
            ///////////
            UserControl5 hoom = new UserControl5();
            faTabStripItem3.Title = "الرئيسية ";
            // user_st.button4.Visible = false;
            faTabStripItem3.Controls.Add(hoom);
            faTabStrip1.SelectedItem = faTabStripItem3;
            // Form2 ss = new Form2();
            //  listView3.Controls.Add(ss);
            // listView3.Height = ss.Size.Height;

            /////////////


            connection conn = new connection();

            button4.Enabled = false;

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


            SqlCommand cmd = new SqlCommand("SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=0", conn.con);
            SqlDataReader dr = cmd.ExecuteReader();



            if (dr.HasRows == false)
            {
                MessageBox.Show("لا يوجد تصنيف  يجب إضافة التصنيف الرئيسي ");

            }

            else
            {
                while (dr.Read())
                {
                    int SecNo = dr.GetInt32(0);
                    string SecName = dr.GetString(1);
                    SecPrnt = dr.GetInt32(2).ToString();
                    string SecType = dr.GetString(3);
                    TreeNode tn = treeView1.Nodes.Add(SecName);

                    tn.Tag = SecPrnt;
                    tn.ImageIndex = 136;
                    if (SecNo == 84)
                    {
                        label1.Text = SecName;
                    }
                    tn.SelectedImageIndex = 136;
                    GetSections(tn, SecNo);
                }
            }
        }

        public void GetSections(TreeNode tn, int c)
        {

            //  sss.comboBoxTree1 ccc=;
            connection conn = new connection();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE stit='" + Convert.ToBoolean(1) + "' and Sec_Parent=" + c;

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
                        tn.SelectedImageIndex = 136;

                    }

                    else { tnp.ImageIndex = 1; }


                    /*  if (SecType == 0)
                      {
                          tnp.ImageIndex = 0;
                      }
                      else 
                      {tnp.ImageIndex = 1; }*/
                    GetSections(tnp, SecNo);


                }
                // دفعة sss = new دفعة();
                // sss.comboBoxTree1;

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.con.Close(); }

        }

        private void button35_Click(object sender, EventArgs e)
        {
            // customTabControl1.Width = Convert.ToInt32("1100".ToString());
            //customTabControl1.Height = Convert.ToInt32("500".ToString());
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button35.Text);
            Form2 ss = new Form2();
            faTabStripItem1.Title = button35.Text;
            faTabStripItem1.Controls.Add(ss);
            // ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            // faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 
        }

        private void button36_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }




        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void groupBox9_Enter_1(object sender, EventArgs e)
        {

        }

        private void frast_FormClosed(object sender, FormClosedEventArgs e)
        {


        }

        private void groupBox8_Enter(object sender, EventArgs e)
        {

        }

        
        private void button18_Click(object sender, EventArgs e)
        {

        }

        private void groupBox11_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage8_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {


        }

        private void button21_Click(object sender, EventArgs e)
        {
            // customTabControl1.Width = Convert.ToInt32("1100".ToString());
            //customTabControl1.Height = Convert.ToInt32("500".ToString());
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button35.Text);
            control_dept ss = new control_dept();
            faTabStripItem1.Title = button21.Text;
            faTabStripItem1.Controls.Add(ss);
            // ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            // faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 
        }

        private void button23_Click(object sender, EventArgs e)
        {
            // customTabControl1.Width = Convert.ToInt32("1100".ToString());
            // customTabControl1.Height = Convert.ToInt32("500".ToString());
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button35.Text);
            UserControl_Backup_Database ss = new UserControl_Backup_Database();
            faTabStripItem1.Title = button4.Text;
            faTabStripItem1.Controls.Add(ss);
            // ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            //faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void button29_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void tabPage8_Click_1(object sender, EventArgs e)
        {

        }

        private void button33_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button47_Click(object sender, EventArgs e)
        {
            UserControl_show_data_student ss = new UserControl_show_data_student();
            if (combo_search_stud.Text != "")
            {
                ss.studsersh2 = combo_search_stud.Text;
                ss.studsersh = 1;

                faTabStripItem1.Controls.Clear();
                TabPage ddd = new TabPage(button35.Text);

                faTabStripItem1.Controls.Clear();
                faTabStripItem1.Title = button47.Text;
                faTabStripItem1.Controls.Add(ss);
                faTabStrip1.SelectedItem = faTabStripItem1;
                // ddd.Controls.Add(ss);
                ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
                // faTabStrip1.SelectedTab = ddd;
                ddd.Width = Convert.ToInt32("100".ToString());
                ddd.Height = Convert.ToInt32("100".ToString());

            }
            else
            {
                MessageBox.Show("يرجى تحديد اسم الطالب من مربع البحث");
            }
        }

        private void button44_Click(object sender, EventArgs e)
        {
            if (deg_class == 1)
            {
                //لعرض الطلاب حسب الفصل
                connection conn = new connection();
                UserControl_show_data_student studshow = new UserControl_show_data_student();
                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    Secparent_2 = drr.GetInt32(0);
                }
                ///
                conn.con.Close();

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    Secparent_3 = drr1.GetInt32(0);
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    Secparent_4 = drr2.GetInt32(0);
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    Secparent_6 = drr4.GetInt32(0);

                }
                //////
                //  stud4.textBox4.Text = Secparent_2.ToString();
                degree_agen dd = new degree_agen();
                //  UserControl4_student ss = new UserControl4_student();
                Button f = new Button();
                TabPage newPage = new TabPage(button31.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());

                try
                {


                    faTabStripItem1.Controls.Clear();
                    dd.textBox1.Text = Secparent_2.ToString();
                    dd.textBox2.Text = Secparent_3.ToString();
                    dd.textBox4.Text = Secparent_4.ToString();
                    newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                    faTabStripItem1.Title = عرضطلابأكتوبرToolStripMenuItem.Text.ToString();
                    faTabStripItem1.Controls.Add(dd);
                    faTabStrip1.SelectedItem = faTabStripItem1;



                    // update_student();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }

            }
            else
            {
                MessageBox.Show("يرجى تحديد الفصل الدراسي في الدليل الاكاديمي");
            }
        }

        private void groupBox14_Enter(object sender, EventArgs e)
        {

        }

        private void button37_MouseHover(object sender, EventArgs e)
        {


        }

        private void button37_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button39_MouseHover(object sender, EventArgs e)
        {

        }

        private void button39_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button26_MouseHover(object sender, EventArgs e)
        {

        }

        private void button26_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button41_MouseHover(object sender, EventArgs e)
        {

        }

        private void button41_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button20_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button20_MouseHover(object sender, EventArgs e)
        {

        }

        private void button42_MouseHover(object sender, EventArgs e)
        {

        }

        private void button42_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button43_MouseHover(object sender, EventArgs e)
        {

        }

        private void button43_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button24_MouseHover(object sender, EventArgs e)
        {

        }

        private void button24_MouseLeave(object sender, EventArgs e)
        {

        }

        private void button40_MouseHover(object sender, EventArgs e)
        {

        }

        private void button40_MouseLeave(object sender, EventArgs e)
        {

        }

        private void groupBox15_Enter(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            //  treeView1.Nodes.Clear();
            //str4();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button50_Click(object sender, EventArgs e)
        {

        }

        private void groupBox10_Enter(object sender, EventArgs e)
        {

        }

        private void button40_Click(object sender, EventArgs e)
        {

        }

        private void button43_Click(object sender, EventArgs e)
        {

        }

        private void tabPage7_Click(object sender, EventArgs e)
        {

        }

        private void tabPage8_Click_2(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button29_Click_1(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void treeView1_DoubleClick(object sender, EventArgs e)
        {
            //  treeView1.ContextMenuStrip = contextMenuStrip1;
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }
        #region "For Show ContexStrip After Click treeView1_NodeMouseClick"

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {


            connection conn = new connection();
            string sqlSec;

            treeView1.SelectedNode = e.Node;
            NodeName = e.Node.Text;
            SecPrnt = e.Node.Tag.ToString();
            label1.Text = NodeName;


            string sqlSec44 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Name='" + NodeName + "' ";

            SqlCommand cmd244 = new SqlCommand(sqlSec44, conn.con);
            conn.con.Open();
            SqlDataReader drr244 = cmd244.ExecuteReader();
            while (drr244.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);

                sd44 = drr244.GetInt32(0);
                sb1 = drr244.GetString(3);
            }
            conn.con.Close();
            string sqlSec44411 = "SELECT class.name_class,class2.date1 FROM class,class2 WHERE class.no_class='" + 1 + "' and class2.no_class=" + 1 + " and class2.no_nudge=" + SecPrnt + " ";

            SqlCommand cmd244411 = new SqlCommand(sqlSec44411, conn.con);
            conn.con.Open();
            SqlDataReader drr2444111 = cmd244411.ExecuteReader();

            if (drr2444111.Read())
            {

                add_stud11 = drr2444111.GetString(0);
                add_stud12 = drr2444111.GetString(1);
                add_stud13 = add_stud11 + add_stud12;

            }

            conn.con.Close();
            ////this for button ادارة مواد الفصل  && to parmetrs sb  sb1
            string sqlSec444 = "SELECT Sections.Sec_No,Sections.Sec_Name,Sections.Sec_Parent,Sections.Sec_Type FROM Sections,class2 WHERE Sections.Sec_Type='" + "فصل" + "' and class2.no_class=" + 1 + " and Sections.Sec_No=class2.sec_class and Sections.Sec_Name='" + add_stud13 + "' and Sections.Sec_Name='" + NodeName + "'";

            SqlCommand cmd2444 = new SqlCommand(sqlSec444, conn.con);
            conn.con.Open();
            SqlDataReader drr24441 = cmd2444.ExecuteReader();

            if (drr24441.Read())
            {

                add_stud = 1;
            }
            else
            {
                add_stud = 0;
            }


            if (sb1 == "فصل")
            {
                sb = 1;
                sbb = 1;
                deg_class = 1;
                add_stud_mq = 1;
                subj_stud_mq = 1;
                trust_deg_class = 1;
                go_to_next_class = 1;
                change_sub = 1;


            }
            else if (sb1 == "قسم")
            {
                sb = 0;
                sbb = 0;
                deg_class = 0;
                add_stud_mq = 0;
                subj_stud_mq = 0;
                trust_deg_class = 0;
                go_to_next_class = 0;
                change_sub = 0;
            }
            else if (sb1 == "تخصص")
            {
                sb = 0;
                sbb = 0;
                deg_class = 0;
                add_stud_mq = 0;
                subj_stud_mq = 0;
                trust_deg_class = 0;
                go_to_next_class = 0;
                change_sub = 0;
            }
            else if (sb1 == "دفعة")
            {
                sb = 0;
                sbb = 0;
                deg_class = 0;
                add_stud_mq = 0;
                subj_stud_mq = 0;
                trust_deg_class = 0;
                go_to_next_class = 0;
                change_sub = 0;
            }
            else if (sb1 == "كلية")
            {
                sb = 0;
                sbb = 0;
                deg_class = 0;
                add_stud_mq = 0;
                subj_stud_mq = 0;
                trust_deg_class = 0;
                go_to_next_class = 0;
                change_sub = 0;
            }
            conn.con.Close();
            ///////////////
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
                sqlSec = "SELECT class.name_class,class2.date1,class2.no_class FROM class,class2 WHERE class2.no_class=class.no_class and class2.sec_class=" + sd + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr3 = cmd3.ExecuteReader();


                while (drr3.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);
                    ds = drr3.GetString(0);

                }
                conn.con.Close();


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Name='" + NodeName + "' ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    SecType = drr.GetString(3);
                    SecNo1 = drr.GetInt32(0);
                    if (SecType == "دفعة")
                        contextMenuStrip1.Show(treeView1, e.Location);
                    else if (SecType == "تخصص")
                        contextMenuStrip2.Show(treeView1, e.Location);
                    else if (SecType == "قسم")
                        contextMenuStrip3.Show(treeView1, e.Location);
                    else if (SecType == "كلية")
                        contextMenuStrip4.Show(treeView1, e.Location);
                    else if (ds == "الفصل الاول")
                        contextMenuStrip5.Show(treeView1, e.Location);
                    else if (ds != "الفصل الاول" && SecType == "فصل")
                        contextMenuStrip5.Show(treeView1, e.Location);

                }

                conn.con.Close();

            }
            else
            {
                treeView1.SelectedNode = e.Node;
                NodeName = e.Node.Text;
                SecPrnt = e.Node.Tag.ToString();
                string sqlSec4411 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Name='" + NodeName + "' ";

                SqlCommand cmd24411 = new SqlCommand(sqlSec4411, conn.con);
                conn.con.Open();
                SqlDataReader drr24411 = cmd24411.ExecuteReader();
                while (drr24411.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);

                    sd44 = drr24411.GetInt32(0);
                    sd488 = drr24411.GetString(3);
                }
                conn.con.Close();
                string sqlSec45 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent='" + sd44 + "' ";

                SqlCommand cmd245 = new SqlCommand(sqlSec45, conn.con);
                conn.con.Open();
                SqlDataReader drr245 = cmd245.ExecuteReader();
                sd46 = 1;
                while (drr245.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);
                    sd46 = 2;
                    sd45 = drr245.GetString(3);

                }
                conn.con.Close();

                sd44 = 0;
                if (sd45 == "")
                {


                }
                if (faTabStripItem1.Title == "ادارة الأقسام" & sd45 != "تخصص" & sd45 != "دفعة" & sd45 != "فصل" & sd488 == "كلية" & ((sd45 == "قسم") || (sd46 == 1)))
                {
                    if (sd46 == 1)
                    {
                        sd45 = "قسم";
                    }
                    faTabStripItem1.Controls.Clear();
                    control_dept condept = new control_dept();
                    condept.textBox3.Text = sd44.ToString();
                    condept.textBox4.Text = sd45;

                    faTabStripItem1.Controls.Add(condept);
                    sd46 = 0;
                    sd45 = "";
                }
                else if (faTabStripItem1.Title == "ادارة التخصصات" & sd45 != "قسم" & sd45 != "دفعة" & sd45 != "فصل" & sd488 == "قسم" & (sd45 == "تخصص" || sd46 == 1))
                {
                    if (sd46 == 1)
                    {
                        sd45 = "تخصص";
                    }
                    faTabStripItem1.Controls.Clear();
                    control_particularism conpart = new control_particularism();
                    conpart.textBox3.Text = sd44.ToString();
                    conpart.textBox4.Text = sd45;

                    faTabStripItem1.Controls.Add(conpart);
                    sd46 = 0;
                    sd45 = "";
                }
                else if (faTabStripItem1.Title == "ادارة الدفع" & sd45 != "قسم" & sd45 != "تخصص" & sd45 != "فصل" & sd488 == "تخصص" & (sd45 == "دفعة" || sd46 == 1))
                {
                    if (sd46 == 1)
                    {
                        sd45 = "دفعة";
                    }




                    sqlSec = "SELECT Sec_No,Sec_Name FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";

                    SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr = cmd.ExecuteReader();

                    //int SecNo;
                    // string SecName;

                    //string SecType;

                    while (drr.Read())
                    {
                        SecNo = drr.GetInt32(0);
                    }

                    conn.con.Close();
                    ////


                    string sqlSec1 = "SELECT Sec_No,Sec_Name FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd1 = new SqlCommand(sqlSec1, conn.con);
                    conn.con.Open();
                    SqlDataReader drr1 = cmd1.ExecuteReader();

                    //int SecNo;
                    // string SecName;

                    //string SecType;

                    while (drr1.Read())
                    {
                        SecNo1 = drr1.GetInt32(0);
                        SecType = drr1.GetString(1);
                    }

                    conn.con.Close();
                    ////


                    sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecNo1 + " and Sec_Name='" + NodeName + "'  ";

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
                        SecNo = drr2.GetInt32(0);
                        Secparent_7 = drr2.GetInt32(0);
                    }
                    conn.con.Close();

                    sqlSec1 = "SELECT Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecNo + " ";

                    SqlCommand cmd3 = new SqlCommand(sqlSec1, conn.con);
                    conn.con.Open();
                    SqlDataReader drr3 = cmd3.ExecuteReader();

                    //int SecNo;
                    // string SecName;

                    //string SecType;
                    SecNo = 1;
                    while (drr3.Read())
                    {
                        //SecNo1 = drr1.GetInt32(0);

                        SecNo = SecNo + 1;

                    }
                    conn.con.Close();
                    if (SecNo == 1)
                    { SecNo = 1; }


                    faTabStripItem1.Controls.Clear();
                    TabPage ddd = new TabPage(toolStripMenuItem1.Text);
                    nudge ss = new nudge();
                    ss.upd = 3;
                    ss.textBox5.Text = Secparent_7.ToString();
                    ss.textBox2.Text = ss.textBox1.Text;
                    ss.checkBox1.Checked = true;
                    ss.checkBox1.Enabled = false;
                    ss.comboBox1.Text = SecType + " " + SecType11 + " " + "ال" + ss.textBox1.Text;
                    //  ss.textBox1.Text = SecType;
                    //ss.textBox4.Text = SecNo.ToString();
                    // ss.f = 0;
                    faTabStripItem1.Controls.Add(ss);
                    faTabStrip1.SelectedItem = faTabStripItem1;
                    //ddd.Controls.Add(ss);
                    ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
                    // faTabStrip1.SelectedTab = ddd;
                    ddd.Width = Convert.ToInt32("100".ToString());
                    ddd.Height = Convert.ToInt32("100".ToString());
                    // button29.Visible = true; 


                    sd46 = 0;
                    sd45 = "";
                }
                else if (faTabStripItem1.Title == "ادارة الفصول" & sd45 != "قسم" & sd45 != "دفعة" & sd45 != "تخصص" & sd488 == "دفعة" & (sd45 == "فصل" || sd46 == 1))
                {
                    if (sd46 == 1)
                    {
                        sd45 = "فصل";
                    }

                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr = cmd.ExecuteReader();


                    while (drr.Read())
                    {
                        Secparent_2 = drr.GetInt32(0);

                    }
                    ///
                    conn.con.Close();
                    sd488 = "";
                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr1 = cmd1.ExecuteReader();


                    while (drr1.Read())
                    {
                        Secparent_3 = drr1.GetInt32(0);

                        SecName2 = drr1.GetString(1);

                        Secparent_3_1 = drr1.GetInt32(2);
                    }
                    conn.con.Close();


                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + Secparent_2 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr2 = cmd2.ExecuteReader();


                    while (drr2.Read())
                    {
                        Secparent_4 = drr2.GetInt32(0);
                        SecName3 = drr2.GetString(1);
                        SecType = drr2.GetString(3);
                    }
                    // conn.con.Close();
                    conn.con.Close();
                    // if()
                    Secparent_10 = 0;
                    sqlSec = "SELECT class.name_class,class2.date1,class2.no_class FROM class,class2 WHERE class2.no_class=class.no_class and class2.sec_class=" + Secparent_4 + " and class2.no_part=" + Secparent_3 + " and class2.no_nudge=" + Secparent_2 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr3 = cmd3.ExecuteReader();


                    while (drr3.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);
                        NodeName1 = drr3.GetString(0);
                        date1 = drr3.GetString(1);
                        Secparent_10 = drr3.GetInt32(2);
                    }
                    conn.con.Close();


                    sqlSec = "SELECT class.name_class,class2.date1,part.no_part FROM class,class2,part WHERE class2.no_class=class.no_class and class2.sec_class=" + Secparent_4 + " and class2.no_part=" + Secparent_3 + " and class2.no_nudge=" + Secparent_2 + " and class2.date1=part.name_part ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr4 = cmd4.ExecuteReader();


                    while (drr4.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);

                        Secparent_10_1 = drr4.GetInt32(2);
                        Secparent_10_1 = Secparent_10_1 + 1;
                    }
                    conn.con.Close();
                    sqlSec = "SELECT name_part,no_part FROM part WHERE no_part=" + Secparent_10_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr5 = cmd5.ExecuteReader();


                    while (drr5.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);

                        date2 = drr5.GetString(0);
                    }

                    conn.con.Close();
                    sqlSec = "SELECT name_class FROM class WHERE no_class=" + (Secparent_10 + 1) + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd6 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr6 = cmd6.ExecuteReader();


                    while (drr6.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);

                        da2 = drr6.GetString(0);
                    }
                    conn.con.Close();
                    UserControl_nudge_class ss = new UserControl_nudge_class();
                    ss.comboBox3.Visible = false;
                    ss.label8.Visible = false;
                    if (Secparent_10 == 6)
                    {

                        MessageBox.Show("لا يمكن اضافة فصل لكتمال فصول الدفعة");
                    }
                    else if (Secparent_10 == 0)
                    {
                        ss.no_class_textBox9.Text = (1).ToString();
                        ss.comboBox1.Text = da2 + date2;
                        //ss.comboBox2.Text = da2;
                        ss.textBox4.Text = date2;
                        ss.comboBox3.Visible = true;
                        ss.label8.Visible = true;
                        ss.textBox5.Text = SecName2 + NodeName + da2 + date2;
                        ss.textBox6.Text = Secparent_2.ToString();
                        ss.textBox8.Text = Secparent_3.ToString();
                        ss.textBox7.Text = Secparent_3.ToString();
                        ss.textBox9.Text = "فصل";
                        faTabStripItem1.Controls.Clear();


                        //ss.textBox6.Text=
                        faTabStripItem1.Controls.Add(ss);
                        faTabStrip1.SelectedItem = faTabStripItem1;

                        ss.comboBox2.Text = ss.comboBox1.Text + " " + ss.comboBox3.Text;
                        faTabStripItem1.Title = "ادارة الفصول";

                        // break;

                    }

                    else if (Secparent_10 % 2 == 1)
                    {

                        ss.comboBox1.Text = da2 + date1;
                        ss.comboBox2.Text = da2 + date1;
                        ss.textBox4.Text = date1;
                        Secparent_10 = Secparent_10 + 1;
                        ss.textBox5.Text = SecName2 + NodeName + da2 + date1;
                        ss.no_class_textBox9.Text = Secparent_10.ToString();
                        ss.textBox9.Text = SecType;
                        // ss.textBox8.Text = Secparent_10.ToString();
                        ss.textBox6.Text = Secparent_2.ToString();
                        ss.textBox7.Text = Secparent_3.ToString();
                        faTabStripItem1.Controls.Clear();


                        //ss.textBox6.Text=
                        faTabStripItem1.Controls.Add(ss);
                        faTabStripItem1.Title = "ادارة الفصول";

                    }
                    else if (Secparent_10 % 2 == 0)
                    {
                        ss.comboBox1.Text = da2 + date2;
                        ss.comboBox2.Text = da2 + date2;
                        ss.textBox4.Text = date2;
                        Secparent_10 = Secparent_10 + 1;
                        ss.no_class_textBox9.Text = Secparent_10.ToString();
                        ss.textBox5.Text = SecName2 + NodeName + da2 + date2;
                        // ss.textBox8.Text = Secparent_10.ToString();
                        ss.textBox6.Text = Secparent_2.ToString();
                        ss.textBox7.Text = Secparent_3.ToString();
                        ss.textBox9.Text = SecType;
                        faTabStripItem1.Controls.Clear();


                        //ss.textBox6.Text=
                        faTabStripItem1.Controls.Add(ss);

                        faTabStripItem1.Title = "ادارة الفصول";
                    }
                    sd45 = "";
                    sd46 = 0;

                }

            }
            sd45 = "";
            // treeView1.Controls.Clear;

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Name='" + NodeName + "'and Sec_Parent='" + SecPrnt + "' ";

            SqlCommand cmd111 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr111 = cmd111.ExecuteReader();


            while (drr111.Read())
            {


                ser_parent = drr111.GetInt32(0);
                // Form2 ss = new Form2();
                // listView3.Controls.Clear();
                textBox3.Text = ser_parent.ToString();
                break;

            }

            conn.con.Close();


            // treeView1.Controls.Clear;




        }
        #endregion

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            connection conn = new connection();


            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);

            }
            ///
            conn.con.Close();

            string sqww = "select sec_class from stud_sec where sec_nudg=" + SecPrnt + " ";
            SqlCommand cmd111 = new SqlCommand(sqww, conn.con);
            conn.con.Open();
            SqlDataReader drr111 = cmd111.ExecuteReader();
            while (drr111.Read())
            {
                Secparent_334 = drr111.GetInt32(0);

                
            }
            conn.con.Close();
            UserControl_nudge_class nud_cls = new UserControl_nudge_class();
           
            ///
            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);

                SecName2 = drr1.GetString(1);

                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                SecName3 = drr2.GetString(1);
                SecType = drr2.GetString(3);
            }
            // conn.con.Close();
            conn.con.Close();
            // if()
            Secparent_10 = 0;
            sqlSec = "SELECT class.name_class,class2.date1,class2.no_class FROM class,class2 WHERE class2.no_class=class.no_class and class2.sec_class=" + Secparent_4 + " and class2.no_part=" + Secparent_3 + " and class2.no_nudge=" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();


            while (drr3.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);
                NodeName1 = drr3.GetString(0);
                date1 = drr3.GetString(1);
                Secparent_10 = drr3.GetInt32(2);
            }
            conn.con.Close();


            sqlSec = "SELECT class.name_class,class2.date1,part.no_part FROM class,class2,part WHERE class2.no_class=class.no_class and class2.sec_class=" + Secparent_4 + " and class2.no_part=" + Secparent_3 + " and class2.no_nudge=" + Secparent_2 + " and class2.date1=part.name_part ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);

                Secparent_10_1 = drr4.GetInt32(2);
                Secparent_10_1 = Secparent_10_1 + 1;
            }
            conn.con.Close();
            sqlSec = "SELECT name_part,no_part FROM part WHERE no_part=" + Secparent_10_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);

                date2 = drr5.GetString(0);
            }

            conn.con.Close();
            sqlSec = "SELECT name_class FROM class WHERE no_class=" + (Secparent_10 + 1) + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd6 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr6 = cmd6.ExecuteReader();


            while (drr6.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);

                da2 = drr6.GetString(0);
            }
            UserControl_nudge_class ss = new UserControl_nudge_class();
            ss.comboBox3.Visible = false;
            ss.label8.Visible = false;
            if (Secparent_10 == 6)
            {

                MessageBox.Show("لا يمكن اضافة فصل لكتمال فصول الدفعة");
            }
            else if (Secparent_10 == 0)
            {
                conn.con.Close();
                string sqlSec66 = "SELECT data_nudge FROM nudge WHERE sce_no=" + Secparent_2 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd66 = new SqlCommand(sqlSec66, conn.con);
                conn.con.Open();
                SqlDataReader drr66 = cmd66.ExecuteReader();


                while (drr66.Read())
                {

                    ssh = drr66.GetString(0);
                
                }
                conn.con.Close();
                sqlSec66 = "SELECT name_part FROM part WHERE name_part='" + ssh + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd666 = new SqlCommand(sqlSec66, conn.con);
                conn.con.Open();
                SqlDataReader drr666 = cmd666.ExecuteReader();


                while (drr666.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);

                    date2 = drr666.GetString(0);
                }
                conn.con.Close();
                ss.no_class_textBox9.Text = (1).ToString();
                ss.comboBox1.Text = da2;
                //ss.comboBox2.Text = da2;
                ss.textBox4.Text = date2;
               
                ss.textBox5.Text = SecName2 + NodeName + da2 + date2;
                ss.textBox6.Text = Secparent_2.ToString();
                ss.textBox8.Text = Secparent_3.ToString();
                ss.textBox7.Text = Secparent_3.ToString();
                ss.textBox9.Text = "فصل";
                faTabStripItem1.Controls.Clear();


                //ss.textBox6.Text=
                faTabStripItem1.Controls.Add(ss);
                faTabStrip1.SelectedItem = faTabStripItem1;

                ss.comboBox2.Text = ss.comboBox1.Text + date2;
                ss.comboBox3.Text =  date2;
                faTabStripItem1.Title = toolStripMenuItem1.Text;
               // nud_cls.deg12 = Secparent_334;
                if (ss.comboBox3.Visible == true)
                {
                    MessageBox.Show("الرجاء اختيار السنة الدراسية");
                }
                // break;

            }

            else if (Secparent_10 % 2 == 1)
            {

                ss.comboBox1.Text = da2 + date1;
                ss.comboBox2.Text = da2 + date1;
                ss.textBox4.Text = date1;
                Secparent_10 = Secparent_10 + 1;
                ss.textBox5.Text = SecName2 + NodeName + da2 + date1;
                ss.no_class_textBox9.Text = Secparent_10.ToString();
                ss.textBox9.Text = SecType;
                // ss.textBox8.Text = Secparent_10.ToString();
                ss.textBox6.Text = Secparent_2.ToString();
                ss.textBox7.Text = Secparent_3.ToString();
                faTabStripItem1.Controls.Clear();


                //ss.textBox6.Text=
                faTabStripItem1.Controls.Add(ss);

            }
            else if (Secparent_10 % 2 == 0)
            {
                ss.comboBox1.Text = da2 + date2;
                ss.comboBox2.Text = da2 + date2;
                ss.textBox4.Text = date2;
                Secparent_10 = Secparent_10 + 1;
                ss.no_class_textBox9.Text = Secparent_10.ToString();
                ss.textBox5.Text = SecName2 + NodeName + da2 + date2;
                // ss.textBox8.Text = Secparent_10.ToString();
                ss.textBox6.Text = Secparent_2.ToString();
                ss.textBox7.Text = Secparent_3.ToString();
                ss.textBox9.Text = SecType;
                faTabStripItem1.Controls.Clear();


                //ss.textBox6.Text=
                faTabStripItem1.Controls.Add(ss);

                faTabStripItem1.Title = toolStripMenuItem1.Text;
            }
             ///
           /*  conn.con.Close();

             sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
             //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

             SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
             conn.con.Open();
             SqlDataReader drr1 = cmd1.ExecuteReader();


             while (drr1.Read())
             {
                 Secparent_3 = drr1.GetInt32(0);
             * 
             * 
                 Secparent_3_1 = drr1.GetInt32(2);
             }
             conn.con.Close();


             sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_2 + " ";
             //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

             SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
             conn.con.Open();
             SqlDataReader drr2 = cmd2.ExecuteReader();


             while (drr2.Read())
             {
                 Secparent_4 = drr2.GetInt32(0);

             }
             conn.con.Close();

             sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4 + " ";
             //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

             SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
             conn.con.Open();
             SqlDataReader drr3 = cmd3.ExecuteReader();


             while (drr3.Read())
             {
                 Secparent_5 = drr3.GetInt32(0);
                 SecType = drr3.GetString(3);

             }
             if (SecType == "دفعة")
             {
                 SecType = "فصل";
            
             }
             conn.con.Close();


             sqlSec = "SELECT   MAX(no_class) FROM class2 WHERE no_nudge = " + Secparent_2 + " and  no_part= " + Secparent_3 + "  ";
             //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

             SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
             conn.con.Open();
             SqlDataReader drr4 = cmd4.ExecuteReader();

            // int cc1 = drr4.GetInt32(0);

             if (drr4.Read())
             {
                // int cc;
                 try
                 {
                     Secparent_4_1 = drr4.GetInt32(0);


                 }
                 catch (Exception ex) { Secparent_4_1 = 0;
                 if (conn.con.State == ConnectionState.Open)
                 {
                     conn.con.Close();
                 }
                 conn.con.Open();
                 int sss = DateTime.Now.Year - 1;

                // date1 = DateTime.Now.Year.ToString() + "/" + sss.ToString();
                 sqlSec = "SELECT class2.no_class,class2.date1,class2.no_part FROM class2,class WHERE class2.no_part= " + Secparent_3 + " ";
                       
                 //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

             SqlCommand cmd8 = new SqlCommand(sqlSec, conn.con);
             //conn.con.Open();
             SqlDataReader drr8 = cmd8.ExecuteReader();

         
 try
 {


     if (drr8.Read())
     {
        
         cc = 22;
         // cc = drr8.GetInt32(3);

     }
     else
     {

         cc = 5;
     }
    
            
                 }
 catch (Exception ex1) { cc = 5; }
              
                 }


                  try
                 {
                   

                 if (Secparent_4_1 == 6)
                 {

                 }
                 else
                 {

                      if (conn.con.State == ConnectionState.Open)
                     {
                         conn.con.Close();
                     }
                     conn.con.Open();
                     Secparent_4_1 += 1;
                     sqlSec = "SELECT class2.no_class,class2.date1,class2.no_part,class2.no_nudge FROM class2,class WHERE class2.no_part= " + Secparent_3 + " and class2.no_class =" + Secparent_4_1 + " ";

                     //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                     SqlCommand cmd9 = new SqlCommand(sqlSec, conn.con);
                     //conn.con.Open();
                     SqlDataReader drr9 = cmd9.ExecuteReader();
                   try
                     {
                         if (drr9.Read())
                         {

                             cc1 = drr9.GetInt32(3);
                             while (drr9.Read())
                             {

                                 cc1 = drr9.GetInt32(3);

                             }

                         }
                         else { cc1 = 1; }

                       
                     
                     if (cc != 5)
                     {
                         if (cc1 == 0)
                         {
                             if (conn.con.State == ConnectionState.Open)
                             {
                                 conn.con.Close();
                             }
                             conn.con.Open();
                             string sql1 = "UPDATE class2 SET no_nudge= @no_nudge where no_class =" + Secparent_4_1 + " and no_part= " + Secparent_3 + "";
                             SqlCommand Command1 = new SqlCommand(sql1, conn.con);
                             // Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = no_stud_textBox1.Text;
                             Command1.Parameters.AddWithValue("@no_nudge", SqlDbType.Int).Value = Secparent_2;

                             Command1.ExecuteNonQuery();
                             // Command.Parameters.Clear();
                             if (conn.con.State == ConnectionState.Open)
                             {
                                 conn.con.Close();
                             }
                             conn.con.Open();
                             sqlSec = "SELECT class.name_class,class2.date1,class2.no_part,class2.no_nudge FROM class2,class WHERE class2.no_part= " + Secparent_3 + " and class2.no_class= " + Secparent_4_1 + " and class2.no_nudge = " + Secparent_2 + " and class2.no_class=class.no_class  ";
                             //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                             SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
                             // conn.con.Open();
                             SqlDataReader drr5 = cmd5.ExecuteReader();
                             while (drr5.Read())
                             {
                                 SecName = drr5.GetString(0);
                                 date1 = SecName + drr5.GetString(1);

                             }

                             if (conn.con.State == ConnectionState.Open)
                             {
                                 conn.con.Close();
                             }
                             conn.con.Open();

                             sqlSec = ("INSERT INTO Sections([Sec_Name],[Sec_Parent],[Sec_Type]) VALUES ('" + date1 + "'," + Secparent_2 + ",'" + SecType + "')");
                             SqlCommand Command = new SqlCommand(sqlSec, conn.con);
                             Command.ExecuteNonQuery();

                             MessageBox.Show("تمت عملية تعديل البيانات بنجاح");
                             conn.con.Close();
                         }
                         else
                         { MessageBox.Show("الرجاء تهيئة سنة دراسية لهاذا التخصص"); }
                           }
                     else
                     { MessageBox.Show("الرجاء تهيئة سنة دراسية لهاذا التخصص"); }
                         }
                     catch (Exception ex) { MessageBox.Show("غلط"); }

                 }
                 }
                  catch (Exception ex) { MessageBox.Show("الرجاء تهيئة سنة دراسية لهاذا التخصص"); }

             }


             ////////////////////



             ///

             ////////////////////




             //  stud4.textBox4.Text = Secparent_6.ToString();
             //  stud4.textBox3.Text = Secparent_2.ToString();
             //  stud4.textBox2.Text = Secparent_3.ToString();
             //  stud4.textBox1.Text = Secparent_4.ToString();
             //   update_student();


             //  newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
             //  tabControl2.SelectedTab = newPage;

             conn.con.Close();

             */
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {//////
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


            sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecNo1 + "";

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
            }
            conn.con.Close();

            sqlSec1 = "SELECT data_nudge FROM nudge WHERE sce_no=" + SecNo + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;
            ss.textBox4.Text = SecNo.ToString();
            SecNo = 1;
            while (drr3.Read())
            {
                //SecNo1 = drr1.GetInt32(0);

                date2 = drr3.GetString(0);

            }




            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(toolStripMenuItem1.Text);
            ss.upd = 1;
            ss.textBox5.Text = SecPrnt.ToString();
            ss.textBox2.Text = NodeName;
            ss.comboBox2.Text = date2;
            ss.comboBox1.Text = SecType11 + " " + SecType + " " + "ال" + NodeName;
            //  ss.textBox1.Text = SecType;
            // ss.textBox4.Text = SecNo.ToString();
            // ss.f = 0;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            //ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            // faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 

        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
        #region "when press on tree Node show contexstrip whith select into Top parent  for insert new student"

        private void إضافةطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();


            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }
            //////
            faTabStripItem1.Controls.Clear();
            stud4.textBox4.Text = Secparent_2.ToString();

            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            //  button29.Visible = true;

            //JacksonSoft.CustomTabControl    tabControl2.TabPages.EnableCloseButtons = true;
            // newPage.ImageIndex=Convert.ToInt32(button9.Image);
            // tabControl2.TabPages.Add(newPage);
            faTabStripItem1.Controls.Add(stud4);
            // newPage.Size = ss.Size;
            // newPage.Controls.Add(stud4);
            stud4.textBox4.Text = Secparent_6.ToString();
            stud4.textBox3.Text = Secparent_2.ToString();
            stud4.textBox2.Text = Secparent_3.ToString();
            stud4.textBox1.Text = Secparent_4.ToString();
            // stud4.textBox1.Text = Secparent_5.ToString();
            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());





            conn.con.Close();



        }
        #endregion




        private void button57_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void اضافةToolStripMenuItem_Click(object sender, EventArgs e)
        {


            connection conn = new connection();
            string sqlSec = "SELECT Sec_No,Sec_Name FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;

            while (drr.Read())
            {
                SecNo = drr.GetInt32(0);
            }

            conn.con.Close();
            ////


            string sqlSec1 = "SELECT Sec_No,Sec_Name FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;

            while (drr1.Read())
            {
                SecNo1 = drr1.GetInt32(0);
                SecType = drr1.GetString(1);
            }

            conn.con.Close();
            ////


            sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecNo1 + " and Sec_Name='" + NodeName + "'  ";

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
                SecNo = drr2.GetInt32(0);
                Secparent_7 = drr2.GetInt32(0);
            }
            conn.con.Close();

            sqlSec1 = "SELECT Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecNo + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();

            //int SecNo;
            // string SecName;

            //string SecType;
            SecNo = 1;
            while (drr3.Read())
            {
                //SecNo1 = drr1.GetInt32(0);

                SecNo = SecNo + 1;

            }

            if (SecNo == 1)
            { SecNo = 1; }
            nudge ss = new nudge();
            ss.upd = 3;
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(toolStripMenuItem1.Text);

            ss.textBox5.Text = Secparent_7.ToString();
            ss.textBox2.Text = ss.textBox1.Text;

            ss.checkBox1.Checked = true;
            ss.checkBox1.Enabled = false;
            ss.comboBox1.Text = SecType + " " + SecType11 + " " + "ال" + ss.textBox1.Text;
            //  ss.textBox1.Text = SecType;
            //ss.textBox4.Text = SecNo.ToString();
            // ss.f = 0;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            //ddd.Controls.Add(ss);
            ddd.ImageIndex = imageList1.Images.IndexOfKey("Bloc_Notes_SZ.ico".ToString());
            // faTabStrip1.SelectedTab = ddd;
            ddd.Width = Convert.ToInt32("100".ToString());
            ddd.Height = Convert.ToInt32("100".ToString());
            // button29.Visible = true; 

        }
        public void str4()
        {
            connection conn = new connection();
            treeView1.Nodes.Clear();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=0", conn.con);


            //
            SqlDataReader dr = cmd.ExecuteReader();


            if (dr.HasRows == false)
            {
                MessageBox.Show("لا يوجد تصنيف  يجب إضافة التصنيف الرئيسي ");

            }

            else
            {

                while (dr.Read())
                {
                    int SecNo = dr.GetInt32(0);
                    string SecName = dr.GetString(1);
                    SecPrnt = dr.GetInt32(2).ToString();
                    string SecType = dr.GetString(3);
                    TreeNode tn = treeView1.Nodes.Add(SecName);

                    tn.Tag = SecPrnt;
                    tn.ImageIndex = 136;
                    label1.Text = SecName;
                    tn.SelectedImageIndex = 136;
                    GetSections(tn, SecNo);
                }
            }

        }

        private void button31_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            str4();
            tabControl3.SelectedTab = tabPage10;
            tabControl3.SelectedTab.Text = "بحث";
            tabPage11.Text = "";
            tabPage12.Text = "";
            groupBox1.Visible = true;


            /////

        }

        private void عرضموادالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView2.Nodes.Clear();
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                deg34 = drr.GetInt32(2);
                deg32 = drr.GetInt32(0);
            }
            conn.con.Close();
            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }

            comboBox3.Text = NodeName;
            //////

            degree ss = new degree();
            subject1 sss = new subject1();
            UserControl5 uc5 = new UserControl5();

            faTabStripItem1.Controls.Clear();
            ss.textBox2.Text = Secparent_3.ToString();
            sss.textBox6.Text = Secparent_3.ToString();
            faTabStripItem1.Controls.Add(uc5);


            faTabStrip1.SelectedItem = faTabStripItem1;
            faTabStripItem1.Title = " ";
            tabControl3.SelectedTab = tabPage11;
            tabControl3.SelectedTab.Text = "دليل المواد";
            tabPage10.Text = "";
            tabPage12.Text = "";
            TreeNode zz = treeView2.Nodes.Add(NodeName);
            zz.Tag = deg34.ToString();
            GetSections1(zz, deg32);

            //  tnp.Tag = SecNo1.ToString();
            conn.con.Close();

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



                }


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

            conn.con.Close();
        }

        private void colorWheel1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button55_Click(object sender, EventArgs e)
        {

            us = 3;
            connection conn = new connection();

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + us1 + "' and  user_roll.no_roll=" + us + "", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {
                faTabStripItem1.Controls.Clear();
                control_dept ss = new control_dept();
                Button f = new Button();
                TabPage newPage = new TabPage(button55.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());


                faTabStripItem1.Title = "ادارة الأقسام";
                faTabStripItem1.Controls.Add(ss);
                faTabStrip1.SelectedItem = faTabStripItem1;

                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());



            }
            else
            { MessageBox.Show("ليس لديك صلاحية ادارة الاقسام"); }
            
        
        }

        private void button59_Click(object sender, EventArgs e)
        {
            
            us = 4;
            connection conn = new connection();

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + us1 + "' and  user_roll.no_roll=" + us + "", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {
                faTabStripItem1.Controls.Clear();
                control_particularism ss = new control_particularism();
                Button f = new Button();
                TabPage newPage = new TabPage(button59.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());


                faTabStripItem1.Title = "ادارة التخصصات";
                faTabStripItem1.Controls.Add(ss);
                faTabStrip1.SelectedItem = faTabStripItem1;
                // newPage.Controls.Add(ss);
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                // faTabStrip1.SelectedTab = newPage;


            }
            else
            { MessageBox.Show("ليس لديك صلاحية ادارة التخصصات"); }
            
        
       
            
           

        }

        private void button58_Click(object sender, EventArgs e)
        {


        }



      

        private void button65_Click(object sender, EventArgs e)
        { 
        }

        private void button70_Click(object sender, EventArgs e)
        {

            //button29.Visible = true; 
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void search_stud_name_TextChanged(object sender, EventArgs e)
        {
            if (search_stud_name.Text == "")
            {
                pictureBox7.Visible = true;
                pictureBox5.Visible = false;
            }
            else
            {
                pictureBox5.Visible = true;
                pictureBox7.Visible = false;
            }
            connection conn = new connection();
            DataSet ds1 = new DataSet();

            BindingSource B = new BindingSource();
            SqlDataAdapter da1 = new SqlDataAdapter();
            if (checkBox1.Checked == true)
            {

                if (radioButton4.Checked == true)
                {
                    if (textBox3.Text != "")
                    {
                        da1 = new SqlDataAdapter("select student.no_stud,student.name_stud from student,stud_sec where  (stud_sec.sec_class ='" + textBox3.Text + "' or stud_sec.sec_nudg ='" + textBox3.Text + "' or stud_sec.sec_part ='" + textBox3.Text + "' or stud_sec.sec_dept ='" + textBox3.Text + "' ) and student.no_stud=stud_sec.no_stud and student.name_stud like '" + search_stud_name.Text + "%'  ", conn.con);
                        ds1 = new DataSet();
                        da1.Fill(ds1);
                        B.DataSource = ds1.Tables[0];
                        combo_search_stud.DataSource = ds1.Tables[0];
                        combo_search_stud.ValueMember = "no_stud";
                        combo_search_stud.DisplayMember = "name_stud";

                    }
                    else
                    {
                        da1 = new SqlDataAdapter("select student.no_stud,student.name_stud from student,stud_sec where student.no_stud=stud_sec.no_stud and student.name_stud like '" + search_stud_name.Text + "%'  ", conn.con);
                        ds1 = new DataSet();
                        da1.Fill(ds1);
                        B.DataSource = ds1.Tables[0];
                        combo_search_stud.DataSource = ds1.Tables[0];
                        combo_search_stud.ValueMember = "no_stud";
                        combo_search_stud.DisplayMember = "name_stud";

                    }
                }
                else if (radioButton5.Checked == true)
                {
                    if (textBox3.Text != "")
                    {
                        da1 = new SqlDataAdapter("select student.no_stud,student.name_stud from student,stud_sec where  (stud_sec.sec_class ='" + textBox3.Text + "' or stud_sec.sec_nudg ='" + textBox3.Text + "' or stud_sec.sec_part ='" + textBox3.Text + "' or stud_sec.sec_dept ='" + textBox3.Text + "' ) and student.no_stud=stud_sec.no_stud and student.name_stud like '%" + search_stud_name.Text + "%'  ", conn.con);
                        ds1 = new DataSet();
                        da1.Fill(ds1);
                        B.DataSource = ds1.Tables[0];
                        combo_search_stud.DataSource = ds1.Tables[0];
                        combo_search_stud.ValueMember = "no_stud";
                        combo_search_stud.DisplayMember = "name_stud";

                    }
                    else
                    {
                        da1 = new SqlDataAdapter("select student.no_stud,student.name_stud from student,stud_sec where student.no_stud=stud_sec.no_stud and student.name_stud like '%" + search_stud_name.Text + "%'  ", conn.con);
                        ds1 = new DataSet();
                        da1.Fill(ds1);
                        B.DataSource = ds1.Tables[0];
                        combo_search_stud.DataSource = ds1.Tables[0];
                        combo_search_stud.ValueMember = "no_stud";
                        combo_search_stud.DisplayMember = "name_stud";

                    }
                }
            }
            else if (checkBox2.Checked == true)
            {
                if (textBox3.Text != "")
                {
                    da1 = new SqlDataAdapter("select student.no_stud,student.name_stud from student,stud_sec where  (stud_sec.sec_class ='" + textBox3.Text + "' or stud_sec.sec_nudg ='" + textBox3.Text + "' or stud_sec.sec_part ='" + textBox3.Text + "' or stud_sec.sec_dept ='" + textBox3.Text + "' ) and student.no_stud=stud_sec.no_stud and student.name_stud like '%" + search_stud_name.Text + "'  ", conn.con);
                    ds1 = new DataSet();
                    da1.Fill(ds1);
                    B.DataSource = ds1.Tables[0];
                    combo_search_stud.DataSource = ds1.Tables[0];
                    combo_search_stud.ValueMember = "no_stud";
                    combo_search_stud.DisplayMember = "name_stud";

                }
                else
                {
                    da1 = new SqlDataAdapter("select student.no_stud,student.name_stud from student,stud_sec where student.no_stud=stud_sec.no_stud and student.name_stud like '%___" + search_stud_name.Text + "'  ", conn.con);
                    ds1 = new DataSet();
                    da1.Fill(ds1);
                    B.DataSource = ds1.Tables[0];
                    combo_search_stud.DataSource = ds1.Tables[0];
                    combo_search_stud.ValueMember = "no_stud";
                    combo_search_stud.DisplayMember = "name_stud";
                }
            }
        }

        #region "for call user4 where name_stud = combobox2  for update data"
        private void combo_search_stud_SelectedIndexChanged(object sender, EventArgs e)
        {

            connection conn = new connection();
            if (search_stud_name.Text == "")
                combo_search_stud.Text = "";
            string sqlSec = "SELECT *FROM student WHERE name_stud like '%" + combo_search_stud.Text + "%'  ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
            // ds = new DataSet();
            // da.Fill(ds);

            try
            {


                string SecType1;
                drr.Read();

                {


                    // SecNo1 = drr.GetInt32(0);
                    //  textBox2.Text = drr.GetString(1);
                    // SecName1 = drr.GetString(1);
                    // SecPrnt = drr.GetInt32(2).ToString();
                    SecType1 = drr.GetString(3);
                    //////////

                    // stud4.textBox1.Text = Secparent_5.ToString();
                    //   newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

                    UserControl4_student user4 = new UserControl4_student();
                    Button f = new Button();
                    TabPage newPage = new TabPage(button9.Text);
                    newPage.Width = Convert.ToInt32("200".ToString());
                    newPage.Height = Convert.ToInt32("696".ToString());
                    // button29.Visible = true;

                    if (se == 1)
                    {

                        // tabControl2.TabPages.Clear(newPage);
                        faTabStripItem2.Controls.Clear();

                        // faTabStrip1.TabPages.Remove(faTabStrip1.SelectedTab);
                        faTabStripItem2.Title = "إدارة الطــــلاب";
                        faTabStripItem2.Controls.Add(user4);
                        //  newPage.Controls.Add(user4);
                        // tabPage8.Controls.Clear();
                        // tabPage8.Controls.Add(user4);
                        // tabPage8.Text = "ادارة مهام" + button9.Text;
                        newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                        faTabStrip1.SelectedItem = faTabStripItem2;


                        if (combo_search_stud.Text == "")
                        {
                        }
                        else
                        {
                            user4.no_stud_textBox1.Text = drr.GetInt32(0).ToString();
                            user4.name_textBox1.Text = drr.GetString(1);
                            user4.nati_comboBox1.Text = drr.GetString(2);
                            user4.sex_comboBox2.Text = drr.GetString(3);
                            user4.p_birth_comboBox3.Text = drr.GetString(4);
                            user4.d_birth_comboBox4.Text = drr.GetString(5);
                            user4.qual_textBox2.Text = drr.GetString(6);
                            user4.type_qual_textBox3.Text = drr.GetString(7);
                            user4.avg_textBox4.Text = drr.GetString(8);
                            user4.avg_place_textBox5.Text = drr.GetString(9);
                            user4.avg_date_textBox6.Text = drr.GetString(10);
                            user4.dvinity_comboBox5.Text = drr.GetString(11);
                            user4.dvinity_num_textBox7.Text = drr.GetString(12);
                            user4.phon_textBox8.Text = drr.GetString(13);
                            user4.tel_textBox9.Text = drr.GetString(14);
                            user4.address_textBox10.Text = drr.GetString(15);
                            user4.email_textBox11.Text = drr.GetString(16);
                            user4.master_textBox12.Text = drr.GetString(17);

                            user4.mas_phone_textBox13.Text = drr.GetString(18);
                            user4.frendd_textBox14.Text = drr.GetString(19);
                            user4.fre_phone_textBox15.Text = drr.GetString(20);
                            user4.sys_learn_comboBox6.Text = drr.GetString(21);
                            user4.job_textBox16.Text = drr.GetString(22);
                            user4.note_textBox17.Text = drr.GetString(23);
                            user4.del_st_checkbox1.Enabled = true;
                            user4.save = 1;

                            if (drr.GetBoolean(24) == Convert.ToBoolean(1))
                            {
                                user4.del_st_checkbox1.Checked = true;
                            }
                            else if (drr.GetBoolean(24) == Convert.ToBoolean(0))
                            {
                                user4.del_st_checkbox1.Checked = false;
                            }
                            user4.compo_date_record.Text = drr.GetString(25);
                            user4.text_nike_name.Text = drr.GetString(26);

                        }

                    }

                }

            }

            catch (Exception ex)
            { //MessageBox.Show(ex.Message);
            }
        #endregion



        }
        #region"  function for fill user4 from select in combobox2"
        public void update_student()
        {
            connection conn = new connection();
            if (search_stud_name.Text == "")
                combo_search_stud.Text = "";
            string sqlSec = "SELECT *FROM student WHERE name_stud like '%" + combo_search_stud.Text + "%'  ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
            // ds = new DataSet();
            // da.Fill(ds);

            try
            {


                string SecType1;
                drr.Read();

                {


                    // SecNo1 = drr.GetInt32(0);
                    textBox2.Text = drr.GetString(1);
                    // SecName1 = drr.GetString(1);
                    // SecPrnt = drr.GetInt32(2).ToString();
                    SecType1 = drr.GetString(3);
                    //////////

                    // stud4.textBox1.Text = Secparent_5.ToString();
                    //   newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

                    UserControl4_student user4 = new UserControl4_student();
                    Button f = new Button();
                    faTabStripItem2.Controls.Clear();
                    TabPage newPage = new TabPage(button9.Text);
                    newPage.Width = Convert.ToInt32("200".ToString());
                    newPage.Height = Convert.ToInt32("696".ToString());
                    // button29.Visible = true;

                    //  tabPage8.Controls.Add(user4);
                    // tabPage8.Text = "ادارة مهام" + button9.Text;

                    faTabStripItem2.Title = "إدارة الطــــلاب";

                    faTabStripItem2.Controls.Add(user4);
                    //   newPage.Controls.Add(user4);
                    faTabStrip1.SelectedItem = faTabStripItem2;
                    // Button f = new Button();


                    if (combo_search_stud.Text == "")
                    {
                    }
                    else
                    {
                        user4.no_stud_textBox1.Text = drr.GetInt32(0).ToString();
                        user4.name_textBox1.Text = drr.GetString(1);
                        user4.nati_comboBox1.Text = drr.GetString(2);
                        user4.sex_comboBox2.Text = drr.GetString(3);
                        user4.p_birth_comboBox3.Text = drr.GetString(4);
                        user4.d_birth_comboBox4.Text = drr.GetString(5);
                        user4.qual_textBox2.Text = drr.GetString(6);
                        user4.type_qual_textBox3.Text = drr.GetString(7);
                        user4.avg_textBox4.Text = drr.GetString(8);
                        user4.avg_place_textBox5.Text = drr.GetString(9);
                        user4.avg_date_textBox6.Text = drr.GetString(10);
                        user4.dvinity_comboBox5.Text = drr.GetString(11);
                        user4.dvinity_num_textBox7.Text = drr.GetString(12);
                        user4.phon_textBox8.Text = drr.GetString(13);
                        user4.tel_textBox9.Text = drr.GetString(14);
                        user4.address_textBox10.Text = drr.GetString(15);
                        user4.email_textBox11.Text = drr.GetString(16);
                        user4.master_textBox12.Text = drr.GetString(17);

                        user4.mas_phone_textBox13.Text = drr.GetString(18);
                        user4.frendd_textBox14.Text = drr.GetString(19);
                        user4.fre_phone_textBox15.Text = drr.GetString(20);
                        user4.sys_learn_comboBox6.Text = drr.GetString(21);
                        user4.job_textBox16.Text = drr.GetString(22);
                        user4.note_textBox17.Text = drr.GetString(23);
                        user4.del_st_checkbox1.Enabled = true;
                        user4.save = 1;
                        if (drr.GetBoolean(24) == Convert.ToBoolean(1))
                        {
                            user4.del_st_checkbox1.Checked = true;
                        }
                        else if (drr.GetBoolean(24) == Convert.ToBoolean(0))
                        {
                            user4.del_st_checkbox1.Checked = false;
                        }
                        user4.compo_date_record.Text = drr.GetString(25);
                        user4.text_nike_name.Text = drr.GetString(26);

                    }


                    // thise variabel  se to condation
                    se = 1;


                    //  tabControl2.SelectedTab = newPage;

                }

            }

            catch (Exception ex)
            { //MessageBox.Show(ex.Message);
            }
        }

        #endregion


        #region"this for update students data from tree"

        private void تعديلبياناتطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();

            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }
            //////
            // stud4.textBox4.Text = Secparent_2.ToString();
            //   UserControl1 dd = new UserControl1();

            //  TabPage newPage = new TabPage(button9.Text);
            //  newPage.Width = Convert.ToInt32("200".ToString());
            //  newPage.Height = Convert.ToInt32("696".ToString());
            //  button29.Visible = true;

            // tabControl2.TabPages.Add(newPage);

            // newPage.Controls.Add(stud4);


            stud4.textBox4.Text = Secparent_6.ToString();
            stud4.textBox3.Text = Secparent_2.ToString();
            stud4.textBox2.Text = Secparent_3.ToString();
            stud4.textBox1.Text = Secparent_4.ToString();
            update_student();


            //  newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            //  tabControl2.SelectedTab = newPage;

            conn.con.Close();


        }

        #endregion


        #region "for show all students by class"

        private void عرضطلابالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {



            //لعرض الطلاب حسب الفصل
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }

            Button f = new Button();
            TabPage newPage = new TabPage(button31.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            studshow.s_parent2 = Secparent_2;
            studshow.clas = 1;
            //int a = 13;
            conn.con.Close();
            try
            {


                faTabStripItem1.Controls.Clear();
                studshow.show_radio();
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                faTabStripItem1.Title = عرضطلابالفصلToolStripMenuItem.Text.ToString();
                faTabStripItem1.Controls.Add(studshow);
                faTabStrip1.SelectedItem = faTabStripItem1;

                int z = studshow.dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    studshow.dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

                // update_student();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            Secparent_2 = 0;
            Secparent_3 = 0;
            Secparent_4 = 0;
            Secparent_4_1 = 0;
            Secparent_3_1 = 0;
            Secparent_6 = 0;

        }

        #endregion


        private void button63_Click(object sender, EventArgs e)
        {
           
        }

        private void faTabStrip1_TabStripItemSelectionChanged(FarsiLibrary.Win.TabStripItemChangedEventArgs e)
        {

        }

        


        private void اضافةتخصصجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();


            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
                Secparent_3 = drr.GetInt32(2);
            }

            conn.con.Close();

            string sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent =" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();
            ser = 2;
            while (drr1.Read())
            {

                SecType = drr1.GetString(3);
                ser = 1;
            }



            control_particularism dd = new control_particularism();
            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            faTabStripItem1.Controls.Clear();
            // button29.Visible = true;
            faTabStripItem1.Title = button47.Text;

            faTabStripItem1.Controls.Add(dd);
            faTabStrip1.SelectedItem = faTabStripItem1;

            dd.textBox3.Text = Secparent_2.ToString();
            if (ser == 1)
            {
                dd.textBox4.Text = SecType;
            }
            else if (ser == 2)
            {
                dd.textBox4.Text = "تخصص";
            }

            //newPage.Controls.Add(dd);



            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());


        }

        private void اضافةقسمجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

             us = 3;
            
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + us1 + "' and  user_roll.no_roll=" + us + "", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {


            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
                Secparent_3 = drr.GetInt32(2);
            }

            conn.con.Close();

            string sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent =" + Secparent_2 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();

            ser = 2;
            while (drr1.Read())
            {

                SecType = drr1.GetString(3);
                ser = 1;
            }





            control_dept dd = new control_dept();
            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            // button29.Visible = true;
            if (faTabStripItem1.Visible == false)
            {

                faTabStripItem1.Visible = true;
            }
            faTabStripItem1.Controls.Clear();
            faTabStripItem1.Title = "ادارة الأقسام";

            faTabStripItem1.Controls.Add(dd);
            faTabStrip1.SelectedItem = faTabStripItem1;
            dd.textBox3.Text = Secparent_2.ToString();
            if (ser == 1)
            {
                dd.textBox4.Text = SecType;
            }
            else if (ser == 2)
            {
                dd.textBox4.Text = "قسم";
            }
            // dd.textBox4.Text = SecType;

            //  newPage.Controls.Add(dd);



            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

            }
            else
            { MessageBox.Show("ليس لديك صلاحية ادارة الاقسام"); }
            

        }

        private void treeView2_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            connection conn = new connection();
            treeView2.SelectedNode = e.Node;
            NodeName1 = e.Node.Text;
            SecPrnt1 = e.Node.Tag.ToString();
            string sqlSec1 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent =" + SecPrnt1 + " and Sec_Name ='" + NodeName1 + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec1, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();

            if (drr1.Read())
            {

                SecName2 = drr1.GetString(3);
                if (e.Button == MouseButtons.Right)
                {
                    if (SecName2 == "فصل")
                    {
                        contextMenuStrip7.Show(treeView2, e.Location);
                    }
                }
            }


            else if (e.Button == MouseButtons.Right)
            {


                contextMenuStrip6.Show(treeView2, e.Location);

            }

            conn.con.Close();


        }

        private void عرضدرجةالطالبللمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();

            string sqlSec155 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No =" + SecPrnt1 + "  ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd155 = new SqlCommand(sqlSec155, conn.con);
            conn.con.Open();
            SqlDataReader drr155 = cmd155.ExecuteReader();

            if (drr155.Read())
            {

                deg32 = drr155.GetInt32(0);

            }
            conn.con.Close();
            //connection conn = new connection();
            string sqlSec1551 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No =" + deg32 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1551 = new SqlCommand(sqlSec1551, conn.con);
            conn.con.Open();
            SqlDataReader drr1551 = cmd1551.ExecuteReader();

            if (drr1551.Read())
            {

                deg34 = drr1551.GetInt32(0);

            }
            conn.con.Close();

            degree ss = new degree();
            Button f = new Button();
            faTabStripItem1.Controls.Clear();
            ss.textBox1.Text = NodeName1;
            ss.textBox2.Text = deg32.ToString();
            ss.textBox4.Text = deg34.ToString();
            ss.textBox3.Text = SecPrnt1;
            faTabStripItem1.Title = عرضدرجةالطالبللمادةToolStripMenuItem.Text;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            ss.textBox1.Text = NodeName1;
            int z = ss.dataGridView1.RowCount;

            for (int num = 1; num <= z - 1; num++)
            {

                ss.dataGridView1.Rows[num - 1].Cells[0].Value = num;
            }
            // newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            // faTabStrip1.SelectedTab = newPage;
        }

        private void contextMenuStrip6_Opening(object sender, CancelEventArgs e)
        {

        }

        private void ادارةموادالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {

            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            subject3 u_n_s = new subject3();
            faTabStripItem1.Controls.Clear();



            u_n_s.nodename_textBox.Text = NodeName;
            faTabStripItem1.Title = ادارةموادالفصلToolStripMenuItem.Text;

            u_n_s.secparent_textBox.Text = Secparent_2.ToString();
            //text3 for class
            u_n_s.secnadg_textBox.Text = Secparent_3.ToString();
            //text2 for nudge
            u_n_s.secpart_textBox.Text = Secparent_4.ToString();
            //text1 for part
            //u_n_s.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      
            tabControl3.SelectedTab = tabPage11;

            faTabStripItem1.Controls.Add(u_n_s);
            faTabStrip1.SelectedItem = faTabStripItem1;
            conn.con.Close();







        }



        private void عرضدليلالتخصصللموادToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView2.Nodes.Clear();
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }


            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            subject1 dd = new subject1();
            dd.textBox3.Text = Secparent_2.ToString();
            dd.textBox5.Text = Secparent_3.ToString();
            dd.textBox6.Text = Secparent_4.ToString();


            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

            tabControl3.SelectedTab = tabPage11;

            TreeNode zz = treeView2.Nodes.Add(NodeName);
            zz.Tag = Secparent_4.ToString();
            GetSections1(zz, Secparent_3);

            //  tnp.Tag = SecNo1.ToString();
            conn.con.Close();
        }

        private void اضافةطالبجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // لاضافة طالب الى الفصل المحدد?///////
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            UserControl4_student stud4 = new UserControl4_student();
            faTabStripItem1.Controls.Clear();



            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());

            faTabStripItem1.Controls.Add(stud4);
            faTabStrip1.SelectedItem = faTabStripItem1;


            stud4.textBox3.Text = Secparent_2.ToString();
            //text3 for class
            stud4.textBox2.Text = Secparent_3.ToString();
            //text2 for nudge
            stud4.textBox1.Text = Secparent_4.ToString();
            //text1 for part
            stud4.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

            conn.con.Close();



        }

        private void بببببببببببببToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt1 + " and Sec_Name='" + NodeName1 + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            subject3 u_n_s = new subject3();
            faTabStripItem1.Controls.Clear();



            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());


            u_n_s.nodename_textBox.Text = NodeName;
            faTabStripItem1.Title = ادارةموادالفصلToolStripMenuItem.Text;

            u_n_s.secparent_textBox.Text = Secparent_2.ToString();
            //text3 for class
            u_n_s.secnadg_textBox.Text = Secparent_3.ToString();
            //text2 for nudge
            u_n_s.secpart_textBox.Text = Secparent_4.ToString();
            //text1 for part
            //u_n_s.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            faTabStripItem1.Controls.Add(u_n_s);
            faTabStrip1.SelectedItem = faTabStripItem1;
            conn.con.Close();


        }

        private void تعديلبياناتالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();


            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);

            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);

                SecName2 = drr1.GetString(1);

                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                SecName3 = drr2.GetString(1);
            }
            conn.con.Close();
            sqlSec = "SELECT class.name_class,class2.date1,class2.count_subject FROM class,class2 WHERE class2.no_class=class.no_class and class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();


            while (drr3.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);
                NodeName1 = drr3.GetString(0);
                date1 = drr3.GetString(1);
                count_subject = drr3.GetInt32(2);
            }
            faTabStripItem1.Controls.Clear();
            UserControl_nudge_class ss = new UserControl_nudge_class();
            ss.comboBox1.Text = NodeName;
            ss.comboBox2.Text = NodeName1;
            ss.textBox4.Text = date1;
            ss.textBox2.Text = count_subject.ToString();
            ss.textBox8.Text = Secparent_2.ToString();
            ss.textBox6.Text = Secparent_3.ToString();
            ss.textBox7.Text = Secparent_4.ToString();
            ss.textBox5.Text = SecName3 + SecName2 + NodeName;
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            // faTabStripItem1.Title = toolStripMenuItem1.Text;

            faTabStripItem1.Title = toolStripMenuItem1.Text;
        }

        private void تنسيقجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            UserControl_show_data_new_student u_n_s = new UserControl_show_data_new_student();
            faTabStripItem1.Controls.Clear();

            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());


            // u_n_s.nodename_textBox.Text = NodeName;
            faTabStripItem1.Title = ادارةموادالفصلToolStripMenuItem.Text;

            u_n_s.textBox1.Text = Secparent_2.ToString();
            //text3 for class
            u_n_s.textBox2.Text = Secparent_3.ToString();
            //text2 for nudge
            u_n_s.textBox3.Text = Secparent_4.ToString();
            u_n_s.textBox4.Text = Secparent_6.ToString();
            //text1 for part
            //u_n_s.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

            faTabStripItem1.Controls.Add(u_n_s);
            faTabStrip1.SelectedItem = faTabStripItem1;
            conn.con.Close();



        }

        private void تعديلبياناتالطلابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////
            UserControl4_student stud4 = new UserControl4_student();
            stud4.textBox3.Text = Secparent_2.ToString();
            //text3 for class
            stud4.textBox2.Text = Secparent_3.ToString();
            //text2 for nudge
            stud4.textBox1.Text = Secparent_4.ToString();
            //text1 for part
            stud4.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      
            update_student();


            conn.con.Close();

        }

        private void reportDocument1_InitReport(object sender, EventArgs e)
        {

        }

        private void عرضنتائجالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void عرضموادالفصلToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            treeView2.Nodes.Clear();
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }

            comboBox3.Text = NodeName;

            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());




            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            // faTabStrip1.SelectedTab = newPage;
            tabControl3.SelectedTab = tabPage11;

            TreeNode zz = treeView2.Nodes.Add(NodeName);
            zz.Tag = Secparent_2.ToString();
            GetSections1(zz, Secparent_3);

            //  tnp.Tag = SecNo1.ToString();
            conn.con.Close();
        }

        private void ادارةموادالفصلToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            subject3 u_n_s = new subject3();
            faTabStripItem1.Controls.Clear();



            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());


            u_n_s.nodename_textBox.Text = NodeName;
            faTabStripItem1.Title = ادارةموادالفصلToolStripMenuItem.Text;

            u_n_s.secparent_textBox.Text = Secparent_2.ToString();
            //text3 for class
            u_n_s.secnadg_textBox.Text = Secparent_3.ToString();
            //text2 for nudge
            u_n_s.secpart_textBox.Text = Secparent_4.ToString();

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            faTabStripItem1.Controls.Add(u_n_s);
            conn.con.Close();



        }

        private void عرضطلابالفصلToolStripMenuItem1_Click(object sender, EventArgs e)
        {




            //لعرض الطلاب حسب الفصل
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }

            Button f = new Button();
            TabPage newPage = new TabPage(button31.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            studshow.s_parent2 = Secparent_2;
            studshow.clas = 1;
            //int a = 13;
            conn.con.Close();
            try
            {


                faTabStripItem1.Controls.Clear();
                studshow.show_radio();
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                faTabStripItem1.Title = عرضطلابالفصلToolStripMenuItem.Text.ToString();
                faTabStripItem1.Controls.Add(studshow);


                int z = studshow.dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    studshow.dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

                // update_student();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void تعديلبياناتالفصلToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            connection conn = new connection();


            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);

            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);

                SecName2 = drr1.GetString(1);

                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                SecName3 = drr2.GetString(1);
            }
            conn.con.Close();
            sqlSec = "SELECT class.name_class,class2.date1,class2.count_subject FROM class,class2 WHERE class2.no_class=class.no_class and class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd3 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr3 = cmd3.ExecuteReader();


            while (drr3.Read())
            {
                //Secparent_4 = drr2.GetInt32(0);
                NodeName1 = drr3.GetString(0);
                date1 = drr3.GetString(1);
                count_subject = drr3.GetInt32(2);
            }
            faTabStripItem1.Controls.Clear();
            UserControl_nudge_class ss = new UserControl_nudge_class();
            ss.comboBox1.Text = NodeName;
            ss.comboBox2.Text = NodeName1;
            ss.textBox4.Text = date1;
            ss.textBox2.Text = count_subject.ToString();
            ss.textBox8.Text = Secparent_2.ToString();
            ss.textBox6.Text = Secparent_3.ToString();
            ss.textBox7.Text = Secparent_4.ToString();
            ss.textBox5.Text = SecName3 + SecName2 + NodeName;
            faTabStripItem1.Controls.Add(ss);

            faTabStripItem1.Title = toolStripMenuItem1.Text;
        }



        private void عرضنتائجالفصلToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void عرضموادالفصلToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            treeView2.Nodes.Clear();
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }

            comboBox3.Text = NodeName;

            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());


            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            // faTabStrip1.SelectedTab = newPage;
            tabControl3.SelectedTab = tabPage11;

            TreeNode zz = treeView2.Nodes.Add(NodeName);
            zz.Tag = Secparent_2.ToString();
            GetSections1(zz, Secparent_3);

            //  tnp.Tag = SecNo1.ToString();
            conn.con.Close();
        }

        private void ادارةموادالفصلToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";


            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            subject3 u_n_s = new subject3();
            faTabStripItem1.Controls.Clear();


            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());


            u_n_s.nodename_textBox.Text = NodeName;
            faTabStripItem1.Title = ادارةموادالفصلToolStripMenuItem.Text;

            u_n_s.secparent_textBox.Text = Secparent_2.ToString();
            //text3 for class
            u_n_s.secnadg_textBox.Text = Secparent_3.ToString();
            //text2 for nudge
            u_n_s.secpart_textBox.Text = Secparent_4.ToString();
            //text1 for part
            //u_n_s.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            faTabStripItem1.Controls.Add(u_n_s);
            conn.con.Close();



        }

        private void عرضطلابالفصلToolStripMenuItem2_Click(object sender, EventArgs e)
        {


            //لعرض الطلاب حسب الفصل
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }
            //////
            //  stud4.textBox4.Text = Secparent_2.ToString();

            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button31.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            studshow.s_parent2 = Secparent_2;
            studshow.clas = 1;
            //int a = 13;
            conn.con.Close();
            try
            {


                faTabStripItem1.Controls.Clear();
                studshow.show_radio();
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                faTabStripItem1.Title = عرضطلابالفصلToolStripMenuItem.Text.ToString();
                faTabStripItem1.Controls.Add(studshow);


                int z = studshow.dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    studshow.dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

                // update_student();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            Secparent_2 = 0;
            Secparent_3 = 0;
            Secparent_4 = 0;
            Secparent_4_1 = 0;
            Secparent_3_1 = 0;
            Secparent_6 = 0;
        }

        private void تعديلبياناتالفصلToolStripMenuItem2_Click(object sender, EventArgs e)
        {

            //لعرض الطلاب حسب الفصل
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }
            //////
            //  stud4.textBox4.Text = Secparent_2.ToString();

            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button31.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            studshow.s_parent2 = Secparent_2;
            studshow.clas = 1;
            //int a = 13;
            conn.con.Close();
            try
            {


                faTabStripItem1.Controls.Clear();
                studshow.show_radio();
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                faTabStripItem1.Title = عرضطلابالفصلToolStripMenuItem.Text.ToString();
                faTabStripItem1.Controls.Add(studshow);


                int z = studshow.dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    studshow.dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

                // update_student();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            Secparent_2 = 0;
            Secparent_3 = 0;
            Secparent_4 = 0;
            Secparent_4_1 = 0;
            Secparent_3_1 = 0;
            Secparent_6 = 0;

        }

        private void تنسيقجديدToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void button56_Click(object sender, EventArgs e)
        {
            us = 15;
            connection conn = new connection();

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + us1 + "' and  user_roll.no_roll=" + us + "", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {

                faTabStripItem1.Controls.Clear();
                colge ss = new colge();
                Button f = new Button();
                TabPage newPage = new TabPage(button59.Text);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());


                faTabStripItem1.Title = button59.Text;
                faTabStripItem1.Controls.Add(ss);
                faTabStrip1.SelectedItem = faTabStripItem1;
                // newPage.Controls.Add(ss);
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                //  

            }
            else
            { MessageBox.Show("ليس لديك صلاحية ادارة الكليات "); }
            
            
        }

       

        private void ترحيلطلابالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deg2 = 105;

            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();
            //////  VALUES(@no_stud,@degree_hoar,@rating,@

            string sqlSec00 = "SELECT sec_class FROM degree2 WHERE sec_class=" + Secparent_2 + "";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd00 = new SqlCommand(sqlSec00, conn.con);
            conn.con.Open();
            SqlDataReader drr00 = cmd00.ExecuteReader();


            while (drr00.Read())
            {
                deg16 = 3;

            }
            if (deg16 == 3)
            {




                ///
                conn.con.Close();

                //////

                string sqlSec11 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + "  ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd11 = new SqlCommand(sqlSec11, conn.con);
                conn.con.Open();
                SqlDataReader drr11 = cmd11.ExecuteReader();

                deg3 = 939;
                contx7 = 1;
                while (drr11.Read())
                {
                    if (contx3 == Secparent_2)
                    {
                        contx7 = 6;
                        contx3 = 939;
                    }
                    if (contx7 == 6)
                    {
                        deg2 = drr11.GetInt32(0);
                        contx7 = 1;
                    }
                    if (contx7 == 1)
                    {
                        contx3 = drr11.GetInt32(0);
                    }



                }
                if (deg2 != 105)
                {

                    contx3 = 0;
                    ///
                    conn.con.Close();


                    ///////



                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr1 = cmd1.ExecuteReader();


                    while (drr1.Read())
                    {
                        Secparent_3 = drr1.GetInt32(0);
                        Secparent_3_1 = drr1.GetInt32(2);
                    }
                    conn.con.Close();
                    ///

                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr2 = cmd2.ExecuteReader();


                    while (drr2.Read())
                    {
                        Secparent_4 = drr2.GetInt32(0);
                        Secparent_4_1 = drr2.GetInt32(2);
                    }
                    conn.con.Close();


                    ////////////



                    ////////////////////


                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr4 = cmd4.ExecuteReader();


                    while (drr4.Read())
                    {
                        Secparent_6 = drr4.GetInt32(0);

                    }
                    //////

                    /////////////////////////////////////
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    string sqlSec31 = "SELECT class2.date1,class2.count_subject,class2.no_class FROM class,class2 WHERE class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd31 = new SqlCommand(sqlSec31, conn.con);
                    conn.con.Open();
                    SqlDataReader drr31 = cmd31.ExecuteReader();


                    while (drr31.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);
                        deg8 = drr31.GetInt32(2);
                        count_subject = drr31.GetInt32(1);
                    }


                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + "  ", conn.con);
                    conn.ds = new DataSet();
                    conn.da.Fill(conn.ds);
                    conn.do1 = conn.ds.Tables[0].Rows[0];
                    int z = Convert.ToInt32(conn.do1[0]);
                    //IDENTF = Convert.ToString(z + 1);
                    conn.con.Close();

                    for (int i = 1; i <= z; i++)
                    {
                        deg31 = i;
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                        conn.con.Open();
                        SqlDataReader drr10 = cmd10.ExecuteReader();
                        //////////////


                        while (drr10.Read())
                        {
                            deg4 = drr10.GetInt32(0);
                            deg9 = drr10.GetString(1);
                        }
                        conn.con.Close();

                        string sqlSec120 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.no_stud=" + deg4 + " and stud_sec.sec_class=" + deg2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd120 = new SqlCommand(sqlSec120, conn.con);
                        conn.con.Open();
                        SqlDataReader drr120 = cmd120.ExecuteReader();
                        //////////////


                        while (drr120.Read())
                        {
                            deg26 = drr120.GetInt32(0);


                        }
                        conn.con.Close();

                        if (deg26 != deg4)
                        {


                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }

                            string sqlSec12 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                           + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=stud_sec.no_stud and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                           + " ";
                            SqlCommand cmd12 = new SqlCommand(sqlSec12, conn.con);
                            conn.con.Open();
                            SqlDataReader drr12 = cmd12.ExecuteReader();
                            //////////////

                            // deg7 = deg4;
                            while (drr12.Read())
                            {
                                deg5 = drr12.GetInt32(0);



                            }

                            if (deg8 % 2 == 0)
                            {

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }


                                string sqlSec78 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " ";
                                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                                SqlCommand cmd78 = new SqlCommand(sqlSec78, conn.con);
                                conn.con.Open();
                                SqlDataReader drr78 = cmd78.ExecuteReader();
                                deg21 = 9999;
                                deg23 = 9999;
                                while (drr78.Read())
                                {
                                    deg22 = drr78.GetString(1);
                                    if (deg22 == NodeName)
                                    {
                                        //deg21 = drr10.GetInt32(0);
                                        //deg9 = drr10.GetString(1);
                                        // deg2 = drr11.GetInt32(0);
                                        deg23 = 11;
                                    }
                                    if (deg23 == 9999)
                                    { deg21 = drr78.GetInt32(0); }
                                }
                                ///

                                conn.con.Close();
                                if (deg21 != 9999)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();

                                    string sqlSec77 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + deg21 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                                   + "subject_sec.sec_class=" + deg21 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                                   + " ";
                                    SqlCommand cmd77 = new SqlCommand(sqlSec77, conn.con);

                                    SqlDataReader drr77 = cmd77.ExecuteReader();

                                    while (drr77.Read())
                                    {
                                        deg24 = drr77.GetInt32(0);

                                        deg5 = deg5 + deg24;

                                    }
                                    conn.con.Close();

                                }
                                if (deg5 < count_subject || count_subject == 0)
                                {

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();

                                    string sql14 = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze,@mq)");
                                    SqlCommand Command1 = new SqlCommand(sql14, conn.con);
                                    Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                    Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = Secparent_6;
                                    Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Secparent_4;
                                    Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = Secparent_3;
                                    Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = deg2;
                                    Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = deg9;
                                    Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                                    Command1.Parameters.AddWithValue("@mq", SqlDbType.Int).Value = 0;
                                    Command1.ExecuteNonQuery();
                                    Command1.Parameters.Clear();

                                    //save = 1;
                                    conn.con.Close();
                                    conn.con.Open();
                                    conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                                    conn.ds = new DataSet();
                                    conn.da.Fill(conn.ds);
                                    conn.do1 = conn.ds.Tables[0].Rows[0];
                                    int zz = Convert.ToInt32(conn.do1[0]);
                                    //IDENTF = Convert.ToString(z + 1);
                                    conn.con.Close();
                                    for (int iz = 1; iz <= zz; iz++)
                                    {


                                        string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                        SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                        conn.con.Open();
                                        SqlDataReader drr30 = cmd30.ExecuteReader();
                                        //////////////


                                        while (drr30.Read())
                                        {

                                            subcont = drr30.GetInt32(0);

                                            deg7 = 2;

                                        }
                                        conn.con.Close();



                                        if (deg7 == 2)
                                        {






                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            conn.con.Open();

                                            deg7 = 1;
                                            string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@acont,@rating)");
                                            SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                            Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                            Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                            Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                            Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = 0;
                                            Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = 0;
                                            Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = 0;
                                            Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = 0;
                                            Command3.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";
                                            Command3.Parameters.AddWithValue("@rating", SqlDbType.Bit).Value = " ";

                                            Command3.ExecuteNonQuery();
                                            Command3.Parameters.Clear();

                                            conn.con.Close();






                                        }
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();


                                        string sql499 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command599 = new SqlCommand(sql499, conn.con);
                                        Command599.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                        Command599.ExecuteNonQuery();
                                        Command599.Parameters.Clear();


                                        conn.con.Close();

                                    }
                                    for (int zzz = 1; zzz <= zz; zzz++)
                                    {
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                        SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                        conn.con.Open();
                                        SqlDataReader drr39 = cmd39.ExecuteReader();
                                        //////////////


                                        while (drr39.Read())
                                        {

                                            subcont1 = drr39.GetInt32(0);

                                        }
                                        conn.con.Close();

                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();


                                        string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                        Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                        Command27.ExecuteNonQuery();
                                        Command27.Parameters.Clear();


                                        conn.con.Close();
                                    }


                                }
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();

                                conn.da = new SqlDataAdapter("select count(degree.deg_final) from stud_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud and  degree.deg_final<" + 50 + " and stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " "
                                       + " ", conn.con);
                                conn.ds = new DataSet();
                                conn.da.Fill(conn.ds);
                                conn.do1 = conn.ds.Tables[0].Rows[0];
                                int zzzz1 = Convert.ToInt32(conn.do1[0]);
                                //IDENTF = Convert.ToString(z + 1);
                                conn.con.Close();
                                for (int iiz = 1; iiz <= zzzz1; iiz++)
                                {

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "select degree.no_sub from subject_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_sub=subject_sec.no_sub and  degree.deg_final<" + 50 + " and subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);
                                        deg25 = 1500;

                                    }
                                    conn.con.Close();
                                    if (deg25 == 1500)
                                    {
                                        deg25 = 888;
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();
                                        string sqlSec772 = "select degree1.no_sub from degree1 where degree1.no_stud=" + deg4 + " and degree1.no_sub=" + subcont1 + "   ";


                                        SqlCommand cmd772 = new SqlCommand(sqlSec772, conn.con);

                                        SqlDataReader drr772 = cmd772.ExecuteReader();
                                        contx6 = 989;
                                        while (drr772.Read())
                                        {


                                            contx6 = 55;

                                        }
                                        conn.con.Close();
                                        if (contx6 == 989)
                                        {


                                            conn.con.Open();


                                            string sql89 = ("INSERT INTO degree1 VALUES(@no_sub,@no_stud,@deg_final,@acont)");
                                            SqlCommand Command89 = new SqlCommand(sql89, conn.con);
                                            Command89.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont1;
                                            Command89.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                            Command89.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = 0;
                                            Command89.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";


                                            Command89.ExecuteNonQuery();
                                            Command89.Parameters.Clear();

                                            conn.con.Close();
                                            conn.con.Open();

                                            string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                            SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                            Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                            Command5.ExecuteNonQuery();
                                            Command5.Parameters.Clear();


                                            conn.con.Close();


                                        }
                                    }
                                }
                                subcont1 = 0;
                                for (int zzz = 1; zzz <= zzzz1; zzz++)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);

                                    }
                                    conn.con.Close();

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();


                                    string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                    Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                    Command27.ExecuteNonQuery();
                                    Command27.Parameters.Clear();


                                    conn.con.Close();
                                }




                            }



                            else if (deg8 % 2 == 1)
                            {

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();

                                string sql14 = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze,@mq)");
                                SqlCommand Command1 = new SqlCommand(sql14, conn.con);
                                Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = Secparent_6;
                                Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Secparent_4;
                                Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = Secparent_3;
                                Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = deg2;
                                Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = deg9;
                                Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                                Command1.Parameters.AddWithValue("@mq", SqlDbType.Int).Value = 0;
                                Command1.ExecuteNonQuery();
                                Command1.Parameters.Clear();

                                //save = 1;
                                conn.con.Close();

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();
                                conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                                conn.ds = new DataSet();
                                conn.da.Fill(conn.ds);
                                conn.do1 = conn.ds.Tables[0].Rows[0];
                                int zz = Convert.ToInt32(conn.do1[0]);
                                //IDENTF = Convert.ToString(z + 1);
                                conn.con.Close();
                                for (int iz = 1; iz <= zz; iz++)
                                {


                                    string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                    SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr30 = cmd30.ExecuteReader();
                                    //////////////


                                    while (drr30.Read())
                                    {

                                        subcont = drr30.GetInt32(0);

                                        deg7 = 2;

                                    }
                                    conn.con.Close();



                                    if (deg7 == 2)
                                    {

                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();

                                        conn.da = new SqlDataAdapter("select count(degree.deg_final) from stud_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud and  degree.deg_final<" + 50 + " and stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " "
                                               + " ", conn.con);
                                        conn.ds = new DataSet();
                                        conn.da.Fill(conn.ds);
                                        conn.do1 = conn.ds.Tables[0].Rows[0];
                                        int zzzz1 = Convert.ToInt32(conn.do1[0]);
                                        //IDENTF = Convert.ToString(z + 1);
                                        conn.con.Close();
                                        for (int iiz = 1; iiz <= zzzz1; iiz++)
                                        {

                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            string sqlSec39 = "select degree.no_sub from subject_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_sub=subject_sec.no_sub and  degree.deg_final<" + 50 + " and subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                            conn.con.Open();
                                            SqlDataReader drr39 = cmd39.ExecuteReader();
                                            //////////////


                                            while (drr39.Read())
                                            {

                                                subcont1 = drr39.GetInt32(0);
                                                deg25 = 1500;

                                            }
                                            conn.con.Close();
                                            if (deg25 == 1500)
                                            {
                                                deg25 = 888;
                                                if (conn.con.State == ConnectionState.Open)
                                                {
                                                    conn.con.Close();
                                                }
                                                conn.con.Open();
                                                string sqlSec772 = "select degree1.no_sub from degree1 where degree1.no_stud=" + deg4 + " and degree1.no_sub=" + subcont1 + "   ";


                                                SqlCommand cmd772 = new SqlCommand(sqlSec772, conn.con);

                                                SqlDataReader drr772 = cmd772.ExecuteReader();
                                                contx6 = 989;
                                                while (drr772.Read())
                                                {


                                                    contx6 = 55;

                                                }
                                                conn.con.Close();
                                                if (contx6 == 989)
                                                {


                                                    conn.con.Open();


                                                    string sql89 = ("INSERT INTO degree1 VALUES(@no_sub,@no_stud,@deg_final,@acont)");
                                                    SqlCommand Command89 = new SqlCommand(sql89, conn.con);
                                                    Command89.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont1;
                                                    Command89.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                                    Command89.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = 0;
                                                    Command89.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";


                                                    Command89.ExecuteNonQuery();
                                                    Command89.Parameters.Clear();

                                                    conn.con.Close();
                                                    conn.con.Open();

                                                    string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                                    SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                                    Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                                    Command5.ExecuteNonQuery();
                                                    Command5.Parameters.Clear();


                                                    conn.con.Close();


                                                }
                                            }
                                        }
                                        subcont1 = 0;
                                        for (int zzz = 1; zzz <= zz; zzz++)
                                        {
                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                            conn.con.Open();
                                            SqlDataReader drr39 = cmd39.ExecuteReader();
                                            //////////////


                                            while (drr39.Read())
                                            {

                                                subcont1 = drr39.GetInt32(0);

                                            }
                                            conn.con.Close();

                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            conn.con.Open();


                                            string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                            SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                            Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                            Command27.ExecuteNonQuery();
                                            Command27.Parameters.Clear();


                                            conn.con.Close();
                                        }
                                        conn.con.Open();

                                        deg7 = 1;
                                        string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@acont,@rating)");
                                        SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                        Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                        Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                        Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";
                                        Command3.Parameters.AddWithValue("@rating", SqlDbType.Bit).Value = " ";

                                        Command3.ExecuteNonQuery();
                                        Command3.Parameters.Clear();

                                        conn.con.Close();

                                        conn.con.Open();

                                        string sql45 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command45 = new SqlCommand(sql45, conn.con);
                                        Command45.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                        Command45.ExecuteNonQuery();
                                        Command45.Parameters.Clear();


                                        conn.con.Close();
                                    }

                                }
                                for (int zzz = 1; zzz <= zz; zzz++)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);

                                    }
                                    conn.con.Close();

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();


                                    string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                    Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                    Command27.ExecuteNonQuery();
                                    Command27.Parameters.Clear();


                                    conn.con.Close();
                                }


                            }

                        }
                        else
                        {
                            MessageBox.Show("لايمكن الترحيل لقد تم ترحيل الطلاب الفصل سابقا");

                            i = 1900;
                            z = 0;
                        }
                        contx1 = 1;
                        ترحيلطلابالفصلToolStripMenuItem.Enabled = false;

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }

                        conn.con.Open();
                        string sql471 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command471 = new SqlCommand(sql471, conn.con);
                        Command471.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                        Command471.ExecuteNonQuery();
                        Command471.Parameters.Clear();


                        conn.con.Close();

                        deg4 = 0;
                        //deg9=0;
                        deg4 = 0;

                        contx1 = 1;
                        //ترحيلطلابالفصلToolStripMenuItem.Enabled = false;
                    }
                    for (int ii = 1; ii <= z; ii++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                        SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                        conn.con.Open();
                        SqlDataReader drr111 = cmd111.ExecuteReader();
                        //////////////


                        while (drr111.Read())
                        {
                            deg4 = drr111.GetInt32(0);
                            deg9 = drr111.GetString(1);
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        if (deg4 != 0)
                        {

                            string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                            Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                            Command112.ExecuteNonQuery();
                            Command112.Parameters.Clear();
                        }

                        conn.con.Close();

                    }
                    if (deg31 == z)
                    { MessageBox.Show(" تم ترحيل الطلاب ");
                    ترحيلطلابالفصلToolStripMenuItem.Enabled = false;
                    }

                }
                else
                { MessageBox.Show("لايمكن ترحيل الطلاب  لعدم نهيئة فصل دراسي جديد"); }

            }
            else
            { MessageBox.Show("" + ("غلط...؟") + "" + "  اعتمد درجات الطلاب لهاذا الفصل أولا"); }




        }

        private void ترحيلToolStripMenuItem_Click(object sender, EventArgs e)
        {


            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();
            //////  VALUES(@no_stud,@degree_hoar,@rating,@

            string sqlSec00 = "SELECT sec_class FROM degree2 WHERE sec_class=" + Secparent_2 + "";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd00 = new SqlCommand(sqlSec00, conn.con);
            conn.con.Open();
            SqlDataReader drr00 = cmd00.ExecuteReader();


            while (drr00.Read())
            {
                deg16 = 3;

            }
            if (deg16 == 3)
            {




                ///
                conn.con.Close();

                //////

                string sqlSec11 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + "  ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd11 = new SqlCommand(sqlSec11, conn.con);
                conn.con.Open();
                SqlDataReader drr11 = cmd11.ExecuteReader();

                deg3 = 939;
                contx7 = 1;
                while (drr11.Read())
                {
                    if (contx3 == Secparent_2)
                    {
                        contx7 = 6;
                        contx3 = 939;
                    }
                    if (contx7 == 6)
                    {
                        deg2 = drr11.GetInt32(0);
                        contx7 = 1;
                    }
                    if (contx7 == 1)
                    {
                        contx3 = drr11.GetInt32(0);
                    }



                }

                contx3 = 0;
                ///
                conn.con.Close();


                ///////



                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    Secparent_3 = drr1.GetInt32(0);
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    Secparent_4 = drr2.GetInt32(0);
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    Secparent_6 = drr4.GetInt32(0);

                }
                //////

                /////////////////////////////////////
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }

                string sqlSec31 = "SELECT class2.date1,class2.count_subject,class2.no_class FROM class,class2 WHERE class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd31 = new SqlCommand(sqlSec31, conn.con);
                conn.con.Open();
                SqlDataReader drr31 = cmd31.ExecuteReader();


                while (drr31.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);
                    deg8 = drr31.GetInt32(2);
                    count_subject = drr31.GetInt32(1);
                }


                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                conn.ds = new DataSet();
                conn.da.Fill(conn.ds);
                conn.do1 = conn.ds.Tables[0].Rows[0];
                int z = Convert.ToInt32(conn.do1[0]);
                //IDENTF = Convert.ToString(z + 1);
                conn.con.Close();

                for (int i = 1; i <= z; i++)
                {
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                    SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                    conn.con.Open();
                    SqlDataReader drr10 = cmd10.ExecuteReader();
                    //////////////


                    while (drr10.Read())
                    {
                        deg4 = drr10.GetInt32(0);
                        deg9 = drr10.GetString(1);
                    }
                    conn.con.Close();

                    string sqlSec120 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.no_stud=" + deg4 + " and stud_sec.sec_class=" + deg2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                    SqlCommand cmd120 = new SqlCommand(sqlSec120, conn.con);
                    conn.con.Open();
                    SqlDataReader drr120 = cmd120.ExecuteReader();
                    //////////////


                    while (drr120.Read())
                    {
                        deg26 = drr120.GetInt32(0);


                    }
                    conn.con.Close();

                    if (deg26 != deg4)
                    {


                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }


                        string sqlSec12 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                       + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                       + " ";
                        SqlCommand cmd12 = new SqlCommand(sqlSec12, conn.con);
                        conn.con.Open();
                        SqlDataReader drr12 = cmd12.ExecuteReader();
                        //////////////

                        // deg7 = deg4;
                        while (drr12.Read())
                        {
                            deg5 = drr12.GetInt32(0);



                        }

                        if (deg8 % 2 == 0)
                        {

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }


                            string sqlSec78 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " ";
                            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                            SqlCommand cmd78 = new SqlCommand(sqlSec78, conn.con);
                            conn.con.Open();
                            SqlDataReader drr78 = cmd78.ExecuteReader();
                            deg21 = 9999;
                            deg23 = 9999;
                            while (drr78.Read())
                            {
                                deg22 = drr78.GetString(1);
                                if (deg22 == NodeName)
                                {
                                    //deg21 = drr10.GetInt32(0);
                                    //deg9 = drr10.GetString(1);
                                    // deg2 = drr11.GetInt32(0);
                                    deg23 = 11;
                                }
                                if (deg23 == 9999)
                                { deg21 = drr78.GetInt32(0); }
                            }
                            ///
                            conn.con.Close();
                            if (deg21 != 9999)
                            {
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();

                                string sqlSec77 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + deg21 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                               + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                               + " ";
                                SqlCommand cmd77 = new SqlCommand(sqlSec77, conn.con);

                                SqlDataReader drr77 = cmd77.ExecuteReader();

                                while (drr77.Read())
                                {
                                    deg24 = drr77.GetInt32(0);

                                    deg5 = deg5 + deg24;

                                }
                                conn.con.Close();

                            }
                            if (deg5 < count_subject || count_subject == 0)
                            {

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();

                                string sql14 = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze,@mq)");
                                SqlCommand Command1 = new SqlCommand(sql14, conn.con);
                                Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = Secparent_6;
                                Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Secparent_4;
                                Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = Secparent_3;
                                Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = deg2;
                                Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = deg9;
                                Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                                Command1.Parameters.AddWithValue("@mq", SqlDbType.Int).Value = 0;
                                Command1.ExecuteNonQuery();
                                Command1.Parameters.Clear();

                                //save = 1;
                                conn.con.Close();

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();
                                conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                                conn.ds = new DataSet();
                                conn.da.Fill(conn.ds);
                                conn.do1 = conn.ds.Tables[0].Rows[0];
                                int zz = Convert.ToInt32(conn.do1[0]);
                                //IDENTF = Convert.ToString(z + 1);
                                conn.con.Close();
                                for (int iz = 1; iz <= zz; iz++)
                                {


                                    string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                    SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr30 = cmd30.ExecuteReader();
                                    //////////////


                                    while (drr30.Read())
                                    {

                                        subcont = drr30.GetInt32(0);

                                        deg7 = 2;

                                    }
                                    conn.con.Close();



                                    if (deg7 == 2)
                                    {



                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();

                                        conn.da = new SqlDataAdapter("select count(degree.deg_final) from stud_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud and  degree.deg_final<" + 50 + " and stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " "
                                               + " ", conn.con);
                                        conn.ds = new DataSet();
                                        conn.da.Fill(conn.ds);
                                        conn.do1 = conn.ds.Tables[0].Rows[0];
                                        int zzzz1 = Convert.ToInt32(conn.do1[0]);
                                        //IDENTF = Convert.ToString(z + 1);
                                        conn.con.Close();
                                        for (int iiz = 1; iiz <= zzzz1; iiz++)
                                        {

                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            string sqlSec39 = "select degree.no_sub from subject_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_sub=subject_sec.no_sub and  degree.deg_final<" + 50 + " and subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                            conn.con.Open();
                                            SqlDataReader drr39 = cmd39.ExecuteReader();
                                            //////////////


                                            while (drr39.Read())
                                            {

                                                subcont1 = drr39.GetInt32(0);
                                                deg25 = 1500;

                                            }
                                            conn.con.Close();
                                            if (deg25 == 1500)
                                            {
                                                deg25 = 888;
                                                if (conn.con.State == ConnectionState.Open)
                                                {
                                                    conn.con.Close();
                                                }
                                                conn.con.Open();
                                                string sqlSec772 = "select degree1.no_sub from degree1 where degree1.no_stud=" + deg4 + " and degree1.no_sub=" + subcont1 + "   ";


                                                SqlCommand cmd772 = new SqlCommand(sqlSec772, conn.con);

                                                SqlDataReader drr772 = cmd772.ExecuteReader();
                                                contx6 = 989;
                                                while (drr772.Read())
                                                {


                                                    contx6 = 55;

                                                }
                                                conn.con.Close();
                                                if (contx6 == 989)
                                                {


                                                    conn.con.Open();


                                                    string sql89 = ("INSERT INTO degree1 VALUES(@no_sub,@no_stud,@deg_final,@acont)");
                                                    SqlCommand Command89 = new SqlCommand(sql89, conn.con);
                                                    Command89.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont1;
                                                    Command89.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                                    Command89.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = "";
                                                    Command89.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";


                                                    Command89.ExecuteNonQuery();
                                                    Command89.Parameters.Clear();

                                                    conn.con.Close();
                                                    conn.con.Open();

                                                    string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                                    SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                                    Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                                    Command5.ExecuteNonQuery();
                                                    Command5.Parameters.Clear();


                                                    conn.con.Close();


                                                }
                                            }
                                        }
                                        subcont1 = 0;
                                        for (int zzz = 1; zzz <= zz; zzz++)
                                        {
                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                            conn.con.Open();
                                            SqlDataReader drr39 = cmd39.ExecuteReader();
                                            //////////////


                                            while (drr39.Read())
                                            {

                                                subcont1 = drr39.GetInt32(0);

                                            }
                                            conn.con.Close();

                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            conn.con.Open();


                                            string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                            SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                            Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                            Command27.ExecuteNonQuery();
                                            Command27.Parameters.Clear();


                                            conn.con.Close();
                                        }
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();

                                        deg7 = 1;
                                        string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@acont,@rating)");
                                        SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                        Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                        Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                        Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";
                                        Command3.Parameters.AddWithValue("@rating", SqlDbType.Bit).Value = " ";

                                        Command3.ExecuteNonQuery();
                                        Command3.Parameters.Clear();

                                        conn.con.Close();
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();


                                        string sql499 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command599 = new SqlCommand(sql499, conn.con);
                                        Command599.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                        Command599.ExecuteNonQuery();
                                        Command599.Parameters.Clear();


                                        conn.con.Close();






                                    }

                                }
                                for (int zzz = 1; zzz <= zz; zzz++)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);

                                    }
                                    conn.con.Close();

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();


                                    string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                    Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                    Command27.ExecuteNonQuery();
                                    Command27.Parameters.Clear();


                                    conn.con.Close();
                                }

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }

                                conn.con.Open();
                                string sql47 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command47 = new SqlCommand(sql47, conn.con);
                                Command47.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                                Command47.ExecuteNonQuery();
                                Command47.Parameters.Clear();


                                conn.con.Close();
                            }



                        }



                        else if (deg8 % 2 == 1)
                        {

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();

                            string sql14 = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze)");
                            SqlCommand Command1 = new SqlCommand(sql14, conn.con);
                            Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                            Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = Secparent_6;
                            Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Secparent_4;
                            Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = Secparent_3;
                            Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = deg2;
                            Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = deg9;
                            Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                            Command1.ExecuteNonQuery();
                            Command1.Parameters.Clear();

                            //save = 1;
                            conn.con.Close();

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                            conn.ds = new DataSet();
                            conn.da.Fill(conn.ds);
                            conn.do1 = conn.ds.Tables[0].Rows[0];
                            int zz = Convert.ToInt32(conn.do1[0]);
                            //IDENTF = Convert.ToString(z + 1);
                            conn.con.Close();
                            for (int iz = 1; iz <= zz; iz++)
                            {


                                string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                conn.con.Open();
                                SqlDataReader drr30 = cmd30.ExecuteReader();
                                //////////////


                                while (drr30.Read())
                                {

                                    subcont = drr30.GetInt32(0);

                                    deg7 = 2;

                                }
                                conn.con.Close();



                                if (deg7 == 2)
                                {

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();

                                    conn.da = new SqlDataAdapter("select count(degree.deg_final) from stud_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud and  degree.deg_final<" + 50 + " and stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " "
                                           + " ", conn.con);
                                    conn.ds = new DataSet();
                                    conn.da.Fill(conn.ds);
                                    conn.do1 = conn.ds.Tables[0].Rows[0];
                                    int zzzz1 = Convert.ToInt32(conn.do1[0]);
                                    //IDENTF = Convert.ToString(z + 1);
                                    conn.con.Close();
                                    for (int iiz = 1; iiz <= zzzz1; iiz++)
                                    {

                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        string sqlSec39 = "select degree.no_sub from subject_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_sub=subject_sec.no_sub and  degree.deg_final<" + 50 + " and subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                        SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                        conn.con.Open();
                                        SqlDataReader drr39 = cmd39.ExecuteReader();
                                        //////////////


                                        while (drr39.Read())
                                        {

                                            subcont1 = drr39.GetInt32(0);
                                            deg25 = 1500;

                                        }
                                        conn.con.Close();
                                        if (deg25 == 1500)
                                        {
                                            deg25 = 888;
                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            conn.con.Open();
                                            string sqlSec772 = "select degree1.no_sub from degree1 where degree1.no_stud=" + deg4 + " and degree1.no_sub=" + subcont1 + "   ";


                                            SqlCommand cmd772 = new SqlCommand(sqlSec772, conn.con);

                                            SqlDataReader drr772 = cmd772.ExecuteReader();
                                            contx6 = 989;
                                            while (drr772.Read())
                                            {


                                                contx6 = 55;

                                            }
                                            conn.con.Close();
                                            if (contx6 == 989)
                                            {


                                                conn.con.Open();


                                                string sql89 = ("INSERT INTO degree1 VALUES(@no_sub,@no_stud,@deg_final,@acont)");
                                                SqlCommand Command89 = new SqlCommand(sql89, conn.con);
                                                Command89.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont1;
                                                Command89.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                                Command89.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = "";
                                                Command89.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";


                                                Command89.ExecuteNonQuery();
                                                Command89.Parameters.Clear();

                                                conn.con.Close();
                                                conn.con.Open();

                                                string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                                SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                                Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                                Command5.ExecuteNonQuery();
                                                Command5.Parameters.Clear();


                                                conn.con.Close();


                                            }
                                        }
                                    }
                                    subcont1 = 0;
                                    for (int zzz = 1; zzz <= zz; zzz++)
                                    {
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                        SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                        conn.con.Open();
                                        SqlDataReader drr39 = cmd39.ExecuteReader();
                                        //////////////


                                        while (drr39.Read())
                                        {

                                            subcont1 = drr39.GetInt32(0);

                                        }
                                        conn.con.Close();

                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();


                                        string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                        Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                        Command27.ExecuteNonQuery();
                                        Command27.Parameters.Clear();


                                        conn.con.Close();
                                    }
                                    conn.con.Open();

                                    deg7 = 1;
                                    string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@acont,@rating)");
                                    SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                    Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                    Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                    Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = " ";
                                    Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = " ";
                                    Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = " ";
                                    Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = " ";
                                    Command3.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";
                                    Command3.Parameters.AddWithValue("@rating", SqlDbType.Bit).Value = " ";

                                    Command3.ExecuteNonQuery();
                                    Command3.Parameters.Clear();

                                    conn.con.Close();

                                    conn.con.Open();

                                    string sql45 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command45 = new SqlCommand(sql45, conn.con);
                                    Command45.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                    Command45.ExecuteNonQuery();
                                    Command45.Parameters.Clear();


                                    conn.con.Close();
                                }

                            }
                            for (int zzz = 1; zzz <= zz; zzz++)
                            {
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                conn.con.Open();
                                SqlDataReader drr39 = cmd39.ExecuteReader();
                                //////////////


                                while (drr39.Read())
                                {

                                    subcont1 = drr39.GetInt32(0);

                                }
                                conn.con.Close();

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();


                                string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                Command27.ExecuteNonQuery();
                                Command27.Parameters.Clear();


                                conn.con.Close();
                            }

                        }
                        // MessageBox.Show("لقد تم ترحيل الطلاب الفصل ");

                    }
                    else
                    {
                        MessageBox.Show("لايمكن الترحيل لقد تم ترحيل الطلاب الفصل سابقا");

                        i = 1900;
                        z = 0;
                    }


                    contx1 = 1;
                    ترحيلطلابالفصلToolStripMenuItem.Enabled = false;

                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    conn.con.Open();
                    string sql471 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                    SqlCommand Command471 = new SqlCommand(sql471, conn.con);
                    Command471.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                    Command471.ExecuteNonQuery();
                    Command471.Parameters.Clear();


                    conn.con.Close();
                    deg4 = 0;
                    //deg9=0;
                    deg4 = 0;


                }
                for (int ii = 1; ii <= z; ii++)
                {
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                    SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                    conn.con.Open();
                    SqlDataReader drr111 = cmd111.ExecuteReader();
                    //////////////


                    while (drr111.Read())
                    {
                        deg4 = drr111.GetInt32(0);
                        deg9 = drr111.GetString(1);
                    }
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    if (deg4 != 0)
                    {

                        string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                        Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                        Command112.ExecuteNonQuery();
                        Command112.Parameters.Clear();
                    }

                    conn.con.Close();

                }

            }
            else
            { MessageBox.Show("" + ("غلط...؟") + "" + "  اعتمد درجات الطلاب لهاذا الفصل أولا"); }




        }

        private void faTabStrip1_TabStripItemSelectionChanged_1(FarsiLibrary.Win.TabStripItemChangedEventArgs e)
        {

        }

        private void button53_Click(object sender, EventArgs e)
        {
            control_dept frs = new control_dept();
            connection conn = new connection();
            if (MessageBox.Show("هل تريد بالفعل اضافة قسم جديد?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql;
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                sql = ("INSERT INTO Sections([Sec_Name],[Sec_Parent],[Sec_Type]) VALUES ('" + frs.textBox2.Text + "','" + frs.textBox3.Text + "','" + frs.textBox4.Text + "')");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();


                sql = ("INSERT INTO cood([cood]) VALUES ('" + frs.textBox1.Text + "')");
                SqlCommand Command1 = new SqlCommand(sql, conn.con);
                Command1.ExecuteNonQuery();
                conn.con.Close();

                MessageBox.Show("تمت العملية بنجاح");

                treeView1.Nodes.Clear();

                str4();
            }
        }

        private void button30_Click(object sender, EventArgs e)
        {

        }

        private void اعتماددرجاتالطلابالفصلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
            deg16 = 44;

            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();
            //////
            //////
            string sqlSec022 = "SELECT sec_class FROM degree2 WHERE sec_class=" + Secparent_2 + "";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd022 = new SqlCommand(sqlSec022, conn.con);
            conn.con.Open();
            SqlDataReader drr022 = cmd022.ExecuteReader();
            deg16 = 5;

            while (drr022.Read())
            {
                deg16 = 3;

            }
            conn.con.Close();
            if (deg16 == 5)
            {


                string sqlSec11 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd11 = new SqlCommand(sqlSec11, conn.con);
                conn.con.Open();
                SqlDataReader drr11 = cmd11.ExecuteReader();

                deg3 = 1;
                while (drr11.Read())
                {

                    if (deg3 < 3)
                    {
                        deg2 = drr11.GetInt32(0);
                        deg3 = deg3 + 1;
                    }
                }
                ///
                conn.con.Close();


                ///////

                contx3 = 5;

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    Secparent_3 = drr1.GetInt32(0);
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    Secparent_4 = drr2.GetInt32(0);
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    Secparent_6 = drr4.GetInt32(0);

                }
                //////

                /////////////////////////////////////
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }

                string sqlSec31 = "SELECT class2.date1,class2.count_subject,class2.no_class FROM class,class2 WHERE class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd31 = new SqlCommand(sqlSec31, conn.con);
                conn.con.Open();
                SqlDataReader drr31 = cmd31.ExecuteReader();


                while (drr31.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);
                    deg8 = drr31.GetInt32(2);
                    count_subject = drr31.GetInt32(1);
                }

                ///////////////////////////////



                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                conn.ds = new DataSet();
                conn.da.Fill(conn.ds);
                conn.do1 = conn.ds.Tables[0].Rows[0];
                int z = Convert.ToInt32(conn.do1[0]);
                //IDENTF = Convert.ToString(z + 1);
                conn.con.Close();

                for (int i = 1; i <= z; i++)
                {
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                    SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                    conn.con.Open();
                    SqlDataReader drr10 = cmd10.ExecuteReader();
                    //////////////


                    while (drr10.Read())
                    {
                        deg4 = drr10.GetInt32(0);
                        deg9 = drr10.GetString(1);
                    }

                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    string sqlSec12 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                   + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                   + " ";
                    SqlCommand cmd12 = new SqlCommand(sqlSec12, conn.con);
                    conn.con.Open();
                    SqlDataReader drr12 = cmd12.ExecuteReader();
                    //////////////

                    // deg7 = deg4;
                    deg5 = 0;
                    while (drr12.Read())
                    {
                        deg5 = drr12.GetInt32(0);



                    }
                    if (deg5 < count_subject || count_subject == 0)
                    {



                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                        conn.ds = new DataSet();
                        conn.da.Fill(conn.ds);
                        conn.do1 = conn.ds.Tables[0].Rows[0];
                        zz = Convert.ToInt32(conn.do1[0]);
                        //IDENTF = Convert.ToString(z + 1);
                        conn.con.Close();
                        for (int iz = 1; iz <= zz; iz++)
                        {


                            string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                            SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                            conn.con.Open();
                            SqlDataReader drr30 = cmd30.ExecuteReader();
                            //////////////


                            while (drr30.Read())
                            {

                                subcont = drr30.GetInt32(0);

                                deg7 = 2;

                            }
                            conn.con.Close();




                            if (deg7 == 2)
                            {
                                string sqlSec33 = "SELECT deg_epoch_repeat,acont,rating FROM degree where no_sub=" + subcont + " and no_stud= " + deg4 + " ";

                                SqlCommand cmd33 = new SqlCommand(sqlSec33, conn.con);
                                conn.con.Open();
                                SqlDataReader drr33 = cmd33.ExecuteReader();
                                //////////////


                                while (drr33.Read())
                                {


                                    deg13 = Convert.ToInt32(drr33.GetString(0).ToString());
                                    //deg20 = drr33.GetString(2);
                                    contx3 = 33;
                                    deg18 = Convert.ToInt32(drr33.GetString(1).ToString());
                                    if (deg18 == 500)
                                    { deg19 = 500; }



                                }
                                conn.con.Close();


                                // conn.con.Close();
                                // conn.con.Open();
                                deg7 = 1;


                                conn.con.Open();

                                string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                Command5.ExecuteNonQuery();
                                Command5.Parameters.Clear();


                                conn.con.Close();
                            }

                        }

                    }
                    for (int zzz = 1; zzz <= zz; zzz++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                        SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                        conn.con.Open();
                        SqlDataReader drr39 = cmd39.ExecuteReader();
                        //////////////


                        while (drr39.Read())
                        {

                            subcont1 = drr39.GetInt32(0);

                        }
                        conn.con.Close();

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();


                        string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                        Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                        Command27.ExecuteNonQuery();
                        Command27.Parameters.Clear();


                        conn.con.Close();
                    }
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    conn.con.Open();
                    string sql47 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                    SqlCommand Command47 = new SqlCommand(sql47, conn.con);
                    Command47.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                    Command47.ExecuteNonQuery();
                    Command47.Parameters.Clear();


                    conn.con.Close();



                }

                deg4 = 0;
                //deg9=0;
                deg4 = 0;
                for (int i = 1; i <= z; i++)
                {
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                    SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                    conn.con.Open();
                    SqlDataReader drr111 = cmd111.ExecuteReader();
                    //////////////


                    while (drr111.Read())
                    {
                        deg4 = drr111.GetInt32(0);
                        deg9 = drr111.GetString(1);
                    }
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    if (deg4 != 0)
                    {

                        string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                        Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                        Command112.ExecuteNonQuery();
                        Command112.Parameters.Clear();
                    }

                    conn.con.Close();

                }
                if (deg19 == 500)
                { MessageBox.Show("لايمكن اعتماد درجات طلاب الفصل لعدم ادخال درجات بعض أو كل طلاب الفصل"); }
                else if (contx3 == 33)
                {


                    ////////
                    ///

                    deg4 = 0;
                    subcont1 = 0;
                    deg7 = 0;
                    deg5 = 0;
                    z = 0;
                    zz = 0;

                    //////////////////////////////








                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                    conn.ds = new DataSet();
                    conn.da.Fill(conn.ds);
                    conn.do1 = conn.ds.Tables[0].Rows[0];
                    z = Convert.ToInt32(conn.do1[0]);
                    //IDENTF = Convert.ToString(z + 1);
                    conn.con.Close();

                    for (int i = 1; i <= z; i++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                        conn.con.Open();
                        SqlDataReader drr10 = cmd10.ExecuteReader();
                        //////////////


                        while (drr10.Read())
                        {
                            deg4 = drr10.GetInt32(0);
                            deg9 = drr10.GetString(1);
                        }






                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                        conn.ds = new DataSet();
                        conn.da.Fill(conn.ds);
                        conn.do1 = conn.ds.Tables[0].Rows[0];
                        zz = Convert.ToInt32(conn.do1[0]);
                        //IDENTF = Convert.ToString(z + 1);
                        conn.con.Close();
                        deg33 = 0;
                        for (int iz = 1; iz <= zz; iz++)
                        {


                            string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                            SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                            conn.con.Open();
                            SqlDataReader drr30 = cmd30.ExecuteReader();
                            //////////////


                            while (drr30.Read())
                            {

                                subcont = drr30.GetInt32(0);

                                deg7 = 2;

                            }
                            conn.con.Close();




                            if (deg7 == 2)
                            {
                                string sqlSec33 = "SELECT deg_final,acont,rating FROM degree where no_sub=" + subcont + " and no_stud= " + deg4 + " ";

                                SqlCommand cmd33 = new SqlCommand(sqlSec33, conn.con);
                                conn.con.Open();
                                SqlDataReader drr33 = cmd33.ExecuteReader();
                                //////////////


                                while (drr33.Read())
                                {


                                    deg13 = Convert.ToInt32(drr33.GetString(0).ToString());
                                    //deg20 = drr33.GetString(2);

                                    deg18 = Convert.ToInt32(drr33.GetString(1).ToString());


                                    deg33 = deg33 + deg13;

                                }
                                conn.con.Close();

                                if (iz == zz)
                                {

                                    float aaaz;
                                    aaaz = float.Parse((deg33 / zz).ToString());


                                    if (aaaz >= 90)
                                    { deg15 = "ممتاز"; }
                                    else if ((aaaz >= 80) & (aaaz < 90))
                                    { deg15 = "جيدجدا"; }
                                    else if (aaaz >= 70 & aaaz < 80)
                                    { deg15 = "جيد"; }
                                    else if (aaaz >= 60 & aaaz < 70)
                                    { deg15 = "مقبول"; }
                                    else if (aaaz >= 50 & aaaz < 60)
                                    { deg15 = "ضعيف"; }
                                    else if (aaaz < 50)
                                    { deg15 = "راسب"; }
                                    conn.con.Open();


                                    string sql88 = ("INSERT INTO degree2 VALUES(@no_stud,@degree_hoar,@rating,@sec_class)");
                                    SqlCommand Command88 = new SqlCommand(sql88, conn.con);
                                    Command88.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                    Command88.Parameters.AddWithValue("@degree_hoar", SqlDbType.Float).Value = aaaz;
                                    Command88.Parameters.AddWithValue("@rating", SqlDbType.NVarChar).Value = deg15;
                                    Command88.Parameters.AddWithValue("@sec_class", SqlDbType.Int).Value = Secparent_2;

                                    Command88.ExecuteNonQuery();
                                    Command88.Parameters.Clear();

                                    conn.con.Close();
                                }


                                // conn.con.Close();
                                // conn.con.Open();
                                deg7 = 1;


                                conn.con.Open();

                                string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                Command5.ExecuteNonQuery();
                                Command5.Parameters.Clear();


                                conn.con.Close();


                            }

                        }
                        for (int zzz = 1; zzz <= zz; zzz++)
                        {
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                            conn.con.Open();
                            SqlDataReader drr39 = cmd39.ExecuteReader();
                            //////////////


                            while (drr39.Read())
                            {

                                subcont1 = drr39.GetInt32(0);

                            }
                            conn.con.Close();

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();


                            string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                            Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                            Command27.ExecuteNonQuery();
                            Command27.Parameters.Clear();


                            conn.con.Close();
                        }



                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }

                        conn.con.Open();
                        string sql471 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command471 = new SqlCommand(sql471, conn.con);
                        Command471.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                        Command471.ExecuteNonQuery();
                        Command471.Parameters.Clear();


                        conn.con.Close();

                    }
                    ////////
                    ///
                    deg4 = 0;
                    //deg9=0;
                    deg4 = 0;
                    for (int i = 1; i <= z; i++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                        SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                        conn.con.Open();
                        SqlDataReader drr111 = cmd111.ExecuteReader();
                        //////////////


                        while (drr111.Read())
                        {
                            deg4 = drr111.GetInt32(0);
                            deg9 = drr111.GetString(1);
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        if (deg4 != 0)
                        {

                            string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                            Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                            Command112.ExecuteNonQuery();
                            Command112.Parameters.Clear();
                        }

                        conn.con.Close();


                    }
                    ترحيلطلابالفصلToolStripMenuItem.Enabled = true;
                    MessageBox.Show("تم اعتماد درجات طلاب الفصل ");
                }
                else if (contx3 == 5)
                { MessageBox.Show("لايمكن اعتماد درجات طلاب الفصل لعدم ادخال درجات كل طلاب الفصل"); }
            }
            else
            { MessageBox.Show("" + ("غلط...؟") + "" + "   لقد تم اعتماد درجات الطلاب لهاذا الفصل "); }


        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void اعToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
            deg16 = 44;

            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();
            //////
            //////
            string sqlSec022 = "SELECT sec_class FROM degree2 WHERE sec_class=" + Secparent_2 + "";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd022 = new SqlCommand(sqlSec022, conn.con);
            conn.con.Open();
            SqlDataReader drr022 = cmd022.ExecuteReader();
            deg16 = 5;

            while (drr022.Read())
            {
                deg16 = 3;

            }
            conn.con.Close();
            if (deg16 == 5)
            {


                string sqlSec11 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd11 = new SqlCommand(sqlSec11, conn.con);
                conn.con.Open();
                SqlDataReader drr11 = cmd11.ExecuteReader();

                deg3 = 1;
                while (drr11.Read())
                {

                    if (deg3 < 3)
                    {
                        deg2 = drr11.GetInt32(0);
                        deg3 = deg3 + 1;
                    }
                }
                ///
                conn.con.Close();


                ///////

                contx3 = 5;

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    Secparent_3 = drr1.GetInt32(0);
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    Secparent_4 = drr2.GetInt32(0);
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    Secparent_6 = drr4.GetInt32(0);

                }
                //////

                /////////////////////////////////////
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }

                string sqlSec31 = "SELECT class2.date1,class2.count_subject,class2.no_class FROM class,class2 WHERE class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd31 = new SqlCommand(sqlSec31, conn.con);
                conn.con.Open();
                SqlDataReader drr31 = cmd31.ExecuteReader();


                while (drr31.Read())
                {
                    //Secparent_4 = drr2.GetInt32(0);
                    deg8 = drr31.GetInt32(2);
                    count_subject = drr31.GetInt32(1);
                }

                ///////////////////////////////



                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                conn.ds = new DataSet();
                conn.da.Fill(conn.ds);
                conn.do1 = conn.ds.Tables[0].Rows[0];
                int z = Convert.ToInt32(conn.do1[0]);
                //IDENTF = Convert.ToString(z + 1);
                conn.con.Close();

                for (int i = 1; i <= z; i++)
                {
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                    SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                    conn.con.Open();
                    SqlDataReader drr10 = cmd10.ExecuteReader();
                    //////////////


                    while (drr10.Read())
                    {
                        deg4 = drr10.GetInt32(0);
                        deg9 = drr10.GetString(1);
                    }

                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    string sqlSec12 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                   + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                   + " ";
                    SqlCommand cmd12 = new SqlCommand(sqlSec12, conn.con);
                    conn.con.Open();
                    SqlDataReader drr12 = cmd12.ExecuteReader();
                    //////////////

                    // deg7 = deg4;
                    deg5 = 0;
                    while (drr12.Read())
                    {
                        deg5 = drr12.GetInt32(0);



                    }
                    if (deg5 < count_subject || count_subject == 0)
                    {



                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                        conn.ds = new DataSet();
                        conn.da.Fill(conn.ds);
                        conn.do1 = conn.ds.Tables[0].Rows[0];
                        zz = Convert.ToInt32(conn.do1[0]);
                        //IDENTF = Convert.ToString(z + 1);
                        conn.con.Close();
                        for (int iz = 1; iz <= zz; iz++)
                        {


                            string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                            SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                            conn.con.Open();
                            SqlDataReader drr30 = cmd30.ExecuteReader();
                            //////////////


                            while (drr30.Read())
                            {

                                subcont = drr30.GetInt32(0);

                                deg7 = 2;

                            }
                            conn.con.Close();




                            if (deg7 == 2)
                            {
                                string sqlSec33 = "SELECT deg_final,acont,rating FROM degree where no_sub=" + subcont + " and no_stud= " + deg4 + " ";

                                SqlCommand cmd33 = new SqlCommand(sqlSec33, conn.con);
                                conn.con.Open();
                                SqlDataReader drr33 = cmd33.ExecuteReader();
                                //////////////


                                while (drr33.Read())
                                {


                                    deg13 = Convert.ToInt32(drr33.GetString(0).ToString());
                                    //deg20 = drr33.GetString(2);
                                    contx3 = 33;
                                    deg18 = Convert.ToInt32(drr33.GetString(1).ToString());
                                    if (deg18 == 500)
                                    { deg19 = 500; }



                                }
                                conn.con.Close();


                                // conn.con.Close();
                                // conn.con.Open();
                                deg7 = 1;


                                conn.con.Open();

                                string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                Command5.ExecuteNonQuery();
                                Command5.Parameters.Clear();


                                conn.con.Close();
                            }

                        }

                    }
                    for (int zzz = 1; zzz <= zz; zzz++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                        SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                        conn.con.Open();
                        SqlDataReader drr39 = cmd39.ExecuteReader();
                        //////////////


                        while (drr39.Read())
                        {

                            subcont1 = drr39.GetInt32(0);

                        }
                        conn.con.Close();

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();


                        string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                        Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                        Command27.ExecuteNonQuery();
                        Command27.Parameters.Clear();


                        conn.con.Close();
                    }
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    conn.con.Open();
                    string sql47 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                    SqlCommand Command47 = new SqlCommand(sql47, conn.con);
                    Command47.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                    Command47.ExecuteNonQuery();
                    Command47.Parameters.Clear();


                    conn.con.Close();



                }

                deg4 = 0;
                //deg9=0;
                deg4 = 0;
                for (int i = 1; i <= z; i++)
                {
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                    SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                    conn.con.Open();
                    SqlDataReader drr111 = cmd111.ExecuteReader();
                    //////////////


                    while (drr111.Read())
                    {
                        deg4 = drr111.GetInt32(0);
                        deg9 = drr111.GetString(1);
                    }
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    if (deg4 != 0)
                    {

                        string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                        Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                        Command112.ExecuteNonQuery();
                        Command112.Parameters.Clear();
                    }

                    conn.con.Close();

                }
                if (deg19 == 500)
                { MessageBox.Show("لايمكن اعتماد درجات طلاب الفصل لعدم ادخال درجات بعض أو كل طلاب الفصل"); }
                else if (contx3 == 33)
                {


                    ////////
                    ///

                    deg4 = 0;
                    subcont1 = 0;
                    deg7 = 0;
                    deg5 = 0;
                    z = 0;
                    zz = 0;

                    //////////////////////////////








                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                    conn.ds = new DataSet();
                    conn.da.Fill(conn.ds);
                    conn.do1 = conn.ds.Tables[0].Rows[0];
                    z = Convert.ToInt32(conn.do1[0]);
                    //IDENTF = Convert.ToString(z + 1);
                    conn.con.Close();

                    for (int i = 1; i <= z; i++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                        conn.con.Open();
                        SqlDataReader drr10 = cmd10.ExecuteReader();
                        //////////////


                        while (drr10.Read())
                        {
                            deg4 = drr10.GetInt32(0);
                            deg9 = drr10.GetString(1);
                        }






                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                        conn.ds = new DataSet();
                        conn.da.Fill(conn.ds);
                        conn.do1 = conn.ds.Tables[0].Rows[0];
                        zz = Convert.ToInt32(conn.do1[0]);
                        //IDENTF = Convert.ToString(z + 1);
                        conn.con.Close();
                        deg33 = 0;
                        for (int iz = 1; iz <= zz; iz++)
                        {


                            string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                            SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                            conn.con.Open();
                            SqlDataReader drr30 = cmd30.ExecuteReader();
                            //////////////


                            while (drr30.Read())
                            {

                                subcont = drr30.GetInt32(0);

                                deg7 = 2;

                            }
                            conn.con.Close();




                            if (deg7 == 2)
                            {
                                string sqlSec33 = "SELECT deg_final,acont,rating FROM degree where no_sub=" + subcont + " and no_stud= " + deg4 + " ";

                                SqlCommand cmd33 = new SqlCommand(sqlSec33, conn.con);
                                conn.con.Open();
                                SqlDataReader drr33 = cmd33.ExecuteReader();
                                //////////////


                                while (drr33.Read())
                                {


                                    deg13 = Convert.ToInt32(drr33.GetString(0).ToString());
                                    //deg20 = drr33.GetString(2);

                                    deg18 = Convert.ToInt32(drr33.GetString(1).ToString());


                                    deg33 = deg33 + deg13;

                                }
                                conn.con.Close();

                                if (iz == zz)
                                {

                                    float aaaz;
                                    aaaz = float.Parse((deg33 / zz).ToString());


                                    if (aaaz >= 90)
                                    { deg15 = "ممتاز"; }
                                    else if ((aaaz >= 80) & (aaaz < 90))
                                    { deg15 = "جيدجدا"; }
                                    else if (aaaz >= 70 & aaaz < 80)
                                    { deg15 = "جيد"; }
                                    else if (aaaz >= 60 & aaaz < 70)
                                    { deg15 = "مقبول"; }
                                    else if (aaaz >= 50 & aaaz < 60)
                                    { deg15 = "ضعيف"; }
                                    else if (aaaz < 50)
                                    { deg15 = "راسب"; }
                                    conn.con.Open();


                                    string sql88 = ("INSERT INTO degree2 VALUES(@no_stud,@degree_hoar,@rating,@sec_class)");
                                    SqlCommand Command88 = new SqlCommand(sql88, conn.con);
                                    Command88.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                    Command88.Parameters.AddWithValue("@degree_hoar", SqlDbType.Float).Value = aaaz;
                                    Command88.Parameters.AddWithValue("@rating", SqlDbType.NVarChar).Value = deg15;
                                    Command88.Parameters.AddWithValue("@sec_class", SqlDbType.Int).Value = Secparent_2;

                                    Command88.ExecuteNonQuery();
                                    Command88.Parameters.Clear();

                                    conn.con.Close();
                                }


                                // conn.con.Close();
                                // conn.con.Open();
                                deg7 = 1;


                                conn.con.Open();

                                string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                Command5.ExecuteNonQuery();
                                Command5.Parameters.Clear();


                                conn.con.Close();


                            }

                        }
                        for (int zzz = 1; zzz <= zz; zzz++)
                        {
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                            conn.con.Open();
                            SqlDataReader drr39 = cmd39.ExecuteReader();
                            //////////////


                            while (drr39.Read())
                            {

                                subcont1 = drr39.GetInt32(0);

                            }
                            conn.con.Close();

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();


                            string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                            Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                            Command27.ExecuteNonQuery();
                            Command27.Parameters.Clear();


                            conn.con.Close();
                        }



                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }

                        conn.con.Open();
                        string sql471 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command471 = new SqlCommand(sql471, conn.con);
                        Command471.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                        Command471.ExecuteNonQuery();
                        Command471.Parameters.Clear();


                        conn.con.Close();

                    }
                    ////////
                    ///
                    deg4 = 0;
                    //deg9=0;
                    deg4 = 0;
                    for (int i = 1; i <= z; i++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                        SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                        conn.con.Open();
                        SqlDataReader drr111 = cmd111.ExecuteReader();
                        //////////////


                        while (drr111.Read())
                        {
                            deg4 = drr111.GetInt32(0);
                            deg9 = drr111.GetString(1);
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        if (deg4 != 0)
                        {

                            string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                            Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                            Command112.ExecuteNonQuery();
                            Command112.Parameters.Clear();
                        }

                        conn.con.Close();


                    }
                    ترحيلToolStripMenuItem.Visible = true;
                    MessageBox.Show("تم اعتماد درجات طلاب الفصل ");
                }
                else if (contx3 == 5)
                { MessageBox.Show("لايمكن اعتماد درجات طلاب الفصل لعدم ادخال درجات كل طلاب الفصل"); }
            }
            else
            { MessageBox.Show("" + ("غلط...؟") + "" + "   لقد تم اعتماد درجات الطلاب لهاذا الفصل "); }


        }

        private void عرضطلابأكتوبرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //لعرض الطلاب حسب الفصل
            connection conn = new connection();
            UserControl_show_data_student studshow = new UserControl_show_data_student();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                Secparent_3 = drr1.GetInt32(0);
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                Secparent_4 = drr2.GetInt32(0);
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                Secparent_6 = drr4.GetInt32(0);

            }
            //////
            //  stud4.textBox4.Text = Secparent_2.ToString();
            degree_agen dd = new degree_agen();
            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button31.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());

            try
            {


                faTabStripItem1.Controls.Clear();
                dd.textBox1.Text = Secparent_2.ToString();
                dd.textBox2.Text = Secparent_3.ToString();
                dd.textBox4.Text = Secparent_4.ToString();
                newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
                faTabStripItem1.Title = عرضطلابأكتوبرToolStripMenuItem.Text.ToString();
                faTabStripItem1.Controls.Add(dd);
                faTabStrip1.SelectedItem = faTabStripItem1;



                // update_student();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void اضافةToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // لاضافة طالب الى الفصل المحدد?///////
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            UserControl4_m_student stud4 = new UserControl4_m_student();

            faTabStripItem1.Controls.Clear();



            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());

            faTabStripItem1.Controls.Add(stud4);

            faTabStripItem1.Title = اضافةToolStripMenuItem1.Text;


            stud4.textBox3.Text = Secparent_2.ToString();
            //text3 for class
            stud4.textBox2.Text = Secparent_3.ToString();
            //text2 for nudge
            stud4.textBox1.Text = Secparent_4.ToString();
            //text1 for part
            stud4.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

            conn.con.Close();
        }

        private void ادارةموادالفصلللمقاصصToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }

            comboBox3.Text = NodeName;
            //////
            //stud4.textBox4.Text = Secparent_2.ToString();
            subject1 dd = new subject1();
            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            // button29.Visible = true;
            // faTabStripItem1.Controls.Clear();
            //JacksonSoft.CustomTabControl    tabControl2.TabPages.EnableCloseButtons = true;
            // newPage.ImageIndex=Convert.ToInt32(button9.Image);
            // tabControl2.TabPages.Add(newPage);
            // faTabStripItem1.Controls.Add(dd);
            // newPage.Size = ss.Size;
            faTabStripItem1.Controls.Clear();
            //dd.textBox2.Text = Secparent_3.ToString();
            dd.textBox6.Text = Secparent_3.ToString();
            faTabStripItem1.Title = ادارةموادالفصلللمقاصصToolStripMenuItem.Text;

            faTabStripItem1.Controls.Add(dd);
            // newPage.Controls.Add(dd);
            // stud4.textBox4.Text = Secparent_2.ToString();


            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            // faTabStrip1.SelectedTab = newPage;
        }

        private void button54_Click(object sender, EventArgs e)
        {

            us = 4;
            connection conn = new connection();

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + us1 + "' and  user_roll.no_roll=" + us + "", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {
                faTabStripItem1.Controls.Clear();
                UserControl_nudge_class ss = new UserControl_nudge_class();
                Button f = new Button();
                //TabPage newPage = new TabPage(button58.Text);
                // newPage.Width = Convert.ToInt32("200".ToString());
                // newPage.Height = Convert.ToInt32("696".ToString());

                faTabStripItem1.Title = "ادارة الفصول";

                faTabStripItem1.Controls.Add(ss);
                faTabStrip1.SelectedItem = faTabStripItem1;


            }
            else
            { MessageBox.Show("ليس لديك صلاحية ادارة الفصول"); }
         
            
            
           
        }

        private void faTabStrip1_TabStripItemClosing(FarsiLibrary.Win.TabStripItemClosingEventArgs e)
        {

        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            {
                if (groupBox22.Visible == false)
                    groupBox22.Visible = true;
                else
                { groupBox22.Visible = false; }

            }
            else
            {

            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }

            comboBox3.Text = NodeName;
            //////
            //stud4.textBox4.Text = Secparent_2.ToString();
            subject1 dd = new subject1();
            //  UserControl4_student ss = new UserControl4_student();
            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());
            // button29.Visible = true;
            // faTabStripItem1.Controls.Clear();
            //JacksonSoft.CustomTabControl    tabControl2.TabPages.EnableCloseButtons = true;
            // newPage.ImageIndex=Convert.ToInt32(button9.Image);
            // tabControl2.TabPages.Add(newPage);
            // faTabStripItem1.Controls.Add(dd);
            // newPage.Size = ss.Size;
            faTabStripItem1.Controls.Clear();
            //dd.textBox2.Text = Secparent_3.ToString();
            dd.textBox6.Text = Secparent_3.ToString();
            faTabStripItem1.Title = ادارةموادالفصلللمقاصصToolStripMenuItem.Text;

            faTabStripItem1.Controls.Add(dd);
            faTabStrip1.SelectedItem = faTabStripItem1;
            // newPage.Controls.Add(dd);
            // stud4.textBox4.Text = Secparent_2.ToString();


            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            // faTabStrip1.SelectedTab = newPage;
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {  // لاضافة طالب الى الفصل المحدد?///////
            connection conn = new connection();



            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                ///no_clas
                Secparent_2 = drr.GetInt32(0);
            }
            ///
            conn.con.Close();

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {
                //no_nudge
                Secparent_3 = drr1.GetInt32(0);
                //parnt_nudge
                Secparent_3_1 = drr1.GetInt32(2);
            }
            conn.con.Close();
            ///

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr2 = cmd2.ExecuteReader();


            while (drr2.Read())
            {
                //no_part
                Secparent_4 = drr2.GetInt32(0);
                //parnt_part
                Secparent_4_1 = drr2.GetInt32(2);
            }
            conn.con.Close();


            ////////////



            ////////////////////


            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr4 = cmd4.ExecuteReader();


            while (drr4.Read())
            {
                //no_dept
                Secparent_6 = drr4.GetInt32(0);
                //parnt_dept
                Secparent_6_1 = drr4.GetInt32(2);

            }
            conn.con.Close();


            /////////////////////

            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
            //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

            SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr5 = cmd5.ExecuteReader();


            while (drr5.Read())
            {

                //collage
                Secparent_7 = drr5.GetInt32(0);

            }
            //////

            UserControl4_m_student stud4 = new UserControl4_m_student();

            faTabStripItem1.Controls.Clear();



            Button f = new Button();
            TabPage newPage = new TabPage(button9.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());

            faTabStripItem1.Controls.Add(stud4);
            faTabStrip1.SelectedItem = faTabStripItem1;
            faTabStripItem1.Title = اضافةToolStripMenuItem1.Text;


            stud4.textBox3.Text = Secparent_2.ToString();
            //text3 for class
            stud4.textBox2.Text = Secparent_3.ToString();
            //text2 for nudge
            stud4.textBox1.Text = Secparent_4.ToString();
            //text1 for part
            stud4.textBox4.Text = Secparent_6.ToString();
            //text4 for dept      

            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());

            conn.con.Close();

        }

        private void frast_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (MessageBox.Show(" هل تريد إغلاق البرنامج  ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //{
            Application.Exit();
            //}
            // else
            //{



            //}
        }

        private void ادارةتخصصاتالقسمToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button39_Click(object sender, EventArgs e)
        {

        }

        private void button26_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void comboBox2_TextChanged(object sender, EventArgs e)
        {
            groupBox22.Visible = false;
        }

        private void comboBox2_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (Char)Keys.Enter)
            {


                UserControl_show_data_student usds = new UserControl_show_data_student();
                faTabStripItem1.Controls.Clear();
                TabPage ddd = new TabPage(button35.Text);

                faTabStripItem1.Controls.Clear();
                faTabStripItem1.Title = button47.Text;
                faTabStripItem1.Controls.Add(usds);
                faTabStrip1.SelectedItem = faTabStripItem1;
                connection conn = new connection();
                DataSet ds1 = new DataSet();

                BindingSource B = new BindingSource();
                SqlDataAdapter da1 = new SqlDataAdapter();
                if (radioButton1.Checked == true)
                {
                    da1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where  stud_sec.no_acadimek= '" + comboBox2.Text + "' and stud_sec.no_stud = student.no_stud  ", conn.con);

                    ds1 = new DataSet();
                    da1.Fill(ds1);
                    //size_data();
                    //B.DataSource = ds1.Tables[0];
                    usds.dataGridView1.DataSource = ds1.Tables[0];
                    usds.size_data();
                    // combo_search_stud.DisplayMember = "name_stud";
                }
                else if (radioButton2.Checked == true)
                {
                    da1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student where  phone= '" + comboBox2.Text + "'   ", conn.con);

                    ds1 = new DataSet();
                    da1.Fill(ds1);
                    //size_data();
                    //B.DataSource = ds1.Tables[0];
                    usds.dataGridView1.DataSource = ds1.Tables[0];
                    usds.size_data();

                }
                else if (radioButton3.Checked == true)
                {
                    da1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student where  name_stud like '" + comboBox2.Text + "%'   ", conn.con);

                    ds1 = new DataSet();
                    da1.Fill(ds1);
                    //size_data();
                    //B.DataSource = ds1.Tables[0];
                    usds.dataGridView1.DataSource = ds1.Tables[0];
                    usds.size_data();
                }


            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void faTabStripItem3_Changed(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            { groupBox22.Visible = true; }
            else if (checkBox4.Checked == false)
            { groupBox22.Visible = false; }
        }

        private void تعديلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            UserControl4_student stud4 = new UserControl4_student();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                Secparent_4 = drr1.GetInt32(2);
                Secparent_31 = drr1.GetInt32(0);

            }

            comboBox3.Text = NodeName;
            //////
            //stud4.textBox4.Text = Secparent_2.ToString();








            subject_ usds = new subject_();
            faTabStripItem1.Controls.Clear();
            TabPage ddd = new TabPage(button35.Text);

            faTabStripItem1.Controls.Clear();
            faTabStripItem1.Title = "ادارة المواد";
            usds.textBox6.Text = Secparent_3.ToString();
            faTabStripItem1.Controls.Add(usds);
            faTabStrip1.SelectedItem = faTabStripItem1;
        }

        private void button24_Click(object sender, EventArgs e)
        {

        }

        private void button71_Click(object sender, EventArgs e)
        {
            if (combo_search_stud.Text != "" & search_stud_name.Text != "")
            {
                update_student();
            }
            else
            {
                MessageBox.Show("يرجى تحديد اسم الطالب من مربع البحث");
            }
        }

        private void button58_Click_1(object sender, EventArgs e)
        {
            connection conn = new connection();
            if (combo_search_stud.Text != "")
            {
                crestal_sab_degree crestal = new crestal_sab_degree();
                CrystalReport_studs11 cr = new CrystalReport_studs11();
                // conn.da = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.sex as[الجنس],student.nati as[الجنسية],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.phone as[موبايل],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.avg_genral as[المعدل],student.avg_place as[صادرة],student.dvinity as[نوعها],student.dvinity_num as[رقمها],student.address as[العنوان],student.date_record as[تاريخ التسجيل] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);
                conn.da = new SqlDataAdapter("SELECT student.no_stud, student.name_stud, student.nati, student.sex, student.place_birth, student.datebirth, student.phone, student.qual, student.type_qual, student.avg_genral, student.avg_place, student.avg_date, student.dvinity, student.dvinity_num, student.address,student.date_record FROM student where student.no_stud=" + combo_search_stud.SelectedValue + " and student.name_stud='" + combo_search_stud.Text + "' ", conn.con);

                conn.ds = new DataSet();
                conn.da.Fill(conn.ds);
                cr.SetDataSource(conn.ds.Tables[0]);
                crestal.crystalReportViewer1.ReportSource = cr;



                crestal.ShowDialog();
            }
            else { MessageBox.Show("يرجى تحديد اسم الطالب من مربع البحث"); }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                checkBox2.Checked = false;


                radioButton4.Enabled = true;
                radioButton5.Enabled = true;
                radioButton4.Checked = true;
                search_stud_name.Text = "";
                combo_search_stud.Text = "";

            }
            else if (checkBox1.Checked == false)
            {
                radioButton4.Checked = false;
                radioButton5.Checked = false;
                radioButton4.Enabled = false;
                radioButton5.Enabled = false;
                search_stud_name.Text = "";
                combo_search_stud.Text = "";
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked == true)
            {
                search_stud_name.Text = "";
                combo_search_stud.Text = "";

            }
            else if (radioButton5.Checked == true)
            {
                search_stud_name.Text = "";
                combo_search_stud.Text = "";

            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton5.Checked == true)
            {
                search_stud_name.Text = "";
                combo_search_stud.Text = "";

            }
            else if (radioButton4.Checked == true)
            {
                search_stud_name.Text = "";
                combo_search_stud.Text = "";

            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                checkBox1.Checked = false;
                search_stud_name.Text = "";
                combo_search_stud.Text = "";



            }
            else if (checkBox2.Checked == false)
            {

                checkBox1.Checked = true;

            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        private void button69_Click(object sender, EventArgs e)
        {

        }

        private void button41_Click_1(object sender, EventArgs e)
        {

            if (trust_deg_class == 1)
            {
                connection conn = new connection();
                UserControl_show_data_student studshow = new UserControl_show_data_student();
                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();
                deg16 = 44;

                while (drr.Read())
                {
                    Secparent_2 = drr.GetInt32(0);
                }
                ///
                conn.con.Close();
                //////
                //////
                string sqlSec022 = "SELECT sec_class FROM degree2 WHERE sec_class=" + Secparent_2 + "";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd022 = new SqlCommand(sqlSec022, conn.con);
                conn.con.Open();
                SqlDataReader drr022 = cmd022.ExecuteReader();
                deg16 = 5;

                while (drr022.Read())
                {
                    deg16 = 3;

                }
                conn.con.Close();
                if (deg16 == 5)
                {


                    string sqlSec11 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd11 = new SqlCommand(sqlSec11, conn.con);
                    conn.con.Open();
                    SqlDataReader drr11 = cmd11.ExecuteReader();

                    deg3 = 1;
                    while (drr11.Read())
                    {

                        if (deg3 < 3)
                        {
                            deg2 = drr11.GetInt32(0);
                            deg3 = deg3 + 1;
                        }
                    }
                    ///
                    conn.con.Close();


                    ///////

                    contx3 = 5;

                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr1 = cmd1.ExecuteReader();


                    while (drr1.Read())
                    {
                        Secparent_3 = drr1.GetInt32(0);
                        Secparent_3_1 = drr1.GetInt32(2);
                    }
                    conn.con.Close();
                    ///

                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr2 = cmd2.ExecuteReader();


                    while (drr2.Read())
                    {
                        Secparent_4 = drr2.GetInt32(0);
                        Secparent_4_1 = drr2.GetInt32(2);
                    }
                    conn.con.Close();


                    ////////////



                    ////////////////////


                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr4 = cmd4.ExecuteReader();


                    while (drr4.Read())
                    {
                        Secparent_6 = drr4.GetInt32(0);

                    }
                    //////

                    /////////////////////////////////////
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    string sqlSec31 = "SELECT class2.date1,class2.count_subject,class2.no_class FROM class,class2 WHERE class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd31 = new SqlCommand(sqlSec31, conn.con);
                    conn.con.Open();
                    SqlDataReader drr31 = cmd31.ExecuteReader();


                    while (drr31.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);
                        deg8 = drr31.GetInt32(2);
                        count_subject = drr31.GetInt32(1);
                    }

                    ///////////////////////////////



                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                    conn.ds = new DataSet();
                    conn.da.Fill(conn.ds);
                    conn.do1 = conn.ds.Tables[0].Rows[0];
                    int z = Convert.ToInt32(conn.do1[0]);
                    //IDENTF = Convert.ToString(z + 1);
                    conn.con.Close();

                    for (int i = 1; i <= z; i++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                        conn.con.Open();
                        SqlDataReader drr10 = cmd10.ExecuteReader();
                        //////////////


                        while (drr10.Read())
                        {
                            deg4 = drr10.GetInt32(0);
                            deg9 = drr10.GetString(1);
                        }

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }

                        string sqlSec12 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                       + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                       + " ";
                        SqlCommand cmd12 = new SqlCommand(sqlSec12, conn.con);
                        conn.con.Open();
                        SqlDataReader drr12 = cmd12.ExecuteReader();
                        //////////////

                        // deg7 = deg4;
                        deg5 = 0;
                        while (drr12.Read())
                        {
                            deg5 = drr12.GetInt32(0);



                        }
                        if (deg5 < count_subject || count_subject == 0)
                        {



                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                            conn.ds = new DataSet();
                            conn.da.Fill(conn.ds);
                            conn.do1 = conn.ds.Tables[0].Rows[0];
                            zz = Convert.ToInt32(conn.do1[0]);
                            //IDENTF = Convert.ToString(z + 1);
                            conn.con.Close();
                            for (int iz = 1; iz <= zz; iz++)
                            {


                                string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                conn.con.Open();
                                SqlDataReader drr30 = cmd30.ExecuteReader();
                                //////////////


                                while (drr30.Read())
                                {

                                    subcont = drr30.GetInt32(0);

                                    deg7 = 2;

                                }
                                conn.con.Close();




                                if (deg7 == 2)
                                {
                                    string sqlSec33 = "SELECT deg_final,acont,rating FROM degree where no_sub=" + subcont + " and no_stud= " + deg4 + " ";

                                    SqlCommand cmd33 = new SqlCommand(sqlSec33, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr33 = cmd33.ExecuteReader();
                                    //////////////


                                    while (drr33.Read())
                                    {


                                        deg13 = Convert.ToInt32(drr33.GetString(0).ToString());
                                        //deg20 = drr33.GetString(2);
                                        contx3 = 33;
                                        deg18 = Convert.ToInt32(drr33.GetString(1).ToString());
                                        if (deg18 == 500)
                                        { deg19 = 500; }



                                    }
                                    conn.con.Close();


                                    // conn.con.Close();
                                    // conn.con.Open();
                                    deg7 = 1;


                                    conn.con.Open();

                                    string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                    Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                    Command5.ExecuteNonQuery();
                                    Command5.Parameters.Clear();


                                    conn.con.Close();
                                }

                            }

                        }
                        for (int zzz = 1; zzz <= zz; zzz++)
                        {
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                            conn.con.Open();
                            SqlDataReader drr39 = cmd39.ExecuteReader();
                            //////////////


                            while (drr39.Read())
                            {

                                subcont1 = drr39.GetInt32(0);

                            }
                            conn.con.Close();

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();


                            string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                            Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                            Command27.ExecuteNonQuery();
                            Command27.Parameters.Clear();


                            conn.con.Close();
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }

                        conn.con.Open();
                        string sql47 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command47 = new SqlCommand(sql47, conn.con);
                        Command47.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                        Command47.ExecuteNonQuery();
                        Command47.Parameters.Clear();


                        conn.con.Close();



                    }

                    deg4 = 0;
                    //deg9=0;
                    deg4 = 0;
                    for (int i = 1; i <= z; i++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                        SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                        conn.con.Open();
                        SqlDataReader drr111 = cmd111.ExecuteReader();
                        //////////////


                        while (drr111.Read())
                        {
                            deg4 = drr111.GetInt32(0);
                            deg9 = drr111.GetString(1);
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        if (deg4 != 0)
                        {

                            string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                            Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                            Command112.ExecuteNonQuery();
                            Command112.Parameters.Clear();
                        }

                        conn.con.Close();

                    }
                    if (deg19 == 500)
                    { MessageBox.Show("لايمكن اعتماد درجات طلاب الفصل لعدم ادخال درجات بعض أو كل طلاب الفصل"); }
                    else if (contx3 == 33)
                    {


                        ////////
                        ///

                        deg4 = 0;
                        subcont1 = 0;
                        deg7 = 0;
                        deg5 = 0;
                        z = 0;
                        zz = 0;

                        //////////////////////////////








                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " ", conn.con);
                        conn.ds = new DataSet();
                        conn.da.Fill(conn.ds);
                        conn.do1 = conn.ds.Tables[0].Rows[0];
                        z = Convert.ToInt32(conn.do1[0]);
                        //IDENTF = Convert.ToString(z + 1);
                        conn.con.Close();

                        for (int i = 1; i <= z; i++)
                        {
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                            SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                            conn.con.Open();
                            SqlDataReader drr10 = cmd10.ExecuteReader();
                            //////////////


                            while (drr10.Read())
                            {
                                deg4 = drr10.GetInt32(0);
                                deg9 = drr10.GetString(1);
                            }






                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                            conn.ds = new DataSet();
                            conn.da.Fill(conn.ds);
                            conn.do1 = conn.ds.Tables[0].Rows[0];
                            zz = Convert.ToInt32(conn.do1[0]);
                            //IDENTF = Convert.ToString(z + 1);
                            conn.con.Close();
                            deg33 = 0;
                            for (int iz = 1; iz <= zz; iz++)
                            {


                                string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                conn.con.Open();
                                SqlDataReader drr30 = cmd30.ExecuteReader();
                                //////////////


                                while (drr30.Read())
                                {

                                    subcont = drr30.GetInt32(0);

                                    deg7 = 2;

                                }
                                conn.con.Close();




                                if (deg7 == 2)
                                {
                                    string sqlSec33 = "SELECT deg_final,acont,rating FROM degree where no_sub=" + subcont + " and no_stud= " + deg4 + " ";

                                    SqlCommand cmd33 = new SqlCommand(sqlSec33, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr33 = cmd33.ExecuteReader();
                                    //////////////


                                    while (drr33.Read())
                                    {


                                        deg13 = Convert.ToInt32(drr33.GetString(0).ToString());
                                        //deg20 = drr33.GetString(2);

                                        deg18 = Convert.ToInt32(drr33.GetString(1).ToString());


                                        deg33 = deg33 + deg13;

                                    }
                                    conn.con.Close();

                                    if (iz == zz)
                                    {

                                        float aaaz;
                                        aaaz = float.Parse((deg33 / zz).ToString());


                                        if (aaaz >= 90)
                                        { deg15 = "ممتاز"; }
                                        else if ((aaaz >= 80) & (aaaz < 90))
                                        { deg15 = "جيدجدا"; }
                                        else if (aaaz >= 70 & aaaz < 80)
                                        { deg15 = "جيد"; }
                                        else if (aaaz >= 60 & aaaz < 70)
                                        { deg15 = "مقبول"; }
                                        else if (aaaz >= 50 & aaaz < 60)
                                        { deg15 = "ضعيف"; }
                                        else if (aaaz < 50)
                                        { deg15 = "راسب"; }
                                        conn.con.Open();


                                        string sql88 = ("INSERT INTO degree2 VALUES(@no_stud,@degree_hoar,@rating,@sec_class)");
                                        SqlCommand Command88 = new SqlCommand(sql88, conn.con);
                                        Command88.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                        Command88.Parameters.AddWithValue("@degree_hoar", SqlDbType.Float).Value = aaaz;
                                        Command88.Parameters.AddWithValue("@rating", SqlDbType.NVarChar).Value = deg15;
                                        Command88.Parameters.AddWithValue("@sec_class", SqlDbType.Int).Value = Secparent_2;

                                        Command88.ExecuteNonQuery();
                                        Command88.Parameters.Clear();

                                        conn.con.Close();
                                    }


                                    // conn.con.Close();
                                    // conn.con.Open();
                                    deg7 = 1;


                                    conn.con.Open();

                                    string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                    Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                    Command5.ExecuteNonQuery();
                                    Command5.Parameters.Clear();


                                    conn.con.Close();


                                }

                            }
                            for (int zzz = 1; zzz <= zz; zzz++)
                            {
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                conn.con.Open();
                                SqlDataReader drr39 = cmd39.ExecuteReader();
                                //////////////


                                while (drr39.Read())
                                {

                                    subcont1 = drr39.GetInt32(0);

                                }
                                conn.con.Close();

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();


                                string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                Command27.ExecuteNonQuery();
                                Command27.Parameters.Clear();


                                conn.con.Close();
                            }



                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }

                            conn.con.Open();
                            string sql471 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command471 = new SqlCommand(sql471, conn.con);
                            Command471.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                            Command471.ExecuteNonQuery();
                            Command471.Parameters.Clear();


                            conn.con.Close();

                        }
                        ////////
                        ///
                        deg4 = 0;
                        //deg9=0;
                        deg4 = 0;
                        for (int i = 1; i <= z; i++)
                        {
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                            SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                            conn.con.Open();
                            SqlDataReader drr111 = cmd111.ExecuteReader();
                            //////////////


                            while (drr111.Read())
                            {
                                deg4 = drr111.GetInt32(0);
                                deg9 = drr111.GetString(1);
                            }
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            if (deg4 != 0)
                            {

                                string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                                Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                                Command112.ExecuteNonQuery();
                                Command112.Parameters.Clear();
                            }

                            conn.con.Close();


                        }
                        //ترحيلToolStripMenuItem.Visible = true;
                        MessageBox.Show("تم اعتماد درجات طلاب الفصل ");
                    }
                    else if (contx3 == 5)
                    { MessageBox.Show("لايمكن اعتماد درجات طلاب الفصل لعدم ادخال درجات كل طلاب الفصل"); }
                }
                else
                { MessageBox.Show("" + ("غلط...؟") + "" + "   لقد تم اعتماد درجات الطلاب لهاذا الفصل "); }


            }
            else
            { MessageBox.Show("يرجى تحديد الفصل الدراسي في الدليل الاكاديمي لإعتماد درجات الفصل"); }
        
        }

        private void button37_Click_1(object sender, EventArgs e)
        {
            if (go_to_next_class == 1)
            {


                connection conn = new connection();
                UserControl_show_data_student studshow = new UserControl_show_data_student();
                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    Secparent_2 = drr.GetInt32(0);
                }
                ///
                conn.con.Close();
                //////  VALUES(@no_stud,@degree_hoar,@rating,@

                string sqlSec00 = "SELECT sec_class FROM degree2 WHERE sec_class=" + Secparent_2 + "";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd00 = new SqlCommand(sqlSec00, conn.con);
                conn.con.Open();
                SqlDataReader drr00 = cmd00.ExecuteReader();


                while (drr00.Read())
                {
                    deg16 = 3;

                }
                if (deg16 == 3)
                {




                    ///
                    conn.con.Close();

                    //////

                    string sqlSec11 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + "  ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd11 = new SqlCommand(sqlSec11, conn.con);
                    conn.con.Open();
                    SqlDataReader drr11 = cmd11.ExecuteReader();

                    deg3 = 939;
                    contx7 = 1;
                    while (drr11.Read())
                    {
                        if (contx3 == Secparent_2)
                        {
                            contx7 = 6;
                            contx3 = 939;
                        }
                        if (contx7 == 6)
                        {
                            deg2 = drr11.GetInt32(0);
                            contx7 = 1;
                        }
                        if (contx7 == 1)
                        {
                            contx3 = drr11.GetInt32(0);
                        }



                    }

                    contx3 = 0;
                    ///
                    conn.con.Close();


                    ///////



                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr1 = cmd1.ExecuteReader();


                    while (drr1.Read())
                    {
                        Secparent_3 = drr1.GetInt32(0);
                        Secparent_3_1 = drr1.GetInt32(2);
                    }
                    conn.con.Close();
                    ///

                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr2 = cmd2.ExecuteReader();


                    while (drr2.Read())
                    {
                        Secparent_4 = drr2.GetInt32(0);
                        Secparent_4_1 = drr2.GetInt32(2);
                    }
                    conn.con.Close();


                    ////////////



                    ////////////////////


                    sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr4 = cmd4.ExecuteReader();


                    while (drr4.Read())
                    {
                        Secparent_6 = drr4.GetInt32(0);

                    }
                    //////

                    /////////////////////////////////////
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }

                    string sqlSec31 = "SELECT class2.date1,class2.count_subject,class2.no_class FROM class,class2 WHERE class2.sec_class=" + Secparent_2 + " and class2.no_part=" + Secparent_4 + " and class2.no_nudge=" + Secparent_3 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd31 = new SqlCommand(sqlSec31, conn.con);
                    conn.con.Open();
                    SqlDataReader drr31 = cmd31.ExecuteReader();


                    while (drr31.Read())
                    {
                        //Secparent_4 = drr2.GetInt32(0);
                        deg8 = drr31.GetInt32(2);
                        count_subject = drr31.GetInt32(1);
                    }


                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    conn.da = new SqlDataAdapter("select count(no_stud) from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + "  ", conn.con);
                    conn.ds = new DataSet();
                    conn.da.Fill(conn.ds);
                    conn.do1 = conn.ds.Tables[0].Rows[0];
                    int z = Convert.ToInt32(conn.do1[0]);
                    //IDENTF = Convert.ToString(z + 1);
                    conn.con.Close();

                    for (int i = 1; i <= z; i++)
                    {
                        deg31 = i;
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec10 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                        conn.con.Open();
                        SqlDataReader drr10 = cmd10.ExecuteReader();
                        //////////////


                        while (drr10.Read())
                        {
                            deg4 = drr10.GetInt32(0);
                            deg9 = drr10.GetString(1);
                        }
                        conn.con.Close();

                        string sqlSec120 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.no_stud=" + deg4 + " and stud_sec.sec_class=" + deg2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + deg8 + " ";
                        SqlCommand cmd120 = new SqlCommand(sqlSec120, conn.con);
                        conn.con.Open();
                        SqlDataReader drr120 = cmd120.ExecuteReader();
                        //////////////


                        while (drr120.Read())
                        {
                            deg26 = drr120.GetInt32(0);


                        }
                        conn.con.Close();

                        if (deg26 != deg4)
                        {


                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }

                            string sqlSec12 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                           + "subject_sec.sec_class=" + Secparent_2 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=stud_sec.no_stud and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                           + " ";
                            SqlCommand cmd12 = new SqlCommand(sqlSec12, conn.con);
                            conn.con.Open();
                            SqlDataReader drr12 = cmd12.ExecuteReader();
                            //////////////

                            // deg7 = deg4;
                            while (drr12.Read())
                            {
                                deg5 = drr12.GetInt32(0);



                            }

                            if (deg8 % 2 == 0)
                            {

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }


                                string sqlSec78 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " ";
                                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                                SqlCommand cmd78 = new SqlCommand(sqlSec78, conn.con);
                                conn.con.Open();
                                SqlDataReader drr78 = cmd78.ExecuteReader();
                                deg21 = 9999;
                                deg23 = 9999;
                                while (drr78.Read())
                                {
                                    deg22 = drr78.GetString(1);
                                    if (deg22 == NodeName)
                                    {
                                        //deg21 = drr10.GetInt32(0);
                                        //deg9 = drr10.GetString(1);
                                        // deg2 = drr11.GetInt32(0);
                                        deg23 = 11;
                                    }
                                    if (deg23 == 9999)
                                    { deg21 = drr78.GetInt32(0); }
                                }
                                ///

                                conn.con.Close();
                                if (deg21 != 9999)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();

                                    string sqlSec77 = "select count(degree.no_sub) from stud_sec,degree,subject_sec where stud_sec.sec_class=" + deg21 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and "
                                   + "subject_sec.sec_class=" + deg21 + " and subject_sec.sec_nudg= " + Secparent_3 + " and subject_sec.sec_part =" + Secparent_4 + " and degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud  and degree.no_sub=subject_sec.no_sub and degree.deg_final<" + 50 + " "
                                   + " ";
                                    SqlCommand cmd77 = new SqlCommand(sqlSec77, conn.con);

                                    SqlDataReader drr77 = cmd77.ExecuteReader();

                                    while (drr77.Read())
                                    {
                                        deg24 = drr77.GetInt32(0);

                                        deg5 = deg5 + deg24;

                                    }
                                    conn.con.Close();

                                }
                                if (deg5 < count_subject || count_subject == 0)
                                {

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();

                                    string sql14 = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze,@mq)");
                                    SqlCommand Command1 = new SqlCommand(sql14, conn.con);
                                    Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                    Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = Secparent_6;
                                    Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Secparent_4;
                                    Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = Secparent_3;
                                    Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = deg2;
                                    Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = deg9;
                                    Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                                    Command1.Parameters.AddWithValue("@mq", SqlDbType.Int).Value = 0;
                                    Command1.ExecuteNonQuery();
                                    Command1.Parameters.Clear();

                                    //save = 1;
                                    conn.con.Close();
                                    conn.con.Open();
                                    conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                                    conn.ds = new DataSet();
                                    conn.da.Fill(conn.ds);
                                    conn.do1 = conn.ds.Tables[0].Rows[0];
                                    int zz = Convert.ToInt32(conn.do1[0]);
                                    //IDENTF = Convert.ToString(z + 1);
                                    conn.con.Close();
                                    for (int iz = 1; iz <= zz; iz++)
                                    {


                                        string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                        SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                        conn.con.Open();
                                        SqlDataReader drr30 = cmd30.ExecuteReader();
                                        //////////////


                                        while (drr30.Read())
                                        {

                                            subcont = drr30.GetInt32(0);

                                            deg7 = 2;

                                        }
                                        conn.con.Close();



                                        if (deg7 == 2)
                                        {






                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            conn.con.Open();

                                            deg7 = 1;
                                            string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@acont,@rating)");
                                            SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                            Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                            Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                            Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                            Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = " ";
                                            Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = " ";
                                            Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = " ";
                                            Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = " ";
                                            Command3.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";
                                            Command3.Parameters.AddWithValue("@rating", SqlDbType.Bit).Value = " ";

                                            Command3.ExecuteNonQuery();
                                            Command3.Parameters.Clear();

                                            conn.con.Close();






                                        }
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();


                                        string sql499 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command599 = new SqlCommand(sql499, conn.con);
                                        Command599.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                        Command599.ExecuteNonQuery();
                                        Command599.Parameters.Clear();


                                        conn.con.Close();

                                    }
                                    for (int zzz = 1; zzz <= zz; zzz++)
                                    {
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                        SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                        conn.con.Open();
                                        SqlDataReader drr39 = cmd39.ExecuteReader();
                                        //////////////


                                        while (drr39.Read())
                                        {

                                            subcont1 = drr39.GetInt32(0);

                                        }
                                        conn.con.Close();

                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();


                                        string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                        Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                        Command27.ExecuteNonQuery();
                                        Command27.Parameters.Clear();


                                        conn.con.Close();
                                    }


                                }
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();

                                conn.da = new SqlDataAdapter("select count(degree.deg_final) from stud_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud and  degree.deg_final<" + 50 + " and stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " "
                                       + " ", conn.con);
                                conn.ds = new DataSet();
                                conn.da.Fill(conn.ds);
                                conn.do1 = conn.ds.Tables[0].Rows[0];
                                int zzzz1 = Convert.ToInt32(conn.do1[0]);
                                //IDENTF = Convert.ToString(z + 1);
                                conn.con.Close();
                                for (int iiz = 1; iiz <= zzzz1; iiz++)
                                {

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "select degree.no_sub from subject_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_sub=subject_sec.no_sub and  degree.deg_final<" + 50 + " and subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);
                                        deg25 = 1500;

                                    }
                                    conn.con.Close();
                                    if (deg25 == 1500)
                                    {
                                        deg25 = 888;
                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();
                                        string sqlSec772 = "select degree1.no_sub from degree1 where degree1.no_stud=" + deg4 + " and degree1.no_sub=" + subcont1 + "   ";


                                        SqlCommand cmd772 = new SqlCommand(sqlSec772, conn.con);

                                        SqlDataReader drr772 = cmd772.ExecuteReader();
                                        contx6 = 989;
                                        while (drr772.Read())
                                        {


                                            contx6 = 55;

                                        }
                                        conn.con.Close();
                                        if (contx6 == 989)
                                        {


                                            conn.con.Open();


                                            string sql89 = ("INSERT INTO degree1 VALUES(@no_sub,@no_stud,@deg_final,@acont)");
                                            SqlCommand Command89 = new SqlCommand(sql89, conn.con);
                                            Command89.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont1;
                                            Command89.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                            Command89.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = "";
                                            Command89.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";


                                            Command89.ExecuteNonQuery();
                                            Command89.Parameters.Clear();

                                            conn.con.Close();
                                            conn.con.Open();

                                            string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                            SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                            Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                            Command5.ExecuteNonQuery();
                                            Command5.Parameters.Clear();


                                            conn.con.Close();


                                        }
                                    }
                                }
                                subcont1 = 0;
                                for (int zzz = 1; zzz <= zzzz1; zzz++)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);

                                    }
                                    conn.con.Close();

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();


                                    string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                    Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                    Command27.ExecuteNonQuery();
                                    Command27.Parameters.Clear();


                                    conn.con.Close();
                                }




                            }



                            else if (deg8 % 2 == 1)
                            {

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();

                                string sql14 = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze,@mq)");
                                SqlCommand Command1 = new SqlCommand(sql14, conn.con);
                                Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = Secparent_6;
                                Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Secparent_4;
                                Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = Secparent_3;
                                Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = deg2;
                                Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = deg9;
                                Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                                Command1.Parameters.AddWithValue("@mq", SqlDbType.Int).Value = 0;
                                Command1.ExecuteNonQuery();
                                Command1.Parameters.Clear();

                                //save = 1;
                                conn.con.Close();

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();
                                conn.da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' ", conn.con);
                                conn.ds = new DataSet();
                                conn.da.Fill(conn.ds);
                                conn.do1 = conn.ds.Tables[0].Rows[0];
                                int zz = Convert.ToInt32(conn.do1[0]);
                                //IDENTF = Convert.ToString(z + 1);
                                conn.con.Close();
                                for (int iz = 1; iz <= zz; iz++)
                                {


                                    string sqlSec30 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                    SqlCommand cmd30 = new SqlCommand(sqlSec30, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr30 = cmd30.ExecuteReader();
                                    //////////////


                                    while (drr30.Read())
                                    {

                                        subcont = drr30.GetInt32(0);

                                        deg7 = 2;

                                    }
                                    conn.con.Close();



                                    if (deg7 == 2)
                                    {

                                        if (conn.con.State == ConnectionState.Open)
                                        {
                                            conn.con.Close();
                                        }
                                        conn.con.Open();

                                        conn.da = new SqlDataAdapter("select count(degree.deg_final) from stud_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_stud=stud_sec.no_stud and  degree.deg_final<" + 50 + " and stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " "
                                               + " ", conn.con);
                                        conn.ds = new DataSet();
                                        conn.da.Fill(conn.ds);
                                        conn.do1 = conn.ds.Tables[0].Rows[0];
                                        int zzzz1 = Convert.ToInt32(conn.do1[0]);
                                        //IDENTF = Convert.ToString(z + 1);
                                        conn.con.Close();
                                        for (int iiz = 1; iiz <= zzzz1; iiz++)
                                        {

                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            string sqlSec39 = "select degree.no_sub from subject_sec,degree where  degree.no_stud=" + deg4 + " and degree.no_sub=subject_sec.no_sub and  degree.deg_final<" + 50 + " and subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                            conn.con.Open();
                                            SqlDataReader drr39 = cmd39.ExecuteReader();
                                            //////////////


                                            while (drr39.Read())
                                            {

                                                subcont1 = drr39.GetInt32(0);
                                                deg25 = 1500;

                                            }
                                            conn.con.Close();
                                            if (deg25 == 1500)
                                            {
                                                deg25 = 888;
                                                if (conn.con.State == ConnectionState.Open)
                                                {
                                                    conn.con.Close();
                                                }
                                                conn.con.Open();
                                                string sqlSec772 = "select degree1.no_sub from degree1 where degree1.no_stud=" + deg4 + " and degree1.no_sub=" + subcont1 + "   ";


                                                SqlCommand cmd772 = new SqlCommand(sqlSec772, conn.con);

                                                SqlDataReader drr772 = cmd772.ExecuteReader();
                                                contx6 = 989;
                                                while (drr772.Read())
                                                {


                                                    contx6 = 55;

                                                }
                                                conn.con.Close();
                                                if (contx6 == 989)
                                                {


                                                    conn.con.Open();


                                                    string sql89 = ("INSERT INTO degree1 VALUES(@no_sub,@no_stud,@deg_final,@acont)");
                                                    SqlCommand Command89 = new SqlCommand(sql89, conn.con);
                                                    Command89.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont1;
                                                    Command89.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                                    Command89.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = "";
                                                    Command89.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";


                                                    Command89.ExecuteNonQuery();
                                                    Command89.Parameters.Clear();

                                                    conn.con.Close();
                                                    conn.con.Open();

                                                    string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                                    SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                                    Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                                    Command5.ExecuteNonQuery();
                                                    Command5.Parameters.Clear();


                                                    conn.con.Close();


                                                }
                                            }
                                        }
                                        subcont1 = 0;
                                        for (int zzz = 1; zzz <= zz; zzz++)
                                        {
                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + Secparent_2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                            SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                            conn.con.Open();
                                            SqlDataReader drr39 = cmd39.ExecuteReader();
                                            //////////////


                                            while (drr39.Read())
                                            {

                                                subcont1 = drr39.GetInt32(0);

                                            }
                                            conn.con.Close();

                                            if (conn.con.State == ConnectionState.Open)
                                            {
                                                conn.con.Close();
                                            }
                                            conn.con.Open();


                                            string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                            SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                            Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                            Command27.ExecuteNonQuery();
                                            Command27.Parameters.Clear();


                                            conn.con.Close();
                                        }
                                        conn.con.Open();

                                        deg7 = 1;
                                        string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@acont,@rating)");
                                        SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                        Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                        Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = deg4;
                                        Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                        Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = " ";
                                        Command3.Parameters.AddWithValue("@acont", SqlDbType.NVarChar).Value = "500";
                                        Command3.Parameters.AddWithValue("@rating", SqlDbType.Bit).Value = " ";

                                        Command3.ExecuteNonQuery();
                                        Command3.Parameters.Clear();

                                        conn.con.Close();

                                        conn.con.Open();

                                        string sql45 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                        SqlCommand Command45 = new SqlCommand(sql45, conn.con);
                                        Command45.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                        Command45.ExecuteNonQuery();
                                        Command45.Parameters.Clear();


                                        conn.con.Close();
                                    }

                                }
                                for (int zzz = 1; zzz <= zz; zzz++)
                                {
                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    string sqlSec39 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + deg2.ToString() + "' and subject_sec.sec_nudg= '" + Secparent_3.ToString() + "' and subject_sec.sec_part ='" + Secparent_4.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                    SqlCommand cmd39 = new SqlCommand(sqlSec39, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr39 = cmd39.ExecuteReader();
                                    //////////////


                                    while (drr39.Read())
                                    {

                                        subcont1 = drr39.GetInt32(0);

                                    }
                                    conn.con.Close();

                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();


                                    string sql27 = "UPDATE subject_sec SET forme = @forme where subject_sec.no_sub=" + subcont1 + " and sec_class='" + deg2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                                    SqlCommand Command27 = new SqlCommand(sql27, conn.con);
                                    Command27.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                    Command27.ExecuteNonQuery();
                                    Command27.Parameters.Clear();


                                    conn.con.Close();
                                }


                            }

                        }
                        else
                        {
                            MessageBox.Show("لايمكن الترحيل لقد تم ترحيل الطلاب الفصل سابقا");

                            i = 1900;
                            z = 0;
                        }
                        contx1 = 1;
                        ترحيلطلابالفصلToolStripMenuItem.Enabled = false;

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }

                        conn.con.Open();
                        string sql471 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                        SqlCommand Command471 = new SqlCommand(sql471, conn.con);
                        Command471.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8 + 1);
                        Command471.ExecuteNonQuery();
                        Command471.Parameters.Clear();


                        conn.con.Close();

                        deg4 = 0;
                        //deg9=0;
                        deg4 = 0;

                        contx1 = 1;
                        //ترحيلطلابالفصلToolStripMenuItem.Enabled = false;
                    }
                    for (int ii = 1; ii <= z; ii++)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        string sqlSec111 = "select stud_sec.no_stud,stud_sec.no_acadimek from stud_sec where stud_sec.sec_class=" + Secparent_2 + " and stud_sec.sec_nudg= " + Secparent_3 + " and stud_sec.sec_part =" + Secparent_4 + " and stud_sec.ze =" + (deg8 + 1) + " ";
                        SqlCommand cmd111 = new SqlCommand(sqlSec111, conn.con);
                        conn.con.Open();
                        SqlDataReader drr111 = cmd111.ExecuteReader();
                        //////////////


                        while (drr111.Read())
                        {
                            deg4 = drr111.GetInt32(0);
                            deg9 = drr111.GetString(1);
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        if (deg4 != 0)
                        {

                            string sql112 = "UPDATE stud_sec SET ze = @ze where no_stud=" + deg4 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + Secparent_3.ToString() + "' and sec_part ='" + Secparent_4.ToString() + "' ";
                            SqlCommand Command112 = new SqlCommand(sql112, conn.con);
                            Command112.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = (deg8);
                            Command112.ExecuteNonQuery();
                            Command112.Parameters.Clear();
                        }

                        conn.con.Close();

                    }
                    if (deg31 == z)
                    { MessageBox.Show(" تم ترحيل الطلاب "); }

                }
                else
                { MessageBox.Show("" + ("غلط...؟") + "" + "  اعتمد درجات الطلاب لهاذا الفصل أولا"); }


            }
            else
            {
                MessageBox.Show("يرجى تحديد الفصل الدراسي من الدليل الاكاديمي اللذي تريد ترحيل الطلاب منه");
                ///////
            }
        }

        private void button61_Click_1(object sender, EventArgs e)
        {
            if (sb == 0)
            { MessageBox.Show("يرجى تحديد الفصل الدراسي في الدليل الاكاديمي لعرض المواد الخاصة به"); }

            else if (sb == 1)
            {

                treeView2.Nodes.Clear();
                connection conn = new connection();
                UserControl4_student stud4 = new UserControl4_student();

                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    deg34 = drr.GetInt32(2);
                    deg32 = drr.GetInt32(0);
                }
                conn.con.Close();
                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_2 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    Secparent_4 = drr1.GetInt32(2);
                    Secparent_31 = drr1.GetInt32(0);

                }

                comboBox3.Text = NodeName;
                //////

                degree ss = new degree();
                subject1 sss = new subject1();
                UserControl5 uc5 = new UserControl5();

                faTabStripItem1.Controls.Clear();
                ss.textBox2.Text = Secparent_3.ToString();
                sss.textBox6.Text = Secparent_3.ToString();
                faTabStripItem1.Controls.Add(uc5);


                faTabStrip1.SelectedItem = faTabStripItem1;
                faTabStripItem1.Title = " ";
                tabControl3.SelectedTab = tabPage11;
                tabControl3.SelectedTab.Text = "دليل المواد";
                tabPage10.Text = "";
                tabPage12.Text = "";
                TreeNode zz = treeView2.Nodes.Add(NodeName);
                zz.Tag = deg34.ToString();
                GetSections1(zz, deg32);

                //  tnp.Tag = SecNo1.ToString();
                conn.con.Close();

            }
        }

        private void button60_Click_1(object sender, EventArgs e)
        {
            if (sb == 0)
            { MessageBox.Show("يرجى تحديد الفصل الدراسي في الدليل الاكاديمي لعرض المواد الخاصة به"); }

            else if (sb == 1)
            {


                connection conn = new connection();



                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    ///no_clas
                    Secparent_2 = drr.GetInt32(0);
                }
                ///
                conn.con.Close();

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr1 = cmd1.ExecuteReader();


                while (drr1.Read())
                {
                    //no_nudge
                    Secparent_3 = drr1.GetInt32(0);
                    //parnt_nudge
                    Secparent_3_1 = drr1.GetInt32(2);
                }
                conn.con.Close();
                ///

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_3_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr2 = cmd2.ExecuteReader();


                while (drr2.Read())
                {
                    //no_part
                    Secparent_4 = drr2.GetInt32(0);
                    //parnt_part
                    Secparent_4_1 = drr2.GetInt32(2);
                }
                conn.con.Close();


                ////////////



                ////////////////////


                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_4_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd4 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr4 = cmd4.ExecuteReader();


                while (drr4.Read())
                {
                    //no_dept
                    Secparent_6 = drr4.GetInt32(0);
                    //parnt_dept
                    Secparent_6_1 = drr4.GetInt32(2);

                }
                conn.con.Close();


                /////////////////////

                sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + Secparent_6_1 + " ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd5 = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr5 = cmd5.ExecuteReader();


                while (drr5.Read())
                {

                    //collage
                    Secparent_7 = drr5.GetInt32(0);

                }
                //////

                subject3 u_n_s = new subject3();
                faTabStripItem1.Controls.Clear();



                u_n_s.nodename_textBox.Text = NodeName;
                faTabStripItem1.Title = ادارةموادالفصلToolStripMenuItem.Text;

                u_n_s.secparent_textBox.Text = Secparent_2.ToString();
                //text3 for class
                u_n_s.secnadg_textBox.Text = Secparent_3.ToString();
                //text2 for nudge
                u_n_s.secpart_textBox.Text = Secparent_4.ToString();
                //text1 for part
                //u_n_s.textBox4.Text = Secparent_6.ToString();
                //text4 for dept      
                tabControl3.SelectedTab = tabPage11;

                faTabStripItem1.Controls.Add(u_n_s);
                faTabStrip1.SelectedItem = faTabStripItem1;
                conn.con.Close();


            }
        }

        private void button70_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("قيد الإنشاء");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (change_sub == 1)
            {
                connection conn = new connection();
                UserControl4_student stud4 = new UserControl4_student();

                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "'  ";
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
                    Secparent_4 = drr1.GetInt32(2);
                    Secparent_31 = drr1.GetInt32(0);

                }

                comboBox3.Text = NodeName;
                //////
                //stud4.textBox4.Text = Secparent_2.ToString();








                subject_ usds = new subject_();
                faTabStripItem1.Controls.Clear();
                TabPage ddd = new TabPage(button35.Text);

                faTabStripItem1.Controls.Clear();
                faTabStripItem1.Title = "ادارة المواد";
                usds.textBox6.Text = Secparent_3.ToString();
                faTabStripItem1.Controls.Add(usds);
                faTabStrip1.SelectedItem = faTabStripItem1;

            }
            else
            {
                MessageBox.Show("يرجى تحديد الفصل الدراسي من الدليل الاكاديمي لتبديل المادة");
            }
        }

        private void button64_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("calc");
               

            
              
           
        }

        private void button63_Click_1(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("notepad");
            
        }

        private void button67_Click(object sender, EventArgs e)
        {
           // System.Diagnostics.Process.Start("ShowClock");
        }

        private void button66_Click(object sender, EventArgs e)
        {
            //System.Diagnostics.Process.Start("HideClock");
            
        }

        private void button65_Click_1(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("ShutDown");
        }

        private void button69_Click_1(object sender, EventArgs e)
        {
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("هل تريد بالفعل اغلاق البرنامج?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                Application.Exit();
            }
            else
            { MessageBox.Show("تم الغاء العملية"); }
        }

        private void button69_Click_2(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void button23_Click_1(object sender, EventArgs e)
        {
            
            us = 3;
            connection conn = new connection();

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  users.name_user='" + "zead" + "'", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();





            if (dr11.Read())
            {
            faTabStripItem1.Controls.Clear();
            usee ss = new usee();
            Button f = new Button();
            TabPage newPage = new TabPage(button27.Text);
            newPage.Width = Convert.ToInt32("200".ToString());
            newPage.Height = Convert.ToInt32("696".ToString());


            faTabStripItem1.Title = "ادارة المستخدمين";
            faTabStripItem1.Controls.Add(ss);
            faTabStrip1.SelectedItem = faTabStripItem1;
            // newPage.Controls.Add(ss);
            newPage.ImageIndex = imageList1.Images.IndexOfKey("Office 3D 11.ico".ToString());
            //faTabStrip1.SelectedTab = newPage;

            }
            else
            { MessageBox.Show("ليس لديك صلاحية ادارة المستخدمين  "); }
            }

        private void button73_Click(object sender, EventArgs e)
        {

        }
       
   
        
    


    }  
  
    
       

       
    
}

