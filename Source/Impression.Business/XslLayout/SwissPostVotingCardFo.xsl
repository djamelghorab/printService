<xsl:stylesheet version="2.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:fo="http://www.w3.org/1999/XSL/Format"
    xmlns:xf="http://www.ecrion.com/xf/1.0"
    xmlns:ps="http://xmlgraphics.apache.org/fop/postscript" >

  <xsl:include href="res://Impression.Business?XslWidget.CoverPageFo.xsl" />
  <xsl:include href="res://Impression.Business?XslWidget.AddressBlockFo.xsl" />
  <xsl:include href="res://Impression.Business?XslWidget.CodeBlockFo.xsl" />
  <xsl:include href="res://Impression.Business?XslWidget.VoteTableFo.xsl" />
  <xsl:include href="res://Impression.Business?XslWidget.ElectionTableFo.xsl" />

  <xsl:variable name="debug" select="'false'"/>

  <xsl:attribute-set name="global.page.style">
    <xsl:attribute name="font-family">Helvetica, Arial</xsl:attribute>
    <xsl:attribute name="font-selection-strategy">character-by-character</xsl:attribute>
  </xsl:attribute-set>

  <xsl:template match="documents">
    <fo:root xmlns:fo="http://www.w3.org/1999/XSL/Format"
             xsl:use-attribute-sets="global.page.style">
      <fo:layout-master-set>

        <fo:simple-page-master master-name="coverpage"
                               page-height="297mm"
                               page-width="210mm"
                               margin-left="6mm"
                               margin-right="6mm">

          <fo:region-body margin-top="0mm"
                          margin-bottom="0mm"
                          background-color="White"
                          />

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_banner_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

        </fo:simple-page-master>

        <fo:simple-page-master master-name="firstpage"
                               page-height="297mm"
                               page-width="210mm"
                               margin-left="16mm"
                               margin-right="10mm">

          <fo:region-body margin-top="0mm"
                          margin-bottom="10mm" />

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

          <fo:region-after region-name="xsl-region-after"
                           display-align="before"
                           extent="10mm"/>
        </fo:simple-page-master>

        <fo:page-sequence-master master-name="remainingpage">
          <fo:repeatable-page-master-alternatives>

            <fo:conditional-page-master-reference
                page-position="first"
                odd-or-even="even"
                blank-or-not-blank="not-blank"
                master-reference="remainingpagefirsteven"/>

            <fo:conditional-page-master-reference
                page-position="first"
                odd-or-even="odd"
                blank-or-not-blank="not-blank"
                master-reference="remainingpagefirstodd"/>

            <fo:conditional-page-master-reference
                odd-or-even="even"
                blank-or-not-blank="not-blank"
                master-reference="remainingpageeven"/>

            <fo:conditional-page-master-reference
                odd-or-even="odd"
                blank-or-not-blank="not-blank"
                master-reference="remainingpageodd"/>

            <fo:conditional-page-master-reference
                blank-or-not-blank="blank"
                master-reference="remainingpageblank"/>
          </fo:repeatable-page-master-alternatives>
        </fo:page-sequence-master>

        <fo:simple-page-master master-name="remainingpagefirsteven"
                               page-height="297mm"
                               page-width="210mm"
                                         margin-left="6mm"
                                         margin-right="6mm">

          <fo:region-body margin-top="35mm"
                                    margin-bottom="10mm"
                          column-count="2"/>

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

          <fo:region-before region-name="xsl-region-before-even"
                            extent="35mm"/>

          <fo:region-after region-name="xsl-region-after-first-even"
                           display-align="before"
                           extent="10mm"/>

        </fo:simple-page-master>

        <fo:simple-page-master master-name="remainingpagefirstodd"
                               page-height="297mm"
                               page-width="210mm"
                               margin-left="6mm"
                               margin-right="6mm">

          <fo:region-body margin-top="112mm"
                                    margin-bottom="10mm"
                                    column-count="2"/>

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

          <fo:region-before region-name="xsl-region-before-first-odd"
                            extent="112mm"/>

          <fo:region-after region-name="xsl-region-after-first-odd"
                           display-align="before"
                           extent="10mm"/>

        </fo:simple-page-master>

        <fo:simple-page-master master-name="remainingpageeven"
                               page-height="297mm"
                               page-width="210mm"
                                         margin-left="6mm"
                                         margin-right="6mm">

          <fo:region-body margin-bottom="10mm"
                                    column-count="2"
                          margin-top="35mm"/>

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>


          <fo:region-before region-name="xsl-region-before-even"
                            extent="35mm"/>

          <fo:region-after region-name="xsl-region-after-even"
                           display-align="before"
                           extent="10mm"/>

        </fo:simple-page-master>

        <fo:simple-page-master master-name="remainingpageodd"
                               page-height="297mm"
                               page-width="210mm"
                                         margin-left="6mm"
                                         margin-right="6mm">

          <fo:region-body margin-top="35mm"
                                    margin-bottom="10mm"
                                    column-count="2"/>

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

          <fo:region-before region-name="xsl-region-before-odd"
                            extent="35mm"/>

          <fo:region-after region-name="xsl-region-after-odd"
                           display-align="before"
                           extent="10mm"/>

        </fo:simple-page-master>

        <fo:simple-page-master master-name="remainingpageblank"
                               page-height="297mm"
                               page-width="210mm"
                                         margin-left="6mm"
                                         margin-right="6mm">


          <fo:region-body margin-top="200mm"
                                    margin-bottom="10mm"
                                    column-count="2"/>

          <ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
          <ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

          <fo:region-before region-name="xsl-region-before-blank"
                            extent="200mm"/>

          <fo:region-after region-name="xsl-region-after-blank"
                           display-align="before"
                           extent="10mm"/>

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

  <xsl:template match="document" >

    <fo:page-sequence master-reference="firstpage">

      <xsl:attribute name="initial-page-number">
        <xsl:value-of select="../coverpage/pagenumberstartevenorodd" />
      </xsl:attribute>

      <fo:static-content flow-name="xsl-region-after">

        <xsl:call-template name="filigrane" />

        <fo:table border="1px">

          <fo:table-column column-width="30mm"/>
          <fo:table-column column-width="124mm"/>
          <fo:table-column column-width="30mm"/>

          <fo:table-body>
            <fo:table-row border="1px">
              <fo:table-cell border="1px">
                <fo:block>
                </fo:block>
              </fo:table-cell>
              <fo:table-cell border="1px">
                <fo:block>
                </fo:block>
              </fo:table-cell>
              <fo:table-cell border="1px">
                <fo:block text-align="right"
                  font-size="8pt"
                  margin-right="0mm">
                  XXX_NUM2
                </fo:block>
              </fo:table-cell>
            </fo:table-row>
          </fo:table-body>
        </fo:table>
      </fo:static-content>

      <fo:flow flow-name="xsl-region-body">
        <xsl:apply-templates select="firstpage"/>
      </fo:flow>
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

  <xsl:template match="firstpage">

    <fo:block-container height="13mm">
      <fo:block text-align="left"
            padding-top="2mm"
            padding-bottom="3mm"
            white-space-collapse="false">
      </fo:block>
    </fo:block-container>

    <fo:table table-layout="fixed"
              border="1px">
      <fo:table-column column-width="92mm"/>
      <fo:table-column column-width="92mm"/>
      <fo:table-body>

        <fo:table-row>
          <fo:table-cell number-columns-spanned="2">
            <fo:block>
              <xsl:apply-templates select="cartedevote"/>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>
        <!-- Bloc adresse -->
        <fo:table-row>
          <fo:table-cell text-align="left"
                         padding="-2mm 14mm 0mm 15.5mm"
                         height="55mm">

            <xsl:apply-templates select="blocadresse/blocpppriority"/>

            <fo:block font-size="9pt"
                         margin="2mm 0mm 2mm 0mm">
              <xsl:apply-templates select="blocadresse">
                <xsl:with-param name="width" select="'70mm'" />
              </xsl:apply-templates>
            </fo:block>

          </fo:table-cell>

          <fo:table-cell text-align="left"
                         padding="3mm 29mm 0mm 12mm"
                         height="55mm">
            <xsl:apply-templates select="blocadressecommune"/>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row>
          <fo:table-cell number-columns-spanned="2"
                         padding-top="15mm">
            <fo:block></fo:block>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row>

          <fo:table-cell>
            <fo:block margin="2mm 0mm 5mm 2mm">
              <xsl:apply-templates select="leftinstructionstitle"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell background-color="black">
            <fo:block margin="2mm 2mm 5mm 0mm" color="white">
              <xsl:apply-templates select="rightinstructionstitle"/>
            </fo:block>
          </fo:table-cell>

        </fo:table-row>

        <fo:table-row>

          <fo:table-cell number-columns-spanned="2">
            <fo:block>

              <fo:table>
                <fo:table-column column-width="65mm"/>
                <fo:table-column column-width="54mm"/>
                <fo:table-column column-width="65mm - 1px"/>
                <fo:table-body>
                  <fo:table-row>
                    <fo:table-cell>
                      <fo:block></fo:block>
                    </fo:table-cell>
                    <fo:table-cell>
                      <xsl:apply-templates select="assistanceenligne"/>
                    </fo:table-cell>
                    <fo:table-cell background-color="black">
                      <fo:block></fo:block>
                    </fo:table-cell>
                  </fo:table-row>
                </fo:table-body>
              </fo:table>

            </fo:block>
          </fo:table-cell>

        </fo:table-row>

        <fo:table-row>

          <fo:table-cell padding-top="5mm"
                         padding-bottom="20mm">
            <fo:block margin="4mm 6mm 4mm 0mm">
              <xsl:apply-templates select="leftinstruction"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell background-color="black"
                         padding-top="5mm"
                         padding-bottom="20mm">
            <fo:block margin="4mm 8mm 4mm 4mm" color="white">
              <xsl:apply-templates select="rightinstruction"/>
            </fo:block>
          </fo:table-cell>

        </fo:table-row>


      </fo:table-body>
    </fo:table>
  </xsl:template>

  <xsl:template match="leftinstructionstitle">
    <fo:block font-weight="bold"
              font-size="12pt"
              text-align="left"
              margin="0mm 0mm 2mm 0mm"
              linefeed-treatment="preserve">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>

  <xsl:template match="rightinstructionstitle">
    <fo:block font-weight="bold"
              font-size="12pt"
              text-align="right"
              margin="0mm 0mm 2mm 0mm">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>

  <xsl:template match="leftinstruction">
    <fo:block margin="2mm 0mm 0mm 0mm"
              font-size="8pt">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>

  <xsl:template match="rightinstruction">
    <fo:block margin="2mm 0mm 0mm 0mm"
              font-size="8pt">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>

  <xsl:template match="instructiontitlefirst">
    <fo:block font-weight="bold"
              font-size="8pt"
              margin="0mm 0mm 1mm 0mm">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>
  <xsl:template match="instructiontitle">
    <fo:block font-weight="bold"
              font-size="8pt"
              margin="1mm 0mm 1mm 0mm">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>
  <xsl:template match="instruction">
    <fo:block margin="1px 0mm 0mm 0mm"
              font-size="8pt">
      <xsl:apply-templates/>
    </fo:block>
  </xsl:template>
  <xsl:template match="instructionpoint">
    <fo:list-block margin="1px 0mm 0mm 0mm">
      <fo:list-item>
        <fo:list-item-label>
          <fo:block font-size="8pt">-</fo:block>
        </fo:list-item-label>
        <fo:list-item-body>
          <fo:block font-size="8pt"
                    margin-left="2mm">
            <xsl:apply-templates/>
          </fo:block>
        </fo:list-item-body>
      </fo:list-item>
    </fo:list-block>
  </xsl:template>
  <xsl:template match="leftinstructionpoint">
    <fo:list-block margin="1px 0mm 0mm 0mm">
      <fo:list-item>
        <fo:list-item-label>
          <fo:block font-size="8pt">-</fo:block>
        </fo:list-item-label>
        <fo:list-item-body>
          <fo:block font-size="8pt"
                    margin-left="2mm">
            <xsl:apply-templates/>
          </fo:block>
        </fo:list-item-body>
      </fo:list-item>
    </fo:list-block>
  </xsl:template>
  <xsl:template match="rightinstructionpoint">
    <fo:list-block margin="1px 0mm 0mm 0mm">
      <fo:list-item>
        <fo:list-item-label>
          <fo:block font-size="8pt">-</fo:block>
        </fo:list-item-label>
        <fo:list-item-body>
          <fo:block font-size="8pt"
                    margin-left="2mm">
            <xsl:apply-templates/>
          </fo:block>
        </fo:list-item-body>
      </fo:list-item>
    </fo:list-block>
  </xsl:template>
  <xsl:template match="instructionsub">
    <fo:list-block margin="1px 0mm 0mm 0mm">
      <fo:list-item>
        <fo:list-item-label start-indent="10mm" >
          <fo:block font-size="8pt">-</fo:block>
        </fo:list-item-label>
        <fo:list-item-body>
          <fo:block font-size="8pt"
                    margin-left="13mm">
            <xsl:apply-templates/>
          </fo:block>
        </fo:list-item-body>
      </fo:list-item>
    </fo:list-block>
  </xsl:template>
  <xsl:template match="instructionbold">
    <fo:inline font-weight="bold">
      <xsl:apply-templates/>
    </fo:inline>
  </xsl:template>

  <xsl:template match="cartedevote">

    <fo:table  table-layout="fixed"
               border="1px"
               >
      <fo:table-column column-width="6mm"
                       border="1px"/>
      <fo:table-column column-width="59mm"
                       border="1px"/>
      <fo:table-column column-width="40mm"
                       border="1px"/>
      <fo:table-column column-width="79mm"
                       border="1px"/>
      <fo:table-body>
        <fo:table-row>
          <fo:table-cell  border="1px">
            <fo:block>
            </fo:block>
          </fo:table-cell>
          <fo:table-cell  border="1px">

            <fo:table>
              <fo:table-column column-width="15mm" />
              <fo:table-column column-width="47mm" />

              <fo:table-body>
                <fo:table-row>

                  <fo:table-cell>
                    <fo:block text-align="left">
                      <fo:external-graphic src="{imagecanton}" content-height="12mm"/>
                    </fo:block>
                  </fo:table-cell>

                  <fo:table-cell display-align="center"
                                 font-size="11pt">
                    <fo:block>
                      <fo:inline>Test d'intrusion public</fo:inline>
                    </fo:block>
                    <fo:block>
                      <fo:inline>Public Intrusion Test</fo:inline>
                    </fo:block>
                  </fo:table-cell>
                </fo:table-row>
              </fo:table-body>

            </fo:table>

          </fo:table-cell>
          <fo:table-cell  border="1px">
            <fo:block></fo:block>
          </fo:table-cell>
          <fo:table-cell  border="1px">
            <fo:block font-size="16pt"
                      text-align="right"
                      font-weight="bold"
                      >
              <xsl:apply-templates select="libelle"/>
            </fo:block>
            <fo:block font-size="16pt"
                      text-align="right"
                      font-weight="bold"
                      >
              <xsl:apply-templates select="libellede"/>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row>
          <fo:table-cell  border="1px">
            <fo:block>
            </fo:block>
          </fo:table-cell>
          <fo:table-cell  border="1px">
            <fo:block font-size="11pt"
                      font-weight="bold">
              <xsl:apply-templates select="votationduabstimmungvom"/>
            </fo:block>
            <fo:block font-size="11pt"
                      font-weight="bold">
              <xsl:apply-templates select="datescrutinddmmyyyy"/>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell  border="1px">
            <fo:block font-size="11pt"
                      text-align="center">
              <fo:block>
                <xsl:apply-templates select="municipalityName"/>
              </fo:block>
            </fo:block>
          </fo:table-cell>

          <fo:table-cell>
            <fo:block>
              <fo:block font-family="Code 128"
                        font-size="20pt">
                <xsl:apply-templates select="codebarre"/>
              </fo:block>

              <fo:block font-size="9pt"
                        margin-left="1.3mm">

                <fo:block>
                  <xsl:apply-templates select="refelecteurprintstandard"/>
                </fo:block>

                <fo:block>

                  <fo:inline-container>
                    <fo:block text-align="right">
                      <xsl:apply-templates select="droits" />
                    </fo:block>
                  </fo:inline-container >

                </fo:block>
              </fo:block>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row>
          <fo:table-cell  border="1px">
            <fo:block>
            </fo:block>
          </fo:table-cell>
          <fo:table-cell  border="1px">
            <fo:block>
            </fo:block>
          </fo:table-cell>
          <fo:table-cell  border="1px">
            <fo:block>
            </fo:block>
          </fo:table-cell>
          <fo:table-cell  border="1px">
            <fo:block border="3px solid black"
                      font-size="8pt"
                      margin="0mm 0mm 0mm 2mm">
              <fo:block margin="0mm 1mm 0mm 1mm">
                <fo:block font-size="10pt">
                  <xsl:apply-templates select="declarationerklarung"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="jevoteparcorrespondance"/>
                </fo:block>
                <fo:block padding-top="5mm">
                  <xsl:apply-templates select="souligneunderscore"/>
                </fo:block>
                <fo:block>
                  <xsl:apply-templates select="signatureunterscrift"/>
                </fo:block>
              </fo:block>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

      </fo:table-body>
    </fo:table>

  </xsl:template>

  <xsl:template match="blocpppriority">

    <fo:table  table-layout="fixed">
      <fo:table-column column-width="27mm"/>
      <fo:table-column column-width="27mm"/>
      <fo:table-body>
        <fo:table-row border-bottom="1px solid Black">
          <fo:table-cell display-align="after">

            <fo:block font-size="7pt"
                      border="solid 1px Grey"
                      padding="0mm 2mm 0mm 1mm"
                      margin="0mm 2mm 1mm 0mm">
              <fo:block font-size="16pt"
                        font-weight="bold"
                        padding="0mm 0mm 0mm 0mm">
                <xsl:apply-templates select="pp"/>
              </fo:block>
            </fo:block>

          </fo:table-cell>

          <fo:table-cell>

            <fo:block>
              <fo:external-graphic
                src="{imageallerpriority}"
                content-width="25mm"
                vertical-align="bottom"
                />
            </fo:block>

          </fo:table-cell>
        </fo:table-row>
      </fo:table-body>
    </fo:table>

  </xsl:template>

  <xsl:template match="assistanceenligne">
    <fo:block text-align="center"
              border="1px solid black"
              margin="0mm 0mm 0mm 0mm"
              padding="0mm 0mm 0mm 0mm"
              font-size="10pt">
      <fo:block font-weight="bold">
        <xsl:apply-templates select="libelle"/>
      </fo:block>
      <fo:block>
        <xsl:apply-templates select="email"/>
      </fo:block>
    </fo:block>
  </xsl:template>

  <xsl:template match="blocadressecommune">
    <fo:block text-align="left">

      <fo:table border="1px solid white">
        <fo:table-column column-width="54mm"/>
        <!--
                Colonne du DataMatrix désactivé jusqu'à nouvel ordre
                <fo:table-column column-width="12mm"/>
                -->
        <fo:table-body>
          <fo:table-row>
            <xsl:apply-templates select="imageretourpriority"/>
          </fo:table-row>
          <fo:table-row>
            <fo:table-cell>

              <fo:block font-size="9pt"
                        margin="2mm 0mm 2mm 0mm">
                <fo:block linefeed-treatment="preserve">
                  <xsl:apply-templates select="adressederetour"/>
                </fo:block>
              </fo:block>

            </fo:table-cell>

          </fo:table-row>

        </fo:table-body>
      </fo:table>

    </fo:block>
  </xsl:template>

  <xsl:template match="imageretourpriority">
    <fo:table-cell>
      <fo:block>
        <fo:external-graphic src="{.}"
                             content-width="54mm"
                             margin="0mm 0mm 0mm 0mm"
                             padding="0mm 0mm 0mm 0mm" />
      </fo:block>
    </fo:table-cell>
  </xsl:template>

  <xsl:template match="header">
    <xsl:call-template name="filigrane" />

    <fo:table table-layout="fixed"
              width="198mm">
      <fo:table-body>
        <fo:table-row>

          <fo:table-cell>
            <fo:block padding="0mm 0mm 2mm 0mm">
              <fo:inline font-size="18pt"
                         font-weight="bold"
                         padding="0mm 10mm 0mm 0mm">
                <xsl:value-of select="voteelectronique" />
              </fo:inline>

              <fo:table table-layout="fixed"
                        width="198mm"
                        margin-top="1mm"
                        border-collapse="separate" border-spacing="0mm 1mm">
                <fo:table-column column-width="34mm"/>
                <fo:table-column column-width="164mm"/>

                <fo:table-body>
                  <fo:table-row>
                    <fo:table-cell>
                      <fo:block font-size="11pt">
                        <fo:inline>
                          <xsl:value-of select="adresselibelle" />
                        </fo:inline>
                      </fo:block>
                    </fo:table-cell>

                    <fo:table-cell>
                      <fo:block font-size="11pt"
                                font-weight="bold">
                        <fo:inline text-decoration="underline">
                          <xsl:value-of select="adresseguichet" />
                        </fo:inline>
                      </fo:block>
                    </fo:table-cell>
                  </fo:table-row>

                  <fo:table-row >
                    <fo:table-cell>
                      <fo:block font-size="9pt" >
                        <fo:inline>
                          <xsl:value-of select="empreintelibelle" />
                        </fo:inline>
                      </fo:block>
                    </fo:table-cell>

                    <fo:table-cell>
                      <fo:block font-size="9pt">
                        <fo:inline>
                          <xsl:value-of select="empreinte" />
                        </fo:inline>
                      </fo:block>
                    </fo:table-cell>
                  </fo:table-row>
                </fo:table-body>
              </fo:table>

            </fo:block>
          </fo:table-cell>
        </fo:table-row>

        <!-- Bloc 3 codes -->

        <fo:table-row>
          <fo:table-cell>
            <xsl:apply-templates select="bloccodes">
              <xsl:with-param name="bloc_width_1" select="'80mm'" />
              <xsl:with-param name="bloc_width_2" select="'46mm'" />
              <xsl:with-param name="bloc_width_3" select="'56mm'" />
              <xsl:with-param name="arrow_width" select="'8mm'" />
              <xsl:with-param name="font_family" select="'Helvetica'" />
              <xsl:with-param name="font_size" select="'9pt'"/>
              <xsl:with-param name="font_weight_title" select="'normal'"/>
              <xsl:with-param name="arrow_image_content_height" select="'8mm'"/>
              <xsl:with-param name="arrow_image_margin" select="'2mm'"/>
              <xsl:with-param name="arrow_image_scaling_shoud_be_non_uniform" select="'false'"/>
            </xsl:apply-templates>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row>
          <fo:table-cell>
            <fo:block font-size="9pt"
                      color="Red"
                      padding="2mm 0mm 2mm 0mm">
              <fo:block>
                <fo:inline>
                  <xsl:value-of select="anneedenaissanceinformation" />
                </fo:inline>
              </fo:block>
              <fo:block>
                <fo:inline>
                  <xsl:value-of select="anneedenaissanceinformationde" />
                </fo:inline>
              </fo:block>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

        <fo:table-row>
          <fo:table-cell>
            <fo:block>
              <fo:block font-size="12pt"
                        font-weight="bold"
                        padding="0mm 0mm 2mm 0mm">

                <xsl:choose>

                  <xsl:when test="count(../elections) &gt; 0 and count(../votations) &gt; 0">

                    <xsl:value-of select="scrutindu" />

                  </xsl:when>

                  <xsl:otherwise>

                    <xsl:if test="count(../elections) &gt; 0">
                      <xsl:value-of select="electiondu" />
                    </xsl:if>

                    <xsl:if test="count(../votations) &gt; 0">
                      <xsl:value-of select="votationdu" />
                    </xsl:if>

                  </xsl:otherwise>

                </xsl:choose>

              </fo:block>

              <fo:block font-size="11pt" padding-top="1mm" padding-bottom="3mm">

                <fo:table>
                  <fo:table-column column-width="25mm"/>
                  <fo:table-column column-width="173mm"/>

                  <fo:table-body>
                    <fo:table-row>
                      <fo:table-cell>
                        <fo:block text-align="center">

                          <fo:external-graphic src="{imagecodedeverification}"
                                               content-width="10mm"
                                               content-height="10mm"
                                               scaling="non-uniform"/>
                        </fo:block>
                      </fo:table-cell>

                      <fo:table-cell display-align="center">
                        <fo:block>
                          <xsl:value-of select="voustrouverezcidessous" />
                        </fo:block>
                      </fo:table-cell>
                    </fo:table-row>
                  </fo:table-body>

                </fo:table>

              </fo:block>
            </fo:block>
          </fo:table-cell>
        </fo:table-row>

      </fo:table-body>
    </fo:table>

  </xsl:template>

  <xsl:template match="remainingpage">

    <fo:static-content flow-name="xsl-region-before-first-odd">
      <fo:block-container height="8mm">
        <fo:block></fo:block>
      </fo:block-container>
      <fo:block>
        <xsl:apply-templates select="header" />
      </fo:block>
    </fo:static-content>

    <xsl:variable name="startevenorodd" select="../../coverpage/pagenumberstartevenorodd" />

    <fo:static-content flow-name="xsl-region-before-odd">
      <xsl:apply-templates select="entetescrutin" />
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-before-even">
      <xsl:apply-templates select="entetescrutin" />
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-after-odd">
      <xsl:apply-templates select="piedpagescrutin">
        <xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-odd'"/>
        <xsl:with-param name="firstpage" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-after-even">
      <xsl:apply-templates select="piedpagescrutin">
        <xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-even'"/>
        <xsl:with-param name="firstpage" select="'false'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-after-first-odd">
      <xsl:apply-templates select="piedpagescrutin">
        <xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-odd'"/>
        <xsl:with-param name="firstpage" select="'true'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-after-first-even">
      <xsl:apply-templates select="piedpagescrutin">
        <xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-even'"/>
        <xsl:with-param name="firstpage" select="'true'"/>
      </xsl:apply-templates>
    </fo:static-content>

    <xsl:call-template name="page_blanche" />

    <fo:flow flow-name="xsl-region-body">

      <!-- Tableau votations -->

      <xsl:apply-templates select="votations" >
        <xsl:with-param name="show_libelle" select="'true'"/>
      </xsl:apply-templates>

      <xsl:apply-templates select="elections">
        <xsl:with-param name="font-size" select="'9pt'" />
        <xsl:with-param name="cumul_debut" select="entetescrutin/cumuldebut" />
      </xsl:apply-templates>

      <!--
            Utile dans le cas où l'électeur n'a pas de votations ni d'élections.
            Un message d'erreur devrait être signalé par le programme mais ici on ajoute juste
            un block car c'est ce que nécessite au minimum un flow afin qu'il soit valide. Ainsi
            l'impression peut être effectué jusqu'au bout sans erreurs.
      
            Mettre le block dans tous les cas n'est pas possible car on perdrais la page blanche.
            -->
      <xsl:if test="count(votations) = 0 and count(elections) = 0">
        <fo:block>
        </fo:block>
      </xsl:if>

    </fo:flow>

  </xsl:template>

  <xsl:template match="entetescrutin">

    <xsl:call-template name="filigrane" />

    <fo:block-container>
      <fo:block>

        <fo:block-container height="13mm">
          <fo:block text-align="left"
                    padding-top="2mm"
                    padding-bottom="3mm"
                    white-space-collapse="false">
          </fo:block>
        </fo:block-container>

        <fo:block font-size="11pt">

          <fo:table table-layout="fixed">
            <fo:table-column column-width="90mm"/>
            <fo:table-column column-width="104mm"/>

            <fo:table-body>

              <fo:table-row>

                <fo:table-cell number-rows-spanned="2">
                  <fo:block font-weight="bold">
                    <fo:block>
                      <xsl:apply-templates select="courtesyTitle"/>
                    </fo:block>
                    <fo:block>
                      <xsl:apply-templates select="lastNameFirstName"/>
                    </fo:block>
                  </fo:block>
                </fo:table-cell>
                <fo:table-cell>
                  <fo:block>
                  </fo:block>
                </fo:table-cell>
              </fo:table-row>

              <fo:table-row>
                <fo:table-cell >
                  <fo:block text-align="right"
                            font-size="9pt">
                    <fo:block>
                      <xsl:apply-templates select="referencelibelle"/>
                      <xsl:apply-templates select="reference"/>
                    </fo:block>

                    <fo:block font-family="Code 128"
                              font-size="20pt">
                      <xsl:apply-templates select="codebarre"/>
                    </fo:block>

                    <fo:block>
                      <xsl:apply-templates select="refelecteurprintstandard"/>
                    </fo:block>
                  </fo:block>
                </fo:table-cell>
              </fo:table-row>

            </fo:table-body>
          </fo:table>
        </fo:block>
      </fo:block>
    </fo:block-container>
  </xsl:template>

  <xsl:template match="piedpagescrutin">
    <xsl:param name="displaynumerotation" />
    <xsl:param name="firstpage" />

    <fo:block>
      <fo:table>

        <fo:table-column column-width="30mm"/>
        <fo:table-column column-width="140mm"/>
        <fo:table-column column-width="30mm"/>

        <fo:table-body>
          <fo:table-row>
            <fo:table-cell>
              <fo:block>
              </fo:block>
            </fo:table-cell>
            <fo:table-cell>
              <fo:block text-align="center"
                        font-size="9pt">
                <xsl:if test="$firstpage = 'true'">
                  <xsl:attribute name="color">White</xsl:attribute>
                </xsl:if>
                XXX_NUM_XXX
                <xsl:if test="$firstpage = 'true'">0</xsl:if>
                <xsl:if test="$firstpage = 'false'">1</xsl:if>
              </fo:block>
            </fo:table-cell>
            <fo:table-cell>
              <fo:block text-align="right"
                font-size="8pt"
                margin-right="0mm">
                <xsl:if test="$displaynumerotation = 'true'">
                  XXX_NUM2
                </xsl:if>
              </fo:block>
            </fo:table-cell>
          </fo:table-row>
        </fo:table-body>
      </fo:table>

    </fo:block>

  </xsl:template>

  <xsl:template name="page_blanche">
    <fo:static-content flow-name="xsl-region-before-blank">
      <xsl:call-template name="filigrane" />
      <!-- Permet de centrer verticalement le block d'après -->
      <fo:block-container height="140mm">
        <fo:block></fo:block>
      </fo:block-container>

      <fo:block font-size="9pt"
                text-align="center">

        <fo:block>
          <fo:inline >
            Cette page a été intentionnellement laissée vide.
          </fo:inline>
        </fo:block>

        <fo:block>
          <fo:inline>
            Diese Seite wurde bewusst leer gelassen.
          </fo:inline>
        </fo:block>

      </fo:block>
    </fo:static-content>

    <fo:static-content flow-name="xsl-region-after-blank">
      <fo:block></fo:block>
    </fo:static-content>
  </xsl:template>

  <xsl:template name="filigrane">
    <fo:block-container position="fixed"
                        top="1mm"
                        left="1mm"
                        width="208mm"
                        height="295mm">
      <fo:block white-space="pre">
        <fo:instream-foreign-object>
          <svg xmlns="http://www.w3.org/2000/svg"
              xmlns:xlink="http://www.w3.org/1999/xlink"
              xml:space="preserve"
              width="208mm"
              height="295mm">
                        <text x="-224mm"
                y="168mm"
                transform="rotate(-55)"
                style="stroke:none; fill:#d0d0d0;"
                font-size="22"><xsl:value-of select="/documents/document/watermark" /></text>
                    </svg>
        </fo:instream-foreign-object>
      </fo:block>
    </fo:block-container>
  </xsl:template>

</xsl:stylesheet>
