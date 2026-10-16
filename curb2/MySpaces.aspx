<%@ Page Title="My Spaces - Curb" Language="C#" MasterPageFile="~/Masters/Dashboard.master" AutoEventWireup="true" CodeBehind="MySpaces.aspx.cs" Inherits="Curb.MySpaces" %>
<asp:Content ID="Content1" ContentPlaceHolderID="DashContent" runat="server">
    <div style="display:flex; justify-content:space-between; align-items:center;">
        <div>
            <h2>MY SPACES</h2>
            <p class="text-muted">Spaces you have listed for rent on Curb.</p>
        </div>
        <div>
            <asp:HyperLink ID="hlNew" runat="server" NavigateUrl="~/ListSpace.aspx" CssClass="btn btn-dark">+ NEW SPACE</asp:HyperLink>
        </div>
    </div>

    <asp:Repeater ID="rptSpaces" runat="server" OnItemDataBound="RptSpaces_ItemDataBound">
        <ItemTemplate>
            <div class="ticket" style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px;">
                <div>
                    <div style="font-weight:700;">S-<%# Eval("Id") %> <span style="font-weight:600;"> <%# Eval("Title") %></span></div>
                    <div class="text-muted"><%# Eval("Type") %> · ₹<%# Eval("PricePerHour") %>/hr · <%# Eval("BookingsCount") %> bookings</div>
                </div>
                <div style="text-align:right;">
                    <div style="font-weight:800;">₹<%# Eval("EarningsTotal") %></div>
                    <div><span class="badge-<%# ((string)Eval("Status")).ToLower() %>"><%# Eval("Status") %></span></div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
