<%@ Control Language="C#" %>
<script runat="server">
    // Bảng dữ liệu kèm form thêm, sửa, xóa. Dùng chung cho mọi trang kế thừa TrangDanhMuc.
    TrangDanhMuc T { get { return (TrangDanhMuc)Page; } }
</script>
<div class="dau-ql">
  <div><h1><%: T.Bang.TieuDe %></h1><% if (T.MoTa != "") { %><p><%: T.MoTa %></p><% } %></div>
  <div class="hang-nut"><% if (T.CoIn) { %><a class="nut phu" href="Xuat.ashx?bang=<%= T.TenBang %>" target="_blank" rel="noopener">Bản in (XSLT)</a><% } %><button type="button" class="nut chinh" data-mo-form>Thêm mới</button></div>
</div>
<% var ds = T.DuLieu; var cot = T.DanhSachO.Where(x => x.TrenBang).ToArray(); var loc = T.DanhSachO.FirstOrDefault(x => x.Ten == T.LoaiLoc); %>
<section class="tam" data-bang>
  <div class="thanh-tim">
    <label class="o-tim"><span class="an">Tìm kiếm</span><input type="search" placeholder="Tìm trong <%= ds.Count %> bản ghi" data-tim></label>
    <% if (loc != null) { %><label><span class="an">Lọc theo <%: loc.Nhan %></span><select data-loc><option value="">Tất cả <%: loc.Nhan.ToLower() %></option><% foreach (var k in loc.Chon()) { %><option value="<%: k.Key %>"><%: k.Value %></option><% } %></select></label><% } %>
  </div>
  <div class="cuon">
    <table class="bang">
      <thead><tr><th><button type="button" data-xep>Mã</button></th><% foreach (var o in cot) { %><th><button type="button" data-xep><%: o.Nhan %></button></th><% } %><th><span class="an">Thao tác</span></th></tr></thead>
      <tbody>
        <% foreach (var e in ds) { %>
        <tr data-loc-gt="<%: loc == null ? "" : e.Gt(loc.Ten) %>">
          <td class="ma"><%: e.Ma() %></td>
          <% foreach (var o in cot) { %><td <%= o.Loai == "number" ? "class=\"so\" data-gt=\"" + HttpUtility.HtmlAttributeEncode(e.Gt(o.Ten)) + "\"" : o.Loai == "datetime-local" ? "data-gt=\"" + HttpUtility.HtmlAttributeEncode(e.Gt(o.Ten)) + "\"" : "" %>><%= T.HienO(o, e) %></td><% } %>
          <td class="viec"><%= T.NutThem(e) %><button type="button" class="nut phu nho" data-sua="<%: e.Ma() %>" data-ban-ghi="<%: T.Json(e) %>">Sửa</button><button type="button" class="nut phu nho" data-lam="xoa" data-khoa="<%: e.Ma() %>" data-hoi="Xóa <%: e.Ma() %>?" data-hoi-nd="Bản ghi sẽ bị xóa khỏi file XML và không lấy lại được từ trang này." data-hoi-co="Xóa">Xóa</button></td>
        </tr>
        <% } %>
      </tbody>
    </table>
    <p class="trong" data-trong <%= ds.Count > 0 ? "hidden" : "" %>>Không có bản ghi nào. Đổi từ khóa hoặc bấm “Thêm mới”.</p>
  </div>
  <div class="phan-trang" data-trang></div>
</section>

<dialog class="hop" id="hopForm" data-ten="<%: T.Bang.TieuDe.ToLower() %>" <%= T.LoiForm != null && Request.Form["hanhDong"] == "luu" ? "data-mo-lai=\"" + HttpUtility.HtmlAttributeEncode(T.JsonVuaNhap()) + "\" data-khoa-cu=\"" + HttpUtility.HtmlAttributeEncode(Request.Form["khoa"]) + "\"" : "" %>>
  <h2 id="formTieuDe"></h2>
  <% if (T.LoiForm != null) { %><p class="loi" role="alert" data-loi><%: T.LoiForm %></p><% } %>
  <div class="luoi-form">
    <% foreach (var o in T.DanhSachO) { %>
    <% if (o.Loai == "checkbox") { %><label class="tich <%= o.Rong ? "rong" : "" %>"><input type="checkbox" name="f_<%= o.Ten %>" value="true" data-md="<%: o.MacDinh %>"><span><%: o.Nhan %></span></label>
    <% } else { %>
    <label class="<%= o.Rong ? "rong" : "" %>"><%: o.Nhan %><%= o.BatBuoc ? "" : " (không bắt buộc)" %>
      <% if (o.Chon != null) { %><select name="f_<%= o.Ten %>" data-md="<%: o.MacDinh %>" <%= o.BatBuoc ? "required" : "" %>><% foreach (var k in o.Chon()) { %><option value="<%: k.Key %>"><%: k.Value %></option><% } %></select>
      <% } else if (o.Loai == "textarea") { %><textarea name="f_<%= o.Ten %>" rows="3" maxlength="900" data-md="" <%= o.BatBuoc ? "required" : "" %>></textarea>
      <% } else { %><input type="<%= o.Loai %>" name="f_<%= o.Ten %>" data-md="<%: o.MacDinh %>" <%= o.Loai == "number" ? "step=\"any\" min=\"0\"" : "maxlength=\"150\"" %> <%= o.Loai == "password" ? "autocomplete=\"new-password\"" : "autocomplete=\"off\"" %> <%= o.BatBuoc ? "required" : "" %>><% } %>
      <% if (o.GoiY != null) { %><small><%: o.GoiY %></small><% } %>
    </label>
    <% } } %>
  </div>
  <div class="hang-nut"><button type="button" class="nut phu" data-dong>Đóng</button><button type="button" class="nut chinh" data-luu>Lưu</button></div>
</dialog>
<% if (T.LoiForm != null && Request.Form["hanhDong"] != "luu") { %><p class="loi" role="alert"><%: T.LoiForm %></p><% } %>
