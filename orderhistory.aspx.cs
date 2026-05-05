using System;
using System.Data;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class orderhistory : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);
            // 🔒 Only buyer allowed
            if (Session["UserType"] == null || Session["UserType"].ToString().ToLower() != "buyer")
            {
                Response.Redirect("home.aspx");
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        void LoadOrders()
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Orders WHERE CustomerName=@c", conn);

            cmd.Parameters.AddWithValue("@c", Session["Username"].ToString());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvOrders.DataSource = dt;
            gvOrders.DataBind();
        }
    }
}