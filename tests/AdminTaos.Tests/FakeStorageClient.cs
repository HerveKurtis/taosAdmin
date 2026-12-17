using AdminTaos.Models;
using AdminTaos.Services;

namespace AdminTaos.Tests;

/// <summary>IStorageClient en mémoire : rien ne part sur le réseau, les tests lisent ce qui a été demandé.</summary>
public class FakeStorageClient : IStorageClient
{
    /// <summary>Ce que le prochain « Déposer un fichier » renverra ; null = l'utilisateur annule.</summary>
    public StaffDocument? NextUpload { get; set; }
    public List<string> Deleted { get; } = new();

    public Task<string?> PickAndUploadAvatarAsync(string uid) => Task.FromResult<string?>(null);

    public Task<StaffDocument?> PickAndUploadDocumentAsync(string ownerId, string uploaderId)
    {
        var d = NextUpload;
        if (d is not null) d.UploadedBy = uploaderId;
        NextUpload = null;
        return Task.FromResult(d);
    }

    public Task<string> GetDocumentUrlAsync(string path) => Task.FromResult("https://files.test/" + path);

    public Task DeleteDocumentAsync(string path) { Deleted.Add(path); return Task.CompletedTask; }
}
