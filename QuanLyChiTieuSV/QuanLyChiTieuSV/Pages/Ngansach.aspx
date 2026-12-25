<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Ngansach.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Ngansach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Ngân sách chi tiêu</h2>

<div class="form-row">
    Tháng:
    <asp:DropDownList ID="ddl_thang" runat="server">
        <asp:ListItem Value="1">Tháng 1</asp:ListItem>
        <asp:ListItem Value="2">Tháng 2</asp:ListItem>
        <asp:ListItem Value="3">Tháng 3</asp:ListItem>
        <asp:ListItem Value="4">Tháng 4</asp:ListItem>
        <asp:ListItem Value="5">Tháng 5</asp:ListItem>
        <asp:ListItem Value="6">Tháng 6</asp:ListItem>
        <asp:ListItem Value="7">Tháng 7</asp:ListItem>
        <asp:ListItem Value="8">Tháng 8</asp:ListItem>
        <asp:ListItem Value="9">Tháng 9</asp:ListItem>
        <asp:ListItem Value="10">Tháng 10</asp:ListItem>
        <asp:ListItem Value="11">Tháng 11</asp:ListItem>
        <asp:ListItem Value="12">Tháng 12</asp:ListItem>
    </asp:DropDownList>
    &nbsp; Năm:
    <asp:DropDownList ID="ddl_nam" runat="server"></asp:DropDownList>
    &nbsp;
    <asp:Button ID="btn_xem" runat="server" Text="Xem" OnClick="btn_xem_Click" />
</div>

<h3>Đặt hạn mức cho tháng đã chọn ở trên</h3>
<div class="form-row">
    <label>Danh mục chi:</label>
    <asp:DropDownList ID="ddl_danhmuc" runat="server" Width="200px"></asp:DropDownList>
</div>
<div class="form-row">
    <label>Hạn mức (đ):</label>
    <asp:TextBox ID="txt_hanmuc" runat="server" Width="150px"></asp:TextBox>
</div>
<div class="form-row">
    <asp:Button ID="btn_them" runat="server" Text="Thêm hạn mức" OnClick="btn_them_Click" />
    &nbsp;
    <asp:Label ID="lb_thongbao" runat="server"></asp:Label>
</div>

<h3>Hạn mức và mức chi trong tháng</h3>
    <p>
        <asp:GridView ID="grv_ngansach" runat="server" AutoGenerateColumns="False" CssClass="luoi" DataKeyNames="ID_NGANSACH" GridLines="None" OnRowDataBound="grv_ngansach_RowDataBound" OnRowDeleting="grv_ngansach_RowDeleting" OnRowEditing="grv_ngansach_RowEditing">
            <Columns>
                <asp:BoundField DataField="TEN_DANHMUC" HeaderText="Danh Mục" />
                <asp:BoundField DataField="HANMUC" DataFormatString="{0:N0}" HeaderText="Hạn Mức (đ)" HtmlEncode="False" />
                <asp:BoundField DataField="DACHI" DataFormatString="{0:N0}" HeaderText="Đã Chi" HtmlEncode="False" />
                <asp:BoundField DataField="CONLAI" HeaderText="Còn Lại" HtmlEncode="False" DataFormatString="{0:N0}" />
                <asp:BoundField DataField="PHANTRAM" DataFormatString="{0:N1}%" HeaderText="Đã Dùng" HtmlEncode="False" />
                <asp:TemplateField HeaderText="Sửa">
                    <ItemTemplate>
                        <asp:ImageButton ID="ibtn_sua" runat="server" CommandName="delete" Height="20px" ImageUrl="~/img/EDIT.JPG" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Xóa">
                    <ItemTemplate>
                        <asp:ImageButton ID="ibtn_xoa" runat="server" CommandName="edit" Height="20px" ImageUrl="~/img/DELETE.JPG" OnClientClick="&quot; return confirm('Bạn có chắc muốn xóa hạn mức này?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </p>
<asp:Label ID="lb_ketqua" runat="server"></asp:Label>
</asp:Content>
