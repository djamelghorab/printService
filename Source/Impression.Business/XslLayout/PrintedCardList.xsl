<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="PrintedCardList">
    <document>
      <xsl:attribute name="debug">
        <xsl:value-of select="Debug"/>
      </xsl:attribute>

      <remainingpage>
        <headerremainingpage>
          <description>Stimmberechtigt für</description>
          <swissabroad>Auslandschweizer/-in</swissabroad>
          <page>Seite</page>
          <pageon>von</pageon>
        </headerremainingpage>

        <xsl:apply-templates select="Electors"/>

      </remainingpage>

    </document>
  </xsl:template>

  <xsl:template match="Electors">
    <electors>
      <id>Kennziffer</id>
      <description>Stimmberechtigter</description>

      <xsl:apply-templates select="Elector">
        <xsl:sort select="LastNameFirstName"/>
      </xsl:apply-templates>

    </electors>
  </xsl:template>

  <xsl:template match="Elector">
    <elector>
      <xsl:attribute name="id">
        <xsl:value-of select="VoterIdentification"/>
      </xsl:attribute>

      <xsl:value-of select="LastNameFirstName"/>

      <xsl:if test="AddressSpace2">
        <xsl:text>&#160;</xsl:text>
        <xsl:value-of select="AddressSpace2"/>
      </xsl:if>

      <xsl:if test="AddressSpace3">
        <xsl:text>&#160;</xsl:text>
        <xsl:value-of select="AddressSpace3"/>
      </xsl:if>

      <xsl:if test="AddressSpace4">
        <xsl:text>&#160;</xsl:text>
        <xsl:value-of select="AddressSpace4"/>
      </xsl:if>

      <xsl:if test="AddressSpace5">
        <xsl:text>&#160;</xsl:text>
        <xsl:value-of select="AddressSpace5"/>
      </xsl:if>
    </elector>
  </xsl:template>

</xsl:stylesheet>
