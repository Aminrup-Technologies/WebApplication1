<%@ Page Title="My announcements" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_inbox.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_inbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col announce-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left">
                <h3>My announcements</h3>
                <p class="announce-lead">Live and closed items addressed to you, with your latest response.</p>
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger announce-msg"></asp:Label>
        <div class="x_panel modern-panel panel-list">
            <div class="x_title modern-title"><h2>Inbox</h2><div class="clearfix"></div></div>
            <div class="x_content table-responsive">
                <asp:GridView ID="gvInbox" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No announcements for you.">
                    <Columns>
                        <asp:BoundField DataField="Title" HeaderText="Title" />
                        <asp:BoundField DataField="CampaignType" HeaderText="Type" />
                        <asp:BoundField DataField="Priority" HeaderText="Priority" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="LastAction" HeaderText="Your response" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
