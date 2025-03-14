<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="contactinfo">
    <xsl:param name="support_title" />
    <xsl:param name="address_title" />

    <contactinfo>
      <support>
        <title>
          <xsl:value-of select="$support_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline1"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline2"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline3"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline4"/>
        </contactline>
      </support>

      <address>
        <title>
          <xsl:value-of select="$address_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="freetextlines/de/textline1"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="freetextlines/de/textline2"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="freetextlines/de/textline3"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="freetextlines/de/textline4"/>
        </contactline>
      </address>
    </contactinfo>
  </xsl:template>

</xsl:stylesheet>