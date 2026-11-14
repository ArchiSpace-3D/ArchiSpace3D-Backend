using Microsoft.AspNetCore.Http;

namespace ArchiSpace3D.Api.Service
{
    public interface SupabaseStorageServiceImpl
    {
        Task<(bool Success, string UrlOrError)> SubirImagenAsync(string bucket, string prefix, int entityId, IFormFile file);
    }
}
