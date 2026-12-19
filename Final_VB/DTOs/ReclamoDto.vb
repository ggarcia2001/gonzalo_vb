Namespace DTOs

    ' Reclamo tal como se devuelve en la API (con los nombres de categoria y estado ya resueltos)
    Public Class ReclamoDto

        Public Property ReclamoID As Integer
        Public Property NumeroReclamo As String = String.Empty
        Public Property NombreSolicitante As String = String.Empty
        Public Property Documento As String = String.Empty
        Public Property Asunto As String = String.Empty
        Public Property CategoriaID As Integer
        Public Property CategoriaNombre As String = String.Empty
        Public Property Descripcion As String = String.Empty
        Public Property EstadoID As Integer
        Public Property EstadoNombre As String = String.Empty
        Public Property FechaRegistro As DateTime

    End Class

End Namespace
