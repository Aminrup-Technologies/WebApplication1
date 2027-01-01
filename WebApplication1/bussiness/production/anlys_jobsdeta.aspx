<%@ Page Title="Dashboards Home" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="anlys_jobsdeta.aspx.cs" Inherits="WebApplication1.bussiness.production.anlys_jobsdeta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col" role="main">
        <div class="row">

            <div class="col-md-6" id="pnl_employee" runat="server" visible="true">
                <div class="x_panel">
                    <div class="x_title">
                        <h2>JOB & Manpower Data </h2>
                        <ul class="nav navbar-right panel_toolbox">
                            <li><a class="collapse-link"><i class="fa fa-chevron-up"></i></a>
                            </li>
                        </ul>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content">
                        <a class="btn btn-app" href="view_monthlyjobs.aspx" id="box_monthlysummary" runat="server" visible="true">
                            <div id="monthlysummary" class="badge bg-green" runat="server">
                                <asp:Label ID="Label17" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Monthly Summary
                        </a>
                        <a class="btn btn-app" href="view_dailyjobs.aspx" id="box_dailysummary" runat="server" visible="true">
                            <div id="dailysummary" class="badge bg-green" runat="server">
                                <asp:Label ID="lbl_factorsstatus" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Daily Summary

                        </a>
                        <a class="btn btn-app" href="swap_jobdate.aspx" id="box_swapjobdate" runat="server" visible="true">
                            <div id="swapjobdate" class="badge bg-green" runat="server">
                                <asp:Label ID="lbl_bankdatastatus" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-users"></i>Swap JOB Date
                        </a>
                        <a class="btn btn-app" href="jobapp_controller.aspx" id="blocked_jobid" runat="server" visible="true">
                            <div id="Div4" class="badge bg-green" runat="server">
                                <asp:Label ID="Label3" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-users"></i>Blocked JOBID
                        </a>
                        <a class="btn btn-app" href="job_approval_scorecard.aspx" id="box_approvalscorecard" runat="server" visible="false">
                            <div id="Div17" class="badge bg-green" runat="server">
                                <asp:Label ID="Label14" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-users"></i>Approval Scorecard
                        </a>
                        <a class="btn btn-app" href="manage_job_exceptions.aspx" id="A11" runat="server" visible="true">
                            <div id="Div15" class="badge bg-green" runat="server">
                                <asp:Label ID="Label12" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-users"></i>JOB Annmolies
                        </a>
                        <a class="btn btn-app" href="analyze_attendance_anomalies.aspx" id="A12" runat="server" visible="true">
                            <div id="Div16" class="badge bg-green" runat="server">
                                <asp:Label ID="Label13" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-users"></i>Atten Annmolies
                        </a>
                    </div>
                </div>
            </div>


            <div class="col-md-6" id="Div1" runat="server" visible="true">
                <div class="x_panel">
                    <div class="x_title">
                        <h2>Graphical Visibility </h2>
                        <ul class="nav navbar-right panel_toolbox">
                            <li><a class="collapse-link"><i class="fa fa-chevron-up"></i></a>
                            </li>
                        </ul>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content">
                        <a class="btn btn-app" href="overview.aspx" id="A1" runat="server" visible="true">
                            <div id="Div2" class="badge bg-green" runat="server">
                                <asp:Label ID="Label1" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Monthly Summary
                        </a>
                        <a class="btn btn-app" href="#" id="A2" runat="server" visible="true">
                            <div id="Div3" class="badge bg-warning" runat="server">
                                <asp:Label ID="Label2" runat="server" Text="WIP" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Daily Summary

                        </a>
                    </div>
                </div>
            </div>

            <div class="col-md-6" id="Div5" runat="server" visible="true">
                <div class="x_panel">
                    <div class="x_title">
                        <h2>Overall Complaince</h2>
                        <ul class="nav navbar-right panel_toolbox">
                            <li><a class="collapse-link"><i class="fa fa-chevron-up"></i></a>
                            </li>
                        </ul>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content">
                        <a class="btn btn-app" href="RolesOverview.aspx" id="A3" runat="server" visible="true">
                            <div id="Div6" class="badge bg-green" runat="server">
                                <asp:Label ID="Label4" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Roles
                        </a>
                        <a class="btn btn-app" href="JobOverview.aspx" id="A4" runat="server" visible="true">
                            <div id="Div7" class="badge bg-green" runat="server">
                                <asp:Label ID="Label5" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>JOB's
                        </a>
                        <a class="btn btn-app" href="ViolationsOverview.aspx" id="A5" runat="server" visible="true">
                            <div id="Div8" class="badge bg-green" runat="server">
                                <asp:Label ID="Label6" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Violations
                        </a>
                        <a class="btn btn-app" href="CSMDocShiftOverview.aspx" id="A6" runat="server" visible="true">
                            <div id="Div9" class="badge bg-green" runat="server">
                                <asp:Label ID="Label7" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>CSM & Shift
                        </a>
                        <a class="btn btn-app" href="PassMonitoring.aspx" id="A7" runat="server" visible="true">
                            <div id="Div10" class="badge bg-green" runat="server">
                                <asp:Label ID="Label8" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Passes
                        </a>
                    </div>
                </div>
            </div>


            <div class="col-md-6" id="Div11" runat="server" visible="true">
                <div class="x_panel">
                    <div class="x_title">
                        <h2>Finance Dashbaords</h2>
                        <ul class="nav navbar-right panel_toolbox">
                            <li><a class="collapse-link"><i class="fa fa-chevron-up"></i></a>
                            </li>
                        </ul>
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content">
                        <a class="btn btn-app" href="PayrollSummary.aspx" id="A8" runat="server" visible="true">
                            <div id="Div12" class="badge bg-green" runat="server">
                                <asp:Label ID="Label9" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Payroll
                        </a>
                        <a class="btn btn-app" href="LiveJOB_pnl.aspx" id="A9" runat="server" visible="true">
                            <div id="Div13" class="badge bg-green" runat="server">
                                <asp:Label ID="Label10" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>JOB's P&L
                        </a>
                        <a class="btn btn-app" href="Live_overall_pnl.aspx" id="A10" runat="server" visible="true">
                            <div id="Div14" class="badge bg-green" runat="server">
                                <asp:Label ID="Label11" runat="server" Text="Ok" Visible="true"></asp:Label>
                            </div>
                            <i class="fa fa-edit"></i>Comp P&L
                        </a>
                    </div>
                </div>
            </div>

        </div>
    </div>
</asp:Content>
