using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb.Controls
{
    // Web User Control: SpotCard
    public partial class SpotCard : UserControl
    {
        // server control fields (avoid designer file requirement)
        protected global::System.Web.UI.WebControls.Image imgSpot;
        protected global::System.Web.UI.WebControls.Label lblTitle;
        protected global::System.Web.UI.WebControls.Label lblArea;
        protected global::System.Web.UI.WebControls.Label lblPrice;
        protected global::System.Web.UI.WebControls.Label lblStatus;
        protected global::System.Web.UI.WebControls.Label lblHours;
        protected global::System.Web.UI.WebControls.Label lblDistance;
        protected global::System.Web.UI.WebControls.Label lblRating;
        protected global::System.Web.UI.WebControls.PlaceHolder phTags;
        protected global::System.Web.UI.WebControls.Button btnBook;
        // Event raised when Book button clicked
        public event Action<int> BookClicked;

        // Data property to bind the control
        public Spot Spot { get; set; }

        // State Management: ViewState keeps the spot id across postbacks (BOOK click)
        public int SpotId
        {
            get { return ViewState["SpotId"] == null ? 0 : (int)ViewState["SpotId"]; }
            set { ViewState["SpotId"] = value; }
        }

        // Allow binding by setting Spot and calling DataBind
        public override void DataBind()
        {
            if (Spot != null)
            {
                SpotId = Spot.Id;
                lblTitle.Text = Spot.Title;
                lblArea.Text = Spot.Area + " – " + Spot.City;
                lblPrice.Text = "&#8377;" + Spot.PricePerHour + "<small>/hr</small>";
                lblHours.Text = Spot.Hours;
                lblDistance.Text = "&#9906; " + Spot.DistanceKm + " km";
                lblRating.Text = "&#9733; " + Spot.Rating + " <span class=\"cnt\">(" + Spot.RatingCount + ")</span>";
                imgSpot.ImageUrl = Spot.ImageUrl;

                // Status badge
                lblStatus.Text = Spot.IsOpen ? "OPEN" : "FULL";
                lblStatus.CssClass = Spot.IsOpen ? "spot-status open" : "spot-status full";

                // Tags
                phTags.Controls.Clear();
                int shown = 0;
                foreach (var t in Spot.Tags)
                {
                    if (shown++ >= 2) continue;
                    phTags.Controls.Add(new Literal { Text = "<span class=\"tag\">" + t + "</span>" });
                }
                if (Spot.Tags.Count > 2)
                    phTags.Controls.Add(new Literal { Text = "<span class=\"tag-more\">+" + (Spot.Tags.Count - 2) + "</span>" });

                // Disable book if FULL
                btnBook.Enabled = Spot.IsOpen;
                btnBook.CssClass = Spot.IsOpen ? "btn btn-book" : "btn btn-book disabled";
            }

            base.DataBind();
        }

        protected void BtnBook_Click(object sender, EventArgs e)
        {
            // Raise public event with Spot Id
            BookClicked?.Invoke(SpotId);
        }
    }
}
