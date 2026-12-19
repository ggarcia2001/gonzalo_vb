Imports Final_VB.Models

Namespace Repositories

    Public Interface IEstadoRepository

        Function GetAllAsync() As Task(Of List(Of EstadoReclamo))

        Function GetByIdAsync(id As Integer) As Task(Of EstadoReclamo)

        ' Busca un estado por su descripcion (por ejemplo "Pendiente"); Nothing si no existe
        Function GetByDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo)

    End Interface

End Namespace
