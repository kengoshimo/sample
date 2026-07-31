<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tasks.aspx.cs" Inherits="sample.Pages.Tasks" Culture="ja-JP" UICulture="ja-JP" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>タスク一覧</title>
    <link rel="stylesheet" type="text/css" href="~/Content/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-wrap">
            <div class="container">
                <h2 class="page-title">タスク一覧</h2>
                <div class="muted">データベースに保存されたタスクの一覧です</div>

                <div class="filter-panel">
                    <label>優先度</label>
                    <asp:DropDownList ID="ddlFilterPriority" runat="server">
                        <asp:ListItem Value="All">すべて</asp:ListItem>
                        <asp:ListItem Value="Low">低</asp:ListItem>
                        <asp:ListItem Value="Normal">中</asp:ListItem>
                        <asp:ListItem Value="High">高</asp:ListItem>
                    </asp:DropDownList>
                    <label>期限 From</label>
                    <asp:TextBox ID="txtFilterFrom" runat="server" CssClass="aspNetTextBox" placeholder="yyyy-MM-dd" />
                    <label>To</label>
                    <asp:TextBox ID="txtFilterTo" runat="server" CssClass="aspNetTextBox" placeholder="yyyy-MM-dd" />
                    <asp:Button ID="btnSearch" runat="server" Text="検索" OnClick="btnSearch_Click" CssClass="btn" />
                    <asp:Button ID="btnReset" runat="server" Text="リセット" OnClick="btnReset_Click" CssClass="btn secondary" />
                    <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/Pages/AddTask.aspx" CssClass="btn secondary">追加へ</asp:HyperLink>
                </div>

                <asp:Label ID="lblMessage" runat="server" CssClass="message" />
                <asp:Label ID="lblError" runat="server" CssClass="error" />

                <asp:GridView ID="gvAllTasks" runat="server" AutoGenerateColumns="false" OnRowCommand="gvAllTasks_RowCommand" DataKeyNames="Id" CssClass="task-table">
                    <Columns>
                        <asp:BoundField DataField="Title" HeaderText="件名" ItemStyle-CssClass="col-title" />
                        <asp:BoundField DataField="DueDate" HeaderText="期限" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-CssClass="col-due" HeaderStyle-CssClass="col-due" />
                        <asp:BoundField DataField="Priority" HeaderText="優先度" />
                        <asp:TemplateField HeaderText="操作">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteTask" CommandArgument='<%# Eval("Id") %>' Text="削除" OnClientClick="return confirm('このタスクを削除しますか？');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>