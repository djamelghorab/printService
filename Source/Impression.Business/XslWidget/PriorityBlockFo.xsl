<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:fo="http://www.w3.org/1999/XSL/Format">

  <xsl:import href="res://DebugColorsFo.xsl" />

  <xsl:template match="priorityblock">
    <fo:block-container xsl:use-attribute-sets="debug.color.blue"
                        height="9mm">

      <fo:table table-layout="fixed">
        <fo:table-column column-width="50%" />
        <fo:table-column column-width="50%" />
        <fo:table-body>
          <fo:table-row>
            <fo:table-cell>
              <fo:block-container xsl:use-attribute-sets="debug.color.yellow"
                                  border="0.4mm solid black"
                                  display-align="center"
                                  padding-left="-0.4mm"
                                  padding-right="-0.4mm"
                                  height="9mm - 0.8mm">
                <fo:block>
                  <fo:table>
                    <fo:table-column column-width="15mm - 0.4mm" />
                    <fo:table-column column-width="20mm - 0.4mm" />
                    <fo:table-body>
                      <fo:table-row>
                        <fo:table-cell height="9mm - 0.8mm">
                          <fo:block font-size="20pt"
                                    font-weight="bold"
                                    text-align="center"
                                    margin-top="0.5mm">
                            <xsl:value-of select="pp" />
                          </fo:block>
                        </fo:table-cell>

                        <fo:table-cell height="9mm - 0.8mm">
                          <fo:block font-size="8pt"
                                    linefeed-treatment="preserve">
                            <xsl:value-of select="ppnpa" />
                          </fo:block>
                        </fo:table-cell>
                      </fo:table-row>
                    </fo:table-body>
                  </fo:table>
                </fo:block>
              </fo:block-container>
            </fo:table-cell>

            <fo:table-cell>
              <fo:block-container xsl:use-attribute-sets="debug.color.purple">
                <fo:block text-align="right"
                          margin-top="-0.4mm">
                  <fo:external-graphic src="{outgoingpriorityimage}"
                                       content-height="9mm" />
                </fo:block>
              </fo:block-container>
            </fo:table-cell>

          </fo:table-row>
        </fo:table-body>
      </fo:table>
    </fo:block-container>
  </xsl:template>

</xsl:stylesheet>