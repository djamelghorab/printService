<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="websiteinfo">
    <xsl:param name="title" />
    <xsl:param name="fingerprint_label" />

    <websiteinfo>
      <title>
        <xsl:value-of select="$title"/>
      </title>
      <url>
        <xsl:value-of select="adresseguichet"/>
      </url>
      <fingerprintlabel>
        <xsl:value-of select="$fingerprint_label"/>
      </fingerprintlabel>
      <fingerprint>
        <xsl:value-of select="empreinte"/>
      </fingerprint>
    </websiteinfo>
  </xsl:template>
  
</xsl:stylesheet>