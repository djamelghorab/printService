<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://PriorityBlockFo.xsl" />
  <xsl:import href="res://AddressLinesFo.xsl" />
  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="addressblock">
    <xsl:param name="width" />
    <xsl:param name="height" />
    <xsl:param name="font_size" select="'10pt'"/>

    <fo:block-container xsl:use-attribute-sets="debug.color.yellow">
      <xsl:attribute name="width">
        <xsl:value-of select="$width" />
      </xsl:attribute>
      <xsl:attribute name="height">
        <xsl:value-of select="$height" />
      </xsl:attribute>

      <xsl:apply-templates select="priorityblock" />

      <fo:block-container xsl:use-attribute-sets="debug.color.orange">
        <fo:block margin-top="1mm"
                  border-top="0.4mm solid black"
                  padding-top="3mm">
          <xsl:attribute name="font-size">
            <xsl:value-of select="$font_size" />
          </xsl:attribute>
          <xsl:apply-templates select="addresslines">
            <xsl:with-param name="width" select="$width" />
          </xsl:apply-templates>
        </fo:block>
      </fo:block-container>
    </fo:block-container>
  </xsl:template>

</xsl:stylesheet>