<%@ Page Title="My Bookings - Curb" Language="C#" MasterPageFile="~/Masters/Dashboard.master" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="Curb.Bookings" %>
<%@ Register Src="~/Controls/BookingRow.ascx" TagPrefix="uc" TagName="BookingRow" %>
<asp:Content ID="Content1" ContentPlaceHolderID="DashContent" runat="server">
    <h2>MY BOOKINGS</h2>
    <p class="text-muted">All your past and upcoming parking reservations.</p>

    <asp:Repeater ID="rptBookings" runat="server" OnItemDataBound="RptBookings_ItemDataBound">
        <ItemTemplate>
            <uc:BookingRow ID="br" runat="server" />
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
