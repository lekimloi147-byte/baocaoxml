<%@ Page Title="Phiếu cấp phát | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="PhieuCap.aspx.cs" Inherits="CuuTroDaNang.QLPhieuCap" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Phiếu cấp phát</h1><p>Lập phiếu mới từ một yêu cầu đã duyệt. Hủy phiếu sẽ trả hàng về kho.</p></div>
  <div class="hang-nut"><a class="nut phu" href="Xuat.ashx?bang=PhieuCap" target="_blank" rel="noopener">Bản in (XSLT)</a><a class="nut chinh" href="YeuCau.aspx?tt=DaDuyet">Chọn yêu cầu để lập phiếu</a></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>
<section class="tam" data-bang>
  <div class="thanh-tim"><label class="o-tim"><span class="an">Tìm kiếm</span><input type="search" placeholder="Tìm theo mã, người nhận, mặt hàng" data-tim></label></div>
  <div class="cuon"><table class="bang">
    <thead><tr><th><button type="button" data-xep>Mã</button></th><th>Người nhận</th><th>Hàng</th><th>Người giao</th><th><button type="button" data-xep>Ngày lập</button></th><th>Trạng thái</th><th><span class="an">Thao tác</span></th></tr></thead>
    <tbody><% foreach (var p in DanhSach) { %>
      <tr><td class="ma"><%: p.Ma() %></td><td><strong><%: NguoiNhan[p.Gt("maYC")] %></strong><small><%: p.Gt("maYC") %></small></td>
      <td><%: MatHang(p) %></td><td><%: NguoiGiao[p.Gt("maTNV")] %></td><td data-gt="<%: p.Gt("ngayLap") %>"><%= NgayVn(p.Ngay("ngayLap")) %></td><td><%= TheTrangThai(p.Gt("trangThai")) %></td>
      <td class="viec"><% if (p.Gt("trangThai") == "DangGiao") { %><button type="button" class="nut chinh nho" data-lam="xong" data-khoa="<%: p.Ma() %>">Đã giao</button><button type="button" class="nut phu nho" data-lam="huy" data-khoa="<%: p.Ma() %>" data-hoi="Hủy phiếu <%: p.Ma() %>?" data-hoi-nd="Hàng được trả về kho và yêu cầu quay lại trạng thái đã duyệt." data-hoi-co="Hủy phiếu">Hủy</button><% } %><a class="nut phu nho" href="InPhieu.ashx?ma=<%: p.Ma() %>" target="_blank" rel="noopener">In phiếu</a></td></tr>
    <% } %></tbody></table>
    <p class="trong" data-trong <%= DanhSach.Count > 0 ? "hidden" : "" %>>Chưa có phiếu nào khớp.</p></div>
  <div class="phan-trang" data-trang></div>
</section>
</asp:Content>
