<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript">

  <xsl:import href="res://AddressBlockFo.xsl" />
  <xsl:import href="res://BlankPageFo.xsl" />
  <xsl:import href="res://CodeBlocksFo.xsl" />
  <xsl:import href="res://ContactInfoFo.xsl" />
  <xsl:import href="res://CoverPageFo.xsl" />
  <xsl:import href="res://DebugColorsFo.xsl" />
  <xsl:import href="res://ElectionsFo.xsl" />
  <xsl:import href="res://IndexRecordFo.xsl" />
  <xsl:import href="res://RemainingPageHeaderFo.xsl" />
  <xsl:import href="res://VotesFo.xsl" />
  <xsl:import href="res://WebsiteInfoFo.xsl" />

  <!-- Global variables -->

  <xsl:variable name="debug" select="/documents/@debug" />
  <xsl:variable name="show_debug_colors">true</xsl:variable>

  <xsl:variable name="global_margin_left">17mm</xsl:variable>
  <xsl:variable name="global_margin_right">17mm</xsl:variable>
  <xsl:variable name="global_margin_top">7mm</xsl:variable>
  <xsl:variable name="global_margin_bottom">7mm</xsl:variable>

  <xsl:variable name="global_page_height">297mm</xsl:variable>
  <xsl:variable name="global_page_width">210mm</xsl:variable>

  <xsl:variable name="color_light_blue">#dce6f2</xsl:variable>
  <xsl:variable name="color_yellow">#ffcc00</xsl:variable>

  <!-- Attribute sets -->

  <xsl:attribute-set name="page.format">
    <xsl:attribute name="page-height">
      <xsl:value-of select="$global_page_height"/>
    </xsl:attribute>
    <xsl:attribute name="page-width">
      <xsl:value-of select="$global_page_width"/>
    </xsl:attribute>
  </xsl:attribute-set>

  <xsl:attribute-set name="global.page.style">
    <xsl:attribute name="font-family">Arial</xsl:attribute>
    <xsl:attribute name="font-size">10pt</xsl:attribute>
    <xsl:attribute name="font-selection-strategy">character-by-character</xsl:attribute>
  </xsl:attribute-set>

  <!-- Templates -->

  <!-- Match documents -->
  <xsl:template match="documents">
    <fo:root xmlns:fo="http://www.w3.org/1999/XSL/Format"
             xsl:use-attribute-sets="global.page.style">
      <fo:layout-master-set>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="coverpage"
                               margin-left="17mm"
                               margin-right="17mm"
                               margin-top="0mm"
                               margin-bottom="0mm">
          <xsl:call-template name="pssetpagedevice" />
          <fo:region-body />
        </fo:simple-page-master>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="firstpage">
          <xsl:call-template name="pssetpagedevice" />

          <fo:region-body xsl:use-attribute-sets="debug.color.pink">
            <xsl:attribute name="margin-left">
              <xsl:value-of select="$global_margin_left"/>
            </xsl:attribute>
            <xsl:attribute name="margin-right">
              <xsl:value-of select="$global_margin_right"/>
            </xsl:attribute>
            <xsl:attribute name="margin-top">
              <xsl:value-of select="'10mm'"/>
            </xsl:attribute>
            <xsl:attribute name="margin-bottom">
              <xsl:value-of select="$global_margin_bottom"/>
            </xsl:attribute>
          </fo:region-body>

          <fo:region-before region-name="xsl-region-before"
                            xsl:use-attribute-sets="debug.color.blue">
            <xsl:attribute name="extent">
              <xsl:value-of select="'10mm'"/>
            </xsl:attribute>
          </fo:region-before>

          <fo:region-after region-name="xsl-region-after"
                           xsl:use-attribute-sets="debug.color.blue">
            <xsl:attribute name="extent">
              <xsl:value-of select="$global_margin_bottom"/>
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_yellow"/>
            </xsl:attribute>
          </fo:region-after>
        </fo:simple-page-master>

        <fo:page-sequence-master master-name="remainingpage">
          <fo:repeatable-page-master-alternatives maximum-repeats="1">
            <fo:conditional-page-master-reference blank-or-not-blank="not-blank"
                                                  master-reference="remainingpagefirst"/>
          </fo:repeatable-page-master-alternatives>

          <fo:repeatable-page-master-alternatives maximum-repeats="1">
            <fo:conditional-page-master-reference blank-or-not-blank="not-blank"
                                                  master-reference="remainingpagesecond"/>
          </fo:repeatable-page-master-alternatives>

          <fo:repeatable-page-master-alternatives>
            <fo:conditional-page-master-reference odd-or-even="odd"
                                                  blank-or-not-blank="not-blank"
                                                  master-reference="remainingpageodd"/>

            <fo:conditional-page-master-reference odd-or-even="even"
                                                  blank-or-not-blank="not-blank"
                                                  master-reference="remainingpageeven"/>

            <fo:conditional-page-master-reference blank-or-not-blank="blank"
                                                  master-reference="remainingpageblank"/>
          </fo:repeatable-page-master-alternatives>
        </fo:page-sequence-master>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="remainingpagefirst">
          <xsl:call-template name="pssetpagedevice" />

          <fo:region-body xsl:use-attribute-sets="debug.color.pink"
                          margin-top="19mm">
            <xsl:attribute name="margin-left">
              <xsl:value-of select="$global_margin_left"/>
            </xsl:attribute>
            <xsl:attribute name="margin-right">
              <xsl:value-of select="$global_margin_right"/>
            </xsl:attribute>
            <xsl:attribute name="margin-bottom">
              <xsl:value-of select="$global_margin_bottom"/>
            </xsl:attribute>
          </fo:region-body>

          <fo:region-before xsl:use-attribute-sets="debug.color.blue"
                            region-name="region-before-remaining-first"
                            extent="19mm" />

          <fo:region-after xsl:use-attribute-sets="debug.color.blue"
                           region-name="region-after-remaining-first">
            <xsl:attribute name="extent">
              <xsl:value-of select="$global_margin_bottom"/>
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_yellow"/>
            </xsl:attribute>
          </fo:region-after>
        </fo:simple-page-master>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="remainingpagesecond">
          <xsl:call-template name="pssetpagedevice" />

          <fo:region-body xsl:use-attribute-sets="debug.color.pink"
                          margin-top="30mm">
            <xsl:attribute name="margin-left">
              <xsl:value-of select="$global_margin_left"/>
            </xsl:attribute>
            <xsl:attribute name="margin-right">
              <xsl:value-of select="$global_margin_right"/>
            </xsl:attribute>
            <xsl:attribute name="margin-bottom">
              <xsl:value-of select="'12mm'"/>
            </xsl:attribute>
          </fo:region-body>

          <fo:region-before xsl:use-attribute-sets="debug.color.blue"
                            region-name="region-before-remaining-second"
                            extent="30mm">
          </fo:region-before>

          <fo:region-after xsl:use-attribute-sets="debug.color.blue"
                           region-name="region-after-remaining-second">
            <xsl:attribute name="extent">
              <xsl:value-of select="'12mm'"/>
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_yellow"/>
            </xsl:attribute>
          </fo:region-after>
        </fo:simple-page-master>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="remainingpageeven">
          <xsl:call-template name="pssetpagedevice" />

          <fo:region-body xsl:use-attribute-sets="debug.color.pink"
                          margin-top="30mm">
            <xsl:attribute name="margin-left">
              <xsl:value-of select="$global_margin_left"/>
            </xsl:attribute>
            <xsl:attribute name="margin-right">
              <xsl:value-of select="$global_margin_right"/>
            </xsl:attribute>
            <xsl:attribute name="margin-bottom">
              <xsl:value-of select="'12mm'"/>
            </xsl:attribute>
          </fo:region-body>

          <fo:region-before xsl:use-attribute-sets="debug.color.blue"
                            region-name="region-before-remaining-even"
                            extent="30mm" />

          <fo:region-after xsl:use-attribute-sets="debug.color.blue"
                           region-name="region-after-remaining-even">
            <xsl:attribute name="extent">
              <xsl:value-of select="'12mm'"/>
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_yellow"/>
            </xsl:attribute>
          </fo:region-after>
        </fo:simple-page-master>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="remainingpageodd">
          <xsl:call-template name="pssetpagedevice" />

          <fo:region-body xsl:use-attribute-sets="debug.color.pink"
                          margin-top="19mm">
            <xsl:attribute name="margin-left">
              <xsl:value-of select="$global_margin_left"/>
            </xsl:attribute>
            <xsl:attribute name="margin-right">
              <xsl:value-of select="$global_margin_right"/>
            </xsl:attribute>
            <xsl:attribute name="margin-bottom">
              <xsl:value-of select="$global_margin_bottom"/>
            </xsl:attribute>
          </fo:region-body>

          <fo:region-before xsl:use-attribute-sets="debug.color.blue"
                            region-name="region-before-remaining-odd"
                            extent="19mm"/>

          <fo:region-after xsl:use-attribute-sets="debug.color.blue"
                           region-name="region-after-remaining-odd"
                           display-align="before">
            <xsl:attribute name="extent">
              <xsl:value-of select="$global_margin_bottom"/>
            </xsl:attribute>
            <xsl:attribute name="background-color">
              <xsl:value-of select="$color_yellow"/>
            </xsl:attribute>
          </fo:region-after>
        </fo:simple-page-master>

        <fo:simple-page-master xsl:use-attribute-sets="page.format"
                               master-name="remainingpageblank">
          <xsl:call-template name="pssetpagedevice" />

          <fo:region-body xsl:use-attribute-sets="debug.color.pink">
            <!-- Body is not used for blank page. Only region-before is used. -->
            <xsl:attribute name="margin-top">
              <xsl:value-of select="$global_page_height"/>
            </xsl:attribute>
          </fo:region-body>

          <fo:region-before xsl:use-attribute-sets="debug.color.blue"
                            region-name="region-before-remaining-blank">
            <xsl:attribute name="extent">
              <xsl:value-of select="$global_page_height"/>
            </xsl:attribute>
          </fo:region-before>
        </fo:simple-page-master>
      </fo:layout-master-set>

      <xsl:apply-templates select="coverpage">
        <xsl:with-param name="firstpage">true</xsl:with-param>
        <xsl:with-param name="lastpage">false</xsl:with-param>
        <xsl:with-param name="breakbefore">false</xsl:with-param>
        <xsl:with-param name="bannerdebut">un</xsl:with-param>
      </xsl:apply-templates>

      <xsl:apply-templates select="coverpage">
        <xsl:with-param name="firstpage">false</xsl:with-param>
        <xsl:with-param name="lastpage">false</xsl:with-param>
        <xsl:with-param name="breakbefore">false</xsl:with-param>
        <xsl:with-param name="bannerdebut">deux</xsl:with-param>
      </xsl:apply-templates>

      <xsl:apply-templates select="document"/>

      <xsl:apply-templates select="coverpage">
        <xsl:with-param name="firstpage">false</xsl:with-param>
        <xsl:with-param name="lastpage">true</xsl:with-param>
        <xsl:with-param name="breakbefore">true</xsl:with-param>
        <xsl:with-param name="bannerdebut">fin</xsl:with-param>
      </xsl:apply-templates>

    </fo:root>

  </xsl:template>

  <xsl:template name="pssetpagedevice">
    <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
    <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
    <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
    <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>
  </xsl:template>

  <xsl:template match="document">
    <fo:page-sequence master-reference="firstpage">
      <xsl:apply-templates select="firstpage"/>
    </fo:page-sequence>

    <!--
    Le nombre de pages d'un certificat de capacité doit être pair.
    Ici on spécifie impair car il y a la firstpage qui est ajouté.
    -->
    <fo:page-sequence master-reference="remainingpage"
                      force-page-count="odd">
      <xsl:apply-templates select="remainingpage"/>
    </fo:page-sequence>
  </xsl:template>

  <!-- First page -->
  <xsl:template match="firstpage">
    <fo:static-content flow-name="xsl-region-before">
      <fo:block-container>
        <fo:block>
          <xsl:attribute name="margin-left">
            <xsl:value-of select="$global_margin_left"/>
          </xsl:attribute>
          <xsl:attribute name="margin-right">
            <xsl:value-of select="$global_margin_right"/>
          </xsl:attribute>
          <xsl:apply-templates select="indexrecord"/>
        </fo:block>
      </fo:block-container>
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-after">
      <xsl:apply-templates select="footer">
        <xsl:with-param name="is_first_page" select="'true'"/>
        <xsl:with-param name="display_continued_on_back_page" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:flow flow-name="xsl-region-body">
      <xsl:apply-templates select="addressarea" />
      <xsl:apply-templates select="evotinginstructions" />

      <fo:block-container xsl:use-attribute-sets="debug.color.blue">
        <xsl:apply-templates select="websiteinfo" />
      </fo:block-container>

      <fo:block-container xsl:use-attribute-sets="debug.color.green"
                          margin-top="10.5mm">
        <xsl:apply-templates select="codeblocks" />
      </fo:block-container>

      <fo:block-container xsl:use-attribute-sets="debug.color.orange"
                          margin-top="10.5mm"
                          font-size="10pt">
        <xsl:apply-templates select="contactinfo">
          <xsl:with-param name="first_column_width" select="'142mm'" />
        </xsl:apply-templates>
      </fo:block-container>

      <xsl:call-template name="sendingmask"/>
    </fo:flow>
  </xsl:template>

  <xsl:template name="sendingmask">
    <!--
    Permet d'insérer une bordure tout autour des adresses
    qui correspond à la place à disposition visible à travers
    l'enveloppe.
    -->
    <xsl:if test="$debug='true' and $show_debug_colors='true'">
      <fo:block-container position="absolute"
                          top="15mm"
                          left="3mm"
                          height="50mm"
                          width="70mm"
                          border="0.4mm solid red">
        <fo:block color="red">Sending mask</fo:block>
      </fo:block-container>
    </xsl:if>
  </xsl:template>

  <xsl:template match="addressarea">
    <fo:block-container>
      <fo:block-container margin-left="3mm">
        <fo:block-container margin="0">
          <fo:table>
            <fo:table-column column-width="85mm"/>
            <fo:table-column column-width="auto"/>
            <fo:table-body>
              <fo:table-row height="15mm"
                            xsl:use-attribute-sets="debug.color.green">
                <fo:table-cell>
                  <fo:block>
                    <fo:external-graphic src="{imagecanton}"
                                         content-width="70mm" />
                  </fo:block>
                </fo:table-cell>

                <fo:table-cell>
                  <fo:block text-align="right">
                    <!-- 128 barcodes have blank zones at the beginning and end. -->
                    <!-- To give the impression that the barcode is right-aligned with  -->
                    <!-- the rest of the content, we add a negative margin-right. -->
                    <fo:block font-family="Code 128"
                              font-size="20pt"
                              margin-right="-1.4mm">
                      <xsl:apply-templates select="barcode128"/>
                    </fo:block>
                    <fo:block font-size="9pt">
                      <xsl:apply-templates select="votingcardidformatted"/>
                    </fo:block>
                  </fo:block>
                </fo:table-cell>
              </fo:table-row>

              <fo:table-row xsl:use-attribute-sets="debug.color.orange">
                <fo:table-cell>
                  <fo:block>
                    <xsl:apply-templates select="addressblock">
                      <xsl:with-param name="width" select="'70mm'"/>
                      <xsl:with-param name="height" select="'59mm'"/>
                    </xsl:apply-templates>
                  </fo:block>
                </fo:table-cell>

                <fo:table-cell>
                  <fo:block text-align="right"
                            font-size="12pt"
                            margin-top="10.5mm">
                    <fo:block xsl:use-attribute-sets="debug.color.orange"
                              font-weight="bold">
                      <fo:block>
                        <xsl:value-of select="votingcardlabel"/>
                      </fo:block>
                    </fo:block>
                    <fo:block xsl:use-attribute-sets="debug.color.red">
                      <fo:block>
                        <fo:inline>
                          <xsl:value-of select="ballotfrom"/>
                        </fo:inline>
                        <fo:inline>
                          <xsl:text> </xsl:text>
                        </fo:inline>
                        <fo:inline>
                          <xsl:value-of select="contestdate"/>
                        </fo:inline>
                      </fo:block>
                    </fo:block>
                  </fo:block>
                </fo:table-cell>
              </fo:table-row>
            </fo:table-body>
          </fo:table>
        </fo:block-container>
      </fo:block-container>
    </fo:block-container>
  </xsl:template>

  <xsl:template match="evotinginstructions">
    <fo:block-container xsl:use-attribute-sets="debug.color.green"
                        height="52.5mm"
                        font-size="12pt">
      <fo:block font-size="14pt"
                font-weight="bold"
                margin-bottom="3.5mm">
        <xsl:value-of select="evotingtitle" />
      </fo:block>

      <fo:block margin-bottom="10.5mm">
        <xsl:value-of select="description"  />
      </fo:block>

      <fo:block font-weight="bold">
        <xsl:value-of select="openinghourstitle"  />
      </fo:block>

      <fo:block>
        <xsl:value-of select="openinghours"  />
      </fo:block>
    </fo:block-container>
  </xsl:template>

  <xsl:template match="footer">
    <xsl:param name="is_first_page" />
    <xsl:param name="display_continued_on_back_page" />

    <fo:block-container font-size="10pt">
      <xsl:if test="$display_continued_on_back_page = 'true'">
        <fo:table background-color="white">
          <fo:table-column column-width="{$global_margin_left}" />
          <fo:table-column column-width="auto" />
          <fo:table-column column-width="{$global_margin_right}" />

          <fo:table-body>
            <fo:table-row height="5mm"
                          display-align="center">
              <fo:table-cell>
                <fo:block>
                </fo:block>
              </fo:table-cell>

              <fo:table-cell>
                <fo:block>
                  <fo:inline padding-right="1.5mm">
                    <xsl:apply-templates select="continuedbacklabel" />
                  </fo:inline>
                  <fo:inline>
                    <fo:external-graphic src="{arrowimage}"
                                         content-height="3.4mm"
                                         content-width="2.7mm"/>
                  </fo:inline>
                </fo:block>
              </fo:table-cell>

              <fo:table-cell>
                <fo:block>
                </fo:block>
              </fo:table-cell>
            </fo:table-row>
          </fo:table-body>
        </fo:table>
      </xsl:if>

      <fo:table>
        <fo:table-column column-width="45mm" />
        <fo:table-column column-width="auto" />
        <fo:table-column column-width="45mm" />

        <fo:table-body>
          <fo:table-row height="{$global_margin_bottom}"
                        display-align="center">
            <fo:table-cell>
              <fo:block>
              </fo:block>
            </fo:table-cell>

            <fo:table-cell>
              <fo:block text-align="center"
                        font-size="12pt">
                <xsl:value-of select="textfooter" />
              </fo:block>
            </fo:table-cell>

            <fo:table-cell>
              <fo:block text-align="right">
                <xsl:if test="$is_first_page = 'true'">
                  <xsl:attribute name="color">
                    <xsl:value-of select="$color_yellow"/>
                  </xsl:attribute>
                </xsl:if>

                <fo:inline xsl:use-attribute-sets="debug.color.purple"
                           padding-right="2.5mm">
                  <xsl:text>XXX_NUM_XXX</xsl:text>
                  <xsl:if test="$is_first_page = 'true'">
                    <xsl:text>0</xsl:text>
                  </xsl:if>
                  <xsl:if test="$is_first_page = 'false'">
                    <xsl:text>1</xsl:text>
                  </xsl:if>
                </fo:inline>
              </fo:block>
            </fo:table-cell>
          </fo:table-row>
        </fo:table-body>
      </fo:table>
    </fo:block-container>
  </xsl:template>

  <!-- Remaining page -->
  <xsl:template match="remainingpage">
    <!-- Region before -->
    <fo:static-content flow-name="region-before-remaining-first">
      <xsl:apply-templates select="remainingpageheader">
        <xsl:with-param name="display_index_record" select="'false'"/>
        <xsl:with-param name="display_abraxas_index_record" select="'false'"/>
        <xsl:with-param name="display_barcode_header" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="region-before-remaining-second">
      <xsl:apply-templates select="remainingpageheader">
        <xsl:with-param name="display_index_record" select="'false'"/>
        <xsl:with-param name="display_abraxas_index_record" select="'false'"/>
        <xsl:with-param name="display_barcode_header" select="'true'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="region-before-remaining-odd">
      <xsl:apply-templates select="remainingpageheader">
        <xsl:with-param name="display_index_record" select="'false'"/>
        <xsl:with-param name="display_abraxas_index_record" select="'false'"/>
        <xsl:with-param name="display_barcode_header" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="region-before-remaining-even">
      <xsl:apply-templates select="remainingpageheader">
        <xsl:with-param name="display_index_record" select="'false'"/>
        <xsl:with-param name="display_abraxas_index_record" select="'false'"/>
        <xsl:with-param name="display_barcode_header" select="'true'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <xsl:call-template name="blankpage">
      <xsl:with-param name="page_height" select="$global_page_height"></xsl:with-param>
    </xsl:call-template>

    <!-- Region after -->
    <fo:static-content flow-name="region-after-remaining-first">
      <xsl:apply-templates select="footer">
        <xsl:with-param name="is_first_page" select="'false'"/>
        <xsl:with-param name="display_continued_on_back_page" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="region-after-remaining-second">
      <xsl:apply-templates select="footer">
        <xsl:with-param name="is_first_page" select="'false'"/>
        <xsl:with-param name="display_continued_on_back_page" select="'true'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="region-after-remaining-odd">
      <xsl:apply-templates select="footer">
        <xsl:with-param name="is_first_page" select="'false'"/>
        <xsl:with-param name="display_continued_on_back_page" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="region-after-remaining-even">
      <xsl:apply-templates select="footer">
        <xsl:with-param name="is_first_page" select="'false'"/>
        <xsl:with-param name="display_continued_on_back_page" select="'true'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <!-- Body -->
    <fo:flow flow-name="xsl-region-body">
      <!-- Votes -->
      <xsl:apply-templates select="votes">
        <xsl:with-param name="first_column_width" select="'76mm'" />
        <xsl:with-param name="second_column_width" select="'76mm'" />
      </xsl:apply-templates>

      <!-- Elections -->
      <xsl:apply-templates select="elections">
        <xsl:with-param name="col_code_solo_width" select="'18mm'" />
        <xsl:with-param name="col_1x_2x_width" select="'13mm'" />
      </xsl:apply-templates>

      <!-- Putting the block in all cases is not possible because you'd lose the blank page. -->
      <xsl:if test="count(votes) = 0 and count(elections) = 0">
        <fo:block>
        </fo:block>
      </xsl:if>
    </fo:flow>
  </xsl:template>

</xsl:stylesheet>
