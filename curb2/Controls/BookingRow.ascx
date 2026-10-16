<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BookingRow.ascx.cs" Inherits="Curb.Controls.BookingRow" %>
<div class="ticket booking-row" style="display:flex; align-items:center; justify-content:space-between; gap:12px;">
    <div>
        <div style="display:flex; gap:8px; align-items:center;">
            <span class="chip">BOOKING</span>
            <asp:Label ID="lblCode" runat="server" CssClass="logo-text"></asp:Label>
        </div>
        <div style="margin-top:6px;">
            <asp:Label ID="lblTitle" runat="server"></asp:Label>
            <div class="text-muted"><asp:Label ID="lblDateTime" runat="server" /></div>
        </div>
    </div>

    <div style="text-align:right;">
        <div><asp:Label ID="lblAmount" runat="server" CssClass="h3" /></div>
        <div style="margin-top:6px;"><asp:Label ID="lblStatus" runat="server" /></div>
    </div>
</div>
