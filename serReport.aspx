<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="serReport.aspx.cs" Inherits="testing.serReport" %>
<%@ Register Src="~/Sidebar.ascx" TagName="Sidebar" TagPrefix="uc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="ar" dir="rtl">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>نظام البحث والتقارير</title>
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/bootstrap.rtl.min.css" />
    <link rel="stylesheet" href="fontawesome-free-6.7.2-web/fontawesome-free-6.7.2-web/css/all.min.css" />
    <script src="https://unpkg.com/html5-qrcode" type="text/javascript"></script>
    <link rel="stylesheet" href="cssFile/sidebar.css" />
    <link href="cssFile/search.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <uc:Sidebar ID="Sidebar1" runat="server" />
            <div class="main-content">
                <header>
                    <h1>البحث والتقارير</h1>
                </header>
                <div class="row no-print">
                    <div class="col-12">
                        <!-- نموذج البحث -->
                        <div class="card shadow mb-4">
                            <div class="card-header bg-primary text-white">
                                <h5 class="card-title mb-0"><i class="fas fa-search me-2"></i> نموذج البحث</h5>
                            </div>
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-4 mb-3">
                                        <label for="txtSearchTerm" class="form-label">كلمة البحث</label>
                                        <div class="input-group">
                                            <span class="input-group-text"><i class="fas fa-search"></i></span>
                                            <asp:TextBox ID="txtSearchTerm" runat="server" CssClass="form-control" placeholder="ابحث عن جهاز، مستلم، أو ملاحظات"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4 mb-3">
                                        <label for="dateFrom" class="form-label">من تاريخ</label>
                                        <div class="input-group">
                                            <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                                            <asp:TextBox ID="dateFrom" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4 mb-3">
                                        <label for="dateTo" class="form-label">إلى تاريخ</label>
                                        <div class="input-group">
                                            <span class="input-group-text"><i class="fas fa-calendar"></i></span>
                                            <asp:TextBox ID="dateTo" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4 mb-3">
    <label for="ddlDistribution" class="form-label">حالة التوزيع</label>
    <asp:DropDownList ID="ddlDistribution" runat="server" CssClass="form-select">
        <asp:ListItem Text="الكل" Value=""></asp:ListItem>
        <asp:ListItem Text="موزع" Value="1"></asp:ListItem>
        <asp:ListItem Text="غير موزع" Value="0"></asp:ListItem>
    </asp:DropDownList>
</div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3 mb-3">
                                        <label for="ddlDeviceType" class="form-label">نوع الجهاز</label>
                                        <asp:DropDownList ID="ddlDeviceType" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="كل الانواع" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-3 mb-3">
                                        <label for="ddlDeviceForm" class="form-label">شكل الجهاز</label>
                                        <asp:DropDownList ID="ddlDeviceForm" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="كل الاشكال" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-3 mb-3">
                                        <label for="ddlSystemType" class="form-label">نوع النظام</label>
                                        <asp:DropDownList ID="ddlSystemType" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="كل المنضومات" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    
                                    <div class="col-md-3 mb-3">
                                        <label for="ddlStatus" class="form-label">حالة الجهاز</label>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="جميع الحالات" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="text-center mt-4">
                                    <asp:Button ID="btnSearch" runat="server" Text="بحث" 
                                        CssClass="btn btn-primary me-2 px-4" OnClick="btnSearch_Click" />
                                    <asp:Button ID="btnReset" runat="server" Text="إعادة تعيين" 
                                        CssClass="btn btn-secondary px-4" OnClick="btnReset_Click" />
                                </div>
                            </div>
                        </div>

                        <!-- نتائج البحث -->
                        <div class="card shadow mb-4">
                            <div class="card-header bg-success text-white d-flex justify-content-between align-items-center">
                                <h5 class="card-title mb-0"><i class="fas fa-list me-2"></i> نتائج البحث</h5>
                                <div>
                                    <asp:Button ID="btnPrint" runat="server" Text="طباعة" 
                                        CssClass="btn btn-light btn-sm" OnClick="btnPrint_Click" />
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="False" 
                                        CssClass="table table-striped table-hover text-center compact-table" 
                                        EmptyDataText="لا توجد نتائج" OnRowCommand="gvResults_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#" ItemStyle-CssClass="col-index">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="DeviceTypeName" HeaderText="نوع الجهاز" ItemStyle-CssClass="col-device-type" />
                                            <asp:BoundField DataField="DeviceFormName" HeaderText="شكل الجهاز" ItemStyle-CssClass="col-device-form" />
                                            <asp:BoundField DataField="SystemTypeName" HeaderText="نوع النظام" ItemStyle-CssClass="col-system-type" />
                                            <asp:BoundField DataField="StatusName" HeaderText="الحالة" ItemStyle-CssClass="col-status" />
                                            <asp:BoundField DataField="ReceiverName" HeaderText="اسم المستلم" ItemStyle-CssClass="col-receiver" />
                                            <asp:BoundField DataField="GovernorateName" HeaderText="المحافظة" ItemStyle-CssClass="col-governorate" />
                                            <asp:BoundField DataField="DirectorateName" HeaderText="المديرية" ItemStyle-CssClass="col-directorate" />
                                            <asp:BoundField DataField="DeviceNumber" HeaderText="رقم التسلسلي" ItemStyle-CssClass="col-device-number" />
                                            <asp:BoundField DataField="LastTransferDate" HeaderText="آخر تغيير" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-CssClass="col-last-transfer" />
                                            <asp:BoundField DataField="DistributionStatus" HeaderText="التوزيع" ItemStyle-CssClass="col-distribution"/>
                                  

                                            <asp:TemplateField HeaderText="الإجراءات" ItemStyle-CssClass="col-actions">
                                                <ItemTemplate>
                                                    <div class="action-buttons">
                                                        <asp:LinkButton ID="btnPrintDevice" runat="server" CommandName="PrintDevice" 
                                                            CommandArgument='<%# Eval("DeviceID") %>' 
                                                            CssClass="btn btn-info btn-sm btn-icon text-white" 
                                                            ToolTip="طباعة">
                                                            <i class="fas fa-print"></i>
                                                        </asp:LinkButton>

                                                        <asp:LinkButton ID="btnDownload" runat="server" CommandName="DownloadAttachment" 
                                                            CommandArgument='<%# Eval("DeviceID") %>' 
                                                            CssClass="btn btn-success btn-sm btn-icon text-white" 
                                                            ToolTip="تحميل المستند">
                                                            <i class="fas fa-download"></i>
                                                        </asp:LinkButton>
                                                    </div>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                
                                <!-- أزرار التنقل بين الصفحات -->
                                <div class="pagination-controls">
                                    <button type="button" id="prevPage" class="pagination-btn" onclick="changePage(-1)">
                                        <i class="fas fa-chevron-right"></i> السابق
                                    </button>
                                    <span id="pageInfo" class="page-info">الصفحة 1 من 1</span>
                                    <button type="button" id="nextPage" class="pagination-btn" onclick="changePage(1)">
                                        التالي <i class="fas fa-chevron-left"></i>
                                    </button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                
                <!-- قسم الطباعة (مخفي) -->
                <div class="print-section">
                    <h2 class="text-center mb-4">تقرير الأجهزة</h2>
                    <p class="text-center mb-4">تاريخ التقرير: <asp:Literal ID="litReportDate" runat="server"></asp:Literal></p>
                    <div class="table-responsive">
                        <!-- Print content will be generated here -->
                    </div>
                </div>
            </div>
        </div>
    </form>
        <script type="text/javascript">
    const gvResultsId = '<%= gvResults.ClientID %>';
        </script>
    <script src="jsFile/search.js"></script>
    <script src="jsFile/sidebar.js"></script>

</body>
</html>