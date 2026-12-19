Imports Final_VB.DTOs

Namespace Services

    Public Interface ICategoriaService

        Function GetAllAsync() As Task(Of List(Of CategoriaDto))

        Function GetByIdAsync(id As Integer) As Task(Of CategoriaDto)

    End Interface

End Namespace
