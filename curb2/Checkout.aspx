<%@ Page Title="Checkout - Curb" Language="C#" MasterPageFile="~/Masters/Site.master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="Curb.Checkout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="checkout-wrap">
    <div class="checkout-header"><a href="javascript:history.back()">← BACK</a> / <strong>CHECKOUT</strong></div>
    <div class="checkout-layout">
        <div class="checkout-left">
            <asp:Panel CssClass="ticket small" runat="server">
                <h4>BOOKING SUMMARY</h4>
                <div style="display:flex; gap:12px; align-items:center;">
                    <asp:Image ID="imgSpot" runat="server" Width="120px" Height="80px" />
                    <div>
                        <asp:Label ID="lblSpotTitle" runat="server" CssClass="h4"></asp:Label>
                        <div class="text-muted"><asp:Label ID="lblSpotArea" runat="server" /></div>
                        <div style="margin-top:6px;"><asp:Label ID="lblSpotRating" runat="server" /></div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel CssClass="ticket small" runat="server" style="margin-top:12px;">
                <h4>DATE &amp; TIME</h4>
                <span class="field-label">Date (DD/MM/YYYY)</span> <span class="field-label" style="margin-left:42%">Start time</span>
                <div style="display:flex; gap:8px;">
                    <div style="flex:1;">
                        <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtDate" ErrorMessage="Choose a date" CssClass="val-msg" Display="Dynamic" />
                    </div>
                    <div style="width:140px;">
                        <asp:TextBox ID="txtTime" runat="server" TextMode="Time" />
                    </div>
                </div>

                <div style="margin-top:12px;">
                    <span class="field-label">Duration</span>
                    <asp:RadioButtonList ID="rblDuration" runat="server" RepeatLayout="Flow" CssClass="pill-list" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="Duration_Changed">
                        <asp:ListItem Value="1">1H</asp:ListItem>
                        <asp:ListItem Value="2">2H</asp:ListItem>
                        <asp:ListItem Value="3" Selected="True">3H</asp:ListItem>
                        <asp:ListItem Value="4">4H</asp:ListItem>
                        <asp:ListItem Value="5">5H</asp:ListItem>
                        <asp:ListItem Value="6">6H</asp:ListItem>
                        <asp:ListItem Value="8">8H</asp:ListItem>
                        <asp:ListItem Value="10">10H</asp:ListItem>
                        <asp:ListItem Value="12">12H</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
            </asp:Panel>

            <asp:Panel CssClass="ticket small" runat="server" style="margin-top:12px;">
                <h4>VEHICLE DETAILS</h4>
                <span class="field-label">Number plate</span> <span class="field-label" style="margin-left:40%">Vehicle type</span>
                <div style="display:flex; gap:8px;">
                    <asp:TextBox ID="txtNumber" runat="server" Placeholder="KA 01 AB 1234" />
                    <asp:DropDownList ID="ddlVehicleType" runat="server">
                        <asp:ListItem>Maruti Swift / Hyundai i20</asp:ListItem>
                        <asp:ListItem>Hatchback</asp:ListItem>
                        <asp:ListItem>Sedan</asp:ListItem>
                        <asp:ListItem>SUV</asp:ListItem>
                        <asp:ListItem>Two-wheeler</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ValidationExpression="^[A-Za-z]{2}\s?\d{2}\s?[A-Za-z]{1,2}\s?\d{4}$" ErrorMessage="Invalid number plate (e.g. KA 01 AB 1234)" CssClass="val-msg" Display="Dynamic" />
                <asp:RequiredFieldValidator ID="rfvNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Enter your number plate" CssClass="val-msg" Display="Dynamic" />
            </asp:Panel>
        </div>

        <div class="checkout-right">
            <asp:Panel CssClass="ticket small" runat="server">
                <h4>PRICE BREAKDOWN</h4>
                <div class="price-line"><span id="spRate" runat="server"></span><span id="spBase" runat="server"></span></div>
                <div class="price-line"><span>Platform fee (10%)</span><span id="spFee" runat="server"></span></div>
                <div class="price-line"><span>GST (18%)</span><span id="spGst" runat="server"></span></div>
                <hr class="dash" />
                <div class="price-line"><strong>TOTAL</strong><strong class="total-amount" id="spTotal" runat="server"></strong></div>
            </asp:Panel>

            <asp:Panel CssClass="ticket small" runat="server" style="margin-top:12px;">
                <h4>PAYMENT METHOD</h4>
                <asp:RadioButtonList ID="rblPayment" runat="server" RepeatLayout="Flow" CssClass="pay-list" AutoPostBack="true" OnSelectedIndexChanged="Payment_Changed">
                    <asp:ListItem Value="UPI">UPI (GPay / PhonePe / Paytm)</asp:ListItem>
                    <asp:ListItem Value="Card">Debit / Credit Card</asp:ListItem>
                    <asp:ListItem Value="Net">Net Banking</asp:ListItem>
                </asp:RadioButtonList>

                <asp:Panel ID="pnlUPI" runat="server">
                    <asp:TextBox ID="txtUPI" runat="server" Placeholder="Enter UPI ID (e.g. 98765@okaxis)" />
                    <asp:RegularExpressionValidator ID="revUPI" runat="server" ControlToValidate="txtUPI" ValidationExpression="^[\w\.\-\+]+@[\w]+$" ErrorMessage="Invalid UPI ID" CssClass="val-msg" Display="Dynamic" />
                    <asp:RequiredFieldValidator ID="rfvUPI" runat="server" ControlToValidate="txtUPI" ErrorMessage="Enter your UPI ID" CssClass="val-msg" Display="Dynamic" />
                </asp:Panel>

                <asp:Panel ID="pnlCard" runat="server" Visible="false">
                    <asp:TextBox ID="txtCardNumber" runat="server" Placeholder="Card number" />
                    <asp:TextBox ID="txtExpiry" runat="server" Placeholder="MM/YY" />
                    <asp:TextBox ID="txtCvv" runat="server" Placeholder="CVV" />
                </asp:Panel>

                <asp:Panel ID="pnlNet" runat="server" Visible="false">
                    <asp:DropDownList ID="ddlBank" runat="server">
                        <asp:ListItem>State Bank</asp:ListItem>
                        <asp:ListItem>HDFC</asp:ListItem>
                        <asp:ListItem>ICICI</asp:ListItem>
                    </asp:DropDownList>
                </asp:Panel>

                <asp:Label ID="lblError" runat="server" CssClass="val-msg" EnableViewState="false" />
                <asp:Button ID="btnConfirm" runat="server" Text="CONFIRM &amp; PAY" CssClass="btn btn-dark" OnClick="BtnConfirm_Click" />
                <div class="confirm-note">Secured by Razorpay · GST included · Free cancellation up to 1 hr before</div>
            </asp:Panel>
        </div>
    </div>
    </div>
</asp:Content>
