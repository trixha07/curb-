using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Curb.Models;

namespace Curb.Masters
{
    public partial class Dashboard : MasterPage
    {
        // Server control fields (declared here to avoid designer dependency)
        protected global::System.Web.UI.WebControls.HyperLink hlMyBookings;
        protected global::System.Web.UI.WebControls.HyperLink hlMySpaces;
        protected global::System.Web.UI.WebControls.HyperLink hlEarnings;
        protected global::System.Web.UI.WebControls.HyperLink hlProfile;

        // Sidebar user block (now filled for the logged-in user)
        protected HtmlGenericControl divSideAvatar;
        protected HtmlGenericControl divSideName;
        protected HtmlGenericControl divSideSince;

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

        // PreRender runs AFTER button clicks, so after saving the Profile
        // the sidebar already shows the new name
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            FillUser();
        }

        private void FillUser()
        {
            string name = Convert.ToString(Page.Session["UserName"]);
            if (string.IsNullOrWhiteSpace(name)) return;

            // Initials: first letter of the first two words
            string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = parts[0].Substring(0, 1) + (parts.Length > 1 ? parts[1].Substring(0, 1) : "");

            divSideAvatar.InnerText = initials.ToUpper();
            divSideName.InnerText = name;

            // Member since year from the Users table
            if (Page.Session["UserId"] != null)
            {
                using (var con = Db.GetConnection())
                using (var cmd = new SqlCommand("SELECT MemberSince FROM Users WHERE UserId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Page.Session["UserId"]));
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        divSideSince.InnerText = "Member since " + Convert.ToDateTime(result).Year;
                }
            }
        }
    }
}