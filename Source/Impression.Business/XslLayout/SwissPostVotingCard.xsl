<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:msxsl="urn:schemas-microsoft-com:xslt">

  <xsl:import href="res://AddressBlock.xsl" />
  <xsl:import href="res://BlankPage.xsl" />
  <xsl:import href="res://CodeBlocks.xsl" />
  <xsl:import href="res://ContactInfo.xsl" />
  <xsl:import href="res://CoverPage.xsl" />
  <xsl:import href="res://Elections.xsl" />
  <xsl:import href="res://RemainingPageHeader.xsl" />
  <xsl:import href="res://Votes.xsl" />
  <xsl:import href="res://WebsiteInfo.xsl" />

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
                  order="ascending" />
      </xsl:apply-templates>
    </documents>
  </xsl:template>

  <xsl:template match="electeur">
    <document>
      <languageofcorrespondance>
        <xsl:value-of select="languageofcorrespondance" />
      </languageofcorrespondance>

      <firstpage>
        <addressarea>
          <imagecanton>
            <xsl:value-of select="imagecanton" />
          </imagecanton>
          <barcode128>
            <xsl:value-of select="codebarre" />
          </barcode128>
          <votingcardidformatted>
            <xsl:value-of select="refelecteurprintstandard" />
          </votingcardidformatted>
          <votingcardlabel>
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'votingcardlabel'" />
            </xsl:call-template>
          </votingcardlabel>
          <ballotfrom>
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'ballotfrom'" />
            </xsl:call-template>
          </ballotfrom>
          <contestdate>
            <xsl:value-of select="datescrutinddmmyyyy" />
          </contestdate>
          <xsl:call-template name="addressblock" />
        </addressarea>

        <evotinginstructions>
          <evotingtitle>
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'evotingtitle'" />
            </xsl:call-template>
          </evotingtitle>
          <description>
            <xsl:value-of select="evotinginstructionstext/*[name() = current()/languageofcorrespondance]" />
          </description>
          <openinghourstitle>
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'openinghourstitle'" />
            </xsl:call-template>
          </openinghourstitle>
          <openinghours>
            <xsl:value-of select="evotingopeninghourstext/*[name() = current()/languageofcorrespondance]" />
          </openinghours>
        </evotinginstructions>

        <xsl:call-template name="websiteinfo">
          <xsl:with-param name="title">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'evotingportal'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="fingerprint_label">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'fingerprint'" />
            </xsl:call-template>
          </xsl:with-param>
        </xsl:call-template>

        <xsl:call-template name="codeblocks">
          <xsl:with-param name="initialisation_code_label">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'initialisationcode'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="initialisation_code_image">
            <xsl:value-of select="imagecodedinitialisation" />
          </xsl:with-param>
          <xsl:with-param name="initialisation_code">
            <xsl:value-of select="codevalidation" />
          </xsl:with-param>

          <xsl:with-param name="verification_code_label">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'verificationcodes'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="verification_code_image">
            <xsl:value-of select="imagecodedeverification" />
          </xsl:with-param>
          <xsl:with-param name="verification_code">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'frompage2'" />
            </xsl:call-template>
          </xsl:with-param>

          <xsl:with-param name="confirmation_code_label">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'confirmationcode'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="confirmation_code_image">
            <xsl:value-of select="imagecodedeconfirmation" />
          </xsl:with-param>
          <xsl:with-param name="confirmation_code">
            <xsl:value-of select="codeconfirmation" />
          </xsl:with-param>

          <xsl:with-param name="finalisation_code_label">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'finalisationcode'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="finalisation_code_image">
            <xsl:value-of select="imagecodedefinalisation" />
          </xsl:with-param>
          <xsl:with-param name="finalisation_code">
            <xsl:value-of select="codefinalisation" />
          </xsl:with-param>
        </xsl:call-template>

        <xsl:call-template name="contactinfo">
          <xsl:with-param name="support_title">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'support'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="address_title">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'contactaddress'" />
            </xsl:call-template>
          </xsl:with-param>
        </xsl:call-template>

        <xsl:call-template name="footer" />
      </firstpage>

      <remainingpage>
        <xsl:call-template name="remainingpageheader">
          <xsl:with-param name="verification_codes_title">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'verificationcodes'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="use_index_record" select="'false'" />
        </xsl:call-template>

        <!-- Votes -->
        <xsl:apply-templates select="votations">
          <xsl:with-param name="language" select="languageofcorrespondance" />
        </xsl:apply-templates>

        <!-- Elections -->
        <xsl:apply-templates select="elections">
          <xsl:with-param name="language" select="languageofcorrespondance" />
          <xsl:with-param name="label_header_no">
            <xsl:text>N°</xsl:text>
          </xsl:with-param>
          <xsl:with-param name="label_header_name">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'name'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="label_header_code_1x">
            <xsl:text>1x</xsl:text>
          </xsl:with-param>
          <xsl:with-param name="label_header_code_2x">
            <xsl:text>2x</xsl:text>
          </xsl:with-param>
          <xsl:with-param name="label_header_code_3x">
            <xsl:text>3x</xsl:text>
          </xsl:with-param>
          <xsl:with-param name="label_accumulation_title">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'accumulationtitle'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="label_accumulation_1">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'accumulation1x'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="label_accumulation_2">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'accumulation2x'" />
            </xsl:call-template>
          </xsl:with-param>
          <xsl:with-param name="label_accumulation_3">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'accumulation3x'" />
            </xsl:call-template>
          </xsl:with-param>
        </xsl:apply-templates>

        <xsl:call-template name="footer" />

        <xsl:call-template name="blankpage">
          <xsl:with-param name="text_line_1">
            <xsl:call-template name="translate">
              <xsl:with-param name="id" select="'blankpage'" />
            </xsl:call-template>
          </xsl:with-param>
        </xsl:call-template>
      </remainingpage>
    </document>
  </xsl:template>

  <xsl:template name="footer">
    <footer>
      <textfooter>
        <xsl:value-of select="textfooter"/>
      </textfooter>
      <continuedbacklabel>
        <xsl:call-template name="translate">
          <xsl:with-param name="id" select="'continuedbacklabel'" />
        </xsl:call-template>
      </continuedbacklabel>
      <arrowimage>
        <xsl:value-of select="fileimagedir" />SwissPost/RightTriangle.svg
      </arrowimage>
    </footer>
  </xsl:template>

  <xsl:variable name="translations">
    <root>
      <text id="votingcardlabel">
        <de>Stimmrechtsausweis</de>
        <fr>Carte de vote</fr>
        <it>Carta di legittimazione</it>
        <rm>Attest da votar</rm>
      </text>
      <text id="ballotfrom">
        <de>Urnengang vom</de>
        <fr>Scrutin du</fr>
        <it>Chiamata alle urne del</it>
        <rm>Scrutini dals</rm>
      </text>
      <text id="evotingtitle">
        <de>E-Voting</de>
        <fr>E-Voting</fr>
        <it>E-Voting</it>
        <rm>E-Voting</rm>
      </text>
      <text id="openinghourstitle">
        <de>Wahl- und Abstimmungszeitraum</de>
        <fr>Période d'élection et de votation</fr>
        <it>Periodo in cui è possibile esprimere il proprio voto</it>
        <rm>Perioda d'elecziun e da votaziun</rm>
      </text>
      <text id="evotingportal">
        <de>E-Voting-Portal</de>
        <fr>Portail E-Voting</fr>
        <it>Portale di voto elettronico</it>
        <rm>Portal dad e-voting</rm>
      </text>
      <text id="fingerprint">
        <de>Fingerabdruck (SHA-256):</de>
        <fr>Empreinte numérique (SHA-256):</fr>
        <it>Fingerprint (SHA-256):</it>
        <rm>Impronta (SHA-256):</rm>
      </text>
      <text id="initialisationcode">
        <de>Initialisierungscode</de>
        <fr>Code d'initialisation</fr>
        <it>Codice di inizializzazione</it>
        <rm>Code d'inizialisaziun</rm>
      </text>
      <text id="verificationcodes">
        <de>Prüfcodes</de>
        <fr>Codes de vérification</fr>
        <it>Codici di verifica</it>
        <rm>Codes da verificaziun</rm>
      </text>
      <text id="frompage2">
        <de>ab Seite 2</de>
        <fr>à partir de la page 2</fr>
        <it>A partiere da pagina 2</it>
        <rm>da pagina 2</rm>
      </text>
      <text id="confirmationcode">
        <de>Bestätigungscode</de>
        <fr>Code de confirmation</fr>
        <it>Codice di conferma</it>
        <rm>Code da conferma</rm>
      </text>
      <text id="finalisationcode">
        <de>Finalisierungscode</de>
        <fr>Code de finalisation</fr>
        <it>Codice di finalizzazione</it>
        <rm>Code da finalisaziun</rm>
      </text>
      <text id="support">
        <de>Support</de>
        <fr>Support</fr>
        <it>Supporto</it>
        <rm>Support</rm>
      </text>
      <text id="contactaddress">
        <de>Kontaktadresse</de>
        <fr>Adresse de contact</fr>
        <it>Contatto</it>
        <rm>Adressa da contact</rm>
      </text>
      <text id="blankpage">
        <de>Diese Seite wurde bewusst leer gelassen.</de>
        <fr>Cette page a été intentionnellement laissée vide.</fr>
        <it>Questa pagina è stata lasciata volutamente vuota.</it>
        <rm>Questa pagina è vegnida laschada sapientivamain vida.</rm>
      </text>
      <text id="continuedbacklabel">
        <de>Fortsetzung auf nächster Seite</de>
        <fr>Suite à la page suivante</fr>
        <it>Continua sulla pagina seguente</it>
        <rm>Cuntinuaziun sin la proxima pagina</rm>
      </text>
      <text id="name">
        <de>Name</de>
        <fr>Nom</fr>
        <it>Nome</it>
        <rm>Num</rm>
      </text>
      <text id="accumulationtitle">
        <de>Codes der Kandidierenden</de>
        <fr>Codes des candidats</fr>
        <it>Codici dei candidati</it>
        <rm>Codes da las candidatas e dals candidats</rm>
      </text>
      <text id="accumulation1x">
        <de>&#171;1x&#187; = einmal genannt</de>
        <fr>&#171;1x&#187; = inscrit une fois</fr>
        <it>&#171;1x&#187; = votato una volta</it>
        <rm>&#171;1x&#187; = numnà ina giada</rm>
      </text>
      <text id="accumulation2x">
        <de>&#171;2x&#187; = zweitesmal genannt (kumuliert)</de>
        <fr>&#171;2x&#187; = inscrit une deuxième fois (cumul)</fr>
        <it>&#171;2x&#187; = votato una seconda volta (cumulato)</it>
        <rm>&#171;2x&#187; = numnà la segunda giada (cumulà)</rm>
      </text>
      <text id="accumulation3x">
        <de>&#171;3x&#187; = drittesmal genannt (kumuliert)</de>
        <fr>&#171;3x&#187; = inscrit une troisième fois (cumul)</fr>
        <it>&#171;3x&#187; = votato una terza volta (cumulato)</it>
        <rm>&#171;3x&#187; = numnà la terza giada (cumulà)</rm>
      </text>
    </root>
  </xsl:variable>

  <xsl:template name="translate">
    <xsl:param name="id" />
    <xsl:param name="language" select="languageofcorrespondance" />
    <xsl:value-of select="msxsl:node-set($translations)/root/text[@id=$id]/*[name()=$language]" />
  </xsl:template>
</xsl:stylesheet>