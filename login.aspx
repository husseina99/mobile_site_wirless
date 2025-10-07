<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="testing.login" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="ar" dir="rtl">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>تسجيل الدخول</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" />
    <link href="https://fonts.googleapis.com/css2?family=Tajawal:wght@400;500;700&display=swap" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="cssFile/StyleSheetLogin.css" />
</head>
<body>
        <div class="login-container">
        <div class="login-header">
            <img src="Images/imageIntelgent-modified.png" alt="شعار التطبيق" class="logo">
            <h1>تسجيل الدخول</h1>
        </div>
           <form id="form1" runat="server" class="login-form">
                <div class="input-group">
                    <label for="username">اسم المستخدم </label>
                    <asp:TextBox ID="txtusername" runat="server" placeholder="أدخل اسم المستخدم" required ></asp:TextBox>
                    <asp:Label ID="labelUsername" runat="server" for="username" CssClass="worng" ></asp:Label>
                </div>
            
                <div class="input-group">
                    <label for="password">كلمة المرور</label>
                    <asp:TextBox ID="txtpassword" TextMode="Password" runat="server" placeholder="أدخل كلمة المرور" required></asp:TextBox>
                    <asp:Label ID="labelbassword" runat="server" for="password" CssClass="worng" ></asp:Label>
                </div>
                <asp:Button ID="btnLogin" runat="server" Text="تسجيل الدخول" CssClass="login-button" OnClick="btnLogin_Click" />
                    <asp:Label ID="labellogin" runat="server" for="username" CssClass="worng" ></asp:Label>
                           <asp:HiddenField ID="hiddenToken" runat="server" />


           </form>

    </div>
<footer style=" color: white; text-align: center; padding: 7px; position: fixed; bottom: 0; width: 100%;">

 <label>All rights reserved ©&nbsp;2025&nbsp;. Communications Department, Developers Division </label>

    <script type="text/javascript">
        const loginButtonId = '<%= btnLogin.ClientID %>';
        const labelId = '<%= labellogin.ClientID %>';
    </script>
    <script src="jsFile/user.js"></script>
</footer>
</body>
</html>
