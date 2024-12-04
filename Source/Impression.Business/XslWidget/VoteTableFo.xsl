<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript">

  <!-- 
    Composant utilisé pour afficher un tableau de votation avec ou sans intitulé.
    Les élements paramétrables sont :
    - Tailles des colonnes (num, libellé, oui, non, blanc, initiative, contre-projet)
    - Affichage des libellés ou non (en cas de désactivation la taille de la colonne libellé
    n'est pas utilisée)
    - Taille de la police
    - Type de police
    - Numéro d'objet en gras ou non
    -->

  <!--
    Cette variable permet de s'assurer qu'un certain nombre de votation d'un tableau de votations
    puisse tenir sur la même page sans avoir de retours à la ligne.
    Si ce nombre de peux tenir sur la même page, le retour à a ligne sera mise au début du groupe.
    Attention car ce nombre contient également les 2 "votations" faisant office de titre.
    -->
  <xsl:variable name="nb_minimum_objets_votation_groupes_meme_page" select="'3'" />

  <xsl:template match="votations">
    <xsl:param name="show_libelle" select="'true'" />
    <xsl:param name="show_libelle_title_before_header" select="'false'" />
    <xsl:param name="show_libelle_title" select="'true'" />
    <xsl:param name="col_num_width" select="'9mm'" />
    <xsl:param name="col_libelle_width" select="'auto'" />
    <xsl:param name="col_oui_width" select="'14mm'" />
    <xsl:param name="col_non_width" select="'14mm'" />
    <xsl:param name="col_blanc_width" select="'14mm'" />
    <xsl:param name="col_initiative_width" select="'18mm'" />
    <xsl:param name="col_contre_projet_width" select="'23mm'" />
    <xsl:param name="font_size" select="'9pt'" />
    <xsl:param name="font_family" select="'Helvetica'" />
    <xsl:param name="text_align" select="'center'" />
    <xsl:param name="text_num_weight" select="'bold'" />

    <fo:block linefeed-treatment="preserve"
              span="all"
              margin-bottom="5mm">

      <xsl:attribute name="font-size">
        <xsl:value-of select="$font_size" />
      </xsl:attribute>

      <xsl:attribute name="font-family">
        <xsl:value-of select="$font_family" />
      </xsl:attribute>

      <fo:table>

        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$col_num_width" />
          </xsl:attribute>
        </fo:table-column>

        <!-- Affichage de la colonne du libelle optionnel -->
        <xsl:if test="$show_libelle = 'true'">
          <fo:table-column>
            <xsl:attribute name="column-width">
              <xsl:value-of select="$col_libelle_width" />
            </xsl:attribute>
          </fo:table-column>
        </xsl:if>

        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$col_oui_width" />
          </xsl:attribute>
        </fo:table-column>

        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$col_non_width" />
          </xsl:attribute>
        </fo:table-column>

        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$col_blanc_width" />
          </xsl:attribute>
        </fo:table-column>

        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$col_initiative_width" />
          </xsl:attribute>
        </fo:table-column>

        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$col_contre_projet_width" />
          </xsl:attribute>
        </fo:table-column>

        <fo:table-body>
          <xsl:apply-templates select="votation">
            <xsl:with-param name="show_libelle" select="$show_libelle" />
            <xsl:with-param name="show_libelle_title_before_header" select="$show_libelle_title_before_header" />
            <xsl:with-param name="show_libelle_title" select="$show_libelle_title" />
            <xsl:with-param name="text_align" select="$text_align" />
            <xsl:with-param name="text_num_weight" select="$text_num_weight" />
          </xsl:apply-templates>
        </fo:table-body>
      </fo:table>

    </fo:block>

    <fo:block>
      <xsl:if test="pagebreak = 'true'">
        <xsl:attribute name="page-break-after">always</xsl:attribute>
      </xsl:if>
    </fo:block>

  </xsl:template>

  <xsl:template match="votation">

    <xsl:param name="show_libelle"/>
    <xsl:param name="show_libelle_title_before_header"/>
    <xsl:param name="show_libelle_title"/>
    <xsl:param name="text_align"/>
    <xsl:param name="text_num_weight"/>

    <xsl:if test="@type = 'title'
            and @display = 'codedeverification'
            and $show_libelle_title_before_header = 'true'">

      <fo:table-row keep-with-next.within-page="always">

        <fo:table-cell keep-together.within-page="always">

          <xsl:attribute name="number-columns-spanned">
            <xsl:choose>
              <xsl:when test="$show_libelle = 'true'">
                <xsl:value-of select="7" />
              </xsl:when>
              <xsl:otherwise>
                <xsl:value-of select="6" />
              </xsl:otherwise>
            </xsl:choose>
          </xsl:attribute>

          <fo:block font-size="12pt"
                    font-weight="bold"
                    padding-top="1mm"
                    padding-bottom="1mm">
            <xsl:value-of select="objet" />
          </fo:block>

        </fo:table-cell>

      </fo:table-row>
    </xsl:if>

    <fo:table-row>

      <xsl:if test="position() &lt; $nb_minimum_objets_votation_groupes_meme_page">
        <xsl:attribute name="keep-with-next.within-page">always</xsl:attribute>
      </xsl:if>

      <xsl:if test="@type='title'">
        <xsl:attribute name="background-color">lightgrey</xsl:attribute>
      </xsl:if>

      <!-- num -->

      <fo:table-cell border-bottom="1px solid black"
                     keep-together.within-page="always">

        <xsl:if test="@type='title' and $show_libelle_title = 'false'">
          <xsl:attribute name="number-columns-spanned">2</xsl:attribute>
        </xsl:if>

        <xsl:if test="@type='title' and @display='codedeverification'">
          <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
        </xsl:if>

        <xsl:if test="@type='title' and @display!='codedeverification'">
          <xsl:attribute name="border-bottom">1px</xsl:attribute>
        </xsl:if>

        <xsl:if test="@grouped='true'">
          <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
        </xsl:if>

        <fo:block padding-top="2mm"
                  padding-bottom="2mm"
                  margin-left="1mm">

          <xsl:choose>
            <xsl:when test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:when>
            <xsl:otherwise>
              <xsl:attribute name="font-weight">
                <xsl:value-of select="$text_num_weight" />
              </xsl:attribute>
            </xsl:otherwise>
          </xsl:choose>

          <xsl:if test="@type='title' and @display='codedeverification'">
            <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
          </xsl:if>

          <xsl:if test="@type='title' and @display!='codedeverification'">
            <xsl:attribute name="padding-top">0mm</xsl:attribute>
          </xsl:if>

          <xsl:apply-templates select="no"/>

        </fo:block>
      </fo:table-cell>

      <!-- objet / objetde -->
      <xsl:if test="$show_libelle = 'true'">

        <xsl:choose>
          <xsl:when test="@type='title'">
            <xsl:if test="$show_libelle_title = 'true'">

              <fo:table-cell border-bottom="1px solid black"
                             keep-together.within-page="always">

                <xsl:if test="@display='codedeverification'">
                  <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
                </xsl:if>

                <xsl:if test="@display!='codedeverification'">
                  <xsl:attribute name="border-bottom">1px</xsl:attribute>
                </xsl:if>

                <xsl:if test="@grouped='true'">
                  <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
                </xsl:if>

                <fo:block padding-top="2mm"
                          padding-bottom="2mm"
                          margin-right="2mm"
                          font-weight="bold">

                  <xsl:if test="@type='title' and @display='codedeverification'">
                    <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
                  </xsl:if>

                  <xsl:if test="@type='title' and @display!='codedeverification'">
                    <xsl:attribute name="padding-top">0mm</xsl:attribute>
                  </xsl:if>

                  <xsl:apply-templates select="objet"/>

                  <fo:block font-style="italic"
                            padding-top="2mm">
                    <xsl:if test="objetitalic">
                      <xsl:apply-templates select="objetitalic"/>
                    </xsl:if>
                  </fo:block>

                </fo:block>
              </fo:table-cell>

            </xsl:if>

          </xsl:when>
          <xsl:otherwise>

            <fo:table-cell border-bottom="1px solid black"
                           keep-together.within-page="always">

              <xsl:if test="@grouped='true'">
                <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
              </xsl:if>

              <fo:block padding-top="2mm"
                        padding-bottom="2mm"
                        margin-right="2mm">

                <xsl:if test="@type='title' and @display='codedeverification'">
                  <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
                </xsl:if>

                <xsl:if test="@type='title' and @display!='codedeverification'">
                  <xsl:attribute name="padding-top">0mm</xsl:attribute>
                </xsl:if>

                <xsl:apply-templates select="objet"/>

                <fo:block font-style="italic"
                  padding-top="2mm">
                  <xsl:if test="objetitalic">
                    <xsl:apply-templates select="objetitalic"/>
                  </xsl:if>
                </fo:block>

              </fo:block>
            </fo:table-cell>

          </xsl:otherwise>
        </xsl:choose>

      </xsl:if>

      <xsl:if test="@display='codedeverification' and initiativecontreprojet='false'">

        <!-- colspan 3 : code de vérification -->

        <fo:table-cell border-bottom="1px solid black"
                       number-columns-spanned="3"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="0mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:apply-templates select="codedeverification"/>
          </fo:block>
        </fo:table-cell>

        <!-- colspan 2 : empty -->

        <fo:table-cell border-bottom="1px solid black"
                       number-columns-spanned="2"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="0mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

          </fo:block>
        </fo:table-cell>

      </xsl:if>

      <xsl:if test="@display='codedeverification' and initiativecontreprojet='true'">

        <!-- colspan 5 : code de vérification -->

        <fo:table-cell border-bottom="1px solid black"
                       number-columns-spanned="5"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="0mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:apply-templates select="codedeverification"/>
          </fo:block>
        </fo:table-cell>

      </xsl:if>

      <xsl:if test="@display='normal'">

        <!-- oui -->

        <fo:table-cell border-bottom="1px solid black"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px</xsl:attribute>
          </xsl:if>

          <xsl:if test="@grouped='true'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="2mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:apply-templates select="oui"/>
          </fo:block>
        </fo:table-cell>

        <!-- non -->

        <fo:table-cell border-bottom="1px solid black"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px</xsl:attribute>
          </xsl:if>

          <xsl:if test="@grouped='true'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="2mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:apply-templates select="non"/>
          </fo:block>
        </fo:table-cell>

        <!-- blanc -->

        <fo:table-cell border-bottom="1px solid black"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px</xsl:attribute>
          </xsl:if>

          <xsl:if test="@grouped='true'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="2mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:apply-templates select="blanc"/>
          </fo:block>
        </fo:table-cell>

        <!-- initiative -->

        <fo:table-cell border-bottom="1px solid black"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px</xsl:attribute>
          </xsl:if>

          <xsl:if test="@grouped='true'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="2mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and initiativecontreprojet='true'">
              <xsl:apply-templates select="initiative"/>
            </xsl:if>

            <xsl:if test="not(@type)">
              <xsl:apply-templates select="initiative"/>
            </xsl:if>

          </fo:block>
        </fo:table-cell>

        <!-- contreprojet -->

        <fo:table-cell border-bottom="1px solid black"
                       keep-together.within-page="always">

          <xsl:if test="@type='title'">
            <xsl:attribute name="border-bottom">1px</xsl:attribute>
          </xsl:if>

          <xsl:if test="@grouped='true'">
            <xsl:attribute name="border-bottom">1px solid lightgrey</xsl:attribute>
          </xsl:if>

          <fo:block padding-top="2mm"
                    padding-bottom="2mm">

            <xsl:attribute name="text-align">
              <xsl:value-of select="$text_align" />
            </xsl:attribute>

            <xsl:if test="@type='title'">
              <xsl:attribute name="font-weight">bold</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display='codedeverification'">
              <xsl:attribute name="padding-bottom">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and @display!='codedeverification'">
              <xsl:attribute name="padding-top">0mm</xsl:attribute>
            </xsl:if>

            <xsl:if test="@type='title' and initiativecontreprojet='true'">
              <xsl:apply-templates select="contreprojet"/>
            </xsl:if>

            <xsl:if test="not(@type)">
              <xsl:apply-templates select="contreprojet"/>
            </xsl:if>
          </fo:block>
        </fo:table-cell>

      </xsl:if>

    </fo:table-row>
  </xsl:template>

  <xsl:template match="b">
    <fo:inline font-weight="bold">
      <xsl:apply-templates />
    </fo:inline>
  </xsl:template>

</xsl:stylesheet>