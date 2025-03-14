<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:fo="http://www.w3.org/1999/XSL/Format" xmlns:xf="http://www.ecrion.com/xf/1.0" xmlns:ps="http://xmlgraphics.apache.org/fop/postscript">

  <xsl:variable name="debug" select="/document/@debug"></xsl:variable>
  <xsl:variable name="show_debug_colors">true</xsl:variable>
  
  <xsl:variable name="heightregionbeforefirstpage">13mm</xsl:variable>
  <xsl:variable name="heightregionbeforeremainingpage">6mm</xsl:variable>
  <xsl:variable name="background-color-region-body">LavenderBlush</xsl:variable>
  <xsl:variable name="background-color-region-before">DeepSkyBlue</xsl:variable>
  <xsl:variable name="border-block-container">1px solid Green</xsl:variable>
  <xsl:variable name="border-block">1px solid GreenYellow</xsl:variable>
  <xsl:variable name="border-table">1px solid Blue</xsl:variable>

  <xsl:attribute-set name="global.page.style">
    <xsl:attribute name="font-family">Helvetica, Arial</xsl:attribute>
    <xsl:attribute name="font-selection-strategy">character-by-character</xsl:attribute>
  </xsl:attribute-set>

  <xsl:template match="document">
    <fo:root xmlns:fo="http://www.w3.org/1999/XSL/Format"
             xsl:use-attribute-sets="global.page.style">
      <fo:layout-master-set>
        <fo:simple-page-master master-name="remainingpage"
                               page-height="297mm"
                               page-width="210mm"
                               margin-top="9mm"
                               margin-right="9mm"
                               margin-bottom="9mm"
                               margin-left="9mm">

          <fo:region-body margin-top="{$heightregionbeforeremainingpage}+2mm"
                          column-count="2"
                          column-gap="2mm">
            <xsl:if test="$debug='true'">
              <xsl:attribute name="background-color">
                <xsl:copy-of select="$background-color-region-body" />
              </xsl:attribute>
            </xsl:if>
          </fo:region-body>

          <fo:region-before extent="{$heightregionbeforeremainingpage}">
            <xsl:if test="$debug='true'">
              <xsl:attribute name="background-color">
                <xsl:copy-of select="$background-color-region-before" />
              </xsl:attribute>
            </xsl:if>
          </fo:region-before>
        </fo:simple-page-master>
      </fo:layout-master-set>

      <xsl:apply-templates select="remainingpage" />
    </fo:root>
  </xsl:template>

  <xsl:template match="remainingpage">
    <fo:page-sequence master-reference="remainingpage" initial-page-number="1">

      <fo:static-content flow-name="xsl-region-before">

        <fo:block-container height="{$heightregionbeforeremainingpage}">
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-block-container" />
            </xsl:attribute>
          </xsl:if>
          <fo:block>
            <xsl:if test="$debug='true'">
              <xsl:attribute name="border">
                <xsl:copy-of select="$border-block" />
              </xsl:attribute>
            </xsl:if>

            <xsl:apply-templates select="headerremainingpage" />
          </fo:block>
        </fo:block-container>

      </fo:static-content>

      <fo:flow flow-name="xsl-region-body">
        <fo:block>

          <xsl:apply-templates select="electors" />
        </fo:block>
      </fo:flow>

    </fo:page-sequence>
  </xsl:template>

  <xsl:template match="headerremainingpage">
    <fo:table>
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-table" />
        </xsl:attribute>
      </xsl:if>
      <fo:table-column column-width="64mm">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-column column-width="64mm">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-column column-width="64mm">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-body>

        <fo:table-row height="{$heightregionbeforeremainingpage}">

          <fo:table-cell display-align="after">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="description" />
            </fo:block>
          </fo:table-cell>

          <fo:table-cell text-align="center"
                         display-align="after">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="swissabroad" />
            </fo:block>
          </fo:table-cell>

          <fo:table-cell text-align="right"
                         display-align="after">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="page" />
              <xsl:text>&#160;</xsl:text>
              <fo:page-number />
              <xsl:text>&#160;</xsl:text>
              <xsl:apply-templates select="pageon" />
              <xsl:text>&#160;</xsl:text>
              <fo:page-number-citation-last ref-id="end" />
            </fo:block>
          </fo:table-cell>

        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="electors">
    <fo:table>
      <fo:table-column column-width="24mm"
          border-left="1px solid Grey"
          border-right="1px solid Grey">
      </fo:table-column>
      <fo:table-column column-width="70mm"
                       border-right="1px solid Grey">
      </fo:table-column>

      <fo:table-header border-top="1px solid Grey"
                       border-bottom="1px solid Grey"
                       background-color="Grey"
                       color="White">
        <fo:table-row font-weight="bold">
          <fo:table-cell padding-left="1mm">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="id" />
            </fo:block>
          </fo:table-cell>

          <fo:table-cell padding-left="1mm">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="description" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

      </fo:table-header>

      <fo:table-body>
        <xsl:apply-templates select="elector" />
      </fo:table-body>
    </fo:table>

    <fo:block id="end" />
  </xsl:template>

  <xsl:template match="elector">
    <fo:table-row border-bottom="1px solid Grey">
      <fo:table-cell padding-left="1mm">
        <fo:block font-size="7pt">
          <xsl:apply-templates select="@id" />
        </fo:block>
      </fo:table-cell>

      <fo:table-cell padding-left="1mm">
        <fo:block-container overflow="hidden" height="3mm">
          <fo:block font-size="7pt">
            <xsl:value-of select="." />
          </fo:block>
        </fo:block-container>
      </fo:table-cell>

    </fo:table-row>
  </xsl:template>

</xsl:stylesheet>
