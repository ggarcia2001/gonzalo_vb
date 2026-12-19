Imports Final_VB.Models

Namespace Repositories

    Public Interface IEstadoRepository

        Function GetAllAsync() As Task(Of List(Of EstadoReclamo))

        Function GetByIdAsync(id As Integer) As Task(Of EstadoReclamo)

        Function GetByDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo)

    End Interface

End Namespace
