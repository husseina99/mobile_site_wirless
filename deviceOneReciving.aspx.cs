using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class deviceOneReciving : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "ManageDevicesSingle";
        }

        private readonly string connStr = classFile.GetConnectionString();
        classFile validator = new classFile();

        protected void Page_Load(object sender, EventArgs e)
        {
            bool isSessionValid = Session["Username"] != null;
            HttpCookie userCookie = Request.Cookies["UserLogin"];
            bool isCookieValid = userCookie != null && !string.IsNullOrEmpty(userCookie.Value);

            if (!isSessionValid || !isCookieValid)
            {
                Response.Redirect("login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadGovernorates();
                LoadDirectoratesJson();
                LoadDevices();

                string role = SafeDecrypt(userCookie["RoleName"]);
                string department = SafeDecrypt(userCookie["DirectorateName"]);
                string governorate = SafeDecrypt(userCookie["GovernorateName"]);

                if (role != "Full Admin")
                {
                    // تحديد المحافظة تلقائيًا
                    ListItem govItem = ddlGovernorates.Items.FindByText(governorate);
                    if (govItem != null)
                    {
                        ddlGovernorates.ClearSelection();
                        govItem.Selected = true;
                    }
                    ddlGovernorates.Enabled = false;

                    // تحميل المديريات حسب المحافظة
                    LoadDirectoratesByGovernorate(int.Parse(ddlGovernorates.SelectedValue));
                    // تحديد المديرية تلقائيًا لـ HtmlSelect
                    foreach (ListItem item in ddlDirectorates.Items)
                    {
                        if (item.Text == department)
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                    ddlDirectorates.Disabled = true; // منع التغيير
                    hfDirectorateID.Value = ddlDirectorates.Value;

                }
            }
            txtDocumentDate.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");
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

        private void LoadGovernorates()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT ID, Name FROM Governorates", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                ddlGovernorates.Items.Clear();
                ddlGovernorates.Items.Add(new ListItem("-- اختر المحافظة --", "0"));

                while (reader.Read())
                {
                    ddlGovernorates.Items.Add(new ListItem(reader["Name"].ToString(), reader["ID"].ToString()));
                }
            }
        }

        private void LoadDirectoratesJson()
        {
            var directorates = new List<object>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT ID, Name, GovernorateID FROM Directorates", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    directorates.Add(new
                    {
                        ID = reader["ID"].ToString(),
                        Name = reader["Name"].ToString(),
                        GovernorateID = reader["GovernorateID"].ToString()
                    });
                }
            }

            JavaScriptSerializer js = new JavaScriptSerializer();
            string json = js.Serialize(directorates);
            litJsonData.Text = $"<script>var allDirectorates = {json};</script>";
        }

        private void LoadDirectoratesByGovernorate(int governorateId)
        {
            ddlDirectorates.Items.Clear();
            ddlDirectorates.Items.Add(new ListItem("-- اختر المديرية --", "0"));

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT ID, Name FROM Directorates WHERE GovernorateID=@GovID", con);
                cmd.Parameters.AddWithValue("@GovID", governorateId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ddlDirectorates.Items.Add(new ListItem(reader["Name"].ToString(), reader["ID"].ToString()));
                }
            }
        }

        private void LoadDevices()
        {
            var userInfo = classFile.GetRoleAndGovernorate(Request, connStr);
            string role = userInfo.Role;
            int? governorateId = userInfo.GovernorateID;

            string query = @"
   SELECT 
        D.DeviceID, 
        D.DeviceNumber, 
        D.DeviceTypeID,
        D.DeviceFormID,
        D.DirectorateID,
        D.GovernorateID,
        DT.DeviceTypeName AS [اسم نوع الجهاز], 
        DF.DeviceFormName AS [اسم النموذج], 
        DIR.Name AS DirectorateName,
        G.Name AS GovernorateName,
        D.ReceiverName, 
        D.PhoneNumber, 
        DS.StatusName AS [حالة الجهاز], 
        D.Notes,
        D.IsActiveSH
   FROM Devices D
   JOIN DevicessType DT ON D.DeviceTypeID = DT.DeviceTypeID
   JOIN DeviceForm DF ON D.DeviceFormID = DF.DeviceFormID
   JOIN DeviceStatus DS ON D.DeviceStatusID = DS.DeviceStatusID
   JOIN Directorates DIR ON D.DirectorateID = DIR.ID
   JOIN Governorates G ON D.GovernorateID = G.ID
   WHERE 1=1
";

            if (role == "Full Admin")
                query += " AND D.IsDistributed = 0 AND D.IsActiveSH = 0";
            else if (governorateId.HasValue)
                query += " AND D.IsDistributed = 1 AND D.GovernorateID = @GovernorateID";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
            {
                if (role != "Full Admin" && governorateId.HasValue)
                    cmd.Parameters.AddWithValue("@GovernorateID", governorateId.Value);

                DataTable dt = new DataTable();
                sda.Fill(dt);
                devicesTable.DataSource = dt;
                devicesTable.DataBind();
            }
        }
        protected void devicesTable_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk = (CheckBox)e.Row.FindControl("chkSelect");
                DataRowView drv = (DataRowView)e.Row.DataItem;
                chk.Attributes["data-directorate"] = drv["DirectorateID"].ToString();
                chk.Attributes["data-type"] = drv["DeviceTypeID"].ToString();
                chk.Attributes["data-form"] = drv["DeviceFormID"].ToString();
            }
        }
        protected void btnTransfer_Click(object sender, EventArgs e)
        {
            var userInfo = classFile.GetRoleAndGovernorate(Request, connStr);
            string role = userInfo.Role;
            string dirId = Request.Form["ddlDirectorates"];

            // ✅ التحقق من اختيار المحافظة
            if (ddlGovernorates.SelectedValue == "0")
            {
                lblMessage.Text = "⚠️ يرجى اختيار محافظة صحيحة.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            int directorateID = 0;

            if (role == "Full Admin")
            {
                if (!int.TryParse(dirId, out directorateID) || directorateID == 0)
                {
                    lblMessage.Text = "⚠️ يرجى اختيار مديرية صحيحة.";
                    lblMessage.CssClass = "message-box error";
                    return;
                }
            }
            else
            {
                // أخذ القيمة من الحقل المخفي اللي تم تعيينه في Page_Load
                if (!int.TryParse(hfDirectorateID.Value, out directorateID) || directorateID == 0)
                {
                    lblMessage.Text = "⚠️ لم يتم العثور على مديرية مرتبطة بالمستخدم.";
                    lblMessage.CssClass = "message-box error";
                    return;
                }
            }


            // ✅ التحقق من اسم المستلم
            string receiver = txtReceiver.Text.Trim();
            if (string.IsNullOrEmpty(receiver))
            {
                lblMessage.Text = "⚠️ يرجى إدخال اسم المستلم.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // ✅ التحقق من رقم المستند
            string docNumber = txtDocumentNumber.Text.Trim();
            if (string.IsNullOrEmpty(docNumber))
            {
                lblMessage.Text = "⚠️ يرجى إدخال رقم المستند.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // ✅ التحقق من الهاتف (11 رقم بالضبط)
            string phone = txtPhone.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{11}$"))
            {
                lblMessage.Text = "⚠️ رقم الهاتف غير صالح. يجب أن يحتوي على 11 رقمًا بالضبط.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // ✅ التحقق من رفع الملف
            HttpPostedFile postedFile = fileUpload.PostedFile;
            if (postedFile == null || postedFile.ContentLength == 0)
            {
                lblMessage.Text = "⚠️ يرجى رفع ملف المرفق.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            string extension = System.IO.Path.GetExtension(postedFile.FileName).ToLower();
            if (extension != ".pdf" && extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                lblMessage.Text = "⚠️ يُسمح فقط برفع ملفات PDF أو صور (JPG / PNG).";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // ✅ التحقق من التاريخ
            string docDate = txtDocumentDate.Text;
            DateTime parsedDate = DateTime.MinValue;
            if (!string.IsNullOrEmpty(docDate))
            {
                if (!DateTime.TryParse(docDate, out parsedDate) || parsedDate.Date > DateTime.Today)
                {
                    lblMessage.Text = "⚠️ يرجى إدخال تاريخ مستند صالح.";
                    lblMessage.CssClass = "message-box error";
                    return;
                }
            }

            // ✅ جمع الأجهزة المحددة
            List<int> selectedDeviceIds = new List<int>();
            foreach (GridViewRow row in devicesTable.Rows)
            {
                CheckBox chk = row.FindControl("chkSelect") as CheckBox;
                if (chk != null && chk.Checked)
                    selectedDeviceIds.Add(Convert.ToInt32(devicesTable.DataKeys[row.RowIndex].Value));
            }

            if (selectedDeviceIds.Count == 0)
            {
                lblMessage.Text = "⚠️ يرجى تحديد جهاز واحد على الأقل.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // ✅ حفظ الملف المرفوع
            string uploadedFileName = null;
            string fileName = Guid.NewGuid().ToString() + extension;
            string savePath = Server.MapPath("~/Uploads/" + fileName);
            postedFile.SaveAs(savePath);
            uploadedFileName = "Uploads/" + fileName;

            int updatedCount = 0;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                foreach (int deviceId in selectedDeviceIds)
                {
                    string senderName = null;
                    using (SqlCommand getSender = new SqlCommand("SELECT ReceiverName FROM Devices WHERE DeviceID = @DeviceID", con))
                    {
                        getSender.Parameters.AddWithValue("@DeviceID", deviceId);
                        object result = getSender.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            senderName = result.ToString();
                    }

                    // ✅ تحديث الجهاز
                    SqlCommand updateCmd = new SqlCommand(@"
                UPDATE Devices
                SET GovernorateID=@GovernorateID,
                    DirectorateID=@DirectorateID,
                    ReceiverName=@ReceiverName,
                    PhoneNumber=@PhoneNumber,
                    DocumentNumber=@DocumentNumber,
                    DocumentDate=@DocumentDate,
                    Notes=@Notes,
                    IsDistributed=1,
                    IsActiveSH=@IsActiveSH,
                    CreatedAt=GETDATE()
                WHERE DeviceID=@DeviceID", con);

                    updateCmd.Parameters.AddWithValue("@GovernorateID", int.Parse(ddlGovernorates.SelectedValue));
                    updateCmd.Parameters.AddWithValue("@DirectorateID", directorateID);
                    updateCmd.Parameters.AddWithValue("@ReceiverName", receiver);
                    updateCmd.Parameters.AddWithValue("@PhoneNumber", phone);
                    updateCmd.Parameters.AddWithValue("@DocumentNumber", docNumber);
                    updateCmd.Parameters.AddWithValue("@DocumentDate", parsedDate != DateTime.MinValue ? (object)parsedDate : DBNull.Value);
                    updateCmd.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim());
                    updateCmd.Parameters.AddWithValue("@DeviceID", deviceId);
                    updateCmd.Parameters.AddWithValue("@IsActiveSH", role != "Full Admin" ? 1 : 0);

                    updateCmd.ExecuteNonQuery();

                    // ✅ تسجيل التحويل
                    SqlCommand insertTransfer = new SqlCommand(@"
                INSERT INTO DeviceTransfers (DeviceID, ReceiverName, SenderName)
                VALUES (@DeviceID, @ReceiverName, @SenderName)", con);
                    insertTransfer.Parameters.AddWithValue("@DeviceID", deviceId);
                    insertTransfer.Parameters.AddWithValue("@ReceiverName", receiver);
                    insertTransfer.Parameters.AddWithValue("@SenderName", string.IsNullOrEmpty(senderName) ? (object)DBNull.Value : senderName);
                    insertTransfer.ExecuteNonQuery();

                    // ✅ إدخال المرفق
                    if (!string.IsNullOrEmpty(uploadedFileName))
                    {
                        SqlCommand attachCmd = new SqlCommand(@"
                    INSERT INTO DeviceAttachments (DeviceID, FilePath)
                    VALUES (@DeviceID, @FilePath)", con);
                        attachCmd.Parameters.AddWithValue("@DeviceID", deviceId);
                        attachCmd.Parameters.AddWithValue("@FilePath", uploadedFileName);
                        attachCmd.ExecuteNonQuery();
                    }

                    updatedCount++;
                }
            }

            lblMessage.Text = $"✔ تم تحويل {updatedCount} جهاز بنجاح.";
            lblMessage.CssClass = "message-box success";
            LoadDevices();

            classFile cf = new classFile();
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie == null) return;

            string currentUser = SafeDecrypt(loginCookie["Username"]);
            string currentRole = SafeDecrypt(loginCookie["RoleName"]);
            string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
            string ipAddress = Request.UserHostAddress;

            string query = @"
    SELECT 
        d.Name AS DirectorateName,
        g.Name AS GovernorateName
    FROM Directorates d
    JOIN Governorates g ON d.GovernorateID = g.ID
    WHERE d.ID = @DirectorateID
";

            string selectedDirectorateID = directorateID.ToString(); // صح

            string dirName = "";
            string govName = "";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DirectorateID", selectedDirectorateID);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dirName = reader["DirectorateName"].ToString();
                            govName = reader["GovernorateName"].ToString();
                        }
                    }
                }
            }

            string description = $"تم تحويل {updatedCount} جهاز جديد الى {dirName} محافظة {govName}";

            cf.LogSystemEvent("تحويل أجهزة", currentUser, currentRole, description, connStr, directorateName, ipAddress);


        }
    }
}
