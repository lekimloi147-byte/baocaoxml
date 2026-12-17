using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;

namespace CuuTroDaNang
{
    public class KetQuaSoSanh
    {
        public string TieuDe { get; set; }
        public int SoXml { get; set; }
        public int SoSql { get; set; }
        public int ChiXml { get; set; }
        public int ChiSql { get; set; }
        public int Khac { get; set; }
        public bool Khop { get { return ChiXml + ChiSql + Khac == 0; } }
    }

    /// <summary>Đồng bộ hai chiều giữa các file XML và cơ sở dữ liệu SQL Server.</summary>
    public static class DongBoSql
    {
        static string ChuoiKetNoi { get { return ConfigurationManager.ConnectionStrings["CuuTro"].ConnectionString; } }
        public static string TenMayChu { get { return new SqlConnectionStringBuilder(ChuoiKetNoi).DataSource; } }
        public static string TenCsdl { get { return new SqlConnectionStringBuilder(ChuoiKetNoi).InitialCatalog; } }

        static SqlConnection Mo()
        {
            var k = new SqlConnection(ChuoiKetNoi);
            k.Open();
            return k;
        }

        static string KieuSql(Truong t)
        {
            switch (t.Kieu)
            {
                case Kieu.So: return "INT";
                case Kieu.ThapPhan: return "DECIMAL(12,6)";
                case Kieu.DungSai: return "BIT";
                case Kieu.NgayGio: return "DATETIME2(0)";
                default: return "NVARCHAR(" + t.DoDai + ")";
            }
        }

        /// <summary>Sinh câu lệnh tạo bảng từ mô tả lược đồ, để XML và SQL luôn cùng cấu trúc.</summary>
        public static string LenhTaoBang()
        {
            var s = new StringBuilder("-- Cấu trúc cơ sở dữ liệu " + TenCsdl + "\r\n");
            foreach (var b in LuocDo.TatCa)
            {
                s.Append("\r\nIF OBJECT_ID(N'dbo." + b.Ten + "') IS NULL\r\nCREATE TABLE dbo." + b.Ten + " (\r\n    ma NVARCHAR(10) NOT NULL PRIMARY KEY");
                foreach (var t in b.Truongs)
                    s.Append(",\r\n    " + t.Ten + " " + KieuSql(t) + " NOT NULL" + (t.MacDinhSql == null ? "" : " DEFAULT " + t.MacDinhSql)
                        + (t.ThamChieu == null ? "" : " REFERENCES dbo." + t.ThamChieu + "(ma)")
                        + (t.Ten == "tenDangNhap" ? " UNIQUE" : ""));
                s.Append("\r\n);\r\n");
                // Cơ sở dữ liệu tạo từ bản trước: bổ sung cột còn thiếu
                foreach (var t in b.Truongs.Where(t => t.MacDinhSql != null))
                    s.Append("IF COL_LENGTH(N'dbo." + b.Ten + "', N'" + t.Ten + "') IS NULL ALTER TABLE dbo." + b.Ten + " ADD " + t.Ten + " " + KieuSql(t) + " NOT NULL DEFAULT " + t.MacDinhSql + ";\r\n");
            }
            s.Append("\r\nIF OBJECT_ID(N'dbo.ChiTietPhieu') IS NULL\r\nCREATE TABLE dbo.ChiTietPhieu (\r\n    maPhieu NVARCHAR(10) NOT NULL REFERENCES dbo.PhieuCap(ma),\r\n    maHang NVARCHAR(10) NOT NULL REFERENCES dbo.HangHoa(ma),\r\n    soLuong INT NOT NULL CHECK (soLuong > 0),\r\n    PRIMARY KEY (maPhieu, maHang)\r\n);\r\n");
            return s.ToString();
        }

        public static bool DaCoCsdl(out string loi)
        {
            loi = null;
            try
            {
                using (var k = Mo())
                using (var c = new SqlCommand("SELECT CASE WHEN OBJECT_ID(N'dbo.ChiTietPhieu') IS NULL THEN 0 WHEN COL_LENGTH(N'dbo.YeuCau', N'maGoc') IS NULL THEN 1 ELSE 2 END", k))
                {
                    int n = (int)c.ExecuteScalar();
                    if (n == 2) return true;
                    loi = "Cơ sở dữ liệu " + TenCsdl + (n == 0 ? " chưa có bảng." : " là bản cũ, còn thiếu cột mới.");
                    return false;
                }
            }
            catch (SqlException ex)
            {
                loi = ex.Number == 4060 ? "Chưa có cơ sở dữ liệu " + TenCsdl + "." : "Không kết nối được tới " + TenMayChu + ".";
                return false;
            }
        }

        public static void TaoCsdl()
        {
            var chu = new SqlConnectionStringBuilder(ChuoiKetNoi);
            string ten = chu.InitialCatalog;
            chu.InitialCatalog = "master";
            using (var k = new SqlConnection(chu.ConnectionString))
            {
                k.Open();
                // Tên CSDL không truyền trực tiếp bằng tham số được nên dùng QUOTENAME để an toàn
                using (var c = new SqlCommand("IF DB_ID(@ten) IS NULL BEGIN DECLARE @l NVARCHAR(400) = N'CREATE DATABASE ' + QUOTENAME(@ten); EXEC(@l); END", k))
                {
                    c.Parameters.AddWithValue("@ten", ten);
                    c.CommandTimeout = 90;
                    c.ExecuteNonQuery();
                }
            }
            SqlConnection.ClearAllPools();
            using (var k = Mo())
            using (var c = new SqlCommand(LenhTaoBang(), k)) c.ExecuteNonQuery();
        }

        // ---------- XML → SQL ----------
        public static int XmlSangSql()
        {
            int tong = 0;
            using (var k = Mo())
            using (var gd = k.BeginTransaction())
            {
                Chay(k, gd, "DELETE FROM dbo.ChiTietPhieu");
                foreach (var b in LuocDo.TatCa.Reverse()) Chay(k, gd, "DELETE FROM dbo." + b.Ten);
                foreach (var b in LuocDo.TatCa)
                {
                    string cot = string.Join(", ", b.Truongs.Select(t => t.Ten)), ts = string.Join(", ", b.Truongs.Select(t => "@" + t.Ten));
                    foreach (var e in KhoXml.Tim(b.Ten))
                    {
                        using (var c = new SqlCommand("INSERT INTO dbo." + b.Ten + " (ma, " + cot + ") VALUES (@ma, " + ts + ")", k, gd))
                        {
                            c.Parameters.AddWithValue("@ma", e.Ma());
                            foreach (var t in b.Truongs) c.Parameters.AddWithValue("@" + t.Ten, SangDoiTuong(t, e.Gt(t.Ten)));
                            c.ExecuteNonQuery();
                        }
                        tong++;
                        foreach (XmlElement d in e.SelectNodes("chiTiet/dong"))
                            using (var c = new SqlCommand("INSERT INTO dbo.ChiTietPhieu (maPhieu, maHang, soLuong) VALUES (@p, @h, @s)", k, gd))
                            {
                                c.Parameters.AddWithValue("@p", e.Ma());
                                c.Parameters.AddWithValue("@h", d.GetAttribute("maHang"));
                                c.Parameters.AddWithValue("@s", int.Parse(d.GetAttribute("soLuong"), CultureInfo.InvariantCulture));
                                c.ExecuteNonQuery();
                            }
                    }
                }
                gd.Commit();
            }
            return tong;
        }

        // ---------- SQL → XML ----------
        public static int SqlSangXml()
        {
            var moi = DocTuSql();
            KhoXml.ThayThe(moi.ToDictionary(m => m.Key, m => KhoXml.RaChuoi(m.Value)));
            return moi.Sum(m => m.Value.DocumentElement.ChildNodes.Count);
        }

        static Dictionary<string, XmlDocument> DocTuSql()
        {
            var kq = new Dictionary<string, XmlDocument>();
            using (var k = Mo())
            {
                var chiTiet = DocBang(k, "SELECT maPhieu, maHang, soLuong FROM dbo.ChiTietPhieu ORDER BY maPhieu, maHang");
                foreach (var b in LuocDo.TatCa)
                {
                    var doc = new XmlDocument();
                    doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
                    var goc = (XmlElement)doc.AppendChild(doc.CreateElement(b.Goc));
                    foreach (DataRow r in DocBang(k, "SELECT * FROM dbo." + b.Ten + " ORDER BY LEN(ma), ma").Rows)
                    {
                        var e = (XmlElement)goc.AppendChild(doc.CreateElement(b.Nut));
                        e.SetAttribute("ma", (string)r["ma"]);
                        foreach (var t in b.Truongs) e.AppendChild(doc.CreateElement(t.Ten)).InnerText = SangChu(r[t.Ten]);
                        if (b.Ten != "PhieuCap") continue;
                        var ct = e.AppendChild(doc.CreateElement("chiTiet"));
                        foreach (DataRow d in chiTiet.Rows)
                            if ((string)d["maPhieu"] == e.Ma())
                            {
                                var dong = (XmlElement)ct.AppendChild(doc.CreateElement("dong"));
                                dong.SetAttribute("maHang", (string)d["maHang"]);
                                dong.SetAttribute("soLuong", SangChu(d["soLuong"]));
                            }
                    }
                    kq[b.Ten] = doc;
                }
            }
            return kq;
        }

        // ---------- So sánh ----------
        public static List<KetQuaSoSanh> SoSanh()
        {
            var sql = DocTuSql();
            return LuocDo.TatCa.Select(b =>
            {
                var x = KhoXml.Tim(b.Ten).ToDictionary(e => e.Ma(), e => DauVan(b, e));
                var s = sql[b.Ten].DocumentElement.ChildNodes.OfType<XmlElement>().ToDictionary(e => e.Ma(), e => DauVan(b, e));
                return new KetQuaSoSanh
                {
                    TieuDe = b.TieuDe, SoXml = x.Count, SoSql = s.Count,
                    ChiXml = x.Keys.Count(m => !s.ContainsKey(m)), ChiSql = s.Keys.Count(m => !x.ContainsKey(m)),
                    Khac = x.Count(m => s.ContainsKey(m.Key) && s[m.Key] != m.Value)
                };
            }).ToList();
        }

        /// <summary>Chuỗi chuẩn hóa đại diện cho một bản ghi, để 1.50 và 1.5 được coi là giống nhau.</summary>
        static string DauVan(Bang b, XmlElement e)
        {
            return string.Join("\u0001", b.Truongs.Select(t => SangChu(SangDoiTuong(t, e.Gt(t.Ten))))) + "\u0002" +
                   string.Join("\u0001", e.SelectNodes("chiTiet/dong").Cast<XmlElement>().Select(d => d.GetAttribute("maHang") + "=" + d.GetAttribute("soLuong")).OrderBy(s => s, StringComparer.Ordinal));
        }

        static object SangDoiTuong(Truong t, string s)
        {
            switch (t.Kieu)
            {
                case Kieu.So: return int.Parse(s, CultureInfo.InvariantCulture);
                case Kieu.ThapPhan: return decimal.Parse(s, NumberStyles.Number, CultureInfo.InvariantCulture);
                case Kieu.DungSai: return XmlConvert.ToBoolean(s.Trim());
                case Kieu.NgayGio:
                    var d = XmlConvert.ToDateTime(s, XmlDateTimeSerializationMode.Local);
                    return new DateTime(d.Ticks - d.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Unspecified);
                default: return s;
            }
        }

        static string SangChu(object o)
        {
            if (o is bool) return (bool)o ? "true" : "false";
            if (o is DateTime) return ((DateTime)o).ToString("s", CultureInfo.InvariantCulture);
            if (o is decimal) return ((decimal)o).ToString("0.######", CultureInfo.InvariantCulture);
            return Convert.ToString(o, CultureInfo.InvariantCulture);
        }

        static DataTable DocBang(SqlConnection k, string lenh)
        {
            var dt = new DataTable();
            using (var a = new SqlDataAdapter(lenh, k)) a.Fill(dt);
            return dt;
        }

        static void Chay(SqlConnection k, SqlTransaction gd, string lenh)
        {
            using (var c = new SqlCommand(lenh, k, gd)) c.ExecuteNonQuery();
        }
    }
}
