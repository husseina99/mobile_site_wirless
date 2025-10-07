<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="deviceMultReciving.aspx.cs" Inherits="testing.deviceMultReciving" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html lang="ar" dir="rtl">
<head runat="server">
   <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>استلام دفعة أجهزة</title>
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
        <header>
          <h1>استلام دفعة أجهزة</h1>
        </header>
  <form id="form1" runat="server" enctype="multipart/form-data">

        <div class="form-group">
          <label>أنواع الأجهزة والعدد</label>
          <div id="device_types_wrapper" class="device-type-container" runat="server"></div>
          <button type="button" id="addDeviceBtn" class="add-btn">➕ إضافة جهاز</button>
        </div>
      <br />
        <div class="form-group">
          <label>📦 مجموع الأجهزة:</label>
          <asp:TextBox ID="totalDevices" runat="server" ReadOnly="true" CssClass="readonly-input" />
        </div>


       <div class="form-grid"> 

        <div class="form-group">
            <label for="deviceForm">شكل الجهاز</label>
            <asp:DropDownList ID="deviceForm" runat="server" >
              <asp:ListItem Value="" Text="اختر شكل الجهاز" />
            </asp:DropDownList>
        </div>

          <div class="form-group">
        <label for="systemType">المنظومة</label>
        <asp:DropDownList ID="systemType" runat="server">
          <asp:ListItem Value="" Text="اختر المنظومة" />
        </asp:DropDownList>
      </div>

          <div class="form-group">
            <label for="ddlGovernorates">المحافظة</label>
                <asp:DropDownList ID="ddlGovernorates" runat="server" ClientIDMode="Static">
              <asp:ListItem Value="0" Text="-- اختر المحافظة --" />
            </asp:DropDownList>
          </div>

          <div class="form-group">
            <label for="ddlDirectorates">المديرية</label>
             <select id="ddlDirectorates" name="ddlDirectorates">
                  <option value="0">-- اختر المديرية --</option>
              </select>
          </div>

          <div class="form-group">
            <label for="deviceStatus">حالة الجهاز</label>
            <asp:DropDownList ID="deviceStatus" runat="server">
              <asp:ListItem Value="" Text="اختر حالة الجهاز" />
            </asp:DropDownList>
          </div>

          <div class="form-group">
            <label for="batchReceiver">اسم المستلم من الدائرة</label>
            <asp:TextBox ID="batchReceiver" runat="server" />
          </div>

          <div class="form-group">
            <label for="phone">رقم الهاتف</label>
            <asp:TextBox ID="phone" runat="server" TextMode="Phone" MaxLength="11"
                ValidationExpression="^\d{11}$"
                ErrorMessage="يرجى إدخال رقم هاتف مكون من 10 أرقام فقط."
                Display="Dynamic" />
          </div>

          <div class="form-group">
            <label>رقم المستند:</label>
            <asp:TextBox ID="docNumber" runat="server" />
          </div>

          <div class="form-group">
            <label>تاريخ المستند:</label>
            <asp:TextBox ID="docDate" runat="server" TextMode="Date" Attributes-Max='<%# DateTime.Now.ToString("yyyy-MM-dd") %>'/>
          </div>

          <div class="form-group">
            <label for="notes">📝 ملاحظات:</label>
            <asp:TextBox ID="notes" runat="server" TextMode="MultiLine" Rows="1" />
          </div>

          <div class="form-group">
            <label for="documentUpload">📎 إرفاق مستند أو صورة:</label>
            <asp:FileUpload ID="documentUpload" runat="server" accept=".pdf,.jpg,.jpeg,.png" />
          </div>

           </div>
           <asp:Button ID="saveButton" runat="server" CssClass="submit-btn" Text="💾 حفظ البيانات" OnClick="saveButton_Click" OnClientClick="return saveDevicesToHidden();"/>
           <asp:Label ID="lblMessage" runat="server" CssClass="message-box"></asp:Label>
          <asp:Literal ID="litJsonData" runat="server" Mode="PassThrough" />
      <asp:HiddenField ID="hdnDevicesData" runat="server" />

        </form>

          </main>
        </div>

    <script src="jsFile/sidebar.js"></script>
    <%--<script src="jsFile/device-multi.js"></script>--%>
    <script>
        const hdnDevices = '<%= hdnDevicesData.ClientID %>';
        document.getElementById("ddlGovernorates").addEventListener("change", function () {
            let govId = this.value; let ddlDir = document.getElementById("ddlDirectorates");
            // إعادة تعيين القيم 
            ddlDir.innerHTML = '<option value="0">-- اختر المديرية --</option>';
            if (!govId || govId === "0") return;
            allDirectorates.forEach(d =>
            {
                if (d.GovernorateID === govId)
                {
                    const option = document.createElement("option");
                    option.value = d.ID; option.textContent = d.Name; ddlDir.appendChild(option);
                }
            });
        });

        document.addEventListener('DOMContentLoaded', function () {
            const addDeviceBtn = document.getElementById('addDeviceBtn');
            const deviceTypesWrapper = document.getElementById("device_types_wrapper");
            const totalDevicesInput = document.getElementById("totalDevices");
            let deviceGroupCounter = 0;

            function createDeviceGroup(groupId, d = null) {
                const deviceTypeGroup = document.createElement('div');
                deviceTypeGroup.classList.add('device-type-group');
                deviceTypeGroup.dataset.groupId = groupId;

                const headerRow = document.createElement('div');
                headerRow.classList.add('device-header-row');

                const deviceSelect = document.createElement('select');
                deviceSelect.name = `deviceType_${groupId}`;
                deviceSelect.classList.add('form-control');
                deviceSelect.innerHTML = `
            <option value="">اختر نوع الجهاز</option>
            <option value="1">سيبورا</option>
            <option value="2">تترا</option>
            <option value="3">موترلا</option>
        `;
                if (d) deviceSelect.value = d.type || "";
                headerRow.appendChild(deviceSelect);

                const quantityInput = document.createElement('input');
                quantityInput.type = 'number';
                quantityInput.name = `quantity_${groupId}`;
                quantityInput.placeholder = 'العدد';
                quantityInput.min = '1';
                quantityInput.classList.add('form-control');
                quantityInput.style.width = '100px';
                if (d) quantityInput.value = d.qty || "";
                headerRow.appendChild(quantityInput);

                const removeBtn = document.createElement('button');
                removeBtn.type = 'button';
                removeBtn.textContent = 'حذف';
                removeBtn.classList.add('remove-btn');
                removeBtn.addEventListener('click', function () {
                    deviceTypesWrapper.removeChild(deviceTypeGroup);
                    updateTotalDevices();
                });
                headerRow.appendChild(removeBtn);

                deviceTypeGroup.appendChild(headerRow);

                const serialsContainer = document.createElement('div');
                serialsContainer.classList.add('serials-container');
                serialsContainer.id = `serials-${groupId}`;
                serialsContainer.style.display = 'none';
                deviceTypeGroup.appendChild(serialsContainer);

                deviceTypesWrapper.appendChild(deviceTypeGroup);

                if (d && d.qty > 0) {
                    fillSerials(groupId, d.qty, d.serials);
                }

                quantityInput.addEventListener('input', function () {
                    const qty = parseInt(this.value) || 0;
                    fillSerials(groupId, qty);
                    updateTotalDevices();
                });
            }

            function fillSerials(groupId, qty, serials = []) {
                const serialsContainer = document.getElementById(`serials-${groupId}`);
                serialsContainer.innerHTML = '';
                serialsContainer.style.display = qty > 0 ? 'block' : 'none';

                if (qty > 0) {
                    const serialsTitle = document.createElement('p');
                    serialsTitle.textContent = 'الأرقام التسلسلية للأجهزة:';
                    serialsTitle.classList.add('serials-title');
                    serialsContainer.appendChild(serialsTitle);

                    const serialInputsContainer = document.createElement('div');
                    serialInputsContainer.classList.add('serial-inputs');

                    for (let i = 0; i < qty; i++) {
                        const serialInput = document.createElement('input');
                        serialInput.type = 'text';
                        serialInput.placeholder = ` الرقم التسلسلي ${i + 1}`;
                        serialInput.name = `serial_${groupId}_${i + 1}`;
                        serialInput.classList.add('serial-input');
                        serialInput.value = serials[i] || "";

                        // خذ الباركود الأول فقط (مثلاً طول 16 حرف)
                        serialInput.addEventListener('input', function () {
                            let rawValue = this.value;
                            this.value = rawValue.slice(0, 15); // عدل الرقم حسب طول الباركود الفعلي
                        });

                        // الانتقال للحقل التالي تلقائيًا بعد الضغط على Enter
                        serialInput.addEventListener('keydown', function (e) {
                            if (e.key === "Enter") {
                                e.preventDefault();
                                const inputs = Array.from(serialInputsContainer.querySelectorAll('.serial-input'));
                                const currentIndex = inputs.indexOf(this);
                                if (currentIndex + 1 < inputs.length) {
                                    inputs[currentIndex + 1].focus();
                                }
                            }
                        });

                        serialInputsContainer.appendChild(serialInput);
                    }

                    serialsContainer.appendChild(serialInputsContainer);
                }
            }

            function updateTotalDevices() {
                let total = 0;
                const quantityInputs = deviceTypesWrapper.querySelectorAll('input[type="number"]');
                quantityInputs.forEach(input => {
                    total += parseInt(input.value) || 0;
                });
                totalDevicesInput.value = total;
            }

            addDeviceBtn.addEventListener('click', function () {
                deviceGroupCounter++;
                createDeviceGroup(deviceGroupCounter);
            });

            window.restoreDevices = function (devices) {
                deviceTypesWrapper.innerHTML = "";
                deviceGroupCounter = 0;
                devices.forEach(d => {
                    deviceGroupCounter++;
                    createDeviceGroup(deviceGroupCounter, d);
                });
                updateTotalDevices();
            };

            if (window._devicesFromServer && Array.isArray(window._devicesFromServer)) {
                window.restoreDevices(window._devicesFromServer);
            }

            const hdnDevices = document.getElementById('<%= hdnDevicesData.ClientID %>');
            window.saveDevicesToHidden = function () {
                let devices = [];
                document.querySelectorAll(".device-type-group").forEach(group => {
                    let type = group.querySelector("select").value;
                    let qty = group.querySelector("input[type='number']").value;
                    let serials = [];
                    group.querySelectorAll(".serial-input").forEach(input => {
                        serials.push(input.value);
                    });
                    devices.push({ type, qty, serials });
                });
                hdnDevices.value = JSON.stringify(devices);
                return true;
            };
        });

    </script>
</body>
</html>
