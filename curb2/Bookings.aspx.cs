using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Curb.Models;
using System.Data;
using System.Data.SqlClient;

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
            // The user must be logged in
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            int userId = Convert.ToInt32(Session["UserId"]);

            // 1) Disconnected model: SqlDataAdapter fills a DataTable
            var dt = new DataTable();
            using (var con = Db.GetConnection())
            using (var da = new SqlDataAdapter(
                "SELECT b.BookingId, b.BookingCode, s.Title, b.BookingDate, b.StartTime, " +
                "       b.Hours, b.Amount, b.Status " +
                "FROM Bookings b JOIN Spaces s ON s.SpaceId = b.SpaceId " +
                "WHERE b.UserId = @u", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@u", userId);
                da.Fill(dt);
            }

            // 2) DataView: sort the newest booking first (you can also use RowFilter)
            var view = new DataView(dt);
            view.Sort = "BookingDate DESC, StartTime DESC";
            // Example filter if you ever need it: view.RowFilter = "Status = 'Active'";

            // 3) Convert each row into a Booking object for the BookingRow control
            var list = new List<Booking>();
            foreach (DataRowView row in view)
            {
                TimeSpan start = (TimeSpan)row["StartTime"];
                int hours = Convert.ToInt32(row["Hours"]);
                DateTime from = DateTime.Today.Add(start);
                DateTime to = from.AddHours(hours);

                list.Add(new Booking
                {
                    Id = Convert.ToInt32(row["BookingId"]),
                    Code = row["BookingCode"].ToString(),
                    Title = row["Title"].ToString(),
                    Date = (DateTime)row["BookingDate"],
                    TimeRange = from.ToString("h:mm tt") + "–" + to.ToString("h:mm tt"),
                    Hours = hours,
                    Amount = Convert.ToDecimal(row["Amount"]),
                    Status = row["Status"].ToString()
                });
            }

            // Lambda/LINQ example: count active bookings using a lambda
            int activeCount = list.Count(b => b.Status == "Active");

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
