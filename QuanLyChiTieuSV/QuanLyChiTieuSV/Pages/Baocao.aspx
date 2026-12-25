<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Baocao.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Baocao" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Báo cáo thống kê</h2>

<div class="form-row">
    <asp:DropDownList ID="ddl_thang" runat="server"></asp:DropDownList>
    &nbsp;
    <asp:DropDownList ID="ddl_nam" runat="server"></asp:DropDownList>
    &nbsp;
    <asp:Button ID="btn_xem" runat="server" Text="Xem báo cáo" OnClick="btn_xem_Click" />
</div>

<div>
    <div class="card card-thu">
        <div class="nhan">Tổng thu trong tháng</div>
        <div class="so"><asp:Label ID="lb_tongthu" runat="server"></asp:Label></div>
    </div>
    <div class="card card-chi">
        <div class="nhan">Tổng chi trong tháng</div>
        <div class="so"><asp:Label ID="lb_tongchi" runat="server"></asp:Label></div>
    </div>
    <div class="card card-sodu">
        <div class="nhan">Số dư trong tháng</div>
        <div class="so"><asp:Label ID="lb_sodu" runat="server"></asp:Label></div>
    </div>
</div>

<h3>Chi tiêu theo danh mục trong tháng</h3>
<asp:Label ID="lb_khongchitieu" runat="server"></asp:Label>
<asp:DataList ID="dtl_chitheodm" runat="server" RepeatLayout="Flow">
    <ItemTemplate>
        <div class="dong-dm">
            <span class="ten-dm"><%# Eval("TEN_DANHMUC") %></span>
            <span class="thanh-nen">
                <span class="thanh-tien" style="width: <%# Convert.ToInt32(Eval("PHANTRAM")) %>%"></span>
            </span>
            <span class="so-tien"><%# Eval("TONGTIEN", "{0:N0}") %> đ (<%# Eval("PHANTRAM") %>%)</span>
        </div>
    </ItemTemplate>
</asp:DataList>

<h3>Thu chi 12 tháng trong năm</h3>
<div class="form-row">
    <span class="nhan-thu">Tổng thu cả năm: <asp:Label ID="lb_thunam" runat="server"></asp:Label></span>
    &nbsp;&nbsp;
    <span class="nhan-chi">Tổng chi cả năm: <asp:Label ID="lb_chinam" runat="server"></asp:Label></span>
</div>
<asp:DataList ID="dtl_thuchithang" runat="server" RepeatLayout="Flow">
    <ItemTemplate>
        <div class="dong-thang">
            <div class="ten-thang">Tháng <%# Eval("THANG") %></div>
            <div class="cot-thanh">
                <div>
                    <span class="thanh-nen">
                        <span class="thanh-tien" style="width: <%# Eval("TYLE_THU") %>%"></span>
                    </span>
                    <span class="so-tien nhan-thu">Thu: <%# Eval("TONGTHU", "{0:N0}") %> đ</span>
                </div>
                <div>
                    <span class="thanh-nen">
                        <span class="thanh-tien thanh-do" style="width: <%# Eval("TYLE_CHI") %>%"></span>
                    </span>
                    <span class="so-tien nhan-chi">Chi: <%# Eval("TONGCHI", "{0:N0}") %> đ</span>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:DataList>
</asp:Content>
