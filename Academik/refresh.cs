using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.VisualStyles;

namespace Academik
{ 
    
    
    class refresh
    {
        frast1 frs = new frast1();
        UserControl4_student us4_stud = new UserControl4_student();
        control_dept codpt = new control_dept();
        connection conn = new connection();
         public void refpage()
         {
            frs.treeView1.Nodes.Clear();
           
            conn.con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Sec_No,Sec_Name,Sec_Parent,Sec_Type FROM Sections WHERE Sec_Parent=0", conn.con);
          
             
            //
            SqlDataReader dr = cmd.ExecuteReader();

          
            if (dr.HasRows == false)
            {
                MessageBox.Show("لا يوجد تصنيف  يجب إضافة التصنيف الرئيسي ");

            }

            else
            {

                while (dr.Read())
                {
                    int SecNo = dr.GetInt32(0);
                    string SecName = dr.GetString(1);
                    int SecPrnt = dr.GetInt32(2);
                    string SecType = dr.GetString(3);
                    TreeNode tn = frs.treeView1.Nodes.Add(SecName);

                    tn.Tag = SecPrnt;
                    tn.ImageIndex = 136;
                    frs.label1.Text = SecName;
                    tn.SelectedImageIndex = 136;
                    frs.GetSections(tn, SecNo);
                    
                }
            }

         
         
                    
         }
     
    
  }
}

