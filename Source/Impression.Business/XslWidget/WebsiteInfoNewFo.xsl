<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:fox="http://xmlgraphics.apache.org/fop/extensions">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="websiteinfo">
    <xsl:param name="radius_size" select="'1.5mm'" />
    <xsl:param name="background_color" select="'#E8EBEF'" />

    <fo:block-container xsl:use-attribute-sets="debug.color.orange"
                        border="0.4mm solid black"
                        padding="-0.2mm">
      <xsl:attribute name="fox:border-before-start-radius">
        <xsl:value-of select="$radius_size" />
      </xsl:attribute>
      <xsl:attribute name="fox:border-before-end-radius">
        <xsl:value-of select="$radius_size" />
      </xsl:attribute>
      <xsl:attribute name="background-color">
        <xsl:value-of select="$background_color" />
      </xsl:attribute>
      <fo:table
        margin-top="1mm"
        margin-bottom="1mm"
        margin-left="3.5mm"
        margin-right="3.5mm"
        xsl:use-attribute-sets="debug.color.pink">
        <fo:table-column column-width="auto" />
        <fo:table-column column-width="auto" />

        <fo:table-body start-indent="0"
                       end-indent="0">
          <fo:table-row>
            <fo:table-cell xsl:use-attribute-sets="debug.color.blue" display-align="center">
              <fo:block
                font-weight="bold"
                font-size="12pt">
                <xsl:apply-templates select="title" />
              </fo:block>
            </fo:table-cell>

            <fo:table-cell xsl:use-attribute-sets="debug.color.purple">
              <fo:block text-align="end">
                <fo:external-graphic src="{image}"
                                     content-height="6mm"/>
              </fo:block>
            </fo:table-cell>
          </fo:table-row>
        </fo:table-body>
      </fo:table>

    </fo:block-container>
    <fo:block-container xsl:use-attribute-sets="debug.color.orange"
                        border-left="0.4mm solid black"
                        border-right="0.4mm solid black"
                        border-bottom="0.4mm solid black"
                        padding="-0.2mm">
      <xsl:attribute name="fox:border-after-start-radius">
        <xsl:value-of select="$radius_size" />
      </xsl:attribute>
      <xsl:attribute name="fox:border-after-end-radius">
        <xsl:value-of select="$radius_size" />
      </xsl:attribute>
      <fo:block margin="3.5mm" xsl:use-attribute-sets="debug.color.pink">
        <fo:block font-size="12pt"
                 margin-top="1.5mm">
          <xsl:apply-templates select="linklabel" />
        </fo:block>
        <fo:block font-size="20pt"
                  font-weight="bold"
                  margin-top="1.5mm">
          <xsl:apply-templates select="url" />
        </fo:block>

        <fo:block font-size="8pt"
                  margin-top="1.5mm">
          <xsl:apply-templates select="fingerprintlabel" />
        </fo:block>
        <fo:block font-size="8pt">
          <xsl:apply-templates select="fingerprint" />
        </fo:block>
      </fo:block>

    </fo:block-container>
  </xsl:template>

</xsl:stylesheet>