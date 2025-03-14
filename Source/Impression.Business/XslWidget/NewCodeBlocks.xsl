<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="newcodeblocks">
    <xsl:param name="initialisationcodelabel" />
    <xsl:param name="initialisationcodeimage" />
    <xsl:param name="initialisationcode" />

    <xsl:param name="verificationcodelabel" />
    <xsl:param name="verificationcodeimage" />
    <xsl:param name="verificationcode" />

    <xsl:param name="confirmationcodelabel" />
    <xsl:param name="confirmationcodeimage" />
    <xsl:param name="confirmationcode" />

    <xsl:param name="finalisationcodelabel" />
    <xsl:param name="finalisationcodeimage" />
    <xsl:param name="finalisationcode" />

    <newcodeblocks>
      <initialisationcode>
        <label>
          <xsl:value-of select="$initialisationcodelabel" />
        </label>
        <image>
          <xsl:value-of select="$initialisationcodeimage" />
        </image>
        <code>
          <xsl:value-of select="$initialisationcode" />
        </code>
      </initialisationcode>

      <verificationcode>
        <label>
          <xsl:value-of select="$verificationcodelabel" />
        </label>
        <image>
          <xsl:value-of select="$verificationcodeimage" />
        </image>
        <code>
          <xsl:value-of select="$verificationcode" />
        </code>
      </verificationcode>

      <confirmationcode>
        <label>
          <xsl:value-of select="$confirmationcodelabel" />
        </label>
        <image>
          <xsl:value-of select="$confirmationcodeimage" />
        </image>
        <code>
          <xsl:value-of select="$confirmationcode" />
        </code>
      </confirmationcode>

      <finalisationcode>
        <label>
          <xsl:value-of select="$finalisationcodelabel" />
        </label>
        <image>
          <xsl:value-of select="$finalisationcodeimage" />
        </image>
        <code>
          <xsl:value-of select="$finalisationcode" />
        </code>
      </finalisationcode>
    </newcodeblocks>
  </xsl:template>
</xsl:stylesheet>