using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Image = iTextSharp.text.Image;

namespace testing
{
    public partial class serReport : BasePage
    {
        protected override string GetRequiredPermission()
        {
            return "AccessReports"; // الصلاحية المطلوبة للوصول للصفحة
        }
        private readonly string connStr = classFile.GetConnectionString();
        classFile validator = new classFile();

        private static readonly BaseColor PrimaryColor = new BaseColor(44, 62, 80);
        private static readonly BaseColor SecondaryColor = new BaseColor(52, 152, 219);
        private static readonly BaseColor LightGray = new BaseColor(240, 240, 240);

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
                return; 
            }

            if (!IsPostBack)
            {
                BindDropdowns();
                SetDefaultDates();
                litReportDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                SearchDevices(loadAll: true);
            }
        }

        private void BindDropdowns()
        {
            BindDeviceTypes();
            BindDeviceForms();
            BindSystemTypes();
            BindStatuses();
        }

        private void BindDeviceTypes()
        {
            string query = "SELECT [DeviceTypeID], [DeviceTypeName] FROM [DevicessType]";
            BindDropdown(ddlDeviceType, query, "DeviceTypeName", "DeviceTypeID");
        }

        private void BindDeviceForms()
        {
            string query = "SELECT [DeviceFormID], [DeviceFormName] FROM [DeviceForm]";
            BindDropdown(ddlDeviceForm, query, "DeviceFormName", "DeviceFormID");
        }

        private void BindSystemTypes()
        {
            string query = "SELECT [SystemTypeID], [SystemTypeName] FROM [SystemType]";
            BindDropdown(ddlSystemType, query, "SystemTypeName", "SystemTypeID");
        }

        private void BindStatuses()
        {
            string query = "SELECT [DeviceStatusID], [StatusName] FROM [DeviceStatus]";
            BindDropdown(ddlStatus, query, "StatusName", "DeviceStatusID");
        }

        private void BindDropdown(DropDownList ddl, string query, string textField, string valueField)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        ddl.DataSource = rdr;
                        ddl.DataTextField = textField;
                        ddl.DataValueField = valueField;
                        ddl.DataBind();
                        ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("الكل", ""));
                    }
                }
            }
        }

        private void SetDefaultDates()
        {
            dateFrom.Text = string.Empty;
            dateTo.Text = string.Empty;
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SearchDevices(loadAll: false);
        }

        private void SearchDevices(bool loadAll = false)
        {
            DataTable dt = SearchDevicesToDataTable(ignoreFilters: loadAll);
            gvResults.DataSource = dt;
            gvResults.DataBind();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchTerm.Text = "";
            ddlDeviceType.SelectedIndex = 0;
            ddlDeviceForm.SelectedIndex = 0;
            ddlSystemType.SelectedIndex = 0;
            ddlDistribution.SelectedIndex = 0;

            ddlStatus.SelectedIndex = 0;
            SetDefaultDates();
            SearchDevices(loadAll: true);
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            // هنا اجلب كل البيانات بغض النظر عن Paging
            DataTable dt = SearchDevicesToDataTable(ignoreFilters: false);

            if (dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('لا توجد بيانات للطباعة حسب الفلاتر الحالية');", true);
                return;
            }

            // يطبع كل الصفوف (حتى لو 60 أو 600)
            GenerateFullReportPDF(dt, "تقرير_الأجهزة.pdf");
            ScriptManager.RegisterStartupScript(this, GetType(), "print", "openPrintWindow();", true);
        }
        private DataTable GetDeviceByID(string deviceID)
        {
            string query = @"
            SELECT 
                d.DeviceID,
                dt.DeviceTypeName,
                df.DeviceFormName,
                st.SystemTypeName,
                ds.StatusName,
                g.Name AS GovernorateName,
                dir.Name AS DirectorateName,
                d.ReceiverName,
                d.PhoneNumber,
                d.DeviceNumber,
                d.DocumentNumber,
                d.DocumentDate,
                d.Notes,
                d.CreatedAt,
                d.IsActiveSH,
                d.DeviceUUID,
                (SELECT COUNT(*) FROM DeviceTransfers WHERE DeviceID = d.DeviceID) AS TransferCount,
                (SELECT MAX(TransferDate) FROM DeviceTransfers WHERE DeviceID = d.DeviceID) AS LastTransferDate
            FROM Devices d
            INNER JOIN DevicessType dt ON d.DeviceTypeID = dt.DeviceTypeID
            INNER JOIN DeviceForm df ON d.DeviceFormID = df.DeviceFormID
            INNER JOIN SystemType st ON d.SystemTypeID = st.SystemTypeID
            INNER JOIN DeviceStatus ds ON d.DeviceStatusID = ds.DeviceStatusID
            INNER JOIN Directorates dir ON d.DirectorateID = dir.ID
            INNER JOIN Governorates g ON dir.GovernorateID = g.ID
            WHERE d.DeviceID = @DeviceID";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DeviceID", deviceID);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private DataTable SearchDevicesToDataTable(bool ignoreFilters = false)
        {
            var userInfo = classFile.GetRoleAndGovernorate(Request, connStr);
            string role = userInfo.Role;
            int? governorateId = userInfo.GovernorateID;

            string query = @"
        SELECT 
            d.DeviceID,
            dt.DeviceTypeName,
            df.DeviceFormName,
            st.SystemTypeName,
            ds.StatusName,
            COALESCE(g1.Name, g2.Name) AS GovernorateName,
            dir.Name AS DirectorateName,
            d.ReceiverName,
            d.PhoneNumber,
            d.DeviceNumber,
            d.DocumentNumber,
            d.DocumentDate,
            d.Notes,
            d.CreatedAt,
            d.IsActiveSH,
            d.DeviceUUID,
            (SELECT COUNT(*) FROM DeviceTransfers WHERE DeviceID = d.DeviceID) AS TransferCount,
            (SELECT MAX(TransferDate) FROM DeviceTransfers WHERE DeviceID = d.DeviceID) AS LastTransferDate
        FROM Devices d
        INNER JOIN DevicessType dt ON d.DeviceTypeID = dt.DeviceTypeID
        INNER JOIN DeviceForm df ON d.DeviceFormID = df.DeviceFormID
        INNER JOIN SystemType st ON d.SystemTypeID = st.SystemTypeID
        INNER JOIN DeviceStatus ds ON d.DeviceStatusID = ds.DeviceStatusID
        LEFT JOIN Directorates dir ON d.DirectorateID = dir.ID
        LEFT JOIN Governorates g1 ON d.GovernorateID = g1.ID
        LEFT JOIN Governorates g2 ON dir.GovernorateID = g2.ID
        WHERE 1=1
    ";

            List<SqlParameter> parameters = new List<SqlParameter>();

            // حصر الأجهزة للمستخدم العادي حسب محافظته
            if (role != "Full Admin" && governorateId.HasValue)
            {
                query += " AND (d.GovernorateID = @GovernorateID OR dir.GovernorateID = @GovernorateID) AND d.IsActiveSH = 1";
                parameters.Add(new SqlParameter("@GovernorateID", governorateId.Value));
            }

            if (!ignoreFilters)
            {
                if (!string.IsNullOrEmpty(txtSearchTerm.Text))
                {
                    query += " AND (d.DeviceNumber LIKE @SearchTerm OR d.ReceiverName LIKE @SearchTerm OR d.Notes LIKE @SearchTerm)";
                    parameters.Add(new SqlParameter("@SearchTerm", $"%{txtSearchTerm.Text}%"));
                }

                if (!string.IsNullOrEmpty(dateFrom.Text))
                {
                    query += " AND d.DocumentDate >= @DateFrom";
                    parameters.Add(new SqlParameter("@DateFrom", DateTime.Parse(dateFrom.Text)));
                }

                if (!string.IsNullOrEmpty(dateTo.Text))
                {
                    query += " AND d.DocumentDate <= @DateTo";
                    parameters.Add(new SqlParameter("@DateTo", DateTime.Parse(dateTo.Text).AddDays(1)));
                }

                if (!string.IsNullOrEmpty(ddlDeviceType.SelectedValue))
                {
                    query += " AND d.DeviceTypeID = @DeviceTypeID";
                    parameters.Add(new SqlParameter("@DeviceTypeID", int.Parse(ddlDeviceType.SelectedValue)));
                }

                if (!string.IsNullOrEmpty(ddlDeviceForm.SelectedValue))
                {
                    query += " AND d.DeviceFormID = @DeviceFormID";
                    parameters.Add(new SqlParameter("@DeviceFormID", int.Parse(ddlDeviceForm.SelectedValue)));
                }

                if (!string.IsNullOrEmpty(ddlSystemType.SelectedValue))
                {
                    query += " AND d.SystemTypeID = @SystemTypeID";
                    parameters.Add(new SqlParameter("@SystemTypeID", int.Parse(ddlSystemType.SelectedValue)));
                }

                if (!string.IsNullOrEmpty(ddlDistribution.SelectedValue))
                {
                    query += " AND d.IsActiveSH = @IsActiveSH";
                    parameters.Add(new SqlParameter("@IsActiveSH", int.Parse(ddlDistribution.SelectedValue)));
                }

                if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                {
                    query += " AND d.DeviceStatusID = @StatusID";
                    parameters.Add(new SqlParameter("@StatusID", int.Parse(ddlStatus.SelectedValue)));
                }
            }

            query += " ORDER BY d.DeviceID DESC";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters.Count > 0)
                    cmd.Parameters.AddRange(parameters.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // إضافة عمود DistributionStatus
                if (!dt.Columns.Contains("DistributionStatus"))
                {
                    dt.Columns.Add("DistributionStatus", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        row["DistributionStatus"] = (row["IsActiveSH"] != DBNull.Value && Convert.ToInt32(row["IsActiveSH"]) == 1)
                            ? "موزع"
                            : "غير موزع";
                    }
                }

                return dt;
            }
        }
        private void GenerateFullReportPDF(DataTable dt, string fileName)
        {
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");
            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            // حجم الصفحة A4 بالعرض (Landscape)
            Document document = new Document(PageSize.A4.Rotate(), 36, 36, 120, 36);
            MemoryStream stream = new MemoryStream();

            try
            {
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                writer.PageEvent = new ReportHeaderFooter(
                    bf,
                    "تقرير الأجهزة",
                    GetCurrentUserName(),
                    PrimaryColor,    // تم تمرير اللون الأساسي
                    SecondaryColor,  // تم تمرير اللون الثانوي
                    LightGray);

                document.Open();


                // إنشاء جدول البيانات
                PdfPTable pdfTable = new PdfPTable(11);
                pdfTable.WidthPercentage = 100;
                pdfTable.SetWidths(new float[] { 0.8f, 0.8f, 2.4f, 1.2f, 0.9f, 2.2f, 0.8f, 0.8f, 0.8f, 0.8f, 0.6f });
                pdfTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                pdfTable.HeaderRows = 1;

                // إضافة عناوين الأعمدة
                string[] headers = {
                    "#", "نوع الجهاز", "شكل الجهاز", "نوع النظام", "الحالة",
                    "اسم المستلم", "المحافظة", "المديرية", "رقم التسلسلي"
                    , "التوزيع","آخر تغيير"
                };

                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, new Font(bf, 10, Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = SecondaryColor;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5;
                    cell.PaddingTop = 7;
                    pdfTable.AddCell(cell);
                }

                // إضافة البيانات
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    BaseColor rowColor = i % 2 == 0 ? BaseColor.WHITE : LightGray;

                    AddTableCell(pdfTable, (i + 1).ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["DeviceTypeName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["DeviceFormName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["SystemTypeName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["StatusName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["ReceiverName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["GovernorateName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["DirectorateName"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["DeviceNumber"].ToString(), bf, 10, rowColor);
                    AddTableCell(pdfTable, row["DistributionStatus"].ToString(), bf, 10, rowColor);

                    if (row["LastTransferDate"] != DBNull.Value)
                    {
                        AddTableCell(pdfTable, Convert.ToDateTime(row["LastTransferDate"]).ToString("yyyy-MM-dd"), bf, 10, rowColor);
                    }
                    else
                    {
                        AddTableCell(pdfTable, "-", bf, 10, rowColor);
                    }
                }

                document.Add(pdfTable);
            }
            finally
            {
                document.Close();
            }

            // إرسال الملف للتحميل
            string serial = dt.Rows.Count > 0 ? dt.Rows[0]["DeviceNumber"]?.ToString() ?? "SN-Unknown" : "SN-Unknown";
            string uniqueId = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string finalFileName = $"DeviceCard_{uniqueId}_SN-{serial}.pdf";

            classFile cf = new classFile();
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie != null)
            {
                string currentUser = SafeDecrypt(loginCookie["Username"]);
                string currentRole = SafeDecrypt(loginCookie["RoleName"]);
                string directorateName = SafeDecrypt(loginCookie["DirectorateName"]);
                string ipAddress = Request.UserHostAddress;

                string description = $"تم طباعة تقرير الأجهزة ({gvResults.Rows.Count} جهاز) بتاريخ {DateTime.Now:yyyy-MM-dd HH:mm}";

                cf.LogSystemEvent(" طباعة التقارير", currentUser, currentRole, description, connStr, directorateName, ipAddress);
            }

            DownloadPDF(stream, finalFileName);
            // بعد إنشاء PDF
          
        }

        private void GenerateDevicePDF(DataRow device, string fileName)
        {
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");
            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Document document = new Document(PageSize.A4, 30, 30, 120, 60);
            MemoryStream stream = new MemoryStream();

            try
            {
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                writer.PageEvent = new ReportHeaderFooter(
                    bf,
                    "بطاقة جهاز",
                    GetCurrentUserName(),
                    PrimaryColor,    // تم تمرير اللون الأساسي
                    SecondaryColor,  // تم تمرير اللون الثانوي
                    LightGray);

                document.Open();

                // إنشاء بطاقة الجهاز
                PdfPTable cardTable = new PdfPTable(1);
                cardTable.WidthPercentage = 90;
                cardTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                cardTable.SpacingBefore = 20;

                // إضافة عنوان البطاقة
                AddCardHeader(cardTable, "معلومات الجهاز", bf);
                AddCardItem(cardTable, "رقم الجهاز", device["DeviceNumber"].ToString(), bf);
                AddCardItem(cardTable, "نوع الجهاز", device["DeviceTypeName"].ToString(), bf);
                AddCardItem(cardTable, "شكل الجهاز", device["DeviceFormName"].ToString(), bf);
                AddCardItem(cardTable, "حالة الجهاز", device["StatusName"].ToString(), bf);
                AddCardItem(cardTable, "نوع النظام", device["SystemTypeName"].ToString(), bf);
                string distributionStatus = (Convert.ToInt32(device["IsActiveSH"]) == 1) ? "موزع" : "غير موزع";
                AddCardItem(cardTable, "التوزيع", distributionStatus, bf);

                // إضافة معلومات المستلم
                AddCardHeader(cardTable, "معلومات المستلم", bf);
                AddCardItem(cardTable, "اسم المستلم", device["ReceiverName"].ToString(), bf);
                AddCardItem(cardTable, "رقم الجوال", device["PhoneNumber"].ToString(), bf);
                AddCardItem(cardTable, "المحافظة", device["GovernorateName"].ToString(), bf);
                AddCardItem(cardTable, "المديرية", device["DirectorateName"].ToString(), bf);

                // إضافة معلومات إضافية
                AddCardHeader(cardTable, "معلومات إضافية", bf);
                AddCardItem(cardTable, "رقم الوثيقة", device["DocumentNumber"].ToString(), bf);

                if (device["DocumentDate"] != DBNull.Value)
                {
                    AddCardItem(cardTable, "تاريخ الوثيقة",
                        Convert.ToDateTime(device["DocumentDate"]).ToString("yyyy-MM-dd"), bf);
                }
                else
                {
                    AddCardItem(cardTable, "تاريخ الوثيقة", "-", bf);
                }

                AddCardItem(cardTable, "ملاحظات", device["Notes"]?.ToString() ?? "-", bf);
                AddCardItem(cardTable, "تاريخ الإضافة",
                    Convert.ToDateTime(device["CreatedAt"]).ToString("yyyy-MM-dd HH:mm"), bf);

                // إضافة رمز الاستجابة السريعة
                string qrText = $"SerialNumber :{device["DeviceNumber"]} ";
                BarcodeQRCode qrCode = new BarcodeQRCode(qrText, 120, 120, null);
                Image qrImage = qrCode.GetImage();
                qrImage.Alignment = Image.ALIGN_CENTER;

                PdfPCell qrCell = new PdfPCell(qrImage)
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Border = Rectangle.NO_BORDER,
                    PaddingTop = 20
                };
                cardTable.AddCell(qrCell);

                document.Add(cardTable);

                // إضافة التواقيع في نهاية المستند
                AddSignatures(document, bf, "صاحب الاستمارة");
            }
            finally
            {
                document.Close();
            }

            // إرسال الملف للتحميل
            string serial = device["DeviceNumber"]?.ToString() ?? "SN-Unknown";
            string uniqueId = DateTime.Now.ToString("yyyyMMdd_HHmmss"); // يمكنك استخدام Guid.NewGuid().ToString() أيضاً
            string finalFileName = $"DeviceCard_{uniqueId}_SN-{serial}.pdf";

            DownloadPDF(stream, finalFileName);
        }

        private void AddTableCell(PdfPTable table, string text, BaseFont baseFont, float fontSize, BaseColor bgColor)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, new Font(baseFont, fontSize)))
            {
                BackgroundColor = bgColor,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Padding = 5,
                PaddingTop = 7
            };
            table.AddCell(cell);
        }

        private void AddCardHeader(PdfPTable table, string title, BaseFont baseFont)
        {
            PdfPCell cell = new PdfPCell(new Phrase(title, new Font(baseFont, 14, Font.BOLD, BaseColor.WHITE)))
            {
                BackgroundColor = PrimaryColor,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 10,
                Border = Rectangle.NO_BORDER
            };
            table.AddCell(cell);
        }

        private void AddCardItem(PdfPTable table, string label, string value, BaseFont baseFont)
        {
            PdfPTable rowTable = new PdfPTable(2)
            {
                WidthPercentage = 100,
                RunDirection = PdfWriter.RUN_DIRECTION_RTL,
                SpacingBefore = 0,
                SpacingAfter = 0
            };

            // خلية التسمية
            PdfPCell labelCell = new PdfPCell(new Phrase(label, new Font(baseFont, 12, Font.BOLD)))
            {
                BackgroundColor = LightGray,
                Border = Rectangle.NO_BORDER,
                Padding = 8
            };
            rowTable.AddCell(labelCell);

            // خلية القيمة
            PdfPCell valueCell = new PdfPCell(new Phrase(value, new Font(baseFont, 12)))
            {
                Border = Rectangle.NO_BORDER,
                Padding = 8
            };
            rowTable.AddCell(valueCell);

            PdfPCell containerCell = new PdfPCell(rowTable)
            {
                Border = Rectangle.NO_BORDER,
                PaddingBottom = 5
            };
            table.AddCell(containerCell);
        }
        private void AddSignatures(Document document, BaseFont baseFont, params string[] signers)
        {
            document.Add(new Paragraph("\n\n"));

            PdfPTable signatures = new PdfPTable(signers.Length)
            {
                WidthPercentage = 100,
                RunDirection = PdfWriter.RUN_DIRECTION_RTL,
                SpacingBefore = 30
            };

            foreach (string signer in signers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(
                    $"\n\n{signer}\nالتوقيع: ________________",
                    new Font(baseFont, 12, Font.BOLD)))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Border = Rectangle.NO_BORDER,
                    PaddingTop = 20
                };
                signatures.AddCell(cell);
            }

            document.Add(signatures);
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
        protected void gvResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string deviceID = e.CommandArgument.ToString();
            classFile cf = new classFile();
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            string currentUser = loginCookie != null ? SafeDecrypt(loginCookie["Username"]) : "مستخدم النظام";
            string currentRole = loginCookie != null ? SafeDecrypt(loginCookie["RoleName"]) : "";
            string directorateName = loginCookie != null ? SafeDecrypt(loginCookie["DirectorateName"]) : "";
            string ipAddress = Request.UserHostAddress;    
            DataTable dt = GetDeviceByID(deviceID);


            if (e.CommandName == "PrintDevice")
            {
                if (dt.Rows.Count > 0)
                {
                    string description = $"تم طباعة بطاقة الجهاز رقم {dt.Rows[0]["DeviceNumber"]} ({dt.Rows[0]["ReceiverName"]})";
                    cf.LogSystemEvent("  طباعة التقارير", currentUser, currentRole, description, connStr, directorateName, ipAddress);
                    GenerateDevicePDF(dt.Rows[0], $"جهاز_{deviceID}.pdf");
                }
            }
            else if (e.CommandName == "DownloadAttachment")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"SELECT TOP 1 FilePath
                             FROM DeviceAttachments
                             WHERE DeviceID = @DeviceID 
                             ORDER BY UploadedAt DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DeviceID", deviceID);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        string filePathFromDb = result.ToString();
                        string fileNameOnly = Path.GetFileName(filePathFromDb);
                        string fullPath = Server.MapPath("~/Uploads/" + fileNameOnly);

                        
                        if (System.IO.File.Exists(fullPath))
                        {
                            string description = $"تم تنزيل مستند للجهاز رقم {dt.Rows[0]["DeviceNumber"]} ({dt.Rows[0]["ReceiverName"]}";
                            cf.LogSystemEvent(" طباعة التقارير ", currentUser, currentRole, description, connStr, directorateName, ipAddress);

                            Response.Clear();
                            Response.ContentType = MimeMapping.GetMimeMapping(fileNameOnly);
                            Response.AppendHeader("Content-Disposition", $"attachment; filename*=UTF-8''{Uri.EscapeDataString(fileNameOnly)}");
                            Response.TransmitFile(fullPath);
                            Response.End();
                        }
                        else
                        {
                            Response.Write("⚠️ الملف غير موجود في مجلد Uploads: " + fullPath);
                            Response.End();
                        }
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "noFile",
                            "alert('⚠️ لا يوجد مستند مرتبط بهذا الجهاز');", true);
                    }
                }
            }
        }
        private string GetCurrentUserName()
        {
            HttpCookie loginCookie = Request.Cookies["UserLogin"];
            if (loginCookie != null && !string.IsNullOrEmpty(loginCookie["Username"]))
            {
                try
                {
                    return validator.Decrypt(loginCookie["Username"]);
                }
                catch
                {
                    return "مستخدم النظام";
                }
            }
            return "مستخدم النظام";
        }
        private void DownloadPDF(MemoryStream stream, string fileName)
        {
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", $"attachment;filename={fileName}");
            Response.BinaryWrite(stream.ToArray());
            Response.End();
        }
    }
}