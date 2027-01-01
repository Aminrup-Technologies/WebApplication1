<%@ Page Title="Edit announcement" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_edit.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_edit" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        #announceEditor { min-height: 180px; border: 1px solid #dce1e5; padding: 10px; background: #fff; }
        .announce-toolbar .btn { margin-right: 4px; margin-bottom: 6px; }
    </style>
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
    <div class="right_col" role="main">
        <div class="page-title">
            <div class="title_left"><h3>Compose campaign</h3></div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink runat="server" NavigateUrl="announce_admin.aspx" CssClass="btn btn-default">Back</asp:HyperLink>
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger"></asp:Label>
        <asp:HiddenField ID="hidId" runat="server" />
        <asp:HiddenField ID="hidBody" runat="server" />

        <div class="x_panel">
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
                <div class="row">
                    <div class="col-md-4 form-group">
                        <label>Required user response</label>
                        <asp:DropDownList ID="ddlMode" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Acknowledge only" Value="AcknowledgeOnly"></asp:ListItem>
                            <asp:ListItem Text="On duty, then acknowledge" Value="OnDutyThenAck"></asp:ListItem>
                            <asp:ListItem Text="Survey submit" Value="SurveySubmit"></asp:ListItem>
                            <asp:ListItem Text="Read only" Value="ReadOnly"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 form-group">
                        <label>Allow remind later</label>
                        <asp:CheckBox ID="chkRemind" runat="server" Checked="true" />
                    </div>
                    <div class="col-md-2 form-group">
                        <label>Blocking modal</label>
                        <asp:CheckBox ID="chkBlock" runat="server" />
                    </div>
                    <div class="col-md-2 form-group">
                        <label>Start on</label>
                        <asp:TextBox ID="txtStart" runat="server" CssClass="form-control" placeholder="yyyy-MM-dd HH:mm"></asp:TextBox>
                    </div>
                    <div class="col-md-2 form-group">
                        <label>Close on</label>
                        <asp:TextBox ID="txtClose" runat="server" CssClass="form-control" placeholder="yyyy-MM-dd HH:mm"></asp:TextBox>
                    </div>
                </div>

                <label>Message</label>
                <div class="announce-toolbar">
                    <button type="button" class="btn btn-default btn-xs" onclick="announceCmd('bold')">Bold</button>
                    <button type="button" class="btn btn-default btn-xs" onclick="announceCmd('italic')">Italic</button>
                    <button type="button" class="btn btn-default btn-xs" onclick="announceCmd('insertUnorderedList')">List</button>
                </div>
                <div id="announceEditor" contenteditable="true"></div>
                <div class="form-group" style="margin-top:8px;">
                    <label>Insert image</label>
                    <asp:FileUpload ID="fuImage" runat="server" />
                    <asp:Button ID="btnUpload" runat="server" Text="Upload image" CssClass="btn btn-default" OnClick="btnUpload_Click" OnClientClick="announceSync();" />
                </div>

                <h4>Audience rule</h4>
                <div class="row">
                    <div class="col-md-2"><asp:CheckBox ID="chkActive" runat="server" Checked="true" Text=" Active only" /></div>
                    <div class="col-md-2"><asp:CheckBox ID="chkOnline" runat="server" Text=" Online now" /></div>
                    <div class="col-md-2"><asp:DropDownList ID="ddlState" runat="server" CssClass="form-control"></asp:DropDownList></div>
                    <div class="col-md-2"><asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control"></asp:DropDownList></div>
                    <div class="col-md-2"><asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-control"></asp:DropDownList></div>
                    <div class="col-md-2"><asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control"></asp:DropDownList></div>
                </div>
                <div class="row" style="margin-top:8px;">
                    <div class="col-md-3"><asp:DropDownList ID="ddlSkill" runat="server" CssClass="form-control"></asp:DropDownList></div>
                    <div class="col-md-3"><asp:DropDownList ID="ddlDesg" runat="server" CssClass="form-control"></asp:DropDownList></div>
                    <div class="col-md-3"><asp:TextBox ID="txtInclude" runat="server" CssClass="form-control" placeholder="Include WorkmanSL CSV"></asp:TextBox></div>
                    <div class="col-md-3"><asp:TextBox ID="txtExclude" runat="server" CssClass="form-control" placeholder="Exclude WorkmanSL CSV"></asp:TextBox></div>
                </div>

                <h4>Survey questions</h4>
                <p class="text-muted">One question per line: Type|Question|option1;option2. Type is Single, Multi, Text, or YesNo.</p>
                <asp:TextBox ID="txtQuestions" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>

                <p style="margin-top:12px;">
                    <asp:Button ID="btnPreview" runat="server" Text="Preview audience" CssClass="btn btn-default" OnClick="btnPreview_Click" OnClientClick="announceSync();" />
                    <asp:Button ID="btnDraft" runat="server" Text="Save draft" CssClass="btn btn-default" OnClick="btnDraft_Click" OnClientClick="announceSync();" />
                    <asp:Button ID="btnSchedule" runat="server" Text="Schedule" CssClass="btn btn-primary" OnClick="btnSchedule_Click" OnClientClick="announceSync();" />
                    <asp:Button ID="btnLive" runat="server" Text="Start now" CssClass="btn btn-success" OnClick="btnLive_Click" OnClientClick="announceSync();" />
                </p>
                <asp:Label ID="lblPreview" runat="server"></asp:Label>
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
