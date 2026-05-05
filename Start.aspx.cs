using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace newfarmerproject
{
    public partial class Start : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnFarmer_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx?type=farmer");
        }

        protected void btnBuyer_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx?type=buyer");
        }
    }
}