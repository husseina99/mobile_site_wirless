using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class dashboard : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "ViewDashboard"; // الصلاحية المطلوبة للوصول للصفحة
        }

        private string connStr = classFile.GetConnectionString();
        classFile validator = new classFile();

        private string CurrentUserRole
        {
            get { return ViewState["CurrentUserRole"] as string; }
            set { ViewState["CurrentUserRole"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Request.Cookies["UserLogin"] == null)
            {
                Response.Redirect("login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            var userInfo = classFile.GetRoleAndGovernorate(Request, connStr);
            CurrentUserRole = userInfo.Role;  // خزن الدور هنا
            if (!IsPostBack)
            {
                LoadStats();
                LoadDevices();
            }
        }
        private void LoadStats()
        {
            var userInfo = classFile.GetRoleAndGovernorate(Request, connStr);
            string role = userInfo.Role;
            int? governorateId = userInfo.GovernorateID;

            string statsQuery;

            if (role == "Full Admin")
            {
                // الفول أدمن: إحصائيات كاملة لجميع الحالات
                statsQuery = @"
        SELECT 
    COUNT(*) AS TotalDevices,
    SUM(CASE WHEN DeviceStatusID = 1 THEN 1 ELSE 0 END) AS Working,
    SUM(CASE WHEN DeviceStatusID = 2 THEN 1 ELSE 0 END) AS NotWorking,
    SUM(CASE WHEN DeviceStatusID = 3 THEN 1 ELSE 0 END) AS Maintenance,
    SUM(CASE WHEN DeviceStatusID = 4 THEN 1 ELSE 0 END) AS Missing,
    SUM(CASE WHEN IsDistributed = 0 THEN 1 ELSE 0 END) AS [NotDistributed],
    SUM(CASE WHEN IsDistributed = 1 THEN 1 ELSE 0 END) AS [Distributed]
FROM Devices
    ";
            }
            else
            {
                // المستخدم العادي: الأجهزة حسب محافظته، تصنيف الموزعة وغير الموزعة وفق الجدول
                statsQuery = @"
        SELECT 
            COUNT(*) AS TotalDevices,
            SUM(CASE WHEN DeviceStatusID = 1 THEN 1 ELSE 0 END) AS Working,
            SUM(CASE WHEN DeviceStatusID = 2 THEN 1 ELSE 0 END) AS NotWorking,
            SUM(CASE WHEN DeviceStatusID = 3 THEN 1 ELSE 0 END) AS Maintenance,
            SUM(CASE WHEN DeviceStatusID = 4 THEN 1 ELSE 0 END) AS Missing,
            SUM(CASE WHEN IsDistributed = 1 AND IsActiveSH = 0 THEN 1 ELSE 0 END) AS [InactiveDistributed],
            SUM(CASE WHEN IsDistributed = 1 AND IsActiveSH = 1 THEN 1 ELSE 0 END) AS [ActiveDistributed]
        FROM Devices
        WHERE GovernorateID = @GovernorateID AND IsDistributed = 1
    ";
            }

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(statsQuery, con))
            {
                if (role != "Full Admin" && governorateId.HasValue)
                    cmd.Parameters.AddWithValue("@GovernorateID", governorateId.Value);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalDevices.Text = reader["TotalDevices"].ToString();
                        lblWorkingCount.Text = reader["Working"].ToString();
                        lblNotWorkingCount.Text = reader["NotWorking"].ToString();
                        lblMaintenanceCount.Text = reader["Maintenance"].ToString();
                        lblMissingCount.Text = reader["Missing"].ToString();

                        litStatusWorking.Text = reader["Working"].ToString();
                        litStatusNotWorking.Text = reader["NotWorking"].ToString();
                        litStatusMaintenance.Text = reader["Maintenance"].ToString();
                        litStatusMissing.Text = reader["Missing"].ToString();

                        // عرض إحصائيات الموزعة وغير الموزعة لكل من الفول أدمن والمستخدم العادي
                        lblDistributedCount.Text = reader["Distributed"].ToString();
                        lblNotDistributedCount.Text = reader["NotDistributed"].ToString();
                        pnlDistributedStats.Visible = true;

                        // عرض الأجهزة الموزعة فقط للفول أدمن
                        
                    }
                }
            }

            // أنواع الأجهزة حسب المحافظة للمستخدم العادي
            string typesQuery = @"
        SELECT DT.DeviceTypeName, COUNT(*) AS Count 
        FROM Devices D 
        JOIN DevicessType DT ON D.DeviceTypeID = DT.DeviceTypeID
    ";

            if (role != "Full Admin")
                typesQuery += " WHERE D.GovernorateID = @GovernorateID AND IsDistributed = 1";

            typesQuery += " GROUP BY DT.DeviceTypeName";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(typesQuery, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (role != "Full Admin" && governorateId.HasValue)
                    cmd.Parameters.AddWithValue("@GovernorateID", governorateId.Value);

                DataTable dt = new DataTable();
                da.Fill(dt);
                deviceTypesContainer.InnerHtml = "";
                foreach (DataRow row in dt.Rows)
                {
                    deviceTypesContainer.InnerHtml += $@"
            <div class='type-item'>
                <span class='type-name'>{row["DeviceTypeName"]}</span>
                <span class='type-count'>{row["Count"]}</span>
            </div>";
                }
            }

        }

        private void LoadDevices()
        {
            var userInfo = classFile.GetRoleAndGovernorate(Request, connStr);
            string role = userInfo.Role;
            int? governorateId = userInfo.GovernorateID;


            string query = @"
        SELECT D.DeviceID, D.DeviceNumber, D.DeviceUUID, DT.DeviceTypeName, DF.DeviceFormName,
               DS.StatusName, D.ReceiverName, D.CreatedAt, D.IsDistributed, D.IsActiveSH
        FROM Devices D
        JOIN DevicessType DT ON D.DeviceTypeID = DT.DeviceTypeID
        JOIN DeviceForm DF ON D.DeviceFormID = DF.DeviceFormID
        JOIN DeviceStatus DS ON D.DeviceStatusID = DS.DeviceStatusID
        JOIN Governorates G ON D.GovernorateID = G.ID
    ";

            if (role != "Full Admin" && governorateId.HasValue)
                query += " WHERE D.GovernorateID = @GovernorateID";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (role != "Full Admin" && governorateId.HasValue)
                    cmd.Parameters.AddWithValue("@GovernorateID", governorateId.Value);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (role == "Full Admin")
                {
                    rptDevices.DataSource = new DataView(dt) { RowFilter = "IsDistributed = 0 AND IsActiveSH = 0" };
                    rptDevices.DataBind();

                    rptDevicesDistributed.DataSource = new DataView(dt) { RowFilter = "IsDistributed = 1" };
                    rptDevicesDistributed.DataBind();
                }
                else
                {
                    // الأجهزة غير الموزعة للمستخدم العادي
                    rptDevices.DataSource = new DataView(dt) { RowFilter = "IsDistributed = 1 AND IsActiveSH = 0" };
                    rptDevices.DataBind();
                   
                    // الأجهزة الموزعة للمستخدم العادي (لن يستطيع تعديلها)
                    rptDevicesDistributed.DataSource = new DataView(dt) { RowFilter = "IsDistributed = 1 AND IsActiveSH = 1" };
                    rptDevicesDistributed.DataBind();
                }
            }
        }
        protected void rptDevices_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HyperLink hlEdit = (HyperLink)e.Item.FindControl("hlEdit");
                if (hlEdit != null)
                {
                    if (CurrentUserRole == "Full Admin")
                    {
                        // المسؤول الكامل يمكنه تعديل
                        DataRowView drv = (DataRowView)e.Item.DataItem;
                        hlEdit.Text = "<i class='fas fa-edit'></i> ed.";
                        hlEdit.NavigateUrl = "edpage.aspx?DeviceUUID=" + drv["DeviceUUID"];
                        hlEdit.Enabled = true;
                    }
                    else
                    {
                        // أي مستخدم آخر: تعطيل الرابط، إظهار نص فقط
                        DataRowView drv = (DataRowView)e.Item.DataItem;
                        hlEdit.Text = "<i class='fas fa-edit'></i> ed.";
                        hlEdit.NavigateUrl = "edpage.aspx?DeviceUUID=" + drv["DeviceUUID"];
                        hlEdit.Enabled = true;
                    }
                }
            }
        }
        protected void rptDevicesDistributed_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HyperLink hlEditDistributed = (HyperLink)e.Item.FindControl("hlEditDistributed");
                if (hlEditDistributed != null)
                {
                    if (CurrentUserRole == "Full Admin")
                    {
                        DataRowView drv = (DataRowView)e.Item.DataItem;
                        hlEditDistributed.Text = "<i class='fas fa-edit'></i> ed.";
                        hlEditDistributed.NavigateUrl = "edpage.aspx?DeviceUUID=" + drv["DeviceUUID"];
                        hlEditDistributed.Enabled = true;
                    }
                    else
                    {
                        DataRowView drv = (DataRowView)e.Item.DataItem;
                        hlEditDistributed.Text = "<i class='fas fa-edit'></i> ed.";
                        hlEditDistributed.NavigateUrl = "edpage.aspx?DeviceUUID=" + drv["DeviceUUID"];
                        hlEditDistributed.Enabled = true;
                    }
                }
            }
        }




    }
}
