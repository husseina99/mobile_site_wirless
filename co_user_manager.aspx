<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="co_user_manager.aspx.cs" Inherits="testing.co_user_manager" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="ar" dir="rtl">
<head runat="server">
    <meta charset="UTF-8" />
    <title>سجل التحكم</title>
    <link href="cssFile/active-user.css" rel="stylesheet" />
    <link href="cssFile/style-system.css" rel="stylesheet" />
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
                    <h1><i class="fas fa-user-cog"></i> ادارة المستخدمين</h1>
            </header>
            <form id="form1" runat="server">
                <div class="search-container">
                    <asp:TextBox ID="searchInput" runat="server" CssClass="search-input" placeholder="ابحث..." />

                    <asp:Button ID="searchButton" runat="server" Text="بحث" CssClass="search-button" OnClick="searchButton_Click" />

                </div>

               <asp:GridView ID="gridResults" runat="server" CssClass="grid" AutoGenerateColumns="False"
                    GridLines="Both" CellPadding="5" HeaderStyle-BackColor="#007bff" HeaderStyle-ForeColor="White"
                    RowStyle-BackColor="#f9f9f9" AlternatingRowStyle-BackColor="#e9ecef" OnRowCommand="gridResults_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Username" HeaderText="اسم المستخدم" />
                        <asp:BoundField DataField="RoleName" HeaderText="الدور" />
                        <asp:BoundField DataField="StatusText" HeaderText="الحالة" />
                        <asp:BoundField DataField="GovernorateName" HeaderText="المحافظة" />
                        <asp:BoundField DataField="DirectorateName" HeaderText="المديرية" />
                        <asp:TemplateField HeaderText="الخيارات">
            <ItemTemplate>
                <asp:Button ID="btnEdit" runat="server" Text="تعديل ✏️"
                    CommandName="EditUser" CommandArgument='<%# Eval("RandomID") %>' CssClass="search-button" />
                <asp:Button ID="btnDelete" runat="server" Text="حذف 🗑️"
                    CommandName="DeleteUser" CommandArgument='<%# Eval("ID") %>'
                    CssClass="search-button" OnClientClick="return confirm('هل أنت متأكد من الحذف؟');" />
                <asp:Button ID="btnToggleStatus" runat="server"
                    Text='<%# (Eval("Status").ToString() == "1") ? "تعطيل 🚫" : "تفعيل ✅" %>'
                    CommandName="ToggleStatus" CommandArgument='<%# Eval("ID") %>' CssClass="search-button" OnClick="btnToggleStatus_Click" />
            </ItemTemplate>
        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </form>
        </main>
    </div>
    <script src="jsFile/sidebar.js"></script>
    <script src="jsFile/actvie-user.js"></script>
</body>
</html>