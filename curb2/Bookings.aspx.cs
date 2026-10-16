using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Curb.Models;

namespace Curb
{
    public partial class Bookings : Page
    {
        protected System.Web.UI.WebControls.Repeater rptBookings;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBookings();
            }
        }

        private void LoadBookings()
        {
            var list = MockData.GetBookings().ToList();
            // include booking from session if present at top
            var s = Session["Booking"] as Booking;
            if (s != null)
            {
                list.Insert(0, s);
            }

            // Lambda/LINQ example: count active bookings using a lambda
            int activeCount = list.Count(b => b.Status == "Active"); // demonstrates lambda expression

            rptBookings.DataSource = list;
            rptBookings.DataBind();
        }

        protected void RptBookings_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
            {
                var booking = (Booking)e.Item.DataItem;
                var ctrl = (Curb.Controls.BookingRow)e.Item.FindControl("br");
                if (ctrl != null)
                {
                    ctrl.Booking = booking;
                    ctrl.DataBind();
                }
            }
        }
    }
}
