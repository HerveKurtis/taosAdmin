using AdminTaos.Models;

namespace AdminTaos.Services;

public interface IStorageClient
{
    /// <summary>Opens a native file picker, lets the user pick an image, compresses & uploads it to
    /// `avatars/{uid}.jpg`, and returns the public download URL. Returns null if the user cancels.
    /// Throws if the file is invalid (non-image or > 2 MB) or the upload fails.</summary>
    Task<string?> PickAndUploadAvatarAsync(string uid);

    /// <summary>Ouvre le sélecteur de fichiers (tout type, 20 Mo max) et téléverse le fichier sous
    /// `documents/{ownerId}/…`. Renvoie null si l'utilisateur annule ; lève une exception si le
    /// fichier est trop lourd ou si l'envoi échoue.</summary>
    Task<StaffDocument?> PickAndUploadDocumentAsync(string ownerId, string uploaderId);

    /// <summary>URL de téléchargement, demandée au moment d'afficher : les règles Storage décident.</summary>
    Task<string> GetDocumentUrlAsync(string path);

    Task DeleteDocumentAsync(string path);
}
