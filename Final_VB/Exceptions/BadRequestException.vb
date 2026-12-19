Namespace Exceptions

    ' Se lanza cuando los datos enviados incumplen una regla de negocio (el middleware la convierte en 400)
    Public Class BadRequestException
        Inherits Exception

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

    End Class

End Namespace
