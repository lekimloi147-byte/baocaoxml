using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;

namespace CuuTroDaNang
{
    public class GoiYSoTan
    {
        public XmlElement Diem { get; set; }
        public int ConCho { get; set; }
        public double Km { get; set; }
        public bool CungKhuVuc { get; set; }
    }

    /// <summary>Các quy tắc nghiệp vụ: cảnh báo, chấm điểm ưu tiên, gợi ý sơ tán, lập và xử lý phiếu.</summary>
    public static class NghiepVu
    {
        // ---------- Cảnh báo ----------
        public static bool DangHieuLuc(XmlElement cb)
        {
            return cb.Dung("hieuLuc") && cb.Ngay("batDau") <= DateTime.Now && DateTime.Now <= cb.Ngay("ketThuc");
        }

        public static List<XmlElement> CanhBaoHieuLuc()
        {
            return KhoXml.Tim("CanhBao", "hieuLuc='true' or hieuLuc='1'").Where(DangHieuLuc)
                .OrderByDescending(x => x.So("capDo")).ThenByDescending(x => x.Ngay("batDau")).ToList();
        }

        public static string TenCap(int cap)
        {
            string[] t = { "", "thấp", "trung bình", "lớn", "rất lớn", "thảm họa" };
            return cap >= 1 && cap <= 5 ? t[cap] : "";
        }

        // ---------- Chấm điểm ưu tiên ----------
        /// <summary>Điểm = số người + trẻ em ×3 + người già ×3 + người bệnh ×5 + cấp cảnh báo của khu vực ×4 + cần sơ tán 6.</summary>
        public static int DiemUuTien(XmlElement yc, Dictionary<string, int> capTheoKhuVuc)
        {
            int cap;
            capTheoKhuVuc.TryGetValue(yc.Gt("maKV"), out cap);
            int d = Math.Min(yc.So("soNguoi"), 20) + yc.So("treEm") * 3 + yc.So("nguoiGia") * 3 + yc.So("nguoiBenh") * 5 + cap * 4
                  + (yc.Gt("nhuCau").Contains("Cần sơ tán") ? 6 : 0);
            return Math.Min(d, 100);
        }

        public static Dictionary<string, int> CapTheoKhuVuc()
        {
            return CanhBaoHieuLuc().GroupBy(x => x.Gt("maKV")).ToDictionary(g => g.Key, g => g.Max(x => x.So("capDo")));
        }

        public static string MucUuTien(int diem) { return diem >= 30 ? "Khẩn cấp" : diem >= 15 ? "Cao" : "Thường"; }
        public static string LopUuTien(int diem) { return diem >= 30 ? "do" : diem >= 15 ? "cam" : "xam"; }

        // ---------- Gợi ý điểm sơ tán ----------
        public static List<GoiYSoTan> GoiY(string maKV, int soNguoi, int toiDa)
        {
            var kv = KhoXml.Lay("KhuVuc", maKV);
            if (kv == null) return new List<GoiYSoTan>();
            return KhoXml.Tim("DiemSoTan", "trangThai='MoCua' and sucChua - soNguoi >= " + Math.Max(1, soNguoi).ToString(CultureInfo.InvariantCulture))
                .Select(d => new GoiYSoTan
                {
                    Diem = d, ConCho = d.So("sucChua") - d.So("soNguoi"), CungKhuVuc = d.Gt("maKV") == maKV,
                    Km = KhoangCach(kv.Thuc("viDo"), kv.Thuc("kinhDo"), d.Thuc("viDo"), d.Thuc("kinhDo"))
                })
                .OrderByDescending(g => g.CungKhuVuc).ThenBy(g => g.Km).Take(toiDa).ToList();
        }

        /// <summary>Khoảng cách đường chim bay (km) theo công thức Haversine.</summary>
        static double KhoangCach(double v1, double k1, double v2, double k2)
        {
            double r = Math.PI / 180, dv = (v2 - v1) * r, dk = (k2 - k1) * r;
            double a = Math.Pow(Math.Sin(dv / 2), 2) + Math.Cos(v1 * r) * Math.Cos(v2 * r) * Math.Pow(Math.Sin(dk / 2), 2);
            return 6371 * 2 * Math.Asin(Math.Sqrt(a));
        }

        // ---------- Tiếp nhận yêu cầu (trang web, gửi bù sau khi mất mạng, cán bộ nhập hộ) ----------
        public static readonly string[] NhuCau = { "Cần sơ tán", "Nước uống", "Lương thực", "Thuốc men", "Áo phao", "Chăn màn" };
        public static readonly string[] NguonNhapHo = { "DienThoai", "BoDam", "ToTruong", "TrucTiep" };

        public static string MaGocMoi() { return Guid.NewGuid().ToString("N"); }

        /// <summary>
        /// Kiểm tra và lưu một yêu cầu. Nếu mã gốc đã có thì trả về mã cũ, nhờ vậy gửi lại nhiều lần vẫn chỉ có một yêu cầu.
        /// </summary>
        public static string TaoYeuCau(NameValueCollection f, string nguon, string maGoc, DateTime luc, string taiKhoan)
        {
            var v = new Dictionary<string, string>();
            foreach (var t in new[] { "hoTen", "maKV", "diaChi", "ghiChu" }) v[t] = new string((f[t] ?? "").Where(x => XmlConvert.IsXmlChar(x)).ToArray()).Trim();   // bỏ ký tự XML không cho phép
            if (v["hoTen"] == "" || v["diaChi"] == "") throw new LoiDuLieu("Hãy nhập đủ họ tên và địa chỉ.");
            if (v["ghiChu"].Length > 700) throw new LoiDuLieu("Ghi chú quá dài, hãy viết dưới 700 ký tự.");
            if (KhoXml.Lay("KhuVuc", v["maKV"]) == null) throw new LoiDuLieu("Hãy chọn khu vực.");
            v["sdt"] = ChuanSdt(f["sdt"]);
            if (!Regex.IsMatch(v["sdt"], "^0[0-9]{9}$")) throw new LoiDuLieu("Số điện thoại phải có 10 chữ số và bắt đầu bằng số 0.");

            var so = new Dictionary<string, int>();
            foreach (var t in new[] { "soNguoi", "treEm", "nguoiGia", "nguoiBenh" })
            {
                int n;
                string s = (f[t] ?? "").Trim();
                if (!int.TryParse(s == "" ? "0" : s, NumberStyles.None, CultureInfo.InvariantCulture, out n) || n > 500) throw new LoiDuLieu("Số người phải từ 0 đến 500.");
                so[t] = n;
                v[t] = n.ToString(CultureInfo.InvariantCulture);
            }
            if (so["soNguoi"] < 1) throw new LoiDuLieu("Tổng số người phải từ 1 trở lên.");
            if (so["treEm"] + so["nguoiGia"] > so["soNguoi"] || so["nguoiBenh"] > so["soNguoi"])
                throw new LoiDuLieu("Số trẻ em, người già hoặc người bệnh đang nhiều hơn tổng số người.");

            var chon = f.GetValues("nhuCau") ?? new string[0];
            var can = NhuCau.Where(n => chon.Contains(n)).ToList();
            if (can.Count == 0) throw new LoiDuLieu("Hãy chọn ít nhất một nhu cầu.");
            v["nhuCau"] = string.Join(", ", can);

            // Giờ lấy từ máy người gửi chỉ được tin khi hợp lý
            if (luc > DateTime.Now.AddMinutes(5) || luc < DateTime.Now.AddDays(-7)) luc = DateTime.Now;
            v["ngayGui"] = luc.ToString("s", CultureInfo.InvariantCulture);
            v["trangThai"] = "ChoDuyet";
            v["nguon"] = nguon;
            v["maGoc"] = maGoc;

            string ma = null;
            KhoXml.GiaoDich(p =>
            {
                var cu = (XmlElement)p["YeuCau"].SelectSingleNode("//yeuCau[maGoc=" + KhoXml.Chuoi(maGoc) + "]");
                if (cu != null)
                {
                    if (cu.Gt("sdt") != v["sdt"]) throw new LoiDuLieu("Không nhận được yêu cầu này. Hãy tải lại trang và gửi lại.");
                    ma = cu.Ma();
                    return;
                }
                ma = p.Them("YeuCau", v).Ma();
                GhiNhatKy(p, taiKhoan ?? "người dân", taiKhoan == null ? "Gửi yêu cầu" : "Nhập hộ yêu cầu", ma + (taiKhoan == null ? "" : ", nguồn: " + Nhan(nguon).ToLower()));
            });
            return ma;
        }

        public static string ChuanSdt(string s) { return Regex.Replace(s ?? "", @"[\s.]", ""); }

        /// <summary>Yêu cầu chưa xong có cùng số điện thoại, dùng để cảnh báo nhập trùng.</summary>
        public static XmlElement YeuCauCungSdt(string sdt)
        {
            return KhoXml.Tim("YeuCau", "sdt=" + KhoXml.Chuoi(ChuanSdt(sdt)) + " and trangThai!='HoanThanh' and trangThai!='TuChoi'").FirstOrDefault();
        }

        // ---------- Phiếu cấp phát ----------
        public static string LapPhieu(string maYC, string maTNV, string maTK, string tenDN, Dictionary<string, int> hang)
        {
            if (hang.Count == 0) throw new LoiDuLieu("Phiếu phải có ít nhất một mặt hàng.");
            string ma = null;
            KhoXml.GiaoDich(p =>
            {
                var yc = p.Lay("YeuCau", maYC);
                if (yc.Gt("trangThai") != "DaDuyet") throw new LoiDuLieu("Chỉ lập phiếu cho yêu cầu đã duyệt và chưa có phiếu.");
                if (p.Lay("TinhNguyenVien", maTNV).Gt("trangThai") != "SanSang") throw new LoiDuLieu("Tình nguyện viên này không còn ở trạng thái sẵn sàng.");
                var phieu = p.Them("PhieuCap", new Dictionary<string, string>
                {
                    { "maYC", maYC }, { "maTNV", maTNV }, { "nguoiLap", maTK }, { "ngayLap", Bay() }, { "trangThai", "DangGiao" }
                });
                var chiTiet = phieu.OwnerDocument.CreateElement("chiTiet");
                phieu.AppendChild(chiTiet);
                foreach (var h in hang)
                {
                    var mon = p.Lay("HangHoa", h.Key);
                    int con = mon.So("tonKho") - h.Value;
                    if (con < 0) throw new LoiDuLieu("Không đủ hàng: " + mon.Gt("ten") + " chỉ còn " + mon.So("tonKho") + " " + mon.Gt("donVi") + ".");
                    p.Dat("HangHoa", h.Key, "tonKho", con);
                    var dong = phieu.OwnerDocument.CreateElement("dong");
                    dong.SetAttribute("maHang", h.Key);
                    dong.SetAttribute("soLuong", h.Value.ToString(CultureInfo.InvariantCulture));
                    chiTiet.AppendChild(dong);
                }
                p.Dat("YeuCau", maYC, "trangThai", "DangGiao");
                p.Dat("TinhNguyenVien", maTNV, "trangThai", "LamNhiemVu");
                ma = phieu.Ma();
                GhiNhatKy(p, tenDN, "Lập phiếu", ma + " cho yêu cầu " + maYC);
            });
            return ma;
        }

        public static void GiaoXong(string maPhieu, string tenDN)
        {
            KhoXml.GiaoDich(p =>
            {
                var phieu = PhieuDangGiao(p, maPhieu);
                p.Dat("PhieuCap", maPhieu, "trangThai", "HoanThanh");
                p.Dat("YeuCau", phieu.Gt("maYC"), "trangThai", "HoanThanh");
                TraTinhNguyenVien(p, phieu.Gt("maTNV"));
                GhiNhatKy(p, tenDN, "Giao xong", maPhieu);
            });
        }

        public static void HuyPhieu(string maPhieu, string tenDN)
        {
            KhoXml.GiaoDich(p =>
            {
                var phieu = PhieuDangGiao(p, maPhieu);
                foreach (XmlElement d in phieu.SelectNodes("chiTiet/dong"))      // trả hàng về kho
                {
                    var mon = p.Lay("HangHoa", d.GetAttribute("maHang"));
                    p.Dat("HangHoa", mon.Ma(), "tonKho", mon.So("tonKho") + int.Parse(d.GetAttribute("soLuong"), CultureInfo.InvariantCulture));
                }
                p.Dat("PhieuCap", maPhieu, "trangThai", "DaHuy");
                p.Dat("YeuCau", phieu.Gt("maYC"), "trangThai", "DaDuyet");
                TraTinhNguyenVien(p, phieu.Gt("maTNV"));
                GhiNhatKy(p, tenDN, "Hủy phiếu", maPhieu + ", hàng đã trả về kho");
            });
        }

        static XmlElement PhieuDangGiao(PhienXml p, string ma)
        {
            var phieu = p.Lay("PhieuCap", ma);
            if (phieu.Gt("trangThai") != "DangGiao") throw new LoiDuLieu("Phiếu " + ma + " không còn ở trạng thái đang giao.");
            return phieu;
        }

        /// <summary>Đưa tình nguyện viên về trạng thái sẵn sàng nếu không còn phiếu nào đang giao.</summary>
        static void TraTinhNguyenVien(PhienXml p, string maTNV)
        {
            if (p["PhieuCap"].SelectNodes("//phieuCap[trangThai='DangGiao' and maTNV=" + KhoXml.Chuoi(maTNV) + "]").Count == 0)
                p.Dat("TinhNguyenVien", maTNV, "trangThai", "SanSang");
        }

        // ---------- Nhật ký ----------
        public static string Bay() { return DateTime.Now.ToString("s", CultureInfo.InvariantCulture); }

        public static void GhiNhatKy(PhienXml p, string taiKhoan, string hanhDong, string noiDung)
        {
            if (noiDung.Length > 900) noiDung = noiDung.Substring(0, 900);
            p.Them("NhatKy", new Dictionary<string, string> { { "thoiGian", Bay() }, { "taiKhoan", taiKhoan }, { "hanhDong", hanhDong }, { "noiDung", noiDung } });
            var goc = p["NhatKy"].DocumentElement;
            var ds = goc.SelectNodes("nhatKy");
            for (int i = 0; i < ds.Count - 1000; i++) goc.RemoveChild(ds[i]);     // chỉ giữ 1000 dòng gần nhất
        }

        public static void GhiNhatKy(string taiKhoan, string hanhDong, string noiDung)
        {
            KhoXml.GiaoDich(p => GhiNhatKy(p, taiKhoan, hanhDong, noiDung));
        }

        // ---------- Nhãn hiển thị ----------
        static readonly Dictionary<string, string[]> nhan = new Dictionary<string, string[]>
        {
            { "ChoDuyet", new[] { "Chờ duyệt", "cam" } }, { "DaDuyet", new[] { "Đã duyệt", "xanh" } }, { "DangGiao", new[] { "Đang giao", "lam" } },
            { "HoanThanh", new[] { "Hoàn thành", "luc" } }, { "TuChoi", new[] { "Từ chối", "xam" } }, { "DaHuy", new[] { "Đã hủy", "xam" } },
            { "SanSang", new[] { "Sẵn sàng", "luc" } }, { "LamNhiemVu", new[] { "Đang làm nhiệm vụ", "lam" } }, { "TamNghi", new[] { "Tạm nghỉ", "xam" } },
            { "MoCua", new[] { "Đang mở", "luc" } }, { "DongCua", new[] { "Đóng", "xam" } }, { "HoatDong", new[] { "Hoạt động", "luc" } }, { "Khoa", new[] { "Đã khóa", "do" } },
            { "Web", new[] { "Trang web", "xam" } }, { "DienThoai", new[] { "Điện thoại", "lam" } }, { "BoDam", new[] { "Bộ đàm", "lam" } }, { "ToTruong", new[] { "Tổ trưởng báo", "lam" } }, { "TrucTiep", new[] { "Đến báo trực tiếp", "lam" } },
            { "QuanTri", new[] { "Quản trị", "cam" } }, { "CanBo", new[] { "Cán bộ", "lam" } },
        };
        public static string Nhan(string ma) { return nhan.ContainsKey(ma) ? nhan[ma][0] : ma; }
        public static string Lop(string ma) { return nhan.ContainsKey(ma) ? nhan[ma][1] : "xam"; }
    }
}
