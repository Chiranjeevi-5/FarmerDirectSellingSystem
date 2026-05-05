using System;
using System.Data;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);
            if (!IsPostBack)
            {
                // Check if user came from Start page
                string type = Request.QueryString["type"];

                if (string.IsNullOrEmpty(type))
                {
                    Response.Redirect("Start.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string userType = Request.QueryString["type"];

            SqlConnection conn = new SqlConnection(
"Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Users WHERE Username=@u AND Password=@p AND UserType=@t",
                conn);

            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
            cmd.Parameters.AddWithValue("@t", userType);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                Session["Username"] = dt.Rows[0]["Username"].ToString();
                Session["UserType"] = userType;
                Session["UserID"] = dt.Rows[0]["UserID"].ToString();   // ✅ MUST ADD

                Response.Redirect("home.aspx");
            }
            else
            {
                Response.Write("<script>alert('Invalid Username or Password')</script>");
            }
        }
    }
}