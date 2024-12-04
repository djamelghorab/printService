<?xml version="1.0" encoding="UTF-8"?>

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
						<xsl:value-of select="Entete"/>
					</description>
					<logo>
						<xsl:value-of select="LogoPath"/>
					</logo>
				</headerfirstpage>

				<printinformations>
					<title>
						<xsl:value-of select="Titre"/>
					</title>
					<subtitle>
						<xsl:value-of select="SousTitre"/>
					</subtitle>
					<ballotof>
						<xsl:value-of select="BulletinVoteDu"/>
					</ballotof>
					<description>
						<xsl:value-of select="Description"/>
					</description>
					<complement>
						<xsl:value-of select="Complement"/>
					</complement>
				</printinformations>

				<xsl:apply-templates select="Groupes"/>

				<signature>
					<title>
						<xsl:value-of select="Signature"/>
					</title>
					<process>
						<xsl:value-of select="Processus"/>
					</process>
					<name>
						<xsl:value-of select="Nom"/>
					</name>
					<datesignature>
						<xsl:value-of select="DateSignature"/>
					</datesignature>
				</signature>

				<printcenter>
					<xsl:value-of select="CentreDImpression"/>
				</printcenter>
			</firstpage>
		</document>
	</xsl:template>

	<xsl:template match="Groupes">
		<groups>
			<title>
				<xsl:value-of select="../Livraison"/>
			</title>
			<xsl:apply-templates select="Groupe">
				<xsl:sort select="NomFichier"/>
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

	<xsl:template match="Groupe">
		<group>
			<filename>
				<xsl:value-of select="NomFichier"/>
			</filename>
			<nbElecteurs>
				<xsl:value-of select="NbElecteurs"/>
			</nbElecteurs>
		</group>
	</xsl:template>

</xsl:stylesheet>
