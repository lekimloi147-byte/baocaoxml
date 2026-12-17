<%@ Control Language="C#" %>
<script runat="server">
    // Các ô của một yêu cầu cứu trợ. Dùng chung cho trang người dân và trang cán bộ nhập hộ.
    public bool CanBo { get; set; }
    string V(string ten, string macDinh = "") { return IsPostBack ? Request.Form[ten] : macDinh; }
    bool DaChon(string ten, string n) { return (Request.Form.GetValues(ten) ?? new string[0]).Contains(n); }
</script>
<% if (CanBo) { %>
<fieldset>
  <legend>Ai báo tin?</legend>
  <div class="o-chon"><% foreach (var n in NghiepVu.NguonNhapHo) { %><label><input type="radio" name="nguon" value="<%= n %>" required <%= DaChon("nguon", n) ? "checked" : "" %>><span><%: NghiepVu.Nhan(n) %></span></label><% } %></div>
  <label>Tên người báo (không bắt buộc)<input name="nguoiBao" maxlength="80" autocomplete="off" placeholder="Điền khi người báo không phải người cần giúp" value="<%: V("nguoiBao") %>"></label>
</fieldset>
<% } %>
<fieldset>
  <legend><%= CanBo ? "Người cần giúp" : "Liên hệ" %></legend>
  <div class="hai-cot">
    <label>Họ và tên<input name="hoTen" maxlength="60" required autocomplete="<%= CanBo ? "off" : "name" %>" value="<%: V("hoTen") %>"></label>
    <label>Số điện thoại<input name="sdt" type="tel" inputmode="numeric" required autocomplete="<%= CanBo ? "off" : "tel" %>" pattern="0[0-9 .]{9,13}" title="10 chữ số, bắt đầu bằng số 0" value="<%: V("sdt") %>"><small><%= CanBo ? "10 chữ số. Không có máy thì ghi số của người báo." : "10 chữ số, dùng để tra cứu lại yêu cầu" %></small></label>
    <label>Khu vực<select name="maKV" required><option value="">Chọn khu vực</option><% foreach (var k in KhoXml.TuDien("KhuVuc", "ten")) { %><option value="<%: k.Key %>" <%= k.Key == V("maKV") ? "selected" : "" %>><%: k.Value %></option><% } %></select></label>
    <label>Địa chỉ cụ thể<input name="diaChi" maxlength="150" required placeholder="Ví dụ: Tổ 12, gần bến cá" value="<%: V("diaChi") %>"></label>
  </div>
</fieldset>
<fieldset>
  <legend>Số người cần giúp</legend>
  <div class="bon-cot">
    <label>Tổng số người<input name="soNguoi" type="number" min="1" max="500" required value="<%: V("soNguoi", "1") %>"></label>
    <label>Trẻ em<input name="treEm" type="number" min="0" max="500" value="<%: V("treEm", "0") %>"></label>
    <label>Người già<input name="nguoiGia" type="number" min="0" max="500" value="<%: V("nguoiGia", "0") %>"></label>
    <label>Người bệnh<input name="nguoiBenh" type="number" min="0" max="500" value="<%: V("nguoiBenh", "0") %>"></label>
  </div>
</fieldset>
<fieldset>
  <legend><%= CanBo ? "Họ đang cần gì?" : "Bạn đang cần gì?" %></legend>
  <div class="o-chon"><% foreach (var n in NghiepVu.NhuCau) { %><label><input type="checkbox" name="nhuCau" value="<%: n %>" <%= DaChon("nhuCau", n) ? "checked" : "" %>><span><%: n %></span></label><% } %></div>
  <label>Ghi chú thêm (không bắt buộc)<textarea name="ghiChu" maxlength="500" rows="3" placeholder="Ví dụ: đường vào bị ngập, cần xuồng"><%: V("ghiChu") %></textarea></label>
</fieldset>
