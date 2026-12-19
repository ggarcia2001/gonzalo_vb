Imports Final_VB.DTOs
Imports Final_VB.Services
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

Namespace Controllers

    <ApiController>
    <Route("api/reclamos")>
    Public Class ReclamoController
        Inherits ControllerBase

        Private ReadOnly _service As IReclamoService

        Public Sub New(service As IReclamoService)
            _service = service
        End Sub

        <HttpGet>
        <ProducesResponseType(GetType(List(Of ReclamoDto)), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function GetAll() As Task(Of IActionResult)
            Dim reclamos As List(Of ReclamoDto) = Await _service.GetAllAsync()
            Return Ok(reclamos)
        End Function

        <HttpGet("{id:int}")>
        <ProducesResponseType(GetType(ReclamoDto), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function GetById(id As Integer) As Task(Of IActionResult)
            Dim reclamo As ReclamoDto = Await _service.GetByIdAsync(id)
            Return Ok(reclamo)
        End Function

        <HttpPost>
        <ProducesResponseType(GetType(ReclamoDto), StatusCodes.Status201Created)>
        <ProducesResponseType(StatusCodes.Status400BadRequest)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function Crear(<FromBody> dto As ReclamoCreateDto) As Task(Of IActionResult)
            Dim creado As ReclamoDto = Await _service.CrearAsync(dto)
            Return CreatedAtAction(NameOf(GetById), New With {.id = creado.ReclamoID}, creado)
        End Function

    End Class

End Namespace
