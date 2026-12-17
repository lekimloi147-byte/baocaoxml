<%@ Page Title="Nhật ký | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="NhatKy.aspx.cs" Inherits="CuuTroDaNang.QLNhatKy" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Nhật ký thao tác</h1><p>Giữ 1000 thao tác gần nhất, không sửa hay xóa được từ trang này.</p></div><div class="hang-nut"><a class="nut phu" href="Xuat.ashx?bang=NhatKy" target="_blank" rel="noopener">Bản in (XSLT)</a></div></div>
<section class="tam" data-bang>
  <div class="thanh-tim"><label class="o-tim"><span class="an">Tìm kiếm</span><input type="search" placeholder="Tìm theo tài khoản, hành động, mã" data-tim></label></div>
  <div class="cuon"><table class="bang"><thead><tr><th><button type="button" data-xep>Thời gian</button></th><th><button type="button" data-xep>Tài khoản</button></th><th><button type="button" data-xep>Hành động</button></th><th>Nội dung</th></tr></thead>
    <tbody><% foreach (var n in KhoXml.Tim("NhatKy").AsEnumerable().Reverse()) { %><tr><td data-gt="<%: n.Gt("thoiGian") %>"><%= NgayVn(n.Ngay("thoiGian")) %></td><td><%: n.Gt("taiKhoan") %></td><td><%: n.Gt("hanhDong") %></td><td><%: n.Gt("noiDung") %></td></tr><% } %></tbody></table>
    <p class="trong" data-trong hidden>Không có dòng nào khớp.</p></div>
  <div class="phan-trang" data-trang></div>
</section>
</asp:Content>
