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

    <asp:Label ID="lblMsg" runat="server" EnableViewState="false" />

    <asp:Repeater ID="rptSpaces" runat="server" OnItemCommand="RptSpaces_ItemCommand">
        <ItemTemplate>
            <div class="ticket" style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px; gap:16px; flex-wrap:wrap;">
                <div>
                    <div style="font-weight:700;">S-<%# Eval("SpaceId") %> <span style="font-weight:600;"> <%# Eval("Title") %></span></div>
                    <div class="text-muted"><%# Eval("TypeName") %> · <%# Eval("Area") %>, <%# Eval("City") %> · <%# Eval("BookingsCount") %> bookings · earned ₹<%# Eval("EarningsTotal", "{0:0.##}") %></div>
                    <div style="margin-top:8px;">
                        ₹ <asp:TextBox ID="txtPrice" runat="server" Width="70" Text='<%# Eval("PricePerHour", "{0:0.##}") %>' />/hr
                        &nbsp;&nbsp;
                        <asp:CheckBox ID="chkOpen" runat="server" Text=" Open" Checked='<%# Convert.ToBoolean(Eval("IsOpen")) %>' />
                    </div>
                </div>
                <div style="text-align:right;">
                    <div><span class="badge-<%# ((string)Eval("Status")).ToLower() %>"><%# Eval("Status") %></span></div>
                    <div style="margin-top:8px;">
                        <asp:Button ID="btnSave" runat="server" Text="SAVE" CommandName="save" CommandArgument='<%# Eval("SpaceId") %>' CssClass="btn btn-dark" />
                        <asp:Button ID="btnDelete" runat="server" Text="DELETE" CommandName="delete" CommandArgument='<%# Eval("SpaceId") %>' CssClass="btn" OnClientClick="return confirm('Delete this space permanently?');" />
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
