Namespace Models

    ' Estado en el que se encuentra un reclamo (tabla EstadosReclamos)
    Public Class EstadoReclamo

        Public Property EstadoID As Integer
        Public Property Descripcion As String = String.Empty

        Public Property Reclamos As ICollection(Of Reclamo) = New List(Of Reclamo)()

    End Class

End Namespace
