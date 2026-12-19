Imports Final_VB.DTOs

Namespace Services

    Public Interface IEstadoService

        Function GetAllAsync() As Task(Of List(Of EstadoDto))

        Function GetByIdAsync(id As Integer) As Task(Of EstadoDto)

    End Interface

End Namespace
