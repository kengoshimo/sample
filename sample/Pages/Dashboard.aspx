<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="sample.Pages.Dashboard" Culture="ja-JP" UICulture="ja-JP" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Dashboard</title>
    <link rel="stylesheet" type="text/css" href="~/Content/site.css" />
    <link rel="stylesheet" type="text/css" href="~/Content/dashboard.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-wrap">
            <div class="sidebar">
                <h3>DASHBOARD</h3>
                <ul>
                    <li class="active">APPOINTMENTS</li>
                    <li>WEBSITE MGT</li>
                    <li>ANALYTICS</li>
                    <li>EMAIL</li>
                </ul>
            </div>
            <div class="main">
                <div class="topbar">
                    <div class="breadcrumb">Home / Appointment Reminders</div>
                    <div class="actions"> <span>ユーザー</span> </div>
                </div>

                <div class="header">
                    <h1>Appointment Reminders</h1>
                    <div class="cards">
                        <div class="card">
                            <div>
                                <div class="num">325</div>
                                <div class="label">Total Reminders</div>
                            </div>
                            <div>📅</div>
                        </div>
                        <div class="card">
                            <div>
                                <div class="num">225</div>
                                <div class="label">Email Reminders</div>
                            </div>
                            <div>✉️</div>
                        </div>
                        <div class="card">
                            <div>
                                <div class="num">100</div>
                                <div class="label">SMS Reminders</div>
                            </div>
                            <div>📲</div>
                        </div>
                        <div class="card">
                            <div>
                                <div class="num">140</div>
                                <div class="label">Total Confirmed</div>
                            </div>
                            <div>✔️</div>
                        </div>
                    </div>
                </div>

                <div class="panel">
                    <div class="panel-header">
                        <div style="font-weight:700">UNCONFIRMED APPOINTMENTS</div>
                        <div class="search-box">
                            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search"></asp:TextBox>
                            <asp:Button ID="btnSearch" runat="server" Text="検索" OnClick="btnSearch_Click" CssClass="btn" />
                        </div>
                    </div>
                    <div class="panel-body">
                        <div class="table-wrap">
                            <asp:GridView ID="gvAppointments" runat="server" AutoGenerateColumns="false" CssClass="task-table" OnPageIndexChanging="gvAppointments_PageIndexChanging" AllowPaging="true" PageSize="10">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ApptDate" HeaderText="APPT. DATE" />
                                    <asp:BoundField DataField="ApptTime" HeaderText="APPT. TIME" />
                                    <asp:BoundField DataField="Name" HeaderText="NAME" />
                                    <asp:BoundField DataField="Email" HeaderText="EMAIL" />
                                    <asp:BoundField DataField="Phone" HeaderText="PHONE" />
                                    <asp:TemplateField HeaderText="CONFIRM">
                                        <ItemTemplate>
                                            <%-- show check for confirmed --%>
                                            <asp:Label runat="server" Text='<%# (bool)Eval("Confirmed") ? "✔" : "" %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="pagination">
                            <div>Page controls here</div>
                            <div>Items per page: <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged"><asp:ListItem>10</asp:ListItem><asp:ListItem>20</asp:ListItem><asp:ListItem>50</asp:ListItem></asp:DropDownList></div>
                        </div>
                    </div>
                </div>

n            </div>
        </div>
    </form>
</body>
</html>