using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class createUser : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "CreateUsers"; // الصلاحية المطلوبة للوصول للصفحة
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

            if (!IsPostBack)
            {
                LoadRoles();
                LoadGovernorates();
                LoadPermissionLevels();
                LoadDirectoratesJson();
            }
        }

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "SELECT ID, RoleName FROM Roles WHERE RoleName <> 'Full Admin'";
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

        private bool IsUsernameExists(string username)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        protected void btnCreateUser_Click(object sender, EventArgs e)
        {
            // تحقق من صحة البيانات
            if (!ValidateForm())
                return;

            string username = txtUsername.Text.Trim();

            // تحقق من وجود المستخدم
            if (IsUsernameExists(username))
            {
                ShowMessage("اسم المستخدم موجود مسبقًا. يرجى اختيار اسم مختلف.", true);
                return;
            }

            int newUserId = 0;

            try
            {
                newUserId = CreateUser();
            }
            catch (Exception ex)
            {
                ShowMessage($"حدث خطأ أثناء إنشاء المستخدم: {ex.Message}", true);
                return;
            }

            try
            {
                AssignPermissions(newUserId);
            }
            catch (Exception ex)
            {
                ShowMessage($"تم إنشاء المستخدم، لكن حدث خطأ أثناء ربط الصلاحيات: {ex.Message}", true);
                return;
            }

            classFile cf = new classFile();
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie != null)
            {
                string currentUser = SafeDecrypt(loginCookie["Username"]);
                string currentRole = SafeDecrypt(loginCookie["RoleName"]);
                string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
                string ipAddress = Request.UserHostAddress;

                string createdUsername = txtUsername.Text.Trim(); // اسم المستخدم الجديد
                string roleName = ddlRoles.SelectedItem.Text; // الدور المختار
                string governorateName = ddlGovernorates.SelectedItem.Text; // المحافظة المختارة

                string description = $"تم إنشاء المستخدم {createdUsername} بالدور {roleName} وفي محافظة {governorateName}";

                cf.LogSystemEvent("إنشاء مستخدم جديد", currentUser, currentRole, description, connString, directorateName, ipAddress);
            }

            ShowMessage("تم إنشاء المستخدم بنجاح!", false);
            ResetForm();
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

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowMessage("يرجى إدخال اسم المستخدم", true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("يرجى إدخال كلمة المرور", true);
                return false;
            }

            if (ddlRoles.SelectedValue == "0")
            {
                ShowMessage("يرجى اختيار الدور", true);
                return false;
            }

            if (ddlGovernorates.SelectedValue == "0")
            {
                ShowMessage("يرجى اختيار المحافظة", true);
                return false;
            }

            string selectedDir = Request.Form["ddlDirectorates"];
            if (string.IsNullOrEmpty(selectedDir) || selectedDir == "0")
            {
                ShowMessage("يرجى اختيار المديرية", true);
                return false;
            }

            if (lstPermissionLevels.GetSelectedIndices().Length == 0)
            {
                ShowMessage("يرجى اختيار صلاحية واحدة على الأقل", true);
                return false;
            }

            return true;
        }

        private int CreateUser()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // اجلب قيمة المديرية من الـ DropDownList مباشرة
            int directorateId = int.Parse(Request.Form["ddlDirectorates"]);

            // توليد Salt وتشفير كلمة المرور
            string salt = validator.GenerateSalt();
            string hashedPassword = validator.HashPassword(password, salt);

            int roleId = int.Parse(ddlRoles.SelectedValue);
            int governorateId = int.Parse(ddlGovernorates.SelectedValue);

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                string query = @"
            INSERT INTO Users 
            (Username, Password, Salt, RoleID, Status, GovernorateID, DirectorateID, created_at, updated_at, RandomID) 
            OUTPUT INSERTED.ID
            VALUES 
            (@Username, @Password, @Salt, @RoleID, 1, @GovernorateID, @DirectorateID, GETDATE(), GETDATE(), NEWID())
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);
                cmd.Parameters.AddWithValue("@Salt", salt);
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@GovernorateID", governorateId);
                cmd.Parameters.AddWithValue("@DirectorateID", directorateId);

                return (int)cmd.ExecuteScalar();
            }
        }

        private void AssignPermissions(int userId)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                foreach (ListItem item in lstPermissionLevels.Items)
                {
                    if (item.Selected)
                    {
                        string query = "INSERT INTO UserPermissions (UserID, PermissionLevelID) VALUES (@UserID, @PermissionLevelID)";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@PermissionLevelID", int.Parse(item.Value));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void ResetForm()
        {
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            ddlRoles.SelectedIndex = 0;
            ddlGovernorates.SelectedIndex = 0;

            foreach (ListItem item in lstPermissionLevels.Items)
            {
                item.Selected = false;
            }
        }


        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message error" : "message success";
            lblMessage.Style["display"] = "block"; // ضروري لإظهار العنصر لأنه مخفي في CSS
        }

    }

    // فئة مساعدة لتخزين بيانات المديرية
    public class Directorate
    {
        public string ID { get; set; }
        public string Name { get; set; }
    }
}