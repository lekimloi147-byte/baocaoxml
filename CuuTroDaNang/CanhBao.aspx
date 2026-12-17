<%@ Page Title="Cảnh báo thiên tai | Cứu trợ Đà Nẵng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CanhBao.aspx.cs" Inherits="CuuTroDaNang.TrangCanhBao" EnableViewState="false" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<section class="khung khoi dau">
  <h1>Cảnh báo thiên tai</h1>
  <p class="dan-giai">Theo dõi tin mới bằng ứng dụng đọc tin: <a href="Rss.ashx">đăng ký RSS</a>.</p>
  <div class="bo-loc">
    <label>Khu vực <select id="locKV"><option value="">Tất cả khu vực</option><% foreach (var k in KhuVuc) { %><option value="<%: k.Key %>"><%: k.Value %></option><% } %></select></label>
    <label>Từ cấp <select id="locCap"><% for (int i = 1; i <= 5; i++) { %><option value="<%= i %>">Cấp <%= i %> (<%: NghiepVu.TenCap(i) %>)</option><% } %></select></label>
  </div>
  <div id="dsTin">
    <% foreach (var c in DanhSach) { bool mo = NghiepVu.DangHieuLuc(c); %>
    <article class="tin-lon hien-dan <%= mo ? "" : "het" %>" id="<%: c.Ma() %>" data-kv="<%: c.Gt("maKV") %>" data-cap="<%= c.So("capDo") %>">
      <span class="o-cap nen-cap-<%= c.So("capDo") %>"><%= c.So("capDo") %></span>
      <div>
        <small><%: c.Gt("loai") %>, <%: KhuVuc[c.Gt("maKV")] %><%= mo ? "" : " (đã kết thúc)" %></small>
        <h2><%: c.Gt("tieuDe") %></h2>
        <p><%: c.Gt("noiDung") %></p>
        <p class="nho">Từ <%: c.Ngay("batDau").ToString("HH:mm dd/MM/yyyy") %> đến <%: c.Ngay("ketThuc").ToString("HH:mm dd/MM/yyyy") %>. <a href="Cap.ashx?ma=<%: c.Ma() %>">Xem dạng CAP (XML)</a></p>
      </div>
    </article>
    <% } %>
  </div>
  <p class="trong" id="khongCo" <%= DanhSach.Count > 0 ? "hidden" : "" %>>Không có cảnh báo nào khớp với lựa chọn của bạn.</p>
</section>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script>
(() => {
  const loc = () => {
    let n = 0;
    document.querySelectorAll('.tin-lon').forEach(t => { const ok = (!locKV.value || t.dataset.kv === locKV.value) && +t.dataset.cap >= +locCap.value; t.hidden = !ok; n += ok; });
    khongCo.hidden = n > 0;
  };
  locKV.onchange = locCap.onchange = loc; loc();
})();
</script>
</asp:Content>
