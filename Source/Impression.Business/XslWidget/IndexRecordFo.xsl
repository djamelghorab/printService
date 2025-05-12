<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <!--
  Allows the display of the Abraxas and Baumer Index-Records.
  
  The parameter "display-remaining-pages-index-record-abraxas" is useful because 
  the Abraxas Index-Record must appear only on the front of the first page 
  and the front of the second page (but not on any subsequent pages).
  While the Baumer Index-Record must appear on the front of all pages.
  -->


  <xsl:template match="indexrecord">
    <xsl:param name="display-remaining-pages-index-record-abraxas" />
    <fo:block>

      <xsl:call-template name="firstpageindexrecord" />

      <xsl:call-template name="remainingpageindexrecord">
        <xsl:with-param name="display-remaining-pages-index-record-abraxas"
                        select="$display-remaining-pages-index-record-abraxas" />
      </xsl:call-template>

    </fo:block>
  </xsl:template>

  <xsl:template name="firstpageindexrecord">

    <xsl:if test="firstpageindexrecordabraxas != ''">

      <xsl:call-template name="blockabraxas">
        <xsl:with-param name="content"
                        select="firstpageindexrecordabraxas" />
      </xsl:call-template>

    </xsl:if>

    <xsl:if test="firstpageindexrecordbaumer != ''">

      <xsl:call-template name="blockbaumer">
        <xsl:with-param name="content"
                        select="firstpageindexrecordbaumer" />
      </xsl:call-template>

    </xsl:if>

  </xsl:template>

  <xsl:template name="remainingpageindexrecord">
    <xsl:param name="display-remaining-pages-index-record-abraxas" select="'false'" />

    <xsl:if test="remainingpagesindexrecordabraxas != '' and $display-remaining-pages-index-record-abraxas = 'true'">

      <xsl:call-template name="blockabraxas">
        <xsl:with-param name="content" select="remainingpagesindexrecordabraxas" />
      </xsl:call-template>

    </xsl:if>

    <xsl:if test="remainingpagesindexrecordbaumer != ''">

      <xsl:call-template name="blockbaumer">
        <xsl:with-param name="content" select="remainingpagesindexrecordbaumer" />
      </xsl:call-template>

    </xsl:if>

  </xsl:template>

  <xsl:template name="blockabraxas">
    <xsl:param name="content" />
    <fo:block font-family="Arial"
              font-size="2pt"
              color="white">
      <xsl:value-of select="$content"/>
    </fo:block>
  </xsl:template>

  <xsl:template name="blockbaumer">
    <xsl:param name="content" />
    <fo:block font-family="Arial"
          font-size="2pt"
          color="white">
      <xsl:value-of select="$content"/>
    </fo:block>
  </xsl:template>

</xsl:stylesheet>