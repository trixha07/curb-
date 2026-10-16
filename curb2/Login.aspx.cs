using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetActiveTab(0);
                // Provide placeholders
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

        protected void SignInTab_Click(object sender, EventArgs e)
        {
            SetActiveTab(0);
        }

        protected void SignUpTab_Click(object sender, EventArgs e)
        {
            SetActiveTab(1);
        }

        protected void BtnSignIn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Simple mock authentication: accept any matching inputs for demo
            bool remember = chkRemember != null && chkRemember.Checked;
            FormsAuthentication.SetAuthCookie("RG", remember);
            // State Management: Cookie - set a remember-me cookie when requested
            if (remember)
            {
                var cookie = new HttpCookie("RememberMe", "RG");
                cookie.Expires = DateTime.Now.AddDays(30);
                Response.Cookies.Add(cookie);
            }
            // State Management: Session
            Session["UserName"] = "Rohan Gupta";
            Response.Redirect("~/Explore.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void BtnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Simulate account creation and sign in
            FormsAuthentication.SetAuthCookie("RG", false);
            Session["UserName"] = (txtFirstName != null ? txtFirstName.Text : "Rohan") + " " + (txtLastName != null ? txtLastName.Text : "Gupta");
            Response.Redirect("~/Explore.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void CvPasswordSignIn_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // For demo, accept any non-empty password with length >=6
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
