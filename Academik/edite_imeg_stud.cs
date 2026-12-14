using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Design;

using System.IO;




namespace Academik
{
    public partial class edite_imeg_stud : UserControl
    {
        connection conn = new connection();
        string img;
        string img1, img2;
        string ws;
        public edite_imeg_stud()
     
        {
            InitializeComponent();
        }

        private void تحريرالصور_Load(object sender, EventArgs e)
        {
            /*frast ss = new frast();
            conn.da = new SqlDataAdapter("select no_stud,name_stud from student", conn.con);
            conn.ds = new DataSet();
            conn.da.Fill(conn.ds);
            // comboBox1.DataSource = conn.ds.Tables[0];
            comboBox1.DataSource = conn.ds.Tables[0]; ;
            comboBox1.DisplayMember = "name_stud";
            comboBox1.ValueMember = "no_stud";
             */

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (textBox5.Text == "")
            {
                textBox1.Text = null;
                textBox2.Text = null;
                textBox3.Text = null;
                comboBox1.Text = null;
                pictureBox2.Image = null;
                pictureBox1.Image = null;
            }
            else
            {
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                //////////////كود استدعاء البيانات الاسم ورقم الطالب في الكمبو بوكس////////////////


                conn.da = new SqlDataAdapter("select no_stud,name_stud from student where name_stud like '" + textBox5.Text + "%'", conn.con);
                conn.ds = new DataSet();
                conn.da.Fill(conn.ds);
                // comboBox1.DataSource = conn.ds.Tables[0];
                comboBox1.DataSource = conn.ds.Tables[0];
                comboBox1.DisplayMember = "name_stud";
                comboBox1.ValueMember = "no_stud";

            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        { ////////////////////كود استدعاء البيانات الطالب مع الصوره ////////////////////////
           connection conn = new connection();
           if (conn.con.State == ConnectionState.Open)
           {
               conn.con.Close();
           }
           conn.con.Open();
           
               textBox1.Text = "";
               textBox2.Text = "";
               pictureBox1.Image = null;
               pictureBox2.Image = null;

               string sqlSec = "SELECT student.no_stud,student.name_stud,pictuer.pict,pictuer.no_stud,stud_sec.no_acadimek FROM student,stud_sec,pictuer WHERE student.no_stud=" + comboBox1.SelectedValue + " and  pictuer.no_stud=" + comboBox1.SelectedValue + " ";

               SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
             


               SqlDataReader drr = cmd.ExecuteReader();
               // ds = new DataSet();
               // da.Fill(ds);

try
           {
                drr.Read();
               {

                   textBox1.Text = drr.GetString(1);
                   textBox2.Text = drr.GetString(4);

                   pictureBox2.Image = Image.FromFile(drr.GetString(2));
               }
               conn.con.Close();
             
           }

           catch (Exception ex)
           {
               MessageBox.Show("لايوجد صوره للطالب يرجى ادراج صوره");
           };
               
           
         
             
        
}
        private void button2_Click(object sender, EventArgs e)
        {
            connection conn = new connection();
            string sql;
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("ادرج الصوره الطالب اولاً");
            }
            else if(pictureBox2.Image != null)
            { img2 = comboBox1.Text;

            img1 = "D:\\academic database\\Academik\\img stud";

            {
                if (Convert.ToString(System.IO.Directory.Equals(img1, System.IO.FileAttributes.Hidden)) == "")
                { }
                else
                {

                    System.IO.Directory.CreateDirectory(img1);///$
                    // Abbas = Abbas + "\\Database-BackUp" + namedatee + ".mdf";
 pictureBox2.Image.Save(img1 + "\\" + comboBox1.Text + ".Jpeg", ImageFormat.Jpeg);
                }

               
                textBox3.Text = (img1 + "\\" + comboBox1.Text + ".Jpeg");

                //OFD.SafeFileName(ser.MapPath("~") + "/img/" + file.FileName.ToString());
            }
            }

                /////// لحفظ مسار الصوره المتغير img.ToString() ////////

                ////////////////////////////////////     


                //img.Save(filePath);
                //File.Copy("c:\\");
                //////////////////////////////////////////
                /* try
                 {

                     Bitmap b = new Bitmap("img");

                     b.Save("D:\academic database\Academik\img stud");

                     Bitmap b = new Bitmap(@"C:\Documents and Settings\Desktop\7506.jpg");

                     b.Save(@"C:\Extract\test.jpg");
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show(ex.Message);
                 }  
          
     ////////////////
                 Bitmap bitmap1 = new Bitmap(@"C:\imageFile");

                 using (SaveFileDialog sfd = new SaveFileDialog())
                 {
                     sfd.Filter = "Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*";
                     if (sfd.ShowDialog(this) == DialogResult.OK)
                     {
                         bitmap1.Save(sfd.FileName, ImageFormat.Png);
                     }
                 }
                 * 
                 * 
     */
                /////////////////////////////////////////////////////////////
              
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();
                   
                    sql = (" INSERT INTO pictuer ([no_stud],[pict])VALUES('" + comboBox1.SelectedValue + "','" + textBox3.Text.ToString() + "' )");

                    SqlCommand Command = new SqlCommand(sql, conn.con);
                    Command.ExecuteNonQuery();
conn.con.Close();
                    MessageBox.Show("تم حفظ الصوره");
                    
            }
        

        private void button1_Click(object sender, EventArgs e)
        {
            /////////////img كود استعراض الصوره وحفظ مسار الصوره في متغير    ///////////////////
            
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*";
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(OFD.FileName);
                pictureBox2.Image = Image.FromFile(OFD.FileName);
                img = OFD.FileName.ToString();
            }
            
           
        }



        private void azz()
        {
            MessageBox.Show("  انقر على زر ادراج صوره ");
        }
        private void button4_Click(object sender, EventArgs e)
        {


            if (comboBox1.Text == "")
            {

                MessageBox.Show("  ابحث عن لطالب اولا ");
            }
            else if (MessageBox.Show("هل تريد بالفعل استبدال صوره للطالب المحدد ? ادرج الصوره الطالب اولاً", "تخذير", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                pictureBox1.Image = null;
                pictureBox2.Image = null;

               // azz();

                connection conn = new connection();
                try
                {
                    string sql;
                
                    if (pictureBox2.Image == null)
                    {
                        MessageBox.Show("لا يوجد صوره للطالب ");
                    }
                    else
                    {
                        img1 = "D:\\academic database\\Academik\\img stud";

                        {
                            if (Convert.ToString(System.IO.Directory.Equals(img1, System.IO.FileAttributes.Hidden)) == "")
                            { }
                            else
                            {

                                System.IO.Directory.CreateDirectory(img1);///$
                                // Abbas = Abbas + "\\Database-BackUp" + namedatee + ".mdf";
                                pictureBox2.Image.Save(img1 + "\\" + comboBox1.Text + ".Jpeg", ImageFormat.Jpeg);
                            }


                            textBox3.Text = (img1 + "\\" + comboBox1.Text + ".Jpeg");
                        }
                        if (conn.con.State == ConnectionState.Open)
                        {
                            conn.con.Close();
                        }
                        conn.con.Open();

                        sql = ("UPDATE pictuer SET [pict]='" + textBox3.Text.ToString() + "' where pictuer.[no_stud]='" + comboBox1.SelectedValue + "'");
                        SqlCommand command1 = new SqlCommand(sql, conn.con);
                        command1.ExecuteNonQuery();
                        conn.con.Close();
                        MessageBox.Show("تمت العملية بنجاح");


                        textBox1.Text = "";
                        textBox2.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());

                }
            }
        }
              
             /*    pictureBox2.Image = null;
                textBox3.Text = "";
                //pictureBox2.Image = null;
                OpenFileDialog OFDd = new OpenFileDialog();
                OFDd.Filter = "Image Files(*.BMP;*.JPG)|*.BMP;*.JPG|All files (*.*)|*.*";
                if (OFDd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(OFDd.FileName);
                    pictureBox2.Image = Image.FromFile(OFDd.FileName);
                    img = OFDd.FileName.ToString();

                }
                    img2 = comboBox1.Text;

                    img1 = "D:\\academic database\\Academik\\img stud";

                    {
                        if (Convert.ToString(System.IO.Directory.Equals(img1, System.IO.FileAttributes.Hidden)) == "")
                        { }
                        else
                        { 
                            

                            System.IO.Directory.CreateDirectory(img1);///$

                            img1 = img1 + "\\" + comboBox1.Text + ".Jpeg";
                            ws = "\\" + comboBox1.Text + ".Jpeg";
                            // Abbas = Abbas + "\\Database-BackUp" + namedatee + ".mdf";

                        }
                        pictureBox1.Image = null;
                        pictureBox2.Image = null;
                       // System.IO.File.Delete(img1);
                        System.IO.File.Copy(img1, img1);
                       // pictureBox1.Image.Save(img1 + "\\" + comboBox1.Text + ".Jpeg", ImageFormat.Jpeg);
                        textBox3.Text = img1;
                    
                    }
                
                       
                        //OFD.SafeFileName(ser.MapPath("~") + "/img/" + file.FileName.ToString());
                    
                */
                
            
/*
              
 ws = (img1 + "\\" + comboBox1.Text + ".Jpeg");
                        sql = "DELETE FROM pictuer WHERE pictuer.[no_stud]= " + comboBox1.SelectedValue + "";
                        SqlCommand Command = new SqlCommand(sql, conn.con);
                        // Command.Parameters.Add("pictuer.no_stud", comboBox1.SelectedValue);
                        Command.ExecuteNonQuery();
                        conn.con.Close();
                        System.IO.File.Delete(ws);
                        MessageBox.Show("تم حذف الصوره");
                        pictureBox2.Image = null;
                        pictureBox1.Image = null;
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
                string sqlSec = "SELECT student.no_stud,student.name_stud,pictuer.pict,pictuer.no_stud,stud_sec.no_acadimek FROM student,stud_sec,pictuer WHERE student.no_stud=" + comboBox1.SelectedValue + " and  pictuer.no_stud=" + comboBox1.SelectedValue + " and stud_sec.no_stud=pictuer.no_stud ";

                SqlCommand cmd = new SqlCommand(sqlSec, conn.con);



                SqlDataReader drr = cmd.ExecuteReader();
                // ds = new DataSet();
                // da.Fill(ds);


                while (drr.Read())
                {

                    textBox1.Text = drr.GetString(1);
                    textBox2.Text = drr.GetString(4);

                    pictureBox2.Image = Image.FromFile(drr.GetString(2));
                }

                conn.con.Close();
            }
        }

                    sql = "DELETE FROM pictuer WHERE pictuer.[no_stud]= " + comboBox1.SelectedValue + "";
                    SqlCommand Command = new SqlCommand(sql, conn.con);
                    // Command.Parameters.Add("pictuer.no_stud", comboBox1.SelectedValue);
                    Command.ExecuteNonQuery();
                    conn.con.Close();
                    MessageBox.Show("تم حذف الصوره");
                    pictureBox2.Image = null;
                    pictureBox1.Image = null;
 */ 
                
            
           
            /*
           
             */ 
       

        private void button5_Click(object sender, EventArgs e)
        {
            //////////////////  كود تكبير الصوره  /////////////////
            string sqlSec = "SELECT student.no_stud,student.name_stud,pictuer.pict,pictuer.no_stud FROM student,stud_sec,pictuer WHERE student.no_stud=" + comboBox1.SelectedValue + "  and pictuer.no_stud=" + comboBox1.SelectedValue + " and pictuer.no_stud=student.no_stud  ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Close();
            conn.con.Open();
            SqlDataReader dpp = cmd.ExecuteReader();
            try
            {
                dpp.Read();
                {


                    pictureBox1.Image = Image.FromFile(dpp.GetString(2));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("لايوجد صوره للطالب يرجى ادراج صوره");
            };
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {

        }

    
           

      
        }
    }
