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
    public partial class UserControl_nudge_class : UserControl
    {
        connection conn = new connection();
        public SqlDataAdapter da;
        public int Secparent_2;
       public int deg1;
        public int deg2;
        public int deg3;
        public int deg4;
        public int deg5;
        public int deg6;
        public int deg7;
        public string deg8;
        public string deg9;
        public string deg10;
        public string deg11;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public SqlCommand Command = new SqlCommand();

        public UserControl_nudge_class()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

           

                string sql;
                if (MessageBox.Show("هل تريد بالفعل اضافة فصل?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();


                    /////////////////////////
                    sql = ("INSERT INTO Sections VALUES(@Sec_Name,@Sec_Parent,@Sec_Type,@stit)");
                    SqlCommand Command = new SqlCommand(sql, conn.con);
                    //Command.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value =textBox2.Text;
                    Command.Parameters.AddWithValue("@Sec_Name", SqlDbType.NVarChar).Value = comboBox2.Text.ToString();
                    Command.Parameters.AddWithValue("@Sec_Parent", SqlDbType.Int).Value = textBox6.Text.ToString();
                    Command.Parameters.AddWithValue("@Sec_Type", SqlDbType.NVarChar).Value = textBox9.Text;
                    Command.Parameters.AddWithValue("@stit", SqlDbType.Bit).Value = 1;

                    Command.ExecuteNonQuery();
                    Command.Parameters.Clear();

                    conn.con.Close();
                    string sqlSec = "SELECT Sec_No FROM Sections WHERE (Sec_Parent=" + textBox6.Text + " and Sec_Name='" + comboBox2.Text + "') ";

                    SqlCommand cmd2 = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr2 = cmd2.ExecuteReader();

                    while (drr2.Read())
                    {
                        Secparent_2 = drr2.GetInt32(0);

                    }


                    textBox10.Text = Secparent_2.ToString();

                    if (comboBox3.Visible == true)
                    {
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();


                        sql = ("INSERT INTO class2 VALUES(@no_class,@date1,@no_part,@no_nudge,@count_subject,@sec_class)");
                        SqlCommand Command1 = new SqlCommand(sql, conn.con);
                        Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = Convert.ToInt32(no_class_textBox9.Text.ToString());
                        Command1.Parameters.AddWithValue("@date1", SqlDbType.NVarChar).Value = comboBox3.Text.ToString();
                        Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Convert.ToInt32(textBox7.Text.ToString());
                        Command1.Parameters.AddWithValue("@no_nudge", SqlDbType.Int).Value = Convert.ToInt32(textBox6.Text.ToString());

                        Command1.Parameters.AddWithValue("@count_subject", SqlDbType.Int).Value = Convert.ToInt32(textBox2.Text.ToString());

                        Command1.Parameters.AddWithValue("@sec_class", SqlDbType.Int).Value = Convert.ToInt32(textBox10.Text.ToString());

                        Command1.ExecuteNonQuery();
                        Command1.Parameters.Clear();
                        conn.con.Close();
                        //  MessageBox.Show("تمت اضافة البيانات بنجاح");
                    }
                    else
                    {

                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();


                        sql = ("INSERT INTO class2 VALUES(@no_class,@date1,@no_part,@no_nudge,@count_subject,@sec_class)");
                        SqlCommand Command1 = new SqlCommand(sql, conn.con);
                        Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = Convert.ToInt32(no_class_textBox9.Text.ToString());
                        Command1.Parameters.AddWithValue("@date1", SqlDbType.NVarChar).Value = textBox4.Text.ToString();
                        Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = Convert.ToInt32(textBox7.Text.ToString());
                        Command1.Parameters.AddWithValue("@no_nudge", SqlDbType.Int).Value = Convert.ToInt32(textBox6.Text.ToString());

                        Command1.Parameters.AddWithValue("@count_subject", SqlDbType.Int).Value = Convert.ToInt32(textBox2.Text.ToString());

                        Command1.Parameters.AddWithValue("@sec_class", SqlDbType.Int).Value = Convert.ToInt32(textBox10.Text.ToString());

                        Command1.ExecuteNonQuery();
                        Command1.Parameters.Clear();
                        conn.con.Close();
                        //MessageBox.Show("تمت اضافة البيانات بنجاح");
                    }

                    //////////////////////
                    //          connection conn = new connection();


                    string sqlSec5 = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + Convert.ToInt32(textBox7.Text.ToString()) + "  ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd5 = new SqlCommand(sqlSec5, conn.con);
                    conn.con.Open();
                    SqlDataReader drr5 = cmd5.ExecuteReader();

                    deg2 = 1;

                    while (drr5.Read())
                    {

                        deg1 = drr5.GetInt32(0);
                        if (Convert.ToInt32(textBox6.Text.ToString()) == deg1)
                        {

                            deg2 = 3;
                        }
                        else if (deg2 == 1)
                        {
                            deg3 = drr5.GetInt32(0);
                        }

                    }

                    conn.con.Close();

                    string sqlSec6 = "SELECT sec_class FROM class2 WHERE no_class ='" + no_class_textBox9.Text + "' and no_part='" + textBox7.Text + "' and no_nudge=" + deg3 + " ";
                    //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";

                    SqlCommand cmd6 = new SqlCommand(sqlSec6, conn.con);
                    conn.con.Open();
                    SqlDataReader drr6 = cmd6.ExecuteReader();

                    while (drr6.Read())
                    {

                        deg4 = drr6.GetInt32(0);

                    }
                    conn.con.Close();

                    /////////////////////////////////////
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                    da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class=" + deg4 + " and subject_sec.sec_nudg= " + deg3 + " and subject_sec.sec_part ='" + textBox7.Text + "' ", conn.con);
                    ds = new DataSet();
                    da.Fill(ds);
                    do1 = ds.Tables[0].Rows[0];
                    int z = Convert.ToInt32(do1[0]);
                    //IDENTF = Convert.ToString(z + 1);
                    conn.con.Close();
                    for (int i = 1; i <= z; i++)
                    {


                        string sqlSec7 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class=" + deg4 + " and subject_sec.sec_nudg= " + deg3 + " and subject_sec.sec_part ='" + textBox7.Text + "' and subject_sec.forme =" + 0 + " ";

                        SqlCommand cmd7 = new SqlCommand(sqlSec7, conn.con);
                        conn.con.Open();
                        SqlDataReader drr7 = cmd7.ExecuteReader();
                        //////////////


                        while (drr7.Read())
                        {
                            deg5 = drr7.GetInt32(0);
                        }
                        conn.con.Close();

                        conn.con.Open();
                        ///////////
                        string sql8 = ("INSERT INTO subject_sec VALUES(@no_sub,@sec_class,@sec_nudg,@sec_part,@statuss,@forme)");
                        SqlCommand Command8 = new SqlCommand(sql8, conn.con);
                        Command8.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = deg5;
                        Command8.Parameters.AddWithValue("@sec_class", SqlDbType.NVarChar).Value = Secparent_2.ToString();
                        Command8.Parameters.AddWithValue("@sec_nudg", SqlDbType.NVarChar).Value = textBox6.Text.ToString();
                        Command8.Parameters.AddWithValue("@sec_part", SqlDbType.NVarChar).Value = textBox7.Text.ToString();
                        Command8.Parameters.AddWithValue("@statuss", SqlDbType.Bit).Value = true;
                        Command8.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;

                        Command8.ExecuteNonQuery();
                        Command8.Parameters.Clear();

                        conn.con.Close();

                        conn.con.Open();

                        string sql9 = "UPDATE subject_sec SET forme = @forme where no_sub= " + deg5 + " and sec_class='" + deg4.ToString() + "' and sec_nudg= '" + deg3.ToString() + "' and sec_part ='" + textBox7.Text.ToString() + "' ";
                        SqlCommand Command9 = new SqlCommand(sql9, conn.con);
                        Command9.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                        Command9.ExecuteNonQuery();
                        Command9.Parameters.Clear();


                        conn.con.Close();
                    }
                    for (int i = 1; i <= z; i++)
                    {


                        string sqlSec10 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class=" + deg4 + " and subject_sec.sec_nudg= " + deg3 + " and subject_sec.sec_part ='" + textBox7.Text + "' and subject_sec.forme =" + 1 + " ";

                        SqlCommand cmd10 = new SqlCommand(sqlSec10, conn.con);
                        conn.con.Open();
                        SqlDataReader drr10 = cmd10.ExecuteReader();
                        //////////////


                        while (drr10.Read())
                        {
                            deg5 = drr10.GetInt32(0);
                        }
                        conn.con.Close();

                        conn.con.Open();

                        string sql11 = "UPDATE subject_sec SET forme = @forme where no_sub= " + deg5 + " and sec_class='" + Secparent_2.ToString() + "' and sec_nudg= '" + deg3.ToString() + "' and sec_part ='" + textBox7.Text.ToString() + "' ";
                        SqlCommand Command11 = new SqlCommand(sql11, conn.con);
                        Command11.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                        Command11.ExecuteNonQuery();
                        Command11.Parameters.Clear();


                        conn.con.Close();
                    }

                    MessageBox.Show("تمت اضافة البيانات بنجاح");


                }
                else
                { MessageBox.Show("تمت إلغاء العملية"); }
               
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // comboBox1.Enabled = true;
            comboBox2.Enabled = true;


            connection conn = new connection();
            if (MessageBox.Show("هل تريد بالفعل تعديل بيانات الفصل المحدد?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                string sql, sql1;
                sql = "UPDATE class2 SET date1= @date1,no_part= @no_part, no_nudge=@no_nudge,count_subject= @count_subject,sec_class= @sec_class where sec_class=" + textBox8.Text + "";

                SqlCommand Command = new SqlCommand(sql, conn.con);
                //Command.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = textBox8.Text;
                Command.Parameters.AddWithValue("@date1", SqlDbType.NVarChar).Value = textBox4.Text;
                Command.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = textBox7.Text;
                Command.Parameters.AddWithValue("@no_nudge", SqlDbType.Int).Value = textBox6.Text;
                Command.Parameters.AddWithValue("@count_subject", SqlDbType.Int).Value = textBox2.Text;
                Command.Parameters.AddWithValue("@sec_class", SqlDbType.Int).Value = textBox8.Text;


                Command.ExecuteNonQuery();
                // Command.Parameters.Clear();
                conn.con.Close();
                MessageBox.Show("تم التعديل بنجـــــــــــاح");


            }
            else
            { MessageBox.Show("تمت إلغاء العملية"); }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void UserControl_nudge_class_Load(object sender, EventArgs e)
        {
            no_class_textBox9.Hide();
            textBox9.Hide();
            textBox8.Hide();
            textBox7.Hide();
            textBox6.Hide();
            textBox4.Hide();
            textBox10.Hide();
            button3.Visible = false;
            button4.Visible = false;
           
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox3.Visible == true)
            {
                //comboBox2.Text = comboBox1.Text + " " + comboBox3.Text;
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
            if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
