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
          <description>Elektronische Stimmabgabe</description>
          <logo>
            <xsl:value-of select="LogoPath"/>
          </logo>
        </headerfirstpage>

        <printinformations>
          <title>Lieferschein für die Stimmrechtsausweise</title>
          <ballotof>
            <xsl:value-of select="BallotStartText"/>
          </ballotof>
          <complement>
            <xsl:value-of select="Complement"/>
          </complement>
        </printinformations>

        <xsl:apply-templates select="Groups"/>

        <printcenter>
          <xsl:value-of select="PrintingCenter"/>
        </printcenter>
      </firstpage>
    </document>
  </xsl:template>

  <xsl:template match="Groups">
    <groups>
      <title>Gelieferte Gruppen (Dateiname, Anzahl Stimmrechtsausweis):</title>
      <xsl:apply-templates select="Group">
        <xsl:sort select="EvotingConfigFileName"/>
      </xsl:apply-templates>

      <totaltestelectorslabel>Anzahl Test- und Kontroll-Stimmrechtsausweise</totaltestelectorslabel>
      <totaltestelectors>
        <xsl:value-of select="../TotalTestElectors"/>
      </totaltestelectors>

      <totalproductionelectorslabel>Anzahl Produktiver Stimmrechtsausweise</totalproductionelectorslabel>
      <totalproductionelectors>
        <xsl:value-of select="../TotalProductionElectors"/>
      </totalproductionelectors>

      <totalelectorslabel>Gesamtsumme</totalelectorslabel>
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
