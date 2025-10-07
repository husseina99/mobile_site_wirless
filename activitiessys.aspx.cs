using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class activitiessys : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "SystemActivities"; // الصلاحية المطلوبة للوصول للصفحة
        }
        classFile validator = new classFile();
        private readonly string ConnectionString = classFile.GetConnectionString();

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
                LoadData();
            }
        }

        protected void tableSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void searchButton_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void refreshButton_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void filterSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            string selectedTable = tableSelect.SelectedValue;
            string searchKeyword = searchInput.Text.Trim();
            string filterValue = filterSelect.SelectedValue;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = BuildSqlCommand(selectedTable, searchKeyword, filterValue, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // إضافة عمود رقم الصف
                dt.Columns.Add("RowNumber", typeof(int));
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["RowNumber"] = i + 1;
                }

                // تهيئة الأعمدة
                InitializeGridColumns(selectedTable);

                gridResults.DataSource = dt;
                gridResults.DataBind();
            }
        }

        private SqlCommand BuildSqlCommand(string tableName, string keyword, string filter, SqlConnection conn)
        {
            string baseQuery = "";
            string whereClause = "";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            switch (tableName)
            {
                case "LoginEvents":
                    baseQuery = @"SELECT TOP 1000 [Username], [IPAddress], [EventType], [EventTime], [Description]
                          FROM [LoginEvents]";
                    break;

                case "LoginAudit":
                    baseQuery = @"SELECT TOP 1000 [Username], [IPAddress], [AttemptTime], [IsSuccessful]
                          FROM [LoginAudit]";
                    break;

                case "InvalidLoginAttempts":
                    baseQuery = @"SELECT TOP 1000 [AttemptedUsername], [IPAddress], [AttemptTime], [UserAgent], [Referer], [Reason]
                          FROM [InvalidLoginAttempts]";
                    break;

                case "BlockedUsers":
                    baseQuery = @"SELECT TOP 1000 [Username], [IPAddress], [BlockedAt], [BlockExpiresAt], [Reason]
                          FROM [BlockedUsers]";
                    break;

                case "ActiveUsers":
                    baseQuery = @"SELECT TOP 1000 [Username], [IPAddress], [LastActivity], [UserType]
                          FROM [ActiveUsers]";
                    break;

                case "DeviceTransfers":
                    baseQuery = @"
                SELECT d.DeviceID,
                       dt.DeviceNumber,
                       t.SenderName AS PreviousReceiver,
                       t.ReceiverName AS CurrentReceiver,
                       t.TransferDate
                FROM DeviceTransfers t
                INNER JOIN Devices dt ON t.DeviceID = dt.DeviceID
                INNER JOIN Devices d ON t.DeviceID = d.DeviceID
            ";
                    break;

                case "SystemEvents":
                    baseQuery = @"SELECT TOP 1000 [EventType], [Directorate], [UserName], [UserRole], [EventDate], [Description], [IPAddress]
                          FROM [SystemEvents]";
                    break;

                default:
                    throw new ArgumentException("Invalid table name");
            }

            // ✅ البحث بالكلمة المفتاحية
            if (!string.IsNullOrEmpty(keyword))
            {
                string keywordCondition = "";
                switch (tableName)
                {
                    case "LoginEvents":
                    case "LoginAudit":
                    case "BlockedUsers":
                    case "ActiveUsers":
                        keywordCondition = "(Username LIKE @keyword OR IPAddress LIKE @keyword)";
                        break;

                    case "InvalidLoginAttempts":
                        keywordCondition = "(AttemptedUsername LIKE @keyword OR IPAddress LIKE @keyword)";
                        break;

                    case "DeviceTransfers":
                        keywordCondition = "(dt.DeviceNumber LIKE @keyword OR t.ReceiverName LIKE @keyword OR t.SenderName LIKE @keyword)";
                        break;

                    case "SystemEvents":
                        keywordCondition = "(UserName LIKE @keyword OR IPAddress LIKE @keyword OR Description LIKE @keyword)";
                        break;
                }

                if (!string.IsNullOrEmpty(keywordCondition))
                {
                    if (!string.IsNullOrEmpty(whereClause))
                        whereClause += " AND " + keywordCondition;
                    else
                        whereClause = keywordCondition;

                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                }
            }

            // ✅ شروط الفلترة
            string filterCondition = "";
            switch (filter)
            {
                case "success":
                    if (tableName == "LoginAudit")
                        filterCondition = "IsSuccessful = 1";
                    break;

                case "fail":
                    if (tableName == "LoginAudit")
                        filterCondition = "IsSuccessful = 0";
                    else if (tableName == "InvalidLoginAttempts")
                        filterCondition = "Reason IS NOT NULL";
                    break;

                case "login":
                    if (tableName == "LoginEvents")
                        filterCondition = "EventType = 'Login'";
                    break;
            }

            if (!string.IsNullOrEmpty(filterCondition))
            {
                if (!string.IsNullOrEmpty(whereClause))
                    whereClause += " AND " + filterCondition;
                else
                    whereClause = filterCondition;
            }

            // ✅ إضافة WHERE إذا موجودة
            if (!string.IsNullOrEmpty(whereClause))
                baseQuery += " WHERE " + whereClause;

            // ✅ ترتيب النتائج
            string orderBy = "";
            switch (tableName)
            {
                case "LoginEvents":
                    orderBy = " ORDER BY EventTime DESC";
                    break;
                case "LoginAudit":
                    orderBy = " ORDER BY AttemptTime DESC";
                    break;
                case "InvalidLoginAttempts":
                    orderBy = " ORDER BY AttemptTime DESC";
                    break;
                case "BlockedUsers":
                    orderBy = " ORDER BY BlockedAt DESC";
                    break;
                case "ActiveUsers":
                    orderBy = " ORDER BY LastActivity DESC";
                    break;
                case "DeviceTransfers":
                    orderBy = " ORDER BY t.TransferDate DESC";
                    break;
                case "SystemEvents":
                    orderBy = " ORDER BY EventDate DESC"; // ✅ هنا كان الخطأ
                    break;
            }

            cmd.CommandText = baseQuery + orderBy;
            return cmd;
        }
        private void InitializeGridColumns(string selectedTable)
        {
            gridResults.Columns.Clear();

            // عمود التسلسل
            gridResults.Columns.Add(new BoundField
            {
                DataField = "RowNumber",
                HeaderText = "التسلسل"
            });

            // إضافة الأعمدة حسب الجدول
            switch (selectedTable)
            {
                case "LoginEvents":
                    AddBoundField("Username", "اسم المستخدم");
                    AddBoundField("IPAddress", "عنوان IP");
                    AddBoundField("EventType", "نوع الحدث");
                    AddBoundField("EventTime", "وقت الحدث");
                    AddBoundField("Description", "الوصف");
                    break;

                case "LoginAudit":
                    AddBoundField("Username", "اسم المستخدم");
                    AddBoundField("IPAddress", "عنوان IP");
                    AddBoundField("AttemptTime", "وقت المحاولة");
                    AddBoundField("IsSuccessful", "ناجحة؟");
                    break;

                case "InvalidLoginAttempts":
                    AddBoundField("AttemptedUsername", "اسم المستخدم المحاول");
                    AddBoundField("IPAddress", "عنوان IP");
                    AddBoundField("AttemptTime", "وقت المحاولة");
                    AddBoundField("UserAgent", "المتصفح");
                    AddBoundField("Referer", "المصدر");
                    AddBoundField("Reason", "السبب");
                    break;

                case "BlockedUsers":
                    AddBoundField("Username", "اسم المستخدم");
                    AddBoundField("IPAddress", "عنوان IP");
                    AddBoundField("BlockedAt", "تاريخ الحظر");
                    AddBoundField("BlockExpiresAt", "انتهاء الحظر");
                    AddBoundField("Reason", "السبب");
                    break;

                case "ActiveUsers":
                    AddBoundField("Username", "اسم المستخدم");
                    AddBoundField("IPAddress", "عنوان IP");
                    AddBoundField("LastActivity", "آخر نشاط");
                    AddBoundField("UserType", "نوع المستخدم");
                    break;

                case "DeviceTransfers":
                    AddBoundField("DeviceID", "رقم الجهاز");
                    AddBoundField("PreviousReceiver", "المستلم السابق");
                    AddBoundField("CurrentReceiver", "المستلم الحالي");
                    AddBoundField("TransferDate", "تاريخ النقل");
                    break;

                case "SystemEvents":
                    AddBoundField("EventType", "نوع الحدث");
                    AddBoundField("Directorate", "المديرية");
                    AddBoundField("UserName", "اسم المستخدم");
                    AddBoundField("UserRole", "الدور");
                    AddBoundField("EventDate", "تاريخ الحدث");
                    AddBoundField("Description", "الوصف");
                    AddBoundField("IPAddress", "عنوان IP");
                    break;

            }
        }

        private void AddBoundField(string dataField, string headerText)
        {
            gridResults.Columns.Add(new BoundField
            {
                DataField = dataField,
                HeaderText = headerText
            });
        }
    }
}
