<%@ Page Title="My Learning" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="lms_mylearning.aspx.cs" Inherits="WebApplication1.bussiness.production.lms_mylearning" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css/lms.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col lms-page" role="main">
        <div class="page-title modern-page-header"><div class="title_left"><h3>e-LMS : My Learning</h3></div></div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-info"></asp:Label>
        <asp:Panel ID="pnlMain" runat="server">
            <div class="x_panel modern-panel">
                <div class="x_title modern-title"><h2>Assigned topics</h2><div class="clearfix"></div></div>
                <div class="x_content">
                    <asp:GridView ID="gvTopics" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="No courses are assigned to you.">
                        <Columns>
                            <asp:BoundField DataField="CourseName" HeaderText="Course" />
                            <asp:BoundField DataField="TopicName" HeaderText="Topic" />
                            <asp:BoundField DataField="ContentType" HeaderText="Type" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:BoundField DataField="BestScoreText" HeaderText="Best score" />
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:HyperLink ID="lnkOpen" runat="server" Text="Open" Visible='<%# Eval("CanOpen").ToString() == "1" %>' NavigateUrl='<%# "lms_learn.aspx?topic=" + Eval("TopicId") %>' />
                                    <asp:Label ID="lblUnpublished" runat="server" Visible='<%# Eval("CanOpen").ToString() != "1" %>' Text="Not open yet. On Courses, add a quiz and tick Active." />
                                    <asp:HyperLink ID="lnkCert" runat="server" Text="Certificate" Visible='<%# Eval("CertificateId").ToString() != "0" %>' NavigateUrl='<%# "lms_certificate.aspx?id=" + Eval("CertificateId") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="x_panel modern-panel">
                <div class="x_title modern-title"><h2>Course certificates</h2><div class="clearfix"></div></div>
                <div class="x_content">
                    <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="A course certificate appears after every active topic is passed.">
                        <Columns>
                            <asp:BoundField DataField="CourseName" HeaderText="Course" />
                            <asp:BoundField DataField="CertificateNo" HeaderText="Number" />
                            <asp:BoundField DataField="ScorePercent" HeaderText="Score" />
                            <asp:BoundField DataField="IssuedOnText" HeaderText="Issued" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <a href='<%# "lms_certificate.aspx?id=" + Eval("Id") %>'>Download</a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
