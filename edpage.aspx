<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="edpage.aspx.cs" Inherits="testing.edpage" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html lang="ar" dir="rtl">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>تعديل بيانات الجهاز</title>
  <link rel="stylesheet" href="cssFile/device-multi.css" />
  <link rel="stylesheet" href="/fontawesome-free-6.7.2-web/css/all.min.css" />
  <link rel="stylesheet" href="cssFile/style-system.css">
  <script src="https://unpkg.com/html5-qrcode" type="text/javascript"></script>
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/all.min.css" />
  <link rel="stylesheet" href="cssFile/sidebar.css" />
</head>
<body>
    <div class="container">
        <uc:Sidebar ID="Sidebar1" runat="server" />
        <main class="main-content">
            <header><h1>تعديل بيانات الجهاز</h1></header>
            <form id="form1" runat="server" enctype="multipart/form-data">

                <div class="form-grid">
                    <div class="form-group">
                        <label>رقم الجهاز</label>
                        <asp:TextBox ID="txtid" runat="server" ReadOnly="true" />
                    </div>

                    <div class="form-group">
                        <label>شكل الجهاز</label>
                        <asp:DropDownList ID="DropDownList1" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>نوع الجهاز</label>
                        <asp:DropDownList ID="typedevice" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>المنظومة</label>
                        <asp:DropDownList ID="systemType" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>المحافظة</label>
                        <asp:DropDownList ID="ddlGovernorates" runat="server" ClientIDMode="Static" />
                    </div>

                    <div class="form-group">
                        <label>المديرية</label>
                        <select id="ddlDirectorates" name="ddlDirectorates">
                            <option value="0">-- اختر المديرية --</option>
                        </select>
                    </div>

                    <div class="form-group">
                        <label>حالة الجهاز</label>
                        <asp:DropDownList ID="deviceStatus" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>اسم المستلم</label>
                        <asp:TextBox ID="batchReceiver" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>رقم الهاتف</label>
                        <asp:TextBox ID="phone" runat="server" TextMode="Phone" MaxLength="15" />
                    </div>

                    <div class="form-group">
                        <label>رقم المستند</label>
                        <asp:TextBox ID="docNumber" runat="server" />
                    </div>

                    <div class="form-group">
                        <label>تاريخ المستند</label>
                        <asp:TextBox ID="docDate" runat="server" TextMode="Date" />
                    </div>

                    <div class="form-group">
                        <label>ملاحظات</label>
                        <asp:TextBox ID="notes" runat="server" TextMode="MultiLine" Rows="3" />
                    </div>

                    <div class="form-group">
                        <label>إرفاق مستند أو صورة</label>
                        <asp:FileUpload ID="documentUpload" runat="server" accept=".pdf,.jpg,.jpeg,.png" />
                    </div>
                </div>

                <asp:Button ID="saveButton" runat="server" CssClass="submit-btn" Text="حفظ التعديلات" OnClick="saveButton_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="message-box"></asp:Label>
                <asp:Literal ID="litJsonData" runat="server" Mode="PassThrough" />

            </form>
        </main>
    </div>
    <script src="jsFile/sidebar.js"></script>
    <script>
        document.getElementById("ddlGovernorates").addEventListener("change", function () {
            let govId = this.value;
            let ddlDir = document.getElementById("ddlDirectorates");

            // إعادة تعيين القيم
            ddlDir.innerHTML = '<option value="0">-- اختر المديرية --</option>';

            if (!govId || govId === "0") return;

            allDirectorates.forEach(d => {
                if (d.GovernorateID === govId) {
                    const option = document.createElement("option");
                    option.value = d.ID;
                    option.textContent = d.Name;
                    ddlDir.appendChild(option);
                }
            });
        });
    </script>
</body>
</html>
