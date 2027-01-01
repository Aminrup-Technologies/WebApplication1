<%@ Page Title="Edit announcement" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_edit.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_edit" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function announceCmd(cmd) { document.execCommand(cmd, false, null); announceSync(); }
        function announceSync() {
            var ed = document.getElementById('announceEditor');
            var hid = document.getElementById('<%= hidBody.ClientID %>');
            if (ed && hid) hid.value = ed.innerHTML;
        }
        function announceInsertImage(url) {
            document.execCommand('insertImage', false, url);
            announceSync();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col announce-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left">
                <h3>Compose campaign</h3>
                <p class="announce-lead">Write the message, choose who should see it, then save, schedule, or start.</p>
            </div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink runat="server" NavigateUrl="announce_admin.aspx" CssClass="btn btn-default">Back to campaigns</asp:HyperLink>
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger announce-msg"></asp:Label>
        <asp:HiddenField ID="hidId" runat="server" />
        <asp:HiddenField ID="hidBody" runat="server" />

        <div class="x_panel modern-panel panel-campaign">
            <div class="x_title modern-title"><h2>Campaign <small>type, title, and priority</small></h2><div class="clearfix"></div></div>
            <div class="x_content">
                <div class="row">
                    <div class="col-md-3 form-group">
                        <label>Type</label>
                        <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Announcement" Value="Announcement"></asp:ListItem>
                            <asp:ListItem Text="Survey" Value="Survey"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6 form-group">
                        <label>Title</label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                    </div>
                    <div class="col-md-3 form-group">
                        <label>Priority</label>
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Immediate downtime" Value="ImmediateDowntime"></asp:ListItem>
                            <asp:ListItem Text="Planned downtime" Value="PlannedDowntime"></asp:ListItem>
                            <asp:ListItem Text="Survey" Value="Survey"></asp:ListItem>
                            <asp:ListItem Text="General" Value="General" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
        </div>

        <div class="x_panel modern-panel panel-message">
            <div class="x_title modern-title"><h2>Message <small>rich text and images</small></h2><div class="clearfix"></div></div>
            <div class="x_content">
                <div class="announce-toolbar">
                    <button type="button" class="btn btn-default btn-xs" onclick="announceCmd('bold')"><i class="fa fa-bold"></i> Bold</button>
                    <button type="button" class="btn btn-default btn-xs" onclick="announceCmd('italic')"><i class="fa fa-italic"></i> Italic</button>
                    <button type="button" class="btn btn-default btn-xs" onclick="announceCmd('insertUnorderedList')"><i class="fa fa-list"></i> List</button>
                </div>
                <div id="announceEditor" contenteditable="true"></div>
                <div class="form-group" style="margin-top:12px;">
                    <label>Insert image</label>
                    <asp:FileUpload ID="fuImage" runat="server" />
                    <asp:Button ID="btnUpload" runat="server" Text="Upload image" CssClass="btn btn-default" OnClick="btnUpload_Click" OnClientClick="announceSync();" />
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-6">
                <div class="x_panel modern-panel panel-response">
                    <div class="x_title modern-title"><h2>Response and schedule</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="form-group">
                            <label>Required user response</label>
                            <asp:DropDownList ID="ddlMode" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Acknowledge only" Value="AcknowledgeOnly"></asp:ListItem>
                                <asp:ListItem Text="On duty, then acknowledge" Value="OnDutyThenAck"></asp:ListItem>
                                <asp:ListItem Text="Survey submit" Value="SurveySubmit"></asp:ListItem>
                                <asp:ListItem Text="Read only" Value="ReadOnly"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="announce-check"><asp:CheckBox ID="chkRemind" runat="server" Checked="true" Text=" Allow remind later" /></div>
                        <div class="announce-check"><asp:CheckBox ID="chkBlock" runat="server" Text=" Blocking modal" /></div>
                        <div class="row">
                            <div class="col-md-6 form-group">
                                <label>Start on</label>
                                <asp:TextBox ID="txtStart" runat="server" CssClass="form-control" placeholder="yyyy-MM-dd HH:mm"></asp:TextBox>
                            </div>
                            <div class="col-md-6 form-group">
                                <label>Close on</label>
                                <asp:TextBox ID="txtClose" runat="server" CssClass="form-control" placeholder="yyyy-MM-dd HH:mm"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="x_panel modern-panel panel-audience">
                    <div class="x_title modern-title"><h2>Audience <small>filters combine</small></h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="announce-check"><asp:CheckBox ID="chkActive" runat="server" Checked="true" Text=" Active only" /></div>
                        <div class="announce-check"><asp:CheckBox ID="chkOnline" runat="server" Text=" Online now" /></div>
                        <div class="row">
                            <div class="col-md-6 form-group"><asp:DropDownList ID="ddlState" runat="server" CssClass="form-control"></asp:DropDownList></div>
                            <div class="col-md-6 form-group"><asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control"></asp:DropDownList></div>
                            <div class="col-md-6 form-group"><asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-control"></asp:DropDownList></div>
                            <div class="col-md-6 form-group"><asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control"></asp:DropDownList></div>
                            <div class="col-md-6 form-group"><asp:DropDownList ID="ddlSkill" runat="server" CssClass="form-control"></asp:DropDownList></div>
                            <div class="col-md-6 form-group"><asp:DropDownList ID="ddlDesg" runat="server" CssClass="form-control"></asp:DropDownList></div>
                            <div class="col-md-6 form-group">
                                <label class="emp-picker-label">Include employees</label>
                                <div class="emp-picker" data-employee-picker="multi" data-target="<%= txtInclude.ClientID %>" data-placeholder="Include by name or WorkmanSL"></div>
                                <asp:TextBox ID="txtInclude" runat="server" CssClass="form-control emp-picker-value" style="display:none;"></asp:TextBox>
                            </div>
                            <div class="col-md-6 form-group">
                                <label class="emp-picker-label">Exclude employees</label>
                                <div class="emp-picker" data-employee-picker="multi" data-target="<%= txtExclude.ClientID %>" data-placeholder="Exclude by name or WorkmanSL"></div>
                                <asp:TextBox ID="txtExclude" runat="server" CssClass="form-control emp-picker-value" style="display:none;"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="x_panel modern-panel panel-survey">
            <div class="x_title modern-title"><h2>Survey questions <small>used when type is Survey</small></h2><div class="clearfix"></div></div>
            <div class="x_content">
                <p class="announce-help">One question per line: Type|Question|option1;option2. Type is Single, Multi, Text, or YesNo.</p>
                <asp:TextBox ID="txtQuestions" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6"></asp:TextBox>
            </div>
        </div>

        <div class="x_panel modern-panel panel-actions">
            <div class="x_title modern-title"><h2>Publish</h2><div class="clearfix"></div></div>
            <div class="x_content announce-actions">
                <asp:Button ID="btnPreview" runat="server" Text="Preview audience" CssClass="btn btn-default" OnClick="btnPreview_Click" OnClientClick="announceSync();" />
                <asp:Button ID="btnDraft" runat="server" Text="Save draft" CssClass="btn btn-default" OnClick="btnDraft_Click" OnClientClick="announceSync();" />
                <asp:Button ID="btnSchedule" runat="server" Text="Schedule" CssClass="btn btn-primary" OnClick="btnSchedule_Click" OnClientClick="announceSync();" />
                <asp:Button ID="btnLive" runat="server" Text="Start now" CssClass="btn btn-success" OnClick="btnLive_Click" OnClientClick="announceSync();" />
                <div style="margin-top:8px;"><asp:Label ID="lblPreview" runat="server"></asp:Label></div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        (function () {
            var hid = document.getElementById('<%= hidBody.ClientID %>');
            var ed = document.getElementById('announceEditor');
            if (hid && ed) ed.innerHTML = hid.value || '';
        })();
    </script>
</asp:Content>
