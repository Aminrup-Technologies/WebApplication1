<%@ Page Title="e-LMS Assign" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="lms_assign.aspx.cs" Inherits="WebApplication1.bussiness.production.lms_assign" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css/lms.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col lms-page" role="main">
        <div class="page-title modern-page-header"><div class="title_left"><h3>e-LMS : Assign courses</h3></div></div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-info"></asp:Label>
        <asp:Panel ID="pnlMain" runat="server">
            <div class="x_panel modern-panel">
                <div class="x_content">
                    <div class="form-group">
                        <label>Course</label>
                        <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
            </div>
            <asp:Panel ID="pnlRule" runat="server" Visible="false">
                <div class="x_panel modern-panel">
                    <div class="x_title modern-title"><h2>Assignment rule</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="row">
                            <div class="col-md-4 form-group"><label>Rule name</label><asp:TextBox ID="txtRuleName" runat="server" CssClass="form-control form-control-sm" MaxLength="200"></asp:TextBox></div>
                            <div class="col-md-2 form-group"><label>Active</label><br /><asp:CheckBox ID="chkRuleActive" runat="server" Checked="true" /></div>
                        </div>
                        <div class="row">
                            <div class="col-md-4 form-group"><label>Designation</label><asp:DropDownList ID="ddlDesignation" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                            <div class="col-md-4 form-group"><label>Skill category</label><asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                            <div class="col-md-4 form-group"><label>Country</label><asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                            <div class="col-md-4 form-group"><label>State</label><asp:DropDownList ID="ddlState" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                            <div class="col-md-4 form-group"><label>Work region</label><asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                            <div class="col-md-4 form-group"><label>Work company</label><asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                            <div class="col-md-4 form-group"><label>Worksite</label><asp:DropDownList ID="ddlWorksite" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList></div>
                        </div>
                        <div class="form-group">
                            <label>Employee codes</label>
                            <asp:TextBox ID="txtEmployeeCodes" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Rows="2"></asp:TextBox>
                            <small class="text-muted">Optional. Separate codes with commas. Filled filters are combined. Several rules on one course are alternatives. Department is not a filter.</small>
                        </div>
                        <asp:Button ID="btnPreview" runat="server" Text="Preview matches" CssClass="btn btn-default btn-sm" OnClick="btnPreview_Click" />
                        <asp:Button ID="btnSaveRule" runat="server" Text="Save rule" CssClass="btn btn-success btn-sm" OnClick="btnSaveRule_Click" />
                        <asp:HyperLink ID="lnkNewRule" runat="server" CssClass="btn btn-default btn-sm" Text="New rule"></asp:HyperLink>
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh assignments" CssClass="btn btn-primary btn-sm" OnClick="btnRefresh_Click" />
                        <asp:GridView ID="gvPreview" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="">
                            <Columns>
                                <asp:BoundField DataField="WorkmanSL" HeaderText="Employee code" />
                                <asp:BoundField DataField="FullName" HeaderText="Name" />
                                <asp:BoundField DataField="SkillDesignation" HeaderText="Designation" />
                                <asp:BoundField DataField="WorkRegion" HeaderText="Region" />
                                <asp:BoundField DataField="WorkCompany" HeaderText="Company" />
                            </Columns>
                        </asp:GridView>
                        <asp:GridView ID="gvRules" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="No rules yet." OnRowCommand="gvRules_RowCommand">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <a href='<%# "lms_assign.aspx?course=" + Request.QueryString["course"] + "&rule=" + Eval("Id") %>'>Open</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="RuleName" HeaderText="Rule" />
                                <asp:BoundField DataField="ActiveText" HeaderText="Active" />
                                <asp:BoundField DataField="SkillDesignationDB" HeaderText="Designation" />
                                <asp:BoundField DataField="WorkRegion" HeaderText="Region" />
                                <asp:BoundField DataField="WorkCompany" HeaderText="Company" />
                                <asp:BoundField DataField="EmployeeCount" HeaderText="Employee codes" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnDeactivate" runat="server" CommandName="Deactivate" CommandArgument='<%# Eval("Id") %>' Text="Deactivate" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="x_panel modern-panel">
                    <div class="x_title modern-title"><h2>Exclude an employee</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="row">
                            <div class="col-md-3 form-group"><label>Employee code</label><asp:TextBox ID="txtExclude" runat="server" CssClass="form-control form-control-sm"></asp:TextBox></div>
                            <div class="col-md-5 form-group"><label>Reason</label><asp:TextBox ID="txtExcludeReason" runat="server" CssClass="form-control form-control-sm" MaxLength="200"></asp:TextBox></div>
                        </div>
                        <asp:Button ID="btnExclude" runat="server" Text="Exclude" CssClass="btn btn-warning btn-sm" OnClick="btnExclude_Click" />
                        <asp:GridView ID="gvExclude" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="No exclusions." OnRowCommand="gvExclude_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="WorkmanSL" HeaderText="Employee code" />
                                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                                <asp:BoundField DataField="CreatedOnText" HeaderText="Added" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnRemoveExclude" runat="server" CommandName="RemoveExclude" CommandArgument='<%# Eval("Id") %>' Text="Remove" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="x_panel modern-panel">
                    <div class="x_title modern-title"><h2>Enrolled employees</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <asp:GridView ID="gvEnrolled" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="Nobody is enrolled yet.">
                            <Columns>
                                <asp:BoundField DataField="WorkmanSL" HeaderText="Employee code" />
                                <asp:BoundField DataField="FullName" HeaderText="Name" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="AssignedOnText" HeaderText="Assigned" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>
    </div>
</asp:Content>
