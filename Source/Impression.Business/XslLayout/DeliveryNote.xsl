<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="DeliveryNote">
    <document>
      <xsl:attribute name="debug">
        <xsl:value-of select="Debug"/>
      </xsl:attribute>

      <firstpage>
        <headerfirstpage>
          <description>
            <xsl:value-of select="Header"/>
          </description>
          <logo>
            <xsl:value-of select="LogoPath"/>
          </logo>
        </headerfirstpage>

        <printinformations>
          <title>
            <xsl:value-of select="Title"/>
          </title>
          <subtitle>
            <xsl:value-of select="SubTitle"/>
          </subtitle>
          <ballotof>
            <xsl:value-of select="BallotStartText"/>
          </ballotof>
          <description>
            <xsl:value-of select="Description"/>
          </description>
          <complement>
            <xsl:value-of select="Complement"/>
          </complement>
        </printinformations>

        <xsl:apply-templates select="Groups"/>

        <signature>
          <title>
            <xsl:value-of select="Signature"/>
          </title>
          <process>
            <xsl:value-of select="Process"/>
          </process>
          <name>
            <xsl:value-of select="Name"/>
          </name>
          <datesignature>
            <xsl:value-of select="DateSignature"/>
          </datesignature>
        </signature>

        <printcenter>
          <xsl:value-of select="PrintingCenter"/>
        </printcenter>
      </firstpage>
    </document>
  </xsl:template>

  <xsl:template match="Groups">
    <groups>
      <title>
        <xsl:value-of select="../DeliveredGroups"/>
      </title>
      <xsl:apply-templates select="Group">
        <xsl:sort select="EvotingConfigFileName"/>
      </xsl:apply-templates>

      <totaltestelectorslabel>
        <xsl:value-of select="../TotalTestElectorsLabel"/>
      </totaltestelectorslabel>
      <totaltestelectors>
        <xsl:value-of select="../TotalTestElectors"/>
      </totaltestelectors>

      <totalproductionelectorslabel>
        <xsl:value-of select="../TotalProductionElectorsLabel"/>
      </totalproductionelectorslabel>
      <totalproductionelectors>
        <xsl:value-of select="../TotalProductionElectors"/>
      </totalproductionelectors>

      <totalelectorslabel>
        <xsl:value-of select="../TotalElectorsLabel"/>
      </totalelectorslabel>
      <totalelectors>
        <xsl:value-of select="../TotalElectors"/>
      </totalelectors>
    </groups>
  </xsl:template>

  <xsl:template match="Group">
    <group>
      <filename>
        <xsl:value-of select="EvotingConfigFileName"/>
      </filename>
      <nbElecteurs>
        <xsl:value-of select="NumberOfElectors"/>
      </nbElecteurs>
    </group>
  </xsl:template>

</xsl:stylesheet>
