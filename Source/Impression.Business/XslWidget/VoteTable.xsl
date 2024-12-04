<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">


  <!-- Widget côté XSL pour le tableau des votations. -->

  <xsl:template match="votations">

    <xsl:param name="titre_num" />
    <xsl:param name="titre_codes" />
    <xsl:param name="titre_oui" />
    <xsl:param name="titre_non" />
    <xsl:param name="titre_blanc" />
    <xsl:param name="titre_initiative" />
    <xsl:param name="titre_contre_projet" />
    <xsl:param name="titre_blanc_initiative_contre_projet" />
    <xsl:param name="canton" />

    <xsl:apply-templates select="groupesVotations">
      <xsl:with-param name="titre_blanc" select="$titre_blanc"/>
      <xsl:with-param name="titre_codes" select="$titre_codes"/>
      <xsl:with-param name="titre_contre_projet" select="$titre_contre_projet"/>
      <xsl:with-param name="titre_initiative" select="$titre_initiative"/>
      <xsl:with-param name="titre_blanc_initiative_contre_projet" select="$titre_blanc_initiative_contre_projet"/>
      <xsl:with-param name="titre_non" select="$titre_non"/>
      <xsl:with-param name="titre_num" select="$titre_num"/>
      <xsl:with-param name="titre_oui" select="$titre_oui"/>
      <xsl:with-param name="canton" select="$canton" />
    </xsl:apply-templates>

  </xsl:template>

  <xsl:template match="groupesVotations">

    <xsl:param name="titre_num" />
    <xsl:param name="titre_codes" />
    <xsl:param name="titre_oui" />
    <xsl:param name="titre_non" />
    <xsl:param name="titre_blanc" />
    <xsl:param name="titre_initiative" />
    <xsl:param name="titre_contre_projet" />
    <xsl:param name="titre_blanc_initiative_contre_projet" />
    <xsl:param name="canton" />

    <xsl:for-each select="groupeVotation">
      <votations>
        <pagebreak>
          <xsl:value-of select="pagebreak" />
        </pagebreak>
        <votation type="title" display="codedeverification">
          <no>
            <xsl:value-of select="$titre_num" />
          </no>
          <objet>
            <xsl:choose>
              <xsl:when test="$canton = 'poste'">
                <xsl:value-of select="concat(votedescription/fr, ' / ', votedescription/de)" />
              </xsl:when>
              <xsl:when test="$canton = 'tg'">
                <xsl:value-of select="votedescription/de" />
              </xsl:when>
            </xsl:choose>
          </objet>
          <codedeverification>
            <xsl:value-of select="$titre_codes" />
          </codedeverification>
          <oui></oui>
          <non></non>
          <blanc></blanc>
          <initiative></initiative>
          <contreprojet></contreprojet>
          <initiativecontreprojet>
            <xsl:value-of select="initiativecontreprojet"/>
          </initiativecontreprojet>
        </votation>

        <votation type="title"  display="normal">
          <no></no>
          <objet></objet>
          <codedeverification></codedeverification>
          <oui>
            <xsl:value-of select="$titre_oui" />
          </oui>
          <non>
            <xsl:value-of select="$titre_non" />
          </non>
          <blanc>
            <xsl:value-of select="$titre_blanc" />
          </blanc>
          <initiative>
            <xsl:value-of select="$titre_initiative" />
          </initiative>
          <contreprojet>
            <xsl:value-of select="$titre_contre_projet" />
          </contreprojet>
          <initiativecontreprojet>
            <xsl:value-of select="initiativecontreprojet"/>
          </initiativecontreprojet>
          <blancinitiativecontreprojet>
            <xsl:value-of select="$titre_blanc_initiative_contre_projet"/>
          </blancinitiativecontreprojet>
        </votation>

        <xsl:apply-templates select="votation">
          <xsl:with-param name="canton" select="$canton" />
        </xsl:apply-templates>
      </votations>

    </xsl:for-each>

  </xsl:template>

  <xsl:template match="votation">

    <xsl:param name="canton" />

    <votation display="normal">

      <xsl:attribute name="grouped">
        <xsl:value-of select="grouped"/>
      </xsl:attribute>

      <no>
        <xsl:value-of select="no"/>
      </no>
      <objet>
        <xsl:choose>
          <xsl:when test="$canton = 'poste'">
            <xsl:apply-templates select="ballotquestion/fr" />
          </xsl:when>
          <xsl:when test="$canton = 'tg'">
            <xsl:apply-templates select="ballotquestion/de" />
          </xsl:when>
        </xsl:choose>
      </objet>

      <xsl:choose>
        <xsl:when test="$canton = 'poste'">
          <objetitalic>
            <xsl:apply-templates select="ballotquestion/de" />
          </objetitalic>
        </xsl:when>
      </xsl:choose>

      <codedeverification></codedeverification>
      <oui>
        <xsl:value-of select="oui"/>
      </oui>
      <non>
        <xsl:value-of select="non"/>
      </non>
      <blanc>
        <xsl:value-of select="blanc"/>
      </blanc>
      <initiative>
        <xsl:value-of select="initiative"/>
      </initiative>
      <contreprojet>
        <xsl:value-of select="contreprojet"/>
      </contreprojet>
    </votation>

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

</xsl:stylesheet>