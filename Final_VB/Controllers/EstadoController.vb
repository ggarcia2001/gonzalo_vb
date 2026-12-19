Imports Final_VB.DTOs
Imports Final_VB.Services
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

Namespace Controllers

    <ApiController>
    <Route("api/estados")>
    Public Class EstadoController
        Inherits ControllerBase

        Private ReadOnly _service As IEstadoService

        Public Sub New(service As IEstadoService)
            _service = service
        End Sub

        <HttpGet>
        <ProducesResponseType(GetType(List(Of EstadoDto)), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function GetAll() As Task(Of IActionResult)
            Dim estados As List(Of EstadoDto) = Await _service.GetAllAsync()
            Return Ok(estados)
        End Function

        <HttpGet("{id:int}")>
        <ProducesResponseType(GetType(EstadoDto), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function GetById(id As Integer) As Task(Of IActionResult)
            Dim estado As EstadoDto = Await _service.GetByIdAsync(id)
            Return Ok(estado)
        End Function

    End Class

End Namespace
