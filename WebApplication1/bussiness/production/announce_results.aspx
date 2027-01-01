<%@ Page Title="Announcement results" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_results.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_results" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col" role="main">
        <div class="page-title">
            <div class="title_left"><h3>Campaign results</h3></div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink runat="server" NavigateUrl="announce_admin.aspx" CssClass="btn btn-default">Back</asp:HyperLink>
                <asp:Button ID="btnExport" runat="server" Text="Export CSV" CssClass="btn btn-primary" OnClick="btnExport_Click" />
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger"></asp:Label>
        <h4><asp:Label ID="lblTitle" runat="server"></asp:Label></h4>
        <asp:GridView ID="gvResults" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" EmptyDataText="No matching recipients.">
            <Columns>
                <asp:BoundField DataField="WorkmanSL" HeaderText="Workman" />
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="LastAction" HeaderText="Response" />
                <asp:BoundField DataField="OnDutyOn" HeaderText="On duty" />
                <asp:BoundField DataField="RemindUntil" HeaderText="Remind until" />
                <asp:BoundField DataField="AcknowledgedOn" HeaderText="Acknowledged" />
            </Columns>
        </asp:GridView>
        <h4>Survey answers</h4>
        <asp:GridView ID="gvAnswers" runat="server" CssClass="table table-striped" AutoGenerateColumns="true" EmptyDataText="No survey answers.">
        </asp:GridView>
    </div>
</asp:Content>
