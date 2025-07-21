<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:import href="res://IndexRecord.xsl" />

  <xsl:template name="remainingpageheader">
    <xsl:param name="verification_codes_title" />
    <xsl:param name="use_index_record" />

    <remainingpageheader>
      <xsl:if test="$use_index_record = 'true'">
        <xsl:call-template name="indexrecord">
          <xsl:with-param name="remainingpage" select="'true'" />
        </xsl:call-template>
      </xsl:if>
      <barcodeheader>
        <lastnamefirstname>
          <xsl:value-of select="lastNameFirstName"/>
        </lastnamefirstname>
        <barcode128>
          <xsl:value-of select="codebarre"/>
        </barcode128>
        <votingcardidformatted>
          <xsl:value-of select="refelecteurprintstandard"/>
        </votingcardidformatted>
      </barcodeheader>
      <verificationcodesheader>
        <title>
          <xsl:value-of select="$verification_codes_title" />
        </title>
        <image>
          <xsl:value-of select="imagecodedeverification"/>
        </image>
      </verificationcodesheader>
    </remainingpageheader>
  </xsl:template>

</xsl:stylesheet>