<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript">

  <!-- Composant utilisé pour afficher un tableau des élections (Party-Centered ou Candidat-Centered). -->

  <xsl:template match="elections">

    <xsl:param name="col_num_width" select="'13mm'" />
    <xsl:param name="col_code_solo_width" select="'20mm'" />
    <xsl:param name="col_1x_2x_width" select="'15mm'" />
    <xsl:param name="col_1x_2x_3x_width" select="'10mm'" />
    <xsl:param name="font_size" select="'9pt'" />
    <xsl:param name="cumul_debut" select="'false'" />
    <xsl:param name="entete_avec_liste" select="'false'" />

    <xsl:apply-templates select="election">
      <xsl:with-param name="col_num_width" select="$col_num_width" />
      <xsl:with-param name="col_code_solo_width" select="$col_code_solo_width" />
      <xsl:with-param name="col_1x_2x_width" select="$col_1x_2x_width" />
      <xsl:with-param name="col_1x_2x_3x_width" select="$col_1x_2x_3x_width" />
      <xsl:with-param name="font_size" select="$font_size" />
      <xsl:with-param name="cumul_debut" select="$cumul_debut" />
      <xsl:with-param name="entete_avec_liste" select="$entete_avec_liste" />
    </xsl:apply-templates>

  </xsl:template>

  <xsl:template match="election">

    <xsl:param name="col_num_width" />
    <xsl:param name="col_code_solo_width" />
    <xsl:param name="col_1x_2x_width" />
    <xsl:param name="col_1x_2x_3x_width" />
    <xsl:param name="font_size" />
    <xsl:param name="cumul_debut" />
    <xsl:param name="entete_avec_liste" />

    <fo:block font-size="12pt"
              font-weight="bold"
              span="all"
              padding-top="1mm"
              padding-bottom="1mm">

      <xsl:apply-templates select="electiondu"/>

    </fo:block>

    <xsl:variable name="party_centered" select="partycentered = 'true'" />

    <xsl:if test="instructionsCumul and $cumul_debut='true'">
      <xsl:apply-templates select="instructionsCumul">
        <xsl:with-param name="font_size" select="$font_size" />
      </xsl:apply-templates>
    </xsl:if>

    <xsl:variable name="col_code_width">
      <xsl:choose>
        <xsl:when test="liste/listeheader/code3">
          <xsl:value-of select="$col_1x_2x_3x_width" />
        </xsl:when>

        <xsl:when test="liste/listeheader/code2">
          <xsl:value-of select="$col_1x_2x_width" />
        </xsl:when>

        <xsl:when test="liste/listeheader/code1">
          <xsl:value-of select="$col_code_solo_width" />
        </xsl:when>
      </xsl:choose>
    </xsl:variable>

    <xsl:apply-templates select="liste">
      <xsl:with-param name="col_num_width" select="$col_num_width" />
      <xsl:with-param name="col_code_width" select="$col_code_width" />
      <xsl:with-param name="font_size" select="$font_size" />
      <xsl:with-param name="entete_avec_liste" select="$entete_avec_liste" />
      <xsl:with-param name="party_centered" select="$party_centered" />
    </xsl:apply-templates>

    <xsl:if test="instructionsCumul and $cumul_debut='false'">
      <xsl:apply-templates select="instructionsCumul">
        <xsl:with-param name="font_size" select="$font_size" />
      </xsl:apply-templates>
    </xsl:if>

    <fo:block span="all"
              padding-top="5mm">

      <xsl:if test="pagebreak = 'true'">
        <xsl:attribute name="page-break-after">always</xsl:attribute>
      </xsl:if>

    </fo:block>

  </xsl:template>

  <xsl:template match="liste">

    <xsl:param name="col_num_width" />
    <xsl:param name="col_code_width" />
    <xsl:param name="font_size" />
    <xsl:param name="entete_avec_liste" />
    <xsl:param name="party_centered" />

    <fo:block font-size="9pt"
              margin-bottom="3mm">

      <xsl:attribute name="font-size">
        <xsl:value-of select="$font_size" />
      </xsl:attribute>

      <fo:table table-layout="fixed"
                border-top="0.2mm solid black"
                border-bottom="0.2mm solid black"
                keep-together="always">

        <xsl:if test="listeheader/no">
          <fo:table-column>
            <xsl:attribute name="column-width">
              <xsl:value-of select="$col_num_width" />
            </xsl:attribute>
          </fo:table-column>
        </xsl:if>

        <fo:table-column column-width="auto"/>

        <xsl:if test="listeheader/code1">
          <fo:table-column column-width="{$col_code_width}"/>
        </xsl:if>

        <xsl:if test="listeheader/code2">
          <fo:table-column column-width="{$col_code_width}"/>
        </xsl:if>

        <xsl:if test="listeheader/code3">
          <fo:table-column column-width="{$col_code_width}"/>
        </xsl:if>

        <fo:table-header>
          <fo:table-row background-color="rgb(192,192,192)">

            <xsl:choose>
              <xsl:when test="$entete_avec_liste = 'true' and $party_centered = 'true'">

                <xsl:call-template name="ligneliste" >
                  <xsl:with-param name="border_top_black" select="'true'"/>
                  <xsl:with-param name="bold" select="'true'"/>
                </xsl:call-template>

              </xsl:when>
              <xsl:otherwise>

                <xsl:apply-templates select="listeheader" />

              </xsl:otherwise>
            </xsl:choose>

          </fo:table-row>
        </fo:table-header>
        <fo:table-body>
          <fo:table-row>

            <xsl:choose>
              <xsl:when test="$entete_avec_liste = 'true' and $party_centered = 'true'">

                <xsl:apply-templates select="listeheader">
                  <xsl:with-param name="border_top_black" select="'false'" />
                </xsl:apply-templates>

              </xsl:when>
              <xsl:otherwise>

                <xsl:call-template name="ligneliste">
                  <xsl:with-param name="bold" select="'true'"/>
                </xsl:call-template>

              </xsl:otherwise>
            </xsl:choose>

          </fo:table-row>

          <xsl:apply-templates select="candidat"/>
        </fo:table-body>

      </fo:table>

    </fo:block>
  </xsl:template>

  <xsl:template match="listeheader">

    <xsl:param name="border_top_black" select="'true'" />

    <xsl:call-template name="ligneliste">
      <xsl:with-param name="border_top_black" select="$border_top_black"/>
      <xsl:with-param name="bold" select="'true'"/>
    </xsl:call-template>

  </xsl:template>

  <xsl:template match="candidat">

    <fo:table-row>
      <xsl:call-template name="ligneliste">
        <xsl:with-param name="border_top_grey" select="'true'"/>
      </xsl:call-template>
    </fo:table-row>

  </xsl:template>

  <xsl:template name="ligneliste">

    <xsl:param name="bold" select="'false'" />
    <xsl:param name="border_top_black" select="'false'" />
    <xsl:param name="border_top_grey" select="'false'" />

    <xsl:if test="no">

      <xsl:call-template name="celluleLigneListe">
        <xsl:with-param name="contenu" select="no" />
        <xsl:with-param name="bold" select="$bold" />
        <xsl:with-param name="border_top_black" select="$border_top_black" />
        <xsl:with-param name="border_top_grey" select="$border_top_grey" />
      </xsl:call-template>

    </xsl:if>

    <xsl:call-template name="celluleLigneListe">
      <xsl:with-param name="contenu" select="lastNameFirstName" />
      <xsl:with-param name="bold" select="$bold" />
      <xsl:with-param name="border_top_black" select="$border_top_black" />
      <xsl:with-param name="border_top_grey" select="$border_top_grey" />
    </xsl:call-template>

    <xsl:call-template name="celluleLigneListe">
      <xsl:with-param name="contenu" select="code1" />
      <xsl:with-param name="text_align" select="'center'" />
      <xsl:with-param name="bold" select="$bold" />
      <xsl:with-param name="border_top_black" select="$border_top_black" />
      <xsl:with-param name="border_top_grey" select="$border_top_grey" />
    </xsl:call-template>

    <xsl:if test="code2">
      <xsl:call-template name="celluleLigneListe">
        <xsl:with-param name="contenu" select="code2" />
        <xsl:with-param name="text_align" select="'center'" />
        <xsl:with-param name="bold" select="$bold" />
        <xsl:with-param name="border_top_black" select="$border_top_black" />
        <xsl:with-param name="border_top_grey" select="$border_top_grey" />
      </xsl:call-template>
    </xsl:if>

    <xsl:if test="code3">
      <xsl:call-template name="celluleLigneListe">
        <xsl:with-param name="contenu" select="code3" />
        <xsl:with-param name="text_align" select="'center'" />
        <xsl:with-param name="bold" select="$bold" />
        <xsl:with-param name="border_top_black" select="$border_top_black" />
        <xsl:with-param name="border_top_grey" select="$border_top_grey" />
      </xsl:call-template>
    </xsl:if>

  </xsl:template>

  <xsl:template match="instructionsCumul">

    <xsl:param name="font_size" />

    <fo:block keep-with-previous="always"
              padding-bottom="3mm">

      <fo:block keep-together="always"
                wrap-option="wrap">

        <xsl:attribute name="font-size">
          <xsl:value-of select="$font_size" />
        </xsl:attribute>

        <fo:block font-weight="bold"
                  keep-together="auto">
          <xsl:apply-templates select="instructionstitre"/>
        </fo:block>

        <fo:block keep-together="auto">
          <xsl:apply-templates select="instructions1"/>
        </fo:block>

        <fo:block keep-together="auto">
          <xsl:apply-templates select="instructions2"/>
        </fo:block>

        <xsl:if test="instructions3">
          <fo:block keep-together="auto">
            <xsl:apply-templates select="instructions3"/>
          </fo:block>
        </xsl:if>
      </fo:block>

    </fo:block>

  </xsl:template>

  <xsl:template name="celluleLigneListe">

    <xsl:param name="contenu" />
    <xsl:param name="bold" select="'false'"/>
    <xsl:param name="text_align" select="'left'"/>
    <xsl:param name="border_top_black" select="'false'" />
    <xsl:param name="border_top_grey" select="'false'" />

    <fo:table-cell border-left="0.2mm solid black"
                   border-right="0.2mm solid black">

      <xsl:if test="$border_top_black = 'true'">
        <xsl:attribute name="border-top">0.2mm solid black</xsl:attribute>
      </xsl:if>

      <xsl:if test="$border_top_grey = 'true'">
        <xsl:attribute name="border-top">0.2mm solid rgb(192,192,192)</xsl:attribute>
      </xsl:if>

      <fo:block margin="0mm 2mm 0mm 2mm"
                keep-together="auto"
                wrap-option="wrap">

        <xsl:attribute name="text-align">
          <xsl:value-of select="$text_align" />
        </xsl:attribute>

        <xsl:if test="$bold = 'true'">
          <xsl:attribute name="font-weight">bold</xsl:attribute>
        </xsl:if>

        <xsl:value-of select="$contenu"/>

      </fo:block>

    </fo:table-cell>

  </xsl:template>

</xsl:stylesheet>