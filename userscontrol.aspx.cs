using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class userscontrol : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "ManageUsers"; // الصلاحية المطلوبة للوصول للصفحة
        }
        private readonly string connString = classFile.GetConnectionString();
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


            string randomId = Request.QueryString["idRandom2x/c/captur"];

            if (string.IsNullOrEmpty(randomId) || !IsRandomIdExists(randomId))
            {
                Response.Redirect("co_user_manager.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadRoles();
                LoadGovernorates();
                LoadPermissionLevels();
                LoadDirectoratesJson();

                LoadUserByRandomID(randomId);
            }
        }

        private bool IsRandomIdExists(string randomId)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE RandomID = @RandomID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RandomID", randomId);
                con.Open();

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void LoadUserByRandomID(string randomId)
        {
            if (string.IsNullOrEmpty(randomId))
                return;

            string query = @"
                SELECT 
                    U.ID, U.Username, U.RoleID, U.Password, U.Salt, U.GovernorateID, U.DirectorateID,
                    R.RoleName, G.Name AS GovernorateName, D.Name AS DirectorateName
                FROM Users U
                LEFT JOIN Roles R ON U.RoleID = R.ID
                LEFT JOIN Governorates G ON U.GovernorateID = G.ID
                LEFT JOIN Directorates D ON U.DirectorateID = D.ID
                WHERE U.RandomID = @RandomID";

            using (SqlConnection con = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RandomID", randomId);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // تحميل بيانات المستخدم في الحقول
                        txtUsername.Text = reader["Username"].ToString();
                        ddlRoles.SelectedValue = reader["RoleID"].ToString();
                        ddlGovernorates.SelectedValue = reader["GovernorateID"].ToString();

                        int govId = Convert.ToInt32(reader["GovernorateID"]);
                        int selectedDirectorateId = Convert.ToInt32(reader["DirectorateID"]);
                        LoadDirectoratesForGovernorate(govId, selectedDirectorateId);

                        int userId = Convert.ToInt32(reader["ID"]);
                        ViewState["UserID"] = userId; // حفظ الID في ViewState للاستعمال لاحقاً
                        ViewState["CurrentPassword"] = reader["Password"].ToString();
                        ViewState["CurrentSalt"] = reader["Salt"].ToString();

                        LoadUserPermissions(userId);
                    }
                    else
                    {
                        ShowMessage("لم يتم العثور على المستخدم المحدد.", true);
                        Response.Redirect("co_user_manager.aspx");
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"خطأ أثناء تحميل بيانات المستخدم: {ex.Message}", true);
                }
            }
        }

        private void LoadDirectoratesForGovernorate(int governorateId, int selectedDirectorateId)
        {
            List<string> options = new List<string>();
            string selectedIdStr = selectedDirectorateId.ToString();

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT ID, Name FROM Directorates WHERE GovernorateID = @GovID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@GovID", governorateId);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader["ID"].ToString();
                        string name = reader["Name"].ToString();
                        string selected = (id == selectedIdStr) ? " selected" : "";
                        options.Add($"<option value='{id}'{selected}>{name}</option>");
                    }
                }
            }

            litDirectoratesOptions.Text = string.Join(Environment.NewLine, options);
        }

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "SELECT ID, RoleName FROM Roles";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlRoles.DataSource = reader;
                    ddlRoles.DataTextField = "RoleName";
                    ddlRoles.DataValueField = "ID";
                    ddlRoles.DataBind();
                    ddlRoles.Items.Insert(0, new ListItem("-- اختر الدور --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"حدث خطأ أثناء تحميل الأدوار: {ex.Message}", true);
            }
        }

        private void LoadGovernorates()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SELECT ID, Name FROM Governorates", con))
            {
                con.Open();
                ddlGovernorates.DataSource = cmd.ExecuteReader();
                ddlGovernorates.DataValueField = "ID";
                ddlGovernorates.DataTextField = "Name";
                ddlGovernorates.DataBind();
                ddlGovernorates.Items.Insert(0, new ListItem("-- اختر المحافظة --", "0"));
            }
        }

        private void LoadDirectoratesJson()
        {
            var directorates = new List<Dictionary<string, string>>();

            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SELECT ID, Name, GovernorateID FROM Directorates", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        directorates.Add(new Dictionary<string, string> {
                            { "ID", reader["ID"].ToString() },
                            { "Name", reader["Name"].ToString() },
                            { "GovernorateID", reader["GovernorateID"].ToString() }
                        });
                    }
                }
            }

            litJsonData.Text = $@"
                <script>
                    var allDirectorates = {new JavaScriptSerializer().Serialize(directorates)};
                </script>";
        }

        private void LoadPermissionLevels()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "SELECT ID, LevelName FROM PermissionLevels WHERE LevelName <> 'Full Admin' ORDER BY ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    lstPermissionLevels.DataSource = reader;
                    lstPermissionLevels.DataTextField = "LevelName";
                    lstPermissionLevels.DataValueField = "ID";
                    lstPermissionLevels.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"حدث خطأ أثناء تحميل مستويات الصلاحية: {ex.Message}", true);
            }
        }

        private void LoadUserPermissions(int userId)
        {
            foreach (ListItem item in lstPermissionLevels.Items)
                item.Selected = false;

            string query = "SELECT PermissionLevelID FROM UserPermissions WHERE UserID = @UserID";

            using (SqlConnection con = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string permissionId = reader["PermissionLevelID"].ToString();
                            ListItem item = lstPermissionLevels.Items.FindByValue(permissionId);
                            if (item != null)
                                item.Selected = true;
                        }
                    }

                    ScriptManager.RegisterStartupScript(this, GetType(), "updatePermissions", "updatePermissionsTable();", true);
                }
                catch (Exception ex)
                {
                    ShowMessage($"خطأ أثناء تحميل صلاحيات المستخدم: {ex.Message}", true);
                }
            }
        }

        // تحديث بيانات المستخدم
        protected void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (ViewState["UserID"] == null)
            {
                ShowMessage("لا يمكن تحديث المستخدم. بيانات المستخدم غير موجودة.", true);
                return;
            }

            int userId = (int)ViewState["UserID"];
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                ShowMessage("اسم المستخدم لا يمكن أن يكون فارغاً.", true);
                return;
            }

            // تحقق إذا اسم المستخدم الجديد موجود لمستخدم آخر
            if (IsUsernameExistsForOtherUser(username, userId))
            {
                ShowMessage("اسم المستخدم موجود مسبقًا لمستخدم آخر. يرجى اختيار اسم مختلف.", true);
                return;
            }

            try
            {
                UpdateUser(userId);
                AssignPermissions(userId);

                ShowMessage(" تم تحديث بيانات المستخدم " + username + " بنجاح!", false);


                // بعد تحديث البيانات
                string updatedUsername = txtUsername.Text.Trim();
                string updatedRole = ddlRoles.SelectedItem.Text;
                string updatedGov = ddlGovernorates.SelectedItem.Text;

                // جلب اسم المديرية من قاعدة البيانات
                string updatedDir = "";
                int directorateId = 0;
                int.TryParse(Request.Form["ddlDirectorates"], out directorateId);

                if (directorateId == 0 && ViewState["UserID"] != null)
                {
                    // استخدم المديرية القديمة إذا لم يتم اختيار جديدة
                    directorateId = GetCurrentDirectorateId((int)ViewState["UserID"]);
                }

                if (directorateId > 0)
                {
                    using (SqlConnection con = new SqlConnection(connString))
                    using (SqlCommand cmd = new SqlCommand("SELECT Name FROM Directorates WHERE ID=@ID", con))
                    {
                        cmd.Parameters.AddWithValue("@ID", directorateId);
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            updatedDir = result.ToString();
                    }
                }
                classFile cf = new classFile();
                HttpCookie loginCookie = Request.Cookies["UserLogin"];
                if (loginCookie != null)
                {
                    string currentUser = SafeDecrypt(loginCookie["Username"]);
                    string currentRole = SafeDecrypt(loginCookie["RoleName"]);
                    string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
                    string ipAddress = Request.UserHostAddress;
                    string description = $"تم تحديث بيانات المستخدم {updatedUsername} (الدور: {updatedRole}) في محافظة {updatedGov}، مديرية {updatedDir}";

                    cf.LogSystemEvent("تحديث بيانات المستخدم", currentUser, currentRole, description, connString, directorateName, ipAddress);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"حدث خطأ أثناء تحديث بيانات المستخدم: {ex.Message}", true);
            }
        }

        private bool IsUsernameExistsForOtherUser(string username, int userId)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND ID <> @UserID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void UpdateUser(int userId)
        {
            string username = txtUsername.Text.Trim();

            // تحقق من اختيار الدور والمحافظة
            if (ddlRoles.SelectedIndex == 0)
                throw new Exception("يرجى اختيار الدور.");

            if (ddlGovernorates.SelectedIndex == 0)
                throw new Exception("يرجى اختيار المحافظة.");

            int roleId = int.Parse(ddlRoles.SelectedValue);
            int governorateId = int.Parse(ddlGovernorates.SelectedValue);

            // جلب المديرية، وإذا لم يتم اختيار واحدة جديدة، استخدم المديرية القديمة
            int directorateId;
            if (!int.TryParse(Request.Form["ddlDirectorates"], out directorateId) || directorateId == 0)
            {
                // لم يتم اختيار مديرية جديدة، نحصل على المديرية القديمة من قاعدة البيانات
                directorateId = GetCurrentDirectorateId(userId);
            }

            // التعامل مع كلمة المرور:
            // إذا تم إدخال كلمة مرور جديدة، فقم بتحديثها مع تجزئة جديدة
            string newPassword = txtPassword.Text;
            string hashedPassword = null;
            string newSalt = null;

            if (!string.IsNullOrEmpty(newPassword))
            {
                // توليد salt آمن
                byte[] saltBytes = new byte[16];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(saltBytes);
                }

                newSalt = Convert.ToBase64String(saltBytes);

                // توليد hash باستخدام كلاس validator الخاص بك
                hashedPassword = validator.HashPassword(newPassword, newSalt);
            }
            else
            {
                hashedPassword = ViewState["CurrentPassword"].ToString();
                newSalt = ViewState["CurrentSalt"].ToString();
            }


            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = @"
                    UPDATE Users SET
                        Username = @Username,
                        Password = @Password,
                        Salt = @Salt,
                        RoleID = @RoleID,
                        GovernorateID = @GovernorateID,
                        DirectorateID = @DirectorateID,
                        updated_at = GETDATE()
                    WHERE ID = @UserID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);
                cmd.Parameters.AddWithValue("@Salt", newSalt);
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@GovernorateID", governorateId);
                cmd.Parameters.AddWithValue("@DirectorateID", directorateId);
                cmd.Parameters.AddWithValue("@UserID", userId);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    throw new Exception("لم يتم تحديث بيانات المستخدم. المستخدم قد لا يكون موجوداً.");
            }
        }

        private int GetCurrentDirectorateId(int userId)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT DirectorateID FROM Users WHERE ID = @UserID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();

                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int directorateId))
                    return directorateId;

                return 0; // أو أي قيمة افتراضية مناسبة
            }
        }

        private void AssignPermissions(int userId)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                // أولاً حذف الصلاحيات القديمة للمستخدم
                string deleteQuery = "DELETE FROM UserPermissions WHERE UserID = @UserID";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
                deleteCmd.Parameters.AddWithValue("@UserID", userId);
                deleteCmd.ExecuteNonQuery();

                // ثم إعادة إدخال الصلاحيات الجديدة
                foreach (ListItem item in lstPermissionLevels.Items)
                {
                    if (item.Selected)
                    {
                        string insertQuery = "INSERT INTO UserPermissions (UserID, PermissionLevelID) VALUES (@UserID, @PermissionLevelID)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                        insertCmd.Parameters.AddWithValue("@UserID", userId);
                        insertCmd.Parameters.AddWithValue("@PermissionLevelID", int.Parse(item.Value));
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message error" : "message success";
            lblMessage.Style["display"] = "block";
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("co_user_manager.aspx");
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
