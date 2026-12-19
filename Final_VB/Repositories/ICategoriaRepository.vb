Imports Final_VB.Models

Namespace Repositories

    Public Interface ICategoriaRepository

        ' Solo categorias activas, ordenadas por nombre (para el listado)
        Function GetActivasAsync() As Task(Of List(Of CategoriaReclamo))

        ' Categoria activa por id; Nothing si no existe o esta inactiva (para la consulta por id)
        Function GetActivaByIdAsync(id As Integer) As Task(Of CategoriaReclamo)

        ' Categoria por id sin filtrar por estado; se usa solo al registrar un reclamo
        ' para poder distinguir "no existe" (404) de "esta inactiva" (400)
        Function GetByIdAsync(id As Integer) As Task(Of CategoriaReclamo)

    End Interface

End Namespace
