using System;
using System.Web;

namespace CuuTroDaNang
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            KhoXml.KhoiTao(false);      // lần chạy đầu: tạo dữ liệu từ App_Data/Mau
        }
    }
}
