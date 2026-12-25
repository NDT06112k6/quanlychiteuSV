<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Hoso.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Hoso" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Hồ sơ cá nhân</h2>

<h3>Thông tin tài khoản</h3>
<div class="form-row">
    <label>Tên đăng nhập:</label>
    <asp:Label ID="lb_tendn" runat="server" Font-Bold="True"></asp:Label>
</div>
<div class="form-row">
    <label>Vai trò:</label>
    <asp:Label ID="lb_vaitro" runat="server" Font-Bold="True"></asp:Label>
</div>
<div class="form-row">
    <label>Họ và tên:</label>
    <asp:TextBox ID="txt_hoten" runat="server" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <label>Mã sinh viên:</label>
    <asp:TextBox ID="txt_masv" runat="server" Width="250px" MaxLength="20"></asp:TextBox>
</div>
<div class="form-row">
    <label>Lớp:</label>
    <asp:TextBox ID="txt_lop" runat="server" Width="250px" MaxLength="50"></asp:TextBox>
</div>
<div class="form-row">
    <label>Email:</label>
    <asp:TextBox ID="txt_email" runat="server" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <asp:Button ID="btn_luu" runat="server" Text="Lưu thông tin" OnClick="btn_luu_Click" />
    &nbsp;
    <asp:Label ID="lb_thongbao_hoso" runat="server"></asp:Label>
</div>

<h3>Đổi mật khẩu</h3>
<div class="form-row">
    <label>Mật khẩu hiện tại:</label>
    <asp:TextBox ID="txt_matkhaucu" runat="server" TextMode="Password" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <label>Mật khẩu mới:</label>
    <asp:TextBox ID="txt_matkhaumoi" runat="server" TextMode="Password" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <label>Nhập lại mật khẩu mới:</label>
    <asp:TextBox ID="txt_nhaplai" runat="server" TextMode="Password" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <asp:Button ID="btn_doimk" runat="server" Text="Đổi mật khẩu" OnClick="btn_doimk_Click" />
    &nbsp;
    <asp:Label ID="lb_thongbao_matkhau" runat="server"></asp:Label>
</div>
</asp:Content>
