<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Top.aspx.cs" Inherits="sample.Pages.Top" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>シンプル業務アプリ - タスク管理</title>
    <link rel="stylesheet" type="text/css" href="~/Content/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-wrap">
            <div class="container">
                <h2 class="page-title">タスク管理（サンプル業務アプリ）</h2>
                <div class="muted">操作を選択してください</div>

                <div style="margin-top:18px;">
                    <asp:HyperLink ID="lnkAdd" runat="server" NavigateUrl="~/Pages/AddTask.aspx" CssClass="btn">タスク追加</asp:HyperLink>
                    &nbsp;
                    <asp:HyperLink ID="lnkList" runat="server" NavigateUrl="~/Pages/Tasks.aspx" CssClass="btn secondary">タスク一覧</asp:HyperLink>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
