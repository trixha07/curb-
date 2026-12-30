using System;
using System.IO;
using System.Web.UI;

namespace Curb.Masters
{
    public partial class Site : MasterPage
    {
        // Server control fields (declared here to avoid designer dependency)
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.HyperLink hlBookings;
        protected global::System.Web.UI.WebControls.HyperLink hlList;
        protected global::System.Web.UI.WebControls.HyperLink hlExplore;
        protected void Page_Load(object sender, EventArgs e)
        {
            // State Management: QueryString/Request used to detect current page
            // Set placeholder for TextBox (Attributes) - demonstrates server control attributes
            txtSearch.Attributes["placeholder"] = "Locality, landmark, city...";

            // Highlight active nav item by checking current page file name
            string current = Path.GetFileName(Request.Path)?.ToLowerInvariant() ?? "";
            // Basic active assignment
            if (current == "bookings.aspx") hlBookings.CssClass = "nav-link active-nav"; else hlBookings.CssClass = "nav-link";
            if (current == "listspace.aspx") hlList.CssClass = "nav-link active-nav"; else hlList.CssClass = "nav-link";
            if (current == "explore.aspx" || string.IsNullOrEmpty(current)) hlExplore.CssClass = "nav-link active-nav"; else hlExplore.CssClass = "nav-link";
        }

        protected string UserInitials
        {
            get
            {
                string name = Convert.ToString(Session["UserName"]);
                if (string.IsNullOrWhiteSpace(name)) return "";
                string[] p = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                return (p[0].Substring(0, 1) + (p.Length > 1 ? p[1].Substring(0, 1) : "")).ToUpper();
            }
        }
    }
}
