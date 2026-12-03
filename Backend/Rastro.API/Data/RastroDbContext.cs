using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Models;

namespace Rastro.API.Data;

public partial class RastroDbContext : DbContext
{
    public RastroDbContext(DbContextOptions<RastroDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alimentacione> Alimentaciones { get; set; }

    public virtual DbSet<Animale> Animales { get; set; }

    public virtual DbSet<AnimalesRecinto> AnimalesRecintos { get; set; }

    public virtual DbSet<AsignacionCuidadore> AsignacionCuidadores { get; set; }

    public virtual DbSet<AtencionesVeterinaria> AtencionesVeterinarias { get; set; }

    public virtual DbSet<Campana> Campanas { get; set; }

    public virtual DbSet<CanalesDonacion> CanalesDonacions { get; set; }

    public virtual DbSet<Cuidado> Cuidados { get; set; }

    public virtual DbSet<DestinosFinale> DestinosFinales { get; set; }

    public virtual DbSet<Especy> Especies { get; set; }

    public virtual DbSet<EvaluacionesRehabilitacion> EvaluacionesRehabilitacions { get; set; }

    public virtual DbSet<HistorialReporte> HistorialReportes { get; set; }

    public virtual DbSet<MiembrosOrganizacion> MiembrosOrganizacions { get; set; }

    public virtual DbSet<NecesidadesOrganizacion> NecesidadesOrganizacions { get; set; }

    public virtual DbSet<Organizacione> Organizaciones { get; set; }

    public virtual DbSet<ProcesosRehabilitacion> ProcesosRehabilitacions { get; set; }

    public virtual DbSet<Publicacione> Publicaciones { get; set; }

    public virtual DbSet<Recinto> Recintos { get; set; }

    public virtual DbSet<Reporte> Reportes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuariosRolesGlobale> UsuariosRolesGlobales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alimentacione>(entity =>
        {
            entity.HasKey(e => e.AlimentacionId);

            entity.HasIndex(e => e.AnimalId, "IX_Alimentaciones_Animal");

            entity.HasIndex(e => e.FechaAlimentacion, "IX_Alimentaciones_Fecha");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FechaAlimentacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Alimentaciones_Fecha");
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.TipoAlimento).HasMaxLength(150);
            entity.Property(e => e.UnidadMedida).HasMaxLength(30);

            entity.HasOne(d => d.Animal).WithMany(p => p.Alimentaciones)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alimentaciones_Animales");

            entity.HasOne(d => d.CuidadorUsuario).WithMany(p => p.Alimentaciones)
                .HasForeignKey(d => d.CuidadorUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alimentaciones_Usuarios");
        });

        modelBuilder.Entity<Animale>(entity =>
        {
            entity.HasKey(e => e.AnimalId);

            entity.HasIndex(e => new { e.OrganizacionId, e.CodigoInterno }, "IX_Animales_CodigoInterno").HasFilter("([CodigoInterno] IS NOT NULL)");

            entity.HasIndex(e => e.EspecieId, "IX_Animales_Especie");

            entity.HasIndex(e => new { e.OrganizacionId, e.EstadoGeneral }, "IX_Animales_Organizacion");

            entity.Property(e => e.CodigoInterno).HasMaxLength(50);
            entity.Property(e => e.EdadAproximada).HasMaxLength(50);
            entity.Property(e => e.EstadoGeneral)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("bajo_gestion", "DF_Animales_Estado");
            entity.Property(e => e.FechaActualizacion).HasPrecision(0);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Animales_FechaCreacion");
            entity.Property(e => e.FechaIngreso).HasDefaultValueSql("(CONVERT([date],sysutcdatetime()))", "DF_Animales_FechaIngreso");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.OrigenIngreso).HasMaxLength(200);
            entity.Property(e => e.Sexo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("desconocido", "DF_Animales_Sexo");

            entity.HasOne(d => d.Especie).WithMany(p => p.Animales)
                .HasForeignKey(d => d.EspecieId)
                .HasConstraintName("FK_Animales_Especies");

            entity.HasOne(d => d.Organizacion).WithMany(p => p.Animales)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Animales_Organizaciones");
        });

        modelBuilder.Entity<AnimalesRecinto>(entity =>
        {
            entity.HasKey(e => e.AsignacionRecintoId);

            entity.HasIndex(e => e.AnimalId, "IX_AnimalesRecintos_Animal");

            entity.HasIndex(e => e.RecintoId, "IX_AnimalesRecintos_Recinto");

            entity.Property(e => e.FechaIngreso)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AnimalesRecintos_Fecha");
            entity.Property(e => e.FechaSalida).HasPrecision(0);
            entity.Property(e => e.Observaciones).HasMaxLength(500);

            entity.HasOne(d => d.Animal).WithMany(p => p.AnimalesRecintos)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AnimalesRecintos_Animales");

            entity.HasOne(d => d.Recinto).WithMany(p => p.AnimalesRecintos)
                .HasForeignKey(d => d.RecintoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AnimalesRecintos_Recintos");
        });

        modelBuilder.Entity<AsignacionCuidadore>(entity =>
        {
            entity.HasKey(e => e.AsignacionId);

            entity.HasIndex(e => e.AnimalId, "IX_AsignacionCuidadores_Animal");

            entity.HasIndex(e => e.CuidadorUsuarioId, "IX_AsignacionCuidadores_Cuidador");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("activa", "DF_AsignacionCuidadores_Estado");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AsignacionCuidadores_Fecha");
            entity.Property(e => e.FechaFinalizacion).HasPrecision(0);
            entity.Property(e => e.Observaciones).HasMaxLength(500);

            entity.HasOne(d => d.Animal).WithMany(p => p.AsignacionCuidadores)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AsignacionCuidadores_Animales");

            entity.HasOne(d => d.CuidadorUsuario).WithMany(p => p.AsignacionCuidadores)
                .HasForeignKey(d => d.CuidadorUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AsignacionCuidadores_Usuarios");
        });

        modelBuilder.Entity<AtencionesVeterinaria>(entity =>
        {
            entity.HasKey(e => e.AtencionId);

            entity.ToTable(tb => tb.HasTrigger("trg_AtencionesVeterinarias_ValidarOrganizacion"));

            entity.HasIndex(e => new { e.AnimalId, e.FechaAtencion }, "IX_AtencionesVeterinarias_Animal");

            entity.Property(e => e.FechaAtencion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AtencionesVeterinarias_Fecha");
            entity.Property(e => e.FechaCorreccion).HasPrecision(0);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AtencionesVeterinarias_FechaCreacion");
            entity.Property(e => e.MotivoCorreccion).HasMaxLength(500);
            entity.Property(e => e.Tipo).HasMaxLength(100);

            entity.HasOne(d => d.Animal).WithMany(p => p.AtencionesVeterinaria)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AtencionesVeterinarias_Animales");

            entity.HasOne(d => d.CorregidaPorUsuario).WithMany(p => p.AtencionesVeterinariaCorregidaPorUsuarios)
                .HasForeignKey(d => d.CorregidaPorUsuarioId)
                .HasConstraintName("FK_AtencionesVeterinarias_CorregidaPor");

            entity.HasOne(d => d.VeterinarioUsuario).WithMany(p => p.AtencionesVeterinariaVeterinarioUsuarios)
                .HasForeignKey(d => d.VeterinarioUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AtencionesVeterinarias_Veterinario");
        });

        modelBuilder.Entity<Campana>(entity =>
        {
            entity.HasIndex(e => new { e.OrganizacionId, e.Estado }, "IX_Campanas_Organizacion");

            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("borrador", "DF_Campanas_Estado");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Campanas_FechaCreacion");
            entity.Property(e => e.Tipo).HasMaxLength(50);
            entity.Property(e => e.Titulo).HasMaxLength(200);

            entity.HasOne(d => d.Organizacion).WithMany(p => p.Campanas)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Campanas_Organizaciones");
        });

        modelBuilder.Entity<CanalesDonacion>(entity =>
        {
            entity.HasKey(e => e.CanalDonacionId);

            entity.ToTable("CanalesDonacion");

            entity.HasIndex(e => new { e.OrganizacionId, e.Activo }, "IX_CanalesDonacion_Organizacion");

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CanalesDonacion_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.EnlaceOficial).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.Organizacion).WithMany(p => p.CanalesDonacions)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CanalesDonacion_Organizaciones");
        });

        modelBuilder.Entity<Cuidado>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Cuidados_ValidarOrganizacion"));

            entity.HasIndex(e => new { e.AnimalId, e.FechaCuidado }, "IX_Cuidados_Animal");

            entity.Property(e => e.FechaCorreccion).HasPrecision(0);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Cuidados_FechaCreacion");
            entity.Property(e => e.FechaCuidado)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Cuidados_Fecha");
            entity.Property(e => e.MotivoCorreccion).HasMaxLength(500);
            entity.Property(e => e.Tipo).HasMaxLength(100);

            entity.HasOne(d => d.Animal).WithMany(p => p.Cuidados)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cuidados_Animales");

            entity.HasOne(d => d.CorregidoPorUsuario).WithMany(p => p.CuidadoCorregidoPorUsuarios)
                .HasForeignKey(d => d.CorregidoPorUsuarioId)
                .HasConstraintName("FK_Cuidados_CorregidoPor");

            entity.HasOne(d => d.CuidadorUsuario).WithMany(p => p.CuidadoCuidadorUsuarios)
                .HasForeignKey(d => d.CuidadorUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cuidados_Cuidador");
        });

        modelBuilder.Entity<DestinosFinale>(entity =>
        {
            entity.HasKey(e => e.DestinoFinalId);

            entity.ToTable(tb => tb.HasTrigger("trg_DestinosFinales_ValidarOrganizacion"));

            entity.HasIndex(e => e.ProcesoId, "IX_DestinosFinales_Proceso");

            entity.Property(e => e.Detalle).HasMaxLength(500);
            entity.Property(e => e.FechaRegistro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_DestinosFinales_FechaRegistro");
            entity.Property(e => e.TipoDestino)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Proceso).WithMany(p => p.DestinosFinales)
                .HasForeignKey(d => d.ProcesoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DestinosFinales_Procesos");

            entity.HasOne(d => d.ResponsableUsuario).WithMany(p => p.DestinosFinales)
                .HasForeignKey(d => d.ResponsableUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DestinosFinales_Responsable");
        });

        modelBuilder.Entity<Especy>(entity =>
        {
            entity.HasKey(e => e.EspecieId);

            entity.HasIndex(e => e.NombreCientifico, "UQ_Especies_NombreCientifico").IsUnique();

            entity.HasIndex(e => e.NombreComun, "UQ_Especies_NombreComun").IsUnique();

            entity.Property(e => e.NombreCientifico).HasMaxLength(200);
            entity.Property(e => e.NombreComun).HasMaxLength(150);
        });

        modelBuilder.Entity<EvaluacionesRehabilitacion>(entity =>
        {
            entity.HasKey(e => e.EvaluacionId);

            entity.ToTable("EvaluacionesRehabilitacion", tb => tb.HasTrigger("trg_EvaluacionesRehabilitacion_ValidarOrganizacion"));

            entity.HasIndex(e => new { e.ProcesoId, e.FechaEvaluacion }, "IX_EvaluacionesRehabilitacion_Proceso");

            entity.Property(e => e.FechaEvaluacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_EvaluacionesRehabilitacion_Fecha");

            entity.HasOne(d => d.EvaluadorUsuario).WithMany(p => p.EvaluacionesRehabilitacions)
                .HasForeignKey(d => d.EvaluadorUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EvaluacionesRehabilitacion_Evaluador");

            entity.HasOne(d => d.Proceso).WithMany(p => p.EvaluacionesRehabilitacions)
                .HasForeignKey(d => d.ProcesoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EvaluacionesRehabilitacion_Procesos");
        });

        modelBuilder.Entity<HistorialReporte>(entity =>
        {
            entity.HasIndex(e => new { e.ReporteId, e.Fecha }, "IX_HistorialReportes_Reporte");

            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.EstadoAnterior)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.EstadoNuevo)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Fecha)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_HistorialReportes_Fecha");

            entity.HasOne(d => d.Reporte).WithMany(p => p.HistorialReportes)
                .HasForeignKey(d => d.ReporteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialReportes_Reportes");

            entity.HasOne(d => d.Usuario).WithMany(p => p.HistorialReportes)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_HistorialReportes_Usuarios");
        });

        modelBuilder.Entity<MiembrosOrganizacion>(entity =>
        {
            entity.HasKey(e => e.MiembroId);

            entity.ToTable("MiembrosOrganizacion", tb =>
                {
                    tb.HasTrigger("trg_MiembrosOrganizacion_ActualizarFechaCambio");
                    tb.HasTrigger("trg_MiembrosOrganizacion_ValidarAmbito");
                });

            entity.HasIndex(e => new { e.OrganizacionId, e.EstadoMembresia }, "IX_MiembrosOrganizacion_Organizacion");

            entity.HasIndex(e => new { e.RolId, e.EstadoMembresia }, "IX_MiembrosOrganizacion_Rol");

            entity.HasIndex(e => e.UsuarioId, "IX_MiembrosOrganizacion_Usuario");

            entity.HasIndex(e => new { e.UsuarioId, e.OrganizacionId, e.RolId, e.EstadoMembresia }, "UQ_MiembrosOrganizacion_Activo").IsUnique();

            entity.Property(e => e.EstadoMembresia)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("activo", "DF_MiembrosOrganizacion_Estado");
            entity.Property(e => e.FechaBaja).HasPrecision(0);
            entity.Property(e => e.FechaIngreso)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_MiembrosOrganizacion_FechaIngreso");
            entity.Property(e => e.FechaUltimoCambio)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_MiembrosOrganizacion_FechaCambio");
            entity.Property(e => e.MotivoBaja).HasMaxLength(500);

            entity.HasOne(d => d.CambiadoPorUsuario).WithMany(p => p.MiembrosOrganizacionCambiadoPorUsuarios)
                .HasForeignKey(d => d.CambiadoPorUsuarioId)
                .HasConstraintName("FK_MiembrosOrganizacion_CambiadoPor");

            entity.HasOne(d => d.Organizacion).WithMany(p => p.MiembrosOrganizacions)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MiembrosOrganizacion_Organizaciones");

            entity.HasOne(d => d.Rol).WithMany(p => p.MiembrosOrganizacions)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MiembrosOrganizacion_Roles");

            entity.HasOne(d => d.Usuario).WithMany(p => p.MiembrosOrganizacionUsuarios)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MiembrosOrganizacion_Usuarios");
        });

        modelBuilder.Entity<NecesidadesOrganizacion>(entity =>
        {
            entity.HasKey(e => e.NecesidadId);

            entity.ToTable("NecesidadesOrganizacion");

            entity.HasIndex(e => new { e.OrganizacionId, e.Cubierta }, "IX_NecesidadesOrganizacion_Org");

            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_NecesidadesOrganizacion_Fecha");
            entity.Property(e => e.Titulo).HasMaxLength(200);

            entity.HasOne(d => d.Organizacion).WithMany(p => p.NecesidadesOrganizacions)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NecesidadesOrganizacion_Organizaciones");
        });

        modelBuilder.Entity<Organizacione>(entity =>
        {
            entity.HasKey(e => e.OrganizacionId);

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Organizaciones_Activa");
            entity.Property(e => e.Ciudad).HasMaxLength(100);
            entity.Property(e => e.CorreoContacto).HasMaxLength(256);
            entity.Property(e => e.Direccion).HasMaxLength(300);
            entity.Property(e => e.EstadoRevision)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("pendiente", "DF_Organizaciones_Estado");
            entity.Property(e => e.FechaActualizacion).HasPrecision(0);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Organizaciones_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.SitioWeb).HasMaxLength(300);
            entity.Property(e => e.Telefono).HasMaxLength(30);
        });

        modelBuilder.Entity<ProcesosRehabilitacion>(entity =>
        {
            entity.HasKey(e => e.ProcesoId);

            entity.ToTable("ProcesosRehabilitacion", tb => tb.HasTrigger("trg_ProcesosRehabilitacion_ValidarOrganizacion"));

            entity.HasIndex(e => new { e.AnimalId, e.Estado }, "IX_ProcesosRehabilitacion_Animal");

            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("activo", "DF_ProcesosRehabilitacion_Estado");
            entity.Property(e => e.Etapa)
                .HasMaxLength(100)
                .HasDefaultValue("inicial", "DF_ProcesosRehabilitacion_Etapa");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ProcesosRehabilitacion_FechaCreacion");
            entity.Property(e => e.FechaInicio).HasDefaultValueSql("(CONVERT([date],sysutcdatetime()))", "DF_ProcesosRehabilitacion_Inicio");
            entity.Property(e => e.Objetivo).HasMaxLength(500);

            entity.HasOne(d => d.Animal).WithMany(p => p.ProcesosRehabilitacions)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProcesosRehabilitacion_Animales");

            entity.HasOne(d => d.ResponsableUsuario).WithMany(p => p.ProcesosRehabilitacions)
                .HasForeignKey(d => d.ResponsableUsuarioId)
                .HasConstraintName("FK_ProcesosRehabilitacion_Responsable");
        });

        modelBuilder.Entity<Publicacione>(entity =>
        {
            entity.HasKey(e => e.PublicacionId);

            entity.HasIndex(e => new { e.OrganizacionId, e.Estado }, "IX_Publicaciones_Organizacion");

            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("borrador", "DF_Publicaciones_Estado");
            entity.Property(e => e.FechaActualizacion).HasPrecision(0);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Publicaciones_FechaCreacion");
            entity.Property(e => e.FechaPublicacion).HasPrecision(0);
            entity.Property(e => e.Titulo).HasMaxLength(200);

            entity.HasOne(d => d.AutorUsuario).WithMany(p => p.Publicaciones)
                .HasForeignKey(d => d.AutorUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Publicaciones_Usuarios");

            entity.HasOne(d => d.Organizacion).WithMany(p => p.Publicaciones)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Publicaciones_Organizaciones");
        });

        modelBuilder.Entity<Recinto>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("activo", "DF_Recintos_Estado");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Recintos_Fecha");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Tipo).HasMaxLength(100);
            entity.Property(e => e.Ubicacion).HasMaxLength(200);

            entity.HasOne(d => d.Organizacion).WithMany(p => p.Recintos)
                .HasForeignKey(d => d.OrganizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recintos_Organizaciones");
        });

        modelBuilder.Entity<Reporte>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Reportes_ValidarOrganizacionAnimal"));

            entity.HasIndex(e => e.AnimalId, "IX_Reportes_Animal");

            entity.HasIndex(e => e.CiudadanoUsuarioId, "IX_Reportes_Ciudadano");

            entity.HasIndex(e => new { e.OrganizacionId, e.Estado }, "IX_Reportes_Organizacion");

            entity.HasIndex(e => e.SeguimientoCodigo, "IX_Reportes_Seguimiento");

            entity.HasIndex(e => e.SeguimientoCodigo, "UQ_Reportes_SeguimientoCodigo").IsUnique();

            entity.Property(e => e.DecisionRevision).HasMaxLength(500);
            entity.Property(e => e.Estado)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("recibido", "DF_Reportes_Estado");
            entity.Property(e => e.FechaActualizacion).HasPrecision(0);
            entity.Property(e => e.FechaReporte)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Reportes_FechaReporte");
            entity.Property(e => e.FechaRevision).HasPrecision(0);
            entity.Property(e => e.Latitud).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitud).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.SeguimientoCodigo).HasDefaultValueSql("(newid())", "DF_Reportes_SeguimientoCodigo");
            entity.Property(e => e.UbicacionReferencia).HasMaxLength(300);

            entity.HasOne(d => d.Animal).WithMany(p => p.Reportes)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("FK_Reportes_Animales");

            entity.HasOne(d => d.CiudadanoUsuario).WithMany(p => p.ReporteCiudadanoUsuarios)
                .HasForeignKey(d => d.CiudadanoUsuarioId)
                .HasConstraintName("FK_Reportes_Ciudadano");

            entity.HasOne(d => d.Organizacion).WithMany(p => p.Reportes)
                .HasForeignKey(d => d.OrganizacionId)
                .HasConstraintName("FK_Reportes_Organizaciones");

            entity.HasOne(d => d.RevisorUsuario).WithMany(p => p.ReporteRevisorUsuarios)
                .HasForeignKey(d => d.RevisorUsuarioId)
                .HasConstraintName("FK_Reportes_Revisor");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolId);

            entity.HasIndex(e => e.Nombre, "UQ_Roles_Nombre").IsUnique();

            entity.Property(e => e.Ambito)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Usuarios_NormalizeCorreo"));

            entity.HasIndex(e => e.CorreoNormalizado, "UQ_Usuarios_CorreoNormalizado").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Usuarios_Activo");
            entity.Property(e => e.Correo).HasMaxLength(256);
            entity.Property(e => e.CorreoNormalizado)
                .HasMaxLength(256)
                .HasComputedColumnSql("(lower([Correo]))", true);
            entity.Property(e => e.FechaActualizacion).HasPrecision(0);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Usuarios_FechaCreacion");
            entity.Property(e => e.HashContrasena).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(150);
        });

        modelBuilder.Entity<UsuariosRolesGlobale>(entity =>
        {
            entity.HasKey(e => new { e.UsuarioId, e.RolId });

            entity.ToTable(tb => tb.HasTrigger("trg_UsuariosRolesGlobales_ValidarAmbito"));

            entity.HasIndex(e => e.UsuarioId, "IX_UsuariosRolesGlobales_Usuario");

            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UsuariosRolesGlobales_Fecha");

            entity.HasOne(d => d.Rol).WithMany(p => p.UsuariosRolesGlobales)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuariosRolesGlobales_Roles");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuariosRolesGlobales)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuariosRolesGlobales_Usuarios");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
