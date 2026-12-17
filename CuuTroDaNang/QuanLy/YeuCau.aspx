<%@ Page Title="Yêu cầu cứu trợ | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="YeuCau.aspx.cs" Inherits="CuuTroDaNang.QLYeuCau" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Yêu cầu cứu trợ</h1><p>Xếp theo điểm ưu tiên: người bệnh, trẻ em, người già và vùng cảnh báo cao được đưa lên trước.</p></div>
  <div class="hang-nut"><a class="nut phu" href="Xuat.ashx?bang=YeuCau" target="_blank" rel="noopener">Bản in (XSLT)</a><a class="nut chinh" href="NhapHo.aspx">Nhập hộ</a></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>
<nav class="the-loc" aria-label="Lọc theo trạng thái">
  <% foreach (var t in new[] { "", "ChoDuyet", "DaDuyet", "DangGiao", "HoanThanh", "TuChoi" }) { %><a href="YeuCau.aspx<%= t == "" ? "" : "?tt=" + t %>" <%= t == Tt ? "aria-current=\"page\"" : "" %>><%: t == "" ? "Tất cả" : NghiepVu.Nhan(t) %> <b><%= Dem(t) %></b></a><% } %>
</nav>
<section class="tam" data-bang>
  <div class="thanh-tim"><label class="o-tim"><span class="an">Tìm kiếm</span><input type="search" placeholder="Tìm theo tên, số điện thoại, nhu cầu" data-tim></label></div>
  <div class="cuon"><table class="bang">
    <thead><tr><th><button type="button" data-xep>Ưu tiên</button></th><th><button type="button" data-xep>Mã</button></th><th>Người gửi</th><th><button type="button" data-xep>Khu vực</button></th><th><button type="button" data-xep>Số người</button></th><th>Nhu cầu</th><th><button type="button" data-xep>Gửi lúc</button></th><th>Trạng thái</th><th><span class="an">Thao tác</span></th></tr></thead>
    <tbody>
    <% foreach (var y in DanhSach) { int d = Diem(y); string tt = y.Gt("trangThai"); %>
      <tr>
        <td data-gt="<%= d %>"><span class="diem-ut <%= NghiepVu.LopUuTien(d) %>" title="<%: NghiepVu.MucUuTien(d) %>"><%= d %></span></td>
        <td class="ma"><%: y.Ma() %></td>
        <td><strong><%: y.Gt("hoTen") %></strong><small><%: y.Gt("sdt") %><% if (y.Gt("nguon") != "Web") { %>, <%: NghiepVu.Nhan(y.Gt("nguon")).ToLower() %><% } %></small></td>
        <td><%: KhuVuc[y.Gt("maKV")] %></td>
        <td class="so" data-gt="<%= y.So("soNguoi") %>"><%= y.So("soNguoi") %></td>
        <td><%: y.Gt("nhuCau") %></td>
        <td data-gt="<%: y.Gt("ngayGui") %>"><%= NgayVn(y.Ngay("ngayGui")) %></td>
        <td><%= TheTrangThai(tt) %></td>
        <td class="viec">
          <% if (tt == "ChoDuyet") { %><button type="button" class="nut chinh nho" data-lam="duyet" data-khoa="<%: y.Ma() %>">Duyệt</button><% } %>
          <% if (tt == "DaDuyet") { %><a class="nut chinh nho" href="LapPhieu.aspx?yc=<%: y.Ma() %>">Lập phiếu</a><% } %>
          <a class="nut phu nho" href="YeuCau.aspx?<%= Tt == "" ? "" : "tt=" + Tt + "&amp;" %>xem=<%: y.Ma() %>">Xem</a>
        </td>
      </tr>
    <% } %>
    </tbody></table>
    <p class="trong" data-trong <%= DanhSach.Count > 0 ? "hidden" : "" %>>Không có yêu cầu nào ở mục này.</p>
  </div>
  <div class="phan-trang" data-trang></div>
</section>

<% if (Xem != null) { int d = Diem(Xem); string tt = Xem.Gt("trangThai"); %>
<dialog class="hop ngan-keo" data-mo-ngay>
  <h2><%: Xem.Ma() %>: <%: Xem.Gt("hoTen") %></h2>
  <p><%= TheTrangThai(tt) %> <span class="the-nho <%= NghiepVu.LopUuTien(d) %>"><%: NghiepVu.MucUuTien(d) %>, <%= d %> điểm</span></p>
  <dl class="chi-tiet">
    <dt>Điện thoại</dt><dd><a href="tel:<%: Xem.Gt("sdt") %>"><%: Xem.Gt("sdt") %></a></dd>
    <dt>Địa chỉ</dt><dd><%: Xem.Gt("diaChi") %>, <%: KhuVuc[Xem.Gt("maKV")] %></dd>
    <dt>Số người</dt><dd><%= Xem.So("soNguoi") %> (trẻ em <%= Xem.So("treEm") %>, người già <%= Xem.So("nguoiGia") %>, người bệnh <%= Xem.So("nguoiBenh") %>)</dd>
    <dt>Nhu cầu</dt><dd><%: Xem.Gt("nhuCau") %></dd>
    <dt>Gửi lúc</dt><dd><%= NgayVn(Xem.Ngay("ngayGui")) %></dd>
    <dt>Nguồn tin</dt><dd><%: NghiepVu.Nhan(Xem.Gt("nguon")) %></dd>
    <% if (Xem.Gt("ghiChu") != "") { %><dt>Ghi chú</dt><dd><%: Xem.Gt("ghiChu") %></dd><% } %>
    <% foreach (var p in PhieuCuaXem) { %><dt>Phiếu cấp</dt><dd><a href="InPhieu.ashx?ma=<%: p.Ma() %>" target="_blank" rel="noopener"><%: p.Ma() %></a> <%= TheTrangThai(p.Gt("trangThai")) %></dd><% } %>
  </dl>
  <% if (tt == "ChoDuyet" || tt == "DaDuyet") { %>
    <% if (GoiY.Count > 0) { %><h3>Điểm sơ tán phù hợp</h3><ol class="goi-y"><% foreach (var g in GoiY) { %><li><strong><%: g.Diem.Gt("ten") %></strong><span>Khoảng <%= g.Km.ToString("0.0") %> km, còn <%= g.ConCho %> chỗ</span></li><% } %></ol><% } %>
  <% } %>
  <% if (tt == "ChoDuyet") { %><label>Lý do nếu từ chối<input name="lyDo" id="lyDo" maxlength="300" placeholder="Người gửi sẽ thấy nội dung này"></label><% } %>
  <div class="hang-nut">
    <button type="button" class="nut phu" data-dong>Đóng</button>
    <% if (tt == "ChoDuyet") { %><button type="button" class="nut nguy" data-lam="tuChoi" data-khoa="<%: Xem.Ma() %>">Từ chối</button><button type="button" class="nut chinh" data-lam="duyet" data-khoa="<%: Xem.Ma() %>">Duyệt</button><% } %>
    <% if (tt == "DaDuyet") { %><a class="nut chinh" href="LapPhieu.aspx?yc=<%: Xem.Ma() %>">Lập phiếu cấp phát</a><% } %>
  </div>
</dialog>
<% } %>
</asp:Content>
