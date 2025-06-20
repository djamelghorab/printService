<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="Votes">
    <xsl:param name="language" select="''" />

    <votes>
      <xsl:apply-templates select="VotesGroups" >
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </votes>
  </xsl:template>

  <xsl:template match="VotesGroups">
    <xsl:param name="language" />

    <votegroups>
      <xsl:for-each select="VoteGroup">
        <votegroup>
          <votedescription>
            <xsl:choose>
              <xsl:when test="$language != ''">
                <xsl:value-of select="Description/*[name() = $language]" />
              </xsl:when>
              <xsl:otherwise>
                <xsl:call-template name="MultiLanguage">
                  <xsl:with-param name="data" select="Description" />
                </xsl:call-template>
              </xsl:otherwise>
            </xsl:choose>
          </votedescription>
          <xsl:apply-templates select="Question">
            <xsl:with-param name="language" select="$language" />
          </xsl:apply-templates>
          <pagebreak>
            <xsl:value-of select="PageBreak" />
          </pagebreak>
        </votegroup>
      </xsl:for-each>
    </votegroups>
  </xsl:template>

  <xsl:template match="Question">
    <xsl:param name="language" />

    <vote>
      <istiebreakquestion>
        <xsl:value-of select="IsTieBreakQuestion"/>
      </istiebreakquestion>

      <no>
        <xsl:value-of select="Number"/>
        <xsl:text>.</xsl:text>
      </no>

      <ballotquestiontitle>
        <xsl:choose>
          <xsl:when test="$language != ''">
            <xsl:value-of select="BallotQuestionTitle/*[name() = $language]" />
          </xsl:when>
          <xsl:otherwise>
            <xsl:call-template name="MultiLanguage">
              <xsl:with-param name="data" select="BallotQuestionTitle" />
            </xsl:call-template>
          </xsl:otherwise>
        </xsl:choose>
      </ballotquestiontitle>

      <xsl:apply-templates select="Answers">
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </vote>
  </xsl:template>

  <xsl:template match="Answers">
    <xsl:param name="language" />

    <answers>
      <xsl:apply-templates select="Answer">
        <xsl:with-param name="language" select="$language" />
      </xsl:apply-templates>
    </answers>
  </xsl:template>

  <xsl:template match="Answer">
    <xsl:param name="language" />

    <answer>
      <answerinfo>
        <xsl:choose>
          <xsl:when test="$language != ''">
            <xsl:value-of select="AnswerLabel/*[name() = $language]" />
          </xsl:when>
          <xsl:otherwise>
            <xsl:call-template name="MultiLanguage">
              <xsl:with-param name="data" select="AnswerLabel" />
            </xsl:call-template>
          </xsl:otherwise>
        </xsl:choose>
      </answerinfo>

      <choicereturncode>
        <xsl:value-of select="ChoiceReturnCode"/>
      </choicereturncode>
    </answer>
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