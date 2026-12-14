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
    public partial class UserControl4_student : UserControl
    {
        public int z;
        private SqlDataAdapter da;
        public CurrencyManager currManager;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public SqlCommand Command = new SqlCommand();
        public string IDENTF;
        public int v;
        public int save;
        public int subcont;
        public int subcont1;
        public int acad;
        public int acad1;
        public int acad2;
        public int acad3;
        public string acad5;
        public string acad6;
        public int z1;
        public void clear()
        {
            foreach (Control c in panel1.Controls)
            {
                if ( (c is GroupBox) )
                {
                    foreach (Control m in c.Controls)
                    {
                        if ((m is GroupBox))
                        {
                            foreach (Control e in m.Controls)
                            {
                                if ((e is TextBox) || (e is ComboBox))
                                    e.Text = "";
                            }                          
                        }
                        if ((m is TextBox) || (m is ComboBox))
                        m.Text = "";
                    }
                    if ((c is TextBox) || (c is ComboBox))
                    c.Text = "";                    
                }               
            }                 
        }

       


        public UserControl4_student()
        {
            InitializeComponent();
        }

       
        private void UserControl4_Load(object sender, EventArgs e)
        {

            Form2 frm2 = new Form2();
            connection conn = new connection();
           // name_textBox1.Focus();
          //  button4.Enabled = false;

          /////لاظهار نواريخ التحاق الطالب
           
            for (int i = 2008; i < 2020; i++)
            {
                compo_date_record.Items.Add(i);
            }
            compo_date_record.Text = DateTime.Now.Year.ToString();
            
            ////
           
        }


        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name_like;
            int ereo_name=0;
            if (save == 2)
            {

                name_like = "";
                connection conn = new connection();
                UserControl4_student stud4 = new UserControl4_student();
                string sqlSec = "SELECT name_stud FROM student ";
                //string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_No=" + SecPrnt + " ";
               
                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                conn.con.Open();
                SqlDataReader drr = cmd.ExecuteReader();


                while (drr.Read())
                {
                    
                 name_like = drr.GetString(0);
                 break; 
                   
                }
                if ( name_like == name_textBox1.Text.Trim())
                {
                    MessageBox.Show("هذا الاسم موجود من قبل يرجى التأكد منه");

                    ereo_name = 1;
                }

                if (ereo_name == 1)
                { }
                else
                {
                    ///
                    conn.con.Close();
                    // لتحديد حالة الطالب ان كان مجمد او مفعل
                    int chek;
                    if (del_st_checkbox1.Checked == true)
                    { chek = 1; }
                    else
                    { chek = 1; }



                    //   MessageBox.Show("يرجى اعادة المحاولة");
                    try
                    {

                        if (MessageBox.Show("هل تريد بالفعل اضافة بيانات هذا الطالب?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {



                            // connection conn = new connection();
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            conn.cmd= new SqlCommand("select cood from cood where Sec_No='" + textBox1.Text + "'", conn.con);
                            SqlDataReader drrr = conn.cmd.ExecuteReader();


                            while (drrr.Read())
                            {
                                acad6 = drrr.GetString(0);
                            }

                            acad5 = compo_date_record.Text + "/" + acad6.ToString() + "/" + no_stud_textBox1.Text;
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + textBox3.Text.ToString() + "' and subject_sec.sec_nudg= '" + textBox2.Text.ToString() + "' and subject_sec.sec_part ='" + textBox1.Text.ToString() + "' ", conn.con);
                            ds = new DataSet();
                            da.Fill(ds);
                            do1 = ds.Tables[0].Rows[0];
                            z1 = Convert.ToInt32(do1[0]);
                            if (z1 != 0)
                            {

                                string sql;
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();
                                // لاضافةالطالب الى جدول الطلاب الى التخصص بارقام متسلسلة
                                /* da = new SqlDataAdapter("select count(no_stud) from student2 where no_part = '" + no_part_comboBox1.Text+ "' ", conn.con);
                                 ds = new DataSet();
                                 da.Fill(ds);
                                 do1 = ds.Tables[0].Rows[0];
                                 int z = Convert.ToInt32(do1[0]);
                                  IDENTF = Convert.ToString(z + 1);
                                 */
                                /////////////////////////
                                // هذا الكود لاضافةالطالب الى جدول الطلاب 
                                sql = ("INSERT INTO student values(@no_stud,@name_stud, @nati,@sex,@place_birth,@datebirth,@qual,@type_qual,@avg_genral,@avg_place,@avg_date,@dvinity,@dvinity_num,@phone,@tel,@address,@e_mail,@master,@mas_phone,@frendd,@fre_phone,@system_learn,@job,@note,@del_stud,@date_record,@nike_name)");
                                SqlCommand Command = new SqlCommand(sql, conn.con);
                                Command.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = no_stud_textBox1.Text.Trim();
                                Command.Parameters.AddWithValue("@name_stud", SqlDbType.NVarChar).Value = name_textBox1.Text.Trim();
                                Command.Parameters.AddWithValue("@nati", SqlDbType.NVarChar).Value = nati_comboBox1.Text.Trim();
                                Command.Parameters.AddWithValue("@sex", SqlDbType.NVarChar).Value = sex_comboBox2.Text.Trim();
                                Command.Parameters.AddWithValue("@place_birth", SqlDbType.NVarChar).Value = p_birth_comboBox3.Text.Trim();
                                Command.Parameters.AddWithValue("datebirth", SqlDbType.NVarChar).Value = d_birth_comboBox4.Text.Trim();
                                Command.Parameters.AddWithValue("@qual", SqlDbType.NVarChar).Value = qual_textBox2.Text.Trim();
                                Command.Parameters.AddWithValue("@type_qual", SqlDbType.NVarChar).Value = type_qual_textBox3.Text.Trim();
                                Command.Parameters.AddWithValue("@avg_genral", SqlDbType.NVarChar).Value = avg_textBox4.Text.Trim();
                                Command.Parameters.AddWithValue("@avg_place", SqlDbType.NVarChar).Value = avg_place_textBox5.Text.Trim();
                                Command.Parameters.AddWithValue("@avg_date", SqlDbType.NVarChar).Value = avg_date_textBox6.Text.Trim();
                                Command.Parameters.AddWithValue("@dvinity", SqlDbType.NVarChar).Value = dvinity_comboBox5.Text.Trim();
                                Command.Parameters.AddWithValue("@dvinity_num", SqlDbType.NVarChar).Value = dvinity_num_textBox7.Text.Trim();
                                Command.Parameters.AddWithValue("@phone", SqlDbType.NVarChar).Value = phon_textBox8.Text.Trim();
                                Command.Parameters.AddWithValue("@tel", SqlDbType.NVarChar).Value = tel_textBox9.Text.Trim();
                                Command.Parameters.AddWithValue("@address", SqlDbType.NVarChar).Value = address_textBox10.Text.Trim();
                                Command.Parameters.AddWithValue("@e_mail", SqlDbType.NVarChar).Value = email_textBox11.Text.Trim();
                                Command.Parameters.AddWithValue("@master", SqlDbType.NVarChar).Value = master_textBox12.Text.Trim();
                                Command.Parameters.AddWithValue("@mas_phone", SqlDbType.NVarChar).Value = mas_phone_textBox13.Text.Trim();
                                Command.Parameters.AddWithValue("@frendd", SqlDbType.NVarChar).Value = frendd_textBox14.Text.Trim();
                                Command.Parameters.AddWithValue("@fre_phone", SqlDbType.NVarChar).Value = fre_phone_textBox15.Text.Trim();
                                Command.Parameters.AddWithValue("@system_learn", SqlDbType.NVarChar).Value = sys_learn_comboBox6.Text.Trim();
                                Command.Parameters.AddWithValue("@job", SqlDbType.NVarChar).Value = job_textBox16.Text.Trim();
                                Command.Parameters.AddWithValue("@note", SqlDbType.NVarChar).Value = note_textBox17.Text.Trim();
                                Command.Parameters.AddWithValue("@del_stud", SqlDbType.Bit).Value = chek;
                                Command.Parameters.AddWithValue("@date_record", SqlDbType.NVarChar).Value = compo_date_record.Text.Trim();
                                Command.Parameters.AddWithValue("@nike_name", SqlDbType.NVarChar).Value = text_nike_name.Text.Trim();

                                Command.ExecuteNonQuery();
                                Command.Parameters.Clear();


                                conn.con.Close();
                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();
                                ACADEMIK_textBox1.Text = acad5;
                                sql = ("INSERT INTO stud_sec VALUES(@no_stud,@no_dept,@no_part,@no_nudg,@no_class,@no_acadimek,@ze,@mq)");
                                SqlCommand Command1 = new SqlCommand(sql, conn.con);
                                Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = no_stud_textBox1.Text;
                                Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = textBox4.Text;
                                Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = textBox1.Text;
                                Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = textBox2.Text;
                                Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = textBox3.Text;
                                Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = ACADEMIK_textBox1.Text.Trim();
                                Command1.Parameters.AddWithValue("@ze", SqlDbType.Int).Value = 1;
                                Command1.Parameters.AddWithValue("@mq", SqlDbType.Int).Value = 0;
                                Command1.ExecuteNonQuery();
                                Command1.Parameters.Clear();

                                save = 1;
                                conn.con.Close();

                                /////////////////////////////////////

                                if (conn.con.State == ConnectionState.Open)
                                {
                                    conn.con.Close();
                                }
                                conn.con.Open();
                                da = new SqlDataAdapter("select count(no_sub) from subject_sec where subject_sec.sec_class='" + textBox3.Text.ToString() + "' and subject_sec.sec_nudg= '" + textBox2.Text.ToString() + "' and subject_sec.sec_part ='" + textBox1.Text.ToString() + "' ", conn.con);
                                ds = new DataSet();
                                da.Fill(ds);
                                do1 = ds.Tables[0].Rows[0];
                                int z = Convert.ToInt32(do1[0]);

                                //IDENTF = Convert.ToString(z + 1);
                                conn.con.Close();
                                for (int i = 1; i <= z; i++)
                                {


                                    string sqlSec3 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + textBox3.Text.ToString() + "' and subject_sec.sec_nudg= '" + textBox2.Text.ToString() + "' and subject_sec.sec_part ='" + textBox1.Text.ToString() + "' and subject_sec.forme =" + 0 + " ";

                                    SqlCommand cmd3 = new SqlCommand(sqlSec3, conn.con);
                                    conn.con.Open();
                                    SqlDataReader drr3 = cmd3.ExecuteReader();
                                    //////////////


                                    while (drr3.Read())
                                    {
                                        subcont = drr3.GetInt32(0);
                                    }
                                    conn.con.Close();

                                    conn.con.Open();

                                    string sql3 = ("INSERT INTO degree VALUES(@no_sub,@no_stud,@deg_doing_academic,@deg_middle,@deg_active,@deg_final,@deg_epoch_repeat,@rating,@al_case)");
                                    SqlCommand Command3 = new SqlCommand(sql3, conn.con);
                                    Command3.Parameters.AddWithValue("@no_sub", SqlDbType.Int).Value = subcont;
                                    Command3.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = Convert.ToInt32(no_stud_textBox1.Text.ToString());
                                    Command3.Parameters.AddWithValue("@deg_doing_academic", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@deg_middle", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@deg_active", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@deg_final", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@deg_epoch_repeat", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@rating", SqlDbType.NVarChar).Value = 0;
                                    Command3.Parameters.AddWithValue("@al_case", SqlDbType.Bit).Value = 0;

                                    Command3.ExecuteNonQuery();
                                    Command.Parameters.Clear();

                                    conn.con.Close();

                                    conn.con.Open();

                                    string sql4 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont + " and sec_class='" + textBox3.Text.ToString() + "' and sec_nudg= '" + textBox2.Text.ToString() + "' and sec_part ='" + textBox1.Text.ToString() + "' ";
                                    SqlCommand Command5 = new SqlCommand(sql4, conn.con);
                                    Command5.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 1;
                                    Command5.ExecuteNonQuery();
                                    Command5.Parameters.Clear();


                                    conn.con.Close();
                                }
                                for (int i = 1; i <= z; i++)
                                {


                                    if (conn.con.State == ConnectionState.Open)
                                    {
                                        conn.con.Close();
                                    }
                                    conn.con.Open();
                                    string sqlSec66 = "SELECT subject_sec.no_sub  FROM subject_sec where subject_sec.sec_class='" + textBox3.Text.ToString() + "' and subject_sec.sec_nudg= '" + textBox2.Text.ToString() + "' and subject_sec.sec_part ='" + textBox1.Text.ToString() + "' and subject_sec.forme =" + 1 + " ";

                                    SqlCommand cmd66 = new SqlCommand(sqlSec66, conn.con);
                                    //conn.con.Open();
                                    SqlDataReader drr66 = cmd66.ExecuteReader();
                                    //////////////


                                    while (drr66.Read())
                                    {
                                        subcont1 = drr66.GetInt32(0);
                                    }
                                    conn.con.Close();



                                    conn.con.Open();

                                    string sql55 = "UPDATE subject_sec SET forme = @forme where no_sub= " + subcont1 + " and sec_class='" + textBox3.Text.ToString() + "' and sec_nudg= '" + textBox2.Text.ToString() + "' and sec_part ='" + textBox1.Text.ToString() + "' ";
                                    SqlCommand Command55 = new SqlCommand(sql55, conn.con);
                                    Command55.Parameters.AddWithValue("@forme", SqlDbType.Int).Value = 0;
                                    Command55.ExecuteNonQuery();
                                    Command55.Parameters.Clear();


                                    conn.con.Close();
                                }
                                MessageBox.Show("تمت اضافة البيانات بنجاح");
                                clear();
                            }

                        }
                        else
                        {
                            MessageBox.Show("تم إلغاء عملية الاضافة");
                            if (MessageBox.Show("هل تريد القيام بعملية تحديث للصفحة?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            { 
                                clear(); 
                            }

                        }
                       


                    }



                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                        // goto sami;
                    }
                    
                }
            
            }
                
           else if(save==1)
            {
                //update table student
                // لتحديد حالة الطالب ان كان مجمد او مفعل
                int chek;
                if (del_st_checkbox1.Checked == true)
                { chek = 1; }
                else
                { chek = 0; }
                // sami:
                //    MessageBox.Show("يرجى اعادة المحاولة ");
                try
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
                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            string sql;
                            sql = "UPDATE student SET name_stud= @name_stud, nati= @nati,sex= @sex,place_birth= @place_birth,datebirth= @datebirth,qual= @qual"
                            + ",type_qual= @type_qual,avg_genral=@avg_genral,avg_place=@avg_place,avg_date=@avg_date,dvinity=@dvinity,dvinity_num= @dvinity_num"
                            + ",phone= @phone,tel= @tel,address= @address,e_mail= @e_mail,master=@master,mas_phone= @mas_phone,frendd=@frendd,fre_phone=@fre_phone"
                            + ",system_learn= @system_learn,job= @job,note=@note,del_stud=@del_stud,date_record=@date_record,nike_name=@nike_name  where no_stud= @no_stud";
                            SqlCommand Command = new SqlCommand(sql, conn.con);
                            Command.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = no_stud_textBox1.Text.Trim();
                            Command.Parameters.AddWithValue("@name_stud", SqlDbType.NVarChar).Value = name_textBox1.Text.Trim();
                            Command.Parameters.AddWithValue("@nati", SqlDbType.NVarChar).Value = nati_comboBox1.Text.Trim();
                            Command.Parameters.AddWithValue("@sex", SqlDbType.NVarChar).Value = sex_comboBox2.Text.Trim();
                            Command.Parameters.AddWithValue("@place_birth", SqlDbType.NVarChar).Value = p_birth_comboBox3.Text.Trim();
                            Command.Parameters.AddWithValue("@datebirth", SqlDbType.NVarChar).Value = d_birth_comboBox4.Text.Trim();
                            Command.Parameters.AddWithValue("@qual", SqlDbType.NVarChar).Value = qual_textBox2.Text.Trim();
                            Command.Parameters.AddWithValue("@type_qual", SqlDbType.NVarChar).Value = type_qual_textBox3.Text.Trim();
                            Command.Parameters.AddWithValue("@avg_genral", SqlDbType.NVarChar).Value = avg_textBox4.Text.Trim();
                            Command.Parameters.AddWithValue("@avg_place", SqlDbType.NVarChar).Value = avg_place_textBox5.Text.Trim();
                            Command.Parameters.AddWithValue("@avg_date", SqlDbType.NVarChar).Value = avg_date_textBox6.Text.Trim();
                            Command.Parameters.AddWithValue("@dvinity", SqlDbType.NVarChar).Value = dvinity_comboBox5.Text.Trim();
                            Command.Parameters.AddWithValue("@dvinity_num", SqlDbType.NVarChar).Value = dvinity_num_textBox7.Text.Trim();
                            Command.Parameters.AddWithValue("@phone", SqlDbType.NVarChar).Value = phon_textBox8.Text.Trim();
                            Command.Parameters.AddWithValue("@tel", SqlDbType.NVarChar).Value = tel_textBox9.Text.Trim();
                            Command.Parameters.AddWithValue("@address", SqlDbType.NVarChar).Value = address_textBox10.Text.Trim();
                            Command.Parameters.AddWithValue("@e_mail", SqlDbType.NVarChar).Value = email_textBox11.Text.Trim();
                            Command.Parameters.AddWithValue("@master", SqlDbType.NVarChar).Value = master_textBox12.Text.Trim();
                            Command.Parameters.AddWithValue("@mas_phone", SqlDbType.NVarChar).Value = mas_phone_textBox13.Text.Trim();
                            Command.Parameters.AddWithValue("@frendd", SqlDbType.NVarChar).Value = frendd_textBox14.Text.Trim();
                            Command.Parameters.AddWithValue("@fre_phone", SqlDbType.NVarChar).Value = fre_phone_textBox15.Text.Trim();
                            Command.Parameters.AddWithValue("@system_learn", SqlDbType.NVarChar).Value = sys_learn_comboBox6.Text.Trim();
                            Command.Parameters.AddWithValue("@job", SqlDbType.NVarChar).Value = job_textBox16.Text.Trim();
                            Command.Parameters.AddWithValue("@note", SqlDbType.NVarChar).Value = note_textBox17.Text.Trim();
                            Command.Parameters.AddWithValue("@del_stud", SqlDbType.Bit).Value = chek;
                            Command.Parameters.AddWithValue("@date_record", SqlDbType.NVarChar).Value = compo_date_record.Text.Trim();
                            Command.Parameters.AddWithValue("@nike_name", SqlDbType.NVarChar).Value = text_nike_name.Text.Trim();

                            Command.ExecuteNonQuery();
                            Command.Parameters.Clear();
                            conn.con.Close();
                            /////////////////////////////

                            if (conn.con.State == ConnectionState.Open)
                            {
                                conn.con.Close();
                            }
                            conn.con.Open();
                            // sql1 = "UPDATE stud_sec SET sec_dept=@no_dept,sec_part= @no_part,sec_nudg= @no_nudg,sec_class= @no_class,no_acadimek= @no_acadimek where no_stud= @no_stud";
                            // sql1 = "UPDATE stud_sec SET no_acadimek= @no_acadimek where no_stud= @no_stud";
                            // SqlCommand Command1 = new SqlCommand(sql1, conn.con);
                            // Command1.Parameters.AddWithValue("@no_stud", SqlDbType.Int).Value = no_stud_textBox1.Text;
                            //  Command1.Parameters.AddWithValue("@no_dept", SqlDbType.Int).Value = textBox1.Text;
                            // Command1.Parameters.AddWithValue("@no_part", SqlDbType.Int).Value = textBox2.Text;
                            // Command1.Parameters.AddWithValue("@no_nudg", SqlDbType.Int).Value = textBox3.Text;
                            // Command1.Parameters.AddWithValue("@no_class", SqlDbType.Int).Value = textBox4.Text;
                            //  Command1.Parameters.AddWithValue("@no_acadimek", SqlDbType.NVarChar).Value = ACADEMIK_textBox1.Text;
                            //  Command1.ExecuteNonQuery();
                            // Command.Parameters.Clear();
                            MessageBox.Show("تمت عملية تعديل البيانات بنجاح");
                            conn.con.Close();

                        }
                        else
                        {
                            MessageBox.Show("تم إلغاء عملية التعديل");
                        }
                        clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                    //goto sami;
                }
          
            
            }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
     // هذا الكود لتوليد رقم الطالب الى جدول الطلاب 2

           connection conn = new connection();
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            try
            {
                da = new SqlDataAdapter("select max(no_stud) from student ", conn.con);
                ds = new DataSet();
                da.Fill(ds);
                do1 = ds.Tables[0].Rows[0];
                z = Convert.ToInt32(do1[0]);
            }
            catch (Exception ex) { z = 0; }
            if (z ==0)
            {
                no_stud_textBox1.Text  = (1).ToString();
            }
            else
            {
                no_stud_textBox1.Text = Convert.ToString(z + 1);
            }
            save = 2;
            del_st_checkbox1.Checked = true;
            del_st_checkbox1.Enabled = false;
        }

        private void Dept_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

      

        private void Part_comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
         
        }

        private void pirod_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
         /*   connection conn = new connection();
            da = new SqlDataAdapter("select pirod.[no_pirod] from pirod where pirod.[name_pirod]= '" + pirod_comboBox1.Text + "' ", conn.con);
            ds = new DataSet();
            da.Fill(ds);
            no_pirod_comboBox1.DisplayMember = "no_pirod";
            no_pirod_comboBox1.DataSource = ds.Tables[0];
          */
           
        }

        private void button5_Click(object sender, EventArgs e)
        {

          
        }

        private void nudg_name_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

       
        }

        private void button6_Click(object sender, EventArgs e)
        {
         
           
           
        }

        private void name_textBox1_TextChanged(object sender, EventArgs e)
        {
        
          if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text=="")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }

            
        }

        private void nati_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void no_stud_textBox1_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
            
        }

        private void p_birth_comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void d_birth_comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void sex_comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void dvinity_comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void dvinity_num_textBox7_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void qual_textBox2_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void sys_learn_comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

       

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            clear();
        }

       

        private void no_pirod_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void no_part_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void class_name_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void nudg_num_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void no_dept_comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void class_no_comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

       

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void ACADEMIK_textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void name_textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
           

             if(e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
            e.Handled=true;
            }
        }

        private void dvinity_num_textBox7_KeyPress(object sender, KeyPressEventArgs e)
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

        private void avg_textBox4_KeyPress(object sender, KeyPressEventArgs e)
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

        private void phon_textBox8_KeyPress(object sender, KeyPressEventArgs e)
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

        private void tel_textBox9_KeyPress(object sender, KeyPressEventArgs e)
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

        private void mas_phone_textBox13_KeyPress(object sender, KeyPressEventArgs e)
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

        private void fre_phone_textBox15_KeyPress(object sender, KeyPressEventArgs e)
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

        private void qual_textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void type_qual_textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void avg_place_textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void job_textBox16_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void address_textBox10_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void master_textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void frendd_textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void note_textBox17_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void text_nike_name_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void master_textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void mas_phone_textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void sex_comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void sex_comboBox2_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void p_birth_comboBox3_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void nati_comboBox1_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void d_birth_comboBox4_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void phon_textBox8_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void dvinity_comboBox5_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void type_qual_textBox3_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void avg_textBox4_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void avg_place_textBox5_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void avg_date_textBox6_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }

        private void address_textBox10_TextChanged(object sender, EventArgs e)
        {
            if (no_stud_textBox1.Text == "" || name_textBox1.Text == "" || nati_comboBox1.Text == "" || sex_comboBox2.Text == "" || p_birth_comboBox3.Text == "" || d_birth_comboBox4.Text == "" || qual_textBox2.Text == "" || type_qual_textBox3.Text == "" || avg_textBox4.Text == "" || avg_place_textBox5.Text == "" || avg_date_textBox6.Text == "" || dvinity_comboBox5.Text == "" || dvinity_num_textBox7.Text == "" || address_textBox10.Text == "")
            {
                button4.Enabled = false;
            }
            else { button4.Enabled = true; }
        }
    }


}

  


