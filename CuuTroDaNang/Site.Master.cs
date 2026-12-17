using System;
using System.Collections.Generic;
using System.Web.UI;

namespace CuuTroDaNang
{
    public partial class Site : MasterPage
    {
        protected readonly Dictionary<string, string> Menu = new Dictionary<string, string>
        {
            { "TrangChu.aspx", "Trang chủ" }, { "CanhBao.aspx", "Cảnh báo" }, { "DiemSoTan.aspx", "Điểm sơ tán" },
            { "GuiYeuCau.aspx", "Gửi yêu cầu" }, { "TraCuu.aspx", "Tra cứu" },
        };

        protected bool DangO(string trang)
        {
            return Request.AppRelativeCurrentExecutionFilePath.EndsWith("/" + trang, StringComparison.OrdinalIgnoreCase);
        }
    }
}
