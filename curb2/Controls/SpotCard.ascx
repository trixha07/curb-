<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SpotCard.ascx.cs" Inherits="Curb.Controls.SpotCard" %>
<div class="ticket spot-card">
    <div class="spot-img-wrap">
        <asp:Image ID="imgSpot" runat="server" CssClass="spot-image" AlternateText="Parking space" />
        <asp:Label ID="lblStatus" runat="server" CssClass="spot-status" />
    </div>
    <div class="spot-body">
        <div class="spot-top">
            <div class="spot-titles">
                <asp:Label ID="lblTitle" runat="server" CssClass="spot-title" />
                <asp:Label ID="lblArea" runat="server" CssClass="spot-area" />
            </div>
            <asp:Label ID="lblPrice" runat="server" CssClass="spot-price" />
        </div>
        <div class="spot-meta">
            <asp:Label ID="lblHours" runat="server" />
            <asp:Label ID="lblDistance" runat="server" />
            <asp:Label ID="lblRating" runat="server" CssClass="spot-rating" />
        </div>
        <div class="spot-bottom">
            <div class="spot-tags"><asp:PlaceHolder ID="phTags" runat="server"></asp:PlaceHolder></div>
            <asp:Button ID="btnBook" runat="server" Text="BOOK" CssClass="btn btn-book" OnClick="BtnBook_Click" CausesValidation="false" />
        </div>
    </div>
</div>
