using Microsoft.EntityFrameworkCore;
using Rastro.API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RastroDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("RastroConnection")
    )
);

builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => "RASTRO API funcionando correctamente");

app.MapGet("/api/prueba", () => new
{
    mensaje = "La API de RASTRO está funcionando",
    estado = "Correcto"
});

app.MapGet("/api/conexion", async (RastroDbContext db) =>
{
    try
    {
        bool conectado = await db.Database.CanConnectAsync();

        return Results.Ok(new
        {
            conectado,
            mensaje = conectado
                ? "Conexión con RASTRO_DB exitosa"
                : "No se pudo conectar con la base de datos"
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            title: "Error de conexión con SQL Server"
        );
    }
});

app.MapControllers();

app.Run();