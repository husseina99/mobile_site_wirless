using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using testing;

namespace YourNamespace
{
    public partial class Sidebar : System.Web.UI.UserControl
    {
        classFile validator = new classFile();
        private readonly string connStr = classFile.GetConnectionString();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsUserAuthenticated())
            {
                Response.Redirect("login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
                LoadUserPermissions();
            }
        }
        private bool IsUserAuthenticated()
        {
            if (Session["Username"] == null)
                return false;

            HttpCookie userCookie = Request.Cookies["UserLogin"];
            if (userCookie == null || string.IsNullOrEmpty(userCookie["Username"]))
                return false;

            string username = SafeDecrypt(userCookie["Username"]);
            return !string.IsNullOrEmpty(username);
        }
        private void LoadUserProfile()
        {
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie == null) return;

            string username = SafeDecrypt(loginCookie["Username"]);
            string role = SafeDecrypt(loginCookie["RoleName"]);
            string department = SafeDecrypt(loginCookie["DirectorateName"]);
            string governorate = SafeDecrypt(loginCookie["GovernorateName"]);
            string updateAt = SafeDecrypt(loginCookie["updateAx"]);

            userAvatar.InnerHtml = GetFirstLetter(username);
            userRole.InnerHtml = role ?? "";
            userName.InnerHtml = username ?? "";

            litAvatar.Text = GetFirstLetter(username);
            litUserName.Text = username ?? "";
            litRole.Text = role ?? "";
            litDepartment.Text = department ?? "";
            ltDirectory.Text = governorate ?? "";
            litJoinDate.Text = updateAt ?? "";
            litLastLogin.Text = SafeDecrypt(loginCookie["LastLogin"]) ?? DateTime.Now.ToString("M/d/yyyy h:mm:ss tt", new System.Globalization.CultureInfo("en-US"));
        }
        private string GetFirstLetter(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "م";
            return name.Substring(0, 1).ToUpper(new System.Globalization.CultureInfo("en-US"));
        }
        private string SafeDecrypt(string value)
        {
            if (string.IsNullOrEmpty(value)) return null;
            try
            {
                return validator.Decrypt(value);
            }
            catch
            {
                return null;
            }
        }
        private void LoadUserPermissions()
        {
            HttpCookie userCookie = Request.Cookies["UserLogin"];
            if (userCookie == null) return;

            string permString = SafeDecrypt(userCookie["LevelName"]);
            string role = SafeDecrypt(userCookie["RoleName"]); // الدور الفعلي

            // خريطة الصلاحيات: الاسم → الرقم
            var permissionMap = new Dictionary<string, int>
    {
        {"FullControl", 1},
        {"AccessReports", 2},
        {"ViewDashboard", 3},
        {"ManageDevicesGroup", 4},
        {"ManageDevicesSingle", 5},
        {"CreateUsers", 6},
        {"ManageUsers", 7},
        {"SystemActivities", 8}
    };

            // تحويل أسماء الصلاحيات إلى أرقام
            List<int> permissions = new List<int>();
            if (!string.IsNullOrEmpty(permString))
            {
                permissions = permString.Split(',')
                                        .Select(p => p.Trim())
                                        .Where(p => permissionMap.ContainsKey(p))
                                        .Select(p => permissionMap[p])
                                        .ToList();
            }

            // إخفاء جميع الروابط افتراضياً
            linkRDashbode.Visible = false;
            linkmultDevice.Visible = false;
            linksingelDevide.Visible = false;
            linkReports.Visible = false;
            linkcreateUsers.Visible = false;
            linkco_user_manager.Visible = false;
            linkactivitiessys.Visible = false;
            linksetting.Visible = false;
            linkdevisesmanag.Visible = false;

            // Full Admin يظهر كل شيء بما فيها النسخ الاحتياطي
            if (role == "Full Admin")
            {
                linkRDashbode.Visible = true;
                linkReports.Visible = true;
                linkmultDevice.Visible = true;
                linksingelDevide.Visible = true;
                linkcreateUsers.Visible = true;
                linkco_user_manager.Visible = true;
                linkactivitiessys.Visible = true;
                linksetting.Visible = true;
                linkdevisesmanag.Visible = true;
                return; // انتهى التحقق للفول أدمن
            }

            // FullControl يظهر كل شيء ما عدا النسخ الاحتياطي
            if (permissions.Contains(1))
            {
                linkRDashbode.Visible = true;
                linkReports.Visible = true;
                linkmultDevice.Visible = true;
                linksingelDevide.Visible = true;
                linkcreateUsers.Visible = true;
                linkco_user_manager.Visible = true;
                linkactivitiessys.Visible = true;
                linksetting.Visible = true;
                linkdevisesmanag.Visible = true;
                // openBackupBtn يبقى false
                return;
            }

            // الروابط الفردية حسب الصلاحيات
            linkReports.Visible = permissions.Contains(2);
            linkRDashbode.Visible = permissions.Contains(3);
            linkmultDevice.Visible = permissions.Contains(4);
            linksingelDevide.Visible = permissions.Contains(5);
            linkcreateUsers.Visible = permissions.Contains(6);
            linkco_user_manager.Visible = permissions.Contains(7);
            linkactivitiessys.Visible = permissions.Contains(8);

            // روابط الأقسام بناءً على الصلاحيات
            linksetting.Visible = permissions.Intersect(new int[] { 6, 7, 8 }).Any();
            linkdevisesmanag.Visible = permissions.Intersect(new int[] { 4, 5 }).Any();

            // openBackupBtn يبقى false لكل المستخدمين العاديين
        }

    }
}
