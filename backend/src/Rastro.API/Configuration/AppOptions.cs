using System.ComponentModel.DataAnnotations;

namespace Rastro.API.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "Jwt:Issuer es obligatorio.")]
    public string Issuer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Audience es obligatorio.")]
    public string Audience { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Key es obligatorio. Configuralo mediante User Secrets o la variable de entorno Jwt__Key.")]
    [MinLength(32, ErrorMessage = "Jwt:Key debe tener al menos 32 caracteres para HS256.")]
    public string Key { get; set; } = string.Empty;

    [Range(5, 1440, ErrorMessage = "Jwt:ExpirationMinutes debe estar entre 5 y 1440 minutos.")]
    public int ExpirationMinutes { get; set; } = 60;
}

public sealed class CorsOptions
{
    public const string SectionName = "Cors";

    public string[] AllowedOrigins { get; set; } = [];
}
