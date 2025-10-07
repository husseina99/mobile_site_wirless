using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class co_user_manager : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "ManageUsers"; // الصلاحية المطلوبة للوصول للصفحة
        }
        private string connectionString = classFile.GetConnectionString();
        classFile validator = new classFile();

        protected void Page_Load(object sender, EventArgs e)
        {
            bool isSessionValid = Session["Username"] != null;
            HttpCookie userCookie = Request.Cookies["UserLogin"];
            bool isCookieValid = userCookie != null && !string.IsNullOrEmpty(userCookie.Value);

            if (!isSessionValid || !isCookieValid)
            {
                // إعادة التوجيه إلى صفحة تسجيل الدخول بدون استثناء
                Response.Redirect("login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return; // تأكد من عدم تنفيذ باقي الصفحة
            }

            // إصلاح: ربط الحدث مرة واحدة فقط
            if (!IsPostBack)
            {
                LoadUsersData();
            }
        }

        protected void searchButton_Click(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void LoadUsersData()
        {
            string search = searchInput.Text.Trim();

            // تحسين الاستعلام باستخدام معلمات آمنة
            string query = @"
                SELECT 
                    u.ID,
                    u.RandomID,
                    u.Username,
                    r.RoleName,
                    CASE u.Status 
                        WHEN 1 THEN N'فعال'
                        WHEN 0 THEN N'غير فعال'
                        ELSE N'غير معروف'
                    END AS StatusText,
                    g.Name AS GovernorateName,
                    d.Name AS DirectorateName,
                    u.Status  -- إضافة حقل الحالة لاستخدامه في الأزرار
                FROM Users u
                LEFT JOIN Roles r ON u.RoleID = r.ID
                LEFT JOIN Governorates g ON u.GovernorateID = g.ID
                LEFT JOIN Directorates d ON u.DirectorateID = d.ID
                WHERE 1 = 1";

            if (!string.IsNullOrEmpty(search))
            {
                query += " AND (u.Username LIKE @Search OR r.RoleName LIKE @Search OR g.Name LIKE @Search OR d.Name LIKE @Search)";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (!string.IsNullOrEmpty(search))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                try
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gridResults.DataSource = dt;
                    gridResults.DataBind();
                }
                catch (Exception ex)
                {
                    // إضافة معالجة الأخطاء
                    Response.Write($"<script>alert('حدث خطأ: {ex.Message}');</script>");
                }
            }
        }

        protected void gridResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // إصلاح: استخدام CommandArgument بشكل صحيح
            if (e.CommandArgument != null)
            {
                string userId = e.CommandArgument.ToString();

                switch (e.CommandName)
                {
                    case "EditUser":
                        Response.Redirect($"userscontrol.aspx?idRandom2x/c/captur={userId}");
                        break;

                    case "DeleteUser":
                        DeleteUser(userId);
                        LoadUsersData(); // تحديث البيانات بعد الحذف
                        break;

                    case "ToggleStatus":
                        ToggleUserStatus(userId);
                        LoadUsersData(); // تحديث البيانات بعد تغيير الحالة
                        break;
                }
            }
        }

        private void DeleteUser(string id)
        {
            string deletedUsername = ""; // لتخزين اسم المستخدم

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // جلب اسم المستخدم قبل الحذف
                using (SqlCommand getCmd = new SqlCommand("SELECT Username FROM Users WHERE ID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    object result = getCmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        deletedUsername = result.ToString();
                }

                // حذف المستخدم
                using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM Users WHERE ID = @ID", conn))
                {
                    deleteCmd.Parameters.AddWithValue("@ID", id);
                    deleteCmd.ExecuteNonQuery();
                }
            }

            // تسجيل الحدث بعد الحذف
            classFile cf = new classFile();
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie == null) return;

            string currentUser = SafeDecrypt(loginCookie["Username"]);
            string currentRole = SafeDecrypt(loginCookie["RoleName"]);
            string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
            string ipAddress = Request.UserHostAddress;
            string description = $"تم حذف المستخدم {deletedUsername}";

            cf.LogSystemEvent("حذف مستخدم", currentUser, currentRole, description, connectionString, directorateName, ipAddress);
        }


        private void ToggleUserStatus(string id)
        {
            string username = "";
            int currentStatus = 0; // 0 = غير فعال، 1 = فعال

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // جلب اسم المستخدم والحالة الحالية
                using (SqlCommand getCmd = new SqlCommand("SELECT Username, Status FROM Users WHERE ID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using (SqlDataReader reader = getCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            username = reader["Username"].ToString();
                            currentStatus = Convert.ToInt32(reader["Status"]);
                        }
                    }
                }

                // تحديث الحالة
                using (SqlCommand updateCmd = new SqlCommand("UPDATE Users SET Status = 1 - Status WHERE ID = @ID", conn))
                {
                    updateCmd.Parameters.AddWithValue("@ID", id);
                    updateCmd.ExecuteNonQuery();
                }
            }

            // تسجيل الحدث
            classFile cf = new classFile();
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie == null) return;

            string currentUser = SafeDecrypt(loginCookie["Username"]);
            string currentRole = SafeDecrypt(loginCookie["RoleName"]);
            string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
            string ipAddress = Request.UserHostAddress;

            string newStatusText = currentStatus == 0 ? "فعال" : "غير فعال"; // الحالة بعد التغيير
            string description = $"تم تغيير حالة المستخدم {username} لتصبح {newStatusText}";

            cf.LogSystemEvent("تغيير حالة مستخدم", currentUser, currentRole, description, connectionString, directorateName, ipAddress);
        }

        protected void btnToggleStatus_Click(object sender, EventArgs e)
        {
            //Response.Redirect("co_user_manager.aspx");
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

    }
}