using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Xsl;

namespace CuuTroDaNang
{
    /// <summary>Chạy các bản XSLT trong App_Data/Xslt.</summary>
    public static class Xslt
    {
        static readonly Dictionary<string, XslCompiledTransform> boNho = new Dictionary<string, XslCompiledTransform>();

        static XslCompiledTransform Lay(string ten)
        {
            lock (boNho)
            {
                XslCompiledTransform x;
                if (!boNho.TryGetValue(ten, out x))
                {
                    x = new XslCompiledTransform();
                    x.Load(Path.Combine(KhoXml.ThuMuc("Xslt"), ten + ".xslt"), XsltSettings.Default, null);
                    boNho[ten] = x;
                }
                return x;
            }
        }

        public static string Doi(string ten, XmlDocument duLieu, params string[] thamSo)
        {
            var x = Lay(ten);
            var ds = new XsltArgumentList();
            for (int i = 0; i + 1 < thamSo.Length; i += 2) ds.AddParam(thamSo[i], "", thamSo[i + 1]);
            var bo = new MemoryStream();
            using (var w = XmlWriter.Create(bo, x.OutputSettings)) x.Transform(duLieu, ds, w);
            return new StreamReader(new MemoryStream(bo.ToArray()), Encoding.UTF8).ReadToEnd();
        }

        /// <summary>Gộp nhiều bảng vào một tài liệu &lt;gop&gt; để một bản XSLT tra cứu được chéo bảng.</summary>
        public static XmlDocument Gop(params string[] bangs)
        {
            var doc = new XmlDocument();
            var goc = doc.AppendChild(doc.CreateElement("gop"));
            foreach (var b in bangs) goc.AppendChild(doc.ImportNode(KhoXml.Doc(b).DocumentElement, true));
            return doc;
        }
    }
}
