<?xml version="1.0" encoding="utf-8"?>
<!-- Vẽ biểu đồ thanh ngang bằng SVG. SVG cũng là XML nên XSLT tạo ra được trực tiếp. -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:template match="/thongKe">
    <xsl:variable name="lon"><xsl:for-each select="muc"><xsl:sort select="@giaTri" data-type="number" order="descending"/><xsl:if test="position() = 1"><xsl:value-of select="@giaTri"/></xsl:if></xsl:for-each></xsl:variable>
    <xsl:variable name="cao" select="count(muc) * 34 + 6"/>
    <svg xmlns="http://www.w3.org/2000/svg" class="bd-cot" viewBox="0 0 520 {$cao}" role="img" aria-label="{@ten}">
      <xsl:for-each select="muc">
        <xsl:variable name="y" select="(position() - 1) * 34 + 6"/>
        <xsl:variable name="rong"><xsl:choose><xsl:when test="$lon &gt; 0"><xsl:value-of select="@giaTri div $lon * 290"/></xsl:when><xsl:otherwise>0</xsl:otherwise></xsl:choose></xsl:variable>
        <g style="--i:{position()}">
          <title><xsl:value-of select="concat(@nhan, ': ', @giaTri)"/></title>
          <text x="172" y="{$y + 17}" text-anchor="end"><xsl:value-of select="@nhan"/></text>
          <rect class="nen" x="184" y="{$y + 2}" width="290" height="20" rx="4"/>
          <rect class="cot {@lop}" x="184" y="{$y + 2}" width="{$rong}" height="20" rx="4"/>
          <text class="so" x="{184 + $rong + 8}" y="{$y + 17}"><xsl:value-of select="@giaTri"/></text>
        </g>
      </xsl:for-each>
    </svg>
  </xsl:template>
</xsl:stylesheet>
