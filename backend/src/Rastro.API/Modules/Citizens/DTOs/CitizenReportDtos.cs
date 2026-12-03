using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Citizens.DTOs;

public sealed record EvidenciaReporteDto(
    [property: JsonPropertyName("idEvidencia")] int IdEvidencia,
    [property: JsonPropertyName("idReporte")] int IdReporte,
    [property: JsonPropertyName("nombreOriginal")] string NombreOriginal,
    [property: JsonPropertyName("tipoContenido")] string TipoContenido,
    [property: JsonPropertyName("tamanoBytes")] long TamanoBytes,
    [property: JsonPropertyName("descripcion")] string? Descripcion,
    [property: JsonPropertyName("fechaCargaUtc")] DateTime FechaCargaUtc);

public sealed record HistorialReportePublicoDto(
    [property: JsonPropertyName("idHistorial")] int IdHistorial,
    [property: JsonPropertyName("estadoAnterior")] string? EstadoAnterior,
    [property: JsonPropertyName("estadoNuevo")] string EstadoNuevo,
    [property: JsonPropertyName("idOrganizacionDestino")] int? IdOrganizacionDestino,
    [property: JsonPropertyName("nombreOrganizacionDestino")] string? NombreOrganizacionDestino,
    [property: JsonPropertyName("comentarioPublico")] string? ComentarioPublico,
    [property: JsonPropertyName("fechaCambioUtc")] DateTime FechaCambioUtc);

public sealed record HistorialReporteInternoDto(
    [property: JsonPropertyName("idHistorial")] int IdHistorial,
    [property: JsonPropertyName("idUsuarioActor")] int IdUsuarioActor,
    [property: JsonPropertyName("nombreActor")] string? NombreActor,
    [property: JsonPropertyName("estadoAnterior")] string? EstadoAnterior,
    [property: JsonPropertyName("estadoNuevo")] string EstadoNuevo,
    [property: JsonPropertyName("idOrganizacionDestino")] int? IdOrganizacionDestino,
    [property: JsonPropertyName("nombreOrganizacionDestino")] string? NombreOrganizacionDestino,
    [property: JsonPropertyName("comentarioPublico")] string? ComentarioPublico,
    [property: JsonPropertyName("comentarioInterno")] string? ComentarioInterno,
    [property: JsonPropertyName("fechaCambioUtc")] DateTime FechaCambioUtc);

public sealed record ReporteCiudadanoResumenDto(
    [property: JsonPropertyName("idReporte")] int IdReporte,
    [property: JsonPropertyName("codigoSeguimiento")] Guid CodigoSeguimiento,
    [property: JsonPropertyName("idOrganizacionAsignada")] int? IdOrganizacionAsignada,
    [property: JsonPropertyName("nombreOrganizacionAsignada")] string? NombreOrganizacionAsignada,
    [property: JsonPropertyName("tipoIncidente")] string TipoIncidente,
    [property: JsonPropertyName("especieObservada")] string? EspecieObservada,
    [property: JsonPropertyName("cantidadEstimada")] int CantidadEstimada,
    [property: JsonPropertyName("departamento")] string Departamento,
    [property: JsonPropertyName("municipio")] string Municipio,
    [property: JsonPropertyName("zonaGeneral")] string ZonaGeneral,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("cantidadEvidencias")] int CantidadEvidencias,
    [property: JsonPropertyName("fechaObservacionUtc")] DateTime FechaObservacionUtc,
    [property: JsonPropertyName("fechaReporteUtc")] DateTime FechaReporteUtc,
    [property: JsonPropertyName("fechaRevisionUtc")] DateTime? FechaRevisionUtc);

public sealed record ReporteCiudadanoDetalleDto(
    [property: JsonPropertyName("idReporte")] int IdReporte,
    [property: JsonPropertyName("codigoSeguimiento")] Guid CodigoSeguimiento,
    [property: JsonPropertyName("idOrganizacionAsignada")] int? IdOrganizacionAsignada,
    [property: JsonPropertyName("nombreOrganizacionAsignada")] string? NombreOrganizacionAsignada,
    [property: JsonPropertyName("tipoIncidente")] string TipoIncidente,
    [property: JsonPropertyName("descripcion")] string Descripcion,
    [property: JsonPropertyName("especieObservada")] string? EspecieObservada,
    [property: JsonPropertyName("cantidadEstimada")] int CantidadEstimada,
    [property: JsonPropertyName("fechaObservacionUtc")] DateTime FechaObservacionUtc,
    [property: JsonPropertyName("departamento")] string Departamento,
    [property: JsonPropertyName("municipio")] string Municipio,
    [property: JsonPropertyName("zonaGeneral")] string ZonaGeneral,
    [property: JsonPropertyName("referenciaExacta")] string? ReferenciaExacta,
    [property: JsonPropertyName("latitud")] decimal? Latitud,
    [property: JsonPropertyName("longitud")] decimal? Longitud,
    [property: JsonPropertyName("telefonoContacto")] string? TelefonoContacto,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("resumenResolucionPublica")] string? ResumenResolucionPublica,
    [property: JsonPropertyName("fechaReporteUtc")] DateTime FechaReporteUtc,
    [property: JsonPropertyName("fechaRevisionUtc")] DateTime? FechaRevisionUtc,
    [property: JsonPropertyName("fechaCierreUtc")] DateTime? FechaCierreUtc,
    [property: JsonPropertyName("evidencias")] IReadOnlyList<EvidenciaReporteDto> Evidencias,
    [property: JsonPropertyName("historial")] IReadOnlyList<HistorialReportePublicoDto> Historial);

public sealed record ReporteOrganizacionDetalleDto(
    [property: JsonPropertyName("idReporte")] int IdReporte,
    [property: JsonPropertyName("codigoSeguimiento")] Guid CodigoSeguimiento,
    [property: JsonPropertyName("idCiudadano")] int IdCiudadano,
    [property: JsonPropertyName("nombreCiudadano")] string NombreCiudadano,
    [property: JsonPropertyName("correoCiudadano")] string CorreoCiudadano,
    [property: JsonPropertyName("telefonoContacto")] string? TelefonoContacto,
    [property: JsonPropertyName("idOrganizacionAsignada")] int? IdOrganizacionAsignada,
    [property: JsonPropertyName("nombreOrganizacionAsignada")] string? NombreOrganizacionAsignada,
    [property: JsonPropertyName("tipoIncidente")] string TipoIncidente,
    [property: JsonPropertyName("descripcion")] string Descripcion,
    [property: JsonPropertyName("especieObservada")] string? EspecieObservada,
    [property: JsonPropertyName("cantidadEstimada")] int CantidadEstimada,
    [property: JsonPropertyName("fechaObservacionUtc")] DateTime FechaObservacionUtc,
    [property: JsonPropertyName("departamento")] string Departamento,
    [property: JsonPropertyName("municipio")] string Municipio,
    [property: JsonPropertyName("zonaGeneral")] string ZonaGeneral,
    [property: JsonPropertyName("referenciaExacta")] string? ReferenciaExacta,
    [property: JsonPropertyName("latitud")] decimal? Latitud,
    [property: JsonPropertyName("longitud")] decimal? Longitud,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("resumenResolucionPublica")] string? ResumenResolucionPublica,
    [property: JsonPropertyName("fechaReporteUtc")] DateTime FechaReporteUtc,
    [property: JsonPropertyName("fechaRevisionUtc")] DateTime? FechaRevisionUtc,
    [property: JsonPropertyName("fechaCierreUtc")] DateTime? FechaCierreUtc,
    [property: JsonPropertyName("evidencias")] IReadOnlyList<EvidenciaReporteDto> Evidencias,
    [property: JsonPropertyName("historial")] IReadOnlyList<HistorialReporteInternoDto> Historial);

public sealed class CrearReporteCiudadanoRequest
{
    [Required(ErrorMessage = "El tipo de incidente es obligatorio.")]
    [JsonPropertyName("tipoIncidente")]
    public string TipoIncidente { get; init; } = string.Empty;

    [Required(ErrorMessage = "La descripción del incidente es obligatoria.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 4000 caracteres.")]
    [JsonPropertyName("descripcion")]
    public string Descripcion { get; init; } = string.Empty;

    [StringLength(150, ErrorMessage = "La especie observada no puede superar 150 caracteres.")]
    [JsonPropertyName("especieObservada")]
    public string? EspecieObservada { get; init; }

    [Range(1, 500, ErrorMessage = "La cantidad estimada debe estar entre 1 y 500.")]
    [JsonPropertyName("cantidadEstimada")]
    public int CantidadEstimada { get; init; } = 1;

    [Required(ErrorMessage = "La fecha de observación es obligatoria.")]
    [JsonPropertyName("fechaObservacionUtc")]
    public DateTime FechaObservacionUtc { get; init; }

    [Required(ErrorMessage = "El departamento es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El departamento debe tener entre 2 y 100 caracteres.")]
    [JsonPropertyName("departamento")]
    public string Departamento { get; init; } = string.Empty;

    [Required(ErrorMessage = "El municipio es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El municipio debe tener entre 2 y 100 caracteres.")]
    [JsonPropertyName("municipio")]
    public string Municipio { get; init; } = string.Empty;

    [Required(ErrorMessage = "La zona general es obligatoria.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "La zona general debe tener entre 3 y 200 caracteres.")]
    [JsonPropertyName("zonaGeneral")]
    public string ZonaGeneral { get; init; } = string.Empty;

    [StringLength(300, ErrorMessage = "La referencia exacta no puede superar 300 caracteres.")]
    [JsonPropertyName("referenciaExacta")]
    public string? ReferenciaExacta { get; init; }

    [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90.")]
    [JsonPropertyName("latitud")]
    public decimal? Latitud { get; init; }

    [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180.")]
    [JsonPropertyName("longitud")]
    public decimal? Longitud { get; init; }

    [StringLength(30, ErrorMessage = "El teléfono de contacto no puede superar 30 caracteres.")]
    [JsonPropertyName("telefonoContacto")]
    public string? TelefonoContacto { get; init; }

    [JsonPropertyName("idOrganizacionSugerida")]
    public int? IdOrganizacionSugerida { get; init; }
}

public sealed class ComplementarReporteRequest
{
    [Required(ErrorMessage = "La información adicional es obligatoria.")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "La información adicional debe tener entre 5 y 2000 caracteres.")]
    [JsonPropertyName("informacionAdicional")]
    public string InformacionAdicional { get; init; } = string.Empty;

    [StringLength(300, ErrorMessage = "La referencia exacta no puede superar 300 caracteres.")]
    [JsonPropertyName("referenciaExacta")]
    public string? ReferenciaExacta { get; init; }

    [StringLength(30, ErrorMessage = "El teléfono de contacto no puede superar 30 caracteres.")]
    [JsonPropertyName("telefonoContacto")]
    public string? TelefonoContacto { get; init; }
}

public sealed class CancelarReporteRequest
{
    [StringLength(500, ErrorMessage = "El motivo no puede superar 500 caracteres.")]
    [JsonPropertyName("motivo")]
    public string? Motivo { get; init; }
}

public sealed class CambiarEstadoReporteRequest
{
    [Required(ErrorMessage = "El nuevo estado es obligatorio.")]
    [JsonPropertyName("nuevoEstado")]
    public string NuevoEstado { get; init; } = string.Empty;

    [StringLength(1000, ErrorMessage = "El comentario público no puede superar 1000 caracteres.")]
    [JsonPropertyName("comentarioPublico")]
    public string? ComentarioPublico { get; init; }

    [StringLength(1000, ErrorMessage = "El comentario interno no puede superar 1000 caracteres.")]
    [JsonPropertyName("comentarioInterno")]
    public string? ComentarioInterno { get; init; }
}

public sealed class AsignarReporteRequest
{
    [Required(ErrorMessage = "La organización de destino es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de organización debe ser positivo.")]
    [JsonPropertyName("idOrganizacionDestino")]
    public int IdOrganizacionDestino { get; init; }

    [StringLength(1000, ErrorMessage = "El comentario público no puede superar 1000 caracteres.")]
    [JsonPropertyName("comentarioPublico")]
    public string? ComentarioPublico { get; init; }

    [StringLength(1000, ErrorMessage = "El comentario interno no puede superar 1000 caracteres.")]
    [JsonPropertyName("comentarioInterno")]
    public string? ComentarioInterno { get; init; }
}
