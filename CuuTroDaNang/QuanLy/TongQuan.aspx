<%@ Page Title="Tổng quan | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="TongQuan.aspx.cs" Inherits="CuuTroDaNang.TongQuan" %>
<asp:Content ContentPlaceHolderID="Dau" runat="server">
<link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" integrity="sha256-p4NxAoJBhIIN+hmNHrzRCf9tD/miZyoHS5obTRR9BMY=" crossorigin="">
</asp:Content>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Tổng quan</h1><p>Số liệu tự cập nhật mỗi 10 giây. <span id="lucCapNhat"></span></p></div>
  <div class="hang-nut"><a class="nut chinh" href="YeuCau.aspx">Xử lý yêu cầu</a></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>

<section class="bon-o" id="bonO" data-moi="<%: Th.moiNhat %>">
  <a class="o-so nhan" href="YeuCau.aspx?tt=ChoDuyet"><span>Yêu cầu chờ duyệt</span><b data-so="choDuyet" data-dem="<%= Th.choDuyet %>"><%= Th.choDuyet %></b><small><em data-so="dangGiao"><%= Th.dangGiao %></em> đang giao</small></a>
  <a class="o-so" href="DiemSoTan.aspx"><span>Người đang sơ tán</span><b data-so="nguoiSoTan" data-dem="<%= Th.nguoiSoTan %>"><%= Th.nguoiSoTan %></b><small>Còn <em data-so="conCho"><%= Th.conCho.ToString("N0") %></em> chỗ trống</small></a>
  <a class="o-so" href="HangHoa.aspx"><span>Mặt hàng sắp hết</span><b data-so="hangThieu" data-dem="<%= Th.hangThieu %>"><%= Th.hangThieu %></b><small>Chạm ngưỡng báo</small></a>
  <a class="o-so" href="CanhBao.aspx"><span>Cảnh báo đang phát</span><b data-so="canhBao" data-dem="<%= Th.canhBao %>"><%= Th.canhBao %></b><small>Cao nhất: cấp <em data-so="capCao"><%= Th.capCao %></em></small></a>
</section>

<div class="hai-phan">
  <section class="tam">
    <h2>Cần xử lý trước</h2>
    <% if (CanXuLy.Count == 0) { %><p class="trong">Không còn yêu cầu nào đang chờ.</p><% } %>
    <ol class="uu-tien">
      <% foreach (var y in CanXuLy) { int d = Diem(y); %>
      <li><a href="YeuCau.aspx?xem=<%: y.Ma() %>"><span class="diem-ut <%= NghiepVu.LopUuTien(d) %>" title="Điểm ưu tiên"><%= d %></span><span><strong><%: y.Gt("hoTen") %>, <%= y.So("soNguoi") %> người</strong><small><%: KhuVuc[y.Gt("maKV")] %>. <%: y.Gt("nhuCau") %></small></span><%= TheTrangThai(y.Gt("trangThai")) %></a></li>
      <% } %>
    </ol>
  </section>
  <section class="tam">
    <h2>Yêu cầu theo trạng thái</h2>
    <%= BieuDoTrangThai %>
  </section>
</div>

<section class="tam">
  <h2>Bản đồ điều phối</h2>
  <div class="ban-do" id="banDo" data-url="../BanDo.ashx"><p>Bản đồ cần kết nối mạng.</p></div>
  <ul class="chu-giai"><% for (int i = 1; i <= 5; i++) { %><li><i class="nen-cap-<%= i %>"></i>Cấp <%= i %></li><% } %><li><i class="diem"></i>Điểm sơ tán</li><li><i class="yc"></i>Yêu cầu chưa xong</li></ul>
</section>

<div class="hai-phan deu">
  <section class="tam"><h2>Số người cần giúp theo khu vực</h2><%= BieuDoKhuVuc %></section>
  <section class="tam"><h2>Hàng đã cấp phát</h2><%= BieuDoHang %></section>
</div>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js" integrity="sha256-20nQCchB9co0qIjJZRGuk2/Z9VM+kNiyxNV1lvTlZBo=" crossorigin=""></script>
<script src="../Scripts/ban-do.js"></script>
<script src="../Scripts/tong-quan.js"></script>
</asp:Content>
