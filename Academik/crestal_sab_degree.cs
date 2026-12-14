using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Academik
{
    public partial class crestal_sab_degree : Form
    {
        public crestal_sab_degree()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void Crysta1_InitReport(object sender, EventArgs e)
        {

        }

        private void crestal_sab_degree_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSet2.View_taq' table. You can move, or remove it, as needed.
            this.View_taqTableAdapter.Fill(this.DataSet2.View_taq);

           // this.reportViewer1.RefreshReport();
            //this.reportViewer1.Show();
           // this.reportViewer1=
           // this.reportViewer1.RefreshReport();
        }
    }
}
//D:\academic database\Academik\Academik\Report2.rdlc