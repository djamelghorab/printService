<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:template match="coverpage">

    <xsl:param name="firstpage" />
    <xsl:param name="lastpage" />
    <xsl:param name="breakbefore" />
    <xsl:param name="bannerdebut" />

    <fo:page-sequence master-reference="coverpage"
                      force-page-count="even">

      <xsl:if test="$firstpage='true'">
        <xsl:attribute name="initial-page-number">
          <xsl:value-of select="pagenumberstartat" />
        </xsl:attribute>
      </xsl:if>

      <fo:flow flow-name="xsl-region-body">

        <xsl:if test="$breakbefore='true'">

          <fo:block color="White">

            <xsl:value-of select="$breakbefore"/>

          </fo:block>
          <fo:block page-break-before="always"></fo:block>

        </xsl:if>

        <fo:block font-size="10pt">
          <fo:table table-layout="fixed"
                    width="100%"
                    margin-top="37mm"
                    border-spacing="4mm 4mm"
                    border-collapse="separate">
            <fo:table-column column-width="25%"/>
            <fo:table-column column-width="75%"/>
            <fo:table-body>

              <fo:table-row>
                <fo:table-cell number-columns-spanned="2">
                  <fo:block>

                    <xsl:apply-templates select="nomdufichierlibelle"/>

                  </fo:block>
                </fo:table-cell>
              </fo:table-row>

              <fo:table-row>
                <fo:table-cell number-columns-spanned="2"
                               padding-top="10mm"
                               padding-bottom="4mm"
                               height="21mm">
                  <fo:block font-size="18pt"
                            font-weight="bold">
                    <xsl:apply-templates select="nomdufichier"/>
                  </fo:block>
                </fo:table-cell>
              </fo:table-row>

              <xsl:if test="$bannerdebut='un'">
                <xsl:call-template name="coverpagerow">
                  <xsl:with-param name="libelle"  select="bannerdebutlibelle"/>
                  <xsl:with-param name="value" select="bannerdebut1" />
                </xsl:call-template>
              </xsl:if>

              <xsl:if test="$bannerdebut='deux'">
                <xsl:call-template name="coverpagerow">
                  <xsl:with-param name="libelle"  select="bannerdebutlibelle"/>
                  <xsl:with-param name="value" select="bannerdebut2" />
                </xsl:call-template>
              </xsl:if>

              <xsl:if test="$bannerdebut='fin'">
                <xsl:call-template name="coverpagerow">
                  <xsl:with-param name="libelle"  select="bannerfinlibelle"/>
                  <xsl:with-param name="value" select="bannerfin" />
                </xsl:call-template>
              </xsl:if>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="applicationlibelle"/>
                <xsl:with-param name="value" select="application" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="datedeproductionlibelle"/>
                <xsl:with-param name="value" select="datedeproduction" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="heuredeproductionlibelle"/>
                <xsl:with-param name="value" select="heuredeproduction" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="medialibelle"/>
                <xsl:with-param name="value" select="media" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="nombredecopielibelle"/>
                <xsl:with-param name="value" select="nombredecopie" />
              </xsl:call-template>

              <fo:table-row>
                <fo:table-cell>
                  <fo:block>

                    <xsl:apply-templates select="nombredecoteparpagelibelle" />

                  </fo:block>
                </fo:table-cell>
                <fo:table-cell>
                  <fo:block font-weight="bold">
                    <fo:page-number-citation ref-id="end"/>

                    - <xsl:apply-templates select="pagenumberstartat" />
                    - <xsl:apply-templates select="pagenumberbannerstart" />
                    - <xsl:apply-templates select="pagenumberbannerend" />

                  </fo:block>
                </fo:table-cell>
              </fo:table-row>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="typedimpressionlibelle"/>
                <xsl:with-param name="value" select="typedimpression" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="affranchissementlibelle"/>
                <xsl:with-param name="value" select="affranchissement" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="misesousplilibelle"/>
                <xsl:with-param name="value" select="misesouspli" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="commentairelibelle"/>
                <xsl:with-param name="value" select="commentaire" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="applicationkernlibelle"/>
                <xsl:with-param name="value" select="applicationkern" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="typedenveloppelibelle"/>
                <xsl:with-param name="value" select="typedenveloppe" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="traitementlibelle"/>
                <xsl:with-param name="value" select="traitement" />
              </xsl:call-template>

              <xsl:call-template name="coverpagerow">
                <xsl:with-param name="libelle"  select="jourdelivraisonlibelle"/>
                <xsl:with-param name="value" select="jourdelivraison" />
              </xsl:call-template>

            </fo:table-body>
          </fo:table>

          <xsl:if test="$lastpage='true'">

            <fo:block id="end"/>

          </xsl:if>

        </fo:block>

      </fo:flow>
    </fo:page-sequence>

  </xsl:template>

  <xsl:template name="coverpagerow">
    <xsl:param name="libelle" />
    <xsl:param name="value" />

    <fo:table-row>
      <fo:table-cell>
        <fo:block >

          <xsl:value-of select="$libelle" />

        </fo:block>
      </fo:table-cell>
      <fo:table-cell>
        <fo:block font-weight="bold">

          <xsl:value-of select="$value" />

        </fo:block>
      </fo:table-cell>
    </fo:table-row>

  </xsl:template>

</xsl:stylesheet>