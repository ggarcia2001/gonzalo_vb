Imports Final_VB.DTOs
Imports Final_VB.Exceptions
Imports Final_VB.Models
Imports Final_VB.Repositories

Namespace Services

    Public Class EstadoService
        Implements IEstadoService

        Private ReadOnly _estadoRepository As IEstadoRepository

        Public Sub New(estadoRepository As IEstadoRepository)
            _estadoRepository = estadoRepository
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of EstadoDto)) Implements IEstadoService.GetAllAsync
            Dim estados As List(Of EstadoReclamo) = Await _estadoRepository.GetAllAsync()
            Return estados.Select(Function(e) AplanarEstado(e)).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of EstadoDto) Implements IEstadoService.GetByIdAsync
            Dim estado As EstadoReclamo = Await _estadoRepository.GetByIdAsync(id)
            If estado Is Nothing Then
                Throw New NotFoundException($"No encontramos el estado con id {id}.")
            End If
            Return AplanarEstado(estado)
        End Function

        Private Shared Function AplanarEstado(estado As EstadoReclamo) As EstadoDto
            Return New EstadoDto With {
                .EstadoID = estado.EstadoID,
                .Descripcion = estado.Descripcion
            }
        End Function

    End Class

End Namespace
