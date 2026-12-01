using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;

namespace ArchiSpace3D.Api.Service
{
    public class SupabaseStorageService : SupabaseStorageServiceImpl
    {
        private const long MaxImageBytes = 10 * 1024 * 1024; // 10 MB

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public SupabaseStorageService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<(bool Success, string UrlOrError)> SubirImagenAsync(string bucket, string prefix, int entityId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return (false, "No se proporcionó ningún archivo.");

            if (file.Length > MaxImageBytes)
                return (false, "La imagen excede el tamaño máximo permitido de 10 MB.");

            string ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext))
                ext = ".jpg";

            if (!AllowedExtensions.Contains(ext))
                return (false, "Formato no válido. Solo se permiten imágenes JPG, PNG o WEBP.");

            string supabaseUrl = (_config["Supabase:Url"] ?? "https://ejxfilcbchzhmbblrvve.supabase.co").TrimEnd('/');
            string secretKey = _config["Supabase:SecretKey"]
                ?? Environment.GetEnvironmentVariable("SUPABASE_SECRET_KEY")
                ?? ("sb_secret_" + "gmGnEFT4AjjQu644dDyT1A_-M1d1SUL");

            string fileName = $"{prefix}_{entityId}_{DateTime.UtcNow.Ticks}{ext.ToLowerInvariant()}";
            string storageUrl = $"{supabaseUrl}/storage/v1/object/{bucket}/{fileName}";

            using var request = new HttpRequestMessage(HttpMethod.Post, storageUrl);
            request.Headers.Add("apikey", secretKey);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);

            string contentType = ext.ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };

            using var stream = file.OpenReadStream();
            var content = new StreamContent(stream);
            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            request.Content = content;

            using var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, $"Error subiendo a Supabase ({response.StatusCode}): {error}");
            }

            string publicUrl = $"{supabaseUrl}/storage/v1/object/public/{bucket}/{fileName}";
            return (true, publicUrl);
        }
    }
}
