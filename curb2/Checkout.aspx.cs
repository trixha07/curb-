using System;
using System.Linq;
using System.Web.UI;
using Curb.Models;

namespace Curb
{
    public partial class Checkout : Page
    {
        // control declarations
        protected System.Web.UI.WebControls.Image imgSpot;
        protected System.Web.UI.WebControls.Label lblSpotTitle;
        protected System.Web.UI.WebControls.Label lblSpotArea;
        protected System.Web.UI.WebControls.Label lblSpotRating;
        protected System.Web.UI.WebControls.TextBox txtDate;
        protected System.Web.UI.WebControls.TextBox txtTime;
        protected System.Web.UI.WebControls.RadioButtonList rblDuration;
        protected System.Web.UI.WebControls.TextBox txtNumber;
        protected System.Web.UI.WebControls.DropDownList ddlVehicleType;
        protected System.Web.UI.WebControls.RegularExpressionValidator revNumber;
        protected System.Web.UI.HtmlControls.HtmlGenericControl spRate;
        protected System.Web.UI.HtmlControls.HtmlGenericControl spBase;
        protected System.Web.UI.HtmlControls.HtmlGenericControl spFee;
        protected System.Web.UI.HtmlControls.HtmlGenericControl spGst;
        protected System.Web.UI.HtmlControls.HtmlGenericControl spTotal;
        protected System.Web.UI.WebControls.RadioButtonList rblPayment;
        protected System.Web.UI.WebControls.Panel pnlUPI;
        protected System.Web.UI.WebControls.Panel pnlCard;
        protected System.Web.UI.WebControls.Panel pnlNet;
        protected System.Web.UI.WebControls.TextBox txtUPI;
        protected System.Web.UI.WebControls.RegularExpressionValidator revUPI;
        protected System.Web.UI.WebControls.TextBox txtCardNumber;
        protected System.Web.UI.WebControls.TextBox txtExpiry;
        protected System.Web.UI.WebControls.TextBox txtCvv;
        protected System.Web.UI.WebControls.DropDownList ddlBank;
        protected System.Web.UI.WebControls.Button btnConfirm;
        protected System.Web.UI.WebControls.Label lblError;

        private Spot selectedSpot;
        private decimal baseAmount = 0m;
        private decimal fee = 0m;
        private decimal gst = 0m;
        private decimal total = 0m;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // get spot id from QueryString or Session fallback
                int id = 0;
                if (!string.IsNullOrEmpty(Request.QueryString["id"])) int.TryParse(Request.QueryString["id"], out id);
                if (id == 0 && Session["SelectedSpot"] != null) id = Convert.ToInt32(Session["SelectedSpot"]);

                selectedSpot = MockData.GetSpots().FirstOrDefault(s => s.Id == id) ?? MockData.GetSpots().First();
                // populate summary
                imgSpot.ImageUrl = selectedSpot.ImageUrl;
                lblSpotTitle.Text = selectedSpot.Title;
                lblSpotArea.Text = selectedSpot.Area + ", " + selectedSpot.City + " – " + string.Join(", ", selectedSpot.Tags.Take(1));
                lblSpotRating.Text = selectedSpot.Rating + " (" + selectedSpot.RatingCount + ")";

                // defaults
                txtDate.Text = new DateTime(2026, 9, 18).ToString("yyyy-MM-dd");
                txtTime.Text = "10:00";
                rblDuration.SelectedValue = "3";
                rblPayment.SelectedIndex = 0;

                Recalculate();
            }
            else
            {
                // On postback, try to find selected spot from QueryString/Session
                int id = 0;
                if (!string.IsNullOrEmpty(Request.QueryString["id"])) int.TryParse(Request.QueryString["id"], out id);
                if (id == 0 && Session["SelectedSpot"] != null) id = Convert.ToInt32(Session["SelectedSpot"]);
                selectedSpot = MockData.GetSpots().FirstOrDefault(s => s.Id == id) ?? MockData.GetSpots().First();
            }
        }

        protected void Duration_Changed(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void Recalculate()
        {
            int hours = 3;
            if (rblDuration != null && !string.IsNullOrEmpty(rblDuration.SelectedValue)) int.TryParse(rblDuration.SelectedValue, out hours);
            decimal price = selectedSpot?.PricePerHour ?? 0m;
            baseAmount = price * hours;
            fee = Math.Round(baseAmount * 0.10m);
            gst = Math.Round((baseAmount + fee) * 0.18m);
            total = Math.Round(baseAmount + fee + gst);

            if (spRate != null) spRate.InnerText = "₹" + price + "/hr × " + hours + " hrs";
            if (spBase != null) spBase.InnerText = "₹" + baseAmount;
            if (spFee != null) spFee.InnerText = "₹" + fee;
            if (spGst != null) spGst.InnerText = "₹" + gst;
            if (spTotal != null) spTotal.InnerText = "₹" + total;
            if (btnConfirm != null) btnConfirm.Text = "CONFIRM & PAY ₹" + total;
        }

        protected void Payment_Changed(object sender, EventArgs e)
        {
            var sel = rblPayment.SelectedValue;
            pnlUPI.Visible = sel == "UPI";
            pnlCard.Visible = sel == "Card";
            pnlNet.Visible = sel == "Net";
        }

        protected void BtnConfirm_Click(object sender, EventArgs e)
        {
            // Validation controls: stop if any validator failed
            if (!Page.IsValid) return;

            // private fields are reset on every postback, so work out the price again
            Recalculate();

            // Exception handling: try / catch / finally with a custom exception
            try
            {
                if (selectedSpot == null) throw new Models.BookingException("No spot selected for booking.");

                DateTime bookingDate;
                if (!DateTime.TryParse(txtDate.Text, out bookingDate))
                    throw new Models.BookingException("Please choose a valid date.");

                var booking = new Booking
                {
                    Id = 4422,
                    Code = "B-4422",
                    Title = selectedSpot.Title,
                    Date = bookingDate,
                    TimeRange = txtTime.Text,
                    Hours = int.Parse(rblDuration.SelectedValue),
                    Amount = total,
                    Status = "Active"
                };

                Session["Booking"] = booking; // State Management: Session
                Session["BookingArea"] = selectedSpot.Area + ", " + selectedSpot.City;
                Response.Redirect("~/Confirmation.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Models.BookingException ex)
            {
                lblError.Text = ex.Message;   // show a friendly message instead of a crash
            }
            catch (Exception)
            {
                lblError.Text = "Something went wrong while confirming your booking. Please try again.";
            }
            finally
            {
                // cleanup if needed
            }
        }
    }
}
