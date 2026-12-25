<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Danhmuc.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Danhmuc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Danh mục thu / chi</h2>

<h3>Thêm danh mục của bạn</h3>
<div class="form-row">
    <label>Tên danh mục:</label>
    <asp:TextBox ID="txt_ten" runat="server" Width="250px" MaxLength="100"></asp:TextBox>
</div>
<div class="form-row">
    <label>Loại:</label>
    <asp:DropDownList ID="ddl_loai" runat="server">
        <asp:ListItem Value="CHI">Chi tiêu</asp:ListItem>
        <asp:ListItem Value="THU">Thu nhập</asp:ListItem>
    </asp:DropDownList>
</div>
<div class="form-row">
    <asp:Button ID="btn_them" runat="server" Text="Thêm danh mục" OnClick="btn_them_Click" />
    &nbsp;
    <asp:Label ID="lb_thongbao" runat="server"></asp:Label>
</div>

<h3>Danh sách danh mục</h3>
    <p>
        <asp:GridView ID="grv_danhmuc" runat="server" AutoGenerateColumns="False" CssClass="luoi" DataKeyNames="ID_DANHMUC" GridLines="None" OnRowDataBound="grv_danhmuc_RowDataBound" OnRowDeleting="grv_danhmuc_RowDeleting" OnRowEditing="grv_danhmuc_RowEditing">
            <Columns>
                <asp:BoundField DataField="TEN_DANHMUC" HeaderText="Tên Danh Mục" />
                <asp:BoundField DataField="TEN_LOAI" HeaderText="Loại" />
                <asp:BoundField DataField="NGUON" HeaderText="Nguồn" />
                <asp:TemplateField HeaderText="Sửa">
                    <ItemTemplate>
                        <asp:ImageButton ID="ibtn_sua" runat="server" CommandName="edit" Height="20px" ImageUrl="~/img/EDIT.JPG" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Xóa">
                    <ItemTemplate>
                        <asp:ImageButton ID="ibtn_xoa" runat="server" CommandName="delete" Height="20px" ImageUrl="~/img/DELETE.JPG" OnClientClick="return confirm('Bạn có chắc muốn xóa danh mục này?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </p>
</asp:Content>
