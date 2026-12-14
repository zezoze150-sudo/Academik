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
    public partial class degree : UserControl
    {
        CrystalReport_degree_st aa = new CrystalReport_degree_st();
        CrystalReport1 aaa = new CrystalReport1();
        connection conn = new connection();
        public int Secparent_2;
        public string Secparent_2_1;
        public string zz;
        public int zz1;
        public int ee;
        public string zz9;
        public int zz2;
        public degree()
        {
            InitializeComponent();
        }

        private void degree_Load(object sender, EventArgs e)
        {
            textBox2.Hide();
            textBox3.Hide();
            textBox4.Hide();
            textBox5.Hide();
            textBox1.Hide();
            label1.Text = textBox1.Text;
            zz2 = 1;
          
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            conn.da = new SqlDataAdapter("  SELECT student.name_stud as[اسم الطالب],degree.deg_doing_academic as[أعمال سنة],degree.deg_middle as[امتحان نصفي],degree.deg_active as[امتحان عملي], degree.deg_final as[امتحان نهائي],degree.deg_epoch_repeat as[الدرجة النهائية], degree.rating as[التقدير] from subject_sec,degree,subject,student,stud_sec where  ( degree.no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "' and subject.name_sub_ar= '" + textBox1.Text + "' and (subject_sec.sec_class= '" + textBox2.Text + "' or subject_sec.sec_part='" + textBox2.Text.ToString() + "') and (stud_sec.sec_class= '" + Convert.ToInt32(textBox2.Text.ToString()) + "' or stud_sec.sec_part='" + Convert.ToInt32(textBox2.Text.ToString()) + "') and degree.no_stud = stud_sec.no_stud and stud_sec.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and degree.no_sub=subject_sec.no_sub and subject_sec.no_sub=subject.no_sub)", conn.con);

            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            dataGridView1.DataSource = conn.ds.Tables[0];
           

            //dataGridView1.CurrentRow.ReadOnly = true;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


            //conn.da = new SqlDataAdapter("  SELECT student.name_stud as[اسم الطالب],degree.deg_doing_academic as[درجة الاعمال الدراسية],degree.deg_middle as[الامتحان النصفي],degree.deg_active as[الامتحان العملي], degree.deg_final as[الامتحان النهائي],degree.deg_epoch_repeat as[دور الاعادة], degree.rating as[التقدير] from student,stud_sec,subject_sec,degree,subject where  (degree.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_part = stud_sec.sec_part and degree.no_sub=subject_sec.no_sub and degree.no_stud = stud_sec.no_stud and subject.name_sub_ar= '" + textBox1.Text + "' and (subject_sec.sec_class= '" + textBox2.Text + "' or subject_sec.sec_part='" + textBox2.Text.ToString() + "') and (stud_sec.sec_class= '" + Convert.ToInt32(textBox2.Text.ToString()) + "' or stud_sec.sec_part='" + Convert.ToInt32(textBox2.Text.ToString()) + "') and degree.no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "' )", conn.con);


            //conn.ds = new DataSet();
            //conn.da.Fill(conn.ds);
            conn.con.Close();
           // aa.SetDataSource(conn.ds.Tables[0]);

          //  crystalReportViewer1.ReportSource = aa;
            //dataGridView1.DataSource =

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(" هل تريد بالفعل اضافة الدجات للطلاب  ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {

                    try
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();

                        string sqlSec222 = "SELECT no_stud,name_stud FROM student WHERE name_stud='" + dataGridView1.Rows[i].Cells[1].Value.ToString() + "' ";
                        //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                        SqlCommand cmd222 = new SqlCommand(sqlSec222, conn.con);
                        // conn.con.Open();
                        SqlDataReader drr222 = cmd222.ExecuteReader();


                        while (drr222.Read())
                        {
                            Secparent_2 = drr222.GetInt32(0);
                            Secparent_2_1 = drr222.GetString(1);
                        }

                        ///


                        conn.con.Close();



                       ee= Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value.ToString()) + Convert.ToInt32(dataGridView1.Rows[i].Cells[3].Value.ToString()) + Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value.ToString())+ Convert.ToInt32(dataGridView1.Rows[i].Cells[5].Value.ToString());

                        string sql;
                        zz1 = ee;
                        if (zz1 >= 90)
                        { zz = "ممتاز"; }
                        else if ((zz1 >= 80) & (zz1 < 90))
                        { zz = "جيدجدا"; }
                        else if (zz1 >= 65 & zz1 < 80)
                        { zz = "جيد"; }
                        else if (zz1 >= 50 & zz1 < 65)
                        { zz = "مقبول"; }
                       
                        else if (zz1 < 50)
                        { zz = "راسب"; }
                        if (zz1 < 50)
                        {
                            textBox5.Text = "*";
                            textBox5.ForeColor = Color.Red;
                            textBox5.Text = "*";
                            zz9 = dataGridView1.Rows[i].Cells[4].Value.ToString() + textBox5.Text;

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();


                            string sql22 = ("UPDATE  degree SET deg_doing_academic ='" + dataGridView1.Rows[i].Cells[2].Value.ToString() + "',deg_middle ='" + dataGridView1.Rows[i].Cells[3].Value.ToString() + "',deg_active ='" + dataGridView1.Rows[i].Cells[4].Value.ToString() + "',deg_final ='" + dataGridView1.Rows[i].Cells[5].Value.ToString() + "',deg_epoch_repeat='" + ee.ToString() + "',acont='" + "1" + "',rating='" + zz.ToString() + "' where no_stud = " + Secparent_2 + " and no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "'  ");
                            SqlCommand Command22 = new SqlCommand(sql22, conn.con);
                            Command22.ExecuteNonQuery();
                            conn.con.Close();
                           
                            zz2 = 1;
                            conn.con.Close();



                        }

                        else
                        {
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();


                            sql = ("UPDATE  degree SET deg_doing_academic ='" + dataGridView1.Rows[i].Cells[2].Value.ToString() + "',deg_middle ='" + dataGridView1.Rows[i].Cells[3].Value.ToString() + "',deg_active ='" + dataGridView1.Rows[i].Cells[4].Value.ToString() + "',deg_final ='" + dataGridView1.Rows[i].Cells[5].Value.ToString() + "',deg_epoch_repeat='" + ee.ToString() + "',acont='" + "1" + "',rating='" + zz.ToString() + "' where no_stud = " + Secparent_2 + " and no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "'  ");
                            SqlCommand Command = new SqlCommand(sql, conn.con);
                            Command.ExecuteNonQuery();
                            conn.con.Close();
                            
                            zz2 = 1;
                            conn.con.Close();
                        }
                        if (i == dataGridView1.Rows.Count-2)
                        {
                            MessageBox.Show("تم اضافة درجات الطلاب");
                        }
                    }
                    catch (Exception ex) { }

                }
            }
               
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            zz2 = zz2 + 1;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
          
                string sqlSec = "SELECT no_stud,name_stud FROM student WHERE name_stud='" + dataGridView1.CurrentRow.Cells[1].Value.ToString() + "' ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                // conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    Secparent_2 = drr.GetInt32(0);
                    Secparent_2_1 = drr.GetString(1);
                }
          
            ///
           
          
            conn.con.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //crestal_sab_degree11 
            crestal_sab_degree crestal = new crestal_sab_degree();
            //crestal.se
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


            //conn.da = new SqlDataAdapter("SELECT student.name_stud,subject.name_sub_ar,degree.deg_final from student,stud_sec,subject_sec,degree,subject where  (degree.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_part = stud_sec.sec_part and degree.no_sub=subject_sec.no_sub and degree.no_stud = stud_sec.no_stud and (subject_sec.sec_class= '" + textBox2.Text + "' or subject_sec.sec_part='" + textBox2.Text.ToString() + "') and (stud_sec.sec_class= '" + Convert.ToInt32(textBox2.Text.ToString()) + "' or stud_sec.sec_part='" + Convert.ToInt32(textBox2.Text.ToString()) + "') and degree.no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "' )", conn.con);
            // conn.da = new SqlDataAdapter("  SELECT student.name_stud as[اسم الطالب],degree.deg_doing_academic as[درجة الاعمال الدراسية],degree.deg_middle as[الامتحان النصفي],degree.deg_active as[الامتحان العملي], degree.deg_final as[الامتحان النهائي],degree.deg_epoch_repeat as[دور الاعادة], degree.rating as[التقدير] from student,stud_sec,subject_sec,degree,subject where  (degree.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_part = stud_sec.sec_part and degree.no_sub=subject_sec.no_sub and degree.no_stud = stud_sec.no_stud and subject.name_sub_ar= '" + textBox1.Text + "' and (subject_sec.sec_class= '" + textBox2.Text + "' or subject_sec.sec_part='" + textBox2.Text.ToString() + "') and (stud_sec.sec_class= '" + Convert.ToInt32(textBox2.Text.ToString()) + "' or stud_sec.sec_part='" + Convert.ToInt32(textBox2.Text.ToString()) + "') and degree.no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "' )", conn.con);

            conn.da = new SqlDataAdapter("select student.name_stud,subject.name_sub_ar,degree.deg_final from subject_sec,subject,degree,stud_sec,student where subject_sec.no_sub = subject.no_sub and subject.no_sub = degree.no_sub and student.no_stud = stud_sec.no_stud and degree.no_stud = student.no_stud and degree.no_stud = stud_sec.no_stud and subject_sec.sec_part = stud_sec.sec_part and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_class = stud_sec.sec_class", conn.con);

            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            aaa.SetDataSource(conn.ds.Tables[0]);

            crestal.crystalReportViewer1.ReportSource = aaa;
            crestal.Show();
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (zz2 == 1)
            {
                for (int i = 0; i <= dataGridView1.CurrentRow.Cells.Count-1; i++)
                {// dataGridView1.CurrentRow.Cells[i].ReadOnly = false; 
                }
               // dataGridView1.CurrentRow.Cells.ReadOnly = ;
            }
            else if (zz2 == 2)
            {
                for(int i=0;i<=dataGridView1.CurrentRow.Cells.Count-1;i++)
                { //dataGridView1.CurrentRow.Cells[i].ReadOnly=true;
                }
                //zz = dataGridView1.CurrentRow.Cells.IndexOf;
                //dataGridView1.CurrentRow.Cells.ReadOnly = true;
               
                //break;

            }
            //dataGridView1.CurrentRow.ReadOnly = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            zz2 = 1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            crestal_degreee crestal = new crestal_degreee();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


           conn.da = new SqlDataAdapter("SELECT student.name_stud,degree.deg_doing_academic,degree.deg_middle,degree.deg_active, degree.deg_final,degree.deg_epoch_repeat,degree.rating from student,stud_sec,subject_sec,degree,subject where  (degree.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_part = stud_sec.sec_part and degree.no_sub=subject_sec.no_sub and degree.no_stud = stud_sec.no_stud and subject.name_sub_ar= '" + textBox1.Text + "' and (subject_sec.sec_class= '" + textBox2.Text + "' or subject_sec.sec_part='" + textBox2.Text.ToString() + "') and (stud_sec.sec_class= '" + Convert.ToInt32(textBox2.Text.ToString()) + "' or stud_sec.sec_part='" + Convert.ToInt32(textBox2.Text.ToString()) + "') and degree.no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "' )", conn.con);
           // conn.da = new SqlDataAdapter("  SELECT student.name_stud as[اسم الطالب],degree.deg_doing_academic as[درجة الاعمال الدراسية],degree.deg_middle as[الامتحان النصفي],degree.deg_active as[الامتحان العملي], degree.deg_final as[الامتحان النهائي],degree.deg_epoch_repeat as[دور الاعادة], degree.rating as[التقدير] from student,stud_sec,subject_sec,degree,subject where  (degree.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_part = stud_sec.sec_part and degree.no_sub=subject_sec.no_sub and degree.no_stud = stud_sec.no_stud and subject.name_sub_ar= '" + textBox1.Text + "' and (subject_sec.sec_class= '" + textBox2.Text + "' or subject_sec.sec_part='" + textBox2.Text.ToString() + "') and (stud_sec.sec_class= '" + Convert.ToInt32(textBox2.Text.ToString()) + "' or stud_sec.sec_part='" + Convert.ToInt32(textBox2.Text.ToString()) + "') and degree.no_sub='" + Convert.ToInt32(textBox3.Text.ToString()) + "' )", conn.con);


            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            aa.SetDataSource(conn.ds.Tables[0]);

            crestal.crystalReportViewer1.ReportSource = aa;
            crestal.Show();
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridViewCellStyle _DataGridViewCellStyle = new DataGridViewCellStyle();
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                if (dr.Index % 2 == 0)
                {

                    _DataGridViewCellStyle.BackColor = Color.Lavender;
                    dr.DefaultCellStyle = _DataGridViewCellStyle;
                }
            } 
        }
    }
}
