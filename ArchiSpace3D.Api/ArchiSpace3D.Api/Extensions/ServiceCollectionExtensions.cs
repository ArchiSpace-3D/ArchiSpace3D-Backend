using System.Text;
using System.Threading.RateLimiting;
using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Service;
using ArchiSpace3D.Api.Util;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace ArchiSpace3D.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddArchiSpacePersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ArchiSpaceContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUsuarioDao, UsuarioDao>();
            services.AddScoped<IProyectoDao, ProyectoDao>();
            services.AddScoped<IElementoEstructuralDao, ElementoEstructuralDao>();
            services.AddScoped<IEspacioFisicoDao, EspacioFisicoDao>();
            services.AddScoped<IInvitacionDao, InvitacionDao>();
            services.AddScoped<IMedicionDao, MedicionDao>();
            services.AddScoped<IModeloImportadoDao, ModeloImportadoDao>();
            services.AddScoped<INotificacionDao, NotificacionDao>();
            services.AddScoped<IVersionDisenoDao, VersionDisenoDao>();
            services.AddScoped<ISugerenciaDao, SugerenciaDao>();

            return services;
        }

        public static IServiceCollection AddArchiSpaceServices(this IServiceCollection services)
        {
            services.AddHttpClient<IUsuarioService, UsuarioService>();
            services.AddHttpClient<ISupabaseStorageService, SupabaseStorageService>();

            services.AddScoped<IProyectoService, ProyectoService>();
            services.AddScoped<IElementoEstructuralService, ElementoEstructuralService>();
            services.AddScoped<IEspacioFisicoService, EspacioFisicoService>();
            services.AddScoped<IInvitacionService, InvitacionService>();
            services.AddScoped<IMedicionService, MedicionService>();
            services.AddScoped<IModeloImportadoService, ModeloImportadoService>();
            services.AddScoped<INotificacionService, NotificacionService>();
            services.AddScoped<IVersionDisenoService, VersionDisenoService>();
            services.AddScoped<ISugerenciaService, SugerenciaService>();
            services.AddScoped<IPushNotificationService, PushNotificationService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddSingleton<JwtTokenGenerator>();

            return services;
        }

        public static IServiceCollection AddArchiSpaceAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt");
            var jwtKey = jwtSettings["Key"]
                ?? throw new InvalidOperationException("La clave Jwt:Key no está configurada.");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                            context.Token = accessToken;

                        return Task.CompletedTask;
                    }
                };
            });

            services.AddAuthorization();
            return services;
        }

        public static IServiceCollection AddArchiSpaceRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.ContentType = "application/json";
                    await context.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        message = "Demasiados intentos en poco tiempo. Espera un minuto e intenta nuevamente."
                    }, token);
                };

                options.AddPolicy("auth", httpContext =>
                {
                    string key = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 25,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    });
                });
            });

            return services;
        }

        public static IServiceCollection AddArchiSpaceSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Pega solo el token (sin la palabra 'Bearer')"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            return services;
        }
    }
}
