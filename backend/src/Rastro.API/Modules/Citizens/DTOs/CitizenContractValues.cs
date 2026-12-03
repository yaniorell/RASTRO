namespace Rastro.API.Modules.Citizens.DTOs;

internal sealed class CitizenValueMap
{
    private readonly Dictionary<string, string> _toContract;
    private readonly Dictionary<string, string> _toDatabase;

    public CitizenValueMap(params (string Database, string Contract)[] pairs)
    {
        _toContract = pairs.ToDictionary(p => p.Database, p => p.Contract, StringComparer.OrdinalIgnoreCase);
        _toDatabase = pairs.ToDictionary(p => p.Contract, p => p.Database, StringComparer.OrdinalIgnoreCase);
    }

    public string ToContract(string database) =>
        _toContract.TryGetValue(database, out var contract) ? contract : database;

    public string? ToDatabase(string contract) =>
        _toDatabase.GetValueOrDefault(contract.Trim());
}

internal static class CitizenContractValues
{
    public static readonly CitizenValueMap IncidentTypes = new(
        ("injured", "herido"),
        ("trapped", "atrapado"),
        ("abandoned", "abandonado"),
        ("at_risk", "en_peligro"),
        ("urban_sighting", "avistamiento_urbano"),
        ("trafficking", "trafico"),
        ("other", "otro"));

    public static readonly CitizenValueMap ReportStatuses = new(
        ("received", "recibido"),
        ("in_review", "en_revision"),
        ("needs_info", "requiere_informacion"),
        ("derived", "derivado"),
        ("accepted", "aceptado"),
        ("linked", "vinculado"),
        ("resolved", "resuelto"),
        ("rejected", "rechazado"),
        ("cancelled", "cancelado"));

    public static readonly CitizenValueMap ParticipationReferenceTypes = new(
        ("general", "general"),
        ("campaign", "campana"),
        ("need", "necesidad"));

    public static readonly CitizenValueMap ParticipationStatuses = new(
        ("pending", "pendiente"),
        ("in_review", "en_revision"),
        ("approved", "aprobada"),
        ("rejected", "rechazada"),
        ("cancelled", "cancelada"));
}
