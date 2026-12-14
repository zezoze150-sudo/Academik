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
    public partial class UserControl_show_data_student : UserControl
    {
        
        CrystalReport2_tq aa = new CrystalReport2_tq();
        CrystalReport1 aaa = new CrystalReport1();
        CrystalReport_t aaaa = new CrystalReport_t();
        connection conn = new connection();
        frast1 frm1 = new frast1();
        public SqlDataAdapter da;
        DataSet ds = new DataSet();
        public int s_parent2;
        public int nudg1 = 0;
        public int part = 0;
        public int dept = 0;
        public int clas = 0;
        public string studsersh2;
        public int studsersh = 0;

        public UserControl_show_data_student()
        {
            InitializeComponent();
        }

        public void size_data()
        {

           // UserControl_show_data_student studshow1 = new UserControl_show_data_student();
           dataGridView1.Columns[0].Width = 38;
            dataGridView1.Columns[1].Width = 160;
            dataGridView1.Columns[2].Width = 55;
            dataGridView1.Columns[3].Width = 40;
            dataGridView1.Columns[4].Width = 42;
            dataGridView1.Columns[5].Width = 45;
            dataGridView1.Columns[6].Width = 70;
            dataGridView1.Columns[7].Width = 70;
            dataGridView1.Columns[8].Width = 62;
            dataGridView1.Columns[9].Width = 50;
            dataGridView1.Columns[10].Width = 60;
            dataGridView1.Columns[11].Width = 60;
            dataGridView1.Columns[12].Width = 50;
            dataGridView1.Columns[13].Width = 70;
            dataGridView1.Columns[14].Width = 70;
            dataGridView1.Refresh();
            
            // studshow.dataGridView1.Columns(9).Visible = False;
        }

        public void show_radio()
        {
            connection conn = new connection();
            DataSet ds = new DataSet();
            SqlDataAdapter daa;
            try
            {

               
                if (nudg1 == 1)
                {


                    daa = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_nudg= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (part == 1)
                {
                    daa = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_part= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (dept == 1)
                {
                    daa = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                
                }

                if (clas == 1)
                {
                    daa = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_class= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                    
                }




            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
       



        

        private void UserControl_show_data_student_Load(object sender, EventArgs e)
        {
            connection conn = new connection();
            DataSet ds = new DataSet();
            SqlDataAdapter daa;
            if (studsersh == 1)
            {
              
                
                daa = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student where  student.name_stud= '" + studsersh2 + "'  ", conn.con);

                ds = new DataSet();
                daa.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                size_data();
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.ToString().TrimEnd();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void تعديلبياناتالطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {


//عندما نضغط على الداتا جريدعلى احد الطلاب نقوم بالاستعلام عن اسمه ورقمه ونرسلهم الى النافذة الخاصةبالتعديل
            connection conn = new connection();
           
            UserControl4_student stud4 = new UserControl4_student();
            string sqlSec = "SELECT *FROM student WHERE name_stud ='" + dataGridView1.CurrentRow.Cells[1].Value.ToString() + "'   ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
        
            try
            {
              
                UserControl4_student user4 = new UserControl4_student();
                Button f = new Button();
                TabPage newPage = new TabPage(frm1.button9.Text);
                Form3 frm3 = new Form3();

                int sectype0;
                string SecType1;


                drr.Read();

                {

                    sectype0 = drr.GetInt32(0);
                    SecType1 = drr.GetString(1);
                    button1.Text = SecType1;
                    frm1.se = 1;
                    frm3.upd0 = sectype0;
                    frm3.upd = SecType1;

                    frm3.Show();
                  
               }

            }

            catch (Exception ex)
            { //MessageBox.Show(ex.Message);
            }
          
        }

     
        private void dataGridView1_CellMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                contextMenuStrip1.Show(this, e.Location);
            }
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

     

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                connection conn = new connection();
                SqlDataAdapter daa1;
                int chek = 1;
                if (nudg1 == 1)
                {


                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_nudg= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (part == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_part= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (dept == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();

                }

                if (clas == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_class= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }


                ////////////////////////////////////////////////////
                int z = dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked == true)
            {
                connection conn = new connection();
                SqlDataAdapter daa1;
                int chek = 0;
                if (nudg1 == 1)
                {


                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_nudg= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (part == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_part= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (dept == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();

                }

                if (clas == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and student.del_stud ='" + chek + "' and stud_sec.sec_class= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }


                int z = dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                connection conn = new connection();
                SqlDataAdapter daa1;
                if (nudg1 == 1)
                {


                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_nudg= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (part == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_part= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }

                if (dept == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();

                }

                if (clas == 1)
                {
                    daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب], student.name_stud as[اسم الطالب], student.nati as[ الجنسية], student.sex as[الجنس ], student.place_birth as[ محل الميلاد], student.datebirth as[تاريخ الميلاد], student.phone as[موبايل], student.qual as[المؤهل], student.type_qual as[ نوعه], student.avg_genral as[المعدل], student.avg_place as[مكان الحصول عليه], student.avg_date as[تاريخ الحصول عليه], student.dvinity as[الهوية ], student.dvinity_num as[رقمها ], student.address as[العنوان] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_class= '" + s_parent2.ToString() + "'  ", conn.con);

                    ds = new DataSet();
                    daa1.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                    size_data();
                }
                int z = dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

            }

        }

        private void عرضدرجاتالطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            degree_sub dd = new degree_sub();
            /* connection conn = new connection();
             SqlDataAdapter daa1;
            
             daa1 = new SqlDataAdapter("SELECT subject.name_sub_ar as[اسم المادة],degree.deg_final as[الدرجة],degree.rating as[التقدير] from student,stud_sec,degree,subject,subject_sec where student.no_stud = stud_sec.no_stud and student.name_stud= '" + dataGridView1.CurrentRow.Cells[1].Value.ToString().Trim() + "' and degree.no_stud = stud_sec.no_stud and degree.no_sub = subject_sec.no_sub and subject_sec.no_sub = subject.no_sub  ", conn.con);

             ds = new DataSet();
             daa1.Fill(ds);
            dd.dataGridView1.DataSource = ds.Tables[0];*/
            dd.deg9 = s_parent2;
            dd.ShowDialog();
        }

        private void تقريرالدرجاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            crestal_sab_degree crestal = new crestal_sab_degree();
            //crestal.se
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            conn.da = new SqlDataAdapter("select student.name_stud,Sections.Sec_Name,class.name_class,subject.name_sub_ar,degree.deg_final,degree.rating from student,degree,subject,subject_sec,stud_sec,class,class2,Sections where student.no_stud =degree.no_stud and degree.no_sub =subject.no_sub and subject.no_sub = subject_sec.no_sub and "
                              + "student.no_stud = stud_sec.no_stud and degree.no_stud = stud_sec.no_stud and " 
                           +"class.no_class = class2.no_class and subject_sec.sec_class = class2.sec_class and " 
                              +"subject_sec.sec_nudg = class2.no_nudge and subject_sec.sec_part = class2.no_part and stud_sec.sec_part = class2.no_part and "
                              + "stud_sec.sec_nudg = class2.no_nudge and stud_sec.sec_class = class2.sec_class and "
                                + "stud_sec.sec_part = Sections.Sec_No and " 
                              +"subject_sec.sec_part = Sections.Sec_No", conn.con);

                conn.ds = new DataSet();
                conn.da.Fill(conn.ds);
           
                aaaa.SetDataSource(conn.ds.Tables[0]);
                
                crestal.crystalReportViewer1.ReportSource = aaaa;
                //crestal.RightToLeft = true;
                crestal.Show();
               
        }

        private void تقريرالبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            crestal_sab_degree crestal = new crestal_sab_degree();
            CrystalReport_studs11 cr = new CrystalReport_studs11();
          // conn.da = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.sex as[الجنس],student.nati as[الجنسية],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.phone as[موبايل],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.avg_genral as[المعدل],student.avg_place as[صادرة],student.dvinity as[نوعها],student.dvinity_num as[رقمها],student.address as[العنوان],student.date_record as[تاريخ التسجيل] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);
            conn.da = new SqlDataAdapter("SELECT student.no_stud, student.name_stud, student.nati, student.sex, student.place_birth, student.datebirth, student.phone, student.qual, student.type_qual, student.avg_genral, student.avg_place, student.avg_date, student.dvinity, student.dvinity_num, student.address,student.date_record FROM student,stud_sec where stud_sec.no_stud=student.no_stud and stud_sec.sec_class=" + s_parent2 + " ", conn.con);

           conn.ds = new DataSet();
           conn.da.Fill(conn.ds);
           cr.SetDataSource(conn.ds.Tables[0]);
           crestal.crystalReportViewer1.ReportSource = cr;


            
           crestal.ShowDialog();
            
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
