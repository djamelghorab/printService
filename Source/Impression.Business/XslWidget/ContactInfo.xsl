<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="ContactInfo">
    <xsl:param name="support_title" />
    <xsl:param name="address_title" />
    <xsl:param name="timetable_title" />
    <xsl:param name="language" select="'de'" />

    <contactinfo>
      <support>
        <title>
          <xsl:value-of select="$support_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/*[name()=$language]/TextLine1"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/*[name()=$language]/TextLine2"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/*[name()=$language]/TextLine3"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="EvotingHelpdeskInfoTextLines/*[name()=$language]/TextLine4"/>
        </contactline>
      </support>

      <address>
        <title>
          <xsl:value-of select="$address_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine1"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine2"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine3"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine4"/>
        </contactline>
      </address>

      <timetable>
        <title>
          <xsl:value-of select="$timetable_title"/>
        </title>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine5"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine6"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine7"/>
        </contactline>
        <contactline>
          <xsl:apply-templates select="FreeTextLines/*[name()=$language]/TextLine8"/>
        </contactline>
      </timetable>
    </contactinfo>
  </xsl:template>

</xsl:stylesheet>