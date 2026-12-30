using System;
using System.Linq;
using System.Web.UI;
using Curb.Models;
using System.Data.SqlClient;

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

                selectedSpot = LoadSpot(id);
                // populate summary
                imgSpot.ImageUrl = selectedSpot.ImageUrl;
                lblSpotTitle.Text = selectedSpot.Title;
                lblSpotArea.Text = selectedSpot.Area + ", " + selectedSpot.City + " – " + string.Join(", ", selectedSpot.Tags.Take(1));
                lblSpotRating.Text = selectedSpot.Rating + " (" + selectedSpot.RatingCount + ")";

                // defaults
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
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
                selectedSpot = LoadSpot(id);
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
            if (!Page.IsValid) return;
            Recalculate();   // work out the price again after postback

            try
            {
                if (selectedSpot == null) throw new Models.BookingException("No spot selected for booking.");

                DateTime bookingDate;
                if (!DateTime.TryParse(txtDate.Text, out bookingDate))
                    throw new Models.BookingException("Please choose a valid date.");

                int userId = Session["UserId"] == null ? 0 : Convert.ToInt32(Session["UserId"]);
                if (userId == 0) throw new Models.BookingException("Please sign in again to book.");

                int hours = int.Parse(rblDuration.SelectedValue);
                TimeSpan startTime = TimeSpan.Parse(txtTime.Text);     // e.g. 10:00
                string method = rblPayment.SelectedValue;               // UPI / Card / Net

                int bookingId;
                string code;

                using (var con = Db.GetConnection())
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        try
                        {
                            // 1) INSERT into Bookings (temporary code first, fixed in step 2)
                            using (var cmd = new SqlCommand(
                                "INSERT INTO Bookings (BookingCode, UserId, SpaceId, VehicleTypeId, VehicleNumber, " +
                                "                      BookingDate, StartTime, Hours, Amount, Status) " +
                                "VALUES (LEFT(CONVERT(VARCHAR(36), NEWID()), 10), @u, @s, " +
                                "        (SELECT VehicleTypeId FROM VehicleTypes WHERE TypeName = @vt), " +
                                "        @vn, @d, @t, @h, @a, 'Active'); " +
                                "SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tran))
                            {
                                cmd.Parameters.AddWithValue("@u", userId);
                                cmd.Parameters.AddWithValue("@s", selectedSpot.Id);
                                cmd.Parameters.AddWithValue("@vt", ddlVehicleType.SelectedValue);
                                cmd.Parameters.AddWithValue("@vn", txtNumber.Text.Trim().ToUpper());
                                cmd.Parameters.AddWithValue("@d", bookingDate.Date);
                                cmd.Parameters.AddWithValue("@t", startTime);
                                cmd.Parameters.AddWithValue("@h", hours);
                                cmd.Parameters.AddWithValue("@a", total);
                                bookingId = (int)cmd.ExecuteScalar();   // the new BookingId
                            }

                            // 2) Give it a proper code like B-4007
                            code = "B-" + (bookingId + 4000);
                            using (var cmd = new SqlCommand(
                                "UPDATE Bookings SET BookingCode = @c WHERE BookingId = @id", con, tran))
                            {
                                cmd.Parameters.AddWithValue("@c", code);
                                cmd.Parameters.AddWithValue("@id", bookingId);
                                cmd.ExecuteNonQuery();
                            }

                            // 3) INSERT into Payments (card number / CVV are NOT stored)
                            using (var cmd = new SqlCommand(
                                "INSERT INTO Payments (BookingId, Method, UpiId, BankName, Amount, Status) " +
                                "VALUES (@b, @m, @upi, @bank, @a, 'Success')", con, tran))
                            {
                                cmd.Parameters.AddWithValue("@b", bookingId);
                                cmd.Parameters.AddWithValue("@m", method);
                                cmd.Parameters.AddWithValue("@upi",
                                    method == "UPI" ? (object)txtUPI.Text.Trim() : DBNull.Value);
                                cmd.Parameters.AddWithValue("@bank",
                                    method == "Net" ? (object)ddlBank.SelectedValue : DBNull.Value);
                                cmd.Parameters.AddWithValue("@a", total);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();      // both inserts saved together
                        }
                        catch
                        {
                            tran.Rollback();    // if anything fails, undo everything
                            throw;
                        }
                    }
                }

                // Same as before: pass the booking to the Confirmation page
                var booking = new Booking
                {
                    Id = bookingId,
                    Code = code,
                    Title = selectedSpot.Title,
                    Date = bookingDate,
                    TimeRange = txtTime.Text,
                    Hours = hours,
                    Amount = total,
                    Status = "Active"
                };

                Session["Booking"] = booking;
                Session["BookingArea"] = selectedSpot.Area + ", " + selectedSpot.City;
                Response.Redirect("~/Confirmation.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Models.BookingException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (Exception ex)
            {
                // While testing, show the real error. Later you can change it back to a friendly message.
                lblError.Text = "Something went wrong: " + ex.Message;
            }
        }

        // Load the chosen spot from the database instead of MockData
        private Spot LoadSpot(int id)
        {
            var all = Db.GetSpots();
            return all.FirstOrDefault(s => s.Id == id) ?? all.FirstOrDefault();
        }
    }
}
