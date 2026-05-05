using System;

namespace newfarmerproject
{
    public partial class logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);
            // 🔥 Clear all session data
            Session.Clear();
            Session.Abandon();

            // Redirect to start page
            Response.Redirect("Start.aspx");
        }
    }
}