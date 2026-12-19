Imports Final_VB.DTOs
Imports Final_VB.Exceptions
Imports Final_VB.Models
Imports Final_VB.Repositories
Imports Microsoft.Extensions.Logging

Namespace Services

    Public Class ReclamoService
        Implements IReclamoService

        ' Estado que el sistema le asigna a todo reclamo nuevo
        Private Const EstadoInicial As String = "Pendiente"

        Private ReadOnly _reclamoRepository As IReclamoRepository
        Private ReadOnly _categoriaRepository As ICategoriaRepository
        Private ReadOnly _estadoRepository As IEstadoRepository
        Private ReadOnly _logger As ILogger(Of ReclamoService)

        Public Sub New(reclamoRepository As IReclamoRepository,
                       categoriaRepository As ICategoriaRepository,
                       estadoRepository As IEstadoRepository,
                       logger As ILogger(Of ReclamoService))
            _reclamoRepository = reclamoRepository
            _categoriaRepository = categoriaRepository
            _estadoRepository = estadoRepository
            _logger = logger
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of ReclamoDto)) Implements IReclamoService.GetAllAsync
            Return Await _reclamoRepository.GetAllAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of ReclamoDto) Implements IReclamoService.GetByIdAsync
            Dim reclamo As ReclamoDto = Await _reclamoRepository.GetByIdAsync(id)
            If reclamo Is Nothing Then
                Throw New NotFoundException($"No encontramos el reclamo con id {id}.")
            End If
            Return reclamo
        End Function

        Public Async Function CrearAsync(dto As ReclamoCreateDto) As Task(Of ReclamoDto) Implements IReclamoService.CrearAsync
            ' El estado y la fecha los asigna el sistema, el cliente no puede mandarlos
            If dto.EstadoID.HasValue OrElse dto.FechaRegistro.HasValue Then
                Throw New BadRequestException("El estado y la fecha de registro los asigna el sistema, no se pueden enviar.")
            End If

            Dim nombreSolicitante As String = LimpiarTexto(dto.NombreSolicitante)
            Dim documento As String = LimpiarTexto(dto.Documento)
            Dim asunto As String = LimpiarTexto(dto.Asunto)
            Dim descripcion As String = LimpiarTexto(dto.Descripcion)
            ValidarDatos(nombreSolicitante, documento, asunto, descripcion)

            If Not dto.CategoriaID.HasValue Then
                Throw New BadRequestException("La categoría es obligatoria.")
            End If
            Dim categoriaId As Integer = dto.CategoriaID.Value

            ' Lookup sin filtrar por estado para distinguir inexistente (404) de inactiva (400)
            Dim categoria As CategoriaReclamo = Await _categoriaRepository.GetByIdAsync(categoriaId)
            If categoria Is Nothing Then
                Throw New NotFoundException($"No encontramos la categoría con id {categoriaId}.")
            End If
            If Not categoria.Estado Then
                Throw New BadRequestException("La categoría seleccionada no está activa.")
            End If

            ' El estado inicial se busca por descripcion, nunca por un id fijo
            Dim pendiente As EstadoReclamo = Await _estadoRepository.GetByDescripcionAsync(EstadoInicial)
            If pendiente Is Nothing Then
                _logger.LogError("No existe el estado inicial '{Estado}' en EstadosReclamos, no se puede registrar el reclamo.", EstadoInicial)
                Throw New InvalidOperationException($"No existe el estado inicial '{EstadoInicial}'.")
            End If

            ' La columna es datetime: se trunca a segundos para que el POST y un GET posterior devuelvan lo mismo
            Dim ahora As DateTime = DateTime.Now
            ahora = ahora.AddTicks(-(ahora.Ticks Mod TimeSpan.TicksPerSecond))

            ' Solo se asignan las claves foraneas, nunca las propiedades de navegacion
            Dim reclamo As New Reclamo With {
                .NumeroReclamo = String.Empty,
                .NombreSolicitante = nombreSolicitante,
                .Documento = documento,
                .Asunto = asunto,
                .CategoriaID = categoriaId,
                .Descripcion = descripcion,
                .EstadoID = pendiente.EstadoID,
                .FechaRegistro = ahora
            }

            Dim generarNumero As Func(Of Reclamo, String) =
                Function(r As Reclamo) $"REC-{r.FechaRegistro.Year:D4}-{r.ReclamoID:D6}"

            Dim creado As Reclamo = Await _reclamoRepository.AgregarAsync(reclamo, generarNumero)

            ' Se vuelve a leer para devolver exactamente lo mismo que el GET (con nombres de categoria y estado)
            Dim resultado As ReclamoDto = Await _reclamoRepository.GetByIdAsync(creado.ReclamoID)
            If resultado Is Nothing Then
                Throw New InvalidOperationException($"No se pudo leer el reclamo {creado.ReclamoID} recién creado.")
            End If
            Return resultado
        End Function

        Private Shared Sub ValidarDatos(nombreSolicitante As String, documento As String, asunto As String, descripcion As String)
            If nombreSolicitante.Length = 0 Then
                Throw New BadRequestException("El nombre del solicitante es obligatorio.")
            End If
            If documento.Length = 0 Then
                Throw New BadRequestException("El documento es obligatorio.")
            End If
            If asunto.Length = 0 Then
                Throw New BadRequestException("El asunto es obligatorio.")
            End If
            If descripcion.Length = 0 Then
                Throw New BadRequestException("La descripción es obligatoria.")
            End If
        End Sub

        Private Shared Function LimpiarTexto(texto As String) As String
            If texto Is Nothing Then
                Return String.Empty
            End If
            Return texto.Trim()
        End Function

    End Class

End Namespace
