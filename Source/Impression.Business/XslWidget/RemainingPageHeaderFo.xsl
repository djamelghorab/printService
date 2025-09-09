<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />
  <xsl:import href="res://IndexRecordFo.xsl" />

  <xsl:template match="remainingpageheader">
    <xsl:param name="display_index_record" />
    <xsl:param name="display_abraxas_index_record" />
    <xsl:param name="display_barcode_header" />
    <xsl:param name="display_name_header" select="$display_barcode_header"/>
    <xsl:param name="display_verificationcodes_header" select="'true'"/>

    <fo:block-container xsl:use-attribute-sets="debug.color.green">

      <xsl:attribute name="margin-left">
        <xsl:value-of select="$global_margin_left"/>
      </xsl:attribute>

      <xsl:attribute name="margin-right">
        <xsl:value-of select="$global_margin_right"/>
      </xsl:attribute>

      <fo:block-container margin="0">
        <fo:block-container height="7mm">
          <fo:block>
            <xsl:if test="$display_index_record = 'true'">
              <xsl:apply-templates select="indexrecord" >
                <xsl:with-param name="display-remaining-pages-index-record-abraxas"
                                select="$display_abraxas_index_record" />
              </xsl:apply-templates>
            </xsl:if>
          </fo:block>
        </fo:block-container>

        <xsl:if test="$display_barcode_header = 'true' or $display_name_header = 'true'">
          <xsl:apply-templates select="barcodeheader">
            <xsl:with-param name="display_barcode_header" select="$display_barcode_header"/>
            <xsl:with-param name="display_name_header" select="$display_name_header"/>
          </xsl:apply-templates>
        </xsl:if>

        <xsl:if test="$display_verificationcodes_header = 'true'">
          <xsl:apply-templates select="verificationcodesheader" />
        </xsl:if>
      </fo:block-container>
    </fo:block-container>
  </xsl:template>

  <xsl:template match="verificationcodesheader">
    <fo:block xsl:use-attribute-sets="debug.color.purple">
      <fo:table>
        <fo:table-column column-width="14mm" />
        <fo:table-column column-width="auto" />
        <fo:table-body>
          <fo:table-row>
            <!-- Negative padding to correct bad image cropping -->
            <fo:table-cell padding-bottom="-2.25mm">
              <fo:block text-align="center"
                        padding-top="-0.75mm"
                        padding-bottom="-1.5mm"
                        xsl:use-attribute-sets="debug.color.pink">
                <fo:external-graphic src="{image}"
                                     content-width="7.5mm"
                                     content-height="7.5mm"
                                     scaling="non-uniform" />
              </fo:block>
            </fo:table-cell>

            <fo:table-cell display-align="center">
              <fo:block font-size="10pt"
                        font-weight="bold">
                <xsl:apply-templates select="title" />
              </fo:block>
            </fo:table-cell>
          </fo:table-row>
        </fo:table-body>
      </fo:table>
    </fo:block>
  </xsl:template>

  <xsl:template match="barcodeheader">
    <xsl:param name="display_barcode_header" />
    <xsl:param name="display_name_header" />
    <fo:block xsl:use-attribute-sets="debug.color.orange">

      <fo:table>
        <fo:table-column column-width="50%"/>
        <fo:table-column column-width="50%"/>
        <fo:table-body>
          <fo:table-row>
            <fo:table-cell>
              <fo:block font-size="10pt" margin-bottom="10pt">
                <xsl:if test="$display_name_header = 'true'">
                  <fo:block>
                    <xsl:apply-templates select="lastnamefirstname"/>
                  </fo:block>
                </xsl:if>
              </fo:block>
            </fo:table-cell>

            <fo:table-cell>
              <fo:block text-align="right"
                        margin-right="8mm">
                <xsl:if test="$display_barcode_header = 'true'">
                  <!--
                Barcode 128 has silent zones (white) at the beginning and end.
                To give the impression that the barcode is aligned to the right with the
                rest of the content, we add a negative margin-right.

                The negative margin-top creates the illusion of alignment
                between the top of the text on the left and the top of the OG barcode -1.4.
                -->

                  <fo:block font-family="Code 128"
                            font-size="20pt"
                            margin-right="-9.4mm"
                            margin-top="-1mm">
                    <xsl:apply-templates select="barcode128"/>
                  </fo:block>

                  <fo:block margin-right="-8mm"
                            font-size="9pt">
                    <xsl:apply-templates select="votingcardidformatted"/>
                  </fo:block>
                </xsl:if>
              </fo:block>
            </fo:table-cell>
          </fo:table-row>
        </fo:table-body>
      </fo:table>

    </fo:block>
  </xsl:template>

</xsl:stylesheet>