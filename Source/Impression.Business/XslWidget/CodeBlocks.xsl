<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="codeblocks">
    <xsl:param name="initialisation_code_label" />
    <xsl:param name="initialisation_code_image" />
    <xsl:param name="initialisation_code" />

    <xsl:param name="verification_code_label" />
    <xsl:param name="verification_code_image" />
    <xsl:param name="verification_code" />

    <xsl:param name="confirmation_code_label" />
    <xsl:param name="confirmation_code_image" />
    <xsl:param name="confirmation_code" />

    <xsl:param name="finalisation_code_label" />
    <xsl:param name="finalisation_code_image" />
    <xsl:param name="finalisation_code" />

    <codeblocks>
      <initialisationcode>
        <label>
          <xsl:value-of select="$initialisation_code_label" />
        </label>
        <image>
          <xsl:value-of select="$initialisation_code_image" />
        </image>
        <code>
          <xsl:value-of select="$initialisation_code" />
        </code>
      </initialisationcode>

      <verificationcode>
        <label>
          <xsl:value-of select="$verification_code_label" />
        </label>
        <image>
          <xsl:value-of select="$verification_code_image" />
        </image>
        <code>
          <xsl:value-of select="$verification_code" />
        </code>
      </verificationcode>

      <confirmationcode>
        <label>
          <xsl:value-of select="$confirmation_code_label" />
        </label>
        <image>
          <xsl:value-of select="$confirmation_code_image" />
        </image>
        <code>
          <xsl:value-of select="$confirmation_code" />
        </code>
      </confirmationcode>

      <finalisationcode>
        <label>
          <xsl:value-of select="$finalisation_code_label" />
        </label>
        <image>
          <xsl:value-of select="$finalisation_code_image" />
        </image>
        <code>
          <xsl:value-of select="$finalisation_code" />
        </code>
      </finalisationcode>
    </codeblocks>
  </xsl:template>
</xsl:stylesheet>