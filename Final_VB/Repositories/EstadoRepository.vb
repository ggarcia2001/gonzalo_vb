Imports Final_VB.Data
Imports Final_VB.Models
Imports Microsoft.EntityFrameworkCore

Namespace Repositories

    Public Class EstadoRepository
        Implements IEstadoRepository

        Private ReadOnly _context As AppDbContext

        Public Sub New(context As AppDbContext)
            _context = context
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of EstadoReclamo)) Implements IEstadoRepository.GetAllAsync
            Return Await _context.EstadosReclamos _
                .AsNoTracking() _
                .OrderBy(Function(e) e.EstadoID) _
                .ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of EstadoReclamo) Implements IEstadoRepository.GetByIdAsync
            Return Await _context.EstadosReclamos _
                .AsNoTracking() _
                .FirstOrDefaultAsync(Function(e) e.EstadoID = id)
        End Function

        Public Async Function GetByDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo) Implements IEstadoRepository.GetByDescripcionAsync
            Return Await _context.EstadosReclamos _
                .AsNoTracking() _
                .FirstOrDefaultAsync(Function(e) e.Descripcion = descripcion)
        End Function

    End Class

End Namespace
