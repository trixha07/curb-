<%@ Page Title="List Your Space - Curb" Language="C#" MasterPageFile="~/Masters/Site.master" AutoEventWireup="true" CodeBehind="ListSpace.aspx.cs" Inherits="Curb.ListSpace" MaintainScrollPositionOnPostBack="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="list-wrap">
        <!-- Step indicator: classes are set in code-behind from MultiView.ActiveViewIndex -->
        <div class="stepper">
            <div class="step" id="step1" runat="server"><div class="circle" id="c1" runat="server">1</div><div class="label">Address &amp; Photos</div></div>
            <div class="step-line" id="line1" runat="server"></div>
            <div class="step" id="step2" runat="server"><div class="circle" id="c2" runat="server">2</div><div class="label">Availability &amp; Price</div></div>
            <div class="step-line" id="line2" runat="server"></div>
            <div class="step" id="step3" runat="server"><div class="circle" id="c3" runat="server">3</div><div class="label">Review &amp; Publish</div></div>
        </div>

        <asp:MultiView ID="mvSteps" runat="server" ActiveViewIndex="0">

            <%-- ============ STEP 1 ============ --%>
            <asp:View ID="view1" runat="server">
                <div class="ticket wizard-card">
                    <h3>ADDRESS &amp; PHOTOS</h3>

                    <span class="field-label">Full address</span>
                    <asp:TextBox ID="txtAddress" runat="server" Placeholder="e.g. 14th Cross, Koramangala 5th Block, Bengaluru - 560095" />
                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress" ErrorMessage="Please enter the full address" CssClass="val-msg" Display="Dynamic" ValidationGroup="Step1" />

                    <div class="two-col">
                        <div>
                            <span class="field-label">Space type</span>
                            <asp:DropDownList ID="ddlSpaceType" runat="server">
                                <asp:ListItem>Select type...</asp:ListItem>
                                <asp:ListItem>Driveway</asp:ListItem>
                                <asp:ListItem>Covered Garage</asp:ListItem>
                                <asp:ListItem>Open Lot</asp:ListItem>
                                <asp:ListItem>Basement</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvType" runat="server" ControlToValidate="ddlSpaceType" InitialValue="Select type..." ErrorMessage="Please select a space type" CssClass="val-msg" Display="Dynamic" ValidationGroup="Step1" />
                        </div>
                        <div>
                            <span class="field-label">Max vehicle size</span>
                            <asp:DropDownList ID="ddlMaxVehicle" runat="server">
                                <asp:ListItem>Two-wheeler</asp:ListItem>
                                <asp:ListItem>Hatchback</asp:ListItem>
                                <asp:ListItem>Sedan</asp:ListItem>
                                <asp:ListItem Selected="True">SUV</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <asp:CheckBoxList ID="cblFeatures" runat="server" RepeatLayout="Flow" CssClass="chip-list">
                        <asp:ListItem>CCTV</asp:ListItem>
                        <asp:ListItem>Covered / Shade</asp:ListItem>
                        <asp:ListItem>EV Charging</asp:ListItem>
                        <asp:ListItem>Two-Wheeler OK</asp:ListItem>
                        <asp:ListItem>Security Guard</asp:ListItem>
                    </asp:CheckBoxList>

                    <div class="drag-drop">
                        <div class="drag-icon">&#128247;</div>
                        <div class="drag-title">DRAG &amp; DROP PHOTOS</div>
                        <div class="text-muted">Upload up to 8 photos of your space. JPG or PNG, max 10MB each.</div>
                        <asp:FileUpload ID="fuPhotos" runat="server" AllowMultiple="true" accept=".jpg,.jpeg,.png" />
                        <asp:CustomValidator ID="cvFiles" runat="server" OnServerValidate="CvFiles_ServerValidate" ErrorMessage="Photos must be JPG or PNG, max 10MB each, up to 8 files" CssClass="val-msg" Display="Dynamic" ValidationGroup="Step1" />
                    </div>

                    <div class="wizard-actions right">
                        <asp:Button ID="btnNext1" runat="server" Text="NEXT STEP &rarr;" CssClass="btn btn-dark" OnClick="BtnNext1_Click" ValidationGroup="Step1" />
                    </div>
                </div>
            </asp:View>

            <%-- ============ STEP 2 ============ --%>
            <asp:View ID="view2" runat="server">
                <div class="ticket wizard-card">
                    <h3>AVAILABILITY &amp; PRICE</h3>
                    <p class="text-muted">Tap the time slots when your space is free for parking.</p>

                    <div class="slot-head"><span></span><span>Mon</span><span>Tue</span><span>Wed</span><span>Thu</span><span>Fri</span><span>Sat</span><span>Sun</span></div>
                    <asp:Repeater ID="rptRows" runat="server">
                        <ItemTemplate>
                            <div class="slot-row">
                                <span class="hour"><%# Container.DataItem %></span>
                                <asp:CheckBox ID="cb0" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                                <asp:CheckBox ID="cb1" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                                <asp:CheckBox ID="cb2" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                                <asp:CheckBox ID="cb3" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                                <asp:CheckBox ID="cb4" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                                <asp:CheckBox ID="cb5" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                                <asp:CheckBox ID="cb6" runat="server" Text="&nbsp;" CssClass="slot" AutoPostBack="true" OnCheckedChanged="CbSlot_CheckedChanged" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <div class="price-area">
                        <div>
                            <span class="field-label">Price per hour (&#8377;)</span>
                            <div class="price-input"><span>&#8377;</span><asp:TextBox ID="txtPrice" runat="server" AutoPostBack="true" OnTextChanged="Price_Changed" Text="30" /><span>/ hr</span></div>
                            <asp:RegularExpressionValidator ID="revPrice" runat="server" ControlToValidate="txtPrice" ValidationExpression="^\d{1,4}$" ErrorMessage="Enter a whole number price" CssClass="val-msg" Display="Dynamic" ValidationGroup="Step2" />
                            <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice" ErrorMessage="Price is required" CssClass="val-msg" Display="Dynamic" ValidationGroup="Step2" />
                            <div class="quick-price">
                                <asp:LinkButton ID="lnk20" runat="server" CommandArgument="20" OnCommand="QuickPrice_Command" CausesValidation="false" CssClass="qp">&#8377;20</asp:LinkButton>
                                <asp:LinkButton ID="lnk30" runat="server" CommandArgument="30" OnCommand="QuickPrice_Command" CausesValidation="false" CssClass="qp">&#8377;30</asp:LinkButton>
                                <asp:LinkButton ID="lnk40" runat="server" CommandArgument="40" OnCommand="QuickPrice_Command" CausesValidation="false" CssClass="qp">&#8377;40</asp:LinkButton>
                                <asp:LinkButton ID="lnk50" runat="server" CommandArgument="50" OnCommand="QuickPrice_Command" CausesValidation="false" CssClass="qp">&#8377;50</asp:LinkButton>
                                <asp:LinkButton ID="lnk60" runat="server" CommandArgument="60" OnCommand="QuickPrice_Command" CausesValidation="false" CssClass="qp">&#8377;60</asp:LinkButton>
                            </div>
                        </div>

                        <div class="est-card">
                            <div class="est-label">EST. WEEKLY</div>
                            <div id="spWeekly" runat="server" class="est-big">&#8377;0</div>
                            <div id="spWeeklyCaption" runat="server" class="est-cap">0 hrs &times; &#8377;0/hr</div>
                            <div class="est-sep"></div>
                            <div class="est-label">Monthly est.</div>
                            <div id="spMonthly" runat="server" class="est-mid">&#8377;0</div>
                        </div>
                    </div>

                    <div class="wizard-actions between">
                        <asp:Button ID="btnBack2" runat="server" Text="&larr; BACK" CssClass="btn btn-outline" OnClick="BtnBack2_Click" CausesValidation="false" />
                        <asp:Button ID="btnNext2" runat="server" Text="NEXT STEP &rarr;" CssClass="btn btn-dark" OnClick="BtnNext2_Click" ValidationGroup="Step2" />
                    </div>
                </div>
            </asp:View>

            <%-- ============ STEP 3 ============ --%>
            <asp:View ID="view3" runat="server">
                <div class="ticket wizard-card">
                    <h3>REVIEW &amp; PUBLISH</h3>

                    <div class="review-row"><div><span class="field-label">Address</span><div id="rvAddress" runat="server" class="rv-val"></div></div>
                        <asp:LinkButton ID="lnkEdit1" runat="server" OnClick="GotoStep1" CausesValidation="false" CssClass="edit-link">EDIT</asp:LinkButton></div>
                    <div class="review-row"><div><span class="field-label">Type</span><div id="rvType" runat="server" class="rv-val"></div></div>
                        <asp:LinkButton ID="lnkEdit2" runat="server" OnClick="GotoStep1" CausesValidation="false" CssClass="edit-link">EDIT</asp:LinkButton></div>
                    <div class="review-row"><div><span class="field-label">Price</span><div id="rvPrice" runat="server" class="rv-val"></div></div>
                        <asp:LinkButton ID="lnkEdit3" runat="server" OnClick="GotoStep2" CausesValidation="false" CssClass="edit-link">EDIT</asp:LinkButton></div>
                    <div class="review-row"><div><span class="field-label">Availability</span><div id="rvAvail" runat="server" class="rv-val"></div></div>
                        <asp:LinkButton ID="lnkEdit4" runat="server" OnClick="GotoStep2" CausesValidation="false" CssClass="edit-link">EDIT</asp:LinkButton></div>

                    <div class="earn-card">
                        <div>
                            <div class="est-label">PROJECTED MONTHLY EARNINGS</div>
                            <div id="rvMonthly" runat="server" class="earn-big">&#8377;0</div>
                            <div class="est-cap">After Curb's 15% commission: <span id="rvAfter" runat="server">&#8377;0</span>/mo</div>
                        </div>
                        <div class="earn-icon">&#128663;</div>
                    </div>

                    <div class="wizard-actions between">
                        <asp:Button ID="btnBack3" runat="server" Text="&larr; BACK" CssClass="btn btn-outline" OnClick="BtnBack3_Click" CausesValidation="false" />
                        <asp:Button ID="btnPublish" runat="server" Text="PUBLISH MY SPACE &rarr;" CssClass="btn btn-orange publish-btn" OnClick="BtnPublish_Click" CausesValidation="false" />
                        <asp:Label ID="lblPublishMsg" runat="server" CssClass="text-danger" EnableViewState="false" />
                    </div>
                </div>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
