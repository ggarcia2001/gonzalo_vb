Imports Final_VB.DTOs
Imports Final_VB.Exceptions
Imports Final_VB.Models
Imports Final_VB.Repositories

Namespace Services

    Public Class CategoriaService
        Implements ICategoriaService

        Private ReadOnly _categoriaRepository As ICategoriaRepository

        Public Sub New(categoriaRepository As ICategoriaRepository)
            _categoriaRepository = categoriaRepository
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of CategoriaDto)) Implements ICategoriaService.GetAllAsync
            Dim categorias As List(Of CategoriaReclamo) = Await _categoriaRepository.GetActivasAsync()
            Return categorias.Select(Function(c) AplanarCategoria(c)).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of CategoriaDto) Implements ICategoriaService.GetByIdAsync
            Dim categoria As CategoriaReclamo = Await _categoriaRepository.GetActivaByIdAsync(id)
            If categoria Is Nothing Then
                ' Mismo mensaje si no existe o si esta inactiva: no se revela el motivo
                Throw New NotFoundException($"No encontramos la categoría con id {id}.")
            End If
            Return AplanarCategoria(categoria)
        End Function

        Private Shared Function AplanarCategoria(categoria As CategoriaReclamo) As CategoriaDto
            Return New CategoriaDto With {
                .CategoriaID = categoria.CategoriaID,
                .Nombre = categoria.Nombre,
                .Descripcion = categoria.Descripcion,
                .Estado = categoria.Estado
            }
        End Function

    End Class

End Namespace
