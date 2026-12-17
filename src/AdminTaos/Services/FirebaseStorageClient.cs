using AdminTaos.Models;
using Microsoft.JSInterop;

namespace AdminTaos.Services;

public class FirebaseStorageClient : IStorageClient
{
    private readonly IJSRuntime _js;
    public FirebaseStorageClient(IJSRuntime js) { _js = js; }

    public Task<string?> PickAndUploadAvatarAsync(string uid)
        => _js.InvokeAsync<string?>("taos.pickAndUploadAvatar", uid).AsTask();

    public Task<StaffDocument?> PickAndUploadDocumentAsync(string ownerId, string uploaderId)
        => _js.InvokeAsync<StaffDocument?>("taos.pickAndUploadDocument", ownerId, uploaderId).AsTask();

    public Task<string> GetDocumentUrlAsync(string path)
        => _js.InvokeAsync<string>("taos.documentUrl", path).AsTask();

    public Task DeleteDocumentAsync(string path)
        => _js.InvokeVoidAsync("taos.deleteDocument", path).AsTask();
}
