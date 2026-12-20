# BiteFlow

Sistema web para gestionar un restaurante: muestra la carta, permite armar y confirmar pedidos, registra los pagos en caja y entrega reportes de ventas. Cada persona ve solo lo que le corresponde según su rol.

## 1. ¿Qué incluye?

- **Carta y categorías:** productos con precio, imagen y disponibilidad, organizados por categoría.
- **Carrito y pedidos:** el cliente agrega productos, ajusta cantidades, confirma el pedido y revisa su historial.
- **Pagos:** el cajero ve los pedidos pendientes y registra el pago con su comprobante.
- **Acceso:** registro de clientes e inicio de sesión, con permisos según el rol.
- **Reportes:** ventas por rango de fechas, con resultados en páginas.
- **Administración:** gestión de productos, categorías y usuarios.
- **Chatbot:** asistente de atención que responde con los datos del local.

## 2. Roles

| Rol | Qué puede hacer |
|---|---|
| **Cliente** | Registrarse, ver la carta, usar el carrito, confirmar pedidos y ver sus pedidos. |
| **Cajero** | Ver los pedidos pendientes y registrar pagos. |
| **Administrador** | Gestionar productos, categorías y usuarios, y consultar reportes. También puede registrar pagos. |

## 3. Recorrido general

1. El usuario entra a BiteFlow y consulta la carta.
2. Agrega productos al carrito y revisa las cantidades.
3. Inicia sesión (o se registra) y confirma el pedido. Si venía del carrito, vuelve a él.
4. El pedido queda **Pendiente** de pago.
5. El cajero lo cobra y se genera el comprobante.
6. El administrador mantiene la carta y revisa los reportes de ventas.

## 4. Tecnologías

- ASP.NET Core MVC con **.NET 7** y C#
- Vistas Razor y Bootstrap
- SQL Server
- Entity Framework Core (consultas generales) y ADO.NET (procedimientos almacenados de pagos y reportes)
- Visual Studio 2022

## 5. Estructura del proyecto

| Carpeta | Contenido |
|---|---|
| `Controllers/` | Reciben las acciones de la web y coordinan la respuesta. |
| `Views/` | Las pantallas que ve el usuario. |
| `Models/` | Las clases que representan los datos (productos, pedidos, pagos, usuarios…). |
| `Data/` | Conexión a la base de datos y repositorios. |
| `Data/Sp/` | Scripts SQL: esquema, datos iniciales y procedimientos almacenados. |

## 6. Cómo ejecutar el proyecto

**Requisitos:** Visual Studio 2022, SDK de .NET 7 y SQL Server (sirve LocalDB).

1. Clona el repositorio.
2. Abre `BiteFlow.sln` con Visual Studio 2022. Los paquetes NuGet se restauran al compilar.
3. En `BiteFlow.Web/appsettings.json`, revisa `DefaultConnection` y cámbiala si tu SQL Server es distinto. Por defecto usa LocalDB y la base `BiteFlowDb`.
4. Crea la base de datos ejecutando en SQL Server, **en este orden**, los scripts de `BiteFlow.Web/Data/Sp/`:
   1. `01_schema.sql`
   2. `sp_registrar_pago.sql`
   3. `sp_reporte_ventas_paginado.sql`
   4. `02_seed.sql`
5. Configura la clave del chatbot (ver el apartado siguiente). Sin ella, el chatbot no responde.
6. Ejecuta `BiteFlow.Web` desde Visual Studio (F5).

### Clave de Gemini para el chatbot

La clave **no está en el repositorio**, así que cada integrante debe crear y guardar la suya:

1. Crea una clave gratis en [Google AI Studio](https://aistudio.google.com/apikey).
2. En Visual Studio, haz clic derecho sobre el proyecto `BiteFlow.Web` → **Administrar secretos de usuario** y escribe:
   ```json
   {
     "Gemini:ApiKey": "TU_CLAVE_AQUI"
   }
   ```
   También puedes hacerlo desde una terminal en la carpeta `BiteFlow.Web`:
   ```
   dotnet user-secrets set "Gemini:ApiKey" "TU_CLAVE_AQUI"
   ```
3. Reinicia la aplicación.

> Nunca subas la clave al repositorio ni la compartas por mensajes. Si se sube por error, crea una nueva en Google AI Studio y elimina la anterior.

Los datos que muestra el chatbot (WhatsApp, horario y dirección) se cambian en la sección `Chatbot` de `appsettings.json`.

### Usuarios de prueba

El script `02_seed.sql` **no crea usuarios**.

- **Cliente:** regístrate desde la web.
- **Cajero y Administrador:** registra un cliente desde la web y luego cambia su rol en la tabla `Usuario` (columna `IdRol`; los valores están en la tabla `Rol`). Así la contraseña queda guardada en el formato correcto.

## 7. Equipo y módulos

| Integrante | Módulo | Archivos principales |
|---|---|---|
| **Raúl** | Cliente: carta, carrito y pedidos | `HomeController` (carta), `CarritoController`, `PedidosController`, `CarritoRepository`, `PedidoRepository`, `Views/Home/`, `Views/Carrito/`, `Views/Pedidos/` |
| **Valeria** | Acceso, caja y chatbot | `AccountController`, `PagosController`, `AuthRepository`, `PasswordHasher`, `PagoRepository`, `Data/Sp/sp_registrar_pago.sql`, `Views/Account/`, `Views/Pagos/`, chat flotante |
| **Javier** | Administración y reportes | `ProductosController`, `CategoriasController`, `UsuariosController`, `ReportesController`, `ProductoRepository`, `UsuarioRepository`, `Data/Sp/sp_reporte_ventas_paginado.sql`, `Views/Productos/`, `Views/Categorias/`, `Views/Usuarios/`, `Views/Reportes/` |

## 8. Forma de trabajo

1. Antes de empezar, actualiza tu copia con `git pull`.
2. Trabaja en tu módulo, en una rama propia (`feature/<modulo>`).
3. Prueba lo que cambiaste antes de subirlo.
4. Haz commits pequeños y claros, por ejemplo: `Carrito: corrige el cálculo del total`.
5. Abre un Pull Request hacia `main`.
6. Si tu cambio afecta a otro módulo, avisa a su responsable.
7. Al unir todo, prueba el recorrido completo: carta → pedido → pago.

Más detalles en [CONTRIBUTING.md](CONTRIBUTING.md). No subas `bin/`, `obj/`, `.vs/`, contraseñas ni claves.

## 9. Qué debe entregar cada integrante

- Su módulo funcionando.
- Sus cambios guardados en commits propios.
- Una breve explicación de lo que hizo.
- Evidencia de las pruebas (capturas o demostración).
- La lista de problemas encontrados y lo que quedó pendiente.

> Esta guía explica el sistema y cómo trabajar en él. No significa que todos los módulos estén terminados al mismo nivel: cada integrante debe revisar su parte y completar lo que haga falta.
