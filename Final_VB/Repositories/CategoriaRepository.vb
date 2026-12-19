Imports Final_VB.Data
Imports Final_VB.Models
Imports Microsoft.EntityFrameworkCore

Namespace Repositories

    Public Class CategoriaRepository
        Implements ICategoriaRepository

        Private ReadOnly _context As AppDbContext

        Public Sub New(context As AppDbContext)
            _context = context
        End Sub

        Public Async Function GetActivasAsync() As Task(Of List(Of CategoriaReclamo)) Implements ICategoriaRepository.GetActivasAsync
            Return Await _context.CategoriasReclamos _
                .AsNoTracking() _
                .Where(Function(c) c.Estado) _
                .OrderBy(Function(c) c.CategoriaID) _
                .ToListAsync()
        End Function

        Public Async Function GetActivaByIdAsync(id As Integer) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.GetActivaByIdAsync
            Return Await _context.CategoriasReclamos _
                .AsNoTracking() _
                .FirstOrDefaultAsync(Function(c) c.CategoriaID = id AndAlso c.Estado)
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.GetByIdAsync
            Return Await _context.CategoriasReclamos _
                .AsNoTracking() _
                .FirstOrDefaultAsync(Function(c) c.CategoriaID = id)
        End Function

    End Class

End Namespace
