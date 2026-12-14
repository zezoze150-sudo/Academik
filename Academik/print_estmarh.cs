using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine.Migration;
namespace Academik
{
    public partial class print_estmarh : UserControl
    {
        public string snn;
    
        public print_estmarh()
        {
            InitializeComponent();
        }
        connection conn = new connection();
        public SqlDataAdapter da;
        public DataSet ds = new DataSet();
       // Form_crystal_stud sg = new Form_crystal_stud();

        private void textBox1_TextChanged(object sender, EventArgs e)
        { 
           
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           // crystalReportViewer1.ReportSource = new Crystal_stud();

            connection conn = new connection();
            string sql;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            if (textBox1.Text == "")
            { MessageBox.Show("الرجاء البحث عن الطالب "); }
            else
            {
               

            }
            
            
            
            
            
         /*   
            Form_crystal_stud aee = new Form_crystal_stud();
            CrystalReportViewer axz = new CrystalReportViewer();
            axz = aee.crystalReportViewer1;
           // axz.DataSource = conn.ds.Tables[0];
            aee.Show();
            */
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
           // طباعه_استماره_تسجيل ss = new طباعه_استماره_تسجيل();
           
       
        }

        private void button3_Click(object sender, EventArgs e)
        {
          // dataGridView1.size_data();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
           
            
        }

        private void textBox1_TextAlignChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void طباعه_استماره_تسجيل_Load(object sender, EventArgs e)
        {
           
           // Crystal_stud ppp = new Crystal_stud();
         /* 
            crystalReportViewer1.ReportSource = ppp;

              Form_crystal_stud aee = new Form_crystal_stud();
           
             CrystalReportViewer acc = new CrystalReportViewer();
             ReportDocument axz = new ReportDocument();
             axz = new ReportDocument();
             this.crystalReportViewer1.ReportSource = axz;
             * 
             * 
             * 



           
             comboBox1.DataSource = conn.ds.Tables[0];
             comboBox1.DisplayMember = "name_stud";
             comboBox1.ValueMember = "no_stud";

             //  cy.SetDataSource = (conn.ds.Tables[0]);

             //  acc = crystalReportViewer1.RefreshReport;
             // this.crystalReportViewer1.ReportSource = acc;
             // set the data source of the report
             axz.SetDataSource(conn.ds.Tables[0]);
             crystalReportViewer1.ReportSource = axz;
             // crystalReportViewer1.ReportSource = @“..\CrystalReport3stud.rpt”;
             // axz.Load("CrystalReport1.rpt");
             // crystalReportViewer1.ReportSource = axz;
             // crystalReportViewer1.Refresh();
        */
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click_3(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
            // snn = comboBox1.SelectedValue.ToString();
            // snn = comboBox1.SelectedValue.ToString();
            /*
             SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
             conn.con.Open();
               
             SqlDataReader drr = cmd.ExecuteReader();
             // ds = new DataSet();
             // da.Fill(ds);


             drr.Read();
             {

                 textBox1.Text = drr.GetString(0);
                 textBox2.Text = drr.GetInt32(1).ToString();
             }

               int z = dataGridView1.RowCount;
               for (int num = 1; num <= z - 1; num++)
               {
                     
                   dataGridView1.Rows[num - 1].Cells[0].Value = num;
               }
             
             dataGridView1.CurrentRow.Cells[0].Value.ToString();
             dataGridView1.CurrentRow.Cells[1].Value.ToString();
             dataGridView1.CurrentRow.Cells[2].Value.ToString();
             dataGridView1.CurrentRow.Cells[3].Value.ToString();
             dataGridView1.CurrentRow.Cells[4].Value.ToString();
             dataGridView1.CurrentRow.Cells[5].Value.ToString();
             dataGridView1.CurrentRow.Cells[6].Value.ToString();
             dataGridView1.CurrentRow.Cells[7].Value.ToString();
             dataGridView1.CurrentRow.Cells[8].Value.ToString();
             dataGridView1.CurrentRow.Cells[9].Value.ToString();
             dataGridView1.CurrentRow.Cells[10].Value.ToString();
             dataGridView1.CurrentRow.Cells[11].Value.ToString();
             dataGridView1.CurrentRow.Cells[12].Value.ToString();
             dataGridView1.CurrentRow.Cells[13].Value.ToString();
             dataGridView1.CurrentRow.Cells[14].Value.ToString();
             dataGridView1.CurrentRow.Cells[15].Value.ToString();
             dataGridView1.CurrentRow.Cells[16].Value.ToString();
             dataGridView1.CurrentRow.Cells[17].Value.ToString();
             dataGridView1.CurrentRow.Cells[18].Value.ToString();
             dataGridView1.CurrentRow.Cells[19].Value.ToString();
             dataGridView1.CurrentRow.Cells[20].Value.ToString();
             dataGridView1.CurrentRow.Cells[21].Value.ToString();
             dataGridView1.CurrentRow.Cells[22].Value.ToString();
             dataGridView1.CurrentRow.Cells[23].Value.ToString();
             dataGridView1.CurrentRow.Cells[24].Value.ToString();
             
    */
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

           
           
        }

       

        private void comboBox2_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            connection conn = new connection();
            // conn.da = new SqlDataAdapter("SELECT  *from student", conn.con);
            conn.da = new SqlDataAdapter("SELECT  student.no_stud as[رقم الطالب],student.name_stud as[اسم الطالب],student.nati as[الجنسية],student.sex as[الجنس],student.place_birth as[محل الميلاد],student.datebirth as[تاريخ الميلاد],student.qual as[المؤهل],student.type_qual as[نوع المؤهل],student.phone as[موبايل],student.tel as[الهاتف],student.address as[العنوان],student.e_mail as[الايميل],student.master as[ولي الامر],student.mas_phone as[موبايل ولي الامر] from student where student.no_stud = " + comboBox2.SelectedValue + "", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            dataGridView2.DataSource = conn.ds.Tables[0];
        }

        private void button2_Click_4(object sender, EventArgs e)
        {
            frast1 a = new frast1();
          //  طباعه_استماره_تسجيل ss = new طباعه_استماره_تسجيل();
           // Form_crystal_stud dd = new Form_crystal_stud();

            print_estmarh ss = new print_estmarh();


          //  dd.Show();


          

 
           // crystalReportViewer1.ReportSource = new Crystal_stud();

            connection conn = new connection();
            string sql;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            conn.da = new SqlDataAdapter("SELECT no_stud,name_stud ,nati ,sex ,place_birth ,datebirth ,qual ,type_qual ,phone ,tel ,address ,e_mail ,master ,mas_phone,frendd,fre_phone from student where no_stud = " + comboBox2.SelectedValue + "", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
           // Crystal_stud rr = new Crystal_stud();
           // rr.SetDataSource(conn.ds.Tables[0]);
            //crystalReportViewer1.ReportSource = rr;
         /*    Form_crystal_stud aee = new Form_crystal_stud();
             CrystalReportViewer acc = new CrystalReportViewer();
             ReportDocument axz = new ReportDocument();
             axz = new ReportDocument();
             this.crystalReportViewer1.ReportSource = axz;
             * 
             * 
             * 



           
             comboBox1.DataSource = conn.ds.Tables[0];
             comboBox1.DisplayMember = "name_stud";
             comboBox1.ValueMember = "no_stud";

             //  cy.SetDataSource = (conn.ds.Tables[0]);

             //  acc = crystalReportViewer1.RefreshReport;
             // this.crystalReportViewer1.ReportSource = acc;
             // set the data source of the report
             axz.SetDataSource(conn.ds.Tables[0]);
             crystalReportViewer1.ReportSource = axz;
             // crystalReportViewer1.ReportSource = @“..\CrystalReport3stud.rpt”;
             // axz.Load("CrystalReport1.rpt");
             // crystalReportViewer1.ReportSource = axz;
             // crystalReportViewer1.Refresh();
        */
        }

        private void textBox4_TextChanged_2(object sender, EventArgs e)
        {
            connection conn = new connection();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            //////////////كود استدعاء البيانات الاسم ورقم الطالب في الكمبو بوكس////////////////

            conn.da = new SqlDataAdapter("select no_stud,name_stud from student where name_stud like '%" + textBox4.Text + "%'", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            // comboBox1.DataSource = conn.ds.Tables[0];
            comboBox2.DataSource = conn.ds.Tables[0];
            comboBox2.DisplayMember = "name_stud";
            comboBox2.ValueMember = "no_stud";
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            
        }
    }
}
