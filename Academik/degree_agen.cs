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
    public partial class degree_agen : UserControl
    {
        DataGridViewCheckBoxColumn ch = new DataGridViewCheckBoxColumn();
        connection conn = new connection();
        public int Secparent_2;
        public int Secparent_3;
        public string Secparent_2_1;
        public string zz;
        public int zz1;
        public string zz9;
        public int zz2;
        public int zz23;
        public degree_agen()
        {
            InitializeComponent();
        }

        private void UserControl3_Load(object sender, EventArgs e)
        {

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            conn.da = new SqlDataAdapter("SELECT student.no_stud as[الـرقــم], student.name_stud as[اسم الطالب],subject.name_sub_ar as[اسم المادة],degree1.deg_final as[درجة دور الاعادة] from subject_sec,degree1,subject,student,stud_sec where  (subject_sec.sec_class= '" + textBox1.Text + "' and subject_sec.sec_nudg='" + textBox2.Text.ToString() + "' and stud_sec.sec_class= '" + Convert.ToInt32(textBox1.Text.ToString()) + "' and stud_sec.sec_nudg='" + Convert.ToInt32(textBox2.Text.ToString()) + "' and stud_sec.sec_part='" + Convert.ToInt32(textBox4.Text.ToString()) + "'  and subject_sec.sec_part='" + Convert.ToInt32(textBox4.Text.ToString()) + "' and degree1.no_stud = stud_sec.no_stud and stud_sec.no_stud = student.no_stud and subject_sec.sec_nudg = stud_sec.sec_nudg and degree1.no_sub=subject_sec.no_sub and subject_sec.no_sub=subject.no_sub)", conn.con);

            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            dataGridView1.DataSource = conn.ds.Tables[0];
            dataGridView1.Columns[1].Width = 140;
            dataGridView1.Columns[2].Width = 140;
            dataGridView1.Columns[3].Width = 100;
            DataGridViewCheckBoxColumn ch = new DataGridViewCheckBoxColumn();
            ch.HeaderText = "بـعـذر";
            dataGridView1.Columns.Add(ch);
            
            int zm = dataGridView1.RowCount;

            for (int num = 1; num <= zm; num++)
            {
                dataGridView1.Rows[num-1].Cells[0].Value = num;
            }
            //dataGridView1.CurrentRow.ReadOnly = true;
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
          
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
           // dataGridView1.Columns[1].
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

                        string sqlSec222 = "SELECT no_stud,name_stud FROM student WHERE name_stud='" + dataGridView1.Rows[i].Cells[2].Value.ToString() + "' ";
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
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();

                        string sqlSec2221 = "SELECT subject.no_sub FROM subject,degree1 WHERE subject.name_sub_ar='" + dataGridView1.Rows[i].Cells[3].Value.ToString() + "' and degree1.no_sub=subject.no_sub ";
                        //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                        SqlCommand cmd2221 = new SqlCommand(sqlSec2221, conn.con);
                        // conn.con.Open();
                        SqlDataReader drr2221 = cmd2221.ExecuteReader();


                        while (drr2221.Read())
                        {
                            Secparent_3 = drr2221.GetInt32(0);

                        }

                        ///


                        conn.con.Close();






                        string sql;


                        textBox5.Text = "*";
                        textBox5.ForeColor = Color.Red;
                        textBox5.Text = "*";
                        zz9 = textBox5.Text;


                        if (Convert.ToBoolean(dataGridView1.Rows[i].Cells[0].Value) == Convert.ToBoolean(0))
                        { zz23 = 50; }
                        else
                        { zz23 = Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value.ToString()); }

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();


                        sql = ("UPDATE  degree1 SET deg_final ='" + zz23.ToString() + "',acont='" + zz9 + "' where no_stud = " + Secparent_2 + " and no_sub=" + Secparent_3 + "  ");
                        SqlCommand Command = new SqlCommand(sql, conn.con);
                        Command.ExecuteNonQuery();
                        conn.con.Close();
                        //MessageBox.Show("gooooooooooooooood");
                        zz2 = 1;
                        conn.con.Close();
                    }

                    catch (Exception ex) { }

                }
                MessageBox.Show("تم اضافة درجات الدورة");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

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
