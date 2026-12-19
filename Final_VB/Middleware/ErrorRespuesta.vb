Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace Middleware

    ' Cuerpo uniforme de los errores: { estado, mensaje } y, solo en validaciones, errores
    Public Class ErrorRespuesta

        ' Opciones compartidas: camelCase, sin escapar acentos y sin propiedades nulas
        Private Shared ReadOnly Opciones As New JsonSerializerOptions With {
            .PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        }

        Public Property Estado As Integer
        Public Property Mensaje As String = String.Empty
        Public Property Errores As List(Of String)

        Public Sub New(estado As Integer, mensaje As String)
            Me.Estado = estado
            Me.Mensaje = mensaje
        End Sub

        Public Function ToJson() As String
            Return JsonSerializer.Serialize(Me, Opciones)
        End Function

    End Class

End Namespace
