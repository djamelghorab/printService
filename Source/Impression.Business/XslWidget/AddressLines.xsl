<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="addresslines">
    <addresslines>
      <line1>
        <xsl:value-of select="adresse1"/>
      </line1>
      <line2>
        <xsl:value-of select="adresse2"/>
      </line2>
      <line3>
        <xsl:value-of select="adresse3"/>
      </line3>
      <line4>
        <xsl:value-of select="adresse4"/>
      </line4>
      <line5>
        <xsl:value-of select="adresse5"/>
      </line5>
      <line6>
        <xsl:value-of select="adresse6"/>
      </line6>
      <line7>
        <xsl:value-of select="adresse7"/>
      </line7>
      <outgoingdatamatriximage>
        <xsl:value-of select="imageDatamatrixFileOutgoingMail"/>
      </outgoingdatamatriximage>
    </addresslines>
  </xsl:template>

</xsl:stylesheet>