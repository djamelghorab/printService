<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="ContactInfo">
    <xsl:param name="support_title" />
    <xsl:param name="address_title" />

    <contactinfo>
      <support>
        <title>
          <xsl:value-of select="$support_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/de/TextLine1"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/de/TextLine2"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/de/TextLine3"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/de/TextLine4"/>
        </contactline>
      </support>

      <address>
        <title>
          <xsl:value-of select="$address_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/de/TextLine1"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/de/TextLine2"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/de/TextLine3"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/de/TextLine4"/>
        </contactline>
      </address>
    </contactinfo>
  </xsl:template>

</xsl:stylesheet>