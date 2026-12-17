<%@ Page Title="Hàng cứu trợ | Quản lý cứu trợ" Language="C#" MasterPageFile="~/QuanLy/QuanLy.Master" AutoEventWireup="true" CodeBehind="HangHoa.aspx.cs" Inherits="CuuTroDaNang.QLHangHoa" %>
<asp:Content ContentPlaceHolderID="NoiDung" runat="server">
  <uc:DanhMuc runat="server" />
  <dialog class="hop nho-gon" id="hopNhap">
    <h2>Nhập kho</h2><p id="nhapTen"></p>
    <label>Số lượng nhập thêm<input type="number" name="soNhap" id="soNhap" min="1" step="1"></label>
    <div class="hang-nut"><button type="button" class="nut phu" data-dong>Đóng</button><button type="button" class="nut chinh" id="nhapLuu">Nhập kho</button></div>
  </dialog>
</asp:Content>
<asp:Content ContentPlaceHolderID="Cuoi" runat="server">
<script>
document.addEventListener("click", e => { const n = e.target.closest("[data-nhap]"); if (!n) return; nhapTen.textContent = n.dataset.ten; nhapLuu.dataset.khoa = n.dataset.nhap; soNhap.value = ""; hopNhap.showModal(); });
nhapLuu.onclick = () => { if (+soNhap.value > 0) guiViec("nhapKho", nhapLuu.dataset.khoa); else soNhap.focus(); };
</script>
</asp:Content>
