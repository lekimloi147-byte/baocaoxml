using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Xml;
using System.Xml.Schema;

namespace CuuTroDaNang
{
    public class LoiXml
    {
        public int Dong { get; set; }
        public int Cot { get; set; }
        public string ThongBao { get; set; }
        public string NoiDungDong { get; set; }
    }

    /// <summary>Kiểm tra file XML theo lược đồ XSD, báo lỗi kèm số dòng.</summary>
    public static class KiemTraXsd
    {
        static readonly Dictionary<string, XmlSchemaSet> boNho = new Dictionary<string, XmlSchemaSet>();

        static XmlSchemaSet LayLuocDo(string bang)
        {
            lock (boNho)
            {
                XmlSchemaSet bo;
                if (!boNho.TryGetValue(bang, out bo))
                {
                    // XmlUrlResolver chỉ dùng để nạp KieuChung.xsd nằm cùng thư mục
                    bo = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
                    bo.Add(null, DuongDan(bang));
                    bo.Compile();
                    boNho[bang] = bo;
                }
                return bo;
            }
        }

        public static string DuongDan(string bang)
        {
            return HostingEnvironment.MapPath("~/App_Data/LuocDo/" + LuocDo.Lay(bang).Ten + ".xsd");
        }

        public static List<LoiXml> KiemTra(string bang, string noiDungXml)
        {
            var loi = new List<LoiXml>();
            var dongs = noiDungXml.Replace("\r\n", "\n").Split('\n');
            Action<int, int, string> them = (dong, cot, tb) =>
            {
                if (loi.Count >= 50) return;
                loi.Add(new LoiXml
                {
                    Dong = dong, Cot = cot, ThongBao = DichLoi(tb),
                    NoiDungDong = dong > 0 && dong <= dongs.Length ? dongs[dong - 1].Trim() : ""
                });
            };

            var cauHinh = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = LayLuocDo(bang),
                DtdProcessing = DtdProcessing.Prohibit,   // chặn tấn công XXE
                XmlResolver = null
            };
            cauHinh.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints;
            cauHinh.ValidationEventHandler += (s, e) => them(e.Exception.LineNumber, e.Exception.LinePosition, e.Message);
            try
            {
                using (var doc = XmlReader.Create(new StringReader(noiDungXml), cauHinh))
                {
                    if (doc.MoveToContent() != XmlNodeType.Element || doc.LocalName != LuocDo.Lay(bang).Goc)
                        them(1, 1, "Thẻ gốc phải là <" + LuocDo.Lay(bang).Goc + ">.");
                    while (doc.Read()) { }
                }
            }
            catch (XmlException ex)
            {
                Match t = Regex.Match(ex.Message, "^The '(.+?)' start tag on line (\\d+) .* does not match the end tag of '(.+?)'");
                them(Math.Max(1, ex.LineNumber), ex.LinePosition,
                    ex.Message.Contains("DTD is prohibited") ? "File có khai báo DOCTYPE nên bị chặn vì lý do an toàn." :
                    t.Success ? "Thẻ <" + t.Groups[1].Value + "> mở ở dòng " + t.Groups[2].Value + " nhưng lại đóng bằng </" + t.Groups[3].Value + ">." :
                    "File không đúng cú pháp XML: " + ex.Message);
            }
            return loi.OrderBy(l => l.Dong).ToList();
        }

        /// <summary>Diễn đạt các lỗi XSD hay gặp bằng tiếng Việt; lỗi khác giữ nguyên văn.</summary>
        static string DichLoi(string tb)
        {
            Match m = Regex.Match(tb, "^The '(.+?)' (element|attribute) is invalid - The value '(.*?)' is invalid according to its datatype '(.*?)' - (.*)$", RegexOptions.Singleline);
            if (m.Success)
            {
                string lyDo = m.Groups[5].Value;
                if (lyDo.Contains("Pattern")) lyDo = "sai định dạng";
                else if (lyDo.Contains("Enumeration")) lyDo = "không nằm trong danh sách giá trị cho phép";
                else if (lyDo.Contains("MinInclusive")) lyDo = "nhỏ hơn mức tối thiểu";
                else if (lyDo.Contains("MaxInclusive")) lyDo = "lớn hơn mức tối đa";
                else if (lyDo.Contains("MinLength")) lyDo = "không được để trống";
                else if (lyDo.Contains("MaxLength")) lyDo = "quá dài";
                else if (lyDo.Contains("FractionDigits")) lyDo = "có quá nhiều chữ số thập phân";
                else if (lyDo.Contains("not a valid")) lyDo = "sai kiểu dữ liệu";
                return "Giá trị \"" + m.Groups[3].Value + "\" của <" + m.Groups[1].Value + "> không hợp lệ: " + lyDo + ".";
            }
            m = Regex.Match(tb, "has invalid child element '(.+?)'\\.( List of possible elements expected: '(.+?)')?");
            if (m.Success)
                return "Thẻ <" + m.Groups[1].Value + "> sai vị trí hoặc không được phép" + (m.Groups[3].Success ? "; ở đây cần <" + m.Groups[3].Value + ">." : ".");
            m = Regex.Match(tb, "^The element '(.+?)' has incomplete content\\.( List of possible elements expected: '(.+?)')?");
            if (m.Success)
                return "Thẻ <" + m.Groups[1].Value + "> còn thiếu nội dung" + (m.Groups[3].Success ? ", cần thêm <" + m.Groups[3].Value + ">." : ".");
            m = Regex.Match(tb, "^There is a duplicate key sequence '(.+?)'");
            if (m.Success) return "Giá trị \"" + m.Groups[1].Value + "\" bị trùng.";
            m = Regex.Match(tb, "^The required attribute '(.+?)' is missing");
            if (m.Success) return "Thiếu thuộc tính bắt buộc \"" + m.Groups[1].Value + "\".";
            m = Regex.Match(tb, "^The '(.+?)' attribute is not declared");
            if (m.Success) return "Thuộc tính \"" + m.Groups[1].Value + "\" không có trong lược đồ.";
            m = Regex.Match(tb, "^The identity constraint '(.+?)' validation has failed");
            if (m.Success) return "Bản ghi thiếu mã hoặc mã để trống, sai định dạng.";
            m = Regex.Match(tb, "^The '(.+?)' element is not declared");
            if (m.Success) return "Thẻ <" + m.Groups[1].Value + "> không có trong lược đồ.";
            return tb;
        }
    }
}
