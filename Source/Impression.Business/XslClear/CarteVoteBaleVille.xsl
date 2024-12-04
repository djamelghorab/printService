<xsl:stylesheet version="2.0"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPage.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresse.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocCodes.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.IndexRecord.xsl" />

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
			<stimmrechtsausweis>Stimmrechtsausweis</stimmrechtsausweis>
			<brieflichestimmabgabe>Briefliche Stimmabgabe</brieflichestimmabgabe>
			<elektronischestimmabgabe>Elektronische Stimmabgabe</elektronischestimmabgabe>
			<personlichestimmabgabe>Persönliche Stimmabgabe &#10;an der Urne</personlichestimmabgabe>

			<firstpage>

				<xsl:call-template name="indexrecord">
					<xsl:with-param name="firstpage" select="'true'" />
				</xsl:call-template>

				<imagecommune>
					<xsl:value-of select="imagecommune" />
				</imagecommune>

				<imageevoting>
					<xsl:value-of select="fileimagedir"/>BS/e_vote_electronique_new.svg
				</imageevoting>

				<imageevotingrotate180>
					<xsl:value-of select="fileimagedir"/>BS/e_vote_electronique_180_new.svg
				</imageevotingrotate180>

				<firsta5>
					<image>
						<xsl:value-of select="fileimagedir"/>BS/enveloppe_vote_correspondance_new.svg
					</image>
					<versand>Vor dem Versand hier abtrennen</versand>
					<scrutindu>
						Urnengang vom <xsl:value-of select="datescrutinddmmmmyyyyde" />
					</scrutindu>
				</firsta5>

				<seconda5>
					<image>
						<xsl:value-of select="fileimagedir"/>BS/e_vote_electronique_new.svg
					</image>
					<texte1>Bitte rufen Sie diese Website auf &#10;und folgen Sie deren Anweisungen:</texte1>
					<lienevoting>https://bs.evoting.ch</lienevoting>
					<qrcode>
						<xsl:value-of select="fileimagedir"/>BS/qrcodeBS.png
					</qrcode>
					<texte2>Auf der Rückseite sind Ihre personalisierten Codes für die &#10;elektronische Stimmabgabe verzeichnet. &#10;Falls diese nicht mit der Anzeige auf Ihrem Bildschirm überein-&#10;stimmen, nehmen Sie bitte umgehend mit uns Kontakt auf.</texte2>
					<hierabtrennen>Hier abtrennen</hierabtrennen>

					<instruction1>Ihre persönlichen Codes finden Sie auf der Rückseite.</instruction1>
					<instruction2>Zur Überprüfung, ob Sie sich auf dem E-Voting-Portal des Kantons Basel-Stadt befinden, können Sie das Zertifikat mit folgendem digitalen Fingerabdruck (SHA-256) abgleichen:</instruction2>
					<empreinte>
						<xsl:value-of select="empreinte"/>
					</empreinte>
					<instruction3>Falls die Prüfcodes oder andere Angaben von Portal und Stimm-rechtsausweis nicht übereinstimmen, gelten die Informationen dieses Stimmrechtsausweises. Bitte nehmen Sie in solch einem Fall umgehend mit uns Kontakt auf.</instruction3>

				</seconda5>

				<thirda5>
					<image>
						<xsl:value-of select="fileimagedir"/>BS/urne_vote_personnel_new.svg
					</image>
					<instruction1>Die Stimmberechtigung muss bei der persönlichen Stimmabgabe an der Urne mit diesem Stimmrechts-ausweis nachgewiesen werden.</instruction1>
				</thirda5>

				<papiercarte>%%PAPIER_CARTE_V</papiercarte>
				<papiercartecolor>
					<xsl:value-of select="papiercartecolor"/>
				</papiercartecolor>

				<!-- Bloc adresse -->

				<xsl:call-template name="blocadresse">
					<xsl:with-param name="pp" select="'P. P.'"/>
				</xsl:call-template>

				<blocadressecommune>
					<imageretourpriority>
						<xsl:value-of select="imageretourpriority"/>
					</imageretourpriority>
					<adressederetour>
						<xsl:value-of select="adressederetour"/>
					</adressederetour>
					<imagedatamatrixretour>
						<xsl:value-of select="imagedatamatrixretour"/>
					</imagedatamatrixretour>
				</blocadressecommune>

				<cartedevote>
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
					<voteridentification>
						<xsl:value-of select="voteridentification"/>
					</voteridentification>
					<imagecanton>
						<xsl:value-of select="imagecanton"/>
					</imagecanton>
				</cartedevote>
			</firstpage>

			<remainingpage>

				<xsl:call-template name="indexrecord">
					<xsl:with-param name="remainingpage" select="'true'" />
				</xsl:call-template>

				<common>
					<texteencadre1>Stimmabgabe nur mit Stimmrechtsausweis</texteencadre1>
					<texteencadre2>Das Stimmrecht darf nur von Ihnen selbst und nur mit den für Sie bestimmten Unterlagen ausgeübt werden.&#10;&#13;Bei Verdacht auf Missbrauch kann die Stimmbe- rechtigung anhand der Stimmrechtsausweisnummer überprüft werden.</texteencadre2>
					<texteencadre3gras1>Kontakt</texteencadre3gras1>
					<texteencadre3normal2>
						<xsl:value-of select="freetextlines/de/textline1"/>
					</texteencadre3normal2>
					<texteencadre3normal3>
						<xsl:value-of select="freetextlines/de/textline2"/>
					</texteencadre3normal3>
					<texteencadre3normal4>
						<xsl:value-of select="freetextlines/de/textline3"/>
					</texteencadre3normal4>
					<texteencadre3normal5>
						<xsl:value-of select="freetextlines/de/textline4"/>
					</texteencadre3normal5>
					<texteencadre3normal6>
						<xsl:value-of select="freetextlines/de/textline5"/>
					</texteencadre3normal6>

					<texteencadre3gras3>Weitere Informationen</texteencadre3gras3>
					<texteencadre3normal7>
						<xsl:value-of select="freetextlines/de/textline6"/>
					</texteencadre3normal7>
				</common>

				<header>
					<imageflechegrise>
						<xsl:value-of select="fileimagedir"/>BS/arrow_up.svg
					</imageflechegrise>
					<kuvertschieben>So ins Couvert schieben</kuvertschieben>
					<imageenveloppevotecorrespondance>
						<xsl:value-of select="fileimagedir"/>BS/enveloppe_vote_correspondance_new.svg
					</imageenveloppevotecorrespondance>
					<datescrutin>
						<xsl:value-of select="datefinurnevotecorrespondance" />
					</datescrutin>
					<imageflecheelectroniquedroite>
						<xsl:value-of select="fileimagedir"/>BS/e_vote_electronique_new.svg
					</imageflecheelectroniquedroite>
					<adresseguichet>
						<xsl:value-of select="adresseguichet"/>
					</adresseguichet>
					<papiercarte>%%PAPIER_CARTE_V</papiercarte>
					<papiercartecolor>
						<xsl:value-of select="papiercartecolor"/>
					</papiercartecolor>
					<empreinte>
						<xsl:value-of select="empreinte"/>
					</empreinte>

					<!-- Bloc codes -->

					<xsl:call-template name="bloccodes">
						<xsl:with-param name="codedinitialisationlibelle1">
							<xsl:text>Initialisierungscode</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="codedinitialisationlibelle2">
							<xsl:text>Geben Sie diese Zeichen und Ihr Geburtsdatum ein.</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagecodedinitialisation">
							<xsl:value-of select="imagecodedinitialisation"/>
						</xsl:with-param>
						<xsl:with-param name="codedinitialisation">
							<xsl:value-of select="codevalidation"/>
						</xsl:with-param>


						<xsl:with-param name="codedeconfirmationlibelle1">
							<xsl:text>Bestätigungscode</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="codedeconfirmationlibelle2">
							<xsl:text>Geben Sie den Bestätigungscode ein, um Ihre Stimme definitiv abzugeben.</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="imagedecodedeconfirmation">
							<xsl:value-of select="imagecodedeconfirmation"/>
						</xsl:with-param>
						<xsl:with-param name="codedeconfirmation">
							<xsl:value-of select="codeconfirmation"/>
						</xsl:with-param>

						<xsl:with-param name="codedefinalisationlibelle1">
							<xsl:text>Finalisierungscode</xsl:text>
						</xsl:with-param>
						<xsl:with-param name="codedefinalisationlibelle2">
							<xsl:text>Zeigt der Bildschirm den korrekten Finalisierungscode?</xsl:text>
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
					<imagecodedeverification>
						<xsl:value-of select="imagecodedeverification"/>
					</imagecodedeverification>
					<codeverificationlibelle1>Prüfcodes</codeverificationlibelle1>
					<codeverificationlibelle2>Zeigt der Bildschirm die korrekten Prüfcodes?</codeverificationlibelle2>
					<electionsenannexes>
						<xsl:text>Bitte entnehmen Sie Ihre Codes dem zweiten Blatt.</xsl:text>
					</electionsenannexes>
				</header>

				<footer>
					<instruction1>Elektronische Stimmabgabe von</instruction1>
					<datesheuresouvertureurneelectronique>
						Von <xsl:value-of select="datesheuresouvertureurneelectroniquede" />.
					</datesheuresouvertureurneelectronique>
					<imageflecheurnedroite>
						<xsl:value-of select="fileimagedir"/>BS/urne_vote_personnel_new.svg
					</imageflecheurnedroite>
					<offnungszeiten>
						Öffnungszeiten der Wahllokale
					</offnungszeiten>

					<xsl:apply-templates select="bureauxdevote"/>
					<xsl:apply-templates select="bureauxdevotehorairesouverture"/>

					<horairesouverture>
						<datedebut>Samstag, 00. März 2023, 14.00– 17.00 Uhr</datedebut>
						<datefin>Sonntag, 00. März 2023, 09.00– 12.00 Uhr</datefin>
					</horairesouverture>

					<contact>
						<line1>E-Voting Helpdesk</line1>
						<line2>
							<xsl:value-of select="evotinghelpdeskinfotextlines/de/textline1"/>
						</line2>
						<line3>
							<xsl:value-of select="evotinghelpdeskinfotextlines/de/textline2"/>
						</line3>
						<line4>Weitere Informationen</line4>
						<line5>
							<xsl:value-of select="evotinghelpdeskinfotextlines/de/textline3"/>
						</line5>
					</contact>
				</footer>

				<xsl:apply-templates select="entetescrutin" />

				<votationsenannexes>
					<xsl:text>Bitte entnehmen Sie Ihre Codes dem zweiten Blatt.</xsl:text>
				</votationsenannexes>

				<xsl:apply-templates select="votations"/>
				<xsl:apply-templates select="elections"/>

				<xsl:apply-templates select="piedpagescrutin" />
			</remainingpage>
		</document>
	</xsl:template>

	<xsl:template match="bureauxdevote">
		<bureauxdevote>
			<xsl:apply-templates select="bureaudevote" />
		</bureauxdevote>
	</xsl:template>

	<xsl:template match="bureaudevote">
		<bureaudevote>
			<adresse>
				<xsl:value-of select="adresse"/>
			</adresse>
			<estaccessiblepersonnemobilitereduite>
				<xsl:value-of select="estaccessiblepersonnemobilitereduite"/>
			</estaccessiblepersonnemobilitereduite>
			<remarque>
				<xsl:value-of select="remarque"/>
			</remarque>
		</bureaudevote>
	</xsl:template>

	<xsl:template match="bureauxdevotehorairesouverture">
		<bureauxdevotehorairesouverture>
			<debut>
				<xsl:apply-templates select="debut" />
			</debut>
			<fin>
				<xsl:apply-templates select="fin" />
			</fin>
		</bureauxdevotehorairesouverture>
	</xsl:template>

	<xsl:template match="votations">

		<votations>
			<votationsoverflow>
				<xsl:value-of select="votationsoverflow"/>
			</votationsoverflow>
			<xsl:apply-templates select="groupesVotations" />
		</votations>

	</xsl:template>

	<xsl:template match="groupesVotations">

		<xsl:for-each select="groupeVotation">

			<xsl:apply-templates select="votation" />

		</xsl:for-each>

	</xsl:template>

	<xsl:template match="votation">

		<votation>

			<objet>
				<xsl:value-of select="no"/>
				<xsl:text>) </xsl:text>
				<xsl:value-of select="ballotquestiontitle/de"/>
			</objet>

			<xsl:choose>
				<xsl:when test="oui != ''">
					<premierecolonne>Ja</premierecolonne>
					<premierecolonnevalue>
						<xsl:value-of select="oui"/>
					</premierecolonnevalue>
				</xsl:when>
				<xsl:otherwise>
					<premierecolonne>Initiative</premierecolonne>
					<premierecolonnevalue>
						<xsl:value-of select="initiative"/>
					</premierecolonnevalue>
				</xsl:otherwise>
			</xsl:choose>

			<xsl:choose>
				<xsl:when test="non != ''">
					<secondecolonne>Nein</secondecolonne>
					<secondecolonnevalue>
						<xsl:value-of select="non"/>
					</secondecolonnevalue>
				</xsl:when>
				<xsl:otherwise>
					<secondecolonne>Gegenvorschlag</secondecolonne>
					<secondecolonnevalue>
						<xsl:value-of select="contreprojet"/>
					</secondecolonnevalue>
				</xsl:otherwise>
			</xsl:choose>

			<blanc>Leer</blanc>
			<blancvalue>
				<xsl:value-of select="blanc"/>
			</blancvalue>

		</votation>
	</xsl:template>

	<xsl:template match="elections">

		<elections>
			<xsl:apply-templates select="electiongravity" />
		</elections>

	</xsl:template>

	<xsl:template match="entetescrutin">

		<entetescrutin>
			<papiercarte>%%PAPIER_BLANC</papiercarte>
			<papiercartecolor>
				<xsl:value-of select="papiercartecolor"/>
			</papiercartecolor>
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
			<imagebs>
				<xsl:value-of select="../fileimagedir"/>BS/BS.png
			</imagebs>
			<imagecodeverification>
				<xsl:value-of select="../fileimagedir"/>Common/codedeverification.svg
			</imagecodeverification>
			<prufcodes>
				<xsl:text>Prüfcodes</xsl:text>
			</prufcodes>
			<libellecodeverification>
				<xsl:text>Vergleichen Sie die Codes auf dem Bildschirm mit den unten stehenden Codes.</xsl:text>
			</libellecodeverification>
			<fortsetzung>
				<xsl:text>(Fortsetzung)</xsl:text>
			</fortsetzung>
		</entetescrutin>

	</xsl:template>

	<xsl:template match="piedpagescrutin">

		<piedpagescrutin>
			<libellesuiteaudos>
				<xsl:text>Fortsetzung auf der Rückseite</xsl:text>
			</libellesuiteaudos>
			<imagetriangle>
				<xsl:value-of select="../fileimagedir"/>BS/triangledroite.svg
			</imagetriangle>
		</piedpagescrutin>

	</xsl:template>

	<xsl:template match="electiongravity">

		<xsl:variable name="party_centered" select="centeredtype = 'PartyCentered'"/>

		<xsl:choose>
			<xsl:when test="typeofelection = 'Majority'">
				<xsl:call-template name="electionmajoritaire">
					<xsl:with-param name="party_centered" select="$party_centered"/>
				</xsl:call-template>
			</xsl:when>
			<xsl:when test="typeofelection = 'Proportional'">
				<xsl:call-template name="electionproportionnelle"/>
			</xsl:when>
		</xsl:choose>

	</xsl:template>

	<xsl:template name="electionmajoritaire">

		<xsl:param name="party_centered" />

		<election type="majoritaire">
			<electiondu>
				<xsl:value-of select="electiondescription/de"/>
			</electiondu>

			<pagebreak>
				<xsl:value-of select="pagebreak"/>
			</pagebreak>

			<xsl:for-each select="liste">
				<xsl:sort select="sort" data-type="number"/>
				<xsl:sort select="no"/>
				<xsl:call-template name="listemajoritaire">
					<xsl:with-param name="party_centered" select="$party_centered"/>
				</xsl:call-template>
			</xsl:for-each>
		</election>

	</xsl:template>

	<xsl:template name="electionproportionnelle">

		<election type="proportionnelle">
			<electiondu>
				<xsl:value-of select="electiondescription/de"/>
			</electiondu>

			<pagebreak>
				<xsl:value-of select="pagebreak"/>
			</pagebreak>

			<xsl:if test="cumul &gt; 1">
				<instructionscumul>

					<instructions1>
						<xsl:text>&#171;1x&#187; = einmal genannt</xsl:text>
					</instructions1>

					<instructions2>
						<xsl:text>&#171;2x&#187; = zweites Mal genannt (kumuliert)</xsl:text>
					</instructions2>

					<xsl:if test="cumul &gt; 2">
						<instructions3>
							<xsl:text>&#171;3x&#187; = drittes Mal genannt</xsl:text>
						</instructions3>
					</xsl:if>

				</instructionscumul>
			</xsl:if>
			<no>
				<xsl:text>Nr.</xsl:text>
			</no>
			<nomprenom>
				<xsl:text>Name</xsl:text>
			</nomprenom>

			<code1>
				<xsl:choose>
					<xsl:when test="cumul &gt; 1">
						<xsl:text>1x</xsl:text>
					</xsl:when>
					<xsl:otherwise>
						<xsl:text>Prüfcode</xsl:text>
					</xsl:otherwise>
				</xsl:choose>
			</code1>

			<xsl:if test="cumul &gt; 1">
				<code2>
					<xsl:text>2x</xsl:text>
				</code2>
			</xsl:if>

			<xsl:if test="cumul &gt; 2">

				<code3>
					<xsl:text>3x</xsl:text>
				</code3>
			</xsl:if>


			<listeproportionnelle>
				<xsl:for-each select="liste">
					<xsl:sort select="sort" data-type="number"/>
					<xsl:sort select="no"/>
					<xsl:call-template name="listeproportionnelle"/>
				</xsl:for-each>
			</listeproportionnelle>

		</election>

	</xsl:template>

	<xsl:template name="listemajoritaire">

		<xsl:param name="party_centered" />

		<listemajoritaire>
			<listeheader>

				<xsl:if test="$party_centered = 'false'">
					<no>
						<xsl:value-of select="no"/>
					</no>
					<nomprenom>
						<xsl:value-of select="listdescription/de"/>
					</nomprenom>
				</xsl:if>

			</listeheader>

			<xsl:for-each select="candidat">
				<xsl:sort select="sort"/>
				<xsl:sort select="no"/>
				<xsl:call-template name="candidatmajoritaire"/>
			</xsl:for-each>

		</listemajoritaire>

	</xsl:template>

	<xsl:template name="listeproportionnelle">

		<candidatproportionnelle type="liste">

			<xsl:choose>
				<xsl:when test="listempty = 'true'">
					<nomprenom>
						<xsl:text>Ohne Bezeichnung</xsl:text>
					</nomprenom>
				</xsl:when>
				<xsl:otherwise>
					<no>
						<xsl:value-of select="no"/>
					</no>
					<nomprenom>
						<xsl:value-of select="listdescriptionshort/de"/>
					</nomprenom>
				</xsl:otherwise>
			</xsl:choose>

			<xsl:if test="code1 != ''">
				<code1>
					<xsl:value-of select="code1"/>
				</code1>
			</xsl:if>

			<xsl:if test="code2 != ''">
				<code2>
					<xsl:value-of select="code2"/>
				</code2>
			</xsl:if>

			<xsl:if test="code3 != ''">
				<code3>
					<xsl:value-of select="code3"/>
				</code3>
			</xsl:if>
		</candidatproportionnelle>

		<xsl:for-each select="candidat">
			<xsl:sort select="sort" />
			<xsl:sort select="no" />
			<xsl:call-template name="candidatproportionnelle"/>
		</xsl:for-each>

	</xsl:template>

	<xsl:template name="candidatmajoritaire">

		<candidatmajoritaire>
			<nomprenom>
				<xsl:choose>
					<xsl:when test="nomprenom != ''">
						<xsl:value-of select="nomprenom"/>
					</xsl:when>
					<xsl:otherwise>
						<xsl:value-of select="candidatetext/de"/>
					</xsl:otherwise>
				</xsl:choose>
			</nomprenom>
			<code1>
				<xsl:value-of select="code1"/>
			</code1>
		</candidatmajoritaire>

	</xsl:template>

	<xsl:template name="candidatproportionnelle">

		<candidatproportionnelle type="candidat">

			<xsl:choose>
				<xsl:when test="nomprenom != ''">
					<no>
						<xsl:value-of select="no"/>
					</no>
					<nomprenom>
						<xsl:value-of select="nomprenom"/>
					</nomprenom>
				</xsl:when>
				<xsl:otherwise>
					<nomprenom>
						<xsl:value-of select="candidatetext/de"/>
					</nomprenom>
				</xsl:otherwise>
			</xsl:choose>

			<xsl:if test="code1 != ''">
				<code1>
					<xsl:value-of select="code1"/>
				</code1>
			</xsl:if>

			<xsl:if test="code2 != ''">
				<code2>
					<xsl:value-of select="code2"/>
				</code2>
			</xsl:if>

			<xsl:if test="code3 != ''">
				<code3>
					<xsl:value-of select="code3"/>
				</code3>
			</xsl:if>
		</candidatproportionnelle>

	</xsl:template>

</xsl:stylesheet>
