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
    public partial class card : UserControl
    {
        connection conn = new connection();
       int  mi=1;
      int  ma=1000;
      public int ser_parent;
      public int cc;
      public string date1;
      public int se = 0;
      public int SecNo1;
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

      public int SecNo;
      public string SecType;

        public card()
        {
            InitializeComponent();
        }

        private void بطائق_Load(object sender, EventArgs e)
        {
            frast1 ss = new frast1();
        }
        private void button1_Click(object sender, EventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
           // formcrystal1 ac = new formcrystal1();
           // ac.Show();

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            
                connection conn = new connection();
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                //////////////////////////////

                if (textBox1.Text == "")
                {
                    MessageBox.Show("اكتب البيانات المراد البحث عنها");
                }
                else
                {
                    conn.da = new SqlDataAdapter("select no_stud,name_stud from student where name_stud like '%" + textBox1.Text + "%'", conn.con);
                    conn.ds = new DataSet();
                    conn.da.Fill(conn.ds);
                    // comboBox1.DataSource = conn.ds.Tables[0];
                    comboBox1.DataSource = conn.ds.Tables[0];
                    comboBox1.DisplayMember = "name_stud";
                    comboBox1.ValueMember = "no_stud";
                    if (comboBox1.ValueMember == "no_stud")
                    {

                    }
                    /////////////////////////

                    textBox1.Text = "";
                    textBox2.Text = "";
                }
              
                UserControl_show_data_student studshow = new UserControl_show_data_student();
                string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    Secparent_2 = drr.GetInt32(0);
                    Secparent_2_1 = drr.GetString(1);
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
                //  stud4.textBox4.Text = Secparent_2.ToString();
              
                //  UserControl4_student ss = new UserControl4_student();
                Button f = new Button();
                TabPage newPage = new TabPage(Secparent_2_1);
                newPage.Width = Convert.ToInt32("200".ToString());
                newPage.Height = Convert.ToInt32("696".ToString());


                try
                {

                    DataSet ds = new DataSet();
                    SqlDataAdapter daa;
                    daa = new SqlDataAdapter("select student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.nati as[الجنسية],student.sex as[الجنس],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.phone as[موبايل],student.tel as[الهاتف],student.address as[العنوان],student.e_mail as[الايميل],student.master as[ولي الامر],student.mas_phone as[موبايل ولي الامر] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_part= '" + Secparent_2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa.Fill(ds);

                    studshow.s_parent2 = Secparent_2;

                    int z = studshow.dataGridView1.RowCount;

                    for (int num = 1; num <= z - 1; num++)
                    {
                        studshow.dataGridView1.Rows[num - 1].Cells[0].Value = num;
                    }
                    // update_student();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }

                //كود تعبئه البيانات في تكست بوكس
                //   

                //pictureBox2.Image = Image.FromFile(OFD.FileName);

                //img = OFD.FileName.ToString();
                // SecName1 = drr.GetString(1);
                // SecPrnt = drr.GetInt32(2).ToString();
                // SecType1 = drr.GetString(3);
                //////////




            
        }

        private void comboBox2_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}
