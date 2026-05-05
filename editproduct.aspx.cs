using System;
using System.Data;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class editproduct : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

        int productId;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔒 Only farmer
            if (Session["UserType"] == null || Session["UserType"].ToString() != "farmer")
            {
                Response.Redirect("home.aspx");
            }

            productId = Convert.ToInt32(Request.QueryString["id"]);

            if (!IsPostBack)
            {
                LoadProduct();
            }
        }

        void LoadProduct()
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Products WHERE ProductID=@id", conn);

            cmd.Parameters.AddWithValue("@id", productId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                txtName.Text = dt.Rows[0]["ProductName"].ToString();
                txtPrice.Text = dt.Rows[0]["Price"].ToString();
                txtQty.Text = dt.Rows[0]["Quantity"].ToString();
            }
        }

        // 🔄 UPDATE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE Products SET ProductName=@n, Price=@p, Quantity=@q WHERE ProductID=@id", conn);

            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@p", txtPrice.Text);
            cmd.Parameters.AddWithValue("@q", txtQty.Text);
            cmd.Parameters.AddWithValue("@id", productId);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            Response.Write("<script>alert('Product Updated')</script>");
            Response.Redirect("ViewProducts.aspx");
        }

        // ❌ DELETE
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Products WHERE ProductID=@id", conn);

            cmd.Parameters.AddWithValue("@id", productId);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            Response.Write("<script>alert('Product Deleted')</script>");
            Response.Redirect("ViewProducts.aspx");
        }
    }
}