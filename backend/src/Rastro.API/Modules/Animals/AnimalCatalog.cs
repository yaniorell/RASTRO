using Rastro.API.Shared.Exceptions;

namespace Rastro.API.Modules.Animals;

/// <summary>
/// Valores permitidos del módulo. Se guardan tal cual en SQL Server y en el JSON.
/// </summary>
public static class AnimalCatalog
{
    public static readonly string[] Sexes = ["macho", "hembra", "desconocido"];

    public static readonly string[] Statuses =
    [
        "bajo_gestion",
        "en_rehabilitacion",
        "liberado",
        "trasladado",
        "permanente",
        "fallecido"
    ];

    public static readonly string[] EventTypes = ["status_change", "general_event"];

    public const string StatusChange = "status_change";
    public const string GeneralEvent = "general_event";

    public static string InList(string column, IEnumerable<string> values) =>
        $"[{column}] IN ({string.Join(", ", values.Select(value => $"'{value}'"))})";

    public static string ParseSex(string? value) =>
        Parse(value, Sexes, "Sexo inválido. Use macho, hembra o desconocido.");

    public static string ParseStatus(string? value) =>
        Parse(value, Statuses,
            "Estado general inválido. Use bajo_gestion, en_rehabilitacion, liberado, trasladado, permanente o fallecido.");

    public static string StatusLabel(string status) => status switch
    {
        "bajo_gestion" => "bajo gestión",
        "en_rehabilitacion" => "en rehabilitación",
        "liberado" => "liberado",
        "trasladado" => "trasladado",
        "permanente" => "permanente",
        "fallecido" => "fallecido",
        _ => status
    };

    private static string Parse(string? value, IReadOnlyCollection<string> allowed, string message)
    {
        var normalized = value?.Trim().ToLowerInvariant();
        if (normalized is null || !allowed.Contains(normalized, StringComparer.Ordinal))
        {
            throw new BadRequestException(message);
        }

        return normalized;
    }
}
