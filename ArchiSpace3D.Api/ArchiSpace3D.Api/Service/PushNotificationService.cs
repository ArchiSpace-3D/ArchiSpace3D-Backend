using FirebaseAdmin;
using FirebaseAdmin.Messaging;

namespace ArchiSpace3D.Api.Service
{
    public class PushNotificationService : IPushNotificationService
    {
        private const string AndroidHighChannelId = "archispace_alerts_high";
        private readonly ILogger<PushNotificationService> _logger;

        public PushNotificationService(ILogger<PushNotificationService> logger)
        {
            _logger = logger;
        }

        public async Task EnviarNotificacionAsync(string token, string titulo, string cuerpo, Dictionary<string, string>? data = null)
        {
            if (string.IsNullOrWhiteSpace(token)) return;
            if (FirebaseApp.DefaultInstance == null || FirebaseMessaging.DefaultInstance == null) return;

            var payloadData = data != null
                ? new Dictionary<string, string>(data)
                : new Dictionary<string, string>();
            payloadData.TryAdd("titulo", titulo);
            payloadData.TryAdd("cuerpo", cuerpo);

#pragma warning disable CS0618
            var message = new Message
            {
                Token = token,
                Notification = new Notification
                {
                    Title = titulo,
                    Body = cuerpo
                },
                Data = payloadData,
                Android = new AndroidConfig
                {
                    Priority = Priority.High,
                    Notification = new AndroidNotification
                    {
                        ChannelId = AndroidHighChannelId,
                        Title = titulo,
                        Body = cuerpo,
                        Sound = "default",
                        DefaultSound = true,
                        DefaultVibrateTimings = true,
                        Priority = NotificationPriority.HIGH,
                        Visibility = NotificationVisibility.PUBLIC,
                        Color = "#007AFF"
                    }
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps
                    {
                        Sound = "default",
                        Badge = 1
                    }
                }
            };
#pragma warning restore CS0618

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                _logger.LogInformation("Push enviado. MessageId: {MessageId}", response);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo enviar notificación push.");
            }
        }
    }
}
