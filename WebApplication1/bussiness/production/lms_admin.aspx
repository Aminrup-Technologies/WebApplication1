<%@ Page Title="e-LMS Courses" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="lms_admin.aspx.cs" Inherits="WebApplication1.bussiness.production.lms_admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css/lms.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="right_col lms-page" role="main">
        <div class="page-title modern-page-header">
            <div class="title_left"><h3><asp:Label ID="lblPage" runat="server" Text="Courses"></asp:Label></h3></div>
        </div>
        <div class="clearfix"></div>
        <p><asp:HyperLink ID="lnkBack" runat="server" Visible="false" NavigateUrl="lms_admin.aspx" Text="All courses" CssClass="btn btn-default"></asp:HyperLink></p>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-info"></asp:Label>
        <asp:Panel ID="pnlMain" runat="server">
            <asp:Panel ID="pnlCatalog" runat="server">
                <div class="x_panel modern-panel panel-course">
                    <div class="x_title modern-title"><h2>Course</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="row">
                            <div class="col-md-4 form-group">
                                <label>Name</label>
                                <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                            </div>
                            <div class="col-md-6 form-group">
                                <label>Description</label>
                                <asp:TextBox ID="txtCourseDescription" runat="server" CssClass="form-control" MaxLength="1000"></asp:TextBox>
                            </div>
                            <div class="col-md-2 form-group">
                                <label>Active</label><br />
                                <asp:CheckBox ID="chkCourseActive" runat="server" Checked="true" />
                            </div>
                        </div>
                        <div class="lms-actions">
                            <asp:Button ID="btnSaveCourse" runat="server" Text="Save course" CssClass="btn btn-success" OnClick="btnSaveCourse_Click" />
                            <a href="lms_admin.aspx" class="btn btn-default">New course</a>
                        </div>
                    </div>
                </div>
                <asp:Panel ID="pnlCourseList" runat="server">
                    <div class="x_panel modern-panel panel-course-list">
                        <div class="x_title modern-title"><h2>Courses</h2><div class="clearfix"></div></div>
                        <div class="x_content">
                            <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="false" CssClass="table table-striped" EmptyDataText="No courses yet." GridLines="None">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <a class="btn btn-default lms-grid-btn" href='<%# "lms_admin.aspx?course=" + Eval("Id") %>'>Open</a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CourseName" HeaderText="Course" />
                                    <asp:BoundField DataField="ActiveText" HeaderText="Active" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </asp:Panel>
            </asp:Panel>
            <asp:Panel ID="pnlTopicList" runat="server" Visible="false">
                <div class="x_panel modern-panel panel-topics">
                    <div class="x_title modern-title"><h2>Topics</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="lms-actions">
                            <asp:HyperLink ID="lnkNewTopic" runat="server" CssClass="btn btn-success" Text="New topic"></asp:HyperLink>
                        </div>
                        <asp:GridView ID="gvTopics" runat="server" AutoGenerateColumns="false" CssClass="table table-striped" EmptyDataText="No topics yet." GridLines="None">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <a class="btn btn-default lms-grid-btn" href='<%# "lms_admin.aspx?course=" + Request.QueryString["course"] + "&topic=" + Eval("Id") %>'>Open</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TopicName" HeaderText="Topic" />
                                <asp:BoundField DataField="ContentType" HeaderText="Type" />
                                <asp:BoundField DataField="ActiveText" HeaderText="Active" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlTopic" runat="server" Visible="false" DefaultButton="btnSaveTopic">
                <div class="x_panel modern-panel panel-topic">
                    <div class="x_title modern-title"><h2>Topic</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="form-group">
                            <label>Name</label>
                            <asp:TextBox ID="txtTopicName" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                        </div>
                        <div class="row">
                            <div class="col-md-3 form-group">
                                <label>Type</label>
                                <asp:DropDownList ID="ddlContentType" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="PDF" Value="PDF"></asp:ListItem>
                                    <asp:ListItem Text="Video" Value="Video"></asp:ListItem>
                                    <asp:ListItem Text="Image" Value="Image"></asp:ListItem>
                                    <asp:ListItem Text="Embed" Value="Embed"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-2 form-group">
                                <label>Pass %</label>
                                <asp:TextBox ID="txtPassPercent" runat="server" CssClass="form-control" Text="80"></asp:TextBox>
                            </div>
                            <div class="col-md-2 form-group">
                                <label>Watch %</label>
                                <asp:TextBox ID="txtMilestone" runat="server" CssClass="form-control" Text="90"></asp:TextBox>
                            </div>
                            <div class="col-md-2 form-group">
                                <label>Seconds</label>
                                <asp:TextBox ID="txtMinView" runat="server" CssClass="form-control" Text="30"></asp:TextBox>
                            </div>
                            <div class="col-md-1 form-group">
                                <label>Order</label>
                                <asp:TextBox ID="txtSortOrder" runat="server" CssClass="form-control" Text="1"></asp:TextBox>
                            </div>
                            <div class="col-md-2 form-group">
                                <label>Active</label><br />
                                <asp:CheckBox ID="chkTopicActive" runat="server" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label>Link</label>
                            <asp:TextBox ID="txtContentUrl" runat="server" CssClass="form-control" MaxLength="1000"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>File</label>
                            <asp:FileUpload ID="fuContent" runat="server" />
                            <small class="text-muted">PDF, video, or image. A file replaces the link.</small>
                        </div>
                        <div class="lms-actions">
                            <asp:Button ID="btnSaveTopic" runat="server" Text="Save topic" CssClass="btn btn-success" OnClick="btnSaveTopic_Click" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlQuestion" runat="server" Visible="false">
                <div class="x_panel modern-panel panel-question">
                    <div class="x_title modern-title"><h2>Question</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <div class="row">
                            <div class="col-md-4 form-group">
                                <label>Type</label>
                                <asp:DropDownList ID="ddlQuestionType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlQuestionType_SelectedIndexChanged">
                                    <asp:ListItem Text="Single choice" Value="Single"></asp:ListItem>
                                    <asp:ListItem Text="Multiple choice" Value="Multi"></asp:ListItem>
                                    <asp:ListItem Text="True or false" Value="TrueFalse"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-8 form-group">
                                <label>Question</label>
                                <asp:TextBox ID="txtQuestion" runat="server" CssClass="form-control" MaxLength="1000"></asp:TextBox>
                            </div>
                        </div>
                        <asp:Panel ID="pnlChoice" runat="server">
                            <div class="row">
                                <div class="col-md-10 form-group"><asp:TextBox ID="txtOpt1" runat="server" CssClass="form-control" MaxLength="500"></asp:TextBox></div>
                                <div class="col-md-2 form-group"><asp:CheckBox ID="chkCorrect1" runat="server" Text="Correct" /></div>
                                <div class="col-md-10 form-group"><asp:TextBox ID="txtOpt2" runat="server" CssClass="form-control" MaxLength="500"></asp:TextBox></div>
                                <div class="col-md-2 form-group"><asp:CheckBox ID="chkCorrect2" runat="server" Text="Correct" /></div>
                                <div class="col-md-10 form-group"><asp:TextBox ID="txtOpt3" runat="server" CssClass="form-control" MaxLength="500"></asp:TextBox></div>
                                <div class="col-md-2 form-group"><asp:CheckBox ID="chkCorrect3" runat="server" Text="Correct" /></div>
                                <div class="col-md-10 form-group"><asp:TextBox ID="txtOpt4" runat="server" CssClass="form-control" MaxLength="500"></asp:TextBox></div>
                                <div class="col-md-2 form-group"><asp:CheckBox ID="chkCorrect4" runat="server" Text="Correct" /></div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlTrueFalse" runat="server" Visible="false">
                            <asp:RadioButtonList ID="rblTrueFalse" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Text="True is correct" Value="True" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="False is correct" Value="False"></asp:ListItem>
                            </asp:RadioButtonList>
                        </asp:Panel>
                        <asp:HiddenField ID="hidQuestionId" runat="server" Value="0" />
                        <div class="lms-actions">
                            <asp:Button ID="btnSaveQuestion" runat="server" Text="Add question" CssClass="btn btn-success" OnClick="btnSaveQuestion_Click" />
                            <asp:LinkButton ID="lnkClearQuestion" runat="server" Visible="false" Text="Cancel" CssClass="btn btn-default" CausesValidation="false" OnClick="lnkClearQuestion_Click"></asp:LinkButton>
                        </div>
                    </div>
                </div>
                <div class="x_panel modern-panel panel-questions">
                    <div class="x_title modern-title"><h2>Questions</h2><div class="clearfix"></div></div>
                    <div class="x_content">
                        <asp:GridView ID="gvQuestions" runat="server" AutoGenerateColumns="false" CssClass="table table-striped" EmptyDataText="No questions yet." GridLines="None" OnRowCommand="gvQuestions_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="QuestionTypeText" HeaderText="Type" />
                                <asp:BoundField DataField="QuestionText" HeaderText="Question" />
                                <asp:BoundField DataField="AnswerText" HeaderText="Answers" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnOpenQuestion" runat="server" CommandName="OpenQuestion" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="btn btn-default lms-grid-btn" CausesValidation="false" />
                                        <asp:LinkButton ID="btnDeleteQuestion" runat="server" CommandName="DeleteQuestion" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="btn btn-default lms-grid-btn" CausesValidation="false" OnClientClick="return confirm('Delete this question?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>
    </div>
</asp:Content>
