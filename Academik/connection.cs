using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data.ProviderBase;

using System.Data;
using System.Windows.Forms;
using System.Net.NetworkInformation;


namespace Academik
{
    class connection
    {
        //connection zz = new connection();
        public String ze;
        
        public BindingSource b;
            public SqlDataAdapter da;
            public SqlCommand cmd;
        public DataRow do1;
        public DataSet ds = new DataSet();
        The_BOOT dd = new The_BOOT();
        TextBox ddd = new TextBox();
       // public string sddf = dd.da_op;
        public SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=" + Form4.coo1 + ";Integrated Security=True;User Instance=True"); 
            //(@"Data Source=axz\SQLEXPRESS;AttachDbFilename=|DataDirectory|\Academik.mdf;Integrated Security=True;User Instance=True");
        
      
       // public SqlConnection con11 = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\'" +  + "'.mdf;Integrated Security=True;User Instance=True");


       /* public void GetSections( TreeNode tn, int c)
        {
           SqlConnection con = new SqlConnection();
            if (con.State == ConnectionState.Open)
            {
               con.Close();
            }
            con.Open();

            string sqlSec = "SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=" + c;
          
            SqlCommand cmd = new SqlCommand(sqlSec, con);
            
            SqlDataReader drr = cmd.ExecuteReader();
            try
            {
                int SecNo;
                string SecName;
                int SecType;
                while (drr.Read())
                {
                    SecNo = drr.GetInt32(0);
                    SecName = drr.GetString(1);
                    SecType = drr.GetInt32(3);
                    TreeNode tnp = tn.Nodes.Add(SecName);
                    tnp.Tag = SecNo;
                    if (SecType == 0)
                    {
                        tnp.ImageIndex = 0;
                    }
                    else { tnp.ImageIndex = 1; }
                    GetSections(tnp, SecNo);
                }
                con.Close();

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { con.Close(); }*/


        public void OpenConnection()
        {


            if (con.State != ConnectionState.Open)
                con.Open();
        }

        public void CloseConnection()
        {
            if (con.State != ConnectionState.Closed)
                con.Close();
        }

       

    /*Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\bin\Debug\Academik.mdf;Integrated Security=True;User Instance=True*/
    }
}
