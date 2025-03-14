<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="websiteinfo">
    <fo:block-container xsl:use-attribute-sets="debug.color.orange"
                        border="0.7mm solid black"
                        padding="-0.7mm">

      <fo:block margin="3.5mm">
        <fo:block font-size="12pt">
          <xsl:apply-templates select="title" />
        </fo:block>

        <fo:block font-size="20pt"
                  font-weight="bold"
                  margin-top="1.5mm">
          <xsl:apply-templates select="url" />
        </fo:block>

        <fo:block font-size="8pt"
                  margin-top="1.5mm">
          <xsl:apply-templates select="fingerprintlabel" />
        </fo:block>

        <fo:block font-size="8pt">
          <xsl:apply-templates select="fingerprint" />
        </fo:block>
      </fo:block>

    </fo:block-container>
  </xsl:template>

</xsl:stylesheet>