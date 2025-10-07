<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="testing.dashboard" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="ar" dir="rtl">
<head runat="server">
    <title>نظام إدارة الأجهزة - لوحة التحكم</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/all.min.css" />
    <link rel="stylesheet" href="cssFile/style_dash.css" />
    <link rel="stylesheet" href="cssFile/sidebar.css" />
    <style>
        .edit-btn {
    color: #2196f3;
    font-size: 18px;
    cursor: pointer;
}
.edit-btn:hover {
    color: #0d47a1;
}


/* الأعمدة حسب نوع البيانات لجميع الجداول، الهيدر والصفوف */
#devicesTable th:nth-child(1), 
#devicesTable td:nth-child(1),
#distributedDevicesTable th:nth-child(1), 
#distributedDevicesTable td:nth-child(1) { width: 130px; } /* رقم الجهاز */

#devicesTable th:nth-child(2), 
#devicesTable td:nth-child(2),
#distributedDevicesTable th:nth-child(2), 
#distributedDevicesTable td:nth-child(2) { width: 50px; } /* النوع */

#devicesTable th:nth-child(3), 
#devicesTable td:nth-child(3),
#distributedDevicesTable th:nth-child(3), 
#distributedDevicesTable td:nth-child(3) { width: 130px; } /* اسم المستلم */

#devicesTable th:nth-child(4), 
#devicesTable td:nth-child(4),
#distributedDevicesTable th:nth-child(4), 
#distributedDevicesTable td:nth-child(4) { width: 50px; } /* الوصف */

#devicesTable th:nth-child(5), 
#devicesTable td:nth-child(5),
#distributedDevicesTable th:nth-child(5), 
#distributedDevicesTable td:nth-child(5) { width: 70px; } /* الحالة */

#devicesTable th:nth-child(6), 
#devicesTable td:nth-child(6),
#distributedDevicesTable th:nth-child(6), 
#distributedDevicesTable td:nth-child(6) { width: 120px; } /* تاريخ الإضافة */

#devicesTable th:nth-child(7), 
#devicesTable td:nth-child(7),
#distributedDevicesTable th:nth-child(7), 
#distributedDevicesTable td:nth-child(7) { width: 70px; } /* إجراء */

/* لمنع النص من التمدد وإظهار ... إذا تجاوز */
#devicesTable th, #devicesTable td,
#distributedDevicesTable th, #distributedDevicesTable td {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    padding: 8px 10px;
}



    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <uc:Sidebar ID="Sidebar1" runat="server" />
            <main class="main-content">
                <header>
                    <h1>لوحة تحكم إدارة الأجهزة</h1>
                </header>

                <!-- ===== إحصائيات الأجهزة ===== -->
                <section class="cards">
                    <div class="card">
                        <h2><i class="fas fa-desktop"></i> إجمالي الأجهزة</h2>
                        <div class="value"><asp:Literal ID="lblTotalDevices" runat="server" /></div>
                        <canvas id="devicesChart" width="100" height="100" style="margin-top: 20px;"></canvas>

                        <asp:Literal ID="litStatusWorking" runat="server" Visible="false" />
                        <asp:Literal ID="litStatusNotWorking" runat="server" Visible="false" />
                        <asp:Literal ID="litStatusMaintenance" runat="server" Visible="false" />
                        <asp:Literal ID="litStatusMissing" runat="server" Visible="false" />
                    </div>

                    <div class="card">
                        <h2><i class="fas fa-heartbeat"></i> حالة الأجهزة</h2>
                        <div class="status-container">
                            <div class="status-item working">
                                <span class="status-count"><asp:Literal ID="lblWorkingCount" runat="server" /></span>
                                <span class="status-label">يعمل</span>
                            </div>
                            <div class="status-item not-working">
                                <span class="status-count"><asp:Literal ID="lblNotWorkingCount" runat="server" /></span>
                                <span class="status-label">عاطل</span>
                            </div>
                            <div class="status-item maintenance">
                                <span class="status-count"><asp:Literal ID="lblMaintenanceCount" runat="server" /></span>
                                <span class="status-label">صيانة</span>
                            </div>
                            <div class="status-item missing">
                                <span class="status-count"><asp:Literal ID="lblMissingCount" runat="server" /></span>
                                <span class="status-label">مفقود</span>
                            </div>
                        </div>
                    </div>

                    <div class="card">
                        <h2><i class="fas fa-tags"></i> أنواع الأجهزة</h2>
                        <div class="types-container" runat="server" id="deviceTypesContainer"></div>
                    </div>

                    <!-- عدادات الأجهزة الموزعة وغير الموزعة Full Admin -->
                    <asp:Panel ID="pnlDistributedStats" runat="server" Visible="false">
                        <div class="card">
                            <h2>إحصائيات توزيع الأجهزة</h2>
                            <div class="status-container">
                                <div class="status-item not-distributed">
                                    <span class="status-count"><asp:Literal ID="lblNotDistributedCount" runat="server" /></span>
                                    <span class="status-label">غير موزعة</span>
                                </div>
                                <div class="status-item distributed">
                                    <span class="status-count"><asp:Literal ID="lblDistributedCount" runat="server" /></span>
                                    <span class="status-label">موزعة</span>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </section>

                <!-- ===== أحدث الأجهزة ===== -->
                <section class="card">
                    <div class="search-bar">
                        <input type="text" id="searchInput" placeholder="ابحث عن جهاز..." />
                        <i class="fas fa-search"></i>
                    </div>
                    <h2><i class="fas fa-list"></i> أحدث الأجهزة المضافة</h2>

                    <!-- الأجهزة غير الموزعة -->
                    <h3>الأجهزة غير الموزعة</h3>
    <br />
                    <div class="table-container">
                       <asp:Repeater ID="rptDevices" runat="server" OnItemDataBound="rptDevices_ItemDataBound">
    <HeaderTemplate>
        <table id="devicesTable">
            <thead>
                <tr>
                    <th>رقم الجهاز</th>
                    <th>النوع</th>
                    <th>اسم المستلم</th>
                    <th>الوصف</th>
                    <th>الحالة</th>
                    <th>تاريخ الإضافة</th>
                    <th>إجراء</th>
                </tr>
            </thead>
            <tbody>
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td><%# Eval("DeviceNumber") %></td>
            <td><%# Eval("DeviceTypeName") %></td>
            <td><%# Eval("ReceiverName") %></td>
            <td><%# Eval("DeviceFormName") %></td>
            <td><%# Eval("StatusName") %></td>
            <td><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("ar-EG")) %></td>
            <td>
                <asp:HyperLink 
                    ID="hlEdit" 
                    runat="server" 
                    CommandName="Edit Device" 
                    NavigateUrl='<%# "edpage.aspx?DeviceUUID=" + Eval("DeviceUUID") %>' 
                    CssClass="edit-btn">
                    <i class="fas fa-edit"></i>
                </asp:HyperLink>
            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
            </tbody>
        </table>
    </FooterTemplate>
</asp:Repeater>

                    </div>

                    <!-- الأجهزة الموزعة Full Admin -->
<asp:Panel ID="pnlDistributedDevices" runat="server">
    <h3>الأجهزة الموزعة</h3>
    <br />
    <div class="table-container">
       <asp:Repeater ID="rptDevicesDistributed" runat="server"  OnItemDataBound="rptDevicesDistributed_ItemDataBound">
    <HeaderTemplate>
        <table id="distributedDevicesTable">
            <thead>
                <tr>
                    <th>رقم الجهاز</th>
                    <th>النوع</th>
                    <th>اسم المستلم</th>
                    <th>الوصف</th>
                    <th>الحالة</th>
                    <th>تاريخ الإضافة</th>
                    <th>إجراء</th>
                </tr>
            </thead>
            <tbody>
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td><%# Eval("DeviceNumber") %></td>
            <td><%# Eval("DeviceTypeName") %></td>
            <td><%# Eval("ReceiverName") %></td>
            <td><%# Eval("DeviceFormName") %></td>
            <td><%# Eval("StatusName") %></td>
            <td><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("ar-EG")) %></td>
            <td>
                <asp:HyperLink 
                    ID="hlEditDistributed" 
                    runat="server" 
                    CommandName="Edit Device" 
                    NavigateUrl='<%# "edpage.aspx?DeviceUUID=" + Eval("DeviceUUID") %>' 
                    CssClass="edit-btn">
                    <i class="fas fa-edit"></i>
                </asp:HyperLink>

            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
            </tbody>
        </table>
    </FooterTemplate>
</asp:Repeater>

    </div>
</asp:Panel>

                </section>
            </main>
        </div>
    </form>

    <script src="jsFile/sidebar.js"></script>
    <script src="Scripts/chart.js"></script>
    <script type="text/javascript">
        const deviceStatusData = {
            working: <%= litStatusWorking.Text %> || 0,
            notWorking: <%= litStatusNotWorking.Text %> || 0,
            maintenance: <%= litStatusMaintenance.Text %> || 0,
            missing: <%= litStatusMissing.Text %> || 0
        };
    </script>
    <script src="jsFile/dash.js"></script>
</body>
</html>
