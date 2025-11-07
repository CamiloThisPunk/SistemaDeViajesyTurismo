# DMGOTRAVEL - Sistema de Gestión de Viajes y Turismo

Sistema profesional de gestión de viajes y turismo desarrollado con ASP.NET Core MVC y arquitectura de tres capas.

## ??? Arquitectura del Proyecto

### Estructura de la Solución

```
SistemaDeViajesyTurismo/
??? DMGOTRAVEL.Domain/           # Capa de Dominio
?   ??? Entities/                # Entidades del negocio
?   ??? Interfaces/              # Interfaces de repositorio
??? DMGOTRAVEL.Infrastructure/   # Capa de Infraestructura
?   ??? Data/                    # DbContext y configuraciones
?   ??? Repositories/            # Implementación de repositorios
?   ??? Seeders/                 # Datos iniciales
??? DMGOTRAVEL.Web/              # Capa de Presentación
    ??? Controllers/             # Controladores MVC
    ??? Views/                   # Vistas Razor
    ??? DTOs/                    # Data Transfer Objects
    ??? Mappings/                # Configuración de AutoMapper
```

## ?? Tecnologías Utilizadas

- **.NET 9.0**
- **ASP.NET Core MVC**
- **Entity Framework Core 9.0**
- **SQL Server LocalDB**
- **AutoMapper**
- **Bootstrap 5**
- **Bootstrap Icons**
- **X.PagedList** (Paginación)
- **BCrypt.Net** (Hash de contraseñas)
- **SweetAlert2** (Alertas)

## ?? Funcionalidades Principales

### 1. Gestión de Destinos
- ? Crear, editar, eliminar y listar destinos turísticos
- ? Búsqueda y filtrado por nombre y ubicación
- ? Paginación de resultados
- ? Subida de imágenes para cada destino
- ? Control de disponibilidad

### 2. Gestión de Reservas
- ? Crear nuevas reservas
- ? Asociar reservas a usuarios y destinos
- ? Validación de fechas futuras
- ? Cálculo automático de precio total
- ? Estados: Pendiente, Confirmada, Cancelada

### 3. Gestión de Pagos
- ? Registro de pagos con voucher
- ? Subida de comprobantes de pago
- ? Aprobación/rechazo de pagos por administrador
- ? Actualización automática del estado de reserva
- ? Visualización de vouchers (imágenes y PDFs)

### 4. Características Adicionales
- ? Interfaz moderna con Bootstrap 5
- ? Diseño responsive
- ? Mensajes de validación en español
- ? Alertas de éxito/error con TempData
- ? Patrón Repository y Unit of Work
- ? DTOs y AutoMapper para transferencia de datos
- ? Seeding de datos iniciales

## ?? Configuración e Instalación

### Prerrequisitos

- Visual Studio 2022 o superior
- .NET 9.0 SDK
- SQL Server LocalDB (viene con Visual Studio)

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone <url-del-repositorio>
cd SistemaDeViajesyTurismo
```

2. **Restaurar paquetes NuGet**
```bash
dotnet restore
```

3. **Verificar la cadena de conexión**

Abrir `DMGOTRAVEL/appsettings.json` y verificar la cadena de conexión:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DMGOTRAVELDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

4. **Ejecutar las migraciones** (Ya ejecutadas automáticamente)

Si necesitas ejecutarlas manualmente:
```bash
dotnet ef migrations add InitialCreate --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

5. **Compilar la solución**
```bash
dotnet build
```

6. **Ejecutar el proyecto**
```bash
cd DMGOTRAVEL
dotnet run
```

O desde Visual Studio: presionar F5 o hacer clic en el botón de "Run"

## ?? Base de Datos

### Tablas Creadas

- **Administrador**: Gestión de administradores del sistema
- **Usuario**: Información de usuarios/clientes
- **Destino**: Catálogo de destinos turísticos
- **Reserva**: Reservas realizadas por usuarios
- **Pago**: Pagos asociados a reservas

### Datos Iniciales (Seeding)

Al ejecutar la aplicación por primera vez, se cargarán automáticamente:

**Administrador por defecto:**
- Email: admin@dmgotravel.com
- Contraseña: Admin123!

**Usuario de prueba:**
- Email: juan.perez@example.com
- Contraseña: Usuario123!

**6 Destinos turísticos:**
- Machu Picchu (Cusco, Perú) - $450.00
- Islas Galápagos (Ecuador) - $1,200.00
- Cartagena de Indias (Colombia) - $350.00
- Patagonia Argentina - $890.00
- Cancún (México) - $680.00
- Salar de Uyuni (Bolivia) - $320.00

## ?? Interfaz de Usuario

### Página Principal
- Diseño atractivo con tarjetas informativas
- Accesos directos a las principales funcionalidades
- Estadísticas y características destacadas

### Módulo de Destinos
- Vista de tarjetas con imágenes
- Búsqueda en tiempo real
- Filtros por ubicación
- Paginación (6 destinos por página)
- Efectos hover en tarjetas

### Módulo de Reservas
- Tabla con información detallada
- Badges de estado con colores
- Botones de acción agrupados
- Validaciones de fecha y disponibilidad

### Módulo de Pagos
- Tabla de gestión de pagos
- Visualización de vouchers
- Botones de aprobación/rechazo
- Estados visuales con badges

## ?? Estructura de Archivos

### DMGOTRAVEL.Domain
```
Entities/
  ??? Administrador.cs
  ??? Usuario.cs
  ??? Destino.cs
  ??? Reserva.cs
  ??? Pago.cs
Interfaces/
  ??? IGenericRepository.cs
  ??? IUnitOfWork.cs
```

### DMGOTRAVEL.Infrastructure
```
Data/
  ??? DMGOTRAVELDbContext.cs
Repositories/
  ??? GenericRepository.cs
  ??? UnitOfWork.cs
Seeders/
  ??? DataSeeder.cs
```

### DMGOTRAVEL.Web
```
Controllers/
  ??? HomeController.cs
  ??? DestinosController.cs
  ??? ReservasController.cs
  ??? PagosController.cs
Views/
  ??? Home/
  ??? Destinos/
  ??? Reservas/
  ??? Pagos/
  ??? Shared/
DTOs/
  ??? DestinoDTO.cs
  ??? ReservaDTO.cs
  ??? PagoDTO.cs
  ??? UsuarioDTO.cs
Mappings/
  ??? MappingProfile.cs
wwwroot/
  ??? images/destinos/
  ??? vouchers/
  ??? css/site.css
```

## ?? Seguridad

- Contraseñas hasheadas con BCrypt
- Validaciones del lado del servidor
- Validaciones del lado del cliente
- Protección contra CSRF con AntiForgeryToken
- Sanitización de inputs

## ?? Solución de Problemas

### Error de conexión a la base de datos
- Verificar que SQL Server LocalDB esté instalado
- Comprobar la cadena de conexión en appsettings.json

### Las migraciones no se aplican
```bash
dotnet ef database drop --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

### Las imágenes no se cargan
- Verificar que existan las carpetas:
  - wwwroot/images/destinos/
  - wwwroot/vouchers/

## ?? Próximas Mejoras

- [ ] Implementación completa de ASP.NET Core Identity
- [ ] Sistema de autenticación con roles (Usuario/Administrador)
- [ ] Panel de administración avanzado
- [ ] Reportes y estadísticas
- [ ] Integración de pasarela de pagos
- [ ] Notificaciones por email
- [ ] API REST para aplicaciones móviles
- [ ] Sistema de calificaciones y reseñas

## ????? Autor

Desarrollado como sistema de gestión de viajes y turismo profesional.

## ?? Licencia

Este proyecto es de uso educativo y demostrativo.

---

**DMGOTRAVEL** - Tu próxima aventura comienza aquí ????
