<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="contactinfo">
    <xsl:param name="first_column_width" select="'96mm'" />

    <fo:table>
      <fo:table-column column-width="{$first_column_width}" />
      <fo:table-column column-width="auto" />
      <fo:table-body>
        <fo:table-row>
          <fo:table-cell>
            <fo:block>
              <fo:block font-weight="bold">
                <xsl:apply-templates select="support/title" />
              </fo:block>
              <xsl:apply-templates select="support/contactline" />
            </fo:block>
          </fo:table-cell>

          <fo:table-cell>
            <fo:block>
              <fo:block font-weight="bold">
                <xsl:apply-templates select="address/title" />
              </fo:block>
              <xsl:apply-templates select="address/contactline" />
            </fo:block>
          </fo:table-cell>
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