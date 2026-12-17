<%@ Page Language="C#" EnableViewState="false" EnableSessionState="False" %>
<script runat="server">
    string tieuDe = "Trang gặp sự cố", noiDung = "Hãy tải lại trang. Nếu vẫn lỗi, quay về trang chủ và thử lại sau ít phút.";
    protected void Page_Load(object sender, EventArgs e)
    {
        int ma = 500;
        for (Exception x = Server.GetLastError(); x != null; x = x.InnerException)
            if (x is HttpRequestValidationException) { ma = 400; break; }
            else if (x is HttpException) { ma = ((HttpException)x).GetHttpCode(); if (ma != 500) break; }
        if (ma == 404) { tieuDe = "Không tìm thấy trang"; noiDung = "Địa chỉ này không có hoặc đã được đổi."; }
        else if (ma == 403) { tieuDe = "Bạn không có quyền mở trang này"; noiDung = "Trang này chỉ dành cho quản trị. Hãy đăng nhập bằng tài khoản quản trị."; }
        else if (ma == 400) { tieuDe = "Nội dung gửi lên không hợp lệ"; noiDung = "Hãy bỏ các ký tự đặc biệt như < và > rồi thử lại."; }
        Response.StatusCode = ma;
        Response.TrySkipIisCustomErrors = true;
    }
</script>
<!DOCTYPE html>
<html lang="vi">
<head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title><%= tieuDe %></title>
<link href="<%= ResolveUrl("~/Content/chung.css") %>" rel="stylesheet"></head>
<body class="trang-loi"><main><h1><%= tieuDe %></h1><p><%= noiDung %></p><p><a class="nut chinh" href="<%= ResolveUrl("~/TrangChu.aspx") %>">Về trang chủ</a></p></main></body>
</html>
