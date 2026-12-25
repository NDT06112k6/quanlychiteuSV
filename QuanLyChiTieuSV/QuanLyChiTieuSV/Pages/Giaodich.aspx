<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Giaodich.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Giaodich" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Quản lý thu / chi</h2>

<h3>Thêm giao dịch mới</h3>
<div class="form-row">
    <label>Loại giao dịch:</label>
    <asp:DropDownList ID="ddl_them_loai" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_them_loai_SelectedIndexChanged">
        <asp:ListItem Value="CHI">Chi tiêu</asp:ListItem>
        <asp:ListItem Value="THU">Thu nhập</asp:ListItem>
    </asp:DropDownList>
</div>
<div class="form-row">
    <label>Danh mục:</label>
    <asp:DropDownList ID="ddl_them_danhmuc" runat="server" Width="200px"></asp:DropDownList>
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
    <asp:Button ID="btn_them" runat="server" Text="Thêm giao dịch" OnClick="btn_them_Click" />
    &nbsp;
    <asp:Label ID="lb_thongbao" runat="server"></asp:Label>
</div>

<h3>Bộ lọc</h3>
<div class="form-row">
    Từ ngày: <asp:TextBox ID="txt_tungay" runat="server" TextMode="Date"></asp:TextBox>
    &nbsp; Đến ngày: <asp:TextBox ID="txt_denngay" runat="server" TextMode="Date"></asp:TextBox>
</div>
<div class="form-row">
    Loại:
    <asp:DropDownList ID="ddl_loc_loai" runat="server">
        <asp:ListItem Value="">== Tất cả ==</asp:ListItem>
        <asp:ListItem Value="CHI">Chi tiêu</asp:ListItem>
        <asp:ListItem Value="THU">Thu nhập</asp:ListItem>
    </asp:DropDownList>
    &nbsp; Danh mục:
    <asp:DropDownList ID="ddl_loc_danhmuc" runat="server" Width="200px" AppendDataBoundItems="True">
        <asp:ListItem Value="0">== Tất cả ==</asp:ListItem>
    </asp:DropDownList>
    &nbsp;
    <asp:Button ID="btn_loc" runat="server" Text="Lọc" OnClick="btn_loc_Click" />
</div>

<h3>Danh sách giao dịch</h3>
        <asp:GridView ID="grv_giaodich" runat="server" AutoGenerateColumns="False" CssClass="luoi" DataKeyNames="ID_GIAODICH" GridLines="None" OnRowDataBound="grv_giaodich_RowDataBound" OnRowDeleting="grv_giaodich_RowDeleting" OnRowEditing="grv_giaodich_RowEditing" >
            <Columns>
                
                <asp:BoundField DataField="NGAYGD" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Ngày" HtmlEncode="False" />
                <asp:BoundField DataField="TEN_DANHMUC" HeaderText="Danh Mục" />
                <asp:BoundField DataField="TEN_LOAI" HeaderText="Loại" />
                <asp:BoundField DataField="SOTIEN" DataFormatString="{0:N0}" HeaderText="Số Tiền (đ)" HtmlEncode="False" />
                <asp:BoundField DataField="GHICHU" HeaderText="Ghi Chú" />
                <asp:TemplateField HeaderText="Sửa">
                    <ItemTemplate>
                        <asp:ImageButton ID="ibtn_sua" runat="server" CommandName="edit" Height="20px" ImageUrl="~/img/EDIT.JPG" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Xóa">
                    <ItemTemplate>
                        <asp:ImageButton ID="ibtn_xoa" runat="server" CommandName="delete" Height="20px" ImageUrl="~/img/DELETE.JPG" OnClientClick="return confirm('Bạn có chắc muốn xóa giao dịch này?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
<asp:Label ID="lb_ketqua" runat="server"></asp:Label>
</asp:Content>
