namespace Impression.Business.Configuration.Interfaces;

public interface IAdresseTransformerConfig
{
    bool AdresseMrMrsPresent { get; }
    bool AdresseMrMrsMemeLigneNomPrenom { get; }
    bool AdresseTitlePresent { get; }
    int AdresseNbLignesMinimum { get; }
    int AdresseNbLignesMaximum { get; }
}