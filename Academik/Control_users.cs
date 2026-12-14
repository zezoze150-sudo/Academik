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
    public partial class Control_users : Form
    {
        public int Prntroll;

        public CurrencyManager currManager;
        public SqlDataAdapter da;
        public DataRow do1;
        public DataSet ds = new DataSet();
        connection conn = new connection();
        public Control_users()
        {
            InitializeComponent();
        }

        private void Control_users_Load(object sender, EventArgs e)
        {
            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

            SqlCommand cmd11 = new SqlCommand("SELECT user_roll.no_roll,rolls.name_roll FROM rolls,user_roll,users WHERE user_roll.no_roll=rolls.no_roll and user_roll.no_user=users.no_user and  user_roll.no_user=" + textBox2.Text + "", conn.con);
            SqlDataReader dr11 = cmd11.ExecuteReader();



           

              while (dr11.Read())
                {
                    int noroll1 = dr11.GetInt32(0);
                    string Namerool1 = dr11.GetString(1);
                   
                    TreeNode tn1 = treeView1.Nodes.Add(Namerool1);

                    tn1.Tag = noroll1;

                   
                }
           

            if (conn.con.State == ConnectionState.Open)
            {
                conn.con.Close();
            }
            conn.con.Open();

        
          


            SqlCommand cmd1 = new SqlCommand("SELECT no_roll,name_roll,parint_roll,type_roll FROM rolls WHERE parint_roll=0", conn.con);
            SqlDataReader dr1 = cmd1.ExecuteReader();



            if (dr1.HasRows == false)
            {
                MessageBox.Show("لا يوجد تصنيف  يجب إضافة التصنيف الرئيسي ");

            }

            else
            {
                while (dr1.Read())
                {
                    int noroll = dr1.GetInt32(0);
                    string Namerool = dr1.GetString(1);
                    int Prntroll = dr1.GetInt32(2);
                    string Typeroll = dr1.GetString(3);
                    TreeNode tn = treeView2.Nodes.Add(Namerool);

                    tn.Tag = noroll;

                    GetSections(tn, noroll);
                }
            }
            
        }
        public void GetSections(TreeNode tp,int ss)
        {
            connection conn = new connection();
            SqlCommand cmd11 = new SqlCommand("SELECT no_roll,name_roll,parint_roll,type_roll FROM rolls WHERE parint_roll=" + ss + "", conn.con);

            conn.con.Open();
            SqlDataReader drr = cmd11.ExecuteReader();


            try
            {

                while (drr.Read())
                {
                    int noroll = drr.GetInt32(0);
                    string Namerool = drr.GetString(1);
                    int Prntroll = drr.GetInt32(2);
                    string Typeroll = drr.GetString(3);
                    TreeNode tn1 = tp.Nodes.Add(Namerool);

                    tn1.Tag = noroll;

                    GetSections(tn1, noroll);
                }

            }
            catch (Exception ex) { }
            finally { conn.con.Close(); }
        
        
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView2.Nodes.Count;i++)
            {
                if (treeView2.Nodes[i].Checked == true)
                { treeView1.Nodes.Add(treeView2.Nodes[i].Text.ToString());

                for (int p = treeView1.Nodes.Count - 1; p == treeView1.Nodes.Count-1 ; p++)
                {
                    if (treeView1.Nodes[p].Checked == false)
                    {
                        treeView1.Nodes[p].Tag = treeView2.Nodes[i].Tag;
                        treeView1.Nodes[p].Checked = true;
                    }
                }
                }
                for (int r = 0; r < treeView2.Nodes[0].Nodes.Count; r++)
                {
                    if (treeView2.Nodes[i].Nodes[r].Checked == true)
                    { treeView1.Nodes.Add(treeView2.Nodes[i].Nodes[r].Text.ToString());
                    for (int p = treeView1.Nodes.Count - 1; p == treeView1.Nodes.Count-1; p++)
                    {
                        if (treeView1.Nodes[p].Checked == false)
                        {
                            treeView1.Nodes[p].Tag = treeView2.Nodes[i].Nodes[r].Tag;
                            treeView1.Nodes[p].Checked = true;
                        }
                    }
                    }
                    for (int u = 0; u < treeView2.Nodes[i].Nodes[r].Nodes.Count; u++)
                    {
                        if (treeView2.Nodes[i].Nodes[r].Nodes[u].Checked == true)
                            
                            treeView1.Nodes.Add(treeView2.Nodes[i].Nodes[r].Nodes[u].Text.ToString());
                        for (int p = treeView1.Nodes.Count - 1; p == treeView1.Nodes.Count-1 ; p++)
                        {
                            if (treeView1.Nodes[p].Checked == false)
                            {
                                treeView1.Nodes[p].Tag = treeView2.Nodes[i].Nodes[r].Nodes[u].Tag;
                                treeView1.Nodes[p].Checked = true;
                            }
                        }
                        
                    }
                }
        }        


            
    




    }

        private void button5_Click(object sender, EventArgs e)
        {
                    for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                if (treeView1.Nodes[i].Checked == true)
                { treeView1.Nodes[i].Remove(); }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < treeView1.Nodes.Count; i++)
            {
                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();


                /////////////////////////
                // هذا الكود لاضافةالطالب الى جدول الطلاب 
              string  sql = ("INSERT INTO user_roll VALUES(@no_user,@no_roll)");
                SqlCommand Command = new SqlCommand(sql, conn.con);
                Command.Parameters.AddWithValue("@no_user", SqlDbType.Int).Value = Convert.ToInt32(textBox2.Text.ToString());
                Command.Parameters.AddWithValue("@no_roll", SqlDbType.Int).Value = Convert.ToInt32(treeView1.Nodes[i].Tag);

                Command.ExecuteNonQuery();
                Command.Parameters.Clear();

                if (conn.con.State == ConnectionState.Open)
                {
                    conn.con.Close();
                }
                conn.con.Open();
            }




        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        }
}
