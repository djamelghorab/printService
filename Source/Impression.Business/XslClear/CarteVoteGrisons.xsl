<xsl:stylesheet version="2.0"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
	xmlns:fo="http://www.w3.org/1999/XSL/Format"
	xmlns:xf="http://www.ecrion.com/xf/1.0">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPage.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresse.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocCodes.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.IndexRecord.xsl" />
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
					<datesheuresouvertureurneelectronique>
						<xsl:value-of select="datesheuresouvertureurneelectroniquede"/>
					</datesheuresouvertureurneelectronique>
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
						<libellero>Attest da votar</libellero>
						<libelleit>Carta di legittimazione</libelleit>
						<votationduabstimmungvom>Urnengang vom / Votaziun dal / Votazione del</votationduabstimmungvom>
						<datescrutin>
							<xsl:value-of select="datescrutinddmmyyyy"/>
						</datescrutin>
					</blocadresseright>
				</blocadresses>

				<instructionsevoting>
					<instructionevoting language="DE">
						<voteelectroniquetitre>E-Voting</voteelectroniquetitre>
						<description>
							<xsl:value-of select="indicationvoteelectroniqueDE"/>
						</description>
						<dateshorairesouvertureurnetitre>Öffnungszeit der elektronischen Urne:</dateshorairesouvertureurnetitre>
						<informationsfermetureurne>
							<xsl:value-of select="indicationdatefinurnevoteelectroniqueDE"/>
						</informationsfermetureurne>
					</instructionevoting>

					<instructionevoting language="RM">
						<voteelectroniquetitre>E-Voting</voteelectroniquetitre>
						<description>
							<xsl:value-of select="indicationvoteelectroniqueRM"/>
						</description>
						<dateshorairesouvertureurnetitre>Temp d'avertura da l'urna electronica:</dateshorairesouvertureurnetitre>
						<informationsfermetureurne>
							<xsl:value-of select="indicationdatefinurnevoteelectroniqueRM"/>
						</informationsfermetureurne>
					</instructionevoting>

					<instructionevoting language="IT">
						<voteelectroniquetitre>Voto elettronico</voteelectroniquetitre>
						<description>
							<xsl:value-of select="indicationvoteelectroniqueIT"/>
						</description>
						<dateshorairesouvertureurnetitre>Orari di apertura urna elettronica:</dateshorairesouvertureurnetitre>
						<informationsfermetureurne>
							<xsl:value-of select="indicationdatefinurnevoteelectroniqueIT"/>
						</informationsfermetureurne>
					</instructionevoting>
				</instructionsevoting>

				<instructionsvotation>
					<titre>Wahlinformationen / Infurmaziuns electoralas / Informazioni sull'elezione</titre>
					<siteinternetlabel>Web-Adresse / Adressa d’internet / Indirizzo Internet:</siteinternetlabel>
					<siteinternet>
						<xsl:value-of select="adresseguichet"/>
					</siteinternet>
					<imageqrcode>
						<xsl:value-of select="fileimagedir"/>GR/qrcodegrevotingurl.png
					</imageqrcode>
					<fingerprintlabel>Fingerprint (SHA-256):</fingerprintlabel>
					<fingerprint>
						<xsl:value-of select="empreinte"/>
					</fingerprint>
				</instructionsvotation>

				<!-- Bloc codes -->
				<xsl:call-template name="bloccodes">
					<xsl:with-param name="codedinitialisationlibelle2">
						<xsl:text>Initialisierungscode &#10;Code d'inizialisaziun &#10;Codice di inizializzazione</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="imagecodedinitialisation">
						<xsl:value-of select="imagecodedinitialisation"/>
					</xsl:with-param>
					<xsl:with-param name="codedinitialisation">
						<xsl:value-of select="codevalidation"/>
					</xsl:with-param>
					<xsl:with-param name="codedeconfirmationlibelle2">
						<xsl:text>Bestätigungscode &#10;Code da conferma &#10;Codice di conferma</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="imagedecodedeconfirmation">
						<xsl:value-of select="imagecodedeconfirmation"/>
					</xsl:with-param>
					<xsl:with-param name="codedeconfirmation">
						<xsl:value-of select="codeconfirmation"/>
					</xsl:with-param>
					<xsl:with-param name="codedefinalisationlibelle2">
						<xsl:text>Finalisierungscode &#10;Code da finalisaziun &#10;Codice di finalizzazione</xsl:text>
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

				<support>
					<titre>Support / Support / Supporto</titre>
					<ligne>
						<xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline1"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline2"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline3"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="evotinghelpdeskinfotextlines/de/textline4"/>
					</ligne>
				</support>

				<adressedecontact>
					<titre>Kontaktadresse / Adressa da contact / Contatto</titre>
					<ligne>
						<xsl:apply-templates select="freetextlines/de/textline1"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="freetextlines/de/textline2"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="freetextlines/de/textline3"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="freetextlines/de/textline4"/>
					</ligne>
					<ligne>
						<xsl:apply-templates select="freetextlines/de/textline5"/>
					</ligne>
				</adressedecontact>

			</firstpage>

			<remainingpage>
				<!-- IndexRecord -->
				<xsl:call-template name="indexrecord">
					<xsl:with-param name="remainingpage" select="'true'" />
				</xsl:call-template>
				<header>
					<papiercarte>%%PAPIER_CARTE_V</papiercarte>
					<papiercartecolor>
						<xsl:value-of select="papiercartecolor"/>
					</papiercartecolor>
				</header>
				<voteelectronique>
					Sicherheitshinweise / Avis da segirezza / Istruzioni di sicurezza
				</voteelectronique>
				<!-- Texte légaux pour remplir l'exigence OVotE 8.8 -->
				<legalinformation>
					<info language="DE">
						<xsl:value-of select="informationslegalesDE"/>
					</info>
					<info language="RM">
						<xsl:value-of select="informationslegalesRM"/>
					</info>
					<info language="IT">
						<xsl:value-of select="informationslegalesIT"/>
					</info>
				</legalinformation>

				<voustrouverez>Prüfcodes / Codes da verificaziun / Codici di verifica</voustrouverez>
				<imagecodedeverification>
					<xsl:value-of select="imagecodedeverification"/>
				</imagecodedeverification>

				<xsl:apply-templates select="entetescrutin"/>

				<!-- Tableau votations -->

				<xsl:apply-templates select="votations" />

				<!-- Tableau élections -->

				<xsl:apply-templates select="elections">
					<xsl:with-param name="canton">
						<xsl:text>gr</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="entete_avec_liste">
						<xsl:text>true</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="libelle_num">
						<xsl:text></xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_nom">
						<xsl:text>Name Vorname</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_code">
						<xsl:text>Code</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_code_1x">
						<xsl:text>1x</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_code_2x">
						<xsl:text>2x</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_code_3x">
						<xsl:text>3x</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="afficher_liste_num">
						<xsl:text>true</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="libelle_num_blanc">
						<xsl:text></xsl:text>
					</xsl:with-param>
					<xsl:with-param name="libelle_nom_blanc">
						<xsl:text></xsl:text>
					</xsl:with-param>
					<xsl:with-param name="afficher_liste_num_blanc">
						<xsl:text>false</xsl:text>
					</xsl:with-param>

					<xsl:with-param name="instructions_cumul_titre">
						<xsl:text>Codes der Kandidierenden / Codes da candidats / Codici dei candidati</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="instructions_cumul_1">
						<xsl:text>&#171;1x&#187; = einmal genannt / registrads ina giada / indicato una volta</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="instructions_cumul_2">
						<xsl:text>&#171;2x&#187; = zweimal genannt (kumuliert) / registrads duas giadas (cumular) / indicato due volte (cumulativo)</xsl:text>
					</xsl:with-param>
					<xsl:with-param name="instructions_cumul_3">
						<xsl:text>&#171;3x&#187; = dreimal genannt (kumuliert) / registrads trais giadas (cumular) / indicato tre volte (cumulativo)</xsl:text>
					</xsl:with-param>
				</xsl:apply-templates>

				<xsl:apply-templates select="piedpagescrutin"/>

			</remainingpage>

		</document>
	</xsl:template>

	<xsl:template match="votations">

		<votations>
			<xsl:apply-templates select="groupesVotations" />
		</votations>

	</xsl:template>

	<xsl:template match="groupesVotations">

		<groupesVotations>
			<xsl:for-each select="groupeVotation">
				<groupeVotation>
					<pagebreak>
						<xsl:value-of select="pagebreak" />
					</pagebreak>
					
					<votedescription>
						<de>
							<xsl:value-of select="votedescription/de" />
						</de>
						<rm>
							<xsl:value-of select="votedescription/rm" />
						</rm>
						<it>
							<xsl:value-of select="votedescription/it" />
						</it>
					</votedescription>

					<headertitle>
						<de>Vorlage</de>
						<rm>Project</rm>
						<it>Progetto</it>
					</headertitle>

					<xsl:apply-templates select="votation" />
				</groupeVotation>
			</xsl:for-each>
		</groupesVotations>

	</xsl:template>

	<xsl:template match="votation">

		<votation>

			<xsl:attribute name="grouped">
				<xsl:value-of select="grouped"/>
			</xsl:attribute>

			<istiebreakquestion>
				<xsl:value-of select="istiebreakquestion"/>
			</istiebreakquestion>
			<no>
				<xsl:value-of select="no"/>
			</no>
			<ballotquestiontitle>
				<de>
					<xsl:apply-templates select="ballotquestiontitle/de" />
				</de>
				<rm>
					<xsl:apply-templates select="ballotquestiontitle/rm" />
				</rm>
				<it>
					<xsl:apply-templates select="ballotquestiontitle/it" />
				</it>
			</ballotquestiontitle>

			<xsl:apply-templates select="answers" />
		</votation>

	</xsl:template>

	<xsl:template match="answers">

		<answers>
			<xsl:apply-templates select="answer" />
		</answers>

	</xsl:template>

	<xsl:template match="answer">

		<answer>
			<answerinfo>
				<de>
					<xsl:value-of select="answerinfo/de"/>
				</de>
				<rm>
					<xsl:value-of select="answerinfo/rm"/>
				</rm>
				<it>
					<xsl:value-of select="answerinfo/it"/>
				</it>
			</answerinfo>
			<choicereturncode>
				<xsl:value-of select="choicereturncode"/>
			</choicereturncode>
		</answer>

	</xsl:template>

	<xsl:template match="b">
		<b>
			<xsl:apply-templates/>
		</b>
	</xsl:template>

	<xsl:template match="strong">
		<b>
			<xsl:apply-templates/>
		</b>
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

		<piedpagescrutin/>

	</xsl:template>

	<xsl:template match="b">
		<b>
			<xsl:apply-templates/>
		</b>
	</xsl:template>

</xsl:stylesheet>