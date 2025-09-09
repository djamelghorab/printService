<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="OptionBlocks">
    <xsl:param name="option1_text" select="'Option 1'"/>
    <xsl:param name="option1_title"/>
    <xsl:param name="option1_image"/>
    <xsl:param name="option1_left_title"/>
    <xsl:param name="option1_left_line1"/>
    <xsl:param name="option1_left_line2"/>
    <xsl:param name="option1_left_line3"/>
    <xsl:param name="option1_right_line1"/>
    <xsl:param name="option1_right_line2"/>
    <xsl:param name="option1_right_arrow"/>

    <xsl:param name="option2_text" select="'Option 2'"/>
    <xsl:param name="option2_title"/>
    <xsl:param name="option2_image"/>
    <xsl:param name="option2_left_table"/>
    <xsl:param name="option2_right_line1"/>
    <xsl:param name="option2_right_line2"/>
    <xsl:param name="option2_right_line3"/>
    <xsl:param name="option2_right_line4"/>

    <xsl:param name="option3_text" select="'Option 3'"/>
    <xsl:param name="option3_title"/>
    <xsl:param name="option3_image"/>
    <xsl:param name="option3_left_title"/>
    <xsl:param name="option3_left_line1"/>
    <xsl:param name="option3_left_line2"/>
    <xsl:param name="option3_left_line3"/>
    <xsl:param name="option3_right_title"/>
    <xsl:param name="option3_right_line1"/>
    <xsl:param name="option3_right_line2"/>
    <xsl:param name="option3_right_line3"/>

    <optionblocks>
      <instructionoption1>
        <text>
          <xsl:value-of select="$option1_text" />
        </text>
        <title>
          <xsl:value-of select="$option1_title" />
        </title>
        <image>
          <xsl:value-of select="$option1_image" />
        </image>
        <description1>
          <title>
            <xsl:value-of select="$option1_left_title" />
          </title>
          <line1>
            <xsl:value-of select="$option1_left_line1" />
          </line1>
          <line2>
            <xsl:value-of select="$option1_left_line2" />
          </line2>
          <line3>
            <xsl:value-of select="$option1_left_line3" />
          </line3>
        </description1>
        <description2>
          <line1>
            <xsl:value-of select="$option1_right_line1" />
          </line1>
          <line2>
            <xsl:value-of select="$option1_right_line2" disable-output-escaping="yes"/>
          </line2>
          <imageArrow>
            <xsl:value-of select="$option1_right_arrow" />
          </imageArrow>
        </description2>
      </instructionoption1>

      <instructionoption2>
        <text>
          <xsl:value-of select="$option2_text" />
        </text>
        <title>
          <xsl:value-of select="$option2_title" />
        </title>
        <image>
          <xsl:value-of select="$option2_image" />
        </image>
        <title>Briefliche Stimmabgabe</title>
        <image>
          <xsl:value-of select="FileImageDir"/>Shared/Envelope.svg
        </image>
        <table>
          <mailvotingline>
            <xsl:value-of select="$option2_left_table" />
          </mailvotingline>
        </table>
        <description2>
          <line1>
            <xsl:value-of select="$option2_right_line1" />
          </line1>
          <line2>
            <xsl:value-of select="$option2_right_line2" />
          </line2>
          <line3>
            <xsl:value-of select="$option2_right_line3" />
          </line3>
          <line4>
            <xsl:value-of select="$option2_right_line4" />
          </line4>
        </description2>
      </instructionoption2>

      <instructionoption3>
        <text>
          <xsl:value-of select="$option3_text" />
        </text>
        <title>
          <xsl:value-of select="$option3_title" />
        </title>
        <image>
          <xsl:value-of select="$option3_image" />
        </image>
        <description1>
          <title>
            <xsl:value-of select="$option3_left_title" />
          </title>
          <line1>
            <xsl:value-of select="$option3_left_line1" />
          </line1>
          <line2>
            <xsl:value-of select="$option3_left_line2" />
          </line2>
          <line3>
            <xsl:value-of select="$option3_left_line3" />
          </line3>
        </description1>
        <description2>
          <title>
            <xsl:value-of select="$option3_right_title" />
          </title>
          <line1>
            <xsl:value-of select="$option3_right_line1" />
          </line1>
          <line2>
            <xsl:value-of select="$option3_right_line2" />
          </line2>
          <line3>
            <xsl:value-of select="$option3_right_line3" />
          </line3>
        </description2>
      </instructionoption3>
    </optionblocks>
  </xsl:template>
</xsl:stylesheet>