using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;

namespace Academik
{
    public partial class UserControl_Backup_Database : UserControl
    {
        public UserControl_Backup_Database()
        {
            InitializeComponent();
        }

        private void UserControl_copy_Database_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string acadmik, Abbas, namedatee;

             acadmik = (System.Windows.Forms.Application.StartupPath + "\\bin\\Debug\\Academik.mdf");
            if (textBox1.Text == "")
                MessageBox.Show("من فضلك ادخل تاريخ او رقم للنسخة الاحتياطية ", "انشاء نسخه احتياطية");
            else
            {
                namedatee = textBox1.Text;




                if (namedatee.Trim() != "")
                {
                   //هذا هو مسار حفظ النسخة الاحتياطيَّة من قاعدة البيانات
                    Abbas = "d:\\Academik-BackUp";

                    if (Convert.ToString(System.IO.Directory.Equals(Abbas, System.IO.FileAttributes.Hidden)) == "")
                        Abbas = Abbas + "\\Database-BackUp" + namedatee + ".mdf";
                    else
                    {

                        System.IO.Directory.CreateDirectory(Abbas);///$
                        Abbas = Abbas + "\\Database-BackUp" + namedatee + ".mdf";

                    }

                    System.IO.File.Delete(Abbas);

                    System.IO.File.Copy(acadmik, Abbas);

                    MessageBox.Show("تمت عملية انشاء نسخة احتياطية بنجاح  Database-BackUp " + namedatee);
                }
            }
        }
            
            
            
            
            /* if (Directory.Exists("D:\\SQLBackup"))
            {
                if (File.Exists("D:\\SQLBackup\\Academik_Backup.bak"))
                {
                    DialogResult R = MessageBox.Show("هل تريد استبدال?", "Message",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (R == DialogResult.Yes)
                    {
                        cn.Open();
                        SqlCommand cm = new SqlCommand("backup database SQL_Server to disk ='D:\\SQLBackup\\DB_Backup.bak' with init,stats=10", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        MessageBox.Show("Your process is done successfully", "Congratulation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please try again later..", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("backup database SQL_Server to disk ='D:\\SQLBackup\\DB_Backup.bak' with init,stats=10", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Your process is done successfully", "Congratulation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                Directory.CreateDirectory("D:\\SQLBackup");
                cn.Open();
                SqlCommand cm = new SqlCommand("backup database SQL_Server to disk ='D:\\SQLBackup\\DB_Backup.bak' with init,stats=10", cn);
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Your process is done successfully", "Congratulation", MessageBoxButtons.OK, MessageBoxIcon.Information);
 */        
        }
        }


