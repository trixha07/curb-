using System;
using System.Web.UI;
using Curb.Models;

namespace Curb
{
    public partial class Confirmation : Page
    {
        protected System.Web.UI.HtmlControls.HtmlGenericControl lblCode;
        protected System.Web.UI.HtmlControls.HtmlGenericControl lblAddress;
        protected System.Web.UI.HtmlControls.HtmlGenericControl lblDateTime;

        protected void Page_Load(object sender, EventArgs e)
        {
            var booking = Session["Booking"] as Booking;
            if (booking == null)
            {
                // Redirect back to explore if no booking
                Response.Redirect("~/Explore.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            lblCode.InnerText = booking.Code;
            lblAddress.InnerText = booking.Title;
            lblDateTime.InnerText = booking.Date.ToString("dd/MM/yyyy") + " · " + booking.TimeRange + " · " + booking.Hours + " hrs";
        }
    }
}
