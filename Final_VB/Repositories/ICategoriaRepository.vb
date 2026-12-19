Imports Final_VB.Models

Namespace Repositories

    Public Interface ICategoriaRepository

        Function GetActivasAsync() As Task(Of List(Of CategoriaReclamo))

        Function GetActivaByIdAsync(id As Integer) As Task(Of CategoriaReclamo)

        Function GetByIdAsync(id As Integer) As Task(Of CategoriaReclamo)

    End Interface

End Namespace
