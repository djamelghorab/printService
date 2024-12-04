<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <!--
    Composant utilisé pour afficher les trois bloc contenant les codes.
    Les élements paramétrables sont :
    - La largeur des blocs
    - La largeur des images de flèches
    - Le police
    - La taille de la police
    - Si le titre est en gras ou non
    -->

  <xsl:template match="bloccodes">
    <xsl:param name="bloc_width_1" select="'72mm'" />
    <xsl:param name="bloc_width_2" select="'54mm'" />
    <xsl:param name="bloc_width_3" select="'54mm'" />
    <xsl:param name="arrow_width" select="'8mm'" />
    <xsl:param name="font_family" select="'Helvetica'" />
    <xsl:param name="font_size" select="'9pt'" />
    <xsl:param name="font_weight_title" select="'bold'" />
    <xsl:param name="show_redlabel" select="'false'" />
    <xsl:param name="arrow_image_content_height" select="'22mm'" />
    <xsl:param name="arrow_image_margin" select="'0mm'" />
    <xsl:param name="arrow_image_scaling_shoud_be_non_uniform" select="'true'" />
    <fo:table>
      <fo:table-column>
        <xsl:attribute name="column-width">
          <xsl:value-of select="$bloc_width_1" />
        </xsl:attribute>
      </fo:table-column>
      <fo:table-column>
        <xsl:attribute name="column-width">
          <xsl:value-of select="$arrow_width" />
        </xsl:attribute>
      </fo:table-column>
      <fo:table-column>
        <xsl:attribute name="column-width">
          <xsl:value-of select="$bloc_width_2" />
        </xsl:attribute>
      </fo:table-column>
      <fo:table-column>
        <xsl:attribute name="column-width">
          <xsl:value-of select="$arrow_width" />
        </xsl:attribute>
      </fo:table-column>
      <fo:table-column>
        <xsl:attribute name="column-width">
          <xsl:value-of select="$bloc_width_3" />
        </xsl:attribute>
      </fo:table-column>

      <fo:table-body>
        <fo:table-row>

          <xsl:call-template name="codeblock">
            <xsl:with-param name="libelle1" select="codedinitialisationlibelle1" />
            <xsl:with-param name="libelle2" select="codedinitialisationlibelle2" />
            <xsl:with-param name="image" select="imagecodedinitialisation" />
            <xsl:with-param name="value" select="codedinitialisation" />
            <xsl:with-param name="redlabel" select="anneedenaissancelibelle" />
            <xsl:with-param name="font_family" select="$font_family" />
            <xsl:with-param name="font_family_code" select="'Roboto Mono'" />
            <xsl:with-param name="font_size" select="$font_size" />
            <xsl:with-param name="font_size_code" select="'12pt'" />
            <xsl:with-param name="font_weight_title" select="$font_weight_title" />
            <xsl:with-param name="show_redlabel" select="$show_redlabel" />
          </xsl:call-template>

          <xsl:apply-templates select="imagearrow">
            <xsl:with-param name="arrow_width" select="$arrow_width" />
            <xsl:with-param name="arrow_image_content_height" select="$arrow_image_content_height" />
            <xsl:with-param name="arrow_image_margin" select="$arrow_image_margin" />
            <xsl:with-param name="arrow_image_scaling_shoud_be_non_uniform" select="$arrow_image_scaling_shoud_be_non_uniform" />
          </xsl:apply-templates>

          <xsl:call-template name="codeblock">
            <xsl:with-param name="libelle1" select="codedeconfirmationlibelle1" />
            <xsl:with-param name="libelle2" select="codedeconfirmationlibelle2" />
            <xsl:with-param name="image" select="imagedecodedeconfirmation" />
            <xsl:with-param name="value" select="codedeconfirmation" />
            <xsl:with-param name="font_family" select="$font_family" />
            <xsl:with-param name="font_family_code" select="'Roboto Mono'" />
            <xsl:with-param name="font_size" select="$font_size" />
            <xsl:with-param name="font_size_code" select="'12pt'" />
            <xsl:with-param name="font_weight_title" select="$font_weight_title" />
            <xsl:with-param name="show_redlabel" select="$show_redlabel" />
          </xsl:call-template>

          <xsl:apply-templates select="imagearrow">
            <xsl:with-param name="arrow_width" select="$arrow_width" />
            <xsl:with-param name="arrow_image_content_height" select="$arrow_image_content_height" />
            <xsl:with-param name="arrow_image_margin" select="$arrow_image_margin" />
            <xsl:with-param name="arrow_image_scaling_shoud_be_non_uniform" select="$arrow_image_scaling_shoud_be_non_uniform" />
          </xsl:apply-templates>

          <xsl:call-template name="codeblock">
            <xsl:with-param name="libelle1" select="codedefinalisationlibelle1" />
            <xsl:with-param name="libelle2" select="codedefinalisationlibelle2" />
            <xsl:with-param name="image" select="imagecodedefinalisation" />
            <xsl:with-param name="value" select="codedefinalisation" />
            <xsl:with-param name="font_family" select="$font_family" />
            <xsl:with-param name="font_family_code" select="$font_family" />
            <xsl:with-param name="font_size" select="$font_size" />
            <xsl:with-param name="font_size_code" select="'10pt'" />
            <xsl:with-param name="font_weight_title" select="$font_weight_title" />
            <xsl:with-param name="show_redlabel" select="$show_redlabel" />
          </xsl:call-template>

        </fo:table-row>
      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template name="codeblock">
    <xsl:param name="libelle1" />
    <xsl:param name="libelle2" />
    <xsl:param name="image" />
    <xsl:param name="value" />
    <xsl:param name="redlabel" />
    <xsl:param name="font_family" />
    <xsl:param name="font_family_code" />
    <xsl:param name="font_size" />
    <xsl:param name="font_size_code" />
    <xsl:param name="font_weight_title" />
    <xsl:param name="show_redlabel" />

    <fo:table-cell>
      <fo:block border="1px solid black"
                padding="1mm 1mm 1mm 1mm"
                margin="0mm 0mm 0mm 0mm">

        <xsl:attribute name="font-size">
          <xsl:value-of select="$font_size" />
        </xsl:attribute>

        <xsl:attribute name="font-family">
          <xsl:value-of select="$font_family" />
        </xsl:attribute>

        <xsl:if test="$libelle1 != ''">
          <fo:block-container height="20mm">
            <fo:block>
              <xsl:value-of select="$libelle1" />
            </fo:block>
          </fo:block-container>
        </xsl:if>

        <fo:block-container height="10mm">
          <fo:block linefeed-treatment="preserve"
                    font-weight="bold"
                    text-align="center"
                    padding="0mm 0mm 0mm 0mm">
            <xsl:attribute name="font-weight">
              <xsl:value-of select="$font_weight_title" />
            </xsl:attribute>
            <xsl:value-of select="$libelle2" />
          </fo:block>
        </fo:block-container>

        <fo:block-container height="12mm">
          <fo:block text-align="center">
            <fo:external-graphic src="{$image}"
                                 content-width="10mm"
                                 content-height="10mm"
                                 padding="0mm 0mm 2mm 0mm"
                                 scaling="non-uniform" />
          </fo:block>
        </fo:block-container>

        <fo:block-container height="5mm">
          <fo:block font-weight="bold"
                    text-align="center"
                    line-height="5mm">
            <xsl:attribute name="font-family">
              <xsl:value-of select="$font_family_code" />
            </xsl:attribute>
            <xsl:attribute name="font-size">
              <xsl:value-of select="$font_size_code" />
            </xsl:attribute>
            <fo:inline vertical-align="middle">
              <xsl:value-of select="$value" />
            </fo:inline>
          </fo:block>
        </fo:block-container>

        <!-- On affiche l'année de naissance uniquement pour la poste -->
        <xsl:if test="$show_redlabel = 'true'">

          <fo:block-container height="2mm">
            <fo:block font-size="8pt"
                      text-align="center"
                      color="red"
                      padding="0mm 0mm 0mm 0mm">
              <xsl:value-of select="$redlabel" />
            </fo:block>
          </fo:block-container>
        </xsl:if>

      </fo:block>
    </fo:table-cell>
  </xsl:template>

  <xsl:template match="imagearrow">

    <xsl:param name="arrow_width" />
    <xsl:param name="arrow_image_content_height" />
    <xsl:param name="arrow_image_margin" />
    <xsl:param name="arrow_image_scaling_shoud_be_non_uniform" />

    <fo:table-cell display-align="center">
      <fo:block text-align="center">
        <fo:external-graphic src="{.}">

          <xsl:attribute name="content-width">
            <xsl:value-of select="$arrow_width" />
          </xsl:attribute>

          <xsl:attribute name="content-height">
            <xsl:value-of select="$arrow_image_content_height" />
          </xsl:attribute>

          <xsl:attribute name="margin">
            <xsl:value-of select="$arrow_image_margin" />
          </xsl:attribute>

          <xsl:if test="$arrow_image_scaling_shoud_be_non_uniform = 'true'">
            <xsl:attribute name="scaling">
              <xsl:value-of select="'non-uniform'" />
            </xsl:attribute>
          </xsl:if>

        </fo:external-graphic>
      </fo:block>
    </fo:table-cell>
  </xsl:template>

</xsl:stylesheet>