<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="deviceOneReciving.aspx.cs" Inherits="testing.deviceOneReciving" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="ar" dir="rtl">
<head runat="server">
    <meta charset="UTF-8" />
    <title>توزيع الأجهزة</title>
    <link rel="stylesheet" href="cssFile/device-single.css" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/css/all.min.css" />
    <link rel="stylesheet" href="cssFile/style-system.css" />
    <script src="https://unpkg.com/html5-qrcode" type="text/javascript"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/all.min.css" />
    <link rel="stylesheet" href="cssFile/sidebar.css" />
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <div class="container">
            <uc:Sidebar ID="Sidebar1" runat="server" />

            <main class="main-content">
                <header>
                    <h1><i class="fas fa-laptop"></i> توزيع الأجهزة</h1>
                </header>
                <asp:Label ID="lblMessage" runat="server" CssClass="message-box" />

                <!-- النموذج -->
                <div class="form-group">
                    <!-- المحافظة -->
                    <div class="form-field">
                        <label for="ddlGovernorate"><i class="fas fa-map-marker-alt"></i> المحافظة:</label>
                        <asp:DropDownList ID="ddlGovernorates" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                            <asp:ListItem Text="-- اختر المحافظة --" Value="0" />
                        </asp:DropDownList>
                    </div>
                    <!-- المديرية -->
                    <div class="form-field">
                        <label for="ddlDirectorate"><i class="fas fa-building"></i> المديرية:</label>
                       <select id="ddlDirectorates" name="ddlDirectorates" class="form-control" runat="server">
                            <option value="0">-- اختر المديرية --</option>
                        </select>
                    </div>
                                
                    <!-- اسم المستلم -->
                    <div class="form-field">
                        <label for="txtReceiver"><i class="fas fa-user"></i> اسم المستلم:</label>
                        <asp:TextBox ID="txtReceiver" runat="server" CssClass="form-control" onkeyup="updateInfoPanel()" />
                    </div>

                    <!-- رقم الهاتف -->
                    <div class="form-field">
                        <label for="txtPhone"><i class="fas fa-phone"></i> رقم الهاتف:</label>
                        <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" MaxLength="11" CssClass="form-control"
                            ValidationExpression="^\d{11}$"
                            ErrorMessage="يرجى إدخال رقم هاتف مكون من 10 أرقام فقط."
                            Display="Dynamic" />
                    </div>

                    <!-- رقم المستند -->
                    <div class="form-field">
                        <label for="txtDocumentNumber"><i class="fas fa-file-alt"></i> رقم المستند:</label>
                        <asp:TextBox ID="txtDocumentNumber" runat="server" CssClass="form-control" />
                    </div>

                    <!-- تاريخ المستند -->
                    <div class="form-field">
                        <label for="txtDocumentDate"><i class="fas fa-calendar"></i> تاريخ المستند:</label>
                        <asp:TextBox ID="txtDocumentDate" runat="server" CssClass="form-control" TextMode="Date" TeAttributes-Max='<%# DateTime.Now.ToString("yyyy-MM-dd") %>'/>
                        
                    </div>
                    

                    <!-- رفع مرفق -->
                    <div class="form-field">
                        <label for="fileUpload"><i class="fas fa-paperclip"></i> إرفاق مستند:</label>
                        <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control" />
                    </div>

                    <!-- ملاحظات -->
                    <div class="form-field">
                        <label for="txtNotes"><i class="fas fa-sticky-note"></i> ملاحظات:</label>
                        <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control" />
                    </div>
                </div>
                
                <!-- زر التحويل -->
                <div class="form-field full-width">
                    <asp:Button ID="transferBtn" runat="server" Text="📤 تحويل الأجهزة المحددة" OnClick="btnTransfer_Click" />
                </div>
                
               <div id="infoPanel">
                    <h3><i class="fas fa-info-circle"></i> معلومات التحويل</h3>
                    <div class="info-row">
                        <span class="info-label">اسم المستلم:</span>
                        <span id="infoReceiver" class="info-value">غير محدد</span>
                    </div>
                    <div class="info-row">
                        <span class="info-label">عدد الأجهزة المحددة:</span>
                        <span id="infoDeviceCount" class="info-value">0</span>
                    </div>
                    <div class="info-row">
                        <span class="info-label">المديرية:</span>
                        <span id="infoDirectorate" class="info-value">غير محددة</span>
                    </div>
                    <div id="transferSummary" class="transfer-summary">
                        <i class="fas fa-check-circle"></i> جاهز لتحويل <span id="summaryCount">0</span> جهاز إلى <span id="summaryReceiver">المستلم</span>
                    </div>
                </div>

                <!-- 📝 البحث -->
                <div class="search-container">
                    <input type="text" id="searchInput" placeholder="🔍 ابحث عن جهاز باسم، رقم، سيرال..." />
                </div>
               
                <!-- 🔍 جدول عرض الأجهزة -->
                <div class="grid-header">
                    <h3><i class="fas fa-table"></i> الأجهزة المتاحة</h3>
                    <div class="grid-info">
                        <span>إجمالي الأجهزة: <span id="totalDevices">0</span></span>
                        <span>الأجهزة المحددة: <span id="selectedDevices">0</span></span>
                    </div>
                </div>
                <asp:GridView ID="devicesTable" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None" 
                    OnRowDataBound="devicesTable_RowDataBound" DataKeyNames="DeviceID">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <input type="checkbox" id="chkAll" onclick="toggleSelectAll(this)" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" CssClass="device-check" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="DeviceNumber" HeaderText="رقم السيريال" />
                        <asp:BoundField DataField="اسم نوع الجهاز" HeaderText="نوع الجهاز" />
                        <asp:BoundField DataField="اسم النموذج" HeaderText="شكل الجهاز" />
                        <asp:BoundField DataField="ReceiverName" HeaderText="اسم المستلم" />
                        <asp:BoundField DataField="PhoneNumber" HeaderText="رقم الهاتف" />
                        <asp:BoundField DataField="حالة الجهاز" HeaderText="الحالة" />
                        <asp:BoundField DataField="GovernorateName" HeaderText="المحافظة" />
                        <asp:TemplateField HeaderText="التوزيع">
                        <ItemTemplate>
                            <%# Convert.ToBoolean(Eval("IsActiveSH")) ? "موزع" : "غير موزع" %>
                        </ItemTemplate>
</asp:TemplateField>

                    </Columns>
                </asp:GridView>
                 <asp:Literal ID="litJsonData" runat="server" Mode="PassThrough" />
                 <asp:HiddenField ID="hfDirectorateID" runat="server" />
            </main>
        </div>
    </form>
    <script>
        var ttxtReceiver = '<%= txtReceiver.ClientID %>';
    </script>
    <script src="jsFile/sidebar.js"></script>
    <script src="jsFile/device-singl.js"></script>
    <script>
        


        function updateRowHighlight(checkbox) {
            const row = checkbox.closest('tr');
            if (checkbox.checked) {
                row.classList.add('selected-row');
            } else {
                row.classList.remove('selected-row');
            }
        }

        function updateInfoPanel() {
            const checkboxes = document.querySelectorAll('.device-check input[type="checkbox"]:checked');
            const count = checkboxes.length;
            const receiverName = document.getElementById(ttxtReceiver).value || 'غير محدد';
            const directorate = document.getElementById("ddlDirectorates");
            const directorateText = directorate.options[directorate.selectedIndex].text;

            document.getElementById('infoDeviceCount').textContent = count;
            document.getElementById('selectedDevices').textContent = count;
            document.getElementById('infoReceiver').textContent = receiverName;
            document.getElementById('infoDirectorate').textContent = directorateText;

            if (count > 0 || receiverName !== 'غير محدد') {
                document.getElementById('infoPanel').style.display = 'block';
                document.getElementById('summaryCount').textContent = count;
                document.getElementById('summaryReceiver').textContent = receiverName;
                document.getElementById('transferSummary').style.display = 'block';
            } else {
                document.getElementById('infoPanel').style.display = 'none';
                document.getElementById('transferSummary').style.display = 'none';
            }
        }

        function toggleSelectAll(masterCheckbox) {
            const allChecks = document.querySelectorAll('.device-check input[type="checkbox"]');
            allChecks.forEach(chk => {
                chk.checked = masterCheckbox.checked;
                updateRowHighlight(chk);
            });
            updateInfoPanel();
        }

        document.addEventListener('DOMContentLoaded', function () {
            updateInfoPanel();
            updateTotalDevices();

            // ربط الحدث لجميع خانات التحديد داخل GridView
            document.querySelectorAll('.device-check input[type="checkbox"]').forEach(chk => {
                chk.addEventListener('change', function () {
                    updateRowHighlight(this);
                    updateInfoPanel();
                });
            });

            document.getElementById("ddlDirectorates").addEventListener("change", updateInfoPanel);
        });

        function updateTotalDevices() {
            const devices = document.querySelectorAll('.device-check input[type="checkbox"]');
            document.getElementById('totalDevices').textContent = devices.length;
        }

        function searchDevices(e) {
            e.preventDefault();
            const searchTerm = document.getElementById('searchInput').value.toLowerCase();
            const rows = document.querySelectorAll('#devicesTable tbody tr');

            let visibleCount = 0;

            rows.forEach(row => {
                const cells = row.querySelectorAll('td');
                let found = false;

                cells.forEach(cell => {
                    if (cell.textContent.toLowerCase().includes(searchTerm)) {
                        found = true;
                    }
                });

                if (found) {
                    row.style.display = '';
                    visibleCount++;
                } else {
                    row.style.display = 'none';
                }
            });

            document.getElementById('totalDevices').textContent = visibleCount;
        }


        document.addEventListener('DOMContentLoaded', function () {
            document.getElementById('searchInput').addEventListener('input', searchDevices);
        });

        function searchDevices() {
            const searchTerm = document.getElementById('searchInput').value.toLowerCase();
            const rows = document.querySelectorAll('#devicesTable tr');

            let visibleCount = 0;

            rows.forEach((row, index) => {
                // تخطى رأس الجدول (الصف الأول)
                if (index === 0) return;

                const cells = row.querySelectorAll('td');
                let found = false;

                cells.forEach(cell => {
                    if (cell.textContent.toLowerCase().includes(searchTerm)) {
                        found = true;
                    }
                });

                if (found) {
                    row.style.display = '';
                    visibleCount++;
                } else {
                    row.style.display = 'none';
                }
            });

            document.getElementById('totalDevices').textContent = visibleCount;
        }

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