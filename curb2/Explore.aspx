<%@ Page Title="Explore - Curb" Language="C#" MasterPageFile="~/Masters/Site.master" AutoEventWireup="true" CodeBehind="Explore.aspx.cs" Inherits="Curb.Explore" %>
<%@ Register Src="~/Controls/SpotCard.ascx" TagPrefix="uc" TagName="SpotCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="explore-layout">
        <div class="map-panel">
            <div class="map-grid">
                <!-- Create a 4x4 grid of cells; roads are drawn with CSS inside each cell for demo -->
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
                <div class="map-cell"><div class="road-horizontal"></div><div class="road-vertical"></div></div>
            </div>

            <!-- Price pins absolute positions (approx) -->
            <div class="map-pin" style="left:20%; top:25%">₹25</div>
            <div class="map-pin" style="left:45%; top:35%">₹40</div>
            <div class="map-pin" style="left:70%; top:45%">₹50</div>
            <div class="map-pin" style="left:30%; top:70%">₹30</div>
            <div class="map-pin full" style="left:60%; top:72%">₹35</div>
            <div class="map-pin" style="left:80%; top:20%">₹20</div>

            <span class="map-street v" style="left:20%">RESIDENCY RD</span>
            <span class="map-street v" style="left:45%">CUNNINGHAM RD</span>
            <span class="map-street v" style="left:70%">RICHMOND RD</span>
            <span class="map-street h" style="top:24%">MG ROAD</span>
            <span class="map-street h" style="top:52%">TRINITY ROAD</span>
            <div class="map-zoom">
                <button type="button">+</button>
                <button type="button">-</button>
            </div>

            <div class="map-label">Bengaluru · Demo Map</div>
        </div>

        <aside class="filters-panel">
            <h4>Filters</h4>
            <div class="filter-row">
                <label>Max ₹</label>
                <asp:TextBox ID="txtMaxPrice" runat="server" TextMode="Range" Min="10" Max="100" AutoPostBack="true" OnTextChanged="Filter_Changed" />
                <span id="spMaxPrice" runat="server"><asp:Label ID="lblMaxPrice" runat="server" /></span>
            </div>

            <div class="filter-row" style="margin-top:8px;">
                <label>Distance</label>
                <asp:DropDownList ID="ddlDistance" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Value="0.5">0.5 km</asp:ListItem>
                    <asp:ListItem Value="1">1 km</asp:ListItem>
                    <asp:ListItem Value="2" Selected="True">2 km</asp:ListItem>
                    <asp:ListItem Value="5">5 km</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="filter-row" style="margin-top:8px;">
                <label>Vehicle</label>
                <asp:DropDownList ID="ddlVehicle" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem>Any</asp:ListItem>
                    <asp:ListItem>Two-wheeler</asp:ListItem>
                    <asp:ListItem>Hatchback</asp:ListItem>
                    <asp:ListItem>Sedan</asp:ListItem>
                    <asp:ListItem>SUV</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="filter-chips">
                <asp:CheckBox ID="chkAvailable" runat="server" CssClass="chip-check" Text="Available Now" AutoPostBack="true" OnCheckedChanged="Filter_Changed" />
                <asp:CheckBox ID="chkCovered" runat="server" CssClass="chip-check" Text="Covered" AutoPostBack="true" OnCheckedChanged="Filter_Changed" />
                <asp:CheckBox ID="chkEV" runat="server" CssClass="chip-check" Text="EV Charging" AutoPostBack="true" OnCheckedChanged="Filter_Changed" />
                <asp:CheckBox ID="chkCCTV" runat="server" CssClass="chip-check" Text="CCTV" AutoPostBack="true" OnCheckedChanged="Filter_Changed" />
            </div>

            <div class="spots-list">
                <div style="display:flex; justify-content:space-between; align-items:center;">
                    <h4 id="spCount" runat="server">0 SPOTS NEARBY</h4>
                    <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                        <asp:ListItem>Distance</asp:ListItem>
                        <asp:ListItem>Price</asp:ListItem>
                        <asp:ListItem>Rating</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <asp:Repeater ID="rptSpots" runat="server" OnItemDataBound="RptSpots_ItemDataBound">
                    <ItemTemplate>
                        <uc:SpotCard ID="scSpot" runat="server" OnBookClicked="Sc_BookClicked" />
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </aside>
    </div>

    <script>
        // Update max price label client-side when the range changes (if supported)
        var txt = document.getElementById('<%= txtMaxPrice.ClientID %>');
        var lbl = document.getElementById('<%= lblMaxPrice.ClientID %>');
        if (txt && lbl) {
            function updateMax() { lbl.innerText = txt.value; }
            txt.addEventListener('input', updateMax);
            updateMax();
        }
    </script>
</asp:Content>
