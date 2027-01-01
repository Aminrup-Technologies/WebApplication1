<%@ Page Title="My announcements" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_inbox.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_inbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col" role="main">
        <div class="page-title">
            <div class="title_left"><h3>My announcements</h3></div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger"></asp:Label>
        <asp:GridView ID="gvInbox" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" EmptyDataText="No announcements for you.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="CampaignType" HeaderText="Type" />
                <asp:BoundField DataField="Priority" HeaderText="Priority" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="LastAction" HeaderText="Your response" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
