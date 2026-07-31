<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddTask.aspx.cs" Inherits="sample.Pages.AddTask" Culture="ja-JP" UICulture="ja-JP" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>タスク追加</title>
    <link rel="stylesheet" type="text/css" href="~/Content/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-wrap">
            <div class="container">
                <h2 class="page-title">タスク追加</h2>
                <div class="muted">新しいタスクを登録します</div>

                <div class="form-row">
                    <label for="txtTitle">件名</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="aspNetTextBox" />
                </div>
                <div class="form-row">
                    <label for="txtDue">期限</label>
                    <asp:TextBox ID="txtDue" runat="server" CssClass="aspNetTextBox" placeholder="yyyy-MM-dd" />
                </div>
                <div class="form-row">
                    <label for="ddlPriority">優先度</label>
                    <asp:DropDownList ID="ddlPriority" runat="server">
                        <asp:ListItem Value="Low">低</asp:ListItem>
                        <asp:ListItem Value="Normal" Selected="True">中</asp:ListItem>
                        <asp:ListItem Value="High">高</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-row">
                    <asp:Button ID="btnAdd" runat="server" Text="追加" OnClick="btnAdd_Click" CssClass="btn" />
                    &nbsp;
                    <asp:Button ID="btnClear" runat="server" Text="クリア" OnClick="btnClear_Click" CssClass="btn secondary" />
                    &nbsp;
                    <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/Pages/Tasks.aspx">一覧へ戻る</asp:HyperLink>
                </div>

                <asp:Label ID="lblMessage" runat="server" CssClass="message" />
                <asp:Label ID="lblError" runat="server" CssClass="error" />
            </div>
        </div>
    </form>
</body>
</html>