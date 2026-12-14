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
    public partial class stud_card : UserControl
    {
        connection conn = new connection();
        public SqlDataAdapter da;
        public DataSet ds = new DataSet();
        public stud_card()
        {
            InitializeComponent();
        }

        private void fillToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.deptTableAdapter.Fill(this.academikDataSet1.dept);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillToolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.deptTableAdapter.Fill(this.academikDataSet1.dept);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void البطائق_الطلابية_Load(object sender, EventArgs e)
        {

            connection conn = new connection();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


     
           
            //////////////كود استدعاء البيانات الاسم ورقم الطالب في الكمبو بوكس////////////////
            string secc = "تخصص";
            conn.da = new SqlDataAdapter("select Sec_No,Sec_Name from Sections where Sec_Type like '%" + secc + "%' " , conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            // comboBox1.DataSource = conn.ds.Tables[0];
            comboBox2.DataSource = conn.ds.Tables[0];
            comboBox2.DisplayMember = "Sec_Name";
            comboBox2.ValueMember = "Sec_No";


        
          

            //////////////////////////////////////////////////////
            //////////////كود استدعاء البيانات الاسم ورقم الطالب في الكمبو بوكس////////////////

            conn.da = new SqlDataAdapter("select no_nudge,name_nudge from nudge where name_nudge like '%" + comboBox3.Text + "%'", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            // comboBox1.DataSource = conn.ds.Tables[0];
            comboBox3.DataSource = conn.ds.Tables[0];
            comboBox3.DisplayMember = "name_nudge";
            comboBox3.ValueMember = "no_nudge";

        }

        private void fillToolStripButton_Click_1(object sender, EventArgs e)
        {
            

        }

        private void comboBox3_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            // conn.da = new SqlDataAdapter("SELECT  *from student", conn.con);
            conn.da = new SqlDataAdapter("SELECT  student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.nati as[الجنسية],student.sex as[الجنس],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.phone as[موبايل],student.tel as[الهاتف],student.address as[العنوان],student.e_mail as[الايميل],student.master as[ولي الامر],student.mas_phone as[موبايل ولي الامر] from student where student.no_stud = " + comboBox2.SelectedValue + "", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            dataGridView1.DataSource = conn.ds.Tables[0];
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
