using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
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
        protected System.Web.UI.WebControls.Label lblError;

        // Left side panel (now filled from the database)
        protected HtmlGenericControl divAvatar;
        protected HtmlGenericControl divName;
        protected HtmlGenericControl divEmail;
        protected HtmlGenericControl divSince;

        private int UserId
        {
            get { return Session["UserId"] == null ? 0 : Convert.ToInt32(Session["UserId"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (UserId == 0)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!IsPostBack) LoadProfile();
        }

        // SELECT the user's row and fill the textboxes + side panel
        private void LoadProfile()
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(
                "SELECT FirstName, LastName, Email, Mobile, City, PreferredVehicle, UpiId, MemberSince " +
                "FROM Users WHERE UserId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", UserId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return;

                    string first = dr["FirstName"].ToString();
                    string last = dr["LastName"].ToString();
                    string email = dr["Email"].ToString();
                    string city = dr["City"].ToString();           // NULL becomes ""

                    txtFirst.Text = first;
                    txtLast.Text = last;
                    txtEmail.Text = email;
                    txtMobile.Text = dr["Mobile"].ToString().Trim();
                    txtCity.Text = city;
                    txtVehicle.Text = dr["PreferredVehicle"].ToString();
                    txtUpi.Text = dr["UpiId"].ToString();

                    // Left panel
                    string initials = (first.Length > 0 ? first.Substring(0, 1) : "") +
                                      (last.Length > 0 ? last.Substring(0, 1) : "");
                    divAvatar.InnerText = initials.ToUpper();
                    divName.InnerText = first + " " + last;
                    divEmail.InnerText = email;
                    divSince.InnerText = "Member since " +
                        Convert.ToDateTime(dr["MemberSince"]).ToString("MMMM yyyy") +
                        (city.Length > 0 ? " · " + city : "");
                }
            }
        }

        // UPDATE the user's row
        protected void BtnSave_Click(object sender, EventArgs e)
        {
            lblSuccess.Visible = false;
            if (!Page.IsValid) return;

            try
            {
                using (var con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "UPDATE Users SET FirstName = @fn, LastName = @ln, Email = @em, Mobile = @mo, " +
                    "                 City = @city, PreferredVehicle = @veh, UpiId = @upi " +
                    "WHERE UserId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@fn", txtFirst.Text.Trim());
                    cmd.Parameters.AddWithValue("@ln", txtLast.Text.Trim());
                    cmd.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@mo", txtMobile.Text.Trim());
                    // optional fields: empty text is saved as NULL
                    cmd.Parameters.AddWithValue("@city", OrNull(txtCity.Text));
                    cmd.Parameters.AddWithValue("@veh", OrNull(txtVehicle.Text));
                    cmd.Parameters.AddWithValue("@upi", OrNull(txtUpi.Text));
                    cmd.Parameters.AddWithValue("@id", UserId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // keep the name in Session in sync with the database
                Session["UserName"] = txtFirst.Text.Trim() + " " + txtLast.Text.Trim();

                LoadProfile();              // reload side panel from the database
                lblSuccess.Visible = true;
            }
            catch (SqlException ex)
            {
                // 2627 / 2601 = duplicate Mobile or Email (UNIQUE columns)
                if (ex.Number == 2627 || ex.Number == 2601)
                    lblError.Text = "This mobile number or email is already used by another account.";
                else
                    lblError.Text = "Could not save profile: " + ex.Message;
            }
        }

        private static object OrNull(string text)
        {
            string t = (text ?? "").Trim();
            return t.Length == 0 ? (object)DBNull.Value : t;
        }
    }
}