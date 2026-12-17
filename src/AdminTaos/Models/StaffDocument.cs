namespace AdminTaos.Models;

/// <summary>
/// Un fichier déposé sur la fiche d'une personne (contrat, pièce d'identité, certificat…).
/// Le fichier vit dans Storage sous `documents/{accountId}/…` ; on ne garde ici que son chemin,
/// jamais l'URL de téléchargement : elle est redemandée à l'affichage, donc soumise aux règles.
/// </summary>
public class StaffDocument
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public long Size { get; set; }
    public string? ContentType { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.Now;
    public string UploadedBy { get; set; } = "";
}
