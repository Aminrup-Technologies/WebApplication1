<%@ Page Title="Edit announcement" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="announce_edit.aspx.cs" Inherits="WebApplication1.bussiness.production.announce_edit" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../vendors/bootstrap-datetimepicker/build/css/bootstrap-datetimepicker.min.css" rel="stylesheet" />
    <script src="js/announce-compose.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col announce-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left">
                <h3>Compose campaign</h3>
                <p class="announce-lead">Write the message, choose who should see it, then save, schedule, or start.</p>
            </div>
            <div class="title_right" style="text-align:right;">
                <asp:HyperLink runat="server" NavigateUrl="announce_admin.aspx" CssClass="btn announce-btn announce-btn-muted"><i class="fa fa-arrow-left"></i> Back to campaigns</asp:HyperLink>
            </div>
        </div>
        <div class="clearfix"></div>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger announce-msg"></asp:Label>
        <asp:HiddenField ID="hidId" runat="server" />
        <asp:HiddenField ID="hidBody" runat="server" />
        <asp:HiddenField ID="hidQuestions" runat="server" />
        <asp:HiddenField ID="hidImageSrc" runat="server" />
        <asp:HiddenField ID="hidImageAction" runat="server" />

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
                    <button type="button" class="btn announce-btn announce-btn-muted btn-xs" onclick="announceCmd('bold')"><i class="fa fa-bold"></i> Bold</button>
                    <button type="button" class="btn announce-btn announce-btn-muted btn-xs" onclick="announceCmd('italic')"><i class="fa fa-italic"></i> Italic</button>
                    <button type="button" class="btn announce-btn announce-btn-muted btn-xs" onclick="announceCmd('insertUnorderedList')"><i class="fa fa-list"></i> List</button>
                    <label class="announce-font-label" for="announceFontSizeSelect">Font size</label>
                    <select id="announceFontSizeSelect" class="form-control announce-font-select" onmousedown="announceSaveRange();" onchange="if (this.value) { announceFontSize(this.value); this.selectedIndex = 0; }">
                        <option value="">Size</option>
                        <option value="12px">Small</option>
                        <option value="14px">Normal</option>
                        <option value="18px">Large</option>
                        <option value="22px">Larger</option>
                        <option value="28px">Heading</option>
                    </select>
                </div>
                <div id="announceEditor" contenteditable="true"></div>
                <div class="announce-image-tools">
                    <label>Images in this message</label>
                    <p class="announce-help">Click an image to select it, then delete or replace it.</p>
                    <div id="announceImageList" class="announce-image-list"></div>
                    <div class="announce-image-actions">
                        <asp:FileUpload ID="fuImage" runat="server" />
                        <asp:Button ID="btnUpload" runat="server" Text="Upload image" CssClass="btn announce-btn announce-btn-primary" OnClick="btnUpload_Click" OnClientClick="return announcePrepareUpload();" />
                        <asp:Button ID="btnReplaceImage" runat="server" Text="Replace selected" CssClass="btn announce-btn announce-btn-warning" OnClick="btnReplaceImage_Click" OnClientClick="return announcePrepareReplace();" />
                        <button type="button" class="btn announce-btn announce-btn-danger" onclick="return announceDeleteImage();"><i class="fa fa-trash"></i> Delete selected</button>
                    </div>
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
                                <div class="announce-when-wrap">
                                    <asp:TextBox ID="txtStart" runat="server" CssClass="form-control announce-when" placeholder="yyyy-MM-dd HH:mm" autocomplete="off"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6 form-group">
                                <label>Close on</label>
                                <div class="announce-when-wrap">
                                    <asp:TextBox ID="txtClose" runat="server" CssClass="form-control announce-when" placeholder="yyyy-MM-dd HH:mm" autocomplete="off"></asp:TextBox>
                                </div>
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

        <div class="x_panel modern-panel panel-survey" id="announceSurveyPanel">
            <div class="x_title modern-title"><h2>Survey questions <small>add a type, then the prompt</small></h2><div class="clearfix"></div></div>
            <div class="x_content">
                <p class="announce-help">Choose Text, Multiline, MCQ, Multi choice, or Yes / No. MCQ and Multi choice need one option per line.</p>
                <div id="announceSurveyList"></div>
                <button type="button" class="btn announce-btn announce-btn-add" onclick="return announceSurveyAdd();"><i class="fa fa-plus"></i> Add question</button>
            </div>
        </div>

        <div class="x_panel modern-panel panel-actions">
            <div class="x_title modern-title"><h2>Publish</h2><div class="clearfix"></div></div>
            <div class="x_content announce-actions">
                <asp:Button ID="btnPreview" runat="server" Text="Preview" CssClass="btn announce-btn announce-btn-muted" OnClick="btnPreview_Click" OnClientClick="announceSync();" />
                <asp:Button ID="btnDraft" runat="server" Text="Save draft" CssClass="btn announce-btn announce-btn-muted" OnClick="btnDraft_Click" OnClientClick="announceSync();" />
                <asp:Button ID="btnSchedule" runat="server" Text="Schedule" CssClass="btn announce-btn announce-btn-primary" OnClick="btnSchedule_Click" OnClientClick="announceSync();" />
                <asp:Button ID="btnLive" runat="server" Text="Start now" CssClass="btn announce-btn announce-btn-success" OnClick="btnLive_Click" OnClientClick="announceSync();" />
                <div style="margin-top:8px;"><asp:Label ID="lblPreview" runat="server"></asp:Label></div>
            </div>
        </div>

        <asp:Panel ID="pnlPreview" runat="server" Visible="false">
            <div class="x_panel modern-panel panel-preview-message">
                <div class="x_title modern-title"><h2>Recipient preview <small>how the announcement or survey will appear</small></h2><div class="clearfix"></div></div>
                <div class="x_content">
                    <div class="announce-modal-card announce-preview-card">
                        <div class="announce-modal-head">
                            <h3><asp:Label ID="lblPreviewTitle" runat="server"></asp:Label></h3>
                            <p class="announce-modal-meta"><asp:Label ID="lblPreviewMeta" runat="server"></asp:Label></p>
                        </div>
                        <div class="announce-modal-body">
                            <asp:Literal ID="litPreviewBody" runat="server"></asp:Literal>
                            <asp:PlaceHolder ID="phPreviewSurvey" runat="server"></asp:PlaceHolder>
                        </div>
                        <div class="announce-modal-foot">
                            <asp:Label ID="lblPreviewActions" runat="server"></asp:Label>
                        </div>
                    </div>
                    <p class="announce-help">Preview only. Recipients are not marked seen from this screen.</p>
                </div>
            </div>
            <div class="x_panel modern-panel panel-preview-audience">
                <div class="x_title modern-title"><h2>Audience preview <small>employees who match the current filters</small></h2><div class="clearfix"></div></div>
                <div class="x_content table-responsive">
                    <asp:Label ID="lblAudienceSummary" runat="server" CssClass="announce-help"></asp:Label>
                    <asp:GridView ID="gvAudience" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No matching employees.">
                        <Columns>
                            <asp:BoundField DataField="WorkmanSL" HeaderText="WorkmanSL" />
                            <asp:BoundField DataField="FullName" HeaderText="Name" />
                            <asp:BoundField DataField="WorkStatus" HeaderText="Status" />
                            <asp:BoundField DataField="User_RoleType" HeaderText="Role" />
                            <asp:BoundField DataField="WorkRegion" HeaderText="Region" />
                            <asp:BoundField DataField="WorkCompany" HeaderText="Company" />
                            <asp:BoundField DataField="OnlineNow" HeaderText="Online" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>
    <script type="text/javascript">
        window.announceComposeIds = {
            body: '<%= hidBody.ClientID %>',
            questions: '<%= hidQuestions.ClientID %>',
            imageSrc: '<%= hidImageSrc.ClientID %>',
            imageAction: '<%= hidImageAction.ClientID %>',
            type: '<%= ddlType.ClientID %>',
            start: '<%= txtStart.ClientID %>',
            close: '<%= txtClose.ClientID %>'
        };
        announceComposeInit();
    </script>
</asp:Content>
