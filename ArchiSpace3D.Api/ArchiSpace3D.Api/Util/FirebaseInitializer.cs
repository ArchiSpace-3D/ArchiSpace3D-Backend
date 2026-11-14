using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System.Text;

namespace ArchiSpace3D.Api.Util
{
    public static class FirebaseInitializer
    {
        public static void Inicializar(string contentRootPath)
        {
            if (FirebaseApp.DefaultInstance != null)
                return;

            var firebaseRaw = Environment.GetEnvironmentVariable("FIREBASE_CREDENTIALS_JSON");
            GoogleCredential? credential = null;

#pragma warning disable CS0618
            if (!string.IsNullOrWhiteSpace(firebaseRaw))
            {
                var firebaseJson = firebaseRaw.Trim();
                if (!firebaseJson.StartsWith("{"))
                {
                    try
                    {
                        firebaseJson = Encoding.UTF8.GetString(Convert.FromBase64String(firebaseJson));
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Advertencia: FIREBASE_CREDENTIALS_JSON no es JSON ni Base64 válido.");
                    }
                }

                if (firebaseJson.StartsWith("{"))
                {
                    credential = GoogleCredential.FromJson(firebaseJson);
                }
            }
            else
            {
                var configDir = Path.Combine(contentRootPath, "Config");
                if (Directory.Exists(configDir))
                {
                    var credentialPath = Directory.GetFiles(configDir, "*firebase*.json").FirstOrDefault();
                    if (!string.IsNullOrEmpty(credentialPath) && File.Exists(credentialPath))
                    {
                        credential = GoogleCredential.FromFile(credentialPath);
                    }
                }
            }
#pragma warning restore CS0618

            if (credential != null)
            {
                FirebaseApp.Create(new AppOptions { Credential = credential });
            }
            else
            {
                Console.WriteLine("Advertencia: Sin credenciales de Firebase. Notificaciones push desactivadas.");
            }
        }
    }
}
