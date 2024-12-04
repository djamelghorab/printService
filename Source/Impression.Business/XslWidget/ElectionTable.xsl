<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <!--
    Widget côté XSL pour le tableau des élections.
    -->

  <xsl:template match="elections">

    <xsl:param name="libelle_num" select="'N°'" />
    <xsl:param name="libelle_nom" select="'Nom / prénom – Name / Vorname'" />
    <xsl:param name="libelle_code" select="'Codes'" />
    <xsl:param name="libelle_code_1x" select="'1x'"/>
    <xsl:param name="libelle_code_2x" select="'2x'"/>
    <xsl:param name="libelle_code_3x" select="'3x'"/>
    <xsl:param name="afficher_liste_num" select="'true'" />
    <xsl:param name="libelle_num_blanc" select="$libelle_num" />
    <xsl:param name="libelle_nom_blanc" select="$libelle_nom" />
    <xsl:param name="afficher_liste_num_blanc" select="'false'" />
    <xsl:param name="instructions_cumul_titre" select="'Codes des candidats / Codes der Kandidierenden'" />
    <xsl:param name="instructions_cumul_1" select="'&#171;1x&#187; = inscrit une fois / einmal genannt'" />
    <xsl:param name="instructions_cumul_2" select="'&#171;2x&#187; = inscrit deux fois (cumul) / zweimal genannt (kumuliert)'" />
    <xsl:param name="instructions_cumul_3" select="'&#171;3x&#187; = inscrit trois fois (cumul) / dreimal genannt (kumuliert)'" />
    <xsl:param name="canton" />
    <xsl:param name="entete_avec_liste" select="'false'"/>

    <elections>
      <xsl:apply-templates select="electiondis">
        <xsl:with-param name="libelle_num" select="$libelle_num" />
        <xsl:with-param name="libelle_nom" select="$libelle_nom" />
        <xsl:with-param name="libelle_code" select="$libelle_code" />
        <xsl:with-param name="libelle_code_1x" select="$libelle_code_1x" />
        <xsl:with-param name="libelle_code_2x" select="$libelle_code_2x" />
        <xsl:with-param name="libelle_code_3x" select="$libelle_code_3x" />
        <xsl:with-param name="afficher_liste_num" select="$afficher_liste_num" />
        <xsl:with-param name="libelle_num_blanc" select="$libelle_num_blanc" />
        <xsl:with-param name="libelle_nom_blanc" select="$libelle_nom_blanc" />
        <xsl:with-param name="afficher_liste_num_blanc" select="$afficher_liste_num_blanc" />
        <xsl:with-param name="instructions_cumul_titre" select="$instructions_cumul_titre" />
        <xsl:with-param name="instructions_cumul_1" select="$instructions_cumul_1" />
        <xsl:with-param name="instructions_cumul_2" select="$instructions_cumul_2" />
        <xsl:with-param name="instructions_cumul_3" select="$instructions_cumul_3" />
        <xsl:with-param name="canton" select="$canton" />
        <xsl:with-param name="entete_avec_liste" select="$entete_avec_liste" />
      </xsl:apply-templates>
    </elections>

  </xsl:template>


  <xsl:template match="electiondis">

    <xsl:param name="libelle_num" />
    <xsl:param name="libelle_nom" />
    <xsl:param name="libelle_code" />
    <xsl:param name="libelle_code_1x" />
    <xsl:param name="libelle_code_2x" />
    <xsl:param name="libelle_code_3x" />
    <xsl:param name="afficher_liste_num" />
    <xsl:param name="libelle_num_blanc" />
    <xsl:param name="libelle_nom_blanc" />
    <xsl:param name="afficher_liste_num_blanc" />
    <xsl:param name="instructions_cumul_titre" />
    <xsl:param name="instructions_cumul_1" />
    <xsl:param name="instructions_cumul_2" />
    <xsl:param name="instructions_cumul_3" />
    <xsl:param name="canton" />
    <xsl:param name="entete_avec_liste" />

    <election>
      <electiondu>
        <xsl:choose>
          <xsl:when test="$canton = 'gr'">
            <xsl:value-of select="concat(electiondescription/de, ' / ', electiondescription/rm, ' / ', electiondescription/it)" />
          </xsl:when>
          <xsl:when test="$canton = 'poste'">
            <xsl:value-of select="concat(electiondescription/fr, ' - ', electiondescription/de, ' - ', ../../datescrutinddmmyyyy)" />
          </xsl:when>
          <xsl:when test="$canton = 'tg'">
            <xsl:value-of select="electiondescription/de" />
          </xsl:when>
        </xsl:choose>

      </electiondu>

      <xsl:variable name="party_centered" select="centeredtype = 'PartyCentered'" />

      <partycentered>
        <xsl:value-of select="$party_centered"/>
      </partycentered>

      <pagebreak>
        <xsl:value-of select="pagebreak"/>
      </pagebreak>

      <xsl:apply-templates select="liste">
        <xsl:sort select="sort" data-type="number" />
        <xsl:sort select="no" />
        <xsl:with-param name="libelle_num" select="$libelle_num" />
        <xsl:with-param name="libelle_nom" select="$libelle_nom" />
        <xsl:with-param name="libelle_code" select="$libelle_code" />
        <xsl:with-param name="libelle_code_1x" select="$libelle_code_1x" />
        <xsl:with-param name="libelle_code_2x" select="$libelle_code_2x" />
        <xsl:with-param name="libelle_code_3x" select="$libelle_code_3x" />
        <xsl:with-param name="afficher_liste_num" select="$afficher_liste_num" />
        <xsl:with-param name="libelle_num_blanc" select="$libelle_num_blanc" />
        <xsl:with-param name="libelle_nom_blanc" select="$libelle_nom_blanc" />
        <xsl:with-param name="afficher_liste_num_blanc" select="$afficher_liste_num_blanc" />
        <xsl:with-param name="party_centered" select="$party_centered" />
        <xsl:with-param name="canton" select="$canton" />
        <xsl:with-param name="entete_avec_liste" select="$entete_avec_liste" />
      </xsl:apply-templates>

      <xsl:if test="cumul &gt; 1">
        <instructionsCumul>
          <instructionstitre>
            <xsl:value-of select="$instructions_cumul_titre"/>
          </instructionstitre>
          <instructions1>
            <xsl:value-of select="$instructions_cumul_1"/>
          </instructions1>
          <instructions2>
            <xsl:value-of select="$instructions_cumul_2"/>
          </instructions2>
          <xsl:if test="cumul &gt; 2">
            <instructions3>
              <xsl:value-of select="$instructions_cumul_3"/>
            </instructions3>
          </xsl:if>
        </instructionsCumul>
      </xsl:if>

    </election>
  </xsl:template>


  <xsl:template match="liste">

    <xsl:param name="libelle_num" />
    <xsl:param name="libelle_nom" />
    <xsl:param name="libelle_code" />
    <xsl:param name="libelle_code_1x" />
    <xsl:param name="libelle_code_2x" />
    <xsl:param name="libelle_code_3x" />
    <xsl:param name="afficher_liste_num" />
    <xsl:param name="libelle_num_blanc" />
    <xsl:param name="libelle_nom_blanc" />
    <xsl:param name="afficher_liste_num_blanc" />
    <xsl:param name="party_centered" />
    <xsl:param name="canton" />
    <xsl:param name="entete_avec_liste" />

    <liste>
      <listeheader>

        <!-- Ligne contenant les libellés -->

        <xsl:variable name="no">
          <xsl:choose>
            <xsl:when test="$party_centered = 'true' and $entete_avec_liste = 'true'">
              <xsl:value-of select="''"/>
            </xsl:when>
            <xsl:when test="listempty = 'true'">
              <xsl:value-of select="$libelle_num_blanc"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="$libelle_num"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>

        <xsl:variable name="lastNameFirstName">
          <xsl:choose>
            <xsl:when test="$party_centered = 'true' and $entete_avec_liste = 'true'">
              <xsl:value-of select="''"/>
            </xsl:when>
            <xsl:when test="listempty = 'true'">
              <xsl:value-of select="$libelle_nom_blanc"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="$libelle_nom"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>

        <xsl:if test="$party_centered = 'true'">
          <no>
            <xsl:value-of select="$no"/>
          </no>
        </xsl:if>

        <lastNameFirstName>
          <xsl:value-of select="$lastNameFirstName"/>
        </lastNameFirstName>

        <xsl:if test="../cumul = 1">
          <code1>
            <xsl:value-of select="$libelle_code"/>
          </code1>
        </xsl:if>

        <xsl:if test="../cumul &gt; 1">
          <code1>
            <xsl:value-of select="$libelle_code_1x"/>
          </code1>
          <code2>
            <xsl:value-of select="$libelle_code_2x"/>
          </code2>
        </xsl:if>

        <xsl:if test="../cumul &gt; 2">
          <code3>
            <xsl:value-of select="$libelle_code_3x"/>
          </code3>
        </xsl:if>

      </listeheader>

      <listempty>
        <xsl:value-of select="listempty" />
      </listempty>

      <!-- Ligne contenant le nom de la liste -->

      <xsl:if test="$party_centered = 'false'">

        <no>
          <xsl:choose>
            <xsl:when test="listempty = 'true' and $afficher_liste_num_blanc = 'true'">
              <xsl:value-of select="no"/>
            </xsl:when>
            <xsl:when test="listempty = 'false' and $afficher_liste_num = 'true'">
              <xsl:value-of select="no"/>
            </xsl:when>
          </xsl:choose>
        </no>

        <lastNameFirstName>
          <xsl:choose>
            <xsl:when test="$canton = 'gr'">
              <normal>
                <xsl:value-of select="concat(listdescription/de, '&#10;', listdescription/rm, '&#10;', listdescription/it)" />
              </normal>
              <court>
                <xsl:value-of select="concat(listdescriptionshort/de, ' / ', listdescriptionshort/rm, ' / ', listdescriptionshort/it)" />
              </court>
            </xsl:when>
            <xsl:when test="$canton = 'poste'">
              <xsl:value-of select="concat(listdescription/fr, ' - ', listdescription/de)" />
            </xsl:when>
            <xsl:when test="$canton = 'tg'">
              <xsl:value-of select="listdescriptionshort/de" />
            </xsl:when>
          </xsl:choose>
        </lastNameFirstName>

        <xsl:if test="../cumul &gt;= 1">
          <code1>
            <xsl:value-of select="code1"/>
          </code1>
        </xsl:if>

        <xsl:if test="../cumul &gt; 1">
          <code2>
            <xsl:value-of select="code2"/>
          </code2>
        </xsl:if>

        <xsl:if test="../cumul &gt; 2">
          <code3>
            <xsl:value-of select="code3"/>
          </code3>
        </xsl:if>

      </xsl:if>

      <!-- Candidats -->

      <xsl:apply-templates select="candidat">
        <xsl:sort select="sort" />
        <xsl:sort select="no" />
        <xsl:with-param name="party_centered" select="$party_centered" />
        <xsl:with-param name="canton" select="$canton" />
      </xsl:apply-templates>
    </liste>

  </xsl:template>

  <xsl:template match="candidat">

    <xsl:param name="party_centered" />
    <xsl:param name="canton" />

    <candidat>
      <xsl:if test="$party_centered = 'false'">
        <no>
          <xsl:value-of select="no"/>
        </no>
      </xsl:if>

      <lastNameFirstName>
        <xsl:choose>
          <xsl:when test="lastNameFirstName != ''">
            <xsl:value-of select="lastNameFirstName"/>
          </xsl:when>
          <xsl:otherwise>
            <xsl:choose>
              <xsl:when test="$canton = 'gr'">
                <xsl:value-of select="candidatetext/de" />
              </xsl:when>
              <xsl:when test="$canton = 'poste'">
                <xsl:value-of select="concat(candidatetext/fr, ' - ', candidatetext/de)" />
              </xsl:when>
              <xsl:when test="$canton = 'tg'">
                <xsl:value-of select="candidatetext/de" />
              </xsl:when>
            </xsl:choose>
          </xsl:otherwise>
        </xsl:choose>
      </lastNameFirstName>

      <xsl:if test="../../cumul &gt;= 1">
        <code1>
          <xsl:value-of select="code1"/>
        </code1>
      </xsl:if>

      <xsl:if test="../../cumul &gt; 1">
        <code2>
          <xsl:value-of select="code2"/>
        </code2>
      </xsl:if>

      <xsl:if test="../../cumul &gt; 2">
        <code3>
          <xsl:value-of select="code3"/>
        </code3>
      </xsl:if>

    </candidat>

  </xsl:template>

</xsl:stylesheet>