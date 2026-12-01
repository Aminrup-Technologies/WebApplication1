<%@ Page Title="e-LMS" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="lms_home.aspx.cs" Inherits="WebApplication1.bussiness.production.lms_home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css/lms.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col lms-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left"><h3>e-LMS</h3></div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-info"></asp:Label>
        <div class="row">
            <div class="col-md-4 col-sm-12">
                <div class="x_panel modern-panel">
                    <div class="x_title modern-title">
                        <h2>Employee <small>My learning</small></h2>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content" style="padding-top: 15px;">
                        <a class="btn btn-app modern-btn" href="lms_mylearning.aspx">
                            <span class="badge bg-green" id="badgeTopics" runat="server">0</span>
                            <i class="fa fa-book"></i>My Learning
                        </a>
                    </div>
                </div>
            </div>
            <asp:Panel ID="pnlHr" runat="server" CssClass="col-md-4 col-sm-12" Visible="false">
                <div class="x_panel modern-panel">
                    <div class="x_title modern-title">
                        <h2>HR <small>Who must take a course</small></h2>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content" style="padding-top: 15px;">
                        <a class="btn btn-app modern-btn" href="lms_assign.aspx">
                            <i class="fa fa-users"></i>Assign Courses
                        </a>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlAdmin" runat="server" CssClass="col-md-4 col-sm-12" Visible="false">
                <div class="x_panel modern-panel">
                    <div class="x_title modern-title">
                        <h2>Admin <small>Courses and quizzes</small></h2>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content" style="padding-top: 15px;">
                        <a class="btn btn-app modern-btn" href="lms_admin.aspx">
                            <span class="badge bg-green" id="badgeCourses" runat="server">0</span>
                            <i class="fa fa-pencil-square-o"></i>Courses
                        </a>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
