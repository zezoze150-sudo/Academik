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
    public partial class UserControl2 : UserControl
    {
        private SqlDataAdapter da;
        public CurrencyManager currManager;
        public DataRow do1;
        public DataSet ds = new DataSet();
        public SqlCommand Command = new SqlCommand();

        public UserControl2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void UserControl2_Load(object sender, EventArgs e)
        {
            connection conn = new connection();


            da = new SqlDataAdapter("select *from part", conn.con);
            ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

            
        }
        private void button2_Click(object sender, EventArgs e)
        {
            do1 = ds.Tables[0].Rows[0];
            int z = Convert.ToInt32(do1[0]);
            for (int num = 1; num <= z + 1; num++)
            {
                dataGridView1.Rows[num - 1].Cells[0].Value = num;
            }



        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}