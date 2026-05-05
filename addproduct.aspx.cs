using System;
using System.Data.SqlClient;
using System.IO;

namespace newfarmerproject
{
    public partial class addproduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔒 Only farmer allowed
            if (Session["UserType"] == null || Session["UserType"].ToString() != "farmer")
            {
                Response.Redirect("home.aspx");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string imagePath = "";

            // ✅ IMAGE UPLOAD
            if (fileImage.HasFile)
            {
                string folderPath = Server.MapPath("~/Images/");

                // Create folder if not exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Unique file name (VERY IMPORTANT)
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileImage.FileName);

                string fullPath = folderPath + fileName;

                // Save image
                fileImage.SaveAs(fullPath);

                // Save path in DB
                imagePath = "Images/" + fileName;
            }

            // ✅ DATABASE INSERT
            SqlConnection conn = new SqlConnection(
                "Data Source=CHIRANJEEVI\\SQLEXPRESS;Initial Catalog=FarmerDB;Integrated Security=True");

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Products (ProductName, Price, Quantity, ImagePath, FarmerName) VALUES (@n,@p,@q,@img,@f)",
                conn);

            cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPrice.Text.Trim());
            cmd.Parameters.AddWithValue("@q", txtQty.Text.Trim());
            cmd.Parameters.AddWithValue("@img", imagePath);
            cmd.Parameters.AddWithValue("@f", Session["Username"].ToString());

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            Response.Write("<script>alert('Product Added Successfully')</script>");

            // Clear fields
            txtName.Text = "";
            txtPrice.Text = "";
            txtQty.Text = "";
        }
    }
}