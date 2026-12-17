<%@ Page Title="Đổi mật khẩu | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="DoiMatKhau.aspx.cs" Inherits="CuuTroDaNang.DoiMatKhau" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Đổi mật khẩu</h1></div></div>
<section class="tam rong-vua">
  <% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>
  <label>Mật khẩu hiện tại<input type="password" name="cu" autocomplete="current-password" maxlength="100"></label>
  <label>Mật khẩu mới<input type="password" name="moi" autocomplete="new-password" maxlength="100"><small>Ít nhất 8 ký tự</small></label>
  <label>Nhập lại mật khẩu mới<input type="password" name="lai" autocomplete="new-password" maxlength="100"></label>
  <div class="hang-nut"><button type="button" class="nut chinh" data-lam="doi">Đổi mật khẩu</button></div>
</section>
</asp:Content>
