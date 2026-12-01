using ArchiSpace3D.Api.Extensions;
using ArchiSpace3D.Api.Hubs;
using ArchiSpace3D.Api.Middleware;
using ArchiSpace3D.Api.Util;

// Permitir DateTime (UTC y Unspecified) en columnas 'timestamp without time zone' de PostgreSQL
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

FirebaseInitializer.Inicializar(builder.Environment.ContentRootPath);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddArchiSpacePersistence(builder.Configuration);
builder.Services.AddArchiSpaceServices();
builder.Services.AddArchiSpaceAuth(builder.Configuration);
builder.Services.AddArchiSpaceRateLimiting();
builder.Services.AddArchiSpaceSwagger();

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

var app = builder.Build();

await DatabaseInitializer.EnsureSchemaAsync(app.Services);

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment() || builder.Configuration.GetValue("EnableSwagger", false))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { status = "ok", service = "ArchiSpace3D.Api" }));
app.MapControllers();
app.MapHub<SalaColaborativaHub>("/hubs/sala");

app.Run();
