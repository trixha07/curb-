<%@ Page Title="Profile - Curb" Language="C#" MasterPageFile="~/Masters/Dashboard.master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Curb.Profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="DashContent" runat="server">
    <div style="display:flex; gap:18px; align-items:flex-start;">
        <div style="width:220px; text-align:center;">
            <div class="avatar-large">RG</div>
            <div style="margin-top:8px; font-weight:700;">Rohan Gupta</div>
            <div class="text-muted">rohan.gupta@gmail.com</div>
            <div class="text-muted">Member since March 2024 · Bengaluru, Karnataka</div>
            <asp:Button ID="btnEditPhoto" runat="server" Text="EDIT PHOTO" CssClass="btn" />
        </div>

        <div style="flex:1;">
            <h2>Profile</h2>
            <asp:ValidationSummary ID="vsProfile" runat="server" CssClass="text-danger" />
            <div style="display:flex; gap:8px;">
                <div style="flex:1;">
                    <asp:TextBox ID="txtFirst" runat="server" Placeholder="First name" />
                    <asp:RequiredFieldValidator ID="rfvFirst" runat="server" ControlToValidate="txtFirst" ErrorMessage="Required" Display="Dynamic" />
                </div>
                <div style="flex:1;">
                    <asp:TextBox ID="txtLast" runat="server" Placeholder="Last name" />
                    <asp:RequiredFieldValidator ID="rfvLast" runat="server" ControlToValidate="txtLast" ErrorMessage="Required" Display="Dynamic" />
                </div>
            </div>

            <div style="margin-top:8px; display:flex; gap:8px;">
                <div style="flex:1;">
                    <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email" />
                    <asp:RegularExpressionValidator ID="revEmailP" runat="server" ControlToValidate="txtEmail" ErrorMessage="Invalid" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" Display="Dynamic" />
                </div>
                <div style="flex:1;">
                    <asp:TextBox ID="txtMobile" runat="server" Placeholder="Mobile" />
                    <asp:RegularExpressionValidator ID="revMobileP" runat="server" ControlToValidate="txtMobile" ErrorMessage="Invalid" ValidationExpression="^[6-9]\d{9}$" Display="Dynamic" />
                </div>
            </div>

            <div style="margin-top:8px; display:flex; gap:8px;">
                <asp:TextBox ID="txtCity" runat="server" Placeholder="City" />
                <asp:TextBox ID="txtVehicle" runat="server" Placeholder="Preferred Vehicle" />
            </div>

            <div style="margin-top:8px;">
                <asp:TextBox ID="txtUpi" runat="server" Placeholder="UPI ID for payouts" />
                <asp:RegularExpressionValidator ID="revUpiP" runat="server" ControlToValidate="txtUpi" ErrorMessage="Invalid UPI" ValidationExpression="^[\w\.\-\+]+@[\w]+$" Display="Dynamic" />
            </div>

            <div style="margin-top:12px;">
                <asp:Button ID="btnSave" runat="server" Text="SAVE CHANGES" CssClass="btn btn-dark" OnClick="BtnSave_Click" />
                <asp:Label ID="lblSuccess" runat="server" CssClass="text-success" Visible="false">Profile saved.</asp:Label>
            </div>
        </div>
    </div>
</asp:Content>
