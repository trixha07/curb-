<%@ Page Title="Login - Curb" Language="C#" MasterPageFile="~/Masters/Site.master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Curb.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-page">
        <div class="auth-left">
            <span class="pill-green">● 6 SPOTS AVAILABLE NEAR YOU</span>
            <h1 class="hero-title">PARK SMART. <span style="color:var(--yellow)">EARN MORE.</span></h1>
            <p class="text-muted">India's first peer-to-peer parking marketplace. Rent unused driveways, garages, and lots by the hour — or list your own space and start earning today.</p>

            <div class="stat-cards">
                <div class="stat-card">
                    <div class="stat-value">12,000+</div>
                    <div class="text-muted">Spaces Listed</div>
                </div>
                <div class="stat-card">
                    <div class="stat-value">₹40/hr</div>
                    <div class="text-muted">Avg. Earnings</div>
                </div>
                <div class="stat-card">
                    <div class="stat-value">4.8★</div>
                    <div class="text-muted">Host Rating</div>
                </div>
            </div>

            <div class="testimonial">
                <div>“I earn ₹6,000 a month just by renting my garage on weekdays. Curb made it incredibly simple.”</div>
                <div style="margin-top:8px;"><strong>Meera Iyer</strong> – Indiranagar, Bengaluru</div>
            </div>

            <div class="city-tags">
                <span class="chip">Bengaluru</span>
                <span class="chip">Mumbai</span>
                <span class="chip">Delhi</span>
                <span class="chip">Hyderabad</span>
                <span class="chip">Pune</span>
                <span class="chip">Chennai</span>
                <span class="chip">Kolkata</span>
            </div>
        </div>

        <div class="auth-right">
            <div class="auth-ticket">
                <div class="auth-tabs">
                    <asp:LinkButton ID="lnkSignInTab" runat="server" CssClass="auth-tab" OnClick="SignInTab_Click">SIGN IN</asp:LinkButton>
                    <asp:LinkButton ID="lnkSignUpTab" runat="server" CssClass="auth-tab" OnClick="SignUpTab_Click">CREATE ACCOUNT</asp:LinkButton>
                </div>

                <asp:MultiView ID="mvAuth" runat="server" ActiveViewIndex="0">
                    <asp:View ID="viewSignIn" runat="server">
                        <asp:Panel CssClass="ticket" runat="server">
                            <h3>WELCOME BACK</h3>
                            <asp:Label ID="lblSignInMsg" runat="server" CssClass="text-danger" EnableViewState="false" />
                            <asp:ValidationSummary ID="valSumSignIn" runat="server" ValidationGroup="SignIn" CssClass="text-danger" />

                            <div class="auth-form-row">
                                <asp:Label runat="server" AssociatedControlID="txtMobile">Mobile Number</asp:Label>
                                <div style="display:flex; gap:6px; align-items:center;">
                                    <asp:Label runat="server" CssClass="country-prefix">+91</asp:Label>
                                    <asp:TextBox ID="txtMobile" runat="server" CssClass="" ValidationGroup="SignIn" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvMobile" runat="server" ControlToValidate="txtMobile" ErrorMessage="Mobile required" ValidationGroup="SignIn" Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revMobile" runat="server" ControlToValidate="txtMobile" ErrorMessage="Invalid mobile" ValidationExpression="^[6-9]\d{9}$" ValidationGroup="SignIn" Display="Dynamic" />
                            </div>

                            <div class="auth-form-row">
                                <asp:Label runat="server" AssociatedControlID="txtPassword">Password</asp:Label>
                                <div style="position:relative;">
                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" ValidationGroup="SignIn" /><span class="eye" onclick="togglePassword('<%= txtPassword.ClientID %>')">&#128065;</span></div>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password required" ValidationGroup="SignIn" Display="Dynamic" />
                                <asp:CustomValidator ID="cvPasswordSignIn" runat="server" ControlToValidate="txtPassword" OnServerValidate="CvPasswordSignIn_ServerValidate" ErrorMessage="Invalid password" ValidationGroup="SignIn" Display="Dynamic" />
                                <div style="text-align:right;"><asp:HyperLink ID="hlForgot" runat="server" NavigateUrl="#">Forgot password?</asp:HyperLink></div>
                            </div>

                            <asp:CheckBox ID="chkRemember" runat="server" Text="Remember me" />

                            <div style="margin-top:12px;">
                                <asp:Button ID="btnSignIn" runat="server" Text="SIGN IN" CssClass="btn btn-dark" OnClick="BtnSignIn_Click" ValidationGroup="SignIn" />
                            </div>

                            <div style="margin-top:12px;" class="divider-or">or continue with</div>
                            <asp:Button ID="btnSignInOtp" runat="server" Text="SIGN IN WITH OTP" CssClass="social-btn otp-btn" OnClientClick="return false;" />
                            <div class="social-row">
                                <asp:Button ID="btnGoogle" runat="server" Text="Google" CssClass="social-btn" OnClientClick="return false;" />
                                <asp:Button ID="btnWhatsApp" runat="server" Text="Mobile OTP via WhatsApp" CssClass="social-btn" OnClientClick="return false;" />
                            </div>

                            <div style="margin-top:12px;">
                                <span>Don't have an account? </span><asp:LinkButton ID="lnkCreateOne" runat="server" CssClass="link-strong" CausesValidation="false" OnClick="SignUpTab_Click">Create one &rarr;</asp:LinkButton>
                            </div>
                            <div style="margin-top:6px;"><asp:HyperLink ID="hlBrowse" runat="server" NavigateUrl="~/Explore.aspx">Continue browsing without signing in</asp:HyperLink></div>
                        </asp:Panel>
                    </asp:View>

                    <asp:View ID="viewSignUp" runat="server">
                        <asp:Panel CssClass="ticket" runat="server">
                            <h3>JOIN CURB</h3>
                            <asp:Label ID="lblSignUpMsg" runat="server" CssClass="text-danger" EnableViewState="false" />
                            <asp:ValidationSummary ID="valSumSignUp" runat="server" ValidationGroup="SignUp" CssClass="text-danger" />

                            <div style="display:flex; gap:8px;">
                                <div style="flex:1;">
                                    <asp:TextBox ID="txtFirstName" runat="server" Placeholder="First name" ValidationGroup="SignUp" />
                                    <asp:RequiredFieldValidator ID="rfvFirst" runat="server" ControlToValidate="txtFirstName" ErrorMessage="First name required" ValidationGroup="SignUp" Display="Dynamic" />
                                </div>
                                <div style="flex:1;">
                                    <asp:TextBox ID="txtLastName" runat="server" Placeholder="Last name" ValidationGroup="SignUp" />
                                    <asp:RequiredFieldValidator ID="rfvLast" runat="server" ControlToValidate="txtLastName" ErrorMessage="Last name required" ValidationGroup="SignUp" Display="Dynamic" />
                                </div>
                            </div>

                            <div class="auth-form-row">
                                <asp:Label runat="server" AssociatedControlID="txtMobileSu">Mobile Number</asp:Label>
                                <div style="display:flex; gap:6px; align-items:center;">
                                    <asp:Label runat="server" CssClass="country-prefix">+91</asp:Label>
                                    <asp:TextBox ID="txtMobileSu" runat="server" ValidationGroup="SignUp" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvMobileSu" runat="server" ControlToValidate="txtMobileSu" ErrorMessage="Mobile required" ValidationGroup="SignUp" Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revMobileSu" runat="server" ControlToValidate="txtMobileSu" ErrorMessage="Invalid mobile" ValidationExpression="^[6-9]\d{9}$" ValidationGroup="SignUp" Display="Dynamic" />
                            </div>

                            <div class="auth-form-row">
                                <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email address" ValidationGroup="SignUp" />
                                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email required" ValidationGroup="SignUp" Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Invalid email" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ValidationGroup="SignUp" Display="Dynamic" />
                            </div>

                            <div class="auth-form-row">
                                <asp:TextBox ID="txtPasswordSu" runat="server" TextMode="Password" Placeholder="Password" ValidationGroup="SignUp" />
                                <asp:RequiredFieldValidator ID="rfvPasswordSu" runat="server" ControlToValidate="txtPasswordSu" ErrorMessage="Password required" ValidationGroup="SignUp" Display="Dynamic" />
                                <asp:CustomValidator ID="cvPasswordSu" runat="server" ControlToValidate="txtPasswordSu" OnServerValidate="CvPasswordSu_ServerValidate" ErrorMessage="Password must be at least 8 characters" ValidationGroup="SignUp" Display="Dynamic" />
                            </div>

                            <div class="auth-form-row">
                                <asp:DropDownList ID="ddlCity" runat="server" ValidationGroup="SignUp">
                                    <asp:ListItem>Select your city...</asp:ListItem>
                                    <asp:ListItem>Bengaluru</asp:ListItem>
                                    <asp:ListItem>Mumbai</asp:ListItem>
                                    <asp:ListItem>Delhi</asp:ListItem>
                                    <asp:ListItem>Hyderabad</asp:ListItem>
                                    <asp:ListItem>Pune</asp:ListItem>
                                    <asp:ListItem>Chennai</asp:ListItem>
                                    <asp:ListItem>Kolkata</asp:ListItem>
                                </asp:DropDownList>
                                <asp:CompareValidator ID="cmpCity" runat="server" ControlToValidate="ddlCity" Operator="NotEqual" ValueToCompare="Select your city..." ErrorMessage="Please select a city" ValidationGroup="SignUp" Display="Dynamic" Type="String" />
                            </div>

                            <div>
                                <asp:CheckBox ID="chkTerms" runat="server" Text="I agree to Curb's Terms of Service and Privacy Policy" />
                                <asp:CustomValidator ID="cvTerms" runat="server" OnServerValidate="CvTerms_ServerValidate" ErrorMessage="You must agree to the terms" ValidationGroup="SignUp" Display="Dynamic" />
                            </div>

                            <div style="margin-top:12px;">
                                <asp:Button ID="btnCreate" runat="server" Text="CREATE ACCOUNT" CssClass="btn btn-yellow" OnClick="BtnCreate_Click" ValidationGroup="SignUp" />
                            </div>

                            <div style="margin-top:12px;" class="divider-or">or sign up with</div>
                            <div class="social-row">
                                <asp:Button ID="btnGoogleSu" runat="server" Text="Google" CssClass="social-btn" OnClientClick="return false;" />
                                <asp:Button ID="btnWhatsAppSu" runat="server" Text="WhatsApp OTP" CssClass="social-btn" OnClientClick="return false;" />
                            </div>

                        </asp:Panel>
                    </asp:View>
                </asp:MultiView>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        // Simple password show/hide for demo
        function togglePassword(id) {
            var tb = document.getElementById(id);
            if (!tb) return;
            tb.type = tb.type === 'password' ? 'text' : 'password';
        }
    </script>
</asp:Content>
