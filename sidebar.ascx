<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Sidebar.ascx.cs" Inherits="YourNamespace.Sidebar" %>

<aside class="sidebar">
    <!-- User Section -->
    <div class="user-section">
        <div class="user-container" id="userContainer">
            <div class="user-avatar" id="userAvatar" runat="server">م</div>
            <div class="user-info">
                <div class="user-name" id="userName" runat="server"></div>
                <div class="user-role" id="userRole" runat="server"></div>
            </div>
            <i class="fas fa-caret-down"></i>
            
            <div class="user-dropdown" id="userDropdown">
                <a href="#" class="profile-link" data-popup="profilePopup">
                    <i class="fas fa-user-circle"></i> الملف الشخصي
                </a>
                <a href="logout.aspx" class="logout-link">
                    <i class="fas fa-sign-out-alt"></i> تسجيل الخروج
                </a>
            </div>
        </div>
    </div>
    <!-- Menu Links -->
    <nav class="sidebar-menu">
        <h2><i class="fas fa-laptop-medical"></i> إدارة الأجهزة</h2>
        
        <a id="linkRDashbode" runat="server" href="dashboard.aspx" class="sidebar-link"><i class="fas fa-home"></i> الرئيسية</a>
        
        <div class="sidebar-submenu" id="linkdevisesmanag" runat="server">
            <div class="submenu-header">
                <i class="fas fa-desktop"></i>
                <span>الأجهزة</span>
                <i class="fas fa-caret-down"></i>
            </div>
            <div class="submenu-items">
                <a id="linkmultDevice" runat="server" href="deviceMultReciving.aspx"><i class="fas fa-plus-circle"></i> استلام مجموعة أجهزة</a>
                <a id="linksingelDevide" runat="server" href="deviceOneReciving.aspx"><i class="fas fa-box-open"></i> توزيع الأجهزة</a>
            </div>
        </div>
        
        <a id="linkReports" runat="server" href="serReport.aspx" class="sidebar-link"><i class="fas fa-clipboard-list"></i>  البحث والتقارير</a>
        
        <div class="sidebar-submenu" id="linksetting" runat="server">
            <div class="submenu-header">
                <i class="fas fa-cogs"></i>
                <span>الإعدادات</span>
                <i class="fas fa-caret-down"></i>
            </div>
            <div class="submenu-items">
                <a id="linkcreateUsers" runat="server" href="createUser.aspx"><i class="fas fa-user-plus"></i> إنشاء مستخدم</a>
                <a id="linkco_user_manager" runat="server" href="co_user_manager.aspx"><i class="fas fa-search"></i> البحث عن مستخدم</a>
                <a id="linkactivitiessys" runat="server" href="activitiessys.aspx"><i class="fas fa-chart-line"></i> نشاطات النظام</a>
            </div>
        </div>

    </nav>

    <!-- System Info Button -->
    <button class="open-popup-btn" id="openPopupBtn" data-popup="popupOverlay">
        <i class="fas fa-info-circle"></i> عرض معلومات النظام
    </button>
    
    <!-- Popup Modals -->
    <div class="popup-overlay" id="popupOverlay">
        <div class="popup-container">
            <div class="popup-header">
                <h3><i class="fas fa-info-circle"></i> معلومات النظام</h3>
                <button class="close-popup">
                    <i class="fas fa-times"></i>
                </button>
            </div>
            <div class="popup-body">
                <div class="system-details">
                    <h4 style="text-align:center">تفاصيل النظام</h4>
                    <p><strong>اسم النظام : نظام إدارة الأجهزة</strong></p>
                    <p><strong>إصدار النظام : 1.0.0</strong></p>
                    <p><strong>تاريخ الإصدار : 28 يوليو 2025</strong></p>
                    <p><strong>الإطار المستخدم : ASP.NET</strong></p>
                    <p><strong>آخر تحديث : 7 / 28 / 2025</strong></p>
                </div>
                <div class="dev-team" >
                    <h4 >_____________________________________________</h4>
                     <p>وكالة الاستخبارات والتحقيقات الاتحادية - مديرية التقنيات والمعلوماتية - قسم الاتصالات - شعبة المطورين <br /><strong style="color:black">H&M Team Developer</strong></p>                
                </div>
            </div>
        </div>
    </div>
    
    <div class="popup-overlay" id="profilePopup">
    <div class="popup-container">
        <div class="popup-header">
            <h3><i class="fas fa-user-circle"></i> الملف الشخصي</h3> 
            <button class="close-popup">
                <i class="fas fa-times"></i>
            </button>
        </div>
            <div class="popup-body" id="profileContent" runat="server">
                <div class="profile-avatar-large">
                    <asp:Literal ID="litAvatar" runat="server">م</asp:Literal>
                </div>

                <div class="profile-info">
                    <div class="profile-info-item">
                        <div class="profile-info-label">اسم المستخدم</div>
                        <div class="profile-info-value">
                            <asp:Literal ID="litUserName" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="profile-info-item">
                        <div class="profile-info-label">الدور</div>
                        <div class="profile-info-value">
                            <asp:Literal ID="litRole" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="profile-info-item">
                        <div class="profile-info-label">القسم</div>
                        <div class="profile-info-value">
                            <asp:Literal ID="litDepartment" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="profile-info-item">
                        <div class="profile-info-label">المحافظة</div>
                        <div class="profile-info-value">
                            <asp:Literal ID="ltDirectory" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="profile-info-item">
                        <div class="profile-info-label">اخر تحديث على الحساب</div>
                        <div class="profile-info-value">
                            <asp:Literal ID="litJoinDate" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="profile-info-item">
                        <div class="profile-info-label">آخر تسجيل دخول</div>
                        <div class="profile-info-value">
                            <asp:Literal ID="litLastLogin" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>
                <div class="dev-team" ><br />
                    <p>وكالة الاستخبارات والتحقيقات الاتحادية - مديرية التقنيات والمعلوماتية - قسم الاتصالات - شعبة المطورين <br /><strong style="color:black">H&M Team Developer</strong></p>                
                </div>
            </div>  
        </div>
    </div>

</aside>
