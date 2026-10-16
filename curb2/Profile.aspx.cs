using System;
using System.Web.UI;
using Curb.Models;

namespace Curb
{
    public partial class Profile : Page
    {
        protected System.Web.UI.WebControls.TextBox txtFirst;
        protected System.Web.UI.WebControls.TextBox txtLast;
        protected System.Web.UI.WebControls.TextBox txtEmail;
        protected System.Web.UI.WebControls.TextBox txtMobile;
        protected System.Web.UI.WebControls.TextBox txtCity;
        protected System.Web.UI.WebControls.TextBox txtVehicle;
        protected System.Web.UI.WebControls.TextBox txtUpi;
        protected System.Web.UI.WebControls.Label lblSuccess;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // load mock profile
                txtFirst.Text = "Rohan";
                txtLast.Text = "Gupta";
                txtEmail.Text = "rohan.gupta@gmail.com";
                txtMobile.Text = "9876543210";
                txtCity.Text = "Bengaluru";
                txtVehicle.Text = "Maruti Swift (KA 05 AB 7890)";
                txtUpi.Text = "rohan.gupta@okaxis";
            }
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            // save to session as simple profile object
            var profile = new {
                First = txtFirst.Text,
                Last = txtLast.Text,
                Email = txtEmail.Text,
                Mobile = txtMobile.Text,
                City = txtCity.Text,
                Vehicle = txtVehicle.Text,
                Upi = txtUpi.Text
            };
            Session["Profile"] = profile;
            lblSuccess.Visible = true;
        }
    }
}
