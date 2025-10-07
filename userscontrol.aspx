<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="userscontrol.aspx.cs" Inherits="testing.userscontrol" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" dir="rtl">
<head runat="server">
    <title>نظام إدارة المستخدمين</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/css/all.min.css" />
    <link rel="stylesheet" href="cssFile/style-system.css" />
    <link rel="stylesheet" href="cssFile/settings.css" />
    <link href="cssFile/style-system.css" rel="stylesheet" />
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
                         <div class="card-header">
                             <h1><i class="fas fa-user-cog"></i> ادارة المستخدمين</h1>
                         </div>
                    </header>

            <form id="form1" runat="server">
             <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
              
            <div class="card">
               
               <div class="card-body">
                    <!-- العمود الأول -->
                    <div class="form-column">
                        <!-- قسم معلومات الحساب -->
                        <div class="form-section">
                            <h2 class="section-title">
                                <i class="fas fa-user-circle"></i>
                                <span>معلومات الحساب</span>
                            </h2>
                            
                            <div class="form-grid">
                                <div class="form-group">
                                    <asp:Label ID="lblUsername" runat="server" Text="اسم المستخدم" CssClass="form-label required" AssociatedControlID="txtUsername">
                                        <i class="fas fa-user"></i>
                                    </asp:Label>
                                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="أدخل اسم المستخدم" />
                                </div>
                                
                                <div class="form-group">
                                    <asp:Label ID="lblRole" runat="server" Text="الدور" CssClass="form-label required" AssociatedControlID="ddlRoles">
                                        <i class="fas fa-user-tag"></i>
                                    </asp:Label>
                                    <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="-- اختر دور المستخدم --" Value="0" Selected="True" />
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        
                        <!-- قسم كلمة المرور -->
                        <div class="form-section">
                            <h2 class="section-title">
                                <i class="fas fa-lock"></i>
                                <span>كلمة المرور</span>
                            </h2>
                            
                            <div class="form-grid">
                                <div class="form-group">
                                    <asp:Label ID="lblPassword" runat="server" Text="كلمة المرور" CssClass="form-label required" AssociatedControlID="txtPassword">
                                        <i class="fas fa-key"></i>
                                    </asp:Label>
                                    <div class="password-container">
                                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" 
                                            placeholder="أدخل كلمة مرور قوية" oninput="checkPasswordStrength()" />
                                        <span class="password-toggle" onclick="togglePassword('txtPassword')">
                                            <i class="fas fa-eye"></i>
                                        </span>
                                    </div>
                                    
                                    <div class="password-strength">
                                        <div class="strength-meter" id="passwordStrength"></div>
                                    </div>
                                    
                                    <div class="strength-labels">
                                        <span class="strength-label">ضعيفة</span>
                                        <span class="strength-label">متوسطة</span>
                                        <span class="strength-label">جيدة</span>
                                        <span class="strength-label">قوية</span>
                                    </div>
                                </div>
                                
                                <div class="form-group">
                                    <label for="txtConfirmPassword" class="form-label required">
                                        <i class="fas fa-key"></i>
                                        تأكيد كلمة المرور
                                    </label>
                                    <div class="password-container">
                                        <input type="password" id="txtConfirmPassword" class="form-control" 
                                            placeholder="أعد إدخال كلمة المرور" oninput="checkPasswordMatch()" />
                                        <span class="password-toggle" onclick="togglePassword('txtConfirmPassword')">
                                            <i class="fas fa-eye"></i>
                                        </span>
                                    </div>
                                    <div class="password-match invalid" id="passwordMatch">كلمتا المرور غير متطابقتين</div>
                                </div>
                            </div>

                        </div>

                    </div>
                    
                    <!-- العمود الثاني -->
                    <div class="form-column">
                        <!-- قسم الموقع الجغرافي -->
                        <div class="form-section">
                            <h2 class="section-title">
                                <i class="fas fa-map-marker-alt"></i>
                                <span>الموقع الجغرافي</span>
                            </h2>
                            
                            <div class="form-grid">
                                <div class="form-group">
                                    <asp:Label ID="lblGovernorate" runat="server" Text="المحافظة" CssClass="form-label required" AssociatedControlID="ddlGovernorates">
                                        <i class="fas fa-globe"></i>
                                    </asp:Label>
                                    <asp:DropDownList ID="ddlGovernorates" runat="server" CssClass="form-select" ClientIDMode="Static">
                                        <asp:ListItem Text="-- اختر المحافظة --" Value="0" Selected="True" />
                                    </asp:DropDownList>
                                </div>
                                
                                <div class="form-group">
                                    <label for="ddlDirectorates">المديرية:</label>
                                    <select id="ddlDirectorates" name="ddlDirectorates" class="form-control">
                                        <option value="0">-- اختر المديرية --</option>
                                            <asp:Literal ID="litDirectoratesOptions" runat="server" />
                                    </select>
                                </div>
                            </div>
                        </div>
                        
                        <!-- قسم الصلاحيات -->
                        <div class="form-section">
                            <h2 class="section-title">
                                <i class="fas fa-shield-alt"></i>
                                <span>الصلاحيات</span>
                            </h2>
                            
                            <div class="form-group">
                                <asp:Label ID="lblPermission" runat="server" Text="مستويات الصلاحية" CssClass="form-label required">
                                    <i class="fas fa-user-shield"></i>
                                </asp:Label>
                                <asp:ListBox ID="lstPermissionLevels" runat="server" SelectionMode="Multiple" 
                                    CssClass="form-listbox form-control" Rows="5" onchange="updatePermissionsTable()">
                                </asp:ListBox>
                            </div>
                            
                            <!-- جدول الصلاحيات المختارة -->
                            <div class="permissions-container">
                                <div class="permissions-title">
                                    <i class="fas fa-list-check"></i>
                                    الصلاحيات المختارة
                                </div>
                                
                                <table class="permissions-table">
                                    <thead>
                                        <tr>
                                            <th>اسم الصلاحية</th>
                                            <th>الإجراء</th>
                                        </tr>
                                    </thead>
                                    <tbody id="selectedPermissionsBody">
                                        <tr id="emptyPermissionsRow">
                                            <td colspan="2" style="text-align: center; color: var(--text-light); padding: 20px;">
                                                لم يتم اختيار أي صلاحيات بعد
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                    
                    <!-- الأزرار والرسائل -->
                  
                    
                   
                </div>

                  <div class="btn-container">
                      <asp:Button ID="btnCreateUser" runat="server" Text=" تعــــــــــــــديل البيانــــــــــــــات" 
                          CssClass="btn btn-primary" OnClick="btnUpdateUser_Click"
                          OnClientClick="return validateForm();" />
                      <asp:Button ID="btnCancel" runat="server" Text="الــــــــــــــغــــــــــــــاء" 
                          CssClass="btn btn-secondary" OnClick="btnCancel_Click"/>
                    </div>
                
            </div>
                <asp:Label ID="lblMessage" runat="server" CssClass="message" />
                <asp:Literal ID="litJsonData" runat="server" Mode="PassThrough" />
    
   </form>
      </main>
  
  </div>
    
    <script src="jsFile/sidebar.js"></script>
    <script>
        // وظيفة تبديل إظهار/إخفاء كلمة المرور
        document.getElementById("ddlGovernorates").addEventListener("change", updateDirectorates);

        function updateDirectorates() {
            const govId = this.value;
            const dirSelect = document.getElementById("ddlDirectorates");

            if (govId === "0") return;

            allDirectorates.forEach(d => {
                if (d.GovernorateID === govId) {
                    const option = document.createElement("option");
                    option.value = d.ID;
                    option.textContent = d.Name;
                    dirSelect.appendChild(option);
                }
            });
        }

        function togglePassword(inputId) {
            const input = document.getElementById(inputId);
            const icon = input.parentNode.querySelector('.password-toggle i');

            if (input.type === 'password') {
                input.type = 'text';
                icon.classList.replace('fa-eye', 'fa-eye-slash');
            } else {
                input.type = 'password';
                icon.classList.replace('fa-eye-slash', 'fa-eye');
            }
        }

        // تحقق من قوة كلمة المرور
        function checkPasswordStrength() {
            const password = document.getElementById('txtPassword').value;
            const strengthMeter = document.getElementById('passwordStrength');
            let strength = 0;

            // متطلبات كلمة المرور
            const hasLength = password.length >= 8;
            const hasUppercase = /[A-Z]/.test(password);
            const hasNumber = /[0-9]/.test(password);
            const hasSpecial = /[!@#$%^&*]/.test(password);

            // حساب القوة
            if (hasLength) strength += 25;
            if (hasUppercase) strength += 25;
            if (hasNumber) strength += 25;
            if (hasSpecial) strength += 25;

            // تحديث شريط القوة
            strengthMeter.style.width = strength + '%';

            // تحديث اللون حسب القوة
            if (strength < 50) {
                strengthMeter.style.backgroundColor = '#e74c3c';
            } else if (strength < 75) {
                strengthMeter.style.backgroundColor = '#f39c12';
            } else {
                strengthMeter.style.backgroundColor = '#27ae60';
            }
        }

        // تحقق من تطابق كلمتي المرور
        function checkPasswordMatch() {
            const password = document.getElementById('txtPassword').value;
            const confirmPassword = document.getElementById('txtConfirmPassword').value;
            const matchElement = document.getElementById('passwordMatch');

            if (confirmPassword === '') {
                matchElement.style.display = 'none';
                return;
            }

            if (password === confirmPassword) {
                matchElement.textContent = 'كلمتا المرور متطابقتان';
                matchElement.style.color = "green";
                matchElement.classList.remove('invalid');
                matchElement.classList.add('valid');
            } else {
                matchElement.textContent = 'كلمتا المرور غير متطابقتين';
                matchElement.style.color = "red";
                matchElement.classList.remove('valid');
                matchElement.classList.add('invalid');
            }

            matchElement.style.display = 'block';
        }

        // التحقق من النموذج قبل الإرسال
        function validateForm() {
            const password = document.getElementById('txtPassword').value;
            const confirmPassword = document.getElementById('txtConfirmPassword').value;

            if (password !== confirmPassword) {
                alert('كلمتا المرور غير متطابقتين! يرجى التأكد من تطابقهما.');
                return false;
            }

            return true;
        }

        // تحديث جدول الصلاحيات المختارة
        function updatePermissionsTable() {
            const listBox = document.getElementById('<%= lstPermissionLevels.ClientID %>');
            const tableBody = document.getElementById('selectedPermissionsBody');
            const emptyRow = document.getElementById('emptyPermissionsRow');

            // إزالة الصف الفارغ إذا كان موجوداً
            if (emptyRow) {
                tableBody.removeChild(emptyRow);
            }

            // مسح الجدول الحالي
            tableBody.innerHTML = '';

            // إضافة الصلاحيات المختارة
            let hasSelection = false;
            for (let i = 0; i < listBox.options.length; i++) {
                if (listBox.options[i].selected) {
                    hasSelection = true;
                    const row = document.createElement('tr');

                    const cell1 = document.createElement('td');
                    cell1.textContent = listBox.options[i].text;

                    const cell2 = document.createElement('td');
                    const removeBtn = document.createElement('button');
                    removeBtn.className = 'action-btn';
                    removeBtn.innerHTML = '<i class="fas fa-times"></i> إزالة';
                    removeBtn.onclick = function () {
                        listBox.options[i].selected = false;
                        updatePermissionsTable();
                        return false;
                    };

                    cell2.appendChild(removeBtn);
                    row.appendChild(cell1);
                    row.appendChild(cell2);
                    tableBody.appendChild(row);
                }
            }

            // إذا لم يكن هناك اختيارات، أضف الصف الفارغ
            if (!hasSelection) {
                const row = document.createElement('tr');
                row.id = 'emptyPermissionsRow';
                const cell = document.createElement('td');
                cell.colSpan = 2;
                cell.style.textAlign = 'center';
                cell.style.color = 'var(--text-light)';
                cell.style.padding = '20px';
                cell.textContent = 'لم يتم اختيار أي صلاحيات بعد';
                row.appendChild(cell);
                tableBody.appendChild(row);
            }
        }

        // معالجة النتيجة عند تحميل المديريات بنجاح


        // معالجة الخطأ
        function onDirectoratesLoadFailed(error) {
            console.error('حدث خطأ أثناء تحميل المديريات:', error.get_message());
            alert('حدث خطأ أثناء تحميل المديريات. يرجى المحاولة مرة أخرى.');
        }

        // تهيئة الجدول عند تحميل الصفحة
        document.addEventListener('DOMContentLoaded', function () {
            updatePermissionsTable();
        });
    </script>
</body>
</html>