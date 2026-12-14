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
    public partial class degree_sub : Form
    {
        public int deg1;
        public int deg9;
        public int deg2;
        public int deg3;
        public int i;
        public float deg33;
        public int deg4;

        public int z=0;
        public int z1 = 0;
        public float z2 = 0;
        public int zz;
        public int deg5;
        public string deg11;
        public int deg6;
        public int deg7;
        public int deg8;
        public string deg15;
        public string deg10;
        public string deg13;
        public string deg12;
        connection conn = new connection();
        public degree_sub()
        {
            InitializeComponent();
        }

        private void degree_sub_Load(object sender, EventArgs e)
        {
            button1.Hide();
            
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            SqlCommand cmd9 = new SqlCommand("select count(student.no_stud) from subject_sec,subject,degree,stud_sec,student where subject_sec.no_sub = subject.no_sub and subject.no_sub = degree.no_sub and student.no_stud = stud_sec.no_stud and degree.no_stud = student.no_stud and degree.no_stud = stud_sec.no_stud and subject_sec.sec_part = stud_sec.sec_part and subject_sec.sec_nudg = stud_sec.sec_nudg and subject_sec.sec_class = stud_sec.sec_class", conn.con);
            SqlDataReader dr9 = cmd9.ExecuteReader();

            while (dr9.Read())
            {
                deg3 = dr9.GetInt32(0);
              

            }
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();
            SqlCommand cmd = new SqlCommand("select student.no_stud,student.name_stud from stud_sec,student where  stud_sec.sec_class =" + deg9 + " and stud_sec.no_stud =student.no_stud", conn.con);
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            DataGridViewRow ss = new DataGridViewRow();
            DataGridViewColumn ssq = new DataGridViewColumn();
            DataGridViewTextBoxColumn aaz=new DataGridViewTextBoxColumn();
            //DataGridViewCell zzzzz=new DataGridViewColumn();
            while(dr.Read())
            {
                deg1 = dr.GetInt32(0);
                deg10 = dr.GetString(1);
                //dataGridView1.Columns.Add(ssq.Index);
                dataGridView1.Rows.Add(ss + (i).ToString());
                
                 //dataGridView1.Rows[i].Cells.Add(deg10);
              
               // dataGridView1.Columns.Add(aaz + (i+1).ToString());
                dataGridView1.Columns[1].HeaderText = "";
                dataGridView1.Rows[i].Cells[0].Value = i + 1;
                dataGridView1.Columns[1].Name="mmm";
                dataGridView1.Columns[1].HeaderText = "أسم الطالب";
                    dataGridView1.Rows[i].Cells[1].Value = deg10;
                   
                    zzzz(deg1,i);
                    dataGridView1.Columns[z1 - 3].HeaderText = "مجموع الدرجات";
                    dataGridView1.Rows[i].Cells[z1-3].Value = deg33;
                    string nn;
                    z2 = float.Parse((deg33 / deg4).ToString());
                    if (z2 >= 90)
                    { deg15 = "ممتاز"; }
                    else if ((z2 >= 80) & (z2 < 90))
                    { deg15 = "جيدجدا"; }
                    else if (z2 >= 70 & z2 < 80)
                    { deg15 = "جيد"; }
                    else if (z2 >= 60 & z2 < 70)
                    { deg15 = "مقبول"; }
                    else if (z2 >= 50 & z2 < 60)
                    { deg15 = "ضعيف"; }
                    else if (z2 < 50)
                    { deg15 = "راسب";
                  
                    }
                    dataGridView1.Columns[z1 - 2].HeaderText = "المعدل";
                    dataGridView1.Rows[i].Cells[z1 - 2].Value = z2;
                    dataGridView1.Columns[z1 - 1].HeaderText = "التقدير";
                    dataGridView1.Rows[i].Cells[z1 - 1].Value = deg15;
                    deg33 = 0;
                    i++;
             
                
            
            }
        }
        public void zzzz(int mm,int t)
        {
            connection conn = new connection();
            conn.con.Open();
            SqlCommand cmd14 = new SqlCommand("select count(subject.no_sub)from subject_sec,subject,degree,stud_sec where degree.no_sub = subject_sec.no_sub and subject_sec.no_sub = subject.no_sub and degree.no_stud =" + mm + " and  degree.no_stud = stud_sec.no_stud and subject_sec.sec_class =" + deg9 + " and stud_sec.sec_class =" + deg9 + "", conn.con);
          
            SqlDataReader dr14 = cmd14.ExecuteReader();

            while (dr14.Read())
            {
                deg4 = dr14.GetInt32(0);
            }

            
                conn.con.Close();
           
            conn.con.Open();
            deg8 = 0;
            SqlCommand cmd1 = new SqlCommand("select subject.name_sub_ar,degree.deg_epoch_repeat from subject_sec,subject,degree,stud_sec,student where degree.no_sub = subject_sec.no_sub and subject_sec.no_sub = subject.no_sub and degree.no_stud =" + mm + " and  degree.no_stud = stud_sec.no_stud and stud_sec.no_stud = student.no_stud and subject_sec.sec_class =" + deg9 + " and stud_sec.sec_class =" + deg9 + "", conn.con);
           
           // SqlCommand cmd1 = new SqlCommand("select , from subject_sec,subject,degree,stud_sec,student where subject_sec.no_sub = subject.no_sub and subject.no_sub = degree.no_sub and student.no_stud = stud_sec.no_stud and degree.no_stud =" + mm + " and degree.no_stud = student.no_stud and degree.no_stud = stud_sec.no_stud and subject_sec.sec_class =" + deg9 + " and stud_sec.sec_class =" + deg9 + "", conn.con);
            SqlDataReader dr1 = cmd1.ExecuteReader();
            int i = 0;
            DataGridViewColumn aa = new DataGridViewColumn();
              DataGridViewTextBoxColumn aa1 = new DataGridViewTextBoxColumn();
              DataGridViewColumn ssq = new DataGridViewColumn();
            while (dr1.Read())
            {
                deg12 = dr1.GetString(1);
                deg11 = dr1.GetString(0);
                dataGridView1.ColumnCount = deg4+5;
                //dataGridView1.Columns.Add(aa);
                if (i < 10)
                {
                  //dataGridView1.Columns.Add(aa1);

                   // dataGridView1.ColumnCount = deg4;
                    dataGridView1.Columns[i + 2].Name = "mmm" + (i).ToString();
                    dataGridView1.Columns[i+2].HeaderText = deg11;
                    int ff = Convert.ToInt32(deg12.ToString());
                    if (ff < 50)
                    {
                        dataGridView1.Rows[t].Cells[i + 2].Value =  deg12 + "*";
                       
                    }
                    else
                    {
                        dataGridView1.Rows[t].Cells[i + 2].Value = deg12;
                    }
                    i++;
                    deg33 = deg33 + Convert.ToInt32(deg12);

                }

                z1 = deg4 + 5;

                deg8 = deg8 + 1;
            }
            for (int b = deg8; b == dataGridView1.Rows[t].Cells.Count; b++)
            {
                dataGridView1.Columns[b].Visible=false;
            }
            conn.con.Close();
        
        
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // PrintDGV.Print_DataGridView(dataGridView1);
           // dataGridView1.Pa.Controls.Add(dataGridView1);
           // printPreviewControl1.Controls.Add(dataGridView1);
           // pageSetupDialog1.ShowDialog(dataGridView1);
            printPreviewDialog1.ShowDialog();

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int width = 0;
            int height = 0;
            int x = 0;
            int y = 0;
            int rowheight = 0;
            int columnwidth = 0;

            StringFormat str = new StringFormat();
            str.Alignment = StringAlignment.Near;
            str.LineAlignment = StringAlignment.Center;
            str.Trimming = StringTrimming.EllipsisCharacter;
            Pen p = new Pen(Color.Black, 2.5f);
            //e.Graphics.DrawRectangle(p,dataGridView1.Bounds);

            //printPreviewDialog1.Document=printDocument1;
            //e.Graphics.DrawString("Hi this a test print", new Font(Font.SystemFontName,10.5f), Brushes.Black, new PointF(250.0f, 250.0f));
            //e.Graphics.DrawImage((Image)bm,new Point(10,10));

            #region Draw Column 1

            e.Graphics.FillRectangle(Brushes.LightGray, new Rectangle(100, 100, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height));
            e.Graphics.DrawRectangle(Pens.Black, 100, 100, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height);
            e.Graphics.DrawString(dataGridView1.Columns[0].HeaderText, dataGridView1.Font, Brushes.Black, new RectangleF(100, 100, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height), str);

            #endregion

            #region Draw column 2

            e.Graphics.FillRectangle(Brushes.LightGray, new Rectangle(100 + dataGridView1.Columns[0].Width, 100, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height));
            e.Graphics.DrawRectangle(Pens.Black, 100 + dataGridView1.Columns[0].Width, 100, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height);
            e.Graphics.DrawString(dataGridView1.Columns[1].HeaderText, dataGridView1.Font, Brushes.Black, new RectangleF(100 + dataGridView1.Columns[0].Width, 100, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height), str);

            width = 100 + dataGridView1.Columns[0].Width;
            height = 100;
            //variable i is declared at class level to preserve the value of i if e.hasmorepages is true
            while (i < dataGridView1.Rows.Count)
            {
                if (height > e.MarginBounds.Height)
                {
                    height = 100;
                    width = 100;
                    e.HasMorePages = true;
                    return;
                }
               
                    height += dataGridView1.Rows[i].Height;
                    e.Graphics.DrawRectangle(Pens.Black, 100, height, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height);
                    e.Graphics.DrawString(dataGridView1.Rows[i].Cells[0].FormattedValue.ToString(), dataGridView1.Font, Brushes.Black, new RectangleF(100, height, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height), str);

                    e.Graphics.DrawRectangle(Pens.Black, 100 + dataGridView1.Columns[0].Width, height, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height);
                if(i<9)    
                e.Graphics.DrawString(dataGridView1.Rows[i].Cells[0].Value.ToString(), dataGridView1.Font, Brushes.Black, new RectangleF(100 + dataGridView1.Columns[0].Width, height, dataGridView1.Columns[0].Width, dataGridView1.Rows[0].Height), str);

                    width += dataGridView1.Columns[0].Width;
              
                i++;
            }

            #endregion

         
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
