<%@ Page Title="Profile - Curb" Language="C#" MasterPageFile="~/Masters/Dashboard.master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Curb.Profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="DashContent" runat="server">
    <h2>PROFILE</h2>

    <div class="ticket" style="display:flex; align-items:center; gap:16px; margin:12px 0 18px 0;">
        <div id="divAvatar" runat="server" class="avatar-circle" style="width:64px; height:64px; font-size:20px; font-weight:700; flex-shrink:0;">RG</div>
        <div>
            <div id="divName" runat="server" style="font-weight:700; font-size:18px;">Rohan Gupta</div>
            <div id="divEmail" runat="server" class="text-muted">rohan.gupta@gmail.com</div>
            <div id="divSince" runat="server" class="text-muted">Member since March 2024</div>
        </div>
    </div>

    <div>
        <div>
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
                <asp:Label ID="lblError" runat="server" CssClass="text-danger" EnableViewState="false" />
            </div>
        </div>
    </div>
</asp:Content>
