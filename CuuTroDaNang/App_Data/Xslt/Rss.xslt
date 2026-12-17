<?xml version="1.0" encoding="utf-8"?>
<!-- Chuyển danh sách cảnh báo thành nguồn tin RSS 2.0 -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:atom="http://www.w3.org/2005/Atom">
  <xsl:output method="xml" encoding="utf-8" indent="yes"/>
  <xsl:param name="goc"/>
  <xsl:key name="khuVuc" match="khuVuc" use="@ma"/>
  <xsl:template match="/gop">
    <rss version="2.0">
      <channel>
        <title>Cảnh báo thiên tai Đà Nẵng (dữ liệu mô phỏng)</title>
        <link><xsl:value-of select="$goc"/>CanhBao.aspx</link>
        <description>Các cảnh báo thiên tai đang có hiệu lực. Dữ liệu mô phỏng của đồ án môn Công nghệ XML.</description>
        <language>vi</language>
        <atom:link href="{$goc}Rss.ashx" rel="self" type="application/rss+xml"/>
        <xsl:for-each select="danhSachCanhBao/canhBao">
          <xsl:sort select="capDo" data-type="number" order="descending"/>
          <item>
            <title>[Cấp <xsl:value-of select="capDo"/>] <xsl:value-of select="tieuDe"/></title>
            <link><xsl:value-of select="concat($goc, 'CanhBao.aspx#', @ma)"/></link>
            <guid isPermaLink="false"><xsl:value-of select="concat('cuutro-danang-', @ma, '-', batDau)"/></guid>
            <category><xsl:value-of select="loai"/></category>
            <pubDate><xsl:value-of select="@rfc"/></pubDate>
            <description><xsl:value-of select="concat(key('khuVuc', maKV)/ten, '. ', noiDung)"/></description>
          </item>
        </xsl:for-each>
      </channel>
    </rss>
  </xsl:template>
</xsl:stylesheet>
