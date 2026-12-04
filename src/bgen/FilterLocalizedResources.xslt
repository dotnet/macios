<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" encoding="utf-8" />

  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>

  <!-- Drop obsolete English text until OneLoc refreshes it. Updated translations pass through. -->
  <xsl:template match="data[@name='BI1027'][value='Support for ZeroCopy strings is not implemented. Strings will be marshalled as NSStrings.']
    | data[@name='BI1050'][value='[BindAs] cannot be used inside Protocol or Model types. Type: {0}']
    | data[@name='BI1075'][value='Unimplemented CoreImage property type {0}']" />

  <xsl:template match="data[@name='BI1088']">
    <xsl:variable name="obsolete">The backing field type '{0}' is invalid. Valid backing field types are: "NSString", "NSNumber", "nint" and "nuint".</xsl:variable>
    <xsl:if test="value != $obsolete">
      <xsl:copy-of select="." />
    </xsl:if>
  </xsl:template>
</xsl:stylesheet>
