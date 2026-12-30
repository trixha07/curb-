using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb
{
    public partial class Earnings : Page
    {
        protected Curb.Controls.StatCard scTotal;
        protected Curb.Controls.StatCard scThis;
        protected Curb.Controls.StatCard scPending;
        protected System.Web.UI.WebControls.Repeater rptIncome;

        protected Panel pnlAdo;
        protected GridView gvAdo;

        // Logged-in user id (saved in Session at login)
        private int OwnerId
        {
            get { return Session["UserId"] == null ? 0 : Convert.ToInt32(Session["UserId"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (OwnerId == 0)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadStatCards();
                LoadMonthlyChart();
            }
        }

        // Runs a query that returns ONE number (SUM) for this owner: ExecuteScalar
        private decimal GetScalar(string sql)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@o", OwnerId);
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        // The three cards: total, this month, pending payout
        private void LoadStatCards()
        {
            // Total earned (all time) from the view
            decimal total = GetScalar(
                "SELECT ISNULL(SUM(Amount), 0) FROM vw_MonthlyIncome WHERE OwnerId = @o");

            // This month's income from the view
            decimal thisMonth = GetScalar(
                "SELECT ISNULL(SUM(Amount), 0) FROM vw_MonthlyIncome " +
                "WHERE OwnerId = @o AND Yr = YEAR(GETDATE()) AND Mn = MONTH(GETDATE())");

            // Pending payout: total amount and the earliest payout date
            decimal pending = 0m;
            DateTime? nextDate = null;
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(
                "SELECT ISNULL(SUM(Amount), 0) AS Total, MIN(PayoutDate) AS NextDate " +
                "FROM Payouts WHERE OwnerId = @o AND Status = 'Pending'", con))
            {
                cmd.Parameters.AddWithValue("@o", OwnerId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        pending = Convert.ToDecimal(dr["Total"]);
                        if (dr["NextDate"] != DBNull.Value)
                            nextDate = Convert.ToDateTime(dr["NextDate"]);
                    }
                }
            }

            scTotal.LabelText = "TOTAL EARNED";
            scTotal.ValueText = "₹" + total.ToString("N0");
            scTotal.CaptionText = "All time";
            scTotal.DataBind();

            scThis.LabelText = "THIS MONTH";
            scThis.ValueText = "₹" + thisMonth.ToString("N0");
            scThis.CaptionText = DateTime.Now.ToString("MMMM yyyy");
            scThis.DataBind();

            scPending.LabelText = "PENDING PAYOUT";
            scPending.ValueText = "₹" + pending.ToString("N0");
            scPending.CaptionText = nextDate.HasValue
                ? "Next: " + nextDate.Value.ToString("dd MMM yyyy")
                : "No pending payout";
            scPending.DataBind();
        }

        // Bar chart: last 6 months from the view, filled into a DataTable
        private void LoadMonthlyChart()
        {
            var dt = new DataTable();
            using (var con = Db.GetConnection())
            using (var da = new SqlDataAdapter(
                "SELECT [Month], Amount FROM ( " +
                "    SELECT TOP 6 [Month], Yr, Mn, Amount FROM vw_MonthlyIncome " +
                "    WHERE OwnerId = @o ORDER BY Yr DESC, Mn DESC ) t " +
                "ORDER BY Yr, Mn", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@o", OwnerId);
                da.Fill(dt);
            }

            if (dt.Rows.Count == 0)
            {
                rptIncome.DataSource = null;
                rptIncome.DataBind();
                return;
            }

            var data = dt.AsEnumerable()
                         .Select(r => new MonthlyIncome
                         {
                             Month = r.Field<string>("Month"),
                             Amount = r.Field<decimal>("Amount")
                         }).ToList();

            decimal max = data.Max(x => x.Amount);
            if (max <= 0) max = 1;   // avoid dividing by zero

            // Same chart logic as before: bar height based on the amount
            var items = data.Select(x => new
            {
                Month = x.Month,
                MonthShort = x.Month.Split(' ')[0],
                Amount = x.Amount,
                BarStyle = "height:" + (int)((x.Amount / max) * 80) + "px; background:" +
                           (x == data.Last() ? "var(--yellow)" : "#111") + ";"
            }).ToList();

            rptIncome.DataSource = items;
            rptIncome.DataBind();
        }

        protected void RptIncome_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            // nothing special
        }

        // SHOW / HIDE completed bookings: DataTable from SQL + DataView filter
        protected void BtnToggleAdo_Click(object sender, EventArgs e)
        {
            pnlAdo.Visible = !pnlAdo.Visible;
            if (!pnlAdo.Visible) return;

            // Bookings made on THIS owner's spaces
            var dt = new DataTable("Bookings");
            using (var con = Db.GetConnection())
            using (var da = new SqlDataAdapter(
                "SELECT b.BookingCode AS Code, s.Title, b.BookingDate AS [Date], " +
                "       b.Hours, b.Amount, b.Status " +
                "FROM Bookings b JOIN Spaces s ON s.SpaceId = b.SpaceId " +
                "WHERE s.OwnerId = @o", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@o", OwnerId);
                da.Fill(dt);
            }

            // DataView filtered by status Completed
            var dv = new DataView(dt);
            dv.RowFilter = "Status = 'Completed'";
            dv.Sort = "Date DESC";

            gvAdo.DataSource = dv;
            gvAdo.DataBind();
        }
    }
}