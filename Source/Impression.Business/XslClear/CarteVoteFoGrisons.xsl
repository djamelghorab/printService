<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPageFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresseFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocCodesFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.IndexRecordFo.xsl" />

	<!-- Variables -->

	<xsl:variable name="debug" select="/documents/@debug" />

	<!-- Attribute-sets -->

	<xsl:attribute-set name="page.attributes">
		<xsl:attribute name="page-width">210mm</xsl:attribute>
		<xsl:attribute name="page-height">297mm</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="first.page.attributes" use-attribute-sets="page.attributes">
		<xsl:attribute name="margin-left">12mm</xsl:attribute>
		<xsl:attribute name="margin-right">12mm</xsl:attribute>
		<xsl:attribute name="margin-top">0mm</xsl:attribute>
		<xsl:attribute name="margin-bottom">0mm</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="other.page.attributes" use-attribute-sets="page.attributes">
		<xsl:attribute name="margin-left">12mm</xsl:attribute>
		<xsl:attribute name="margin-right">12mm</xsl:attribute>
		<xsl:attribute name="margin-top">0mm</xsl:attribute>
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
									margin-top="0mm"
									margin-bottom="0mm"/>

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
									margin-top="10mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-even"
									  extent="10mm"/>

					<fo:region-after xsl:use-attribute-sets="debug.color.blue"
									 region-name="xsl-region-after-first-even"
									 display-align="before"
									 extent="10mm"/>

				</fo:simple-page-master>

				<fo:simple-page-master xsl:use-attribute-sets="other.page.attributes"
									   master-name="remainingpagefirstodd">

					<fo:region-body xsl:use-attribute-sets="debug.color.pink"
									margin-top="10mm"
									margin-bottom="10mm"
									column-count="2"
									column-gap="4mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_blanc_s) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before xsl:use-attribute-sets="debug.color.blue"
									  region-name="xsl-region-before-first-odd"
									  extent="10mm" />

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
												  left="20mm - 12mm"
												  height="50mm"
												  width="70mm"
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

		<fo:block-container xsl:use-attribute-sets="debug.color.orange"
							height="10mm">
			<xsl:apply-templates select="indexrecord" />
		</fo:block-container>

		<!-- Header -->
		<xsl:apply-templates select="cartedevote" />
		<xsl:apply-templates select="blocadresses" />
		<xsl:apply-templates select="instructionsevoting" />
		<xsl:apply-templates select="instructionsvotation" />

		<fo:block-container xsl:use-attribute-sets="debug.color.green"
							height="35mm">
			<fo:block padding-bottom="5mm">
				<xsl:apply-templates select="bloccodes">
					<xsl:with-param name="bloc_width_1" select="'84mm'" />
					<xsl:with-param name="bloc_width_2" select="'39mm'" />
					<xsl:with-param name="bloc_width_3" select="'43mm'" />
					<xsl:with-param name="arrow_width" select="'10mm'" />
					<xsl:with-param name="font_family" select="'Helvetica'" />
					<xsl:with-param name="font_size" select="'9pt'"/>
					<xsl:with-param name="font_weight_title" select="'normal'"/>
					<xsl:with-param name="arrow_image_content_height" select="'15mm'"/>
					<xsl:with-param name="arrow_image_margin" select="'2mm'"/>
					<xsl:with-param name="arrow_image_scaling_shoud_be_non_uniform" select="'false'"/>
				</xsl:apply-templates>
			</fo:block>
		</fo:block-container>


		<fo:block-container xsl:use-attribute-sets="debug.color.orange"
							height="27mm">
			<fo:block font-size="7pt"
					  line-height="4mm">
				<fo:table table-layout="fixed">
					<fo:table-column column-width="56mm" />
					<fo:table-column column-width="9mm" />
					<fo:table-column column-width="56mm" />
					<fo:table-column column-width="9mm" />
					<fo:table-column column-width="56mm" />
					<fo:table-body>
						<fo:table-row>
							<fo:table-cell>
								<fo:block>
									<fo:block font-weight="bold">
										<xsl:apply-templates select="support/titre" />
									</fo:block>
									<xsl:apply-templates select="support/ligne" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell number-columns-spanned="3">
								<fo:block></fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block>
									<fo:block font-weight="bold">
										<xsl:apply-templates select="adressedecontact/titre" />
									</fo:block>
									<xsl:apply-templates select="adressedecontact/ligne" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>
					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>
		<!--<xsl:apply-templates select="blocadressecommune" />-->

	</xsl:template>

	<xsl:template match="cartedevote">
		<fo:block-container xsl:use-attribute-sets="debug.color.green"
								height="15mm">
			<fo:block>
				<fo:table table-layout="fixed">
					<fo:table-column column-width="8mm"/>
					<fo:table-column column-width="85mm"/>
					<fo:table-column column-width="93mm"/>
					<fo:table-body>
						<fo:table-row>

							<fo:table-cell>
								<fo:block></fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block font-size="0pt">
									<fo:external-graphic src="{imagecommune}"
														 content-height="13mm"
														 content-width="70mm" />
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
							height="60mm">
			<fo:block>
				<fo:table table-layout="fixed">
					<fo:table-column column-width="8mm"/>
					<fo:table-column column-width="85mm"/>
					<fo:table-column column-width="93mm"/>
					<fo:table-body>
						<fo:table-row>

							<fo:table-cell>
								<fo:block></fo:block>
							</fo:table-cell>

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
			<fo:block>
				<xsl:apply-templates select="blocadresse/blocpppriority" />
			</fo:block>
		</fo:block-container>
		<fo:block-container xsl:use-attribute-sets="debug.color.yellow"
								height="50mm" width="70mm">
			<fo:block font-size="10pt"
							margin-top="1mm"
							border-top="1px solid black"
							padding-top="3mm">

				<xsl:apply-templates select="blocadresse">
					<xsl:with-param name="width" select="'70mm'" />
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
																				  margin-left="1mm"
													  linefeed-treatment="preserve">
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
							font-size="12pt"
							font-weight="bold">
				<fo:block>
					<xsl:value-of select="libellede"/>
				</fo:block>
				<fo:block>
					<xsl:value-of select="libellero"/>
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

	<xsl:template match="instructionsevoting">
		<fo:block-container xsl:use-attribute-sets="debug.color.green"
							height="95mm">
			<fo:block>

				<fo:table table-layout="fixed">
					<fo:table-column column-width="56mm" />
					<fo:table-column column-width="9mm" />
					<fo:table-column column-width="56mm" />
					<fo:table-column column-width="9mm" />
					<fo:table-column column-width="56mm" />
					<fo:table-body>

						<fo:table-row>
							<fo:table-cell>
								<fo:block linefeed-treatment="preserve">
									<xsl:apply-templates select="instructionevoting[@language='DE']" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block linefeed-treatment="preserve">
									<xsl:apply-templates select="instructionevoting[@language='RM']" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block linefeed-treatment="preserve">
									<xsl:apply-templates select="instructionevoting[@language='IT']" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell number-columns-spanned="5">
								<fo:block font-size="11pt"
										  font-weight="bold"
										  text-align="center"
										  margin-top="6mm"
										  margin-bottom="6mm">
									<xsl:value-of select="../cartedevote/datesheuresouvertureurneelectronique" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell>
								<fo:block>
									<xsl:apply-templates select="instructionevoting[@language='DE']/informationsfermetureurne" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block>
									<xsl:apply-templates select="instructionevoting[@language='RM']/informationsfermetureurne" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block>
									<xsl:apply-templates select="instructionevoting[@language='IT']/informationsfermetureurne" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell number-columns-spanned="5">
								<fo:block-container height="3mm">
									<fo:block>
									</fo:block>
								</fo:block-container>
							</fo:table-cell>
						</fo:table-row>

					</fo:table-body>
				</fo:table>

			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="instructionevoting">
		<fo:block-container font-size="10pt"
									text-align="justify">

			<fo:block font-size="12pt"
					  font-weight="bold"
					  margin-bottom="4.8mm">
				<xsl:value-of select="voteelectroniquetitre" />
			</fo:block>

			<fo:block-container height="30mm" margin-bottom="4.5mm">
				<fo:block>
					<xsl:value-of select="description"  />
				</fo:block>
			</fo:block-container>

			<fo:block-container height="9mm">
				<fo:block font-weight="bold"
						  text-align="start">
					<xsl:value-of select="dateshorairesouvertureurnetitre" />
				</fo:block>
			</fo:block-container>


		</fo:block-container>
	</xsl:template>

	<xsl:template match="instructionevoting/informationsfermetureurne">
		<fo:block-container font-size="10pt"
				text-align="justify">

			<fo:block>
				<xsl:apply-templates />
			</fo:block>
		</fo:block-container>

	</xsl:template>

	<xsl:template match="instructionsvotation">
		<fo:block-container xsl:use-attribute-sets="debug.color.orange"
							height="45mm">
			<fo:block>
				<fo:block font-size="0"
						  line-height="0"
						  text-align="center"
						  margin-bottom="2mm">
					<fo:external-graphic src="{imageqrcode}"
										 content-width="24mm"
										 content-height="24mm"/>
				</fo:block>

				<fo:block font-size="14pt"
						  font-weight="bold"
						  text-align="center"
						  margin-bottom="4mm">
					<xsl:apply-templates select="siteinternet" />
				</fo:block>

				<fo:inline-container>
					<fo:block text-align="center" font-size="8pt">
						<fo:inline>
							<xsl:apply-templates select="fingerprintlabel" />
						</fo:inline>
						<fo:inline>
							&#160;&#160;&#160;&#160;
						</fo:inline>
						<fo:inline font-weight="bold">
							<xsl:apply-templates select="fingerprint" />
						</fo:inline>
					</fo:block>
				</fo:inline-container>
			</fo:block>
		</fo:block-container>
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

	<xsl:template match="ligne">
		<fo:block>
			<xsl:apply-templates />
		</fo:block>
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
			<fo:block></fo:block>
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

			<fo:block-container height="9mm" background-color="#dce6f2" margin-bottom="5mm" span="all" >
				<fo:block>
					<fo:table table-layout="fixed">
						<fo:table-column column-width="auto" />
						<fo:table-body>
							<fo:table-row>
								<fo:table-cell display-align="center">
									<fo:block-container height="9mm">
										<fo:block font-size="12pt"
												  font-weight="bold"
												  text-align="center">
											<xsl:value-of select="voteelectronique" />
										</fo:block>
									</fo:block-container>
								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>
				</fo:block>
			</fo:block-container>

			<fo:block-container span="all">
				<fo:block padding-bottom="5mm"
						  font-size="9pt"
						  text-align="justify"
						  linefeed-treatment="preserve">
					<fo:table>
						<fo:table-column column-width="56mm"/>
						<fo:table-column column-width="9mm"/>
						<fo:table-column column-width="56mm"/>
						<fo:table-column column-width="9mm"/>
						<fo:table-column column-width="56mm"/>
						<fo:table-body>
							<fo:table-row>
								<fo:table-cell>
									<fo:block>
										<xsl:value-of select="legalinformation/info[@language='DE']" />
									</fo:block>
								</fo:table-cell>
								<fo:table-cell>
									<fo:block></fo:block>
								</fo:table-cell>
								<fo:table-cell>
									<fo:block>
										<xsl:value-of select="legalinformation/info[@language='RM']" />
									</fo:block>
								</fo:table-cell>
								<fo:table-cell>
									<fo:block></fo:block>
								</fo:table-cell>
								<fo:table-cell>
									<fo:block>
										<xsl:value-of select="legalinformation/info[@language='IT']" />
									</fo:block>
								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>
				</fo:block>
			</fo:block-container>

			<fo:block-container height="9mm" background-color="#dce6f2" margin-bottom="5mm" span="all">
				<fo:block>
					<fo:table table-layout="fixed">
						<fo:table-column column-width="10mm" />
						<fo:table-column column-width="auto" />
						<fo:table-column column-width="10mm" />
						<fo:table-body>
							<fo:table-row>
								<fo:table-cell display-align="center">
									<fo:block-container height="9mm">
										<fo:block margin-left="1mm">
											<fo:external-graphic src="{imagecodedeverification}"
																 content-width="7mm"
																 content-height="7mm"
																 scaling="non-uniform"
																 vertical-align="middle" />
										</fo:block>
									</fo:block-container>
								</fo:table-cell>
								<fo:table-cell display-align="center">
									<fo:block-container height="9mm">
										<fo:block font-size="12pt"
												  font-weight="bold"
												  text-align="center">
											<xsl:apply-templates select="voustrouverez" />
										</fo:block>
									</fo:block-container>
								</fo:table-cell>
								<fo:table-cell>
									<fo:block>
									</fo:block>
								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>
				</fo:block>
			</fo:block-container>

			<!-- Tableau votations -->

			<xsl:apply-templates select="votations" />

			<!-- Tableau élections -->

			<xsl:apply-templates select="elections">
				<xsl:with-param name="cumul_debut" select="entetescrutin/cumuldebut" />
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
                  entre le haut du texte sur la gauche et le haut du code barre OG -1.4.-->
									<fo:block font-family="Code 128"
											  font-size="20pt"
											  margin-right="-9.4mm"
											  margin-top="-1mm">
										<xsl:apply-templates select="codebarre"/>
									</fo:block>

									<fo:block margin-right="-8mm">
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
					<fo:inline>
						Diese Seite wurde bewusst leer gelassen.
					</fo:inline>
				</fo:block>

				<fo:block>
					<fo:inline>
						Questa pagina è vegnida laschada sapientivamain vida.
					</fo:inline>
				</fo:block>

				<fo:block>
					<fo:inline>
						Questa pagina è stata lasciata volutamente vuota.
					</fo:inline>
				</fo:block>

			</fo:block>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-after-blank">
			<fo:block></fo:block>
		</fo:static-content>
	</xsl:template>

	<xsl:attribute-set name="votation.title.cell.attributes">
		<xsl:attribute name="line-height">3.5mm</xsl:attribute>
		<xsl:attribute name="font-size">9pt</xsl:attribute>
		<xsl:attribute name="font-weight">bold</xsl:attribute>
		<xsl:attribute name="padding">0.6mm 0 0 0</xsl:attribute>
		<xsl:attribute name="margin">0 0 0 0</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="votation.label.cell.attributes">
		<xsl:attribute name="line-height">3.5mm</xsl:attribute>
		<xsl:attribute name="font-size">9pt</xsl:attribute>
		<xsl:attribute name="padding">0.5mm 0 0 0</xsl:attribute>
		<xsl:attribute name="margin">1mm 0 1mm 0</xsl:attribute>
	</xsl:attribute-set>

	<xsl:attribute-set name="votation.code.cell.attributes" use-attribute-sets="votation.label.cell.attributes">
		<xsl:attribute name="font-weight">bold</xsl:attribute>
		<xsl:attribute name="text-align">center</xsl:attribute>
	</xsl:attribute-set>

	<xsl:template match="votations">
		<xsl:apply-templates select="groupesVotations" />

	</xsl:template>

	<xsl:template match="groupesVotations">

		<xsl:apply-templates select="groupeVotation" />

	</xsl:template>

	<xsl:template match="groupeVotation">
		<xsl:param name="col_num_width" select="'12mm'" />
		<xsl:param name="col_space_width" select="'2mm'" />
		<xsl:param name="col_label_oui_width" select="'36mm'" />
		<xsl:param name="col_oui_width" select="'20mm'" />
		<xsl:param name="col_label_non_width" select="'36mm'" />
		<xsl:param name="col_non_width" select="'20mm'" />
		<xsl:param name="col_label_blanc_width" select="'36mm'" />
		<xsl:param name="col_blanc_width" select="'20mm'" />

		<fo:block linefeed-treatment="preserve"
					  span="all"
					  margin-bottom="5mm">

			<fo:table>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_num_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_space_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_label_oui_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_oui_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_space_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_label_non_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_non_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_space_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_label_blanc_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-column>
					<xsl:attribute name="column-width">
						<xsl:value-of select="$col_blanc_width" />
					</xsl:attribute>
				</fo:table-column>

				<fo:table-body>

					<fo:table-row keep-with-next.within-page="always">
						<fo:table-cell keep-together.within-page="always"
									   number-columns-spanned="10">
							<fo:block-container>
								<fo:block font-size="10pt"
									  font-weight="bold"
									  text-align="center"
									  padding-bottom="5mm">
									<xsl:value-of select="concat(votedescription/de, ' / ', votedescription/rm, ' / ', votedescription/it)" />
								</fo:block>
							</fo:block-container>
						</fo:table-cell>
					</fo:table-row>
					<fo:table-row keep-with-next.within-page="always">
						<fo:table-cell keep-together.within-page="always"
								 number-columns-spanned="10">
							<fo:block-container background-color="#dce6f2">
								<fo:block xsl:use-attribute-sets="votation.title.cell.attributes">
									<xsl:value-of select="headertitle/de" />
								</fo:block>
								<fo:block xsl:use-attribute-sets="votation.title.cell.attributes">
									<xsl:value-of select="headertitle/rm" />
								</fo:block>
								<fo:block xsl:use-attribute-sets="votation.title.cell.attributes">
									<xsl:value-of select="headertitle/it" />
								</fo:block>
							</fo:block-container>
						</fo:table-cell>
					</fo:table-row>

					<xsl:apply-templates select="votation" />
				</fo:table-body>
			</fo:table>

		</fo:block>

		<fo:block span="all"
				  padding-top="5mm">
			<xsl:if test="pagebreak = 'true'">
				<xsl:attribute name="page-break-after">always</xsl:attribute>
			</xsl:if>
		</fo:block>
		
	</xsl:template>

	<xsl:variable name="nb_minimum_objets_votation_groupes_meme_page" select="'3'" />

	<xsl:template match="votation">

		<xsl:variable name="border_top_value">
			<xsl:choose>
				<xsl:when test="position() = 1">
					<xsl:value-of select="'0px'" />
				</xsl:when>
				<xsl:otherwise>
					<xsl:value-of select="'1px solid black'" />
				</xsl:otherwise>
			</xsl:choose>
		</xsl:variable>

		<fo:table-row>

			<fo:table-cell keep-together.within-page="always">
				<xsl:attribute name="border-top">
					<xsl:value-of select="$border_top_value" />
				</xsl:attribute>

				<fo:block xsl:use-attribute-sets="votation.label.cell.attributes">
					<xsl:apply-templates select="no"/>
				</fo:block>
			</fo:table-cell>

			<!-- space -->
			<fo:table-cell keep-together.within-page="always">
				<fo:block></fo:block>
			</fo:table-cell>

			<fo:table-cell keep-together.within-page="always"
						   number-columns-spanned="8">
				<xsl:attribute name="border-top">
					<xsl:value-of select="$border_top_value" />
				</xsl:attribute>
				<fo:block xsl:use-attribute-sets="votation.label.cell.attributes">
					<fo:block>
						<xsl:apply-templates select="ballotquestiontitle/de"/>
					</fo:block>
					<fo:block>
						<xsl:apply-templates select="ballotquestiontitle/rm"/>
					</fo:block>
					<fo:block>
						<xsl:apply-templates select="ballotquestiontitle/it"/>
					</fo:block>
				</fo:block>
			</fo:table-cell>

		</fo:table-row>

		<fo:table-row display-align="center">

			<xsl:if test="position() &lt; $nb_minimum_objets_votation_groupes_meme_page">
				<xsl:attribute name="keep-with-next.within-page">always</xsl:attribute>
			</xsl:if>

			<!-- num -->
			<fo:table-cell keep-together.within-page="always">
				<fo:block xsl:use-attribute-sets="votation.label.cell.attributes">
				</fo:block>
			</fo:table-cell>

			<xsl:apply-templates select="answers" />

		</fo:table-row>
	</xsl:template>

	<xsl:template match="answers">

		<xsl:apply-templates select="answer" />

	</xsl:template>

	<xsl:template match="answer">

		<!-- space -->
		<fo:table-cell keep-together.within-page="always">
			<fo:block></fo:block>
		</fo:table-cell>

		<!-- label -->
		<fo:table-cell keep-together.within-page="always" >
			<fo:block xsl:use-attribute-sets="votation.label.cell.attributes">
				<xsl:choose>
					<xsl:when test="../../istiebreakquestion = 'true'">
						<fo:block>
							<xsl:apply-templates select="answerinfo/de"/>
						</fo:block>
						<fo:block>
							<xsl:apply-templates select="answerinfo/rm"/>
						</fo:block>
						<fo:block>
							<xsl:apply-templates select="answerinfo/it"/>
						</fo:block>
					</xsl:when>
					<xsl:when test="../../istiebreakquestion = 'false'">
						<fo:inline>
							<xsl:apply-templates select="answerinfo/de"/>
						</fo:inline>
						<fo:inline> / </fo:inline>
						<fo:inline>
							<xsl:apply-templates select="answerinfo/rm"/>
						</fo:inline>
						<fo:inline> / </fo:inline>
						<fo:inline>
							<xsl:apply-templates select="answerinfo/it"/>
						</fo:inline>

					</xsl:when>
				</xsl:choose>


			</fo:block>
		</fo:table-cell>

		<!-- code -->
		<fo:table-cell keep-together.within-page="always">
			<fo:block xsl:use-attribute-sets="votation.code.cell.attributes">
				<xsl:apply-templates select="choicereturncode"/>
			</fo:block>
		</fo:table-cell>

	</xsl:template>

	<xsl:template match="elections">

		<xsl:param name="col_code_solo_width" select="'16mm'" />
		<xsl:param name="col_1x_2x_width" select="'16mm'" />
		<xsl:param name="col_1x_2x_3x_width" select="'10mm'" />
		<xsl:param name="font_size" select="'9pt'" />
		<xsl:param name="cumul_debut" select="'false'" />

		<xsl:apply-templates select="election">
			<xsl:with-param name="col_code_solo_width" select="$col_code_solo_width" />
			<xsl:with-param name="col_1x_2x_width" select="$col_1x_2x_width" />
			<xsl:with-param name="col_1x_2x_3x_width" select="$col_1x_2x_3x_width" />
			<xsl:with-param name="font_size" select="$font_size" />
			<xsl:with-param name="cumul_debut" select="$cumul_debut" />
		</xsl:apply-templates>

	</xsl:template>

	<xsl:template match="election">

		<xsl:param name="col_code_solo_width" />
		<xsl:param name="col_1x_2x_width" />
		<xsl:param name="col_1x_2x_3x_width" />
		<xsl:param name="font_size" />
		<xsl:param name="cumul_debut" />

		<fo:block span="all"
					  font-size="10pt"
					  font-weight="bold"
					  text-align="center"
					  padding-bottom="5mm">

			<xsl:apply-templates select="electiondu"/>

		</fo:block>

		<xsl:variable name="party_centered" select="partycentered = 'true'" />

		<xsl:if test="instructionsCumul and $cumul_debut='true'">
			<xsl:apply-templates select="instructionsCumul">
				<xsl:with-param name="font_size" select="$font_size" />
			</xsl:apply-templates>
		</xsl:if>

		<xsl:variable name="col_code_width">
			<xsl:choose>
				<xsl:when test="liste/listeheader/code3">
					<xsl:value-of select="$col_1x_2x_3x_width" />
				</xsl:when>

				<xsl:when test="liste/listeheader/code2">
					<xsl:value-of select="$col_1x_2x_width" />
				</xsl:when>

				<xsl:when test="liste/listeheader/code1">
					<xsl:value-of select="$col_code_solo_width" />
				</xsl:when>
			</xsl:choose>
		</xsl:variable>

		<xsl:apply-templates select="liste">
			<xsl:with-param name="col_code_width" select="$col_code_width" />
			<xsl:with-param name="party_centered" select="$party_centered" />
		</xsl:apply-templates>

		<xsl:if test="instructionsCumul and $cumul_debut='false'">
			<xsl:apply-templates select="instructionsCumul">
				<xsl:with-param name="font_size" select="$font_size" />
			</xsl:apply-templates>
		</xsl:if>

		<fo:block span="all"
					  padding-bottom="5mm">

			<xsl:if test="pagebreak = 'true'">
				<xsl:attribute name="page-break-after">always</xsl:attribute>
			</xsl:if>

		</fo:block>

	</xsl:template>

	<xsl:template match="liste">

		<xsl:param name="col_code_width" />
		<xsl:param name="party_centered" />

		<fo:block font-size="9pt"
				  margin-bottom="3mm">

			<fo:table table-layout="fixed"
							keep-together="always">

				<fo:table-column column-width="auto"/>

				<xsl:if test="listeheader/code1">
					<fo:table-column column-width="2mm"/>
					<fo:table-column column-width="{$col_code_width}"/>
				</xsl:if>

				<xsl:if test="listeheader/code2">
					<fo:table-column column-width="2mm"/>
					<fo:table-column column-width="{$col_code_width}"/>
				</xsl:if>

				<xsl:if test="listeheader/code3">
					<fo:table-column column-width="2mm"/>
					<fo:table-column column-width="{$col_code_width}"/>
				</xsl:if>

				<fo:table-header>
					<fo:table-row display-align="center">

						<xsl:if test="$party_centered = 'true'">
							<xsl:apply-templates select="listeheader" />
						</xsl:if>

						<xsl:if test="$party_centered != 'true'">
							<xsl:apply-templates select="listeheader" >
								<xsl:with-param name="contenu" select="listeheader/nomprenom" />
							</xsl:apply-templates>
						</xsl:if>

					</fo:table-row>
				</fo:table-header>
				<fo:table-body>

					<xsl:if test="$party_centered = 'true'">
						<fo:table-row display-align="center">
							<xsl:call-template name="ligneliste">
								<xsl:with-param name="border_top_param" select="'0px'" />
							</xsl:call-template>
						</fo:table-row>
					</xsl:if>

					<xsl:apply-templates select="candidat">
						<xsl:with-param name="party_centered" select="$party_centered" />
					</xsl:apply-templates>
				</fo:table-body>

			</fo:table>

		</fo:block>
	</xsl:template>

	<xsl:template match="listeheader">

		<xsl:param name="border_top_param" select="'0px'"/>
		<xsl:param name="contenu" select="../nomprenom/normal"/>

		<xsl:call-template name="celluleLigneListe">
			<xsl:with-param name="contenu" select="$contenu" />
			<xsl:with-param name="border_top_param" select="$border_top_param" />
			<xsl:with-param name="background_color_param" select="'#dce6f2'" />
			<xsl:with-param name="font_weight_param" select="'bold'" />
			<xsl:with-param name="padding_param" select="'0.6mm 0 0 0'" />
		</xsl:call-template>

		<fo:table-cell>
			<fo:block></fo:block>
		</fo:table-cell>

		<xsl:call-template name="celluleLigneListe">
			<xsl:with-param name="contenu" select="code1" />
			<xsl:with-param name="text_align_param" select="'right'" />
			<xsl:with-param name="border_top_param" select="$border_top_param" />
			<xsl:with-param name="background_color_param" select="'#dce6f2'" />
			<xsl:with-param name="font_weight_param" select="'bold'" />
			<xsl:with-param name="padding_param" select="'0.6mm 0 0 0'" />
		</xsl:call-template>

		<xsl:if test="code2">
			<fo:table-cell>
				<fo:block></fo:block>
			</fo:table-cell>
			<xsl:call-template name="celluleLigneListe">
				<xsl:with-param name="contenu" select="code2" />
				<xsl:with-param name="text_align_param" select="'right'" />
				<xsl:with-param name="border_top_param" select="$border_top_param" />
				<xsl:with-param name="background_color_param" select="'#dce6f2'" />
				<xsl:with-param name="font_weight_param" select="'bold'" />
				<xsl:with-param name="padding_param" select="'0.6mm 0 0 0'" />
			</xsl:call-template>
		</xsl:if>

		<xsl:if test="code3">
			<fo:table-cell>
				<fo:block></fo:block>
			</fo:table-cell>
			<xsl:call-template name="celluleLigneListe">
				<xsl:with-param name="contenu" select="code3" />
				<xsl:with-param name="text_align_param" select="'right'" />
				<xsl:with-param name="border_top_param" select="$border_top_param" />
				<xsl:with-param name="background_color_param" select="'#dce6f2'" />
				<xsl:with-param name="font_weight_param" select="'bold'" />
			</xsl:call-template>
		</xsl:if>

	</xsl:template>

	<xsl:template match="candidat">

		<xsl:param name="party_centered" />

		<xsl:variable name="border_top_value">
			<xsl:choose>
				<xsl:when test="$party_centered != 'true' and position() &lt; 2">
					<xsl:value-of select="'0px'" />
				</xsl:when>
				<xsl:otherwise>
					<xsl:value-of select="'1px solid black'" />
				</xsl:otherwise>
			</xsl:choose>
		</xsl:variable>

		<fo:table-row display-align="center">
			<xsl:call-template name="ligneliste">
				<xsl:with-param name="border_top_param" select="$border_top_value"/>
			</xsl:call-template>
		</fo:table-row>

	</xsl:template>

	<xsl:template name="ligneliste">

		<xsl:param name="border_top_param" select="$border_top_param"/>

		<xsl:call-template name="celluleLigneListe">
			<xsl:with-param name="border_top_param" select="$border_top_param" />

			<xsl:with-param name="contenu">
				<xsl:choose>
					<xsl:when test="listeheader">
						<xsl:value-of select="nomprenom/court" />
					</xsl:when>
					<xsl:when test="../listempty = 'true'">
						<xsl:value-of select="nomprenom" />
					</xsl:when>
					<xsl:otherwise>
						<xsl:value-of select="concat(no, ' ', nomprenom)" />
					</xsl:otherwise>
				</xsl:choose>
			</xsl:with-param>
		</xsl:call-template>

		<fo:table-cell>
			<fo:block></fo:block>
		</fo:table-cell>

		<xsl:call-template name="celluleLigneListe">
			<xsl:with-param name="contenu" select="code1" />
			<xsl:with-param name="text_align_param" select="'right'" />
			<xsl:with-param name="border_top_param" select="$border_top_param" />
			<xsl:with-param name="font_weight_param" select="'bold'" />
		</xsl:call-template>

		<xsl:if test="code2">
			<fo:table-cell>
				<fo:block></fo:block>
			</fo:table-cell>
			<xsl:call-template name="celluleLigneListe">
				<xsl:with-param name="contenu" select="code2" />
				<xsl:with-param name="text_align_param" select="'right'" />
				<xsl:with-param name="border_top_param" select="$border_top_param" />
				<xsl:with-param name="font_weight_param" select="'bold'" />
			</xsl:call-template>
		</xsl:if>

		<xsl:if test="code3">
			<fo:table-cell>
				<fo:block></fo:block>
			</fo:table-cell>
			<xsl:call-template name="celluleLigneListe">
				<xsl:with-param name="contenu" select="code3" />
				<xsl:with-param name="text_align_param" select="'right'" />
				<xsl:with-param name="border_top_param" select="$border_top_param" />
				<xsl:with-param name="font_weight_param" select="'bold'" />
			</xsl:call-template>
		</xsl:if>

	</xsl:template>

	<xsl:template match="instructionsCumul">

		<xsl:param name="font_size" />

		<fo:block keep-with-previous="always"
					  padding-bottom="3mm">

			<fo:block keep-together="always"
							wrap-option="wrap">

				<xsl:attribute name="font-size">
					<xsl:value-of select="$font_size" />
				</xsl:attribute>

				<fo:block font-weight="bold"
								  keep-together="auto">
					<xsl:apply-templates select="instructionstitre"/>
				</fo:block>

				<fo:block keep-together="auto">
					<xsl:apply-templates select="instructions1"/>
				</fo:block>

				<fo:block keep-together="auto">
					<xsl:apply-templates select="instructions2"/>
				</fo:block>

				<xsl:if test="instructions3">
					<fo:block keep-together="auto">
						<xsl:apply-templates select="instructions3"/>
					</fo:block>
				</xsl:if>
			</fo:block>

		</fo:block>

	</xsl:template>

	<xsl:template name="celluleLigneListe">

		<xsl:param name="contenu" />
		<xsl:param name="text_align_param" select="'left'" />
		<xsl:param name="border_top_param" select="'0px'" />
		<xsl:param name="background_color_param" select="''" />
		<xsl:param name="font_weight_param" select="''" />
		<xsl:param name="padding_param" select="'0.5mm 0 0 0'" />

		<fo:table-cell line-height="3.5mm">
			<xsl:attribute name="border-top">
				<xsl:value-of select="$border_top_param" />
			</xsl:attribute>

			<xsl:if test="$background_color_param != ''">
				<xsl:attribute name="background-color">
					<xsl:value-of select="$background_color_param" />
				</xsl:attribute>
			</xsl:if>

			<fo:block linefeed-treatment="preserve"
							keep-together="auto"
							wrap-option="wrap">

				<xsl:attribute name="padding">
					<xsl:value-of select="$padding_param" />
				</xsl:attribute>
				<xsl:attribute name="text-align">
					<xsl:value-of select="$text_align_param" />
				</xsl:attribute>

				<xsl:if test="$font_weight_param != ''">
					<xsl:attribute name="font-weight">
						<xsl:value-of select="$font_weight_param" />
					</xsl:attribute>
				</xsl:if>

				<xsl:value-of select="$contenu"/>
			</fo:block>
		</fo:table-cell>

	</xsl:template>

	<xsl:template match="b">
		<fo:inline font-weight="bold">
			<xsl:apply-templates />
		</fo:inline>
	</xsl:template>

</xsl:stylesheet>
