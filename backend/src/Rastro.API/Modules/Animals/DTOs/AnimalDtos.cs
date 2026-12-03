using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Animals.DTOs;

public sealed record AnimalDto(
    [property: JsonPropertyName("idAnimal")] int IdAnimal,
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("idEspecie")] int? IdEspecie,
    [property: JsonPropertyName("nombreEspecie")] string? NombreEspecie,
    [property: JsonPropertyName("nombreCientifico")] string? NombreCientifico,
    [property: JsonPropertyName("codigoInterno")] string? CodigoInterno,
    [property: JsonPropertyName("nombre")] string? Nombre,
    [property: JsonPropertyName("sexo")] string Sexo,
    [property: JsonPropertyName("edadAproximada")] string? EdadAproximada,
    [property: JsonPropertyName("fechaIngreso")] DateOnly FechaIngreso,
    [property: JsonPropertyName("origenIngreso")] string? OrigenIngreso,
    [property: JsonPropertyName("descripcionRescate")] string? DescripcionRescate,
    [property: JsonPropertyName("estadoGeneral")] string EstadoGeneral,
    [property: JsonPropertyName("anulado")] bool Anulado,
    [property: JsonPropertyName("motivoAnulacion")] string? MotivoAnulacion,
    [property: JsonPropertyName("fechaAnulacion")] DateTime? FechaAnulacion,
    [property: JsonPropertyName("idUsuarioAnulacion")] int? IdUsuarioAnulacion,
    [property: JsonPropertyName("nombreUsuarioAnulacion")] string? NombreUsuarioAnulacion,
    [property: JsonPropertyName("fechaCreacion")] DateTime FechaCreacion,
    [property: JsonPropertyName("fechaActualizacion")] DateTime? FechaActualizacion);

public sealed record HistorialAnimalDto(
    [property: JsonPropertyName("idHistorial")] int IdHistorial,
    [property: JsonPropertyName("idAnimal")] int IdAnimal,
    [property: JsonPropertyName("tipoEvento")] string TipoEvento,
    [property: JsonPropertyName("estadoAnterior")] string? EstadoAnterior,
    [property: JsonPropertyName("estadoNuevo")] string? EstadoNuevo,
    [property: JsonPropertyName("descripcion")] string Descripcion,
    [property: JsonPropertyName("fechaEvento")] DateTime FechaEvento,
    [property: JsonPropertyName("idUsuario")] int IdUsuario,
    [property: JsonPropertyName("nombreUsuario")] string? NombreUsuario,
    [property: JsonPropertyName("fechaCreacion")] DateTime FechaCreacion);
