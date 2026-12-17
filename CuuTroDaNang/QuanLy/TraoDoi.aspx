<%@ Page Title="Trao đổi dữ liệu | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="TraoDoi.aspx.cs" Inherits="CuuTroDaNang.TraoDoi" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Trao đổi dữ liệu</h1><p>Khi phường mất mạng: phường ghi nhận trên máy riêng, xuất file XML, chép USB về trung tâm để gộp vào.</p></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>
<div class="hai-phan deu">
  <section class="tam">
    <h2>Ở phường: xuất file</h2>
    <p>File chỉ gồm yêu cầu chờ duyệt và đã duyệt. Gửi file đi rồi thì để trung tâm xử lý, tránh hai nơi cùng giao.</p>
    <label>Khu vực<select id="kvXuat"><option value="">Tất cả khu vực (<%= ChuaXuLy.Count %> yêu cầu)</option><% foreach (var k in KhuVuc) { int n = ChuaXuLy.Count(y => y.Gt("maKV") == k.Key); if (n == 0) continue; %><option value="<%: k.Key %>"><%: k.Value %> (<%= n %> yêu cầu)</option><% } %></select></label>
    <div class="hang-nut"><a class="nut chinh" id="nutXuat" href="Xuat.ashx?kieu=goi">Xuất file XML</a></div>
  </section>
  <section class="tam">
    <h2>Ở trung tâm: nhận file</h2>
    <p>File được kiểm tra theo YeuCau.xsd rồi so với dữ liệu đang có. Chưa ghi gì cho tới khi bạn bấm gộp.</p>
    <label>File XML, tối đa 2 MB<input type="file" name="fileXml" accept=".xml,text/xml,application/xml"></label>
    <div class="hang-nut"><a class="nut phu" href="../Content/mau/YeuCau-phuong-gui.xml" download>Tải file mẫu để thử</a><button type="button" class="nut chinh" data-lam="xem">Kiểm tra file</button></div>
  </section>
</div>

<% if (LoiFile != null) { %>
<section class="tam" id="ketQua"><p class="loi" role="alert">File <strong><%: TenFile %></strong> có <%= LoiFile.Count %> lỗi nên chưa gộp được.</p>
  <ol class="ds-loi"><% foreach (var l in LoiFile) { %><li><span>Dòng <%= l.Dong %></span><div><%: l.ThongBao %><% if (l.NoiDungDong != "") { %><code><%: l.NoiDungDong %></code><% } %></div></li><% } %></ol></section>
<% } %>

<% if (Dongs != null) { %>
<section class="tam" id="ketQua">
  <h2><%: TenFile %>: <%= Dongs.Count %> yêu cầu, <%= Dongs.Count(d => d.Loai == GopYeuCau.Loai.Moi) %> mới</h2>
  <div class="cuon"><table class="bang">
    <thead><tr><th>Gộp</th><th>Mã nơi gửi</th><th>Người gửi</th><th>Khu vực</th><th>Số người</th><th>Nhu cầu</th><th>Gửi lúc</th><th>Kết quả so</th></tr></thead>
    <tbody><% foreach (var d in Dongs) { var y = d.Yc; bool duoc = d.Loai == GopYeuCau.Loai.Moi || d.Loai == GopYeuCau.Loai.NghiTrung; %>
      <tr><td><% if (duoc) { %><input type="checkbox" class="o-gop" name="chon" value="<%: y.Gt("maGoc") %>" aria-label="Gộp <%: y.Ma() %>" <%= d.Loai == GopYeuCau.Loai.Moi ? "checked" : "" %>><% } %></td>
      <td class="ma"><%: y.Ma() %></td><td><strong><%: y.Gt("hoTen") %></strong><small><%: y.Gt("sdt") %></small></td><td><%: KhuVuc.ContainsKey(y.Gt("maKV")) ? KhuVuc[y.Gt("maKV")] : y.Gt("maKV") %></td>
      <td class="so"><%= y.So("soNguoi") %></td><td><%: y.Gt("nhuCau") %></td><td><%= NgayVn(y.Ngay("ngayGui")) %></td>
      <td><span class="the-nho <%= d.Loai == GopYeuCau.Loai.Moi ? "luc" : d.Loai == GopYeuCau.Loai.NghiTrung ? "cam" : "xam" %>"><%= d.Loai == GopYeuCau.Loai.Moi ? "Mới" : d.Loai == GopYeuCau.Loai.NghiTrung ? "Nghi trùng" : d.Loai == GopYeuCau.Loai.DaCo ? "Đã có" : "Không nhận" %></span><small><%: d.LyDo %></small></td></tr>
    <% } %></tbody></table></div>
  <% if (Dongs.Any(d => d.Loai == GopYeuCau.Loai.NghiTrung)) { %><p>Dòng nghi trùng chưa được chọn sẵn. Hãy gọi hỏi lại, nếu là yêu cầu khác thì đánh dấu để gộp.</p><% } %>
  <div class="hang-nut"><a class="nut phu" href="TraoDoi.aspx">Bỏ qua file này</a><button type="button" class="nut chinh" data-lam="gop">Gộp các dòng đã chọn</button></div>
</section>
<% } %>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script>
kvXuat.onchange = () => nutXuat.href = 'Xuat.ashx?kieu=goi&kv=' + encodeURIComponent(kvXuat.value);
document.getElementById('ketQua')?.scrollIntoView({block: 'start', behavior: 'instant'});
</script>
</asp:Content>
