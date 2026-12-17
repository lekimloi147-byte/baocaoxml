<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CuuTroDaNang.Default" EnableViewState="false" EnableSessionState="False" %>
<!DOCTYPE html>
<html lang="vi">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Đăng nhập | Quản lý cứu trợ và sơ tán thiên tai</title>
<link rel="icon" href="Content/bieu-tuong.svg" type="image/svg+xml">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;800&amp;display=swap" rel="stylesheet">
<link href="Content/dang-nhap.css" rel="stylesheet">
</head>
<body>
<canvas id="canh" role="img" aria-label="Thuyền cá chở người dân mặc áo phao chao đảo giữa biển bão, trời mưa và sấm sét"></canvas>

<main class="trang">
  <div>
    <h1 id="ten" aria-label="Quản lý cứu trợ và sơ tán thiên tai"></h1>
    <p class="phu"><span class="chu">Thành phố Đà Nẵng</span></p>
    <p class="canhbao" id="canhbao" role="status"><i></i><span></span></p>
  </div>
  <form class="the" id="dangnhap" data-url="<%= ResolveUrl("~/DangNhap.ashx") %>" data-den="<%: Request.QueryString["ReturnUrl"] %>">
    <canvas id="giot" aria-hidden="true"></canvas>
    <h2>Đăng nhập</h2>
    <label for="tk">Tên tài khoản</label>
    <input id="tk" autocomplete="username" maxlength="30" required>
    <label for="mk">Mật khẩu</label>
    <input id="mk" type="password" autocomplete="current-password" maxlength="100" required>
    <button class="chinh" id="nutVao">Đăng nhập</button>
    <p class="bao" id="bao" role="status"></p>
    <p class="dan">Bạn là người dân? Không cần tài khoản.<br><a href="GuiYeuCau.aspx">Gửi yêu cầu cứu trợ</a><a href="TrangChu.aspx">Xem cảnh báo</a></p>
  </form>
  <section class="the" id="xong" role="status" hidden>
    <h2>Đã vào nơi an toàn</h2>
    <p>Đang mở trang quản lý…</p>
  </section>
</main>
<div class="thanh">
  <button id="dung" type="button">Tạm dừng chuyển động</button>
  <button id="tieng" type="button">Bật âm thanh</button>
  <fieldset id="chon" aria-label="Thử cấp bão"><span>Thử cấp bão</span></fieldset>
</div>

<!-- Trích từ App_Data/DuLieu/CanhBao.xml. Cấp cao nhất quyết định sức bão trên màn hình. -->
<script type="application/xml" id="dulieu"><%= XmlCanhBao %></script>
<script src="Scripts/canh-bao-bien.js"></script>
</body>
</html>
