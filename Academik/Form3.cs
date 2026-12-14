using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Academik
{
    public partial class Form3 : Form
    {
        public int upd0;
        public string upd;
        public Form3()
        {
            InitializeComponent();
        }

     /*  public void clear()
        {
            foreach (Control c in panel1.Controls)
            {
                if ((c is GroupBox))
                {
                    foreach (Control e in c.Controls)
                        if ((e is TextBox) || (e is ComboBox))
                            e.Text = "";
                }
                c.Text = "";
            }

        }*/

        private void Form3_Load(object sender, EventArgs e)
        {
            frast1 frm1 = new frast1();
         
           connection conn = new connection();

           string sqlSec = "SELECT *FROM student WHERE name_stud ='" + upd + "' and no_stud='" + upd0 + "' ";

           SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
           conn.con.Open();
           SqlDataReader drr = cmd.ExecuteReader();
       
           try
           {
               UserControl4_student user4 = new UserControl4_student();
               Button f = new Button();
               TabPage newPage = new TabPage(frm1.button9.Text);
               Form3 frm3 = new Form3();


               string SecType1;


               drr.Read();

               {


                   SecType1 = drr.GetString(1);
    
                   user4.no_stud_textBox1.Text = drr.GetInt32(0).ToString();
                   user4.name_textBox1.Text = drr.GetString(1);
                   user4.nati_comboBox1.Text = drr.GetString(2);
                   user4.sex_comboBox2.Text = drr.GetString(3);
                   user4.p_birth_comboBox3.Text = drr.GetString(4);
                   user4.d_birth_comboBox4.Text = drr.GetString(5);
                   user4.qual_textBox2.Text = drr.GetString(6);
                   user4.type_qual_textBox3.Text = drr.GetString(7);
                   user4.avg_textBox4.Text = drr.GetString(8);
                   user4.avg_place_textBox5.Text = drr.GetString(9);
                   user4.avg_date_textBox6.Text = drr.GetString(10);
                   user4.dvinity_comboBox5.Text = drr.GetString(11);
                   user4.dvinity_num_textBox7.Text = drr.GetString(12);
                   user4.phon_textBox8.Text = drr.GetString(13);
                   user4.tel_textBox9.Text = drr.GetString(14);
                   user4.address_textBox10.Text = drr.GetString(15);
                   user4.email_textBox11.Text = drr.GetString(16);
                   user4.master_textBox12.Text = drr.GetString(17);

                   user4.mas_phone_textBox13.Text = drr.GetString(18);
                   user4.frendd_textBox14.Text = drr.GetString(19);
                   user4.fre_phone_textBox15.Text = drr.GetString(20);
                   user4.sys_learn_comboBox6.Text = drr.GetString(21);
                   user4.job_textBox16.Text = drr.GetString(22);
                   user4.note_textBox17.Text = drr.GetString(23);
                  // user4.del_st_checkbox1.Checked = false;
                   user4.del_st_checkbox1.Enabled = true;
                   user4.save = 1;
                   if (drr.GetBoolean(24) == Convert.ToBoolean(1))
                   {
                       user4.del_st_checkbox1.Checked = true;
                   }
                   else if (drr.GetBoolean(24) == Convert.ToBoolean(0))
                   {
                       user4.del_st_checkbox1.Checked = false;
                   }
                   this.Controls.Add(user4);
               }
           }
           catch (Exception ex)
           { //MessageBox.Show(ex.Message);
           }
          
        }
    }
}
