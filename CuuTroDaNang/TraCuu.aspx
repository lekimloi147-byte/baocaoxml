<%@ Page Title="Tra cứu yêu cầu | Cứu trợ Đà Nẵng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TraCuu.aspx.cs" Inherits="CuuTroDaNang.TraCuu" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<section class="khung khoi dau hep">
  <% if (Moi) { %>
  <div class="thanh-cong hien-dan" role="status"><h1>Đã nhận yêu cầu của bạn</h1><p>Mã yêu cầu là <strong class="ma-lon"><%: Yc.Ma() %></strong>. Hãy ghi lại mã này để tra cứu cùng số điện thoại đã nhập.</p></div>
  <% } else { %>
  <h1>Tra cứu yêu cầu</h1>
  <p class="dan-giai">Nhập mã yêu cầu và số điện thoại đã dùng khi gửi.</p>
  <% } %>
  <% if (Loi != null) { %><p class="loi" role="alert"><%: Loi %></p><% } %>

  <% if (Yc != null) { %>
  <div class="ket-qua">
    <% if (Yc.Gt("trangThai") == "TuChoi") { %>
      <h2>Yêu cầu <%: Yc.Ma() %> không được duyệt</h2>
      <p><%: Yc.Gt("ghiChu") == "" ? "Hãy liên hệ phường, xã để biết thêm." : Yc.Gt("ghiChu") %></p>
    <% } else { %>
      <h2>Yêu cầu <%: Yc.Ma() %>: <%: NghiepVu.Nhan(Yc.Gt("trangThai")).ToLower() %></h2>
      <ol class="tien-trinh" style="--buoc:<%= Buoc %>">
        <% string[] b = { "Đã gửi", "Đã duyệt", "Đang giao", "Hoàn thành" }; for (int i = 0; i < 4; i++) { %><li class="<%= i <= Buoc ? "xong" : "" %>" <%= i == Buoc ? "aria-current=\"step\"" : "" %>><%= b[i] %></li><% } %>
      </ol>
    <% } %>
    <dl class="chi-tiet"><dt>Người gửi</dt><dd><%: Yc.Gt("hoTen") %></dd><dt>Nơi ở</dt><dd><%: Yc.Gt("diaChi") %>, <%: TenKV %></dd><dt>Số người</dt><dd><%= Yc.So("soNguoi") %></dd><dt>Nhu cầu</dt><dd><%: Yc.Gt("nhuCau") %></dd><dt>Gửi lúc</dt><dd><%: Yc.Ngay("ngayGui").ToString("HH:mm dd/MM/yyyy") %></dd></dl>
    <% if (GoiY.Count > 0) { %>
    <h3>Điểm sơ tán nên đến nếu cần rời nhà</h3>
    <ol class="goi-y"><% foreach (var g in GoiY) { %><li><strong><%: g.Diem.Gt("ten") %></strong><span><%: g.Diem.Gt("diaChi") %></span><span>Khoảng <%= g.Km.ToString("0.0") %> km, còn <%= g.ConCho %> chỗ</span><a href="tel:<%: g.Diem.Gt("sdt") %>"><%: g.Diem.Gt("sdt") %></a></li><% } %></ol>
    <% } %>
  </div>
  <% } %>

  <form runat="server" class="bo-loc">
    <label>Mã yêu cầu<input name="ma" maxlength="10" required placeholder="YC001" value="<%: Request.Form["ma"] %>"></label>
    <label>Số điện thoại<input name="sdt" type="tel" maxlength="14" required value="<%: Request.Form["sdt"] %>"></label>
    <button class="nut chinh">Tra cứu</button>
  </form>
</section>
</asp:Content>
