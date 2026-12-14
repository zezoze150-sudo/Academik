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
    public partial class nudge3 : UserControl
    {
        
        private SqlDataAdapter da;
        public DataRow do1;
        public DataSet ds=new DataSet ();
        public CurrencyManager currmanger;
        connection conn = new connection();

       


        
       
        public nudge3()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            connection conn = new connection();
            conn.da = new SqlDataAdapter("select [name_nudge] from nudge", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            dataGridView1.DataSource = (conn.ds.Tables[0]);


             

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                da = new SqlDataAdapter("select [name_nudge] from nudge", conn.con);
                ds = new DataSet();
                da.Fill(ds);
                comboBox1.DisplayMember = "name_nudge";
                comboBox1.DataSource = ds.Tables[0];

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            string sql;
            if (MessageBox.Show("هل تريد الاضافة ؟ ", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {


                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();

                sql = ("INSERT INTO Sections ([Sec_Name],[Sec_Parent],[Sec_Type]) VALUES ('" + textBox2.Text + "','" + textBox4.Text + "','" + textBox1.Text + "' ) ");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.ExecuteNonQuery();

                MessageBox.Show("ssss");
                conn.con.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            /*try
            {
                if (no_stud_textBox1.Text == "")
                {
                    MessageBox.Show("يرجى تحديد الطالب المراد تعديل بياناته");
                }
                else
                {
                    if (MessageBox.Show("هل تريد بالفعل تعديل البيانات للطالب المحدد?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        connection conn = new connection();
                        string sql, sql1;
                        sql = "UPDATE  student SET name_stud = '" + name_textBox1.Text + "', nati= '" + nati_comboBox1.Text + "',sex = '" + sex_comboBox2.Text + "',place_birth = '" + p_birth_comboBox3.Text + "',datebirth= '" + d_birth_comboBox4.Text + "',qual = '" + qual_textBox2.Text + "',type_qual = '" + type_qual_textBox3.Text + "',avg_genral='" + avg_textBox4.Text + "',avg_place = '" + avg_place_textBox5.Text + "',avg_date = '" + avg_date_textBox6.Text + "',dvinity= '" + dvinity_comboBox5.Text + "',dvinity_num = '" + dvinity_num_textBox7.Text + "',phone='" + phon_textBox8.Text + "',tel='" + tel_textBox9.Text + "',address='" + address_textBox10.Text + "',e_mail='" + email_textBox11.Text + "',master='" + master_textBox12.Text + "',mas_phone= '" + mas_phone_textBox13.Text + "',frendd= '" + frendd_textBox14.Text + "',fre_phone= '" + fre_phone_textBox15.Text + "',system_learn= '" + sys_learn_comboBox6.Text + "',job= '" + job_textBox16.Text + "',note= '" + note_textBox17.Text + "',del_stud='" + chek + "' WHERE (no_stud = '" + no_stud_textBox1.Text + "')";
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();
                        SqlCommand cmd = new SqlCommand(sql, conn.con);
                        cmd.ExecuteNonQuery();
                        conn.con.Close();*/
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           /* if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || phon_textBox8.Text == "" || tel_textBox9.Text == "" || address_textBox10.Text == "" || email_textBox11.Text == "" || master_textBox12.Text == "" || mas_phone_textBox13.Text == "" || frendd_textBox14.Text == "" || fre_phone_textBox15.Text == "" || sys_learn_comboBox6.Text == "" || job_textBox16.Text == "" || note_textBox17.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }*/
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        }
    }

