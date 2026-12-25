<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Meotaichinh.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Meotaichinh" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Mẹo tài chính cho sinh viên</h2>

<asp:Label ID="lb_ketqua" runat="server"></asp:Label>
<asp:DataList ID="dtl_baiviet" runat="server" RepeatLayout="Flow" OnItemDataBound="dtl_baiviet_ItemDataBound">
    <ItemTemplate>
        <div class="bai-viet">
            <asp:Image ID="img_baiviet" runat="server" CssClass="anh-bai" />
            <div class="tieude">
                <a href='Chitiet_Baiviet.aspx?nIdBaiviet=<%# Eval("ID_BAIVIET") %>'><%# Eval("TIEUDE") %></a>
            </div>
            <div class="meta">
                Đăng ngày <%# Eval("NGAYDANG", "{0:dd/MM/yyyy}") %> - <%# Eval("TACGIA") %>
            </div>
            <div class="tomtat"><%# Eval("TOMTAT") %></div>
            <a class="doctiep" href='Chitiet_Baiviet.aspx?nIdBaiviet=<%# Eval("ID_BAIVIET") %>'>Đọc tiếp &raquo;</a>
        </div>
    </ItemTemplate>
</asp:DataList>
</asp:Content>
