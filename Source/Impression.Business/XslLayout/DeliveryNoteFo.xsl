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
        <fo:simple-page-master master-name="firstpage"
                               page-height="297mm"
                               page-width="210mm"
                               margin-top="10mm"
                               margin-right="10mm"
                               margin-bottom="10mm"
                               margin-left="10mm">

          <fo:region-body margin-top="{$heightregionbeforefirstpage}"
                          column-count="2"
                          column-gap="2mm">
            <xsl:if test="$debug='true'">
              <xsl:attribute name="background-color">
                <xsl:copy-of select="$background-color-region-body" />
              </xsl:attribute>
            </xsl:if>
          </fo:region-body>

          <fo:region-before extent="{$heightregionbeforefirstpage}">
            <xsl:if test="$debug='true'">
              <xsl:attribute name="background-color">
                <xsl:copy-of select="$background-color-region-before" />
              </xsl:attribute>
            </xsl:if>
          </fo:region-before>
        </fo:simple-page-master>
      </fo:layout-master-set>

      <xsl:apply-templates select="firstpage" />
    </fo:root>
  </xsl:template>

  <xsl:template match="firstpage">

    <fo:page-sequence master-reference="firstpage" force-page-count="no-force">

      <fo:static-content flow-name="xsl-region-before">

        <fo:block-container height="{$heightregionbeforefirstpage}">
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

            <xsl:apply-templates select="headerfirstpage" />
          </fo:block>
        </fo:block-container>

      </fo:static-content>

      <fo:flow flow-name="xsl-region-body">

        <fo:block-container span="all">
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

            <xsl:apply-templates select="printinformations" />
          </fo:block>
        </fo:block-container>

        <xsl:call-template name="block-espacement" />

        <fo:block-container span="all">
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-block-container" />
            </xsl:attribute>
          </xsl:if>
          <fo:block padding-bottom="1mm">
            <xsl:apply-templates select="groups/title" />
          </fo:block>

        </fo:block-container>


        <fo:block-container span="all">
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-block-container" />
            </xsl:attribute>
          </xsl:if>
          <fo:block>
            <xsl:apply-templates select="groups" />
          </fo:block>
        </fo:block-container>

        <xsl:call-template name="block-espacement" />

        <fo:block-container height="22mm"
                            span="all">
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-block-container" />
            </xsl:attribute>
          </xsl:if>
          <fo:block>
            <xsl:apply-templates select="signature" />
          </fo:block>
        </fo:block-container>


        <fo:block-container height="20mm"
                            display-align="center"
                            span="all">
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-block-container" />
            </xsl:attribute>
          </xsl:if>
          <fo:block>
            <xsl:apply-templates select="printcenter" />
          </fo:block>
        </fo:block-container>
      </fo:flow>
    </fo:page-sequence>
  </xsl:template>

  <xsl:template match="headerfirstpage">
    <fo:table>
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-table" />
        </xsl:attribute>
      </xsl:if>
      <fo:table-column column-width="50%">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-column column-width="50%">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-body>
        <fo:table-row height="{$heightregionbeforefirstpage}">
          <fo:table-cell display-align="after">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="description" />
            </fo:block>
          </fo:table-cell>
          <fo:table-cell display-align="before">
            <fo:block text-align="right">
              <fo:external-graphic src="{logo}"
                                   content-height="10mm"
                                   vertical-align="bottom" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="printinformations">
    <fo:block font-size="18pt">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-block" />
        </xsl:attribute>
      </xsl:if>

      <xsl:apply-templates select="title" />
    </fo:block>

    <fo:block font-size="8pt">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-block" />
        </xsl:attribute>
      </xsl:if>

      <xsl:apply-templates select="subtitle" />
    </fo:block>
    <fo:block margin-top="3mm"
              margin-bottom="3mm"
              border-top="1px solid grey" />

    <fo:block margin-top="3mm"
              margin-bottom="3mm">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-block" />
        </xsl:attribute>
      </xsl:if>

      <xsl:apply-templates select="ballotof" />
    </fo:block>

    <fo:block margin-top="3mm"
              margin-bottom="3mm">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-block" />
        </xsl:attribute>
      </xsl:if>

      <xsl:apply-templates select="description" />
    </fo:block>

    <fo:block margin-top="3mm">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-block" />
        </xsl:attribute>
      </xsl:if>

      <xsl:apply-templates select="complement" />
    </fo:block>
  </xsl:template>

  <xsl:template match="groups">
    <fo:table font-size="8pt">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-table" />
        </xsl:attribute>
      </xsl:if>

      <fo:table-column column-width="auto"/>
      <fo:table-column column-width="20mm"/>

      <fo:table-header>
        <fo:table-row border-bottom="0.2mm solid black">
          <fo:table-cell>
            <fo:block>
            </fo:block>
          </fo:table-cell>
          <fo:table-cell>
            <fo:block>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-header>

      <fo:table-footer>
        <fo:table-row border-top="0.4mm solid black"
                      border-bottom="0.2mm solid black">
          <fo:table-cell border-left="0.2mm solid black">
            <fo:block margin="1mm 2mm 1mm 2mm"
                      font-weight="bold">
              <xsl:apply-templates select="totaltestelectorslabel" />
            </fo:block>
          </fo:table-cell>
          <fo:table-cell border-left="0.2mm solid black"
                         border-right="0.2mm solid black">
            <fo:block margin="1mm 2mm 1mm 2mm"
                      text-align="right"
                      font-weight="bold">
              <xsl:apply-templates select="totaltestelectors" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row border-bottom="0.2mm solid black">
          <fo:table-cell border-left="0.2mm solid black">
            <fo:block margin="1mm 2mm 1mm 2mm"
                      font-weight="bold">
              <xsl:apply-templates select="totalproductionelectorslabel" />
            </fo:block>
          </fo:table-cell>
          <fo:table-cell border-left="0.2mm solid black"
                         border-right="0.2mm solid black">
            <fo:block margin="1mm 2mm 1mm 2mm"
                      text-align="right"
                      font-weight="bold">
              <xsl:apply-templates select="totalproductionelectors" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row border-top="0.4mm solid black"
                      border-bottom="0.2mm solid black">
          <fo:table-cell border-left="0.2mm solid black">
            <fo:block margin="1mm 2mm 1mm 2mm"
                      font-weight="bold">
              <xsl:apply-templates select="totalelectorslabel" />
            </fo:block>
          </fo:table-cell>
          <fo:table-cell border-left="0.2mm solid black"
                         border-right="0.2mm solid black">
            <fo:block margin="1mm 2mm 1mm 2mm"
                      text-align="right"
                      font-weight="bold">
              <xsl:apply-templates select="totalelectors" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-footer>

      <fo:table-body>
        <xsl:apply-templates select="group" />
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="group">
    <fo:table-row border-bottom="0.2mm solid black">
      <fo:table-cell border-left="0.2mm solid black">
        <fo:block margin="1mm 2mm 1mm 2mm">
          <xsl:apply-templates select="filename" />
        </fo:block>
      </fo:table-cell>
      <fo:table-cell border-left="0.2mm solid black"
                     border-right="0.2mm solid black">
        <fo:block margin="1mm 2mm 1mm 2mm"
                  text-align="right">
          <xsl:apply-templates select="nbElecteurs" />
        </fo:block>
      </fo:table-cell>
    </fo:table-row>
  </xsl:template>

  <xsl:template match="signature">
    <fo:table>
      <fo:table-column column-width="50%">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-column column-width="50%">
        <xsl:if test="$debug='true'">
          <xsl:attribute name="border">
            <xsl:copy-of select="$border-table" />
          </xsl:attribute>
        </xsl:if>
      </fo:table-column>
      <fo:table-body>
        <fo:table-row>
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-table" />
            </xsl:attribute>
          </xsl:if>
          <fo:table-cell number-columns-spanned="2">
            <fo:block padding-bottom="1mm">
              <xsl:apply-templates select="title" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
        <fo:table-row background-color="LightGrey"
                      height="11mm">
          <xsl:if test="$debug='true'">
            <xsl:attribute name="border">
              <xsl:copy-of select="$border-table" />
            </xsl:attribute>
          </xsl:if>
          <fo:table-cell display-align="center">
            <fo:block font-size="8pt"
                      margin-left="2mm">
              <xsl:apply-templates select="process" />
            </fo:block>
          </fo:table-cell>
          <fo:table-cell display-align="center">
            <fo:block font-size="8pt">
              <xsl:apply-templates select="name" />
            </fo:block>
            <fo:block font-size="8pt">
              <xsl:apply-templates select="datesignature" />
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template name="block-espacement">
    <fo:block-container height="5mm"
                    span="all">
      <xsl:if test="$debug='true'">
        <xsl:attribute name="border">
          <xsl:copy-of select="$border-block-container" />
        </xsl:attribute>
      </xsl:if>
      <fo:block></fo:block>
    </fo:block-container>
  </xsl:template>

</xsl:stylesheet>
