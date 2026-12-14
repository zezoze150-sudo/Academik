namespace Academik
{
    partial class crestal_sab_degree
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.View_taqBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DataSet2 = new Academik.DataSet2();
            this.CrystalReport11 = new Academik.CrystalReport1();
            this.Crysta1 = new Academik.Crysta();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.View_taqTableAdapter = new Academik.DataSet2TableAdapters.View_taqTableAdapter();
            this.crystalReport2_tq1 = new Academik.CrystalReport2_tq();
            ((System.ComponentModel.ISupportInitialize)(this.View_taqBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // View_taqBindingSource
            // 
            this.View_taqBindingSource.DataMember = "View_taq";
            this.View_taqBindingSource.DataSource = this.DataSet2;
            // 
            // DataSet2
            // 
            this.DataSet2.DataSetName = "DataSet2";
            this.DataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Crysta1
            // 
            this.Crysta1.InitReport += new System.EventHandler(this.Crysta1_InitReport);
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.DisplayGroupTree = false;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.SelectionFormula = "";
            this.crystalReportViewer1.Size = new System.Drawing.Size(1120, 1001);
            this.crystalReportViewer1.TabIndex = 0;
            this.crystalReportViewer1.ViewTimeSelectionFormula = "";
            this.crystalReportViewer1.Load += new System.EventHandler(this.crystalReportViewer1_Load);
            // 
            // View_taqTableAdapter
            // 
            this.View_taqTableAdapter.ClearBeforeFill = true;
            // 
            // crestal_sab_degree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 1001);
            this.Controls.Add(this.crystalReportViewer1);
            this.Name = "crestal_sab_degree";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "crestal_sab_degree";
            this.Load += new System.EventHandler(this.crestal_sab_degree_Load);
            ((System.ComponentModel.ISupportInitialize)(this.View_taqBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSet2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public CrystalReport1 CrystalReport11;
        private Crysta Crysta1;
        private CrystalReport2_tq crystalReport2_tq1;
        public CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private System.Windows.Forms.BindingSource View_taqBindingSource;
        private DataSet2 DataSet2;
        private Academik.DataSet2TableAdapters.View_taqTableAdapter View_taqTableAdapter;

    }
}