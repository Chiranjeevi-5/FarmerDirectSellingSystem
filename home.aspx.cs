using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace newfarmerproject
{
    public partial class home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);

            if (Session["Username"] == null)
            {
                Response.Redirect("login.aspx");
            }

            lblUser.Text = Session["Username"].ToString();
            string role = Session["UserType"].ToString();

            lblRole.Text = "Role: " + role;

            if (role == "buyer")
            {
                lnkAddProduct.Visible = false;
                lnkTransaction.Visible = false;
                lnkOrderHistory.Visible = true;
            }
            else // farmer
            {
                lnkAddProduct.Visible = true;
                lnkTransaction.Visible = true;
                lnkOrderHistory.Visible = false;
            }
        }
    }
}