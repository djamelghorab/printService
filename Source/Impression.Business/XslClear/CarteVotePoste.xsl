<xsl:stylesheet version="2.0"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPage.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresse.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocCodes.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.TableauVotationsMultilingue.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.TableauElectionsMultilingue.xsl" />

	<xsl:template match="scrutin">
		<documents>
			<xsl:apply-templates select="coverpage">
				<xsl:with-param name="language" select="'fr'" />
			</xsl:apply-templates>
			<xsl:apply-templates select="electeur">
				<xsl:sort select="position"
						  data-type="number"
						  order="ascending"
                  />
			</xsl:apply-templates>
		</documents>
	</xsl:template>

	<xsl:template match="electeur">
		<document>
			<watermark>
				<xsl:value-of select="watermark"/>
			</watermark>
			<firstpage>
				<papiercarte>%%PAPIER_CARTE_V</papiercarte>
				<papiercartecolor>
					<xsl:value-of select="papiercartecolor"/>
				</papiercartecolor>

				<!-- Bloc adresse -->

				<xsl:call-template name="blocadresse" />

				<blocadressecommune>
					<imageretourpriority>
						<xsl:value-of select="imageretourpriority"/>
					</imageretourpriority>
					<!-- 20170606
          Avant les images au dessus de l'adresse de retour étaient séparées.
          Maintenant il s'agit d'une seule image.
          <imageretourprioritaire>
            <xsl:value-of select="imageretourprioritaire"/>
          </imageretourprioritaire>
          <imagenepasaffranchir>
            <xsl:value-of select="imagenepasaffranchir"/>
          </imagenepasaffranchir>
          <imagereponsepayeesuisse>
            <xsl:value-of select="imagereponsepayeesuisse"/>
          </imagereponsepayeesuisse> -->
					<adressederetour>
						<!--<xsl:value-of select="adressederetour"/>-->
					</adressederetour>
					<!--
          <bureauelectoral>
            Bureau électoral de la commune de Fribourg
          </bureauelectoral>
          <bureauelectoralde>
            Wahlbüro der Gemeinde Freiburg
          </bureauelectoralde>
          <adresse1>Place de l'Hôtel-de-Ville 3</adresse1>
          <npacommune>1700 Fribourg</npacommune>
          <pays>Suisse</pays>
          -->
					<blocpppriority>
						<pp>P.P.</pp>
						<imagepriority>
							<xsl:value-of select="imagepriority"/>
						</imagepriority>
					</blocpppriority>
					<imagedatamatrixretour>
						<xsl:value-of select="imagedatamatrixretour"/>
					</imagedatamatrixretour>
				</blocadressecommune>

				<assistanceenligne>
					<libelle>Public Intrusion Test</libelle>
					<email></email>
				</assistanceenligne>

				<cartedevote>
					<libelle>Carte de vote</libelle>
					<libellede>Stimmrechtsausweis</libellede>
					<madame>
						<xsl:value-of select="genre"/>
					</madame>
					<nomprenom>
						<xsl:value-of select="nomprenom"/>
					</nomprenom>
					<codebarre>
						<xsl:value-of select="codebarre"/>
					</codebarre>
					<reference>
						<xsl:value-of select="reference"/>
					</reference>
					<refelecteurprintstandard>
						<xsl:value-of select="refelecteurprintstandard"/>
					</refelecteurprintstandard>
					<datescrutin>
						<xsl:value-of select="datescrutin"/>
					</datescrutin>
					<datescrutinddmmyyyy>
						<xsl:value-of select="datescrutinddmmyyyy"/>
					</datescrutinddmmyyyy>
					<votationduabstimmungvom>
						<xsl:value-of select="scrutindutitre"/>
					</votationduabstimmungvom>
					<scrutindu>
						<xsl:value-of select="scrutindu"/>
					</scrutindu>
					<communede>
						<xsl:value-of select="communede"/>
					</communede>
					<droitslibelle>Droits de vote: </droitslibelle>
					<droits>
						<xsl:value-of select="droits"/>
					</droits>
					<imagecommune>
						<xsl:value-of select="imagecommune"/>
					</imagecommune>
					<imagecanton>
						<xsl:value-of select="imagecanton"/>
					</imagecanton>
					<declarationerklarung>Déclaration: / Erklärung:</declarationerklarung>
					<jevoteparcorrespondance>Je vote par correspondance / Ich stimme brieflich ab</jevoteparcorrespondance>
					<souligneunderscore>___________________________________________</souligneunderscore>
					<signatureunterscrift>(Signature / Unterschrift)</signatureunterscrift>
				</cartedevote>

				<leftinstructionstitle>Vote électronique</leftinstructionstitle>
				<leftinstruction>Cette carte de vote vous permet de participer au test d’intrusion public du système E-Voting de la Poste Suisse.</leftinstruction>
				<leftinstruction></leftinstruction>
				<leftinstruction></leftinstruction>
				<leftinstruction></leftinstruction>

				<rightinstructionstitle>Elektronische Stimmabgabe</rightinstructionstitle>
				<rightinstruction>Mit diesem Stimmrechtsausweis können Sie am Public Intrusion Test des E-Voting-Systems der Schweizerischen Post teilnehmen.</rightinstruction>
				<rightinstruction></rightinstruction>
				<rightinstruction></rightinstruction>
				<rightinstruction></rightinstruction>

			</firstpage>
			<remainingpage>
				<header>
					<voteelectronique>Vote électronique / E-Voting</voteelectronique>
					<adresselibelle>URL :</adresselibelle>
					<adresseguichet>
						<xsl:value-of select="adresseguichet"/>
					</adresseguichet>
					<papiercarte>%%PAPIER_CARTE_V</papiercarte>
					<papiercartecolor>
						<xsl:value-of select="papiercartecolor"/>
					</papiercartecolor>

					<empreintelibelle>
						Fingerprint (SHA-256) :
					</empreintelibelle>
					<empreinte>
						<xsl:value-of select="empreinte"/>
					</empreinte>

					<anneedenaissanceinformation></anneedenaissanceinformation>
					<anneedenaissanceinformationde></anneedenaissanceinformationde>

					<!-- Bloc codes -->

					<xsl:call-template name="bloccodes">
						<xsl:with-param name="codedinitialisationlibelle1">
							<xsl:text>A saisir après la sélection du scrutin / Muss nach der Wahl des Urnengangs erfasst werden</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="codedinitialisationlibelle2">
							<xsl:text>Code d'initialisation / &#10;Initialisierungscode :</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagecodedinitialisation">
							<xsl:value-of select="imagecodedinitialisation"/>
						</xsl:with-param>
						<xsl:with-param name="codedinitialisation">
							<xsl:value-of select="codevalidation"/>
						</xsl:with-param>
						<!--<xsl:with-param name="anneedenaissancelibelle">
              <xsl:text>Année de naissance / Jahrgang :</xsl:text>
            </xsl:with-param>
            <xsl:with-param name="anneedenaissance">
              <xsl:value-of select="anneedenaissance"/>
            </xsl:with-param>-->

						<xsl:with-param name="codedeconfirmationlibelle1">
							<xsl:text>A saisir après le contrôle des codes de vérification / Muss nach der Kontrolle der Prüfcodes erfasst werden</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="codedeconfirmationlibelle2">
							<xsl:text>Code de confirmation / Bestätigungscode :</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagedecodedeconfirmation">
							<xsl:value-of select="imagecodedeconfirmation"/>
						</xsl:with-param>
						<xsl:with-param name="codedeconfirmation">
							<xsl:value-of select="codeconfirmation"/>
						</xsl:with-param>

						<xsl:with-param name="codedefinalisationlibelle1">
							<xsl:text>A contrôler après la saisie du code confirmation / Muss nach dem Erfassen des Bestätigungscodes kontrolliert werden</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="codedefinalisationlibelle2">
							<xsl:text>Code de finalisation / Finalisierungscode :</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagecodedefinalisation">
							<xsl:value-of select="imagecodedefinalisation"/>
						</xsl:with-param>
						<xsl:with-param name="codedefinalisation">
							<xsl:value-of select="codefinalisation"/>
						</xsl:with-param>

						<xsl:with-param name="imagearrow">
							<xsl:value-of select="imagearrow"/>
						</xsl:with-param>
					</xsl:call-template>

					<scrutindu>
						Scrutin du <xsl:value-of select="datescrutinddmmyyyy"/> - codes de vérification /
						Urnengang vom <xsl:value-of select="datescrutinddmmyyyy"/> - Prüfcodes
					</scrutindu>
					<votationdu>
						Votation du <xsl:value-of select="datescrutinddmmyyyy"/> - codes de vérification /
						Abstimmung vom <xsl:value-of select="datescrutinddmmyyyy"/> - Prüfcodes
					</votationdu>
					<electiondu>
						Election du <xsl:value-of select="datescrutinddmmyyyy"/> - codes de vérification /
						Wahl vom <xsl:value-of select="datescrutinddmmyyyy"/> - Prüfcodes
					</electiondu>
					<voustrouverez>
						Vous trouverez tous vos codes de vérification sur les pages ci-jointes / Sie finden alle Ihre Prüfcodes auf den beiliegenden Seiten.
					</voustrouverez>
					<voustrouverezcidessous>
						Vous trouverez tous vos codes de vérification ci-dessous / Untenstehend finden Sie alle Ihre Prüfcodes.
					</voustrouverezcidessous>

					<imagecodedeverification>
						<xsl:value-of select="imagecodedeverification"/>
					</imagecodedeverification>
				</header>
				<xsl:apply-templates select="entetescrutin" />

				<!-- Tableau votations -->

				<xsl:apply-templates select="votations">
					<xsl:with-param name="titre_num">
						<xsl:text>N°</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_codes">
						<xsl:text>Codes de vérification / Prüfcodes</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="titre_oui">
						<xsl:text>Oui / Ja</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_non">
						<xsl:text>Non / Nein</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_blanc" >
						<xsl:text>Blanc / Leer</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_initiative">
						<xsl:text>Initiative / Initiative</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_contre_projet">
						<xsl:text>Contre-projet / Gegenentwurf</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="canton" select="'poste'" />
				</xsl:apply-templates>

				<!-- Tableau élections -->

				<xsl:apply-templates select="elections">
					<xsl:with-param name="canton" select="'poste'" />
				</xsl:apply-templates>

				<xsl:apply-templates select="piedpagescrutin" />
			</remainingpage>
		</document>
	</xsl:template>

	<xsl:template match="entetescrutin">

		<entetescrutin>
			<referencelibelle>Référence : </referencelibelle>
			<papiercarte>%%PAPIER_BLANC</papiercarte>
			<papiercartecolor>
				<xsl:value-of select="papiercartecolor"/>
			</papiercartecolor>
			<cumuldebut>
				<xsl:value-of select="cumuldebut"/>
			</cumuldebut>
			<genre>
				<xsl:value-of select="genre"/>
			</genre>
			<nomprenom>
				<xsl:value-of select="nomprenom"/>
			</nomprenom>
			<reference>
				<xsl:value-of select="reference"/>
			</reference>
			<codebarre>
				<xsl:value-of select="codebarre"/>
			</codebarre>
			<refelecteurprintstandard>
				<xsl:value-of select="refelecteurprintstandard"/>
			</refelecteurprintstandard>
		</entetescrutin>

	</xsl:template>

	<xsl:template match="piedpagescrutin">

		<piedpagescrutin />

	</xsl:template>

</xsl:stylesheet>