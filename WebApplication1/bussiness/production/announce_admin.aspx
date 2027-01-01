<%@ Page Title="Announcements" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_admin.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col" role="main">
        <div class="page-title">
            <div class="title_left"><h3>Announcements and Surveys</h3></div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink ID="lnkNew" runat="server" NavigateUrl="announce_edit.aspx" CssClass="btn btn-success">New campaign</asp:HyperLink>
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger"></asp:Label>
        <asp:GridView ID="gvCampaigns" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" OnRowCommand="gvCampaigns_RowCommand" EmptyDataText="No campaigns yet.">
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
                        <asp:HyperLink runat="server" NavigateUrl='<%# "announce_edit.aspx?id=" + Eval("Id") %>' Text="Edit" />
                        &nbsp;
                        <asp:HyperLink runat="server" NavigateUrl='<%# "announce_results.aspx?id=" + Eval("Id") %>' Text="Results" />
                        &nbsp;
                        <asp:LinkButton runat="server" CommandName="GoLive" CommandArgument='<%# Eval("Id") %>' Text="Start now" />
                        &nbsp;
                        <asp:LinkButton runat="server" CommandName="CloseNow" CommandArgument='<%# Eval("Id") %>' Text="Close" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
