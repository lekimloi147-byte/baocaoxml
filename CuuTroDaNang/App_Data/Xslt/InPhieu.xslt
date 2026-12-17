<?xml version="1.0" encoding="utf-8"?>
<!-- In phiếu cấp phát: nối 6 bảng bằng xsl:key, tương tự phép JOIN trong SQL -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-system="about:legacy-compat"/>
  <xsl:param name="ma"/>
  <xsl:param name="css"/>
  <xsl:key name="theoMa" match="/gop/*/*" use="@ma"/>

  <xsl:template match="/gop">
    <xsl:variable name="p" select="danhSachPhieuCap/phieuCap[@ma = $ma]"/>
    <xsl:variable name="yc" select="key('theoMa', $p/maYC)"/>
    <xsl:variable name="tnv" select="key('theoMa', $p/maTNV)"/>
    <html lang="vi">
      <head><meta charset="utf-8"/><title>Phiếu cấp phát <xsl:value-of select="$ma"/></title><link rel="stylesheet" href="{$css}"/></head>
      <body class="ban-in phieu">
        <p class="khong-in"><button type="button" onclick="print()">In phiếu</button></p>
        <header>
          <div>Quản lý cứu trợ và sơ tán thiên tai<br/>Thành phố Đà Nẵng</div>
          <div>Số phiếu: <strong><xsl:value-of select="$ma"/></strong><br/>Ngày lập: <xsl:call-template name="ngay"><xsl:with-param name="d" select="$p/ngayLap"/></xsl:call-template></div>
        </header>
        <h1>Phiếu cấp phát hàng cứu trợ</h1>
        <dl>
          <dt>Người nhận</dt><dd><xsl:value-of select="$yc/hoTen"/> (<xsl:value-of select="$yc/sdt"/>)</dd>
          <dt>Địa chỉ</dt><dd><xsl:value-of select="$yc/diaChi"/>, <xsl:value-of select="key('theoMa', $yc/maKV)/ten"/></dd>
          <dt>Số người</dt><dd><xsl:value-of select="$yc/soNguoi"/></dd>
          <dt>Mã yêu cầu</dt><dd><xsl:value-of select="$yc/@ma"/></dd>
          <dt>Người giao</dt><dd><xsl:value-of select="$tnv/hoTen"/> (<xsl:value-of select="$tnv/sdt"/>)</dd>
        </dl>
        <table>
          <thead><tr><th>STT</th><th>Mã hàng</th><th>Tên hàng</th><th>Đơn vị</th><th class="so">Số lượng</th></tr></thead>
          <tbody>
            <xsl:for-each select="$p/chiTiet/dong">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><xsl:value-of select="@maHang"/></td>
                <td><xsl:value-of select="key('theoMa', @maHang)/ten"/></td>
                <td><xsl:value-of select="key('theoMa', @maHang)/donVi"/></td>
                <td class="so"><xsl:value-of select="@soLuong"/></td>
              </tr>
            </xsl:for-each>
          </tbody>
          <tfoot><tr><td colspan="4">Số mặt hàng</td><td class="so"><xsl:value-of select="count($p/chiTiet/dong)"/></td></tr></tfoot>
        </table>
        <div class="ky">
          <div>Người lập phiếu<span><xsl:value-of select="key('theoMa', $p/nguoiLap)/hoTen"/></span></div>
          <div>Người giao<span><xsl:value-of select="$tnv/hoTen"/></span></div>
          <div>Người nhận<span><xsl:value-of select="$yc/hoTen"/></span></div>
        </div>
      </body>
    </html>
  </xsl:template>

  <xsl:template name="ngay">
    <xsl:param name="d"/>
    <xsl:value-of select="concat(substring($d, 9, 2), '/', substring($d, 6, 2), '/', substring($d, 1, 4), ' ', substring($d, 12, 5))"/>
  </xsl:template>
</xsl:stylesheet>
