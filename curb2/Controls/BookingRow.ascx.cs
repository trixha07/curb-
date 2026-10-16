using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb.Controls
{
    // Web User Control: BookingRow
    public partial class BookingRow : UserControl
    {
        // server control fields
        protected global::System.Web.UI.WebControls.Label lblCode;
        protected global::System.Web.UI.WebControls.Label lblTitle;
        protected global::System.Web.UI.WebControls.Label lblDateTime;
        protected global::System.Web.UI.WebControls.Label lblAmount;
        protected global::System.Web.UI.WebControls.Label lblStatus;
        public Booking Booking { get; set; }

        public override void DataBind()
        {
            if (Booking != null)
            {
                lblCode.Text = Booking.Code;
                lblTitle.Text = Booking.Title;
                lblDateTime.Text = Booking.Date.ToString("dd/MM/yyyy") + " " + Booking.TimeRange + " " + Booking.Hours + " hrs";
                lblAmount.Text = "₹" + Booking.Amount;
                var cls = Booking.Status == "Active" ? "badge-active" : "badge-completed";
                lblStatus.Text = $"<span class=\"{cls}\">{Booking.Status}</span>";
            }

            base.DataBind();
        }
    }
}
