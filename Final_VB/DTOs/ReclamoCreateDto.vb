Imports System.ComponentModel.DataAnnotations

Namespace DTOs

    ' Datos que envia el cliente para registrar un reclamo
    Public Class ReclamoCreateDto

        <Required(ErrorMessage:="El nombre del solicitante es obligatorio.")>
        <StringLength(150, ErrorMessage:="El nombre del solicitante no puede superar los 150 caracteres.")>
        Public Property NombreSolicitante As String

        <Required(ErrorMessage:="El documento es obligatorio.")>
        <StringLength(30, ErrorMessage:="El documento no puede superar los 30 caracteres.")>
        Public Property Documento As String

        <Required(ErrorMessage:="El asunto es obligatorio.")>
        <StringLength(150, ErrorMessage:="El asunto no puede superar los 150 caracteres.")>
        Public Property Asunto As String

        ' Nullable para distinguir "no se envio" de 0
        <Required(ErrorMessage:="La categoría es obligatoria.")>
        <Range(1, Integer.MaxValue, ErrorMessage:="Elegí una categoría válida.")>
        Public Property CategoriaID As Integer?

        <Required(ErrorMessage:="La descripción es obligatoria.")>
        Public Property Descripcion As String

        ' El estado y la fecha los asigna el sistema: estas propiedades existen solo para detectar y rechazar su envío
        Public Property EstadoID As Integer?
        Public Property FechaRegistro As DateTime?

    End Class

End Namespace
