<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:fox="http://xmlgraphics.apache.org/fop/extensions">

  <xsl:template match="codeblocks">
    <xsl:param name="font_family" select="'Arial'" />
    <xsl:param name="font_size" select="'12pt'" />
    <xsl:param name="radius_size" select="'1.38mm'" />
    <xsl:param name="title_margin_after" select="'0mm'" />

    <fo:block>
      <xsl:attribute name="margin-bottom">
        <xsl:value-of select="$title_margin_after" />
      </xsl:attribute>
      <xsl:attribute name="font-size">
        <xsl:value-of select="$font_size" />
      </xsl:attribute>

      <xsl:value-of select="title"/>
    </fo:block>
    <fo:table
          border="0.2mm solid black"
          border-collapse="separate"
          border-separation="0pt">
      <xsl:attribute name="fox:border-radius">
        <xsl:value-of select="$radius_size" />
      </xsl:attribute>

      <fo:table-column column-width="31mm" />
      <fo:table-column column-width="auto" />

      <fo:table-body>
        <xsl:call-template name="codeblockline">
          <xsl:with-param name="label" select="initialisationcode/label" />
          <xsl:with-param name="image" select="initialisationcode/image" />
          <xsl:with-param name="code" select="initialisationcode/code" />
          <xsl:with-param name="font_family" select="$font_family" />
          <xsl:with-param name="font_family_code" select="'Roboto Mono'" />
          <xsl:with-param name="font_size" select="$font_size" />
          <xsl:with-param name="font_size_code" select="'16pt'" />
          <xsl:with-param name="font_weight_code" select="'bold'" />
          <xsl:with-param name="font_style_code" select="'normal'" />
        </xsl:call-template>
        <fo:table-row>
          <fo:table-cell number-columns-spanned="2">
            <fo:block border-bottom="0.2mm solid black"></fo:block>
          </fo:table-cell>
        </fo:table-row>
        <xsl:call-template name="codeblockline">
          <xsl:with-param name="label" select="verificationcode/label" />
          <xsl:with-param name="image" select="verificationcode/image" />
          <xsl:with-param name="code" select="verificationcode/code" />
          <xsl:with-param name="code_right" select="verificationcode/code_right" />
          <xsl:with-param name="leader_length" select="verificationcode/leader_length" />
          <xsl:with-param name="font_family" select="$font_family" />
          <xsl:with-param name="font_family_code" select="$font_family" />
          <xsl:with-param name="font_size" select="$font_size" />
          <xsl:with-param name="font_size_code" select="$font_size" />
          <xsl:with-param name="font_weight_code" select="'normal'" />
          <xsl:with-param name="font_style_code" select="'italic'" />
        </xsl:call-template>
        <fo:table-row>
          <fo:table-cell number-columns-spanned="2">
            <fo:block border-bottom="0.2mm solid black"></fo:block>
          </fo:table-cell>
        </fo:table-row>
        <xsl:call-template name="codeblockline">
          <xsl:with-param name="label" select="confirmationcode/label" />
          <xsl:with-param name="image" select="confirmationcode/image" />
          <xsl:with-param name="code" select="confirmationcode/code" />
          <xsl:with-param name="font_family" select="$font_family" />
          <xsl:with-param name="font_family_code" select="'Roboto Mono'" />
          <xsl:with-param name="font_size" select="$font_size" />
          <xsl:with-param name="font_size_code" select="'16pt'" />
          <xsl:with-param name="font_weight_code" select="'bold'" />
          <xsl:with-param name="font_style_code" select="'normal'" />
        </xsl:call-template>
        <fo:table-row>
          <fo:table-cell number-columns-spanned="2">
            <fo:block border-bottom="0.2mm solid black"></fo:block>
          </fo:table-cell>
        </fo:table-row>
        <xsl:call-template name="codeblockline">
          <xsl:with-param name="label" select="finalisationcode/label" />
          <xsl:with-param name="image" select="finalisationcode/image" />
          <xsl:with-param name="code" select="finalisationcode/code" />
          <xsl:with-param name="font_family" select="$font_family" />
          <xsl:with-param name="font_family_code" select="$font_family" />
          <xsl:with-param name="font_size" select="$font_size" />
          <xsl:with-param name="font_size_code" select="'16pt'" />
          <xsl:with-param name="font_weight_code" select="'bold'" />
          <xsl:with-param name="font_style_code" select="'normal'" />
        </xsl:call-template>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template name="codeblockline">
    <xsl:param name="label" />
    <xsl:param name="image" />
    <xsl:param name="code" />
    <xsl:param name="code_right" />
    <xsl:param name="leader_length" select="'0%'"/>
    <xsl:param name="font_family" />
    <xsl:param name="font_family_code" />
    <xsl:param name="font_size" />
    <xsl:param name="font_size_code" />
    <xsl:param name="font_weight_code" />
    <xsl:param name="font_style_code" />
    <fo:table-row
      height="20mm"
      padding="-0.2mm">
      <fo:table-cell display-align="center">
        <fo:block text-align="center">
          <fo:external-graphic src="{$image}"
                               content-width="10mm"
                               content-height="10mm"
                               scaling="non-uniform" />
        </fo:block>
      </fo:table-cell>

      <fo:table-cell display-align="center">
        <fo:block>
          <xsl:attribute name="font-size">
            <xsl:value-of select="$font_size" />
          </xsl:attribute>

          <xsl:attribute name="font-family">
            <xsl:value-of select="$font_family" />
          </xsl:attribute>

          <xsl:value-of select="$label" />
        </fo:block>

        <fo:block margin-top="1.5mm">
          <xsl:attribute name="font-size">
            <xsl:value-of select="$font_size_code" />
          </xsl:attribute>

          <xsl:attribute name="font-family">
            <xsl:value-of select="$font_family_code" />
          </xsl:attribute>

          <xsl:attribute name="font-weight">
            <xsl:value-of select="$font_weight_code" />
          </xsl:attribute>

          <xsl:attribute name="font-style">
            <xsl:value-of select="$font_style_code" />
          </xsl:attribute>
          <fo:inline>
            <xsl:value-of select="$code" />
          </fo:inline>
          <xsl:if test="$leader_length != ''">
            <fo:leader leader-pattern="space">
              <xsl:attribute name="leader-length">
                <xsl:value-of select="$leader_length"/>
              </xsl:attribute>
            </fo:leader>
          </xsl:if>
          <fo:inline>
            <xsl:value-of select="$code_right" />
          </fo:inline>
        </fo:block>
      </fo:table-cell>
    </fo:table-row>
  </xsl:template>

</xsl:stylesheet>