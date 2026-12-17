using System;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Web.UI;

namespace CuuTroDaNang
{
    /// <summary>Form gửi yêu cầu. Trình duyệt có JavaScript sẽ gửi qua NhanYeuCau.ashx; trang này vẫn nhận khi không có.</summary>
    public partial class GuiYeuCau : Page
    {
        protected string Loi;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) return;
            try
            {
                if (GioiHanGui.DaVuot(Context)) throw new LoiDuLieu("Nơi bạn đang gửi quá nhiều yêu cầu liên tiếp. Hãy đợi 10 phút hoặc gọi 112.");
                string ma = NghiepVu.TaoYeuCau(Request.Form, "Web", NghiepVu.MaGocMoi(), DateTime.Now, null);
                GioiHanGui.Dem(Context);
                Session["traCuu"] = ma + "|" + NghiepVu.ChuanSdt(Request.Form["sdt"]);
                Response.Redirect("TraCuu.aspx?moi=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (LoiDuLieu ex) { Loi = ex.Message; }
        }
    }

    /// <summary>
    /// Chặn gửi dồn dập: tối đa 20 yêu cầu trong 10 phút từ một địa chỉ mạng.
    /// Để mức 20 vì ở điểm sơ tán nhiều gia đình có thể dùng chung một mạng.
    /// </summary>
    public static class GioiHanGui
    {
        static string Khoa(HttpContext c) { return "gui:" + c.Request.UserHostAddress; }

        public static bool DaVuot(HttpContext c)
        {
            var d = HttpRuntime.Cache[Khoa(c)] as int[];
            return d != null && d[0] >= 20;
        }

        public static void Dem(HttpContext c)
        {
            var d = HttpRuntime.Cache[Khoa(c)] as int[];
            if (d == null) HttpRuntime.Cache.Insert(Khoa(c), new[] { 1 }, null, DateTime.UtcNow.AddMinutes(10), Cache.NoSlidingExpiration);
            else Interlocked.Increment(ref d[0]);
        }
    }
}
