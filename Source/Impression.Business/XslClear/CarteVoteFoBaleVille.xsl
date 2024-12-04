<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format"
                xmlns:xf="http://www.ecrion.com/xf/1.0"
                xmlns:ps="http://xmlgraphics.apache.org/fop/postscript"
                xmlns:fox="http://xmlgraphics.apache.org/fop/extensions">

	<xsl:include href="res://Impression.Business?XslWidget.CoverPageFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.BlocAdresseFo.xsl" />
	<xsl:include href="res://Impression.Business?XslWidget.IndexRecordFo.xsl" />

	<xsl:variable name="debug" select="/documents/@debug" />

	<xsl:variable name="bleu.font">cmyk(0.65, 0.15, 0, 0)</xsl:variable>
	<xsl:variable name="bleu.background">cmyk(0.13, 0.03, 0, 0)</xsl:variable>

	<xsl:variable name="magenta.font">cmyk(0, 0.85, 0.15, 0)</xsl:variable>
	<xsl:variable name="magenta.background">cmyk(0, 0.17, 0.03, 0)</xsl:variable>

	<xsl:variable name="vert.font">cmyk(0.6, 0, 1, 0)</xsl:variable>
	<xsl:variable name="vert.background">cmyk(0.12, 0, 0.2, 0)</xsl:variable>

	<xsl:template match="documents">
		<fo:root xmlns:fo="http://www.w3.org/1999/XSL/Format" font-family="Arial">
			<fo:layout-master-set>

				<fo:simple-page-master master-name="coverpage"
                                       page-height="444mm"
                                       page-width="210mm"
                                       margin-left="12mm"
                                       margin-right="12mm">

					<fo:region-body margin-top="0mm"
                                    margin-bottom="0mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (a4_banner) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 80 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

				</fo:simple-page-master>

				<fo:simple-page-master master-name="firstpage"
                                       page-height="444mm"
                                       page-width="210mm">

					<fo:region-body margin-top="0mm"
                                    margin-bottom="0mm"
                                    margin-left="12mm"
                                    margin-right="12mm"/>

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (A4_blanc) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 100 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-after region-name="xsl-region-after"
                                     display-align="before"
                                     extent="8mm"/>

					<fo:region-start extent="12mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">green</xsl:attribute>
						</xsl:if>
					</fo:region-start>

					<fo:region-end extent="12mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">blue</xsl:attribute>
						</xsl:if>
					</fo:region-end>

				</fo:simple-page-master>

				<fo:page-sequence-master master-name="remainingpage">

					<fo:repeatable-page-master-alternatives maximum-repeats="1">

						<fo:conditional-page-master-reference page-position="any"
                                                              master-reference="remainingpageversopremierepage" />
					</fo:repeatable-page-master-alternatives>

					<fo:repeatable-page-master-alternatives maximum-repeats="1">

						<fo:conditional-page-master-reference page-position="any"
                                                              master-reference="remainingpagerectosecondepage" />
					</fo:repeatable-page-master-alternatives>

					<fo:repeatable-page-master-alternatives>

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

				<fo:simple-page-master master-name="remainingpageversopremierepage"
                                       page-height="444mm"
                                       page-width="210mm"
                                                 margin-left="12mm"
                                                 margin-right="12mm">

					<fo:region-body margin-top="173.5mm"
                                    margin-bottom="174mm"
                                    column-count="2" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (A4_blanc) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 100 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before region-name="xsl-region-before-verso-premiere-page"
                                      extent="173.5mm" />

					<fo:region-after region-name="xsl-region-after-verso-premiere-page"
                                     display-align="before"
                                     extent="174mm" />

				</fo:simple-page-master>

				<fo:simple-page-master master-name="remainingpagerectosecondepage"
                                       page-height="444mm"
                                       page-width="210mm"
                                                 margin-left="12mm"
                                                 margin-right="12mm">

					<fo:region-body margin-top="55mm"
                                    margin-bottom="10mm"
                                    column-count="2" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (A4_blanc) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 100 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before region-name="xsl-region-before-recto-seconde-page"
                                      extent="55mm" />

					<fo:region-after region-name="xsl-region-after-recto-seconde-page"
                                     display-align="before"
                                     extent="10mm" />

					<!-- Permet de cacher la ligne verticale de séparation à la droite du tableau des élections -->
					<fo:region-end region-name="xsl-region-end-verso-premiere-page"
                                   background-color="white"
                                   extent="-12mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">purple</xsl:attribute>
						</xsl:if>
					</fo:region-end>

				</fo:simple-page-master>

				<fo:simple-page-master master-name="remainingpageeven"
                                       page-height="444mm"
                                       page-width="210mm"
                                                 margin-left="12mm"
                                                 margin-right="12mm">

					<fo:region-body margin-top="50mm"
                                    margin-bottom="10mm"
                                    column-count="2"/>

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (A4_blanc) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 100 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>


					<fo:region-before region-name="xsl-region-before-even"
                                      extent="50mm" />

					<fo:region-after region-name="xsl-region-after-even"
                                     display-align="before"
                                     extent="10mm" />

					<!-- Permet de cacher la ligne verticale de séparation à la droite du tableau des élections -->
					<fo:region-end region-name="xsl-region-end-even"
                                   background-color="white"
                                   extent="-12mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">purple</xsl:attribute>
						</xsl:if>
					</fo:region-end>

				</fo:simple-page-master>

				<fo:simple-page-master master-name="remainingpageodd"
                                       page-height="444mm"
                                       page-width="210mm"
                                                 margin-left="12mm"
                                                 margin-right="12mm">

					<fo:region-body margin-top="50mm"
                                              margin-bottom="10mm"
                                    column-count="2"/>

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (A4_blanc) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 100 >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-duplex"><![CDATA[ << /Duplex true /Tumble false >> ]]></ps:ps-setpagedevice>

					<fo:region-before region-name="xsl-region-before-odd"
                                      extent="50mm" />

					<fo:region-after region-name="xsl-region-after-odd"
                                     display-align="before"
                                     extent="10mm" />

					<!-- Permet de cacher la ligne verticale de séparation à la droite du tableau des élections -->
					<fo:region-end region-name="xsl-region-end-odd"
                                   background-color="white"
                                   extent="-12mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">blue</xsl:attribute>
						</xsl:if>
					</fo:region-end>

				</fo:simple-page-master>

				<fo:simple-page-master master-name="remainingpageblank"
                                       page-height="444mm"
                                       page-width="210mm"
                                                 margin-left="12mm"
                                                 margin-right="12mm">


					<fo:region-body margin-top="200mm"
                                              margin-bottom="10mm" />

					<ps:ps-setpagedevice name="media-color"><![CDATA[ << /MediaColor (A4_blanc) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-type"><![CDATA[ << /MediaType (Preprinted) >> ]]></ps:ps-setpagedevice>
					<ps:ps-setpagedevice name="media-weight"><![CDATA[ << /MediaWeight 100 >> ]]></ps:ps-setpagedevice>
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

	<xsl:template match="document">

		<fo:page-sequence master-reference="firstpage">

			<xsl:attribute name="initial-page-number">
				<xsl:value-of select="../coverpage/pagenumberstartevenorodd" />
			</xsl:attribute>

			<fo:static-content flow-name="xsl-region-after">
				<fo:table>

					<fo:table-column column-width="30mm"/>
					<fo:table-column column-width="126mm"/>
					<fo:table-column column-width="30mm"/>

					<fo:table-body>
						<fo:table-row>
							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block text-align="right"
                                          font-size="8pt"
                                          margin-right="0mm"
                                          color="white">
									<!-- Blanc sur blanc -->
									XXX_NUM2
								</fo:block>
							</fo:table-cell>
						</fo:table-row>
					</fo:table-body>
				</fo:table>
			</fo:static-content>

			<fo:flow flow-name="xsl-region-body">

				<xsl:apply-templates select="firstpage">
					<xsl:with-param name="compteur_certificat" select="position()" />
				</xsl:apply-templates>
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
		<xsl:param name="compteur_certificat" />
		<!-- l'en-tête fait  0mm -->
		<fo:block-container height="146mm">

			<fo:block-container height="8mm">
				<xsl:if test="$debug='true'">
					<xsl:attribute name="background-color">orange</xsl:attribute>
				</xsl:if>
				<fo:block-container height="5mm" display-align="after">
					<xsl:apply-templates select="indexrecord" />
				</fo:block-container>
			</fo:block-container>

			<fo:block-container height="25mm">
				<xsl:if test="$debug='true'">
					<xsl:attribute name="background-color">tomato</xsl:attribute>
				</xsl:if>
				<fo:block font-family="Arial"
                          font-size="31pt"
                          font-weight="bold">
					<fo:block line-height="28pt"
                              margin-top="0.75mm"
                              margin-bottom="1.6mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">grey</xsl:attribute>
						</xsl:if>
						<xsl:value-of select="../stimmrechtsausweis" />
					</fo:block>
					<fo:block line-height="31pt">
						<xsl:attribute name="color">
							<xsl:value-of select="$bleu.font"/>
						</xsl:attribute>
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">yellow</xsl:attribute>
						</xsl:if>
						<xsl:value-of select="../brieflichestimmabgabe" />
					</fo:block>
				</fo:block>
			</fo:block-container>

			<fo:block-container height="113mm">
				<xsl:if test="$debug='true'">
					<xsl:attribute name="background-color">purple</xsl:attribute>
				</xsl:if>
				<fo:block>
					<fo:table>
						<fo:table-column column-width="111mm"/>
						<fo:table-column column-width="75mm"/>
						<fo:table-body>
							<fo:table-row>
								<fo:table-cell>
									<xsl:if test="$debug='true'">
										<xsl:attribute name="background-color">yellow</xsl:attribute>
									</xsl:if>
									<fo:block>
										<xsl:if test="$debug='true'">
											<xsl:attribute name="background-color">pink</xsl:attribute>
										</xsl:if>

										<fo:block margin-top="0.75mm" >
											<fo:external-graphic src="{firsta5/image}"
																 padding-left="12mm"
																 padding-top="12mm"
																 content-width="53.369mm" />
										</fo:block>

										<fo:block padding-top="-2.5mm">
											<fo:table>
												<fo:table-column column-width="7mm"/>
												<fo:table-column column-width="67mm"/>
												<fo:table-body>
													<fo:table-row>
														<fo:table-cell>
															<fo:block font-size="12pt">
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline font-weight="bold">Zustellcouvert</fo:inline>
																<fo:inline> für die</fo:inline>
																<fo:inline font-weight="bold"> Rücksendung</fo:inline>
																<fo:inline> verwenden</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
													<fo:table-row>
														<fo:table-cell>
															<fo:block>
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline font-weight="bold">Stimmrechtsausweis</fo:inline>
																<fo:inline> für die briefliche Stimmabgabe einlegen</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
													<fo:table-row>
														<fo:table-cell>
															<fo:block>
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline font-weight="bold">Rücksendeadresse sichtbar</fo:inline>
																<fo:inline> ins Couvert legen</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
												</fo:table-body>
											</fo:table>
										</fo:block>

									</fo:block>
								</fo:table-cell>
								<fo:table-cell text-align="left">

									<fo:block-container>
										<!-- espacement -->
										<fo:block-container height="6.1mm">
											<xsl:if test="$debug='true'">
												<xsl:attribute name="background-color">sienna</xsl:attribute>
											</xsl:if>
											<fo:block></fo:block>
										</fo:block-container>

										<fo:block-container height="10mm">
											<xsl:if test="$debug='true'">
												<xsl:attribute name="background-color">chocolate</xsl:attribute>
											</xsl:if>

											<fo:table>
												<fo:table-column column-width="46.5mm"/>
												<fo:table-column column-width="20mm"/>
												<fo:table-body>
													<fo:table-row>
														<fo:table-cell>
															<fo:block start-indent="0.2mm" font-size="0pt">
																<fo:external-graphic src="{imagecommune}"
                                                                                     content-height="8.7mm"
                                                                                     scaling="non-uniform"/>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block start-indent="0.2mm" font-size="0pt">
																<fo:external-graphic src="{imageevoting}"
																					 content-width="7.8mm"/>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
												</fo:table-body>
											</fo:table>

										</fo:block-container>

										<fo:block-container height="7mm">
											<xsl:if test="$debug='true'">
												<xsl:attribute name="background-color">peru</xsl:attribute>
											</xsl:if>
											<fo:block font-family="Arial"
                                                      font-size="10pt">
												<xsl:apply-templates select="firsta5/scrutindu"/>
											</fo:block>

										</fo:block-container>

										<fo:block-container height="15mm">

											<fo:block font-family="Code 128"
                                                      font-size="20.4pt"
                                                      margin-left="-1.7mm"
                                                      margin-top="0.25mm">
												<xsl:apply-templates select="cartedevote/codebarre"/>
											</fo:block>

											<fo:block font-family="Arial"
                                                      font-size="9pt"
                                                      margin-top="-0.24mm">
												<xsl:apply-templates select="cartedevote/refelecteurprintstandard"/>
											</fo:block>

										</fo:block-container>

										<xsl:if test="blocadressecommune/imageretourpriority = ''">
											<fo:block-container height="15mm" >
												<fo:block></fo:block>
											</fo:block-container>
										</xsl:if>

										<xsl:if test="blocadressecommune/imageretourpriority != ''">
											<fo:block-container height="19.25mm">
												<xsl:if test="$debug='true'">
													<xsl:attribute name="background-color">tan</xsl:attribute>
												</xsl:if>
												<fo:block start-indent="0" font-size="0pt" margin-bottom="25mm">
													<fo:external-graphic src="{blocadressecommune/imageretourpriority}"
																		 content-width="59.5mm"/>
												</fo:block>
											</fo:block-container>

										</xsl:if>

										<fo:block-container height="41mm">
											<xsl:if test="$debug='true'">
												<xsl:attribute name="background-color">moccasin</xsl:attribute>
											</xsl:if>
											<fo:block font-family="Arial"
                                                      font-size="12pt"
                                                      line-height="14.3pt"
                                                      start-indent="0pt"
                                                      text-align="left">
												<xsl:apply-templates select="blocadressecommune"/>
											</fo:block>
										</fo:block-container>

									</fo:block-container>

								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>
				</fo:block>
			</fo:block-container>

			<xsl:call-template name="hierabtrennentop"/>

		</fo:block-container>

		<fo:block-container height="149mm">
			<!-- Espace vide -->
			<fo:block-container height="14mm">
				<fo:block></fo:block>
			</fo:block-container>

			<fo:block-container height="25mm">
				<xsl:if test="$debug='true'">
					<xsl:attribute name="background-color">tomato</xsl:attribute>
				</xsl:if>
				<fo:block font-family="Arial"
                          font-size="31pt"
                          font-weight="bold">
					<fo:block line-height="28pt"
                              margin-top="0.75mm"
                              margin-bottom="1.6mm">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">grey</xsl:attribute>
						</xsl:if>
						<xsl:value-of select="../stimmrechtsausweis" />
					</fo:block>
					<fo:block line-height="31pt">
						<xsl:attribute name="color">
							<xsl:value-of select="$magenta.font"/>
						</xsl:attribute>
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">yellow</xsl:attribute>
						</xsl:if>
						<xsl:value-of select="../elektronischestimmabgabe" />
					</fo:block>
				</fo:block>
			</fo:block-container>


			<fo:block-container height="110mm">
				<fo:block>
					<fo:table>
						<fo:table-column column-width="68mm"/>
						<fo:table-column column-width="118mm"/>
						<fo:table-body>
							<fo:table-row>
								<fo:table-cell>
									<xsl:if test="$debug='true'">
										<xsl:attribute name="background-color">yellow</xsl:attribute>
									</xsl:if>
									<fo:block>
										<xsl:if test="$debug='true'">
											<xsl:attribute name="background-color">pink</xsl:attribute>
										</xsl:if>
										<fo:block>
											<fo:external-graphic src="{seconda5/image}"
																  padding-left="17mm"
																  padding-top="25mm"
																  content-width="44.030mm"/>
										</fo:block>
									</fo:block>
								</fo:table-cell>
								<fo:table-cell>
									<fo:block-container height="98.7mm">
										<fo:block padding-top="24.5mm">

											<fo:table>
												<fo:table-column column-width="83mm"/>
												<fo:table-column column-width="35mm"/>
												<fo:table-body>
													<fo:table-row>
														<fo:table-cell>
															<fo:block font-size="23pt">
																<xsl:apply-templates select="seconda5/lienevoting"/>
															</fo:block>
														</fo:table-cell>

														<fo:table-cell>
															<fo:block font-size="0pt">
																<fo:external-graphic src="{seconda5/qrcode}"
																					 padding-left="-0.15mm"
																					 padding-top="-3.25mm"
																					 content-height="14.24mm"/>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
												</fo:table-body>
											</fo:table>

										</fo:block>

										<fo:block padding-top="8.69mm">

											<fo:table>
												<fo:table-column column-width="7mm"/>
												<fo:table-column column-width="111mm"/>
												<fo:table-body>
													<fo:table-row>
														<fo:table-cell>
															<fo:block font-size="12pt">
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline>
																	<xsl:apply-templates select="seconda5/instruction1"/>
																</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
													<fo:table-row>
														<fo:table-cell>
															<fo:block>
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:block>
																	<xsl:apply-templates select="seconda5/instruction2"/>
																</fo:block>
																<fo:block>
																	<xsl:apply-templates select="seconda5/empreinte"/>
																</fo:block>

																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>

															</fo:block>
														</fo:table-cell>
													</fo:table-row>
													<fo:table-row>
														<fo:table-cell>
															<fo:block>
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline>
																	<xsl:apply-templates select="seconda5/instruction3"/>
																</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
												</fo:table-body>
											</fo:table>

										</fo:block>



									</fo:block-container>
								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>
				</fo:block>
			</fo:block-container>



			<xsl:call-template name="hierabtrennendown"/>

		</fo:block-container>

		<fo:block-container height="149mm">
			<!-- Espace vide -->
			<fo:block-container height="8.5mm">
				<fo:block></fo:block>
			</fo:block-container>

			<fo:block-container height="30.5mm"
                                white-space="pre">
				<xsl:if test="$debug='true'">
					<xsl:attribute name="background-color">tomato</xsl:attribute>
				</xsl:if>
				<fo:block font-family="Arial"
                          font-size="31pt"
                          font-weight="bold">
					<fo:block line-height="28pt"
                              margin-top="0.75mm"
                              margin-bottom="1.5pt">
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">grey</xsl:attribute>
						</xsl:if>
						<xsl:value-of select="../stimmrechtsausweis" />
					</fo:block>

					<fo:block line-height="31pt">
						<xsl:attribute name="color">
							<xsl:value-of select="$vert.font"/>
						</xsl:attribute>
						<xsl:if test="$debug='true'">
							<xsl:attribute name="background-color">yellow</xsl:attribute>
						</xsl:if>
						<xsl:value-of select="../personlichestimmabgabe" />
					</fo:block>
				</fo:block>
			</fo:block-container>

			<fo:block-container height="90mm">
				<fo:block>
					<fo:table>
						<fo:table-column column-width="85mm"/>
						<fo:table-column column-width="101mm"/>
						<fo:table-body>
							<fo:table-row>
								<fo:table-cell>

									<xsl:if test="$debug='true'">
										<xsl:attribute name="background-color">yellow</xsl:attribute>
									</xsl:if>

									<fo:block>

										<xsl:if test="$debug='true'">
											<xsl:attribute name="background-color">pink</xsl:attribute>
										</xsl:if>

										<fo:external-graphic src="{thirda5/image}"
                                                             padding-left="0.948mm"
                                                             padding-top="6mm"
                                                             content-width="74.275mm" />
									</fo:block>

									<fo:block padding-top="-18.2mm"
                                              font-family="Arial"
                                              font-size="10pt">
										<xsl:apply-templates select="thirda5/instruction1"/>


									</fo:block>
								</fo:table-cell>

								<fo:table-cell display-align="after">
									<fo:block-container width="81.3mm"
														margin-bottom="8.75mm">

										<fo:block-container reference-orientation="180"
															start-indent="0">

											<fo:block>
												<fo:external-graphic src="{cartedevote/imagecanton}"
																	 content-height="13.7mm"
																	 padding-left="-1.35mm"
																	 padding-top="-0.95mm"/>
											</fo:block>

											<fo:block font-family="Arial"
													  font-size="10pt"
													  margin-left="0.3mm"
													  margin-top="1.7mm">
												<xsl:apply-templates select="firsta5/scrutindu"/>
											</fo:block>


											<fo:block margin-left="46.2mm"
													  margin-top="7.5mm"
													  font-size="7pt"
													  line-height="80%">
												<!-- L'adresse aller comporte le numéro de cycle. Celui-ci peut-être enlevé,
                                        car BS n'en a pas besoin. On enlève du coup uniquement dans l'affichage FO
                                        et c'est tout. Ainsi, on pourra le remettre si besoin par la suite.-->
												<!--<xsl:value-of select="format-number($compteur_certificat, '000000')"/>-->
											</fo:block>

											<fo:block font-family="Arial"
													  font-size="10pt"
													  margin-top="2.5mm"
													  line-height="12pt">

												<fo:table table-layout="fixed"
														  width="63.5mm"
														  border-bottom="0.5px solid black">
													<fo:table-column column-width="36mm" />
													<fo:table-column column-width="27.5mm" />
													<fo:table-body start-indent="0pt"
																   end-indent="0pt">

														<fo:table-row>
															<fo:table-cell>
																<fo:block margin-left="0.5mm" margin-bottom="2.6mm">
																	<xsl:apply-templates select="blocadresse/blocpppriority"/>
																</fo:block>
															</fo:table-cell>

															<fo:table-cell>

																<fo:block margin-bottom="2.6mm"
																		  font-size="0"
																		  line-height="0">

																	<xsl:if test="blocadresse/blocpppriority/imageallerpriority != ''">
																		<fo:external-graphic src="{blocadresse/blocpppriority/imageallerpriority}"
																							 content-width="22mm" />
																	</xsl:if>

																</fo:block>
															</fo:table-cell>

														</fo:table-row>

													</fo:table-body>
												</fo:table>

												<fo:block-container height="2.75mm">
													<fo:block></fo:block>
												</fo:block-container>

												<fo:block margin-left="0.5mm" >
													<xsl:apply-templates select="blocadresse">
														<xsl:with-param name="width" select="'52mm'" />
														<xsl:with-param name="dmc_width" select="'9mm'" />
														<xsl:with-param name="dmc_bellow" select="'true'" />
													</xsl:apply-templates>
												</fo:block>

											</fo:block>

										</fo:block-container>

									</fo:block-container>
								</fo:table-cell>
							</fo:table-row>
						</fo:table-body>
					</fo:table>
				</fo:block>
			</fo:block-container>

			<fo:block-container height="14mm"
								display-align="after">

				<fo:block-container text-align="right"
									reference-orientation="180">

					<fo:block font-family="Code 128"
							  font-size="20.3pt"
							  margin-right="-1.4mm">

						<fo:inline>
							<fo:external-graphic src="{imageevotingrotate180}"
												 content-width="7.8mm" />
						</fo:inline>

						<fo:inline vertical-align="top" padding-left="1.5mm">
							<xsl:apply-templates select="cartedevote/codebarre"/>

							<fo:block font-family="Arial"
									  font-size="9pt"
									  margin-top="-0.8mm"
									  margin-right="2.8mm"
                                  >
								<xsl:apply-templates select="cartedevote/refelecteurprintstandard"/>
							</fo:block>
						</fo:inline>

					</fo:block>

				</fo:block-container>

			</fo:block-container>

			<!-- debug_blocadresse -->
			<xsl:if test="$debug='true'">
				<fo:block-container position="fixed"
                                    top="0mm + 1px"
                                    left="122mm + 1px"
                                    height="337.5mm - 2px"
                                    width="4mm - 2px"
                                    border="1px solid red"
                                    display-align="after">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>337.5 mm</xsl:text>
					</fo:block>
				</fo:block-container>

				<fo:block-container position="fixed"
                                    top="0mm + 1px"
                                    left="174mm + 1px"
                                    height="337.5mm - 2px"
                                    width="4mm - 2px"
                                    border="1px solid red"
                                    display-align="after">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>337.5 mm</xsl:text>
					</fo:block>
				</fo:block-container>

				<fo:block-container position="fixed"
                                    top="337.5mm + 1px"
                                    left="0mm + 1px"
                                    height="4mm - 2px"
                                    width="122mm - 2px"
                                    border="1px solid red">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>122 mm</xsl:text>
					</fo:block>
				</fo:block-container>

				<fo:block-container position="fixed"
                                    top="337.5mm + 1px"
                                    left="178mm + 1px"
                                    height="4mm - 2px"
                                    width="32mm - 2px"
                                    border="1px solid red">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>32 mm</xsl:text>
					</fo:block>
				</fo:block-container>

				<fo:block-container position="fixed"
                                    top="377.5mm + 1px"
                                    left="0mm + 1px"
                                    height="4mm - 2px"
                                    width="122mm - 2px"
                                    border="1px solid red">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>122 mm</xsl:text>
					</fo:block>
				</fo:block-container>

				<fo:block-container position="fixed"
                                    top="377.5mm + 1px"
                                    left="178mm + 1px"
                                    height="4mm - 2px"
                                    width="32mm - 2px"
                                    border="1px solid red">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>32 mm</xsl:text>
					</fo:block>
				</fo:block-container>

				<fo:block-container position="fixed"
                                    top="337.5mm + 1px"
                                    left="122.5mm + 1px"
                                    height="84mm - 2px"
                                    width="55mm - 2px"
                                    border="1px solid red">

					<fo:block text-align="center"
                              font-size="8pt">
						<xsl:text>Partie visible dans la fenêtre de l'enveloppe</xsl:text>
					</fo:block>
				</fo:block-container>
			</xsl:if>

			<!-- le pied de page fait 8mm -->
		</fo:block-container>
	</xsl:template>

	<xsl:template match="blocpppriority">
		<fo:table table-layout="fixed"
                  width="52mm">
			<fo:table-column column-width="15.1mm" />
			<fo:table-column column-width="16.2mm" />
			<fo:table-body start-indent="0pt"
                            end-indent="0pt">
				<fo:table-row height="6.75mm" border="0.5px solid black">
					<fo:table-cell>

						<fo:block font-size="17pt" font-family="Arial"
                                  margin-left="1.3mm" margin-bottom="0.9mm">
							<xsl:apply-templates select="pp" />
						</fo:block>

					</fo:table-cell>

					<fo:table-cell>
						<fo:block line-height="8.2pt"
                                  margin-bottom="0.35mm"
                                  margin-left="2mm">
							<fo:block font-size="8pt" font-family="Arial" linefeed-treatment="preserve">
								<xsl:apply-templates select="ppnpa" />
							</fo:block>
						</fo:block>
					</fo:table-cell>

				</fo:table-row>
			</fo:table-body>
		</fo:table>
	</xsl:template>

	<xsl:template match="blocadressecommune">
		<fo:block table-layout="fixed">
			<fo:table>
				<fo:table-column width="55.5mm"/>

				<fo:table-body>

					<fo:table-row>
						<fo:table-cell>

							<fo:block linefeed-treatment="preserve">

								<xsl:if test="$debug='true'">
									<xsl:attribute name="background-color">pink</xsl:attribute>

									<fo:block-container position="absolute"
                                                        height="4mm"
                                                        border="1px solid red"
                                                        width="55.5mm">
										<fo:block></fo:block>
									</fo:block-container>
								</xsl:if>

								<xsl:apply-templates select="adressederetour" />
							</fo:block>
						</fo:table-cell>
					</fo:table-row>

					<fo:table-row>
						<fo:table-cell>
							<fo:block-container position="absolute"
                                                top="-12.5mm"
                                                left="44mm">
								<fo:block>
									<xsl:if test="imagedatamatrixretour != ''">
										<fo:external-graphic src="{imagedatamatrixretour}"
                                                             content-width="11mm" />
									</xsl:if>
								</fo:block>
							</fo:block-container>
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

	<xsl:template name="tableaucodes">

		<xsl:param name="has_votations" />

		<fo:block-container span="all">

			<xsl:if test="$has_votations = 'false'">
				<xsl:attribute name="page-break-after">always</xsl:attribute>
			</xsl:if>

			<fo:block font-family="Arial"
                      font-size="10pt"
                      line-height="12pt">

				<xsl:if test="count(votations/votation) &gt; 9">
					<xsl:attribute name="padding-bottom">3mm</xsl:attribute>
				</xsl:if>

				<fo:table>
					<fo:table-column column-width="11mm" />
					<fo:table-column column-width="75mm" />
					<fo:table-column column-width="100mm" />

					<fo:table-body>

						<fo:table-row>
							<xsl:attribute name="background-color">
								<xsl:value-of select="$magenta.background"/>
							</xsl:attribute>

							<fo:table-cell number-rows-spanned="2">
								<fo:block text-align="center"
                                          font-size="0"
                                          line-height="0"
                                          padding-top="2mm">
									<fo:external-graphic src="{header/bloccodes/imagecodedinitialisation}"
                                                         content-height="6mm" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold"
										  font-size="12pt"
										  padding-top="1.3mm"
                                          padding-bottom="-0.4mm"
                                          border-bottom="0.1mm solid black"
                                          letter-spacing="0.03em">
									<xsl:apply-templates select="header/bloccodes/codedinitialisationlibelle1" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold"
										  font-size="13pt"
										  font-family="Roboto Mono"
                                          text-align="right"
                                          margin-right="1mm"
										  padding-top="1.3mm"
                                          padding-bottom="-0.4mm"
                                          border-bottom="0.1mm solid black"
                                          letter-spacing="0.03em">
									<fo:inline>
										<xsl:attribute name="background-color">
											<xsl:value-of select="$magenta.background"/>
										</xsl:attribute>
										<xsl:apply-templates select="header/bloccodes/codedinitialisation" />
									</fo:inline>
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<xsl:attribute name="background-color">
								<xsl:value-of select="$magenta.background"/>
							</xsl:attribute>

							<fo:table-cell number-columns-spanned="2">
								<fo:block margin-right="1mm"
										  margin-top="0.1mm">
									<xsl:apply-templates select="header/bloccodes/codedinitialisationlibelle2" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell>
								<fo:block text-align="center"
                                          font-size="0"
                                          line-height="0"
                                          padding-top="2.1mm">
									<fo:external-graphic src="{header/imagecodedeverification}"
                                                         content-height="7mm" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell number-columns-spanned="2">
								<fo:block margin-bottom="3.5mm">
									<fo:block font-weight="bold"
											  font-size="12pt"
                                              margin-top="2.3mm"
                                              letter-spacing="0.03em">
										<xsl:apply-templates select="header/codeverificationlibelle1" />
									</fo:block>

									<xsl:if test="$has_votations = 'false'">
										<fo:block letter-spacing="-0.01em">
											<xsl:apply-templates select="header/electionsenannexes" />
										</fo:block>
									</xsl:if>

									<xsl:if test="$has_votations = 'true'">

										<fo:block letter-spacing="-0.01em"
												  margin-top="0.2mm">
											<xsl:apply-templates select="header/codeverificationlibelle2" />
										</fo:block>

										<fo:block>

											<fo:table table-layout="fixed"
                                                      keep-together.within-page="100">
												<fo:table-column column-width="auto" />
												<fo:table-column column-width="29mm" />
												<fo:table-column column-width="10mm" />
												<fo:table-column column-width="29mm" />
												<fo:table-column column-width="10mm" />
												<fo:table-column column-width="29mm" />
												<fo:table-column column-width="10mm" />

												<fo:table-body>
													<xsl:apply-templates select="votations/votation" />
												</fo:table-body>
											</fo:table>
										</fo:block>

									</xsl:if>

								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<xsl:attribute name="background-color">
								<xsl:value-of select="$magenta.background"/>
							</xsl:attribute>

							<fo:table-cell number-rows-spanned="2">
								<fo:block text-align="center"
                                          font-size="0"
                                          line-height="0"
                                          padding-top="2mm">
									<fo:external-graphic src="{header/bloccodes/imagedecodedeconfirmation}"
                                                         content-height="6mm" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold"
										  font-size="12pt"
										  padding-top="1.3mm"
                                          padding-bottom="-0.4mm"
                                          border-bottom="0.1mm solid black"
                                          letter-spacing="0.03em">
									<xsl:apply-templates select="header/bloccodes/codedeconfirmationlibelle1" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold"
										  font-size="13pt"
										  font-family="Roboto Mono"
                                          text-align="right"
                                          margin-right="1mm"
										  padding-top="1.3mm"
                                          padding-bottom="-0.4mm"
                                          border-bottom="0.1mm solid black"
                                          letter-spacing="0.03em">
									<fo:inline>
										<xsl:attribute name="background-color">
											<xsl:value-of select="$magenta.background"/>
										</xsl:attribute>
										<xsl:apply-templates select="header/bloccodes/codedeconfirmation" />
									</fo:inline>
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<xsl:attribute name="background-color">
								<xsl:value-of select="$magenta.background"/>
							</xsl:attribute>

							<fo:table-cell number-columns-spanned="2">
								<fo:block margin-right="1mm"
										  margin-top="0.1mm">
									<xsl:apply-templates select="header/bloccodes/codedeconfirmationlibelle2" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell number-rows-spanned="2">
								<fo:block text-align="center"
                                          font-size="0"
                                          line-height="0"
                                          padding-top="2mm">
									<fo:external-graphic src="{header/bloccodes/imagecodedefinalisation}"
                                                         content-height="7.5mm" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold"
										  font-size="12pt"
                                          margin-top="2.3mm"
                                          padding-bottom="-0.4mm"
                                          border-bottom="0.1mm solid black"
                                          letter-spacing="0.03em">
									<xsl:apply-templates select="header/bloccodes/codedefinalisationlibelle1" />
								</fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold"
                                          text-align="right"
                                          margin-top="2.5mm"
                                          margin-right="1mm"
                                          padding-bottom="-0.6mm"
                                          border-bottom="0.1mm solid black"
                                          letter-spacing="0.03em">
									<fo:inline background-color="white">
										<xsl:apply-templates select="header/bloccodes/codedefinalisation" />
									</fo:inline>
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell number-columns-spanned="2">
								<fo:block letter-spacing="-0.01em" margin-top="0.1mm">
									<xsl:apply-templates select="header/bloccodes/codedefinalisationlibelle2" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>

	</xsl:template>

	<xsl:template match="votation">

		<fo:table-row>
			<xsl:if test="position() mod 2 = 1">
				<xsl:attribute name="background-color">
					<xsl:value-of select="$magenta.background"/>
				</xsl:attribute>

				<xsl:attribute name="line-height">11pt</xsl:attribute>
			</xsl:if>

			<xsl:if test="position() mod 2 = 0">
				<xsl:attribute name="line-height">13pt</xsl:attribute>
			</xsl:if>

			<!-- Objet -->
			<fo:table-cell>
				<fo:block-container overflow="hidden">
					<fo:block wrap-option="no-wrap"
                              padding-right="1.3mm">
						<xsl:apply-templates select="objet" />
					</fo:block>
				</fo:block-container>
			</fo:table-cell>

			<!-- Ja -->
			<fo:table-cell border-left="solid white 1.5mm">
				<fo:block margin-left="1mm">
					<xsl:apply-templates select="premierecolonne" />
				</fo:block>
			</fo:table-cell>

			<fo:table-cell>
				<fo:block font-weight="bold"
                          text-align="right"
                          margin-right="1.3mm"
                          letter-spacing="0.03em">
					<xsl:apply-templates select="premierecolonnevalue" />
				</fo:block>
			</fo:table-cell>

			<!-- Nein -->
			<fo:table-cell border-left="solid white 1.5mm">
				<fo:block margin-left="1mm">
					<xsl:apply-templates select="secondecolonne" />
				</fo:block>
			</fo:table-cell>

			<fo:table-cell>
				<fo:block font-weight="bold"
                          text-align="right"
                          margin-right="1.3mm"
                          letter-spacing="0.03em">
					<xsl:apply-templates select="secondecolonnevalue" />
				</fo:block>
			</fo:table-cell>

			<!-- Leer -->
			<fo:table-cell border-left="solid white 1.5mm">
				<fo:block margin-left="1mm">
					<xsl:apply-templates select="blanc" />
				</fo:block>
			</fo:table-cell>

			<fo:table-cell>
				<fo:block font-weight="bold"
                          text-align="right"
                          margin-right="1.3mm"
                          letter-spacing="0.03em">
					<xsl:apply-templates select="blancvalue" />
				</fo:block>
			</fo:table-cell>

		</fo:table-row>
	</xsl:template>

	<xsl:template match="remainingpage">

		<fo:static-content flow-name="xsl-region-before-verso-premiere-page">
			<xsl:apply-templates select="header" />
		</fo:static-content>

		<xsl:variable name="startevenorodd" select="../../coverpage/pagenumberstartevenorodd" />

		<fo:static-content flow-name="xsl-region-after-verso-premiere-page">
			<xsl:apply-templates select="footer" />
			<xsl:apply-templates select="piedpagescrutin">
				<xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-odd'" />
				<xsl:with-param name="firstpage" select="'true'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-before-recto-seconde-page">
			<xsl:apply-templates select="entetescrutin">
				<xsl:with-param name="displayindexrecord" select="'true'" />
				<xsl:with-param name="display-remaining-pages-index-record-abraxas" select="'true'" />
				<xsl:with-param name="libelle_long" select="'true'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-after-recto-seconde-page">
			<xsl:apply-templates select="piedpagescrutin">
				<xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-odd'" />
				<xsl:with-param name="firstpage" select="'false'" />
				<xsl:with-param name="displaysuiteaudos" select="'true'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-before-odd">
			<xsl:apply-templates select="entetescrutin">
				<xsl:with-param name="displayindexrecord" select="'false'" />
				<xsl:with-param name="libelle_long" select="'false'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-after-odd">
			<xsl:apply-templates select="piedpagescrutin">
				<xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-odd'" />
				<xsl:with-param name="firstpage" select="'false'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-before-even">
			<xsl:apply-templates select="entetescrutin">
				<xsl:with-param name="displayindexrecord" select="'true'" />
				<xsl:with-param name="display-remaining-pages-index-record-abraxas" select="'false'" />
				<xsl:with-param name="libelle_long" select="'false'" />
			</xsl:apply-templates>
		</fo:static-content>

		<fo:static-content flow-name="xsl-region-after-even">
			<xsl:apply-templates select="piedpagescrutin">
				<xsl:with-param name="displaynumerotation" select="$startevenorodd = 'auto-even'" />
				<xsl:with-param name="firstpage" select="'false'" />
				<xsl:with-param name="displaysuiteaudos" select="'true'" />
			</xsl:apply-templates>
		</fo:static-content>

		<xsl:call-template name="page_blanche" />

		<fo:flow flow-name="xsl-region-body">

			<xsl:call-template name="hierabtrennentop"/>
			<xsl:call-template name="hierabtrennendown"/>

			<!-- 20180928
        On force le bloc des votations/élections à aller sur la page suivante avec un page-break-after -->
			<xsl:if test="count(votations/votation) &gt; 9">
				<fo:block-container span="all"
                                    page-break-after="always">
					<fo:block font-family="Arial"
                              font-size="16pt"
                              font-weight="bold"
                              text-align="center"
                              padding-top="38mm">
						<xsl:value-of select="votationsenannexes" />
					</fo:block>
				</fo:block-container>
			</xsl:if>

			<fo:block-container span="all" margin-bottom="1.3mm">
				<fo:block font-size="10pt"
                          font-weight="bold">
					<xsl:value-of select="footer/datesheuresouvertureurneelectronique" />
				</fo:block>
			</fo:block-container>

			<xsl:if test="count(votations/votation) = 0 and elections">
				<xsl:call-template name="tableaucodes">
					<xsl:with-param name="has_votations" select="'false'" />
				</xsl:call-template>
			</xsl:if>

			<xsl:if test="count(votations/votation) &gt; 0">
					<xsl:call-template name="tableaucodes">
						<xsl:with-param name="has_votations" select="'true'" />
					</xsl:call-template>

				</xsl:if>

			<xsl:if test="count(elections) &gt; 0">
				<fo:block page-break-before="always">
					<br></br>
					&#8239;
				</fo:block>
			</xsl:if>

			<xsl:apply-templates select="elections" />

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

	<xsl:template match="header">
		<fo:block-container height="21.2mm" display-align="after">
			<fo:block font-family="Arial"
                      font-size="10pt"
                      font-weight="bold"
                      padding-bottom="3.2mm - 1px"
                      border-bottom="1px solid"
                      margin-bottom="0mm">
				<xsl:attribute name="border-bottom-color">
					<xsl:value-of select="$bleu.font"/>
				</xsl:attribute>

				<fo:table>
					<fo:table-column column-width="10mm" />
					<fo:table-column column-width="76.75mm" />
					<fo:table-column column-width="12.5mm" />
					<fo:table-column column-width="76.75mm" />
					<fo:table-column column-width="10mm" />
					<fo:table-body text-align="center">
						<fo:table-row>
							<fo:table-cell>
								<fo:block text-align="left"
                                          font-size="0pt">
									<fo:external-graphic src="{imageflechegrise}"
                                                         content-height="7.25mm" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block-container>
									<fo:block line-height="5pt">
										<xsl:value-of select="kuvertschieben" />
									</fo:block>
								</fo:block-container>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block font-size="0pt">
									<fo:external-graphic src="{imageflechegrise}"
                                                         content-height="7.25mm" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block-container>
									<fo:block line-height="5pt">
										<xsl:value-of select="kuvertschieben" />
									</fo:block>
								</fo:block-container>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block text-align="right"
                                          font-size="0pt">
									<fo:external-graphic src="{imageflechegrise}"
                                                         content-height="7.25mm" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>
					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>

		<fo:block-container height="112.5mm">
			<fo:block font-family="Arial">
				<fo:table table-layout="fixed">
					<fo:table-column column-width="93.5mm" />
					<fo:table-column column-width="92.5mm" />
					<fo:table-body>

						<fo:table-row>
							<fo:table-cell margin-right="1mm">
								<fo:block-container height="12mm">
									<fo:block font-size="20pt"
											  font-weight="bold"
											  margin-top="5.2mm">
										<xsl:value-of select="../../stimmrechtsausweis" />
									</fo:block>
								</fo:block-container>
								<fo:block-container height="10mm">
									<fo:block font-size="20pt"
                                              font-weight="bold"
                                              margin-top="0.9mm">
										<xsl:attribute name="color">
											<xsl:value-of select="$bleu.font"/>
										</xsl:attribute>

										<xsl:value-of select="../../brieflichestimmabgabe" />
									</fo:block>
								</fo:block-container>

								<fo:block-container height="36mm">
									<fo:block>
										<fo:external-graphic src="{imageenveloppevotecorrespondance}"
                                                             content-height="20.7mm"
                                                             padding-left="30.3mm"
                                                             padding-top="8mm" />
									</fo:block>
								</fo:block-container>

								<fo:block-container height="48.5mm">

									<fo:block font-size="10pt"
                                              line-height="13pt">

										<fo:block>
											Die <fo:inline font-weight="bold">briefliche Stimmabgabe</fo:inline> wird nur gezählt, wenn
										</fo:block>

										<fo:block margin-top="2.3mm">
											<fo:table>
												<fo:table-column column-width="7mm"/>
												<fo:table-column column-width="77mm"/>
												<fo:table-body>
													<fo:table-row>
														<fo:table-cell>
															<fo:block font-size="12pt">
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline>der Stimmzettel</fo:inline>
																<fo:inline font-weight="bold"> mit dem Stimmrechtsausweis</fo:inline>
																<fo:inline> zurückgeschickt wird</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
													<fo:table-row>
														<fo:table-cell>
															<fo:block font-size="12pt">
																<xsl:text>&#x25ba;</xsl:text>
															</fo:block>
														</fo:table-cell>
														<fo:table-cell>
															<fo:block font-size="10pt" margin-top="0.5mm">
																<fo:inline>und bis </fo:inline>
																<fo:inline font-weight="bold">
																	<xsl:value-of select="datescrutin" />
																</fo:inline>
																<fo:inline> bei der zuständigen Stelle eintrifft.</fo:inline>
																<fo:block line-height="7pt"
																		  linefeed-treatment="preserve">
																	<xsl:text>&#10;</xsl:text>
																</fo:block>
															</fo:block>
														</fo:table-cell>
													</fo:table-row>
													<!--<fo:table-row>
                                                <fo:table-cell>
                                                  <fo:block>
                                                    <xsl:text>&#x25ba;</xsl:text>
                                                  </fo:block>
                                                </fo:table-cell>
                                                <fo:table-cell>
                                                  <fo:block font-size="10pt" margin-top="0.5mm">
                                                    <fo:inline font-weight="bold">Rücksendeadresse sichtbar</fo:inline>
                                                    <fo:inline> ins Couvert legen</fo:inline>
                                                    <fo:block line-height="7pt"
                                                              linefeed-treatment="preserve">
                                                      <xsl:text>&#10;</xsl:text>
                                                    </fo:block>
                                                  </fo:block>
                                                </fo:table-cell>
                                              </fo:table-row>-->
												</fo:table-body>
											</fo:table>
										</fo:block>

									</fo:block>
								</fo:block-container>

							</fo:table-cell>

							<fo:table-cell margin-left="0.9mm">

								<fo:block-container height="12.5mm">
									<fo:block></fo:block>
								</fo:block-container>

								<xsl:call-template name="blocencadre">
									<xsl:with-param name="background_color" select="$bleu.background" />
								</xsl:call-template>

							</fo:table-cell>
						</fo:table-row>

					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>

		<!-- Espacement -->
		<fo:block-container height="15.2mm">
			<xsl:if test="$debug='true'">
				<xsl:attribute name="background-color">green</xsl:attribute>
			</xsl:if>
			<fo:block></fo:block>
		</fo:block-container>

		<fo:block-container height="22mm">

			<!--<xsl:if test="$debug='true'">
                <xsl:attribute name="background-color">yellow</xsl:attribute>
            </xsl:if>-->

			<fo:block>
				<fo:table table-layout="fixed">
					<fo:table-column column-width="120mm" />
					<fo:table-column column-width="66mm" />
					<fo:table-body>

						<fo:table-row>

							<fo:table-cell>

								<fo:block-container height="12mm">
									<fo:block font-size="20pt"
											  font-weight="bold"
											  margin-top="5.2mm">
										<xsl:value-of select="../../stimmrechtsausweis" />
									</fo:block>
								</fo:block-container>
								<fo:block-container height="10mm">
									<fo:block font-size="20pt"
											  font-weight="bold"
											  margin-top="1.4mm">
										<xsl:attribute name="color">
											<xsl:value-of select="$magenta.font"/>
										</xsl:attribute>

										<xsl:value-of select="../../elektronischestimmabgabe" />
									</fo:block>
								</fo:block-container>

							</fo:table-cell>

							<fo:table-cell>

								<fo:block font-size="0">
									<fo:external-graphic src="{imageflecheelectroniquedroite}"
                                                         content-height="15.2mm"
                                                         padding-top="5.85mm"
                                                         padding-left="50.5mm"/>
								</fo:block>
							</fo:table-cell>
						</fo:table-row>
					</fo:table-body>
				</fo:table>

			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="footer">

		<fo:block-container height="31.5mm"
                            font-family="Arial">

			<xsl:if test="$debug='true'">
				<xsl:attribute name="background-color">yellow</xsl:attribute>
			</xsl:if>

			<fo:block margin-top="0.3mm" font-size="10pt">
				<fo:table table-layout="fixed">
					<fo:table-column column-width="11mm" />
					<fo:table-column column-width="43.4mm" />
					<fo:table-column column-width="131.6mm" />
					<fo:table-body>

						<fo:table-row>
							<fo:table-cell>
								<fo:block></fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold">
									<xsl:value-of select="contact/line1" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block line-height="12pt">
									<xsl:value-of select="contact/line2" />
								</fo:block>
								<fo:block line-height="12pt">
									<xsl:value-of select="contact/line3" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

						<fo:table-row >
							<fo:table-cell>
								<fo:block></fo:block>
							</fo:table-cell>
							<fo:table-cell>
								<fo:block font-weight="bold" margin-top="1.5mm">
									<xsl:value-of select="contact/line4" />
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block line-height="12pt" margin-top="1.5mm">
									<xsl:value-of select="contact/line5" />
								</fo:block>
							</fo:table-cell>
						</fo:table-row>

					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>

		<fo:block-container height="15.15mm">
			<xsl:if test="$debug='true'">
				<xsl:attribute name="background-color">green</xsl:attribute>
			</xsl:if>
			<fo:block></fo:block>
		</fo:block-container>

		<fo:block-container height="104mm">
			<fo:block font-family="Arial">
				<fo:table table-layout="fixed">
					<fo:table-column column-width="93.5mm" />
					<fo:table-column column-width="92.5mm" />
					<fo:table-body>

						<fo:table-row>
							<fo:table-cell margin-right="1mm">

								<fo:block-container height="12mm">
									<fo:block font-size="20pt"
                                              font-weight="bold"
                                              margin-top="5.2mm">
										<xsl:value-of select="../../stimmrechtsausweis" />
									</fo:block>
								</fo:block-container>
								<fo:block-container height="10mm">
									<fo:block font-size="20pt"
                                              font-weight="bold"
                                              line-height="22pt"
                                              margin-top="1.3mm">
										<xsl:attribute name="color">
											<xsl:value-of select="$vert.font"/>
										</xsl:attribute>

										<xsl:value-of select="../../personlichestimmabgabe" />
									</fo:block>
								</fo:block-container>

								<fo:block-container height="43mm">
									<fo:block>
										<fo:external-graphic src="{imageflecheurnedroite}"
                                                             content-height="34.3mm"
                                                             padding-left="23.3mm"
                                                             padding-top="9.2mm" />
									</fo:block>
								</fo:block-container>

								<fo:block-container>
									<fo:block font-size="10pt"
                                              font-weight="bold"
                                              margin-top="4.95mm">

										<xsl:value-of select="offnungszeiten" />
									</fo:block>

									<fo:block margin-top="2.3mm">
										<xsl:apply-templates select="bureauxdevote" />
									</fo:block>
								</fo:block-container>

								<fo:block-container>
									<fo:block margin-top="2.35mm">
									</fo:block>
								</fo:block-container>

								<fo:block-container>
									<fo:block>
										<xsl:apply-templates select="bureauxdevotehorairesouverture" />
									</fo:block>
								</fo:block-container>

							</fo:table-cell>

							<fo:table-cell margin-left="0.9mm">

								<fo:block-container height="12.5mm">
									<fo:block></fo:block>
								</fo:block-container>

								<xsl:call-template name="blocencadre">
									<xsl:with-param name="background_color" select="$vert.background" />
								</xsl:call-template>

							</fo:table-cell>
						</fo:table-row>

					</fo:table-body>
				</fo:table>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="bureauxdevote">
		<fo:table>
			<fo:table-column column-width="7mm"/>
			<fo:table-column column-width="85mm"/>
			<fo:table-body>
				<xsl:apply-templates select="bureaudevote">
				</xsl:apply-templates>
			</fo:table-body>
		</fo:table>
	</xsl:template>

	<xsl:template match="bureaudevote">
		<fo:table-row line-height="12pt">
			<fo:table-cell>
				<fo:block>
					<xsl:text>&#x25ba;</xsl:text>
				</fo:block>
			</fo:table-cell>
			<fo:table-cell>
				<fo:block font-size="10pt" margin-top="0.1mm">

					<fo:inline>
						<xsl:value-of select="adresse" />
					</fo:inline>

					<xsl:if test="estaccessiblepersonnemobilitereduite = 'true'">
						<!-- espace -->
						<fo:inline>&#160;</fo:inline>
						<!-- symbole wheeling chair -->
						<fo:inline font-family="Webdings">&#233;</fo:inline>
					</xsl:if>

					<xsl:if test="remarque != ''">
						<fo:block margin-top="0.35mm">
							<fo:inline>
								<xsl:value-of select="remarque"/>
							</fo:inline>
						</fo:block>
					</xsl:if>

				</fo:block>
			</fo:table-cell>
		</fo:table-row>
	</xsl:template>

	<xsl:template match="bureauxdevotehorairesouverture">
		<fo:block font-size="10pt"
				  font-weight="bold">
			<xsl:value-of select="debut" />
		</fo:block>
		<fo:block font-size="10pt"
				  font-weight="bold">
			<xsl:value-of select="fin" />
		</fo:block>
	</xsl:template>

	<xsl:template name="versand">
		<xsl:param name="libelle" />
		<fo:block-container position="fixed"
                            top="143mm"
                            left="12mm">
			<fo:block>
				<fo:inline font-family="Arial"
                           font-size="10pt"
                           background-color="white"
                           padding-left="0.5mm"
                           padding-right="0.5mm">
					<xsl:value-of select="$libelle" />
				</fo:inline>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template name="hierabtrennen">
		<xsl:param name="libelle" />
		<fo:block-container position="fixed"
                            top="292mm"
                            left="12mm">
			<fo:block>
				<fo:inline font-family="Arial"
                           font-size="10pt"
                           background-color="white"
                           padding-left="0.5mm"
                           padding-right="0.5mm">
					<xsl:value-of select="$libelle" />
				</fo:inline>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template name="hierabtrennentop">
		<xsl:param name="libelle" />
		<fo:block-container position="fixed"
							top="142.45mm"
							left="0">
			<fo:block>
				<xsl:call-template name="ligne_couper_ici_svg"/>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template name="hierabtrennendown">
		<xsl:param name="libelle" />
		<fo:block-container position="fixed"
							top="291.45mm"
							left="0">
			<fo:block>
				<xsl:call-template name="ligne_couper_ici_svg"/>
			</fo:block>
		</fo:block-container>
	</xsl:template>

	<xsl:template name="ligne_couper_ici_svg">
		<fo:instream-foreign-object>

			<svg
			   width="210.00014mm"
			   height="7.2262716mm"
			   viewBox="0 0 210.00014 7.2262716"
			   version="1.1"
			   xmlns:sodipodi="http://sodipodi.sourceforge.net/DTD/sodipodi-0.dtd"
			   xmlns="http://www.w3.org/2000/svg"
			   xmlns:svg="http://www.w3.org/2000/svg">
				<defs
				   id="defs2">
					<clipPath
					   clipPathUnits="userSpaceOnUse"
					   id="clipPath1726">
						<path
						   d="M 0,0 H 595.276 V 1258.583 H 0 Z"
						   id="path1724" />
					</clipPath>
				</defs>
				<g
				   id="layer1"
				   transform="translate(-0.46385031,-74.974492)">
					<g
					   id="g1720"
					   transform="matrix(0.35277777,0,0,-0.35277777,0.46385031,227.52139)">
						<g
						   id="g1722"
						   clip-path="url(#clipPath1726)">
							<g
							   id="g1728"
							   transform="translate(-13.2284,422.1622)">
								<path
								   d="M 0,0 H 617.575"
								   style="fill:none;stroke:#231f20;stroke-width:0.75;stroke-linecap:butt;stroke-linejoin:miter;stroke-miterlimit:4;stroke-dasharray:3.013, 3.013;stroke-dashoffset:0;stroke-opacity:1"
								   id="path1730" />
							</g>
						</g>
					</g>
					<text
					   style="font-variant:normal;font-weight:bold;font-stretch:normal;font-size:3.52778px;font-family:Arial;writing-mode:lr-tb;fill:#231f20;fill-opacity:1;fill-rule:nonzero;stroke:none;stroke-width:0.352778"
					   id="text1734"
					   x="5.4338164"
					   y="77.499748">
						<tspan
			x="5.4338164 8.002038 9.027215 11.021111 12.393777 13.37449 15.3751 17.563028 18.800219 20.201448 22.186884 24.361048 26.55533 28.540407"
			y="77.499748"
			id="tspan1732"
			style="stroke-width:0.352778">Hier abtrennen</tspan>
					</text>
					<text
					   style="font-variant:normal;font-weight:normal;font-stretch:normal;font-size:8.81944px;font-family:Wingdings;writing-mode:lr-tb;fill:#231f20;fill-opacity:1;fill-rule:nonzero;stroke:none;stroke-width:0.352778"
					   id="text1738"
					   x="32.463829"
					   y="81.721161">
						<tspan
			x="32.463829"
			y="81.721161"
			id="tspan1736"
			style="stroke-width:0.352778"></tspan>
					</text>
					<text
					   transform="scale(-1)"
					   style="font-variant:normal;font-weight:bold;font-stretch:normal;font-size:3.52778px;font-family:Arial;writing-mode:lr-tb;fill:#231f20;fill-opacity:1;fill-rule:nonzero;stroke:none;stroke-width:0.352778"
					   id="text1742"
					   x="-204.99385"
					   y="-79.675507">
						<tspan
				 x="-204.99385 -202.42563 -201.40047 -199.40656 -198.03391 -197.05318 -195.05258 -192.86465 -191.62746 -190.22623 -188.24078 -186.06662 -183.87234 -181.88727"
				 y="-79.675507"
				 id="tspan1740"
				 style="stroke-width:0.352778">Hier abtrennen</tspan>
					</text>
					<text
					   transform="scale(-1,1)"
					   style="font-variant:normal;font-weight:normal;font-stretch:normal;font-size:8.81944px;font-family:Wingdings;writing-mode:lr-tb;fill:#231f20;fill-opacity:1;fill-rule:nonzero;stroke:none;stroke-width:0.352778"
					   id="text1746"
					   x="-178.66386"
					   y="81.771149">
						<tspan
			x="-178.66386"
			y="81.771149"
			id="tspan1744"
			style="stroke-width:0.352778"></tspan>
					</text>
				</g>
			</svg>

		</fo:instream-foreign-object>
	</xsl:template>


	<xsl:template name="blocencadre">
		<xsl:param name="background_color" />

		<fo:block-container height="11mm"
                            margin-bottom="1mm"
                            display-align="center">

			<xsl:attribute name="background-color">
				<xsl:value-of select="$background_color"/>
			</xsl:attribute>

			<fo:block margin-left="4mm"
                      font-size="10pt"
                      line-height="13pt">
				<xsl:value-of select="../common/texteencadre1" />
			</fo:block>
		</fo:block-container>

		<fo:block-container height="35mm"
                            margin-bottom="1mm"
                            display-align="center">

			<xsl:attribute name="background-color">
				<xsl:value-of select="$background_color"/>
			</xsl:attribute>

			<fo:block margin-left="4mm"
                      padding-top="1mm"
                      font-size="10pt"
                      line-height="13pt"
                      linefeed-treatment="preserve">
				<xsl:value-of select="../common/texteencadre2" />
			</fo:block>
		</fo:block-container>

		<fo:block-container height="50mm"
                            display-align="center">

			<xsl:attribute name="background-color">
				<xsl:value-of select="$background_color"/>
			</xsl:attribute>

			<fo:block margin-left="4mm"
                      font-size="10pt"
                      line-height="13pt">

				<fo:block font-weight="bold">
					<xsl:value-of select="../common/texteencadre3gras1" />
				</fo:block>

				<fo:block>
					<xsl:value-of select="../common/texteencadre3normal2" />
				</fo:block>

				<fo:block>
					<xsl:value-of select="../common/texteencadre3normal3" />
				</fo:block>

				<fo:block>
					<xsl:value-of select="../common/texteencadre3normal4" />
				</fo:block>

				<xsl:if test="../common/texteencadre3normal5 != ''">
					<fo:block>
						<xsl:value-of select="../common/texteencadre3normal5" />
					</fo:block>
				</xsl:if>

				<xsl:if test="../common/texteencadre3normal6 != ''">
					<fo:block>
						<xsl:value-of select="../common/texteencadre3normal6" />
					</fo:block>
				</xsl:if>

				<fo:block linefeed-treatment="preserve">
					<xsl:text>&#13;</xsl:text>
					<xsl:text>&#10;</xsl:text>
				</fo:block>

				<fo:block font-weight="bold">
					<xsl:value-of select="../common/texteencadre3gras3" />
				</fo:block>

				<fo:block>
					<xsl:value-of select="../common/texteencadre3normal7" />
				</fo:block>

			</fo:block>

		</fo:block-container>

	</xsl:template>

	<xsl:template match="elections">

		<xsl:apply-templates select="election" />

	</xsl:template>

	<xsl:template match="election">

		<xsl:if test="@type='majoritaire'">
			<xsl:call-template name="electionmajoritaire" />
		</xsl:if>

		<xsl:if test="@type='proportionnelle'">
			<xsl:call-template name="electionproportionnelle" />
		</xsl:if>

	</xsl:template>

	<xsl:template match="entetescrutin">

		<xsl:param name="displayindexrecord" select="'false'" />
		<xsl:param name="display-remaining-pages-index-record-abraxas" />
		<xsl:param name="libelle_long" select="'false'"/>

		<!-- ce bloc fait office d'espacement. Il peut contenir l'index-record ou non, il fera toujours la même hauteur. -->

		<fo:block-container height="12mm"
                        display-align="after">
			<fo:block>
				<xsl:if test="$displayindexrecord = 'true'">
					<xsl:apply-templates select="../indexrecord">
						<xsl:with-param name="display-remaining-pages-index-record-abraxas"
                                        select="$display-remaining-pages-index-record-abraxas" />
					</xsl:apply-templates>
				</xsl:if>
			</fo:block>
		</fo:block-container>

		<!-- Logo - Nom prénom -->

		<fo:block-container height="25.5mm">
			<fo:table table-layout="fixed"
                      keep-together="always">

				<fo:table-column column-width="auto" />
				<fo:table-column column-width="auto"/>

				<fo:table-body>
					<fo:table-row>

						<fo:table-cell>
							<fo:block>
								<fo:external-graphic src="{imagebs}"
                                                     content-height="22mm"
                                                     padding-top="-5.5mm"
                                                     padding-left="-2.7mm"/>
							</fo:block>
						</fo:table-cell>

						<fo:table-cell>
							<fo:block text-align="right"
                                      font-family="Arial"
                                      font-size="10pt"
                                      margin-top="5mm">
								<fo:block>
									<xsl:apply-templates select="../../firstpage/firsta5/scrutindu" />
								</fo:block>
								<fo:block>
									<xsl:apply-templates select="../../firstpage/cartedevote/nomprenom" />
								</fo:block>
							</fo:block>
						</fo:table-cell>

					</fo:table-row>
				</fo:table-body>
			</fo:table>
		</fo:block-container>

		<!-- Prüfcodes -->

		<fo:block-container>
			<fo:table table-layout="fixed"
                      keep-together="always">

				<fo:table-column column-width="10mm" />
				<fo:table-column column-width="auto"/>

				<fo:table-body>
					<fo:table-row>

						<fo:table-cell>
							<fo:block>
								<fo:external-graphic src="{imagecodeverification}"
                                                     content-height="7.6mm"
                                                     padding-top="0mm"
                                                     padding-left="0mm"/>
							</fo:block>
						</fo:table-cell>

						<fo:table-cell display-align="center">
							<fo:block font-family="Arial">

								<fo:inline font-size="14pt"
                                           font-weight="bold">
									<xsl:apply-templates select="prufcodes" />
								</fo:inline>

								<xsl:if test="$libelle_long = 'false'">
									<fo:inline font-size="10pt">
										<!-- space -->
										<xsl:text>&#32;</xsl:text>
										<xsl:apply-templates select="fortsetzung" />
									</fo:inline>
								</xsl:if>

							</fo:block>
						</fo:table-cell>

					</fo:table-row>

					<xsl:if test="$libelle_long = 'true'">
						<fo:table-row>

							<fo:table-cell>
								<fo:block>
								</fo:block>
							</fo:table-cell>

							<fo:table-cell>
								<fo:block font-family="Arial"
                                          font-size="10pt">

									<xsl:apply-templates select="libellecodeverification" />
								</fo:block>
							</fo:table-cell>

						</fo:table-row>
					</xsl:if>
				</fo:table-body>
			</fo:table>
		</fo:block-container>
	</xsl:template>

	<xsl:template match="piedpagescrutin">
		<xsl:param name="displaynumerotation" />
		<xsl:param name="firstpage" />
		<xsl:param name="displaysuiteaudos" select="'false'"/>

		<fo:block-container height="10mm">

			<fo:table table-layout="fixed">
				<fo:table-column column-width="auto" />
				<fo:table-column column-width="30mm" />
				<fo:table-column column-width="auto" />
				<fo:table-body>
					<fo:table-row>
						<fo:table-cell>
							<fo:block text-align="left"
                                      font-size="8pt"
                                      margin-right="0mm"
                                      color="white">
								<!-- Blanc sur blanc -->
								<xsl:if test="$displaynumerotation = 'true'">
									XXX_NUM2
								</xsl:if>
							</fo:block>
						</fo:table-cell>
						<fo:table-cell>
							<fo:block text-align="center"
                                      font-size="9pt"
                                      color="white">
								<!-- Blanc sur blanc -->
								<!--<xsl:if test="$firstpage = 'true'">
                  <xsl:attribute name="color">White</xsl:attribute>
                </xsl:if>-->
								XXX_NUM_XXX
								<xsl:if test="$firstpage = 'true'">0</xsl:if>
								<xsl:if test="$firstpage = 'false'">1</xsl:if>
							</fo:block>
						</fo:table-cell>
						<fo:table-cell text-align="right"
                                       display-align="center">
							<!-- 
              Attention, si de modifications sont faîtes ici,
              il faut probablement également modifier le PostProcessor (ContinuedBackPage)
              -->
							<fo:block>
								<xsl:if test="$displaysuiteaudos = 'true'">
									<fo:inline font-family="Arial"
                                               font-size="10pt"
                                               padding-right="1.5mm">
										<xsl:apply-templates select="libellesuiteaudos" />

									</fo:inline>
									<fo:inline>
										<fo:external-graphic src="{imagetriangle}"
                                                             content-height="3.4mm"
                                                             content-width="2.7mm"/>
									</fo:inline>
								</xsl:if>
							</fo:block>
						</fo:table-cell>
					</fo:table-row>
				</fo:table-body>
			</fo:table>
		</fo:block-container>

	</xsl:template>

	<xsl:template name="electionmajoritaire">

		<fo:block span="all"
                  font-size="14pt"
                  font-family="Arial"
                  font-weight="bold"
                  padding-top="3mm"
                  padding-bottom="2mm">

			<xsl:apply-templates select="electiondu" />

		</fo:block>

		<xsl:apply-templates select="listemajoritaire" />

		<fo:block span="all">
			<xsl:if test="pagebreak = 'true'">
				<xsl:attribute name="page-break-after">always</xsl:attribute>
			</xsl:if>
		</fo:block>

	</xsl:template>

	<xsl:template name="electionproportionnelle">

		<fo:block span="all"
                  padding-top="3mm"
                  padding-bottom="2mm">

			<fo:table table-layout="fixed"
                      keep-together="always">

				<fo:table-column column-width="auto" />
				<fo:table-column column-width="56mm"/>
				<fo:table-body>
					<fo:table-row>
						<fo:table-cell>
							<fo:block font-size="14pt"
                                      font-family="Arial"
                                      font-weight="bold">

								<xsl:apply-templates select="electiondu" />

							</fo:block>
						</fo:table-cell>
						<fo:table-cell>
							<fo:block font-size="9pt"
                                      font-family="Arial">
								<xsl:if test="instructionscumul/instructions1">
									<fo:block>
										<xsl:apply-templates select="instructionscumul/instructions1"/>
									</fo:block>
								</xsl:if>
								<xsl:if test="instructionscumul/instructions2">
									<fo:block>
										<xsl:apply-templates select="instructionscumul/instructions2"/>
									</fo:block>
								</xsl:if>
								<xsl:if test="instructionscumul/instructions3">
									<fo:block>
										<xsl:apply-templates select="instructionscumul/instructions3"/>
									</fo:block>
								</xsl:if>
							</fo:block>
						</fo:table-cell>
					</fo:table-row>
				</fo:table-body>
			</fo:table>

		</fo:block>

		<xsl:apply-templates select="listeproportionnelle"/>

		<fo:block span="all">
			<xsl:if test="pagebreak = 'true'">
				<xsl:attribute name="page-break-after">always</xsl:attribute>
			</xsl:if>
		</fo:block>

	</xsl:template>

	<xsl:template match="listemajoritaire">

		<!-- La ligne verticale de séparation tout à droite du tableau des élections est cachée par les region-end des remainingpage -->
		<fo:block font-size="9pt"
                  line-height="12pt"
                  padding-bottom="3mm"
                  padding-right="3mm"
                  border-right="solid black 1px">

			<fo:table table-layout="fixed"
                      keep-together="always">

				<fo:table-column column-width="auto" />
				<!-- Colonne contenant uniquement un leader pour éviter un chevauchement entre les différents textes -->
				<fo:table-column column-width="2mm" />
				<fo:table-column column-width="8mm"/>

				<xsl:if test="listeheader/no and listeheader/nomprenom">
					<fo:table-header>
						<fo:table-row>
							<fo:table-cell number-columns-spanned="3">

								<fo:block wrap-option="wrap"
                                          keep-together="auto">
									<xsl:apply-templates select="listeheader/no"/>
								</fo:block>

							</fo:table-cell>
						</fo:table-row>

						<fo:table-row>
							<fo:table-cell number-columns-spanned="3">

								<fo:block wrap-option="wrap"
                                          keep-together="auto">
									<xsl:apply-templates select="listeheader/nomprenom"/>
								</fo:block>

							</fo:table-cell>
						</fo:table-row>
					</fo:table-header>
				</xsl:if>

				<fo:table-body>
					<xsl:apply-templates select="candidatmajoritaire"/>
				</fo:table-body>

			</fo:table>

		</fo:block>
	</xsl:template>

	<xsl:template match="listeproportionnelle">

		<!-- La ligne verticale de séparation tout à droite du tableau des élections est cachée par les region-end des remainingpage -->
		<fo:block font-size="9pt"
                  line-height="12pt"
                  padding-bottom="3mm"
                  padding-right="3mm"
                  border-right="solid black 1px">

			<fo:table table-layout="fixed">

				<fo:table-column column-width="8mm"/>
				<!-- Colonne contenant uniquement un leader pour éviter un chevauchement entre les différents textes -->
				<fo:table-column column-width="2mm" />
				<fo:table-column column-width="auto" />
				<!-- Colonne contenant uniquement un leader pour éviter un chevauchement entre les différents textes -->
				<fo:table-column column-width="2mm" />

				<xsl:if test="../code1">
					<xsl:choose>
						<xsl:when test="../code2">
							<fo:table-column column-width="8mm"/>
						</xsl:when>
						<xsl:otherwise>
							<fo:table-column column-width="13mm"/>
						</xsl:otherwise>
					</xsl:choose>
				</xsl:if>

				<xsl:if test="../code2">
					<!-- Colonne contenant uniquement un leader pour éviter un chevauchement entre les différents textes -->
					<fo:table-column column-width="2mm"/>
					<fo:table-column column-width="8mm"/>
				</xsl:if>

				<xsl:if test="../code3">
					<!-- Colonne contenant uniquement un leader pour éviter un chevauchement entre les différents textes -->
					<fo:table-column column-width="2mm"/>
					<fo:table-column column-width="8mm"/>
				</xsl:if>

				<fo:table-header>
					<fo:table-row>

						<fo:table-cell number-columns-spanned="2">
							<fo:block background-color="rgb(192,192,192)"
                                      margin-bottom="2mm"
                                      padding-left="1mm">
								<xsl:apply-templates select="../no"/>
							</fo:block>
						</fo:table-cell>

						<fo:table-cell number-columns-spanned="2">
							<fo:block background-color="rgb(192,192,192)"
                                      margin-bottom="2mm"
                                      wrap-option="wrap">
								<xsl:apply-templates select="../nomprenom"/>
							</fo:block>
						</fo:table-cell>

						<xsl:if test="../code1">
							<fo:table-cell>
								<xsl:if test="../code2">
									<xsl:attribute name="number-columns-spanned">2</xsl:attribute>
								</xsl:if>
								<fo:block background-color="rgb(192,192,192)"
                                          margin-bottom="2mm">
									<xsl:apply-templates select="../code1"/>
								</fo:block>
							</fo:table-cell>
						</xsl:if>

						<xsl:if test="../code2">
							<fo:table-cell>
								<xsl:if test="../code3">
									<xsl:attribute name="number-columns-spanned">2</xsl:attribute>
								</xsl:if>
								<fo:block background-color="rgb(192,192,192)"
                                          margin-bottom="2mm">
									<xsl:apply-templates select="../code2"/>
								</fo:block>
							</fo:table-cell>
						</xsl:if>

						<xsl:if test="../code3">
							<fo:table-cell>
								<fo:block background-color="rgb(192,192,192)"
                                          margin-bottom="2mm">
									<xsl:apply-templates select="../code3"/>
								</fo:block>
							</fo:table-cell>
						</xsl:if>

					</fo:table-row>
				</fo:table-header>

				<fo:table-body>
					<xsl:apply-templates select="candidatproportionnelle"/>
				</fo:table-body>

			</fo:table>

		</fo:block>
	</xsl:template>

	<xsl:template match="candidatmajoritaire">

		<fo:table-row>

			<fo:table-cell>
				<fo:block-container overflow="hidden">
					<fo:block text-align="justify"
                              wrap-option="no-wrap">
						<fo:inline>
							<xsl:apply-templates select="nomprenom" />
						</fo:inline>
						<fo:leader leader-pattern="rule"
                                   rule-thickness="0.15mm"
                                   leader-length.optimum="80mm"/>
					</fo:block>
				</fo:block-container>
			</fo:table-cell>

			<xsl:call-template name="celluleantichevauchement" />

			<fo:table-cell>
				<fo:block background-color="white">
					<fo:leader leader-pattern="rule"
                               rule-thickness="0.15mm"
                               leader-length.optimum="1mm"/>
					<xsl:apply-templates select="code1" />
				</fo:block>
			</fo:table-cell>

		</fo:table-row>

	</xsl:template>

	<xsl:template match="candidatproportionnelle">

		<fo:table-row>

			<xsl:if test="@type!='liste'">
				<xsl:attribute name="keep-with-previous">always</xsl:attribute>
			</xsl:if>

			<xsl:if test="no != ''">

				<fo:table-cell>
					<fo:block text-align="justify">

						<xsl:if test="@type='liste'">
							<xsl:attribute name="font-weight">bold</xsl:attribute>
							<xsl:attribute name="margin-top">2mm</xsl:attribute>
						</xsl:if>

						<fo:inline>
							<xsl:apply-templates select="no" />
						</fo:inline>


						<fo:leader leader-pattern="rule"
                                   rule-thickness="0.15mm"
                                   leader-length.optimum="5mm"/>

					</fo:block>
				</fo:table-cell>

				<xsl:call-template name="celluleantichevauchement" />

			</xsl:if>


			<fo:table-cell>
				<xsl:if test="not(no)">
					<xsl:attribute name="number-columns-spanned">3</xsl:attribute>
				</xsl:if>

				<fo:block-container overflow="hidden">
					<fo:block text-align="justify"
                              wrap-option="no-wrap">

						<xsl:if test="@type='liste'">
							<xsl:attribute name="font-weight">bold</xsl:attribute>
							<xsl:attribute name="margin-top">2mm</xsl:attribute>
						</xsl:if>

						<fo:inline>
							<xsl:apply-templates select="nomprenom" />
						</fo:inline>
						<fo:leader leader-pattern="rule"
                                   rule-thickness="0.15mm"
                                   leader-length.minimum="3mm"
                                   leader-length.optimum="70mm"/>
					</fo:block>

				</fo:block-container>
			</fo:table-cell>

			<xsl:call-template name="celluleantichevauchement" />

			<fo:table-cell>
				<fo:block text-align="justify"
                          background-color="white">

					<xsl:if test="@type='liste'">
						<xsl:attribute name="font-weight">bold</xsl:attribute>
						<xsl:attribute name="margin-top">2mm</xsl:attribute>
					</xsl:if>

					<fo:inline>
						<xsl:apply-templates select="code1" />
					</fo:inline>

					<xsl:if test="code2">
						<fo:leader leader-pattern="rule"
                                   rule-thickness="0.15mm"
                                   leader-length.optimum="1mm"/>
					</xsl:if>

				</fo:block>
			</fo:table-cell>

			<xsl:if test="code2">

				<xsl:call-template name="celluleantichevauchement" />

				<fo:table-cell>
					<fo:block text-align="justify"
                              background-color="white">

						<xsl:if test="@type='liste'">
							<xsl:attribute name="margin-top">2mm</xsl:attribute>
							<xsl:attribute name="font-weight">bold</xsl:attribute>
						</xsl:if>

						<fo:inline>
							<xsl:apply-templates select="code2" />
						</fo:inline>

						<xsl:if test="code3">
							<fo:leader leader-pattern="rule"
                                       rule-thickness="0.15mm"
                                       leader-length.optimum="1mm"/>
						</xsl:if>

					</fo:block>
				</fo:table-cell>

			</xsl:if>

			<xsl:if test="code3">

				<xsl:call-template name="celluleantichevauchement" />

				<fo:table-cell>
					<fo:block text-align="justify"
                              background-color="white">

						<xsl:if test="@type='liste'">
							<xsl:attribute name="margin-top">2mm</xsl:attribute>
							<xsl:attribute name="font-weight">bold</xsl:attribute>
						</xsl:if>

						<fo:inline>
							<xsl:apply-templates select="code3" />
						</fo:inline>

					</fo:block>
				</fo:table-cell>

			</xsl:if>

		</fo:table-row>

	</xsl:template>

	<xsl:template name="celluleantichevauchement">
		<fo:table-cell>
			<fo:block>

				<xsl:if test="@type='liste'">
					<xsl:attribute name="font-weight">bold</xsl:attribute>
					<xsl:attribute name="margin-top">2mm</xsl:attribute>
				</xsl:if>

				<fo:leader leader-pattern="rule"
                            rule-thickness="0.15mm"
                            leader-length.minimum="2mm" />
			</fo:block>
		</fo:table-cell>
	</xsl:template>

	<xsl:template name="page_blanche">
		<fo:static-content flow-name="xsl-region-before-blank">
			<fo:block-container height="10mm">
				<fo:block color="white">
					XXX_REMOVE_PREVIOUS_BACK_PAGE_XXX
				</fo:block>
			</fo:block-container>
			<fo:block-container height="135.5mm"
                                display-align="center">
				<fo:block font-size="9pt"
                          text-align="center">
					<fo:inline>
						Diese Seite wurde bewusst leer gelassen.
					</fo:inline>
				</fo:block>
			</fo:block-container>

			<fo:block-container height="149mm"
                                display-align="center">
				<fo:block font-size="9pt"
                          text-align="center">
					<fo:inline>
						Diese Seite wurde bewusst leer gelassen.
					</fo:inline>
				</fo:block>
			</fo:block-container>

			<fo:block-container height="149.5mm"
                                display-align="center">
				<fo:block font-size="9pt"
                          text-align="center">
					<fo:inline>
						Diese Seite wurde bewusst leer gelassen.
					</fo:inline>
				</fo:block>
			</fo:block-container>

		</fo:static-content>

		<fo:static-content flow-name="xsl-region-after-blank">
			<fo:block>
			</fo:block>
		</fo:static-content>
	</xsl:template>

</xsl:stylesheet>