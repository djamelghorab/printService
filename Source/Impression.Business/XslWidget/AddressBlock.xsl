<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="blocadresse">
    <xsl:param name="pp" select="'P.P.'"  />

    <blocadresse>
      <blocpppriority>
        <pp>
          <xsl:value-of select="$pp"/>
        </pp>
        <ppnpa>
          <xsl:value-of select="ppnpa" />
        </ppnpa>

        <imageallerpriority>
          <xsl:value-of select="imageallerpriority" />
        </imageallerpriority>

      </blocpppriority>
      <adresseadresse1>
        <xsl:value-of select="adresse1"/>
      </adresseadresse1>
      <adresseadresse2>
        <xsl:value-of select="adresse2"/>
      </adresseadresse2>
      <adresseadresse3>
        <xsl:value-of select="adresse3"/>
      </adresseadresse3>
      <adresseadresse4>
        <xsl:value-of select="adresse4"/>
      </adresseadresse4>
      <adresseadresse5>
        <xsl:value-of select="adresse5"/>
      </adresseadresse5>
      <adresseadresse6>
        <xsl:value-of select="adresse6"/>
      </adresseadresse6>
      <adresseadresse7>
        <xsl:value-of select="adresse7"/>
      </adresseadresse7>
      <imageDatamatrixFileOutgoingMail>
        <xsl:value-of select="imageDatamatrixFileOutgoingMail"/>
      </imageDatamatrixFileOutgoingMail>
    </blocadresse>
  </xsl:template>
</xsl:stylesheet>