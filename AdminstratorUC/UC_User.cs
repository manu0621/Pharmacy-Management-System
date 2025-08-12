using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace PharmacyManagementSystem.AdminstratorUC
{
    public partial class UC_User : UserControl
    {
        function fn = new function();
        String query;
        public UC_User()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtUserid.Clear();
            txtName.Clear();
            txtdoj.ResetText();
            txtMobileno.Clear();
            txtEmail.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtUserrole.SelectedIndex = -1;

        }
      

        private void btnSignup_Click(object sender, EventArgs e)
        {
            String id = txtUserid.Text;
            String userRole = txtUserrole.Text;
            String name = txtName.Text;
            String doj = txtdoj.Text;
            Int64 mobile = Int64.Parse(txtMobileno.Text);
            String email = txtEmail.Text;
            String username = txtUsername.Text;
            String password = txtPassword.Text;

            try
            {
                query = "insert into User_Table(id,userRole,name,doj,mobile,email,username,password)values('"+id+"','"+userRole+"','"+name+"','"+doj+"','"+mobile+"','"+email+"','"+username+"','"+password+"')";
                fn.setData(query, "Sign up Successful.");
            }
            catch (Exception)
            {
                MessageBox.Show("Username already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            query = "select * from User_Table where username ='" + txtUsername.Text + "' ";
            DataSet ds = fn.getData(query);

            if (ds.Tables[0].Rows.Count == 0)
            {
                pictureBox1.ImageLocation = @"S:\projectphoto\yes.png";

            }
            else
            {
                pictureBox1.ImageLocation = @"S:\projectphoto\no.png";
            }
        }

       
       
    }
}
