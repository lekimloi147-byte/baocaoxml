using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Services;

namespace CuuTroDaNang
{
    public class ThongTinCanhBao { public string Ma, Loai, TieuDe, NoiDung, KhuVuc; public int CapDo; }
    public class ThongTinDiem { public string Ten, DiaChi, DienThoai; public int ConCho; public double KhoangCachKm; }
    public class ThongTinYeuCau { public bool TimThay; public string Ma, TrangThai; public int SoNguoi; }

    /// <summary>Web service SOAP: ứng dụng khác gửi và nhận dữ liệu dạng XML.</summary>
    [WebService(Namespace = "http://cuutro-danang.example.invalid/dichvu", Description = "Dịch vụ tra cứu cảnh báo, điểm sơ tán và yêu cầu cứu trợ (dữ liệu mô phỏng).")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class DichVu : WebService
    {
        [WebMethod(Description = "Danh sách cảnh báo đang có hiệu lực, cấp cao nhất đứng đầu.")]
        public List<ThongTinCanhBao> LayCanhBao()
        {
            var kv = KhoXml.TuDien("KhuVuc", "ten");
            return NghiepVu.CanhBaoHieuLuc().Select(x => new ThongTinCanhBao
            {
                Ma = x.Ma(), Loai = x.Gt("loai"), TieuDe = x.Gt("tieuDe"), NoiDung = x.Gt("noiDung"), KhuVuc = kv[x.Gt("maKV")], CapDo = x.So("capDo")
            }).ToList();
        }

        [WebMethod(Description = "Gợi ý tối đa 5 điểm sơ tán gần khu vực và còn đủ chỗ. Ví dụ maKhuVuc: KV006.")]
        public List<ThongTinDiem> TimDiemSoTan(string maKhuVuc, int soNguoi)
        {
            return NghiepVu.GoiY(maKhuVuc, soNguoi, 5).Select(g => new ThongTinDiem
            {
                Ten = g.Diem.Gt("ten"), DiaChi = g.Diem.Gt("diaChi"), DienThoai = g.Diem.Gt("sdt"), ConCho = g.ConCho, KhoangCachKm = System.Math.Round(g.Km, 1)
            }).ToList();
        }

        [WebMethod(Description = "Tra cứu trạng thái yêu cầu. Phải đúng cả mã yêu cầu và số điện thoại đã đăng ký.")]
        public ThongTinYeuCau TraCuuYeuCau(string maYeuCau, string soDienThoai)
        {
            var y = KhoXml.Lay("YeuCau", (maYeuCau ?? "").Trim().ToUpperInvariant());
            if (y == null || y.Gt("sdt") != (soDienThoai ?? "").Trim()) return new ThongTinYeuCau { TimThay = false };
            return new ThongTinYeuCau { TimThay = true, Ma = y.Ma(), TrangThai = NghiepVu.Nhan(y.Gt("trangThai")), SoNguoi = y.So("soNguoi") };
        }
    }
}
