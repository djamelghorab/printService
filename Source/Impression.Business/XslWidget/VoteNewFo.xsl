<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript"
                xmlns:fox="http://xmlgraphics.apache.org/fop/extensions">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="vote">
    <xsl:param name="first_column_width" />
    <xsl:param name="second_column_width" />
    <xsl:param name="radius_size" select="'1.38mm'" />

    <fo:block-container margin="0"
                        padding-left="0"
                        padding-right="0"
                        padding-bottom="0"
                        padding-top="0.5mm">
      <fo:block-container
        keep-with-next.within-page="always"
        display-align="center"
        padding-top="0">
        <xsl:attribute name="background-color">
          <xsl:value-of select="$color_light_blue"/>
        </xsl:attribute>
        <xsl:attribute name="fox:border-radius">
          <xsl:value-of select="$radius_size"/>
        </xsl:attribute>
        <fo:block xsl:use-attribute-sets="debug.color.green"
                  font-size="10pt"
                  font-weight="bold"
                  text-align="center"
                  margin="1.75mm">
          <xsl:attribute name="fox:border-radius">
            <xsl:value-of select="$radius_size"/>
          </xsl:attribute>
          <xsl:value-of select="description" />
        </fo:block>
      </fo:block-container>

      <fo:block-container>
        <xsl:apply-templates select="questions">
          <xsl:with-param name="first_column_width" select="$first_column_width" />
          <xsl:with-param name="second_column_width" select="$second_column_width" />
        </xsl:apply-templates>
      </fo:block-container>

      <fo:block padding-top="3.5mm">
        <xsl:if test="pagebreak = 'true'">
          <xsl:attribute name="page-break-after">always</xsl:attribute>
        </xsl:if>
      </fo:block>
    </fo:block-container>
  </xsl:template>

  <xsl:variable name="minimum_votes_on_same_page" select="'1'" />

  <xsl:template match="questions">
    <xsl:param name="first_column_width" />
    <xsl:param name="second_column_width" />

    <xsl:apply-templates select="question">
      <xsl:with-param name="first_column_width" select="$first_column_width" />
      <xsl:with-param name="second_column_width" select="$second_column_width" />
    </xsl:apply-templates>

  </xsl:template>

  <xsl:template match="question">
    <xsl:param name="first_column_width" />
    <xsl:param name="second_column_width" />
    <xsl:param name="radius_size" select="'1.38mm'" />

    <fo:block padding-top="1.75mm"
              keep-together.within-page="always">
      <fo:block border="0.7mm solid black"
                padding="-0.7mm">
        <xsl:attribute name="fox:border-radius">
          <xsl:value-of select="$radius_size"/>
        </xsl:attribute>
        <xsl:if test="position() &lt; $minimum_votes_on_same_page">
          <xsl:attribute name="keep-with-next.within-page">always</xsl:attribute>
        </xsl:if>

        <fo:block-container margin-top="3mm"
              margin-bottom="3mm"
              margin-left="2.75mm"
              margin-right="2.75mm">
          <fo:block-container margin="0">

            <fo:table>
              <fo:table-column column-width="6.5mm" />
              <fo:table-column column-width="auto" />

              <fo:table-body start-indent="0"
                             end-indent="0">
                <fo:table-row>
                  <fo:table-cell xsl:use-attribute-sets="debug.color.blue">
                    <fo:block>
                      <xsl:apply-templates select="no"/>
                    </fo:block>
                  </fo:table-cell>

                  <fo:table-cell xsl:use-attribute-sets="debug.color.purple">
                    <fo:block >
                      <xsl:value-of select="ballotquestiontitle" />
                    </fo:block>
                  </fo:table-cell>
                </fo:table-row>
              </fo:table-body>
            </fo:table>

            <fo:table>
              <fo:table-column column-width="{$first_column_width}" />
              <fo:table-column column-width="{$second_column_width}" />
              <fo:table-column column-width="auto" />

              <fo:table-body>
                <xsl:choose>
                  <xsl:when test="istiebreakquestion = 'false'">
                    <fo:table-row>
                      <xsl:for-each select="answers/answer">
                        <fo:table-cell xsl:use-attribute-sets="debug.color.green">
                          <fo:block border-bottom="0.2mm solid black"
                                    padding-bottom="-0.7mm"
                                    margin-top="2.5mm">

                            <xsl:if test="position() = last()">
                              <xsl:attribute name="text-align">
                                right
                              </xsl:attribute>
                            </xsl:if>

                            <fo:inline background-color="white">
                              <xsl:value-of select="answerinfo" />
                            </fo:inline>

                            <fo:inline-container width="3mm">
                              <fo:block></fo:block>
                            </fo:inline-container>

                            <fo:inline background-color="white"
                                       font-weight="bold">
                              <xsl:value-of select="choicereturncode"/>
                            </fo:inline>
                          </fo:block>
                        </fo:table-cell>
                      </xsl:for-each>
                    </fo:table-row>
                  </xsl:when>

                  <xsl:when test="istiebreakquestion = 'true'">
                    <xsl:for-each select="answers/answer">
                      <fo:table-row>
                        <fo:table-cell xsl:use-attribute-sets="debug.color.green"
                                       number-columns-spanned="2">
                          <fo:block border-bottom="0.2mm solid black"
                                    padding-bottom="-0.7mm"
                                    margin-top="2.5mm">
                            <fo:inline background-color="white"
                                       space-end="3mm">
                              <xsl:value-of select="answerinfo" />
                            </fo:inline>
                          </fo:block>
                        </fo:table-cell>

                        <fo:table-cell xsl:use-attribute-sets="debug.color.blue">
                          <fo:block border-bottom="0.2mm solid black"
                                    padding-bottom="-0.7mm"
                                    margin-top="2.5mm"
                                    text-align="right">
                            <fo:inline background-color="white"
                                       font-weight="bold">
                              <xsl:value-of select="choicereturncode"/>
                            </fo:inline>
                          </fo:block>
                        </fo:table-cell>
                      </fo:table-row>
                    </xsl:for-each>
                  </xsl:when>
                </xsl:choose>
              </fo:table-body>
            </fo:table>
          </fo:block-container>
        </fo:block-container>
      </fo:block>
    </fo:block>
  </xsl:template>

</xsl:stylesheet>