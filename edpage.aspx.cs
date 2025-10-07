using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

namespace testing
{
    public partial class edpage : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "ViewDashboard"; // الصلاحية المطلوبة للوصول للصفحة
        }


        private readonly string connStr = classFile.GetConnectionString();
        classFile validator = new classFile();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Request.Cookies["UserLogin"] == null)
            {
                Response.Redirect("login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            string deviceUUID = Request.QueryString["DeviceUUID"];
            if (string.IsNullOrEmpty(deviceUUID) || !IsValidDeviceUUID(deviceUUID))
            {
                Response.Redirect("dashboard.aspx");
                return;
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

                if (!string.IsNullOrEmpty(deviceUUID))
                {
                    LoadDeviceData(deviceUUID);
                }
            }
        }

        private bool IsValidDeviceUUID(string deviceUUID)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT COUNT(*) FROM Devices WHERE DeviceUUID = @DeviceUUID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DeviceUUID", deviceUUID);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private void LoadDeviceData(string deviceUUID)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT TOP 1 DeviceID, DeviceTypeID, DeviceFormID, SystemTypeID,
                        DeviceStatusID, GovernorateID, DirectorateID, DeviceNumber, 
                        ReceiverName, PhoneNumber, DocumentNumber, DocumentDate, Notes
                        FROM Devices
                        WHERE DeviceUUID = @DeviceUUID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DeviceUUID", deviceUUID);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    int deviceId = 0;
                    string dirId = "0";

                    if (reader.Read())
                    {
                        deviceId = reader["DeviceID"] != DBNull.Value ? Convert.ToInt32(reader["DeviceID"]) : 0;

                        txtid.Text = reader["DeviceNumber"] != DBNull.Value ? reader["DeviceNumber"].ToString() : "";
                        DropDownList1.SelectedValue = reader["DeviceFormID"] != DBNull.Value ? reader["DeviceFormID"].ToString() : "";
                        typedevice.SelectedValue = reader["DeviceTypeID"] != DBNull.Value ? reader["DeviceTypeID"].ToString() : "";
                        systemType.SelectedValue = reader["SystemTypeID"] != DBNull.Value ? reader["SystemTypeID"].ToString() : "";
                        ddlGovernorates.SelectedValue = reader["GovernorateID"] != DBNull.Value ? reader["GovernorateID"].ToString() : "0";
                        dirId = reader["DirectorateID"] != DBNull.Value ? reader["DirectorateID"].ToString() : "0";
                        deviceStatus.SelectedValue = reader["DeviceStatusID"] != DBNull.Value ? reader["DeviceStatusID"].ToString() : "";
                        batchReceiver.Text = reader["ReceiverName"] != DBNull.Value ? reader["ReceiverName"].ToString() : "";
                        phone.Text = reader["PhoneNumber"] != DBNull.Value ? reader["PhoneNumber"].ToString() : "";
                        docNumber.Text = reader["DocumentNumber"] != DBNull.Value ? reader["DocumentNumber"].ToString() : "";
                        docDate.Text = reader["DocumentDate"] != DBNull.Value ? Convert.ToDateTime(reader["DocumentDate"]).ToString("yyyy-MM-dd") : "";
                        notes.Text = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "";
                    }
                    reader.Close();

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "setDir", $@"
                        window.addEventListener('load', function() {{
                            var gov = document.getElementById('ddlGovernorates');
                            gov.dispatchEvent(new Event('change'));

                            // انتظر لحد ما يتم تعبئة المديريات من الدالة
                            setTimeout(function() {{
                                var ddlDir = document.getElementById('ddlDirectorates');
                                ddlDir.value = '{dirId}';
                            }}, 300);
                        }});
                    ", true);



                    // قراءة المرفقات المرتبطة بالجهاز
                    string attachmentsQuery = @"SELECT TOP 1 AttachmentID, FilePath, UploadedAt
                            FROM DeviceAttachments
                            WHERE DeviceID = @DeviceID
                            ORDER BY UploadedAt DESC"; // ترتيب حسب الأحدث أولاً

                    using (SqlCommand attachCmd = new SqlCommand(attachmentsQuery, conn))
                    {
                        attachCmd.Parameters.AddWithValue("@DeviceID", deviceId);
                        SqlDataReader attachReader = attachCmd.ExecuteReader();

                        documentUpload.Controls.Clear(); // PlaceHolder منفصل لعرض الملفات

                        if (attachReader.Read()) // بما أننا اخترنا TOP 1 لن يكون هناك أكثر من سجل
                        {
                            string filePath = attachReader["FilePath"] != DBNull.Value ? attachReader["FilePath"].ToString() : "";
                            if (!string.IsNullOrEmpty(filePath))
                            {
                                string fileName = Path.GetFileName(filePath);

                                HyperLink link = new HyperLink();
                                link.Text = fileName + " - المستند الخاص باسم " + batchReceiver.Text;

                                // إذا FilePath مخزن كاسم الملف فقط، نحول إلى مسار كامل نسبي للمستخدم
                                link.NavigateUrl = ResolveUrl("~/Uploads/" + fileName);
                                link.Target = "_blank";
                                documentUpload.Controls.Add(link);
                                documentUpload.Controls.Add(new LiteralControl("<br />"));
                            }

                        }
                        attachReader.Close();
                    }

                }
            }
        }

        protected void saveButton_Click(object sender, EventArgs e)
        {
            string deviceUUID = Request.QueryString["DeviceUUID"];
            if (string.IsNullOrEmpty(deviceUUID))
            {
                lblMessage.Text = "لا يمكن تعديل الجهاز بدون معرف UUID.";
                lblMessage.CssClass = "message-box error";
                return;
            }
            string updatedType = typedevice.SelectedItem?.Text ?? "";
            string updatedForm = DropDownList1.SelectedItem?.Text ?? "";
            string updatedGov = ddlGovernorates.SelectedItem?.Text ?? "";
            string updatedDir = Request.Form["ddlDirectorates"] ?? "";


            using (SqlConnection conn = new SqlConnection(connStr))
            {
                List<string> updates = new List<string>();
                SqlCommand cmd = new SqlCommand();

                

                if (!string.IsNullOrEmpty(typedevice.SelectedValue))
                {
                    updates.Add("DeviceTypeID=@TypeID");
                    cmd.Parameters.AddWithValue("@TypeID", typedevice.SelectedValue);
                }
                if (!string.IsNullOrEmpty(DropDownList1.SelectedValue))
                {
                    updates.Add("DeviceFormID=@FormID");
                    cmd.Parameters.AddWithValue("@FormID", DropDownList1.SelectedValue);
                }
                if (!string.IsNullOrEmpty(systemType.SelectedValue))
                {
                    updates.Add("SystemTypeID=@SystemID");
                    cmd.Parameters.AddWithValue("@SystemID", systemType.SelectedValue);
                }
                if (!string.IsNullOrEmpty(deviceStatus.SelectedValue))
                {
                    updates.Add("DeviceStatusID=@StatusID");
                    cmd.Parameters.AddWithValue("@StatusID", deviceStatus.SelectedValue);
                }
                if (!string.IsNullOrEmpty(ddlGovernorates.SelectedValue) && ddlGovernorates.SelectedValue != "0")
                {
                    updates.Add("GovernorateID=@GovID");
                    cmd.Parameters.AddWithValue("@GovID", ddlGovernorates.SelectedValue);
                }
                if (!string.IsNullOrEmpty(Request.Form["ddlDirectorates"]))
                {
                    updates.Add("DirectorateID=@DirID");
                    cmd.Parameters.AddWithValue("@DirID", Request.Form["ddlDirectorates"]);
                }
                if (!string.IsNullOrEmpty(txtid.Text))
                {
                    updates.Add("DeviceNumber=@DevNum");
                    cmd.Parameters.AddWithValue("@DevNum", txtid.Text);
                }
                if (!string.IsNullOrEmpty(batchReceiver.Text))
                {
                    updates.Add("ReceiverName=@Receiver");
                    cmd.Parameters.AddWithValue("@Receiver", batchReceiver.Text);
                }
                if (!string.IsNullOrEmpty(phone.Text))
                {
                    updates.Add("PhoneNumber=@Phone");
                    cmd.Parameters.AddWithValue("@Phone", phone.Text);
                }
                if (!string.IsNullOrEmpty(docNumber.Text))
                {
                    updates.Add("DocumentNumber=@DocNum");
                    cmd.Parameters.AddWithValue("@DocNum", docNumber.Text);
                }
                if (!string.IsNullOrEmpty(docDate.Text))
                {
                    updates.Add("DocumentDate=@DocDate");
                    cmd.Parameters.AddWithValue("@DocDate", Convert.ToDateTime(docDate.Text));
                }
                if (!string.IsNullOrEmpty(notes.Text))
                {
                    updates.Add("Notes=@Notes");
                    cmd.Parameters.AddWithValue("@Notes", notes.Text);
                }

                if (updates.Count == 0)
                {
                    lblMessage.Text = "لم يتم تعديل أي بيانات.";
                    lblMessage.CssClass = "message-box info";
                    return;
                }

                string updateQuery = $"UPDATE Devices SET {string.Join(", ", updates)} WHERE DeviceUUID=@DeviceUUID";
                cmd.Parameters.AddWithValue("@DeviceUUID", deviceUUID);
                cmd.CommandText = updateQuery;
                cmd.Connection = conn;

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "تم تعديل البيانات بنجاح.";
            lblMessage.CssClass = "message-box success";

            string updatedDirName = "";
            if (!string.IsNullOrEmpty(Request.Form["ddlDirectorates"]))
            {
                int dirId;
                if (int.TryParse(Request.Form["ddlDirectorates"], out dirId))
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand("SELECT Name FROM Directorates WHERE ID = @ID", con))
                    {
                        cmd.Parameters.AddWithValue("@ID", dirId);
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            updatedDirName = result.ToString();
                    }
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

                string description = $"تم تعديل بيانات الجهاز {txtid.Text} (نوع: {updatedType}, شكل: {updatedForm}) في محافظة {updatedGov}، مديرية {updatedDirName}";

                cf.LogSystemEvent("تعديل جهاز", currentUser, currentRole, description, connStr, directorateName, ipAddress);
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

        private void BindDeviceForms()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DeviceFormID, DeviceFormName FROM DeviceForm", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                DropDownList1.DataSource = rdr;
                DropDownList1.DataTextField = "DeviceFormName";
                DropDownList1.DataValueField = "DeviceFormID";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, new ListItem("اختر شكل الجهاز", ""));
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

        private void LoadDeviceTypes()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DeviceTypeID, DeviceTypeName FROM DevicessType", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                typedevice.DataSource = rdr;
                typedevice.DataTextField = "DeviceTypeName";
                typedevice.DataValueField = "DeviceTypeID";
                typedevice.DataBind();
                typedevice.Items.Insert(0, new ListItem("اختر نوع الجهاز", ""));

            }
        }
    }
}
