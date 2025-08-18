<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="addresslines">
    <xsl:param name="width" />
    <xsl:param name="dmc_width" select="outgoingdmcwidth" />

    <!-- Some cantons specify address line widths larger than the available space in the envelope sections. -->
    <!-- This was done to prevent long lines from spanning multiple lines. -->
    <!-- However, the DMC must be visible. If needed, the width of the DMC can be adjusted. -->
    <xsl:param name="left_dmc_width" select="$width" />
    <xsl:param name="dmc_bellow_last_line" select="'false'"  />

    <fo:block>
      <fo:table table-layout="fixed">
        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$width" />
          </xsl:attribute>
        </fo:table-column>
        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$dmc_width" />
          </xsl:attribute>
        </fo:table-column>
        <fo:table-body start-indent="0pt"
                       end-indent="0pt">
          <fo:table-row>
            <fo:table-cell>
              <fo:block xsl:use-attribute-sets="debug.color.blue">
                <fo:block>
                  <xsl:apply-templates select="line1"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="line2"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="line3"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="line4"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="line5"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="line6"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="line7" />
                </fo:block>
                <xsl:if test="$dmc_bellow_last_line = 'true'">
                  <fo:block-container>
                    <xsl:attribute name="height">
                      <xsl:value-of select="$dmc_width"/> +2mm
                    </xsl:attribute>
                    <fo:block>
                      <!-- Empty space -->
                    </fo:block>
                  </fo:block-container>
                </xsl:if>
              </fo:block>
            </fo:table-cell>

            <fo:table-cell display-align="after">
              <fo:block-container reference-orientation="0">
                <fo:block margin-bottom="-2mm">
                  <xsl:attribute name="margin-left">
                    <xsl:value-of select="$width" /> - <xsl:value-of select="$left_dmc_width"/> - <xsl:value-of select="$dmc_width"/> -2mm
                  </xsl:attribute>

                  <xsl:if test="imagedatamatrixfileoutgoingmail != ''">
                    <fo:external-graphic src="{imagedatamatrixfileoutgoingmail}"
                                         border="2mm solid white">
                      <xsl:attribute name="content-width">
                        <xsl:value-of select="$dmc_width" />
                      </xsl:attribute>
                    </fo:external-graphic>
                  </xsl:if>
                </fo:block>
              </fo:block-container>
            </fo:table-cell>
          </fo:table-row>
        </fo:table-body>
      </fo:table>
    </fo:block>
  </xsl:template>

</xsl:stylesheet>