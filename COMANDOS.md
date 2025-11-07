# DMGOTRAVEL - Comandos y Guía de Desarrollo

## ?? Comandos Útiles de .NET CLI

### Gestión de Solución y Proyectos

```bash
# Ver la estructura de la solución
dotnet sln list

# Compilar toda la solución
dotnet build

# Limpiar archivos de compilación
dotnet clean

# Restaurar paquetes NuGet
dotnet restore

# Ejecutar el proyecto web
cd DMGOTRAVEL
dotnet run

# Ejecutar con hot reload
dotnet watch run
```

### Entity Framework Core - Migraciones

```bash
# Agregar una nueva migración
dotnet ef migrations add <NombreMigracion> --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Aplicar migraciones a la base de datos
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Eliminar la última migración (si no se aplicó)
dotnet ef migrations remove --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Ver el estado de las migraciones
dotnet ef migrations list --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Generar script SQL de las migraciones
dotnet ef migrations script --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Eliminar la base de datos
dotnet ef database drop --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL --force
```

### Gestión de Paquetes NuGet

```bash
# Agregar paquete a un proyecto específico
dotnet add DMGOTRAVEL/DMGOTRAVEL.Web.csproj package <NombrePaquete>

# Listar paquetes instalados
dotnet list DMGOTRAVEL/DMGOTRAVEL.Web.csproj package

# Actualizar paquetes
dotnet add package <NombrePaquete> --version <Versión>

# Eliminar paquete
dotnet remove DMGOTRAVEL/DMGOTRAVEL.Web.csproj package <NombrePaquete>
```

## ??? Paquetes Instalados en el Proyecto

### DMGOTRAVEL.Infrastructure
- Microsoft.EntityFrameworkCore (9.0.10)
- Microsoft.EntityFrameworkCore.SqlServer (9.0.10)
- Microsoft.EntityFrameworkCore.Tools (9.0.10)
- BCrypt.Net-Next (4.0.3)

### DMGOTRAVEL.Web
- Microsoft.EntityFrameworkCore.Design (9.0.10)
- AutoMapper.Extensions.Microsoft.DependencyInjection (12.0.1)
- X.PagedList.Mvc.Core (10.5.9)
- Microsoft.AspNetCore.Identity.EntityFrameworkCore (9.0.10)

## ?? Comandos de Desarrollo

### Crear un nuevo controlador
```bash
# Desde Visual Studio Code o terminal
# Crear archivo manualmente en DMGOTRAVEL/Controllers/
# Ejemplo: NombreController.cs
```

### Crear una nueva vista
```bash
# Crear archivo en DMGOTRAVEL/Views/<NombreControlador>/
# Ejemplo: DMGOTRAVEL/Views/Destinos/Index.cshtml
```

### Agregar una nueva entidad

1. Crear la clase en `DMGOTRAVEL.Domain/Entities/`
2. Agregar DbSet en `DMGOTRAVELDbContext.cs`
3. Configurar Fluent API en `OnModelCreating`
4. Crear migración y actualizar la base de datos

```bash
dotnet ef migrations add Add<NombreEntidad> --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

## ?? Flujo de Trabajo para Nuevas Funcionalidades

### 1. Crear Entidad (Domain)
```csharp
// DMGOTRAVEL.Domain/Entities/NuevaEntidad.cs
public class NuevaEntidad
{
    public int Id { get; set; }
    // Propiedades...
}
```

### 2. Configurar DbContext (Infrastructure)
```csharp
// En DMGOTRAVELDbContext.cs
public DbSet<NuevaEntidad> NuevaEntidad { get; set; }

// En OnModelCreating
modelBuilder.Entity<NuevaEntidad>(entity =>
{
    entity.ToTable("NuevaEntidad");
    entity.HasKey(e => e.Id);
    // Configuraciones...
});
```

### 3. Crear DTO (Web)
```csharp
// DMGOTRAVEL.Web/DTOs/NuevaEntidadDTO.cs
public class NuevaEntidadDTO
{
    // Propiedades...
}
```

### 4. Configurar AutoMapper (Web)
```csharp
// En MappingProfile.cs
CreateMap<NuevaEntidad, NuevaEntidadDTO>().ReverseMap();
```

### 5. Crear Controlador (Web)
```csharp
// DMGOTRAVEL.Web/Controllers/NuevaEntidadController.cs
public class NuevaEntidadController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    
    // Métodos CRUD...
}
```

### 6. Crear Vistas (Web)
```bash
DMGOTRAVEL/Views/NuevaEntidad/
??? Index.cshtml
??? Create.cshtml
??? Edit.cshtml
??? Details.cshtml
??? Delete.cshtml
```

## ?? Tareas de Mantenimiento

### Limpiar y Reconstruir
```bash
# Limpiar solución
dotnet clean

# Reconstruir solución
dotnet build --no-incremental
```

### Verificar Errores
```bash
# Compilar y ver errores
dotnet build

# Compilar en modo Release
dotnet build -c Release
```

### Publicar Aplicación
```bash
# Publicar para producción
dotnet publish -c Release -o ./publish

# Publicar auto-contenida
dotnet publish -c Release -r win-x64 --self-contained true
```

## ?? Base de Datos - Consultas Útiles

### Ver datos de prueba
```sql
-- Ver todos los destinos
SELECT * FROM Destino;

-- Ver todas las reservas con información relacionada
SELECT r.Id, u.NombreCompleto, d.Nombre, r.FechaReserva, r.Estado
FROM Reserva r
INNER JOIN Usuario u ON r.UsuarioId = u.Id
INNER JOIN Destino d ON r.DestinoId = d.Id;

-- Ver pagos con información de reservas
SELECT p.Id, p.Monto, p.EstadoPago, r.FechaReserva, d.Nombre
FROM Pago p
INNER JOIN Reserva r ON p.ReservaId = r.Id
INNER JOIN Destino d ON r.DestinoId = d.Id;

-- Ver usuarios
SELECT Id, NombreCompleto, Email, Rol FROM Usuario;

-- Ver administradores
SELECT Id, Nombre, Email, Rol FROM Administrador;
```

### Resetear Base de Datos
```bash
# Eliminar y recrear la base de datos
dotnet ef database drop --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL --force
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

## ?? Debugging

### Modo Debug en Visual Studio
- Presionar F5 para ejecutar con debugging
- Presionar Ctrl+F5 para ejecutar sin debugging
- F9 para agregar/quitar breakpoints
- F10 para Step Over
- F11 para Step Into

### Ver logs en consola
```csharp
// En cualquier controlador o servicio
private readonly ILogger<NombreController> _logger;

_logger.LogInformation("Mensaje informativo");
_logger.LogWarning("Mensaje de advertencia");
_logger.LogError(ex, "Mensaje de error");
```

## ?? Convenciones de Código

### Nomenclatura
- Clases: PascalCase
- Métodos: PascalCase
- Propiedades: PascalCase
- Variables locales: camelCase
- Parámetros: camelCase

### Estructura de Métodos de Controlador
```csharp
// GET: Controlador/Accion
public async Task<IActionResult> NombreAccion()
{
    // Lógica...
    return View();
}

// POST: Controlador/Accion
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> NombreAccion(DTO dto)
{
    if (ModelState.IsValid)
    {
        // Lógica...
        return RedirectToAction(nameof(Index));
    }
    return View(dto);
}
```

## ?? Estilos y Clases CSS de Bootstrap 5

### Colores
- `.bg-primary` - Azul
- `.bg-success` - Verde
- `.bg-danger` - Rojo
- `.bg-warning` - Amarillo
- `.bg-info` - Cyan
- `.bg-secondary` - Gris

### Badges
```html
<span class="badge bg-success">Éxito</span>
<span class="badge bg-danger">Error</span>
<span class="badge bg-warning text-dark">Advertencia</span>
```

### Botones
```html
<button class="btn btn-primary">Primario</button>
<button class="btn btn-success">Éxito</button>
<button class="btn btn-danger">Peligro</button>
<button class="btn btn-outline-primary">Outline</button>
```

### Iconos Bootstrap Icons
```html
<i class="bi bi-house"></i>
<i class="bi bi-geo-alt"></i>
<i class="bi bi-calendar-check"></i>
<i class="bi bi-credit-card"></i>
```

## ?? Recursos Adicionales

- [Documentación oficial de .NET](https://docs.microsoft.com/dotnet/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc/)
- [Bootstrap 5](https://getbootstrap.com/docs/5.0/)
- [Bootstrap Icons](https://icons.getbootstrap.com/)
- [AutoMapper](https://docs.automapper.org/)

---

?? **Tip**: Guarda este archivo como referencia rápida para el desarrollo del proyecto.
