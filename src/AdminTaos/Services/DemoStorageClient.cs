using AdminTaos.Models;
using Microsoft.JSInterop;

namespace AdminTaos.Services;

/// <summary>Développement uniquement : aucune connexion à Firebase Storage. Les documents choisis
/// restent dans le navigateur (URL blob:), le temps de la session.</summary>
public class DemoStorageClient : IStorageClient
{
    private readonly IJSRuntime _js;
    private readonly Dictionary<string, string> _blobs = new();
    public DemoStorageClient(IJSRuntime js) { _js = js; }

    public Task<string?> PickAndUploadAvatarAsync(string uid) => Task.FromResult<string?>(null);

    public async Task<StaffDocument?> PickAndUploadDocumentAsync(string ownerId, string uploaderId)
    {
        var f = await _js.InvokeAsync<LocalFile?>("taosFiles.pickLocal", 20 * 1024 * 1024);
        if (f is null) return null;
        var path = $"documents/{ownerId}/{DateTime.Now.Ticks}-{f.Name}";
        _blobs[path] = f.Url;
        return new StaffDocument { Name = f.Name, Path = path, Size = f.Size,
            ContentType = f.Type, UploadedAt = DateTime.Now, UploadedBy = uploaderId };
    }

    public Task<string> GetDocumentUrlAsync(string path) => Task.FromResult(_blobs.GetValueOrDefault(path, "#"));

    public Task DeleteDocumentAsync(string path) { _blobs.Remove(path); return Task.CompletedTask; }

    record LocalFile(string Name, long Size, string? Type, string Url);
}
