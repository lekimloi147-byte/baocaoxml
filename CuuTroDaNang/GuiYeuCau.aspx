<%@ Page Title="Gửi yêu cầu cứu trợ | Cứu trợ Đà Nẵng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GuiYeuCau.aspx.cs" Inherits="CuuTroDaNang.GuiYeuCau" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<section class="khung khoi dau hep">
  <h1>Gửi yêu cầu cứu trợ</h1>
  <p class="dan-giai">Nếu đang nguy hiểm đến tính mạng, hãy gọi <a href="tel:112">112</a> ngay thay vì điền form. Mất mạng giữa chừng thì cứ bấm gửi, máy sẽ giữ lại và tự gửi khi có mạng.</p>
  <div id="trenMay" aria-live="polite"></div>
  <p class="loi" role="alert" id="loiGui" <%= Loi == null ? "hidden" : "" %>><%: Loi %></p>
  <form runat="server" id="mauGui" clientidmode="Static" class="form-lon">
    <uc:FormYeuCau runat="server" />
    <button class="nut chinh lon">Gửi yêu cầu</button>
  </form>
</section>
</asp:Content>
