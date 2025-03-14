<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template name="blankpage">
    <xsl:param name="page_height" />

    <fo:static-content flow-name="region-before-remaining-blank">
      <fo:block-container>

        <fo:table>
          <fo:table-column column-width="100%"/>
          <fo:table-body>
            <fo:table-row xsl:use-attribute-sets="debug.color.green">
              <xsl:attribute name="height">
                <xsl:value-of select="$page_height"/>
              </xsl:attribute>

              <fo:table-cell display-align="center">
                <fo:block text-align="center"
                          font-size="10pt">

                  <!-- Used for continued back page message -->
                  <fo:block color="white">
                    <xsl:text>XXX_REMOVE_PREVIOUS_BACK_PAGE_XXX</xsl:text>
                  </fo:block>

                  <xsl:for-each select="blankpage/textline">
                    <fo:block>
                      <fo:inline>
                        <xsl:value-of select="."/>
                      </fo:inline>
                    </fo:block>
                  </xsl:for-each>

                </fo:block>
              </fo:table-cell>
            </fo:table-row>
          </fo:table-body>
        </fo:table>

      </fo:block-container>
    </fo:static-content>
  </xsl:template>

</xsl:stylesheet>