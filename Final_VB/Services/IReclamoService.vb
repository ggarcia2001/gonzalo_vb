Imports Final_VB.DTOs

Namespace Services

    Public Interface IReclamoService

        Function GetAllAsync() As Task(Of List(Of ReclamoDto))

        Function GetByIdAsync(id As Integer) As Task(Of ReclamoDto)

        Function CrearAsync(dto As ReclamoCreateDto) As Task(Of ReclamoDto)

    End Interface

End Namespace
