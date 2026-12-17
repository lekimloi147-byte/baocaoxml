<%@ Page Title="Nhập hộ yêu cầu | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="NhapHo.aspx.cs" Inherits="CuuTroDaNang.NhapHo" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
<div class="dau-ql"><div><h1>Nhập hộ yêu cầu</h1><p>Dùng khi người dân không vào được mạng và báo qua điện thoại, bộ đàm, tổ trưởng hoặc đến tận nơi.</p></div></div>
<% if (LoiForm != null) { %><p class="loi" role="alert"><%: LoiForm %></p><% } %>
<% if (Trung != null) { %><p class="loi" role="alert">Số điện thoại này đã có yêu cầu <a href="YeuCau.aspx?xem=<%: Trung.Ma() %>" target="_blank" rel="noopener"><%: Trung.Ma() %></a> của <%: Trung.Gt("hoTen") %> (<%: NghiepVu.Nhan(Trung.Gt("trangThai")).ToLower() %>). Kiểm tra lại, nếu đúng là yêu cầu khác thì bấm “Vẫn lưu”.</p><input type="hidden" name="vanLuu" value="<%: Trung.Ma() %>"><% } %>
<section class="tam form-vua">
  <input type="hidden" name="maGoc" value="<%: MaGoc %>">
  <uc:FormYeuCau runat="server" CanBo="true" />
  <div class="hang-nut"><a class="nut phu" href="YeuCau.aspx">Quay lại</a><button type="button" class="nut chinh" data-lam="nhapHo" data-kiem><%= Trung == null ? "Lưu yêu cầu" : "Vẫn lưu" %></button></div>
</section>
</asp:Content>
