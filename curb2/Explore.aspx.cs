using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb
{
    public partial class Explore : Page
    {
        // Control declarations
        protected TextBox txtMaxPrice;
        protected Label lblMaxPrice;
        protected DropDownList ddlDistance;
        protected DropDownList ddlVehicle;
        protected CheckBox chkAvailable;
        protected CheckBox chkCovered;
        protected CheckBox chkEV;
        protected CheckBox chkCCTV;
        protected DropDownList ddlSort;
        protected Repeater rptSpots;
        protected HtmlGenericControl spCount; // for heading

        private System.Collections.Generic.List<Spot> allSpots;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Load master data
            allSpots = MockData.GetSpots();

            if (!IsPostBack)
            {
                // Restore filters from ViewState or set defaults
                if (ViewState["MaxPrice"] != null) txtMaxPrice.Text = ViewState["MaxPrice"].ToString(); else txtMaxPrice.Text = "50";
                if (ViewState["Distance"] != null) ddlDistance.SelectedValue = ViewState["Distance"].ToString();
                if (ViewState["Vehicle"] != null) ddlVehicle.SelectedValue = ViewState["Vehicle"].ToString();
                if (ViewState["Available"] != null) chkAvailable.Checked = (bool)ViewState["Available"];
                if (ViewState["Covered"] != null) chkCovered.Checked = (bool)ViewState["Covered"];
                if (ViewState["EV"] != null) chkEV.Checked = (bool)ViewState["EV"];
                if (ViewState["CCTV"] != null) chkCCTV.Checked = (bool)ViewState["CCTV"];
                if (ViewState["Sort"] != null) ddlSort.SelectedValue = ViewState["Sort"].ToString();

                ApplyFilters();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            // Save to ViewState
            ViewState["MaxPrice"] = txtMaxPrice.Text;
            ViewState["Distance"] = ddlDistance.SelectedValue;
            ViewState["Vehicle"] = ddlVehicle.SelectedValue;
            ViewState["Available"] = chkAvailable.Checked;
            ViewState["Covered"] = chkCovered.Checked;
            ViewState["EV"] = chkEV.Checked;
            ViewState["CCTV"] = chkCCTV.Checked;
            ViewState["Sort"] = ddlSort.SelectedValue;

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var spots = MockData.GetSpots().AsEnumerable();

            // Price filter
            if (int.TryParse(txtMaxPrice.Text, out int maxPrice))
            {
                spots = spots.Where(s => s.PricePerHour <= maxPrice);
                lblMaxPrice.Text = maxPrice.ToString();
            }

            // Distance filter
            if (double.TryParse(ddlDistance.SelectedValue, out double d))
            {
                spots = spots.Where(s => s.DistanceKm <= d);
            }

            // Vehicle filter: simple tag match if not Any
            var vehicle = ddlVehicle.SelectedValue;
            if (!string.IsNullOrEmpty(vehicle) && vehicle != "Any")
            {
                spots = spots.Where(s => s.Tags.Any(t => t.IndexOf(vehicle, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            // Chips
            if (chkAvailable.Checked) spots = spots.Where(s => s.IsOpen);
            if (chkCovered.Checked) spots = spots.Where(s => s.Tags.Any(t => t.IndexOf("Covered", StringComparison.OrdinalIgnoreCase) >= 0));
            if (chkEV.Checked) spots = spots.Where(s => s.Tags.Any(t => t.IndexOf("EV", StringComparison.OrdinalIgnoreCase) >= 0));
            if (chkCCTV.Checked) spots = spots.Where(s => s.Tags.Any(t => t.IndexOf("CCTV", StringComparison.OrdinalIgnoreCase) >= 0));

            // Sort
            var sort = ddlSort.SelectedValue;
            if (sort == "Price") spots = spots.OrderBy(s => s.PricePerHour);
            else if (sort == "Rating") spots = spots.OrderByDescending(s => s.Rating);
            else spots = spots.OrderBy(s => s.DistanceKm);

            var list = spots.ToList();

            // Update count heading
            if (spCount != null) spCount.InnerText = list.Count + (list.Count == 1 ? " SPOT NEARBY" : " SPOTS NEARBY");

            // Bind repeater
            rptSpots.DataSource = list;
            rptSpots.DataBind();
        }

        protected void RptSpots_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var spot = (Spot)e.Item.DataItem;
                var sc = (Curb.Controls.SpotCard)e.Item.FindControl("scSpot");
                if (sc != null)
                {
                    sc.Spot = spot;
                    sc.DataBind();
                }
            }
        }

        protected void Sc_BookClicked(int spotId)
        {
            // State Management: Session used to pass selection
            Session["SelectedSpot"] = spotId;
            Response.Redirect("~/Checkout.aspx?id=" + spotId, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
