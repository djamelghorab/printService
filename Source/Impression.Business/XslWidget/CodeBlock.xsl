<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="bloccodes">

    <xsl:param name="codedinitialisationlibelle1" />
    <xsl:param name="codedinitialisationlibelle2" />
    <xsl:param name="imagecodedinitialisation" />
    <xsl:param name="codedinitialisation" />
    <xsl:param name="anneedenaissancelibelle" />
    <xsl:param name="anneedenaissance" />

    <xsl:param name="codedeconfirmationlibelle1" />
    <xsl:param name="codedeconfirmationlibelle2" />
    <xsl:param name="imagedecodedeconfirmation" />
    <xsl:param name="codedeconfirmation" />

    <xsl:param name="codedefinalisationlibelle1" />
    <xsl:param name="codedefinalisationlibelle2" />
    <xsl:param name="imagecodedefinalisation" />
    <xsl:param name="codedefinalisation" />

    <xsl:param name="imagearrow" />

    <bloccodes>

      <xsl:if test="$codedinitialisationlibelle1 != ''">
        <codedinitialisationlibelle1>
          <xsl:value-of select="$codedinitialisationlibelle1" />
        </codedinitialisationlibelle1>
      </xsl:if>

      <codedinitialisationlibelle2>
        <xsl:value-of select="$codedinitialisationlibelle2" />
      </codedinitialisationlibelle2>

      <imagecodedinitialisation>
        <xsl:value-of select="$imagecodedinitialisation" />
      </imagecodedinitialisation>

      <codedinitialisation>
        <xsl:value-of select="$codedinitialisation" />
      </codedinitialisation>

      <xsl:if test="$anneedenaissancelibelle != ''">
        <anneedenaissancelibelle>
          <xsl:value-of select="concat($anneedenaissancelibelle, ' ', $anneedenaissance)" />
        </anneedenaissancelibelle>
      </xsl:if>

      <xsl:if test="$codedeconfirmationlibelle1 != ''">
        <codedeconfirmationlibelle1>
          <xsl:value-of select="$codedeconfirmationlibelle1" />
        </codedeconfirmationlibelle1>
      </xsl:if>

      <codedeconfirmationlibelle2>
        <xsl:value-of select="$codedeconfirmationlibelle2" />
      </codedeconfirmationlibelle2>

      <imagedecodedeconfirmation>
        <xsl:value-of select="$imagedecodedeconfirmation" />
      </imagedecodedeconfirmation>

      <codedeconfirmation>
        <xsl:value-of select="$codedeconfirmation" />
      </codedeconfirmation>

      <xsl:if test="$codedefinalisationlibelle1 != ''">
        <codedefinalisationlibelle1>
          <xsl:value-of select="$codedefinalisationlibelle1" />
        </codedefinalisationlibelle1>
      </xsl:if>

      <codedefinalisationlibelle2>
        <xsl:value-of select="$codedefinalisationlibelle2" />
      </codedefinalisationlibelle2>

      <imagecodedefinalisation>
        <xsl:value-of select="$imagecodedefinalisation" />
      </imagecodedefinalisation>

      <codedefinalisation>
        <xsl:value-of select="$codedefinalisation" />
      </codedefinalisation>

      <imagearrow>
        <xsl:value-of select="$imagearrow"/>
      </imagearrow>

    </bloccodes>
  </xsl:template>
</xsl:stylesheet>