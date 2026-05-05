using System;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class register : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Password match check
            if (txtPassword.Text != txtConfirm.Text)
            {
                Response.Write("<script>alert('Passwords do not match')</script>");
                return;
            }

            SqlConnection conn = new SqlConnection("Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (Username, Email, Phone, Address, UserType, Password) VALUES (@u,@e,@p,@a,@t,@pw)",
                conn);

            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@a", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@t", ddlUserType.SelectedValue);
            cmd.Parameters.AddWithValue("@pw", txtPassword.Text.Trim());

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            // Redirect to login with selected type
            Response.Redirect("login.aspx?type=" + ddlUserType.SelectedValue);
        }
    }
}