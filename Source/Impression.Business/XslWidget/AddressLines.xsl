<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="AddressLines">
    <addresslines>
      <line1>
        <xsl:value-of select="AddressSpace1"/>
      </line1>
      <line2>
        <xsl:value-of select="AddressSpace2"/>
      </line2>
      <line3>
        <xsl:value-of select="AddressSpace3"/>
      </line3>
      <line4>
        <xsl:value-of select="AddressSpace4"/>
      </line4>
      <line5>
        <xsl:value-of select="AddressSpace5"/>
      </line5>
      <line6>
        <xsl:value-of select="AddressSpace6"/>
      </line6>
      <line7>
        <xsl:value-of select="AddressSpace7"/>
      </line7>
      <imagedatamatrixfileoutgoingmail>
        <xsl:value-of select="ImageDataMatrixFileOutgoingMail"/>
      </imagedatamatrixfileoutgoingmail>
      <outgoingdmcwidth>
        <xsl:choose>
          <xsl:when test="OutgoingDmcWidth != ''">
            <xsl:value-of select="OutgoingDmcWidth " />
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>0mm</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </outgoingdmcwidth>
    </addresslines>
  </xsl:template>

</xsl:stylesheet>