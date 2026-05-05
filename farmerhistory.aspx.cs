using System;
using System.Data;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class farmerhistory : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);

            if (Session["UserType"] == null || Session["UserType"].ToString().ToLower() != "farmer")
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
            SqlCommand cmd = new SqlCommand("SELECT * FROM Orders", conn);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvOrders.DataSource = dt;
            gvOrders.DataBind();
        }
    }
}