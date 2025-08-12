using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading.Tasks;

namespace PharmacyManagementSystem
{
    class function
    {
        //public SqlConnection con;
        //public function()
        protected SqlConnection getConnection()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = (@"Data Source=.\SQLEXPRESS;AttachDbFilename=E:\PharmacyManagementSystem\PharmacyManagementSystem\Database1.mdf;Integrated Security=True;User Instance=True");
            return con;
        }
        public DataSet getData(String query)
        {
            SqlConnection con =getConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds =new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void setData(String query, String msg)
        {
           SqlConnection con = getConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show(msg, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
       
       
    }
}
