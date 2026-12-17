<?xml version="1.0" encoding="utf-8"?>
<!-- In danh sách của bất kỳ bảng nào. Đầu vào: <bao tieuDe=""><cot ten="" nhan=""/>...<duLieu>...</duLieu></bao> -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-system="about:legacy-compat"/>
  <xsl:param name="tuKhoa"/>
  <xsl:param name="ngayIn"/>
  <xsl:param name="css"/>
  <xsl:variable name="hoa" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZĐÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="thuong" select="'abcdefghijklmnopqrstuvwxyzđàáảãạăằắẳẵặâầấẩẫậèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>

  <xsl:template match="/bao">
    <html lang="vi">
      <head><meta charset="utf-8"/><title><xsl:value-of select="@tieuDe"/></title><link rel="stylesheet" href="{$css}"/></head>
      <body class="ban-in">
        <xsl:variable name="tim" select="translate($tuKhoa, $hoa, $thuong)"/>
        <xsl:variable name="kq" select="duLieu/*[$tim = '' or contains(translate(concat(@ma, ' ', .), $hoa, $thuong), $tim)]"/>
        <form class="khong-in" method="get">
          <input type="hidden" name="bang" value="{@bang}"/>
          <label>Tìm trong danh sách <input name="q" value="{$tuKhoa}"/></label>
          <button>Tìm</button>
          <button type="button" onclick="print()">In</button>
        </form>
        <h1><xsl:value-of select="@tieuDe"/></h1>
        <p>In lúc <xsl:value-of select="$ngayIn"/>. Có <xsl:value-of select="count($kq)"/> bản ghi<xsl:if test="$tuKhoa != ''"> khớp với “<xsl:value-of select="$tuKhoa"/>”</xsl:if>.</p>
        <table>
          <thead><tr><th>STT</th><th>Mã</th><xsl:for-each select="cot"><th><xsl:value-of select="@nhan"/></th></xsl:for-each></tr></thead>
          <tbody>
            <xsl:for-each select="$kq">
              <xsl:sort select="@ma"/>
              <xsl:variable name="dong" select="."/>
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><xsl:value-of select="@ma"/></td>
                <xsl:for-each select="/bao/cot">
                  <xsl:variable name="ten" select="@ten"/>
                  <td><xsl:value-of select="$dong/*[name() = $ten]"/></td>
                </xsl:for-each>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
