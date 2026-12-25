<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dangnhap.aspx.cs" Inherits="QuanLyChiTieuSV.Dangnhap" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đăng nhập - Quản lý chi tiêu sinh viên</title>
    <link href="Content/style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="khung-dn">
            <div class="tieu-de">
                QUẢN LÝ CHI TIÊU SINH VIÊN
                <span>Trường Đại học Hạ Long</span>
            </div>
            <div class="noi-dung">
                <div class="form-row">
                    <label>Tên đăng nhập:</label>
                    <asp:TextBox ID="txt_tendn" runat="server" Width="200px"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Mật khẩu:</label>
                    <asp:TextBox ID="txt_matkhau" runat="server" TextMode="Password" Width="200px"></asp:TextBox>
                </div>
                <div class="form-row">
                    <asp:Button ID="btn_dangnhap" runat="server" Text="Đăng nhập" OnClick="btn_dangnhap_Click" Width="157px" />
                </div>
                <div class="form-row">
                    <asp:Label ID="lb_thongbao" runat="server" CssClass="thongbao-loi"></asp:Label>
                </div>
                <div class="lien-ket">
                    Chưa có tài khoản?
                    <asp:HyperLink ID="hl_dangky" runat="server" NavigateUrl="~/Dangky.aspx">Đăng ký ngay</asp:HyperLink>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
