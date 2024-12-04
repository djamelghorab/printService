<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPageFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresseFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocCodesFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.IndexRecordFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.TableauVotationsFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.TableauElectionsFo.xsl" />

	<!-- Variables -->

	<xsl:variable name="debug" select="/documents/@debug" />

	<!-- Attribute-sets -->

	<xsl:attribute-set name="page.attributes">
		<xsl:attribute name="page-width">210mm</xsl:attribute>
		<xsl:attribute name="page-height">297mm</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="first.page.attributes" use-attribute-sets="page.attributes">
		<xsl:attribute name="margin-left">17mm</xsl:attribute>
		<xsl:attribute name="margin-right">17mm</xsl:attribute>
		<xsl:attribute name="margin-top">0mm</xsl:attribute>
		<xsl:attribute name="margin-bottom">10mm</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="other.page.attributes" use-attribute-sets="page.attributes">
		<xsl:attribute name="margin-left">17mm</xsl:attribute>
		<xsl:attribute name="margin-right">17mm</xsl:attribute>
		<xsl:attribute name="margin-top">11mm</xsl:attribute>
		<xsl:attribute name="margin-bottom">10mm</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="debug.color.red">
		<xsl:attribute name="background-color">
			<xsl:if test="$debug='false'">transparent</xsl:if>
			<xsl:if test="$debug='true'">red</xsl:if>
		</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="debug.color.blue">
		<xsl:attribute name="background-color">
			<xsl:if test="$debug='false'">transparent</xsl:if>
			<xsl:if test="$debug='true'">blue</xsl:if>
		</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="debug.color.green">
		<xsl:attribute name="background-color">
			<xsl:if test="$debug='false'">transparent</xsl:if>
			<xsl:if test="$debug='true'">green</xsl:if>
		</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="debug.color.orange">
		<xsl:attribute name="background-color">
			<xsl:if test="$debug='false'">transparent</xsl:if>
			<xsl:if test="$debug='true'">orange</xsl:if>
		</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="debug.color.yellow">
		<xsl:attribute name="background-color">
			<xsl:if test="$debug='false'">transparent</xsl:if>
			<xsl:if test="$debug='true'">yellow</xsl:if>
		</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="debug.color.pink">
		<xsl:attribute name="background-color">
			<xsl:if test="$debug='false'">transparent</xsl:if>
			<xsl:if test="$debug='true'">pink</xsl:if>
		</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="global.page.style">
		<xsl:attribute name="font-family">Helvetica, Arial</xsl:attribute>
		<xsl:attribute name="font-selection-strategy">character-by-character</xsl:attribute>
	</xsl:attribute-set>

	<!-- Templates -->

	<!-- Match documents -->
	<xsl:template match="documents">
		<fo:root xmlns:fo="http://www.w3.org/1999/XSL/Format"
				 xsl:use-attribute-sets="global.page.style">
			<fo:layout-master-set>

				<fo:simple-page-master master-name="coverpage"
									   page-height="297mm"
									   page-width="210mm"
									   margin-left="17mm"
									   margin-right="17mm">

					<fo:region-body margin-top="0mm"
									margin-bottom="0mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_banner_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

				</fo:simple-page-master>

				<fo:simple-page-master xsl:use-attribute-sets="first.page.attributes"
									   master-name="firstpage">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="7mm"
									margin-bottom="10mm"/>

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-after region-name="xsl-region-after"
									 xsl:use-attribute-sets="debug.color.blue"
									 display-align="before"
									 extent="10mm"/>
				</fo:simple-page-master>

				<fo:page-sequence-master master-name="remainingpage">
					<fo:repeatable-page-master-alternatives>

						<fo:conditional-page-master-reference page-position="first"
															  odd-or-even="even"
															  blank-or-not-blank="not-blank"
															  master-reference="remainingpagefirsteven"/>

						<fo:conditional-page-master-reference page-position="first"
															  odd-or-even="odd"
															  blank-or-not-blank="not-blank"
															  master-reference="remainingpagefirstodd"/>

						<fo:conditional-page-master-reference odd-or-even="even"
															  blank-or-not-blank="not-blank"
															  master-reference="remainingpageeven"/>

						<fo:conditional-page-master-reference odd-or-even="odd"
															  blank-or-not-blank="not-blank"
															  master-reference="remainingpageodd"/>

						<fo:conditional-page-master-reference blank-or-not-blank="blank"
															  master-reference="remainingpageblank"/>
					</fo:repeatable-page-master-alternatives>
				</fo:page-sequence-master>

				<fo:simple-page-master xsl:use-attribute-sets="other.page.attributes"
									   master-name="remainingpagefirsteven">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="35mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-even"
									  extent="35mm"/>

					<fo:region-after xsl:use-attribute-sets="debug.color.blue"
									 region-name="xsl-region-after-first-even"
									 display-align="before"
									 extent="10mm"/>

				</fo:simple-page-master>

				<fo:simple-page-master xsl:use-attribute-sets="other.page.attributes"
									   master-name="remainingpagefirstodd">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="65.5mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-first-odd"
									  extent="65.5mm" />

					<fo:region-after xsl:use-attribute-sets="debug.color.blue"
									 region-name="xsl-region-after-first-odd"
									 display-align="before"
									 extent="10mm" />

				</fo:simple-page-master>

				<fo:simple-page-master xsl:use-attribute-sets="other.page.attributes"
									   master-name="remainingpageeven">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="35mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>


					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-even"
									  extent="35mm" />

					<fo:region-after xsl:use-attribute-sets="debug.color.blue"
									 region-name="xsl-region-after-even"
									 display-align="before"
									 extent="10mm"/>

				</fo:simple-page-master>

				<fo:simple-page-master xsl:use-attribute-sets="other.page.attributes"
									   master-name="remainingpageodd">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="35mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-odd"
									  extent="35mm"/>

					<fo:region-after xsl:use-attribute-sets="debug.color.blue"
									 region-name="xsl-region-after-odd"
									 display-align="before"
									 extent="10mm"/>

				</fo:simple-page-master>

				<fo:simple-page-master xsl:use-attribute-sets="other.page.attributes"
									   master-name="remainingpageblank">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="200mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-blank"
									  extent="200mm"/>

					<fo:region-after xsl:use-attribute-sets="debug.color.blue"
									 region-name="xsl-region-after-blank"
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

	<!-- Match document -->
	<xsl:template match="document">

		<fo:page-sequence master-reference="firstpage">

			<fo:flow flow-name="xsl-region-body">

				<xsl:apply-templates select="firstpage"/>

				<!--
        20161104
        Permet d'insérer une bordure tout autour des adresses
        qui correspond à la place à disposition visible à travers
        l'enveloppe.
        -->
				<xsl:if test="$debug='true'">
					<fo:block-container position="absolute"
										top="20mm"
										left="18mm - 17mm"
										height="51mm"
										width="71mm"
										border="1px solid Brown">
						<fo:block color="Brown">Masque envoi</fo:block>
					</fo:block-container>
				</xsl:if>

			</fo:flow>

		</fo:page-sequence>

		<!--
    20170213
    Le nombre de pages d'un certificat de capacité doit être pair.
    Ici on spécifie impair car il y a la firstpage qui est ajouté.
    -->
		<fo:page-sequence master-reference="remainingpage"
						  force-page-count="odd">
			<xsl:apply-templates select="remainingpage"/>
		</fo:page-sequence>

	</xsl:template>

	<xsl:template match="firstpage">

		<fo:block-container height="4mm">
			<xsl:apply-templates select="indexrecord" />
		</fo:block-container>

		<!-- Header -->
		<xsl:apply-templates select="cartedevote" />
		<xsl:apply-templates select="blocadresses" />
		<xsl:apply-templates select="blocadressecommune" />

		<!-- Body -->
		<fo:block-container xsl:use-attribute-sets="debug.color.yellow"
							height="142mm">

			<fo:block xsl:use-attribute-sets="debug.color.green"
					  text-align="justify">
				<xsl:apply-templates select="instructions1" />
				<fo:block linefeed-treatment="preserve">
					<xsl:text>&#10;</xsl:text>
				</fo:block>
			</fo:block>

			<fo:block xsl:use-attribute-sets="debug.color.red"
					  text-align="justify">
				<xsl:apply-templates select="instructions2" />
				<fo:block linefeed-treatment="preserve">
					<xsl:text>&#10;</xsl:text>
				</fo:block>
			</fo:block>

			<fo:block xsl:use-attribute-sets="debug.color.orange"
					  text-align="justify">
				<xsl:apply-templates select="instructions3" />
				<fo:block linefeed-treatment="preserve">
					<xsl:text>&#10;</xsl:text>
				</fo:block>
			</fo:block>

		</fo:block-container>
	</xsl:template>

	<xsl:template match="cartedevote">
		<fo:block-container xsl:use-attribute-sets="debug.color.green"
							height="18mm">
			<fo:block>
				<fo:table table-layout="fixed">
					<fo:table-column column-width="18mm"/>
					<fo:table-column column-width="70mm"/>
					<fo:table-column column-width="88mm"/>
					<fo:table-body>
						<fo:table-row>

							<fo:table-cell>
								<fo:block margin-left="2mm"
										  margin-top="0.1mm">
									<!-- margin-top léger afin d'aligner le haut du écusson avec le haut des lettres -->
									<fo:external-graphic src="{imagecommune}"
														 content-height="16mm"
														 content-width="13mm"/>
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block margin-left="4mm"
										  font-size="14pt"
										  font-weight="bold">
									<xsl:apply-templates select="libellecanton" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block font-size="9pt"
										  text-align="right">
									<!-- 20180205
                  Les codes barres 128 ont des zones de silence (blanc) en début et en fin.
                  Afin de donner l'impression que le code barre est aligné à droite avec le
                  reste du contenu, on ajouter un margin-right négatif.-->
									<fo:block font-family="Code 128"
											  font-size="20pt"
											  margin-right="-1.4mm">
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
		</fo:block-container>
	</xsl:template>


	<xsl:template match="blocadresses">
		<fo:block-container xsl:use-attribute-sets="debug.color.orange"
						height="61mm">
			<fo:block>
				<fo:table table-layout="fixed">
					<fo:table-column column-width="88mm"/>
					<fo:table-column column-width="88mm"/>
					<fo:table-body>
						<fo:table-row>

							<fo:table-cell>
								<xsl:apply-templates select="blocadresseleft" />
							</fo:table-cell>

							<fo:table-cell>
								<xsl:apply-templates select="blocadresseright" />
							</fo:table-cell>

						</fo:table-row>
					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="blocadresseleft">
		<fo:block-container xsl:use-attribute-sets="debug.color.blue"
							height="9mm">
			<fo:block margin-left="2mm">
				<xsl:apply-templates select="blocadresse/blocpppriority" />
			</fo:block>
		</fo:block-container>
		<fo:block-container xsl:use-attribute-sets="debug.color.yellow"
							height="34mm" width="74mm">
			<fo:block font-size="10pt"
					  margin-left="2mm"
					  margin-top="1mm"
					  border-top="1px solid black"
					  padding-top="3mm">

				<xsl:apply-templates select="blocadresse">
					<xsl:with-param name="width" select="'70mm'" />
					<xsl:with-param name="left_dmc_width" select="'54mm'" />
				</xsl:apply-templates>

			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="blocpppriority">
		<fo:table>
			<fo:table-column column-width="35mm"/>
			<fo:table-column column-width="35mm"/>
			<fo:table-body start-indent="0mm">
				<fo:table-row>

					<fo:table-cell >
						<fo:block-container xsl:use-attribute-sets="debug.color.red"
											height="9mm"
											border="1px solid black"
											padding="-1px"
											display-align="center">
							<fo:block>
								<fo:table start-indent="1px">
									<fo:table-column column-width="15mm - 1px"/>
									<fo:table-column column-width="20mm - 1px"/>
									<fo:table-body>
										<fo:table-row>

											<fo:table-cell xsl:use-attribute-sets="debug.color.pink">
												<fo:block font-size="16pt"
														  font-weight="bold"
														  text-align="center"
														  start-indent="1px">
													<xsl:value-of select="pp"/>
												</fo:block>
											</fo:table-cell>

											<fo:table-cell xsl:use-attribute-sets="debug.color.yellow">
												<fo:block font-size="7pt"
														  margin-left="1mm">
													<xsl:value-of select="ppnpa"/>
												</fo:block>
											</fo:table-cell>

										</fo:table-row>
									</fo:table-body>
								</fo:table>
							</fo:block>
						</fo:block-container>
					</fo:table-cell>

					<fo:table-cell>
						<fo:block-container xsl:use-attribute-sets="debug.color.pink"
											height="9mm">
							<fo:block font-size="0mm" text-align="right">
								<fo:external-graphic src="{imageallerpriority}"
													 content-height="9mm"/>
							</fo:block>
						</fo:block-container>
					</fo:table-cell>

				</fo:table-row>
			</fo:table-body>
		</fo:table>
	</xsl:template>

	<xsl:template match="blocadresseright">
		<fo:block text-align="right">
			<fo:block xsl:use-attribute-sets="debug.color.orange"
					  font-size="14pt"
					  font-weight="bold">
				<fo:block>
					<xsl:value-of select="libellede"/>
				</fo:block>
				<fo:block>
					<xsl:value-of select="libelle"/>
				</fo:block>
				<fo:block>
					<xsl:value-of select="libelleit"/>
				</fo:block>
			</fo:block>
			<fo:block xsl:use-attribute-sets="debug.color.red"
					  margin-top="7mm"
					  font-size="10pt">
				<fo:block>
					<xsl:value-of select="votationduabstimmungvom"/>
				</fo:block>
				<fo:block>
					<xsl:value-of select="datescrutin"/>
				</fo:block>
			</fo:block>
		</fo:block>
	</xsl:template>

	<xsl:template match="blocadressecommune">
		<fo:block-container height="42mm">
			<fo:block>
				<fo:table table-layout="fixed">
					<fo:table-column column-width="88mm"/>
					<fo:table-column column-width="88mm"/>
					<fo:table-body>
						<fo:table-row>

							<fo:table-cell>
								<xsl:apply-templates select="blocadressecommuneleft" />
							</fo:table-cell>

							<fo:table-cell>
								<fo:block></fo:block>
								<xsl:apply-templates select="blocadressecommuneright" />
							</fo:table-cell>

						</fo:table-row>
					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="blocadressecommuneleft">
		<fo:block-container width="88mm"
							height="29mm"
							padding="-1px"
							border="1px solid black">
			<fo:block margin-left="2mm"
					  margin-right="2mm"
				  margin-top="3mm">
				<fo:block font-size="10pt">
					<xsl:value-of select="declarationerklarung"/>
				</fo:block>
				<fo:block margin-top="2mm"
						  font-size="8pt">
					<xsl:value-of select="jevoteparcorrespondance"/>
				</fo:block>
				<fo:block margin-top="7mm"
						  border-top="0.5px solid black"
						  padding-top="1.2mm"
						 font-size="8pt">
					<xsl:value-of select="signatureunterscrift"/>
				</fo:block>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="blocadressecommuneright">
		<fo:block-container xsl:use-attribute-sets="debug.color.green"
							height="38mm">
			<fo:block xsl:use-attribute-sets="debug.color.yellow"
					  font-size="10pt"
					  linefeed-treatment="preserve"
					  margin-left="28mm"
					  margin-right="2mm">
				<xsl:value-of select="adressederetour"/>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="instructionparagraph">

		<!--20180223
    Cela permet de mettre un retrait à la ligne qui est de même hauteur qu'une ligne.
    Ainsi l'alignement est élégant entre la leftinstruction et rightinstruction. -->
		<xsl:choose>
			<xsl:when test="@position = 'first'">
			</xsl:when>
			<xsl:otherwise>
				<xsl:element name="fo:block">
					<xsl:attribute name="font-size">10pt</xsl:attribute>
					<xsl:attribute name="linefeed-treatment">preserve</xsl:attribute>
					<xsl:text>&#10;</xsl:text>
				</xsl:element>
			</xsl:otherwise>
		</xsl:choose>

		<fo:block font-size="10pt"
				  linefeed-treatment="preserve">

			<xsl:if test="@font-weight='bolder'">
				<xsl:attribute name="font-weight">bold</xsl:attribute>
			</xsl:if>

			<xsl:if test="@font-size='bigger'">
				<xsl:attribute name="font-size">12pt</xsl:attribute>
			</xsl:if>

			<xsl:apply-templates/>


		</fo:block>

	</xsl:template>

	<xsl:template match="instuctioninline">
		<fo:inline font-size="10pt"
				  linefeed-treatment="preserve">

			<xsl:if test="@font-weight='bolder'">
				<xsl:attribute name="font-weight">bold</xsl:attribute>
			</xsl:if>

			<xsl:if test="@font-size='bigger'">
				<xsl:attribute name="font-size">12pt</xsl:attribute>
			</xsl:if>

			<xsl:apply-templates/>
		</fo:inline>
	</xsl:template>

	<!-- Fonction permettant d'insérer des ZWSP entre les caractères (selon le pas)
      Le but est de permettre un retour à la ligne élégant lorsque le
      le texte arrive au bout d'une cellule par exemple. -->
	<xsl:template name="insere-zero-width-space">
		<xsl:param name="data" />
		<xsl:param name="pas" />
		<xsl:param name="compteur" select="1"/>
		<xsl:choose>
			<xsl:when test="$compteur &lt; string-length($data)">
				<xsl:value-of select='concat(substring($data,$compteur,$pas),"&#8203;")'/>
				<xsl:call-template name="insere-zero-width-space">
					<xsl:with-param name="data" select="$data"/>
					<xsl:with-param name="compteur" select="$compteur+$pas"/>
					<xsl:with-param name="pas" select="$pas"/>
				</xsl:call-template>
			</xsl:when>
		</xsl:choose>
	</xsl:template>

	<xsl:template match="header">
		<fo:table>

			<fo:table-column column-width="auto"/>
			<fo:table-body>
				<!-- 1st row -->
				<fo:table-row>
					<fo:table-cell>
						<fo:block font-size="12pt"
								  font-weight="bold">
							<xsl:value-of select="voteelectronique" />
							<fo:block linefeed-treatment="preserve">
								<xsl:text>&#10;</xsl:text>
							</fo:block>
						</fo:block>
					</fo:table-cell>
				</fo:table-row>

				<!-- 2nd row -->
				<fo:table-row>
					<fo:table-cell font-size="10pt">
						<fo:block>
							<fo:block>
								<fo:inline>
									<xsl:value-of select="accesadresseguichet" />
								</fo:inline>
								<fo:block linefeed-treatment="preserve">
									<xsl:text>&#10;</xsl:text>
								</fo:block>
							</fo:block>
							<fo:block>
								<fo:inline>
									<xsl:value-of select="empreintelibelle" />
								</fo:inline>
							</fo:block>
							<fo:block>
								<fo:inline>
									<xsl:value-of select="empreinte" />
								</fo:inline>
								<fo:block linefeed-treatment="preserve">
									<xsl:text>&#10;</xsl:text>
								</fo:block>
							</fo:block>
						</fo:block>
					</fo:table-cell>
				</fo:table-row>

				<!-- 3rd row -->
				<fo:table-row>
					<fo:table-cell>
						<xsl:apply-templates select="bloccodes">
							<xsl:with-param name="bloc_width_1" select="'82mm'" />
							<xsl:with-param name="bloc_width_2" select="'37mm'" />
							<xsl:with-param name="bloc_width_3" select="'41mm'" />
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

			</fo:table-body>
		</fo:table>
	</xsl:template>

	<xsl:template match="imagearrowup">
		<fo:table-cell>
			<fo:external-graphic src="{.}"
								  content-width="4mm"
								  content-height="5mm"
								  scaling="non-uniform" />
		</fo:table-cell>
	</xsl:template>

	<xsl:template match="remainingpage">

		<fo:static-content flow-name="xsl-region-before-first-odd">
			<fo:block>
				<xsl:apply-templates select="header" />
			</fo:block>
		</fo:static-content>

		<xsl:variable name="startevenorodd" select="../../coverpage/pagenumberstartevenorodd" />

		<fo:static-content flow-name="xsl-region-before-odd">
			<xsl:apply-templates select="entetescrutin">
				<xsl:with-param name="displayindexrecord" select="'false'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-before-even">
			<xsl:apply-templates select="entetescrutin">
				<xsl:with-param name="displayindexrecord" select="'true'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-after-first-odd">
			<xsl:call-template name="piedpagesecondepage" />
		</fo:static-content>

		<xsl:call-template name="page_blanche" />

		<fo:flow flow-name="xsl-region-body">


			<!-- Textes légaux et Titre code de vérification: la taille est dynamique et ne peut plus rester dans l'en-tête-->

			<fo:block-container font-size="10pt"
								linefeed-treatment="preserve"
								span="all"
								text-align="justify">

				<fo:block>
					<xsl:text>&#10;</xsl:text>
				</fo:block>

				<fo:block>
					<xsl:value-of select="legalinformation/info[@language='DE']" />
				</fo:block>

				<fo:block>
					<xsl:text>&#10;</xsl:text>
				</fo:block>

				<fo:block>
					<xsl:value-of select="legalinformation/info[@language='FR']" />
				</fo:block>

				<fo:block>
					<xsl:text>&#10;</xsl:text>
				</fo:block>

				<fo:block>
					<xsl:value-of select="legalinformation/info[@language='IT']" />
				</fo:block>

				<fo:block>
					<xsl:text>&#10;</xsl:text>
				</fo:block>

				<fo:block>

					<fo:table>
						<fo:table-column column-width="25mm"/>
						<fo:table-column column-width="auto"/>
						<fo:table-body>
							<fo:table-row display-align="center">
								<fo:table-cell>

									<fo:block text-align="center">
										<fo:external-graphic src="{imagecodedeverification}"
															 content-width="10mm"
															 content-height="10mm"
															 scaling="non-uniform"/>
									</fo:block>

								</fo:table-cell>
								<fo:table-cell>

									<fo:block font-size="12pt"
											  font-weight="bold">
										<xsl:value-of select="voustrouverez" />
									</fo:block>

								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>

					<fo:block linefeed-treatment="preserve">
						<xsl:text>&#10;</xsl:text>
					</fo:block>

				</fo:block>

				<fo:block margin-left="8mm"
						  linefeed-treatment="preserve">
					<fo:block>
						<xsl:value-of select="textVerificationCodes/de" />
					</fo:block>

					<fo:block>
						<xsl:value-of select="textVerificationCodes/fr" />
					</fo:block>

					<fo:block>
						<xsl:value-of select="textVerificationCodes/it" />
					</fo:block>
				</fo:block>

				<fo:block>
					<xsl:text>&#10;</xsl:text>
				</fo:block>
			</fo:block-container>

			<!-- Tableau votations -->

			<xsl:apply-templates select="votations" >
				<xsl:with-param name="show_libelle_title_before_header" select="'true'" />
				<xsl:with-param name="show_libelle" select="'false'"/>
				<xsl:with-param name="col_num_width" select="'35mm'"/>
				<xsl:with-param name="col_oui_width" select="'23mm'"/>
				<xsl:with-param name="col_non_width" select="'26mm'"/>
				<xsl:with-param name="col_blanc_width" select="'34mm'"/>
				<xsl:with-param name="col_initiative_width" select="'26mm'"/>
				<xsl:with-param name="col_contre_projet_width" select="'32mm'"/>
				<xsl:with-param name="font_size" select="'10pt'"/>
				<xsl:with-param name="text_align" select="'left'"/>
				<xsl:with-param name="text_num_weight" select="'normal'"/>
			</xsl:apply-templates>

			<!-- Tableau élections -->

			<xsl:apply-templates select="elections">
				<xsl:with-param name="cumul_debut" select="entetescrutin/cumuldebut" />
				<xsl:with-param name="entete_avec_liste" select="'true'" />
				<xsl:with-param name="col_code_solo_width" select="'18mm'" />
				<xsl:with-param name="col_1x_2x_width" select="'13mm'" />
			</xsl:apply-templates>

			<!--20170405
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
		<xsl:param name="displayindexrecord" />

		<fo:block>

			<fo:block-container height="9mm">

				<fo:block text-align="left"
						  padding-top="2mm"
						  padding-bottom="3mm"
						  white-space-collapse="false">
					<xsl:if test="$displayindexrecord = 'true'">
						<xsl:apply-templates select="../indexrecord" />
					</xsl:if>
				</fo:block>
			</fo:block-container>

			<fo:block font-size="11pt">

				<fo:table table-layout="fixed">
					<fo:table-column column-width="50%"/>
					<fo:table-column column-width="50%"/>

					<fo:table-body>

						<fo:table-row>

							<fo:table-cell number-rows-spanned="2">
								<fo:block font-weight="bold">
									<fo:block>
										<xsl:apply-templates select="genre"/>
									</fo:block>
									<fo:block>
										<xsl:apply-templates select="nomprenom"/>
									</fo:block>
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell>
								<fo:block text-align="right"
										  margin-right="8mm"
										  font-size="9pt">
									<!-- 20180205
                  Les codes barres 128 ont des zones de silence (blanc) en début et en fin.
                  Afin de donner l'impression que le code barre est aligné à droite avec le
                  reste du contenu, on ajouter un margin-right négatif.-->

									<!-- 20190510
                  La margin-top négative permet de donner l'illusion d'avoir un alignement
                  entre le haut du texte sur la gauche et le haut du code barre.-->
									<fo:block font-family="Code 128"
											  font-size="20pt"
											  margin-right="-1.4mm"
											  margin-top="-1mm">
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
	</xsl:template>

	<xsl:template name="piedpagesecondepage">
		<fo:block-container>
			<fo:block>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template name="page_blanche">
		<fo:static-content flow-name="xsl-region-before-blank">
			<!--Permet de centrer verticalement le block d'après-->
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

</xsl:stylesheet>
