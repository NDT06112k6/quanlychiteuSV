<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Sua_Giaodich.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Sua_Giaodich" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Sửa giao dịch</h2>

<div class="form-row">
    <label>Loại giao dịch:</label>
    <asp:DropDownList ID="ddl_loai" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_loai_SelectedIndexChanged">
        <asp:ListItem Value="CHI">Chi tiêu</asp:ListItem>
        <asp:ListItem Value="THU">Thu nhập</asp:ListItem>
    </asp:DropDownList>
</div>
<div class="form-row">
    <label>Danh mục:</label>
    <asp:DropDownList ID="ddl_danhmuc" runat="server" Width="200px"></asp:DropDownList>
</div>
<div class="form-row">
    <label>Số tiền (đ):</label>
    <asp:TextBox ID="txt_sotien" runat="server" Width="150px"></asp:TextBox>
</div>
<div class="form-row">
    <label>Ngày:</label>
    <asp:TextBox ID="txt_ngay" runat="server" TextMode="Date"></asp:TextBox>
</div>
<div class="form-row">
    <label>Ghi chú:</label>
    <asp:TextBox ID="txt_ghichu" runat="server" Width="300px" MaxLength="500"></asp:TextBox>
</div>
<div class="form-row">
    <asp:Button ID="btn_sua" runat="server" Text="Lưu thay đổi" OnClick="btn_sua_Click" />
    &nbsp;
    <asp:HyperLink ID="hl_quaylai" runat="server" NavigateUrl="~/Giaodich.aspx">Quay lại</asp:HyperLink>
    &nbsp;
    <asp:Label ID="lb_thongbao" runat="server" CssClass="thongbao-loi"></asp:Label>
</div>
</asp:Content>
