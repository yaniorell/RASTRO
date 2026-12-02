namespace Rastro.API.Modules.Organizations.DTOs;

/// <summary>
/// Traduce un valor guardado en la base de datos (ingles) al valor del contrato JSON (espanol) y viceversa.
/// </summary>
public sealed class ValueMap
{
    private readonly Dictionary<string, string> _toContract;
    private readonly Dictionary<string, string> _toDatabase;

    public ValueMap(params (string Database, string Contract)[] pairs)
    {
        _toContract = pairs.ToDictionary(p => p.Database, p => p.Contract, StringComparer.OrdinalIgnoreCase);
        _toDatabase = pairs.ToDictionary(p => p.Contract, p => p.Database, StringComparer.OrdinalIgnoreCase);
    }

    public string ToContract(string database) =>
        _toContract.TryGetValue(database, out var contract) ? contract : database;

    public string? ToDatabase(string contract) =>
        _toDatabase.GetValueOrDefault(contract);
}

public static class ContractValues
{
    public static readonly ValueMap PublicationStatus =
        new(("draft", "borrador"), ("published", "publicada"));

    public static readonly ValueMap CampaignType =
        new(("awareness", "concientizacion"), ("fundraising", "recoleccion"));

    public static readonly ValueMap CampaignStatus =
        new(("draft", "borrador"), ("active", "activa"), ("finished", "finalizada"));

    public static readonly ValueMap DonationChannelType =
        new(("account", "cuenta"), ("link", "enlace"), ("qr", "qr"));

    public static readonly ValueMap NeedPriority =
        new(("high", "alta"), ("medium", "media"), ("low", "baja"));

    public static readonly ValueMap NeedStatus =
        new(("open", "abierta"), ("covered", "cubierta"));
}
