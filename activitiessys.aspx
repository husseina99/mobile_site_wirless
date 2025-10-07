<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="activitiessys.aspx.cs" Inherits="testing.activitiessys" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="ar" dir="rtl">
<head runat="server">
    <meta charset="UTF-8" />
    <title>سجل الأحداث</title>
    <link rel="stylesheet" href="cssFile/active-user.css" />
    <link rel="stylesheet" href="cssFile/style-system.css" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/all.min.css" />
   <script src="https://unpkg.com/html5-qrcode" type="text/javascript"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/all.min.css" />
    <link rel="stylesheet" href="cssFile/sidebar.css" />
</head>
<body>
    <div class="container">
        <uc:Sidebar ID="Sidebar1" runat="server" />
        <main class="main-content">
            <header>
                <h1><i class="fas fa-search"></i> سجل الأحداث </h1>
            </header>
            <form id="form1" runat="server">
                <div class="search-container">
                    <asp:DropDownList ID="tableSelect" runat="server" CssClass="table-select"
                        AutoPostBack="true" OnSelectedIndexChanged="tableSelect_SelectedIndexChanged">
                        <asp:ListItem Value="LoginEvents">أحداث تسجيل الدخول</asp:ListItem>
                        <asp:ListItem Value="LoginAudit">تدقيق تسجيل الدخول</asp:ListItem>
                        <asp:ListItem Value="InvalidLoginAttempts">محاولات تسجيل دخول غير صالحة</asp:ListItem>
                        <asp:ListItem Value="BlockedUsers">المستخدمون المحظورون</asp:ListItem>
                        <asp:ListItem Value="ActiveUsers">المستخدمون النشطون</asp:ListItem>
                        <asp:ListItem Value="DeviceTransfers">سجل التحويلات</asp:ListItem>
                        <asp:ListItem Value="SystemEvents">سجل النظام</asp:ListItem>


                    </asp:DropDownList>

                    <asp:DropDownList ID="filterSelect" runat="server" CssClass="filter-select"
                        AutoPostBack="true" OnSelectedIndexChanged="filterSelect_SelectedIndexChanged">
                        <asp:ListItem Value="">الكل</asp:ListItem>
                        <asp:ListItem Value="success">ناجحة فقط</asp:ListItem>
                        <asp:ListItem Value="fail">فاشلة فقط</asp:ListItem>
                        <asp:ListItem Value="login">فقط تسجيل دخول</asp:ListItem>
                    </asp:DropDownList>
                     <asp:Button ID="refreshButton" runat="server" Text="تحديث" CssClass="refresh-button" OnClick="refreshButton_Click" />

                    <asp:TextBox ID="searchInput" runat="server" CssClass="search-input" placeholder="ابحث..." />

                    <asp:Button ID="searchButton" runat="server" Text="بحث" CssClass="search-button" OnClick="searchButton_Click" />

                </div>

                <asp:GridView ID="gridResults" runat="server" CssClass="grid" AutoGenerateColumns="False"
                    GridLines="Both" CellPadding="5" HeaderStyle-BackColor="#007bff" HeaderStyle-ForeColor="White"
                    RowStyle-BackColor="#f9f9f9" AlternatingRowStyle-BackColor="#e9ecef">
                </asp:GridView>
            </form>
        </main>
    </div>

    <script src="jsFile/sidebar.js"></script>
    <script src="jsFile/actvie-user.js"></script>
</body>
</html>
