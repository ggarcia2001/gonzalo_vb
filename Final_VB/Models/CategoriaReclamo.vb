Namespace Models

    ' Categoria a la que pertenece un reclamo (tabla CategoriasReclamos)
    Public Class CategoriaReclamo

        Public Property CategoriaID As Integer
        Public Property Nombre As String = String.Empty
        Public Property Descripcion As String = String.Empty

        ' Indica si la categoria esta activa (BIT en la base)
        Public Property Estado As Boolean

        Public Property Reclamos As ICollection(Of Reclamo) = New List(Of Reclamo)()

    End Class

End Namespace
