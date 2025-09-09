<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:fox="http://xmlgraphics.apache.org/fop/extensions">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="election">
    <xsl:param name="font_size" select="'10pt'" />
    <xsl:param name="no_column_width" select="'12mm'" />
    <xsl:param name="code_column_width" select="'11mm'" />
    <xsl:param name="last_code_column_width" select="'7.8mm'" />

    <fo:block-container margin="0"
                        padding-left="0"
                        padding-right="0"
                        padding-bottom="0"
                        padding-top="0.5mm">
      <xsl:attribute name="font-size">
        <xsl:value-of select="$font_size"/>
      </xsl:attribute>

      <fo:block-container padding-bottom="1.75mm"
                          keep-with-next.within-page="always"
                          display-align="center"
                          padding-top="0">
        <fo:block-container fox:border-radius="1.5mm">
          <xsl:attribute name="background-color">
            <xsl:value-of select="$color_light_blue"/>
          </xsl:attribute>
          <fo:block xsl:use-attribute-sets="debug.color.green"
                    font-weight="bold"
                    text-align="center"
                    margin="1.75mm">
            <xsl:value-of select="electiondescription" />
          </fo:block>
        </fo:block-container>
      </fo:block-container>

      <xsl:apply-templates select="accumulationinstructions" />

      <fo:block-container>
        <fo:block-container margin="0.35mm">
          <fo:block-container margin="0mm">

            <fo:table
              border-collapse="separate"
              >

              <!-- Spacing -->
              <fo:table-column column-width="1.5mm"/>

              <fo:table-column column-width="{$no_column_width}"/>
              <fo:table-column column-width="auto"/>

              <xsl:choose>
                <xsl:when test="accumulation = 1">
                  <fo:table-column column-width="{$last_code_column_width}"/>
                  <fo:table-column column-width="0mm"/>
                  <fo:table-column column-width="0mm"/>
                </xsl:when>
                <xsl:when test="accumulation = 2">
                  <fo:table-column column-width="{$code_column_width}"/>
                  <fo:table-column column-width="{$last_code_column_width}"/>
                  <fo:table-column column-width="0mm"/>
                </xsl:when>
                <xsl:when test="accumulation = 3">
                  <fo:table-column column-width="{$code_column_width}"/>
                  <fo:table-column column-width="{$code_column_width}"/>
                  <fo:table-column column-width="{$last_code_column_width}"/>
                </xsl:when>
              </xsl:choose>

              <!-- Spacing -->
              <fo:table-column column-width="1.5mm"/>

              <fo:table-header>
                <xsl:apply-templates select="tableheader" />
              </fo:table-header>

              <fo:table-footer>
                <!-- Spacing -->
                <fo:table-row height="1mm"
                              xsl:use-attribute-sets="debug.color.blue">
                  <xsl:call-template name="listcellline">
                    <xsl:with-param name="content" select="''" />
                    <xsl:with-param name="col_span" select="'7'" />
                    <xsl:with-param name="border_bottom" select="'0.7mm solid black'" />
                    <xsl:with-param name="border_left" select="'0.7mm solid black'" />
                    <xsl:with-param name="border_right" select="'0.7mm solid black'" />
                    <xsl:with-param name="border_radius_top_left" select="'1.5mm'" />
                    <xsl:with-param name="border_radius_top_right" select="'1.5mm'" />
                    <xsl:with-param name="border_radius_bottom_left" select="'1.5mm'" />
                    <xsl:with-param name="border_radius_bottom_right" select="'1.5mm'" />
                  </xsl:call-template>
                </fo:table-row>
              </fo:table-footer>

              <fo:table-body>
                <xsl:apply-templates select="electorallist">
                  <xsl:with-param name="no_column_width" select="$no_column_width" />
                  <xsl:with-param name="code_column_width" select="$code_column_width" />
                  <xsl:with-param name="last_code_column_width" select="$last_code_column_width" />
                </xsl:apply-templates>
              </fo:table-body>
            </fo:table>

          </fo:block-container>
        </fo:block-container>
      </fo:block-container>

      <fo:block padding-top="3.5mm">
        <xsl:if test="pagebreak = 'true'">
          <xsl:attribute name="page-break-after">always</xsl:attribute>
        </xsl:if>
      </fo:block>

    </fo:block-container>
  </xsl:template>

  <xsl:template match="tableheader">
    <!-- Spacing -->
    <fo:table-row keep-with-next.within-page="always"
                  height="1mm">
      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="col_span" select="'7'" />
        <xsl:with-param name="border_top" select="'0.7mm solid black'" />
        <xsl:with-param name="border_left" select="'0.7mm solid black'" />
        <xsl:with-param name="border_right" select="'0.7mm solid black'" />
        <xsl:with-param name="border_radius_top_left" select="'1.5mm'" />
        <xsl:with-param name="border_radius_top_right" select="'1.5mm'" />
        <xsl:with-param name="border_radius_bottom_left" select="'1.5mm'" />
        <xsl:with-param name="border_radius_bottom_right" select="'1.5mm'" />
      </xsl:call-template>
    </fo:table-row>

    <fo:table-row keep-with-next.within-page="always">
      <!-- Spacing -->
      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="border_left" select="'0.7mm solid black'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="no" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="name" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="code1" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="code2" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="code3" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <!-- Spacing -->
      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="border_right" select="'0.7mm solid black'" />
      </xsl:call-template>
    </fo:table-row>

    <!-- Spacing -->
    <fo:table-row keep-with-next.within-page="always"
                  height="1mm">
      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="background_color" select="'#C0C0C0'" />
        <xsl:with-param name="col_span" select="'7'" />
        <xsl:with-param name="border_bottom" select="'0.7mm solid black'" />
        <xsl:with-param name="border_left" select="'0.7mm solid black'" />
        <xsl:with-param name="border_right" select="'0.7mm solid black'" />
      </xsl:call-template>
    </fo:table-row>
  </xsl:template>

  <xsl:template match="electorallist">
    <xsl:param name="no_column_width" />
    <xsl:param name="code_column_width" />
    <xsl:param name="last_code_column_width" />

    <xsl:if test="../partycentered = 'true'">
      <xsl:apply-templates select="listheader" />
    </xsl:if>

    <xsl:apply-templates select="candidate">
      <xsl:with-param name="is_list_empty" select="islistempty" />
    </xsl:apply-templates>

    <xsl:if test="../partycentered = 'true' and position() != last()">
      <!-- Spacing -->
      <fo:table-row height="3mm"
                    xsl:use-attribute-sets="debug.color.purple">
        <xsl:call-template name="listcellline">
          <xsl:with-param name="content" select="''" />
          <xsl:with-param name="col_span" select="'7'" />
          <xsl:with-param name="border_left" select="'0.7mm solid black'" />
          <xsl:with-param name="border_right" select="'0.7mm solid black'" />
        </xsl:call-template>
      </fo:table-row>
    </xsl:if>
  </xsl:template>

  <xsl:template match="listheader">
    <xsl:apply-templates select="candidate">
      <xsl:with-param name="is_list_empty" select="../islistempty" />
      <xsl:with-param name="font_weight" select="'bold'" />
    </xsl:apply-templates>
  </xsl:template>

  <xsl:template match="candidate">
    <xsl:param name="is_list_empty" />
    <xsl:param name="font_weight" select="'normal'" />

    <!-- Spacing -->
    <fo:table-row height="1mm">
      <!-- Max 40 candidates on one page. If more split. -->
      <xsl:if test="position() &lt; 40">
        <xsl:attribute name="keep-with-next.within-page">
          <xsl:value-of select="'always'" />
        </xsl:attribute>
      </xsl:if>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="col_span" select="'7'" />
        <xsl:with-param name="border_left" select="'0.7mm solid black'" />
        <xsl:with-param name="border_right" select="'0.7mm solid black'" />
      </xsl:call-template>
    </fo:table-row>

    <fo:table-row keep-with-next.within-page="always">

      <!-- Spacing -->
      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="border_left" select="'0.7mm solid black'" />
      </xsl:call-template>

      <xsl:variable name="is_empty_or_write_ins">
        <xsl:choose>
          <xsl:when test="candidatetype = 'EmptyCandidate' or candidatetype = 'WriteIns' or $is_list_empty = 'true'">
            <xsl:value-of select="'true'"/>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="'false'"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:variable>

      <xsl:if test="$is_empty_or_write_ins = 'false'">
        <xsl:call-template name="listcellline">
          <xsl:with-param name="content" select="no" />
          <xsl:with-param name="underline" select="'true'" />
          <xsl:with-param name="font_weight" select="$font_weight" />
          <xsl:with-param name="display_align" select="'before'" />
        </xsl:call-template>
      </xsl:if>

      <xsl:variable name="col_span_name_cell">
        <xsl:choose>
          <xsl:when test="$is_empty_or_write_ins = 'true'">
            <xsl:value-of select="'2'"/>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="'0'"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:variable>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="name" />
        <xsl:with-param name="underline" select="'true'" />
        <xsl:with-param name="col_span" select="$col_span_name_cell" />
        <xsl:with-param name="font_weight" select="$font_weight" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="code1" />
        <xsl:with-param name="font_weight" select="'bold'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="code2" />
        <xsl:with-param name="font_weight" select="'bold'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="code3" />
        <xsl:with-param name="font_weight" select="'bold'" />
        <xsl:with-param name="underline" select="'true'" />
      </xsl:call-template>

      <!-- Spacing -->
      <xsl:call-template name="listcellline">
        <xsl:with-param name="content" select="''" />
        <xsl:with-param name="border_right" select="'0.7mm solid black'" />
      </xsl:call-template>
    </fo:table-row>
  </xsl:template>

  <xsl:template match="accumulationinstructions">
    <fo:block-container keep-with-next.within-page="always"
                        margin-bottom="1.75mm">
      <fo:block keep-together="always"
                wrap-option="wrap">
        <fo:block font-weight="bold">
          <xsl:apply-templates select="title"/>
        </fo:block>

        <fo:block>
          <xsl:apply-templates select="label1x"/>
        </fo:block>

        <fo:block>
          <xsl:apply-templates select="label2x"/>
        </fo:block>

        <fo:block>
          <xsl:apply-templates select="label3x"/>
        </fo:block>
      </fo:block>
    </fo:block-container>
  </xsl:template>

  <xsl:template name="listcellline">
    <xsl:param name="content" select="''" />
    <xsl:param name="col_span" select="'0'" />
    <xsl:param name="border_top" select="'none'" />
    <xsl:param name="border_bottom" select="'none'" />
    <xsl:param name="border_left" select="'none'" />
    <xsl:param name="border_right" select="'none'" />
    <xsl:param name="background_color" select="'transparent'" />
    <xsl:param name="display_align" select="'after'" />
    <xsl:param name="font_weight" select="'normal'" />
    <xsl:param name="underline" select="'false'" />
    <xsl:param name="border_radius_top_left" select="'none'" />
    <xsl:param name="border_radius_top_right" select="'none'" />
    <xsl:param name="border_radius_bottom_left" select="'none'" />
    <xsl:param name="border_radius_bottom_right" select="'none'" />

    <fo:table-cell xsl:use-attribute-sets="debug.color.blue">
      <xsl:attribute name="number-columns-spanned">
        <xsl:value-of select="$col_span" />
      </xsl:attribute>

      <xsl:attribute name="background-color">
        <xsl:value-of select="$background_color" />
      </xsl:attribute>

      <xsl:attribute name="display-align">
        <xsl:value-of select="$display_align" />
      </xsl:attribute>
      <xsl:attribute name="border-top">
        <xsl:value-of select="$border_top" />
      </xsl:attribute>

      <xsl:attribute name="border-bottom">
        <xsl:value-of select="$border_bottom" />
      </xsl:attribute>

      <xsl:attribute name="border-left">
        <xsl:value-of select="$border_left" />
      </xsl:attribute>

      <xsl:attribute name="border-right">
        <xsl:value-of select="$border_right" />
      </xsl:attribute>

      <xsl:attribute name="fox:border-after-start-radius">
        <xsl:value-of select="$border_radius_top_left" />
      </xsl:attribute>

      <xsl:attribute name="fox:border-after-end-radius">
        <xsl:value-of select="$border_radius_top_right" />
      </xsl:attribute>

      <xsl:attribute name="fox:border-before-start-radius">
        <xsl:value-of select="$border_radius_bottom_left" />
      </xsl:attribute>

      <xsl:attribute name="fox:border-before-end-radius">
        <xsl:value-of select="$border_radius_bottom_right" />
      </xsl:attribute>

      <fo:block linefeed-treatment="preserve"
              wrap-option="wrap"
              xsl:use-attribute-sets="debug.color.green">

        <xsl:attribute name="font-weight">
          <xsl:value-of select="$font_weight" />
        </xsl:attribute>

        <fo:block padding-bottom="-0.8mm">
          <xsl:if test="$underline = 'true'">
            <xsl:attribute name="border-bottom">
              <xsl:value-of select="'0.2mm solid black'" />
            </xsl:attribute>
          </xsl:if>

          <fo:inline>
            <xsl:attribute name="background-color">
              <xsl:choose>
                <xsl:when test="$background_color = 'transparent'">
                  <xsl:value-of select="'white'" />
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="$background_color" />
                </xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>

            <xsl:value-of select="$content"/>
          </fo:inline>
        </fo:block>
      </fo:block>
    </fo:table-cell>
  </xsl:template>

  <xsl:template match="b">
    <fo:inline font-weight="bold">
      <xsl:apply-templates />
    </fo:inline>
  </xsl:template>

</xsl:stylesheet>