<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Sua_Ngansach.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Sua_Ngansach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Sửa hạn mức ngân sách</h2>

<div class="form-row">
    <label>Danh mục:</label>
    <asp:Label ID="lb_danhmuc" runat="server" Font-Bold="True"></asp:Label>
</div>
<div class="form-row">
    <label>Thời gian:</label>
    <asp:Label ID="lb_thoigian" runat="server" Font-Bold="True"></asp:Label>
</div>
<div class="form-row">
    <label>Hạn mức (đ):</label>
    <asp:TextBox ID="txt_hanmuc" runat="server" Width="150px"></asp:TextBox>
</div>
<div class="form-row">
    <asp:Button ID="btn_sua" runat="server" Text="Lưu thay đổi" OnClick="btn_sua_Click" />
    &nbsp;
    <asp:HyperLink ID="hl_quaylai" runat="server" NavigateUrl="~/Pages/Ngansach.aspx">Quay lại</asp:HyperLink>
    &nbsp;
    <asp:Label ID="lb_thongbao" runat="server" CssClass="thongbao-loi"></asp:Label>
</div>
</asp:Content>
