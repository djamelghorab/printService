using System.Collections.Generic;

namespace Impression.Bo.Report;

public class DeliveryNote
{
    public bool Debug { get; set; } = false;
    public string Entete { get; set; } = string.Empty;
    public string LogoPath { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string SousTitre { get; set; } = string.Empty;
    public string BulletinVoteDu { get; set; } = string.Empty;
    public string DateBulletinVote { get; set; } = string.Empty;
    public int TotalTestElectors { get; set; } = 0;
    public int TotalProductionElectors { get; set; } = 0;
    public int TotalElectors { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public string Complement { get; set; } = string.Empty;
    public string TotalTestElectorsLabel { get; set; }
    public string TotalProductionElectorsLabel { get; set; }
    public string TotalElectorsLabel { get; set; }
    public string DateListeElectorale { get; set; } = string.Empty;
    public string Livraison { get; set; } = string.Empty;
    public List<Groupe> Groupes { get; set; } = new List<Groupe>();
    public string Signature { get; set; } = string.Empty;
    public string Processus { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string DateSignature { get; set; } = string.Empty;
    public string CentreDImpression { get; set; } = string.Empty;
}
