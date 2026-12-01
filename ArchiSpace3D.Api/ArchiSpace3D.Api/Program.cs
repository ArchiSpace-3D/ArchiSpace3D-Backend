using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Hubs;
using ArchiSpace3D.Api.Service;
using ArchiSpace3D.Api.Util;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

// Permitir DateTime (UTC y Unspecified) en columnas 'timestamp without time zone' de PostgreSQL
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

FirebaseInitializer.Inicializar(builder.Environment.ContentRootPath);

builder.Services.AddControllers();

builder.Services.AddDbContext<ArchiSpaceContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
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

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"]!;

builder.Services.AddAuthentication(options =>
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
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// DAOs
builder.Services.AddScoped<usuarioDAOImpl, usuarioDao>();
builder.Services.AddScoped<proyectoDAOImpl, proyectoDAO>();
builder.Services.AddScoped<elementoEstructuralDAOImpl, elementoEstructuralDAO>();
builder.Services.AddScoped<espacioFisicoDAOImpl, espacioFisicoDAO>();
builder.Services.AddScoped<invitacionDAOImpl, invitacionDAO>();
builder.Services.AddScoped<medicionDAOImpl, medicionDAO>();
builder.Services.AddScoped<modeloimportadoDAOImpl, modeloImportadoDAO>();
builder.Services.AddScoped<notificacionDAOImpl, notificacionDAO>();
builder.Services.AddScoped<versiondiseñoDAOImpl, versiondisenoDAO>();
builder.Services.AddScoped<sugerenciaDAOImpl, sugerenciaDAO>();

// Servicios
builder.Services.AddHttpClient<usuarioServiceImpl, usuarioService>();
builder.Services.AddHttpClient<SupabaseStorageServiceImpl, SupabaseStorageService>();
builder.Services.AddScoped<proyectoServiceImpl, proyectoService>();
builder.Services.AddScoped<elementoEstructuralServiceImpl, elementoEstructuralService>();
builder.Services.AddScoped<espacioFisicoServiceImpl, espacioFisicoService>();
builder.Services.AddScoped<invitacionServiceImpl, invitacionService>();
builder.Services.AddScoped<medicionServiceImpl, medicionService>();
builder.Services.AddScoped<modeloImportadoServiceImpl, modeloImportadoService>();
builder.Services.AddScoped<notificacionServiceImpl, notificacionService>();
builder.Services.AddScoped<versionDiseñoServiceImpl, versionDiseñoService>();
builder.Services.AddScoped<sugerenciaServiceImpl, sugerenciaService>();
builder.Services.AddScoped<pushNotificationServiceImpl, pushNotificationService>();

builder.Services.AddSingleton<JwtTokenGenerator>();
builder.Services.AddScoped<AuthServiceImpl, AuthService>();

var app = builder.Build();

await DatabaseInitializer.EnsureSchemaAsync(app.Services);

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            message = "Ocurrió un error interno en el servidor."
        });
    });
});

if (app.Environment.IsDevelopment() || builder.Configuration.GetValue("EnableSwagger", false))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { status = "ok", service = "ArchiSpace3D.Api" }));
app.MapControllers();
app.MapHub<SalaColaborativaHub>("/hubs/sala");

app.Run();
