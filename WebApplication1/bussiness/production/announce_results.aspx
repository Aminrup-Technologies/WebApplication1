<%@ Page Title="Announcement results" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_results.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_results" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col announce-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left">
                <h3>Campaign results</h3>
                <p class="announce-lead"><asp:Label ID="lblTitle" runat="server"></asp:Label></p>
            </div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink runat="server" NavigateUrl="announce_admin.aspx" CssClass="btn announce-btn announce-btn-muted"><i class="fa fa-arrow-left"></i> Back to campaigns</asp:HyperLink>
                <asp:Button ID="btnExport" runat="server" Text="Export CSV" CssClass="btn announce-btn announce-btn-primary" OnClick="btnExport_Click" />
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger announce-msg"></asp:Label>
        <div class="x_panel modern-panel panel-list">
            <div class="x_title modern-title"><h2>Recipients <small>reach and response</small></h2><div class="clearfix"></div></div>
            <div class="x_content table-responsive">
                <asp:GridView ID="gvResults" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No matching recipients.">
                    <Columns>
                        <asp:BoundField DataField="WorkmanSL" HeaderText="Workman" />
                        <asp:BoundField DataField="FullName" HeaderText="Name" />
                        <asp:BoundField DataField="LastAction" HeaderText="Response" />
                        <asp:BoundField DataField="OnDutyOn" HeaderText="On duty" />
                        <asp:BoundField DataField="RemindUntil" HeaderText="Remind until" />
                        <asp:BoundField DataField="AcknowledgedOn" HeaderText="Acknowledged" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="x_panel modern-panel panel-answers">
            <div class="x_title modern-title"><h2>Survey answers</h2><div class="clearfix"></div></div>
            <div class="x_content table-responsive">
                <asp:GridView ID="gvAnswers" runat="server" CssClass="table table-striped" AutoGenerateColumns="true" GridLines="None" EmptyDataText="No survey answers.">
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
