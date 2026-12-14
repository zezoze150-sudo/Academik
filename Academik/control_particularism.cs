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
    public partial class control_particularism : UserControl
    {
        public string SecPrnt;
        public int Secparent_2;
        public int Secparent_3;
        public int Secparent_3_1;
        public int Secparent_4;
        public int Secparent_4_1;
        public int Secparent_5;
        public int Secparent_5_1;


        public int SeC;

        frast1 frs = new frast1();
        
        
        public string SecName;
        public int SecNo;
        public string Sectype;
        public string NodeName;
        public SqlDataAdapter da;
        public CurrencyManager currManager;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public control_particularism()
        {
            InitializeComponent();
        }

        private void UserControl4_Load(object sender, EventArgs e)
        {
            textBox3.Hide();
            textBox4.Hide();
            frs.treeView1.Nodes.Clear();
            frs.textBox3.Text = "fffff";
            frs.str4();
            
            treeView1.Visible = false;
            connection conn = new connection();

           
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();


            SqlCommand cmd = new SqlCommand("SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=0", conn.con);
            SqlDataReader dr = cmd.ExecuteReader();

            dr.Read();

            if (dr.HasRows == false)
            {
                MessageBox.Show("لا يوجد تصنيف  يجب إضافة التصنيف الرئيسي ");

            }

            else
            {


                int SecNo = dr.GetInt32(0);
                string SecName = dr.GetString(1);
                SecPrnt = dr.GetInt32(2).ToString();
                string SecType = dr.GetString(3);

                //TreeNode ff = treeView1.Nodes.Add(SecName);

                                GetSections(SecNo);

            }

        }
        private void GetSections(int c)
        {
            frast1 ss = new frast1();
           
            connection conn = new connection();
            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Type='" + "قسم" + "' and Sec_Parent=" + c;

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            try
            {
                int SecNo;

                string SecType;
                while (drr.Read())
                {
                    SecNo = drr.GetInt32(0);

                    SecName = drr.GetString(1);
                    SecPrnt = drr.GetInt32(2).ToString();
                    SecType = drr.GetString(3);
                    TreeNode tn1 =treeView1.Nodes.Add(SecName);

                    tn1.Tag = SecPrnt;

                    if (SecType == (Convert.ToInt32(0)).ToString())
                    {
                        tn1.ImageIndex = 136;
                        tn1.SelectedImageIndex = 136;

                    }

                    else { tn1.ImageIndex = 1; }


                 
                   // GetSections(tn1, SecNo);


                }
              


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.con.Close(); }
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {

            connection conn = new connection();
            if (textBox1.Text == "")
            {
                MessageBox.Show("الرجاء ادخال خانة الكود");
            }
           else if (textBox1.Text != "")
            {


                if (MessageBox.Show("هل تريد اضافة تخصص جديد ", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string sql;
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();

                    sql = ("INSERT INTO Sections([Sec_Name],[Sec_Parent],[Sec_Type]) VALUES ('" + textBox2.Text.Trim() + "','" + textBox3.Text.Trim() + "','" + textBox4.Text.Trim() + "')");
                    SqlCommand Command = new SqlCommand(sql, conn.con);
                    Command.ExecuteNonQuery();
                    conn.con.Close();

                    string sqlSec = ("select Sec_No from Sections where Sec_Name='" + textBox2.Text + "'");
                    SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
                    conn.con.Open();
                    SqlDataReader drr = cmd.ExecuteReader();


                    while (drr.Read())
                    {
                        SeC = drr.GetInt32(0);

                        // textBox4.Text = Sectype;
                    }

                    conn.con.Close();
                    if (conn.con.State == ConnectionState.Open)
                    {
                        conn.con.Close();
                    }
                    conn.con.Open();


                    sql = ("INSERT INTO cood([Sec_No],[cood]) VALUES (" + SeC + ",'" + textBox1.Text.Trim() + "')");
                    SqlCommand Command1 = new SqlCommand(sql, conn.con);
                    Command1.ExecuteNonQuery();
                    conn.con.Close();

                    MessageBox.Show("تمت العملية بنجاح");
                    frast1 frs = new frast1();
                    frs.treeView1.Nodes.Clear();

                    frs.str4();
                }
                else
                { MessageBox.Show("تمت إلغاء العملية"); }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        
        
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

            treeView1.SelectedNode = e.Node;
            NodeName = e.Node.Text;
            SecPrnt = e.Node.Tag.ToString();

            connection conn = new connection();
            // string No1 = "دفعة";

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecPrnt + " and Sec_Name='" + NodeName + "' ";

            SqlCommand cmd = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr = cmd.ExecuteReader();


            while (drr.Read())
            {
                SecNo = drr.GetInt32(0);
                Sectype = drr.GetString(3);
                textBox3.Text = SecNo.ToString();

                // textBox4.Text = Sectype;
            }

            conn.con.Close();
            sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + SecNo + " ";

            SqlCommand cmd1 = new SqlCommand(sqlSec, conn.con);
            conn.con.Open();
            SqlDataReader drr1 = cmd1.ExecuteReader();


            while (drr1.Read())
            {

                Sectype = drr1.GetString(3);

                textBox4.Text = Sectype;
            }

            conn.con.Close();

         

        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            if (treeView1.Visible == false)
                treeView1.Visible = true;
            else if (treeView1.Visible == true)
                treeView1.Visible = false; 
 

        }

        private void comboBox3_ControlAdded(object sender, ControlEventArgs e)
        {

        }

        private void اضافةتخصصToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= (char)Keys.D0 && e.KeyChar <= (char)Keys.D9)
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
