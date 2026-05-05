using System;
using System.Data;
using System.Data.SqlClient;

namespace newfarmerproject
{
    public partial class order : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

        int productId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);
            // 🔒 Only buyer allowed
            if (Session["UserType"] == null || Session["UserType"].ToString() != "buyer")
            {
                Response.Redirect("home.aspx");
            }

            // Get product id safely
            if (Request.QueryString["id"] != null)
            {
                productId = Convert.ToInt32(Request.QueryString["id"]);
            }
            else
            {
                Response.Write("<script>alert('Invalid Product')</script>");
                Response.Redirect("ViewProducts.aspx");
            }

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
                lblProduct.Text = "Product: " + dt.Rows[0]["ProductName"].ToString();
                lblPrice.Text = "Price: ₹ " + dt.Rows[0]["Price"].ToString();

                ViewState["price"] = dt.Rows[0]["Price"].ToString();
            }
            else
            {
                Response.Write("<script>alert('Product not found')</script>");
            }
        }

        protected void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                int qty = Convert.ToInt32(txtQty.Text);

                if (qty <= 0)
                {
                    Response.Write("<script>alert('Enter valid quantity')</script>");
                    return;
                }

                string address = txtAddress.Text.Trim();
                string pincode = txtPincode.Text.Trim();

                if (address == "" || pincode == "")
                {
                    Response.Write("<script>alert('Enter address and pincode')</script>");
                    return;
                }

                int price = Convert.ToInt32(ViewState["price"]);
                int total = qty * price;

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Orders (CustomerName, ProductID, Quantity, TotalAmount, Address, Pincode) VALUES (@c,@p,@q,@t,@a,@pin)",
                    conn);

                cmd.Parameters.AddWithValue("@c", Session["Username"].ToString());
                cmd.Parameters.AddWithValue("@p", productId);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@t", total);
                cmd.Parameters.AddWithValue("@a", address);
                cmd.Parameters.AddWithValue("@pin", pincode);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                Response.Write("<script>alert('Order Placed Successfully')</script>");
                Response.Redirect("orderhistory.aspx");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "')</script>");
            }
        }
    }
}