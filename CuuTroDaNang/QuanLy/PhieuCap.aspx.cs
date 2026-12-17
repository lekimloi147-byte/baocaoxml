using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class QLPhieuCap : TrangQuanLy
    {
        protected List<XmlElement> DanhSach;
        protected Dictionary<string, string> NguoiNhan, NguoiGiao;
        Dictionary<string, XmlElement> hang;

        protected override void OnPreRender(EventArgs e)
        {
            DanhSach = KhoXml.Tim("PhieuCap").OrderByDescending(p => p.Gt("trangThai") == "DangGiao").ThenByDescending(p => p.Ngay("ngayLap")).ToList();
            NguoiNhan = KhoXml.TuDien("YeuCau", "hoTen");
            NguoiGiao = KhoXml.TuDien("TinhNguyenVien", "hoTen");
            hang = KhoXml.Tim("HangHoa").ToDictionary(h => h.Ma());
            base.OnPreRender(e);
        }

        protected string MatHang(XmlElement p)
        {
            return string.Join(", ", p.SelectNodes("chiTiet/dong").Cast<XmlElement>().Select(d => hang[d.GetAttribute("maHang")].Gt("ten") + " " + d.GetAttribute("soLuong") + " " + hang[d.GetAttribute("maHang")].Gt("donVi")));
        }

        protected override void XuLy(string viec, string khoa)
        {
            if (viec == "xong") { NghiepVu.GiaoXong(khoa, TenDN); Xong("Phiếu " + khoa + " đã giao xong. Yêu cầu được chuyển sang hoàn thành."); }
            else if (viec == "huy") { NghiepVu.HuyPhieu(khoa, TenDN); Xong("Đã hủy " + khoa + " và trả hàng về kho."); }
        }
    }
}
