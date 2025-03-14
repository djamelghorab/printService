<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="indexrecord">
    <xsl:param name="firstpage" select="'false'" />
    <xsl:param name="remainingpage" select="'false'" />

    <indexrecord>

      <xsl:if test="$firstpage = 'true'">
        <xsl:call-template name="firstpageindexrecord" />
      </xsl:if>

      <xsl:if test="$remainingpage = 'true'">
        <xsl:call-template name="remainingpageindexrecord" />
      </xsl:if>

    </indexrecord>
  </xsl:template>

  <xsl:template name="firstpageindexrecord">
    <xsl:if test="firstpageindexrecordabraxas != ''">
      <firstpageindexrecordabraxas>
        <xsl:value-of select="firstpageindexrecordabraxas"/>
      </firstpageindexrecordabraxas>
    </xsl:if>
    <xsl:if test="firstpageindexrecordbaumer != ''">
      <firstpageindexrecordbaumer>
        <xsl:value-of select="firstpageindexrecordbaumer"/>
      </firstpageindexrecordbaumer>
    </xsl:if>
  </xsl:template>

  <xsl:template name="remainingpageindexrecord">
    <xsl:if test="remainingpagesindexrecordabraxas != ''">
      <remainingpagesindexrecordabraxas>
        <xsl:value-of select="remainingpagesindexrecordabraxas"/>
      </remainingpagesindexrecordabraxas>
    </xsl:if>
    <xsl:if test="remainingpagesindexrecordbaumer != ''">
      <remainingpagesindexrecordbaumer>
        <xsl:value-of select="remainingpagesindexrecordbaumer"/>
      </remainingpagesindexrecordbaumer>
    </xsl:if>
  </xsl:template>
</xsl:stylesheet>