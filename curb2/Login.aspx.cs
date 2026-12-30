using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb
{
    public partial class Login : Page
    {
        // Declare controls here to avoid designer dependency
        protected LinkButton lnkSignInTab;
        protected LinkButton lnkSignUpTab;
        protected MultiView mvAuth;
        protected TextBox txtMobile;
        protected TextBox txtPassword;
        protected CheckBox chkRemember;
        protected TextBox txtFirstName;
        protected TextBox txtLastName;
        protected TextBox txtMobileSu;
        protected TextBox txtEmail;
        protected TextBox txtPasswordSu;
        protected DropDownList ddlCity;
        protected CheckBox chkTerms;

        // NEW: message labels (add them to Login.aspx, see instructions)
        protected Label lblSignInMsg;
        protected Label lblSignUpMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetActiveTab(0);
                txtMobile.Attributes["placeholder"] = "98765 43210";
                txtPassword.Attributes["placeholder"] = "Enter your password";
            }
        }

        protected void SetActiveTab(int index)
        {
            if (mvAuth != null) mvAuth.ActiveViewIndex = index;
            if (lnkSignInTab != null && lnkSignUpTab != null)
            {
                lnkSignInTab.CssClass = index == 0 ? "auth-tab active" : "auth-tab";
                lnkSignUpTab.CssClass = index == 1 ? "auth-tab active" : "auth-tab";
            }
        }

        protected void SignInTab_Click(object sender, EventArgs e) { SetActiveTab(0); }
        protected void SignUpTab_Click(object sender, EventArgs e) { SetActiveTab(1); }

        // ---------------------------------------------------------------
        // STEP 1: Sign in - SELECT the user with a SqlDataReader (connected)
        // ---------------------------------------------------------------
        protected void BtnSignIn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            bool remember = chkRemember != null && chkRemember.Checked;

            if (!TrySignIn(txtMobile.Text.Trim(), txtPassword.Text, remember))
            {
                lblSignInMsg.Text = "Invalid mobile number or password.";
                return;
            }

            Response.Redirect("~/Explore.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // Checks the DB; on success sets cookie + session and returns true
        private bool TrySignIn(string mobile, string password, bool remember)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(
                "SELECT UserId, FirstName, LastName FROM Users " +
                "WHERE Mobile = @mobile AND PasswordHash = @pw", con))
            {
                cmd.Parameters.AddWithValue("@mobile", mobile);
                cmd.Parameters.AddWithValue("@pw", password);
                con.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return false;   // no matching user

                    string fullName = dr["FirstName"] + " " + dr["LastName"];

                    // State Management: Session
                    Session["UserId"] = (int)dr["UserId"];
                    Session["UserName"] = fullName;

                    // Forms authentication with the REAL name (not "RG")
                    FormsAuthentication.SetAuthCookie(fullName, remember);

                    // State Management: Cookie
                    if (remember)
                    {
                        var cookie = new HttpCookie("RememberMe", fullName);
                        cookie.Expires = DateTime.Now.AddDays(30);
                        Response.Cookies.Add(cookie);
                    }
                    return true;
                }
            }
        }

        // ---------------------------------------------------------------
        // STEP 2: Sign up - INSERT with ExecuteNonQuery
        // ---------------------------------------------------------------
        protected void BtnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string mobile = txtMobileSu.Text.Trim();
            string password = txtPasswordSu.Text;

            try
            {
                using (var con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Users (FirstName, LastName, Mobile, Email, PasswordHash, City) " +
                    "VALUES (@fn, @ln, @mobile, @email, @pw, @city)", con))
                {
                    cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@mobile", mobile);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@pw", password);
                    cmd.Parameters.AddWithValue("@city", ddlCity.SelectedValue);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                // 2627 / 2601 = duplicate Mobile or Email (UNIQUE columns)
                if (ex.Number == 2627 || ex.Number == 2601)
                    lblSignUpMsg.Text = "This mobile number or email is already registered.";
                else
                    lblSignUpMsg.Text = "Could not create account: " + ex.Message;
                return;
            }

            // Account created -> sign the new user in using the same code as Step 1
            TrySignIn(mobile, password, false);
            Response.Redirect("~/Explore.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void CvPasswordSignIn_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = !string.IsNullOrEmpty(args.Value) && args.Value.Length >= 6;
        }

        protected void CvPasswordSu_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = !string.IsNullOrEmpty(args.Value) && args.Value.Length >= 8;
        }

        protected void CvTerms_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = chkTerms != null && chkTerms.Checked;
        }
    }
}