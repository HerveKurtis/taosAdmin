namespace AdminTaos.Models;

/// <summary>
/// Un fichier déposé sur la fiche d'une personne (contrat, pièce d'identité, certificat…).
/// Rangé dans /accounts/{accountId}/documents/{Id}, à part de la fiche : la personne réécrit sa
/// fiche, mais ne peut pas toucher aux entrées déposées par l'admin (voir firestore.rules).
/// Le fichier vit dans Storage sous `documents/{accountId}/…` ; on ne garde ici que son chemin,
/// jamais l'URL de téléchargement : elle est redemandée à l'affichage, donc soumise aux règles.
/// </summary>
public class StaffDocument
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public long Size { get; set; }
    public string? ContentType { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.Now;
    public string UploadedBy { get; set; } = "";
}
