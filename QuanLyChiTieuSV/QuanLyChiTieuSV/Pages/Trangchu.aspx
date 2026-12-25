<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage_SV.Master" AutoEventWireup="true" CodeBehind="Trangchu.aspx.cs" Inherits="QuanLyChiTieuSV.Trangchu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Tổng quan tháng <asp:Label ID="lb_thangnam" runat="server"></asp:Label></h2>

<div>
    <div class="card card-thu">
        <div class="nhan">Tổng thu</div>
        <div class="so"><asp:Label ID="lb_tongthu" runat="server"></asp:Label></div>
    </div>
    <div class="card card-chi">
        <div class="nhan">Tổng chi</div>
        <div class="so"><asp:Label ID="lb_tongchi" runat="server"></asp:Label></div>
    </div>
    <div class="card card-sodu">
        <div class="nhan">Số dư</div>
        <div class="so"><asp:Label ID="lb_sodu" runat="server"></asp:Label></div>
    </div>
</div>

<h3>Cảnh báo ngân sách</h3>
<asp:Label ID="lb_khongcanhbao" runat="server"></asp:Label>
<asp:DataList ID="dtl_canhbao" runat="server" RepeatLayout="Flow" OnItemDataBound="dtl_canhbao_ItemDataBound" >
    <ItemTemplate>
        <asp:Panel ID="pnl_canhbao" runat="server" CssClass="canhbao">
            <b><%# Eval("TEN_DANHMUC") %></b> - <%# Eval("MUC_CANHBAO") %>:
            đã chi <%# Eval("DACHI", "{0:N0}") %> đ / hạn mức <%# Eval("HANMUC", "{0:N0}") %> đ
            (<%# Eval("PHANTRAM") %>%)
        </asp:Panel>
    </ItemTemplate>
</asp:DataList>

<h3>Chi tiêu theo danh mục</h3>
<asp:Label ID="lb_khongchitieu" runat="server"></asp:Label>
<asp:DataList ID="dtl_chitheodm" runat="server" RepeatLayout="Flow" >
    <ItemTemplate>
        <div class="dong-dm">
            <span class="ten-dm"><%# Eval("TEN_DANHMUC") %></span>
            <span class="thanh-nen">
                <span class="thanh-tien" style="width: <%# Convert.ToInt32(Eval("PHANTRAM")) %>%"></span>
            </span>
            <span class="so-tien"><%# Eval("TONGTIEN", "{0:N0}") %> đ (<%# Eval("PHANTRAM") %>%)</span>
        </div>
    </ItemTemplate>
</asp:DataList>

<h3>Giao dịch gần đây</h3>
<p>
    <asp:GridView ID="grv_ganday" runat="server" AutoGenerateColumns="False" CssClass="luoi" GridLines="None">
        <Columns>
            <asp:BoundField DataField="NGAYGD" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Ngày" HtmlEncode="False" />
            <asp:BoundField DataField="TEN_DANHMUC" HeaderText="Danh Mục" />
            <asp:BoundField DataField="TEN_LOAI" HeaderText="Loại" />
            <asp:BoundField DataField="SOTIEN" DataFormatString="{0:N0}" HeaderText="Số Tiền (đ)" HtmlEncode="False" />
            <asp:BoundField DataField="GHICHU" HeaderText="Ghi Chú" />
        </Columns>
    </asp:GridView>
</p>
</asp:Content>
