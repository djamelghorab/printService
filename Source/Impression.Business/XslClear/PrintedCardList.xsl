<?xml version="1.0" encoding="UTF-8"?>

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:template match="PrintedCardList">
		<document>
			<xsl:attribute name="debug">
				<xsl:value-of select="Debug"/>
			</xsl:attribute>

			<remainingpage>
				<headerremainingpage>
					<description>
						<xsl:value-of select="EnteteListe"/>
					</description>
					<swissabroad>
						<xsl:value-of select="SuisseDeLEtranger"/>
					</swissabroad>
					<page>
						<xsl:value-of select="Page"/>
					</page>
					<pageon>
						<xsl:value-of select="PageSur"/>
					</pageon>
				</headerremainingpage>

				<xsl:apply-templates select="Electeurs"/>

			</remainingpage>

		</document>
	</xsl:template>

	<xsl:template match="Electeurs">
		<electors>
			<id>
				<xsl:value-of select="../ColonneRefElecteur"/>
			</id>
			<description>
				<xsl:value-of select="../ColonneElecteur"/>
			</description>

			<xsl:apply-templates select="Electeur">
				<xsl:sort select="NomPrenom"/>
			</xsl:apply-templates>

		</electors>
	</xsl:template>

	<xsl:template match="Electeur">
		<elector>
			<xsl:attribute name="id">
				<xsl:value-of select="Reference"/>
			</xsl:attribute>

			<xsl:value-of select="NomPrenom"/>

			<xsl:if test="Adresse2">
				<xsl:text>&#160;</xsl:text>
				<xsl:value-of select="Adresse2"/>
			</xsl:if>

			<xsl:if test="Adresse3">
				<xsl:text>&#160;</xsl:text>
				<xsl:value-of select="Adresse3"/>
			</xsl:if>

			<xsl:if test="Adresse4">
				<xsl:text>&#160;</xsl:text>
				<xsl:value-of select="Adresse4"/>
			</xsl:if>

			<xsl:if test="Adresse5">
				<xsl:text>&#160;</xsl:text>
				<xsl:value-of select="Adresse5"/>
			</xsl:if>
		</elector>
	</xsl:template>

</xsl:stylesheet>
