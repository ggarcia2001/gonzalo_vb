Imports Final_VB.DTOs
Imports Final_VB.Models

Namespace Repositories

    Public Interface IReclamoRepository

        Function GetAllAsync() As Task(Of List(Of ReclamoDto))

        Function GetByIdAsync(id As Integer) As Task(Of ReclamoDto)

        Function AgregarAsync(reclamo As Reclamo, generarNumero As Func(Of Reclamo, String)) As Task(Of Reclamo)

    End Interface

End Namespace
