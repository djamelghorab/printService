namespace Impression.Business.Configuration.Interfaces;

public interface ICoverPageConfig
{
    string CoverBannerDebut1 { get; }
    string CoverBannerDebut2 { get; }
    string CoverBannerFin { get; }
    string CoverApplication { get; }
    string CoverMedia { get; }
    string CoverNombreDeCopie { get; }
    string CoverTypeDImpression { get; }
    string CoverMiseSousPli { get; }
    string CoverCommentaire { get; }
    string CoverApplicationKern { get; }
    string CoverTypeDEnveloppe { get; }
    string CoverTraitement { get; }
    string CoverJourDeLivraison { get; }
    string XslFoPapierCarteColor { get; }
}