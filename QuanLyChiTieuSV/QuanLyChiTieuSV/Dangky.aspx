<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dangky.aspx.cs" Inherits="QuanLyChiTieuSV.Dangky" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đăng ký tài khoản - Quản lý chi tiêu sinh viên</title>
    <link href="Content/style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="khung-dn">
            <div class="tieu-de">
                ĐĂNG KÝ TÀI KHOẢN
                <span>Dành cho sinh viên Trường Đại học Hạ Long</span>
            </div>
            <div class="noi-dung">
                <div class="form-row">
                    <label>Tên đăng nhập (*):</label>
                    <asp:TextBox ID="txt_tendn" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Mật khẩu (*):</label>
                    <asp:TextBox ID="txt_matkhau" runat="server" TextMode="Password" Width="200px" MaxLength="100"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Nhập lại mật khẩu (*):</label>
                    <asp:TextBox ID="txt_nhaplai" runat="server" TextMode="Password" Width="200px" MaxLength="100"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Họ và tên (*):</label>
                    <asp:TextBox ID="txt_hoten" runat="server" Width="200px" MaxLength="100"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Mã sinh viên:</label>
                    <asp:TextBox ID="txt_masv" runat="server" Width="200px" MaxLength="20"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Lớp:</label>
                    <asp:TextBox ID="txt_lop" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Email:</label>
                    <asp:TextBox ID="txt_email" runat="server" Width="200px" MaxLength="100"></asp:TextBox>
                </div>
                <div class="form-row">
                    <asp:Button ID="btn_dangky" runat="server" Text="Đăng ký" OnClick="btn_dangky_Click" />
                </div>
                <div class="form-row">
                    <asp:Label ID="lb_thongbao" runat="server"></asp:Label>
                </div>
                <div class="lien-ket">
                    Đã có tài khoản?
                    <asp:HyperLink ID="hl_dangnhap" runat="server" NavigateUrl="~/Dangnhap.aspx">Đăng nhập</asp:HyperLink>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
