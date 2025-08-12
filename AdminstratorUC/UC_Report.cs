using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace PharmacyManagementSystem.AdminstratorUC
{
    public partial class UC_Report : UserControl
    {
        function fn = new function();
        String query;


        public UC_Report()
        {
            InitializeComponent();
        }

       /* private void UC_Report_Load(object sender, EventArgs e)
        {
           // UserControl crystalReport = new UserControl();
            //Users dsUsers = GetData();
            UserReport1 cr = new UserReport1();
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["PharmacyManagementSystem.Properties.Settings.Database1ConnectionString"].ToString();

            query = "Select * from User_Table ";

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

            adapter.Fill(ds, "User_Table");
            DataTable dt = ds.Tables["User_Table"];

            cr.SetDataSource(ds.Tables["User_Table"]);
            crystalReportViewer1.ReportSource = cr;
            crystalReportViewer1.Refresh();
              
          
        }*/

      

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            CUReport cr = new CUReport();
            cr.Show();
              
        }
    }
}
