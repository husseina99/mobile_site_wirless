using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class deviceMultReciving : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "ManageDevicesGroup"; // الصلاحية المطلوبة للوصول للصفحة
        }
        protected HtmlGenericControl device_types_wrapper;

        private string connStr = classFile.GetConnectionString();
        classFile validator = new classFile();

        [Serializable]
        public class DeviceType
        {
            public int DeviceTypeID { get; set; }
            public string DeviceTypeName { get; set; }
        }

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
                docDate.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");
                BindDeviceForms();
                BindSystemTypes();
                BindDeviceStatus();
                LoadGovernorates();
                LoadDirectoratesJson();
                LoadDeviceTypes();
            }
            if (IsPostBack && !string.IsNullOrEmpty(hdnDevicesData.Value))
            {
                // خزّن البيانات القادمة من الهيدن في متغيّر جلوبال فقط
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "devicesFromServer",
                    $"window._devicesFromServer = {hdnDevicesData.Value};",
                    true
                );
            }

        }

        private void LoadDeviceTypes()
        {
            ViewState["DeviceTypes"] = GetDeviceTypes();
        }

        private List<DeviceType> GetDeviceTypes()
        {
            List<DeviceType> deviceTypes = new List<DeviceType>();
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DeviceTypeID, DeviceTypeName FROM DevicessType", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    deviceTypes.Add(new DeviceType
                    {
                        DeviceTypeID = rdr.GetInt32(0),
                        DeviceTypeName = rdr.GetString(1)
                    });
                }
            }
            return deviceTypes;
        }

        private void BindDeviceForms()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DeviceFormID, DeviceFormName FROM DeviceForm", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                deviceForm.DataSource = rdr;
                deviceForm.DataTextField = "DeviceFormName";
                deviceForm.DataValueField = "DeviceFormID";
                deviceForm.DataBind();
                deviceForm.Items.Insert(0, new ListItem("اختر شكل الجهاز", ""));
            }
        }
        private void BindSystemTypes()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT SystemTypeID, SystemTypeName FROM SystemType", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                systemType.DataSource = rdr;
                systemType.DataTextField = "SystemTypeName";
                systemType.DataValueField = "SystemTypeID";
                systemType.DataBind();
                systemType.Items.Insert(0, new ListItem("اختر المنظومة", ""));
            }
        }
        private void BindDeviceStatus()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DeviceStatusID, StatusName FROM DeviceStatus", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                deviceStatus.DataSource = rdr;
                deviceStatus.DataTextField = "StatusName";
                deviceStatus.DataValueField = "DeviceStatusID";
                deviceStatus.DataBind();
                deviceStatus.Items.Insert(0, new ListItem("اختر حالة الجهاز", ""));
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
        protected void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hdnDevicesData.Value))
            {
                lblMessage.Text = "⚠️ لم يتم إدخال أي بيانات أجهزة";
                lblMessage.CssClass = "message-box error";
                return;
            }

            List<Devices> devices = new JavaScriptSerializer().Deserialize<List<Devices>>(hdnDevicesData.Value);

            try
            {
                SaveDevices();

                classFile cf = new classFile();
                HttpCookie loginCookie = Request.Cookies["UserLogin"];
                if (loginCookie == null) return;
                int totalDevicesSaved = devices.Sum(d => d.Serials?.Count ?? d.Qty); // إذا كانت هناك سيريالات
                string currentUser = SafeDecrypt(loginCookie["Username"]);
                string currentRole = SafeDecrypt(loginCookie["RoleName"]);
                string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
                string ipAddress = Request.UserHostAddress;
                string description = $"تم إضافة {totalDevicesSaved} جهاز جديد للنظام ";


                cf.LogSystemEvent("إضافة أجهزة", currentUser, currentRole, description, connStr, directorateName, ipAddress);

            }
            catch (Exception ex)
            {
                lblMessage.Text = "حدث خطأ أثناء حفظ البيانات: " + ex.Message;
                lblMessage.CssClass = "message-box error";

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
        private void SaveDevices()
        {
            List<Device> devices = new List<Device>();
            int groupCounter = 1;
            string dirId = Request.Form["ddlDirectorates"];
            int deviceFormID, systemTypeID, deviceStatusID, governorateID, directorateID;
            string uploadedFileName = null;

            if (!int.TryParse(deviceForm.SelectedValue, out deviceFormID) ||
                !int.TryParse(systemType.SelectedValue, out systemTypeID) ||
                !int.TryParse(deviceStatus.SelectedValue, out deviceStatusID) ||
                !int.TryParse(ddlGovernorates.SelectedValue, out governorateID))
            {
                lblMessage.Text = "الرجاء التأكد من صحة القيم المختارة";
                lblMessage.CssClass = "message-box error";
                return;
            }

            if (string.IsNullOrEmpty(dirId) || dirId == "0")
            {
                lblMessage.Text = "الرجاء التأكد من صحة القيم المختارة";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // ✅ معالجة وتحويل directorateID + جلب الاسم
            if (!int.TryParse(dirId, out directorateID))
            {
                lblMessage.Text = "معرّف المديرية غير صالح.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            string phoneNumber = phone.Text.Trim();

            if (string.IsNullOrEmpty(phoneNumber))
            {
                lblMessage.Text = "يرجى إدخال رقم الهاتف.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            // تحقق أن رقم الهاتف يحتوي فقط على أرقام (+ يمكن تعديل النمط حسب المطلوب)
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
            {
                lblMessage.Text = "رقم الهاتف غير صالح. يجب أن يحتوي على 7 إلى 15 رقم ويمكن أن يبدأ بـ +.";
                lblMessage.CssClass = "message-box error";
                return;
            }

            string dirName = GetNameById("Directorates", dirId);

            while (true)
            {
                string deviceType = Request.Form[$"deviceType_{groupCounter}"];
                string quantity = Request.Form[$"quantity_{groupCounter}"];
                if (string.IsNullOrEmpty(deviceType) || string.IsNullOrEmpty(quantity))
                    break;

                int deviceTypeID;
                if (!int.TryParse(deviceType, out deviceTypeID) || !DeviceTypeExists(deviceTypeID))
                {
                    lblMessage.Text = $"نوع الجهاز غير صالح أو غير موجود للمجموعة {groupCounter}";
                    lblMessage.CssClass = "message-box error";
                    return;
                }

                int qty;
                if (!int.TryParse(quantity, out qty) || qty <= 0)
                {
                    lblMessage.Text = $"الكمية غير صالحة للمجموعة {groupCounter}";
                    lblMessage.CssClass = "message-box error";
                    return;
                }


                if (documentUpload.HasFile)
                {
                    string fileExtension = Path.GetExtension(documentUpload.FileName).ToLower();
                    string[] allowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        lblMessage.Text = "الملف المرفق يجب أن يكون PDF أو صورة (JPG, JPEG, PNG)";
                        lblMessage.CssClass = "message-box error";
                        return;
                    }

                    if (documentUpload.PostedFile.ContentLength > 10 * 1024 * 1024)
                    {
                        lblMessage.Text = "الملف المرفق أكبر من 10 ميغابايت";
                        lblMessage.CssClass = "message-box error";
                        return;
                    }

                    string newFileName = Guid.NewGuid().ToString() + fileExtension;
                    string folderPath = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
                    string savePath = Path.Combine(folderPath, newFileName);
                    documentUpload.SaveAs(savePath);

                    uploadedFileName = newFileName;
                }


                for (int i = 1; i <= qty; i++)
                {
                    string serial = Request.Form[$"serial_{groupCounter}_{i}"];
                    if (!string.IsNullOrEmpty(serial))
                    {
                        DateTime docDateValue;
                        if (!DateTime.TryParse(docDate.Text, out docDateValue))
                        {
                            lblMessage.Text = "تاريخ المستند غير صالح";
                            lblMessage.CssClass = "message-box error";
                            return;
                        }

                        devices.Add(new Device
                        {
                            DeviceTypeID = deviceTypeID,
                            DeviceFormID = deviceFormID,
                            SystemTypeID = systemTypeID,
                            DeviceStatusID = deviceStatusID,
                            GovernorateID = governorateID,
                            DirectorateID = directorateID,
                            DeviceNumber = serial,
                            ReceiverName = batchReceiver.Text,
                            PhoneNumber = phone.Text,
                            DocumentNumber = docNumber.Text,
                            DocumentDate = docDateValue,
                            Notes = notes.Text,
                        });
                    }
                }

                groupCounter++;
            }

            if (devices.Count == 0)
            {
                lblMessage.Text = "لم يتم إدخال أي أجهزة صالحة للحفظ";
                lblMessage.CssClass = "message-box error";
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    foreach (Device device in devices)
                    {
                        // حفظ الجهاز بدون ImagePath
                        SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Devices 
                    (DeviceTypeID, DeviceFormID, SystemTypeID, DeviceStatusID, 
                     GovernorateID, DirectorateID, DeviceNumber, ReceiverName, 
                     PhoneNumber, DocumentNumber, DocumentDate, Notes)
                    VALUES 
                    (@TypeID, @FormID, @SystemID, @StatusID, 
                     @GovID, @DirID, @DevNum, @Receiver, 
                     @Phone, @DocNum, @DocDate, @Notes);
                    SELECT SCOPE_IDENTITY();", con, transaction);

                        cmd.Parameters.AddWithValue("@TypeID", device.DeviceTypeID);
                        cmd.Parameters.AddWithValue("@FormID", device.DeviceFormID);
                        cmd.Parameters.AddWithValue("@SystemID", device.SystemTypeID);
                        cmd.Parameters.AddWithValue("@StatusID", device.DeviceStatusID);
                        cmd.Parameters.AddWithValue("@GovID", device.GovernorateID);
                        cmd.Parameters.AddWithValue("@DirID", device.DirectorateID);
                        cmd.Parameters.AddWithValue("@DevNum", device.DeviceNumber);
                        cmd.Parameters.AddWithValue("@Receiver", (object)device.ReceiverName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Phone", (object)device.PhoneNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DocNum", (object)device.DocumentNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DocDate", device.DocumentDate);
                        cmd.Parameters.AddWithValue("@Notes", (object)device.Notes ?? DBNull.Value);

                        // تنفيذ والحصول على الـ DeviceID الجديد
                        int insertedDeviceID = Convert.ToInt32(cmd.ExecuteScalar());

                        // إذا هناك مرفق محفوظ مسبقًا، احفظه في جدول DeviceAttachments مع DeviceID
                        if (!string.IsNullOrEmpty(uploadedFileName))
                        {
                            SqlCommand attachCmd = new SqlCommand(@"
                        INSERT INTO DeviceAttachments (DeviceID, FilePath)
                        VALUES (@DeviceID, @FilePath)", con, transaction);

                            attachCmd.Parameters.AddWithValue("@DeviceID", insertedDeviceID);
                            attachCmd.Parameters.AddWithValue("@FilePath", uploadedFileName);
                            attachCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    lblMessage.Text = $"تم حفظ {devices.Count} جهاز بنجاح";
                    lblMessage.CssClass = "message-box success";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lblMessage.Text = "حدث خطأ أثناء حفظ البيانات: " + ex.Message;
                    lblMessage.CssClass = "message-box error";
                }
            }
        }
        private bool DeviceTypeExists(int deviceTypeID)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM DevicessType WHERE DeviceTypeID = @DeviceTypeID", con);
                cmd.Parameters.AddWithValue("@DeviceTypeID", deviceTypeID);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private string GetNameById(string table, string id)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand($"SELECT Name FROM {table} WHERE ID = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteScalar()?.ToString() ?? "";
            }
        }
    }

    public class Device
    {
        public int DeviceTypeID { get; set; }
        public int DeviceFormID { get; set; }
        public int SystemTypeID { get; set; }
        public int DeviceStatusID { get; set; }
        public int GovernorateID { get; set; }
        public int DirectorateID { get; set; }
        public string DeviceNumber { get; set; }
        public string ReceiverName { get; set; }
        public string PhoneNumber { get; set; }
        public string DocumentNumber { get; set; }
        public DateTime DocumentDate { get; set; }
        public string Notes { get; set; }

    }

    public class DeviceType
    {
        public int DeviceTypeID { get; set; }
        public string DeviceTypeName { get; set; }
    }

    public class Devices
    {
        public string Type { get; set; }
        public int Qty { get; set; }
        public List<string> Serials { get; set; }
    }


}