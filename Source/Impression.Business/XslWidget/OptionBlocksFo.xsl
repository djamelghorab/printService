<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:fox="http://xmlgraphics.apache.org/fop/extensions">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="optionblocks">
    <xsl:param name="color_blue_background">#E8EBEF</xsl:param>
    <xsl:param name="radius_size" select="'2.36mm'" />

    <fo:block-container margin="0">
      <fo:block margin-top="5mm">
        <xsl:apply-templates select="instructionoption1"/>
      </fo:block>
      <fo:block margin-top="5mm">
        <xsl:apply-templates select="instructionoption2"/>
      </fo:block>
      <fo:block margin-top="5mm">
        <xsl:apply-templates select="instructionoption3"/>
      </fo:block>
    </fo:block-container>

  </xsl:template>

  <xsl:template match="instructionoption1">
    <xsl:param name="color_blue_background">#E8EBEF</xsl:param>
    <xsl:param name="radius_size" select="'2.36mm'" />

    <fo:table
      border-collapse="separate">
      <fo:table-column column-width="17mm"/>
      <fo:table-column column-width="auto"/>
      <fo:table-column column-width="20mm"/>

      <fo:table-header height="8.47mm">
        <fo:table-row >
          <fo:table-cell
            max-width="75mm"
            display-align="center"
            background-color="white"
            padding-top="1mm"
            border="0.35mm solid black">
            <xsl:attribute name="fox:border-before-start-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:block text-align="center">
              <xsl:apply-templates select="text" />
            </fo:block>
          </fo:table-cell>

          <fo:table-cell
            display-align="center"
            border-top="0.35mm solid black"
            border-bottom="0.35mm solid black"
            padding-top="1mm"
            padding-left="2.75mm"
            font-size="12pt">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <fo:block font-weight="bold">
              <xsl:apply-templates select="title"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell
            display-align="center"
            border-top="0.35mm solid black"
            border-bottom="0.35mm solid black"
            padding-top="1mm"
            border-right="0.35mm solid black">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-before-end-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:block text-align="end" margin-right="2mm">
              <fo:external-graphic src="{image}"
                                   content-height="6mm"/>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-header>

      <fo:table-body>
        <fo:table-row>
          <fo:table-cell
            number-columns-spanned="3"
            padding="2mm"
            border-left="0.35mm solid black"
            border-bottom="0.35mm solid black"
            border-right="0.35mm solid black">
            <xsl:attribute name="fox:border-after-end-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-after-start-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <fo:table>
              <fo:table-column column-width="auto" />
              <fo:table-column column-width="auto" />
              <fo:table-body>
                <fo:table-row>
                  <fo:table-cell>
                    <fo:block>
                      <fo:block font-weight="bold" margin-bottom="2mm">
                        <xsl:apply-templates select="description1/title"/>
                      </fo:block>
                      <fo:block>
                        <xsl:apply-templates select="description1/line1"/>
                      </fo:block>
                      <fo:block>
                        <xsl:apply-templates select="description1/line2"/>
                      </fo:block>
                      <fo:block>
                        <xsl:apply-templates select="description1/line3"/>
                      </fo:block>
                    </fo:block>
                  </fo:table-cell>
                  <fo:table-cell xsl:use-attribute-sets="debug.color.green">
                    <fo:block>
                      <xsl:apply-templates select="description2/line1"/>
                    </fo:block>
                    <fo:block xsl:use-attribute-sets="debug.color.blue">
                      <xsl:apply-templates select="description2/line2"/>
                    </fo:block>

                    <fo:block-container position="absolute"
                                        top="13mm"
                                        right="0mm"
                                        width="12mm"
                                        xsl:use-attribute-sets="debug.color.red">
                      <fo:block text-align="end"
                                display-align="center"
                                xsl:use-attribute-sets="debug.color.yellow">
                        <fo:external-graphic src="{description2/imageArrow}"/>
                      </fo:block>
                    </fo:block-container>
                  </fo:table-cell>
                </fo:table-row>
              </fo:table-body>
            </fo:table>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="instructionoption2">
    <xsl:param name="color_blue_background">#E8EBEF</xsl:param>
    <xsl:param name="radius_size" select="'2.36mm'" />

    <fo:table
      border-collapse="separate">
      <fo:table-column column-width="17mm"/>
      <fo:table-column column-width="auto"/>
      <fo:table-column column-width="20mm"/>

      <fo:table-header height="8.47mm">
        <fo:table-row>
          <fo:table-cell
            display-align="center"
            background-color="white"
            border="0.35mm solid black"
            padding-top="1mm">
            <xsl:attribute name="fox:border-before-start-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:block text-align="center">
              <xsl:apply-templates select="text"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell
            display-align="center"
            border-top="0.35mm solid black"
            border-bottom="0.35mm solid black"
            padding-top="1mm"
            padding-left="2.75mm"
            font-size="12pt">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <fo:block font-weight="bold">
              <xsl:value-of select="title"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell
            display-align="center"
            border-top="0.35mm solid black"
            border-bottom="0.35mm solid black"
            border-right="0.35mm solid black"
            padding-top="1mm">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-before-end-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:block text-align="end" margin-right="2mm">
              <fo:external-graphic src="{image}"
                                   content-height="6mm"/>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-header>

      <fo:table-body>
        <fo:table-row>
          <fo:table-cell
            number-columns-spanned="3"
            padding="2.5mm"
            border-left="0.35mm solid black"
            border-bottom="0.35mm solid black"
            border-right="0.35mm solid black">
            <xsl:attribute name="fox:border-after-start-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-after-end-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <fo:table>
              <fo:table-column column-width="auto" />
              <fo:table-column column-width="auto" />
              <fo:table-body>
                <fo:table-row>
                  <fo:table-cell margin-right="11mm">
                    <fo:table
                      background-color="white"
                      border="0.3mm solid black"
                      text-align="center">
                      <xsl:attribute name="fox:border-radius">
                        <xsl:value-of select="$radius_size" />
                      </xsl:attribute>
                      <fo:table-body>
                        <fo:table-row>
                          <fo:table-cell>
                            <fo:block-container height="15mm"
                              margin-right="2.5mm"
                              padding-left="-2.5mm"
                              padding-right="-2.5mm"
                              border-bottom="0.35mm solid black">
                              <fo:block></fo:block>
                            </fo:block-container>
                          </fo:table-cell>
                        </fo:table-row>
                        <fo:table-row>
                          <fo:table-cell>
                            <fo:block-container
                              margin-right="0mm"
                              padding-top="3.5mm"
                              padding-bottom="3.5mm">
                              <fo:block>
                                <xsl:value-of select="table/mailvotingline"/>
                              </fo:block>
                            </fo:block-container>
                          </fo:table-cell>
                        </fo:table-row>
                      </fo:table-body>
                    </fo:table>
                  </fo:table-cell>
                  <fo:table-cell>
                    <fo:block>
                      <xsl:apply-templates select="description2/line1"/>
                    </fo:block>
                    <fo:block>&#160;</fo:block>
                    <fo:block>
                      <xsl:apply-templates select="description2/line2"/>
                    </fo:block>
                    <fo:block>
                      <xsl:apply-templates select="description2/line3"/>
                    </fo:block>
                    <fo:block>
                      <xsl:apply-templates select="description2/line4"/>
                    </fo:block>
                  </fo:table-cell>
                </fo:table-row>
              </fo:table-body>
            </fo:table>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="instructionoption3">
    <xsl:param name="color_blue_background">#E8EBEF</xsl:param>
    <xsl:param name="radius_size" select="'2.36mm'" />

    <fo:table
      border-collapse="separate">
      <fo:table-column column-width="17mm"/>
      <fo:table-column column-width="auto"/>
      <fo:table-column column-width="20mm"/>

      <fo:table-header height="8.47mm">
        <fo:table-row >
          <fo:table-cell
            padding-top="1mm"
            display-align="center"
            background-color="white"
            border="0.35mm solid black">
            <xsl:attribute name="fox:border-before-start-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:block text-align="center">
              <xsl:apply-templates select="text"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell
            display-align="center"
            padding-top="1mm"
            border-top="0.35mm solid black"
            border-bottom="0.35mm solid black"
            padding-left="2.75mm"
            font-size="12pt">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <fo:block font-weight="bold">
              <xsl:value-of select="title"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell
            display-align="center"
            padding-top="1mm"
            border-top="0.35mm solid black"
            border-bottom="0.35mm solid black"
            border-right="0.35mm solid black">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-before-end-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:block text-align="end" margin-right="2mm">
              <fo:external-graphic src="{image}"
                                   content-height="6mm"/>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-header>

      <fo:table-body>
        <fo:table-row>
          <fo:table-cell
            number-columns-spanned="3"
            padding="2mm"
            border-left="0.35mm solid black"
            border-bottom="0.35mm solid black"
            border-right="0.35mm solid black">
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_blue_background" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-after-end-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <xsl:attribute name="fox:border-after-start-radius">
              <xsl:value-of select="$radius_size" />
            </xsl:attribute>
            <fo:table>
              <fo:table-column column-width="auto" />
              <fo:table-column column-width="auto" />
              <fo:table-body>
                <fo:table-row>
                  <fo:table-cell>
                    <fo:block font-weight="bold" margin-bottom="2mm">
                      <xsl:value-of select="description1/title"/>
                    </fo:block>
                    <fo:block>
                      <xsl:value-of select="description1/line1"/>
                    </fo:block>
                    <fo:block>
                      <xsl:value-of select="description1/line2"/>
                    </fo:block>
                    <fo:block>
                      <xsl:value-of select="description1/line3"/>
                    </fo:block>
                  </fo:table-cell>
                  <fo:table-cell>
                    <fo:block font-weight="bold" margin-bottom="2mm">
                      <xsl:value-of select="description2/title"/>
                    </fo:block>
                    <fo:block linefeed-treatment="preserve">
                      <xsl:value-of select="description2/line1"/>
                    </fo:block>
                    <fo:block>
                      <xsl:value-of select="description2/line2"/>
                    </fo:block>
                    <fo:block>
                      <xsl:value-of select="description2/line3"/>
                    </fo:block>
                  </fo:table-cell>
                </fo:table-row>
              </fo:table-body>
            </fo:table>
          </fo:table-cell>
        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <!--  
To add a part of one line bold:
Write your text like this in xsl :
  <xsl:with-param name="your_variable">
    This is Not bold &lt;boldline&gt; This is Bold &lt;/boldline&gt; This is not bold.
  </xsl:with-param>
Add this to the output (fo.xsl) :
  <xsl:value-of select="$your_variable" disable-output-escaping="yes"/>

-->
  <xsl:template match="boldline">
    <fo:inline font-weight="bold">
      <xsl:apply-templates/>
    </fo:inline>
  </xsl:template>

</xsl:stylesheet>