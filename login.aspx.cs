using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class login : Page
    {
        private readonly string connStr = classFile.GetConnectionString();
        private const int MaxAttempts = 5;
        private readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);
        classFile validator = new classFile();

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                // إذا المستخدم مسجل دخول، وجهه للداشبورد
                if (Session["Username"] != null)
                {
                    // جلب الصلاحيات من الكوكيز أو الـ Session
                    HttpCookie userCookie = Request.Cookies["UserLogin"];
                    string permString = SafeDecrypt(userCookie["LevelName"]) ?? "";
                    List<string> perms = permString.Split(',').Select(p => p.Trim()).ToList();

                    string redirectUrl = "error500.aspx"; // افتراضي

                    if (perms.Contains("FullControl") || perms.Contains("ViewDashboard"))
                        redirectUrl = "dashboard.aspx";
                    else if (perms.Contains("AccessReports"))
                        redirectUrl = "serReport.aspx";
                    else if (perms.Contains("ManageDevicesGroup"))
                        redirectUrl = "deviceMultReciving.aspx";
                    else if (perms.Contains("ManageDevicesSingle"))
                        redirectUrl = "deviceOneReciving.aspx";
                    else if (perms.Contains("CreateUsers"))
                        redirectUrl = "createUser.aspx";
                    else if (perms.Contains("ManageUsers"))
                        redirectUrl = "co_user_manager.aspx";
                    else if (perms.Contains("SystemActivities"))
                        redirectUrl = "activitiessys.aspx";

                    Response.Redirect(redirectUrl, false);
                    Context.ApplicationInstance.CompleteRequest();
                }

                else
                {
                    // حذف أي جلسات قديمة لنفس المستخدم
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM ActiveUsers WHERE SessionID = @sessionId";
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@sessionId", Session.SessionID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                // توليد توكن CSRF جديد
                GenerateNewCSRFToken();
            }
            else
            {
                //التحقق من صحة توكن CSRF في كل طلب POST
                if (!ValidateCSRFToken())
                {
                    LogSecurityEvent("CSRF Token Validation Failed", Request.UserHostAddress);
                    Response.Redirect("error500.aspx", true); // لا يوقف Thread
                }

                // توليد توكن جديد بعد كل طلب POST
                GenerateNewCSRFToken();
            }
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
        private void GenerateNewCSRFToken()
        {
            string csrfToken = GenerateSecureToken(32);
            Session["AntiCSRF"] = csrfToken;
            hiddenToken.Value = csrfToken;
        }

        private bool ValidateCSRFToken()
        {
            string sessionToken = Session["AntiCSRF"] as string;
            string formToken = hiddenToken.Value;

            if (string.IsNullOrEmpty(sessionToken) || string.IsNullOrEmpty(formToken))
                return false;

            // تحقق ثابت الوقت لمنع هجمات التوقيت
            return SlowEquals(sessionToken, formToken);
        }

        private bool SlowEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        private string GenerateSecureToken(int length)
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] tokenData = new byte[length];
                rng.GetBytes(tokenData);
                return Convert.ToBase64String(tokenData);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            ClearMessages();

            // التحقق من الهجمات
            if (validator.ContainsInjection(username) || validator.ContainsInjection(password))
            {
                labelUsername.Text = "🛑 تم رفض المدخلات بسبب اكتشاف محاولة غير آمنة.";
                LogSecurityEvent("Injection Attempt", GetClientIP());
                return;
            }

            // الحصول على عنوان IP العميل
            string userIP = GetClientIP();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    // 1. التحقق من حالة الحظر
                    if (IsUserBlocked(conn, username, userIP))
                    {
                        labellogin.Text = "⛔ تم حظر الحساب مؤقتًا. الرجاء المحاولة لاحقًا.";
                        LogEvent(conn, username, userIP, "Blocked", "محاولة تسجيل دخول أثناء الحظر");
                        return;
                    }

                    // 2. التحقق من وجود المستخدم
                    if (!UserExists(conn, username))
                    {
                        labelUsername.Text = "⚠️ اسم المستخدم غير موجود.";
                        labelbassword.Text = "⚠️ كلمة المرور غير صحيحة.";
                        LogInvalidAttempt(conn, username, userIP, "اسم مستخدم غير موجود");
                        return;
                    }

                    // ✅ 2.1 التحقق من حالة المستخدم (فعال أو غير فعال)
                    string userStatus = GetUserStatus(conn, username);
                    if (userStatus == "غير فعال")
                    {
                        labellogin.Text = "🚫 الحساب غير مفعل. يرجى التواصل مع الإدارة.";
                        LogEvent(conn, username, userIP, "LoginRejected", "الحساب غير مفعل");
                        return;
                    }

                    // 3. جلب بيانات المستخدم
                    UserData userData = GetUserData(conn, username);
                    if (userData == null)
                    {
                        labellogin.Text = "⚠️ حدث خطأ في جلب بيانات المستخدم.";
                        return;
                    }

                    // 4. التحقق من كلمة المرور
                    bool isPasswordValid = validator.VerifyPassword(password, userData.PasswordHash, userData.Salt);
                    LogLoginAttempt(conn, username, userIP, isPasswordValid);

                    if (isPasswordValid)
                    {
                        // 5. تسجيل الدخول الناجح
                        HandleSuccessfulLogin(conn, username, userIP, userData);
                    }
                    else
                    {
                        // 6. معالجة محاولة فاشلة
                        HandleFailedLogin(conn, username, userIP);
                    }
                }
                catch (Exception ex)
                {
                    LogSecurityEvent($"Login Exception: {ex.Message}", userIP);
                    labellogin.Text = "⚠️ حدث خطأ أثناء عملية تسجيل الدخول. الرجاء المحاولة لاحقًا.";
                }
            }
        }

        private string GetClientIP()
        {
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ip))
            {
                string[] addresses = ip.Split(',');
                if (addresses.Length > 0)
                {
                    ip = addresses[0].Trim();
                }
            }

            if (string.IsNullOrEmpty(ip) || !IPAddress.TryParse(ip, out _))
            {
                ip = Request.ServerVariables["REMOTE_ADDR"];
            }

            // معالجة عنوان localhost
            return ip == "::1" ? "127.0.0.1" : ip;
        }

        private bool IsUserBlocked(SqlConnection conn, string username, string ip)
        {
            string blockQuery = @"SELECT BlockExpiresAt FROM BlockedUsers 
                          WHERE (Username = @username OR IPAddress = @ip) 
                          AND BlockExpiresAt > GETDATE()";

            using (SqlCommand blockCmd = new SqlCommand(blockQuery, conn))
            {
                blockCmd.Parameters.AddWithValue("@username", username);
                blockCmd.Parameters.AddWithValue("@ip", ip);
                return blockCmd.ExecuteScalar() != null;
            }
        }

        private string GetUserStatus(SqlConnection conn, string username)
        {
            string query = "SELECT Status FROM Users WHERE Username = @username";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    int status = Convert.ToInt32(result);
                    return status == 1 ? "فعال" : "غير فعال";
                }

                return "غير موجود";
            }
        }

        private bool UserExists(SqlConnection conn, string username)
        {
            string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
            using (SqlCommand checkUserCmd = new SqlCommand(checkUserQuery, conn))
            {
                checkUserCmd.Parameters.AddWithValue("@username", username);
                return (int)checkUserCmd.ExecuteScalar() > 0;
            }
        }

        private void LogInvalidAttempt(SqlConnection conn, string username, string ip, string reason)
        {
            string insertInvalidAttempt = @"INSERT INTO InvalidLoginAttempts 
                    (AttemptedUsername, IPAddress, UserAgent, Referer, Reason)
                    VALUES (@username, @ip, @userAgent, @referer, @reason)";

            using (SqlCommand invalidCmd = new SqlCommand(insertInvalidAttempt, conn))
            {
                invalidCmd.Parameters.AddWithValue("@username", username);
                invalidCmd.Parameters.AddWithValue("@ip", ip);
                invalidCmd.Parameters.AddWithValue("@userAgent", Request.UserAgent ?? (object)DBNull.Value);
                invalidCmd.Parameters.AddWithValue("@referer", Request.UrlReferrer?.ToString() ?? (object)DBNull.Value);
                invalidCmd.Parameters.AddWithValue("@reason", reason);
                invalidCmd.ExecuteNonQuery();
            }
        }

        private UserData GetUserData(SqlConnection conn, string username)
        {
            string query = @"SELECT 
                    u.Password AS PasswordHash,
                    u.Salt,
                    u.RandomID,
                    u.updated_at,
                    g.Name AS GovernorateName,
                    r.RoleName,
                    d.Name AS DirectorateName,
                    STRING_AGG(p.LevelName, ', ') AS PermissionLevels
                FROM Users u
                JOIN Governorates g ON u.GovernorateID = g.ID
                JOIN Roles r ON u.RoleID = r.ID
                JOIN Directorates d ON u.DirectorateID = d.ID
                JOIN UserPermissions up ON u.ID = up.UserID
                JOIN PermissionLevels p ON up.PermissionLevelID = p.ID
                WHERE u.Username = @username
                GROUP BY u.Password, u.Salt, g.Name, r.RoleName, d.Name, u.RandomID, u.updated_at";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserData
                        {
                            PasswordHash = reader["PasswordHash"].ToString(),
                            Salt = reader["Salt"].ToString(),
                            GovernorateName = reader["GovernorateName"].ToString(),
                            RoleName = reader["RoleName"].ToString(),
                            DirectorateName = reader["DirectorateName"].ToString(),
                            PermissionLevels = reader["PermissionLevels"].ToString(),
                            Rundomid = reader["RandomID"].ToString(),            
                            UpdateAt = reader["updated_at"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        private void LogLoginAttempt(SqlConnection conn, string username, string ip, bool isSuccessful)
        {
            string eventType = isSuccessful ? "LoginSuccess" : "LoginFail";
            string description = isSuccessful ? "تسجيل دخول ناجح" : "فشل في تسجيل الدخول - كلمة مرور خاطئة";

            // تسجيل في LoginAudit
            string insertAudit = @"INSERT INTO LoginAudit (Username, IPAddress, IsSuccessful, AttemptTime)
                           VALUES (@username, @ip, @success, GETDATE())";
            using (SqlCommand auditCmd = new SqlCommand(insertAudit, conn))
            {
                auditCmd.Parameters.AddWithValue("@username", username);
                auditCmd.Parameters.AddWithValue("@ip", ip);
                auditCmd.Parameters.AddWithValue("@success", isSuccessful ? 1 : 0);
                auditCmd.ExecuteNonQuery();
            }

            // تسجيل في LoginEvents
            LogEvent(conn, username, ip, eventType, description);
        }

        private void HandleSuccessfulLogin(SqlConnection conn, string username, string ip, UserData userData)
        {
            // تنظيف الجلسة القديمة (Clear فقط، لا Abandon)
            Session.Clear();

            // إعداد بيانات الجلسة
            Session["GovernorateName"] = userData.GovernorateName;
            Session["DirectorateName"] = userData.DirectorateName;
            Session["RoleName"] = userData.RoleName;
            Session["LevelName"] = userData.PermissionLevels;
            Session["Username"] = username;
            Session["LoginTime"] = DateTime.Now;
            Session["UserIP"] = ip;

            // إنشاء كوكيز آمنة
            CreateSecureCookie(username, userData);

            // تحديث المستخدمين النشطين
            UpdateActiveUsers(conn, username, ip, userData.RoleName);

            // تفعيل FormsAuthentication
            FormsAuthentication.SetAuthCookie(username, false);

            List<string> perms = userData.PermissionLevels.Split(',')
                      .Select(p => p.Trim()).ToList();

            string redirectUrl = "error500.aspx"; // افتراضي

            if (perms.Contains("FullControl"))
            {
                redirectUrl = "dashboard.aspx"; // إذا لديه FullControl، يفتح Dashboard
            }
            else if (perms.Contains("ViewDashboard"))
            {
                redirectUrl = "dashboard.aspx";
            }
            else if (perms.Contains("AccessReports"))
            {
                redirectUrl = "serReport.aspx";
            }
            else if (perms.Contains("ManageDevicesGroup"))
            {
                redirectUrl = "deviceMultReciving.aspx";
            }
            else if (perms.Contains("ManageDevicesSingle"))
            {
                redirectUrl = "deviceOneReciving.aspx";
            }
            else if (perms.Contains("CreateUsers"))
            {
                redirectUrl = "createUser.aspx";
            }
            else if (perms.Contains("ManageUsers"))
            {
                redirectUrl = "co_user_manager.aspx";
            }
            else if (perms.Contains("SystemActivities"))
            {
                redirectUrl = "activitiessys.aspx";
            }

            // إعادة التوجيه
            Response.Redirect(redirectUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void CreateSecureCookie(string username, UserData userData)
        {
            HttpCookie cookie = new HttpCookie("UserLogin")
            {
                ["Username"] = validator.Encrypt(username),
                ["LoginTime"] = DateTime.Now.ToString(),
                ["GovernorateName"] = validator.Encrypt(userData.GovernorateName),
                ["RoleName"] = validator.Encrypt(userData.RoleName),
                ["LevelName"] = validator.Encrypt(userData.PermissionLevels),
                ["DirectorateName"] = validator.Encrypt(userData.DirectorateName),
                ["idx"] = validator.Encrypt(userData.Rundomid),
                ["updateAx"] = validator.Encrypt(userData.UpdateAt),
                Expires = DateTime.Now.AddMinutes(120), // مدة قصيرة
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                SameSite = SameSiteMode.Strict
            };

            Response.Cookies.Add(cookie);
        }

        private void UpdateActiveUsers(SqlConnection conn, string username, string ip, string role)
        {
            string upsertQuery = @"
                IF EXISTS (SELECT 1 FROM ActiveUsers WHERE Username = @username)
                    UPDATE ActiveUsers SET 
                        SessionID = @sessionId,
                        IPAddress = @ip,
                        LastActivity = GETDATE(),
                        UserType = @userType
                    WHERE Username = @username
                ELSE
                    INSERT INTO ActiveUsers (SessionID, Username, IPAddress, LastActivity, UserType) 
                    VALUES (@sessionId, @username, @ip, GETDATE(), @userType)";

            using (SqlCommand activeCmd = new SqlCommand(upsertQuery, conn))
            {
                activeCmd.Parameters.AddWithValue("@sessionId", Session.SessionID);
                activeCmd.Parameters.AddWithValue("@username", username);
                activeCmd.Parameters.AddWithValue("@ip", ip);
                activeCmd.Parameters.AddWithValue("@userType", role);
                activeCmd.ExecuteNonQuery();
            }
        }

        private void HandleFailedLogin(SqlConnection conn, string username, string ip)
        {
            // حساب عدد المحاولات الفاشلة خلال آخر 5 دقائق
            int failCount = GetRecentFailedAttempts(conn, username, ip);

            if (failCount >= MaxAttempts)
            {
                BlockUser(conn, username, ip);
                labellogin.Text = "🚫 تم قفل الحساب بعد محاولات متكررة. حاول بعد 5 دقائق.";
            }
            else
            {
                int remainingAttempts = MaxAttempts - failCount;
                labelbassword.Text = $"❌ كلمة المرور غير صحيحة. تبقى {remainingAttempts} محاولة قبل الحظر.";
                labelUsername.Text = "غير صحيح";
            }
        }

        private int GetRecentFailedAttempts(SqlConnection conn, string username, string ip)
        {
            string failCountQuery = @"SELECT COUNT(*) FROM LoginAudit 
                              WHERE Username = @username AND IPAddress = @ip 
                              AND IsSuccessful = 0 AND AttemptTime > DATEADD(MINUTE, -5, GETDATE())";

            using (SqlCommand failCmd = new SqlCommand(failCountQuery, conn))
            {
                failCmd.Parameters.AddWithValue("@username", username);
                failCmd.Parameters.AddWithValue("@ip", ip);
                return (int)failCmd.ExecuteScalar();
            }
        }

        private void BlockUser(SqlConnection conn, string username, string ip)
        {
            string blockInsert = @"INSERT INTO BlockedUsers 
                        (Username, IPAddress, BlockedAt, BlockExpiresAt, Reason) 
                        VALUES (@username, @ip, GETDATE(), DATEADD(MINUTE, 5, GETDATE()), @reason)";
            using (SqlCommand blkCmd = new SqlCommand(blockInsert, conn))
            {
                blkCmd.Parameters.AddWithValue("@username", username);
                blkCmd.Parameters.AddWithValue("@ip", ip);
                blkCmd.Parameters.AddWithValue("@reason", "محاولات فاشلة متكررة");
                blkCmd.ExecuteNonQuery();
            }

            LogEvent(conn, username, ip, "Blocked", "تم قفل الحساب بعد محاولات فاشلة متكررة");
        }

        private void LogEvent(SqlConnection conn, string username, string ip, string eventType, string description)
        {
            string insertEvent = @"INSERT INTO LoginEvents (Username, IPAddress, EventType, Description) 
                                   VALUES (@username, @ip, @eventType, @description)";
            using (SqlCommand cmd = new SqlCommand(insertEvent, conn))
            {
                cmd.Parameters.AddWithValue("@username", username ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ip", ip ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@eventType", eventType);
                cmd.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private void LogSecurityEvent(string eventType, string ip)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    LogEvent(conn, "SYSTEM", ip, eventType, "حدث أمني");
                }
            }
            catch
            {
                // لا تفعل شيئاً إذا فشل التسجيل
            }
        }

        private void ClearMessages()
        {
            labelbassword.Text = "";
            labelUsername.Text = "";
            labellogin.Text = "";
        }

        private class UserData
        {
            public string PasswordHash { get; set; }
            public string Salt { get; set; }
            public string GovernorateName { get; set; }
            public string RoleName { get; set; }
            public string DirectorateName { get; set; }
            public string PermissionLevels { get; set; }
            public string Rundomid { get; set; }
            public string UpdateAt { get; set; }
        }
    }
}