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
    public partial class UserControl_show_data_new_student : UserControl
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

        public UserControl_show_data_new_student()
        {
            InitializeComponent();
        }

        public void size_data()
        {

           // UserControl_show_data_student studshow1 = new UserControl_show_data_student();
           dataGridView1.Columns[0].Width = 38;
            dataGridView1.Columns[1].Width = 140;
            dataGridView1.Columns[2].Width = 50;
            dataGridView1.Columns[3].Width = 30;
            dataGridView1.Columns[4].Width = 52;
            dataGridView1.Columns[5].Width = 35;
            dataGridView1.Columns[6].Width = 40;
            dataGridView1.Columns[7].Width = 50;
            dataGridView1.Columns[8].Width = 62;
            dataGridView1.Columns[9].Width = 50;
            dataGridView1.Columns[10].Width = 60;
            dataGridView1.Columns[11].Width = 100;
            dataGridView1.Columns[12].Width = 120;
            dataGridView1.Columns[13].Width = 60;
            dataGridView1.Refresh();


            // studshow.dataGridView1.Columns(9).Visible = False;
        }

        public void show_radio()
        {
          
        }
       



        

        private void UserControl_show_data_student_Load(object sender, EventArgs e)
        {
            button1.Hide();
            textBox1.Hide();
            textBox2.Hide();
            textBox3.Hide();
            textBox4.Hide();
            connection conn = new connection();
            SqlDataAdapter daa1;
            int chek = 1;



            daa1 = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.nati as[الجنسية],student.sex as[الجنس],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.phone as[موبايل],student.tel as[الهاتف],student.address as[العنوان],student.e_mail as[الايميل],student.master as[ولي الامر],student.mas_phone as[موبايل ولي الامر] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.mq ='" + (1).ToString() + "' and stud_sec.sec_nudg= '" + textBox2.Text.ToString() + "' and stud_sec.sec_part= '" + textBox3.Text.ToString() + "' and stud_sec.sec_dept= '" + textBox4.Text.ToString() + "'  ", conn.con);

                ds = new DataSet();
                daa1.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                size_data();
           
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
           
         
            string sqlSec = "SELECT no_stud FROM student WHERE name_stud ='" + dataGridView1.CurrentRow.Cells[1].Value.ToString() + "'   ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();
        
            try
            {
               
                Form_stud user4 = new Form_stud ();
              
             
              

               
               

                
                drr.Read();

                {
                    user4.hh = Convert.ToInt32(textBox1.Text);
                    user4.hh3=(dataGridView1.CurrentRow.Cells[1].Value.ToString());
      
                    user4.hh1 = drr.GetInt32(0);
                  
                   
                   user4.Show();
                  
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
           
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
          
                int z = dataGridView1.RowCount;

                for (int num = 1; num <= z - 1; num++)
                {
                    dataGridView1.Rows[num - 1].Cells[0].Value = num;
                }

           

        }

        private void عرضدرجاتالطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            SqlDataAdapter daa1;
            degree_sub dd = new degree_sub();
            daa1 = new SqlDataAdapter("SELECT subject.name_sub_ar as[اسم المادة],degree.deg_final as[الدرجة],degree.rating as[التقدير] from student,stud_sec,degree,subject,subject_sec where student.no_stud = stud_sec.no_stud and student.name_stud= '" + dataGridView1.CurrentRow.Cells[1].Value.ToString().Trim() + "' and degree.no_stud = stud_sec.no_stud and degree.no_sub = subject_sec.no_sub and subject_sec.no_sub = subject.no_sub  ", conn.con);

            ds = new DataSet();
            daa1.Fill(ds);
           dd.dataGridView1.DataSource = ds.Tables[0];
           dd.Show();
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
           conn.da = new SqlDataAdapter("SELECT student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.sex as[الجنس],student.nati as[الجنسية],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.phone as[موبايل],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.avg_genral as[المعدل],student.avg_place as[صادرة],student.dvinity as[نوعها],student.dvinity_num as[رقمها],student.address as[العنوان],student.date_record as[تاريخ التسجيل] from student,stud_sec where student.no_stud = stud_sec.no_stud and stud_sec.sec_dept= '" + s_parent2.ToString() + "'  ", conn.con);

           conn.ds = new DataSet();
           conn.da.Fill(conn.ds);
           dataGridView1.DataSource = conn.ds.Tables[0];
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
