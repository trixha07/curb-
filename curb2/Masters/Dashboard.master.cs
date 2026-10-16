using System;
using System.IO;
using System.Web.UI;

namespace Curb.Masters
{
    public partial class Dashboard : MasterPage
    {
        // Server control fields (declared here to avoid designer dependency)
        protected global::System.Web.UI.WebControls.HyperLink hlMyBookings;
        protected global::System.Web.UI.WebControls.HyperLink hlMySpaces;
        protected global::System.Web.UI.WebControls.HyperLink hlEarnings;
        protected global::System.Web.UI.WebControls.HyperLink hlProfile;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Determine active sidebar menu based on current page
            string current = Path.GetFileName(Request.Path)?.ToLowerInvariant() ?? "";

            // Default reset
            hlMyBookings.CssClass = "";
            hlMySpaces.CssClass = "";
            hlEarnings.CssClass = "";
            hlProfile.CssClass = "";

            if (current == "mybookings.aspx" || current == "bookings.aspx") hlMyBookings.CssClass = "active-menu";
            else if (current == "myspaces.aspx" || current == "listspace.aspx") hlMySpaces.CssClass = "active-menu";
            else if (current == "earnings.aspx") hlEarnings.CssClass = "active-menu";
            else if (current == "profile.aspx") hlProfile.CssClass = "active-menu";
        }
    }
}
