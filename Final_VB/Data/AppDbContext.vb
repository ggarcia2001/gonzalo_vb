Imports Final_VB.Models
Imports Microsoft.EntityFrameworkCore

Namespace Data

    ' Contexto de EF Core. El mapeo es explicito para que coincida exactamente con Scripts\ReclamosDB.sql
    Public Class AppDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of AppDbContext))
            MyBase.New(options)
        End Sub

        Public Property CategoriasReclamos As DbSet(Of CategoriaReclamo)
        Public Property EstadosReclamos As DbSet(Of EstadoReclamo)
        Public Property Reclamos As DbSet(Of Reclamo)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            modelBuilder.Entity(Of CategoriaReclamo)(
                Sub(entidad)
                    entidad.ToTable("CategoriasReclamos")
                    entidad.HasKey(Function(c) c.CategoriaID).HasName("PK_CategoriasReclamos")

                    entidad.Property(Function(c) c.CategoriaID).HasColumnName("CategoriaID")
                    entidad.Property(Function(c) c.Nombre).HasColumnName("Nombre") _
                        .HasColumnType("nvarchar(100)").HasMaxLength(100).IsRequired()
                    entidad.Property(Function(c) c.Descripcion).HasColumnName("Descripcion") _
                        .HasColumnType("nvarchar(100)").HasMaxLength(100).IsRequired()
                    entidad.Property(Function(c) c.Estado).HasColumnName("Estado") _
                        .HasColumnType("bit").IsRequired()
                End Sub)

            modelBuilder.Entity(Of EstadoReclamo)(
                Sub(entidad)
                    entidad.ToTable("EstadosReclamos")
                    entidad.HasKey(Function(e) e.EstadoID).HasName("PK_EstadosReclamos")

                    entidad.Property(Function(e) e.EstadoID).HasColumnName("EstadoID")
                    entidad.Property(Function(e) e.Descripcion).HasColumnName("Descripcion") _
                        .HasColumnType("nvarchar(100)").HasMaxLength(100).IsRequired()
                End Sub)

            modelBuilder.Entity(Of Reclamo)(
                Sub(entidad)
                    entidad.ToTable("Reclamos")
                    entidad.HasKey(Function(r) r.ReclamoID).HasName("PK_Reclamos")

                    entidad.Property(Function(r) r.ReclamoID).HasColumnName("ReclamoID")
                    entidad.Property(Function(r) r.NumeroReclamo).HasColumnName("NumeroReclamo") _
                        .HasColumnType("nvarchar(30)").HasMaxLength(30).IsRequired()
                    entidad.Property(Function(r) r.NombreSolicitante).HasColumnName("NombreSolicitante") _
                        .HasColumnType("nvarchar(150)").HasMaxLength(150).IsRequired()
                    entidad.Property(Function(r) r.Documento).HasColumnName("Documento") _
                        .HasColumnType("nvarchar(30)").HasMaxLength(30).IsRequired()
                    entidad.Property(Function(r) r.Asunto).HasColumnName("Asunto") _
                        .HasColumnType("nvarchar(150)").HasMaxLength(150).IsRequired()
                    entidad.Property(Function(r) r.CategoriaID).HasColumnName("CategoriaID").IsRequired()
                    entidad.Property(Function(r) r.Descripcion).HasColumnName("Descripcion") _
                        .HasColumnType("nvarchar(max)").IsRequired()
                    entidad.Property(Function(r) r.EstadoID).HasColumnName("EstadoID").IsRequired()
                    entidad.Property(Function(r) r.FechaRegistro).HasColumnName("FechaRegistro") _
                        .HasColumnType("datetime").IsRequired()

                    entidad.HasIndex(Function(r) r.NumeroReclamo).IsUnique().HasDatabaseName("UQ_Reclamos_NumeroReclamo")

                    entidad.HasOne(Function(r) r.Categoria) _
                        .WithMany(Function(c) c.Reclamos) _
                        .HasForeignKey(Function(r) r.CategoriaID) _
                        .HasConstraintName("FK_Reclamos_CategoriasReclamos") _
                        .IsRequired() _
                        .OnDelete(DeleteBehavior.Restrict)

                    entidad.HasOne(Function(r) r.Estado) _
                        .WithMany(Function(e) e.Reclamos) _
                        .HasForeignKey(Function(r) r.EstadoID) _
                        .HasConstraintName("FK_Reclamos_EstadosReclamos") _
                        .IsRequired() _
                        .OnDelete(DeleteBehavior.Restrict)
                End Sub)
        End Sub

    End Class

End Namespace
