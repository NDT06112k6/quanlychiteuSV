<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Chitiet_Baiviet.aspx.cs" Inherits="QuanLyChiTieuSV.Pages.Chitiet_Baiviet" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="chitiet-tieude">
    <asp:Label ID="lb_tieude" runat="server"></asp:Label>
</div>
<div class="chitiet-meta">
    <asp:Label ID="lb_meta" runat="server"></asp:Label>
</div>
<div class="chitiet-noidung">
    <asp:Literal ID="lt_noidung" runat="server"></asp:Literal>
</div>
<p>
    <asp:HyperLink ID="hl_quaylai" runat="server" NavigateUrl="~/Pages/Meotaichinh.aspx">&laquo; Quay lại danh sách</asp:HyperLink>
</p>
</asp:Content>
