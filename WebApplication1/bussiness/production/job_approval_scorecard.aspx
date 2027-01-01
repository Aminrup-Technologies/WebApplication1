<%@ Page Title="Approval Scorecard" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="job_approval_scorecard.aspx.cs" Inherits="WebApplication1.bussiness.production.job_approval_scorecard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col" role="main">
        <div class="">
            <div class="page-title">
                <div class="title_left">
                    <h5>Approver 72-hour scorecard
                        <span class="badge" style="background: #e0f2f1; color: #1ABB9C; font-size: 13px; padding: 6px 12px; border: 1px solid #b2dfdb; font-weight: 600; margin-left: 8px;">
                            <i class="fa fa-calendar"></i>
                            <asp:Label ID="lbl_month" runat="server"></asp:Label>
                            <asp:Label ID="lbl_monthcode" Visible="false" runat="server"></asp:Label>
                            <asp:Label ID="lbl_year" runat="server"></asp:Label>
                        </span>
                    </h5>
                </div>
                <div class="title_right">
                    <div class="btn-group" role="group">
                        <asp:LinkButton ID="btn_prevmonth" runat="server" CssClass="btn btn-default btn-sm" OnClick="btn_prevmonth_Click" Style="font-weight: 600; color: #5a738e; background: #fff;">
                            <i class="fa fa-chevron-left"></i>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btn_currentdata" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btn_currentdata_Click" Style="background-color: #1ABB9C; border-color: #1ABB9C; font-weight: 600;">
                            Current
                        </asp:LinkButton>
                        <asp:LinkButton ID="btn_nextmonth" runat="server" CssClass="btn btn-default btn-sm" OnClick="btn_nextmonth_Click" Style="font-weight: 600; color: #5a738e; background: #fff;">
                            <i class="fa fa-chevron-right"></i>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <div class="clearfix"></div>

            <div class="row">
                <div class="col-md-12 col-sm-12">
                    <div class="x_panel">
                        <div class="x_title">
                            <h2>Filters</h2>
                            <div class="clearfix"></div>
                        </div>
                        <div class="x_content">
                            <div class="col-md-3 col-sm-6 form-group">
                                <label>In-charge Workman</label>
                                <asp:TextBox ID="txt_incharge" runat="server" CssClass="form-control form-control-sm rounded" MaxLength="50"></asp:TextBox>
                            </div>
                            <div class="col-md-3 col-sm-6 form-group">
                                <label>JOBID</label>
                                <asp:TextBox ID="txt_jobid" runat="server" CssClass="form-control form-control-sm rounded" MaxLength="50"></asp:TextBox>
                            </div>
                            <div class="col-md-6 col-sm-12 form-group">
                                <label>&nbsp;</label>
                                <div>
                                    <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-success btn-sm" OnClick="btn_search_Click" />
                                    <asp:Button ID="btn_refresh" runat="server" Text="Refresh" CssClass="btn btn-primary btn-sm" OnClick="btn_refresh_Click" />
                                    <asp:Button ID="btn_reset" runat="server" Text="Reset" CssClass="btn btn-danger btn-sm" OnClick="btn_reset_Click" />
                                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-sm btn-warning" PostBackUrl="~/bussiness/production/anlys_jobsdeta.aspx" />
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:Label ID="lbl_msg" runat="server" Text="Miss counts are WINDOW_MISSED_LOCK plus SHIELD_EXPIRED_RELOCK."></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12 col-sm-12">
                    <div class="x_panel">
                        <div class="x_title">
                            <h2>Counts by in-charge</h2>
                            <div class="clearfix"></div>
                        </div>
                        <div class="x_content">
                            <asp:GridView ID="gv_scorecard" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-striped table-hover table-bordered table-sm"
                                EmptyDataText="No approval-window misses recorded.">
                                <Columns>
                                    <asp:BoundField DataField="JOB_InchargeWrk" HeaderText="In-charge Workman" />
                                    <asp:BoundField DataField="JOB_InchargeName" HeaderText="In-charge Name" />
                                    <asp:BoundField DataField="MissCount" HeaderText="Misses" />
                                    <asp:BoundField DataField="FirstLockCount" HeaderText="First locks" />
                                    <asp:BoundField DataField="RelockCount" HeaderText="Re-locks" />
                                    <asp:BoundField DataField="UnlockCount" HeaderText="Admin unlocks" />
                                    <asp:BoundField DataField="LateCount" HeaderText="Late approvals" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12 col-sm-12">
                    <div class="x_panel">
                        <div class="x_title">
                            <h2>Audit trail</h2>
                            <div class="clearfix"></div>
                        </div>
                        <div class="x_content">
                            <asp:GridView ID="gv_trail" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-striped table-hover table-bordered table-sm"
                                EmptyDataText="No audit rows.">
                                <Columns>
                                    <asp:BoundField DataField="EventOn" HeaderText="When" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                                    <asp:TemplateField HeaderText="JOBID">
                                        <ItemTemplate>
                                            <a href='<%# Job360Url(Eval("JOBID")) %>' target="_blank"><%# Server.HtmlEncode(Convert.ToString(Eval("JOBID"))) %></a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="JobDate" HeaderText="JOBID Date" DataFormatString="{0:dd-MMM-yyyy}" NullDisplayText="" />
                                    <asp:BoundField DataField="BlockedOn" HeaderText="Blocked on" DataFormatString="{0:dd-MMM-yyyy HH:mm}" NullDisplayText="" />
                                    <asp:BoundField DataField="UnblockedOn" HeaderText="Unblocked on" DataFormatString="{0:dd-MMM-yyyy HH:mm}" NullDisplayText="" />
                                    <asp:BoundField DataField="JOB_InchargeWrk" HeaderText="In-charge" />
                                    <asp:BoundField DataField="JOB_InchargeName" HeaderText="Name" />
                                    <asp:BoundField DataField="EventType" HeaderText="Event" />
                                    <asp:BoundField DataField="ActorWrk" HeaderText="Actor" />
                                    <asp:BoundField DataField="ActorName" HeaderText="Actor name" />
                                    <asp:BoundField DataField="UnblockedUntil" HeaderText="Shield until" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                                    <asp:BoundField DataField="Detail" HeaderText="Detail" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
