<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Sua_Danhmuc.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Sua_Danhmuc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Sửa danh mục</h2>

<div class="form-row">
    <label>Tên danh mục:</label>
    <asp:TextBox ID="txt_ten" runat="server" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <label>Loại:</label>
    <asp:Label ID="lb_loai" runat="server" Font-Bold="True"></asp:Label>
    (không thể thay đổi)
</div>
<div class="form-row">
    <asp:Button ID="btn_sua" runat="server" Text="Lưu thay đổi" OnClick="btn_sua_Click" />
    &nbsp;
    <asp:HyperLink ID="hl_quaylai" runat="server" NavigateUrl="~/Pages/Danhmuc.aspx">Quay lại</asp:HyperLink>
    &nbsp;
    <asp:Label ID="lb_thongbao" runat="server" CssClass="thongbao-loi"></asp:Label>
</div>
</asp:Content>
