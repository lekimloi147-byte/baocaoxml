<%@ Page Title="Trang chủ | Cứu trợ Đà Nẵng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="CuuTroDaNang.TrangChu" EnableViewState="false" %>
<asp:Content ContentPlaceHolderID="Dau" runat="server">
<link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" integrity="sha256-p4NxAoJBhIIN+hmNHrzRCf9tD/miZyoHS5obTRR9BMY=" crossorigin="">
</asp:Content>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<section class="mo-dau cap-<%= CapCao %>">
  <div class="khung">
    <% if (CanhBao.Count > 0) { var c = CanhBao[0]; %>
    <p class="cap-lon"><i></i>Cấp <%= CapCao %>, rủi ro <%: NghiepVu.TenCap(CapCao) %></p>
    <h1><%: c.Gt("tieuDe") %></h1>
    <p class="dan-giai"><%: c.Gt("noiDung") %></p>
    <% } else { %>
    <h1>Hiện không có cảnh báo thiên tai</h1>
    <p class="dan-giai">Bạn vẫn có thể xem trước điểm sơ tán gần nhà và gửi yêu cầu khi cần hỗ trợ.</p>
    <% } %>
    <p class="hang-nut"><a class="nut chinh" href="GuiYeuCau.aspx">Gửi yêu cầu cứu trợ</a><a class="nut kinh" href="DiemSoTan.aspx">Tìm điểm sơ tán</a></p>
  </div>
  <div class="song" aria-hidden="true"><i></i><i></i><i></i></div>
</section>

<section class="khung khoi">
  <div class="so-lieu">
    <div><b data-dem="<%= CanhBao.Count %>"><%= CanhBao.Count %></b><span>cảnh báo đang có hiệu lực</span></div>
    <div><b data-dem="<%= DiemMo.Count %>"><%= DiemMo.Count %></b><span>điểm sơ tán đang mở</span></div>
    <div><b data-dem="<%= ConCho %>"><%= ConCho %></b><span>chỗ còn trống</span></div>
    <div><b data-dem="<%= DaHoTro %>"><%= DaHoTro %></b><span>yêu cầu đã hỗ trợ xong</span></div>
  </div>
</section>

<section class="khung khoi">
  <div class="tieu-de-khoi"><h2>Bản đồ cảnh báo và điểm sơ tán</h2></div>
  <div class="ban-do" id="banDo" data-url="BanDo.ashx"><p>Bản đồ cần kết nối mạng. Bạn có thể xem danh sách tại trang <a href="DiemSoTan.aspx">Điểm sơ tán</a>.</p></div>
  <ul class="chu-giai"><% for (int i = 1; i <= 5; i++) { %><li><i class="nen-cap-<%= i %>"></i>Cấp <%= i %></li><% } %><li><i class="diem"></i>Điểm sơ tán</li></ul>
</section>

<section class="khung khoi">
  <div class="tieu-de-khoi"><h2>Cảnh báo đang có hiệu lực</h2><a href="CanhBao.aspx">Xem tất cả</a></div>
  <% if (CanhBao.Count == 0) { %><p class="trong">Chưa có cảnh báo nào. Trang sẽ hiện ngay khi có tin mới.</p><% } %>
  <div class="luoi-tin">
    <% foreach (var c in CanhBao.Take(4)) { %>
    <a class="tin hien-dan" href="CanhBao.aspx#<%: c.Ma() %>">
      <span class="o-cap nen-cap-<%= c.So("capDo") %>"><%= c.So("capDo") %></span>
      <span><small><%: c.Gt("loai") %>, <%: KhuVuc[c.Gt("maKV")] %></small><strong><%: c.Gt("tieuDe") %></strong></span>
    </a>
    <% } %>
  </div>
</section>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js" integrity="sha256-20nQCchB9co0qIjJZRGuk2/Z9VM+kNiyxNV1lvTlZBo=" crossorigin=""></script>
<script src="Scripts/ban-do.js"></script>
</asp:Content>
