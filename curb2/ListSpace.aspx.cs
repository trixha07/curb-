using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb
{
    // 3-step wizard: MultiView + Repeater + AutoPostBack + ViewState + Session
    public partial class ListSpace : Page
    {
        // Controls declared here so no designer file is needed
        protected MultiView mvSteps;
        protected HtmlGenericControl step1, step2, step3, c1, c2, c3, line1, line2;
        protected TextBox txtAddress, txtPrice;
        protected DropDownList ddlSpaceType, ddlMaxVehicle;
        protected CheckBoxList cblFeatures;
        protected FileUpload fuPhotos;
        protected Repeater rptRows;
        protected LinkButton lnk20, lnk30, lnk40, lnk50, lnk60;
        protected HtmlGenericControl spWeekly, spWeeklyCaption, spMonthly;
        protected HtmlGenericControl rvAddress, rvType, rvPrice, rvAvail, rvMonthly, rvAfter;

        private const int Columns = 7;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Build the hour labels 6 AM ... 10 PM (17 rows)
                var hours = new List<string>();
                for (int h = 6; h <= 22; h++)
                {
                    int h12 = h % 12 == 0 ? 12 : h % 12;
                    hours.Add(h12 + (h < 12 ? " AM" : " PM"));
                }
                rptRows.DataSource = hours;
                rptRows.DataBind();

                // Demo default (same as the design): Monday 6 AM - 9 AM selected
                for (int row = 0; row < 4; row++)
                    ((CheckBox)rptRows.Items[row].FindControl("cb0")).Checked = true;

                txtPrice.Text = "30";
            }
        }

        // Runs after all events: keeps the stepper, estimates and price chips in sync
        protected void Page_PreRender(object sender, EventArgs e)
        {
            UpdateStepper();
            RecalculateEstimates();
            HighlightQuickPrice();
        }

        // ---------- Step 1 ----------
        protected void CvFiles_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // Photos are optional; if any are chosen they must be JPG/PNG, <= 10 MB, max 8 files
            args.IsValid = true;
            if (!fuPhotos.HasFiles) return;
            var files = fuPhotos.PostedFiles;
            if (files.Count > 8) { args.IsValid = false; return; }
            foreach (HttpPostedFile f in files)
            {
                string ext = System.IO.Path.GetExtension(f.FileName).ToLowerInvariant();
                if (f.ContentLength > 10 * 1024 * 1024 || !(ext == ".jpg" || ext == ".jpeg" || ext == ".png"))
                {
                    args.IsValid = false;
                    return;
                }
            }
        }

        protected void BtnNext1_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            // State Management: ViewState keeps wizard data between steps
            ViewState["LS_Address"] = txtAddress.Text.Trim();
            ViewState["LS_Type"] = ddlSpaceType.SelectedValue;
            ViewState["LS_MaxVehicle"] = ddlMaxVehicle.SelectedValue;
            ViewState["LS_Features"] = cblFeatures.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => li.Text).ToList();
            mvSteps.ActiveViewIndex = 1;
        }

        // ---------- Step 2 ----------
        protected void CbSlot_CheckedChanged(object sender, EventArgs e)
        {
            // AutoPostBack: nothing to do here, Page_PreRender recalculates the estimate
        }

        protected void Price_Changed(object sender, EventArgs e) { }

        protected void QuickPrice_Command(object sender, CommandEventArgs e)
        {
            txtPrice.Text = Convert.ToString(e.CommandArgument);
        }

        protected void BtnBack2_Click(object sender, EventArgs e) { mvSteps.ActiveViewIndex = 0; }

        protected void BtnNext2_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            int slots = CountSlots();
            decimal weekly = slots * GetPrice();
            decimal monthly = weekly * 4;

            ViewState["LS_Price"] = GetPrice();
            ViewState["LS_Slots"] = slots;

            rvAddress.InnerText = Convert.ToString(ViewState["LS_Address"]);
            rvType.InnerText = Convert.ToString(ViewState["LS_Type"]) + " \u00B7 Up to " + Convert.ToString(ViewState["LS_MaxVehicle"]);
            rvPrice.InnerHtml = "&#8377;" + GetPrice() + " / hr";
            rvAvail.InnerText = slots + " time slots selected";
            rvMonthly.InnerHtml = "&#8377;" + monthly.ToString("N0");
            rvAfter.InnerHtml = "&#8377;" + Math.Round(monthly * 0.85m).ToString("N0");

            mvSteps.ActiveViewIndex = 2;
        }

        // ---------- Step 3 ----------
        protected void BtnBack3_Click(object sender, EventArgs e) { mvSteps.ActiveViewIndex = 1; }
        protected void GotoStep1(object sender, EventArgs e) { mvSteps.ActiveViewIndex = 0; }
        protected void GotoStep2(object sender, EventArgs e) { mvSteps.ActiveViewIndex = 1; }

        protected void BtnPublish_Click(object sender, EventArgs e)
        {
            // State Management: Session holds the spaces listed in this visit
            var list = Session["MySpaces"] as List<ListedSpace> ?? new List<ListedSpace>();
            decimal price = GetPrice();
            list.Add(new ListedSpace
            {
                Id = 200 + list.Count + 5,
                Title = Convert.ToString(ViewState["LS_Address"]),
                Location = Convert.ToString(ViewState["LS_Address"]),
                Type = Convert.ToString(ViewState["LS_Type"]),
                PricePerHour = price,
                BookingsCount = 0,
                EarningsTotal = 0m,
                Status = "Active"
            });
            Session["MySpaces"] = list;
            Response.Redirect("~/MySpaces.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // ---------- helpers ----------
        private int CountSlots()
        {
            int count = 0;
            foreach (RepeaterItem item in rptRows.Items)
                for (int c = 0; c < Columns; c++)
                    if (((CheckBox)item.FindControl("cb" + c)).Checked) count++;
            return count;
        }

        private decimal GetPrice()
        {
            decimal p;
            return decimal.TryParse(txtPrice.Text, out p) ? p : 0m;
        }

        private void RecalculateEstimates()
        {
            int slots = CountSlots();
            decimal price = GetPrice();
            decimal weekly = slots * price;
            spWeekly.InnerHtml = "&#8377;" + weekly.ToString("N0");
            spWeeklyCaption.InnerHtml = slots + " hrs &times; &#8377;" + price + "/hr";
            spMonthly.InnerHtml = "&#8377;" + (weekly * 4).ToString("N0");
        }

        private void HighlightQuickPrice()
        {
            var buttons = new[] { lnk20, lnk30, lnk40, lnk50, lnk60 };
            foreach (var b in buttons)
                b.CssClass = (b.CommandArgument == txtPrice.Text.Trim()) ? "qp selected" : "qp";
        }

        private void UpdateStepper()
        {
            int idx = mvSteps.ActiveViewIndex;
            var steps = new[] { step1, step2, step3 };
            var circles = new[] { c1, c2, c3 };
            for (int i = 0; i < 3; i++)
            {
                steps[i].Attributes["class"] = "step " + (i < idx ? "completed" : (i == idx ? "current" : "upcoming"));
                circles[i].InnerHtml = i < idx ? "&#10003;" : (i + 1).ToString();
            }
            line1.Attributes["class"] = "step-line" + (idx > 0 ? " done" : "");
            line2.Attributes["class"] = "step-line" + (idx > 1 ? " done" : "");
        }
    }
}
