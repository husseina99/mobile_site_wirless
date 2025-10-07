using System;
using System.Web;

namespace YourNamespace
{
    public partial class logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🧹 تنظيف الجلسة
            Session.Clear();
            Session.Abandon();

            // 🧹 تسجيل خروج من FormsAuthentication
            System.Web.Security.FormsAuthentication.SignOut();

            // 🧹 حذف جميع الكوكيز
            foreach (string cookieKey in Request.Cookies.AllKeys)
            {
                HttpCookie cookie = new HttpCookie(cookieKey)
                {
                    Expires = DateTime.Now.AddDays(-1),
                    Value = string.Empty
                };
                Response.Cookies.Add(cookie);
            }

            // 🧹 منع إعادة استخدام الجلسة القديمة
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "")
            {
                Expires = DateTime.Now.AddDays(-1)
            });

            // تحويل للصفحة login
            Response.Redirect("login.aspx", true);
        }
    }
}
