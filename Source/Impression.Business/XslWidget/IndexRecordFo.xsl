<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <!--
    Permet l'affichage des Index-Record d'Abraxas et de Baumer.
    
    Le paramètre "display-remaining-pages-index-record-abraxas" est utile car l'Index-Record
    d'Abraxas doit apparaître uniquement sur le recto de la première page et le recto de
    la seconde page (mais sur les autres éventuelles suivantes pages).
    Tandis que celui de Baumer doit apparaître sur tous les rectos de toutes les pages.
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