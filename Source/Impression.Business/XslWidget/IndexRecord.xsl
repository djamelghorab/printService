<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="IndexRecord">
    <xsl:param name="firstpage" select="'false'" />
    <xsl:param name="remainingpage" select="'false'" />

    <indexrecord>

      <xsl:if test="$firstpage = 'true'">
        <xsl:call-template name="FirstPageIndexRecord" />
      </xsl:if>

      <xsl:if test="$remainingpage = 'true'">
        <xsl:call-template name="RemainingPageIndexRecord" />
      </xsl:if>

    </indexrecord>
  </xsl:template>

  <xsl:template name="FirstPageIndexRecord">
    <xsl:if test="FirstPageIndexRecordAbraxas != ''">
      <firstpageindexrecordabraxas>
        <xsl:value-of select="FirstPageIndexRecordAbraxas"/>
      </firstpageindexrecordabraxas>
    </xsl:if>
    <xsl:if test="FirstPageIndexRecordBaumer != ''">
      <firstpageindexrecordbaumer>
        <xsl:value-of select="FirstPageIndexRecordBaumer"/>
      </firstpageindexrecordbaumer>
    </xsl:if>
  </xsl:template>

  <xsl:template name="RemainingPageIndexRecord">
    <xsl:if test="RemainingPagesIndexRecordAbraxas != ''">
      <remainingpagesindexrecordabraxas>
        <xsl:value-of select="RemainingPagesIndexRecordAbraxas"/>
      </remainingpagesindexrecordabraxas>
    </xsl:if>
    <xsl:if test="RemainingPagesIndexRecordBaumer != ''">
      <remainingpagesindexrecordbaumer>
        <xsl:value-of select="RemainingPagesIndexRecordBaumer"/>
      </remainingpagesindexrecordbaumer>
    </xsl:if>
  </xsl:template>
</xsl:stylesheet>