# Final_VB - API de Reclamos

API REST para registrar y consultar reclamos de clientes. Cada reclamo pertenece a una categoría y tiene un estado; al registrarlo, el sistema le asigna el estado inicial `Pendiente`, la fecha de registro y un número de reclamo con el formato `REC-AAAA-NNNNNN`.

## Tecnologías

- Visual Basic .NET
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- Swagger
- Postman

## Requisitos

- Visual Studio con la carga de trabajo de ASP.NET
- .NET 10 SDK
- SQL Server Express en `localhost\SQLEXPRESS`
- Postman (opcional, para correr la colección de pruebas)

Si la instancia de SQL Server es otra, se cambia la cadena `DefaultConnection` en `Final_VB/appsettings.json`.

## Base de datos

El proyecto no incluye migraciones porque EF Core no las genera en Visual Basic. La base se crea con el script `Scripts/ReclamosDB.sql`, que se puede ejecutar desde SQL Server Management Studio o con:

```
sqlcmd -S localhost\SQLEXPRESS -E -C -f 65001 -i Scripts\ReclamosDB.sql
```

El archivo está guardado en UTF-8 con BOM, por eso el parámetro `-f 65001` (así los acentos de los datos iniciales se cargan bien).

El script es idempotente: se puede correr todas las veces que haga falta sin errores ni datos duplicados. Crea la base `ReclamosDB` con las tablas `CategoriasReclamos`, `EstadosReclamos` y `Reclamos`, y carga estos datos iniciales:

- Categorías: 4 activas (Atención al cliente, Facturación, Soporte técnico, Servicio de entrega) y 1 inactiva (Reclamos archivados), para poder probar la regla de categorías inactivas.
- Estados: solo `Pendiente`.

## Ejecución

Abrir `Final_VB.slnx` en Visual Studio, elegir el perfil `http` y ejecutar con F5. También se puede desde la terminal:

```
cd Final_VB
dotnet run --launch-profile http
```

La API queda en http://localhost:5110 y Swagger en http://localhost:5110/swagger

## Estructura

```
Final_VB/
  Controllers/    Reciben las peticiones y llaman a los servicios
  Services/       Reglas de negocio
  Repositories/   Acceso a datos
  Models/         Entidades
  DTOs/           Datos de entrada y salida de la API
  Data/           DbContext
  Middleware/     Manejo global de errores
  Exceptions/     Excepciones de negocio
Scripts/          Script SQL de la base de datos
Postman/          Colección de pruebas
```

## Endpoints

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | /api/categorias | Lista las categorías activas | 200 |
| GET | /api/categorias/{id} | Obtiene una categoría activa | 200, 404 |
| GET | /api/estados | Lista los estados | 200 |
| GET | /api/estados/{id} | Obtiene un estado | 200, 404 |
| POST | /api/reclamos | Registra un reclamo | 201, 400, 404 |
| GET | /api/reclamos | Lista los reclamos con su categoría y estado | 200 |
| GET | /api/reclamos/{id} | Obtiene un reclamo | 200, 404 |

Además, cualquier endpoint puede devolver 500 ante un error inesperado y 503 si la base de datos no está disponible.

Cada reclamo se devuelve con estos campos: `reclamoID`, `numeroReclamo`, `nombreSolicitante`, `documento`, `asunto`, `categoriaID`, `categoriaNombre`, `descripcion`, `estadoID`, `estadoNombre` y `fechaRegistro`.

Para registrar un reclamo se envían `nombreSolicitante`, `documento`, `asunto`, `categoriaID` y `descripcion`:

```json
{
  "nombreSolicitante": "Juan Pérez",
  "documento": "12345678",
  "asunto": "Cobro duplicado en la factura",
  "categoriaID": 2,
  "descripcion": "Me cobraron dos veces el mismo servicio en el último mes."
}
```

## Validaciones

- Nombre del solicitante: obligatorio, máximo 150 caracteres.
- Documento: obligatorio, máximo 30 caracteres.
- Asunto: obligatorio, máximo 150 caracteres.
- Categoría: obligatoria.
- Descripción: obligatoria.
- Los textos se recortan (espacios al inicio y al final) y no se aceptan textos que sean solo espacios.

## Reglas de negocio

| Regla | Descripción | Código |
|---|---|---|
| 1 | El listado de categorías muestra solo las activas | 200 |
| 2 | Consultar por id una categoría inactiva responde igual que una inexistente | 404 |
| 3 | No se puede registrar un reclamo con una categoría inexistente | 404 |
| 4 | No se puede registrar un reclamo con una categoría inactiva | 400 |
| 5 | El estado inicial (`Pendiente`) lo asigna el sistema; si el cliente envía `estadoID` se rechaza | 400 |
| 6 | La fecha de registro la asigna el sistema; si el cliente envía `fechaRegistro` se rechaza | 400 |
| 7 | El número de reclamo lo genera el sistema con el formato `REC-AAAA-NNNNNN` y no se repite | 201 |
| 8 | Un JSON mal formado o con tipos incorrectos se rechaza | 400 |

## Respuestas de error

Los errores tienen siempre el mismo formato y no muestran detalles internos:

```json
{
  "estado": 404,
  "mensaje": "No encontramos la categoría con id 999."
}
```

Los errores de validación agregan una lista `errores`:

```json
{
  "estado": 400,
  "mensaje": "Los datos enviados no son válidos, revisalos e intentá de nuevo.",
  "errores": [
    "El nombre del solicitante es obligatorio.",
    "El documento es obligatorio."
  ]
}
```

Los errores inesperados devuelven un 500 con un mensaje general, y si la base de datos no responde se devuelve un 503. El detalle técnico queda solo en el log del servidor.

## Decisiones de diseño

- **Número de reclamo.** Se genera con el formato `REC-AAAA-NNNNNN` (año de registro y el `ReclamoID` con 6 dígitos). Como el `ReclamoID` lo asigna la base al insertar, el reclamo se guarda en dos pasos dentro de una transacción: primero se inserta con un valor temporal único, se lee el identity generado y después se actualiza con el número definitivo. Si algo falla, la transacción se revierte y no quedan filas con valores temporales.
- **Categoría inactiva en la consulta por id.** `GET /api/categorias/{id}` responde 404 si la categoría está inactiva, igual que si no existe. La API está pensada para el cliente que registra reclamos y el enunciado solo define las categorías activas para el listado, así que se mantiene el mismo criterio en la consulta individual. En cambio, al registrar un reclamo sí se distingue: inexistente es 404 e inactiva es 400.
- **Estado `Pendiente`.** El estado inicial se busca por su descripción y no por un id fijo, para no depender del orden en que se cargaron los datos.
- **Columnas NOT NULL.** El enunciado no indica nulabilidad, por lo que todas las columnas son obligatorias. `CategoriasReclamos.Estado` tiene valor por defecto 1 (activa).
- **Fecha de registro.** Se toma la hora local del servidor, truncada a segundos, para que lo que devuelve el POST sea idéntico a lo que devuelve un GET posterior.
- **Sin endpoints extra.** Solo están los 7 endpoints del enunciado: no hay alta de categorías ni cambio de estado.
- **Datos iniciales.** Las categorías y el estado `Pendiente` los carga el script SQL; no hay forma de crearlos desde la API.

## Pruebas con Postman

La colección está en `Postman/Reclamos.postman_collection.json`. Para usarla:

1. Crear la base con el script y levantar la API con el perfil `http` (puerto 5110).
2. En Postman, importar el archivo (Import).
3. Ejecutar la colección completa con el Runner, en orden. La variable `baseUrl` ya apunta a `http://localhost:5110` y la variable `reclamoID` se completa sola con el reclamo que se registra en la primera prueba de la carpeta `Reclamos`.

Está organizada en tres carpetas (`Categorias`, `Estados` y `Reclamos`) y cada request tiene tests que validan el código de respuesta y el cuerpo, incluyendo los casos de error (404 de categoría inactiva o inexistente, 400 por campos faltantes, `estadoID` o `fechaRegistro` enviados y JSON mal formado).

## Fidelidad al enunciado

Los nombres de tablas, columnas, tipos y longitudes, las rutas y los nombres de los campos JSON (`categoriaID`, `estadoID`, etc.) siguen literalmente el enunciado. Lo que el enunciado no define se resolvió con las decisiones de la sección anterior.
