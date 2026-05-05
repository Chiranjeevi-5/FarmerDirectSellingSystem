using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace newfarmerproject
{
    public partial class ViewProducts : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                Response.Redirect("login.aspx");
            }

            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        void LoadProducts()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Products", conn);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptProducts.DataSource = dt;
            rptProducts.DataBind();
        }

        // 🔥 CONTROL BUTTON VISIBILITY
        protected void rptProducts_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Button btnOrder = (Button)e.Item.FindControl("btnOrder");
                Button btnEdit = (Button)e.Item.FindControl("btnEdit");

                string role = Session["UserType"].ToString();

                if (role == "buyer")
                {
                    btnOrder.Visible = true;
                    btnEdit.Visible = false;
                }
                else // farmer
                {
                    btnOrder.Visible = false;
                    btnEdit.Visible = true;
                }
            }
        }

        // 🛒 ORDER
        protected void btnOrder_Command(object sender, CommandEventArgs e)
        {
            if (Session["UserType"].ToString() != "buyer")
            {
                Response.Write("<script>alert('Only buyers can order')</script>");
                return;
            }

            int productId = Convert.ToInt32(e.CommandArgument);

            Response.Redirect("order.aspx?id=" + productId);
        }

        // ✏️ EDIT
        protected void btnEdit_Command(object sender, CommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            Response.Redirect("editproduct.aspx?id=" + productId);
        }
    }
}