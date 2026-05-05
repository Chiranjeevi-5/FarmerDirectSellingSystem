using System;
using System.Data;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class editprofile : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);

            if (Session["Username"] == null)
            {
                Response.Redirect("login.aspx");
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        void LoadProfile()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Users WHERE UserID=@id", conn);

            cmd.Parameters.AddWithValue("@id", userId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                txtUsername.Text = dt.Rows[0]["Username"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtPhone.Text = dt.Rows[0]["Phone"].ToString();
                txtAddress.Text = dt.Rows[0]["Address"].ToString();
            }
        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Username=@u, Email=@e, Phone=@p, Address=@a, Password=@pw WHERE UserID=@id",
                conn);

            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@a", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@pw", txtPassword.Text.Trim());
            cmd.Parameters.AddWithValue("@id", userId);

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();

            if (rows > 0)
            {
                // 🔥 UPDATE SESSION (VERY IMPORTANT)
                Session["Username"] = txtUsername.Text;

                Response.Write("<script>alert('Profile Updated Successfully')</script>");
                Response.Redirect("home.aspx");
            }
            else
            {
                Response.Write("<script>alert('Update Failed')</script>");
            }
        }
    }
}