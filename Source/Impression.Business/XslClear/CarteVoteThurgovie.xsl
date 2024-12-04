<xsl:stylesheet version="2.0"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
	xmlns:fo="http://www.w3.org/1999/XSL/Format"
	xmlns:xf="http://www.ecrion.com/xf/1.0">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPage.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresse.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocCodes.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.IndexRecord.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.TableauVotationsMultilingue.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.TableauElectionsMultilingue.xsl" />

	<xsl:template match="scrutin">
		<documents>
			<xsl:attribute name="debug">
				<xsl:value-of select="debug"/>
			</xsl:attribute>
			<xsl:apply-templates select="coverpage">
				<xsl:with-param name="language" select="'de'" />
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

			<firstpage>

				<papiercarte>%%PAPIER_CARTE_V</papiercarte>

				<papiercartecolor>
					<xsl:value-of select="papiercartecolor"/>
				</papiercartecolor>

				<!-- IndexRecord -->
				<xsl:call-template name="indexrecord">
					<xsl:with-param name="firstpage" select="'true'" />
				</xsl:call-template>

				<cartedevote>
					<imagecommune>
						<xsl:value-of select="imagecommune"/>
					</imagecommune>
					<imagecanton>
						<xsl:value-of select="imagecanton"/>
					</imagecanton>
					<libellecanton>Kanton Thurgau</libellecanton>
					<codebarre>
						<xsl:value-of select="codebarre"/>
					</codebarre>
					<reference>
						<xsl:value-of select="reference"/>
					</reference>
					<refelecteurprintstandard>
						<xsl:value-of select="refelecteurprintstandard"/>
					</refelecteurprintstandard>
					<madame>
						<xsl:value-of select="genre"/>
					</madame>
					<nomprenom>
						<xsl:value-of select="nomprenom"/>
					</nomprenom>
					<datescrutin>
						<xsl:value-of select="datescrutin"/>
					</datescrutin>
					<scrutindu>
						<xsl:value-of select="scrutindu"/>
					</scrutindu>
					<communede>
						<xsl:value-of select="communede"/>
					</communede>
				</cartedevote>

				<blocadresses>
					<blocadresseleft>

						<!-- Bloc adresse -->

						<xsl:call-template name="blocadresse"/>

					</blocadresseleft>
					<blocadresseright>
						<libellede>Stimmrechtsausweis</libellede>
						<libelle>Certificat de capacité civique</libelle>
						<libelleit>Certificato elettorale</libelleit>
						<votationduabstimmungvom>Urnengang vom / Votation du / Votazione del</votationduabstimmungvom>
						<datescrutin>
							<xsl:value-of select="datescrutinddmmyyyy"/>
						</datescrutin>
					</blocadresseright>
				</blocadresses>

				<blocadressecommune>
					<blocadressecommuneleft>
						<declarationerklarung>Erklärung / Déclaration / Dichiarazione</declarationerklarung>
						<jevoteparcorrespondance>Ich stimme brieflich ab. / Je vote par correspondance. / Voto per corrispondenza.</jevoteparcorrespondance>
						<signatureunterscrift>(eigenhändige Unterschrift / signature manuscrite / firma autografa)</signatureunterscrift>
					</blocadressecommuneleft>
					<blocadressecommuneright>
						<imageretourpriority>
							<xsl:value-of select="imageretourpriority"/>
						</imageretourpriority>
						<adressederetour>
							<xsl:value-of select="adressederetour"/>
						</adressederetour>
						<imagedatamatrixretour>
							<xsl:value-of select="imagedatamatrixretour"/>
						</imagedatamatrixretour>
					</blocadressecommuneright>
				</blocadressecommune>

				<instructions1>
					<instructionparagraph position="first"
										  font-size="bigger"
										  font-weight="bolder">Briefliche Stimmabgabe / Vote par correspondance / Voto per corrispondenza</instructionparagraph>
					<instructionparagraph>Unterschreiben Sie die Erklärung zur brieflichen Stimmabgabe auf diesem Stimmrechtsausweis. Legen Sie die Stimmzettel in das Stimmzettelkuvert und verschliessen Sie es. Legen Sie den Stimmrechtsausweis und das verschlossene Stimmzettelkuvert in das Antwortkuvert.</instructionparagraph>
					<instructionparagraph>Signer le certificat de capacité civique. Glisser les bulletins de vote dans l’enveloppe électorale puis cacheter celle-ci. Glisser le certificat de capacité civique ainsi que l’enveloppe électorale cachetée dans l’enveloppe-réponse.</instructionparagraph>
					<instructionparagraph>Firmare la carta di legittimazione di voto. Inserire le schede di voto nell’apposita busta e chiuderla. Riporre la carta di legittimazione di voto e la busta chiusa nell’allegata busta per la risposta.</instructionparagraph>
				</instructions1>

				<instructions2>
					<instructionparagraph position="first"
										  font-size="bigger"
										  font-weight="bolder">Persönliche Stimmabgabe / Vote en personne / Voto alle urne</instructionparagraph>
					<instructionparagraph font-weight="bolder">Rathaus Frauenfeld</instructionparagraph>
					<instructionparagraph>
						<xsl:text>Samstag: 08:00 - 12:00 / 16:00 - 19:00 und Sonntag: 09:30 - 11:30</xsl:text>
					</instructionparagraph>
				</instructions2>

				<instructions3>
					<instructionparagraph position="first"
										  font-size="bigger"
										  font-weight="bolder">E-Voting / Vote électronique / Voto elettronico</instructionparagraph>
					<instructionparagraph font-weight="bolder">
						<xsl:text>Öffnungszeit elektronische Urne / Heures d’ouverture de l’urne électronique / Orario di apertura dell’urna elettronica</xsl:text>
					</instructionparagraph>
					<instructionparagraph>
						<xsl:value-of select="normalize-space(datesheuresouvertureurneelectroniquede)"/>
					</instructionparagraph>
					<instructionparagraph font-weight="bolder">Kontakt / Contact / Contatto</instructionparagraph>
					<instructionparagraph>
						<xsl:text>Montag - Freitag: 09:00 - 11:30 / 14:00 - 17:00 &#10;rechtsdienst.sk@tg.ch / +41 58 345 53 30 / https://rechtsdienst.tg.ch</xsl:text>
					</instructionparagraph>
					<instructionparagraph>
						<xsl:text>Die persönlichen Codes für die elektronische Stimmabgabe finden Sie auf der Rückseite. / Vous trouvez les codes personnels pour le vote électronique au verso. / I codici personali per il voto elettronico sono indicati sul reto.</xsl:text>
					</instructionparagraph>
				</instructions3>

			</firstpage>

			<remainingpage>
				<!-- IndexRecord -->
				<xsl:call-template name="indexrecord">
					<xsl:with-param name="remainingpage" select="'true'" />
				</xsl:call-template>
				<header>
					<voteelectronique>
						E-Voting / Vote électronique / Voto elettronico: <xsl:value-of select="adresseguichet"/>
					</voteelectronique>
					<accesadresseguichet>URL manuell in die Adresszeile des Browsers eingeben. / Saisir l'URL manuellement dans la barre d'adresse du navigateur. / Inserire l'URL manualmente nella barra degli indirizzi del browser.</accesadresseguichet>
					<papiercarte>%%PAPIER_CARTE_V</papiercarte>
					<papiercartecolor>
						<xsl:value-of select="papiercartecolor"/>
					</papiercartecolor>
					<empreintelibelle>
						Fingerprint (SHA-256) des Zertifikats von / du certificat de / del certificato da <xsl:value-of select="adresseguichet"/>:
					</empreintelibelle>
					<empreinte>
						<xsl:value-of select="empreinte"/>
					</empreinte>

					<!-- Bloc codes -->
					<xsl:call-template name="bloccodes">
						<xsl:with-param name="codedinitialisationlibelle2">
							<xsl:text>Initialisierungscode &#10;Code d'initialisation &#10;Codice di inizializzazione</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagecodedinitialisation">
							<xsl:value-of select="imagecodedinitialisation"/>
						</xsl:with-param>
						<xsl:with-param name="codedinitialisation">
							<xsl:value-of select="codevalidation"/>
						</xsl:with-param>
						<xsl:with-param name="codedeconfirmationlibelle2">
							<xsl:text>Bestätigungscode &#10;Code de confirmation &#10;Codice di conferma</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagedecodedeconfirmation">
							<xsl:value-of select="imagecodedeconfirmation"/>
						</xsl:with-param>
						<xsl:with-param name="codedeconfirmation">
							<xsl:value-of select="codeconfirmation"/>
						</xsl:with-param>
						<xsl:with-param name="codedefinalisationlibelle2">
							<xsl:text>Finalisierungscode &#10;Code de finalisation &#10;Codice di finalizzazione</xsl:text>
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
				</header>

				<!-- Texte légaux pour remplir l'exigence OVotE 8.8 -->
				<legalinformation>
					<info language="DE">
						<xsl:value-of select="informationslegalesDE"/>
					</info>
					<info language="FR">
						<xsl:value-of select="informationslegalesFR"/>
					</info>
					<info language="IT">
						<xsl:value-of select="informationslegalesIT"/>
					</info>
				</legalinformation>

				<voustrouverez>Prüfcodes / Codes de vérification / Codici di verifica</voustrouverez>
				<imagecodedeverification>
					<xsl:value-of select="imagecodedeverification"/>
				</imagecodedeverification>

				<textVerificationCodes>
					<de>
						<xsl:value-of select="textVerificationCodesDE"/>
					</de>
					<fr>
						<xsl:value-of select="textVerificationCodesFR"/>
					</fr>
					<it>
						<xsl:value-of select="textVerificationCodesIT"/>
					</it>
				</textVerificationCodes>

				<xsl:apply-templates select="entetescrutin"/>

				<!-- Tableau votations -->

				<xsl:apply-templates select="votations">
					<xsl:with-param name="titre_num">
						<xsl:text>Vorlage / Objet &#10;Oggetto</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_codes">
						<xsl:text>Prüfcodes / Codes de vérification / Codici di verifica</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="titre_oui">
						<xsl:text>Ja / Oui &#10;Sì</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_non">
						<xsl:text>Nein / Non &#10;No</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_blanc">
						<xsl:text>Leer / Blanc &#10;Scheda bianca</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_initiative" >
						<xsl:text>Initiative &#10;Initiative &#10;Iniziativa</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="titre_contre_projet">
						<xsl:text>Gegenentwurf &#10;Contre-projet &#10;Controprogetto</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="canton">
						<xsl:text>tg</xsl:text>
					</xsl:with-param>
				</xsl:apply-templates>

				<!-- Tableau élections -->

				<xsl:apply-templates select="elections">
					<xsl:with-param name="canton">
						<xsl:text>tg</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="entete_avec_liste">
						<xsl:text>true</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="libelle_num">
						<xsl:text>Nr</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_nom">
						<xsl:text>Name Vorname - Nom prénom - Nome Cognome</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_code">
						<xsl:text>Prüfcode</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="afficher_liste_num">
						<xsl:text>true</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="libelle_num_blanc">
						<xsl:text>Nr</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_nom_blanc">
						<xsl:text>Leere Linien - Lignes vide - Linee senza intestazione</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="afficher_liste_num_blanc">
						<xsl:text>false</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="instructions_cumul_titre">
						<xsl:text>Codes der Kandidierenden / Codes des candidats / Codici dei candidati</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="instructions_cumul_1">
						<xsl:text>&#171;1x&#187; = einmal genannt / inscrit une fois / indicato una volta</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="instructions_cumul_2">
						<xsl:text>&#171;2x&#187; = zweimal genannt (kumuliert) / inscrit deux fois (cumul) / indicato due volte (cumulativo)</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="instructions_cumul_3">
						<xsl:text>&#171;3x&#187; = dreimal genannt (kumuliert) / inscrit trois fois (cumul) / indicato tre volte (cumulativo)</xsl:text>
					</xsl:with-param>
				</xsl:apply-templates>

				<xsl:apply-templates select="piedpagescrutin"/>

			</remainingpage>

		</document>
	</xsl:template>

	<xsl:template match="entetescrutin">

		<entetescrutin>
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
			</nomprenom>s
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

		<piedpagescrutin/>

	</xsl:template>

</xsl:stylesheet>