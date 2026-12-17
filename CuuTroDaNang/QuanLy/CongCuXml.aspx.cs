using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;

namespace CuuTroDaNang
{
    public partial class CongCuXml : TrangQuanLy
    {
        protected class ThongTinFile { public Bang Bang; public int SoBanGhi; public long KichThuoc; public List<LoiXml> Loi; }

        protected override bool ChiQuanTri { get { return true; } }
        protected List<ThongTinFile> Files;
        protected List<string> LienKet;
        protected List<LoiXml> KetQuaKT;
        protected string TenFile, KetQuaXP, TomTatXP, LoiSql;
        protected List<KetQuaSoSanh> SoSanh;
        protected bool DaHoiSql;

        // file, biểu thức, nhãn nút
        protected static readonly string[][] MauXPath =
        {
            new[] { "YeuCau", "//yeuCau[trangThai='ChoDuyet' and treEm > 0]", "Chờ duyệt có trẻ em" },
            new[] { "YeuCau", "sum(//yeuCau/soNguoi)", "Tổng số người" },
            new[] { "YeuCau", "//yeuCau[nguon!='Web']", "Yêu cầu nhập hộ" },
            new[] { "HangHoa", "//hangHoa[tonKho <= nguongBao]/ten", "Hàng sắp hết" },
            new[] { "DiemSoTan", "//diemSoTan[sucChua - soNguoi < 30]", "Điểm gần đầy" },
            new[] { "CanhBao", "count(//canhBao[capDo >= 3])", "Số cảnh báo từ cấp 3" },
            new[] { "PhieuCap", "//phieuCap[chiTiet/dong/@maHang='HH001']/@ma", "Phiếu có nước uống" },
        };

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Form.Enctype = "multipart/form-data";
        }

        protected override void OnPreRender(EventArgs e)
        {
            Files = LuocDo.TatCa.Select(b =>
            {
                string xml = File.ReadAllText(KhoXml.DuongDan(b.Ten), Encoding.UTF8);
                return new ThongTinFile { Bang = b, SoBanGhi = KhoXml.Tim(b.Ten).Count, KichThuoc = new FileInfo(KhoXml.DuongDan(b.Ten)).Length, Loi = KiemTraXsd.KiemTra(b.Ten, xml) };
            }).ToList();
            LienKet = KhoXml.KiemTraLienKet();
            base.OnPreRender(e);
        }

        protected override void XuLy(string viec, string khoa)
        {
            switch (viec)
            {
                case "kiemTra":
                    KetQuaKT = KiemTraXsd.KiemTra(BangDuocPhep("bangKT"), DocFile());
                    break;
                case "nhap":
                    string bang = BangDuocPhep("bangKT"), xml = DocFile();
                    KetQuaKT = KiemTraXsd.KiemTra(bang, xml);
                    if (KetQuaKT.Count > 0) throw new LoiDuLieu("File còn lỗi nên chưa nhập. Xem danh sách lỗi bên dưới.");
                    KhoXml.ThayThe(new Dictionary<string, string> { { bang, xml } });
                    NghiepVu.GhiNhatKy(TenDN, "Nhập file XML", bang);
                    Xong("Đã nhập " + TenFile + " vào bảng " + LuocDo.Lay(bang).TieuDe + ".");
                    break;
                case "xpath": ChayXPath(BangDuocPhep("bangXP"), (Request.Unvalidated.Form["xpath"] ?? "").Trim()); break;
                case "khoiPhuc":
                    KhoXml.KhoiTao(true);
                    NghiepVu.GhiNhatKy(TenDN, "Khôi phục dữ liệu mẫu", "Dữ liệu cũ đã sao lưu");
                    Xong("Đã khôi phục dữ liệu mẫu.");
                    break;
                default: LamSql(viec); break;
            }
        }

        string BangDuocPhep(string o)
        {
            string b = F(o);
            if (b == "TaiKhoan") throw new LoiDuLieu("Không thao tác trực tiếp trên file tài khoản.");
            return LuocDo.Lay(b).Ten;
        }

        string DocFile()
        {
            return DocFileXml("fileXml", out TenFile);
        }

        void ChayXPath(string bang, string bieuThuc)
        {
            if (bieuThuc == "" || bieuThuc.Length > 300) throw new LoiDuLieu("Hãy nhập biểu thức XPath, tối đa 300 ký tự.");
            try
            {
                object kq = KhoXml.Doc(bang).CreateNavigator().Evaluate(bieuThuc);
                var nut = kq as XPathNodeIterator;
                if (nut == null) { TomTatXP = "Kết quả: " + Convert.ToString(kq, System.Globalization.CultureInfo.InvariantCulture); KetQuaXP = ""; return; }
                var s = new StringBuilder();
                int n = 0;
                while (nut.MoveNext()) if (++n <= 20) s.AppendLine(nut.Current.NodeType == XPathNodeType.Attribute ? nut.Current.Name + "=\"" + nut.Current.Value + "\"" : nut.Current.OuterXml);
                TomTatXP = n == 0 ? "Không có nút nào khớp." : "Tìm thấy " + n + " nút" + (n > 20 ? ", hiện 20 nút đầu." : ".");
                KetQuaXP = s.ToString().TrimEnd();
            }
            catch (XPathException ex) { throw new LoiDuLieu("Biểu thức XPath sai cú pháp: " + ex.Message); }
        }

        void LamSql(string viec)
        {
            DaHoiSql = true;
            try
            {
                string thieu;
                if (viec == "taoCsdl") { DongBoSql.TaoCsdl(); Xong("Đã tạo cơ sở dữ liệu " + DongBoSql.TenCsdl + ". Bấm “XML sang SQL” để nạp dữ liệu."); return; }
                if (!DongBoSql.DaCoCsdl(out thieu)) { LoiSql = thieu + " Hãy bấm “Tạo cơ sở dữ liệu” hoặc kiểm tra chuỗi kết nối trong Web.config."; return; }
                if (viec == "xmlSql")
                {
                    NghiepVu.GhiNhatKy(TenDN, "Đồng bộ", "XML sang SQL");
                    Session["thongBao"] = "Đã ghi " + DongBoSql.XmlSangSql() + " bản ghi sang SQL.";
                }
                else if (viec == "sqlXml") Session["thongBao"] = "Đã lấy " + DongBoSql.SqlSangXml() + " bản ghi từ SQL về XML.";
                SoSanh = DongBoSql.SoSanh();
                // Ghi sau khi so sánh để chính dòng nhật ký này không làm kết quả bị lệch
                if (viec == "sqlXml") NghiepVu.GhiNhatKy(TenDN, "Đồng bộ", "SQL sang XML");
            }
            catch (SqlException ex) { LoiSql = "SQL Server báo lỗi: " + ex.Message; }
        }
    }
}
