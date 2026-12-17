<?xml version="1.0" encoding="utf-8"?>
<!-- Vẽ biểu đồ vòng: mỗi phần là một đường tròn chỉ hiện một đoạn nhờ stroke-dasharray -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:template match="/thongKe">
    <xsl:variable name="tong" select="sum(muc/@giaTri)"/>
    <div class="bd-tron">
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 120" role="img" aria-label="{@ten}">
        <circle class="nen" cx="60" cy="60" r="46"/>
        <g transform="rotate(-90 60 60)">
          <xsl:for-each select="muc[@giaTri &gt; 0]">
            <xsl:variable name="dau" select="sum(preceding-sibling::muc/@giaTri) div $tong * 100"/>
            <xsl:variable name="phan" select="@giaTri div $tong * 100"/>
            <circle class="phan {@lop}" cx="60" cy="60" r="46" pathLength="100" stroke-dasharray="{$phan - 0.8} {100.8 - $phan}" stroke-dashoffset="{0 - $dau}" style="--i:{position()}">
              <title><xsl:value-of select="concat(@nhan, ': ', @giaTri)"/></title>
            </circle>
          </xsl:for-each>
        </g>
        <text x="60" y="63" text-anchor="middle" class="tong"><xsl:value-of select="$tong"/></text>
        <text x="60" y="77" text-anchor="middle" class="donvi"><xsl:value-of select="@donVi"/></text>
      </svg>
      <ul>
        <xsl:for-each select="muc">
          <li><i class="{@lop}"><xsl:text> </xsl:text></i><span><xsl:value-of select="@nhan"/></span><b><xsl:value-of select="@giaTri"/></b></li>
        </xsl:for-each>
      </ul>
    </div>
  </xsl:template>
</xsl:stylesheet>
