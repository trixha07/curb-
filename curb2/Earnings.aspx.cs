using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using Curb.Models;
using System.Web.UI.WebControls;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                scTotal.LabelText = "TOTAL EARNED";
                scTotal.ValueText = "₹" + MockData.TotalEarned;
                scTotal.CaptionText = "All time";
                scTotal.DataBind();

                scThis.LabelText = "THIS MONTH";
                scThis.ValueText = "₹" + MockData.ThisMonth;
                scThis.CaptionText = "September 2026";
                scThis.DataBind();

                scPending.LabelText = "PENDING PAYOUT";
                scPending.ValueText = "₹" + MockData.PendingPayout;
                scPending.CaptionText = "Next: " + MockData.PendingPayoutDate.ToString("dd MMM yyyy");
                scPending.DataBind();

                var data = MockData.GetMonthlyIncome();
                // prepare item with inline style height based on amount
                var max = data.Max(x => x.Amount);
                var items = data.Select(x => new {
                    Month = x.Month,
                    MonthShort = x.Month.Split(' ')[0],
                    Amount = x.Amount,
                    BarStyle = "height:" + (int)( (x.Amount / max) * 80 ) + "px; background:" + (x == data.Last() ? "var(--yellow)" : "#111") + ";"
                }).ToList();

                rptIncome.DataSource = items;
                rptIncome.DataBind();
            }
        }

        protected void RptIncome_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            // nothing special
        }

        protected void BtnToggleAdo_Click(object sender, EventArgs e)
        {
            pnlAdo.Visible = !pnlAdo.Visible;
            if (pnlAdo.Visible)
            {
                // Build DataTable from MockData.GetBookings() - Disconnected ADO.NET demo
                var dt = new DataTable("Bookings");
                dt.Columns.Add(new DataColumn("Code", typeof(string)));
                dt.Columns.Add(new DataColumn("Title", typeof(string)));
                dt.Columns.Add(new DataColumn("Date", typeof(DateTime)));
                dt.Columns.Add(new DataColumn("Hours", typeof(int)));
                dt.Columns.Add(new DataColumn("Amount", typeof(decimal)));
                dt.Columns.Add(new DataColumn("Status", typeof(string)));

                foreach (var b in MockData.GetBookings())
                {
                    var row = dt.NewRow();
                    row["Code"] = b.Code;
                    row["Title"] = b.Title;
                    row["Date"] = b.Date;
                    row["Hours"] = b.Hours;
                    row["Amount"] = b.Amount;
                    row["Status"] = b.Status;
                    dt.Rows.Add(row);
                }

                var ds = new DataSet();
                ds.Tables.Add(dt);

                // DataView filtered by status Completed
                var dv = new DataView(dt);
                dv.RowFilter = "Status = 'Completed'";

                gvAdo.DataSource = dv;
                gvAdo.DataBind();
            }
        }
    }
}
