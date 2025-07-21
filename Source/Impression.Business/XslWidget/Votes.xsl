<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="votations">
    <xsl:param name="language" select="''" />

    <votes>
      <xsl:apply-templates select="groupesVotations" >
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </votes>
  </xsl:template>

  <xsl:template match="groupesVotations">
    <xsl:param name="language" />

    <votegroups>
      <xsl:for-each select="groupeVotation">
        <votegroup>
          <votedescription>
            <xsl:choose>
              <xsl:when test="$language != ''">
                <xsl:value-of select="votedescription/*[name() = $language]" />
              </xsl:when>
              <xsl:otherwise>
                <xsl:call-template name="multilanguage">
                  <xsl:with-param name="data" select="votedescription" />
                </xsl:call-template>
              </xsl:otherwise>
            </xsl:choose>
          </votedescription>
          <xsl:apply-templates select="votation">
            <xsl:with-param name="language" select="$language" />
          </xsl:apply-templates>
          <pagebreak>
            <xsl:value-of select="pagebreak" />
          </pagebreak>
        </votegroup>
      </xsl:for-each>
    </votegroups>
  </xsl:template>

  <xsl:template match="votation">
    <xsl:param name="language" />

    <vote>
      <istiebreakquestion>
        <xsl:value-of select="istiebreakquestion"/>
      </istiebreakquestion>

      <no>
        <xsl:value-of select="no"/>
        <xsl:text>.</xsl:text>
      </no>

      <ballotquestiontitle>
        <xsl:choose>
          <xsl:when test="$language != ''">
            <xsl:value-of select="ballotquestiontitle/*[name() = $language]" />
          </xsl:when>
          <xsl:otherwise>
            <xsl:call-template name="multilanguage">
              <xsl:with-param name="data" select="ballotquestiontitle" />
            </xsl:call-template>
          </xsl:otherwise>
        </xsl:choose>
      </ballotquestiontitle>

      <xsl:apply-templates select="answers">
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </vote>
  </xsl:template>

  <xsl:template match="answers">
    <xsl:param name="language" />

    <answers>
      <xsl:apply-templates select="answer">
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </answers>
  </xsl:template>

  <xsl:template match="answer">
    <xsl:param name="language" />

    <answer>
      <answerinfo>
        <xsl:choose>
          <xsl:when test="$language != ''">
            <xsl:value-of select="answerinfo/*[name() = $language]" />
          </xsl:when>
          <xsl:otherwise>
            <xsl:call-template name="multilanguage">
              <xsl:with-param name="data" select="answerinfo" />
            </xsl:call-template>
          </xsl:otherwise>
        </xsl:choose>
      </answerinfo>

      <choicereturncode>
        <xsl:value-of select="choicereturncode"/>
      </choicereturncode>
    </answer>
  </xsl:template>

  <xsl:template name="multilanguage">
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

  <xsl:template match="b">
    <b>
      <xsl:apply-templates/>
    </b>
  </xsl:template>

  <xsl:template match="strong">
    <b>
      <xsl:apply-templates/>
    </b>
  </xsl:template>

</xsl:stylesheet>