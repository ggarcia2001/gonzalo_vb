Namespace Exceptions

    ' Se lanza cuando no existe el recurso pedido (el middleware la convierte en 404)
    Public Class NotFoundException
        Inherits Exception

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

    End Class

End Namespace
