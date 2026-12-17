<%@ Page Title="Điểm sơ tán | Cứu trợ Đà Nẵng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DiemSoTan.aspx.cs" Inherits="CuuTroDaNang.TrangDiemSoTan" EnableViewState="false" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<section class="khung khoi dau">
  <h1>Điểm sơ tán</h1>
  <p class="dan-giai">Chọn nơi bạn đang ở và số người, trang sẽ xếp các điểm còn đủ chỗ theo thứ tự nên đến trước.</p>
  <form class="bo-loc" method="get">
    <label>Bạn đang ở <select name="kv"><option value="">Chọn khu vực</option><% foreach (var k in KhuVuc) { %><option value="<%: k.Key %>" <%= k.Key == Kv ? "selected" : "" %>><%: k.Value %></option><% } %></select></label>
    <label>Số người <input type="number" name="so" min="1" max="500" value="<%= SoNguoi %>"></label>
    <button class="nut chinh">Tìm điểm phù hợp</button>
  </form>
  <% if (GoiY != null) { %>
    <h2><%= GoiY.Count == 0 ? "Chưa có điểm nào đủ chỗ" : "Nên đến" %></h2>
    <% if (GoiY.Count == 0) { %><p class="trong">Không có điểm đang mở nào còn đủ chỗ cho <%= SoNguoi %> người. Hãy chia nhóm nhỏ hơn hoặc gọi 112.</p><% } %>
    <ol class="goi-y">
    <% foreach (var g in GoiY) { %>
      <li class="hien-dan"><strong><%: g.Diem.Gt("ten") %></strong><span><%: g.Diem.Gt("diaChi") %></span><span>Cách trung tâm khu vực khoảng <%= g.Km.ToString("0.0") %> km, còn <%= g.ConCho %> chỗ</span><a href="tel:<%: g.Diem.Gt("sdt") %>"><%: g.Diem.Gt("sdt") %></a></li>
    <% } %>
    </ol>
  <% } %>
  <h2>Tất cả điểm sơ tán</h2>
  <div class="luoi-diem">
    <% foreach (var d in DanhSach) { int sc = d.So("sucChua"), sn = d.So("soNguoi"), pt = sc == 0 ? 0 : sn * 100 / sc; bool mo = d.Gt("trangThai") == "MoCua"; %>
    <article class="diem-so-tan hien-dan <%= mo ? "" : "het" %>">
      <h3><%: d.Gt("ten") %></h3>
      <p><%: d.Gt("diaChi") %></p>
      <div class="thanh-cho <%= pt >= 90 ? "day" : pt >= 70 ? "gan-day" : "" %>" role="img" aria-label="Đã dùng <%= pt %>%"><i style="--p:<%= pt %>%"></i></div>
      <p class="nho"><%= mo ? (sc - sn) + " chỗ trống trên " + sc : "Chưa mở cửa" %></p>
    </article>
    <% } %>
  </div>
</section>
</asp:Content>
