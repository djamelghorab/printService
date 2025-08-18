<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="PriorityBlock">
    <priorityblock>
      <pp>
        <xsl:text>P.P.</xsl:text>
      </pp>
      <ppnpa>
        <xsl:value-of select="ZipCodeMunicipalityName" />
      </ppnpa>
      <outgoingpriorityimage>
        <xsl:value-of select="ImageOutgoingMailPriority" />
      </outgoingpriorityimage>
    </priorityblock>
  </xsl:template>

</xsl:stylesheet>