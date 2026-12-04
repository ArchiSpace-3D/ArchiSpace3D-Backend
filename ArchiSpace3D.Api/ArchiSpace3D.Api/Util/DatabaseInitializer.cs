using System.Data;
using ArchiSpace3D.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ArchiSpace3D.Api.Util
{
    public static class DatabaseInitializer
    {
        private static readonly string[] SchemaStatements =
        [
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS etapa character varying;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS partida character varying;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS descripcion character varying;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS veces integer DEFAULT 1;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS largo numeric;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS ancho numeric;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS alto numeric;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS unidad character varying;",
            "ALTER TABLE public.medicion ADD COLUMN IF NOT EXISTS totalparcial numeric;",

            "ALTER TABLE public.proyecto ADD COLUMN IF NOT EXISTS imagenurl character varying(1024);",
            "ALTER TABLE public.proyecto ADD COLUMN IF NOT EXISTS codigosalaactiva character varying(20);",
            "ALTER TABLE public.proyecto ADD COLUMN IF NOT EXISTS fechaaperturasala timestamp without time zone;",
            "ALTER TABLE public.usuario ADD COLUMN IF NOT EXISTS avatar_url character varying(1024);",
            "ALTER TABLE public.usuario ADD COLUMN IF NOT EXISTS fcmtoken character varying(512);",
            "ALTER TABLE public.versiondiseno ADD COLUMN IF NOT EXISTS puntosreferencia jsonb DEFAULT '{}'::jsonb;",

            "ALTER TABLE public.espaciofisico DROP CONSTRAINT IF EXISTS espaciofisico_idproyecto_key;",
            "DROP INDEX IF EXISTS public.espaciofisico_idproyecto_key;",

            @"CREATE TABLE IF NOT EXISTS public.sugerencia (
                idsugerencia serial PRIMARY KEY,
                idproyecto integer NOT NULL REFERENCES public.proyecto(idproyecto) ON DELETE CASCADE,
                idusuario integer NOT NULL REFERENCES public.usuario(idusuario) ON DELETE CASCADE,
                titulo character varying(255) NOT NULL,
                descripcion text NOT NULL,
                estado character varying(50) DEFAULT 'Pendiente',
                imagenurl character varying(1024),
                fechacreacion timestamp without time zone DEFAULT CURRENT_TIMESTAMP
            );",

            "ALTER TABLE public.sugerencia ADD COLUMN IF NOT EXISTS imagenurl character varying(1024);",

            @"INSERT INTO public.invitacion (idproyecto, idarquitecto, codigo, fechacreacion, usada)
            SELECT p.idproyecto, p.idarquitecto, UPPER(TRIM(p.codigosalaactiva)), COALESCE(p.fechaaperturasala, CURRENT_TIMESTAMP), false
            FROM public.proyecto p
            WHERE p.codigosalaactiva IS NOT NULL AND TRIM(p.codigosalaactiva) <> '' AND p.idarquitecto IS NOT NULL
              AND NOT EXISTS (SELECT 1 FROM public.invitacion i WHERE UPPER(i.codigo) = UPPER(TRIM(p.codigosalaactiva)));"
        ];

        public static async Task EnsureSchemaAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ArchiSpaceContext>();
            var conn = db.Database.GetDbConnection();

            bool openedHere = conn.State != ConnectionState.Open;
            if (openedHere)
                await conn.OpenAsync();

            try
            {
                int errores = 0;
                foreach (var sql in SchemaStatements)
                {
                    try
                    {
                        await using var cmd = conn.CreateCommand();
                        cmd.CommandText = sql;
                        cmd.CommandTimeout = 30;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    catch (Exception ex)
                    {
                        errores++;
                        Console.WriteLine($"Advertencia verificando sentencia BD: {ex.Message}");
                    }
                }

                if (errores == 0)
                    Console.WriteLine("Esquema de base de datos verificado correctamente.");
            }
            finally
            {
                if (openedHere && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        }
    }
}
