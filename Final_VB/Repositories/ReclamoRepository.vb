Imports Final_VB.Data
Imports Final_VB.DTOs
Imports Final_VB.Models
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.EntityFrameworkCore.Storage

Namespace Repositories

    Public Class ReclamoRepository
        Implements IReclamoRepository

        Private ReadOnly _context As AppDbContext

        Public Sub New(context As AppDbContext)
            _context = context
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of ReclamoDto)) Implements IReclamoRepository.GetAllAsync
            Return Await _context.Reclamos _
                .AsNoTracking() _
                .OrderBy(Function(r) r.ReclamoID) _
                .Select(Function(r) New ReclamoDto With {
                    .ReclamoID = r.ReclamoID,
                    .NumeroReclamo = r.NumeroReclamo,
                    .NombreSolicitante = r.NombreSolicitante,
                    .Documento = r.Documento,
                    .Asunto = r.Asunto,
                    .CategoriaID = r.CategoriaID,
                    .CategoriaNombre = r.Categoria.Nombre,
                    .Descripcion = r.Descripcion,
                    .EstadoID = r.EstadoID,
                    .EstadoNombre = r.Estado.Descripcion,
                    .FechaRegistro = r.FechaRegistro
                }) _
                .ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of ReclamoDto) Implements IReclamoRepository.GetByIdAsync
            Return Await _context.Reclamos _
                .AsNoTracking() _
                .Where(Function(r) r.ReclamoID = id) _
                .Select(Function(r) New ReclamoDto With {
                    .ReclamoID = r.ReclamoID,
                    .NumeroReclamo = r.NumeroReclamo,
                    .NombreSolicitante = r.NombreSolicitante,
                    .Documento = r.Documento,
                    .Asunto = r.Asunto,
                    .CategoriaID = r.CategoriaID,
                    .CategoriaNombre = r.Categoria.Nombre,
                    .Descripcion = r.Descripcion,
                    .EstadoID = r.EstadoID,
                    .EstadoNombre = r.Estado.Descripcion,
                    .FechaRegistro = r.FechaRegistro
                }) _
                .FirstOrDefaultAsync()
        End Function

        ' El NumeroReclamo depende del ReclamoID (identity), asi que se guarda en dos pasos dentro de
        ' una transaccion: INSERT con un numero provisorio unico y despues UPDATE con el numero final.
        ' Si algo falla antes del Commit, al liberar la transaccion se hace rollback y no queda ninguna fila provisoria.
        Public Async Function AgregarAsync(reclamo As Reclamo, generarNumero As Func(Of Reclamo, String)) As Task(Of Reclamo) Implements IReclamoRepository.AgregarAsync
            Dim estrategia As IExecutionStrategy = _context.Database.CreateExecutionStrategy()

            Dim operacion As Func(Of Task(Of Reclamo)) =
                Async Function() As Task(Of Reclamo)
                    Using transaccion As IDbContextTransaction = Await _context.Database.BeginTransactionAsync()
                        ' "TMP-" + 26 caracteres = 30, que es el maximo de NumeroReclamo
                        reclamo.NumeroReclamo = "TMP-" & Guid.NewGuid().ToString("N").Substring(0, 26)
                        _context.Reclamos.Add(reclamo)
                        Await _context.SaveChangesAsync()

                        reclamo.NumeroReclamo = generarNumero(reclamo)
                        Await _context.SaveChangesAsync()

                        Await transaccion.CommitAsync()
                        Return reclamo
                    End Using
                End Function

            Return Await estrategia.ExecuteAsync(operacion)
        End Function

    End Class

End Namespace
