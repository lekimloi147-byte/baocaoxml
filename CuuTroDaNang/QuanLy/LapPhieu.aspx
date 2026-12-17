<%@ Page Title="Lập phiếu cấp phát | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="LapPhieu.aspx.cs" Inherits="CuuTroDaNang.LapPhieu" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Lập phiếu cho <%: Yc.Ma() %></h1><p><%: Yc.Gt("hoTen") %>, <%= Yc.So("soNguoi") %> người, <%: Yc.Gt("diaChi") %>, <%: TenKV %>. Cần: <%: Yc.Gt("nhuCau") %>.</p></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>
<% if (TinhNguyenVien.Count == 0) { %><p class="loi">Không có tình nguyện viên nào đang sẵn sàng. Hãy cập nhật ở trang <a href="TinhNguyenVien.aspx">Tình nguyện viên</a>.</p><% } %>
<section class="tam">
  <label class="rong-vua">Người giao hàng
    <select name="maTNV"><% foreach (var t in TinhNguyenVien) { %><option value="<%: t.Ma() %>" <%= t.Ma() == Request.Form["maTNV"] ? "selected" : "" %>><%: t.Gt("hoTen") %> (<%: KhuVuc[t.Gt("maKV")] %><%: t.Gt("maKV") == Yc.Gt("maKV") ? ", cùng khu vực" : "" %>)</option><% } %></select></label>
  <div class="cuon"><table class="bang">
    <thead><tr><th>Mặt hàng</th><th>Nhóm</th><th>Còn trong kho</th><th>Gợi ý</th><th>Số lượng cấp</th></tr></thead>
    <tbody><% foreach (var h in HangHoa) { int g = GoiYSoLuong(h); %>
      <tr><td><strong><%: h.Gt("ten") %></strong></td><td><%: h.Gt("nhom") %></td><td class="so"><%= h.So("tonKho") %> <%: h.Gt("donVi") %></td><td class="so"><%= g %></td>
      <td><label><span class="an">Số lượng <%: h.Gt("ten") %></span><input type="number" class="o-sl" name="sl_<%: h.Ma() %>" min="0" max="<%= h.So("tonKho") %>" step="1" value="<%: IsPostBack ? Request.Form["sl_" + h.Ma()] : "" %>" data-goi-y="<%= HopNhuCau(h) ? g : 0 %>"></label></td></tr>
    <% } %></tbody></table></div>
  <div class="hang-nut"><a class="nut phu" href="YeuCau.aspx">Quay lại</a><button type="button" class="nut phu" id="dienGoiY">Điền theo gợi ý</button><button type="button" class="nut chinh" data-lam="lap" data-khoa="<%: Yc.Ma() %>" <%= TinhNguyenVien.Count == 0 ? "disabled" : "" %>>Lập phiếu</button></div>
</section>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script>
dienGoiY.onclick = () => document.querySelectorAll('.o-sl').forEach((o, i) => { const n = Math.min(+o.dataset.goiY, +o.max); o.value = n || ''; if (n) { o.classList.remove('vua-dien'); setTimeout(() => o.classList.add('vua-dien'), i * 40); } });
</script>
</asp:Content>
