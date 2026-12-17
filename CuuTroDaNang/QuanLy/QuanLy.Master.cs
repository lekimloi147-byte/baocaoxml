using System;
using System.Collections.Generic;
using System.Web.UI;

namespace CuuTroDaNang
{
    public partial class QuanLyMaster : MasterPage
    {
        protected TrangQuanLy Trang { get { return (TrangQuanLy)Page; } }
        protected Dictionary<string, List<string[]>> Menu;
        protected int SoCho;
        protected string ThongBao;

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            ThongBao = Session["thongBao"] as string ?? "";
            if (!Response.IsRequestBeingRedirected) Session.Remove("thongBao");
            SoCho = KhoXml.Tim("YeuCau", "trangThai='ChoDuyet'").Count;
            Menu = new Dictionary<string, List<string[]>>
            {
                { "Điều phối", new List<string[]> { new[] { "TongQuan.aspx", "Tổng quan" }, new[] { "YeuCau.aspx", "Yêu cầu cứu trợ" }, new[] { "NhapHo.aspx", "Nhập hộ yêu cầu" }, new[] { "PhieuCap.aspx", "Phiếu cấp phát" }, new[] { "CanhBao.aspx", "Cảnh báo" }, new[] { "TraoDoi.aspx", "Trao đổi dữ liệu" } } },
                { "Nguồn lực", new List<string[]> { new[] { "HangHoa.aspx", "Hàng cứu trợ" }, new[] { "DiemSoTan.aspx", "Điểm sơ tán" }, new[] { "TinhNguyenVien.aspx", "Tình nguyện viên" } } },
            };
            if (Trang.LaQuanTri)
                Menu["Hệ thống"] = new List<string[]> { new[] { "TaiKhoan.aspx", "Tài khoản" }, new[] { "KhuVuc.aspx", "Khu vực" }, new[] { "CongCuXml.aspx", "Công cụ XML" }, new[] { "NhatKy.aspx", "Nhật ký" } };
        }

        protected bool DangO(string trang)
        {
            return Request.AppRelativeCurrentExecutionFilePath.EndsWith("/" + trang, StringComparison.OrdinalIgnoreCase)
                || (trang == "PhieuCap.aspx" && Request.AppRelativeCurrentExecutionFilePath.EndsWith("/LapPhieu.aspx", StringComparison.OrdinalIgnoreCase));
        }
    }
}
