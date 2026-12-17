<%@ Page Title="Công cụ XML | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="CongCuXml.aspx.cs" Inherits="CuuTroDaNang.CongCuXml" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Công cụ XML</h1><p>Kiểm tra theo XSD, nhập và xuất file, thử XPath, đồng bộ với SQL Server.</p></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>

<section class="tam">
  <h2>Các file dữ liệu</h2>
  <div class="cuon"><table class="bang">
    <thead><tr><th>File</th><th>Bản ghi</th><th>Dung lượng</th><th>Kiểm tra theo XSD</th><th><span class="an">Tải về</span></th></tr></thead>
    <tbody><% foreach (var f in Files) { %>
      <tr><td><strong><%: f.Bang.Ten %>.xml</strong><small><%: f.Bang.TieuDe %></small></td><td class="so"><%= f.SoBanGhi %></td><td class="so"><%= (f.KichThuoc / 1024.0).ToString("0.0") %> KB</td>
      <td><% if (f.Loi.Count == 0) { %><span class="the-nho luc">Hợp lệ</span><% } else { %><span class="the-nho do"><%= f.Loi.Count %> lỗi</span><small>Dòng <%= f.Loi[0].Dong %>: <%: f.Loi[0].ThongBao %></small><% } %></td>
      <td class="viec"><% if (f.Bang.Ten != "TaiKhoan") { %><a class="nut phu nho" href="Xuat.ashx?kieu=xml&amp;bang=<%= f.Bang.Ten %>">Tải XML</a><% } %><a class="nut phu nho" href="Xuat.ashx?kieu=xsd&amp;bang=<%= f.Bang.Ten %>" target="_blank" rel="noopener">Xem XSD</a></td></tr>
    <% } %></tbody></table></div>
  <p><% if (LienKet.Count == 0) { %><span class="the-nho luc">Liên kết đúng</span> Mọi mã tham chiếu giữa các file đều tồn tại.<% } else { %><span class="the-nho do"><%= LienKet.Count %> liên kết hỏng</span> <%: LienKet[0] %><% } %></p>
</section>

<section class="tam" id="kiemTra">
  <h2>Kiểm tra file XML theo XSD</h2>
  <p>Chọn một file, hệ thống chỉ ra đúng dòng bị lỗi. Chưa có file để thử? Tải <a href="../Content/mau/HangHoa-loi.xml" download>file hàng hóa có lỗi sẵn</a>.</p>
  <div class="hang-o">
    <label>So với lược đồ<select name="bangKT"><% foreach (var b in LuocDo.TatCa) { if (b.Ten == "TaiKhoan") continue; %><option value="<%= b.Ten %>" <%= b.Ten == (Request.Form["bangKT"] ?? "HangHoa") ? "selected" : "" %>><%: b.TieuDe %> (<%= b.Ten %>.xsd)</option><% } %></select></label>
    <label>File XML, tối đa 2 MB<input type="file" name="fileXml" accept=".xml,text/xml,application/xml"></label>
    <button type="button" class="nut chinh" data-lam="kiemTra">Kiểm tra</button>
    <button type="button" class="nut phu" data-lam="nhap" data-hoi="Nhập file này thay dữ liệu hiện có?" data-hoi-nd="Toàn bộ bảng đang chọn sẽ được thay bằng nội dung trong file. Hệ thống tự sao lưu dữ liệu cũ vào App_Data/SaoLuu." data-hoi-co="Nhập và thay thế">Nhập thay dữ liệu</button>
  </div>
  <% if (KetQuaKT != null) { %>
    <% if (KetQuaKT.Count == 0) { %><p class="tot" role="status">File <strong><%: TenFile %></strong> hợp lệ với lược đồ.</p>
    <% } else { %><p class="loi" role="alert">File <strong><%: TenFile %></strong> có <%= KetQuaKT.Count %> lỗi.</p>
    <ol class="ds-loi"><% foreach (var l in KetQuaKT) { %><li><span>Dòng <%= l.Dong %></span><div><%: l.ThongBao %><% if (l.NoiDungDong != "") { %><code><%: l.NoiDungDong %></code><% } %></div></li><% } %></ol><% } %>
  <% } %>
</section>

<section class="tam" id="xpath">
  <h2>Thử truy vấn XPath</h2>
  <div class="hang-o">
    <label>File<select name="bangXP"><% foreach (var b in LuocDo.TatCa) { if (b.Ten == "TaiKhoan") continue; %><option value="<%= b.Ten %>" <%= b.Ten == (Request.Form["bangXP"] ?? "YeuCau") ? "selected" : "" %>><%= b.Ten %>.xml</option><% } %></select></label>
    <label class="rong">Biểu thức<input name="xpath" maxlength="300" spellcheck="false" value="<%: Request.Unvalidated.Form["xpath"] ?? "//yeuCau[nguoiBenh > 0]" %>"></label>
    <button type="button" class="nut chinh" data-lam="xpath">Chạy</button>
  </div>
  <div class="goi-y-xp"><% foreach (var x in MauXPath) { %><button type="button" class="nut phu nho" data-xp="<%: x[1] %>" data-xp-bang="<%: x[0] %>"><%: x[2] %></button><% } %></div>
  <% if (KetQuaXP != null) { %><p role="status"><%: TomTatXP %></p><% if (KetQuaXP != "") { %><pre class="ma-xml"><%: KetQuaXP %></pre><% } } %>
</section>

<section class="tam" id="sql">
  <h2>Đồng bộ với SQL Server</h2>
  <p>Máy chủ <code><%: DongBoSql.TenMayChu %></code>, cơ sở dữ liệu <code><%: DongBoSql.TenCsdl %></code>.
  <% if (!DaHoiSql) { %>Bấm “So sánh” để xem XML và SQL có khớp nhau không.<% } %></p>
  <div class="hang-nut trai">
    <button type="button" class="nut chinh" data-lam="soSanh">So sánh</button>
    <button type="button" class="nut phu" data-lam="taoCsdl">Tạo cơ sở dữ liệu</button>
    <button type="button" class="nut phu" data-lam="xmlSql" data-hoi="Ghi dữ liệu XML sang SQL?" data-hoi-nd="Dữ liệu trong các bảng SQL sẽ được thay bằng dữ liệu XML hiện tại." data-hoi-co="Ghi sang SQL">XML sang SQL</button>
    <button type="button" class="nut phu" data-lam="sqlXml" data-hoi="Lấy dữ liệu từ SQL về XML?" data-hoi-nd="Các file XML sẽ được thay bằng dữ liệu trong SQL. Hệ thống tự sao lưu file cũ trước." data-hoi-co="Lấy về XML">SQL sang XML</button>
    <a class="nut phu" href="Xuat.ashx?kieu=sql">Tải lệnh tạo bảng</a>
  </div>
  <% if (LoiSql != null) { %><p class="loi" role="alert"><%: LoiSql %></p><% } %>
  <% if (SoSanh != null) { %>
  <div class="cuon"><table class="bang"><thead><tr><th>Bảng</th><th>XML</th><th>SQL</th><th>Chỉ có ở XML</th><th>Chỉ có ở SQL</th><th>Khác nội dung</th><th>Kết quả</th></tr></thead>
  <tbody><% foreach (var s in SoSanh) { %><tr><td><%: s.TieuDe %></td><td class="so"><%= s.SoXml %></td><td class="so"><%= s.SoSql %></td><td class="so"><%= s.ChiXml %></td><td class="so"><%= s.ChiSql %></td><td class="so"><%= s.Khac %></td><td><%= s.Khop ? "<span class=\"the-nho luc\">Khớp</span>" : "<span class=\"the-nho cam\">Lệch</span>" %></td></tr><% } %></tbody></table></div>
  <% } %>
</section>

<section class="tam">
  <h2>Khôi phục dữ liệu mẫu</h2>
  <p>Dùng trước khi thuyết trình: mọi bảng, kể cả tài khoản, quay về dữ liệu ban đầu với thời gian mới. Dữ liệu hiện tại được sao lưu trước.</p>
  <button type="button" class="nut nguy" data-lam="khoiPhuc" data-hoi="Khôi phục dữ liệu mẫu?" data-hoi-nd="Mọi thay đổi, gồm cả tài khoản và mật khẩu đã đổi, sẽ được thay bằng bộ dữ liệu ban đầu." data-hoi-co="Khôi phục">Khôi phục dữ liệu mẫu</button>
</section>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script>
document.querySelectorAll('[data-xp]').forEach(n => n.onclick = () => { const f = mauChinh.elements; f.xpath.value = n.dataset.xp; f.bangXP.value = n.dataset.xpBang; guiViec('xpath', ''); });
mauChinh.elements.xpath.addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); guiViec('xpath', ''); } });
<% if (IsPostBack) { %>(document.getElementById(<%= Request.Form["hanhDong"] == "xpath" ? "'xpath'" : Request.Form["hanhDong"] == "kiemTra" ? "'kiemTra'" : "'sql'" %>) || document.body).scrollIntoView({block: 'start', behavior: 'instant'});<% } %>
</script>
</asp:Content>
