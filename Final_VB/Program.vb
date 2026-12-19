Imports System.Text.Encodings.Web
Imports Final_VB.Data
Imports Final_VB.Middleware
Imports Final_VB.Repositories
Imports Final_VB.Services
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting

Module Program

    Sub Main(args As String())
        Dim builder As WebApplicationBuilder = WebApplication.CreateBuilder(args)

        Dim connectionString As String = builder.Configuration.GetConnectionString("DefaultConnection")

        builder.Services.AddDbContext(Of AppDbContext)(Sub(options) options.UseSqlServer(connectionString))
        builder.Services.AddScoped(Of ICategoriaRepository, CategoriaRepository)()
        builder.Services.AddScoped(Of IEstadoRepository, EstadoRepository)()
        builder.Services.AddScoped(Of IReclamoRepository, ReclamoRepository)()
        builder.Services.AddScoped(Of ICategoriaService, CategoriaService)()
        builder.Services.AddScoped(Of IEstadoService, EstadoService)()
        builder.Services.AddScoped(Of IReclamoService, ReclamoService)()

        builder.Services.AddControllers() _
            .AddJsonOptions(Sub(opciones) opciones.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping) _
            .ConfigureApiBehaviorOptions(Sub(opciones)
                                             opciones.InvalidModelStateResponseFactory = AddressOf CrearRespuestaValidacion
                                             opciones.SuppressMapClientErrors = True
                                         End Sub)

        builder.Services.Configure(Of Microsoft.AspNetCore.Http.Json.JsonOptions)(
            Sub(opciones) opciones.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping)

        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        Dim app As WebApplication = builder.Build()

        ' El middleware de errores va primero para capturar todo lo que pase despues
        app.UseMiddleware(Of ManejoErroresMiddleware)()

        If app.Environment.IsDevelopment() Then
            app.UseSwagger()
            app.UseSwaggerUI()
        End If

        app.UseAuthorization()
        app.MapControllers()

        app.Run()
    End Sub

    ' Arma el cuerpo de los 400 de validacion con el mismo formato que el resto de los errores
    Private Function CrearRespuestaValidacion(contexto As ActionContext) As IActionResult
        Dim errores As New List(Of String)()

        For Each entrada In contexto.ModelState
            Dim esErrorDeFormato As Boolean = entrada.Key.StartsWith("$") OrElse String.IsNullOrEmpty(entrada.Key)
            For Each fallo In entrada.Value.Errors
                Dim mensaje As String = fallo.ErrorMessage
                If esErrorDeFormato OrElse fallo.Exception IsNot Nothing OrElse String.IsNullOrWhiteSpace(mensaje) Then
                    mensaje = "El cuerpo de la solicitud no tiene un formato válido. Revisá el JSON y los tipos de cada campo."
                End If
                If Not errores.Contains(mensaje) Then
                    errores.Add(mensaje)
                End If
            Next
        Next

        Dim cuerpo As New With {
            .estado = StatusCodes.Status400BadRequest,
            .mensaje = "Los datos enviados no son válidos, revisalos e intentá de nuevo.",
            .errores = errores
        }
        Return New BadRequestObjectResult(cuerpo)
    End Function

End Module
