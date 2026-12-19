Imports Final_VB.DTOs
Imports Final_VB.Models

Namespace Repositories

    Public Interface IReclamoRepository

        ' Todos los reclamos (cualquier categoria), del mas nuevo al mas viejo
        Function GetAllAsync() As Task(Of List(Of ReclamoDto))

        ' Reclamo por id; Nothing si no existe
        Function GetByIdAsync(id As Integer) As Task(Of ReclamoDto)

        ' Guarda el reclamo y le asigna el NumeroReclamo en una sola transaccion.
        ' generarNumero recibe el reclamo ya insertado (con su ReclamoID) y devuelve el numero final.
        Function AgregarAsync(reclamo As Reclamo, generarNumero As Func(Of Reclamo, String)) As Task(Of Reclamo)

    End Interface

End Namespace
