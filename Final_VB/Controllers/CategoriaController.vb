Imports Final_VB.DTOs
Imports Final_VB.Services
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

Namespace Controllers

    <ApiController>
    <Route("api/categorias")>
    Public Class CategoriaController
        Inherits ControllerBase

        Private ReadOnly _service As ICategoriaService

        Public Sub New(service As ICategoriaService)
            _service = service
        End Sub

        <HttpGet>
        <ProducesResponseType(GetType(List(Of CategoriaDto)), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function GetAll() As Task(Of IActionResult)
            Dim categorias As List(Of CategoriaDto) = Await _service.GetAllAsync()
            Return Ok(categorias)
        End Function

        <HttpGet("{id:int}")>
        <ProducesResponseType(GetType(CategoriaDto), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        <ProducesResponseType(StatusCodes.Status500InternalServerError)>
        Public Async Function GetById(id As Integer) As Task(Of IActionResult)
            Dim categoria As CategoriaDto = Await _service.GetByIdAsync(id)
            Return Ok(categoria)
        End Function

    End Class

End Namespace
