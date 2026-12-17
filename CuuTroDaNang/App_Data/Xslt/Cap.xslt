<?xml version="1.0" encoding="utf-8"?>
<!-- Chuyển một cảnh báo sang CAP 1.2 (Common Alerting Protocol), chuẩn XML quốc tế cho cảnh báo khẩn cấp.
     status = Exercise vì đây là dữ liệu diễn tập, không phải cảnh báo thật. -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns="urn:oasis:names:tc:emergency:cap:1.2">
  <xsl:output method="xml" encoding="utf-8" indent="yes"/>
  <xsl:param name="ma"/>
  <xsl:key name="khuVuc" match="khuVuc" use="@ma"/>
  <xsl:template match="/gop">
    <xsl:for-each select="danhSachCanhBao/canhBao[@ma = $ma]">
      <xsl:variable name="kv" select="key('khuVuc', maKV)"/>
      <alert>
        <identifier><xsl:value-of select="concat('cuutro-danang-', @ma)"/></identifier>
        <sender>cuutro-danang@example.invalid</sender>
        <sent><xsl:value-of select="concat(substring(batDau, 1, 19), '+07:00')"/></sent>
        <status>Exercise</status>
        <msgType>Alert</msgType>
        <scope>Public</scope>
        <info>
          <language>vi-VN</language>
          <category><xsl:choose><xsl:when test="loai = 'Sạt lở đất'">Geo</xsl:when><xsl:otherwise>Met</xsl:otherwise></xsl:choose></category>
          <event><xsl:value-of select="loai"/></event>
          <urgency><xsl:choose><xsl:when test="capDo &gt;= 4">Immediate</xsl:when><xsl:otherwise>Expected</xsl:otherwise></xsl:choose></urgency>
          <severity><xsl:choose><xsl:when test="capDo = 5">Extreme</xsl:when><xsl:when test="capDo &gt;= 3">Severe</xsl:when><xsl:when test="capDo = 2">Moderate</xsl:when><xsl:otherwise>Minor</xsl:otherwise></xsl:choose></severity>
          <certainty>Likely</certainty>
          <expires><xsl:value-of select="concat(substring(ketThuc, 1, 19), '+07:00')"/></expires>
          <headline><xsl:value-of select="tieuDe"/></headline>
          <description><xsl:value-of select="noiDung"/></description>
          <area>
            <areaDesc><xsl:value-of select="$kv/ten"/></areaDesc>
            <circle><xsl:value-of select="concat($kv/viDo, ',', $kv/kinhDo, ' 3')"/></circle>
          </area>
        </info>
      </alert>
    </xsl:for-each>
  </xsl:template>
</xsl:stylesheet>
