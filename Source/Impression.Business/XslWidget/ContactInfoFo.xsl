<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="contactinfo">
    <xsl:param name="first_column_width" select="'96mm'" />
    <xsl:param name="second_column_width" select="'auto'" />
    <xsl:param name="order" select="'support,address,timetable'"/>

    <xsl:variable name="first" select="substring-before($order, ',')"/>
    <xsl:variable name="rest1" select="substring-after($order, ',')"/>
    <xsl:variable name="second" select="substring-before($rest1, ',')"/>
    <xsl:variable name="third" select="substring-after($rest1, ',')"/>

    <fo:table>
      <fo:table-column column-width="{$first_column_width}" />
      <fo:table-column column-width="{$second_column_width}" />
      <xsl:if test="$second_column_width != 'auto'">
        <fo:table-column column-width="auto" />
      </xsl:if>
      <fo:table-body>
        <fo:table-row>
          <fo:table-cell>
            <fo:block>
              <fo:block font-weight="bold">
                <xsl:apply-templates select="*[local-name()=$first]/title" />
              </fo:block>
              <xsl:apply-templates select="*[local-name()=$first]/contactline" />
            </fo:block>
          </fo:table-cell>

          <fo:table-cell>
            <fo:block>
              <fo:block font-weight="bold">
                <xsl:apply-templates select="*[local-name()=$second]/title" />
              </fo:block>
              <xsl:apply-templates select="*[local-name()=$second]/contactline" />
            </fo:block>
          </fo:table-cell>

          <xsl:if test="$second_column_width != 'auto'">
            <fo:table-cell>
              <fo:block>
                <fo:block font-weight="bold">
                  <xsl:apply-templates select="*[local-name()=$third]/title" />
                </fo:block>
                <xsl:apply-templates select="*[local-name()=$third]/contactline" />
              </fo:block>
            </fo:table-cell>
          </xsl:if>
        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="contactline">
    <fo:block>
      <xsl:apply-templates />
    </fo:block>
  </xsl:template>

</xsl:stylesheet>