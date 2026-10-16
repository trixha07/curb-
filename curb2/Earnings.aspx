<%@ Page Title="Earnings - Curb" Language="C#" MasterPageFile="~/Masters/Dashboard.master" AutoEventWireup="true" CodeBehind="Earnings.aspx.cs" Inherits="Curb.Earnings" %>
<%@ Register Src="~/Controls/StatCard.ascx" TagPrefix="uc" TagName="StatCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="DashContent" runat="server">
    <h2>EARNINGS</h2>
    <p class="text-muted">Income from the spaces you have listed on Curb.</p>

    <div class="stat-cards">
        <uc:StatCard ID="scTotal" runat="server" />
        <uc:StatCard ID="scThis" runat="server" />
        <uc:StatCard ID="scPending" runat="server" />
    </div>

    <h3 style="margin-top:24px;">MONTHLY INCOME</h3>
    <div class="ticket" style="margin-top:10px;">
        <div style="display:flex; align-items:flex-end; gap:18px; min-height:130px;">
            <asp:Repeater ID="rptIncome" runat="server" OnItemDataBound="RptIncome_ItemDataBound">
                <ItemTemplate>
                    <div style="display:flex; flex-direction:column; align-items:center; justify-content:flex-end;">
                        <div style="font-size:12px; margin-bottom:4px;">₹<%# Eval("Amount", "{0:N0}") %></div>
                        <div style="width:36px; border-radius:4px 4px 0 0; <%# Eval("BarStyle") %>"></div>
                        <div class="text-muted" style="font-size:12px; margin-top:4px;"><%# Eval("MonthShort") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <div style="margin-top:24px;">
        <asp:Button ID="btnToggleAdo" runat="server" Text="SHOW / HIDE COMPLETED BOOKINGS" CssClass="btn btn-dark" OnClick="BtnToggleAdo_Click" />
    </div>

    <asp:Panel ID="pnlAdo" runat="server" Visible="false">
        <asp:GridView ID="gvAdo" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None">
            <Columns>
                <asp:BoundField DataField="Code" HeaderText="Code" />
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false" />
                <asp:BoundField DataField="Hours" HeaderText="Hours" />
                <asp:BoundField DataField="Amount" HeaderText="Amount (₹)" DataFormatString="{0:N0}" HtmlEncode="false" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>