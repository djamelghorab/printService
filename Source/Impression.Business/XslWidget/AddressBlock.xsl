<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:import href="res://PriorityBlock.xsl" />
  <xsl:import href="res://AddressLines.xsl" />
  
  <xsl:template name="addressblock">
    <addressblock>
      <xsl:call-template name="priorityblock"/>
      <xsl:call-template name="addresslines" />
    </addressblock>
  </xsl:template>

</xsl:stylesheet>