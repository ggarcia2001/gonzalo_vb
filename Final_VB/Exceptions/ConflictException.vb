Namespace Exceptions

    ' Se lanza cuando la operacion entra en conflicto con el estado actual de los datos (el middleware la convierte en 409)
    Public Class ConflictException
        Inherits Exception

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

    End Class

End Namespace
