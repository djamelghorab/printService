<?xml version="1.0" encoding="UTF-8"?>
<!-- (c) Copyright 2025 Swiss Post Ltd. -->

<xsl:stylesheet version="2.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <!-- 
    Widget pour la page de couverture.
    Le paramètre language permet de choisir la langue d'affichage.
    Il peut prendre les valeures suivantes :
    - fr (pour français)
    - de (pour allemand)
    -->

  <xsl:template match="coverpage">
    <xsl:param name="language" select="'fr'" />

    <xsl:choose>
      <xsl:when test="$language = 'fr'">
        <xsl:call-template name="coverpagefr"/>
      </xsl:when>
      <xsl:when test="$language = 'de'">
        <xsl:call-template name="coverpagede"/>
      </xsl:when>
    </xsl:choose>

  </xsl:template>

  <xsl:template name="coverpagefr">
    <coverpage>
      <bannerdebutlibelle>
        Banner de début:
      </bannerdebutlibelle>
      <bannerfinlibelle>
        Banner de fin:
      </bannerfinlibelle>
      <applicationlibelle>
        Application:
      </applicationlibelle>
      <nomdufichierlibelle>
        Nom du fichier PS
      </nomdufichierlibelle>
      <datedeproductionlibelle>
        Date de la production:
      </datedeproductionlibelle>
      <heuredeproductionlibelle>
        Heure de la production:
      </heuredeproductionlibelle>
      <medialibelle>
        Media:
      </medialibelle>
      <nombredecopielibelle>
        Nombre de copie:
      </nombredecopielibelle>
      <nombredecoteparpagelibelle>
        Nombre de pages:
      </nombredecoteparpagelibelle>
      <typedimpressionlibelle>
        Type d'impression:
      </typedimpressionlibelle>
      <filedimpressionlibelle>
        File d'impression:
      </filedimpressionlibelle>
      <affranchissementlibelle>
        Affranchissement:
      </affranchissementlibelle>
      <misesousplilibelle>
        Mise sous plis:
      </misesousplilibelle>
      <commentairelibelle>
        Commentaire:
      </commentairelibelle>
      <applicationkernlibelle>
        Application Kern N:
      </applicationkernlibelle>
      <typedenveloppelibelle>
        Type d'enveloppe:
      </typedenveloppelibelle>
      <traitementlibelle>
        Traitement:
      </traitementlibelle>
      <jourdelivraisonlibelle>
        Jour de livraison:
      </jourdelivraisonlibelle>
      <adressedelivraisonlibelle>
        Adresse de livraison:
      </adressedelivraisonlibelle>
      <bannerdebut1>
        <xsl:value-of select="bannerdebut1"/>
      </bannerdebut1>
      <bannerdebut2>
        <xsl:value-of select="bannerdebut2"/>
      </bannerdebut2>
      <bannerfin>
        <xsl:value-of select="bannerfin"/>
      </bannerfin>
      <nomdufichier>
        <xsl:value-of select="nomdufichier"/>
      </nomdufichier>
      <application>
        <xsl:value-of select="application"/>
      </application>
      <datedeproduction>
        <xsl:value-of select="datedeproduction"/>
      </datedeproduction>
      <heuredeproduction>
        <xsl:value-of select="heuredeproduction"/>
      </heuredeproduction>
      <media>
        <xsl:value-of select="media"/>
      </media>
      <nombredecopie>
        <xsl:value-of select="nombredecopie"/>
      </nombredecopie>
      <nombredecoteparpage>
        <xsl:value-of select="nombredecoteparpage"/>
      </nombredecoteparpage>
      <typedimpression>
        <xsl:value-of select="typedimpression"/>
      </typedimpression>
      <filedimpression>
        <xsl:value-of select="filedimpression"/>
      </filedimpression>
      <affranchissement>
        <xsl:value-of select="affranchissement"/>
      </affranchissement>
      <misesouspli>
        <xsl:value-of select="misesouspli"/>
      </misesouspli>
      <commentaire>
        <xsl:value-of select="commentaire"/>
      </commentaire>
      <applicationkern>
        <xsl:value-of select="applicationkern"/>
      </applicationkern>
      <typedenveloppe>
        <xsl:value-of select="typedenveloppe"/>
      </typedenveloppe>
      <traitement>
        <xsl:value-of select="traitement"/>
      </traitement>
      <jourdelivraison>
        <xsl:value-of select="jourdelivraison"/>
      </jourdelivraison>
      <adressedelivraison>
        <xsl:value-of select="adressedelivraison"/>
      </adressedelivraison>
      <pagenumberstartat>
        <xsl:value-of select="pagenumberstartat"/>
      </pagenumberstartat>
      <pagenumberbannerstart>
        <xsl:value-of select="pagenumberbannerstart"/>
      </pagenumberbannerstart>
      <pagenumberbannerend>
        <xsl:value-of select="pagenumberbannerend"/>
      </pagenumberbannerend>
      <pagenumberstartevenorodd>
        <xsl:value-of select="pagenumberstartevenorodd"/>
      </pagenumberstartevenorodd>
    </coverpage>
  </xsl:template>

  <xsl:template name="coverpagede">
    <coverpage>
      <bannerdebutlibelle>
        Banner am Anfang:
      </bannerdebutlibelle>
      <bannerfinlibelle>
        Banner am Ende:
      </bannerfinlibelle>
      <applicationlibelle>
        Anwendung:
      </applicationlibelle>
      <nomdufichierlibelle>
        Dateiname PS
      </nomdufichierlibelle>
      <datedeproductionlibelle>
        Erstelldatum:
      </datedeproductionlibelle>
      <heuredeproductionlibelle>
        Erstellzeit:
      </heuredeproductionlibelle>
      <medialibelle>
        Medium:
      </medialibelle>
      <nombredecopielibelle>
        Anzahl Kopien:
      </nombredecopielibelle>
      <nombredecoteparpagelibelle>
        Anzahl Seiten:
      </nombredecoteparpagelibelle>
      <typedimpressionlibelle>
        Druckart:
      </typedimpressionlibelle>
      <affranchissementlibelle>
        Frankierung:
      </affranchissementlibelle>
      <misesousplilibelle>
        Couvertierung:
      </misesousplilibelle>
      <commentairelibelle>
        Bemerkung:
      </commentairelibelle>
      <applicationkernlibelle>
        Anwendung Kern N:
      </applicationkernlibelle>
      <typedenveloppelibelle>
        Couvertart:
      </typedenveloppelibelle>
      <traitementlibelle>
        Verarbeitung:
      </traitementlibelle>
      <jourdelivraisonlibelle>
        Zustelltag:
      </jourdelivraisonlibelle>
      <bannerdebut1>
        <xsl:value-of select="bannerdebut1"/>
      </bannerdebut1>
      <bannerdebut2>
        <xsl:value-of select="bannerdebut2"/>
      </bannerdebut2>
      <bannerfin>
        <xsl:value-of select="bannerfin"/>
      </bannerfin>
      <nomdufichier>
        <xsl:value-of select="nomdufichier"/>
      </nomdufichier>
      <application>
        <xsl:value-of select="application"/>
      </application>
      <datedeproduction>
        <xsl:value-of select="datedeproduction"/>
      </datedeproduction>
      <heuredeproduction>
        <xsl:value-of select="heuredeproduction"/>
      </heuredeproduction>
      <media>
        <xsl:value-of select="media"/>
      </media>
      <nombredecopie>
        <xsl:value-of select="nombredecopie"/>
      </nombredecopie>
      <nombredecoteparpage>
        <xsl:value-of select="nombredecoteparpage"/>
      </nombredecoteparpage>
      <typedimpression>
        <xsl:value-of select="typedimpression"/>
      </typedimpression>
      <affranchissement>
        <xsl:value-of select="affranchissement"/>
      </affranchissement>
      <misesouspli>
        <xsl:value-of select="misesouspli"/>
      </misesouspli>
      <commentaire>
        <xsl:value-of select="commentaire"/>
      </commentaire>
      <applicationkern>
        <xsl:value-of select="applicationkern"/>
      </applicationkern>
      <typedenveloppe>
        <xsl:value-of select="typedenveloppe"/>
      </typedenveloppe>
      <traitement>
        <xsl:value-of select="traitement"/>
      </traitement>
      <jourdelivraison>
        <xsl:value-of select="jourdelivraison"/>
      </jourdelivraison>
      <pagenumberstartat>
        <xsl:value-of select="pagenumberstartat"/>
      </pagenumberstartat>
      <pagenumberbannerstart>
        <xsl:value-of select="pagenumberbannerstart"/>
      </pagenumberbannerstart>
      <pagenumberbannerend>
        <xsl:value-of select="pagenumberbannerend"/>
      </pagenumberbannerend>
      <pagenumberstartevenorodd>
        <xsl:value-of select="pagenumberstartevenorodd"/>
      </pagenumberstartevenorodd>
    </coverpage>
  </xsl:template>

</xsl:stylesheet>