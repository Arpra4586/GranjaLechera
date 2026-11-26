# API Web Granja Lechera (.NET 10, arquitectura en capas)

Taller práctico de **Lenguajes de Programación**, Universidad Santiago de Cali.
Docente: Camilo Ernesto Charry Caicedo.

API REST para gestionar una granja lechera: producción de leche por vaca, transformación en queso o yogurt,
inventario por lotes con vencimiento, ventas FIFO y reportes.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Herramienta de Entity Framework: `dotnet tool install --global dotnet-ef`

## Cómo ejecutar

```bash
# 1. Restaurar y compilar
dotnet build

# 2. Crear la migración inicial (solo la primera vez)
dotnet ef migrations add InitialCreate --project Granja.Infrastructure --startup-project Granja.Web --output-dir Data/Migrations

# 3. Ejecutar la API (crea granja.db, aplica la migración y carga n=10, l=15)
dotnet run --project Granja.Web

# 4. Abrir Swagger
#    http://localhost:5080/swagger
```

Al iniciar, `DbInitializer` aplica las migraciones y, si la base de datos está vacía, crea la granja con los
valores de la sección `GranjaDefaults` de `appsettings.json` (n, l, rendimiento, vida útil y precio). Ningún
valor queda fijo en el código: se cambian ahí o con `PUT /api/granja`.

Para empezar de cero, borre `Granja.Web/granja.db`.

## Pruebas

```bash
dotnet test
```

Hay 20 pruebas xUnit en `Granja.Tests`. Usan repositorios en memoria (`Fakes/`) y un `FakeClock` para simular
los días, así que no necesitan base de datos.

| Prueba mínima (punto 9 del taller) | Prueba |
|---|---|
| Producción diaria = n × l, una sola vez por fecha | `ProduccionDiaria_EsNPorL`, `ProduccionDiaria_NoSePuedeRegistrarDosVecesLaMismaFecha` |
| No transformar más litros de los del día | `Transformar_NoPermiteMasLitrosQueLosDelDia` |
| La venta toma el lote más antiguo | `Venta_TomaPrimeroDelLoteMasAntiguo` |
| La venta que excede un lote consume el siguiente | `Venta_QueExcedeUnLote_ConsumeElSiguiente_YGeneraVariosDetalles` |
| Un lote vencido nunca se vende | `Venta_NuncaUsaUnLoteVencido_AunqueSeaElMasAntiguo` |
| Venta insuficiente no modifica el inventario | `Venta_ConExistenciasInsuficientes_NoModificaElInventario` |
| Vencimiento pasa a dañado y el reporte lo refleja | `ProcesarVencimientos_PasaADanado_YElReporteLoRefleja` |
| Escenario de referencia completo (punto 8) | `EscenarioReferenciaTests` |

El archivo `Granja.Web/Granja.Web.http` tiene el escenario de referencia paso a paso para probar la API real
(VS Code con la extensión REST Client, Visual Studio o Rider).

## Arquitectura

```
Granja.sln
├── Granja.Domain          Núcleo: entidades, enums, excepciones, interfaces (sin dependencias)
├── Granja.Infrastructure  EF Core + SQLite, configuraciones, repositorios, UnitOfWork, SystemClock
├── Granja.Services        Casos de uso, DTOs, AutoMapper, lógica FIFO
├── Granja.Web             Controllers, Program.cs (DI), manejo global de errores, Swagger
└── Granja.Tests           Pruebas unitarias xUnit
```

Dependencias:

```
Web ──► Services ──► Domain ◄── Infrastructure
 └──────────────────────────────────┘ (solo para registrar dependencias en Program.cs)
```

- **Services depende solo de Domain**, no de Infrastructure: usa las interfaces `IRepository`, `IUnitOfWork` e
  `IClock` que están en el dominio (inversión de dependencias). Así los servicios se prueban sin base de datos.
- **Web** referencia Infrastructure únicamente en `Program.cs` (`AddInfrastructure`). Los controllers nunca usan
  el `DbContext` ni tienen lógica: reciben la petición, llaman un servicio y devuelven el resultado.
- Las entidades nunca salen por la API: siempre se devuelven DTOs mapeados con AutoMapper (`GranjaProfile`).

## Modelo de dominio

| Entidad | Atributos principales |
|---|---|
| `GranjaLechera` | Id, Nombre, NumeroVacas (n), LitrosPorVaca (l), Parametros |
| `ParametroProducto` | Tipo, Unidad, LitrosPorUnidad (rendimiento), VidaUtilDias, PrecioUnitario |
| `Vaca` | Id, Codigo, Nombre, Activa |
| `ProduccionLeche` | Id, VacaId, Fecha, Litros (único por vaca y fecha) |
| `LoteProducto` | Id, Tipo, FechaProduccion, FechaVencimiento, LitrosUsados, CantidadInicial, CantidadDisponible, CantidadDanada |
| `Venta` | Id, Fecha, TipoProducto, Cantidad, PrecioUnitario, Total, Detalles |
| `VentaDetalle` | Id, VentaId, LoteId, FechaProduccion, Cantidad |

Cambios frente al diagrama del enunciado:

- **Farm → `GranjaLechera`**: se llama así porque `Granja` choca con el namespace raíz (`Granja.Domain`...).
- **Cow → `Vaca`** y **Milk → `ProduccionLeche`**: la leche se registra por vaca y por día. Esto cumple RN-01
  ("una sola vez por fecha y por vaca") y permite el reporte de vacas.
- **Product/Yogurt/Cheese → `LoteProducto` + enum `TipoProducto`**: en vez de herencia, cada lote tiene un tipo.
  Queso y yogurt solo cambian en parámetros (rendimiento, vida útil, precio), no en comportamiento, así que una
  subclase por producto no aporta nada. Agregar un producto nuevo es agregar un valor al enum y su parámetro.
- **Inventory**: es el conjunto de lotes (`ILoteRepository`), no una tabla aparte.
- **Venta → `Venta` + `VentaDetalle`**: el detalle guarda de qué lotes salió el producto (RN-09).

Las reglas viven en el dominio: `LoteProducto.EstaVencido`, `Descontar`, `MarcarComoDanado`,
`ProcesarVencimiento`; `ParametroProducto.CalcularCantidad` y `CalcularVencimiento`;
`Venta.AgregarDetalle` (descuenta del lote y guarda la trazabilidad en un solo paso, para que nunca queden
desincronizados).

## Endpoints

### Operaciones

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/granja` | Configuración (n, l) y parámetros por producto | 200 |
| PUT | `/api/granja` | Actualiza n, l, rendimiento, vida útil y precio | 200, 400 |
| GET | `/api/granja/vacas` | Lista de vacas | 200 |
| POST | `/api/produccion` | Registra la leche del día (n × l, o litros reales por vaca con `detalle`) | 201, 400, 404, 409 |
| GET | `/api/produccion/{fecha}` | Leche de una fecha, transformada y disponible | 200 |
| POST | `/api/inventario/transformaciones` | Transforma litros de una fecha en queso o yogurt (crea lote) | 201, 400, 409 |
| GET | `/api/inventario` | Lotes con estado (`?tipo=&soloConExistencias=&fecha=`) | 200 |
| GET | `/api/inventario/lotes/{id}` | Un lote | 200, 404 |
| GET | `/api/inventario/resumen` | Existencias vendibles por producto | 200 |
| POST | `/api/inventario/vencimientos` | Procesa vencimientos: lo disponible de lotes vencidos pasa a dañado | 200 |
| GET | `/api/inventario/proximos-a-vencer` | Lotes que vencen en los próximos `dias` (extensión opcional) | 200 |
| POST | `/api/ventas` | Venta FIFO | 201, 400, 409 |
| GET | `/api/ventas/{id}` | Una venta con su detalle de lotes | 200, 404 |
| GET | `/api/ventas` | Ventas (`?desde=&hasta=&tipo=`) | 200 |

### Reportes

| Ruta | Contenido |
|---|---|
| `GET /api/reportes/ventas?desde=&hasta=&tipo=` | Ventas con fecha, producto, cantidad, precio, total, totales por producto y total general |
| `GET /api/reportes/leche-diaria?desde=&hasta=` | Leche producida por día, litros transformados y no aprovechados |
| `GET /api/reportes/producto-diario?desde=&hasta=` | Producto elaborado por día y por tipo |
| `GET /api/reportes/producto-total` | Por producto: producido, vendido, disponible y dañado |
| `GET /api/reportes/producto-danado?desde=&hasta=` | Producto dañado por lote y por tipo, con fecha de vencimiento |
| `GET /api/reportes/vacas?desde=&hasta=` | Promedio general, vaca que más produce, la que menos y las que están debajo del promedio |

Todas las operaciones aceptan una `fecha` opcional (formato `yyyy-MM-dd`). Si no se envía, se usa la fecha del
`IClock` (RN-10).

## Manejo de errores

`GlobalExceptionHandler` (un `IExceptionHandler`) convierte las excepciones del dominio en respuestas
`ProblemDetails`:

| Excepción | HTTP |
|---|---|
| `ReglaNegocioException`, validación de DTOs (`[Range]`, `[Required]`) | 400 |
| `EntidadNoEncontradaException` | 404 |
| `InventarioInsuficienteException`, `LecheInsuficienteException`, `ProduccionDuplicadaException` | 409 |
| Cualquier otra | 500 |

## Decisiones de diseño

- **Venta atómica (RN-07)**: primero se suman las existencias vendibles. Si no alcanzan, se lanza la excepción
  antes de tocar cualquier lote. Si alcanzan, la venta y los lotes se guardan con un solo `SaveChangesAsync`
  (`IUnitOfWork`), que EF Core ejecuta en una transacción.
- **Lote vencido (RN-08)**: el repositorio solo devuelve lotes con `FechaVencimiento >= fecha`, y además
  `Venta.AgregarDetalle` rechaza un lote no vendible. Doble protección.
- **Decimales en SQLite**: SQLite no tiene tipo decimal, así que en `ConfigureConventions` los `decimal` se
  guardan como `REAL` para poder filtrar y ordenar en SQL. Los enums se guardan como texto.
- **Leche no aprovechada**: no se guarda; se calcula como producidos − transformados en el reporte (RN-02).
- **AutoMapper 14**: es la última versión con licencia MIT (de la 15 en adelante es comercial).
