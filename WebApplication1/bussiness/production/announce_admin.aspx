<%@ Page Title="Announcements" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_admin.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col announce-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left">
                <h3>Announcements and Surveys</h3>
                <p class="announce-lead">Create a campaign, start it, or review who has responded.</p>
            </div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink ID="lnkNew" runat="server" NavigateUrl="announce_edit.aspx" CssClass="btn announce-btn announce-btn-success"><i class="fa fa-plus"></i> New campaign</asp:HyperLink>
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger announce-msg"></asp:Label>
        <div class="x_panel modern-panel panel-list">
            <div class="x_title modern-title"><h2>Campaigns <small>draft, scheduled, live, and closed</small></h2><div class="clearfix"></div></div>
            <div class="x_content table-responsive">
                <asp:GridView ID="gvCampaigns" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" GridLines="None" OnRowCommand="gvCampaigns_RowCommand" EmptyDataText="No campaigns yet.">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="Id" />
                        <asp:BoundField DataField="Title" HeaderText="Title" />
                        <asp:BoundField DataField="CampaignType" HeaderText="Type" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="Priority" HeaderText="Priority" />
                        <asp:BoundField DataField="ResponseMode" HeaderText="Required response" />
                        <asp:BoundField DataField="StartOn" HeaderText="Start" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:BoundField DataField="CloseOn" HeaderText="Close" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <span class="announce-row-actions">
                                    <asp:HyperLink runat="server" NavigateUrl='<%# "announce_edit.aspx?id=" + Eval("Id") %>' Text="Edit" CssClass="btn announce-btn announce-btn-muted btn-xs" />
                                    <asp:HyperLink runat="server" NavigateUrl='<%# "announce_results.aspx?id=" + Eval("Id") %>' Text="Results" CssClass="btn announce-btn announce-btn-primary btn-xs" />
                                    <asp:LinkButton runat="server" CommandName="GoLive" CommandArgument='<%# Eval("Id") %>' Text="Start now" CssClass="btn announce-btn announce-btn-success btn-xs" />
                                    <asp:LinkButton runat="server" CommandName="CloseNow" CommandArgument='<%# Eval("Id") %>' Text="Close" CssClass="btn announce-btn announce-btn-warning btn-xs" />
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
