<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:attribute-set name="debug.color.pink">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          Pink
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>
  
  <xsl:attribute-set name="debug.color.red">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          Indianred
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>

  <xsl:attribute-set name="debug.color.purple">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          MediumPurple
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>

  <xsl:attribute-set name="debug.color.blue">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          LightBlue
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>

  <xsl:attribute-set name="debug.color.green">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          LightGreen
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>

  <xsl:attribute-set name="debug.color.orange">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          Coral
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>

  <xsl:attribute-set name="debug.color.yellow">
    <xsl:attribute name="background-color">
      <xsl:choose>
        <xsl:when test="$debug='true' and $show_debug_colors='true'">
          LightYellow
        </xsl:when>
        <xsl:otherwise>
          transparent
        </xsl:otherwise>
      </xsl:choose>
    </xsl:attribute>
  </xsl:attribute-set>

</xsl:stylesheet>