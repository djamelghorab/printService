<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="WebsiteInfo">
    <xsl:param name="title" />
    <xsl:param name="link_label" />
    <xsl:param name="fingerprint_label" />
    <xsl:param name="image" />


    <websiteinfo>
      <title>
        <xsl:value-of select="$title"/>
      </title>
      <image>
        <xsl:value-of select="$image"/>
      </image>
      <linklabel>
        <xsl:value-of select="$link_label"/>
      </linklabel>
      <url>
        <xsl:value-of select="EvotingWebSite"/>
      </url>
      <fingerprintlabel>
        <xsl:value-of select="$fingerprint_label"/>
      </fingerprintlabel>
      <fingerprint>
        <xsl:value-of select="FingerPrint"/>
      </fingerprint>
    </websiteinfo>
  </xsl:template>

</xsl:stylesheet>