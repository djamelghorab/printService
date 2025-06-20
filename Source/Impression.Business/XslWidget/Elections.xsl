<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="Elections">
    <xsl:param name="language" select="''" />
    <xsl:param name="label_header_no" select="'N°'" />
    <xsl:param name="label_header_name" select="'Nom'" />
    <xsl:param name="label_header_code_1x" select="'1x'"/>
    <xsl:param name="label_header_code_2x" select="'2x'"/>
    <xsl:param name="label_header_code_3x" select="'3x'"/>
    <xsl:param name="label_accumulation_title" select="'Codes des candidats'" />
    <xsl:param name="label_accumulation_1" select="'&#171;1x&#187; = inscrit une fois'" />
    <xsl:param name="label_accumulation_2" select="'&#171;2x&#187; = inscrit deux fois (cumul)'" />
    <xsl:param name="label_accumulation_3" select="'&#171;3x&#187; = inscrit trois fois (cumul)'" />

    <elections>
      <xsl:apply-templates select="Election">
        <xsl:with-param name="language" select="$language" />
        <xsl:with-param name="label_header_no" select="$label_header_no" />
        <xsl:with-param name="label_header_name" select="$label_header_name" />
        <xsl:with-param name="label_header_code_1x" select="$label_header_code_1x" />
        <xsl:with-param name="label_header_code_2x" select="$label_header_code_2x" />
        <xsl:with-param name="label_header_code_3x" select="$label_header_code_3x" />
        <xsl:with-param name="label_accumulation_title" select="$label_accumulation_title" />
        <xsl:with-param name="label_accumulation_1" select="$label_accumulation_1" />
        <xsl:with-param name="label_accumulation_2" select="$label_accumulation_2" />
        <xsl:with-param name="label_accumulation_3" select="$label_accumulation_3" />
      </xsl:apply-templates>
    </elections>
  </xsl:template>

  <xsl:template match="Election">
    <xsl:param name="language" />
    <xsl:param name="label_header_no" />
    <xsl:param name="label_header_name" />
    <xsl:param name="label_header_code_1x" />
    <xsl:param name="label_header_code_2x" />
    <xsl:param name="label_header_code_3x" />
    <xsl:param name="label_accumulation_title" />
    <xsl:param name="label_accumulation_1" />
    <xsl:param name="label_accumulation_2" />
    <xsl:param name="label_accumulation_3" />

    <election>
      <electiondescription>
        <xsl:choose>
          <xsl:when test="$language != ''">
            <xsl:value-of select="ElectionDescription/*[name() = $language]" />
          </xsl:when>
          <xsl:otherwise>
            <xsl:call-template name="MultiLanguage">
              <xsl:with-param name="data" select="ElectionDescription" />
            </xsl:call-template>
          </xsl:otherwise>
        </xsl:choose>
      </electiondescription>

      <accumulation>
        <xsl:value-of select="Accumulation"/>
      </accumulation>

      <xsl:variable name="party_centered">
        <xsl:choose>
          <xsl:when test="CenteredType = 'PartyCentered'">
            <xsl:value-of select="'true'" />
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="'false'" />
          </xsl:otherwise>
        </xsl:choose>
      </xsl:variable>

      <partycentered>
        <xsl:value-of select="$party_centered"/>
      </partycentered>

      <pagebreak>
        <xsl:value-of select="PageBreak"/>
      </pagebreak>

      <xsl:if test="Accumulation &gt; 1">
        <accumulationinstructions>
          <title>
            <xsl:value-of select="$label_accumulation_title"/>
          </title>
          <label1x>
            <xsl:value-of select="$label_accumulation_1"/>
          </label1x>
          <label2x>
            <xsl:value-of select="$label_accumulation_2"/>
          </label2x>
          <xsl:if test="Accumulation &gt; 2">
            <label3x>
              <xsl:value-of select="$label_accumulation_3"/>
            </label3x>
          </xsl:if>
        </accumulationinstructions>
      </xsl:if>

      <tableheader>
        <no>
          <xsl:value-of select="$label_header_no"/>
        </no>

        <name>
          <xsl:value-of select="$label_header_name"/>
        </name>

        <xsl:if test="Accumulation &gt; 1 and Accumulation &lt; 3">
          <code1>
            <xsl:value-of select="$label_header_code_1x"/>
          </code1>
          <code2>
            <xsl:value-of select="$label_header_code_2x"/>
          </code2>
        </xsl:if>

        <xsl:if test="Accumulation &gt; 2">
          <code3>
            <xsl:value-of select="$label_header_code_3x"/>
          </code3>
        </xsl:if>
      </tableheader>

      <xsl:apply-templates select="ElectoralList">
        <xsl:sort select="OrderOfPrecedence" data-type="number" />
        <xsl:sort select="IndentureNumber" />
        <xsl:with-param name="language" select="$language" />
        <xsl:with-param name="label_header_name" select="$label_header_name" />
        <xsl:with-param name="label_header_code_1x" select="$label_header_code_1x" />
        <xsl:with-param name="label_header_code_2x" select="$label_header_code_2x" />
        <xsl:with-param name="label_header_code_3x" select="$label_header_code_3x" />
        <xsl:with-param name="party_centered" select="$party_centered" />
      </xsl:apply-templates>
    </election>
  </xsl:template>

  <xsl:template match="ElectoralList">
    <xsl:param name="language" />
    <xsl:param name="label_header_name" />
    <xsl:param name="label_header_code_1x" />
    <xsl:param name="label_header_code_2x" />
    <xsl:param name="label_header_code_3x" />
    <xsl:param name="party_centered" />

    <liste>
      <listempty>
        <xsl:value-of select="IsListEmpty" />
      </listempty>

      <xsl:if test="$party_centered = 'true'">
        <listeheader>
          <candidate>
            <no>
              <xsl:value-of select="IndentureNumber"/>
            </no>

            <name>
              <xsl:choose>
                <xsl:when test="$language != ''">
                  <xsl:value-of select="ListDescription/*[name() = $language]" />
                </xsl:when>
                <xsl:otherwise>
                  <xsl:call-template name="MultiLanguage">
                    <xsl:with-param name="data" select="ListDescription" />
                  </xsl:call-template>
                </xsl:otherwise>
              </xsl:choose>
            </name>

            <xsl:if test="../Accumulation &gt;= 1">
              <code1>
                <xsl:value-of select="Code1"/>
              </code1>
            </xsl:if>

            <xsl:if test="../Accumulation &gt; 1">
              <code2>
                <xsl:value-of select="Code2"/>
              </code2>
            </xsl:if>

            <xsl:if test="../Accumulation &gt; 2">
              <code3>
                <xsl:value-of select="Code3"/>
              </code3>
            </xsl:if>
          </candidate>
        </listeheader>
      </xsl:if>

      <xsl:apply-templates select="Candidate">
        <xsl:sort select="Sort" />
        <xsl:sort select="ReferenceOnPosition" />
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </liste>
  </xsl:template>

  <xsl:template match="Candidate">
    <xsl:param name="language" />

    <candidate>
      <no>
        <xsl:value-of select="ReferenceOnPosition"/>
      </no>

      <candidatetype>
        <xsl:value-of select="CandidateType"/>
      </candidatetype>

      <name>
        <xsl:choose>
          <xsl:when test="CandidateType = 'Candidate'">
            <xsl:value-of select="FamilyNameCallName" />
          </xsl:when>
          <xsl:when test="CandidateType = 'EmptyCandidate'">
            <xsl:choose>
              <xsl:when test="$language != ''">
                <xsl:value-of select="CandidateText/*[name() = $language]" />
              </xsl:when>
              <xsl:otherwise>
                <xsl:call-template name="MultiLanguage">
                  <xsl:with-param name="data" select="CandidateText" />
                </xsl:call-template>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:when test="CandidateType = 'WriteIns'">
            <xsl:choose>
              <xsl:when test="$language != ''">
                <xsl:value-of select="WriteInsText/*[name() = $language]" />
              </xsl:when>
              <xsl:otherwise>
                <xsl:call-template name="MultiLanguage">
                  <xsl:with-param name="data" select="WriteInsText" />
                </xsl:call-template>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
        </xsl:choose>
      </name>

      <xsl:if test="../../Accumulation &gt;= 1">
        <code1>
          <xsl:value-of select="Code1"/>
        </code1>
      </xsl:if>

      <xsl:if test="../../Accumulation &gt; 1">
        <code2>
          <xsl:value-of select="Code2"/>
        </code2>
      </xsl:if>

      <xsl:if test="../../Accumulation &gt; 2">
        <code3>
          <xsl:value-of select="Code3"/>
        </code3>
      </xsl:if>
    </candidate>
  </xsl:template>

  <xsl:template name="MultiLanguage">
    <xsl:param name="data" />

    <xsl:variable name="language_1" select="normalize-space($data/de)" />
    <xsl:variable name="language_2" select="normalize-space($data/rm)" />
    <xsl:variable name="language_3" select="normalize-space($data/it)" />

    <xsl:if test="$language_1 != ''">
      <xsl:value-of select="$language_1"/>
      <xsl:if test="$language_2 != '' or $language_3 != ''">
        <xsl:text> / </xsl:text>
      </xsl:if>
    </xsl:if>

    <xsl:if test="$language_2 != ''">
      <xsl:value-of select="$language_2"/>
      <xsl:if test="$language_3 != ''">
        <xsl:text> / </xsl:text>
      </xsl:if>
    </xsl:if>

    <xsl:if test="$language_3 != ''">
      <xsl:value-of select="$language_3"/>
    </xsl:if>
  </xsl:template>

</xsl:stylesheet>