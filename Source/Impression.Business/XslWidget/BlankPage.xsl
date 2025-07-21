<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="blankpage">
    <xsl:param name="text_line_1"  />
    <xsl:param name="text_line_2" />
    <xsl:param name="text_line_3" />

    <blankpage>
      <xsl:if test="$text_line_1 != ''">
        <textline>
          <xsl:value-of select="$text_line_1"/>
        </textline>
      </xsl:if>
      <xsl:if test="$text_line_2 != ''">
        <textline>
          <xsl:value-of select="$text_line_2"/>
        </textline>
      </xsl:if>
      <xsl:if test="$text_line_3 != ''">
        <textline>
          <xsl:value-of select="$text_line_3"/>
        </textline>
      </xsl:if>
    </blankpage>
  </xsl:template>

</xsl:stylesheet>