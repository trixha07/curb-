<%@ Page Title="Booking Confirmed - Curb" Language="C#" MasterPageFile="~/Masters/Site.master" AutoEventWireup="true" CodeBehind="Confirmation.aspx.cs" Inherits="Curb.Confirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="ticket confirm-card">
        <div class="check-success">
            <div style="width:56px; height:56px; border-radius:50%; background:var(--green); color:#fff; display:inline-flex; align-items:center; justify-content:center; font-size:28px;">&#10003;</div>
            <h3>BOOKING CONFIRMED</h3>
            <div class="code" id="lblCode" runat="server"></div>
            <div id="lblAddress" runat="server" class="text-muted"></div>
            <div id="lblDateTime" runat="server" class="text-muted"></div>
            <p style="margin-top:12px;">A confirmation has been sent to your registered mobile number. Show your booking code at the entrance.</p>
            <div style="display:flex; gap:12px; justify-content:center; margin-top:12px;">
                <asp:HyperLink ID="hlExplore" runat="server" NavigateUrl="~/Explore.aspx" CssClass="btn btn-outline">EXPLORE MORE</asp:HyperLink>
                <asp:HyperLink ID="hlMyBookings" runat="server" NavigateUrl="~/Bookings.aspx" CssClass="btn btn-dark">MY BOOKINGS</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>