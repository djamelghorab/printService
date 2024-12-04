<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <!-- 
    Composant utilisé pour afficher l'adresser aller.
    Aucune propriété font-* n'est spécifié ici.
    Ce sont les templates l'utilisant qui doivent spécifier ces propriétés
    sur un bloc p.ex..
    -->

  <xsl:template match="blocadresse">

    <xsl:param name="width" />
    <xsl:param name="dmc_width" select="'10mm'" />
    <!-- 
        Certains canton spécifie les largeurs des lignes d'adresse plus grande que
        la place à disposition dans les encarts des enveloppes.
        Cela a été fait pour éviter que les éventuelles longues lignes soient
        sur plusieurs lignes.
        Cependant le DMC doit être visible.
        Si besoins, la largeur du DMC peut être adaptée.
        -->
    <xsl:param name="left_dmc_width" select="$width" />
    <xsl:param name="dmc_bellow" select="'false'"  />

    <fo:block>
      <fo:table table-layout="fixed">
        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$width" />
          </xsl:attribute>
        </fo:table-column>
        <fo:table-column>
          <xsl:attribute name="column-width">
            <xsl:value-of select="$dmc_width" />
          </xsl:attribute>
        </fo:table-column>
        <fo:table-body start-indent="0pt"
                       end-indent="0pt">

          <fo:table-row>
            <fo:table-cell>
              <fo:block>

                <xsl:if test="$debug='true'">
                  <xsl:attribute name="background-color">pink</xsl:attribute>

                  <fo:block-container position="absolute"
                                      height="4mm"
                                      border="1px solid red">

                    <xsl:attribute name="width">
                      <xsl:value-of select="$width" />
                    </xsl:attribute>

                    <fo:block text-align="center"
                              font-weight="bold">
                      <xsl:value-of select="$width" />
                    </fo:block>
                  </fo:block-container>
                </xsl:if>

                <fo:block>
                  <xsl:apply-templates select="adresseadresse1"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="adresseadresse2"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="adresseadresse3"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="adresseadresse4"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="adresseadresse5"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="adresseadresse6"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="adresseadresse7" />
                </fo:block>
                <xsl:if test="$dmc_bellow='true'">
                  <fo:block-container>
                    <xsl:attribute name="height">
                      <xsl:value-of select="$dmc_width"/> +2mm
                    </xsl:attribute>
                    <fo:block>
                      <!-- Empty space -->
                    </fo:block>
                  </fo:block-container>
                </xsl:if>
              </fo:block>
            </fo:table-cell>

            <fo:table-cell display-align="after">

              <fo:block-container reference-orientation="0">

                <xsl:if test="$debug='true'">
                  <xsl:attribute name="background-color">tomato</xsl:attribute>
                </xsl:if>

                <fo:block margin-bottom="-2mm">
                  <xsl:attribute name="margin-left">
                    <xsl:value-of select="$width" /> - <xsl:value-of select="$left_dmc_width"/> - <xsl:value-of select="$dmc_width"/> -2mm
                  </xsl:attribute>

                  <xsl:if test="imageDatamatrixFileOutgoingMail != ''">
                    <fo:external-graphic src="{imageDatamatrixFileOutgoingMail}" border="2mm solid white">
                      <xsl:attribute name="content-width">
                        <xsl:value-of select="$dmc_width" />
                      </xsl:attribute>
                    </fo:external-graphic>
                  </xsl:if>
                </fo:block>

              </fo:block-container>
            </fo:table-cell>
          </fo:table-row>

        </fo:table-body>
      </fo:table>
    </fo:block>
  </xsl:template>

</xsl:stylesheet>